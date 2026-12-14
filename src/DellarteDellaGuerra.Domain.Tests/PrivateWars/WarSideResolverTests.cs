using System;
using Bannerlord.PrivateWars.Domain;
using Bannerlord.PrivateWars.Domain.Model;

namespace DellarteDellaGuerra.Domain.Tests.PrivateWars
{
    public class WarSideResolverTests
    {
        [Fact]
        public void ResolveSide_UnrelatedSubtrees_ResolveToTheirPrincipal()
        {
            var war = PrivateWarTestData.War(attacker: "A", defender: "D");
            // A_vassal -> A ; D_vassal -> D ; X is uninvolved.
            var resolver = new WarSideResolver();
            var getSuzerain = Suzerain(("A_vassal", "A"), ("D_vassal", "D"));

            Assert.Equal(WarSide.Attacker, resolver.ResolveSide("A", war, getSuzerain));
            Assert.Equal(WarSide.Attacker, resolver.ResolveSide("A_vassal", war, getSuzerain));
            Assert.Equal(WarSide.Defender, resolver.ResolveSide("D", war, getSuzerain));
            Assert.Equal(WarSide.Defender, resolver.ResolveSide("D_vassal", war, getSuzerain));
            Assert.Null(resolver.ResolveSide("X", war, getSuzerain));
        }

        [Fact]
        public void ResolveSide_AttackerIsDefendersVassal_NearestBelligerentAncestorWins()
        {
            // Hierarchy: A is a vassal of D, and A presses a claim against its own liege D.
            // A's own subtree must follow A (the nearer principal), not D.
            var war = PrivateWarTestData.War(attacker: "A", defender: "D");
            var resolver = new WarSideResolver();
            var getSuzerain = Suzerain(
                ("A", "D"),
                ("A_vassal", "A"),
                ("D_other_vassal", "D"));

            Assert.Equal(WarSide.Attacker, resolver.ResolveSide("A", war, getSuzerain));
            Assert.Equal(WarSide.Attacker, resolver.ResolveSide("A_vassal", war, getSuzerain));
            Assert.Equal(WarSide.Defender, resolver.ResolveSide("D", war, getSuzerain));
            Assert.Equal(WarSide.Defender, resolver.ResolveSide("D_other_vassal", war, getSuzerain));
        }

        [Fact]
        public void ResolveSide_CyclicChain_TerminatesAndReturnsNull()
        {
            var war = PrivateWarTestData.War(attacker: "A", defender: "D");
            var resolver = new WarSideResolver();
            var getSuzerain = Suzerain(("P", "Q"), ("Q", "P")); // neither reaches a principal

            Assert.Null(resolver.ResolveSide("P", war, getSuzerain));
        }

        [Fact]
        public void ResolveSide_DefenderVassalPledgedToAttacker_FightsAgainstItsOwnLiege()
        {
            // V is D's vassal but answered the attacker's call. The hierarchy alone would put V and
            // its own vassal on D's side; the supporter set overrides that for both.
            var war = PrivateWarTestData.War(attacker: "A", defender: "D", attackerSupporters: new[] { "V" });
            var resolver = new WarSideResolver();
            var getSuzerain = Suzerain(("V", "D"), ("V_vassal", "V"), ("D_loyal_vassal", "D"));

            Assert.Equal(WarSide.Attacker, resolver.ResolveSide("V", war, getSuzerain));
            Assert.Equal(WarSide.Attacker, resolver.ResolveSide("V_vassal", war, getSuzerain));
            Assert.Equal(WarSide.Defender, resolver.ResolveSide("D", war, getSuzerain));
            Assert.Equal(WarSide.Defender, resolver.ResolveSide("D_loyal_vassal", war, getSuzerain));
        }

        [Fact]
        public void ResolveSide_UninvolvedClanPledgedToDefender_BringsItsSubtree()
        {
            var war = PrivateWarTestData.War(attacker: "A", defender: "D", defenderSupporters: new[] { "X" });
            var resolver = new WarSideResolver();
            var getSuzerain = Suzerain(("X_vassal", "X"));

            Assert.Equal(WarSide.Defender, resolver.ResolveSide("X", war, getSuzerain));
            Assert.Equal(WarSide.Defender, resolver.ResolveSide("X_vassal", war, getSuzerain));
        }

