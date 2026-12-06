# These scenarios are pinned by the xUnit tests named in the "# test:" comments in
# Bannerlord.Affinities.Tests (src/submodules/Affinities), and are not run by a Gherkin runner.
# Each scenario lists the test class and method that prove it; every test appears under one scenario.
#
# Vocabulary: a lord retains a lesser house by indenture for a yearly fee. The houses a lord
# retains, and those they retain in turn, are his affinity. Good lordship is a score from 0 to 100
# that starts at 50. Favour is what a hero has earned with a lord by serving him. Degrees run
# Commoner, Gentleman, Esquire, Knight, Baron, Earl, Duke, King; a house with no ladder record and
# no title counts as a Knight's house.

Feature: Retaining and patronage in the affinities

  Rule: Who serves whom (affinity)

    # test: AffinityTests.LordOf_ReturnsTheLord_WhenTheHouseIsRetained
    Scenario: A retained house knows its lord
      Given house "retainer" is retained by lord "lord"
      When I ask whom "retainer" serves
      Then the answer is "lord"

    # test: AffinityTests.LordOf_ReturnsNull_WhenTheHouseServesNobody
    Scenario: A free house serves nobody
      Given house "retainer" is not retained
      When I ask whom "retainer" serves
      Then there is no answer

    # test: AffinityTests.RetainersOf_ListsOnlyTheHousesRetainedDirectly
    Scenario: A lord's retainers are only the houses he retains himself
      Given "b" and "c" are retained by "a"
      And "d" is retained by "b"
      When I list the retainers of "a"
      Then I get "b" and "c" and not "d"

    # test: AffinityTests.RetainersOf_IsEmpty_WhenTheLordRetainsNobody
    Scenario: A lord with no retainers has none listed
      Given lord "a" retains nobody
      When I list the retainers of "a"
      Then the list is empty

    # test: AffinityTests.FollowingOf_IncludesRetainersOfRetainers_OverSeveralLevels
    Scenario: A lord's following reaches down several levels
      Given "b" and "c" are retained by "a", "d" by "b" and "e" by "d"
      And "x" is retained by an unrelated lord
      When I list the following of "a"
      Then I get "b", "c", "d" and "e" in that order and not "x"

    # test: AffinityTests.FollowingOf_IsEmpty_WhenTheLordRetainsNobody
    Scenario: A lord with no retainers has no following
      Given lord "a" retains nobody
      When I list the following of "a"
      Then the list is empty

    # test: AffinityTests.FollowingOf_ExcludesTheLordAndStops_WhenTheDataHoldsACycle
    Scenario: A cycle in the data does not trap the following
      Given "b" is retained by "a", "c" by "b" and "a" by "c"
      When I list the following of "a"
      Then I get "b" and "c" and not "a" itself

    # test: AffinityTests.FollowingOf_ListsAHouseOnce_WhenTwoPathsReachIt
    Scenario: A house reached by two paths is listed once
      Given "b" and "c" are retained by "a" and "d" is retained by "b"
      When I list the following of "a"
      Then "d" appears exactly once

    # test: AffinityTests.Follows_ReturnsTrue_WhenTheHouseIsRetainedDirectly
    Scenario: A retainer follows his lord
      Given "b" is retained by "a"
      When I ask whether "b" follows "a"
      Then the answer is yes

    # test: AffinityTests.Follows_ReturnsTrue_WhenTheHouseIsRetainedThroughAnotherLord
    Scenario: A house follows its lord's lord
      Given "c" is retained by "b" and "b" by "a"
      When I ask whether "c" follows "a"
      Then the answer is yes

    # test: AffinityTests.Follows_ReturnsFalse_WhenTheLordIsTheRetainerOfTheHouse
    Scenario: A lord does not follow his own retainer
      Given "b" is retained by "a"
      When I ask whether "a" follows "b"
      Then the answer is no

    # test: AffinityTests.Follows_ReturnsFalse_WhenTheHousesAreUnrelated
    Scenario: Houses in different affinities do not follow each other
      Given "b" is retained by "a" and "y" by "x"
      When I ask whether "b" follows "x"
      Then the answer is no

    # test: AffinityTests.Follows_ReturnsFalse_WhenTheHouseServesNobody
    Scenario: A free house follows nobody
      Given house "a" is not retained
      When I ask whether "a" follows "b"
      Then the answer is no

    # test: AffinityTests.Follows_ReturnsFalseAndStops_WhenTheDataHoldsACycleNotReachingTheLord
    Scenario: A cycle in the data does not trap the question
      Given "x" is retained by "b" and "b" and "c" retain each other
      When I ask whether "x" follows "z"
      Then the answer is no and the question ends

  Rule: Good lordship rises with victory and reward and falls with defeat and broken faith

    # test: GoodLordshipTests.ScoreOf_IsFifty_WhenTheLordHasNeverBeenJudged
    Scenario: A lord nobody has judged stands at fifty
      Given lord "lord" has never been judged
      When I read his good lordship
      Then it is 50

    # test: GoodLordshipTests.ScoreOf_ReturnsTheStoredScore_WhenTheLordHasBeenJudged
    Scenario: A judged lord stands at his score
      Given lord "lord" stands at 73
      When I read his good lordship
      Then it is 73

    # test: GoodLordshipTests.ScoreOf_UsesTheConfiguredStart_WhenTheLordHasNeverBeenJudged
    Scenario: The starting score can be configured
      Given the rules start lords at 70
      When I read the good lordship of a lord never judged
      Then it is 70

    # test: GoodLordshipTests.Judge_ChangesTheScoreByTheEventsDelta_ForEveryEvent
    Scenario Outline: Each event moves good lordship by its own amount
      Given lord "lord" stands at 50
      When the lord's name is judged by "<event>"
      Then his good lordship is <score>

      Examples:
        | event             | score |
        | BattleWon         | 52    |
        | BattleLost        | 48    |
        | WarWon            | 60    |
        | WarLost           | 40    |
        | PromiseKept       | 55    |
        | PromiseBroken     | 35    |
        | RetainerRewarded  | 53    |
        | RetainerDismissed | 45    |
        | OfficeTakenBack   | 46    |
        | FeesUnpaid        | 47    |

    # test: GoodLordshipTests.Judge_StoresTheNewScore_InTheLedger
    Scenario: A judgement is remembered
      Given lord "lord" stands at 50
      When he wins a war
      Then his stored score is 60

    # test: GoodLordshipTests.Judge_BuildsOnThePreviousScore_WhenJudgedTwice
    Scenario: Judgements add up
      Given lord "lord" wins a war and then loses a battle
      Then his good lordship is 58

    # test: GoodLordshipTests.Judge_LeavesOtherLordsAlone
    Scenario: One lord's judgement does not touch another lord
      Given lord "lord" wins a war
      Then lord "other" still stands at 50

    # test: GoodLordshipTests.Judge_StopsAtOneHundred_WhenTheEventWouldGoOver
    Scenario Outline: Good lordship never goes above one hundred
      Given lord "lord" stands at <start>
      When the lord's name is judged by "<event>"
      Then his good lordship is 100

      Examples:
        | event     | start |
        | WarWon    | 95    |
        | WarWon    | 100   |
        | BattleWon | 99    |

    # test: GoodLordshipTests.Judge_StopsAtZero_WhenTheEventWouldGoUnder
    Scenario Outline: Good lordship never goes below zero
      Given lord "lord" stands at <start>
      When the lord's name is judged by "<event>"
      Then his good lordship is 0

      Examples:
        | event             | start |
        | WarLost           | 5     |
        | WarLost           | 0     |
        | PromiseBroken     | 14    |
        | RetainerDismissed | 4     |

    # test: GoodLordshipTests.Judge_ReachesExactlyTheBounds_WithoutClamping
    Scenario: A score can land exactly on the bounds
      Given lord "high" stands at 98 and lord "low" at 2
      When "high" wins a battle and "low" loses one
      Then "high" stands at 100 and "low" at 0

    # test: GoodLordshipTests.Judge_ChangesNothing_WhenTheEventIsUnknown
    Scenario: An event the rules do not know changes nothing
      Given lord "lord" stands at 50
      When an unknown kind of event is judged
      Then his good lordship stays 50

    # test: GoodLordshipTests.Judge_TakesTheConfiguredCost_WhenAnOfficeIsTakenBack
    Scenario: What taking back an office costs can be configured
      Given the rules set the cost of taking back an office to 7
      When a lord nobody has judged takes back an office he gave
      Then his good lordship is 43

    # test: GoodLordshipTests.Judge_TakesTheConfiguredCost_WhenFeesGoUnpaid
    Scenario: What unpaid fees cost can be configured
      Given the rules set the cost of fees unpaid to 7
      When a lord nobody has judged leaves his retainers' fees unpaid
      Then his good lordship is 43

    # test: GoodLordshipTests.Judge_ChangesTheScoreByTheEventsDelta_ForEveryEvent
    Scenario Outline: Being taken prisoner costs 5, winning a seat gains 4 and losing one costs 4
      Given lord "lord" has never been judged
      When the lord's name is judged by "<event>"
      Then his good lordship is <score>

      Examples:
        | event    | score |
        | Captured | 45    |
        | SeatWon  | 54    |
        | SeatLost | 46    |

    # test: GoodLordshipTests.Judge_StopsAtTheBounds_ForTheNewEvents
    Scenario Outline: The new events stop at the bounds too
      Given lord "lord" stands at <start>
      When the lord's name is judged by "<event>"
      Then his good lordship is <score>

      Examples:
        | event    | start | score |
        | Captured | 5     | 0     |
        | Captured | 3     | 0     |
        | SeatLost | 4     | 0     |
        | SeatLost | 1     | 0     |
        | SeatWon  | 97    | 100   |
        | SeatWon  | 100   | 100   |

    # test: GoodLordshipTests.Shift_MovesTheScoreByThePointsFromTheStart_WhenTheLordHasNeverBeenJudged
    Scenario: A shift starts from the middle for a lord nobody has judged
      Given lord "lord" has never been judged
      When his name is shifted by 7
      Then his good lordship is 57

    # test: GoodLordshipTests.Shift_MovesTheScoreDown_WhenThePointsAreNegative
    Scenario: A negative shift lowers the name
      Given lord "lord" stands at 60
      When his name is shifted by -1
      Then his good lordship is 59

    # test: GoodLordshipTests.Shift_StoresTheNewScore_InTheLedger
    Scenario: A shift is written to the ledger
      Given lord "lord" has never been judged
      When his name is shifted by -1
      Then the ledger holds 49 for him

    # test: GoodLordshipTests.Shift_StopsAtOneHundred_WhenThePointsWouldGoOver
    Scenario: A shift never goes above one hundred
      Given lord "lord" stands at 90
      When his name is shifted by 500
      Then his good lordship is 100 and the ledger holds 100

    # test: GoodLordshipTests.Shift_StopsAtZero_WhenThePointsWouldGoUnder
    Scenario: A shift never goes below zero
      Given lord "lord" stands at 10
      When his name is shifted by -500
      Then his good lordship is 0 and the ledger holds 0

    # test: GoodLordshipTests.Shift_StartsFromTheConfiguredStart_WhenTheLordHasNeverBeenJudged
    Scenario: A shift starts from the configured middle
      Given the rules start lords at 70 and lord "lord" has never been judged
      When his name is shifted by 2
      Then his good lordship is 72

  Rule: The numbers of retaining

    # test: RetainingRulesTests.Defaults_HoldTheDocumentedNumbers
    Scenario: The default numbers
      Given the default retaining rules
      Then the yearly fees are 1000, 2000, 3500 and 5000 for gentleman, esquire, knight and baron
      And lords start at 50, retainers leave below 25, a house needs relation 0 to serve, and poaching needs a margin of 10

    # test: RetainingRulesTests.AnnualFeeFor_ReturnsTheFeeOfTheRetainersDegree_ForEveryDegree
    Scenario Outline: The yearly fee depends on the retainer's degree
      Given a retainer of the degree "<degree>"
      When I ask the yearly fee
      Then the fee is <fee>

      Examples:
        | degree    | fee  |
        | Commoner  | 1000 |
        | Gentleman | 1000 |
        | Esquire   | 2000 |
        | Knight    | 3500 |
        | Baron     | 5000 |
        | Earl      | 5000 |
        | Duke      | 5000 |
        | King      | 5000 |

    # test: RetainingRulesTests.AnnualFeeFor_UsesTheConfiguredFees
    Scenario: The fees can be configured
      Given the rules set the fees to 1, 2, 3 and 4
      Then a gentleman pays 1, an esquire 2, a knight 3 and a baron or king 4

    # test: RetainingRulesTests.Defaults_HoldTheRoundLimits
    Scenario: The default limits of a round
      Given the default retaining rules
      Then 3 houses may change lords in a round, 3 office rewards are counted per patron in a round, and the poaching margin is 10

    # test: RetainingRulesTests.Defaults_HoldTheCostOfTakingAnOfficeBack
    Scenario: The default cost of taking back an office
      Given the default retaining rules
      Then taking back an office costs a patron 4 points of good lordship, one more than rewarding a retainer earns

    # test: RetainingRulesTests.Defaults_HoldTheCostOfFeesUnpaid
    Scenario: The default cost of fees unpaid
      Given the default retaining rules
      Then a week of fees unpaid costs a lord 3 points of good lordship

    # test: RetainingRulesTests.MostRetainersFor_ReturnsTheLimitOfTheDegree_ForEveryDegree
    Scenario Outline: A lord takes no more houses than his degree allows
      Given a lord of the degree "<degree>"
      When I ask the most houses he takes into his livery
      Then the answer is <most>

      Examples:
        | degree    | most |
        | King      | 24   |
        | Duke      | 14   |
        | Earl      | 9    |
        | Baron     | 5    |
        | Knight    | 2    |
        | Esquire   | 1    |
        | Gentleman | 1    |
        | Commoner  | 1    |

  Rule: A house keeps a private retinue beyond the realm's allowance

    # test: RetinueTests.MenForDegree_ReturnsTheMenOfTheDegree_ForEveryDegree
    Scenario Outline: The men a degree keeps
      Given a house of the degree "<degree>"
      When I ask how many men its degree allows
      Then it is <men>

      Examples:
        | degree    | men |
        | Commoner  | 0   |
        | Gentleman | 5   |
        | Esquire   | 10  |
        | Knight    | 20  |
        | Baron     | 30  |
        | Earl      | 30  |
        | Duke      | 30  |
        | King      | 30  |

    # test: RetinueTests.MenFromManors_IsTwoPerManorCappedAtTwenty_ForTheManorsHeld
    Scenario Outline: Tenants off the manors a house holds
      Given a house holding <manors> manors
      When I ask how many men its manors raise
      Then it is <men>

      Examples:
        | manors | men |
        | 0      | 0   |
        | 1      | 2   |
        | 5      | 10  |
        | 9      | 18  |
        | 10     | 20  |
        | 11     | 20  |
        | 25     | 20  |

    # test: RetinueTests.MenFromManors_CountsOnlyTheManorsTheHouseHolds_WhenOthersHoldSome
    Scenario: Only a house's own manors raise its tenants
      Given a house holding 3 manors and a rival holding 8
      When I ask how many men the first house's manors raise
      Then it is 6

    # test: RetinueTests.MenFromRetainers_IsFivePerRetainedHouseCappedAtThirty_ForTheHousesRetained
    Scenario Outline: Companies of the houses a lord retains
      Given a lord who retains <houses> houses
      When I ask how many men his retainers bring
      Then it is <men>

      Examples:
        | houses | men |
        | 0      | 0   |
        | 1      | 5   |
        | 3      | 15  |
        | 5      | 25  |
        | 6      | 30  |
        | 7      | 30  |
        | 10     | 30  |

    # test: RetinueTests.MenFromRetainers_CountsOnlyDirectRetainers_WhenARetainerHasRetainersOfHisOwn
    Scenario: Only the houses a lord retains himself bring men
      Given a lord who retains a house that itself retains another
      When I ask how many men his retainers bring
      Then it is 5

    # test: RetinueTests.MenOf_SumsTheThreeSources_ForAHouseWithAllOfThem
    Scenario: A retinue is degree, manors and retainers together
      Given an esquire's house holding 4 manors and retaining 2 houses
      When I ask how many men it may keep
      Then it is 28

    # test: RetinueTests.MenOf_ReachesTheMostAHouseCanKeep_WhenEverySourceIsAtItsCap
    Scenario: The largest retinue is eighty men
      Given a duke's house holding 15 manors and retaining 9 houses
      When I ask how many men it may keep
      Then it is 80

    # test: RetinueTests.MenOf_UsesTheDegreeFromTheDignityRoll_WhenTheHeadHasClimbedTheLadder
    Scenario: A house is judged by its head's place on the ladder
      Given a gentleman's house with no manors and no retainers
      When I ask how many men it may keep
      Then it is 5

    # test: RetinueTests.MenForDegreeOf_FollowsTheDignityRoll_WhenThePeerageIsAboveTheHeadsLadderRank
    # test: RetinueTests.MenOf_IsTheSumOfDegreeManorsAndRetainers_WhenThePeerageIsAboveTheHeadsLadderRank
    Scenario: The men of a house's degree follow the roll, not the ladder alone
      Given an earl's house whose head stands only as an esquire, holding 4 manors and retaining 2 houses
      When I ask how many men its degree gives, and how many it may keep
      Then its degree gives 30, and it may keep 48, the sum of degree, manors and retainers

    # test: RetinueTests.MenOf_UsesThePeerage_WhenTheHouseHoldsATitle
    Scenario: A house is judged by its title when that is higher
      Given an earl's house with no manors and no retainers
      When I ask how many men it may keep
      Then it is 30

    # test: RetinueTests.MenOf_TreatsAHouseNobodyPlacedAsKnights_WhenItsHeadNeverClimbedTheLadder
    Scenario: A lord born is a knight's house
      Given a house whose head never climbed the ladder and that holds no title
      When I ask how many men it may keep
      Then it is 20

    # test: RetinueTests.MenOf_IsZero_ForACommonerHouseWithNoManorsAndNoRetainers
    Scenario: A commoner with nothing keeps no men
      Given a commoner's house with no manors and no retainers
      When I ask how many men it may keep
      Then it is 0

    # test: RetinueTests.MenOf_IgnoresTheHousesThatRetainTheLord_WhenHeIsHimselfARetainer
    Scenario: Serving a lord brings a house no men
      Given a commoner's house that is retained by a king
      When I ask how many men it may keep
      Then it is 0

  Rule: A lord retains a lesser house by indenture (sealing)

    # test: SealIndentureUseCaseTests.Execute_ReturnsSealedAndSavesTheIndenture_WhenALordRetainsALesserHouse
    Scenario: An earl retains a gentleman
      Given a gentleman's house and an earl's house
      When the earl retains the gentleman on day 12
      Then the indenture is sealed for 1000 a year, dated day 12

    # test: SealIndentureUseCaseTests.Execute_SetsTheAnnualFeeFromTheRetainersDegree_ForEachDegree
    Scenario Outline: The fee follows the retainer's degree
      Given a retainer house of the degree "<degree>" and a king's house
      When the king retains the house
      Then the yearly fee is <fee>

      Examples:
        | degree    | fee  |
        | Gentleman | 1000 |
        | Esquire   | 2000 |
        | Knight    | 3500 |
        | Baron     | 5000 |
        | Earl      | 5000 |
        | Duke      | 5000 |

    # test: SealIndentureUseCaseTests.Execute_TreatsAHouseWithNoLadderRecordAsAKnightsHouse_WhenSettingTheFee
    Scenario: A lord born counts as a knight's house
      Given a house whose head never climbed the ladder and an earl's house
      When the earl retains it
      Then the indenture is sealed for 3500 a year

    # test: SealIndentureUseCaseTests.AnnualFeeOf_IsTheFeeOfTheHousesDegree_BeforeAnythingIsSealed
    Scenario: The fee a house would be retained for is known before the seal
      Given an esquire's house that serves nobody
      When I ask the yearly fee it would be retained for
      Then the fee is 2000 and nothing is sealed

    # test: SealIndentureUseCaseTests.Execute_ReturnsSameHouse_WhenTheHouseWouldRetainItself
    Scenario: A house cannot retain itself
      Given an earl's house
      When it tries to retain itself
      Then it is refused as the same house and nothing is sealed

    # test: SealIndentureUseCaseTests.Execute_ReturnsAlreadyRetained_WhenTheHouseServesAnotherLord
    Scenario: A house serves one lord at a time
      Given a gentleman retained by an earl
      When a duke tries to retain him
      Then it is refused as already retained and he still serves the earl

    # test: SealIndentureUseCaseTests.Execute_ReturnsNotGentle_WhenTheRetainerIsACommoner
    Scenario: A commoner cannot be retained
      Given a house of commoners and an earl's house
      When the earl tries to retain it
      Then it is refused as not gentle

    # test: SealIndentureUseCaseTests.Execute_ReturnsLordNotGreater_WhenTheLordIsOfLowerDegree
    Scenario: A lord of lower degree cannot retain a baron
      Given a baron's house and a knight's house
      When the knight tries to retain the baron
      Then it is refused as the lord not greater

    # test: SealIndentureUseCaseTests.Execute_ReturnsLordNotGreater_WhenTheLordIsOfTheSameDegree
    Scenario: A lord of equal degree cannot retain
      Given two knights' houses
      When one tries to retain the other
      Then it is refused as the lord not greater

    # test: SealIndentureUseCaseTests.Execute_ReturnsLordNotGreater_WhenTheLordServesTheRetainer
    Scenario: A retainer cannot retain his own lord
      Given a knight retained by an earl
      When the earl tries to retain the knight
      Then it is refused as the lord not greater

    # test: SealIndentureUseCaseTests.Execute_ReturnsWouldLoop_WhenTheLordHasRisenAboveTheHouseHeRetains
    Scenario: A retainer who rose above his lord still cannot retain him
      Given an earl's house retained by a knight's house that it once outranked in the other direction
      When the earl tries to retain the knight
      Then it is refused as a loop and neither indenture changes

    # test: SealIndentureUseCaseTests.Execute_ReturnsWouldLoop_WhenTheLordServesTheRetainerThroughAChain
    Scenario: A loop through a chain is refused
      Given a baron retained by an earl and a duke retained by the baron
      When the earl tries to retain the duke
      Then it is refused as a loop

    # test: SealIndentureUseCaseTests.Execute_ReturnsHostile_WhenTheHousesAreAtWarEitherWay
    Scenario Outline: Houses at war cannot be bound
      Given a gentleman's house and an earl's house
      And the war was declared by the "<side>"
      When the earl tries to retain the gentleman
      Then it is refused as hostile

      Examples:
        | side     |
        | lord     |
        | retainer |

    # test: SealIndentureUseCaseTests.Execute_ReturnsSameHouse_WhenTheHouseIsAlsoAlreadyRetained
    Scenario: Same house is refused before already retained
      Given a house already retained by another lord
      When it tries to retain itself
      Then it is refused as the same house

    # test: SealIndentureUseCaseTests.Execute_ReturnsAlreadyRetained_BeforeCheckingTheRetainerIsGentle
    Scenario: Already retained is refused before not gentle
      Given a commoner house already retained, and an earl's house
      When the earl tries to retain it
      Then it is refused as already retained

    # test: SealIndentureUseCaseTests.Execute_ReturnsNotGentle_BeforeCheckingTheLordIsGreater
    Scenario: Not gentle is refused before lord not greater
      Given a commoner house and another commoner house
      When one tries to retain the other
      Then it is refused as not gentle

    # test: SealIndentureUseCaseTests.Execute_ReturnsLordNotGreater_BeforeCheckingForALoop
    Scenario: Lord not greater is refused before a loop
      Given an earl retained by no one and a knight retained by that earl
      When the earl tries to retain the knight
      Then it is refused as the lord not greater

    # test: SealIndentureUseCaseTests.Execute_ReturnsWouldLoop_BeforeCheckingForHostility
    Scenario: A loop is refused before hostility
      Given a loop that would form between two houses at war
      When the lord tries to retain the house
      Then it is refused as a loop

    # test: SealIndentureUseCaseTests.Refusal_ReturnsNull_WhenTheIndentureCanBeSealed
    Scenario: A sealable indenture has no refusal
      Given an esquire's house and a baron's house
      When I ask why the baron cannot retain the esquire
      Then there is no reason

    # test: SealIndentureUseCaseTests.Refusal_ReturnsTheReasonWithoutSealing_WhenTheIndentureCannotBeSealed
    Scenario: A refusal names the reason and seals nothing
      Given a gentleman's house at war with an earl's house
      When I ask why the earl cannot retain the gentleman
      Then the reason is hostile and nothing is sealed

    # test: SealIndentureUseCaseTests.Refusal_DoesNotSeal_WhenTheIndentureCouldBeSealed
    Scenario: Asking is not sealing
      Given a gentleman's house and an earl's house
      When I ask why the earl cannot retain the gentleman
      Then no indenture exists afterwards

    # test: SealIndentureUseCaseTests.Unfitness_ReturnsNull_WhenTheLordCouldRetainTheHouse
    # test: SealIndentureUseCaseTests.Unfitness_DoesNotSeal_WhenTheLordCouldRetainTheHouse
    Scenario: A fit lord has no unfitness and nothing is sealed
      Given an esquire's house and a baron's house
      When I ask why the baron could never retain the esquire
      Then there is no reason
      And no indenture exists afterwards

    # test: SealIndentureUseCaseTests.Unfitness_ReturnsNull_WhenTheHouseAlreadyServesAnotherLord
    Scenario: Serving another lord is not an unfitness
      Given a gentleman retained by an earl and a duke
      When I ask why the duke could never retain the gentleman
      Then there is no reason
      But the duke is refused because the gentleman is already retained

    # test: SealIndentureUseCaseTests.Unfitness_ReturnsSameHouse_WhenTheHouseWouldRetainItself
    # test: SealIndentureUseCaseTests.Unfitness_ReturnsNotGentle_WhenTheRetainerIsACommoner
    # test: SealIndentureUseCaseTests.Unfitness_ReturnsLordNotGreater_WhenTheLordIsOfTheSameDegree
    # test: SealIndentureUseCaseTests.Unfitness_ReturnsWouldLoop_WhenTheLordHasRisenAboveTheHouseHeRetains
    # test: SealIndentureUseCaseTests.Unfitness_ReturnsHostile_WhenTheHousesAreAtWar
    Scenario: The other bars are unfitnesses
      Given a house that would retain itself, a commoner, an equal lord, a loop, or houses at war
      When I ask why the lord could never retain the house
      Then the reason is the same house, not gentle, lord not greater, would loop or hostile

  Rule: Ending an indenture

    # test: BreakIndentureUseCaseTests.Execute_ReturnsNull_WhenTheHouseServesNobody
    # test: BreakIndentureUseCaseTests.Execute_JudgesNobody_WhenTheHouseServesNobody
    Scenario: Ending the service of a free house does nothing
      Given a house that serves nobody
      When the lord dismisses it
      Then no indenture ended and nobody's good lordship is judged

    # test: BreakIndentureUseCaseTests.Execute_RemovesAndReturnsTheIndenture_WhenTheRetainerWalksAway
    Scenario: A retainer walks away
      Given a retainer bound to a lord for 2000 a year
      When the retainer leaves
      Then the indenture is removed and reported

    # test: BreakIndentureUseCaseTests.Execute_GivesBackTheOfficesTheLordGave_WhenTheRetainerWalksAway
    # test: BreakIndentureUseCaseTests.Execute_GivesBackTheOfficesTheLordGave_WhenTheLordDismissesTheRetainer
    # test: BreakIndentureUseCaseTests.Execute_KeepsTheOfficesHeldOfAnotherPatron_WhenTheIndentureEnds
    # test: ReviewAffinitiesUseCaseTests.Execute_GivesBackTheOfficesTheLordGave_WhenARetainerLeavesHim
    # test: ReviewAffinitiesUseCaseTests.Execute_LeavesTheOfficesAlone_WhenTheRetainerStays
    # test: LordsRetainUseCaseTests.Execute_GivesBackTheOfficesTheOldLordGave_WhenAHouseChangesLords
    # test: LordsRetainUseCaseTests.Execute_LeavesTheOfficesAlone_WhenTheHouseStaysWithItsLord
    Scenario: A house that leaves its lord gives back the offices he gave it
      Given a retainer who is his lord's bailiff and the Crown's sheriff
      When the indenture ends, because he walks away, is dismissed, leaves a bad lord or takes a better lord's livery
      Then the bailiff's office is vacant
      And he is still sheriff

    # test: BreakIndentureUseCaseTests.Execute_TakesAwayTheLordsFavour_WhenTheRetainerWalksAway
    # test: BreakIndentureUseCaseTests.Execute_KeepsTheFavourOfOtherPatrons_WhenTheRetainerWalksAway
    # test: BreakIndentureUseCaseTests.Execute_KeepsTheLordsFavour_WhenTheLordDismissesTheRetainer
    Scenario: A retainer who walks away loses his lord's favour
      Given a retainer with favour 60 with his lord and 40 with the Crown
      When he gives back the livery of his own will
      Then his favour with that lord is 0 and with the Crown still 40
      But a retainer his lord dismisses keeps the favour he had

    # test: BreakIndentureUseCaseTests.Execute_CostsTheLordNothing_WhenTheRetainerWalksAway
    Scenario: A retainer who leaves costs his lord nothing
      Given a retainer bound to a lord
      When the retainer leaves
      Then the lord's good lordship is not judged

    # test: BreakIndentureUseCaseTests.Execute_RemovesTheIndentureAndLowersTheLordsScoreByFive_WhenTheLordDismissesTheRetainer
    Scenario: A lord who casts off a retainer is thought the worse of
      Given a retainer bound to a lord who stands at 50
      When the lord dismisses the retainer
      Then the indenture is removed and the lord stands at 45

    # test: BreakIndentureUseCaseTests.Execute_LeavesTheLordsOtherRetainersBound_WhenOneIsDismissed
    Scenario: Dismissing one retainer keeps the rest
      Given a lord with two retainers
      When he dismisses one
      Then the other still serves him

    # test: BreakIndentureUseCaseTests.Execute_EndsNothing_WhenTheLordCastsOffAHouseHisOpenWordHolds
    Scenario: A lord cannot cast off a house while his word to it stands
      Given a house whose head holds its lord's open promise of a barony, and which is his bailiff
      When the lord casts the house off
      Then nothing ends: the house still serves him and keeps his office, and he is not judged

    # test: BreakIndentureUseCaseTests.Execute_LetsTheRetainerWalkAway_ThoughHisLordsWordStands
    Scenario: A promised retainer may still walk away
      Given a house whose head holds its lord's open promise of a barony
      When the retainer walks away
      Then the indenture ends

    # test: BreakIndentureUseCaseTests.Execute_CastsTheHouseOff_WhenTheLordsWordToItIsSettled
    Scenario Outline: A lord whose word is settled may cast the house off
      Given a house whose head holds its lord's promise, now "<status>"
      When the lord casts the house off
      Then the indenture ends and his good lordship is 45

      Examples:
        | status |
        | Broken |
        | Kept   |
        | Void   |

  Rule: Retainers leave a lord with a poor name, one who is no longer of their realm, or one they have outgrown (review)

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndenture_WhenTheLordsScoreIsTwentyFour
    Scenario: A retainer leaves a lord at twenty-four
      Given a retainer bound to a lord who stands at 24
      When the retainers judge their lords
      Then the indenture ends

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsTheIndenture_WhenTheLordsScoreIsTwentyFive
    Scenario: A retainer stays with a lord at twenty-five
      Given a retainer bound to a lord who stands at 25
      When the retainers judge their lords
      Then nothing ends

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsTheIndenture_WhenTheLordHasNeverBeenJudged
    Scenario: A retainer stays with an unjudged lord
      Given a retainer bound to a lord nobody has judged
      When the retainers judge their lords
      Then nothing ends

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsEveryIndentureOfALordWhoHasFallen_AndNoOthers
    Scenario: A fallen lord loses all his retainers and others keep theirs
      Given two retainers of a lord at 10 and one retainer of a good lord
      When the retainers judge their lords
      Then the two leave the fallen lord and the third stays

    # test: ReviewAffinitiesUseCaseTests.Execute_LeavesTheExemptHouseBound_WhenItsLordHasFallen
    Scenario: The player's own indenture is the player's to end
      Given the player's house and another house both bound to a lord at 0
      When the retainers judge their lords, leaving the player's house out
      Then only the other house leaves

    # test: ReviewAffinitiesUseCaseTests.Execute_ReturnsNothing_WhenNobodyIsRetained
    Scenario: Nobody retained, nothing to review
      Given no indentures
      When the retainers judge their lords
      Then nothing ends

    # test: ReviewAffinitiesUseCaseTests.Execute_JudgesNobody_WhenARetainerLeaves
    Scenario: A retainer walking out does not lower his lord further
      Given a retainer bound to a lord at 10
      When the retainers judge their lords
      Then the lord still stands at 10

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndenture_WhenTheLordIsOfAnotherRealmThanHisRetainer
    Scenario: A retainer leaves a lord who is of another realm
      Given a retainer of the realm of York bound to a lord of the realm of Lancaster
      When the retainers judge their lords
      Then the indenture ends, and it is reported as ended for the realm and not for the lord's name

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndenture_WhenTheLordOfARetainerWithARealmHasNoRealm
    Scenario: A retainer leaves a lord who has left every realm
      Given a retainer of the realm of York bound to a lord of no realm
      When the retainers judge their lords
      Then the indenture ends for the realm

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsTheIndenture_WhenTheRetainerHasNoRealm_ThoughHisLordHasOne
    Scenario: A retainer of no realm is left alone
      Given a retainer of no realm bound to a lord of the realm of York
      When the retainers judge their lords
      Then nothing ends for the realm and he still serves his lord

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsTheIndenture_WhenTheRetainerOnlyServesAnotherRealmForPay
    Scenario: A retainer who serves another realm only for pay is left alone
      Given the player's house bound to a lord of York, and serving Lancaster for pay, as a soldier in a lord's company does
      When the retainers judge their lords
      Then nothing ends for the realm and he still serves his lord

    # test: ReviewAffinitiesUseCaseTests.Execute_LeavesTheOfficesOfTheLordsGift_WhenTheRetainerOnlyServesAnotherRealmForPay
    Scenario: A retainer who serves another realm for pay keeps the offices his lord gave him
      Given a retainer bound to a lord of York who gave him an office, and serving Lancaster for pay
      When the retainers judge their lords
      Then he still holds the office

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsTheIndenture_WhenTheLordServesHisRetainersRealmForPay
    Scenario: A lord who serves his retainer's realm for pay is still of that realm
      Given a retainer sworn to York, bound to a lord who serves York for pay
      When the retainers judge their lords
      Then nothing ends for the realm and he still serves his lord

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsTheIndenture_WhenLordAndRetainerAreOfOneRealm
    Scenario: Lord and retainer of one realm stay together
      Given a retainer and his lord, both of the realm of York
      When the retainers judge their lords
      Then nothing ends for the realm

    # test: ReviewAffinitiesUseCaseTests.Execute_JudgesNobody_WhenARetainerLeavesALordOfAnotherRealm
    Scenario: Parting over the realm costs no lord his name
      Given a retainer of York bound to a lord of Lancaster whom nobody has judged
      When the retainers judge their lords
      Then the lord is still unjudged

    # test: ReviewAffinitiesUseCaseTests.Execute_GivesBackTheOfficesTheLordGave_WhenARetainerLeavesALordOfAnotherRealm
    Scenario: A retainer who parts over the realm gives back his lord's offices
      Given a retainer of York who is bailiff by gift of his lord of Lancaster and sheriff by gift of the Crown
      When the retainers judge their lords
      Then he keeps only the office he holds of the Crown

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndentureOfTheHouseThatJudgesItsOwnLord_WhenItsLordIsOfAnotherRealm
    Scenario: The player's own indenture ends with the realm too
      Given the player's house, of York, bound to a lord of Lancaster
      When the retainers judge their lords, leaving the judging of the lord's name to the player
      Then the player's indenture ends for the realm

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndentureAcrossRealms_ThoughTheLordsWordOfABaronyStands
    Scenario: An open promise does not hold a house across realms
      Given a knight's house of York whose head holds the open promise of its lord, now of Lancaster
      When the retainers judge their lords
      Then the indenture ends for the realm
      And the promise stays open

    # test: ReviewAffinitiesUseCaseTests.Execute_ReportsTheRealmOnly_WhenTheLordOfAnotherRealmHasAlsoLostHisName
    Scenario: The realm is the reason given when both would end the indenture
      Given a retainer of York bound to a lord of Lancaster who stands at 0
      When the retainers judge their lords
      Then the indenture is reported once, as ended for the realm

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndenture_WhenTheRetainerStandsAboveHisLord
    Scenario: A retainer who stands above his lord leaves him
      Given a baron's house bound to a knight
      When the retainers judge their lords
      Then the indenture ends, reported as outgrown and not for the lord's name or the realm

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsTheIndenture_WhenTheRetainerIsOfHisLordsOwnDegree
    Scenario: A man his lord raised to his own degree stays his man
      Given a baron's house bound to a baron
      When the retainers judge their lords
      Then nothing ends and the house still serves him

    # test: ReviewAffinitiesUseCaseTests.Execute_JudgesNobody_WhenARetainerOutgrowsHisLord
    Scenario: Outgrowing a lord costs nobody his name
      Given a baron's house bound to a knight, neither of them judged
      When the retainers judge their lords
      Then both are still unjudged

    # test: ReviewAffinitiesUseCaseTests.Execute_GivesBackTheOfficesTheLordGave_WhenARetainerOutgrowsHisLord
    Scenario: A retainer who outgrows his lord gives back his offices
      Given a baron's house bound to a knight, bailiff by his gift and sheriff by gift of the Crown
      When the retainers judge their lords
      Then the house keeps only the office it holds of the Crown

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndentureOfTheHouseThatJudgesItsOwnLord_WhenItStandsAboveItsLord
    Scenario: The player's own indenture ends when he has outgrown his lord
      Given the player's baron's house bound to a knight
      When the retainers judge their lords, leaving the judging of the lord's name to the player
      Then the player's indenture ends as outgrown

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndentureOfAHouseThatRulesARealm_UnderALordWhoDoesNot
    Scenario: A house that rules a realm serves no lord
      Given a house that has come to rule a realm, still bound to a baron
      When the retainers judge their lords
      Then the indenture ends as outgrown

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndentureOfARetainerAboveHisLord_ThoughTheLordsWordOfABaronyStands
    Scenario: An open promise does not hold a house that stands above its lord
      Given a baron's house bound to a knight, whose head holds that knight's open promise
      When the retainers judge their lords
      Then the indenture ends as outgrown
      And the promise stays open

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsHisRetainersAndEndsHisOwnIndentureAsOutgrown_WhenASoldierWhoRoseStaysSwornToTheRealm
    Scenario: A soldier who rose to a ducal seat keeps his retainers, and only his own indenture ends
      Given the player, once a hired soldier of Lancaster, now a duke sworn to Lancaster, retained by "neville" (an earl's house)
      And "beaumont" and "clinton", knights' houses of Lancaster, retained by the player
      When the retainers judge their lords
      Then no indenture ends for the realm
      And the player's own indenture ends as outgrown
      And "beaumont" and "clinton" still wear his livery

    # test: OfficesGivenBackTests.Tiding_NamesTheOffice_WhenTheHouseHeldOneOfHisGift
    Scenario: A retainer who leaves names the office of the player's gift it gives up
      Given "beaumont" holds the office of Justice of the Peace of Dorset by the player's gift
      When "beaumont" leaves his service, for whatever reason
      Then after the tiding of its leaving he is told "beaumont gives up the office of Justice of the Peace of Dorset."

    # test: OfficesGivenBackTests.Tiding_CountsTheOffices_WhenTheHouseHeldSeveralOfHisGift
    Scenario: A retainer who held several offices of his gift is told by their number
      Given "beaumont" holds two offices by the player's gift
      When "beaumont" leaves his service
      Then he is told "beaumont gives up the 2 offices you gave them."

    # test: OfficesGivenBackTests.Tiding_IsNull_WhenTheHouseHeldNothingOfHisGift
    Scenario: A retainer who held nothing of his gift gives up nothing in the tidings
      Given "beaumont" holds an office only by another patron's gift
      When "beaumont" leaves his service
      Then nothing is said of offices

    # test: OfficesGivenBackTests.Tiding_StillNamesTheOffice_WhenTheRoundHasEmptiedItSinceItWasNoted
    Scenario: The offices are noted before the round that empties them
      Given "beaumont" holds the office of Justice of the Peace of Dorset by the player's gift, noted at the start of the weekly round
      When the round ends the indenture and empties the office
      Then the tiding still names the office of Justice of the Peace of Dorset

    # test: OfficesGivenBackTests.WithTheLivery_NamesTheOfficeACastOffHouseGivesBack
    Scenario: A house the player casts off names the office it gives back
      Given "beaumont" holds the office of Justice of the Peace of Dorset by the player's gift
      When the player casts "beaumont" off
      Then the answer reads "They give back your livery and the office of Justice of the Peace of Dorset."

    # test: OfficesGivenBackTests.WithTheLivery_IsTheLiveryAlone_WhenTheCastOffHouseHeldNoOfficeOfHisGift
    Scenario: A house cast off that held no office of his gift gives back the livery alone
      Given a retainer who holds no office of the player's gift
      When the player casts it off
      Then the answer reads "They give back your livery."

  Rule: A retainer's fee follows his degree

    # test: ReRateFeesUseCaseTests.Execute_RaisesTheFeeToABarons_WhenAKnightsHouseHasBecomeABaronsHouse
    Scenario: A knight's house that became a baron's draws a baron's fee
      Given a house retained as a knight's for 3500 a year on day 6, which is now a baron's house
      When the fees are re-rated
      Then its indenture stands at 5000 a year, with the same lord and still dated day 6

    # test: RetainersKeptWordsTests.ForTheWeek_TellsThatAllKeepHisLiveryAndWhatTheirFeesComeToAWeek_WhenNothingChanged_AtTheSecondRound
    # test: RetainersKeptWordsTests.ForTheWeek_SpeaksOfOneRetainer_WhenHeHasOnlyOne
    Scenario: A lord whose affinity stood still is told what his retainers cost him
      Given I keep two retainers at 2000 a year each
      When the weekly round passes a second time and nothing changes in my affinity
      Then I read "Your 2 retainers keep your livery. Their fees come to 336 denars a week."
      And with one retainer I read "Your retainer keeps your livery. The fee comes to 168 denars a week."

    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_AtTheFirstRoundOfASession
    # test: RetainersKeptWordsTests.Forget_MakesTheNextRoundSilent
    Scenario: The first weekly round of a session says nothing of the livery
      Given I keep two retainers and no weekly round has passed since the game began or was loaded
      When the weekly round passes
      Then I read nothing of my retainers' fees, and the next quiet week I read them

    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenAnIndentureWasSealedWithinTheWeekOutsideTheRound
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenARetainerWasCastOffAndRetainedAgainInTheWeek
    Scenario: A week in which I retained a house myself is not a quiet week
      Given I retained a house from the Affinity page less than 7 days ago, or cast one off and took it back
      When the weekly round passes
      Then I read nothing of my retainers' fees

    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenAFeeChangedOutsideTheRound
    # test: RetainersKeptWordsTests.ForTheWeek_SpeaksAgain_TheSecondWeekAfterARetainerWasCastOff
    Scenario: A week in which a retainer left or his fee changed is not a quiet week
      Given the retainers I keep, or their fees, are not what they were at the weekly round before
      When the weekly round passes
      Then I read nothing of my retainers' fees, and the week after, if nothing changed, I read them again
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenHeHasNoRetainers
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenHeHasNoHouse
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenHisFeesWentUnpaid
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenARetainerLeftHim
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenTheReviewEndedAnIndentureOfHis
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenARetainerJoinedHimThisWeek
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenARetainerOfHisWasDubbed
    # test: RetainersKeptWordsTests.ForTheWeek_SaysNothing_WhenAFeeOfHisWasReRated
    # test: RetainersKeptWordsTests.ForTheWeek_SpeaksStill_WhenTheChangesWereAnotherLordsAffair
    Scenario: The week's standing cost is not told over other tidings
      Given a lord with no retainers, or whose fees went unpaid, or whom a retainer left, or to whom one joined, or whose retainer was dubbed or had his fee re-rated this week
      When the weekly round passes
      Then he is not told what his retainers cost him
      And changes in another lord's affinity do not silence it
    # test: FeeWordsTests.ToTheRetainer_SaysTheLordRaisesHisFee_WhenHeHasRisen
    # test: FeeWordsTests.ToTheRetainer_SaysTheLordLowersHisFee_WhenHeHasFallen
    # test: FeeWordsTests.ToTheRetainer_SaysNothing_WhenTheFeeIsUnchanged
    Scenario: The player is told when his lord's fee to him follows his degree
      Given the player is retained by Basset for 3500 a year as a knight, and has risen to baron
      When the fees are re-rated
      Then he reads "Basset raises your fee to 5000 denars a year, as befits a baron."
      And a fall reads "Basset lowers your fee to 3500 denars a year, as befits a knight."
      And nothing is said when his fee is unchanged

    # test: ReRateFeesUseCaseTests.Execute_LowersTheFee_WhenTheHouseHasFallenInDegree
    Scenario: A house that fell in degree draws the lesser fee
      Given a house retained as a knight's for 3500 a year, which is now an esquire's house
      When the fees are re-rated
      Then its indenture stands at 2000 a year

    # test: ReRateFeesUseCaseTests.Execute_LeavesTheIndentureAlone_WhenItsFeeIsTheFeeOfTheHousesDegree
    Scenario: A fee that fits the degree is left alone
      Given a knight's house retained for 3500 a year
      When the fees are re-rated
      Then nothing is re-rated

    # test: ReRateFeesUseCaseTests.Execute_ReRatesTheRetainersOfEveryLord
    Scenario: Every lord's retainers are re-rated
      Given one lord's knight who became a baron, and another lord's gentleman retained for 3500 a year
      When the fees are re-rated
      Then the first draws 5000 a year and the second 1000

    # test: ReRateFeesUseCaseTests.Execute_ReRatesAHouseOnce_AndFindsNothingToDoTheWeekAfter
    Scenario: A house is re-rated once
      Given a house whose fee was re-rated to its new degree
      When the fees are re-rated again
      Then nothing is re-rated

    # test: ReRateFeesUseCaseTests.Execute_GivesAKnightABaronsFee_WhenHisLordsKeptPromiseMadeHimABaron
    Scenario: A knight made baron by his lord's kept word draws a baron's fee at the next review
      Given a knight's house retained for 3500 a year whose lord wins his war and keeps his promise of a barony
      When the fees are re-rated
      Then the house draws 5000 a year of the same lord

  Rule: A battle a retained house wins at its lord's side over a house of the map is written down

    # test: RecordSharedVictoriesUseCaseTests.Execute_WritesDownTheVictory_WhenAHouseAndItsLordBothWon
    Scenario: A victory shared with the lord is written down
      Given a retainer and his lord who both fought on the winning side on day 12, and a house of the map that lost
      When the battle's victories are recorded
      Then the retainer's victory at that lord's side on day 12 is written down

    # test: RecordSharedVictoriesUseCaseTests.Execute_WritesNothingDown_WhenNoHouseOfTheMapLost
    Scenario: Beating bandits is not written down
      Given a retainer and his lord who both fought on the winning side, and no house of the map on the losing side
      When the battle's victories are recorded
      Then nothing is written down for the retainer

    # test: RecordSharedVictoriesUseCaseTests.Execute_KeepsTheEarlierVictory_WhenALaterFightWasWonAgainstNoHouseOfTheMap
    Scenario: A later fight with bandits does not renew an older victory
      Given a retainer who won beside his lord over a house of the map on day 12
      And who won beside him again on day 30 with no house of the map on the losing side
      When the battle's victories are recorded
      Then the victory written down is still that of day 12

    # test: RecordSharedVictoriesUseCaseTests.Execute_WritesNothingDown_WhenTheLordWasNotAmongTheWinners
    Scenario: A victory won without the lord is not written down
      Given a retainer who won a battle beside a stranger, his lord being elsewhere
      When the battle's victories are recorded
      Then nothing is written down for the retainer

    # test: RecordSharedVictoriesUseCaseTests.Execute_WritesNothingDownForTheLord_WhoWearsNobodysLivery
    Scenario: Nothing is written down for a house that wears nobody's livery
      Given a retainer and his lord who both fought on the winning side
      When the battle's victories are recorded
      Then nothing is written down for the lord

    # test: RecordSharedVictoriesUseCaseTests.Execute_KeepsTheLatestVictoryOnly
    Scenario: Only the latest shared victory is kept
      Given a retainer who won beside his lord on day 12 and again on day 30
      When the battle's victories are recorded
      Then the victory written down is that of day 30

  Rule: The houses of a battle are noted as they take the field, because a beaten lord's party is gone before the battle is closed

    # test: BattleRollTests.HousesOn_ReturnsNone_ForABattleNobodyWasNotedIn
    Scenario: A battle nobody was noted in has no houses
      Given a battle in which no house was noted
      When the houses of either side are asked for
      Then there are none

    # test: BattleRollTests.Note_KeepsEachSideOfABattleApart
    Scenario: Attackers and defenders are kept apart
      Given a house noted with the attackers of a battle and another with its defenders
      When the houses of each side are asked for
      Then each side names its own house only

    # test: BattleRollTests.Note_KeepsAHouseOnce_WhenTwoOfItsPartiesJoinTheSameSide
    Scenario: A house with two parties on one side is noted once
      Given a house noted twice with the attackers of a battle
      When the attacking houses are asked for
      Then the house is named once

    # test: BattleRollTests.Note_KeepsBattlesApart
    Scenario: Two battles are kept apart
      Given a house noted in one battle and another house in a second battle
      When the attacking houses of each battle are asked for
      Then each battle names its own house only

    # test: BattleRollTests.Close_ForgetsBothSidesOfThatBattleOnly
    Scenario: A battle that is over is forgotten, and no other
      Given a battle with a house noted on each side, and a second battle with a house noted
      When the first battle is closed
      Then the first battle has no houses and the second keeps its own

    # test: BattleRollTests.Clear_ForgetsEveryBattle
    Scenario: Leaving a campaign forgets every battle
      Given two battles with a house noted in each
      When the roll is cleared
      Then neither battle has any house

    # test: RecordSharedVictoriesUseCaseTests.Execute_WritesDownEveryRetainerWhoWonBesideHisLord
    Scenario: Every retainer who won beside the lord is written down
      Given a lord and two of his retainers who all fought on the winning side
      When the battle's victories are recorded
      Then two victories are written down

  Rule: A lord dubs the head of an esquire's house of his livery that won a battle at his side within 30 days

    # test: DubRetainerUseCaseTests.Execute_MakesTheHeadAKnightAndProclaimsIt_WhenTheHouseWonABattleAtItsLordsSide
    # test: DubRetainerUseCaseTests.Execute_MakesTheHouseReadAsAKnightsHouse_WhenItsHeadIsDubbed
    Scenario: A lord dubs the esquire who won at his side
      Given a baron who retains an esquire's house that won a battle at his side on day 90
      When the baron dubs its head on day 100
      Then the head is a knight since day 100, proclaimed from esquire to knight
      And the house reads as a knight's house

    # test: DubRetainerUseCaseTests.Execute_RaisesTheLordsGoodLordshipByThree_WhenHeDubsHisMan
    Scenario: Dubbing his man raises the lord's name
      Given a baron at 50 who retains an esquire's house that won a battle at his side
      When the baron dubs its head
      Then his good lordship is 53

    # test: DubRetainerUseCaseTests.Execute_AsksNoFavourOfTheHouse
    Scenario: No favour is asked of a house of the map
      Given an esquire's house whose head has no favour with his lord and won a battle at his side
      When the lord dubs its head
      Then the head is dubbed and still has no favour with him

    # test: DubRetainerUseCaseTests.Execute_LeavesTheIndentureAndItsFeeAsTheyWere_UntilTheFeesAreReRated
    # test: DubRetainerUseCaseTests.Execute_GivesTheNewKnightAKnightsFee_WhenTheFeesAreReRatedAfterwards
    Scenario: The new knight draws a knight's fee once the fees are re-rated
      Given an esquire's house retained for 2000 a year whose head is dubbed
      Then its indenture still stands at 2000 a year
      And when the fees are re-rated it stands at 3500 a year

    # test: DubRetainerUseCaseTests.Execute_CountsAVictoryOfTheLastThirtyDaysOnly
    Scenario Outline: Only a victory of the last 30 days counts
      Given an esquire's house that won a battle at its lord's side on day <victory>
      When the lord dubs its head on day 100
      Then the answer is "<answer>"

      Examples:
        | victory | answer            |
        | 70      | dubbed            |
        | 69      | no recent victory |

    # test: DubRetainerUseCaseTests.Execute_RefusesAsNoRecentVictory_WhenTheHouseNeverWonAtItsLordsSide
    Scenario: An esquire who never won at his lord's side is not dubbed
      Given an esquire's house of a lord's livery with no victory written down
      When the lord dubs its head
      Then he is refused for want of a recent victory, the head is still an esquire and the lord is not judged

    # test: DubRetainerUseCaseTests.Execute_RefusesAsNoRecentVictory_WhenTheVictoryWasWonAtAnotherLordsSide
    Scenario: A victory won at a former lord's side does not count
      Given an esquire's house whose last victory was won at the side of the lord it served before
      When its present lord dubs its head
      Then he is refused for want of a recent victory

    # test: DubRetainerUseCaseTests.Execute_RefusesAsNotRetained_WhenTheHouseWearsAnotherLordsLivery
    Scenario: A lord dubs only the men of his own livery
      Given an esquire's house that wears another lord's livery
      When a stranger dubs its head
      Then he is refused as the house is not his, and the head is still an esquire

    # test: DubRetainerUseCaseTests.Execute_RefusesAsNotAnEsquiresHouse_WhenTheHouseIsOfAnotherDegree
    Scenario Outline: Only the head of an esquire's house is dubbed
      Given a <degree>'s house of an earl's livery that won a battle at his side
      When the earl dubs its head
      Then he is refused as it is no esquire's house, and nothing is proclaimed

      Examples:
        | degree    |
        | gentleman |
        | knight    |
        | baron     |

    # test: DubRetainerUseCaseTests.Execute_RefusesAsLordNotAKnight_WhenTheLordIsHimselfBelowAKnight
    # test: DubRetainerUseCaseTests.Execute_LetsAKnightDubTheEsquireOfHisLivery
    Scenario Outline: Only a knight can make a knight
      Given an esquire's house that won a battle at the side of its lord, <lord>
      When the lord dubs its head
      Then the answer is "<answer>"

      Examples:
        | lord       | answer            |
        | an esquire | lord not a knight |
        | a knight   | dubbed            |

    # test: DubRetainerUseCaseTests.Execute_RefusesASecondDubbing_BecauseTheHouseIsAKnightsNow
    Scenario: A house is dubbed once
      Given a baron at 50 who dubbed the head of an esquire's house of his livery
      When he dubs the same head again
      Then he is refused as it is no esquire's house, and his good lordship is still 53

    # test: DubRetainerUseCaseTests.Refusal_IsNull_WhenTheLordCouldDubTheHeadOfTheHouse
    Scenario: A lord who could dub is not refused
      Given a baron who retains an esquire's house that won a battle at his side
      When I ask why he could not dub its head
      Then there is no reason

    # test: DubRetainerUseCaseTests.Refusal_IsNotAnEsquiresHouse_WhenTheRetainedHouseHasNoHead
    # test: DubRetainerUseCaseTests.Execute_DubsNobodyAndJudgesNobody_WhenTheRetainedHouseHasNoHead
    Scenario: A retained house with no head has nobody to dub
      Given a house of a baron's livery that won a battle at his side and has lost its head
      When the baron dubs its head
      Then he is refused as it is no esquire's house, for a house without a head reads as a knight's
      And nothing is proclaimed and his good lordship is still 50

    # test: DubRetainerUseCaseTests.Refusal_IsNull_WhenTheLordsHouseHasNoHeadAndSoReadsAsAKnights
    Scenario: A lord's house with no head reads as a knight's and can still dub
      Given an esquire's house that won a battle at the side of its lord, whose own house has lost its head
      When I ask why the lord could not dub its head
      Then there is no reason

    # test: DubRetainerUseCaseTests.Execute_KeepsAKnightsRetainerInHisLivery_AfterTheWeeklyReview
    Scenario: A knight keeps the esquire he dubbed
      Given a knight who dubbed the head of an esquire's house of his livery
      When the retainers judge their lords
      Then the new knight's house is of his lord's own degree and stays in his livery

  Rule: Each week the lords dub the esquires of their livery, and the player's house is left out

    # test: LordsDubUseCaseTests.Execute_DubsTheEsquireWhoWonABattleAtHisLordsSide
    Scenario: A lord dubs his esquire in the weekly round
      Given a baron at 50 who retains an esquire's house that won a battle at his side five days ago
      When the lords dub
      Then the house is a knight's house and the baron's good lordship is 53

    # test: LordsDubUseCaseTests.Execute_DubsNobody_WhenNoEsquireWonABattleLately
    Scenario: No esquire is dubbed without a recent victory
      Given an esquire's house whose victory at its lord's side is more than 30 days old
      When the lords dub
      Then nobody is dubbed

    # test: LordsDubUseCaseTests.Execute_DubsTheEsquiresOfEveryLord
    Scenario: Every lord dubs his own esquires
      Given two lords who each retain an esquire's house that lately won a battle at his side
      When the lords dub
      Then both houses are knight's houses

    # test: LordsDubUseCaseTests.Execute_LeavesTheRetainersOfTheExemptHouseToItsOwnHand
    Scenario: The player's esquires are left to his own hand
      Given the player's house, which retains an esquire's house that lately won a battle at his side
      When the lords dub, leaving the player's house out
      Then nobody is dubbed and the player's good lordship is unjudged

    # test: LordsDubUseCaseTests.Execute_DoesNotDubTheExemptHouse
    Scenario: The player is not dubbed in the weekly round
      Given the player's esquire's house, which lately won a battle at its lord's side
      When the lords dub, leaving the player's house out
      Then the player is still an esquire

    # test: LordsDubUseCaseTests.Execute_DubsAHouseOnce_AndFindsNothingToDoTheWeekAfter
    Scenario: The weekly round dubs a house once
      Given a baron at 50 whose esquire was dubbed in last week's round
      When the lords dub again
      Then nobody is dubbed and the baron's good lordship is still 53

  Rule: A campaign opens with the affinities already standing (seeding)

    # test: SeedAffinitiesUseCaseTests.Execute_RetainsEveryHouseByItsOverlord_AndCountsThem
    Scenario: Every house with an overlord is retained by him
      Given a king, an earl who looks to the king and a knight who looks to the earl
      When the campaign opens
      Then both houses are retained by their overlords and two indentures are counted

    # test: SeedAffinitiesUseCaseTests.Execute_SealsWithTheFeeOfTheRetainersDegreeAndTheGivenDay
    Scenario: Seeded indentures carry the fee and the day
      Given a knight who looks to an earl
      When the campaign opens on day 9
      Then the knight pays 3500 a year from day 9

    # test: SeedAffinitiesUseCaseTests.Execute_RetainsNobody_WhenNoHouseHasAnOverlord
    Scenario: No overlords, no indentures
      Given houses that look to nobody
      When the campaign opens
      Then no indenture is sealed

    # test: SeedAffinitiesUseCaseTests.Execute_SkipsAnIndentureTheRulesRefuse_AndDoesNotCountIt
    Scenario: An overlord who does not outrank his man is skipped
      Given a knight who looks to an earl and a second knight who looks to the first
      When the campaign opens
      Then only the first indenture is sealed and counted

    # test: SeedAffinitiesUseCaseTests.Execute_SkipsAnHostilePair_WhenTheHostBindsHouseToAnEnemy
    Scenario: A house is not bound to an enemy overlord
      Given a knight at war with the earl he looks to
      When the campaign opens
      Then no indenture is sealed

    # test: SeedAffinitiesUseCaseTests.Execute_SealsNothingNew_WhenRunASecondTime
    Scenario: Seeding twice changes nothing
      Given the affinities have been seeded
      When the campaign is seeded again on a later day
      Then nothing new is sealed and the first seal day stands

    # test: SeedAffinitiesUseCaseTests.Execute_RetainsALesserHouseAtAnEsquiresFee_WhenTheLesserGentryWerePlacedFirst
    Scenario: A lesser house is retained at an esquire's fee when the campaign opens
      Given a baron and a lesser house that looks to him, its head placed as an esquire
      When the affinities are seeded
      Then the lesser house is retained for 2000 a year

    # test: SeedAffinitiesUseCaseTests.Execute_BindsALesserHouseToAKnight_WhoCouldNotRetainAnotherKnightsHouse
    Scenario: A knight retains an esquire's house, though not another knight's
      Given a knight's house to which an esquire's house and another knight's house look
      When the affinities are seeded
      Then the esquire's house is retained by the knight and the other knight's house is not

  Rule: A house takes a lord's fee only if it thinks well of him (willingness)

    # test: RetainerWillingnessTests.WouldServe_ReturnsFalse_WhenTheRelationIsBelowTheThreshold
    Scenario: A house will not serve a lord it dislikes
      Given a free house with relation -1 to a lord
      When I ask whether it would serve him
      Then the answer is no

    # test: RetainerWillingnessTests.WouldServe_ReturnsTrue_WhenTheHouseIsFreeAndTheRelationReachesTheThreshold
    Scenario Outline: A free house serves a lord it thinks well enough of
      Given a free house with relation <relation> to a lord
      When I ask whether it would serve him
      Then the answer is yes

      Examples:
        | relation |
        | 0        |
        | 1        |
        | 80       |

    # test: RetainerWillingnessTests.WouldServe_UsesTheConfiguredThreshold
    Scenario: The relation threshold can be configured
      Given the rules ask for relation 10
      Then a house with relation 9 refuses and a house with relation 10 accepts

    # test: RetainerWillingnessTests.WouldServe_ReturnsTrue_WhenTheNewLordIsTenAboveTheCurrentOne
    Scenario: A retained house changes lord for one ten points better
      Given a retainer whose lord stands at 50 and a new lord at 60
      When I ask whether it would serve the new lord
      Then the answer is yes

    # test: RetainerWillingnessTests.WouldServe_ReturnsFalse_WhenTheNewLordIsNineAboveTheCurrentOne
    Scenario: A retained house does not change lord for nine points
      Given a retainer whose lord stands at 50 and a new lord at 59
      When I ask whether it would serve the new lord
      Then the answer is no

    # test: RetainerWillingnessTests.WouldServe_ReturnsFalse_WhenTheNewLordIsNoBetterThanTheCurrentOne
    Scenario: A retained house does not change lord for an equal one
      Given a retainer whose lord and new lord both stand at 50
      When I ask whether it would serve the new lord
      Then the answer is no

    # test: RetainerWillingnessTests.WouldServe_CountsAnUnjudgedLordAsFifty_WhenComparingLords
    Scenario: An unjudged lord counts as fifty in the comparison
      Given a retainer whose lord was never judged and a new lord at 65
      When I ask whether it would serve the new lord
      Then the answer is yes

    # test: RetainerWillingnessTests.WouldServe_UsesTheConfiguredMargin
    Scenario: The poaching margin can be configured
      Given the rules ask for a margin of 5 and a new lord at 55
      When a retained house is asked whether it would serve him
      Then the answer is yes

    # test: RetainerWillingnessTests.WouldServe_ReturnsFalse_WhenTheRelationIsTooLowEvenForABetterLord
    Scenario: A disliked lord is refused however good his name
      Given a retainer and a new lord at 100 whom the retainer dislikes
      When I ask whether it would serve the new lord
      Then the answer is no

    # test: RetainerWillingnessTests.WouldServe_AsksALordForANameHisRetainersWouldNotLeave_WhenTheHouseServesNobody
    Scenario Outline: A house that serves nobody does not take the fee of a lord with a bad name
      Given a house that serves nobody and likes a lord who stands at <name>
      When the lord asks the house to serve him
      Then it "<answer>"

      Examples:
        | name | answer    |
        | 24   | would not |
        | 25   | would     |

    # test: RetainerWillingnessTests.WouldServe_UsesTheConfiguredNameBelowWhichRetainersLeave_WhenTheHouseServesNobody
    Scenario: The name a free house asks for is the one below which retainers leave
      Given the rules let retainers leave a lord below 60, and a lord nobody has judged
      When the lord asks a house that serves nobody to serve him
      Then it would not

    # test: RetainerWillingnessTests.WouldServe_AsksTheSameNameOfANewLord_WhenTheHouseServesALordWithAFarWorseName
    Scenario Outline: No house comes over to a lord with a bad name, however much worse its own lord's is
      Given a house bound to a lord at 10, and another lord it likes who stands at <name>
      When the other lord asks the house to serve him
      Then it "<answer>"

      Examples:
        | name | answer    |
        | 24   | would not |
        | 25   | would     |

  Rule: The lords build their affinities among themselves, and a house leaves its lord only for one with a clearly better name

    # test: LordsRetainUseCaseTests.Execute_RetainsTheHouseByTheLordWithTheBestGoodLordship
    Scenario: A free house takes the lord with the best name
      Given a gentleman and two knights of one realm standing at 60 and 70
      When the lords retain
      Then the gentleman is retained by the knight at 70

    # test: LordsRetainUseCaseTests.Execute_PrefersTheBetterLiked_WhenGoodLordshipTies
    Scenario: Equal names, the better liked lord wins
      Given two knights with equal good lordship and relations of 5 and 30 with the gentleman
      When the lords retain
      Then the gentleman is retained by the one he likes at 30

    # test: LordsRetainUseCaseTests.Execute_PrefersTheLowestId_WhenGoodLordshipAndRelationTie
    Scenario: Equal names and relations, the lowest id wins
      Given two knights alike in name and relation
      When the lords retain
      Then the gentleman is retained by the one with the lower id

    # test: LordsRetainUseCaseTests.Execute_RanksGoodLordshipAboveRelation
    Scenario: A better name beats a warmer relation
      Given a knight at 51 and another at 50 whom the gentleman likes at 90
      When the lords retain
      Then the gentleman is retained by the knight at 51

    # test: LordsRetainUseCaseTests.Execute_IgnoresALordOfAnotherRealm_EvenWithTheBestName
    Scenario: Only lords of the same realm are considered
      Given a knight of the same realm and a knight of another realm at 100
      When the lords retain
      Then the gentleman is retained by the knight of his own realm

    # test: LordsRetainUseCaseTests.Execute_RetainsNobody_WhenTheHouseBelongsToNoRealm
    Scenario: A house of no realm is left alone
      Given a gentleman who belongs to no realm and a knight
      When the lords retain
      Then nothing is sealed

    # test: LordsRetainUseCaseTests.Execute_LeavesTheExemptHouseUnretained
    Scenario: The player's house is left out
      Given the player's gentleman house and a knight of the same realm
      When the lords retain, leaving the player's house out
      Then the player's house is not retained

    # test: LordsRetainUseCaseTests.Execute_NeverChoosesTheExemptHouseAsLord
    Scenario: The player's house is never picked as a lord
      Given the player's knight house with the best name and another knight
      When the lords retain, leaving the player's house out
      Then the gentleman is retained by the other knight

    # test: LordsRetainUseCaseTests.Execute_LeavesTheOldLordForABetterOne_WhenHisNameIsBetterByTheMargin
    Scenario: A retained house leaves for a lord 10 points better
      Given a gentleman retained by a knight at 50 and another knight of the realm at 60
      When the lords retain
      Then the gentleman is retained by the knight at 60
      And the new indenture is reported as sealed
      And the old indenture is reported as left

    # test: LordsRetainUseCaseTests.Execute_KeepsOnlyTheNewIndenture_WhenAHouseChangesLords
    Scenario: Only the new indenture remains
      Given a gentleman retained by a knight at 50 and another knight at 100
      When the lords retain
      Then the gentleman has one indenture, with the knight at 100
      And the old lord retains nobody

    # test: LordsRetainUseCaseTests.Execute_LeavesTheHouseWithItsLord_WhenTheOtherLordIsBetterByLessThanTheMargin
    Scenario: A margin of less than 10 changes nothing
      Given a gentleman retained by a knight at 50 and another knight at 59
      When the lords retain
      Then the gentleman keeps his lord
      And nothing is sealed and nothing is left

    # test: LordsRetainUseCaseTests.Execute_ChoosesTheBestOfTheLordsBeyondTheMargin_WhenAHouseChangesLords
    Scenario: The best of the clearly better lords is chosen
      Given a gentleman retained by a knight at 50 and two knights at 70 and 90
      When the lords retain
      Then the gentleman is retained by the knight at 90

    # test: LordsRetainUseCaseTests.Execute_DoesNotMoveTheHouse_WhenTheBetterLordIsOfAnotherRealm
    Scenario: A better lord of another realm does not draw a house away
      Given a retained gentleman and a knight of another realm at 100
      When the lords retain
      Then the gentleman keeps his lord

    # test: LordsRetainUseCaseTests.Execute_DoesNotMoveTheHouse_WhenTheBetterLordIsNotOfGreaterDegree
    Scenario: A better lord of no greater degree does not draw a house away
      Given a knight retained by an earl and an equal knight at 100
      When the lords retain
      Then the knight keeps his lord

    # test: LordsRetainUseCaseTests.Execute_DoesNotMoveTheHouse_WhenItDislikesTheBetterLord
    Scenario: A retained house does not leave for a lord it dislikes
      Given a retained gentleman and a knight at 100 whom he dislikes
      When the lords retain
      Then the gentleman keeps his lord

    # test: LordsRetainUseCaseTests.Execute_DoesNotMoveTheHouse_WhenItIsAtWarWithTheBetterLord
    Scenario: A retained house does not leave for an enemy
      Given a retained gentleman and a knight at 100 at war with him
      When the lords retain
      Then the gentleman keeps his lord

    # test: LordsRetainUseCaseTests.Execute_DoesNotMoveTheHouse_WhenTheBetterLordWouldMakeALoop
    Scenario: A retained house does not leave for a lord who would loop
      Given a house retained by a knight and an earl at 100 who is retained by that house
      When the lords retain
      Then the house keeps its lord

    # test: LordsRetainUseCaseTests.Execute_MovesNoHouseOfAnExemptHouse_AndNeverTakesTheExemptHouseAsALord
    Scenario: The exempt house stays with its lord
      Given the player's gentleman house retained by a knight and a knight at 100
      When the lords retain, leaving the player's house out
      Then the player's house keeps its lord

    # test: LordsRetainUseCaseTests.Execute_LetsAHouseRetainedByTheExemptHouseLeaveItForABetterLord
    Scenario: A house retained by the player's house may leave him
      Given a gentleman retained by the player's knight house and another knight at 100
      When the lords retain, leaving the player's house out
      Then the gentleman is retained by the other knight
      And the player's indenture is reported as left

    # test: LordsRetainUseCaseTests.Execute_NeverTakesTheExemptHouseAsTheNewLord_WhenAHouseChangesLords
    Scenario: A house never leaves for the player's house
      Given a retained gentleman and the player's knight house at 100
      When the lords retain, leaving the player's house out
      Then the gentleman keeps his lord

    # test: LordsRetainUseCaseTests.Execute_ChangesLordsForAtMostThreeHouses_InOneRound
    Scenario: At most three houses change lords in a round
      Given five gentlemen retained by an earl and another earl at 100
      When the lords retain
      Then three of them leave for the better earl
      And the other two stay

    # test: LordsRetainUseCaseTests.Execute_LetsTheRemainingHousesChangeLordsInTheNextRound_WhenTheCapWasReached
    Scenario: The houses left over move in the next round
      Given four gentlemen retained by an earl, another earl at 100, and a round already held
      When the lords retain again
      Then the fourth gentleman leaves for the better earl

    # test: LordsRetainUseCaseTests.Execute_DoesNotLimitHousesThatServeNobody_ByTheCapOnChangingLords
    Scenario: Houses that serve nobody are not limited by the cap
      Given six gentlemen who serve nobody and an earl
      When the lords retain
      Then all six are retained by the earl
      And no indenture is reported as left

    # test: LordsRetainUseCaseTests.Execute_SealsFreeHousesAfterTheCapOnChangingLordsIsReached
    Scenario: A free house is sealed even after the cap is reached
      Given four retained gentlemen who all want to leave, and a free gentleman listed after them
      When the lords retain
      Then the free gentleman is retained by the better earl

    # test: LordsRetainUseCaseTests.Execute_SkipsALordTheHouseDislikes_AndTakesTheNextBest
    Scenario: A disliked lord is skipped
      Given a knight at 100 whom the gentleman dislikes and a decent knight at 40
      When the lords retain
      Then the gentleman is retained by the decent knight

    # test: LordsRetainUseCaseTests.Execute_SkipsALordWhoseSealWouldBeRefused
    Scenario: A lord the rules refuse is skipped
      Given an earl at 100 at war with the gentleman and a friendly knight
      When the lords retain
      Then the gentleman is retained by the friendly knight

    # test: LordsRetainUseCaseTests.Execute_RetainsNobody_WhenNoLordOutranksTheHouse
    Scenario: Equals do not retain each other
      Given two knights' houses of one realm
      When the lords retain
      Then nothing is sealed

    # test: LordsRetainUseCaseTests.Execute_ConsidersOnlyTheHousesGiven_WhenChoosingALord
    Scenario: A lord outside the houses given is not considered
      Given a gentleman and an earl who is not among the houses given
      When the lords retain
      Then nothing is sealed

    # test: LordsRetainUseCaseTests.Execute_SealsWithTheRetainersFeeAndTheGivenDay_AndReturnsTheIndentures
    Scenario: Sealed indentures carry the fee, the day and are reported
      Given a gentleman, an esquire and an earl of one realm
      When the lords retain on day 8
      Then two indentures are sealed for 1000 and 2000 a year, dated day 8

    # test: LordsRetainUseCaseTests.Execute_ReturnsNothing_WhenNoHousesAreGiven
    Scenario: No houses, nothing sealed
      Given no houses
      When the lords retain
      Then nothing is sealed

    # test: LordsRetainUseCaseTests.Execute_PassesOverALordWhoRetainsAsManyHousesAsHisDegreeAllows_ForAFreeHouse
    Scenario: A lord with a full livery is passed over by a free house
      Given a gentleman who serves nobody and a knight who already retains two houses
      When the lords retain
      Then the gentleman stays free and the knight still retains two houses

    # test: LordsRetainUseCaseTests.Execute_TakesTheNextBestLordWithRoom_WhenTheBestLordIsFull_ForAFreeHouse
    Scenario: A free house takes the next best lord with room
      Given a free gentleman, a knight at 100 with a full livery and a knight at 60 with room
      When the lords retain
      Then the gentleman is retained by the knight at 60

    # test: LordsRetainUseCaseTests.Execute_LeavesTheHouseWithItsOldLord_WhenTheBetterLordIsFull
    Scenario: A house does not change to a better lord whose livery is full
      Given a gentleman retained by a knight, and a better knight at 100 with a full livery
      When the lords retain
      Then the gentleman keeps his lord and nobody leaves

    # test: LordsRetainUseCaseTests.Execute_MovesTheHouseToTheNextBestLordWithRoom_WhenTheBestLordIsFull
    Scenario: A house changing lords takes the next best lord with room
      Given a gentleman retained by a knight, a better knight at 100 with a full livery and another at 80 with room
      When the lords retain
      Then the gentleman leaves for the knight at 80

    # test: LordsRetainUseCaseTests.Execute_LetsALordOneBelowHisLimitTakeOneMoreHouse
    Scenario: A lord one below his limit can take one more house
      Given a gentleman who serves nobody and a knight who retains one house
      When the lords retain
      Then the knight retains the gentleman and two houses in all

    # test: LordsRetainUseCaseTests.Execute_StopsTakingHouses_WhenTheLordReachesHisLimitInTheRound
    Scenario: A lord stops taking houses when he reaches his limit in the round
      Given three free gentlemen and one knight
      When the lords retain
      Then two indentures are sealed and the knight retains two houses

    # test: LordsRetainUseCaseTests.Execute_LetsAHigherDegreeTakeMoreHouses_ThanALowerOne
    Scenario: A baron takes more houses than a knight
      Given a free gentleman and a baron who retains four houses
      When the lords retain
      Then the baron retains the gentleman and five houses in all

    # test: LordsRetainUseCaseTests.Execute_DoesNotRemoveHousesSeededAboveTheLimit
    Scenario: Houses seeded above the limit are not removed
      Given a knight who retains three houses, one above his limit
      When the lords retain
      Then he still retains three houses and nobody leaves him

    # test: LordsRetainUseCaseTests.Execute_LeavesAFreeHouseUnretained_WhenEveryLordsNameIsBelowTwentyFive
    Scenario: A free house stays free when the only lord has a bad name
      Given a free gentleman and a knight of his realm who stands at 10
      When the lords retain
      Then the gentleman serves nobody and nothing is sealed

    # test: LordsRetainUseCaseTests.Execute_RetainsAHouse_ThoughTheLordHoldsNoGold
    Scenario: The weekly round asks no lord to show his gold
      Given a free gentleman and a knight of his realm whose head holds no gold
      When the lords retain
      Then the gentleman serves the knight

    # test: LordsRetainUseCaseTests.Execute_LeavesTheHouseWithItsLord_WhenTheClearlyBetterLordsNameIsBelowTwentyFive
    Scenario: The weekly round moves no house to a lord with a bad name
      Given a gentleman retained by a knight at 10, and another knight of the realm at 24
      When the lords retain
      Then the gentleman still serves his lord and no house changes lords

  Rule: The houses that would take a lord's fee are his suitors, judged as the weekly round judges

    # test: SuitorsTests.Of_ListsAFreeLesserHouseOfTheLordsRealm
    # test: SuitorsTests.Refusal_IsNull_WhenTheHouseWouldTakeTheLordsFee
    Scenario: A free lesser house of the realm is a suitor
      Given an earl and a gentleman of one realm who serves nobody
      When I ask which houses would take the earl's fee
      Then the gentleman is listed, and nothing bars him

    # test: SuitorsTests.Of_LeavesOutAHouseOfAnotherRealm
    # test: SuitorsTests.Of_LeavesOutAHouseOfNoRealm
    # test: SuitorsTests.Refusal_IsOtherRealm_WhenTheHouseIsOfAnotherRealmOrOfNone
    Scenario: Only houses of the lord's own realm are suitors
      Given an earl, a gentleman of another realm and a gentleman of no realm
      When I ask which houses would take the earl's fee
      Then neither is listed, and the reason given is the other realm

    # test: SuitorsTests.Of_LeavesOutAHouseOfNoLesserDegreeThanTheLord
    # test: SuitorsTests.Of_LeavesOutAHouseAtWarWithTheLord
    # test: SuitorsTests.Of_LeavesOutAHouseThatIsNotGentle
    # test: SuitorsTests.Refusal_IsUnfit_WhenTheSealWouldNeverBeGiven
    Scenario: A house the lord could never retain is no suitor
      Given an earl, and houses of his realm that are his equal, greater than him, at war with him, or not gentle
      When I ask which houses would take the earl's fee
      Then none of them is listed, and the reason given is that they are unfit

    # test: SuitorsTests.Of_IsEmpty_WhenTheLordsLiveryIsFull
    # test: SuitorsTests.Refusal_IsLiveryFull_WhenTheLordRetainsAsManyHousesAsHisDegreeAllows
    # test: SuitorsTests.HasRoom_IsFalse_WhenTheLordRetainsAsManyHousesAsHisDegreeAllows
    Scenario: A lord with a full livery has no suitors
      Given a knight who retains two houses and a free gentleman of his realm
      When I ask which houses would take the knight's fee
      Then nobody is listed, and the reason given is the full livery

    # test: SuitorsTests.HasRoom_IsTrue_WhenTheLordIsOneHouseBelowHisLimit
    Scenario: A lord one house below his limit has room
      Given a knight who retains one house
      When I ask whether his livery has room
      Then the answer is yes

    # test: SuitorsTests.Of_LeavesOutAHouseThatDislikesTheLord
    # test: SuitorsTests.Refusal_IsUnwilling_WhenTheHouseWouldNotServeTheLord
    Scenario: A house that thinks ill of the lord is no suitor
      Given an earl and a free gentleman of his realm whose relation with him is -1
      When I ask which houses would take the earl's fee
      Then the gentleman is not listed, and the reason given is that he is unwilling

    # test: SuitorsTests.Of_ListsAHouseThatServesAnotherLord_WhenTheLordsNameIsBetterByTheMargin
    # test: SuitorsTests.Of_LeavesOutAHouseThatServesAnotherLord_WhenTheLordsNameIsBetterByLessThanTheMargin
    Scenario: A house that serves another lord comes over only for a name 10 points better
      Given a gentleman retained by an earl at 50, and another earl of the realm
      When the other earl stands at 60
      Then the gentleman is his suitor
      But when he stands at 59 the gentleman is not

    # test: SuitorsTests.Of_LeavesOutTheHousesTheLordRetainsAlready
    Scenario: A lord's own retainers are not his suitors
      Given an earl at 100 who retains a gentleman
      When I ask which houses would take the earl's fee
      Then the gentleman is not listed

    # test: SuitorsTests.Of_LeavesOutAHouseTheHostDoesNotCountAmongTheHouses
    Scenario: Only the houses of the host's feudal map are asked
      Given an earl and a gentleman of his realm whom the host does not count among the houses
      When I ask which houses would take the earl's fee
      Then the gentleman is not listed

    # test: SuitorsTests.Of_PutsTheHighestDegreeFirst_ThenTheLowestId
    Scenario: Suitors are listed by degree, then by id
      Given an earl with four suitors: a baron, a knight and gentlemen "a" and "b"
      When I ask which houses would take the earl's fee
      Then they are listed baron, knight, gentleman "a", gentleman "b"

    # test: SuitorsTests.Of_NamesTheHousesTheWeeklyRoundSendsToTheLord_WhenHeIsTheOnlyGreaterHouseOfTheRealm
    Scenario: The suitors of a lord are the houses the weekly round would send him
      Given an earl who is the only greater house of his realm
      And gentlemen who are willing, at war with him, unfriendly to him, or of another realm
      When I list his suitors and then the lords retain
      Then the houses the round seals to him are exactly his suitors: the willing gentleman

    # test: SuitorsTests.Of_LeavesOutAHouseThatServesNobody_WhenTheLordsNameIsBelowTwentyFive
    Scenario: A lord with a bad name has no suitors among the houses that serve nobody
      Given an earl at 24 and a free gentleman of his realm
      When I ask which houses would take the earl's fee
      Then the gentleman is not listed

    # test: SuitorsTests.Of_ListsAHouse_ThoughTheLordCouldNotShowItASeasonOfItsFee
    Scenario: A house stays a suitor of a lord who could not pay it today
      Given an earl whose head holds no gold, and a free gentleman of his realm
      When I ask which houses would take the earl's fee
      Then the gentleman is listed

    # test: SuitorsTests.Of_LeavesOutAHouseWhoseLordsNameIsFarWorse_WhenTheLordsOwnNameIsBelowTwentyFive
    Scenario: A lord with a bad name has no suitors among the houses that serve a worse lord
      Given an earl at 24, and a gentleman retained by an earl at 10
      When I ask which houses would take the earl's fee
      Then the gentleman is not listed

    # test: SuitorsTests.KeptAwayByIllWill_ListsAHouseThatOnlyItsIllWillKeepsFromTheLordsFee
    Scenario: A house that only ill will keeps away is named as such
      Given an earl, a free gentleman of his realm who dislikes him and another who does not
      When I ask which houses only ill will keeps from the earl's fee
      Then the gentleman who dislikes him is listed, alone

    # test: SuitorsTests.KeptAwayByIllWill_LeavesOutAHouseThatWouldNotComeOverEvenIfItLikedTheLord
    Scenario: A house with another reason to stay is not counted as kept away by ill will
      Given an earl, and a gentleman who dislikes him and serves a lord whose name is no worse
      When I ask which houses only ill will keeps from the earl's fee
      Then none is listed

    # test: SuitorsTests.KeptAwayByIllWill_LeavesOutHousesTheLordCouldNotRetainAnyway
    Scenario: Houses he could never retain are not counted as kept away by ill will
      Given an earl disliked by a house of another realm, by an earl and by a commoner
      When I ask which houses only ill will keeps from the earl's fee
      Then none is listed

    # test: SuitorsTests.KeptAwayByIllWill_IsEmpty_WhenTheLordsNameIsBelowTwentyFive
    Scenario: A lord with a bad name is not kept from houses by ill will alone
      Given an earl at 24 and a free gentleman of his realm who dislikes him
      When I ask which houses only ill will keeps from the earl's fee
      Then none is listed

    # test: SuitorsTests.KeptAwayByIllWill_IsEmpty_WhenTheLordsLiveryIsFull
    Scenario: A lord whose livery is full is not kept from houses by ill will
      Given a knight who retains two houses and a free gentleman of his realm who dislikes him
      When I ask which houses only ill will keeps from the knight's fee
      Then none is listed

  Rule: The player is told when more houses would take his fee, counted as the Affinity page lists them once the week's changes are done

    # test: SuitorTidingsTests.Count_SaysOneHouseWouldTakeHisFee_WhenOneHouseWould
    Scenario: One house would take his fee
      Given a duke of Lancaster and a free knight's house of Lancaster
      When the houses that would take his fee are counted
      Then he is told "1 house would take your fee."

    # test: SuitorTidingsTests.Count_SaysNothing_WhenNoMoreHousesWouldTakeHisFeeThanAtTheLastCount
    Scenario: No more houses than at the last count is no news
      Given the houses that would take his fee were counted once
      When they are counted again and are no more
      Then nothing is said

    # test: SuitorTidingsTests.Count_CountsOnlyTheHousesTheLedgerListsNow_WhenTheWeeksFadeHasTakenOneAway
    Scenario: A house the week's fading of names took away is not counted
      Given a knight's house that would leave its lord for the player at his name of 60
      When the names fade a step in the same weekly tick
      Then the Affinity page lists no house, and the count says nothing

    # test: SuitorTidingsTests.TellIfDue_CountsNothing_UntilTheWeekIsDone
    Scenario: The count waits for the first hour after the weekly tick
      Given a house that would take his fee
      When the hourly tick comes before any weekly tick has asked for a count
      Then nothing is counted

  Rule: A lord with no suitors is told where his name stands, the name that would win him a house today, and what raises a name

    # test: RetainerWinningNameTests.NameThatWinsOver_IsThePresentLordsNamePlusTen
    Scenario Outline: A house that serves a lord comes over for a name ten above his
      Given a house retained by a lord whose name stands at <present>
      When I ask what name would win the house for another lord it does not dislike
      Then it is <name>

      Examples:
        | present | name |
        | 50      | 60   |
        | 52      | 62   |
        | 90      | 100  |

    # test: RetainerWinningNameTests.NameThatWinsOver_IsTheLowestNameAtWhichTheHouseWouldServe
    Scenario Outline: The name that wins a house is the lowest at which it would serve
      Given a house retained by a lord whose name stands at <present>
      When another lord's name stands one below the name that wins the house, and then at it
      Then the house would not serve him one below, and would at the name

      Examples:
        | present |
        | 52      |
        | 5       |

    # test: RetainerWinningNameTests.NameThatWinsOver_IsNoLessThanTheNameBelowWhichRetainersLeave
    Scenario: No house is won by a name below 25
      Given a house retained by a lord whose name stands at 5
      When I ask what name would win the house for another lord
      Then it is 25

    # test: RetainerWinningNameTests.NameThatWinsOver_IsNull_WhenTheHouseServesNobody
    # test: RetainerWinningNameTests.NameThatWinsOver_IsNull_WhenTheHouseServesTheLordAlready
    # test: RetainerWinningNameTests.NameThatWinsOver_IsNull_WhenTheHouseThinksTooIllOfTheLord
    # test: RetainerWinningNameTests.NameThatWinsOver_IsNull_WhenThePresentLordsWordOfABaronyStands
    # test: RetainerWinningNameTests.NameThatWinsOver_IsNull_WhenThePresentLordsNameIsOutOfReach
    Scenario Outline: No name wins a house that a better name alone would not bring over
      Given a house that <why>
      When I ask what name would win the house for the lord
      Then there is none

      Examples:
        | why                                                |
        | serves nobody                                      |
        | serves the lord already                            |
        | serves another lord and dislikes this one          |
        | holds its present lord's open word of a barony     |
        | serves a lord whose name stands at 91              |

    # test: SuitorsWinningNameTests.LowestNameThatWinsAHouse_IsThePresentLordsNamePlusTen_WhenOnlyHisNameKeepsAHouseAway
    Scenario: The name that would win a lord a house today
      Given an earl at 50, and a gentleman of his realm retained by a lord at 52
      When I ask the lowest name that would win the earl a house today
      Then it is 62

    # test: SuitorsWinningNameTests.LowestNameThatWinsAHouse_IsTheLeastAsked_WhenSeveralHousesServeLordsOfBetterName
    Scenario: Of several houses the nearest is named
      Given an earl at 50, and houses of his realm retained by lords at 70, 52 and 85
      When I ask the lowest name that would win the earl a house today
      Then it is 62

    # test: SuitorsWinningNameTests.LowestNameThatWinsAHouse_IsNull_WhenNoHouseServesAnotherLord
    # test: SuitorsWinningNameTests.LowestNameThatWinsAHouse_LeavesOutAHouseThatAlsoThinksIllOfTheLord
    # test: SuitorsWinningNameTests.LowestNameThatWinsAHouse_LeavesOutHousesTheLordCouldNotRetainAnyway
    # test: SuitorsWinningNameTests.LowestNameThatWinsAHouse_LeavesOutTheLordsOwnRetainers
    # test: SuitorsWinningNameTests.LowestNameThatWinsAHouse_IsNull_WhenTheLordsLiveryIsFull
    # test: SuitorsWinningNameTests.LowestNameThatWinsAHouse_IsNull_OnceTheLordsNameHasReachedIt
    Scenario Outline: No name is given when a better name alone would win no house
      Given an earl and <houses>
      When I ask the lowest name that would win him a house today
      Then there is none

      Examples:
        | houses                                                                  |
        | only a free gentleman, who is a suitor already                          |
        | a gentleman who serves a lord at 52 and also dislikes the earl          |
        | houses of another realm or of his own degree that serve lords at 52     |
        | only the houses that wear his own livery                                |
        | a full livery, and a gentleman who serves a lord at 52                  |
        | a gentleman who serves a lord at 52, the earl's own name being 62       |

    # test: GoodLordshipAffairsTests.WhyNoSuitorsOf_SaysWhereTheNameStandsAndTheNameThatWouldWinAHouse_WhenOnlyALordsBetterNameKeepsItAway
    Scenario: The page says the name that would win a house
      Given a baron at 50 with no suitors, and a gentleman of his realm retained by a lord at 52
      When he reads why no house would take his fee
      Then it reads "Your name for good lordship stands at 50: a house that serves a lord would leave him for you at 62. A name rises with battles and wars won, a seat taken, a word kept and your own men rewarded."

    # test: GoodLordshipAffairsTests.WhyNoSuitorsOf_SaysWhereTheNameStandsAndHowANameRises_WhenNoNameWouldWinAHouseToday
    Scenario: The page says where the name stands when no name would win a house today
      Given a baron at 57 with no house of lesser degree in his realm
      When he reads why no house would take his fee
      Then it reads "No house of lesser degree in your realm would take your fee today. Your name for good lordship stands at 57. A name rises with battles and wars won, a seat taken, a word kept and your own men rewarded."

    # test: GoodLordshipAffairsTests.WhyNoSuitorsOf_StillGivesTheNearerReasonFirst_WhenTheNameIsBelowTwentyFive
    Scenario: A name below 25 is still the reason given first
      Given a baron at 24 with no suitors
      When he reads why no house would take his fee
      Then it reads "Your name for good lordship stands at 24. No house takes the fee of a lord whose name is below 25."

    # test: GoodLordshipAffairsTests.WhyNoSuitorsOf_NamesTheHouseAndWhatWouldMendIt_WhenOneHouseThinksTooIllOfHim
    Scenario: The page names the house that thinks too ill of him, and what would mend it
      Given a baron at 50 with no suitors, and a free gentleman "percy" of his realm whose head stands at -1 with him
      When he reads why no house would take his fee
      Then it reads "percy thinks too ill of you: their head's relation with you must rise to 0 or more."

    # test: GoodLordshipAffairsTests.WhyNoSuitorsOf_NamesThreeHousesAndCountsTheRest_WhenMoreThanThreeThinkTooIllOfHim
    Scenario: The page names three of the houses that think too ill of him and counts the rest
      Given a baron at 50 with no suitors, and five free gentlemen of his realm whose heads stand at -1 with him
      When he reads why no house would take his fee
      Then it reads "percy, neville, grey and 2 more think too ill of you: their heads' relation with you must rise to 0 or more."
      And the relation it asks is the one the rules ask of a willing house, still 0

    # test: GoodLordshipAffairsTests.WhyNoSuitorsOf_SaysWhoMayRetainAndNothingOfHisName_WhenNoHouseOfHisRealmStandsBelowAnEsquire
    Scenario: An esquire with no gentle house beneath him is told who may retain, and nothing of his name
      Given an esquire with no suitors, and only a knight's house and a baron's house in his realm
      When he reads why no house would take his fee
      Then it reads "A lord retains gentle houses of lesser degree than his own, and no house of your realm stands below an esquire's. A knight may retain an esquire's house."

    # test: GoodLordshipAffairsTests.WhyNoSuitorsOf_SaysWhoMayRetain_ToAGentleman
    Scenario: A gentleman is told who may retain
      Given a gentleman with no suitors, and only a baron's house in his realm
      When he reads why no house would take his fee
      Then it reads "A lord retains gentle houses of lesser degree than his own, and no house of your realm stands below a gentleman's. A knight may retain an esquire's house."

    # test: GoodLordshipAffairsTests.NameForGoodLordshipOf_SaysWhatMovesTheName_ForAHouseThatCanRetain
    Scenario: A lord's own name for good lordship has its own row on the Affinity page
      Given the player is a baron whose name for good lordship is 50
      When he opens the Affinity page
      Then under "Your affinity" a row "Your name for good lordship" reads "50 of 100"
      And it says "Houses weigh it before they take your fee. A name rises with battles and wars won, a seat taken, a word kept and your own men rewarded. It falls with battles lost, captivity, a broken word, an office taken back and fees unpaid."

    # test: GoodLordshipAffairsTests.NameForGoodLordshipOf_IsNull_ForAHouseThatCouldRetainNobody
    Scenario: A house that could retain nobody has no row for its name
      Given a gentleman with no house of his realm below him
      When he opens the Affinity page
      Then there is no row for his name for good lordship

    # test: GoodLordshipAffairsTests.WhyNoSuitorsOf_GivesAnEsquireTheUsualReason_WhenAGentlemansHouseOfHisRealmStandsBelowHim
    Scenario: An esquire with a gentleman's house beneath him hears the usual reason
      Given an esquire with no suitors, and a free gentleman "percy" of his realm whose head stands at -1 with him
      When he reads why no house would take his fee
      Then it reads "percy thinks too ill of you: their head's relation with you must rise to 0 or more."

    # test: NamesTests.Patrons_NamesTheFirstThreeHousesAndCountsTheRest
    Scenario Outline: Houses are named in a sentence, three at most, the rest counted
      When the houses "<houses>" are named with three at most
      Then they read "<named>"

      Examples:
        | houses                            | named                           |
        | percy                             | percy                           |
        | percy,neville                     | percy and neville               |
        | percy,neville,grey                | percy, neville and grey         |
        | percy,neville,grey,stanley        | percy, neville, grey and 1 more |
        | percy,neville,grey,stanley,talbot | percy, neville, grey and 2 more |

  Rule: A lord retains a suitor by his own hand, and the player decides who wears his livery

    # test: RetainSuitorUseCaseTests.Execute_SealsTheIndentureForTheHousesFeeOnTheDay_WhenTheHouseIsASuitor
    Scenario: A lord retains a house that would take his fee
      Given an earl whose head holds a season of a knight's fee in gold, and a free knight of his realm
      When the earl retains the knight on day 6
      Then the indenture is sealed for 3500 a year, dated day 6

    # test: RetainSuitorUseCaseTests.Execute_RetainsAHouseTheWeeklyRoundLeavesAlone_WhenTheLordIsTheExemptHouse
    Scenario: No house picks the player for its lord, so he retains it himself
      Given the player's earl house and a free knight of his realm
      When the lords retain, leaving the player's house out
      Then the knight still serves nobody
      And when the player retains the knight, the knight wears his livery

    # test: RetainSuitorUseCaseTests.Execute_KeepsOnlyTheNewIndenture_WhenTheHouseServedAnotherLord
    # test: RetainSuitorUseCaseTests.Execute_JudgesNeitherLord_WhenTheHouseChangesLords
    Scenario: A suitor who served another lord leaves him
      Given a knight retained by an earl at 50, and another earl at 60
      When the earl at 60 retains the knight
      Then the knight serves him and the old lord retains nobody
      And neither lord's good lordship changes

    # test: RetainSuitorUseCaseTests.Execute_GivesBackTheOfficesTheOldLordGave_WhenTheHouseServedAnotherLord
    Scenario: A suitor who changes lords gives back the old lord's offices
      Given a knight who is his lord's bailiff and the Crown's bailiff, and a lord with a clearly better name
      When the better lord retains the knight
      Then the old lord's office is vacant
      And the knight keeps the office he holds of the Crown

    # test: RetainSuitorUseCaseTests.Execute_Refuses_WhenTheHouseServesALordWhoseNameIsNotClearlyWorse
    # test: RetainSuitorUseCaseTests.Execute_Refuses_WhenTheHouseDislikesTheLord
    Scenario: A house that would not serve the lord is refused as unwilling
      Given a knight whose lord stands 9 points below the earl, or a free knight who dislikes the earl
      When the earl tries to retain the knight
      Then he is refused as unwilling
      And the knight keeps his lord and the offices that lord gave him

    # test: RetainSuitorUseCaseTests.Execute_Refuses_WhenTheHouseIsOfAnotherRealm
    # test: RetainSuitorUseCaseTests.Execute_Refuses_WhenTheLordCouldNeverRetainTheHouse
    # test: RetainSuitorUseCaseTests.Execute_Refuses_WhenTheLordsLiveryIsFull
    Scenario Outline: A house that is no suitor is refused, with the reason
      Given a lord and a house that is "<what>"
      When he tries to retain it
      Then he is refused as "<result>" and nothing is sealed

      Examples:
        | what                                      | result     |
        | of another realm                          | OtherRealm |
        | of the lord's own degree                  | Unfit      |
        | willing, though the lord's livery is full | LiveryFull |

    # test: RetainSuitorUseCaseTests.Execute_Refuses_WhenTheHouseWearsTheLordsLiveryAlready
    Scenario: A house that wears his livery already is not retained twice
      Given an earl who retains a knight
      When he tries to retain the knight again
      Then he is refused as already his, and the indenture stands as it was

    # test: RetainSuitorUseCaseTests.Execute_Refuses_WhenTheLordCannotShowASeasonOfTheHousesFee
    Scenario: A lord who cannot show a season of the fee is refused
      Given an earl whose head holds 874 gold, and a free knight of his realm whose fee is 3500 a year
      When the earl tries to retain the knight
      Then he is refused as unable to pay, and the knight serves nobody

    # test: RetainSuitorUseCaseTests.Execute_TakesNoGoldFromTheLord_WhenHeRetainsTheHouse
    Scenario: The season's fee is shown, not paid
      Given an earl whose head holds 875 gold, and a free knight of his realm
      When the earl retains the knight
      Then the knight is retained and the earl's head still holds 875 gold

    # test: RetainSuitorUseCaseTests.Execute_LeavesTheHouseWithItsOldLordAndHisOffices_WhenTheNewLordCannotPay
    Scenario: A house does not leave its lord for one who cannot pay
      Given a knight who is his lord's bailiff, and an earl with a clearly better name whose head holds no gold
      When the earl tries to retain the knight
      Then he is refused as unable to pay
      And the knight keeps his lord and the office that lord gave him

    # test: RetainSuitorUseCaseTests.Execute_TellsWhyTheHouseIsNoSuitor_BeforeItAsksForTheGold
    Scenario: A house that is no suitor is refused for that, before the gold is asked for
      Given an earl whose head holds no gold, and a free knight who dislikes him
      When the earl tries to retain the knight
      Then he is refused as unwilling

    # test: RetainSuitorUseCaseTests.SeasonFeeOf_IsASeasonOfTheFeeOfTheHousesDegree
    Scenario Outline: The gold to show is a season of the fee of the house's degree
      Given a house of degree "<degree>"
      When I ask what a lord must show to retain it
      Then it is <gold> gold

      Examples:
        | degree    | gold |
        | Gentleman | 250  |
        | Esquire   | 500  |
        | Knight    | 875  |
        | Baron     | 1250 |

    # test: LordshipAffairsTests.GivenBack_CallsTheHouseTheyAndNamesItsOldLord
    Scenario Outline: A house that comes over says what it gives back, in the same words as a house cast off
      Given a house that served "courtenay" and held <offices> offices of his gift
      When the player retains it
      Then the reply ends "<given back>"

      Examples:
        | offices | given back                                                                 |
        | 0       | They give back the livery of courtenay.                                    |
        | 1       | They give back the livery of courtenay and the office courtenay gave them. |
        | 2       | They give back the livery of courtenay and the 2 offices courtenay gave them. |

    # test: LordshipAffairsTests.GivenBack_IsEmpty_ForAHouseThatServedNobody
    Scenario: A house that served nobody gives nothing back
      Given a house that wore nobody's livery
      When the player retains it
      Then the reply says nothing of a livery given back

    # test: FeeDueNoteTests.For_SaysWhatTheFeeBecomesAtTheWeeklyRound_ForAHouseJustDubbed
    Scenario: A retainer just dubbed reads its new degree and the fee it will draw
      Given "dynham", a retainer of the player at an esquire's fee of 2000, whose head has just been dubbed
      When the player reads his Affinity page
      Then dynham's row adds " A knight's house now: at the next weekly round its fee becomes a knight's, 3500 a year."

    # test: FeeDueNoteTests.For_IsEmpty_WhenTheFeeIsAlreadyTheFeeOfTheHousesDegree
    Scenario: A retainer whose fee was re-rated reads nothing more
      Given "dynham", a knight's house retained at a knight's fee of 3500
      When the player reads his Affinity page
      Then dynham's row adds nothing about its fee

  Rule: A lord must be able to pay his retainers

    # test: FeesDueTests.ForASeason_IsTwentyOneDaysOfAYearOfEightyFour
    Scenario Outline: A season of a fee is 21 days of a year of 84
      Given a yearly fee of <fee>
      When I ask what a season of it comes to
      Then it is <season>

      Examples:
        | fee  | season |
        | 1000 | 250    |
        | 2000 | 500    |
        | 3500 | 875    |
        | 5000 | 1250   |

    # test: FeesDueTests.ForAWeek_IsSevenDaysOfAllTheFeesTheLordOwes
    Scenario: A week of fees is 7 days of all the fees a lord owes
      Given a lord who retains a knight for 3500 a year and a gentleman for 1000, and another lord's retainer at 5000
      When I ask what a week of his fees comes to
      Then it is 375

    # test: FeesDueTests.ForAWeek_IsNothing_WhenTheLordRetainsNobody
    Scenario: A lord who retains nobody owes nothing
      Given a lord who retains nobody
      When I ask what a week of his fees comes to
      Then it is 0

    # test: FeesDueTests.CanShow_AsksTheHeadOfTheHouseForAtLeastTheSum
    Scenario Outline: The gold counted is that of the head of the house
      Given a lord whose head holds <gold> gold
      When he is asked to show 875
      Then he "<answer>"

      Examples:
        | gold | answer |
        | 875  | can    |
        | 874  | cannot |

    # test: FeesDueTests.CanShow_IsFalse_WhenTheHouseHasNoHead
    Scenario: A house with no head can show nothing
      Given a house that has no head
      When it is asked to show 0
      Then it cannot

    # test: JudgeUnpaidFeesUseCaseTests.Execute_LowersTheLordsGoodLordshipByThree_WhenHeHoldsLessThanAWeekOfHisFees
    Scenario: A lord who cannot show a week of his fees is thought the worse of
      Given a lord at 50 who owes 375 a week and whose head holds 374 gold
      When the retainers look to be paid
      Then he is judged for fees unpaid and his good lordship is 47

    # test: JudgeUnpaidFeesUseCaseTests.Execute_LeavesTheLordAlone_WhenHeHoldsExactlyAWeekOfHisFees
    Scenario: A lord who holds exactly a week of his fees is left alone
      Given a lord who owes 375 a week and whose head holds 375 gold
      When the retainers look to be paid
      Then nobody is judged

    # test: JudgeUnpaidFeesUseCaseTests.Execute_JudgesTheLordOnce_HoweverManyHousesHeRetains
    Scenario: A lord is judged once a week, however many houses he retains
      Given a lord at 50 with three retainers and no gold
      When the retainers look to be paid
      Then his good lordship is 47

    # test: JudgeUnpaidFeesUseCaseTests.Execute_JudgesEveryLordWhoCannotPay_AndNoOthers
    Scenario: Every lord who cannot pay is judged, and no lord who can
      Given two lords with retainers and no gold, and a third with retainers and 10000 gold
      When the retainers look to be paid
      Then the two are judged and the third is not

    # test: JudgeUnpaidFeesUseCaseTests.Execute_JudgesNoHouseThatRetainsNobody_ThoughItHoldsNoGold
    Scenario: A house that retains nobody is not judged
      Given a house with no gold that retains nobody
      When the retainers look to be paid
      Then it is not judged

    # test: JudgeUnpaidFeesUseCaseTests.Execute_TakesNoGoldAndEndsNoIndenture
    Scenario: Unpaid fees cost a name, not gold or retainers
      Given a lord with two retainers whose head holds 100 gold
      When the retainers look to be paid
      Then his head still holds 100 gold and both houses still serve him

    # test: JudgeUnpaidFeesUseCaseTests.Execute_JudgesALordWhoseHouseHasNoHead
    Scenario: A lord's house with no head cannot pay
      Given a house with no head that retains a house
      When the retainers look to be paid
      Then it is judged for fees unpaid

    # test: JudgeUnpaidFeesUseCaseTests.Execute_LetsTheRetainersLeaveAtTheReview_WhenTheUnpaidFeesSinkTheLordsNameBelowTwentyFive
    Scenario: Fees unpaid long enough lose a lord his retainers
      Given a lord at 27 with two retainers and no gold
      When the retainers look to be paid and then judge their lords
      Then his good lordship is 24 and both houses leave him

  Rule: Good lordship fades each week towards the middle

    # test: FadeGoodLordshipUseCaseTests.Execute_LowersAScoreAboveTheStartByOne
    Scenario: A name above the middle falls by one
      Given lord "lord" stands at 70
      When the names fade
      Then his good lordship is 69

    # test: FadeGoodLordshipUseCaseTests.Execute_RaisesAScoreBelowTheStartByOne
    Scenario: A name below the middle rises by one
      Given lord "lord" stands at 20
      When the names fade
      Then his good lordship is 21

    # test: FadeGoodLordshipUseCaseTests.Execute_LeavesAScoreAtTheStartAlone_AndWritesNothingForIt
    Scenario: A name at the middle is left alone and nothing is written
      Given lord "lord" stands at 50 and lord "unjudged" has never been judged
      When the names fade
      Then no house moved, "lord" stands at 50 and nothing is written for "unjudged"

    # test: FadeGoodLordshipUseCaseTests.Execute_ReturnsHowManyHousesMoved
    Scenario: The fade counts the houses that moved
      Given lords at 80, 10 and 50, and one never judged
      When the names fade
      Then two houses moved

    # test: FadeGoodLordshipUseCaseTests.Execute_LeavesHousesNotInTheListUntouched
    Scenario: Houses not in the list do not fade
      Given two lords at 80 and only one in the list
      When the names fade
      Then the other lord still stands at 80

    # test: FadeGoodLordshipUseCaseTests.Execute_ReturnsZeroAndChangesNothing_WhenNoHousesAreGiven
    Scenario: An empty list fades nothing
      Given lord "lord" stands at 80
      When the names fade for no houses
      Then no house moved and "lord" stands at 80

    # test: FadeGoodLordshipUseCaseTests.Execute_MovesAScoreOneStepAtATimeToTheStart_AndStopsThere
    Scenario: Repeated weeks bring a name to the middle and stop there
      Given lords at 53 and 47
      When the names fade four weeks running
      Then both stand at 50 and the fourth week moves nobody

    # test: FadeGoodLordshipUseCaseTests.Execute_FadesTowardsTheConfiguredStart
    Scenario: The middle is the configured start
      Given the rules start lords at 70 and lord "lord" stands at 50
      When the names fade
      Then his good lordship is 51

  Rule: Lords pay their retainers a fee each day (accounts)

    # test: RetainingAccountsTests.Draw_ReturnsNoLines_WhenNobodyIsRetained
    Scenario: No indentures, no fees
      Given no indentures
      When the day's retaining accounts are drawn
      Then there are no lines

    # test: RetainingAccountsTests.Draw_PaysTheRetainerAndChargesTheLord_ForEachIndenture
    Scenario: The retainer is paid and the lord charged
      Given a retainer bound to a lord for 3500 a year
      When the day's retaining accounts are drawn
      Then the retainer receives 42 and the lord pays 42

    # test: RetainingAccountsTests.Draw_UsesTheAnnualFeeDividedByEightyFourRounded_AsTheDailyRate
    Scenario Outline: The daily fee is the yearly fee over 84 days, rounded
      Given an indenture for <annual> a year
      When the day's retaining accounts are drawn
      Then the retainer receives <daily>

      Examples:
        | annual | daily |
        | 1000   | 12    |
        | 2000   | 24    |
        | 3500   | 42    |
        | 5000   | 60    |
        | 84     | 1     |
        | 4200   | 50    |
        | 0      | 0     |

    # test: RetainingAccountsTests.Draw_SumsToZeroForEachIndenture_AndOverall
    Scenario: What is paid equals what is received
      Given three indentures
      When the day's retaining accounts are drawn
      Then every indenture's two lines sum to zero and so does the whole book

    # test: RetainingAccountsTests.Draw_NetsAMiddleLordsFeesAgainstEachOther_WhenHeRetainsAndIsRetained
    Scenario: A middle lord's fees net out
      Given a lord who retains one house and is retained by a king for the same fee
      When the day's retaining accounts are drawn
      Then the lord's own lines sum to zero

    # test: RetainingAccountsTests.Draw_ChargesTheFeeOfTheDegreeTheIndentureWasSealedAt
    Scenario: The fee follows the degree at sealing
      Given a knight retained by an earl through the sealing rules
      When the day's retaining accounts are drawn
      Then the knight receives 42

    # test: RetainingAccountsTests.Draw_IsAnAccountSource_ForTheDaysAccounts
    Scenario: The retaining accounts plug into the day's book
      Given the retaining accounts seen as an account source
      When it draws with no indentures
      Then it yields nothing

  Rule: A gentleman asks a lord to retain him (seeking an indenture)

    # test: SeekIndentureUseCaseTests.Execute_RetainsTheHouseAndRaisesTheHeroToEsquire_WhenFavourIsEnough
    # test: SeekIndentureUseCaseTests.Execute_Retains_WhenFavourIsExactlyTwenty
    Scenario: A gentleman with twenty favour is retained and becomes an esquire
      Given a gentleman with 20 favour with an earl
      When he asks the earl to retain him on day 7
      Then he is retained for 1000 a year and raised to esquire, and the raise is proclaimed

    # test: SeekIndentureUseCaseTests.Execute_ReturnsFavourTooLow_WhenFavourIsNineteen
    Scenario: Nineteen favour is not enough
      Given a gentleman with 19 favour with an earl
      When he asks the earl to retain him
      Then he is told his favour is too low and nothing changes

    # test: SeekIndentureUseCaseTests.Execute_SpendsNoFavour_WhenTheLordRetainsTheHero
    Scenario: Being retained costs no favour
      Given a gentleman with 45 favour with an earl
      When the earl retains him
      Then he still has 45 favour

    # test: SeekIndentureUseCaseTests.Execute_ReturnsRefused_WhenTheLordWouldBeRefusedWhateverTheFavour
    Scenario: A lord the rules refuse stays refused whatever the favour
      Given a gentleman with 100 favour whose house is at war with the earl
      When he asks the earl to retain him
      Then he is refused and nothing changes

    # test: SeekIndentureUseCaseTests.Execute_ReturnsRefused_BeforeCheckingFavour
    Scenario: A refusal comes before the favour check
      Given a gentleman with no favour whose house is at war with the earl
      When he asks the earl to retain him
      Then he is refused rather than told his favour is low

    # test: SeekIndentureUseCaseTests.Execute_ReturnsRefused_WhenTheHouseAlreadyServesALord
    Scenario: A gentleman already retained cannot ask another lord
      Given a gentleman with 100 favour whose house already serves a lord
      When he asks the earl to retain him
      Then he is refused and keeps his lord

    # test: SeekIndentureUseCaseTests.Execute_LeavesAKnightAKnight_WhenHeIsRetained
    Scenario: A knight who is retained does not drop to esquire
      Given a knight with 30 favour with an earl
      When the earl retains him
      Then he stays a knight and pays 3500 a year

    # test: SeekIndentureUseCaseTests.Refusal_ReturnsNull_WhenTheLordCouldTakeTheHouse
    Scenario: A lord who could take the house has no refusal
      Given a gentleman and an earl
      When I ask whether the earl would refuse him whatever the favour
      Then there is no reason

    # test: SeekIndentureUseCaseTests.Refusal_ReturnsTheSealingReason_WhenTheLordCannotTakeTheHouse
    Scenario Outline: The refusal is the sealing reason
      Given a gentleman and an earl, with the problem "<reason>"
      When I ask whether the earl would refuse him whatever the favour
      Then the reason is "<reason>"

      Examples:
        | reason          |
        | Hostile         |
        | LordNotGreater  |
        | AlreadyRetained |

  Rule: A retainer petitions his lord for a manor

    # test: PetitionManorUseCaseTests.Execute_GrantsTheManorToTheRetainersHouse_WhenFavourIsEnough
    Scenario: A retainer with enough favour is given a manor
      Given a retainer with 75 favour with his lord, who holds a spare manor with a hostile mark
      When the retainer petitions for a manor
      Then the manor is granted to the retainer's house and the hostile mark is cleared

    # test: PetitionManorUseCaseTests.Execute_SpendsFortyFavour_WhenTheManorIsGranted
    Scenario: A manor costs forty favour
      Given a retainer with 75 favour with his lord, who holds a spare manor
      When the manor is granted
      Then the retainer has 35 favour left

    # test: PetitionManorUseCaseTests.Execute_RaisesTheLordsGoodLordshipByThree_WhenTheManorIsGranted
    Scenario: A lord who rewards his man is thought better of
      Given a lord at 50 who holds a spare manor
      When he grants it to a retainer
      Then his good lordship is 53

    # test: PetitionManorUseCaseTests.Execute_Grants_WhenFavourIsExactlySixty
    Scenario: Sixty favour is enough
      Given a retainer with exactly 60 favour
      When he petitions for a manor
      Then it is granted and he has 20 favour left

    # test: PetitionManorUseCaseTests.Execute_ReturnsFavourTooLow_WhenFavourIsFiftyNine
    Scenario: Fifty-nine favour is not enough
      Given a retainer with 59 favour
      When he petitions for a manor
      Then he is told his favour is too low, and the manor, his favour and the lord's name are unchanged

    # test: PetitionManorUseCaseTests.Execute_ReturnsNotRetained_WhenTheHouseServesNobody
    Scenario: A free house cannot petition
      Given a house that serves nobody
      When its hero petitions a lord for a manor
      Then he is told he is not retained and the manor stays with the lord

    # test: PetitionManorUseCaseTests.Execute_ReturnsNotRetained_WhenTheHouseServesAnotherLord
    Scenario: A retainer cannot petition a lord he does not serve
      Given a retainer of one lord with 100 favour with another
      When he petitions the other lord for a manor
      Then he is told he is not retained

    # test: PetitionManorUseCaseTests.Execute_ReturnsNotRetained_BeforeCheckingFavour
    Scenario: Not retained is told before favour
      Given a house that serves nobody and a hero with no favour
      When he petitions for a manor
      Then he is told he is not retained

    # test: PetitionManorUseCaseTests.Execute_ReturnsFavourTooLow_BeforeLookingForAManor
    Scenario: Low favour is told before an empty estate
      Given a retainer with 10 favour whose lord holds no manor
      When he petitions for a manor
      Then he is told his favour is too low

    # test: PetitionManorUseCaseTests.Execute_ReturnsNothingToGive_WhenTheLordHoldsNoManor
    Scenario: A lord with no manor has nothing to give
      Given a retainer with 100 favour whose lord holds no manor
      When he petitions for a manor
      Then he is told there is nothing to give, and his favour and the lord's name are unchanged

    # test: PetitionManorUseCaseTests.Execute_ReturnsNothingToGive_WhenTheLordHoldsOnlyDemesneChurchLandAndManorsInLiveryOrWardship
    Scenario: Demesne, church land and manors in livery or wardship cannot be given
      Given a lord who holds only his demesne, church land, and manors in livery and in wardship
      When a retainer petitions for a manor
      Then he is told there is nothing to give

    # test: PetitionManorUseCaseTests.Execute_GivesTheCheapestSpareManor_WhenTheLordHasSeveral
    Scenario: The lord gives the least of his manors
      Given a lord with manors paying 300, 80 and 150
      When a retainer petitions for a manor
      Then he is given the manor that pays 80

    # test: PetitionManorUseCaseTests.Execute_GivesTheLowestIdManor_WhenTwoManorsPayTheSameRent
    Scenario: Equal rents, the lowest id goes first
      Given a lord with two manors paying 100 with ids "a" and "b"
      When a retainer petitions for a manor
      Then he is given manor "a"

    # test: PetitionManorUseCaseTests.Execute_NeverGivesTheDemesne_EvenWhenItIsTheCheapest
    Scenario: The demesne is never given
      Given a lord whose cheapest manor is his demesne
      When a retainer petitions for a manor
      Then he is given the next cheapest and the demesne stays

    # test: PetitionManorUseCaseTests.Execute_NeverGivesAnotherLordsManor
    Scenario: Only the lord's own manors can be given
      Given a manor held by someone else
      When a retainer petitions his lord for a manor
      Then he is told there is nothing to give and the manor is untouched

    # test: PetitionManorUseCaseTests.Spare_ReturnsTheCheapestManorTheLordCanGive
    Scenario: Looking at what a lord can spare
      Given a lord with a cheap, a dear and a demesne manor
      When I ask which manor he could spare
      Then it is the cheap one

    # test: PetitionManorUseCaseTests.Spare_ReturnsNull_WhenTheLordHasNothingToSpare
    Scenario: A lord with only his demesne has nothing to spare
      Given a lord with only his demesne
      When I ask which manor he could spare
      Then there is none

    # test: PetitionManorUseCaseTests.Spare_ChangesNothing
    Scenario: Looking is not giving
      Given a lord with one manor
      When I ask which manor he could spare
      Then he still holds it

    # test: PatronageAffairsTests.ManorAnswer_TellsTheGrantFirst_AndLeavesTheKingsOfficersToFollowIt
    Scenario: A manor granted is told before the king's officers it may bring
      Given a retainer whose lord grants him a manor that makes him liable to knighthood
      When the grant is told
      Then he reads "neville grants you a manor for your service. It costs you 40 of his favour."
      And only after it are the king's officers called

    # test: PatronageAffairsTests.ManorAnswer_SetsNothingGoing_WhenTheManorIsRefused
    Scenario: A manor refused calls no officers
      Given a retainer whose lord refuses him a manor for want of favour
      When the refusal is told
      Then nothing follows it

    # test: PatronageAffairsTests.FieldDubbingAnswer_SaysOnlyHeIsAKnightAlready_WhenDubbedInTalkBeforeHeKnelt
    Scenario: The offer on the field answered after a dubbing in talk spends nothing
      Given a lord offered me knighthood on the field after a victory
      And before I answered he dubbed me knight in talk
      When I kneel to the old offer
      Then no favour is spent
      And I read only "You are a knight already."

    # test: PatronageAffairsTests.FieldDubbingAnswer_KeepsTheOldRefusal_WhenHeIsBelowEsquire
    Scenario: The offer on the field answered by a man below esquire is refused as before
      Given a lord offered me knighthood on the field, and I am no esquire
      When I kneel to the offer
      Then I read only "Only an esquire is dubbed knight."

    # test: PatronageAffairsTests.FieldDubbingAnswer_DubsAsAskingWould_WhenHeIsStillAnEsquire
    Scenario: The offer on the field answered while still an esquire dubs me
      Given a lord offered me knighthood on the field after a victory
      When I kneel while still his esquire
      Then I read "neville dubs you knight." and the favour it costs

    # test: OutcomeTests.FollowOn_RunsWhatTheOutcomeSetsGoing_OnlyWhenAsked
    Scenario: What an outcome sets going waits until the outcome has been shown
      Given a purchase whose rents may bring the king's officers
      When the purchase is made
      Then the officers are not called until the purchase has been told

    # test: OutcomeTests.FollowOn_DoesNothing_WhenTheOutcomeSetsNothingGoing
    Scenario: An outcome that sets nothing going follows with nothing
      Given a refusal
      When it has been told
      Then nothing more happens

  Rule: A lord at private war promises a knight a barony

    # test: MakePromiseUseCaseTests.Execute_RecordsAnOpenPromiseOfTheBarony_WhenTheKnightQualifies
    Scenario: A knight of the affinity is promised a barony
      Given a knight of a retained house with 80 favour with his patron, who could award a barony of the enemy
      When the patron promises it for a war on day 14
      Then an open promise of that barony is recorded for that war and that knight

    # test: MakePromiseUseCaseTests.Execute_SpendsThirtyFavour_WhenThePromiseIsMade
    Scenario: A promise costs thirty favour
      Given a knight with 80 favour with his patron
      When the patron promises him a barony
      Then he has 50 favour left

    # test: MakePromiseUseCaseTests.Execute_Promises_WhenFavourIsExactlyFifty
    Scenario: Fifty favour is enough
      Given a knight with exactly 50 favour
      When the patron promises him a barony
      Then the promise is made and he has 20 favour left

    # test: MakePromiseUseCaseTests.Execute_ReturnsFavourTooLow_WhenFavourIsFortyNine
    Scenario: Forty-nine favour is not enough
      Given a knight with 49 favour
      When the patron is asked to promise a barony
      Then he is told the favour is too low, no promise is made and his favour is unchanged

    # test: MakePromiseUseCaseTests.Execute_ReturnsNotAKnight_WhenTheHeroIsAnyOtherDegree
    Scenario Outline: Only a knight is promised a barony
      Given a hero of the degree "<degree>" with 100 favour
      When the patron is asked to promise a barony
      Then he is told the hero is not a knight and no promise is made

      Examples:
        | degree    |
        | Commoner  |
        | Gentleman |
        | Esquire   |
        | Baron     |

    # test: MakePromiseUseCaseTests.Execute_ReturnsNotAKnight_WhenTheHeroHasNoPlaceOnTheLadder
    Scenario: A hero with no place on the ladder is not a knight
      Given a hero with no ladder record
      When the patron is asked to promise a barony
      Then he is told the hero is not a knight

    # test: MakePromiseUseCaseTests.Execute_ReturnsNotRetained_WhenTheHouseServesNobody
    Scenario: A free house gets no promise
      Given a knight whose house serves nobody
      When a lord is asked to promise a barony
      Then he is told the house is not retained

    # test: MakePromiseUseCaseTests.Execute_ReturnsNotRetained_WhenTheHouseServesAnotherLord
    Scenario: A lord promises only his own retainers
      Given a knight whose house serves another lord
      When the patron is asked to promise a barony
      Then he is told the house is not retained

    # test: MakePromiseUseCaseTests.Execute_ReturnsNotAKnight_BeforeCheckingTheHouseIsRetained
    Scenario: Not a knight is told before not retained
      Given an esquire whose house serves nobody
      When a lord is asked to promise a barony
      Then he is told the hero is not a knight

    # test: MakePromiseUseCaseTests.Execute_ReturnsNotRetained_BeforeCheckingFavour
    Scenario: Not retained is told before favour
      Given a knight whose house serves nobody and who has no favour
      When a lord is asked to promise a barony
      Then he is told the house is not retained

    # test: MakePromiseUseCaseTests.Execute_ReturnsAlreadyPromised_WhenTheHeroHasAnOpenPromise
    Scenario: A knight has one open promise at a time
      Given a knight who already holds an open promise from his patron
      When the patron promises him a barony in another war
      Then he is told the knight is already promised, and his favour is unchanged

    # test: MakePromiseUseCaseTests.Execute_Promises_WhenTheHerosEarlierPromiseIsSettled
    Scenario: A settled promise does not stand in the way
      Given a knight whose earlier promise was broken
      When the patron promises him a barony
      Then the promise is made

    # test: MakePromiseUseCaseTests.Execute_Promises_WhenOnlyAnotherHeroHasAnOpenPromise
    Scenario: Another knight's open promise does not stand in the way
      Given a knight and a rival who holds an open promise
      When the patron promises the knight a barony
      Then the promise is made

    # test: MakePromiseUseCaseTests.Execute_ReturnsFavourTooLow_BeforeCheckingForAnOpenPromise
    Scenario: Low favour is told before an open promise
      Given a knight with 10 favour and an open promise
      When the patron is asked to promise another barony
      Then he is told the favour is too low

    # test: MakePromiseUseCaseTests.Execute_ReturnsNothingToPromise_WhenThePatronHasNoBaronyToAward
    Scenario: A patron with no barony to award promises nothing
      Given a knight with 100 favour and a patron with no barony of the enemy to award
      When the patron is asked to promise a barony
      Then he is told there is nothing to promise, and no promise is made and no favour is spent

    # test: MakePromiseUseCaseTests.Execute_ReturnsAlreadyPromised_BeforeLookingForABarony
    Scenario: An open promise is told before an empty bag of baronies
      Given a knight with an open promise and a patron with no barony to award
      When the patron is asked to promise a barony
      Then he is told the knight is already promised

    # test: MakePromiseUseCaseTests.Execute_ReturnsOutsideHisRealm_WhenTheEnemysBaronyLiesInAnotherRealm
    Scenario: A lord promises no barony that lies in another realm
      Given a knight with 100 favour whose Scottish patron is at private war with an English house
      And the seat of the barony he could award is held by that English house
      When the patron is asked to promise a barony
      Then he refuses because it lies outside his realm, no promise is made and no favour is spent

    # test: MakePromiseUseCaseTests.Execute_ReturnsOutsideHisRealm_BeforeFavourIsWeighed
    Scenario: A barony abroad is refused before the favour is weighed
      Given a knight with 10 favour whose patron's enemy holds its barony in another realm
      When the patron is asked to promise a barony
      Then he refuses because it lies outside his realm, not for want of favour

    # test: MakePromiseUseCaseTests.Execute_Promises_WhenTheEnemysBaronyLiesInThePatronsOwnRealm
    Scenario: A barony of the patron's own realm is promised
      Given a knight with 100 favour whose patron and enemy are both of England
      When the patron is asked to promise a barony
      Then the promise is made

    # test: PromiseRequestAffairsTests.PromiseRefusal_NamesTheEnemyWhoseLandsLieInAnotherRealm
    Scenario: The lord's answer says why a barony abroad is refused
      Given a patron whose enemy "courtenay" holds its lands in another realm
      When the player asks him for the promise of a barony
      Then the reason reads "courtenay's lands lie in another realm, and no barony there could be held of him."

    # test: FeudBaroniesTests.MostTelling_IsTheWarWithAnEnemyWhoHoldsHisHouseTitle_WhenNoEnemyHoldsABaronyHeCouldGive
    Scenario: The lord answers on the enemy who holds the title his house is known by when none holds a barony to give
      Given a lord at private war with Kennedy, who holds nothing, and Maxwell, who holds only the title his house is known by
      When the war he answers a request for a promise on is chosen
      Then it is the war on Maxwell

    # test: FeudBaroniesTests.MostTelling_PrefersAnEnemyWhoHoldsOnlyHisHouseTitle_ToOneWhoseBaronyLiesAbroad
    Scenario: The lord answers on the war in his own realm before the one whose barony lies abroad
      Given a lord at private war with Kennedy, whose barony lies in another realm, and Maxwell, who holds only the title his house is known by
      When the war he answers a request for a promise on is chosen
      Then it is the war on Maxwell

    # test: FeudBaroniesTests.MakePromise_RefusesAsOnlyHouseTitle_WhenEveryEnemyHoldsOnlyTheTitleHisHouseIsKnownBy
    Scenario: A promise is refused for what it is when every enemy holds only the title his house is known by
      Given a knight with 100 favour whose lord's enemies each hold only the title their house is known by
      When the lord is asked to promise a barony
      Then he refuses because his enemies hold only their houses' own titles, and nothing is promised

    # test: PromiseRequestAffairsTests.PromiseRefusal_SaysHisEnemiesHoldOnlyTheLandsTheirHousesAreNamedFor_WhenEveryEnemyDoes
    # test: FeudBaroniesTests.EveryEnemyHoldsOnlyHouseTitle_IsTrue_WhenEachEnemyHoldsOnlyTheTitleHisHouseIsKnownBy
    Scenario: The lord's answer says his enemies hold only the lands their houses are named for
      Given a lord at private war with four houses, each holding only the title its house is known by
      When the player asks him for the promise of a barony
      Then the reason reads "His enemies hold only the lands their houses are named for, and those are not his to promise."

    # test: PromiseRequestAffairsTests.PromiseRefusal_NamesTheHouse_WhenOnlyOneOfSeveralEnemiesHoldsOnlyItsHouseTitle
    # test: FeudBaroniesTests.EveryEnemyHoldsOnlyHouseTitle_IsFalse_WhenOnlyOneOfTheEnemiesDoes
    # test: FeudBaroniesTests.EveryEnemyHoldsOnlyHouseTitle_IsFalse_WhenTheLordIsAtPeace
    # test: FeudBaroniesTests.EveryEnemyHoldsOnlyHouseTitle_IsFalse_WhenTheLordHasASingleEnemyWhoDoes
    Scenario: With one such enemy among several, or in a single war, the lord names the house
      Given a lord at private war with Clifford, who holds only the title his house is known by, and with others who hold other lands
      When the player asks him for the promise of a barony
      Then the reason reads "Clifford holds only the lands the house is named for, and those are not his to promise."

    # test: PromisableBaroniesTests.HoldsOnlyHouseTitle_IsFalse_WhenTheEnemyHoldsAnotherTitleBesidesHisHouseTitle
    # test: PromisableBaroniesTests.HoldsOnlyHouseTitle_IsTrue_WhenTheEnemyHoldsOnlyTheBaronyHisHouseIsKnownBy
    Scenario: An enemy with other titles besides his house title is not said to hold only the lands his house is named for
      Given a lord whose enemy holds the title his house is known by and an earldom, neither a barony the lord could give
      When the player asks him for the promise of a barony
      Then the reason reads "His enemy holds no barony he could give you."

    # test: PromiseRequestAffairsTests.PromiseRefusal_KeepsTheOldLine_WhenTheEnemyHoldsNoBaronyAtAll
    Scenario: An enemy who holds no title at all is still said to hold no barony
      Given a lord whose enemies hold no title at all
      When the player asks him for the promise of a barony
      Then the reason reads "His enemy holds no barony he could give you."

  Rule: A lord at private war gives a knight's house of his own livery his word

    # test: GiveWordUseCaseTests.Execute_SavesAnOpenPromiseForTheHeadOfTheHouse_WhenTheLordGivesHisWord
    Scenario: A lord promises a barony of his enemy's to a knight's house he retains
      Given a baron who leads a side of private war "war-1" against an enemy who holds "barony-1"
      And a knight's house that wears his livery
      When he gives the house his word on day 12
      Then an open promise of "barony-1" on "war-1" is saved for the head of the house, dated day 12

    # test: GiveWordUseCaseTests.Execute_AsksNoFavourOfTheHouse_WhenTheLordGivesHisWord
    # test: GiveWordUseCaseTests.Execute_LeavesTheLordsGoodLordshipAsItWas_WhenHeGivesHisWord
    Scenario: The word costs nothing and earns nothing when it is given
      Given a lord at private war and a knight's house of his livery whose head has no favour with him
      When he gives the house his word
      Then the word is given, no favour is asked or spent
      And his good lordship is not judged

    # test: GiveWordUseCaseTests.Refusal_IsNull_WhenTheLordCouldGiveTheHouseHisWord
    Scenario: Nothing bars a word that could be given
      Given a lord at private war, a barony to promise and a knight's house of his livery
      When I ask why he could not give the house his word
      Then there is no reason

    # test: GiveWordUseCaseTests.Execute_RefusesAsNotAtWar_WhenTheLordLeadsNoPrivateWar
    Scenario: A lord who leads no private war has nothing to promise
      Given a lord who leads no side of a private war
      When he gives a knight's house of his livery his word
      Then he is refused as not at war, and no promise is made

    # test: GiveWordUseCaseTests.Execute_RefusesAsNotRetained_WhenTheHouseServesNobody
    # test: GiveWordUseCaseTests.Execute_RefusesAsNotRetained_WhenTheHouseWearsAnotherLordsLivery
    Scenario Outline: A lord promises baronies only to his own men
      Given a lord at private war and a knight's house that "<serves>"
      When he gives the house his word
      Then he is refused as not retained

      Examples:
        | serves                      |
        | serves nobody               |
        | wears another lord's livery |

    # test: GiveWordUseCaseTests.Execute_RefusesAsNotAKnightsHouse_WhenTheHouseIsOfAnotherDegree
    Scenario Outline: Only a knight's house is promised a barony
      Given a lord at private war who retains a house of degree "<degree>"
      When he gives the house his word
      Then he is refused as not a knight's house, and no promise is made

      Examples:
        | degree    |
        | Gentleman |
        | Esquire   |
        | Baron     |
        | Earl      |

    # test: GiveWordUseCaseTests.Execute_RefusesAsNoHead_WhenTheHouseHasNoHeadToHoldTheWord
    Scenario: A house with no head cannot hold a lord's word
      Given a lord at private war who retains a house that has no head
      When he gives the house his word
      Then he is refused as no head, and no promise is made

    # test: GiveWordUseCaseTests.Execute_RefusesAsAlreadyPromised_WhenTheHeadHoldsAnOpenPromise
    Scenario: A head who holds an open promise is not promised again
      Given a knight's house of the lord's livery whose head holds another lord's open promise
      When the lord gives the house his word
      Then he is refused as already promised, and the one promise stands

    # test: GiveWordUseCaseTests.Execute_GivesTheWord_WhenTheHeadsEarlierPromiseIsSettled
    Scenario Outline: A settled promise does not bar a new word
      Given a knight's house of the lord's livery whose head holds an earlier promise that is "<status>"
      When the lord gives the house his word
      Then the word is given

      Examples:
        | status |
        | Kept   |
        | Broken |
        | Void   |

    # test: GiveWordUseCaseTests.Execute_RefusesAsNothingToPromise_WhenTheEnemyHoldsNoBaronyHeCouldAward
    Scenario: An enemy with no barony to lose leaves nothing to promise
      Given a lord at private war whose enemy holds no barony he could award
      When he gives a knight's house of his livery his word
      Then he is refused as nothing to promise, and no promise is made

    # test: GiveWordUseCaseTests.Execute_RefusesAsNothingToPromise_WhenTheBaronyIsPromisedToAnotherHouseOnThisWar
    Scenario: One barony, one promise
      Given a lord at private war who retains two knights' houses and has promised the first his enemy's barony
      When he gives the second house his word
      Then he is refused as nothing to promise
      And only the first house holds a promise

    # test: GiveWordUseCaseTests.Execute_PromisesTheBaronyToAnotherHouse_WhenTheFirstWordWasTakenBack
    Scenario: A barony whose word was taken back can be promised again
      Given a lord at private war who promised his enemy's barony to one knight's house and took his word back
      When he gives a second knight's house of his livery his word
      Then the word is given, and the second house holds an open promise of the same barony

    # test: GiveWordUseCaseTests.BaronyToPromise_IsTheBaronyOfTheEnemyTheLordCouldAward
    Scenario: The barony a lord can promise is the one he could award out of his enemy's lands
      Given a lord at private war against an enemy who holds "barony-1"
      When I ask which barony he could promise
      Then it is "barony-1"

    # test: GiveWordUseCaseTests.BaronyToPromise_IsNull_WhenTheLordLeadsNoPrivateWar
    # test: GiveWordUseCaseTests.BaronyToPromise_IsNull_WhenTheLordsWordForItStands
    Scenario Outline: A lord with no barony left to promise
      Given a lord who "<state>"
      When I ask which barony he could promise
      Then there is none

      Examples:
        | state                                         |
        | leads no private war                          |
        | has given his word for his enemy's one barony |

    # test: GiveWordUseCaseTests.BaronyToPromise_IsTheBaronyStill_WhenItWasPromisedOnAnEarlierWar
    Scenario: A word given on an earlier war does not use up the barony on this one
      Given a lord whose open promise of "barony-1" was made on war "war-0"
      And he now leads private war "war-1" against the house that holds "barony-1"
      When I ask which barony he could promise
      Then it is "barony-1"

    # test: GiveWordUseCaseTests.Execute_RefusesAsWordBroken_WhenTheLordTookBackHisWordToTheHouseOnThisWar
    Scenario: A word broken is not given twice in one war
      Given a lord at private war who gave a knight's house his word and took it back
      When he gives the same house his word again
      Then he is refused as word broken, and the broken promise stays as it is

    # test: GiveWordUseCaseTests.Execute_GivesTheWord_WhenTheLordBrokeHisWordToTheHeadOnAnEarlierWar
    Scenario: A word broken on an earlier war does not bar a word on this one
      Given a knight's house whose head holds the lord's broken promise of war "war-0"
      When the lord, now at private war "war-1", gives the house his word
      Then the word is given

    # test: GiveWordUseCaseTests.HasPromisedHisBarony_IsTrue_WhenHisWordForTheEnemysBaronyStands
    Scenario: A lord whose one barony is promised has promised his barony
      Given a lord at private war who has given his word for his enemy's barony
      When I ask whether he has promised his barony
      Then he has

    # test: GiveWordUseCaseTests.HasPromisedHisBarony_IsFalse_WhenTheEnemyHoldsNoBaronyHeCouldAward
    # test: GiveWordUseCaseTests.HasPromisedHisBarony_IsFalse_WhenTheBaronyIsStillHisToPromise
    # test: GiveWordUseCaseTests.HasPromisedHisBarony_IsFalse_WhenTheLordLeadsNoPrivateWar
    Scenario Outline: A lord with no word given for a barony has not promised his barony
      Given a lord who "<state>"
      When I ask whether he has promised his barony
      Then he has not

      Examples:
        | state                                                          |
        | is at private war with an enemy who holds no barony to award   |
        | is at private war and has not yet promised his enemy's barony  |
        | gave his word for a barony and leads a private war no longer   |

    # test: GiveWordUseCaseTests.BaronyToPromise_IsNull_WhenTheEnemysBaronyLiesInAnotherRealm
    Scenario: A lord has no barony abroad to give his word for
      Given a lord of Scotland at private war with a house of England that holds the barony he would award
      When he would give a knight's house of his livery his word
      Then he has no barony to promise, and no promise is made

    # test: GiveWordUseCaseTests.Execute_GivesTheWordOnTheSecondWar_WhenTheFirstEnemyHoldsNoBarony
    Scenario: A lord with two wars gives his word on the second when the first enemy holds no barony
      Given a lord at private war first with "kennedy", who holds no barony, then with an enemy who holds "barony-1"
      When he gives a knight's house of his livery his word
      Then the promise is of "barony-1", on the second war

    # test: GiveWordUseCaseTests.BaronyToPromise_IsTheNextWarsBarony_WhenTheFirstWarsBaronyIsPromised
    Scenario: A lord whose first war's barony is promised still has the next war's to give
      Given a lord who has given his word for the barony of his first war, and leads a second war against an enemy who holds "barony-2"
      When I ask which barony he could promise
      Then it is "barony-2"

  Rule: A lord weighs every private war he leads for a barony to promise, and answers on the one that tells most

    # test: FeudBaroniesTests.MostTelling_IsNull_WhenTheLordIsAtPeace
    Scenario: A lord at peace has no war to answer on
      Given a lord who leads no private war
      When he is asked for the promise of a barony
      Then he has no war to weigh, and answers that he is at private war with nobody

    # test: FeudBaroniesTests.MostTelling_IsTheSecondWar_WhenTheFirstEnemyHoldsNoBaronyAndTheSecondOneOfHisRealm
    Scenario: The second war is weighed when the first enemy holds no barony
      Given "neville" at private war first with "kennedy", who holds no castle, then with "maxwell", who holds Caerlaverock in England
      When he is asked for the promise of a barony
      Then he answers on the war with "maxwell"

    # test: FeudBaroniesTests.MostTelling_IsTheWarWithABaronyAbroad_WhenNoEnemyHoldsOneOfHisRealm
    Scenario: With no barony to give, the war with a barony abroad tells most
      Given "neville" at private war first with "kennedy", who holds no castle, then with "maxwell", whose Caerlaverock lies in Scotland
      When he is asked for the promise of a barony
      Then he answers on the war with "maxwell"

    # test: FeudBaroniesTests.MostTelling_IsTheFirstWar_WhenNoEnemyHoldsAnyBarony
    Scenario: With no enemy holding any barony, the first war is answered on
      Given "neville" at private war with "kennedy" and "maxwell", neither of whom holds a barony
      When he is asked for the promise of a barony
      Then he answers on the war with "kennedy"

    # test: FeudBaroniesTests.MostTelling_PrefersABaronyOfHisRealm_ToAnEarlierOneAbroad
    Scenario: A barony of his realm is preferred to an earlier one abroad
      Given "neville" at private war first with "kennedy", whose barony lies in Scotland, then with "maxwell", whose barony lies in England
      When he is asked for the promise of a barony
      Then he answers on the war with "maxwell"

    # test: FeudBaroniesTests.FirstGivable_PassesOverAWarWhoseBaronyIsPassedOver
    Scenario: A war whose barony is passed over is skipped
      Given "neville" at private war with "kennedy" and "maxwell", both holding a barony of his realm
      When the barony of the war with "kennedy" is passed over, as one already promised
      Then the first war with a barony to give is the war with "maxwell"

    # test: FeudBaroniesTests.MakePromise_PromisesTheSecondEnemysBarony_WhenTheFirstEnemyHoldsNone
    Scenario: A knight of his livery is promised the second enemy's barony
      Given a knight with 100 favour retained by "neville", at war first with "kennedy", who holds no castle, then with "maxwell", who holds Caerlaverock in England
      When the knight asks "neville" for the promise of a barony
      Then he is promised Caerlaverock

    # test: FeudBaroniesTests.MakePromise_RefusesAsOutsideHisRealm_WhenTheFirstEnemyHoldsNoBaronyAndTheSecondOneAbroad
    Scenario: The refusal names the realm when the only barony lies abroad
      Given a knight with 100 favour retained by "neville", at war first with "kennedy", who holds no castle, then with "maxwell", whose Caerlaverock lies in Scotland
      When the knight asks "neville" for the promise of a barony
      Then he is refused because it lies outside the lord's realm, and nothing is promised

    # test: FeudBaroniesTests.MakePromise_RefusesAsNothingToPromise_WhenNoEnemyHoldsAnyBarony
    Scenario: The refusal says the enemy holds no barony when none does
      Given a knight with 100 favour retained by "neville", at war with "kennedy" and "maxwell", neither of whom holds a barony
      When the knight asks "neville" for the promise of a barony
      Then he is refused because his enemy holds no barony he could give

  Rule: A lord's open word of a barony holds the house to him

    # test: PromiseBondTests.Holds_IsTrue_WhenTheHeadHoldsAnOpenPromiseOfTheLordTheHouseServes
    Scenario: An open promise of its own lord holds a house
      Given a knight's house retained by a lord, whose head holds that lord's open promise
      When I ask whether the lord's word holds the house
      Then it does

    # test: PromiseBondTests.Holds_IsFalse_WhenTheHouseHasBeenPromisedNothing
    Scenario: A house promised nothing is held by nothing
      Given a knight's house retained by a lord who has promised it nothing
      When I ask whether the lord's word holds the house
      Then it does not

    # test: PromiseBondTests.Holds_IsFalse_WhenThePromiseIsSettled
    Scenario Outline: A settled word holds nobody
      Given a knight's house retained by a lord, whose head holds that lord's promise, now "<status>"
      When I ask whether the lord's word holds the house
      Then it does not

      Examples:
        | status |
        | Kept   |
        | Broken |
        | Void   |

    # test: PromiseBondTests.Holds_IsFalse_WhenThePromiseIsAnotherLords
    # test: PromiseBondTests.Holds_IsFalse_WhenTheHouseServesNobody
    # test: PromiseBondTests.Holds_IsFalse_WhenThePromiseIsHeldByAManWhoIsNotTheHead
    # test: PromiseBondTests.Holds_IsFalse_WhenTheHouseHasNoHead
    Scenario Outline: Only the word of the lord it serves, given to its head, holds a house
      Given a knight's house and an open promise, where "<case>"
      When I ask whether a lord's word holds the house
      Then it does not

      Examples:
        | case                                             |
        | the promise is not the lord's whom it serves     |
        | the house serves nobody                          |
        | the promise is held by a man who is not its head |
        | the house has no head                            |

    # test: ReviewAffinitiesUseCaseTests.Execute_KeepsTheIndenture_WhenTheFallenLordsWordOfABaronyStands
    Scenario: A promised house stays with a lord whose name has sunk
      Given a knight's house bound to a lord at 0, whose head holds that lord's open promise
      When the retainers judge their lords
      Then nothing ends and the house still serves him

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndenture_WhenTheFallenLordsWordIsSettled
    Scenario Outline: Once the word is settled the house judges its lord again
      Given a knight's house bound to a lord at 0, whose head holds that lord's promise, now "<status>"
      When the retainers judge their lords
      Then the house leaves him

      Examples:
        | status |
        | Kept   |
        | Broken |
        | Void   |

    # test: RetainerWillingnessTests.WouldServe_ReturnsFalse_WhenThePresentLordsWordOfABaronyStands_HoweverGoodTheNewLord
    Scenario: A promised house would not serve another lord, however good his name
      Given a knight's house whose head holds its lord's open promise, and another lord at 100
      When the other lord asks the house to serve him
      Then it would not

    # test: RetainerWillingnessTests.WouldServe_ReturnsTrue_WhenThePresentLordHasTakenBackHisWord
    Scenario: A house whose lord took back his word would serve a better lord
      Given a knight's house whose lord's promise is broken, and another lord at 100
      When the other lord asks the house to serve him
      Then it would

    # test: LordsRetainUseCaseTests.Execute_LeavesTheHouseWithItsLord_WhenHisWordOfABaronyStands
    Scenario: The weekly round leaves a promised house with its lord
      Given a knight's house retained by a baron at 50, whose head holds that baron's open promise
      And another baron of the realm at 100
      When the lords retain
      Then the knight's house still serves its lord, and nothing is sealed or left

    # test: LordsRetainUseCaseTests.Execute_LeavesTheOldLordForABetterOne_WhenHisWordOfABaronyIsBroken
    Scenario: The weekly round moves a house whose lord broke his word
      Given a knight's house retained by a baron at 50 whose promise to it is broken
      And another baron of the realm at 100
      When the lords retain
      Then the knight's house serves the better baron

    # test: SuitorsTests.Of_LeavesOutAHouseHeldByItsLordsWordOfABarony_HoweverGoodTheLordsName
    Scenario: A house held by its lord's word is no other lord's suitor
      Given an earl at 100, and a knight's house whose head holds its own lord's open promise
      When I ask which houses would take the earl's fee
      Then the knight's house is not listed

  Rule: A lord takes back his word before the war is over

    # test: BreakWordUseCaseTests.Execute_BreaksThePromise_WhenTheLordTakesBackHisWord
    Scenario: A word taken back is a broken promise
      Given a lord whose open promise is held by the head of a knight's house
      When he takes back his word to the house
      Then the promise is broken

    # test: BreakWordUseCaseTests.Execute_LeavesTheHouseAClaimToTheBarony_WhenTheLordTakesBackHisWord
    Scenario: The house is left a claim to the barony it was promised
      Given a lord who promised "barony-1" to a knight's house
      When he takes back his word to the house
      Then the house is left a claim to "barony-1" for its head, and nothing is granted

    # test: BreakWordUseCaseTests.Execute_LowersTheLordsGoodLordshipByFifteen_WhenHeTakesBackHisWord
    Scenario: Taking back his word lowers a lord's name as breaking it does
      Given a lord at 50 with an open promise to a knight's house
      When he takes back his word to the house
      Then his good lordship is 35

    # test: BreakWordUseCaseTests.Execute_RefusesAsNoWordGiven_WhenTheLordPromisedTheHouseNothing
    # test: BreakWordUseCaseTests.Execute_RefusesAsNoWordGiven_WhenThePromiseIsAnotherLords
    Scenario Outline: A lord cannot take back a word he did not give
      Given an open promise to a knight's house, and a lord who "<case>"
      When he takes back his word
      Then he is refused as no word given
      And the promise stays open, no claim is left and nobody is judged

      Examples:
        | case                                           |
        | gave his word to that house, and names another |
        | is not the lord who gave the house its promise |

    # test: BreakWordUseCaseTests.Execute_RefusesAsNoWordGiven_WhenThePromiseIsSettledAlready
    Scenario Outline: A settled promise cannot be taken back
      Given a lord whose promise to a knight's house is already "<status>"
      When he takes back his word to the house
      Then he is refused as no word given, no claim is left and his good lordship stays 50

      Examples:
        | status |
        | Kept   |
        | Broken |
        | Void   |

    # test: BreakWordUseCaseTests.Execute_FreesTheHouseToLeave_WhenTheLordTakesBackHisWord
    Scenario: A house whose lord took back his word is free to leave him
      Given a lord at 39 with an open promise to a knight's house of his livery
      When he takes back his word and the retainers then judge their lords
      Then his good lordship is 24 and the house leaves him

  Rule: A private war ends and the promises fall due

    # test: SettlePromisesUseCaseTests.Execute_KeepsThePromise_WhenThePatronWinsAndIsAGoodLord
    Scenario: A patron who wins and is a good lord keeps his word
      Given an open promise made on a war and a patron at 50 who wins it
      When the war's promises are settled
      Then the promise is kept

    # test: SettlePromisesUseCaseTests.Execute_GrantsTheTitleAndRaisesTheHeroToBaron_WhenThePromiseIsKept
    Scenario: A kept promise makes a baron
      Given an open promise of "barony-1" to a knight, whose patron wins on day 30
      When the war's promises are settled
      Then the barony is granted to the knight on day 30, he is raised to baron and no claim is left

    # test: SettlePromisesUseCaseTests.Execute_RaisesThePatronsGoodLordshipByFive_WhenThePromiseIsKept
    Scenario: Keeping his word raises a lord's name
      Given a patron at 50 who wins and keeps a promise
      Then his good lordship is 55

    # test: SettlePromisesUseCaseTests.Execute_KeepsThePromise_WhenThePatronsScoreIsExactlyForty
    Scenario: A patron at forty still keeps his word
      Given a patron at 40 who wins
      When the war's promises are settled
      Then the promise is kept

    # test: SettlePromisesUseCaseTests.Execute_BreaksThePromiseAndLeavesAClaim_WhenThePatronsScoreIsThirtyNine
    Scenario: A patron at thirty-nine breaks his word
      Given a patron at 39 who wins
      When the war's promises are settled
      Then the promise is broken, the knight is left with a claim to the barony, nothing is granted and he stays a knight

    # test: SettlePromisesUseCaseTests.Execute_LowersThePatronsGoodLordshipByFifteen_WhenThePromiseIsBroken
    Scenario: Breaking his word lowers a lord's name
      Given a patron at 39 who wins and breaks a promise
      Then his good lordship is 24

    # test: SettlePromisesUseCaseTests.Execute_BreaksThePromiseAndLeavesAClaim_WhenTheTitleCannotBeGranted
    Scenario: A barony that cannot be granted breaks the promise
      Given a patron at 50 who wins but whose promised barony cannot be granted
      When the war's promises are settled
      Then the promise is broken, a claim is left, nothing is granted, his good lordship is 35 and the knight stays a knight

    # test: SettlePromisesUseCaseTests.Execute_VoidsThePromiseWithNoClaimAndNoJudgement_WhenThePatronLoses
    Scenario: A patron who loses has nothing to give
      Given a patron whose enemy wins the war
      When the war's promises are settled
      Then the promise is void, with no grant, no claim, no change to his name and no rise for the knight

    # test: SettlePromisesUseCaseTests.Execute_VoidsThePromise_WhenTheWarEndedInAWhitePeace
    Scenario: A white peace voids the promise
      Given a war that ended with no winner
      When the war's promises are settled
      Then the promise is void

    # test: SettlePromisesUseCaseTests.Execute_VoidsEvenAPatronWhoWouldBreakHisWord_WhenHeLoses
    Scenario: A losing patron of poor name is not blamed
      Given a patron at 10 who loses
      When the war's promises are settled
      Then the promise is void, no claim is left and he still stands at 10

    # test: SettlePromisesUseCaseTests.Execute_SettlesOnlyThePromisesOfThatWar
    Scenario: Only the promises of that war fall due
      Given promises made on two wars
      When the first war's promises are settled
      Then only the first war's promise is settled and the other stays open

    # test: SettlePromisesUseCaseTests.Execute_LeavesAnAlreadySettledPromiseAlone
    Scenario Outline: A promise already settled is left alone
      Given a promise of the war already "<status>"
      When the war's promises are settled
      Then nothing is reported, granted, claimed or judged and the status stays "<status>"

      Examples:
        | status |
        | Kept   |
        | Broken |
        | Void   |

    # test: SettlePromisesUseCaseTests.Execute_SettlesEachPromiseOnItsOwnPatronsSide_WhenSeveralPatronsFoughtTheWar
    Scenario: Each promise is settled on its own patron's side
      Given two promises on one war, one by the winning patron and one by a patron who lost
      When the war's promises are settled
      Then the first is kept and the second is void

    # test: SettlePromisesUseCaseTests.Execute_ReturnsNothing_WhenNoPromiseWasMadeOnTheWar
    Scenario: No promises, nothing to settle
      Given a war with no promises
      When the war's promises are settled
      Then nothing is reported

    # test: SettlePromisesUseCaseTests.Execute_JudgesThePatronOncePerPromise_WhenHeBrokeTwoPromises
    Scenario: A patron is judged for each promise he breaks
      Given a patron at 50 who wins and breaks two promises
      When the war's promises are settled
      Then his good lordship is 20 and two claims are left

    # test: SettlePromisesUseCaseTests.Execute_KeepsThePromiseOfTheExemptHouse_HoweverLowItsNameForGoodLordship
    Scenario: The player's word is kept when his war is won, however low his name
      Given an open promise of "barony-1" given by the player's house, which stands at 0 and wins on day 30
      When the war's promises are settled, leaving the player's house out of the judgement of faith
      Then the promise is kept, the barony is granted on day 30 and the knight is raised to baron
      And the player's good lordship is 5

    # test: SettlePromisesUseCaseTests.Execute_BreaksThePromiseOfTheExemptHouse_WhenTheTitleCannotBeGranted
    Scenario: Even the player's word breaks when the barony cannot be granted
      Given an open promise given by the player's house at 50, which wins, but the barony cannot be granted
      When the war's promises are settled, leaving the player's house out of the judgement of faith
      Then the promise is broken, a claim is left and the player's good lordship is 35

    # test: SettlePromisesUseCaseTests.Execute_VoidsThePromiseOfTheExemptHouse_WhenItLosesTheWar
    Scenario: The player's word is void when he loses his war
      Given an open promise given by the player's house, whose enemy wins the war
      When the war's promises are settled, leaving the player's house out of the judgement of faith
      Then the promise is void, with no grant, no claim and no change to his name

    # test: SettlePromisesUseCaseTests.Execute_StillBreaksTheWordOfAFaithlessLord_WhenAnotherHouseIsTheExemptOne
    Scenario: Leaving the player out does not make another lord keep faith
      Given a patron at 39 who wins, and the player's house is another house
      When the war's promises are settled, leaving the player's house out of the judgement of faith
      Then the patron's promise is broken

    # test: ConcludeFeudUseCaseTests.Execute_KeepsThePromiseOfTheExemptHouse_HoweverLowItsNameForGoodLordship
    Scenario: A private war the player wins settles his word as kept
      Given an open promise given by the player's house, which stands at 0 and is among the winners
      When the private war is concluded, leaving the player's house out of the judgement of faith
      Then the promise is kept and the barony is granted
      And the player's good lordship is 15: 10 for the war won and 5 for the word kept

    # test: SettlePromisesUseCaseTests.Execute_LeavesTheNewBaronInHisLordsLivery_WhenThePromiseIsKept
    Scenario: A knight made baron by his lord's word stays in that lord's livery
      Given a baron who retains a knight's house for 1000 a year and wins the war on which he promised it a barony
      When the war's promises are settled
      Then the house is a baron's house
      And its indenture with the baron stands as it was, at 1000 a year, until the weekly round re-rates the fee

  Rule: The numbers of patronage

    # test: PatronageRulesTests.Defaults_HoldTheDocumentedNumbers
    Scenario: The default numbers
      Given the default patronage rules
      Then an indenture needs 20 favour, a manor 60 (spending 40) and a promise 50 (spending 30)
      And a patron keeps his word at good lordship 40 or more

    # test: PatronageRulesTests.PromiseIsAheadOf_IsTrue_ForAnEsquireAndAKnight
    Scenario Outline: The promise of a barony is ahead of an esquire and a knight
      When the rules are asked whether the promise of a barony is ahead of a <rank>
      Then it is, so he is offered the line to ask a lord for it

      Examples:
        | rank    |
        | esquire |
        | knight  |

    # test: PatronageRulesTests.PromiseIsAheadOf_IsFalse_BelowAnEsquire
    Scenario Outline: The promise of a barony is out of sight below an esquire
      When the rules are asked whether the promise of a barony is ahead of a <rank>
      Then it is not, so he is not offered the line

      Examples:
        | rank      |
        | commoner  |
        | gentleman |

    # test: PatronageRulesTests.PromiseIsAheadOf_IsFalse_ForABaronOrGreater
    Scenario Outline: A baron or greater is past the promise of a barony
      When the rules are asked whether the promise of a barony is ahead of a <rank>
      Then it is not, so he is not offered the line

      Examples:
        | rank  |
        | baron |
        | earl  |
        | duke  |
        | king  |

  Rule: A lord grants each request in words that fit it

    # test: LordAnswersTests.EachGrantedRequest_HasAnAnswerOfItsOwn
    Scenario: No two granted requests are answered alike
      When a lord grants a place in his company, leave to quit it, his livery, knighthood, a manor, the promise of a barony and release from the indenture
      Then each is answered in words of its own

    # test: LordAnswersTests.Promised_GivesTheLordsWord
    Scenario: The promise of a barony is answered with the lord's word
      When a lord grants the promise of a barony
      Then he says "So be it. You have my word on it."

    # test: LordAnswersTests.TheOtherAnswers_FitTheirRequests
    Scenario Outline: Every other granted request is answered as it fits
      When a lord grants <request>
      Then he says "<answer>"

      Examples:
        | request                          | answer                                                              |
        | a place in his company           | Then ride with my company. You will have your wages.                |
        | leave to quit his company        | Go, then. You have my leave.                                        |
        | his livery                       | Then wear my livery. You are my man, and I will be a good lord to you. |
        | knighthood                       | Kneel. Rise a knight, and bear it well.                             |
        | a manor                          | The land is yours, to hold of my gift.                              |
        | release from the indenture       | Go, then. I release you from your indenture.                        |

  Rule: The talk of service and lordship opens only when the lord could be asked something

    # test: LordRequestsTests.Any_IsFalse_ForABaronBeforeALordWhoDoesNotOutrankHim
    Scenario: A baron is not offered the talk before a lord who does not outrank him
      Given a baron who is in no company and wears no livery
      And the head of a house who does not outrank him
      When the baron speaks to him
      Then "I would speak of service and lordship." is not offered, so the talk never leads to "Never mind." alone

    # test: LordRequestsTests.Any_IsTrue_ForABaronBeforeALordWhoOutranksHim_ForHeMayAskHisLivery
    Scenario: A baron is offered the talk before a lord who outranks him
      Given a baron who wears no livery, before the head of a house who outranks him
      Then he may ask the lord's livery, and the talk is offered

    # test: LordRequestsTests.Any_IsTrue_ForABaronWhoWearsTheLordsLivery_ForHeMayAskAManorOrHisRelease
    Scenario: A baron is offered the talk before the lord whose livery he wears
      Given a baron who wears the livery of a lord of no higher degree
      Then he may ask him a manor or his release, and the talk is offered

    # test: LordRequestsTests.LeaveWords_StateWhatTheReleaseCostsBeforeHeAsks
    Scenario: The request for release says what it costs before it is chosen
      Given a retainer before the lord whose livery he wears
      When the talk offers him his release
      Then the line reads "I ask to be released from my indenture. (You give up all the favour you have won, and any office that came with the livery)"

    # test: LordRequestsTests.Any_IsTrue_ForACommonerBeforeAKinsmanWhoIsNotHeadOfHisHouse_ForHeMayEnlist
    Scenario: A commoner is offered the talk before any lord, for he may enlist
      Given a commoner in no company, before a lord who is not the head of his house
      Then he may ask a place in the lord's company, and the talk is offered

    # test: LordRequestsTests.Any_IsFalse_BeforeAKinsmanWhoIsNotHeadOfHisHouse_WhenTheBaronHasNoDealingsWithHim
    Scenario: Only the head of a house is asked for livery, land or a promise
      Given a baron with no dealings with a lord who is not the head of his house, though the house outranks him
      Then nothing could be asked of that lord, and the talk is not offered

    # test: LordRequestsTests.Enlist_IsNotOffered_ToAManAlreadyInACompany
    Scenario: A man already in a company is not offered a place in another
      Given a man who may soldier and is already in a lord's company
      Then the line to enlist is not offered

    # test: LordRequestsTests.Discharge_IsOffered_OnlyBeforeTheLordHeSoldiersFor
    Scenario: Leave to quit a company is asked of its own lord
      Given a soldier in a lord's company
      Then he may ask that lord leave to quit, and the talk is offered
      But he is not offered the line before another lord

    # test: LordRequestsTests.Dubbing_IsOffered_OnlyToAnEsquireBeforeAHouseThatMakesKnights
    Scenario Outline: Only an esquire asks knighthood, and only of a house that makes knights
      Given a <rank> before the head of a house
      Then the knighthood line is <offered> when the house makes knights, and never when it does not

      Examples:
        | rank      | offered     |
        | gentleman | not offered |
        | esquire   | offered     |
        | knight    | not offered |

    # test: LordRequestsTests.Promise_IsOffered_OnlyToAKnightHeRetains
    Scenario Outline: The promise of a barony is asked only by a knight the lord retains
      Given a <rank> who wears the livery of the head of a house, before him
      Then the line to ask the promise of a barony is <offered>

      Examples:
        | rank      | offered     |
        | gentleman | not offered |
        | esquire   | not offered |
        | knight    | offered     |
        | baron     | not offered |

    # test: LordRequestsTests.Promise_IsNotOffered_ToAKnightOfAnotherLordsAffinity
    Scenario: A knight of another lord's affinity does not ask this lord for a barony
      Given a knight who does not wear this lord's livery, before him
      Then the line to ask the promise of a barony is not offered

    # test: LordRequestsTests.Indenture_IsNotOffered_BeforeTheLordWhoseLiveryHeWearsAlready
    Scenario: A man does not ask the livery he already wears
      Given a man who wears the livery of a lord who outranks him
      Then the line to ask that lord's livery is not offered

  Rule: What a lord answers is said of a lady as "she"

    # test: PronounsTests.For_LeavesTheTextAsWritten_WhenTheLordIsAMan
    Scenario: A lord's refusal is said as written
      Given the answer "He leads no company. Your favour with him: 0."
      When it is said of a lord
      Then it reads as written

    # test: PronounsTests.For_SpeaksOfALady_WhenTheLordIsAWoman
    Scenario Outline: A lady's refusal speaks of her
      Given the answer "<written>"
      When it is said of a lady
      Then it reads "<said>"

      Examples:
        | written                                    | said                                        |
        | He leads no company in the field just now. | She leads no company in the field just now. |
        | Not before he dubs you.                    | Not before she dubs you.                    |
        | His enemy holds no barony.                 | Her enemy holds no barony.                  |
        | You are at war with his house.             | You are at war with her house.              |
        | Your favour with him: 12.                  | Your favour with her: 12.                   |

    # test: PronounsTests.For_TurnsEveryPronounInTheText_WhenSeveralAreWritten
    Scenario: Every pronoun in the answer is turned
      Given the answer "He wants favour of 40 before he gives his word. Your favour with him: 3."
      When it is said of a lady
      Then it reads "She wants favour of 40 before she gives her word. Your favour with her: 3."

    # test: PronounsTests.For_LeavesWordsThatOnlyContainAPronounAlone_WhenTheLordIsAWoman
    Scenario: Words that only contain a pronoun are left alone
      Given an answer with the words "sheriff", "this", "History" and "hermit"
      When it is said of a lady
      Then it reads as written

  Rule: An indenture ends without blame when the retainer's house or the lord's is no more

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndenture_WhenTheRetainersHouseIsNoMore
    Scenario: A destroyed house is retained no longer
      Given a retainer whose house has been destroyed
      When the retainers judge their lords
      Then the indenture ends, reported as a house gone and for no other reason

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndenture_WhenTheLordsHouseIsNoMore
    Scenario: The retainers of a destroyed house are free
      Given a retainer whose lord's house has been destroyed
      When the retainers judge their lords
      Then the indenture ends, reported as a house gone

    # test: ReviewAffinitiesUseCaseTests.Execute_EndsTheIndentureOfTheHouseThatJudgesItsOwnLord_WhenItsLordsHouseIsNoMore
    Scenario: The player's own indenture ends when his lord's house is no more
      Given the player's house bound to a lord whose house has been destroyed
      When the retainers judge their lords, leaving the judging of the lord's name to the player
      Then the player's indenture ends as a house gone

    # test: ReviewAffinitiesUseCaseTests.Execute_JudgesNobody_WhenAHouseIsNoMore
    Scenario: A house that is no more costs nobody his name
      Given a retainer whose lord's house has been destroyed, neither of them judged
      When the retainers judge their lords
      Then both are still unjudged

    # test: ReviewAffinitiesUseCaseTests.Execute_GivesBackTheOfficesOfTheLordsGift_WhenTheLordsHouseIsNoMore
    Scenario: The offices a destroyed house gave fall vacant
      Given a retainer who is bailiff by gift of his lord, whose house has been destroyed, and sheriff by gift of the Crown
      When the retainers judge their lords
      Then he keeps only the office he holds of the Crown

    # test: ReviewAffinitiesUseCaseTests.Execute_CountsAHouseThatIsNoMoreOnce_WhenItsLordIsAlsoOfAnotherRealm
    Scenario: A house gone is the reason given when the realm would end the indenture too
      Given a retainer of York whose house has been destroyed, bound to a lord of Lancaster
      When the retainers judge their lords
      Then the indenture is reported once, as a house gone

  Rule: A promise is void when its private war is over and nobody settled it

    # test: VoidStrandedPromisesUseCaseTests.Execute_VoidsAnOpenPromise_WhenItsWarIsNoLongerWaged
    Scenario: A war that ended with nothing settled voids the promise made on it
      Given an open promise made on a private war that is no longer fought
      When the promises are looked over
      Then the promise is void

    # test: VoidStrandedPromisesUseCaseTests.Execute_LeavesAnOpenPromise_WhileItsWarIsStillWaged
    Scenario: A promise stands while its war is fought
      Given an open promise made on a private war that is still fought
      When the promises are looked over
      Then the promise stays open

    # test: VoidStrandedPromisesUseCaseTests.Execute_VoidsOnlyThePromisesOfTheWarThatIsOver_WhenAnotherIsStillWaged
    Scenario: Only the promises of the war that is over are void
      Given an open promise on a war that is over and another on a war still fought
      When the promises are looked over
      Then only the first is void

    # test: VoidStrandedPromisesUseCaseTests.Execute_JudgesNobodyAndLeavesNoClaim_WhenItVoidsAPromise
    Scenario: A stranded promise is void as after a white peace
      Given an open promise made on a private war that is no longer fought
      When the promises are looked over
      Then the lord is not judged, no claim is left and no barony is given

    # test: VoidStrandedPromisesUseCaseTests.Execute_LeavesASettledPromiseAlone_ThoughItsWarIsOver
    Scenario Outline: A promise already settled is left as it was settled
      Given a promise that was <status>, made on a private war that is no longer fought
      When the promises are looked over
      Then it is still <status>

      Examples:
        | status |
        | kept   |
        | broken |
        | void   |

    # test: VoidStrandedPromisesUseCaseTests.Execute_FreesTheHouseFromTheLordItWasHeldTo_OnceTheStrandedWordIsVoid
    Scenario: A stranded promise holds a house to its lord no longer
      Given a house held to its lord by his open promise, made on a private war that is no longer fought
      When the promises are looked over
      Then the promise holds the house no longer

  Rule: A promise of a barony that lies outside its lord's realm is void, and the player is told why

    # test: VoidForeignPromisesUseCaseTests.Execute_VoidsAnOpenPromise_WhenItsBaronyLiesOutsideThePatronsRealm
    Scenario: A word for a barony abroad is void at the daily round
      Given an open promise by a lord of Scotland of a barony whose seat a house of England holds
      When the promises are looked over
      Then the promise is void, the lord is not judged and no claim is left

    # test: VoidForeignPromisesUseCaseTests.Execute_LeavesAnOpenPromise_WhenItsBaronyLiesInThePatronsRealm
    Scenario: A word for a barony of the lord's own realm stands
      Given an open promise by a lord of Scotland of a barony whose seat a house of Scotland holds
      When the promises are looked over
      Then the promise stays open

    # test: VoidForeignPromisesUseCaseTests.Execute_LeavesAnOpenPromise_WhenNobodyHoldsTheSeat
    Scenario: A barony whose seat nobody holds lies in no other realm
      Given an open promise of a barony whose seat nobody holds
      When the promises are looked over
      Then the promise stays open

    # test: VoidForeignPromisesUseCaseTests.Execute_LeavesASettledPromiseAlone_ThoughItsBaronyLiesAbroad
    Scenario Outline: A settled promise is left as it was settled
      Given a promise that was <status>, of a barony whose seat a house of another realm holds
      When the promises are looked over
      Then it is still <status>

      Examples:
        | status |
        | kept   |
        | broken |

    # test: VoidForeignPromisesUseCaseTests.Execute_FreesTheHouseFromItsLord_OnceTheWordIsVoid
    Scenario: A word void for a barony abroad holds the house no longer
      Given a house held to its lord by his open promise of a barony abroad
      When the promises are looked over
      Then the promise holds the house no longer

    # test: PromiseTidingsTests.OutOfRealm_TellsTheKnightHisLordCannotGiveABaronyAbroad
    Scenario: The knight is told his lord cannot give a barony abroad
      Given "lindsay" promised the player the "Barony of okehampton", which lies outside his realm
      When the word is voided
      Then the player is told "lindsay cannot give you Barony of okehampton: it lies outside his realm. His word to you is void."

    # test: PromiseTidingsTests.OutOfRealm_TellsTheLordHisWordToTheHouseIsVoid
    Scenario: The lord is told his word for a barony abroad is void
      Given the player promised house "player" the "Barony of okehampton", which lies outside his realm
      When the word is voided
      Then he is told "Barony of okehampton lies outside your realm and could not be held of you. Your word to player is void."

  Rule: A barony is given only to a living man, out of a seat the patron or a house he beat still holds; a promise that cannot be kept through no doing of the patron is void

    # test: SettlePromisesUseCaseTests.Execute_VoidsThePromiseAndJudgesNobody_WhenTheHeroIsDead
    Scenario: A promise to a dead man is void
      Given a winning patron at 50 whose promise is held by a dead man
      When the promises of the war are settled
      Then the promise is void and no claim is left
      And no barony is given and nobody is proclaimed a baron
      And the patron stands at 50

    # test: SettlePromisesUseCaseTests.Execute_KeepsThePromise_WhenAHouseThatWasBeatenStillHoldsTheSeat
    Scenario: A barony whose seat the beaten house still holds is given
      Given a winning patron of good name, and the seat of the promised barony still held by the house he beat
      When the promises of the war are settled, the beaten houses named
      Then the promise is kept and the barony given

    # test: SettlePromisesUseCaseTests.Execute_KeepsThePromise_WhenThePatronHoldsTheSeatHimself
    Scenario: A barony whose seat the patron holds himself is given
      Given a winning patron of good name who holds the seat of the promised barony himself
      When the promises of the war are settled, the beaten houses named
      Then the promise is kept

    # test: SettlePromisesUseCaseTests.Execute_VoidsThePromiseAndJudgesNobody_WhenAThirdHouseHoldsTheSeat
    Scenario: A seat that a third house holds is not the patron's to give
      Given a winning patron at 50, and the seat of the promised barony held by a house that was not in the war
      When the promises of the war are settled, the beaten houses named
      Then the promise is void, no claim is left and no barony is given
      And the hero is still a knight
      And the patron stands at 50

    # test: SettlePromisesUseCaseTests.Execute_VoidsThePromise_WhenNobodyHoldsTheSeat
    Scenario: A seat nobody holds cannot be given
      Given a winning patron of good name, and a promised barony whose seat nobody holds
      When the promises of the war are settled, the beaten houses named
      Then the promise is void, no claim is left and no barony is given

    # test: SettlePromisesUseCaseTests.Execute_VoidsThePromiseOfTheExemptHouseToo_WhenAThirdHouseHoldsTheSeat
    Scenario: The player's word is void too when a third house holds the seat
      Given the player as the winning patron at 50, and the seat of the promised barony held by a house that was not in the war
      When the promises of the war are settled, the beaten houses named
      Then the promise is void and no claim is left
      And the player stands at 50

    # test: SettlePromisesUseCaseTests.Execute_VoidsTheWordOfAFaithlessLordUnjudged_WhenAThirdHouseHoldsTheSeat
    Scenario: A lord of poor name is not judged for a seat that was never his to give
      Given a winning patron at 39, and the seat of the promised barony held by a house that was not in the war
      When the promises of the war are settled, the beaten houses named
      Then the promise is void and no claim is left
      And the patron stands at 39

    # test: SettlePromisesUseCaseTests.Execute_StillBreaksTheWordOfAFaithlessLord_WhenTheSeatIsHisToGive
    Scenario: A lord of poor name still breaks his word when the seat is his to give
      Given a winning patron at 39, and the seat of the promised barony still held by the house he beat
      When the promises of the war are settled, the beaten houses named
      Then the promise is broken and a claim is left
      And the patron stands at 24

    # test: SettlePromisesUseCaseTests.Execute_VoidsThePromise_WhenTheBaronyLiesOutsideThePatronsRealm
    Scenario: A barony that lies outside the patron's realm is not given, even by a lord who keeps his own counsel
      Given the player's lord of Scotland wins his war, and the seat of the promised barony is held by a house of England
      When the promises of the war are settled
      Then the promise is void, no claim is left and no barony is given
      And the hero is still a knight and nobody is judged

    # test: SettlePromisesUseCaseTests.Execute_DoesNotAskWhoHoldsTheSeat_WhenTheLosersAreNotTold
    Scenario: The seat is not asked after when the beaten houses are not named
      Given a winning patron of good name, and the seat of the promised barony held by a house that was not in the war
      When the promises of the war are settled with only the winners named
      Then the promise is kept

    # test: ConcludeFeudUseCaseTests.Execute_VoidsThePromise_WhenTheSeatIsHeldByAHouseThatWasNotBeatenInTheWar
    Scenario: A private war that ends names its beaten houses to the settling of promises
      Given a private war won by a patron, and the seat of the barony he promised held by a house that was not in the war
      When the war is concluded with its winners and losers
      Then the promise is void, no claim is left and no barony is given

  Rule: A lord's open promise follows the head of the house

    # test: PassOnPromisesUseCaseTests.Execute_GivesTheNewHeadTheOpenPromiseOfTheFormerHead
    Scenario: The new head holds the promise the old head held
      Given an open promise held by the head of a house
      When a new head takes the house
      Then the promise is the new head's, and nothing else of it changes

    # test: PassOnPromisesUseCaseTests.Execute_LeavesASettledPromiseWithTheFormerHead
    Scenario Outline: A settled promise stays with the man it was settled with
      Given a promise that was <status>, held by the head of a house
      When a new head takes the house
      Then the promise is still the former head's

      Examples:
        | status |
        | kept   |
        | broken |
        | void   |

    # test: PassOnPromisesUseCaseTests.Execute_LeavesThePromiseOfAnotherManAlone
    Scenario: Another man's promise is left alone
      Given an open promise held by a man of another house
      When a new head takes the house
      Then that promise is still his

    # test: PassOnPromisesUseCaseTests.Execute_KeepsTheHouseBoundToItsLord_OnceTheNewHeadHoldsThePromise
    Scenario: The promise holds the house to its lord under the new head
      Given a retained house whose old head held its lord's open promise, and a new head
      When the promise passes to the new head
      Then the promise holds the house to its lord again

    # test: PassOnPromisesUseCaseTests.Execute_LetsTheLordKeepHisWordToTheNewHead_WhenTheWarIsWon
    Scenario: The lord keeps his word to the heir
      Given an open promise held by a head who died, passed to his heir, an esquire
      When the lord wins the war and the promises are settled
      Then the promise is kept, the barony is given to the heir and he is a baron

    # test: SuccessionUseCaseTests.Execute_PassesTheOpenPromiseOfABaronyToTheHeir
    Scenario: The player's heir inherits the promise of a barony
      Given a dead knight who held a lord's open promise, and an heir
      When the heir succeeds
      Then the promise is the heir's and still open

    # test: SuccessionUseCaseTests.Execute_LeavesThePromiseWithTheDeadMan_WhenThereIsNoHeir
    Scenario: With no heir the promise stays with the dead man
      Given a dead knight who held a lord's open promise, and no heir
      When the house dies out
      Then the promise is still the dead man's
