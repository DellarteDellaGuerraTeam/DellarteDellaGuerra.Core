# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `DellarteDellaGuerra.Integration.Tests` (src/DellarteDellaGuerra.Integration.Tests/Affinities),
# and are not run by a Gherkin runner.
Feature: How the affinities module reads DADG's feudal world
  The affinities module needs to know how England is divided into shires, which shires are
  palatinates or church land, which lords are barons, earls or dukes, which baronies a lord may
  promise out of an enemy's lands, and whom a lord is waging a private war against. DADG's titles
  and private wars answer these questions.

  Rule: The jurisdictions file says how each group of titles is governed

    # test: JurisdictionParserTests.Parse_ReadsEveryField_WhenEntryIsComplete
    Scenario: A fully described entry is read as written
      Given an entry for the region of Durham, church land, with the see "see_durham" named "the Bishop of Durham", and a march
      When the file is read
      Then the entry names that region, church land, that see and that name
      And it is a march

    # test: JurisdictionParserTests.Parse_DefaultsToRoyalAndNoMarch_WhenKindAndMarchAreOmitted
    Scenario: An entry that says nothing more is royal land and not a march
      Given an entry that only names a shire
      When the file is read
      Then the shire is royal land
      And it is not a march
      And it has no see

    # test: JurisdictionParserTests.Parse_ReadsAPalatinate_WhenTheEntrySaysSo
    # test: JurisdictionParserTests.Parse_ReadsNoPalatinate_WhenTheEntryIsSilent
    Scenario Outline: Church land is a palatinate only when the entry says so
      Given an entry for church land <written>
      When the file is read
      Then the entry <is or is not> a palatinate

      Examples:
        | written                  | is or is not |
        | marked palatinate="true" | is           |
        | with no such mark        | is not       |

    # test: JurisdictionParserTests.Parse_KeepsEntriesInOrder_WhenSeveralAreListed
    Scenario: Entries come out in the order they are written
      Given three entries written one after another
      When the file is read
      Then the entries come out in that same order

    # test: JurisdictionParserTests.Parse_Throws_WhenTitleIdIsMissing
    Scenario: An entry that names no group is refused
      Given an entry with no group named
      When the file is read
      Then reading fails

    # test: JurisdictionParserTests.Parse_Throws_WhenKindIsUnknown
    Scenario: An entry with an unknown way of being governed is refused
      Given an entry that says the shire is "Imperial"
      When the file is read
      Then reading fails

    # test: JurisdictionParserTests.Parse_Throws_WhenKindIsANumber
    Scenario: A number is not a way of being governed
      Given an entry whose kind is written as the number 7
      When the file is read
      Then reading fails

    # test: JurisdictionParserTests.Parse_Throws_WhenEcclesiasticalHasNoSeeId
    Scenario: Church land without a bishop's see is refused
      Given an entry for church land that names no see
      When the file is read
      Then reading fails

    # test: JurisdictionParserTests.Parse_Throws_WhenThereIsNoRootElement
    Scenario: An empty file is refused
      Given a file with nothing in it
      When the file is read
      Then reading fails

    # test: JurisdictionParserTests.Parse_Throws_WhenXmlIsMalformed
    Scenario: A garbled file is refused
      Given a file whose text is broken
      When the file is read
      Then reading fails

    # test: JurisdictionParserTests.Parse_ReadsShippedConfiguration_WhenGivenTheRealFile
    Scenario: The file shipped with the mod describes the realm as intended
      Given the jurisdictions file that ships with the mod
      When the file is read
      Then Durham is church land under the Bishop of Durham's see "see_durham"
      And Lancaster and Chester are palatinates
      And the east march and the west march are marches

    # test: JurisdictionParserTests.Parse_ReadsTheChurchLibertiesOfTheShippedConfiguration
    Scenario Outline: The file shipped with the mod names the church liberties
      Given the jurisdictions file that ships with the mod
      When the file is read
      Then the title "<title>" is church land under the see "<see>", named "<name>"
      And it is a liberty, not a palatinate

      Examples:
        | title           | see                 | name                         |
        | county_suffolk  | see_bury_st_edmunds | the Abbot of Bury St Edmunds |
        | county_fife     | see_st_andrews      | the Bishop of St Andrews     |
        | county_hamilton | see_glasgow         | the Bishop of Glasgow        |

    # test: JurisdictionParserTests.Parse_ReadsDurhamAsTheOnePalatinateOfTheShippedConfiguration
    Scenario: The file shipped with the mod has one palatinate of the Church, Durham
      Given the jurisdictions file that ships with the mod
      When the file is read
      Then the region of Durham is the only entry marked a palatinate

  Rule: The jurisdictions file also names the church liberties that are villages with no title

    # test: VillageLibertyParserTests.Parse_ReadsEveryFieldOfAVillageLiberty_WhenTheEntryIsComplete
    Scenario: A fully described village liberty is read as written
      Given a village liberty "liberty_ely" called "Isle of Ely", under the see "see_ely" named "the Bishop of Ely", with the village "village_ely"
      When the file is read
      Then the liberty has that id, that name, that see, that see's name and that one village

    # test: VillageLibertyParserTests.Parse_ReadsSeveralVillages_WhenTheyAreWrittenWithCommasBetweenThem
    Scenario: A village liberty may name several villages, with commas between them
      Given a village liberty whose villages are written "village_a, village_b ,village_c"
      When the file is read
      Then the liberty has the three villages, in that order, with no spaces around their ids

    # test: VillageLibertyParserTests.Parse_NamesAVillageLibertyByItsId_WhenNoNameIsWritten
    Scenario: A village liberty with no name is called by its id
      Given a village liberty with an id, a see and a village, and no name
      When the file is read
      Then the liberty is called by its id
      And its see has no name

    # test: VillageLibertyParserTests.Parse_ReadsNoVillageLiberty_WhenTheFileHasOnlyOrdinaryEntries
    # test: VillageLibertyParserTests.Parse_KeepsTheOrdinaryEntries_WhenAVillageLibertyIsWrittenBesideThem
    Scenario: Ordinary entries and village liberties are read side by side
      Given a file with only ordinary entries
      When the file is read
      Then there is no village liberty and the ordinary entries are read
      And a village liberty written between two ordinary entries leaves both of them as they are

    # test: VillageLibertyParserTests.Parse_Throws_WhenAVillageLibertyHasNoId
    # test: VillageLibertyParserTests.Parse_Throws_WhenAVillageLibertyHasNoSee
    # test: VillageLibertyParserTests.Parse_Throws_WhenAVillageLibertyNamesNoVillage
    Scenario Outline: A village liberty that lacks its id, its see or its villages is refused
      Given a village liberty <written>
      When the file is read
      Then reading fails

      Examples:
        | written                                  |
        | with no id                               |
        | with an empty id                         |
        | with no see                              |
        | with a blank see                         |
        | with no villages                         |
        | with an empty list of villages           |
        | whose villages are only commas and space |

    # test: VillageLibertyParserTests.Parse_Throws_WhenTwoVillageLibertiesNameTheSameVillage
    # test: VillageLibertyParserTests.Parse_Throws_WhenOneVillageLibertyNamesAVillageTwice
    # test: VillageLibertyParserTests.Parse_Throws_WhenTwoVillageLibertiesHaveTheSameId
    Scenario Outline: A village or an id written twice among the village liberties is refused
      Given <what is written twice>
      When the file is read
      Then reading fails

      Examples:
        | what is written twice                          |
        | two village liberties that name one village    |
        | one village liberty that names a village twice |
        | two village liberties with the same id         |

    # test: VillageLibertyParserTests.Parse_ReadsTheVillageLibertiesOfTheShippedConfiguration
    # test: VillageLibertyParserTests.Parse_ReadsSixVillageLiberties_InTheShippedConfiguration
    Scenario Outline: The file shipped with the mod names six village liberties
      Given the jurisdictions file that ships with the mod
      When the file is read
      Then the village liberty "<id>" is called "<name>", under the see "<see>" named "<see name>", with the village "<village>"
      And there are six village liberties in all

      Examples:
        | id                           | name                 | see              | see name                  | village                    |
        | liberty_isle_of_ely          | Isle of Ely          | see_ely          | the Bishop of Ely         | village_Ely_Cathedral      |
        | liberty_hexhamshire          | Hexhamshire          | see_york         | the Archbishop of York    | village_Hexham_Abbey       |
        | liberty_soke_of_peterborough | Soke of Peterborough | see_peterborough | the Abbot of Peterborough | village_Peterborough       |
        | liberty_st_albans            | Liberty of St Albans | see_st_albans    | the Abbot of St Albans    | village_St_Albans          |
        | liberty_islandshire          | Islandshire          | see_durham       | the Bishop of Durham      | village_Lindisfarne_Priory |
        | liberty_regality_of_arbroath | Regality of Arbroath | see_arbroath     | the Abbot of Arbroath     | dadg_sco_arbroath_abbey    |

    # test: VillageLibertyParserTests.Parse_GivesIslandshireTheSeeOfDurham_UnderTheNameThePalatinateGivesIt
    Scenario: Islandshire is under the see of Durham, by the name the palatinate gives it
      Given the jurisdictions file that ships with the mod
      When the file is read
      Then Islandshire has the see id and the see name of the entry for "region_durham"

    # test: VillageLibertyParserTests.TheDeployedCopy_HasTheSameText_AsTheShippedConfiguration
    Scenario: The copy of the file the game reads is the same as the one that is edited
      Given the jurisdictions file under "technical-config" and its copy under "config"
      When the two are compared
      Then they hold the same text

  Rule: Every seated title belongs to a shire drawn from the title tree

    # test: ShireLayoutTests.Execute_PutsSeatedTitleInNearestSeatlessGroup_WhenGroupsStackAbove
    Scenario: A county belongs to the nearest group above it that has no seat
      Given a region, a shire group below it, and a seated county in that shire group
      When the shires are drawn
      Then the county is in the shire group, not in the region

    # test: ShireLayoutTests.Execute_TakesTheRegionAsShire_WhenSeatedTitleSitsDirectlyUnderIt
    Scenario: A county straight under a region makes the region its shire
      Given a region with a seated county directly below it and no shire group between
      When the shires are drawn
      Then the region is the shire

    # test: ShireLayoutTests.Execute_SkipsSeatedParent_WhenBaronyLiesUnderASeatedCounty
    Scenario: A barony under a seated county shares the county's shire
      Given a shire group, a seated county in it and a seated barony under that county
      When the shires are drawn
      Then the shire holds both the barony and the county
      And the seated county is not itself taken for the shire

    # test: ShireLayoutTests.Execute_MakesSeatedRootItsOwnShire_WhenNothingLiesAboveIt
    Scenario: A seated county with nothing above it is a shire by itself
      Given a seated county that has no group above it
      When the shires are drawn
      Then the county is its own shire

    # test: ShireLayoutTests.Execute_TreatsGroupAsSeatless_WhenItIsAbsentFromTheTitleRepository
    Scenario: A group that is not a real title counts as having no seat
      Given a seated county whose parent group is not among the titles
      When the shires are drawn
      Then that group is the county's shire

    # test: ShireLayoutTests.Execute_OrdersShiresAndTitlesByOrdinalId_WhenInsertedOutOfOrder
    Scenario: Shires and the titles in them come out in alphabetical order of their ids
      Given two shires and several seated titles added in a jumbled order
      When the shires are drawn
      Then the shires are listed in order of their ids
      And the titles within a shire are listed in order of their ids

    # test: ShireLayoutTests.Execute_NamesShireFromFeudalStructure_WhenItKnowsTheName
    Scenario: A shire is called by its name
      Given a shire whose name is "Kent"
      When the shires are drawn
      Then the shire is called "Kent"

    # test: ShireLayoutTests.Execute_NamesShireByItsId_WhenFeudalStructureHasNoName
    Scenario: A shire with no known name is called by its id
      Given a shire with no known name
      When the shires are drawn
      Then the shire is called by its id

  Rule: A shire is governed by the nearest configured jurisdiction above it

    # test: ShireLayoutTests.Execute_IsRoyalAndNoMarch_WhenNothingIsConfigured
    Scenario: A shire nobody configured is royal land and not a march
      Given a shire with no jurisdiction configured anywhere above it
      When the shires are drawn
      Then the shire is royal land
      And it is not a march
      And it has no see

    # test: ShireLayoutTests.Execute_UsesJurisdictionOfTheShire_WhenConfiguredOnTheShireItself
    Scenario: A shire configured as a palatinate is a palatinate
      Given a shire configured as a palatinate
      When the shires are drawn
      Then the shire is a palatinate

    # test: ShireLayoutTests.Execute_InheritsJurisdiction_WhenConfiguredOnARegionTwoLevelsUp
    Scenario: A shire takes on the jurisdiction of a region two levels above it
      Given a region configured as a palatinate with two groups between it and a seated county
      When the shires are drawn
      Then the shire is a palatinate

    # test: ShireLayoutTests.Execute_PrefersTheNearestNonRoyalJurisdiction_WhenSeveralAreConfigured
    Scenario: The nearer jurisdiction wins over a farther one
      Given a region configured as a palatinate and a shire inside it configured as church land under the Bishop of Durham
      When the shires are drawn
      Then the shire is church land under the see "see_durham"

    # test: ShireLayoutTests.Execute_InheritsMarchFromAnyAncestor_WhenTheKindComesFromElsewhere
    Scenario: A shire in a march is a march even when it is governed some other way
      Given a region that is a march and a shire inside it configured as a palatinate
      When the shires are drawn
      Then the shire is a palatinate
      And the shire is a march

    # test: ShireLayoutTests.Execute_CarriesSeeIdAndName_WhenShireIsEcclesiastical
    Scenario: Church land keeps its bishop's see and name
      Given a region configured as church land under the see "see_durham" named "the Bishop of Durham"
      When the shires are drawn
      Then the shire carries that see and that name

    # test: ShireLayoutTests.Execute_Terminates_WhenTheParentChainIsCyclic
    Scenario: A title tree that loops back on itself is still drawn
      Given two groups that are each other's parent and a seated county below them
      When the shires are drawn
      Then drawing finishes
      And the county has a shire

  Rule: A seated title with a jurisdiction of its own is a liberty, carved out of its shire

    # test: ShireLayoutTests.Execute_CarvesASeatedTitleOutOfItsShire_WhenItHasAJurisdictionOfItsOwn
    Scenario: A county configured as church land is a shire by itself
      Given a shire group with a seated county "Liberty of St Edmund" and a seated barony
      And the county configured as church land under the see "see_bury"
      When the shires are drawn
      Then the county is a shire of its own, called "Liberty of St Edmund", holding that one title
      And it is church land under the see "see_bury"

    # test: ShireLayoutTests.Execute_LeavesTheRestOfTheShireAsItWas_WhenALibertyIsCarvedOutOfIt
    Scenario: The rest of the shire stays as it was
      Given a shire group with a seated county configured as church land and a seated barony
      When the shires are drawn
      Then the shire group still holds the barony, is royal land and has no see

    # test: ShireLayoutTests.Execute_KeepsALibertyInTheMarchAboveIt_WhenItsRegionIsAMarch
    Scenario: A liberty in a march is still a march
      Given a region that is a march and a seated county below it configured as church land
      When the shires are drawn
      Then the county is a shire of its own, church land, and a march

    # test: ShireLayoutTests.Execute_LeavesASeatedTitleUnderALibertyInTheShireAround_WhenOnlyTheTitleAboveItIsCarvedOut
    Scenario: A barony under a carved county stays in the shire around it
      Given a shire group, a seated county in it configured as church land, and a seated barony under that county
      When the shires are drawn
      Then the liberty holds the county alone
      And the barony is in the shire group, which is royal land

    # test: ShireLayoutTests.Execute_MarksTheShireAPalatinate_WhenItsEcclesiasticalJurisdictionIsOne
    Scenario: Church land marked a palatinate is drawn as one
      Given a region configured as church land under the Bishop of Durham and marked a palatinate
      When the shires are drawn
      Then the shire is a palatinate of the Church

    # test: ShireLayoutTests.Execute_LeavesALibertyNoPalatinate_WhenItIsCarvedOutOfOne
    Scenario: A liberty carved out of a palatinate is not itself a palatinate
      Given a region marked a palatinate of the Church and a seated county in it with church land of its own, unmarked
      When the shires are drawn
      Then the region is a palatinate and the county's liberty is not

  Rule: A village liberty is a church shire of its own, made of its villages and of no title

    # test: VillageLibertyLayoutTests.Execute_DrawsAVillageLibertyAsAChurchShireOfItsOwn_WhenOneIsConfigured
    # test: VillageLibertyLayoutTests.Execute_GivesAVillageLibertyNoTitle_WhenItIsDrawn
    Scenario: A village liberty is drawn as church land under its see
      Given a shire drawn from titles
      And a village liberty "Isle of Ely" under the see "see_ely", with two villages
      When the shires are drawn
      Then the liberty is a shire of its own, called "Isle of Ely", church land under the see "see_ely"
      And it names its two villages and holds no title

    # test: VillageLibertyLayoutTests.Execute_MakesAVillageLibertyNeitherAMarchNorAPalatinate_WhenItIsDrawn
    Scenario: A village liberty is neither a march nor a palatinate
      Given a shire that is a march and a village liberty
      When the shires are drawn
      Then the liberty is not a march and not a palatinate

    # test: VillageLibertyLayoutTests.Execute_LeavesTheShiresDrawnFromTitlesAsTheyWere_WhenAVillageLibertyIsConfigured
    Scenario: The shires drawn from titles stay as they were
      Given a shire group with a seated county carved out as church land and a seated barony
      And a village liberty
      When the shires are drawn
      Then the carved county is still a liberty of its own under its own see, holding that one title
      And the shire group still holds the barony and is royal land
      And neither names a village

    # test: VillageLibertyLayoutTests.Execute_ListsAVillageLibertyAmongTheShiresInOrderOfTheirIds_WhenItIsDrawn
    Scenario: Village liberties are listed among the shires in order of their ids
      Given a shire drawn from titles and two village liberties
      When the shires are drawn
      Then all three come out in alphabetical order of their ids

    # test: VillageLibertyLayoutTests.Execute_DrawsNoVillageLiberty_WhenNoTitleIsDrawnYet
    Scenario: No village liberty is drawn before the titles are
      Given a village liberty and no title at all
      When the shires are drawn
      Then nothing is drawn

    # test: VillageLibertyLayoutTests.Execute_LeavesOutAVillageLiberty_WhenATitleAlreadyHasItsId
    # test: VillageLibertyLayoutTests.Execute_LeavesOutAVillageLiberty_WhenAGroupOfTitlesAlreadyHasItsId
    # test: VillageLibertyLayoutTests.RefusedLibertyIds_NamesTheVillageLiberty_WhenATitleAlreadyHasItsId
    # test: VillageLibertyLayoutTests.RefusedLibertyIds_IsEmpty_WhenNoVillageLibertySharesATitleId
    Scenario: A village liberty whose id is already the id of a title is refused
      Given a village liberty with the id of a seated county, or of a group of titles
      When the shires are drawn
      Then the liberty is not drawn and the shires drawn from titles are as they were
      And the liberty is named among the refused, where a liberty with an id of its own is not

  Rule: A village a liberty has claimed is in no other shire

    # test: VillageClaimsTests.Unclaimed_LeavesOutTheVillageALibertyNames_WhenItIsBoundToASeat
    # test: VillageClaimsTests.Unclaimed_LeavesOutEveryVillageOfEveryLiberty_WhenSeveralAreDrawn
    Scenario: The seat a claimed village is bound to does not bring it into its own shire
      Given a town with three bound villages, one of which a village liberty names
      When the town's villages are taken into its shire
      Then only the other two are taken
      And with several liberties drawn, every village any of them names is left out

    # test: VillageClaimsTests.Unclaimed_KeepsEveryVillageInTheOrderGiven_WhenNoLibertyIsDrawn
    # test: VillageClaimsTests.Unclaimed_IsEmpty_WhenEveryBoundVillageIsClaimed
    Scenario: Villages no liberty names stay with their seat
      Given no village liberty is drawn
      When a seat's villages are taken into its shire
      Then all of them are taken, in the order given
      And a seat whose only village a liberty names brings none

    # test: VillageClaimsTests.Unclaimed_KeepsTheVillageInItsOldShire_WhenItsLibertyIsRefusedForSharingATitleId
    Scenario: The village of a refused liberty stays in its old shire
      Given a village liberty that is refused because a title has its id
      When the villages of the seat its village is bound to are taken into the seat's shire
      Then the village is taken with the others

  Rule: A carved liberty gives the lay villages it names back to the shire it was carved out of

    # test: LayVillagesParserTests.Parse_ReadsTheLayVillageOfAnEntry_WhenItNamesOne
    # test: LayVillagesParserTests.Parse_ReadsSeveralLayVillages_WhenTheyAreWrittenWithCommasBetweenThem
    # test: LayVillagesParserTests.Parse_KeepsTheRestOfTheEntry_WhenItNamesLayVillages
    Scenario: An entry may name lay villages, with commas between them
      Given an entry for the county of Fife, church land, whose lay villages are written "village_cupar , village_dirleton,village_leuchars"
      When the file is read
      Then the entry has the three lay villages, in that order, with no spaces around their ids
      And its title, its see and its see's name are read as before

    # test: LayVillagesParserTests.Parse_ReadsNoLayVillage_WhenTheEntryNamesNone
    Scenario Outline: An entry that names no lay village has none
      Given an entry <written>
      When the file is read
      Then the entry has no lay village

      Examples:
        | written                                       |
        | with no lay villages written                  |
        | with an empty list of lay villages            |
        | whose lay villages are only a comma and space |

    # test: LayVillagesParserTests.Parse_Throws_WhenALayVillageIsAlsoTheVillageOfAVillageLiberty
    # test: LayVillagesParserTests.Parse_Throws_WhenTwoEntriesNameTheSameLayVillage
    # test: LayVillagesParserTests.Parse_Throws_WhenOneEntryNamesALayVillageTwice
    Scenario Outline: A lay village written twice is refused
      Given <what is written twice>
      When the file is read
      Then reading fails

      Examples:
        | what is written twice                                       |
        | a lay village that is also the village of a village liberty |
        | two entries that name the same lay village                  |
        | one entry that names a lay village twice                    |

    # test: LayVillagesLayoutTests.Execute_GivesTheLayVillagesToTheShireAround_WhenACarvedLibertyNamesThem
    # test: LayVillagesLayoutTests.Execute_LeavesTheLayVillagesOutOfTheLiberty_WhenItNamesThem
    # test: LayVillagesLayoutTests.Execute_KeepsTheShireAroundAsItIsGoverned_WhenItTakesLayVillagesBack
    Scenario: The lay villages of a carved liberty belong to the shire around it
      Given a shire group with a seated county carved out as church land and a seated barony
      And the county's entry names two lay villages
      When the shires are drawn
      Then the shire group names those two villages beside its barony
      And it is still royal land with no see
      And the liberty names no village, and is still church land holding that one title

    # test: LayVillagesLayoutTests.Execute_LeavesOtherCarvedLibertiesAsTheyWere_WhenOneGivesVillagesBack
    # test: LayVillagesLayoutTests.Execute_NamesNoVillage_WhenTheCarvedLibertyHasNoLayVillages
    Scenario: A carved liberty that names no lay village is drawn as before
      Given two carved liberties, of which only one names a lay village
      When the shires are drawn
      Then the other liberty and the shire around it name no village and hold the titles they held
      And with no lay village named anywhere, no shire names a village

    # test: LayVillagesLayoutTests.Execute_DrawsTheShireAround_WhenTheLayVillagesAreAllItHasLeft
    Scenario: A shire left with nothing but lay villages is still drawn
      Given a shire group whose only seated title is carved out and names a lay village
      When the shires are drawn
      Then the shire group is drawn with no title and that one village, as royal land

    # test: LayVillagesLayoutTests.Execute_GivesNoVillageBack_WhenTheEntryNamesAGroupOfTitles
    # test: LayVillagesLayoutTests.Execute_GivesNoVillageBack_WhenTheSeatedTitleHasNoShireAroundIt
    # test: LayVillagesLayoutTests.UnableToGiveBackTitleIds_NamesTheEntry_WhenItIsNotASeatedTitleInAShire
    # test: LayVillagesLayoutTests.UnableToGiveBackTitleIds_IsEmpty_WhenTheEntryIsACarvedLiberty
    Scenario: Lay villages on an entry that is not a carved liberty are ignored
      Given lay villages written on a group of titles, on a title that does not exist, or on a seated title with no group above it
      When the shires are drawn
      Then no shire names a village
      And the entry is named among those unable to give villages back, where a carved liberty is not

    # test: LayVillagesLayoutTests.Execute_DrawsNothing_WhenNoTitleIsDrawnYetAndAnEntryNamesLayVillages
    Scenario: Lay villages draw nothing before the titles are
      Given an entry that names a lay village and no title at all
      When the shires are drawn
      Then nothing is drawn

    # test: LayVillagesLayoutTests.SeatGivingBack_IsTheSeatOfTheCarvedTitle_ForAVillageItGivesBack
    # test: LayVillagesLayoutTests.SeatGivingBack_IsNull_ForAVillageNoCarvedLibertyGivesBack
    Scenario: A lay village is given back only by the seat of its liberty
      Given a carved liberty that names a lay village
      When the seat that gives the village back is asked for
      Then it is the seat of the carved title
      And the village of a village liberty, or a village nobody names, has no such seat

    # test: VillageClaimsTests.Unclaimed_LeavesOutTheVillageACarvedLibertyGivesBack_WhenItIsBoundToTheLibertySeat
    Scenario: The liberty's seat does not bring a village it gives back into the liberty
      Given a carved liberty whose seat has two bound villages, one of them named as a lay village
      When the seat's villages are taken into the liberty
      Then only the other village is taken

  Rule: The village liberties shipped with the mod fit the titles and the map shipped with it

    # test: LayVillagesParserTests.Parse_ReadsCuparAndDirletonAsTheLayVillagesOfStAndrews_InTheShippedConfiguration
    # test: LayVillagesParserTests.Parse_GivesNoOtherEntryLayVillages_InTheShippedConfiguration
    Scenario: The file shipped with the mod gives Cupar and Dirleton back to Fife
      Given the jurisdictions file that ships with the mod
      When the file is read
      Then the entry for "county_fife" names the lay villages "dadg_sco_cupar_village" and "dadg_sco_dirleton_castle"
      And no other entry names a lay village

    # test: ShippedLibertiesTests.Execute_GivesCuparAndDirletonBackToTheSheriffdomOfFife_OverTheShippedTitles
    # test: ShippedLibertiesTests.UnableToGiveBackTitleIds_IsEmpty_OverTheShippedTitles
    # test: ShippedLibertiesTests.OnlyTheSheriffdomOfFife_TakesVillagesBack_OverTheShippedTitles
    Scenario: Cupar and Dirleton are drawn in the Sheriffdom of Fife over the shipped titles
      Given the jurisdictions file and the titles file that ship with the mod
      When the shires are drawn
      Then "shire_fife" names the two villages, and is royal land with no see
      And "county_fife" names no village
      And no entry is unable to give its villages back, and no other shire drawn from titles names a village

    # test: ShippedLibertiesTests.EveryShippedLayVillage_IsAVillageOfTheMap_BoundToTheSeatOfItsLiberty
    Scenario: The shipped lay villages are villages of the map, bound to St Andrews
      Given the jurisdictions file that ships with the mod and the settlements of the map module
      When each lay village is looked up on the map
      Then there are two, each a village bound to "dadg_sco_st_andrews_town", the seat of the liberty that gives it back

    # test: ShippedLibertiesTests.Execute_DrawsEachShippedVillageLibertyAsAChurchShire_OverTheShippedTitles
    Scenario Outline: Each shipped village liberty is drawn over the shipped titles
      Given the jurisdictions file and the titles file that ship with the mod
      When the shires are drawn
      Then "<id>" is a shire called "<name>", church land under the see "<see>", made of the village "<village>"
      And it holds no title and is not a palatinate

      Examples:
        | id                           | name                 | see              | village                    |
        | liberty_isle_of_ely          | Isle of Ely          | see_ely          | village_Ely_Cathedral      |
        | liberty_hexhamshire          | Hexhamshire          | see_york         | village_Hexham_Abbey       |
        | liberty_soke_of_peterborough | Soke of Peterborough | see_peterborough | village_Peterborough       |
        | liberty_st_albans            | Liberty of St Albans | see_st_albans    | village_St_Albans          |
        | liberty_islandshire          | Islandshire          | see_durham       | village_Lindisfarne_Priory |
        | liberty_regality_of_arbroath | Regality of Arbroath | see_arbroath     | dadg_sco_arbroath_abbey    |

    # test: ShippedLibertiesTests.RefusedLibertyIds_IsEmpty_OverTheShippedTitles
    # test: ShippedLibertiesTests.Execute_DrawsEveryShireIdOnce_OverTheShippedTitles
    Scenario: No shipped village liberty shares an id with a title
      Given the jurisdictions file and the titles file that ship with the mod
      When the shires are drawn
      Then no village liberty is refused
      And every shire id is drawn once

    # test: ShippedLibertiesTests.Execute_KeepsTheChurchLandDrawnFromTitles_BesideTheVillageLiberties
    Scenario Outline: The church land drawn from titles stands beside the village liberties
      Given the jurisdictions file and the titles file that ship with the mod
      When the shires are drawn
      Then "<shire>" is still church land under the see "<see>", holds titles and names no village

      Examples:
        | shire           | see                 |
        | county_suffolk  | see_bury_st_edmunds |
        | county_fife     | see_st_andrews      |
        | county_hamilton | see_glasgow         |
        | region_durham   | see_durham          |

    # test: ShippedLibertiesTests.EveryShippedJurisdiction_NamesATitleOfTheShippedTitles
    Scenario: Every ordinary entry of the shipped file names a title that exists
      Given the jurisdictions file and the titles file that ship with the mod
      When each ordinary entry is looked up among the titles
      Then every one of them is found

    # test: ShippedLibertiesTests.NoShippedVillageLiberty_NamesTheSeatOfATitle
    Scenario: No shipped village liberty names the seat of a title
      Given the jurisdictions file and the titles file that ship with the mod
      When each village of a village liberty is looked up among the seats of the titles
      Then none of them is a seat

    # test: ShippedLibertiesTests.EveryShippedVillageLiberty_NamesVillagesOfTheMap
    Scenario: Every village of a shipped village liberty is a village of the map
      Given the jurisdictions file that ships with the mod and the settlements of the map module
      When each village of a village liberty is looked up on the map
      Then every one of them is a settlement there, and a village

    # test: ShippedLibertiesTests.IslandshireAndArbroath_TakeTheirVillageFromALaySeatOfALayShire
    Scenario Outline: Islandshire and Arbroath take their village from a lay seat of a lay shire
      Given the jurisdictions file and the titles file that ship with the mod, and the settlements of the map module
      When the village of "<liberty>" is looked up on the map
      Then it is bound to "<seat>"
      And the shire of that seat is "<lay shire>", which stays a royal shire

      Examples:
        | liberty                      | seat                 | lay shire                |
        | liberty_islandshire          | dadg_Bamburgh_castle | shire_northumberland     |
        | liberty_regality_of_arbroath | dadg_sco_dundee_town | region_fife_gowrie_angus |

  Rule: A house's peerage is the rank of the highest title it holds

    # test: DadgPeerageTests.PeerageOf_ReturnsNull_WhenClanHoldsNoTitle
    Scenario: A house with no title has no peerage
      Given a house that holds no title
      When its peerage is asked for
      Then it has none

    # test: DadgPeerageTests.PeerageOf_MapsTheTitleRank_WhenClanHoldsOneTitle
    Scenario Outline: A single title gives the matching dignity
      Given a house whose only title is of the rank <rank>
      When its peerage is asked for
      Then its dignity is <dignity>

      Examples:
        | rank    | dignity |
        | Baron   | Baron   |
        | Earl    | Earl    |
        | Duke    | Duke    |
        | King    | King    |
        | Emperor | King    |

    # test: DadgPeerageTests.PeerageOf_UsesTheHighestTitle_WhenClanHoldsSeveral
    Scenario: The highest of several titles counts
      Given a house holding a barony, a dukedom and an earldom
      When its peerage is asked for
      Then its dignity is that of a duke

  Rule: A house with no title and no town or castle opens the campaign as an esquire's house

    # test: DadgLesserGentryTests.GetEsquireHouses_ListsAHouse_WhenItHoldsNoTitleAndNoTownOrCastle
    Scenario: A landless house without a title is of the lesser gentry
      Given a house of a realm that holds no title and no town or castle
      When DADG names its lesser gentry
      Then the house is named

    # test: DadgLesserGentryTests.GetEsquireHouses_LeavesOutAHouse_WhenItHoldsATitle
    Scenario: A titled house is not of the lesser gentry
      Given a house that holds a barony and no town or castle
      When DADG names its lesser gentry
      Then the house is not named

    # test: DadgLesserGentryTests.GetEsquireHouses_LeavesOutAHouse_WhenItHoldsATownOrCastle
    Scenario Outline: A house with a town or castle is not of the lesser gentry
      Given a house without a title that holds <seats> towns or castles
      When DADG names its lesser gentry
      Then the house is not named

      Examples:
        | seats |
        | 1     |
        | 3     |

    # test: DadgLesserGentryTests.GetEsquireHouses_ListsOnlyTheLesserHouses_WhenTheRealmsHaveBothKinds
    Scenario: Only the landless untitled houses are named among many
      Given a king's house, an earl's house and two houses with no title and no town or castle
      When DADG names its lesser gentry
      Then only the two landless untitled houses are named

    # test: DadgLesserGentryTests.GetEsquireHouses_IsEmpty_WhenTheCampaignKnowsNoHouses
    Scenario: Without houses there is no lesser gentry
      Given a campaign that knows no houses
      When DADG names its lesser gentry
      Then nobody is named

  Rule: A lord may promise a lesser barony out of his enemy's lands

    # test: PromisableBaroniesTests.Find_PicksABaronyOfTheEnemy_WhenHeHoldsALesserOne
    Scenario: A lesser barony of the enemy can be promised
      Given an enemy who holds an earldom and a barony
      When a barony is looked for to promise
      Then the barony is chosen

    # test: PromisableBaroniesTests.Find_NeverPicksThePrimaryTitle_WhenAllHeHoldsAreBaronies
    Scenario: The title the enemy is known by is never promised
      Given an enemy who holds two baronies, one held for longer than the other
      When a barony is looked for to promise
      Then the one held for longer, which the enemy is known by, is spared
      And the other is chosen

    # test: PromisableBaroniesTests.Find_SparesTheLowestIdAsPrimary_WhenBaroniesWereTakenTheSameDay
    Scenario: Of two baronies taken the same day, the first by id is the one he is known by
      Given an enemy who took two baronies on the same day
      When a barony is looked for to promise
      Then the one that comes first by id is spared
      And the other is chosen

    # test: PromisableBaroniesTests.Find_NeverPicksATitleAboveBaron_WhenOnlyGreaterOnesAreLeft
    Scenario: Dukedoms and earldoms are never promised
      Given an enemy who holds only a dukedom and an earldom
      When a barony is looked for to promise
      Then nothing is chosen

    # test: PromisableBaroniesTests.Find_NeverPicksASeatlessTitle_WhenABaronyHasNoSeat
    Scenario: A barony without a seat is never promised
      Given an enemy who holds an earldom and a barony that has no seat
      When a barony is looked for to promise
      Then nothing is chosen

    # test: PromisableBaroniesTests.Find_SkipsABaronyThePatronClaims_WhenAnotherIsAvailable
    Scenario: A barony the lord claims for himself is not promised away
      Given an enemy with an earldom and two baronies, and the lord claims the first barony
      When a barony is looked for to promise
      Then the barony the lord does not claim is chosen

    # test: PromisableBaroniesTests.Find_PicksTheLowestId_WhenSeveralBaroniesQualify
    Scenario: Of several suitable baronies the first by id is chosen
      Given an enemy with an earldom and three suitable baronies
      When a barony is looked for to promise
      Then the one that comes first by id is chosen

    # test: PromisableBaroniesTests.Find_ReturnsNull_WhenTheEnemyHasOnlyHisPrimaryTitle
    Scenario: An enemy with a single barony has nothing to promise
      Given an enemy whose only title is one barony
      When a barony is looked for to promise
      Then nothing is chosen

    # test: PromisableBaroniesTests.Find_ReturnsNull_WhenTheEnemyHoldsNoTitle
    Scenario: An enemy with no title has nothing to promise
      Given an enemy who holds no title
      When a barony is looked for to promise
      Then nothing is chosen

  Rule: A promised barony is named and a broken promise leaves a claim

    # test: DadgBaroniesTests.NameOf_ReturnsTheTitleName_WhenTheTitleIsKnown
    Scenario: A known barony is called by its name
      Given the barony "Barony of Dover"
      When its name is asked for
      Then the answer is "Barony of Dover"

    # test: DadgBaroniesTests.NameOf_ReturnsNull_WhenTheTitleIsUnknown
    Scenario: An unknown barony has no name
      Given a barony that does not exist
      When its name is asked for
      Then there is no answer

    # test: DadgBaroniesTests.FindPromisable_ReturnsTheFindersChoice_WhenAskedForABarony
    Scenario: Looking for a promisable barony gives the barony chosen from the enemy's lands
      Given an enemy who holds an earldom and a barony
      When a barony to promise is looked for on the lord's behalf
      Then the enemy's barony is offered

    # test: DadgBaroniesTests.GrantPromiseClaim_AddsOneStrongPromiseClaim_WhenAPromiseIsBroken
    Scenario: A broken promise leaves the follower one strong claim
      Given a lord who promised a barony to a follower and did not keep the promise
      When the broken promise is settled
      Then exactly one claim is added
      And it is a strong claim on that barony, born of the promise
      And it belongs to the follower and his house

  Rule: A lord's private wars are the active ones he leads a side of

    # test: DadgFeudsTests.FeudsOf_IsEmpty_WhenTheClanIsAtPeace
    Scenario: A house at peace has no private war
      Given a house with no private war
      When its private wars are asked for
      Then there are none

    # test: DadgFeudsTests.FeudsOf_NamesTheDefenderAsEnemy_WhenTheClanAttacks
    Scenario: A house that attacks fights the defender
      Given an active private war the house started against another house
      When its private wars are asked for
      Then the war is found
      And the other house is the enemy

    # test: DadgFeudsTests.FeudsOf_NamesTheAttackerAsEnemy_WhenTheClanDefends
    Scenario: A house that is attacked fights the attacker
      Given an active private war another house started against the house
      When its private wars are asked for
      Then the attacker is the enemy

    # test: DadgFeudsTests.FeudsOf_IgnoresTheWar_WhenItIsConcluded
    Scenario: A finished private war does not count
      Given a private war that has concluded
      When the house's private wars are asked for
      Then there are none

    # test: DadgFeudsTests.FeudsOf_IgnoresTheWar_WhenTheClanIsOnlyASupporter
    Scenario: Helping in someone else's private war does not make it the house's own
      Given an active private war between two other houses that the house merely supports
      When its private wars are asked for
      Then there are none

    # test: DadgFeudsTests.FeudsOf_ListsEveryActiveWar_LowestWarIdFirst
    Scenario: With several wars every one is reported, the first by id first
      Given a house leading three active private wars
      When its private wars are asked for
      Then all three are reported, in the order of their ids
      And each names the house on the other side of it as the enemy

  Rule: A title is given one jurisdiction, and a blank title is no title

    # test: JurisdictionParserTests.Parse_Throws_WhenTitleIdIsBlank
    Scenario Outline: A blank titleId counts as missing
      Given a jurisdiction whose titleId is written as <titleId>
      When the configuration is read
      Then it is refused, and every shire falls back to royal with a line in the log

      Examples:
        | titleId          |
        | the empty text   |
        | two blank spaces |

    # test: JurisdictionParserTests.Parse_Throws_WhenTwoJurisdictionsHaveTheSameTitleId
    Scenario: A titleId written twice is refused
      Given two jurisdictions that both name the title "a"
      When the configuration is read
      Then it is refused, as a village named twice is

    # test: DadgShireAuthorityTests.IsAuthoritative_IsTrue_WhenTheJurisdictionsAreAsTheFileHasThem
    Scenario: Shires drawn from the file as written are all the map yields
      Given a jurisdictions file that was read
      Then DADG's shires say that they are all the map yields

    # test: DadgShireAuthorityTests.IsAuthoritative_IsFalse_WhenNothingStandsInForAFileThatCouldNotBeRead
    Scenario: Shires drawn without the file are not vouched for
      Given a jurisdictions file that could not be read, so that every shire is royal
      Then DADG's shires say that they are not all the map yields, and no office is withdrawn for being missing

    # test: JurisdictionParserTests.Parse_GivesAConfigurationTheShiresAreDrawnFrom_WhenEveryTitleIdIsWrittenOnce
    Scenario: A configuration that is read can always be drawn from
      Given jurisdictions that each name a different title
      When the configuration is read and the shire layout is built from it
      Then the layout is built without failing