        [Fact]
        public void ResolveSide_ForeignSupporter_FightsAloneWithoutItsVassals()
        {
            // F rallied to the attacker from another realm; its vassal stays out of the war.
            var war = PrivateWarTestData.War(attacker: "A", defender: "D", attackerSupporters: new[] { "F" })
                with { ForeignSupporters = new[] { "F" } };
            var resolver = new WarSideResolver();
            var getSuzerain = Suzerain(("F_vassal", "F"));

            Assert.Equal(WarSide.Attacker, resolver.ResolveSide("F", war, getSuzerain));
            Assert.Null(resolver.ResolveSide("F_vassal", war, getSuzerain));
        }

        [Fact]
        public void ResolveSide_ForeignSupportersVassal_WalksOnToItsNextBelligerentAncestor()
        {
            // F is foreign and pledged to the defender, but F's own liege is the attacker: F's vassal
            // passes F by and follows the attacker.
            var war = PrivateWarTestData.War(attacker: "A", defender: "D", defenderSupporters: new[] { "F" })
                with { ForeignSupporters = new[] { "F" } };
            var resolver = new WarSideResolver();
            var getSuzerain = Suzerain(("F", "A"), ("F_vassal", "F"));

            Assert.Equal(WarSide.Defender, resolver.ResolveSide("F", war, getSuzerain));
            Assert.Equal(WarSide.Attacker, resolver.ResolveSide("F_vassal", war, getSuzerain));
        }

        [Fact]
        public void ResolveSide_DomesticSupporterBesideAForeignOne_StillBringsItsSubtree()
        {
            var war = PrivateWarTestData.War(attacker: "A", defender: "D", defenderSupporters: new[] { "X", "F" })
                with { ForeignSupporters = new[] { "F" } };
            var resolver = new WarSideResolver();
            var getSuzerain = Suzerain(("X_vassal", "X"), ("F_vassal", "F"));

            Assert.Equal(WarSide.Defender, resolver.ResolveSide("X_vassal", war, getSuzerain));
            Assert.Equal(WarSide.Defender, resolver.ResolveSide("F", war, getSuzerain));
            Assert.Null(resolver.ResolveSide("F_vassal", war, getSuzerain));
        }

        [Fact]
        public void ResolveMembership_Principal_IsItsOwnAnchor()
        {
            var war = PrivateWarTestData.War(attacker: "A", defender: "D");

            var membership = new WarSideResolver().ResolveMembership("D", war, Suzerain());

            Assert.Equal(new SideMembership(WarSide.Defender, SideMembershipReason.Principal, "D"), membership);
        }

        [Fact]
        public void ResolveMembership_Vassal_FollowsTheNearestBelligerentAncestor()
        {
            // A_sub -> A_vassal -> A: the walk stops at the principal two links up.
            var war = PrivateWarTestData.War(attacker: "A", defender: "D");

            var membership = new WarSideResolver().ResolveMembership(
                "A_sub", war, Suzerain(("A_sub", "A_vassal"), ("A_vassal", "A")));

            Assert.Equal(new SideMembership(WarSide.Attacker, SideMembershipReason.Follower, "A"), membership);
        }

        [Fact]
        public void ResolveMembership_VassalOfASupporter_FollowsTheSupporter()
        {
            var war = PrivateWarTestData.War(attacker: "A", defender: "D", attackerSupporters: new[] { "V" });

            var membership = new WarSideResolver().ResolveMembership(
                "V_vassal", war, Suzerain(("V", "D"), ("V_vassal", "V")));

            Assert.Equal(new SideMembership(WarSide.Attacker, SideMembershipReason.Follower, "V"), membership);
        }

        [Fact]
        public void ResolveMembership_Supporters_NameWhetherTheyAreForeign()
        {
            var war = PrivateWarTestData.War(attacker: "A", defender: "D", defenderSupporters: new[] { "X", "F" })
                with { ForeignSupporters = new[] { "F" } };
            var resolver = new WarSideResolver();

            Assert.Equal(SideMembershipReason.Supporter, resolver.ResolveMembership("X", war, Suzerain())?.Reason);
            Assert.Equal(SideMembershipReason.ForeignSupporter, resolver.ResolveMembership("F", war, Suzerain())?.Reason);
        }

        [Fact]
        public void ResolveMembership_UninvolvedClan_IsNull()
        {
            var war = PrivateWarTestData.War(attacker: "A", defender: "D");

            Assert.Null(new WarSideResolver().ResolveMembership("X", war, Suzerain(("X", "Y"))));
        }

        private static Func<string, string?> Suzerain(params (string clan, string suzerain)[] links)
            => new MapSuzerainProvider(links).GetSuzerain;
    }
}
