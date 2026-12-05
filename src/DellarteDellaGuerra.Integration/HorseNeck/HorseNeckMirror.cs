#nullable disable
using System;
using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace DellarteDellaGuerra.Integration.HorseNeck
{
    /// <summary>
    /// Battles: shows a horse through a visual double with an arched neck (see <see cref="DadgHorseNeckMirrorScript"/>).
    /// The horse's own skeleton is never driven by a script, so it stays as easy to hit as in the base game.
    /// The meshes go back to the real horse when it dies, so that its ragdoll falls as usual.
    /// </summary>
    internal sealed class HorseNeckMirror
    {
        private static readonly string[] NeckBoneNames = { "horseneck1", "horseneck2", "horse_head" };
        private const string ReinsRopeEntityName = "horse_rein_cloth";
        // The rope's grip sits a little behind the rider's hand: brought forward along the horse to land in it.
        private static readonly Vec3 GripOffset = new Vec3(0f, 0.05f, 0f);

        private readonly Agent _agent;
        private readonly GameEntity _entity;
        private readonly Skeleton _skeleton;
        private readonly GameEntity _double;
        private readonly Skeleton _doubleSkeleton;
        private readonly sbyte _headBone;

        // Meshes taken from the real horse (given back on death) and their copies on the double.
        private readonly List<MetaMesh> _entityMeshes = new List<MetaMesh>();
        private readonly List<GameEntityComponent> _skeletonComponents = new List<GameEntityComponent>();
        private readonly List<MetaMesh> _skeletonMeshes = new List<MetaMesh>();
        private readonly List<KeyValuePair<sbyte, GameEntityComponent>> _boneComponents = new List<KeyValuePair<sbyte, GameEntityComponent>>();
        private readonly List<KeyValuePair<sbyte, MetaMesh>> _boneMeshes = new List<KeyValuePair<sbyte, MetaMesh>>();

        // Reins rope: a child entity of the horse with its own small skeleton, placed by the engine on the real
        // horse's head and the rider's hands. It cannot be bent: the whole rope is moved instead (see FollowReins).
        private GameEntity _rope;
        private MatrixFrame _ropeLocal0;
        private bool _bitKnown;
        private Vec3 _bitInHead;
        private Vec3 _lastHands;
        private bool _hasLastHands;

        private string _animation;
        private bool _restored;

        internal DadgHorseNeckMirrorScript Script { get; }

        private HorseNeckMirror(Agent agent, GameEntity entity, Skeleton skeleton, GameEntity dbl, Skeleton dblSkeleton,
            DadgHorseNeckMirrorScript script, sbyte headBone)
        {
            _agent = agent;
            _entity = entity;
            _skeleton = skeleton;
            _double = dbl;
            _doubleSkeleton = dblSkeleton;
            Script = script;
            _headBone = headBone;
        }

        public static HorseNeckMirror TryCreate(Agent agent, HorseNeckConfig cfg, out string error)
        {
            error = null;
            MBAgentVisuals visuals = agent?.AgentVisuals;
            GameEntity entity = visuals?.GetEntity();
            Skeleton skeleton = visuals?.GetSkeleton();
            if (entity == null || skeleton == null) return null;

            int count = skeleton.GetBoneCount();
            var neck = new sbyte[] { -1, -1, -1 };
            var parents = new sbyte[count];
            for (int b = 0; b < count; b++)
            {
                parents[b] = skeleton.GetParentBoneIndex((sbyte)b);
                string n = skeleton.GetBoneName((sbyte)b);
                for (int k = 0; k < 3; k++)
                    if (string.Equals(n, NeckBoneNames[k], StringComparison.OrdinalIgnoreCase)) neck[k] = (sbyte)b;
            }
            if (neck[0] < 0 || neck[1] < 0 || neck[2] < 0) return null; // not a horse (camel...)

            // Same recipe as the game's own visual-only agents (NavalDLC ShipControllerMachine visualizer): an empty
            // entity, an agent skeleton, and meshes added with AddMultiMeshToSkeleton. A double attached as a child
            // of the horse is not drawn.
            GameEntity dbl = GameEntity.CreateEmpty(entity.Scene, false, true, true);
            dbl.EntityFlags |= EntityFlags.DontSaveToScene;
            if (agent.ActionSet.IsValid && agent.Monster != null)
                GameEntityExtensions.CreateAgentSkeleton(dbl, skeleton.GetName(), false, agent.ActionSet,
                    agent.Monster.MonsterUsage, agent.Monster);
            if (dbl.Skeleton == null) dbl.Skeleton = Skeleton.CreateFromModel(skeleton.GetName());
            Skeleton dblSkeleton = dbl.Skeleton;
            if (dblSkeleton == null)
            {
                dbl.Remove(0);
                error = "double skeleton not created";
                return null;
            }
            MatrixFrame start = entity.GetGlobalFrame();
            dbl.SetGlobalFrame(ref start, true);

            dbl.CreateAndAddScriptComponent(nameof(DadgHorseNeckMirrorScript), true);
            DadgHorseNeckMirrorScript script = dbl.GetFirstScriptOfType<DadgHorseNeckMirrorScript>();
            if (script == null)
            {
                dbl.Remove(0);
                error = "double script not created";
                return null;
            }

            const float d2r = (float)(Math.PI / 180.0);
            script.Skel = dblSkeleton;
            script.Parents = parents;
            script.Frames = new[] { new MatrixFrame[count], new MatrixFrame[count] };
            for (int k = 0; k < 3; k++) script.NeckBones[k] = neck[k];
            script.AnglesRad[0] = cfg.NeckBase * d2r;
            script.AnglesRad[1] = cfg.NeckUpper * d2r;
            script.AnglesRad[2] = cfg.Head * d2r;

            var mirror = new HorseNeckMirror(agent, entity, skeleton, dbl, dblSkeleton, script, neck[2]);
            mirror.MoveMeshes();
            mirror.FindReins();
            mirror.CopyPose(0f);
            script.Active = true;
            dblSkeleton.EnableScriptDrivenPostIntegrateCallback();
            return mirror;
        }

        private void MoveMeshes()
        {
            int entityCount = _entity.MultiMeshComponentCount;
            for (int i = 0; i < entityCount; i++) _entityMeshes.Add(_entity.GetMetaMesh(i));
            foreach (MetaMesh m in _entityMeshes)
            {
                _entity.RemoveMultiMesh(m);
                _double.AddMultiMesh(m, true);
            }

            // Body, harness, bridle, and the cloth meshes (body, mane): fresh copies on the double, as the game does
            // with MetaMesh.GetCopy. A cloth simulator moved as it is would stay tied to the real skeleton.
            foreach (GameEntity.ComponentType type in new[] { GameEntity.ComponentType.MetaMesh, GameEntity.ComponentType.ClothSimulator })
            {
                int n = _skeleton.GetComponentCount(type);
                var list = new List<GameEntityComponent>();
                for (int i = 0; i < n; i++) list.Add(_skeleton.GetComponentAtIndex(type, i));
                foreach (GameEntityComponent c in list)
                {
                    MetaMesh mm = c.GetFirstMetaMesh()?.CreateCopy();
                    if (mm == null) continue;
                    _skeleton.RemoveComponent(c);
                    _double.AddMultiMeshToSkeleton(mm);
                    _skeletonComponents.Add(c);
                    _skeletonMeshes.Add(mm);
                }
            }

            // Meshes hung on a single bone: same bone on the double.
            int bones = _skeleton.GetBoneCount();
            for (sbyte b = 0; b < bones; b++)
            {
                int bc = _skeleton.GetBoneComponentCount(b);
                var onBone = new List<GameEntityComponent>();
                for (int i = 0; i < bc; i++) onBone.Add(_skeleton.GetBoneComponentAtIndex(b, i));
                foreach (GameEntityComponent c in onBone)
                {
                    MetaMesh mm = c.GetFirstMetaMesh()?.CreateCopy();
                    if (mm == null) continue;
                    _skeleton.RemoveBoneComponent(b, c);
                    _double.AddMultiMeshToSkeletonBone(mm, b);
                    _boneComponents.Add(new KeyValuePair<sbyte, GameEntityComponent>(b, c));
                    _boneMeshes.Add(new KeyValuePair<sbyte, MetaMesh>(b, mm));
                }
            }
            _double.UpdateVisibilityMask();
        }

        private void FindReins()
        {
            for (int c = 0; c < _entity.ChildCount; c++)
            {
                GameEntity ch = _entity.GetChild(c);
                if (ch == null || ch.Name != ReinsRopeEntityName) continue;
                _rope = ch;
                _ropeLocal0 = ch.GetLocalFrame();
                return;
            }
        }

        /// <summary>
        /// Main thread, every frame: copies the real skeleton's pose for the double's callback, makes the engine
        /// evaluate the double (the callback runs during that evaluation), then moves the reins.
        /// </summary>
        public void CopyPose(float dt)
        {
            if (_restored) return;
            DadgHorseNeckMirrorScript s = Script;
            int write = s.Ready == 0 ? 1 : 0;
            MatrixFrame[] frames = s.Frames[write];
            for (int b = 0; b < frames.Length; b++) frames[b] = _skeleton.GetBoneEntitialFrame((sbyte)b);
            s.Ready = write;

            // The engine only skins the meshes of an animated skeleton. The horse has no animation yet when it is
            // built: the double gets one as soon as the horse has one, then the post-integrate callback replaces the
            // animated pose with the real horse's.
            if (_animation == null)
            {
                string anim = _skeleton.GetAnimationAtChannel(0);
                if (!string.IsNullOrEmpty(anim))
                {
                    _animation = anim;
                    _doubleSkeleton.SetAnimationAtChannel(anim, 0, 1f, 0f, 0f);
                }
            }
            MatrixFrame global = _entity.GetGlobalFrame();
            _double.SetGlobalFrame(ref global, false);
            _doubleSkeleton.TickAnimationsAndForceUpdate(Math.Max(dt, 0.001f), global, false);
            FollowReins();
        }

        /// <summary>
        /// The engine holds the reins rope at the real horse's head, whose neck is straight. The whole rope is moved
        /// with the double's head (the bridle then sits right), then a shear that leaves the head untouched brings
        /// the part held by the rider back to the hands.
        /// </summary>
        private void FollowReins()
        {
            if (_rope == null || _headBone < 0) return;
            MatrixFrame realHead = _skeleton.GetBoneEntitialFrame(_headBone);
            MatrixFrame dblHead = _doubleSkeleton.GetBoneEntitialFrame(_headBone);
            MatrixFrame inHead = realHead.TransformToLocal(ref _ropeLocal0);
            MatrixFrame wanted = dblHead.TransformToParent(ref inHead);
            wanted = KeepHandsInPlace(wanted, realHead, dblHead);
            _rope.SetLocalFrame(ref wanted, false);
        }

        private MatrixFrame KeepHandsInPlace(MatrixFrame w, MatrixFrame realHead, MatrixFrame dblHead)
        {
            // Without rider (dismounted, rider killed) the engine leaves the rope where the hands last were.
            Vec3? live = RiderHands();
            if (live != null)
            {
                _lastHands = live.Value;
                _hasLastHands = true;
            }
            else if (!_hasLastHands)
            {
                Skeleton ropeSkel = _rope.Skeleton;
                if (ropeSkel == null || ropeSkel.GetBoneCount() < 3) return w;
                int mid = ropeSkel.GetBoneCount() / 2;
                Vec3 restHands = (ropeSkel.GetBoneEntitialFrame((sbyte)mid).origin
                                  + ropeSkel.GetBoneEntitialFrame((sbyte)(mid - 1)).origin) * 0.5f;
                _lastHands = _ropeLocal0.TransformToParent(ref restHands);
                _hasLastHands = true;
            }
            if (!EnsureBit()) return w;

            Vec3 hands = _lastHands;
            Vec3 inReal = realHead.TransformToLocal(ref hands);
            Vec3 moved = dblHead.TransformToParent(ref inReal); // where the hands end goes with the head
            // Fixed point: the bit. The shear is also zero all along the head (poll to bit), so that the bridle
            // stays where the head puts it.
            Vec3 bit = dblHead.TransformToParent(ref _bitInHead);
            Vec3 axis = bit - dblHead.origin;
            if (axis.Normalize() < 1e-3f) return w;
            Vec3 d = moved - bit;
            Vec3 perp = d - axis * Vec3.DotProduct(d, axis);
            float den = Vec3.DotProduct(perp, d);
            if (den < 1e-4f) return w;
            Vec3 k = hands + GripOffset - moved;
            Vec3 u = perp * (1f / den);
            // S(y) = y + k * ((y - bit) . u)
            Vec3 o = w.origin;
            w.origin = o + k * Vec3.DotProduct(o - bit, u);
            w.rotation.s = w.rotation.s + k * Vec3.DotProduct(w.rotation.s, u);
            w.rotation.f = w.rotation.f + k * Vec3.DotProduct(w.rotation.f, u);
            w.rotation.u = w.rotation.u + k * Vec3.DotProduct(w.rotation.u, u);
            return w;
        }

        /// <summary>Where the rope ends at the bit, in the head's frame (from the rope's rest pose).</summary>
        private bool EnsureBit()
        {
            if (_bitKnown) return true;
            Monster horse = _agent?.Monster;
            Skeleton ropeSkel = _rope?.Skeleton;
            if (horse == null || ropeSkel == null) return false;
            // The monster's rein head indices are bones of the rope's own skeleton (its two ends at the bit).
            sbyte la = horse.ReinHeadLeftAttachmentBoneIndex, ra = horse.ReinHeadRightAttachmentBoneIndex;
            int n = ropeSkel.GetBoneCount();
            if (la < 0 || ra < 0 || la >= n || ra >= n) return false;
            Vec3 bitRope = (ropeSkel.GetBoneEntitialFrame(la).origin + ropeSkel.GetBoneEntitialFrame(ra).origin) * 0.5f;
            // Bone 0 of the rope is the head reference: the bit relative to it is the bit relative to the head.
            MatrixFrame headRef = ropeSkel.GetBoneEntitialFrame(0);
            _bitInHead = headRef.TransformToLocal(ref bitRope);
            _bitKnown = true;
            return true;
        }

        /// <summary>Where the rider holds the reins, in the horse entity's space; null without rider.</summary>
        private Vec3? RiderHands()
        {
            Agent rider = _agent?.RiderAgent;
            if (rider == null || rider.Monster == null || rider.AgentVisuals == null) return null;
            Skeleton rs = rider.AgentVisuals.GetSkeleton();
            if (rs == null) return null;
            // Riders hold the reins in the left hand (the right one carries the weapon, often far from the reins).
            sbyte lh = rider.Monster.ReinLeftHandBoneIndex;
            if (lh < 0) lh = rider.Monster.OffHandItemBoneIndex;
            if (lh < 0) return null;
            MatrixFrame riderGlobal = rider.AgentVisuals.GetEntity().GetGlobalFrame();
            MatrixFrame horseGlobal = _entity.GetGlobalFrame();
            // The engine holds the reins at a point given in the hand bone's frame (monster rein handle position).
            MatrixFrame hand = rs.GetBoneEntitialFrame(lh);
            Vec3 handle = rider.Monster.ReinHandleLeftLocalPosition;
            Vec3 l = hand.TransformToParent(ref handle);
            Vec3 g = riderGlobal.TransformToParent(ref l);
            return horseGlobal.TransformToLocal(ref g);
        }

        /// <summary>Gives everything back to the real horse (death: the ragdoll takes over).</summary>
        public void Restore()
        {
            if (_restored) return;
            _restored = true;
            Script.Active = false;
            try
            {
                if (_rope != null)
                {
                    MatrixFrame f0 = _ropeLocal0;
                    _rope.SetLocalFrame(ref f0, true);
                }
                foreach (MetaMesh m in _entityMeshes)
                {
                    _double.RemoveMultiMesh(m);
                    _entity.AddMultiMesh(m, true);
                }
                foreach (MetaMesh mm in _skeletonMeshes) _double.RemoveMultiMeshFromSkeleton(mm);
                foreach (GameEntityComponent c in _skeletonComponents) _skeleton.AddComponent(c);
                foreach (KeyValuePair<sbyte, MetaMesh> kv in _boneMeshes) _double.RemoveMultiMeshFromSkeletonBone(kv.Value, kv.Key);
                foreach (KeyValuePair<sbyte, GameEntityComponent> kv in _boneComponents) _skeleton.AddComponentToBone(kv.Key, kv.Value);
                _double.Remove(0);
            }
            catch
            {
                // leave as is rather than break the mission
            }
        }
    }
}
