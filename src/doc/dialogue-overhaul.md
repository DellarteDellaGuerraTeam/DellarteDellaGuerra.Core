# DADG campaign dialogue

The campaign dialogue uses short, spoken English, with an English, Scottish, Irish or French background appropriate to the speaker. A backstory should explain what someone did, what happened, and why they want work. Pride, affection, evasiveness and bad judgement belong to particular characters. Avoid giving every character a moral, a threat, or a clever last line.

## Content

The Map module has three string files:

- `ModuleData/strings/dadg_module_strings.xml`: standalone GameText definitions, including culture terminology, recruitment text and the eight `sturgia_10` companion fields needed by older saves.
- `ModuleData/strings/dadg_module_strings.xsl`: replacements and removals for native GameText. Its sections cover terminology, introductions/titles, existing UI/tutorial text, all companion stories (545 fields), and 50 political statements.
- `ModuleData/Languages/std_dadg_module_strings_xml.xml`: one English translation source catalogue, combining the 652 newly authored localization keys with the existing 184 native source entries. Lookup IDs appear in comments beside the translation keys.

The old `module_strings.xsl`, `comment_strings.xsl`, `wanderer_strings.xsl`, `world_lore_strings.xsl` and two separate language catalogues were consolidated. `SubModule.xml` has one GameText registration, `strings/dadg_module_strings`. Bannerlord applies that resource's XSL to the accumulated native strings, then merges its XML definitions. The validator follows that order; applying every XSL after merging every XML would incorrectly remove standalone culture entries.

The native GameText lookup IDs and localization keys remain unchanged by consolidation. For example, `backstory_a.spc_wanderer_empire_0` identifies the story field, while its eight-character `{=...}` key identifies the translation. Companion fields remain grouped by culture and numbered template in spoken order; political lines remain grouped by speaker.

The catalogue's native C# section includes proposed wording for homage, acceptance into service, clerical language, and children's rhymes. **These entries alone do not override English C# literals.** In Bannerlord 1.5.7, `LocalizedTextManager.LoadLanguage` skips the strings section for English, and `MBTextManager.GetLocalizedText` uses the inline English value. This part of the overhaul remains incomplete and must use a supported runtime dialogue mechanism before it can be claimed as active.

## Companion introduction behavior

`DadgWandererDialogueBehavior` adds three higher-priority NPC lines through `CampaignGameStarter.AddDialogLine`. Native NPC selection stops on its first successful line. The custom lines handle the preamble, detailed story and short generic story before vanilla can dereference absent settlement `town_ES4`.

The capital name comes from `town_V6` (London), with a localized London fallback. Missing templates or incomplete story sets get the short employment introduction. Native hiring, fees, relationships, prisoner handling and subsequent dialogue remain in the native behavior. No Harmony patch, reflection, replacement lord-conversation behavior or altered settlement ID is used.

## Existing saves

The feature adds one isolated `IDataStore` record, `DadgPreviouslyMetWandererTemplates`, containing `Dictionary<CharacterObject, CharacterObject>`. Bannerlord 1.5.7 already registers that exact container in `SaveableCampaignTypeDefiner`; no new save type ID is introduced. Native behavior data is retained.

When a save predates this behavior, Bannerlord has no record to load and the new behavior retains its empty initial dictionary. The missing-record test also checks the null-data fallback. There is no conversion of heroes, settlements, equipment, ownership or recruitment state.

The native behavior's private story history is not imported. An existing companion may tell a detailed story again on first use after updating. DADG's own first-template/replacement-template history persists from then on.

This is intended to support existing saves. Actual save compatibility still needs a live load, conversation, separate save and reload check; unit tests do not establish that complete engine round trip.

## Verification

The Release solution build and both focused `DadgWandererDialogueBehaviorTests` passed before consolidation, with module deployment disabled. The consolidated XSL compiles with .NET `XslCompiledTransform`. Before/after comparisons found all 6,372 loaded GameText entries identical without NavalDLC and all 6,693 identical with it, including text, IDs, attributes and tags. Both source catalogues were merged without dropping or changing an entry.

The content validator follows the engine's resource order, checks every companion field and localization key, and catches missing political text:

```powershell
rtk proxy python tools/dialogue/validate_dialogue.py
rtk proxy dotnet test DellarteDellaGuerra.Tests/DellarteDellaGuerra.Tests.csproj --no-restore --filter FullyQualifiedName~DadgWandererDialogueBehaviorTests --configuration Release -p:BuildForWindows=false -p:BuildForWindowsStore=false -v:minimal
```

The content files, including the new English source catalogue, are installed. The normal Release deployment failed because the running game locks `bin/Win64_Shipping_Client/Bannerlord.Cannons.API.dll`. Close the active game before rebuilding to deploy the compiled behavior. No live playtest or real save round trip has been completed for this change.
