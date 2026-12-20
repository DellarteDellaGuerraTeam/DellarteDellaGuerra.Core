# Affinities in the living world: what the map shows of them.
#
# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `Bannerlord.Affinities.Tests` (src/submodules/Affinities, folder Seen), and are not run by a
# Gherkin runner. The hovers, the encyclopedia rows and the settlement menu themselves can only be
# seen in a live game; the tests pin the facts read and the words written, which the UI only places.
#
# Vocabulary: a "house" is a clan; a "patron" is the house, or the bishop's see, in whose gift an
# office lies; "the player's circle" is his lord, his retainers and the houses of his lord's livery.

Feature: Seen on the map

  # ---------------------------------------------------------------------------------------------
  # Hovering a lord's party
  # ---------------------------------------------------------------------------------------------

  Rule: A lord's party shows whose badge he wears, his greatest office and how he stands to the player

    # test: HouseSeenReaderTests.Read_NamesTheLordWhoseLiveryTheHouseWears
    # test: PartyLinesWordsTests.Lines_TellWhoseBadgeTheLordWears
    Scenario: A lord of another's livery shows whose badge he wears
      Given Beaumont wears the livery of Warwick
      When I hover over Beaumont's party on the map
      Then under the game's own lines it reads "Livery: wears the badge of Warwick"

    # test: HouseSeenReaderTests.Read_NamesEveryHouseTheLordRetains
    # test: PartyLinesWordsTests.Lines_CountTheHousesALordOfNoLiveryRetains
    Scenario: A lord of no livery shows how many houses he retains
      Given Warwick wears nobody's livery and retains three houses
      When I hover over Warwick's party
      Then it reads "Livery: retains 3 houses"

    # test: HouseSeenReaderTests.Read_ListsTheOfficesGreatestFirst_ByTheirFee
    # test: PartyLinesWordsTests.Lines_NameTheGreatestOffice_AndCountTheRest
    Scenario: The greatest office is named and the others counted
      Given Beaumont is Sheriff of Warwickshire and Constable of Kenilworth
      When I hover over Beaumont's party
      Then it reads "Office: Sheriff of Warwickshire +1 more"

    # test: HouseSeenReaderTests.Read_CallsThePlayersLordYourLord
    # test: HouseSeenReaderTests.Read_CallsAHouseThePlayerRetainsYourRetainer
    # test: HouseSeenReaderTests.Read_CallsAHouseOfTheSameLordOfYourAffinity
    # test: HouseSeenReaderTests.Read_FindsNoBond_WhenNeitherHouseWearsALivery
    # test: HouseSeenReaderTests.Read_KnowsThePlayersOwnHouse
    # test: PartyLinesWordsTests.Lines_EndWithHowTheLordStandsToThePlayer
    Scenario Outline: A lord of the player's circle is marked as such
      Given the lord's house is <bond>
      When I hover over his party
      Then the last affinity line reads "<line>"

      Examples:
        | bond                                       | line             |
        | the house whose livery I wear              | Your lord        |
        | a house that wears my livery               | Your retainer    |
        | a house that wears the same lord's livery  | Of your affinity |

    # test: PartyLinesWordsTests.Lines_AreNone_ForALordOfNoLiveryNoRetainersAndNoOffice
    Scenario: A lord with nothing to tell shows no affinity block
      Given a lord of no livery, with no retainers and no office
      When I hover over his party
      Then the hover shows only the game's own lines

  # ---------------------------------------------------------------------------------------------
  # Hovering a town, castle or village
  # ---------------------------------------------------------------------------------------------

  Rule: A settlement shows its shire, its governor, its sheriff, its own officer and a village's manors

    # test: SeatFactsReaderTests.Read_GivesTheShireAndWhoGovernsIt
    # test: SeatLinesWordsTests.Lines_GiveTheShireAndWhoGovernsIt
    Scenario: The hover gives the shire and who governs it
      Given Kenilworth lies in Warwickshire, a royal shire of York's realm
      When I hover over Kenilworth
      Then it reads "Shire: Warwickshire (Royal shire)" and "Governed by: York"

    # test: SeatFactsReaderTests.Read_GivesTheSheriffOfTheShire
    # test: SeatFactsReaderTests.Read_GivesTheOfficerOfThePlace_VacantWhenNobodyHoldsIt
    # test: SeatLinesWordsTests.Lines_GiveTheSheriffAndTheOfficerOfThePlace
    Scenario: The hover gives the sheriff of the shire and the officer of the place
      Given Beaumont is sheriff and nobody is constable of Kenilworth
      When I hover over Kenilworth
      Then it reads "Sheriff: Beaumont" and "Constable: vacant"

    # test: SeatFactsReaderTests.Read_KnowsAnOfficeThePlayerHolds
    # test: SeatLinesWordsTests.Lines_SayYou_ForAnOfficeThePlayerHolds
    Scenario: An office I hold reads as mine
      Given I am bailiff of Ash
      When I hover over Ash
      Then it reads "Bailiff: you"

    # test: SeatFactsReaderTests.Read_CountsTheManorsHeldOfTheLord_AndWhoHoldsMost
    # test: SeatFactsReaderTests.Read_KnowsChurchLand
    # test: SeatFactsReaderTests.Read_GivesNoManors_ForATownOrCastle
    # test: SeatLinesWordsTests.Lines_TellAVillagesManors
    Scenario: A village tells how many of its manors are held of its lord, and by whom most
      Given Ash has its lord's demesne, a mill in his hand and two manors held by Beaumont
      When I hover over Ash
      Then it reads "Manors: 4 manors, 2 held of the lord, most by Beaumont"
      And a village of church land reads "church land", one all in its lord's hand says so
      And a town or castle has no manors line

    # test: SeatFactsReaderTests.Read_GivesNothing_ForAPlaceInNoShire
    Scenario: A place in no shire shows no affinity block
      Given a hideout that lies in no shire
      When I hover over it
      Then the hover shows only the game's own lines

  # ---------------------------------------------------------------------------------------------
  # The encyclopedia
  # ---------------------------------------------------------------------------------------------

  Rule: A house's page and a hero's page carry the house's affinity

    # test: HouseRecordWordsTests.ForHouse_GivesDegreeLordRetainersOfficesAndGoodLordship_InThatOrder
    # test: HouseSeenReaderTests.Read_GivesTheDegreeAndTheNameForGoodLordshipInItsBand
    Scenario: A house's page gives its degree, lord, retainers, offices and name for good lordship
      When I open the encyclopedia page of a house
      Then under the game's clan lines it reads "Degree:", "Lord:", "Retains:", "Offices:" and "Good lordship:"

    # test: HouseRecordWordsTests.ForHouse_SaysWhoseBadgeTheHouseWears
    # test: HouseRecordWordsTests.ForHouse_SaysARulerWearsNoLordsLivery
    # test: HouseSeenReaderTests.Read_KnowsTheHouseThatRulesARealm
    Scenario: The lord line says whose badge the house wears, or that it wears no lord's livery
      Given Beaumont wears Warwick's livery and York rules the realm
      Then Beaumont's page reads "Lord: wears the badge of Warwick"
      And York's page reads "Lord: rules the realm, wears no lord's livery"

    # test: HouseRecordWordsTests.ForHouse_NamesThreeRetainersAndCountsTheRest
    # test: HouseRecordWordsTests.ForHouse_NamesTwoOfficesAndCountsTheRest
    # test: HouseRecordWordsTests.ForHouse_SaysWhenTheHouseRetainsNobodyAndHoldsNoOffice
    Scenario: Retainers and offices are named, the rest counted
      Given Percy retains five houses
      Then Percy's page reads "Retains: Percy, Neville, Grey and 2 more"
      And two offices are named and the rest counted, and a house with none reads "no house" and "none"

    # test: ReputeBandsTests.Of_SortsANameIntoItsBand_TheLowestStartingWhereRetainersLeave
    # test: HouseRecordWordsTests.ForHouse_SpeaksOfGoodLordshipInWords_NeverAsANumber
    Scenario Outline: A name for good lordship is spoken of in words, never as a number
      Given a lord whose name for good lordship is <score>
      Then his page reads "Good lordship: <words>"

      Examples:
        | score | words                                     |
        | 85    | famed as a good lord                      |
        | 65    | well thought of                           |
        | 50    | neither praised nor blamed                |
        | 30    | little trusted                            |
        | 20    | thought a bad lord; men leave such a lord |

    # test: HouseRecordWordsTests.ForPerson_GivesTheHeadTheDegreeOfTheHouse
    # test: HouseRecordWordsTests.ForPerson_ReadsAnyoneElseAsOfTheHouse
    Scenario: A hero's page gives the head the degree, and anyone else the house
      When I open the page of the head of a baron's house
      Then it reads "Degree: Baron"
      When I open the page of his brother
      Then it reads "House: Beaumont, a baron's house" and the same affinity lines

  # ---------------------------------------------------------------------------------------------
  # Ask who holds office here
  # ---------------------------------------------------------------------------------------------

  Rule: In a settlement the player can ask who holds office, and petition for a vacant place from there

    # test: WhoHoldsWordsTests.Title_NamesThePlace
    # test: WhoHoldsWordsTests.Text_OpensWithTheShireAndItsGovernor
    # test: WhoHoldsFactsReaderTests.Read_GivesTheOfficesOfTheShireGreatestFirst
    # test: WhoHoldsFactsReaderTests.Read_GivesOnlyTheOfficesOfThePlaceAsked
    Scenario: The answer lists the officers of the shire, then those of the place
      Given I am in Dover, in Kent, governed by York
      When I choose "Ask who holds office here"
      Then a window titled "Who holds office at Dover" opens with "Dover lies in Kent (Royal shire), governed by York."
      And it lists the offices of the shire greatest first, then the offices of Dover

    # test: WhoHoldsWordsTests.Text_TellsWhoHoldsEachPlace_AndOfWhoseGift
    # test: WhoHoldsWordsTests.Text_TellsAPlaceThePlayerHolds
    # test: WhoHoldsFactsReaderTests.Read_NamesTheGiftAsItStandsToday_TheLordOfThePlace
    Scenario: Each office is told with its holder and whose gift it is
      Then it reads "Sheriff of Kent: Beaumont, of York's gift."
      And an office I hold reads "you hold it"

    # test: WhoHoldsFactsReaderTests.Read_WeighsAVacantPlaceForThePlayersPetition
    # test: WhoHoldsFactsReaderTests.Read_DoesNotWeighAPlaceThatIsHeld
    # test: WhoHoldsWordsTests.Text_TellsAVacantPlaceOpenToThePlayer_AndWhatItCosts
    # test: WhoHoldsWordsTests.Text_TellsWhyAVacantPlaceIsClosedToThePlayer_InTheOfficesPagesWords
    Scenario: A vacant place says whether I may petition for it, or why not
      Given the stewardship of Dover is vacant and in Cobham's gift
      Then it reads "Steward of Dover: vacant, Cobham's to give. You may petition for it (15 favour spent)."
      And when I lack the favour it gives the Offices page's refusal instead, such as "It asks favour of 30."
      And the last line says how many vacant places are open to my petition

    # test: WhoHoldsFactsReaderTests.Read_KnowsAPlaceInThePlayersOwnGift
    # test: WhoHoldsWordsTests.Text_TellsAVacantPlaceInThePlayersOwnGift_WithoutOfferingIt
    # test: WhoHoldsWordsTests.Text_TellsAVacantPlaceInNobodysGift_WithoutOfferingIt
    Scenario: A vacant place of my own gift, or of nobody's, is told but not offered
      Then a place in my gift reads "vacant, yours to give."
      And a place in nobody's gift reads "vacant, in nobody's gift."
      And neither is offered for petition

    # test: WhoHoldsWordsTests.Choices_OfferEveryVacantPlaceInAnothersGift_OpenOrClosed
    # test: WhoHoldsWordsTests.ChoiceLabel_GivesTheFavourSpent_ForAnOpenPlace
    # test: WhoHoldsWordsTests.ChoiceHint_GivesTheRefusal_ForAClosedPlace
    Scenario: "Petition for a place" offers every vacant place, the closed ones greyed with their reason
      Given at least one vacant place is open to me
      When I press "Petition for a place"
      Then each vacant place in another's gift is listed, an open one as "Steward of Dover (-15 favour)"
      And a closed one is greyed out, and pointing at it gives its refusal
      And choosing one runs the petition of the Offices page, with its needs and refusals

    # test: WhoHoldsWordsTests.Text_SaysSo_WhenThePlaceLiesInNoShire
    # test: WhoHoldsFactsReaderTests.Read_GivesNoShireAndNoOffices_ForAPlaceInNoShire
    Scenario: A place in no shire has nobody holding office
      Then the answer reads "lies in no shire the heralds know, and nobody here holds office."

  # ---------------------------------------------------------------------------------------------
  # Wiring, faults and the console
  # ---------------------------------------------------------------------------------------------

  Rule: The hooks never break the game's screens, and a test can read every line from the console

    # test: QuietFaultTests.Run_ShowsNothing_WhenTheWorkFails
    # test: QuietFaultTests.Run_LogsAFaultOncePerHook_HoweverOftenItFails
    # test: QuietFaultTests.Run_ShowsWhatTheWorkGives_WhenItWorks
    Scenario: A fault in a hover or a page shows nothing and is logged once
      Given the affinity lines of a hover fail
      Then the hover shows the game's own lines only
      And the fault is logged once for that hook, however often it fails

    # test: SeenRegistrationsTests.Build_ResolvesWhatTheMapShows
    # test: SeenRegistrationsTests.Build_WeighsPetitionsAsThePlayersOwn
    Scenario: The module wires the hovers, the menu and the console
      Then the container gives the map hover and "who holds office" behaviours, the lines and the console

    # test: SeenConsoleTests.EachCommand_GivesItsUsage_WithoutAnId
    # test: SeenConsoleTests.SeatCommands_RefuseAnIdThatNamesNoSettlement
    Scenario: The console prints the hovers and the answer, and refuses an unknown id
      When I run "affinities.seat_lines nowhere"
      Then it answers "No settlement called 'nowhere'."
      And each of party_lines, seat_lines and who_holds gives its usage without an id

    # test: EncyclopediaMixinsRegistrationTests.HoldsBack_AMixinMarkedAsNeedingAGame
    # test: EncyclopediaMixinsRegistrationTests.HoldsBack_NeitherAnUnmarkedTypeNorTheMarkItself
    Scenario: The encyclopedia lines are added only once a game has initialised
      Given the clan and hero page mixins read view models that use the game's campaign UI helper
      Then both are held back from the registration done while the module loads
      And a new campaign passes character creation and a save opens the map
