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

  Rule: Retainers leave a lord with a poor name (review)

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

  Rule: The numbers of patronage

    # test: PatronageRulesTests.Defaults_HoldTheDocumentedNumbers
    Scenario: The default numbers
      Given the default patronage rules
      Then an indenture needs 20 favour, a manor 60 (spending 40) and a promise 50 (spending 30)
      And a patron keeps his word at good lordship 40 or more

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
