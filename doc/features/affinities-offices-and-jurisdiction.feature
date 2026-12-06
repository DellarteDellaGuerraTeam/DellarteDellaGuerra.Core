# Affinities: shires, offices of profit and power, the shire farm and the daily accounts.
#
# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `Bannerlord.Affinities.Tests` (src/submodules/Affinities), and are not run by a Gherkin runner.
# Every scenario names the test(s) that back it; every test in the Offices, Jurisdiction and
# Accounts folders appears under exactly one scenario.
#
# Vocabulary: a "house" is a clan; a "patron" is the house, or the bishop's see, in whose gift an
# office lies; "favour" is a hero's standing with a patron; the "farm" is the share of a seat's tax
# that whoever governs the shire takes; a "see" is a bishop's seat, which is not a house.

Feature: Offices, jurisdiction and the daily accounts

  # ---------------------------------------------------------------------------------------------
  # Shires and who governs them
  # ---------------------------------------------------------------------------------------------

  Rule: A shire is governed by the Crown, by a palatine lord, or by a bishop's see

    # test: ShireMapTests.GovernorOf_IsTheCrown_ForARoyalShire
    # test: ShireMapTests.GovernorOf_IsNull_ForARoyalShireWithNoCrown
    # test: ShireMapTests.GovernorOf_IgnoresThePalatineLordAndTheSee_ForARoyalShire
    Scenario: The Crown governs a royal shire
      Given a royal shire in a realm ruled by the house of York
      When I ask who governs the shire
      Then the answer is York
      And a royal shire whose realm has no crown has no governor
      And a palatine lord or see named on a royal shire is ignored

    # test: ShireMapTests.GovernorOf_IsThePalatineLord_ForACountyPalatine
    # test: ShireMapTests.GovernorOf_IsTheCrown_ForACountyPalatineWithNoPalatineLord
    # test: ShireMapTests.GovernorOf_IsNull_ForACountyPalatineWithNeitherLordNorCrown
    Scenario: A palatine lord governs a county palatine, or the Crown when there is none
      Given a county palatine whose lay palatine lord is a house
      When I ask who governs the shire
      Then the answer is the palatine lord
      And a palatinate with no palatine lord falls back to the Crown
      And a palatinate with neither palatine lord nor crown has no governor

    # test: ShireMapTests.GovernorOf_IsTheSee_ForAnEcclesiasticalShire
    # test: ShireMapTests.GovernorOf_IsTheCrown_ForAnEcclesiasticalShireWithNoSee
    Scenario: A see governs a palatinate of the Church, or the Crown when there is none
      Given a palatinate of the Church held by a bishop's see
      When I ask who governs the shire
      Then the answer is the see
      And a church shire with no see falls back to the Crown

    # test: ShireMapTests.IsSee_IsTrue_ForTheSeeOfAnEcclesiasticalShire
    # test: ShireMapTests.IsSee_IsFalse_ForAHouseOrAnUnknownParty
    Scenario: Only the holder of a church shire is a see
      Given a royal shire and a church shire held by the see of Ely
      Then Ely is a see
      But the Crown is not, and neither is a party nobody has heard of

    # test: ShireMapTests.SeeNameOf_ReturnsTheNameOfTheSee_WhenItGovernsAShire
    # test: ShireMapTests.SeeNameOf_ReturnsNull_WhenThePartyIsNoSee
    Scenario: A see is known by its name
      Given a church shire held by the see of Ely, named "Bishopric of Ely"
      Then the name of that see is "Bishopric of Ely"
      And a party that is no see has no see name

  Rule: A church shire reads as a palatinate only where its see holds it as a county palatine

    # test: NamesTests.Government_IsAPalatinateOfTheChurch_WhenTheSeeHoldsTheShireAsACountyPalatine
    # test: NamesTests.Government_IsALibertyOfTheChurch_WhenTheSeeHoldsNoPalatineRight
    # test: NamesTests.Government_IsACountyPalatine_WhenALayLordHoldsThePalatineRight
    # test: NamesTests.Government_IsARoyalShire_WhenTheCrownGovernsIt
    # test: NamesTests.Government_IsARoyalShire_WhenALayShireIsWronglyMarkedAPalatinate
    Scenario Outline: The government of a shire has a name the player reads
      Given <shire>
      When its government is named
      Then it reads "<name>"

      Examples:
        | shire                                             | name                     |
        | a church shire marked a palatinate, as Durham is  | Palatinate of the Church |
        | a church shire with no such mark                  | Liberty of the Church    |
        | a county palatine held by a lay lord              | County palatine          |
        | a royal shire                                     | Royal shire              |
        | a royal shire wrongly marked a palatinate         | Royal shire              |

  Rule: The map finds shires and the shire a settlement lies in

    # test: ShireMapTests.All_ReturnsTheShiresOfTheHost_Always
    # test: ShireMapTests.Find_ReturnsTheShire_WhenItExists
    # test: ShireMapTests.Find_ReturnsNull_WhenTheShireIsUnknown
    Scenario: Shires are listed and looked up by id
      Given the host knows the shires of Essex and Kent
      Then all the shires are listed
      And Kent is found by its id
      And an unknown shire id finds nothing

    # test: ShireMapTests.ShireOf_ReturnsTheShireTheSettlementLiesIn_WhateverItsKind
    # test: ShireMapTests.ShireOf_ReturnsNull_WhenTheSettlementBelongsToNoShire
    Scenario: A town, castle or village is found in its shire
      Given Essex holds a town, a castle and a village and Kent holds another village
      Then each settlement is found in its own shire
      And a settlement that belongs to no shire is in none

    # test: ShireMapTests.ShireOf_ReindexesTheSettlements_WhenTheHostReturnsANewList
    Scenario: The map follows the host when the shires change
      Given the map has looked up a town in Essex
      When a crown, a palatine lord or the map itself changes and the host hands over a new list of shires
      Then the town is found in its new shire and the new settlements are found too

    # test: ShireMapTests.ShireOf_KeepsTheIndex_WhileTheHostReturnsTheSameList
    Scenario: The map does not re-read shires while the host hands back the same list
      Given the map has looked up a town in Essex
      When the very same list of shires gains a shire without the host handing over a new list
      Then the settlements of the added shire are not yet found

  # ---------------------------------------------------------------------------------------------
  # Regional power
  # ---------------------------------------------------------------------------------------------

  Rule: The shires of a house's realm are those whose Crown is of that realm

    # test: RealmShiresTests.Of_ListsTheShiresWhoseCrownIsOfTheHousesRealm
    Scenario: A house's realm has the shires whose Crown is of that realm
      Given a house of England, a shire under the Crown of England and a shire under the Crown of Scotland
      When I ask for the shires of the house's realm
      Then only the English shire is listed

    # test: RealmShiresTests.Of_ListsTheShiresInTheOrderOfTheirNames
    Scenario: The shires of a realm are listed by name
      Given three shires of the realm called "surrey", "essex" and "kent"
      When I ask for the shires of the house's realm
      Then they are listed as "essex", "kent", "surrey"

    # test: RealmShiresTests.Of_ListsALibertyOfTheChurchAndACountyPalatine_WhenTheyLieInTheRealm
    Scenario: A liberty of the Church and a county palatine belong to the realm they lie in
      Given a bishop's shire and a county palatine, both under the Crown of the house's realm
      When I ask for the shires of the house's realm
      Then both are listed

    # test: RealmShiresTests.Of_IsEmpty_WhenTheHouseIsOfNoRealm
    Scenario: A house of no realm has no shires of its realm
      Given a house that belongs to no realm
      When I ask for the shires of the house's realm
      Then none is listed

    # test: RealmShiresTests.Of_LeavesOutAShireThatHasNoCrown
    Scenario: A shire with no Crown belongs to no realm
      Given a shire of the realm and a shire that has no Crown
      When I ask for the shires of the house's realm
      Then only the shire of the realm is listed

  Rule: The Offices page shows the shire the player stands in until he picks another shire of his realm

    # test: ShireShownTests.Of_IsTheShireThePlayerStandsIn_WhenHePickedNone
    Scenario: The page shows the shire the player stands in
      Given a player who stands in Kent and has picked no shire
      When the page asks which shire to show
      Then it shows Kent

    # test: ShireShownTests.Of_IsTheShireHePicked_WhenItIsOfHisRealm
    Scenario: The page shows the shire of his realm the player picked
      Given a player who stands in Kent and picked Essex, a shire of his realm
      When the page asks which shire to show
      Then it shows Essex

    # test: ShireShownTests.Of_IsTheShireHeStandsInAgain_WhenHeGoesBack
    Scenario: Going back shows the shire he stands in again
      Given a player who stands in Kent, picked Essex and then went back
      When the page asks which shire to show
      Then it shows Kent

    # test: ShireShownTests.Of_IsTheShireHeStandsIn_WhenTheShireHePickedIsNoLongerOfHisRealm
    Scenario: A picked shire that is no longer of his realm is forgotten
      Given a player who stands in Kent and picked Essex, which is no longer of his realm
      When the page asks which shire to show
      Then it shows Kent

    # test: ShireShownTests.Of_IsTheShireHePicked_WhenHeStandsInNoShire
    # test: ShireShownTests.Of_IsNull_WhenHeStandsInNoShireAndPickedNone
    Scenario: A player who stands in no shire sees only a shire he picked
      Given a player who stands in no shire
      When the page asks which shire to show
      Then it shows the shire he picked, or none when he picked none

  Rule: Manors, seats, offices and the palatine right weigh a house in a shire

    # test: RegionalPowerTests.Assess_FindsNoHouses_ForAnEmptyShire
    Scenario: A shire where nobody holds anything has no houses and no dominant house
      Given a shire with no manors, no lords and no office holders
      When the power of the shire is weighed
      Then no house counts and no house dominates

    # test: RegionalPowerTests.Assess_CountsARentPerThousandAsAPoint_ForAManor
    Scenario Outline: A manor counts a point for every thousand of its yearly rent
      Given a house holds a manor in a village of the shire with a yearly rent of <rent>
      When the power of the shire is weighed
      Then the house counts <points> points

      Examples:
        | rent | points |
        | 3000 | 3      |
        | 1500 | 1.5    |
        | 500  | 0.5    |

    # test: RegionalPowerTests.Assess_AddsUpTheManorsOfAHouse_AcrossVillages
    Scenario: The manors of a house add up across villages
      Given a house holds a manor of rent 2000 in one village and a manor of rent 3000 in another
      When the power of the shire is weighed
      Then the house counts 5 points

    # test: RegionalPowerTests.Assess_CountsNobody_ForAManorWithNoLayHolder
    Scenario: Church land with no lay holder counts for nobody
      Given a manor whose holder is no house
      When the power of the shire is weighed
      Then no house counts

    # test: RegionalPowerTests.Assess_IgnoresManorsOfVillagesInOtherShires_Always
    Scenario: A manor in another shire counts for nothing here
      Given a house holds a manor in a village that lies outside the shire
      When the power of the shire is weighed
      Then no house counts

    # test: RegionalPowerTests.Assess_CountsFifteenPoints_ForTheLordOfATown
    Scenario: Lording over a town counts fifteen points
      Given a house is the lord of a town of the shire
      When the power of the shire is weighed
      Then the house counts 15 points

    # test: RegionalPowerTests.Assess_CountsTenPoints_ForTheLordOfACastle
    Scenario: Lording over a castle counts ten points
      Given a house is the lord of a castle of the shire
      When the power of the shire is weighed
      Then the house counts 10 points

    # test: RegionalPowerTests.Assess_CountsNothingForTheLordOfAVillage_BeyondHisManors
    # test: RegionalPowerTests.Assess_CountsNobody_ForATownWithNoLord
    Scenario: A village lordship or a lordless town adds nothing of its own
      Given a house is the lord of a village but holds none of its manors
      And a town of the shire has no lord
      When the power of the shire is weighed
      Then no house counts

    # test: RegionalPowerTests.Assess_CountsThePowerOfTheOffice_ForItsHolder
    Scenario Outline: An office counts its own power for the house that holds it
      Given a house holds the office of <office> in the shire
      When the power of the shire is weighed
      Then the house counts <points> points

      Examples:
        | office                | points |
        | bailiff               | 2      |
        | steward               | 8      |
        | constable             | 10     |
        | justice of the peace  | 8      |
        | sheriff               | 20     |
        | warden of the marches | 30     |

    # test: RegionalPowerTests.Assess_CountsNobody_ForAVacantOffice
    # test: RegionalPowerTests.Assess_IgnoresOfficesOfOtherShires_Always
    Scenario: A vacant office, or an office of another shire, counts for nobody
      Given the sheriff's office of the shire is vacant
      And a house holds a sheriff's office in a different shire
      When the power of the shire is weighed
      Then no house counts

    # test: RegionalPowerTests.Assess_CountsFortyPoints_ForThePalatineLordOfACountyPalatine
    # test: RegionalPowerTests.Assess_CountsNobody_ForACountyPalatineWithNoPalatineLord
    Scenario: The palatine right counts forty points for the palatine lord
      Given a county palatine held by a palatine lord
      When the power of the shire is weighed
      Then the palatine lord counts 40 points
      And a county palatine with no palatine lord counts nobody

    # test: RegionalPowerTests.Assess_CountsNoPalatineRight_ForARoyalShireOrAnEcclesiasticalOne
    Scenario: A royal or church shire carries no palatine right
      Given a royal shire and a church shire that both name a palatine lord
      When the power of each shire is weighed
      Then the palatine lord counts nothing in either

  Rule: A lord is credited with half of what each house of his affinity counts for

    # test: RegionalPowerTests.Assess_CreditsALordWithHalfOfWhatARetainerCounts_WhenTheLordOwnsNothing
    Scenario: A magnate who owns nothing is credited with half of his retainer's power
      Given a house counts 10 points in the shire and is retained by a lord who holds nothing there
      When the power of the shire is weighed
      Then the lord counts 5 points

    # test: RegionalPowerTests.Assess_AddsTheCreditToTheLordsOwnPoints_WhenTheLordOwnsSomething
    Scenario: The credit is added to what the lord holds himself
      Given a lord lords over a town and is retained by no one but retains a house of 10 points
      When the power of the shire is weighed
      Then the lord counts 20 points

    # test: RegionalPowerTests.Assess_CreditsEveryLordUpTheChainWithHalfOfTheRetainersOwnPoints_Always
    Scenario: Every lord up a chain of retainers is credited with half of the house's own points
      Given a house of 10 points retained by a second house which is retained by a third
      When the power of the shire is weighed
      Then the second house counts 5 points
      And the third house counts 5 points as well

    # test: RegionalPowerTests.Assess_StopsAtTheCycle_WhenTheAffinityLoopsBackOnItself
    Scenario: A cycle in the affinity does not loop forever
      Given two houses that retain each other, only one of which holds anything
      When the power of the shire is weighed
      Then the weighing finishes
      And the holder keeps its 10 points and the other is credited 5

    # test: RegionalPowerTests.Assess_CreditsEachSideOnce_WhenTwoHousesOwningPointsRetainEachOther
    Scenario: Two houses that retain each other are each credited once with the other's half
      Given two houses of 10 and 4 points that retain each other
      When the power of the shire is weighed
      Then they count 12 and 9 points

  Rule: Shares sum to one and the strongest house is listed first

    # test: RegionalPowerTests.Assess_GivesSharesThatSumToOne_WhenSeveralHousesCount
    Scenario: The shares of all the houses add up to the whole
      Given several houses count in the shire, one of them only through its affinity
      When the power of the shire is weighed
      Then the shares of the houses sum to 1

    # test: RegionalPowerTests.Assess_ListsTheStrongestHouseFirst_AndBreaksTiesById
    Scenario: Houses are listed strongest first, and equal houses by id
      Given houses holding 9, 5 and 5 points of manors, the two equal ones named clan_a and clan_z
      When the power of the shire is weighed
      Then the order is the strongest, then clan_a, then clan_z

    # test: RegionalPowerTests.Assess_OmitsAHouseWithNoPoints_Always
    Scenario: A house that counts for nothing is not listed
      Given a house holds a manor with no rent
      When the power of the shire is weighed
      Then no house is listed and none dominates

  Rule: A house dominates with at least 35 percent and at least 1.25 times the runner-up

    # test: RegionalPowerTests.Assess_FindsTheSingleHouseDominant_WhateverItsPoints
    Scenario: A single house dominates the shire
      Given only one house counts, with just one point
      When the power of the shire is weighed
      Then that house dominates with a share of 1

    # test: RegionalPowerTests.Assess_FindsNoDominantHouse_WhenTheStrongestStandsJustUnderThirtyFivePercent
    Scenario: A house just under 35 percent does not dominate
      Given the strongest house holds 34 percent of the power and leads comfortably
      When the power of the shire is weighed
      Then no house dominates

    # test: RegionalPowerTests.Assess_FindsTheHouseDominant_WhenItHoldsExactlyThirtyFivePercentAndLeadsByAQuarter
    Scenario: A house at exactly 35 percent with exactly a quarter lead dominates
      Given the strongest house holds exactly 35 percent and exactly 1.25 times the runner-up
      When the power of the shire is weighed
      Then that house dominates

    # test: RegionalPowerTests.Assess_FindsTheHouseDominant_WhenItLeadsTheRunnerUpByExactlyAQuarter
    Scenario: A lead of exactly a quarter is enough
      Given the strongest house holds 40 points against the runner-up's 32
      When the power of the shire is weighed
      Then that house dominates

    # test: RegionalPowerTests.Assess_FindsNoDominantHouse_WhenItLeadsTheRunnerUpByLessThanAQuarter
    # test: RegionalPowerTests.Assess_FindsNoDominantHouse_WhenTwoHousesAreEqual
    Scenario: A lead of less than a quarter, or a tie, means no house dominates
      Given the strongest house holds 40 points against the runner-up's 32.4
      And in another shire two houses hold exactly the same
      When the power of each shire is weighed
      Then no house dominates in either

    # test: RegionalPowerTests.Assess_FindsAMagnateDominant_WhenHisAffinityLiftsHimAboveTheRest
    Scenario: A magnate dominates a country he owns little of through his affinity
      Given a lord holds 10 points and two retainers hold 20 each
      When the power of the shire is weighed
      Then the lord dominates with 30 points

  # ---------------------------------------------------------------------------------------------
  # The shire farm
  # ---------------------------------------------------------------------------------------------

  Rule: Whoever governs the shire takes a fifteenth of the tax of every lord's town and village

    # test: ShireFarmTests.Draw_TakesAFifteenthOfTheTaxForTheCrown_InARoyalShire
    Scenario: The Crown farms a royal shire
      Given a royal shire where a lord's town yields 1000 tax a day
      When the day's farm is drawn
      Then the lord pays 150 and the Crown takes 150

    # test: ShireFarmTests.Draw_TakesTheFarmForThePalatineLord_InACountyPalatine
    # test: ShireFarmTests.Draw_TakesTheFarmForTheCrown_InACountyPalatineWithNoPalatineLord
    Scenario: The palatine lord farms a county palatine, or the Crown when there is none
      Given a county palatine where a lord's town yields 1000 tax a day
      When the day's farm is drawn
      Then the palatine lord takes 150 and the Crown takes nothing
      And with no palatine lord the Crown takes the 150

    # test: ShireFarmTests.Draw_TakesTheFarmForTheSee_InAnEcclesiasticalShire
    Scenario: A see farms a palatinate of the Church
      Given a church shire where a lord's town yields 1000 tax a day
      When the day's farm is drawn
      Then the see takes 150 and the lord pays 150

    # test: ShireFarmTests.Draw_TakesTheFarmOfAVillageToo_Always
    Scenario: Villages pay the farm like towns
      Given a lord's village yields 200 tax a day
      When the day's farm is drawn
      Then the Crown takes 30

    # test: ShireFarmTests.Draw_TakesTheFarmOfItsOneVillageForTheSee_InAChurchShireMadeOfAVillage
    Scenario: A see farms a church liberty that is a single village
      Given a church shire made of one village, whose lay lord draws 200 tax a day from it
      When the day's farm is drawn
      Then the see takes 30 and the lord pays 30
      And the Crown takes nothing

    # test: ShireFarmTests.Draw_RoundsTheFarmDown_WhenTheTaxDoesNotDivideEvenly
    # test: ShireFarmTests.Draw_TakesNoFarm_WhenTheTaxIsTooSmallForAWholeCoin
    # test: ShireFarmTests.Draw_TakesAWholeCoin_WhenTheTaxIsJustEnoughForOne
    Scenario Outline: The farm is rounded down to a whole coin
      Given a lord's town yields <tax> tax a day in a royal shire
      When the day's farm is drawn
      Then the Crown takes <farm>

      Examples:
        | tax | farm |
        | 999 | 149  |
        | 7   | 1    |
        | 6   | 0    |

    # test: ShireFarmTests.Draw_TakesTheFarmOfEveryShireForItsOwnGovernor_WhenThereAreSeveral
    Scenario: Each shire is farmed for its own governor
      Given a royal shire and a county palatine, each with a lord's town
      When the day's farm is drawn
      Then the Crown takes the farm of the royal shire and the palatine lord that of the palatinate

  Rule: The Shires page tells the player what farm he pays, to whom, and on what

    # test: FarmOwedTests.SettlementsOf_AreTheTownsAndVillagesTheLordHoldsInAShireAnotherGoverns
    # test: FarmOwedTests.SettlementsOf_LeaveOutACastle_ButCountItsVillages
    # test: FarmOwedTests.SettlementsOf_AreNone_WhenTheLordIsTheGovernor
    # test: FarmOwedTests.SettlementsOf_AreNone_WhenTheShireHasNoGovernor
    # test: FarmOwedTests.SettlementsOf_AreNone_WhenTheLordIsAtWarWithTheGovernor
    # test: FarmOwedTests.SettlementsOf_LeaveOutSeatsOfOtherLords
    Scenario: The places a lord pays the farm on are those the farm is owed on
      Given a lord holds a town and a village, and a castle, in a shire another house governs
      When the places he pays the farm on are asked for
      Then the town and the village are named and the castle is not
      And none is named when he is the governor, when nobody governs, when he is at war with the governor, or when the seat is another lord's

    # test: FarmOwedTests.SettlementsOf_KeepASeatThatYieldsNoTaxToday
    # test: FarmOwedTests.FarmOn_IsNothing_OnASeatThatYieldsTooLittleTaxToOweAnything
    Scenario: A place that yields no tax today stays named, though it pays nothing that day
      Given a lord holds Yeovil, Glastonbury and Evershot in Somerset and Dorset, which Lancaster governs
      And Glastonbury yields no tax today
      When the Shires page is shown
      Then the row still names Yeovil, Glastonbury and Evershot
      And the farm on Glastonbury that day is nothing

    # test: ShireFarmWordsTests.For_NamesOnePlaceAndSaysItsTaxes
    # test: ShireFarmWordsTests.For_NamesTwoPlacesWithAnAnd
    # test: ShireFarmWordsTests.For_NamesThreePlacesInFull
    # test: ShireFarmWordsTests.For_NamesThreePlacesThenCountsTheRest
    # test: ShireFarmWordsTests.For_TakesThePercentageFromTheRule
    # test: ShireFarmWordsTests.For_FitsTwoLinesOfTheLedger_WhenSixPlacesAndALongNameAreGiven
    Scenario: The row names at most three places and the governor, and takes the percentage from the rule
      Given a lord pays the farm on one, two, three or six places
      When the Shires page words the farm
      Then it reads "As lord of Evershot and Sherborne you pay Percy the farm of the shire: 15 in the 100 of their taxes."
      And past three places the rest are counted, as in "A, B, C and 3 more"
      And the percentage is the farm rate of the rule and the row fits two lines

    # test: ShireFarmWordsTests.Rows_AreLeftOut_WhenThePlayerPaysNoFarm
    # test: ShireFarmWordsTests.Rows_OpenWithAHeading_AndHaveOneRowForEachShare
    Scenario: The Shires page has a row for each shire where the player pays the farm
      Given the player holds a town in one shire and a village in another, each governed by another house
      When the Shires page is read
      Then a heading "The farm you pay" is followed by one row for each shire, in the order of the shires' names
      And a player who pays no farm has no such rows

  Rule: Nothing is farmed from a governor's own seats, from castles, or from seats that yield nothing

    # test: ShireFarmTests.Draw_TakesNoFarm_WhenTheGovernorIsTheLord
    Scenario: A governor does not farm himself
      Given the Crown is itself the lord of the town
      When the day's farm is drawn
      Then no line is drawn

    # test: ShireFarmTests.Draw_TakesNoFarm_WhenNobodyGovernsTheShire
    Scenario: A shire nobody governs pays no farm
      Given a shire whose realm has no crown
      When the day's farm is drawn
      Then no farm is taken

    # test: ShireFarmTests.Draw_SkipsACastle_EvenWhenItReportsTax
    # test: ShireFarmTests.Draw_TakesNoDouceurs_FromACastle
    Scenario: Castles yield no tax, so they pay neither farm nor douceurs
      Given a lord's castle reports 1000 tax a day
      When the day's farm is drawn
      Then no line is drawn, even where a dominant house would otherwise take douceurs

    # test: ShireFarmTests.Draw_SkipsASeatThatYieldsNoTax_Always
    # test: ShireFarmTests.Draw_SkipsASeatWithANegativeTax_Always
    # test: ShireFarmTests.Draw_SkipsASeatWithNoLord_Always
    Scenario: A seat with no tax or no lord is skipped
      Given a town that yields nothing, a town with a negative yield and a town with no lord
      When the day's farm is drawn
      Then no line is drawn for any of them

  Rule: The sheriff keeps a third of the farm unless he is the governor

    # test: ShireFarmTests.Draw_GivesTheSheriffAThirdOfTheFarm_WhenHeIsNotTheGovernor
    Scenario: A sheriff who is not the governor keeps a third of the farm
      Given a sheriff who is not the Crown and a lord's town yielding 1000 tax a day
      When the day's farm is drawn
      Then the lord pays 150, the sheriff keeps 49 and the Crown takes 101

    # test: ShireFarmTests.Draw_GivesTheSheriffNoCut_WhenHeIsTheGovernor
    Scenario: A sheriff who is the governor keeps no separate cut
      Given the Crown itself holds the sheriff's office
      When the day's farm is drawn
      Then the Crown takes the whole 150 and no sheriff's profit is drawn

    # test: ShireFarmTests.Draw_GivesNoSheriffCut_WhenTheShireHasNoSheriff
    # test: ShireFarmTests.Draw_GivesNoSheriffCut_WhenTheSheriffsOfficeIsVacant
    # test: ShireFarmTests.Draw_IgnoresTheOtherOfficers_WhenLookingForTheSheriff
    Scenario: With no sheriff the governor keeps the whole farm
      Given a shire with no sheriff's office, or one that is vacant, or only a justice of the peace
      When the day's farm is drawn
      Then no sheriff's profit is drawn

    # test: ShireFarmTests.Draw_GivesNoSheriffLine_WhenAThirdOfTheFarmIsLessThanACoin
    Scenario: A sheriff's cut under a coin is not drawn
      Given a sheriff and a lord's town yielding 20 tax a day
      When the day's farm is drawn
      Then the Crown takes 3 and no sheriff's profit is drawn

  Rule: The dominant house takes five percent douceurs from lords who are neither itself nor the governor

    # test: ShireFarmTests.Draw_TakesDouceursForTheDominantHouse_FromALordOutsideIt
    Scenario: A dominant house takes douceurs from an outside lord
      Given a house dominates the shire through a large manor and a lord's town yields 1000 tax a day
      When the day's farm is drawn
      Then the lord pays 50 in douceurs and the dominant house takes 50

    # test: ShireFarmTests.Draw_TakesBothTheFarmAndDouceurs_FromTheSameLord
    Scenario: The lord pays the farm as well as the douceurs
      Given the same shire with a dominant house
      When the day's farm is drawn
      Then the lord also pays 150 of farm to the Crown

    # test: ShireFarmTests.Draw_TakesNoDouceurs_WhenTheLordIsTheDominantHouse
    Scenario: A dominant house pays no douceurs to itself
      Given the lord of the town is the dominant house
      When the day's farm is drawn
      Then no douceurs are drawn

    # test: ShireFarmTests.Draw_TakesNoDouceurs_WhenTheDominantHouseIsTheGovernor
    Scenario: The governor takes the farm, not douceurs as well
      Given the dominant house is the Crown that governs the shire
      When the day's farm is drawn
      Then no douceurs are drawn and the Crown takes its 150 of farm

    # test: ShireFarmTests.Draw_TakesNoDouceurs_WhenNoHouseDominates
    Scenario: No douceurs are taken where no house dominates
      Given two houses hold exactly the same power in the shire
      When the day's farm is drawn
      Then no douceurs are drawn

    # test: ShireFarmTests.Draw_TakesNoDouceurs_WhenAFifthOfTheFarmIsLessThanACoin
    Scenario: Douceurs under a coin are not drawn
      Given a dominant house and a lord's town yielding 19 tax a day
      When the day's farm is drawn
      Then no douceurs are drawn and the Crown takes 2

  # ---------------------------------------------------------------------------------------------
  # Offices: terms
  # ---------------------------------------------------------------------------------------------

  Rule: Each office has its own degree, fee, favour and power, and a house may hold two

    # test: OfficeCatalogueTests.MaximumOfficesPerHouse_IsTwo_Always
    Scenario: A house may hold at most two offices
      When I ask how many offices one house may hold
      Then the answer is two

    # test: OfficeCatalogueTests.SupplantingMargin_IsTwenty_Always
    Scenario: Turning out a sitting officer costs twenty favour more
      When I ask what extra favour a patron wants before turning out a sitting officer
      Then the answer is twenty

    # test: OfficeCatalogueTests.TermsOf_GivesRankFeeFavourAndPower_ForEachKind
    Scenario Outline: The terms of each office
      When I look up the terms of the <office>
      Then the least degree is <rank>, the yearly fee <fee>, the favour wanted <favour> and the power <power>

      Examples:
        | office                | rank      | fee   | favour | power |
        | bailiff               | Gentleman | 1600  | 15     | 2     |
        | steward               | Esquire   | 4000  | 30     | 8     |
        | constable             | Esquire   | 5000  | 40     | 10    |
        | justice of the peace  | Esquire   | 2500  | 30     | 8     |
        | sheriff               | Knight    | 6000  | 50     | 20    |
        | warden of the marches | Knight    | 12000 | 70     | 30    |

    # test: OfficeCatalogueTests.TermsOf_GivesAYearsTerm_ForSheriff
    Scenario: A sheriff is appointed for one year of 84 days
      When I look up the terms of the sheriff
      Then the term is 84 days

    # test: OfficeCatalogueTests.TermsOf_GivesNoTerm_ForOfficesHeldAtPleasure
    Scenario: Every other office is held at pleasure
      When I look up the terms of a bailiff, steward, constable, justice or warden
      Then there is no term

  # ---------------------------------------------------------------------------------------------
  # Offices: the survey
  # ---------------------------------------------------------------------------------------------

  Rule: The survey sets up the offices of every shire once

    # test: OfficeSurveyTests.Execute_CreatesABailiff_ForEachVillage
    Scenario: Every village gets a bailiff
      Given a shire with two villages
      When the offices are surveyed
      Then each village has a bailiff

    # test: OfficeSurveyTests.Execute_CreatesAStewardForEachTown_AndAConstableForEachCastle
    Scenario: Every town gets a steward and every castle a constable
      Given a shire with a town and a castle
      When the offices are surveyed
      Then the town has a steward and the castle a constable

    # test: OfficeSurveyTests.Execute_ServesTheSettlementAndShire_ForASeatOffice
    Scenario: A seat office serves its settlement in its shire
      Given a shire with a town
      When the offices are surveyed
      Then the steward serves that town, in that shire

    # test: OfficeSurveyTests.Execute_CreatesASheriffAndAJustice_ForEveryShire
    Scenario: Every shire gets a sheriff and a justice of the peace
      Given a shire with no settlements
      When the offices are surveyed
      Then the shire has a sheriff and a justice of the peace, both serving the shire itself

    # test: OfficeSurveyTests.Execute_CreatesNoWarden_ForAShireThatIsNotAMarch
    # test: OfficeSurveyTests.Execute_CreatesAWarden_ForAMarch
    Scenario: Only a march gets a warden
      Given a shire that is not a march and a shire that is a march
      When the offices are surveyed
      Then the march has a warden of the marches and the other shire has none

    # test: OfficeSurveyTests.Execute_CreatesVacantOffices_Always
    Scenario: New offices are vacant
      Given a march with a town
      When the offices are surveyed
      Then every office is vacant, with no holder and no patron

    # test: OfficeSurveyTests.Execute_ReturnsTheNumberOfOfficesCreated_ForAMarchWithEveryKindOfSeat
    # test: OfficeSurveyTests.Execute_CreatesTheOfficesOfEveryShire_WhenThereAreSeveral
    # test: OfficeSurveyTests.Execute_CreatesNothing_WhenThereAreNoShires
    Scenario: The survey counts the offices it creates
      Given a march with a town, a castle and a village
      And two royal shires with a village each
      When the offices are surveyed
      Then the march yields six offices and each royal shire three
      And surveying no shires creates nothing

    # test: OfficeSurveyTests.Execute_CreatesNothing_WhenRunAgain
    # test: OfficeSurveyTests.Execute_LeavesAnExistingOfficeAlone_WhenItIsAlreadyHeld
    # test: OfficeSurveyTests.Execute_CreatesOnlyTheMissingOffices_WhenSomeAlreadyExist
    Scenario: The survey can run on every load
      Given the offices of a march were surveyed and a sheriff was appointed
      When the offices are surveyed again
      Then nothing is created and the sheriff keeps his office
      And only the missing offices are created when some already exist

    # test: OfficeSurveyTests.Execute_MovesASeatOfficeWithItsHolder_WhenItsSeatIsNowDrawnInAnotherShire
    Scenario: An office moves with its seat when a liberty is carved out of the shire
      Given a shire with a town whose steward is appointed
      When the offices are surveyed again with the town now drawn in a shire of its own
      Then the steward keeps his office, which now belongs to the new shire
      And the new shire gets its sheriff and its justice of the peace

  # ---------------------------------------------------------------------------------------------
  # Offices: the patron
  # ---------------------------------------------------------------------------------------------

  Rule: A seat office is in the gift of the settlement's lord

    # test: OfficePatronsTests.PatronOf_IsTheLordOfTheSeat_ForSeatOfficesInARoyalShire
    # test: OfficePatronsTests.PatronOf_IsTheLordOfTheSeat_ForSeatOfficesInAPalatinate
    # test: OfficePatronsTests.PatronOf_IsTheLordOfTheSeat_ForSeatOfficesInAnEcclesiasticalShire
    Scenario Outline: The lord of the seat appoints the bailiff, steward or constable
      Given a <kind of shire> with a seat whose lord is a house
      When I ask whose gift a seat office is
      Then it is the lord of the seat's, not the governor's

      # In a church shire this holds for the steward and the constable. The bailiff of a village
      # on church land is the see's: see the next rule.
      Examples:
        | kind of shire   |
        | royal shire     |
        | county palatine |
        | church shire    |

    # test: OfficePatronsTests.PatronOf_IsNull_WhenTheSeatHasNoLord
    Scenario: A seat without a lord has no patron
      Given a town with no lord
      When I ask whose gift its steward's office is
      Then nobody's

  Rule: The bailiff of a village on church land is in the gift of the see of its shire, not of the village's lord

    # Church land is what the manor survey takes it to be: the host says which villages are church
    # land, and the manors and the bailiff of a village are asked of the same answer.

    # test: ChurchBailiffTests.PatronOf_IsTheSee_ForTheBailiffOfAVillageOnChurchLand
    Scenario: The see appoints the bailiff of a village on church land
      Given a church shire held by the see of Ely, with a village on church land whose lord is a house
      When I ask whose gift the village's bailiff is
      Then it is the see's, not the lord of the village's

    # test: ChurchBailiffTests.PatronOf_IsTheLordOfTheVillage_ForTheBailiffOfALayVillageInAChurchShire
    # test: ChurchBailiffTests.PatronOf_IsTheLordOfTheVillage_WhenChurchLandLiesInAShireThatIsNotTheChurchs
    # test: ChurchBailiffTests.PatronOf_IsTheLordOfTheVillage_WhenTheChurchShireNamesNoSee
    Scenario Outline: Without church land under a see, the bailiff stays with the lord of the village
      Given <a village> whose lord is a house
      When I ask whose gift the village's bailiff is
      Then it is the lord of the village's

      Examples:
        | a village                                                    |
        | a village of a church shire that is not church land          |
        | a village the host calls church land, in a royal shire       |
        | a village on church land in a church shire that names no see |

    # test: ChurchBailiffTests.PatronOf_IsTheLordOfTheSeat_ForAStewardOrAConstable_EvenWhereTheSeatIsCalledChurchLand
    Scenario: The steward of a town and the constable of a castle stay with their lord
      Given a church shire with a town and a castle that the host calls church land
      When I ask whose gift the steward's and the constable's offices are
      Then each is the lord of its seat's

    # test: ChurchBailiffTests.Petition_AppointsUnderTheSee_WhenTheFavourIsWithTheSee
    # test: ChurchBailiffTests.Petition_RefusesWithFavourTooLow_WhenTheFavourIsOnlyWithTheLordOfTheVillage
    # test: ChurchBailiffTests.Petition_SpendsFavourWithTheSee_AndNoneWithTheLordOfTheVillage
    Scenario: A church bailiff's place is asked of the see, and costs favour with the see
      Given a vacant bailiff's place of a village on church land
      When a hero with favour of 15 with the see petitions for it
      Then he is appointed by grant of the see
      And with favour of 20 with the see and 20 with the lord of the village he is left 13 and 20
      And favour of 100 with the lord of the village alone does not win it

    # test: ChurchBailiffTests.Petition_IsNotRefusedAsHostile_WhenTheHouseIsAtWarWithTheLordOfTheVillage
    Scenario: A war with the lord of the village does not bar the petition
      Given a house at war with the lord of a village on church land
      When its head petitions the see for the village's bailiff's place, with favour enough
      Then he is appointed

    # test: ChurchBailiffTests.Accounts_ChargeTheSeeAndNotTheLordOfTheVillage_ForABailiffTheSeeAppointed
    Scenario: The see pays its bailiff, and the lord of the village pays nothing
      Given a bailiff of a village on church land, appointed by the see
      When the day's office fees are drawn
      Then he is paid 19, the see is charged 19 and the lord of the village is charged nothing

    # test: ChurchBailiffTests.Grant_RefusesWithNotYourGift_WhenTheLordOfTheVillageGivesItsChurchBailiff
    # test: ChurchBailiffTests.TakeBack_RefusesTheLordOfTheVillage_WhenTheSeeGaveTheBailiffsPlace
    Scenario: The lord of the village neither gives a church bailiff's place nor takes it back
      Given the lord of a village on church land, with a retainer who could serve
      When he gives the vacant bailiff's place to his retainer
      Then he is refused: the office is not in his gift
      And he cannot take the place back from a bailiff the see appointed

    # test: ChurchBailiffTests.FillVacancies_LeavesAChurchBailiffVacant_EvenWhenTheLordOfTheVillageHasRetainers
    Scenario: A see appoints nobody unasked, so a church bailiff's place waits for a petition
      Given a vacant bailiff's place of a village on church land, whose lord has a retainer
      When the patrons fill their vacant offices
      Then the place stays vacant

    # test: ChurchBailiffTests.Review_KeepsAChurchBailiff_WhenTheVillageChangesItsLord
    # test: ChurchBailiffTests.Review_KeepsAChurchBailiff_WhenHisHouseIsAtWarWithTheLordOfTheVillage
    Scenario: A church bailiff answers to the see, whatever becomes of the lord of the village
      Given a bailiff of a village on church land, appointed by the see
      When the village passes to a new lord, or the bailiff's house goes to war with its lord
      Then the day's review leaves him in his place

  Rule: An officer whose office comes into a see's gift keeps it, and holds it of the see from then on

    # An office comes to a see when its village is made church land, or under a save made before
    # the bailiffs of church land answered to the sees. This is settled when the campaign is
    # mustered at each load, before the first review of the day.

    # test: ChurchBailiffTests.Review_VacatesAChurchBailiffALayLordGave_WhenNoSeeHasKeptHim
    Scenario: Left as he stood, the review would turn him out as an officer whose gift has passed
      Given a bailiff of a village on church land who was appointed by the lord of the village
      When the offices are reviewed and no see has kept him
      Then he leaves because of a new patron

    # test: SeesKeepOfficersUseCaseTests.Execute_HandsTheOfficerToTheSee_WhenALayLordGaveThePlaceOfAChurchBailiff
    # test: SeesKeepOfficersUseCaseTests.Execute_LeavesTheHolderAndTheDayHeTookThePlace_WhenItHandsHimToTheSee
    # test: SeesKeepOfficersUseCaseTests.Execute_HandsOverAnOfficerWhoseGrantWasNeverRecorded
    Scenario: The see keeps the bailiff a lay lord appointed
      Given a bailiff of a village on church land who was appointed by the lord of the village on day 3
      When the sees keep their officers
      Then he holds the place by grant of the see
      And he is still the holder, since day 3
      And a bailiff with no grant on record is kept the same way

    # test: SeesKeepOfficersUseCaseTests.Execute_HandsOverAShireOfficer_WhenHisShireHasComeUnderASee
    Scenario: A shire officer is kept too when his shire comes under a see
      Given a sheriff the Crown appointed, in a shire that is now church land under a see
      When the sees keep their officers
      Then he holds the place by grant of the see

    # test: SeesKeepOfficersUseCaseTests.Execute_LeavesALayBailiffWithHisLord
    # test: SeesKeepOfficersUseCaseTests.Execute_LeavesTheOfficeForTheReview_WhenItsGiftPassedToAnotherHouse
    # test: SeesKeepOfficersUseCaseTests.Execute_LeavesAVacantChurchOfficeVacant
    Scenario: Only a held office that has come to a see is touched
      Given a lay bailiff appointed by his lord, a lay bailiff whose village has a new lord, and a vacant church bailiff's place
      When the sees keep their officers
      Then none of the three is changed
      And the second is left for the review to empty

    # test: SeesKeepOfficersUseCaseTests.Execute_ReturnsHowManyOfficersTheSeesKept
    # test: SeesKeepOfficersUseCaseTests.Execute_KeepsNobodyAgain_WhenRunASecondTime
    Scenario: The officers kept are counted, once
      Given a church bailiff appointed by the lord of the village and a lay bailiff
      When the sees keep their officers
      Then one officer is counted
      And none is counted when it is done again

    # test: SeesKeepOfficersUseCaseTests.Review_KeepsTheOfficer_OnceTheSeeHasKeptHim
    # test: SeesKeepOfficersUseCaseTests.Accounts_ChargeTheSeeAndNoLongerTheLayLord_OnceTheSeeHasKeptTheOfficer
    Scenario: Once kept, he stays through the review and the see pays him
      Given a church bailiff appointed by the lord of the village, whom the see has kept
      When the offices are reviewed and the day's office fees are drawn
      Then he keeps his place
      And the see is charged 19 and the lord of the village nothing

  Rule: A shire office is in the gift of whoever governs the shire

    # test: OfficePatronsTests.PatronOf_IsTheCrown_ForShireOfficesInARoyalShire
    Scenario: The Crown appoints a royal shire's justice, sheriff and warden
      Given a royal shire
      When I ask whose gift its justice, sheriff or warden is
      Then it is the Crown's

    # test: OfficePatronsTests.PatronOf_IsThePalatineLord_ForShireOfficesInAPalatinate
    # test: OfficePatronsTests.PatronOf_IsTheCrown_WhenThePalatinateHasNoPalatineLord
    Scenario: The palatine lord appoints in a palatinate, or the Crown when there is none
      Given a county palatine with a palatine lord
      When I ask whose gift its justice, sheriff or warden is
      Then it is the palatine lord's
      And a palatinate with no palatine lord is in the Crown's gift

    # test: OfficePatronsTests.PatronOf_IsTheSee_ForShireOfficesInAnEcclesiasticalShire
    Scenario: The see appoints in a church shire
      Given a church shire held by the see of Ely
      When I ask whose gift its justice, sheriff or warden is
      Then it is the see's

    # test: OfficePatronsTests.PatronOf_IsNull_WhenTheShireIsUnknown
    # test: OfficePatronsTests.PatronOf_IsNull_WhenTheRealmHasNoCrown
    Scenario: With no such shire or no crown there is no patron
      Given an office of a shire the host does not know
      And a royal shire in a realm with no crown
      When I ask whose gift a sheriff's office is
      Then nobody's in either case

  # ---------------------------------------------------------------------------------------------
  # Offices: the register
  # ---------------------------------------------------------------------------------------------

  Rule: A house must be of the office's degree

    # test: OfficeRegisterTests.IsOfRank_IsTrue_ForAnyOfficeUpToKnight_WhenTheHouseHasNoLadderRecordAndNoPeerage
    Scenario: A lord-born house with no record counts as a knight's house
      Given a house whose head never climbed the ladder and which holds no title
      When I ask whether it is of rank for a sheriff's office
      Then it is

    # test: OfficeRegisterTests.IsOfRank_IsTrue_WhenTheHouseStandsExactlyAtTheMinimumRank
    # test: OfficeRegisterTests.IsOfRank_IsFalse_WhenTheHouseStandsJustBelowTheMinimumRank
    Scenario: The degree must reach the minimum exactly
      Given an esquire's house and a gentleman's house
      When I ask whether each is of rank for a steward's office
      Then the esquire's is and the gentleman's is not

    # test: OfficeRegisterTests.IsOfRank_IsFalse_ForACommonerHouse_EvenForABailiff
    Scenario: A commoner's house holds no office
      Given a house whose head is a commoner
      When I ask whether it is of rank for a bailiff's office
      Then it is not

    # test: OfficeRegisterTests.IsOfRank_IsTrue_WhenAPeerageLiftsTheHouseAboveTheMinimumRank
    Scenario: A peerage lifts a gentleman's house to a warden's rank
      Given a gentleman's house that holds a barony
      When I ask whether it is of rank for the warden of the marches
      Then it is

  Rule: A house may hold two offices, a house at war with the patron is barred, and no house serves a lesser one

    # test: OfficeRegisterTests.HasRoomFor_IsTrueBelowTwoOffices_AndFalseAtTwo
    # test: OfficeRegisterTests.HasRoomFor_IgnoresOfficesOfOtherHouses_Always
    Scenario Outline: Room for another office
      Given a house holds <held> offices
      When I ask whether it has room for another
      Then the answer is <room>

      Examples:
        | held | room  |
        | 0    | true  |
        | 1    | true  |
        | 2    | false |

    # test: OfficeRegisterTests.IsAtWarWith_IsTrue_WhenTheHousesAreAtWar_InEitherDirection
    # test: OfficeRegisterTests.IsAtWarWith_IsFalse_WhenTheHousesAreAtPeace
    Scenario: War is felt in both directions
      Given a house and a patron at war
      Then each is at war with the other
      And two houses at peace are not at war

    # test: OfficeRegisterTests.WouldServeUnder_IsTrueUnlessTheHouseIsOfGreaterDegreeThanThePatron
    # test: OfficeRegisterTests.WouldServeUnder_IsTrue_WhenNeitherHouseHasARecord
    Scenario Outline: A house serves under a patron of equal or greater degree only
      Given a house of degree "<house>" and a patron of degree "<patron>"
      When I ask whether the house would serve under the patron
      Then the answer is <serves>

      Examples:
        | house     | patron | serves |
        | Knight    | Knight | true   |
        | Knight    | Earl   | true   |
        | Gentleman | King   | true   |
        | Earl      | Knight | false  |
        | King      | Baron  | false  |

  Rule: Appointing and vacating write the office's terms

    # test: OfficeRegisterTests.Appoint_SetsTheHolderThePatronAndTheDayHeldSince_ForAnOfficeWithNoTerm
    # test: OfficeRegisterTests.Appoint_ReplacesTheSittingHolder_WhenTheOfficeWasFilled
    Scenario: An appointment records holder, patron and day
      Given a vacant bailiff's office and a sitting officer in another
      When a house is appointed on day 12
      Then it holds the office under the patron since day 12 with no term end
      And a sitting officer is replaced by the newcomer

    # test: OfficeRegisterTests.Appoint_EndsTheTermAYearLater_ForASheriff
    Scenario: A sheriff's term ends a year after his appointment
      Given a sheriff's office
      When a house is appointed on day 10
      Then the term ends on day 94

    # test: OfficeRegisterTests.Vacate_EmptiesTheOffice_AndKeepsItsIdentity
    Scenario: Vacating empties the holder, patron and dates
      Given a sheriff's office held by a house
      When the office is vacated
      Then it is still the same sheriff's office of the same shire, with no holder, no patron and no dates

    # test: OfficeRegisterTests.VacateGiftsOf_EmptiesTheOfficesThatPatronGave_AndReturnsHowManyThereWere
    # test: OfficeRegisterTests.VacateGiftsOf_LeavesWhatTheHouseHoldsOfAnotherPatron_Always
    # test: OfficeRegisterTests.VacateGiftsOf_LeavesTheOfficesThatPatronGaveToOtherHouses_Always
    Scenario: A house gives back the gifts of one patron only
      Given a house holds two offices of its old lord and one of the Crown, and another house holds one of that lord
      When the gifts of the old lord are taken back from the first house
      Then its two offices of the old lord are vacant
      And it keeps the Crown's office, and the other house keeps its own

    # test: PlaceNamesTests.Of_KeepsTheNameAsItIs_ForAProperNameOrAPairOfPlaces
    # test: PlaceNamesTests.Of_ReturnsWhatFollowsTheLastOf_WhenTheNameHasOne
    # test: PlaceNamesTests.Of_AddsTheArticle_WhenTheNameEndsInACommonNoun
    Scenario: A shire office is named for its place
      Given the shires "Kent", "Lordship of Gower" and "Cinque Ports"
      When their sheriffs are named
      Then they are the Sheriff of Kent, the Sheriff of Gower and the Sheriff of the Cinque Ports

    # test: PlaceNamesTests.Of_KeepsTheWholeName_WhenTheJurisdictionIsCalledALiberty
    # test: NamesTests.Office_NamesTheSheriffOfAChurchLiberty_AfterTheLibertyOrItsPlace
    # test: NamesTests.Office_NamesTheJusticeOfAChurchLiberty_AfterTheLiberty
    Scenario Outline: The officers of a church liberty are named after the liberty or its place
      Given the church shire "<shire>"
      When its sheriff is named
      Then he is the "<sheriff>"
      And the justice of the Liberty of St Edmund is the "Justice of the Peace of the Liberty of St Edmund"

      Examples:
        | shire                | sheriff                             |
        | Liberty of St Edmund | Sheriff of the Liberty of St Edmund |
        | Liberty of St Albans | Sheriff of the Liberty of St Albans |
        | Isle of Ely          | Sheriff of Ely                      |
        | Hexhamshire          | Sheriff of Hexhamshire              |
        | Soke of Peterborough | Sheriff of Peterborough             |
        | Islandshire          | Sheriff of Islandshire              |
        | Regality of Arbroath | Sheriff of Arbroath                 |

    # test: PlaceNamesTests.Of_WritesTheArticleSmall_WhenTheNameCarriesItsOwn
    # test: PlaceNamesTests.MarchOf_IsThePlaceItself_WhenThePlaceIsCalledAMarch
    # test: PlaceNamesTests.MarchOf_IsTheMarchesOfThePlace_WhenThePlaceIsNotCalledAMarch
    Scenario: A warden is named for his march
      Given the border shires "East March", "Cumberland" and "The Long Island"
      When their officers are named
      Then they are the Warden of the East March and the Warden of the Marches of Cumberland
      And the Sheriff of the Long Island

    # test: OfficeRegisterTests.VacateAllOf_EmptiesEveryOfficeOfTheHouse_AndReturnsHowManyThereWere
    # test: OfficeRegisterTests.VacateAllOf_LeavesTheOfficesOfOtherHousesAlone_Always
    # test: OfficeRegisterTests.VacateAllOf_ReturnsZero_WhenTheHouseHoldsNothing
    Scenario: A house can be stripped of every office
      Given a house holds two offices and another house holds one
      When all the offices of the first house are vacated
      Then two offices are reported emptied and the other house keeps its office
      And a house holding nothing loses zero offices

  # ---------------------------------------------------------------------------------------------
  # Offices: petitions
  # ---------------------------------------------------------------------------------------------

  Rule: The patron wants favour, more to turn out a sitting officer

    # test: PetitionOfficeUseCaseTests.FavourNeededFor_IsTheBaseFavour_ForAVacantOffice
    Scenario Outline: Favour wanted for a vacant office
      Given a vacant <office>
      When I ask what favour the patron wants
      Then it is <favour>

      Examples:
        | office                | favour |
        | bailiff               | 15     |
        | steward               | 30     |
        | constable             | 40     |
        | justice of the peace  | 30     |
        | sheriff               | 50     |
        | warden of the marches | 70     |

    # test: PetitionOfficeUseCaseTests.FavourNeededFor_IsTwentyMore_ForAFilledOffice
    Scenario Outline: Favour wanted for a filled office
      Given a <office> held by another house
      When I ask what favour the patron wants
      Then it is <favour>, twenty more than for a vacant one

      Examples:
        | office                | favour |
        | bailiff               | 35     |
        | steward               | 50     |
        | constable             | 60     |
        | justice of the peace  | 50     |
        | sheriff               | 70     |
        | warden of the marches | 90     |

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithFavourTooLow_WhenAVacantOfficeIsOneFavourShort
    # test: PetitionOfficeUseCaseTests.Execute_Appoints_WhenFavourIsExactlyWhatAVacantOfficeNeeds
    Scenario: Favour must reach the base exactly for a vacant office
      Given a vacant justice's office whose patron wants 30 favour
      When a hero with 29 favour petitions, and again with exactly 30
      Then the first is refused for too little favour
      And the second is appointed

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithFavourTooLow_WhenFavourWouldDoForAVacantOfficeButNotAFilledOne
    # test: PetitionOfficeUseCaseTests.Execute_TurnsOutTheSittingOfficer_WhenFavourIsExactlyTwentyAboveTheBase
    Scenario: A sitting officer is turned out only for twenty favour more
      Given a justice's office held by another house
      When a hero with 49 favour petitions, and again with exactly 50
      Then the first is refused for too little favour
      And the second is appointed and takes the office from the sitting officer

  Rule: Half the base favour is spent

    # test: PetitionOfficeUseCaseTests.FavourSpentOn_IsHalfTheBaseFavour_ForAVacantOffice
    Scenario Outline: Favour spent on a vacant office
      Given a vacant <office>
      When I ask what favour the petitioner would spend
      Then it is <favour>, half of what the patron wants

      Examples:
        | office                | favour |
        | bailiff               | 7      |
        | steward               | 15     |
        | constable             | 20     |
        | justice of the peace  | 15     |
        | sheriff               | 25     |
        | warden of the marches | 35     |

    # test: PetitionOfficeUseCaseTests.FavourSpentOn_IgnoresTheSupplantingMargin_ForAHeldOffice
    Scenario Outline: Favour spent on a held office is the same
      Given a <office> held by another house
      When I ask what favour the petitioner would spend
      Then it is <favour>, with no share of the twenty extra

      Examples:
        | office                | favour |
        | bailiff               | 7      |
        | sheriff               | 25     |
        | warden of the marches | 35     |

    # test: PetitionOfficeUseCaseTests.Execute_LeavesTheFavourMinusWhatTheOfficeCosts_WhenAppointedToAVacantOffice
    # test: PetitionOfficeUseCaseTests.Execute_LeavesTheFavourMinusWhatTheOfficeCosts_WhenSupplantingASittingOfficer
    Scenario: A petition leaves exactly the favour less what the office costs
      Given a hero with 100 favour petitions for a vacant justice's office, a vacant bailiff's office, and a filled sheriff's office
      When he is appointed each time
      Then each time he is left with 100 less the favour the office is said to cost

    # test: PetitionOfficeUseCaseTests.Execute_SpendsHalfTheBaseFavour_WhenAppointed
    Scenario: Appointment spends half of the base favour
      Given a hero with 100 favour petitions for a vacant justice's office
      When he is appointed
      Then 15 favour is spent and 85 remain

    # test: PetitionOfficeUseCaseTests.Execute_SpendsOnlyHalfTheBaseFavour_WhenSupplantingASittingOfficer
    Scenario: Supplanting does not spend the extra twenty
      Given a hero with 100 favour petitions for a filled sheriff's office
      When he is appointed
      Then 25 favour is spent and 75 remain

    # test: PetitionOfficeUseCaseTests.Execute_RoundsTheFavourSpentDown_WhenTheBaseFavourIsOdd
    Scenario: An odd base favour is halved downward
      Given a hero with 20 favour petitions for a vacant bailiff's office wanting 15
      When he is appointed
      Then 7 favour is spent and 13 remain

    # test: PetitionOfficeUseCaseTests.Execute_AppointsTheHouseUnderThePatron_AndStartsTheTerm
    Scenario: The appointment is made under the patron and starts the term
      Given a hero petitions for the sheriff's office on day 10
      When he is appointed
      Then his house holds it under the Crown since day 10, to day 94

    # test: PetitionOfficeUseCaseTests.Execute_AsksTheLordOfTheSettlement_ForASeatOffice
    Scenario: A seat office is asked of the lord of the settlement
      Given a town's lord and a hero with the favour he wants
      When the hero petitions for the steward's office
      Then he is appointed under that lord

  Rule: A petition is refused for the first reason that applies, in a fixed order

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithNoSuchOffice_WhenTheOfficeIsUnknown
    Scenario: No such office
      When a hero petitions for an office that does not exist
      Then the petition fails with no such office

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithNoPatron_WhenNobodyGovernsTheShire
    # test: PetitionOfficeUseCaseTests.Refusal_IsNoPatron_WhenThereIsNoPatron
    Scenario: No patron
      Given an office whose shire nobody governs
      When a hero petitions for it
      Then the petition fails with no patron

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithOwnGift_WhenThePetitionersHouseIsThePatron
    Scenario: Own gift
      Given an office in the gift of the petitioner's own house
      When the hero petitions for it
      Then the petition fails because it is his own gift

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithAlreadyYours_WhenThePetitionersHouseHoldsTheOffice
    Scenario: Already his
      Given the petitioner's house already holds the office
      When the hero petitions for it
      Then the petition fails because it is already his

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithRankTooLow_WhenTheHouseIsBelowTheOfficesDegree
    Scenario: Rank too low
      Given the petitioner's house is of commoner degree and the office is a bailiff's
      When the hero petitions for it
      Then the petition fails because his degree is too low

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithTooManyOffices_WhenTheHouseAlreadyHoldsTwo
    # test: PetitionOfficeUseCaseTests.Execute_AppointsTheHouse_WhenItHoldsOnlyOneOffice
    Scenario: Too many offices
      Given the petitioner's house holds two offices
      When the hero petitions for a third
      Then the petition fails because of the two-office limit
      But a house holding only one is appointed

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithPatronHostile_WhenTheHouseIsAtWarWithThePatron
    Scenario: Patron hostile
      Given the petitioner's house is at war with the patron
      When the hero petitions
      Then the petition fails because the patron is hostile

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithOwnGift_BeforeAlreadyYours
    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithAlreadyYours_BeforeRankTooLow
    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithRankTooLow_BeforeTooManyOffices
    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithTooManyOffices_BeforePatronHostile
    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithPatronHostile_BeforeFavourTooLow
    Scenario: Refusals come in order of precedence
      Given a petition that would fail for two reasons at once
      When the hero petitions
      Then the earlier reason in the order own gift, already his, rank, two-office limit, patron hostile, favour is given

    # test: PetitionOfficeUseCaseTests.Execute_ChangesNothing_WhenThePetitionIsRefused
    Scenario: A refused petition changes nothing
      Given a hero without enough favour
      When he petitions and is refused
      Then his favour is untouched and the office is still vacant

    # test: PetitionOfficeUseCaseTests.Refusal_IsNull_WhenThePetitionWouldSucceed
    # test: PetitionOfficeUseCaseTests.Refusal_ChangesNothing_WhenItWouldHaveSucceeded
    Scenario: A hero can ask in advance whether a petition would succeed
      Given a hero with enough favour for a vacant justice's office
      When the refusal is looked up without petitioning
      Then there is none, and neither favour nor office has changed

  # ---------------------------------------------------------------------------------------------
  # Offices: review and vacancies
  # ---------------------------------------------------------------------------------------------

  Rule: An office falls vacant when the term ends, the gift passes, or holder and patron go to war

    # test: ReviewOfficesUseCaseTests.Execute_ReturnsNothing_WhenEveryOfficeIsInOrder
    # test: ReviewOfficesUseCaseTests.Execute_SkipsVacantOffices_Always
    Scenario: Nothing happens to offices in order or already vacant
      Given an office held by a house in good standing and an office already vacant
      When the offices are reviewed
      Then no office falls vacant

    # test: ReviewOfficesUseCaseTests.Execute_VacatesWithTermEnded_WhenTheTermEndsExactlyToday
    # test: ReviewOfficesUseCaseTests.Execute_VacatesWithTermEnded_WhenTheTermEndedBeforeToday
    Scenario: The term ends on the day itself
      Given a sheriff appointed on day 10, whose term ends on day 94
      When the offices are reviewed on day 94, or on a later day
      Then he leaves office because his term ended

    # test: ReviewOfficesUseCaseTests.Execute_KeepsTheOfficer_WhenTheTermEndsTomorrow
    Scenario: The officer stays until the day the term ends
      Given a sheriff whose term ends on day 94
      When the offices are reviewed on day 93
      Then he keeps his office

    # test: ReviewOfficesUseCaseTests.Execute_VacatesWithNewPatron_WhenTheGiftHasPassedToAnotherHouse
    # test: ReviewOfficesUseCaseTests.Execute_VacatesWithNewPatron_WhenTheGiftHasNoPatronAnyMore
    # test: ReviewOfficesUseCaseTests.Execute_VacatesWithNewPatron_WhenTheLordOfTheSeatChanged
    Scenario: The officer leaves when the gift passes to a new patron
      Given an office appointed by one patron whose gift now lies with another, with nobody, or with a new lord of the seat
      When the offices are reviewed
      Then the officer leaves because of a new patron

    # test: ReviewOfficesUseCaseTests.Execute_VacatesWithAtWarWithPatron_WhenTheHolderIsAtWarWithThePatron
    Scenario: The officer leaves when he goes to war with his patron
      Given an officer whose house goes to war with the patron
      When the offices are reviewed
      Then the officer leaves because he is at war with his patron

    # test: ReviewOfficesUseCaseTests.Execute_VacatesWithTermEnded_BeforeNewPatron
    # test: ReviewOfficesUseCaseTests.Execute_VacatesWithNewPatron_BeforeAtWarWithPatron
    Scenario: Reasons to leave are given in order: term, new patron, war
      Given an officer whose term ended and whose gift also passed
      And another whose gift passed and who is also at war with his old patron
      When the offices are reviewed
      Then the first leaves because his term ended and the second because of a new patron

    # test: ReviewOfficesUseCaseTests.Execute_ReportsTheOfficeAsItStoodWhileHeld_WhenItFallsVacant
    # test: ReviewOfficesUseCaseTests.Execute_ReportsEveryOfficeThatFellVacant_AndKeepsTheOthers
    Scenario: The review reports each office as it stood while held
      Given three offices, one in order, one expired and one whose gift passed
      When the offices are reviewed
      Then two vacancies are reported, each naming the old holder and patron, and the third officer stays

  # ---------------------------------------------------------------------------------------------
  # Offices: filling vacancies
  # ---------------------------------------------------------------------------------------------

  Rule: A patron fills vacant offices from his own retainers, or failing them from the gentry of the shire, but never with a house greater than himself

    # test: FillVacanciesUseCaseTests.Execute_FillsTheOfficeWithARetainerOfThePatron_WhenOneQualifies
    # test: FillVacanciesUseCaseTests.Execute_ReturnsTheOfficesAsFilled_WithHolderAndPatron
    Scenario: A retainer is given the vacant office
      Given a vacant justice's office and a retainer of its patron
      When vacancies are filled on day 5
      Then the retainer holds the office under the patron since day 5
      And the filled office is reported

    # test: FillVacanciesUseCaseTests.Execute_StartsTheTerm_WhenTheOfficeHasOne
    Scenario: A filled sheriff's office has its term
      Given a vacant sheriff's office and a retainer of its patron
      When vacancies are filled on day 5
      Then the term ends on day 89

    # test: FillVacanciesUseCaseTests.Execute_FillsASeatOfficeFromTheRetainersOfTheLordOfTheSeat_WhenThereIsOne
    # test: FillVacanciesUseCaseTests.Execute_IgnoresTheRetainersOfOtherLords_WhenThePatronIsTheOnlyLordOfTheShire
    Scenario: Only the patron's own retainers are chosen
      Given a vacant bailiff's office in a village whose lord has a retainer
      And the Crown has a retainer of its own
      When vacancies are filled
      Then the lord's retainer is chosen, and the retainers of other lords never are

    # test: FillVacanciesUseCaseTests.Execute_ChoosesTheRetainerWithTheFewestOffices_WhenSeveralQualify
    Scenario: The retainer with the fewest offices is preferred
      Given two retainers, one of whom already holds an office
      When vacancies are filled
      Then the one with fewer offices is chosen

    # test: FillVacanciesUseCaseTests.Execute_ChoosesTheLowestId_WhenRetainersHoldEquallyManyOffices
    Scenario: Equal retainers are chosen by id
      Given three retainers holding the same number of offices
      When vacancies are filled
      Then the one with the lowest id is chosen

    # test: FillVacanciesUseCaseTests.Execute_SpreadsTheOfficesAmongRetainers_WhenSeveralAreVacant
    Scenario: Offices are spread among retainers
      Given two vacant offices and two retainers
      When vacancies are filled
      Then each retainer receives one

    # test: FillVacanciesUseCaseTests.Execute_SkipsTheExemptHouse_EvenWhenItWouldBeTheBestChoice
    # test: FillVacanciesUseCaseTests.Execute_LeavesTheOfficeVacant_WhenTheOnlyRetainerIsTheExemptHouseAndThePatronIsTheOnlyLordOfTheShire
    Scenario: The player's house is left out so that he has to ask
      Given the exempt house is the best-placed retainer
      When vacancies are filled with that house exempt
      Then another retainer is chosen
      And the office stays vacant when the exempt house is the only retainer

    # test: FillVacanciesUseCaseTests.Execute_SkipsARetainerBelowTheOfficesDegree_Always
    # test: FillVacanciesUseCaseTests.Execute_SkipsARetainerWithTwoOfficesAlready_Always
    # test: FillVacanciesUseCaseTests.Execute_SkipsARetainerAtWarWithThePatron_Always
    Scenario: A retainer must meet the same bars as a petitioner
      Given retainers who are below the degree, already hold two offices, or are at war with the patron
      When vacancies are filled
      Then each of them is skipped in favour of a qualified one

    # test: FillVacanciesUseCaseTests.Execute_LeavesTheOfficeVacant_WhenNoRetainerQualifiesAndThePatronIsTheOnlyLordOfTheShire
    # test: FillVacanciesUseCaseTests.Execute_LeavesTheOfficeVacant_WhenThePatronHasNoRetainersAndIsTheOnlyLordOfTheShire
    # test: FillVacanciesUseCaseTests.Execute_LeavesTheOfficeVacant_WhenThereIsNoPatron
    Scenario: The office stays vacant when nobody can fill it
      Given a shire in which the patron is the only lord of a seat
      And an office whose only retainer is a commoner, another whose patron has no retainers, and one with no patron
      When vacancies are filled
      Then nothing is filled

    # test: FillVacanciesUseCaseTests.Execute_NeverFillsTheOfficeOfASee_EvenWhenTheSeeHasRetainers
    # test: FillVacanciesUseCaseTests.Execute_NeverFillsTheOfficeOfASee_EvenWhenASeatLordIsFree
    Scenario: A see's offices are never filled by the AI
      Given a vacant sheriff's office in a church shire, with a retainer of the see and a lord of a seat of the shire
      When vacancies are filled
      Then the office stays vacant to whoever petitions

    # test: FillVacanciesUseCaseTests.Execute_AppointsTheLordOfASeatOfTheShire_WhenThePatronHasNoRetainers
    Scenario: A patron with no retainers turns to the gentry of the shire
      Given a vacant justice's office whose patron has no retainers, in a shire with a seat lorded by another house
      When vacancies are filled
      Then the lord of that seat holds the office under the patron

    # test: FillVacanciesUseCaseTests.Execute_PrefersARetainer_WhenASeatLordIsAlsoAvailable
    # test: FillVacanciesUseCaseTests.Execute_PrefersARetainerWithAnOfficeAlready_OverASeatLordWithNone
    Scenario: A retainer is preferred over the gentry, even one who holds an office already
      Given a vacant justice's office, a retainer of its patron who holds one office, and a seat lord who holds none
      When vacancies are filled
      Then the retainer is chosen

    # test: FillVacanciesUseCaseTests.Execute_TurnsToTheSeatLord_WhenTheOnlyRetainerIsFullyBooked
    Scenario: The gentry are asked when the retainers have no room
      Given a vacant justice's office, a retainer who already holds two offices, and a seat lord
      When vacancies are filled
      Then the seat lord is chosen

    # test: FillVacanciesUseCaseTests.Execute_DoesNotAppointThePatronToHisOwnOffice_WhenHeLordsOverASeatOfTheShire
    Scenario: A patron never appoints himself
      Given a vacant justice's office in a shire whose only seat is lorded by its patron
      When vacancies are filled
      Then the office stays vacant

    # test: FillVacanciesUseCaseTests.Execute_PassesOverASeatLordAtWarWithThePatron_WhenAnotherSeatLordIsFree
    # test: FillVacanciesUseCaseTests.Execute_LeavesTheOfficeVacant_WhenTheOnlySeatLordIsAtWarWithThePatron
    Scenario: A seat lord at war with the patron is passed over
      Given two seat lords of the shire, one at war with the patron
      When vacancies are filled
      Then the other is chosen, and if he is the only one the office stays vacant

    # test: FillVacanciesUseCaseTests.Execute_PassesOverTheExemptHouse_WhenItIsASeatLord
    Scenario: The player's house is left out of the gentry too
      Given the only seat lord of the shire is the exempt house
      When vacancies are filled with that house exempt
      Then the office stays vacant

    # test: FillVacanciesUseCaseTests.Execute_PassesOverASeatLordBelowTheOfficesDegree_Always
    # test: FillVacanciesUseCaseTests.Execute_PassesOverASeatLordWithTwoOfficesAlready_Always
    Scenario: A seat lord must meet the same bars as a retainer
      Given seat lords who are below the degree, or already hold two offices
      When vacancies are filled
      Then each of them is passed over

    # test: FillVacanciesUseCaseTests.Execute_IgnoresALordOfASeatInAnotherShire_Always
    Scenario: Only the gentry of the office's own shire are asked
      Given a vacant office whose patron has no retainers, and a lord of a seat in another shire
      When vacancies are filled
      Then nothing is filled

    # test: FillVacanciesUseCaseTests.Execute_ChoosesTheSeatLordWithTheFewestOffices_WhenSeveralLordSeats
    Scenario: The seat lord with the fewest offices is preferred
      Given two seat lords of the shire, one of whom already holds an office
      When vacancies are filled
      Then the one with fewer offices is chosen

    # test: FillVacanciesUseCaseTests.Execute_LeavesAHeldOfficeAlone_Always
    Scenario: Held offices are not touched
      Given an office already held and a retainer of its patron
      When vacancies are filled
      Then nothing is filled and the holder stays

    # test: FillVacanciesUseCaseTests.Execute_SkipsARetainerOfGreaterDegreeThanThePatron_AndTakesTheNextOne
    # test: FillVacanciesUseCaseTests.Execute_LeavesTheOfficeVacant_WhenTheOnlyRetainerIsOfGreaterDegreeThanThePatron
    Scenario: A king is not made a baron's constable
      Given a vacant office, a patron of knightly degree, and a retainer who is a king
      When vacancies are filled
      Then the king is passed over and another retainer takes the office
      And with no other retainer the office stays vacant

    # test: FillVacanciesUseCaseTests.Execute_AppointsARetainerOfEqualDegreeToThePatron_WhenHeQualifies
    # test: FillVacanciesUseCaseTests.Execute_AppointsARetainerOfLesserDegreeThanThePatron_WhenHeQualifies
    Scenario: A retainer of equal or lesser degree can still be appointed
      Given a vacant office and a retainer of the same degree as the patron, or of a lesser one
      When vacancies are filled
      Then the retainer holds the office

    # test: FillVacanciesUseCaseTests.Execute_PassesOverASeatLordOfGreaterDegreeThanThePatron_Always
    # test: FillVacanciesUseCaseTests.Execute_TurnsToALesserSeatLord_WhenAnotherSeatLordIsOfGreaterDegreeThanThePatron
    Scenario: A seat lord greater than the patron is passed over
      Given a vacant office whose patron has no retainers, and a seat lord who is a king
      When vacancies are filled
      Then the king is not appointed and a lesser seat lord takes the office

    # test: FillVacanciesUseCaseTests.Execute_AppointsASeatLordOfLesserDegreeThanThePatron_WhenHeQualifies
    Scenario: A seat lord lesser than the patron can be appointed
      Given a vacant office, a patron who is a king, and a knight lording over a seat of the shire
      When vacancies are filled
      Then the seat lord holds the office

    # test: FillVacanciesUseCaseTests.Execute_RaisesThePatronsGoodLordshipByTheRewardedChange_WhenHeAppointsAHouseHeRetains
    Scenario: A patron who gives an office to his own retainer is thought a better lord
      Given a vacant office and a retainer of the patron
      When vacancies are filled
      Then the patron's good lordship rises by 3 to 53

    # test: FillVacanciesUseCaseTests.Execute_RewardsThePatronAtMostThreeTimes_WhenHeAppointsMoreOfHisMenInOneRound
    Scenario: Only three appointments of his own men count in a round
      Given five vacant offices and six retainers of the patron
      When vacancies are filled
      Then all five are filled and the patron's good lordship is 59, not 65

    # test: FillVacanciesUseCaseTests.Execute_RewardsThePatronOnceForEachOfTheFirstThreeAppointments
    Scenario: Each of the first appointments counts once
      Given two vacant offices and two retainers of the patron
      When vacancies are filled
      Then the patron's good lordship is 56

    # test: FillVacanciesUseCaseTests.Execute_CountsTheRewardsAfresh_WhenItRunsAgainAWeekLater
    Scenario: The count starts afresh a week later
      Given a patron who appointed four of his men in one round and has four more vacant offices
      When vacancies are filled again a week later
      Then his good lordship is 68

    # test: FillVacanciesUseCaseTests.Execute_ChangesNoGoodLordship_WhenTheHouseAppointedIsGentryOfTheShireAndNotHisRetainer
    Scenario: Appointing a house of the shire's gentry who is not his retainer changes nothing
      Given a vacant office, a patron with no retainers and a knight lording over a seat of the shire
      When vacancies are filled
      Then the seat lord holds the office and the patron's good lordship is unchanged

    # test: FillVacanciesUseCaseTests.Execute_ChangesNoGoodLordship_WhenTheHouseAppointedIsTheRetainerOfAnotherLord
    Scenario: Appointing another lord's retainer rewards neither lord
      Given a vacant office and a seat lord who is the retainer of another lord
      When vacancies are filled
      Then neither lord's good lordship changes

    # test: FillVacanciesUseCaseTests.Execute_ChangesNoGoodLordship_WhenNothingIsAppointed
    Scenario: A patron who appoints nobody is not rewarded
      Given a vacant office and no house to take it
      When vacancies are filled
      Then the patron's good lordship is unchanged

    # test: FillVacanciesUseCaseTests.Execute_CountsTwoPatronsSeparately_WhenEachAppointsHisOwnMen
    Scenario: Two patrons are counted separately
      Given two shires with two patrons, each with four vacant offices and four retainers
      When vacancies are filled
      Then each patron's good lordship is 59

    # test: FillVacanciesUseCaseTests.Execute_LeavesTheOfficeVacant_WhenItsPatronIsTheExemptHouse
    # test: FillVacanciesUseCaseTests.Execute_StillFillsTheOfficesOfOtherPatrons_WhenOnePatronIsTheExemptHouse
    Scenario: The offices in the player's own gift are left for him to fill
      Given a vacant office whose patron is the exempt house, with a retainer of his who qualifies
      And a vacant office of another patron, with a retainer of his own
      When vacancies are filled with that house exempt
      Then the exempt patron's office stays vacant and his good lordship is unchanged
      And the other patron's office is filled

  # ---------------------------------------------------------------------------------------------
  # Offices: a patron who appoints by his own hand
  # ---------------------------------------------------------------------------------------------

    # test: FillVacanciesUseCaseTests.Execute_AppointsTheGentryInNobodysLivery_BeforeAnotherLordsMan
    Scenario: A patron with no man of his own prefers gentry who wear nobody's livery
      Given a vacant justice's office, and two lords of seats of the shire, of whom the first by id wears Lancaster's livery
      When the patrons fill their vacancies
      Then the house that wears nobody's livery is appointed

    # test: FillVacanciesUseCaseTests.Execute_AppointsAnotherLordsMan_WhenNoOtherHouseOfTheShireCanTakeTheOffice
    Scenario: Another lord's man is appointed when nobody else can take the office
      Given a vacant justice's office, and one lord of a seat of the shire, who wears Lancaster's livery
      When the patrons fill their vacancies
      Then he is appointed

  Rule: The houses a patron could give a vacant office to are his candidates, the same houses the weekly round chooses from

    # test: OfficeCandidatesTests.For_ListsARetainerOfThePatron
    Scenario: A retainer of the patron is a candidate
      Given a vacant justice's office and a retainer of its patron
      When I ask who the patron could give it to
      Then the retainer is listed

    # test: OfficeCandidatesTests.For_ListsTheRetainersBeforeTheGentryOfTheShire_EvenWhenTheyHoldMoreOffices
    Scenario: Retainers come before the gentry of the shire
      Given a retainer of the patron who holds one office, and a lord of a seat of the shire who holds none
      When I ask who the patron could give the office to
      Then the retainer is listed first and the seat lord second

    # test: OfficeCandidatesTests.For_PutsTheHouseWithTheFewestOfficesFirst_ThenTheLowestId
    Scenario: Among retainers the fewest offices come first, then the lowest id
      Given retainers "a", "b" and "c", of whom "a" holds one office
      When I ask who the patron could give the office to
      Then they are listed "b", "c", "a"

    # test: OfficeCandidatesTests.For_LeavesOutAHouseBelowTheOfficesDegree
    # test: OfficeCandidatesTests.For_LeavesOutAHouseThatHoldsTwoOfficesAlready
    # test: OfficeCandidatesTests.For_LeavesOutAHouseOfGreaterDegreeThanThePatron
    # test: OfficeCandidatesTests.For_LeavesOutAHouseAtWarWithThePatron
    Scenario: A candidate must meet the bars the weekly round applies
      Given houses that are below the office's degree, hold two offices already, are greater than the patron, or are at war with him
      When I ask who the patron could give the office to
      Then none of them is listed

    # test: OfficeCandidatesTests.For_NeverListsThePatronHimself_ThoughHeLordsOverASeatOfTheShire
    Scenario: A patron is never his own candidate
      Given a vacant office in a shire whose only seat is lorded by its patron
      When I ask who the patron could give the office to
      Then nobody is listed

    # test: OfficeCandidatesTests.For_ListsAHouseOnce_WhenItIsBothRetainerAndLordOfASeat
    Scenario: A house that is both retainer and gentry is listed once
      Given a retainer of the patron who also lords over a seat of the shire
      When I ask who the patron could give the office to
      Then the house is listed once

    # test: OfficeCandidatesTests.For_IgnoresTheRetainersOfOtherLordsAndTheGentryOfOtherShires
    Scenario: Other lords' retainers and other shires' gentry are not candidates
      Given a retainer of another lord and a lord of a seat in another shire
      When I ask who the patron could give the office to
      Then nobody is listed

    # test: OfficeCandidatesTests.For_PutsFirstTheHouseTheWeeklyRoundAppoints
    Scenario: The first candidate is the house the weekly round appoints
      Given a vacant office, two retainers of its patron and a seat lord
      When I note the first candidate and then vacancies are filled
      Then the office is held by that first candidate

    # test: OfficeCandidatesTests.For_ListsTheGentryInNobodysLiveryBeforeAnotherLordsMen_EvenWhenTheyHoldMoreOffices
    Scenario: Gentry in nobody's livery come before another lord's men
      Given a seat lord who wears nobody's livery and holds one office, and a seat lord in Lancaster's livery who holds none
      When I ask who the patron could give the office to
      Then the house in nobody's livery is listed first and Lancaster's man second

    # test: OfficeCandidatesTests.For_ListsHisOwnRetainersThenTheFreeGentryThenAnotherLordsMen
    Scenario: The patron's own men, then the free gentry, then another lord's men
      Given a retainer of the patron, a seat lord in nobody's livery and a seat lord in Lancaster's livery, whose ids run the other way
      When I ask who the patron could give the office to
      Then they are listed retainer, free gentry, Lancaster's man

    # test: OfficeCandidatesTests.BarTo_SaysAHouseHoldingTwoOfficesHasNoRoom
    Scenario: A house that holds two offices is told it has no room
      Given a retainer of the Crown who holds two offices already
      When the Crown asks why the house is no candidate for a vacant justice's office
      Then the bar is that it has no room, and it is not among the candidates

    # test: OfficeCandidatesTests.BarTo_SaysAGentlemansHouseIsOfTheWrongDegreeForAJusticesOffice
    Scenario: A gentleman's house is of the wrong degree for a justice's office
      Given a gentleman's house of the Crown's livery
      When the Crown asks why the house is no candidate for a vacant justice's office
      Then the bar is its degree

    # test: OfficeCandidatesTests.BarTo_IsNull_ForAHouseThePatronCouldAppoint
    Scenario: Nothing bars a house the patron could appoint
      Given a knight's house of the Crown's livery
      When the Crown asks why the house is no candidate for a vacant justice's office
      Then nothing bars it

  Rule: A patron gives a vacant office in his gift to a candidate of his own choosing

    # test: GrantOfficeUseCaseTests.Execute_AppointsTheHouseUnderThePatronFromTheDay_WhenItIsACandidate
    Scenario: A patron gives a vacant office to his retainer
      Given a vacant justice's office and a retainer of its patron
      When the patron gives him the office on day 5
      Then the retainer holds the office under the patron since day 5

    # test: GrantOfficeUseCaseTests.Execute_StartsTheTerm_WhenTheOfficeHasOne
    Scenario: A sheriff's office given by hand has its term
      Given a vacant sheriff's office and a retainer of its patron
      When the patron gives him the office on day 5
      Then the term ends on day 89

    # test: GrantOfficeUseCaseTests.Execute_LetsThePatronChooseACandidateWhoIsNotTheBest
    Scenario: The patron need not choose the first candidate
      Given a vacant office and retainers "a" and "b" of its patron
      When the patron gives the office to "b"
      Then "b" holds the office

    # test: GrantOfficeUseCaseTests.Execute_RaisesThePatronsGoodLordshipByThree_WhenTheHouseIsHisOwnRetainer
    Scenario: A patron who gives an office to his own retainer by hand is thought a better lord
      Given a vacant office and a retainer of the patron, who stands at 50
      When the patron gives him the office
      Then the patron's good lordship is 53

    # test: GrantOfficeUseCaseTests.Execute_ChangesNoGoodLordship_WhenTheHouseIsGentryOfTheShireAndNotHisRetainer
    Scenario: Giving an office to a house of the shire's gentry earns nothing
      Given a vacant office and a lord of a seat of the shire who is not the patron's retainer
      When the patron gives him the office
      Then he holds the office and the patron's good lordship is unchanged

    # test: GrantOfficeUseCaseTests.Execute_Refuses_WhenThereIsNoSuchOffice
    # test: GrantOfficeUseCaseTests.Execute_Refuses_WhenTheOfficeIsHeld
    # test: GrantOfficeUseCaseTests.Execute_Refuses_WhenTheOfficeIsInAnothersGift
    Scenario Outline: An office that is not his to give is refused
      Given an office that "<what>"
      When a patron tries to give it to a retainer of his
      Then he is refused as "<result>" and the office stays as it was

      Examples:
        | what                        | result       |
        | does not exist              | NoSuchOffice |
        | is held by another house    | NotVacant    |
        | is in another patron's gift | NotYourGift  |

    # test: GrantOfficeUseCaseTests.Execute_Refuses_WhenTheHouseIsNeitherHisRetainerNorGentryOfTheShire
    # test: GrantOfficeUseCaseTests.Execute_Refuses_WhenTheRetainerIsBelowTheOfficesDegree
    # test: GrantOfficeUseCaseTests.Execute_Refuses_WhenThePatronNamesHimself
    # test: GrantOfficeUseCaseTests.Execute_ChangesNoGoodLordship_WhenItRefuses
    Scenario: A house that is not a candidate is refused
      Given a vacant office in the patron's gift
      When he tries to give it to a stranger, to a retainer below its degree, or to himself
      Then he is refused as not a candidate, the office stays vacant
      And his good lordship is unchanged

  Rule: The Offices page names a vacant office in the player's gift once, with a Grant button for each house that could take it

    # test: OfficesInGiftSectionTests.RowsFor_NamesAVacantOfficeOnce_WhenSeveralHousesCouldTakeIt
    Scenario: One vacant office with three candidates does not read as three offices
      Given a vacant justice's office in the player's gift and three retainers who could take it
      When the offices in his gift are written out
      Then the first row is titled "Justice of the Peace of Essex"
      And the second and third rows are titled "Or give it to another house"

    # test: OfficesInGiftSectionTests.RowsFor_GivesEachCandidateAGrantButtonOfItsOwn
    Scenario: Every candidate keeps a Grant button of his own
      Given a vacant justice's office in the player's gift and retainers "clan_a", "clan_b" and "clan_c"
      When the offices in his gift are written out
      Then the rows carry the buttons "Grant to clan_a", "Grant to clan_b" and "Grant to clan_c"

    # test: OfficesInGiftSectionTests.RowsFor_WritesTheFeeOnlyOnTheRowThatNamesTheOffice
    Scenario: The fee is written once, beside the office's name
      Given a vacant justice's office in the player's gift and three retainers who could take it
      When the offices in his gift are written out
      Then the first row reads "2500 a year" and the other two carry no figure

    # test: OfficesInGiftSectionTests.RowsFor_SaysVacantOnce_AndDescribesEveryCandidate
    Scenario: The office is called vacant once and every candidate is described
      Given a vacant justice's office in the player's gift and retainers "clan_a", "clan_b" and "clan_c"
      When the offices in his gift are written out
      Then the first row reads "Vacant. clan_a, your retainer, holds 0 offices."
      And the next rows read "clan_b, your retainer, holds 0 offices." and "clan_c, your retainer, holds 0 offices."

    # test: OfficesInGiftSectionTests.RowsFor_ShowsThreeCandidatesAtMost
    Scenario: Three candidates are shown at most
      Given a vacant justice's office in the player's gift and four retainers who could take it
      When the offices in his gift are written out
      Then the office has three rows

    # test: OfficesInGiftSectionTests.RowsFor_WritesNoOtherChoice_WhenOneHouseAloneCouldTakeTheOffice
    Scenario: A single candidate has the office's own row and no other
      Given a vacant justice's office in the player's gift and one retainer who could take it
      When the offices in his gift are written out
      Then the office has one row, titled with its name

    # test: OfficesInGiftSectionTests.RowsFor_NamesEachOfficeOnce_WhenTwoOfficesAreVacant
    Scenario: Two vacant offices are each named once
      Given a vacant sheriff's office and a vacant justice's office in the player's gift, and two retainers who could take either
      When the offices in his gift are written out
      Then the rows are titled "Sheriff of Essex", "Or give it to another house", "Justice of the Peace of Essex", "Or give it to another house"

    # test: OfficesInGiftSectionTests.RowsFor_KeepsTheOfficesNameAndFee_WhenNobodyCouldTakeIt
    Scenario: A vacant office nobody could take keeps its name and fee and has no button
      Given a vacant justice's office in the player's gift and no house that could take it
      When the offices in his gift are written out
      Then its one row is titled "Justice of the Peace of Essex", reads "2500 a year" and has nothing to press

    # test: OfficesInGiftSectionTests.RowsFor_NamesARetainerWhoCanTakeNoVacantOffice_AndWhy
    Scenario: A retainer who can take no vacant office is named, with the reason
      Given a vacant justice's office in the player's gift and retainers "clan_a", "clan_b" and "clan_c"
      And "clan_b" holds two offices of another's gift, and "clan_c" is at war with the player
      When the offices in his gift are written out
      Then the last row is titled "Retainers not offered"
      And it reads "clan_b holds 2 offices already. clan_c is at war with you."

    # test: OfficesInGiftSectionTests.RowsFor_NamesNoRetainer_WhenEachCouldTakeAVacantOffice
    Scenario: No retainer is named when each could take a vacant office
      Given a vacant justice's office in the player's gift and retainers "clan_a" and "clan_b"
      When the offices in his gift are written out
      Then no row is titled "Retainers not offered"

  Rule: A patron who takes back an office he gave is thought the worse of, by at least what the gift earned him

    # test: TakeBackOfficeUseCaseTests.Execute_VacatesTheOffice_WhenThePatronGaveIt
    Scenario: A patron takes back an office he gave
      Given an office the patron gave to a house
      When he takes it back
      Then the office is vacant and no longer anybody's grant

    # test: TakeBackOfficeUseCaseTests.Execute_LowersThePatronsGoodLordshipByFour_WhenHeTakesAnOfficeBack
    # test: TakeBackOfficeUseCaseTests.Execute_CostsTheSame_WhenTheHolderIsNotHisRetainer
    Scenario: Taking back an office costs 4 points of good lordship, whoever held it
      Given a patron at 50 who gave an office to his retainer, or to a house that is not his retainer
      When he takes it back
      Then his good lordship is 46

    # test: TakeBackOfficeUseCaseTests.Execute_KeepsTheHolderInHisLivery_WhenTheOfficeIsTakenBack
    Scenario: Taking back an office is not dismissing the retainer
      Given a retainer who holds an office of his lord's gift
      When the lord takes the office back
      Then the retainer still wears his livery

    # test: TakeBackOfficeUseCaseTests.Execute_Refuses_WhenThereIsNoSuchOffice
    # test: TakeBackOfficeUseCaseTests.Execute_Refuses_WhenNobodyHoldsTheOffice
    # test: TakeBackOfficeUseCaseTests.Execute_Refuses_WhenAnotherPatronGaveTheOffice
    # test: TakeBackOfficeUseCaseTests.Execute_Refuses_WhenThePatronHoldsTheOfficeHimself
    Scenario Outline: An office that is not his to take back is refused, at no cost to his name
      Given an office that "<what>"
      When the patron tries to take it back
      Then he is refused as "<result>", the office stays as it was and his good lordship is unchanged

      Examples:
        | what                | result       |
        | does not exist      | NoSuchOffice |
        | nobody holds        | NotHeld      |
        | another patron gave | NotYourGrant |
        | he holds himself    | OwnOffice    |

    # test: TakeBackOfficeUseCaseTests.Execute_CostsAtLeastWhatRewardingARetainerEarned_WhenTheOfficeIsGivenAndTakenBack
    # test: TakeBackOfficeUseCaseTests.Execute_NeverLeavesThePatronsNameHigher_WhenHeGivesAndTakesBackAgainAndAgain
    Scenario Outline: Giving an office and taking it back never raises a name
      Given a patron at <start> with a vacant office and a retainer
      When he gives the retainer the office and takes it back, five times over
      Then his good lordship is lower after every round than before it

      Examples:
        | start |
        | 50    |
        | 99    |
        | 100   |

    # test: TakeBackOfficeUseCaseTests.Execute_LeavesTheOfficeForThePatronToFill_WhenHeIsTheExemptHouseOfTheWeeklyRound
    Scenario: An office the player took back waits for him to give it again
      Given the exempt house took back an office it gave, and still has a retainer who qualifies
      When vacancies are filled with that house exempt
      Then the office stays vacant

  # ---------------------------------------------------------------------------------------------
  # Offices: fees
  # ---------------------------------------------------------------------------------------------

  Rule: A patron pays his officers a fee, a day's eighty-fourth of the yearly fee

    # test: OfficeAccountsTests.Draw_ReturnsNothing_WhenThereAreNoOffices
    # test: OfficeAccountsTests.Draw_SkipsVacantOffices_Always
    # test: OfficeAccountsTests.Draw_SkipsAnOfficeWithNoPatron_Always
    Scenario: No fee without a holder and a patron
      Given no offices, or a vacant office, or a held office with no patron
      When the office fees are drawn
      Then no line is drawn

    # test: OfficeAccountsTests.Draw_PaysTheHolderTheFeeAndChargesThePatron_ForEachKind
    Scenario Outline: The daily fee of each office
      Given a <office> held by a house under a patron
      When the office fees are drawn
      Then the holder is paid <fee> and the patron charged the same

      Examples:
        | office                | fee |
        | bailiff               | 19  |
        | steward               | 48  |
        | constable             | 60  |
        | justice of the peace  | 30  |
        | sheriff               | 71  |
        | warden of the marches | 143 |

    # test: OfficeAccountsTests.Draw_DrawsTwoLinesForEachHeldOffice_WhenSeveralAreHeld
    Scenario: Two lines for every held office
      Given two held offices and one vacant
      When the office fees are drawn
      Then four lines are drawn and each patron is charged for his own officer

    # test: OfficeAccountsTests.Draw_ChargesASee_WhenTheSeeIsThePatron
    Scenario: A see pays its officers
      Given a justice appointed by the see of Ely
      When the office fees are drawn
      Then the see is charged 30

  # ---------------------------------------------------------------------------------------------
  # Offerings to a see
  # ---------------------------------------------------------------------------------------------

  Rule: A hero buys a see's favour with an offering of a thousand gold, which the see notices once a week

    # test: MakeOfferingUseCaseTests.Cost_IsOneThousandGold_Always
    Scenario: An offering costs a thousand gold
      When we ask what an offering costs
      Then it is 1000 gold

    # test: MakeOfferingUseCaseTests.Execute_ReturnsOffered_WhenTheHeroCanAffordTheCost
    # test: MakeOfferingUseCaseTests.Execute_TakesTheCostFromTheHero_WhenTheOfferingIsMade
    Scenario: A hero with the gold makes his offering
      Given a hero with 1500 gold and a see of York
      When he makes an offering to the see
      Then the offering is made
      And the hero has 500 gold left

    # test: MakeOfferingUseCaseTests.Execute_AddsTheCostToTheSeesTreasury_WhenTheOfferingIsMade
    # test: MakeOfferingUseCaseTests.Execute_AddsToWhatTheSeeAlreadyHolds_WhenItsTreasuryIsNotEmpty
    Scenario: The gold goes into the see's treasury
      Given a see whose treasury already holds 250 gold
      When a hero makes an offering to it
      Then the treasury holds 1250 gold

    # test: MakeOfferingUseCaseTests.Execute_RecordsAnOfferingDeed_WhenTheOfferingIsMade
    # test: MakeOfferingUseCaseTests.Execute_RaisesFavourWithTheSeeByFive_WhenTheOfferingIsMade
    Scenario: The offering is remembered and earns five favour
      Given a hero with 20 favour with the see of York
      When he makes an offering to the see
      Then an offering is entered among his deeds
      And his favour with the see is 25

    # test: MakeOfferingUseCaseTests.Execute_ClampsFavourAtOneHundred_WhenTheHeroIsAlmostInTheSeesGoodGraces
    Scenario: Favour with a see never passes one hundred
      Given a hero with 98 favour with the see of York
      When he makes an offering to the see
      Then his favour with the see is 100

    # test: MakeOfferingUseCaseTests.Execute_ReturnsOffered_WhenTheHeroHasExactlyTheCost
    Scenario: A hero with exactly a thousand gold can make the offering
      Given a hero with exactly 1000 gold
      When he makes an offering to the see
      Then the offering is made
      And the hero has no gold left

    # test: MakeOfferingUseCaseTests.Execute_ReturnsCannotAfford_WhenTheHeroIsOneGoldShort
    # test: MakeOfferingUseCaseTests.Execute_ChangesNothing_WhenTheHeroCannotAfford
    Scenario: A hero one gold short cannot make the offering
      Given a hero with 999 gold
      When he makes an offering to the see
      Then he cannot afford it
      And his gold, the see's treasury, his deeds and his favour are all unchanged

    # test: MakeOfferingUseCaseTests.Execute_ReturnsNotASee_WhenNoShireHasThatSee
    # test: MakeOfferingUseCaseTests.Execute_ReturnsNotASee_WhenThePatronIsAHouse
    # test: MakeOfferingUseCaseTests.Execute_ReturnsNotASee_WhenThereAreNoShires
    Scenario: Only a see can be offered to
      Given a realm whose only see is York
      When a hero makes an offering to a see nobody has heard of, to a house, or where there are no shires
      Then it is not a see

    # test: MakeOfferingUseCaseTests.Execute_ChangesNothing_WhenThePatronIsNotASee
    Scenario: A refused offering to a non-see changes nothing
      Given a hero with 5000 gold
      When he makes an offering to a see nobody has heard of
      Then his gold, any treasury and his deeds are unchanged

    # test: MakeOfferingUseCaseTests.Execute_ReturnsNotASee_BeforeItChecksTheGold_WhenBothFail
    Scenario: A see that does not exist is reported before the hero's poverty
      Given a hero with no gold
      When he makes an offering to a see nobody has heard of
      Then it is not a see

    # test: MakeOfferingUseCaseTests.Execute_AcceptsAnOfferingToAnySee_WhenSeveralShiresHaveOne
    Scenario: Each see has its own treasury
      Given the sees of York and Durham
      When a hero makes an offering to Durham
      Then Durham's treasury holds 1000 gold and York's holds nothing

    # test: MakeOfferingUseCaseTests.IntervalDays_IsSeven_Always
    Scenario: A see notices one offering a week
      When we ask how long a see waits between a hero's offerings
      Then it is 7 days

    # test: MakeOfferingUseCaseTests.Execute_ReturnsTooSoon_WhenTheHeroOffersAgainTheNextDay
    # test: MakeOfferingUseCaseTests.Execute_ReturnsTooSoon_WhenTheHeroOffersAgainOnTheSixthDay
    Scenario: A second offering within a week is refused as too soon
      Given a hero with 2500 gold who made an offering to the see of York on day 12
      When he makes another on day 13, and again on day 18
      Then both are refused as too soon

    # test: MakeOfferingUseCaseTests.Execute_TakesNoGoldAndDepositsNothing_WhenTheOfferingIsTooSoon
    # test: MakeOfferingUseCaseTests.Execute_RecordsNoSecondDeedAndNoFavour_WhenTheOfferingIsTooSoon
    Scenario: A refused offering takes no gold, deposits nothing and records no deed
      Given a hero with 2500 gold who made an offering to the see of York on day 12
      When he makes another on day 13
      Then he has 1500 gold, the treasury holds 1000 gold, he has one offering among his deeds and 5 favour with the see

    # test: MakeOfferingUseCaseTests.Execute_ReturnsOffered_OnTheSeventhDayAfterTheLastOffering
    Scenario: The see notices him again on the seventh day
      Given a hero with 2500 gold who made an offering to the see of York on day 12
      When he makes another on day 19
      Then the offering is made, the treasury holds 2000 gold and his favour with the see is 10

    # test: MakeOfferingUseCaseTests.Execute_CountsTheWeekFromTheLatestOffering_WhenTheHeroHasOfferedTwice
    Scenario: The week is counted from his latest offering
      Given a hero with 5000 gold who made offerings to the see of York on days 12 and 19
      When he makes another on day 25
      Then it is too soon

    # test: MakeOfferingUseCaseTests.Execute_ReturnsTooSoonBeforeCheckingTheGold_WhenBothFail
    Scenario: Too soon is reported before the hero's poverty
      Given a hero with exactly 1000 gold who made an offering to the see of York on day 12
      When he makes another on day 13
      Then it is too soon

    # test: MakeOfferingUseCaseTests.Execute_ReturnsCannotAfford_WhenAWeekHasPassedButTheGoldIsGone
    Scenario: A week later he must still have the gold
      Given a hero with 1500 gold who made an offering to the see of York on day 12
      When he makes another on day 19
      Then he cannot afford it

    # test: MakeOfferingUseCaseTests.Execute_ReturnsOffered_WhenTheHeroOffersToAnotherSeeTheNextDay
    # test: MakeOfferingUseCaseTests.Execute_ReturnsOffered_WhenAnotherHeroOffersToTheSameSeeTheNextDay
    Scenario: The week is kept per hero and per see
      Given the sees of York and Durham and a hero who made an offering to York on day 12
      When he offers to Durham on day 13, and another hero offers to York on day 13
      Then both offerings are made

    # test: MakeOfferingUseCaseTests.DaysToWait_IsZero_WhenTheHeroHasNeverOffered
    Scenario: A hero who never offered has no wait
      Given a see of York and a hero who has never made an offering
      When we ask how many days he must wait
      Then it is 0

    # test: MakeOfferingUseCaseTests.DaysToWait_CountsDown_WhenTheHeroOfferedRecently
    # test: MakeOfferingUseCaseTests.DaysToWait_RoundsUp_WhenPartOfADayRemains
    Scenario: The wait counts down by the day, rounded up
      Given a hero who made an offering to the see of York on day 12
      When we ask how many days he must wait on day 12, 13, 18 and 18.5
      Then it is 7, 6, 1 and 1

    # test: MakeOfferingUseCaseTests.DaysToWait_IsZero_OnceAWeekHasPassed
    # test: MakeOfferingUseCaseTests.DaysToWait_IsZero_ForAnotherSee
    # test: MakeOfferingUseCaseTests.DaysToWait_IsZero_ForAnotherHero
    Scenario: The wait is over after a week and never applies to another see or hero
      Given a hero who made an offering to the see of York on day 12
      When we ask how many days he must wait on day 19, for another see on day 13, and for another hero on day 13
      Then it is 0 each time

  # ---------------------------------------------------------------------------------------------
  # Accounts
  # ---------------------------------------------------------------------------------------------

  Rule: A yearly sum falls due in daily pieces of an eighty-fourth

    # test: DailyRateTests.Of_DividesTheYearsSumByEightyFourDays_AndRoundsToTheNearestCoin
    Scenario Outline: A yearly sum per day
      When a yearly sum of <annual> is turned into a daily one
      Then <daily> falls due each day

      Examples:
        | annual | daily |
        | 0      | 0     |
        | 84     | 1     |
        | 8400   | 100   |
        | 1600   | 19    |
        | 4000   | 48    |
        | 12000  | 143   |

    # test: DailyRateTests.Of_RoundsToTheNearestCoin_AroundAHalf
    Scenario Outline: The daily sum rounds to the nearest coin
      When a yearly sum of <annual> is turned into a daily one
      Then <daily> falls due each day

      Examples:
        | annual | daily |
        | 41     | 0     |
        | 43     | 1     |

    # test: DailyRateTests.Of_RoundsAnExactHalfAwayFromZero_WhenTheDayHasHalfACoin
    Scenario Outline: Half a coin a day rounds away from zero
      When a yearly sum of <annual> is turned into a daily one
      Then <daily> falls due each day

      Examples:
        | annual | daily |
        | 42     | 1     |
        | 126    | 2     |
        | 210    | 3     |
        | -42    | -1    |
        | -126   | -2    |
        | -210   | -3    |

    # test: DailyRateTests.Of_IsNegative_ForAYearlySumOwed
    Scenario: A sum owed stays owed
      When a yearly debt of 1600 is turned into a daily one
      Then 19 is owed each day

  Rule: The account book sums the day's lines per party and kind

    # test: AccountBookTests.LinesOf_ReturnsNothing_WhenTheBookIsEmpty
    # test: AccountBookTests.NetOf_IsZero_ForAPartyWithNoLines
    # test: AccountBookTests.Parties_IsEmpty_WhenTheBookIsEmpty
    Scenario: An empty book has no lines, no parties and no net
      Given an account book nothing was drawn up in
      Then a party has no lines and a net of zero and the book lists no parties

    # test: AccountBookTests.Replace_SumsTheLinesOfAKind_ForAParty
    Scenario: Lines of the same kind are summed
      Given two manor rent lines of 30 and 12 for one house
      When the accounts are drawn up
      Then the house has one manor rents line of 42

    # test: AccountBookTests.Replace_KeepsTheKindsApart_ForAParty
    Scenario: Lines of different kinds stay apart
      Given a manor rents line and a manor rents paid line for one house
      When the accounts are drawn up
      Then the house has both lines

    # test: AccountBookTests.Replace_KeepsThePartiesApart_WhenTheyShareAKind
    Scenario: Parties stay apart
      Given office fee lines for two houses
      When the accounts are drawn up
      Then each house has its own sum and both are listed as parties

    # test: AccountBookTests.Replace_DropsZeroLines_Always
    # test: AccountBookTests.Replace_LeavesOutAPartyWhoseLinesAreAllZero_Always
    Scenario: Zero lines are dropped
      Given a zero line beside a real one, and a house with nothing but zero lines
      When the accounts are drawn up
      Then only the real line is kept and the idle house is not a party

    # test: AccountBookTests.Replace_LeavesNoLine_WhenTwoLinesOfAKindCancel
    Scenario: Two lines of a kind that cancel leave nothing
      Given a manor rents line of 5 and another of minus 5 for one house
      When the accounts are drawn up
      Then the house has no line and a net of zero

    # test: AccountBookTests.Replace_KeepsTheOtherKinds_WhenOneKindCancels
    Scenario: A kind that cancels does not take the others with it
      Given manor rents lines of 5 and minus 5 and an office fees line of 9 for one house
      When the accounts are drawn up
      Then the house has only the office fees line of 9

    # test: AccountBookTests.Replace_LeavesOutAPartyWhoseEveryLineCancels_WhenTheLinesMeetAfterSumming
    Scenario: A house whose every kind cancels is not a party
      Given one house whose manor rents and office fees both cancel, and another that takes 3
      When the accounts are drawn up
      Then only the second house is listed as a party

    # test: AccountBookTests.Replace_DoesNotCancelAcrossParties_WhenTheyShareAKind
    Scenario: Houses do not cancel each other's lines
      Given one house taking 5 in manor rents and another paying 5 in manor rents
      When the accounts are drawn up
      Then each house keeps its own sum and both are listed as parties

    # test: AccountBookTests.Replace_DoesNotCancelAcrossKinds_WhenAPartyHasBoth
    Scenario: Different kinds that net to zero are both kept
      Given a house taking 5 in manor rents and paying 5 in manor rents paid
      When the accounts are drawn up
      Then the house keeps both lines, its net is zero and it is listed as a party

    # test: AccountBookTests.NetOf_SumsIncomeAndOutgoings_ForAParty
    # test: AccountBookTests.NetOf_IsNegative_WhenAPartyPaysMoreThanItTakes
    Scenario: The net is income less outgoings
      Given a house takes 100 and pays 30 and 25, and another only pays 30
      When the accounts are drawn up
      Then the first nets 45 and the second nets minus 30

    # test: AccountBookTests.Replace_ForgetsTheOldBook_WhenCalledAgain
    # test: AccountBookTests.Replace_EmptiesTheBook_WhenGivenNoLines
    Scenario: Each day's accounts replace the last
      Given a book already drawn up
      When it is drawn up again from different lines, or from none
      Then only the new lines remain

  Rule: Closing the day draws up the accounts, and only a see is paid into a treasury

    # test: CloseDayUseCaseTests.DrawUp_PutsTheLinesOfEverySourceInTheBook_SummedPerPartyAndKind
    Scenario: Every source feeds the book
      Given two sources of accounts that both pay one house
      When the accounts are drawn up
      Then the book sums both sources for that house

    # test: CloseDayUseCaseTests.DrawUp_KeepsTheDayTheBookWasDrawnUpOn_UntilTheNextDrawing
    Scenario: The book says which day its figures are for
      Given the book was drawn up on day 91, and an office was granted later that day
      When the date has turned but the daily round has not yet come
      Then the book still says it was drawn up on day 91 and shows no fee for the new office
      And once the round closes day 92 the book says day 92

    # test: CloseDayUseCaseTests.DrawUp_DepositsNothing_EvenForASee
    Scenario: Drawing up after a load pays nobody
      Given a source that pays the see of Ely 150
      When the accounts are only drawn up
      Then the book shows 150 for the see but its treasury is still empty

    # test: CloseDayUseCaseTests.DrawUp_ReplacesYesterdaysBook_WhenRunAgain
    Scenario: Drawing up twice does not double the book
      Given a source that pays a house 30
      When the accounts are drawn up twice
      Then the house nets 30

    # test: CloseDayUseCaseTests.Execute_DepositsTheNetOfASeeInItsTreasury_Always
    Scenario: A see's net goes to its treasury
      Given a source that pays the see 150 and charges it 30
      When the day is closed
      Then the see's treasury holds 120

    # test: CloseDayUseCaseTests.Execute_DepositsNothingForAHouse_AndStillBooksIt
    Scenario: A house is booked but not deposited
      Given a source that pays a house 30
      When the day is closed
      Then the book shows 30 for the house and no treasury received anything

    # test: CloseDayUseCaseTests.Execute_DepositsAgainEachDay_WhenRunOnSeveralDays
    Scenario: A see is paid each day it is closed
      Given a source that pays the see 150
      When the day is closed twice
      Then the see's treasury holds 300

    # test: CloseDayUseCaseTests.Execute_DepositsNothing_WhenTheSeeHasNoAccounts
    Scenario: A see with no accounts gets nothing
      Given a source that draws nothing
      When the day is closed
      Then the treasury is empty and the book has no parties

    # test: CloseDayUseCaseTests.Execute_DepositsTheFarmLessOfficeFees_ThroughTheWholeRig
    Scenario: A see nets the farm of its shire less the fees of its officers
      Given a church shire where a lord's town yields 1000 tax a day and the see has appointed a justice
      When the day is closed with every source of accounts
      Then the see's treasury holds 150 of farm less 30 of fee, which is 120
      And the justice is booked 30

  Rule: A lord pays no farm and no douceur to a house he is at war with

    # test: ShireFarmHostilityTests.Draw_TakesNoFarm_FromALordAtWarWithTheGovernor
    Scenario: No farm goes to an enemy governor
      Given a royal shire whose Crown is at war with the lord of its town
      When the day's accounts are drawn
      Then no farm is paid and none is received

    # test: ShireFarmHostilityTests.Draw_GivesTheSheriffNoCut_WhenTheLordPaysNoFarmToAnEnemyGovernor
    Scenario: The sheriff has no cut of a farm that is not paid
      Given a royal shire with a sheriff, whose Crown is at war with the lord of its town
      When the day's accounts are drawn
      Then the sheriff has no profits

    # test: ShireFarmHostilityTests.Draw_StillTakesTheFarm_FromALordOfAnotherRealmAtPeaceWithTheGovernor
    Scenario: A lord of another realm at peace still pays the farm
      Given a royal shire whose town is held by a lord of another realm, at peace with its Crown
      When the day's accounts are drawn
      Then he pays 150 of 1000 in farm and the Crown receives it

    # test: ShireFarmHostilityTests.Draw_TakesTheFarmForASee_FromALordAtWarWithTheCrown
    Scenario: A see is at war with nobody
      Given a church shire whose see governs it, and a lord of its town at war with the Crown
      When the day's accounts are drawn
      Then the see receives its 150 in farm

    # test: ShireFarmHostilityTests.Draw_TakesNoDouceur_FromALordAtWarWithTheDominantHouse
    Scenario: No douceur goes to an enemy
      Given a shire dominated by a house that is at war with the lord of its town
      When the day's accounts are drawn
      Then no douceur is paid and none is received

    # test: ShireFarmHostilityTests.Draw_StillTakesTheFarm_FromALordAtWarWithTheDominantHouseOnly
    Scenario: War with the dominant house does not stop the farm
      Given a shire dominated by a house that is at war with the lord of its town
      When the day's accounts are drawn
      Then the lord still pays the Crown its 150 in farm

    # test: ShireFarmHostilityTests.Draw_StillTakesDouceurs_FromALordAtWarWithTheGovernorOnly
    Scenario: War with the governor does not stop the douceurs
      Given a shire dominated by one house, whose Crown is at war with the lord of its town
      When the day's accounts are drawn
      Then the lord pays the dominant house 50 in douceurs and no farm

  Rule: A see pays its officers out of the day's takings and its treasury, and no more

    # test: SeeFeeReliefTests.Execute_PaysTheFeeInFull_WhenTheDaysFarmCoversIt
    Scenario: A see with the means pays in full
      Given a see with an empty treasury, a farm of 150 and a justice at 30 a day
      When the day is closed
      Then the justice is paid 30 and the see keeps 120

    # test: SeeFeeReliefTests.Execute_PaysNoFee_WhenTheSeeHasNeitherFarmNorTreasure
    Scenario: A see with nothing pays nothing
      Given a see with an empty treasury and no farm, and a justice at 30 a day
      When the day is closed
      Then the justice is paid nothing and the treasury stays at nothing

    # test: SeeFeeReliefTests.Execute_CutsEveryFeeOfTheSeeInTheSameProportion_WhenItCannotPayThemAll
    Scenario: Every fee is cut in the same proportion
      Given a see with a farm of 60 and fees of 30 and 143 a day to pay
      When the day is closed
      Then the justice is paid 10 and the warden 49

    # test: SeeFeeReliefTests.Execute_ChargesTheSeeOnlyWhatItPaid_WhenTheFeesAreCut
    Scenario: The see is charged only what it paid
      Given a see with a farm of 60 and fees of 30 and 143 a day to pay
      When the day is closed
      Then the see has paid 59 in fees and keeps 1

    # test: SeeFeeReliefTests.Execute_SpendsTheTreasuryDownToNothingAndNoFurther_WhenThereIsNoFarm
    Scenario: The treasury is spent down to nothing and no further
      Given a see with 50 in its treasury and no farm, and a justice at 30 a day
      When three days are closed
      Then the justice is paid 30, then 20, then nothing
      And the treasury stands at nothing

    # test: SeeFeeReliefTests.Execute_PaysNoFee_WhileTheTreasuryIsStillInDebtAfterTheDaysFarm
    Scenario: A treasury in debt is filled before any fee is paid
      Given a see 100 in debt, from an old save, with a farm of 60 and a justice at 30 a day
      When the day is closed
      Then the justice is paid nothing and the debt falls to 40

    # test: SeeFeeReliefTests.Execute_PaysTheFeesInFullAgain_OnceTheFarmHasClearedTheDebt
    Scenario: Fees are paid in full again once the debt is cleared
      Given a see 100 in debt with a farm of 60 and a justice at 30 a day
      When three days are closed
      Then on the second day the justice is paid 20 and the treasury stands at nothing
      And on the third he is paid 30 and the treasury holds 30

    # test: SeeFeeReliefTests.Execute_LeavesTheFeeALayPatronPaysAsItIs_ThoughHeHasNoGold
    Scenario: A lay patron's fees are left to the game's own finances
      Given a steward who holds of a lay lord with no gold
      When the day is closed
      Then the steward is credited his 48 and the lord is charged it

    # test: SeeFeeReliefTests.Draw_TakesBackNothing_ForAnOfficeOfTheSeeThatStandsVacant
    Scenario: A vacant office is owed no fee
      Given a see with a justice at 30 a day, a vacant wardenship and takings of 30
      When the fees the see cannot pay are worked out
      Then nothing is taken back

    # test: SeeFeeReliefTests.IsShort_IsTrue_ForASeeThatCouldNotPayInFullAtTheLastAccounts
    Scenario: A see that could not pay in full is known to be short
      Given a see with takings of 10 and a fee of 30 to pay
      When the accounts are drawn up
      Then the see is short, and its offices are shown as paying "up to" their yearly fee

    # test: SeeFeeReliefTests.IsShort_IsFalse_OnceTheSeePaysInFullAgain
    Scenario: A see that pays in full again is short no longer
      Given a see that was short at the last accounts
      When the accounts are drawn up with takings that cover its fees
      Then the see is not short

  Rule: The player is told when offices he gave leave his gift with their seats

    # test: GiftTidingsTests.Wording_NamesTheOfficeAndItsHolder_WhenOneOfficeOfHisGiftPassesWithItsSeat
    Scenario: One office of his gift passes with its seat
      Given the player gave the justice's office of Essex to his retainer "berkeley"
      When the gift of it passes to another patron and the day's review empties it
      Then he is told "An office of your gift has passed from you with its seat and falls vacant: Justice of the Peace of Essex, held by your retainer berkeley."

    # test: GiftTidingsTests.Wording_NamesEachOfficeAndItsHolder_WhenFewPass
    Scenario: Each of a few offices is named with its holder
      Given the player gave the justice's office of Essex to his retainer "berkeley" and that of Kent to "percy"
      When the gift of both passes to another patron on one day
      Then he is told "2 offices of your gift have passed from you with their seats and fall vacant: Justice of the Peace of Essex, held by your retainer berkeley; Justice of the Peace of Kent, held by percy."

    # test: GiftTidingsTests.Wording_CountsTheOfficesWithTheirPlacesAndNamesTheRetainers_WhenManyPass
    Scenario: Many offices are counted with their places, and the retainers who lost them are named
      Given the player gave four justices' offices, of Essex, Kent, Surrey and Sussex, to "berkeley", "blount", "percy" and "berkeley"
      When the gift of all four passes to another patron on one day
      Then he is told "4 offices of your gift have passed from you with Essex, Kent, Surrey and Sussex, and fall vacant. berkeley and blount, your retainers, lose what you gave them."

    # test: GiftTidingsTests.Wording_IsNull_WhenNoOfficeOfHisGiftPassedWithItsSeat
    Scenario: Nothing is said of an office another gave, or of a term run out
      Given an office another patron gave that passes to a new patron, and one the player gave whose term ran out
      When the day's review empties them
      Then he is told nothing of offices leaving his gift

  Rule: An office is lost with the house, or with the degree it asks

    # test: ReviewOfficesStandingTests.Execute_VacatesTheOffice_WhenTheHoldersHouseIsNoMore
    Scenario: The office of a destroyed house falls vacant
      Given a steward whose house has been destroyed
      When the offices are reviewed
      Then the office is vacant, the house gone given as the reason

    # test: ReviewOfficesStandingTests.Execute_GivesTheHouseGoneAsTheReason_BeforeATermThatHasRunOut
    Scenario: The house gone is the reason given before a term that ran out
      Given an officer whose term has run out and whose house has been destroyed
      When the offices are reviewed
      Then the reason given is the house gone

    # test: ReviewOfficesStandingTests.Execute_KeepsTheOffice_WhileTheHolderIsOfTheDegreeItAsks
    Scenario: An esquire keeps a steward's place
      Given a steward whose house is an esquire's
      When the offices are reviewed
      Then he keeps the office

    # test: ReviewOfficesStandingTests.Execute_VacatesTheOffice_WhenTheHolderIsNoLongerOfTheDegreeItAsks
    Scenario: A house fallen below the degree loses the office
      Given a steward whose house is now a gentleman's
      When the offices are reviewed
      Then the office is vacant, the degree lost given as the reason

    # test: ReviewOfficesStandingTests.Execute_VacatesAKnightsOffice_WhenTheNewHeadOfTheHouseIsAnEsquire
    Scenario: A knight's office does not pass to an esquire heir
      Given a sheriff, a knight, who dies and whose heir takes the house as an esquire
      When the offices are reviewed
      Then the shrievalty is vacant, the degree lost given as the reason

    # test: ReviewOfficesStandingTests.Execute_GivesWarWithThePatronAsTheReason_BeforeTheDegree
    Scenario: War with the patron is the reason given before the degree
      Given a steward below the degree who is at war with his patron
      When the offices are reviewed
      Then the reason given is the war with the patron

    # test: OfficeCandidatesStandingTests.For_NamesTheRetainerAndTheGentryOfTheShire_WhileTheirHousesStand
    Scenario: Standing houses are candidates
      Given a patron with a retainer and a gentry house of the shire, both standing
      When the candidates for a vacant justice's place are named
      Then the retainer and then the gentry house are named

    # test: OfficeCandidatesStandingTests.For_LeavesOutAGentryHouseThatIsNoMore
    Scenario: A destroyed gentry house is no candidate
      Given the gentry house of the shire has been destroyed
      When the candidates are named
      Then only the retainer is named

    # test: OfficeCandidatesStandingTests.For_LeavesOutARetainerWhoseHouseIsNoMore
    Scenario: A destroyed retainer is no candidate
      Given the patron's retainer has been destroyed
      When the candidates are named
      Then only the gentry house is named

    # test: OfficeCandidatesStandingTests.Execute_GivesNoOfficeToAHouseThatIsNoMore_WhenThePatronsFillTheirVacancies
    Scenario: The weekly round passes over a destroyed house
      Given a vacant justice's place whose patron's retainer has been destroyed
      When the patrons fill their vacancies
      Then the gentry house of the shire is appointed

  Rule: An office no shire yields any more is withdrawn

    # test: OfficeSurveyWithdrawTests.Withdraw_RemovesTheWarden_WhenTheShireIsNoLongerAMarch
    Scenario: The wardenship goes when the shire is no longer a march
      Given a march surveyed with its warden, now drawn as an ordinary shire
      When the offices no shire yields are withdrawn
      Then the wardenship is removed and returned

    # test: OfficeSurveyWithdrawTests.Withdraw_RemovesTheConstable_WhenTheSeatIsNowATown
    Scenario: The constable goes when the castle is now a town
      Given a castle surveyed with its constable, now drawn as a town with a steward
      When the offices no shire yields are withdrawn
      Then the constable's office is removed and the steward's stays

    # test: OfficeSurveyWithdrawTests.Withdraw_RemovesEveryOfficeOfAShireThatIsGone
    Scenario: A shire that is gone takes its offices with it
      Given two shires surveyed, of which one is no longer drawn
      When the offices no shire yields are withdrawn
      Then the sheriff, the justice and the bailiff of the vanished shire are removed

    # test: OfficeSurveyWithdrawTests.Withdraw_LeavesTheOfficesTheShiresStillYield
    Scenario: Offices the shires still yield stay
      Given a march surveyed and drawn again unchanged
      When the offices no shire yields are withdrawn
      Then nothing is removed

    # test: OfficeSurveyWithdrawTests.Withdraw_ReturnsTheOfficeAsItStood_WithTheHouseThatHeldIt
    Scenario: A withdrawn office is returned with its holder, so that he can be told
      Given a warden appointed in a march that is now drawn as an ordinary shire
      When the offices no shire yields are withdrawn
      Then the wardenship is returned with its holder and patron
      And the house holds no office

    # test: OfficeSurveyWithdrawTests.Withdraw_RemovesNothing_WhenTheDrawingIsNotAllTheMapYields
    Scenario: A drawing made without the host's configuration removes nothing
      Given the offices of a royal shire and of a march, surveyed
      And a host that could not read what it draws the shires from, and draws only the royal shire
      When the offices no shire yields are withdrawn
      Then nothing is removed and all seven offices stand

    # test: OfficeSurveyWithdrawTests.Withdraw_RemovesWhatIsMissing_OnceTheDrawingIsAllTheMapYieldsAgain
    Scenario: The offices are withdrawn once the host can read its configuration again
      Given a wardenship kept through a drawing the host could not vouch for
      When the host draws the shire as no march and vouches for the drawing
      Then the wardenship is removed and returned

    # test: OfficeSurveyWithdrawTests.Withdraw_RemovesNothing_WhenNoShireIsDrawn
    Scenario: An empty drawing removes nothing
      Given offices surveyed, and a map that is not loaded yet
      When the offices no shire yields are withdrawn
      Then nothing is removed

  Rule: No office is taken for a changed patron while the shires are drawn without the host's configuration

    # test: ReviewOfficesDrawingTests.Execute_VacatesTheOfficeForItsNewPatron_WhenTheDrawingIsAllTheMapYields
    Scenario: An office whose gift passed to another patron is vacated on a drawing that can be trusted
      Given a stewardship a see gave, in a town whose lord is its patron as the shires are drawn
      When the offices are reviewed
      Then the office is vacated, for it is in another's gift

    # test: ReviewOfficesDrawingTests.Execute_KeepsTheOfficeOfAChangedPatron_WhileTheDrawingIsNotAllTheMapYields
    Scenario: A changed patron takes no office while the host could not read its configuration
      Given a stewardship a see gave, in a town whose lord is its patron as the shires are drawn
      And a host that could not read what it draws the shires from
      When the offices are reviewed
      Then the steward keeps his office, and it is still of the see's gift

    # test: ReviewOfficesDrawingTests.Execute_VacatesTheOfficeForItsNewPatron_OnceTheDrawingIsAllTheMapYieldsAgain
    Scenario: The changed patron counts again once the host can vouch for its drawing
      Given a stewardship kept through a review on a drawing the host could not vouch for
      When the host vouches for its drawing and the offices are reviewed again
      Then the office is vacated, for it is in another's gift

    # test: ReviewOfficesDrawingTests.Execute_StillEndsATermThatHasRunOut_WhileTheDrawingIsNotAllTheMapYields
    # test: ReviewOfficesDrawingTests.Execute_StillVacatesTheOfficeOfAHouseThatIsNoMore_WhileTheDrawingIsNotAllTheMapYields
    # test: ReviewOfficesDrawingTests.Execute_StillVacatesForADegreeLost_WhileTheDrawingIsNotAllTheMapYields
    # test: ReviewOfficesDrawingTests.Execute_StillVacatesForWarWithThePatronWhoGaveTheOffice_WhileTheDrawingIsNotAllTheMapYields
    Scenario Outline: The other reasons still vacate an office on a drawing the host could not vouch for
      Given a stewardship whose patron changed in the drawing, and a host that could not read its configuration
      And <what happened>
      When the offices are reviewed
      Then the office is vacated because <reason>

      Examples:
        | what happened                                           | reason                                  |
        | its term has run out                                    | the term ended                          |
        | the house that holds it is no more                      | the house is gone                       |
        | the head of the house is now a gentleman                | the house lost the degree it asks       |
        | the house is at war with the patron who gave the office | it is at war with its patron            |

    # test: ReviewOfficesDrawingTests.Execute_KeepsTheOffice_WhenTheHolderIsAtWarOnlyWithThePatronOfTheDrawing
    Scenario: War with the patron of an untrusted drawing takes no office
      Given a stewardship a see gave, and a host that could not read its configuration
      And the steward's house at war with the lord the drawing makes its patron
      When the offices are reviewed
      Then the steward keeps his office

  Rule: A patron's name rises for the first three offices his men are given in a week, by his hand or by the round

    # test: OfficeRewardsTests.Execute_RaisesThePatronsNameForTheFirstThreeOfficesHeGivesHisMenInAWeek_AndNoFurther
    Scenario: The fourth office given by hand in a week raises no name
      Given a patron at 50 who gives four of his men an office each within three days
      Then all four hold their offices
      And his good lordship is 59

    # test: OfficeRewardsTests.Execute_RaisesThePatronsNameAgain_OnceAWeekHasPassedSinceTheOthers
    Scenario: A week later the hand-given office counts again
      Given a patron who gave three of his men an office on day 5
      When he gives a fourth an office on day 12
      Then his good lordship is 62

    # test: OfficeRewardsTests.Execute_CountsTheOfficesTheWeeklyRoundGave_WhenThePatronThenGivesOneByHand
    Scenario: The round's appointments count against the hand
      Given a patron whose weekly round gave three of his men an office on day 5
      When he gives a fourth an office by hand on day 6
      Then his good lordship stays at 59

    # test: OfficeRewardsTests.Execute_GivesTheWeeklyRoundNoFurtherReward_WhenThePatronGaveThreeByHandThatWeek
    Scenario: The hand's appointments count against the round
      Given a patron who gave three of his men an office by hand on day 5
      When the weekly round fills a fourth with his man on day 6
      Then the office is filled and his good lordship stays at 59

    # test: OfficeRewardsTests.Execute_RewardsNoMore_WhenTheWeeklyRoundRunsAgainWithinTheWeek
    Scenario: A round run again within the week adds nothing
      Given a patron whose round gave three of his men an office on day 5
      When the round fills a fourth on day 6
      Then his good lordship stays at 59

    # test: OfficeRewardsTests.Reward_DoesNotCountAnOfficeGivenToAHouseThatIsNotThePatronsMan
    Scenario: An office given to a stranger raises no name
      Given an office given to a house that is not the patron's man
      When the patron is judged for it
      Then his name does not rise and nothing is recorded

  Rule: A house asks no office of a lesser one, but a see has no degree

    # test: PetitionAbovePatronTests.Execute_ReturnsAbovePatron_WhenThePetitionersHouseStandsAboveThePatrons
    Scenario: A knight does not petition an esquire
      Given a knight with favour of 100 with an esquire's house that has a bailiff's place in its gift
      When he petitions for it
      Then he is refused because his house stands above the patron's
      And the office stays vacant and no favour is spent

    # test: PetitionAbovePatronTests.Execute_Appoints_WhenThePetitionerIsOfThePatronsOwnDegree
    Scenario: An esquire may petition an esquire
      Given an esquire with favour of 100 with an esquire's house that has a bailiff's place in its gift
      When he petitions for it
      Then he is appointed

    # test: PetitionAbovePatronTests.Execute_AppointsABaronToASeesOffice_BecauseASeeHasNoDegree
    Scenario: A baron may hold a see's office
      Given a baron with favour of 100 with a see that has a justice's place in its gift
      When he petitions for it
      Then he is appointed

    # test: PetitionAbovePatronTests.Refusal_IsRankTooLow_BeforeAbovePatron
    Scenario: The degree the office asks is weighed first
      Given a gentleman who asks a steward's place of a commoner's house
      When the petition is weighed
      Then the refusal is that his rank is too low

    # test: PetitionAbovePatronTests.Refusal_IsAbovePatron_BeforeFavourTooLow
    Scenario: Standing above the patron is weighed before favour
      Given a knight with no favour with an esquire's house that has a bailiff's place in its gift
      When the petition is weighed
      Then the refusal is that his house stands above the patron's
