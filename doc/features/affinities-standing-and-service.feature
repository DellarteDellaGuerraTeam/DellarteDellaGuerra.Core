# These scenarios are pinned by the xUnit tests named in the "# test:" comments in
# Bannerlord.Affinities.Tests (Standing and Service folders, with the favour history's Registry and
# Ledger tests), and are not run by a Gherkin runner.

Feature: Standing and service in the bastard feudalism ladder
  A hero climbs Commoner, Gentleman, Esquire, Knight and Baron. A grant of arms makes a gentleman,
  a lord dubs a knight after a victory at his side, and a feudal title makes a baron. Meanwhile a
  hero may soldier in a lord's company: he is paid daily, earns the lord's favour by his deeds, and
  loses it by deserting or leaving early. Favour with a patron runs from 0 to 100. A day is one
  campaign day and a year is 84 days.

  Rule: Reading and moving a hero's place on the ladder

    # test: StandingLadderTests.RankOf_ReturnsCommoner_WhenTheHeroHasNoRecord
    Scenario: A hero with no record is a commoner
      Given a hero who has never been given a rank
      When the hero's rank is read
      Then the hero is a commoner

    # test: StandingLadderTests.RankOf_ReturnsTheSavedRank_WhenTheHeroHasARecord
    Scenario: A hero stands where the ladder says
      Given a hero recorded as an esquire
      When the hero's rank is read
      Then the hero is an esquire

    # test: StandingLadderTests.Raise_ReturnsTrueAndSavesTheRank_WhenTheRankIsHigher
    Scenario: Raising a hero to a higher rank
      Given a commoner
      When the hero is raised to gentleman on day 12
      Then the raise succeeds
      And the hero is a gentleman since day 12

    # test: StandingLadderTests.Raise_ProclaimsThePreviousAndNewRank_WhenTheRankIsHigher
    Scenario: A raise is proclaimed to the world
      Given a gentleman
      When the hero is raised to esquire
      Then exactly one proclamation is made, from gentleman to esquire

    # test: StandingLadderTests.Raise_SkipsRungs_WhenTheNewRankIsSeveralStepsUp
    Scenario: A raise may skip rungs
      Given a commoner
      When the hero is raised straight to knight
      Then the raise succeeds
      And the proclamation says from commoner to knight

    # test: StandingLadderTests.Raise_ReturnsFalseAndChangesNothing_WhenTheRankIsEqual
    Scenario: A hero is not raised to the rank he already holds
      Given an esquire since day 1
      When the hero is raised to esquire on day 9
      Then the raise is refused
      And the hero is still an esquire since day 1
      And nothing is proclaimed

    # test: StandingLadderTests.Raise_ReturnsFalseAndChangesNothing_WhenTheRankIsLower
    Scenario: A hero is not raised to a lower rank
      Given a knight
      When the hero is raised to gentleman
      Then the raise is refused
      And the hero is still a knight
      And nothing is proclaimed

    # test: StandingLadderTests.Raise_ReturnsFalse_WhenRaisingACommonerToCommoner
    Scenario: A commoner is not raised to commoner
      Given a hero with no record
      When the hero is raised to commoner
      Then the raise is refused
      And no record is created

    # test: StandingLadderTests.Place_CreatesARecordWithoutProclaiming_WhenTheHeroHadNone
    Scenario: Placing a hero with no record
      Given a hero with no record
      When the hero is placed as an esquire on day 4
      Then the hero is an esquire since day 4
      And nothing is proclaimed

    # test: StandingLadderTests.Place_LowersTheRankWithoutProclaiming_WhenTheNewRankIsLower
    Scenario: Placing a hero lower, as for an heir
      Given a knight
      When the hero is placed as a gentleman on day 8
      Then the hero is a gentleman since day 8
      And nothing is proclaimed

    # test: StandingLadderTests.Place_RaisesTheRankWithoutProclaiming_WhenTheNewRankIsHigher
    Scenario: Placing a hero higher is also silent
      Given a gentleman
      When the hero is placed as a baron
      Then the hero is a baron
      And nothing is proclaimed

  Rule: A commoner becomes a gentleman by a grant of arms, earned by renown at 150 or bought for 50000 gold

    # test: StandingRulesTests.Defaults_PriceBoughtArmsWellAboveArmsEarned
    Scenario: Bought arms cost 50000 and earned arms 150 renown
      Given the numbers of the gentry ladder as they ship
      Then a grant of arms costs 50000 gold or 150 renown

    # test: GrantArmsUseCaseTests.EarnByRenown_ReturnsGranted_WhenRenownIsExactlyTheThreshold
    Scenario: Renown of exactly 150 earns arms
      Given a commoner with renown 150
      When the hero asks for arms by renown
      Then arms are granted

    # test: GrantArmsUseCaseTests.EarnByRenown_ReturnsGranted_WhenRenownIsAboveTheThreshold
    Scenario: Renown of 151 earns arms
      Given a commoner with renown 151
      When the hero asks for arms by renown
      Then arms are granted

    # test: GrantArmsUseCaseTests.EarnByRenown_ReturnsNotEnoughRenown_WhenRenownIsOneBelowTheThreshold
    Scenario: Renown of 149 is not enough
      Given a commoner with renown 149
      When the hero asks for arms by renown
      Then the heralds say the renown is not enough
      And the hero is still a commoner
      And nothing is proclaimed

    # test: GrantArmsUseCaseTests.EarnByRenown_MakesAGentlemanAndProclaimsIt_WhenGranted
    Scenario: Arms by renown make a proclaimed gentleman
      Given a commoner with renown 200
      When the hero asks for arms by renown on day 10
      Then the hero is a gentleman since day 10
      And the proclamation says from commoner to gentleman

    # test: GrantArmsUseCaseTests.EarnByRenown_CostsNoGold_WhenGranted
    Scenario: Arms by renown cost no gold
      Given a commoner with renown 200 and 100 gold
      When the hero asks for arms by renown
      Then the hero still has 100 gold

    # test: GrantArmsUseCaseTests.EarnByRenown_ReturnsAlreadyGentle_WhenTheHeroIsAlreadyGentleOrHigher
    Scenario Outline: A hero who is already gentle needs no arms by renown
      Given a hero who is a <rank> with renown 500
      When the hero asks for arms by renown
      Then the heralds say the hero is already gentle
      And the hero is still a <rank>
      And nothing is proclaimed

      Examples:
        | rank     |
        | gentleman |
        | esquire  |
        | knight   |

    # test: GrantArmsUseCaseTests.Purchase_ReturnsGrantedAndTakesTheCost_WhenGoldIsExactlyTheCost
    Scenario: Exactly 50000 gold buys arms
      Given a commoner with 50000 gold
      When the hero buys a grant of arms
      Then arms are granted
      And the hero has 0 gold
      And the hero is a gentleman

    # test: GrantArmsUseCaseTests.Purchase_TakesOnlyTheCost_WhenGoldIsAboveTheCost
    Scenario: Buying arms takes only the price
      Given a commoner with 50001 gold
      When the hero buys a grant of arms
      Then the hero has 1 gold

    # test: GrantArmsUseCaseTests.Purchase_ReturnsCannotAfford_WhenGoldIsBelowTheCost
    Scenario: 49999 gold does not buy arms
      Given a commoner with 49999 gold
      When the hero buys a grant of arms
      Then the heralds say the hero cannot afford it
      And the hero still has 49999 gold
      And the hero is still a commoner
      And nothing is proclaimed

    # test: GrantArmsUseCaseTests.Purchase_ProclaimsTheNewRank_WhenGranted
    Scenario: Bought arms are proclaimed
      Given a commoner with 60000 gold
      When the hero buys a grant of arms on day 10
      Then the proclamation says from commoner to gentleman
      And the hero is a gentleman since day 10

    # test: GrantArmsUseCaseTests.Purchase_ReturnsAlreadyGentleAndKeepsTheGold_WhenTheHeroIsAlreadyGentleOrHigher
    Scenario Outline: A hero who is already gentle keeps his gold
      Given a hero who is a <rank> with 9000 gold
      When the hero buys a grant of arms
      Then the heralds say the hero is already gentle
      And the hero still has 9000 gold
      And the hero is still a <rank>

      Examples:
        | rank      |
        | gentleman |
        | esquire   |
        | knight    |

  Rule: Each day served as a soldier takes 500 off the heralds' price of arms, down to 5000

    # test: StandingRulesTests.Defaults_LetNinetyDaysOfSoldieringBringArmsToATenthOfTheFullPrice
    Scenario: Ninety days of soldiering bring the price to its floor
      Given the numbers of the gentry ladder as they ship
      Then a day served takes 500 off the price of arms and the price never falls below 5000
      And 90 days served bring 50000 down to exactly 5000

    # test: ArmsPriceTests.Of_IsTheFullPrice_WhenTheHeroNeverServedAsASoldier
    Scenario: A man who never served pays the full price
      Given a hero who never served as a soldier
      When the heralds' price of arms is asked for him
      Then it is 50000

    # test: ArmsPriceTests.Of_FallsByFiveHundredForEachDayServed
    Scenario Outline: Each day served takes 500 off the price
      Given a hero who served <days> days as a soldier
      When the heralds' price of arms is asked for him
      Then it is <price>

      Examples:
        | days | price |
        | 1    | 49500 |
        | 45   | 27500 |
        | 89   | 5500  |

    # test: ArmsPriceTests.Of_IsTheFloor_WhenNinetyDaysBringThePriceExactlyToIt
    Scenario: Ninety days served bring the price exactly to the floor
      Given a hero who served 90 days as a soldier
      When the heralds' price of arms is asked for him
      Then it is 5000

    # test: ArmsPriceTests.Of_StaysAtTheFloor_WhenTheHeroServedLonger
    Scenario Outline: The price never falls below the floor
      Given a hero who served <days> days as a soldier
      When the heralds' price of arms is asked for him
      Then it is 5000

      Examples:
        | days |
        | 91   |
        | 1000 |

    # test: ArmsPriceTests.Of_IsTheFullPriceForAnotherHero_WhenOnlyHisFellowServed
    Scenario: Another man's service lowers nobody else's price
      Given a hero who never served and a fellow who served 40 days
      When the heralds' price of arms is asked for the hero
      Then it is 50000

    # test: ArmsPriceTests.Of_FollowsTheRulesRecord_WhenItsFiguresAreChanged
    Scenario Outline: The price follows the numbers of the ladder
      Given a ladder where arms cost 1000, a day served takes 100 off and the floor is 300
      And a hero who served <days> days as a soldier
      When the heralds' price of arms is asked for him
      Then it is <price>

      Examples:
        | days | price |
        | 5    | 500   |
        | 7    | 300   |
        | 9    | 300   |

    # test: ArmsPriceTests.DaysServed_AddsTheDaysUnderEveryLord
    Scenario: Days served under every lord count together
      Given a hero who served 10 days for one house and 5 days for another
      When his days under arms are counted
      Then they are 15, and the heralds' price of arms is 42500

    # test: ArmsPriceTests.DaysServed_KeepsTheDays_WhenTheSoldierTakesHisLeave
    Scenario: A discharge does not lose the days served
      Given a soldier who served a lord 10 days
      When he takes his leave
      Then he is in nobody's company, has still served 10 days, and the price of arms is 45000

    # test: ArmsPriceTests.DaysServed_KeepsTheDays_WhenTheSoldierIsStruckOffAsADeserter
    Scenario: A deserter keeps the days he did serve
      Given a soldier who served a lord 10 days and then stayed away
      When he is struck off as a deserter
      Then he has still served 10 days

    # test: ArmsPriceTests.DaysServed_CountsNoDay_WhileTheSoldierIsAwayFromHisLord
    Scenario: A day away from the lord is not a day served
      Given a soldier who served a lord 10 days
      When a day passes with him away from his lord
      Then he has still served 10 days

    # test: ArmsPriceTests.DaysServed_CountsTheDaysUnderBothLords_WhenTheSoldierLeftOneAndEnlistedWithAnother
    Scenario: A change of lord does not lose the days served
      Given a soldier who served one lord 10 days and took his leave
      When he serves another lord 5 days
      Then he has served 15 days, and the price of arms is 42500

    # test: ArmsPriceTests.SavedBy_IsWhatTheDaysHaveTakenOffTheFullPrice
    Scenario Outline: What the days served are worth
      Given a hero who served <days> days as a soldier
      When what his service has taken off the price is asked
      Then it is <worth>

      Examples:
        | days | worth |
        | 0    | 0     |
        | 10   | 5000  |
        | 90   | 45000 |
        | 200  | 45000 |

    # test: ArmsPriceTests.Of_IsTheFullPriceForTheHeir_WhenOnlyTheDeadManServed
    Scenario: An heir does not inherit his father's days under arms
      Given the head of a house who served 40 days as a soldier and dies
      When his son succeeds him
      Then the son has served no days, and the price of arms for him is 50000

    # test: ArmsPriceTests.Of_CountsTheHeirsOwnDays_WhenHeServedBeforeHeInherited
    Scenario: An heir keeps the days he served himself
      Given a son who served 6 days as a soldier and a father who served 40
      When the son succeeds his father
      Then the price of arms for the son is 47000

    # test: GrantArmsUseCaseTests.Purchase_TakesTheReducedPrice_WhenTheHeroHasServedAsASoldier
    Scenario: The heralds take the reduced price
      Given a commoner with 45000 gold who served 10 days as a soldier
      When the hero buys a grant of arms
      Then the hero is granted arms and is a gentleman
      And the hero has 0 gold left

    # test: GrantArmsUseCaseTests.Purchase_ReturnsCannotAfford_WhenGoldIsOneBelowTheReducedPrice
    Scenario: One gold short of the reduced price is refused
      Given a commoner with 44999 gold who served 10 days as a soldier
      When the hero buys a grant of arms
      Then the heralds say the hero cannot afford it
      And the hero still has 44999 gold and is still a commoner

    # test: GrantArmsUseCaseTests.Purchase_TakesTheFloorPrice_WhenTheHeroServedBeyondNinetyDays
    Scenario: A long-serving soldier pays the floor price
      Given a commoner with 6000 gold who served 80 days for one house and 120 for another
      When the hero buys a grant of arms
      Then the hero is granted arms
      And the hero has 1000 gold left

    # test: GrantArmsUseCaseTests.EarnByRenown_AsksNoServiceAndNoGold_WhenTheHeroNeverServed
    Scenario: Renown still earns arms without service or gold
      Given a commoner with renown 150 and no gold who never served as a soldier
      When the hero claims arms by renown
      Then the hero is granted arms and has paid nothing

  Rule: A lord dubs an esquire with 40 favour who won a battle at his side over a house of the map within 30 days, at the price of 20 favour

    # test: DubKnightUseCaseTests.Execute_ReturnsDubbed_WhenAnEsquireHasEnoughFavourAndARecentVictory
    Scenario: A deserving esquire is dubbed
      Given an esquire with 60 favour with a lord who lately won a battle at his side
      When the lord dubs him
      Then the hero is dubbed

    # test: DubKnightUseCaseTests.Execute_RaisesToKnightAndProclaimsIt_WhenDubbed
    Scenario: Dubbing makes a proclaimed knight
      Given an esquire with 60 favour with a lord who lately won a battle at his side
      When the lord dubs him on day 100
      Then the hero is a knight since day 100
      And the proclamation says from esquire to knight

    # test: DubKnightUseCaseTests.Execute_SpendsTwentyFavour_WhenDubbed
    Scenario: Dubbing costs 20 favour
      Given an esquire with 60 favour with a lord who lately won a battle at his side
      When the lord dubs him
      Then the hero has 40 favour with the lord

    # test: DubKnightUseCaseTests.Execute_ReturnsDubbed_WhenFavourIsExactlyTheThreshold
    Scenario: Exactly 40 favour is enough
      Given an esquire with 40 favour with a lord who lately won a battle at his side
      When the lord dubs him
      Then the hero is dubbed
      And the hero has 20 favour with the lord

    # test: DubKnightUseCaseTests.Execute_ReturnsFavourTooLow_WhenFavourIsOneBelowTheThreshold
    Scenario: 39 favour is not enough
      Given an esquire with 39 favour with a lord who lately won a battle at his side
      When the lord dubs him
      Then the lord says the favour is too low
      And the hero still has 39 favour with the lord
      And the hero is still an esquire
      And nothing is proclaimed

    # test: DubKnightUseCaseTests.Execute_ReturnsFavourTooLow_WhenTheFavourIsWithAnotherLord
    Scenario: Favour with another lord does not count
      Given an esquire with 10 favour with the lord and 90 favour with another lord
      When the lord dubs him
      Then the lord says the favour is too low

    # test: DubKnightUseCaseTests.Execute_ReturnsDubbed_WhenTheVictoryWasExactlyThirtyDaysAgo
    Scenario: A victory exactly 30 days ago still counts
      Given an esquire with 60 favour who won a battle at the lord's side 30 days ago
      When the lord dubs him
      Then the hero is dubbed

    # test: DubKnightUseCaseTests.Execute_ReturnsNoRecentVictory_WhenTheVictoryWasThirtyOneDaysAgo
    Scenario: A victory 31 days ago is too old
      Given an esquire with 60 favour who won a battle at the lord's side 31 days ago
      When the lord dubs him
      Then the lord says there is no recent victory
      And the hero still has 60 favour with the lord
      And the hero is still an esquire
      And nothing is proclaimed

    # test: DubKnightUseCaseTests.Execute_ReturnsDubbed_WhenTheVictoryWasWonTheSameDay
    Scenario: A victory won today counts
      Given an esquire with 60 favour who won a battle at the lord's side today
      When the lord dubs him
      Then the hero is dubbed

    # test: DubKnightUseCaseTests.Execute_ReturnsDubbed_WhenAnOldVictoryIsFollowedByARecentOne
    Scenario: One recent victory is enough though an older one is stale
      Given an esquire with 60 favour who won a battle at the lord's side 90 days ago and again 5 days ago
      When the lord dubs him
      Then the hero is dubbed

    # test: DubKnightUseCaseTests.Execute_ReturnsNoRecentVictory_WhenTheVictoryWasWonAtAnotherLordsSide
    Scenario: A victory at another lord's side does not count
      Given an esquire with 60 favour who won a battle only at another lord's side
      When the lord dubs him
      Then the lord says there is no recent victory

    # test: DubKnightUseCaseTests.Execute_ReturnsNoRecentVictory_WhenTheRecentDeedIsNotAVictory
    Scenario Outline: Only a battle won counts as a victory
      Given an esquire with 60 favour whose only recent deed at the lord's side is <deed>
      When the lord dubs him
      Then the lord says there is no recent victory

      Examples:
        | deed                  |
        | a battle lost         |
        | a tournament won      |
        | a week of service     |
        | an office served      |
        | a skirmish won        |
        | the peace kept        |

    # test: DubKnightUseCaseTests.Execute_ReturnsDubbed_WhenASkirmishFollowsABattleWonWithinTheWindow
    Scenario: A skirmish after a battle won does not undo the battle
      Given an esquire with 60 favour who won a battle at the lord's side 10 days ago and a skirmish yesterday
      When the lord dubs him
      Then the hero is dubbed

    # test: DubKnightUseCaseTests.Refusal_IsNull_WhenTheLordWouldDubTheEsquire
    # test: DubKnightUseCaseTests.Refusal_SpendsNoFavourAndRaisesNobody_WhenTheLordWouldDubTheEsquire
    Scenario: Asking whether the lord would dub him changes nothing
      Given an esquire with 60 favour with a lord who lately won a battle at his side
      When I ask why the lord would not dub him
      Then there is no reason
      And the hero still has 60 favour with the lord and is still an esquire

    # test: DubKnightUseCaseTests.Refusal_IsNoRecentVictory_WhenTheOnlyRecentWinWasASkirmish
    # test: DubKnightUseCaseTests.Refusal_IsFavourTooLow_WhenTheEsquireLacksTheFavour
    # test: DubKnightUseCaseTests.Refusal_IsNotAnEsquire_WhenTheHeroIsAGentleman
    Scenario Outline: The lord's reason not to dub is the one he would give if asked
      Given <hero>
      When I ask why the lord would not dub him
      Then the reason is "<reason>"

      Examples:
        | hero                                                                       | reason            |
        | an esquire with 60 favour whose only recent win at his side was a skirmish | no recent victory |
        | an esquire with 39 favour who lately won a battle at his side              | favour too low    |
        | a gentleman with 60 favour who lately won a battle at his side             | not an esquire    |

    # test: DubKnightUseCaseTests.Execute_ReturnsNoRecentVictory_WhenTheHeroHasNoDeeds
    Scenario: An esquire with no deeds has won nothing
      Given an esquire with 60 favour and no deeds
      When the lord dubs him
      Then the lord says there is no recent victory

    # test: DubKnightUseCaseTests.Execute_ReturnsNoRecentVictory_WhenAnotherHeroWonTheBattle
    Scenario: Another hero's victory does not count
      Given an esquire with 60 favour whose rival won a battle at the lord's side
      When the lord dubs him
      Then the lord says there is no recent victory

    # test: DubKnightUseCaseTests.Execute_ReturnsNotAnEsquire_WhenTheHeroIsAnyOtherRank
    Scenario Outline: Only an esquire can be dubbed
      Given a hero who is a <rank> with 60 favour and a recent victory
      When the lord dubs him
      Then the lord says the hero is not an esquire
      And the hero is still a <rank>
      And the hero still has 60 favour with the lord
      And nothing is proclaimed

      Examples:
        | rank      |
        | commoner  |
        | gentleman |
        | knight    |
        | baron     |

    # test: DubKnightUseCaseTests.Execute_ReturnsNotAnEsquire_WhenTheHeroIsACommonerWithNoFavourAndNoDeeds
    Scenario: The rank is checked before anything else
      Given a commoner with no favour and no deeds
      When the lord dubs him
      Then the lord says the hero is not an esquire

    # test: DubKnightUseCaseTests.Execute_ReturnsFavourTooLow_WhenFavourAndVictoryAreBothMissing
    Scenario: Favour is checked before the victory
      Given an esquire with 10 favour and no victory
      When the lord dubs him
      Then the lord says the favour is too low

  Rule: A gentleman or esquire whose manors bring in 12000 a year must take knighthood for 30000 or pay a 15000 fine that buys a year of peace

    # test: DistraintUseCaseTests.IsDue_ReturnsTrue_WhenAGentlemanOrEsquireHasEnoughIncome
    Scenario Outline: Distraint falls due on a landed gentleman or esquire
      Given a <rank> whose house draws 12000 a year from its manors
      When the heralds ask whether distraint is due
      Then it is due

      Examples:
        | rank      |
        | gentleman |
        | esquire   |

    # test: DistraintUseCaseTests.IsDue_ReturnsFalse_WhenIncomeIsOneBelowTheThreshold
    Scenario: 11999 a year is not enough
      Given an esquire whose house draws 11999 a year from its manors
      When the heralds ask whether distraint is due
      Then it is not due

    # test: DistraintUseCaseTests.IsDue_ReturnsTrue_WhenIncomeIsOneAboveTheThreshold
    Scenario: 12001 a year is enough
      Given an esquire whose house draws 12001 a year from its manors
      When the heralds ask whether distraint is due
      Then it is due

    # test: DistraintUseCaseTests.IsDue_AddsUpTheRentOfAllManorsHeld_WhenTheHouseHoldsSeveral
    Scenario: The rents of all manors held are added up
      Given an esquire whose house holds two manors of 6000 a year each
      When the heralds ask whether distraint is due
      Then it is due

    # test: DistraintUseCaseTests.IsDue_ReturnsFalse_WhenTheRichManorIsHeldByAnotherHouse
    Scenario: A manor held by another house does not count
      Given an esquire whose house holds no land and another house holds a manor of 20000 a year
      When the heralds ask whether distraint is due
      Then it is not due

    # test: DistraintUseCaseTests.IsDue_ReturnsFalse_WhenTheRichManorIsInWardship
    Scenario: A manor in wardship does not count
      Given an esquire whose house's only rich manor is in wardship
      When the heralds ask whether distraint is due
      Then it is not due

    # test: DistraintUseCaseTests.IsDue_ReturnsFalse_WhenTheHeroIsNeitherGentlemanNorEsquire
    Scenario Outline: Only gentlemen and esquires are distrained
      Given a <rank> whose house draws 50000 a year from its manors
      When the heralds ask whether distraint is due
      Then it is not due

      Examples:
        | rank     |
        | commoner |
        | knight   |
        | baron    |

    # test: DistraintUseCaseTests.IsDue_ReturnsFalse_WhenTheFineStillHoldsOneDayBeforeItEnds
    Scenario: A fine silences the question until its last day
      Given a rich esquire whose fine runs until day 94
      When the heralds ask on day 93 whether distraint is due
      Then it is not due

    # test: DistraintUseCaseTests.IsDue_ReturnsTrue_WhenTheFineEndsToday
    Scenario: The question returns the day the fine ends
      Given a rich esquire whose fine runs until day 94
      When the heralds ask on day 94 whether distraint is due
      Then it is due

    # test: DistraintPromptTests.NotNowLabel_IsAFreeRefusal_NotThePayingOfTheFine
    # test: DistraintPromptTests.Question_GivesTheFeesAndTheFine_AndSendsTheFineToTheStandingPage
    Scenario: The distraint popup's second button is a free "Not now"
      Given the king's officers have pressed knighthood on the hero
      When he presses Esc or "Not now"
      Then nothing is charged and the fine stays payable on the Standing page

    # test: SoldierCompanyTests.Leave_LeavesAnotherRealmsContractAlone_WhenHeSignedWithAnotherSince
    # test: SoldierCompanyTests.StayInRealm_DoesNotSwearHimToAnotherRealm_WhenHeSignedWithAnotherSince
    # test: SoldierCompanyTests.Read_ActsOnNothing_WhenTheSaveIsFromBeforeRealmsWereKept
    Scenario: The company ends only the hire it made
      Given a soldier the company hired into realm A as a mercenary
      And he has since signed as a mercenary of realm B
      When the company lets him go
      Then his contract with realm B stands

    # test: DistraintUseCaseTests.TakeKnighthood_ReturnsKnightedAndTakesTheFee_WhenGoldIsExactlyTheFee
    Scenario: Exactly 30000 gold pays for knighthood
      Given a rich esquire with 30000 gold
      When the hero takes knighthood
      Then the hero is knighted
      And the hero has 0 gold

    # test: DistraintUseCaseTests.TakeKnighthood_RaisesToKnightAndProclaimsIt_WhenKnighted
    Scenario: Taking knighthood makes a proclaimed knight
      Given a rich gentleman with 31000 gold
      When the hero takes knighthood
      Then the hero is a knight
      And the hero has 1000 gold
      And the proclamation says from gentleman to knight

    # test: DistraintUseCaseTests.TakeKnighthood_ReturnsCannotAfford_WhenGoldIsOneBelowTheFee
    Scenario: 29999 gold does not pay for knighthood
      Given a rich esquire with 29999 gold
      When the hero takes knighthood
      Then the hero cannot afford it
      And the hero still has 29999 gold
      And the hero is still an esquire
      And nothing is proclaimed

    # test: DistraintUseCaseTests.TakeKnighthood_ReturnsNotDue_WhenIncomeIsBelowTheThreshold
    Scenario: Knighthood is not forced on a poorer esquire
      Given an esquire whose house draws 11999 a year and who has 90000 gold
      When the hero takes knighthood
      Then distraint is not due
      And the hero still has 90000 gold
      And the hero is still an esquire

    # test: DistraintUseCaseTests.TakeKnighthood_ReturnsNotDue_WhenTheHeroIsAlreadyAKnight
    Scenario: A knight is not distrained again
      Given a knight whose house draws 50000 a year and who has 90000 gold
      When the hero takes knighthood
      Then distraint is not due
      And the hero still has 90000 gold

    # test: DistraintUseCaseTests.PayFine_ReturnsFinedAndTakesTheFine_WhenGoldIsExactlyTheFine
    Scenario: Exactly 15000 gold pays the fine
      Given a rich esquire with 15000 gold
      When the hero pays the fine
      Then the hero is fined
      And the hero has 0 gold

    # test: DistraintUseCaseTests.PayFine_KeepsTheRankAndSilencesTheQuestionUntilAYearLater_WhenFined
    Scenario: The fine buys a year without losing rank
      Given a rich esquire with 15500 gold
      When the hero pays the fine on day 10
      Then the fine runs until day 94
      And the hero is still an esquire
      And the hero has 500 gold
      And nothing is proclaimed

    # test: DistraintUseCaseTests.PayFine_MakesTheQuestionDueAgainExactlyOneYearLater_WhenFined
    Scenario: A fine lasts exactly one year of 84 days
      Given a rich esquire who paid the fine on day 10
      When the heralds ask on day 93 and again on day 94
      Then distraint is not due on day 93
      And distraint is due again on day 94

    # test: DistraintUseCaseTests.PayFine_ReturnsNotDue_WhenTheFineAlreadyHolds
    Scenario: A second fine is refused while the first holds
      Given a rich esquire with 30000 gold who paid the fine on day 10
      When the hero tries to pay the fine on day 50
      Then distraint is not due
      And the hero has 15000 gold

    # test: DistraintUseCaseTests.TakeKnighthood_ReturnsNotDue_WhenTheFineAlreadyHolds
    Scenario: Knighthood cannot be forced while a fine holds
      Given a rich esquire with 50000 gold who paid the fine on day 10
      When the hero takes knighthood on day 50
      Then distraint is not due
      And the hero is still an esquire
      And the hero has 35000 gold

    # test: DistraintUseCaseTests.PayFine_ReturnsCannotAfford_WhenGoldIsOneBelowTheFine
    Scenario: 14999 gold does not pay the fine
      Given a rich esquire with 14999 gold
      When the hero pays the fine
      Then the hero cannot afford it
      And the hero still has 14999 gold
      And no fine is recorded

    # test: DistraintUseCaseTests.PayFine_ReturnsNotDue_WhenIncomeIsBelowTheThreshold
    Scenario: No fine is owed by a poorer gentleman
      Given a gentleman whose house draws 11999 a year and who has 90000 gold
      When the hero pays the fine
      Then distraint is not due
      And the hero still has 90000 gold

    # test: DistraintUseCaseTests.PayFine_ReturnsNotDue_WhenTheHeroIsACommoner
    Scenario: A commoner owes no fine however rich his house
      Given a commoner with 90000 gold whose house draws 20000 a year
      When the hero pays the fine
      Then distraint is not due
      And the hero still has 90000 gold

  Rule: The king's officers come at once when a purchase or a grant raises the rents past the line, at the daily round otherwise, and again 7 days after they last came; the day they came is saved with the campaign

    # test: DistraintSummonsTests.MayCall_IsTrue_WhenTheOfficersHaveNeverCalled
    Scenario: Officers who never came may come today
      Given a campaign in which the king's officers have never pressed knighthood on the player
      When distraint falls due, by a manor bought, a manor granted, or at the daily round
      Then the officers come at once

    # test: DistraintSummonsTests.MayCall_IsFalse_UntilSevenDaysHaveRunFromTheDayTheyCalled
    Scenario: The officers do not come again within 7 days, whatever is bought
      Given the officers came on day 10
      When the player buys another manor that day, or on day 16
      Then they do not come

    # test: DistraintSummonsTests.MayCall_IsTrue_AtTheDailyRoundSevenDaysAfterTheDayTheyCalled
    Scenario: The officers come again at the daily round 7 days on
      Given the officers came during day 10
      When the daily round of day 17 comes
      Then they may come again

    # test: DistraintSummonsTests.WhenTheyReturn_SaysInSevenDays_RightAfterTheOfficersCalled
    Scenario: Right after they came the player reads that they come again in 7 days
      Given the officers have just come
      Then he reads "The king's officers come again in 7 days. A fine keeps them away for a year."

    # test: DistraintSummonsTests.WhenTheyReturn_SaysTomorrow_OnTheLastDayBeforeTheyCome
    Scenario: On the last day before they come the player reads that they come tomorrow
      Given the officers came on day 10
      When it is day 16
      Then he reads "The king's officers come again tomorrow. A fine keeps them away for a year."

    # test: DistraintSummonsTests.Read_BringsBackTheDayTheyCalled_WhenTheCampaignIsLoaded
    Scenario: A load brings the officers back on the day they would have come
      Given the officers came on day 10 and the campaign was saved
      When the save is loaded in the same game session or another
      Then they do not come on day 12
      And they may come on day 17

    # test: DistraintSummonsTests.Read_ForgetsTheOfficers_WhenANewCampaignStarts
    Scenario: A new campaign starts without the officers of the last
      Given the officers came on day 10 of one campaign
      When a new campaign is started
      Then they may come on its day 2

    # test: LadderAffairsTests.CannotPayKnighthood_SaysWhenTheOfficersComeAgainAndWhatAFineBuys
    Scenario: A man who cannot pay the fees is told when the officers come again and what a fine buys
      Given the officers have just pressed knighthood on a man with 4090 denars
      When he chooses "Take knighthood"
      Then he is told "You cannot pay the 30000 denars knighthood costs. The king's officers come again in 7 days. A fine keeps them away for a year."

    # test: LadderAffairsTests.CannotPayFine_SaysWhenTheOfficersComeAgainAndWhatAFineBuys
    Scenario: A man who cannot pay the fine is told the same
      Given the officers have just pressed knighthood on a man with 4090 denars
      When he chooses "Pay the fine"
      Then he is told "You cannot pay the fine of 15000 denars. The king's officers come again in 7 days. A fine keeps them away for a year."

    # test: DistraintRowsTests.Rows_OfferTheFineBesideKnighthood_WhenTheEsquireIsLiable
    Scenario: A liable esquire may pay the fine from the Standing page without waiting for the officers
      Given an esquire whose manors bring in 18000 a year, pressed by the officers today
      When the Standing page is drawn
      Then the "Manor rents" row reads "Your manors make you liable to knighthood. Fees: 30000 denars. The king's officers come again in 7 days. A fine keeps them away for a year." and offers "Take knighthood"
      And a "Distraint fine" row beneath it reads "Or pay the fine now, and the king's officers leave you in peace for a year." with "15000 denars", and offers "Pay the fine (15000)"

    # test: DistraintRowsTests.Rows_SayUntilWhenTheFineKeepsTheOfficersAway_WhenTheEsquireHasPaidIt
    Scenario: After the fine the Standing page says until when it keeps the officers away
      Given an esquire who paid the fine on day 10
      When the Standing page is drawn on day 12
      Then the "Manor rents" row reads "An esquire worth 12000 a year is distrained to knighthood. Your fine keeps the king's officers away until" the date a year after day 10

    # test: DistraintRowsTests.Rows_SayNothingOfAFine_WhenTheFineHasRunOut
    Scenario: A fine run out is not spoken of
      Given an esquire who paid the fine a year and a day ago, and whose rents have since fallen
      When the Standing page is drawn
      Then the "Manor rents" row says nothing of a fine

    # test: DistraintRowsTests.Rows_SayWhatTheManorsAreWorth_ToAKnight
    Scenario: A knight's rents are only what they are worth
      Given a knight with manors
      When the Standing page is drawn
      Then the "Manor rents" row reads "What all your manors are worth in a year. Rent from manors you hold in other lords' villages comes to you in the daily accounts; your demesne pays no rent, its yield comes with the village's taxes."

  Rule: A house counts as the higher of its head's gentry rank and its feudal title, and a lord born counts as a knight

    # test: DignityRollTests.Of_ReturnsKnight_WhenTheHouseHasNoHead
    Scenario: A house with no head counts as a knight's house
      Given a house with no head
      When the degree of the house is asked
      Then the house is a knight's house

    # test: DignityRollTests.Of_ReturnsKnight_WhenTheHeadNeverClimbedTheLadderAndTheHouseHoldsNoTitle
    Scenario: A lord born without a record counts as a knight
      Given a house whose head has no place on the ladder and which holds no title
      When the degree of the house is asked
      Then the house is a knight's house

    # test: DignityRollTests.Of_ReturnsTheHeadsRank_WhenTheHeadHasAPlaceOnTheLadderAndTheHouseHoldsNoTitle
    Scenario Outline: A house with no title takes its head's rank
      Given a house whose head is a <rank> and which holds no title
      When the degree of the house is asked
      Then the house is a <rank>'s house

      Examples:
        | rank      |
        | commoner  |
        | gentleman |
        | esquire   |
        | knight    |

    # test: DignityRollTests.Of_ReturnsThePeerage_WhenTheHouseHoldsATitleAboveTheHeadsRank
    Scenario: A title above the head's rank lifts the house
      Given a house whose head is a gentleman and which holds a barony
      When the degree of the house is asked
      Then the house is a baron's house

    # test: DignityRollTests.Of_ReturnsTheLordBornKnightFloor_WhenTheHouseHoldsALowerPeerageThanThatFloor
    Scenario: A peerage below knight does not lower a lord born
      Given a house whose head has no record and which holds a peerage of esquire
      When the degree of the house is asked
      Then the house is a knight's house

    # test: DignityRollTests.Of_ReturnsThePeerage_WhenTheHeadHasNoRecordAndTheHouseHoldsATitle
    Scenario: A lord born in a house with an earldom is an earl
      Given a house whose head has no record and which holds an earldom
      When the degree of the house is asked
      Then the house is an earl's house

    # test: DignityRollTests.Of_ReturnsThePeerage_WhenTheHeadIsACommonerAndTheHouseHoldsATitle
    Scenario: A commoner head of a titled house is a baron
      Given a house whose head is a commoner and which holds a barony
      When the degree of the house is asked
      Then the house is a baron's house

    # test: DignityRollTests.Of_ReturnsTheHeadsRank_WhenTheHeadStandsHigherThanThePeerage
    Scenario: A head above the title keeps his own rank
      Given a house whose head is an earl and which holds a barony
      When the degree of the house is asked
      Then the house is an earl's house

    # test: DignityRollTests.Of_ReturnsThatRank_WhenTheHeadAndThePeerageAreEqual
    Scenario: A head level with the title gives that rank
      Given a house whose head is a baron and which holds a barony
      When the degree of the house is asked
      Then the house is a baron's house

    # test: DignityRollTests.Of_IgnoresStandingsOfOtherHeroes_WhenTheHeadIsAnotherHero
    Scenario: Only the head's own rank counts
      Given a house whose head is a gentleman and whose cousin is an esquire
      When the degree of the house is asked
      Then the house is a gentleman's house

  Rule: A campaign opens with the heads of the lesser houses placed as esquires

    # test: SeedStandingsUseCaseTests.Execute_PlacesTheHeadOfALesserHouseAsAnEsquire
    # test: SeedStandingsUseCaseTests.Execute_MakesTheHouseReadAsAnEsquiresHouse
    Scenario: The head of a lesser house opens the campaign as an esquire
      Given a house the host names among the lesser gentry
      When the standings are seeded on day 3
      Then its head is an esquire since day 3
      And the house reads as an esquire's house

    # test: SeedStandingsUseCaseTests.Execute_LeavesAHouseTheHostDidNotNameAKnightsHouse
    Scenario: A house the host does not name stays a knight's house
      Given a house the host does not name among the lesser gentry
      When the standings are seeded
      Then its head has no place on the ladder and the house reads as a knight's house

    # test: SeedStandingsUseCaseTests.Execute_ProclaimsNothing
    Scenario: Seeding the lesser gentry proclaims nothing
      Given a house the host names among the lesser gentry
      When the standings are seeded
      Then nothing is proclaimed

    # test: SeedStandingsUseCaseTests.Execute_KeepsThePlaceAHeadAlreadyHas
    Scenario Outline: A head who already has a place keeps it
      Given a lesser house whose head already stands as a <rank>
      When the standings are seeded
      Then nobody is placed and the head is still a <rank>

      Examples:
        | rank      |
        | gentleman |
        | knight    |

    # test: SeedStandingsUseCaseTests.Execute_LeavesTheExemptHouseAlone
    Scenario: The player's house is not placed
      Given the player's house named among the lesser gentry
      When the standings are seeded, leaving the player's house out
      Then its head has no place on the ladder

    # test: SeedStandingsUseCaseTests.Execute_PassesOverAHouseWithNoHead
    Scenario: A lesser house with no head is passed over
      Given two lesser houses, one of which has no head
      When the standings are seeded
      Then one head is placed

    # test: SeedStandingsUseCaseTests.Execute_PlacesNobody_WhenTheHostNamesNoLesserGentry
    Scenario: Without lesser gentry nobody is placed
      Given a host that names no lesser gentry
      When the standings are seeded
      Then nobody is placed and no standing is written

    # test: SeedStandingsUseCaseTests.Execute_LeavesATitledHouseReadingByItsTitle_ThoughItsHeadIsPlacedAsAnEsquire
    Scenario: A title still counts above an esquire's place
      Given a lesser house that holds a barony all the same
      When the standings are seeded
      Then the house reads as a baron's house

  Rule: A house that rules a realm is a king's whatever titles it holds

    # test: SovereignPeerageTests.PeerageOf_IsKing_WhenTheHouseRulesARealmWithoutAnyTitle
    Scenario: A ruling house without a title has the peerage of a king
      Given a house that rules a realm and holds no title
      When its peerage is asked
      Then it is a king's

    # test: SovereignPeerageTests.PeerageOf_IsKing_WhenTheHouseRulesARealmWhateverTitleItHolds
    Scenario Outline: A ruling house has the peerage of a king whatever title it holds
      Given a house that rules a realm and holds the title of "<title>"
      When its peerage is asked
      Then it is a king's

      Examples:
        | title |
        | Baron |
        | Earl  |
        | Duke  |

    # test: SovereignPeerageTests.PeerageOf_IsWhatTheTitlesGive_WhenTheHouseRulesNoRealm
    Scenario Outline: A house that rules no realm has the peerage its titles give
      Given a house that rules no realm and holds the title of "<title>"
      When its peerage is asked
      Then it is "<title>"

      Examples:
        | title |
        | Baron |
        | Earl  |
        | Duke  |
        | King  |

    # test: SovereignPeerageTests.PeerageOf_IsNull_WhenTheHouseRulesNoRealmAndHoldsNoTitle
    Scenario: A house that rules no realm and holds no title has no peerage
      Given a house that rules no realm and holds no title
      When its peerage is asked
      Then it has none

    # test: SovereignPeerageTests.PeerageOf_LeavesOtherHousesAlone_WhenOneHouseRulesARealm
    Scenario: A ruling house does not change another house's peerage
      Given one house that rules a realm and a duke that does not
      When the duke's peerage is asked
      Then it is a duke's

    # test: SovereignPeerageTests.DignityRoll_ReadsAKing_WhenTheRulingHouseHoldsOnlyAnEarlsTitle
    Scenario: The house roll reads a ruler with an earl's title as a king
      Given a house that rules a realm and holds only an earl's title
      When the degree of the house is asked
      Then the house is a king's house

    # test: SovereignPeerageTests.DignityRoll_ReadsAKing_WhenTheRulingHouseHoldsNoTitleAtAll
    Scenario: The house roll reads a ruler without a title as a king
      Given a gentleman's house that rules a realm
      When the degree of the house is asked
      Then the house is a king's house

    # test: SovereignPeerageTests.DignityRoll_ReadsTheEarl_WhenTheHouseRulesNoRealm
    Scenario: The house roll reads an earl who rules nothing as an earl
      Given an earl's house that rules no realm
      When the degree of the house is asked
      Then the house is an earl's house

    # test: SovereignPeerageTests.Seal_RefusesALordNotGreater_WhenTheRetainerRulesARealmAndTheLordIsADuke
    Scenario: A duke cannot retain a ruler
      Given a house that rules a realm with only an earl's title, and a duke
      When the duke seals an indenture with it
      Then the indenture is refused because the lord is not greater

    # test: SovereignPeerageTests.Seal_AllowsTheDuke_WhenTheRetainerRulesNoRealm
    Scenario: A duke can retain an earl who rules nothing
      Given an earl's house that rules no realm, and a duke
      When the duke seals an indenture with it
      Then the indenture is sealed

    # test: SovereignPeerageTests.Execute_NeverRetainsTheRuler_WhenADukeOfBetterNameIsInTheRealm
    Scenario: The lords never retain a ruler, even for a duke of better name
      Given a ruling house with an earl's title and a duke at 100 in the same realm
      When the lords retain
      Then the ruler serves nobody and the duke is retained by the ruler

    # test: SovereignPeerageTests.Execute_RetainsTheEarl_WhenADukeIsInTheRealmAndNoHouseRulesIt
    Scenario: The lords retain an earl for a duke when nobody rules the realm
      Given an earl and a duke in one realm that no house rules
      When the lords retain
      Then the earl is retained by the duke

  Rule: A hero whose house holds a feudal title becomes a baron

    # test: EnnobleUseCaseTests.Execute_ReturnsTrueAndMakesABaron_WhenTheHouseHoldsATitle
    Scenario: A knight of a titled house is made a baron
      Given a knight whose house holds a feudal title
      When he is ennobled on day 20
      Then he is raised
      And he is a baron since day 20

    # test: EnnobleUseCaseTests.Execute_ProclaimsTheRise_WhenTheHeroBecomesABaron
    Scenario: The ennobling is proclaimed
      Given a knight whose house holds a feudal title
      When he is ennobled
      Then the proclamation says from knight to baron

    # test: EnnobleUseCaseTests.Execute_RaisesACommonerStraightToBaron_WhenTheHouseHoldsATitle
    Scenario: A commoner of a titled house skips the ladder
      Given a commoner whose house holds an earldom
      When he is ennobled
      Then he is raised
      And the proclamation says from commoner to baron

    # test: EnnobleUseCaseTests.Execute_ReturnsFalseAndChangesNothing_WhenTheHouseHoldsNoTitle
    Scenario: A house without a title makes no baron
      Given a knight whose house holds no feudal title
      When he is ennobled
      Then he is not raised
      And he is still a knight
      And nothing is proclaimed

    # test: EnnobleUseCaseTests.Execute_ReturnsFalse_WhenTheHeroIsAlreadyABaron
    Scenario: A baron is not ennobled twice
      Given a baron since day 1 whose house holds a feudal title
      When he is ennobled on day 20
      Then he is not raised
      And he is still a baron since day 1
      And nothing is proclaimed

    # test: EnnobleUseCaseTests.Execute_ReturnsFalseAndKeepsTheRank_WhenTheHeroStandsHigherThanBaron
    Scenario: An earl is not lowered to baron
      Given an earl whose house holds a feudal title
      When he is ennobled
      Then he is not raised
      And he is still an earl
      And nothing is proclaimed

  Rule: The player is told the degree his house counts as, and its rise or fall above a baron's in the ladder's words

    # test: DegreeShownTests.Of_IsAnEarl_ForABaronWhoseHouseHoldsACounty
    Scenario: The degree shown is the house's, though the ladder stops at baron
      Given the player stands as a baron on the ladder and his house holds a county
      When the Standing page or affinities.status reads his degree
      Then it reads Earl
      And his own rung on the ladder, which decides who may enlist, who is dubbed and the lapse of a barony, is still Baron

    # test: DegreeShownTests.Headline_NamesTheDegreeOfHisHouse_WhenItsTitleCountsAboveHisRung
    Scenario: The ledger's headline names the degree of his house
      Given Robert, a baron on the ladder whose house holds a county and who wears no livery
      When the ledger's headline is written
      Then it reads "Robert, earl, no lord's man"

    # test: DegreeShownTests.Headline_NamesHisRung_WhenHisHouseHoldsNoGreaterTitle
    Scenario: The headline names his rung when his house holds no greater title
      Given Robert, a baron whose house holds a barony
      When the ledger's headline is written
      Then it reads "Robert, baron, no lord's man"

    # test: DegreeShownTests.Headline_NamesTheLordWhoseLiveryHeWears
    Scenario: The headline names the lord whose livery he wears
      Given Robert, whose house holds a county and wears the livery of "york"
      When the ledger's headline is written
      Then it reads "Robert, earl, of the affinity of york"

    # test: PeerageHeraldTests.Observe_SaysNothing_TheFirstTimeItSeesTheHouse
    Scenario: The first look at the player's house in a session proclaims nothing
      Given a campaign just loaded in which the player's house counts as an earl's
      When his degree is first looked at
      Then nothing is proclaimed

    # test: PeerageHeraldTests.Observe_SaysHeHasRisenFromBaronToEarl_WhenHisHouseComesToHoldACounty
    Scenario: A baron whose house comes to hold a county is told so
      Given the player's house counts as a baron's
      When it comes to hold a county and his standing is next recognised
      Then he is told "You have risen from baron to earl."

    # test: PeerageHeraldTests.Observe_SaysHeHasRisenFromBaronToEarl_WhenAKnightTakesACounty_ForTheLadderSaysKnightToBaron
    Scenario: A knight who takes a county hears the ladder's rise, then the peerage's
      Given the player is a knight whose house holds no title
      When his house takes a county and he is ennobled
      Then the ladder tells him "You have risen from knight to baron."
      And he is then told "You have risen from baron to earl."

    # test: PeerageHeraldTests.Observe_SaysHeHasFallenFromEarlToBaron_WhenTheCountyIsLostAndABaronyKept
    Scenario: An earl's house that loses its county and keeps a barony is told so
      Given the player's house counts as an earl's
      When it loses the county and keeps a barony
      Then he is told "You have fallen from earl to baron."

    # test: PeerageHeraldTests.Observe_SaysHeHasFallenFromEarlToBaron_WhenEveryTitleIsLost_ForTheLapseToKnightIsTheLaddersToTell
    Scenario: An earl's house that loses every title falls to baron, and the ladder tells the rest
      Given the player's house counts as an earl's
      When it loses every title and his standing is next recognised
      Then he is told "You have fallen from earl to baron."
      And when his barony then lapses the daily round tells him "Your house holds no title any more. You are a knight again." and this herald says nothing more

    # test: PeerageHeraldTests.Observe_SaysNothing_OfAChangeAtOrBelowABaronsDegree
    Scenario: A change at or below a baron's degree is the ladder's to proclaim
      Given the player rises from esquire to knight, and from knight to baron
      When his degree is looked at after each
      Then this herald proclaims nothing, the ladder having said it

    # test: PeerageHeraldTests.Observe_SaysNothing_ForTheFirstLookAfterItForgets
    Scenario: Another campaign loaded is not taken for a change of degree
      Given the herald saw the player's house as a baron's
      When another campaign is loaded, in which his house counts as an earl's
      Then the first look proclaims nothing

    # test: PeerageHeraldTests.Observe_SaysHeHasRisenFromBaronToDuke_WhenAKnightTakesADukedomAfterTheFirstLookAtTheSessionStart
    Scenario: The first change after a load is told, for the herald looked as the session started
      Given a campaign just loaded in which the player is a knight whose house holds no title
      And the herald took his first look as the campaign session started
      When his house takes a ducal seat and he is ennobled
      Then the ladder tells him "You have risen from knight to baron."
      And he is then told "You have risen from baron to duke."

    # test: PeerageHeraldTests.Observe_SaysHeHasRisenFromBaronToDuke_WhenAKnightLoadedFromASaveTakesADukedomBeforeAnyLook
    Scenario: The herald remembers from the save, so a rise right after a load is told
      Given a save in which the herald last saw the player's house as a knight's
      When the save is loaded and the house takes a ducal seat before the herald has looked again
      Then he is told "You have risen from baron to duke." after the ladder's "You have risen from knight to baron."

    # test: PeerageHeraldTests.TakeFirstLook_KeepsWhatTheSaveKnew_SoAChangeMadeBeforeTheLookIsStillTold
    Scenario: A late first look does not swallow a change the save's herald would tell
      Given a save in which the herald last saw the player's house as a knight's
      When the house takes a ducal seat before the session's first look
      Then the change is still told: "You have risen from baron to duke."

    # test: PeerageHeraldTests.Read_ForgetsTheHouse_WhenTheSaveHeldNothingOfIt
    Scenario: A save that never held the herald's look starts him afresh
      Given the herald saw the player's house as a baron's
      When a save is read that holds nothing of the herald
      Then his next look proclaims nothing

  Rule: A fight won at a lord's side is a battle only when a house of the map was beaten

    # test: RecordBattleDeedUseCaseTests.Execute_WritesDownABattleWon_WhenAHouseOfTheMapWasBeaten
    Scenario: A win over a house of the map is a battle won
      Given a hero who fought on a lord's side and won, with a house of the map on the other side
      When the fight is written down on day 12
      Then the deed is a battle won, seen by that lord on day 12

    # test: RecordBattleDeedUseCaseTests.Execute_WritesDownASkirmishWon_WhenNoHouseOfTheMapWasBeaten
    Scenario: A win over bandits alone is a skirmish
      Given a hero who fought on a lord's side and won, with no house of the map on the other side
      When the fight is written down on day 12
      Then the deed is a skirmish won, seen by that lord on day 12

    # test: RecordBattleDeedUseCaseTests.Execute_EarnsEightFavourForAFightWon_WhetherAHouseWasBeatenOrNot
    Scenario Outline: The lord's favour is the same for a battle and a skirmish
      Given a hero who fought on a lord's side and won, with <enemy> on the other side
      When the fight is written down
      Then the hero has 8 favour with the lord

      Examples:
        | enemy               |
        | a house of the map  |
        | no house of the map |

    # test: RecordBattleDeedUseCaseTests.Execute_WritesDownABattleLost_WhoeverTheEnemyWas
    Scenario Outline: A fight lost is a battle lost whoever the enemy was
      Given a hero who fought on a lord's side and lost, with <enemy> on the other side
      When the fight is written down
      Then the deed is a battle lost and the hero has 3 favour with the lord

      Examples:
        | enemy               |
        | a house of the map  |
        | no house of the map |

    # test: RecordBattleDeedUseCaseTests.Execute_OpensKnighthood_WhenAHouseOfTheMapWasBeaten
    # test: RecordBattleDeedUseCaseTests.Execute_OpensNoKnighthood_WhenOnlyBanditsWereBeaten
    Scenario Outline: Only a battle opens knighthood
      Given an esquire with 60 favour with a lord
      And he fought on that lord's side five days ago and won, with <enemy> on the other side
      When the lord dubs him
      Then the answer is "<answer>"

      Examples:
        | enemy               | answer            |
        | a house of the map  | dubbed            |
        | no house of the map | no recent victory |

  Rule: Each kind of deed is worth a fixed amount of favour

    # test: DeedTariffTests.FavourFor_ReturnsTheTariffedAmount_ForEachKindOfDeed
    Scenario Outline: The tariff of deeds
      When a hero does <deed>
      Then the patron's favour changes by <favour>

      Examples:
        | deed                    | favour |
        | a battle won            | 8      |
        | a battle lost           | 3      |
        | a tournament won        | 6      |
        | a week of service       | 4      |
        | an office served        | 6      |
        | desertion               | -25    |
        | an early discharge      | -10    |
        | peace kept              | 3      |
        | an offering to a see    | 5      |
        | a skirmish won          | 8      |

    # test: DeedTariffTests.FavourFor_ReturnsZero_ForAKindOfDeedTheTariffDoesNotKnow
    Scenario: An unknown deed is worth nothing
      When a hero does a deed the tariff does not know
      Then the patron's favour does not change

    # test: DeedTariffTests.FavourFor_CoversEveryKindOfDeed_WithANonZeroAmount
    Scenario: Every kind of deed matters to a patron
      When the tariff is read for every kind of deed
      Then none of them is worth zero

  Rule: A soldier's wage depends on his rank, and the service rules carry their documented numbers

    # test: ServiceRulesTests.DailyWageFor_ReturnsTheWageOfTheRank_ForEachGentryRung
    Scenario Outline: Wage per gentry rank
      When the daily wage of a <rank> is asked
      Then it is <wage> gold

      Examples:
        | rank      | wage |
        | commoner  | 15   |
        | gentleman | 30   |
        | esquire   | 50   |
        | knight    | 90   |

    # test: ServiceRulesTests.DailyWageFor_ReturnsTheKnightsWage_ForEveryPeerageRank
    Scenario Outline: A peer is paid as a knight
      When the daily wage of a <rank> is asked
      Then it is 90 gold

      Examples:
        | rank  |
        | baron |
        | earl  |
        | duke  |
        | king  |

    # test: ServiceRulesTests.DailyWageFor_UsesTheConfiguredWages_WhenTheRulesAreOverridden
    Scenario: The wages can be reconfigured
      Given service rules with wages of 1, 2, 3 and 4 gold for commoner to knight
      When each daily wage is asked
      Then the wages are 1, 2, 3 and 4

    # test: ServiceRulesTests.LeadsOwnCompany_IsFalse_ForEveryGentryRung
    Scenario Outline: A man of the gentry may take a lord's wages
      When the service rules are asked whether a <rank> leads men of his own
      Then he does not

      Examples:
        | rank      |
        | commoner  |
        | gentleman |
        | esquire   |
        | knight    |

    # test: ServiceRulesTests.LeadsOwnCompany_IsTrue_ForEveryPeerageRank
    Scenario Outline: A peer leads men of his own
      When the service rules are asked whether a <rank> leads men of his own
      Then he does

      Examples:
        | rank  |
        | baron |
        | earl  |
        | duke  |
        | king  |

    # test: ServiceRulesTests.Defaults_AreTheDocumentedNumbers_WhenNothingIsOverridden
    Scenario: The default numbers of service
      Given the default service rules
      Then a soldier deserts after 5 days away
      And the minimum term is 21 days
      And a favour reward comes every 7 days
      And favour is capped at 100

  Rule: A deed is logged and moves the hero's favour with the patron, kept between 0 and 100

    # test: RecordDeedUseCaseTests.Execute_WritesTheDeedIntoTheLog_WhenADeedIsRecorded
    Scenario: The deed is written into the log
      When a hero wins a battle at a lord's side on day 12
      Then the log holds that deed, with its day

    # test: RecordDeedUseCaseTests.Execute_ReturnsTheNewFavourAndStoresIt_WhenTheHeroHadNone
    Scenario: A first deed earns favour
      Given a hero with no favour with a lord
      When the hero wins a battle at his side
      Then the hero has 8 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_AddsToTheFavourAlreadyHeld_WhenTheHeroHadSome
    Scenario: Favour accumulates
      Given a hero with 30 favour with a lord
      When the hero wins a tournament for him
      Then the hero has 36 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_SubtractsFavour_WhenTheDeedIsADesertion
    Scenario: Desertion costs favour
      Given a hero with 60 favour with a lord
      When the hero deserts him
      Then the hero has 35 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_ClampsFavourAtZero_WhenThePenaltyIsLargerThanTheFavourHeld
    Scenario: Favour never goes below zero
      Given a hero with 10 favour with a lord
      When the hero deserts him
      Then the hero has 0 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_LeavesFavourAtZero_WhenThePenaltyEqualsTheFavourHeld
    Scenario: A penalty equal to the favour held leaves zero
      Given a hero with 25 favour with a lord
      When the hero deserts him
      Then the hero has 0 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_ClampsFavourAtZero_WhenTheHeroHadNoneAndEarnsAPenalty
    Scenario: A penalty on a hero with no favour leaves zero
      Given a hero with no favour with a lord
      When the hero is discharged early by him
      Then the hero has 0 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_ClampsFavourAtOneHundred_WhenTheRewardWouldExceedIt
    Scenario: Favour never goes above 100
      Given a hero with 95 favour with a lord
      When the hero wins a battle at his side
      Then the hero has 100 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_ReachesExactlyOneHundred_WhenTheRewardFillsTheLastPoints
    Scenario: A reward that exactly fills the credit reaches 100
      Given a hero with 92 favour with a lord
      When the hero wins a battle at his side
      Then the hero has 100 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_StaysAtOneHundred_WhenFavourIsAlreadyFull
    Scenario: Full favour stays full
      Given a hero with 100 favour with a lord
      When the hero serves a week for him
      Then the hero has 100 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_OnlyMovesFavourWithThePatronWhoSawTheDeed_WhenTheHeroHasSeveralPatrons
    Scenario: Only the patron who saw the deed is affected
      Given a hero with 20 favour with a lord and 20 favour with a bishop
      When the hero wins a battle at the lord's side
      Then the hero has 28 favour with the lord
      And the hero has 20 favour with the bishop

    # test: RecordDeedUseCaseTests.Execute_AcceptsASeeAsPatron_WhenTheChurchSawTheDeed
    Scenario: A see can be a patron
      Given a hero with no favour with the see of York
      When the hero serves an office under the see
      Then the hero has 6 favour with the see

    # test: RecordDeedUseCaseTests.Execute_RaisesFavourByThree_WhenThePeaceWasKept
    Scenario: Keeping the peace earns three favour
      Given a hero with 10 favour with a lord
      When the hero keeps the peace under the lord
      Then the hero has 13 favour with the lord

    # test: RecordDeedUseCaseTests.Execute_RaisesFavourByFive_WhenAnOfferingIsMade
    # test: RecordDeedUseCaseTests.Execute_WritesAnOfferingIntoTheLog_WhenAnOfferingIsRecorded
    Scenario: An offering to a see earns five favour and is logged
      Given a hero with 10 favour with the see of York
      When the hero makes an offering to the see
      Then the hero has 15 favour with the see
      And the offering is in his log of deeds

    # test: RecordDeedUseCaseTests.Execute_ClampsFavourAtOneHundred_WhenAnOfferingWouldExceedIt
    Scenario: An offering cannot lift favour past one hundred
      Given a hero with 98 favour with the see of York
      When the hero makes an offering to the see
      Then the hero has 100 favour with the see

    # test: RecordDeedUseCaseTests.Execute_LogsDeedsOldestFirst_WhenSeveralAreRecorded
    Scenario: Deeds are logged oldest first
      When a hero wins a battle and then loses one
      Then the log lists the victory before the defeat

  Rule: Every change of favour is remembered with its cause and day, and the ledger shows the newest

    # test: RecordDeedUseCaseTests.Execute_RemembersTheChangeWithItsDeed_WhenADeedMovesTheFavour
    Scenario: A deed that moves favour is remembered
      Given a hero with 60 favour with a lord
      When the hero deserts him on day 12
      Then one change of favour is remembered, from 60 to 35, caused by desertion, on day 12

    # test: RecordDeedUseCaseTests.Execute_RemembersEachKindOfDeedAsTheCause
    Scenario Outline: Each kind of deed is remembered as the cause
      Given a hero with 50 favour with a lord
      When the hero does a deed of the kind <deed> in his sight
      Then the change of favour remembered names <deed> as its cause

      Examples:
        | deed           |
        | BattleWon      |
        | BattleLost     |
        | TournamentWon  |
        | WeekOfService  |
        | OfficeServed   |
        | Desertion      |
        | EarlyDischarge |
        | PeaceKept      |
        | Offering       |
        | SkirmishWon    |

    # test: RecordDeedUseCaseTests.Execute_RemembersNothing_WhenTheFavourIsAlreadyFull
    Scenario: A deed that finds the favour full is not remembered
      Given a hero with 100 favour with a lord
      When the hero wins a battle at his side
      Then no change of favour is remembered

    # test: RecordDeedUseCaseTests.Execute_RemembersNothing_WhenAPenaltyFindsTheFavourAtZero
    Scenario: A penalty that finds the favour at zero is not remembered
      Given a hero with no favour with a lord
      When the hero deserts him
      Then no change of favour is remembered

    # test: DubKnightUseCaseTests.Execute_RemembersTheFavourSpentOnTheDubbing
    Scenario: The favour spent on a dubbing is remembered
      Given an esquire with 60 favour with a lord who would dub him
      When the lord dubs him on day 100
      Then one change of favour is remembered, from 60 to 40, caused by knighthood, on day 100

    # test: PetitionOfficeUseCaseTests.Execute_RemembersTheFavourSpentOnTheOffice
    Scenario: The favour spent on an office is remembered
      Given a hero with 100 favour with the crown and a vacant office of justice of the peace in its gift
      When the office is asked and given on day 5
      Then one change of favour is remembered, from 100 to 85, caused by the office, on day 5

    # test: PetitionManorUseCaseTests.Execute_RemembersTheFavourSpentOnTheManor
    Scenario: The favour spent on a manor is remembered
      Given a retainer with 75 favour with his lord, who has a manor to spare
      When the manor is asked and given on day 9
      Then one change of favour is remembered, from 75 to 35, caused by the manor, on day 9

    # test: MakePromiseUseCaseTests.Execute_RemembersTheFavourSpentOnThePromise
    Scenario: The favour spent on a promise of a barony is remembered
      Given a knight with 80 favour with his lord at private war
      When the lord promises him a barony on day 14
      Then one change of favour is remembered, from 80 to 50, caused by the promise, on day 14

    # test: BreakIndentureUseCaseTests.Execute_RemembersTheFavourLost_WhenTheRetainerWalksAway
    Scenario: The favour lost by walking out of an indenture is remembered
      Given the head of a retained house with 60 favour with his lord
      When the house walks away from the indenture on day 21
      Then one change of favour is remembered, from 60 to 0, caused by the indenture broken, on day 21

    # test: BreakIndentureUseCaseTests.Release_EndsTheIndentureAndTakesTheSameFavour_ButWritesItAsAReleaseGranted
    Scenario: A release asked and granted costs the same favour but is written as a release
      Given the head of a retained house with 60 favour with his lord
      When he asks his release in talk and is granted it on day 21
      Then the indenture is ended
      And one change of favour is remembered, from 60 to 0, caused by the release granted, on day 21

    # test: BreakIndentureUseCaseTests.Release_EndsNothing_WhenTheHouseServesNobody
    Scenario: A house that serves nobody has no indenture to be released from
      Given a house that wears nobody's livery
      When it asks a release
      Then nothing ends and nothing is remembered

    # test: BreakIndentureUseCaseTests.Execute_RemembersNothing_WhenTheRetainerWhoWalksAwayHadNoFavour
    Scenario: Walking away with no favour to lose is not remembered
      Given the head of a retained house with no favour with his lord
      When the house walks away from the indenture
      Then no change of favour is remembered

    # test: SuccessionUseCaseTests.Execute_RemembersTheFavourTheHeirInherits_WithEachPatron
    Scenario: The favour an heir inherits is remembered, patron by patron
      Given a dead head of a house with 10 favour with one patron and 1 with another
      When his heir succeeds on day 100
      Then one change of favour is remembered for the heir, from 0 to 5 with the first patron, caused by inheritance
      And none is remembered for the other patron, whose half rounds down to nothing

    # test: FavourBookTests.Move_SetsTheFavourAndRemembersTheChange
    Scenario: Favour set from the console is remembered
      Given a hero with 30 favour with a lord
      When his favour is set to 75 from the console on day 4
      Then the hero has 75 favour with the lord
      And one change of favour is remembered, from 30 to 75, caused by the console, on day 4

    # test: FavourBookTests.Move_RemembersNothing_WhenTheFavourIsSetToTheSameNumber
    Scenario: Favour set to the number it already is is not remembered
      Given a hero with 30 favour with a lord
      When his favour is set to 30
      Then no change of favour is remembered

    # test: FavourBookTests.MoveByDeed_NamesTheDeedAsTheCause
    Scenario: A change caused by a deed names the deed
      Given a hero with no favour with the see of York
      When an offering moves his favour to 5 on day 9
      Then the change remembered names the offering as its cause

    # test: FavourHistoryTests.ChangesOf_ReturnsOnlyThatHerosChanges_NewestFirst
    Scenario: A hero's changes are read newest first, and only his
      Given changes remembered for two heroes on days 1, 2 and 3
      When the first hero's changes are read
      Then they are those of day 3 and day 1, in that order

    # test: FavourHistoryTests.Record_KeepsOnlyTheNewestTwentyChangesOfAHero
    Scenario: Only a hero's newest twenty changes are kept
      Given 25 changes of one hero's favour on days 1 to 25
      Then the changes of days 6 to 25 are kept and the older ones forgotten

    # test: FavourHistoryTests.Record_KeepsAnotherHerosChanges_WhenOneHeroPassesTheBound
    Scenario: One hero's busy days do not push out another's history
      Given one change of another hero's favour
      When 25 changes of the first hero's favour are remembered
      Then the other hero's change is still kept

    # test: FavourHistoryTests.Read_ReproducesTheState_AfterWrite
    Scenario: The history survives a save and a load
      Given a remembered desertion and a remembered office
      When the history is saved and loaded
      Then the same changes are read back

    # test: FavourHistoryTests.Read_StartsEmpty_WhenTheSaveHasNoHistory
    Scenario: A save made before the history began loads with none
      When a save without any history of favour is loaded
      Then no change of favour is remembered

    # test: FavourHistoryTests.Read_SkipsUnreadableLinesAndKeepsTheReadableOnes
    Scenario: An unreadable saved change is skipped
      Given a saved history with lines too short, of no known cause, or a deed with no known kind
      When it is loaded
      Then only the readable changes are kept

    # test: FavourHistorySectionTests.Rows_AreLeftOut_WhenNothingIsRemembered
    Scenario: The Service page shows no history when there is none
      Given no change of the player's favour is remembered
      Then the Service page has no heading "Favour won and spent" and no rows under it

    # test: FavourHistorySectionTests.Rows_OpenWithTheHeading_WhenAChangeIsRemembered
    Scenario: The history opens with its heading
      Given one change of the player's favour is remembered
      Then the history opens with the heading "Favour won and spent"

    # test: FavourHistorySectionTests.Rows_ShowTheNewestEightChanges_NewestFirst
    Scenario: The ledger shows the newest eight changes, newest first
      Given ten changes of the player's favour are remembered
      Then the eight newest are shown, newest first

    # test: FavourHistorySectionTests.Rows_NameTheCauseThePatronTheDayAndTheChange
    Scenario: A row names the cause, the patron, the date and the favour before and after
      Given the player deserted a lord on day 12, his favour falling from 60 to 35
      Then the row is titled "Desertion"
      And its note names the lord and the date and ends "From 60 to 35."
      And its figure is "-25"

    # test: FavourHistorySectionTests.Rows_SignAGainWithAPlus
    Scenario: A gain is shown with a plus
      Given the player won a battle at a lord's side, his favour rising from 0 to 8
      Then the row's figure is "+8"

    # test: FavourHistorySectionTests.Rows_NameADeedInTheWordsOfTheRecentDeeds
    # test: DeedWordsTests.Describe_GivesEachKindOfDeedItsWords
    Scenario: A deed is named in the words of the recent deeds on the Standing page
      Given a change of favour caused by a deed
      Then its row is titled with the same words the Standing page gives that deed among the recent deeds

    # test: FavourHistorySectionTests.Rows_NameEveryOtherCauseInPlainWords
    Scenario Outline: Every other cause is named in plain words
      Given a change of favour caused by <cause>
      Then its row is titled "<words>"

      Examples:
        | cause           | words                                      |
        | Knighthood      | Knighthood at his hand                     |
        | Office          | An office asked and given                  |
        | Manor           | A manor asked and given                    |
        | Promise         | A barony promised                          |
        | IndentureBroken | Your indenture broken                      |
        | ReleaseGranted  | Released from your indenture at your asking |
        | Inheritance     | Inherited from the last head of your house |
        | Console         | Set by console                             |

    # test: FavourHistorySectionTests.Rows_ShowOnlyTheHerosOwnChanges
    Scenario: The ledger shows only the player's own changes
      Given a change of another hero's favour is remembered
      Then the player's history shows nothing

  Rule: The Service page tells the player what his own lord's favour opens for him next, by his degree

    # test: NextRewardWordsTests.For_SpeaksOfAManorAndTheOfficesAndNotOfAPromise_ToABaronOrGreater
    Scenario Outline: A baron or greater hears of a manor and the offices, and nothing of a promise
      Given the player is <rank> and the man of a lord
      When his lord's row reads his favour of <favour>
      Then it reads "<text>"

      Examples:
        | rank  | favour | text                                                                              |
        | baron | 50     | At 60 favour he would grant a manor. Favour also opens the offices in his gift.   |
        | baron | 60     | Would hear a petition for a manor. Favour also opens the offices in his gift.     |
        | earl  | 50     | At 60 favour he would grant a manor. Favour also opens the offices in his gift.   |
        | earl  | 60     | Would hear a petition for a manor. Favour also opens the offices in his gift.     |

    # test: NextRewardWordsTests.For_NamesBothTheManorAndThePromise_ToAKnightAtTheManorsFavour
    Scenario: A knight at the manor's favour hears of both the manor and the promise
      Given the player is a knight and the man of a lord
      When his lord's row reads his favour of 60
      Then it reads "Would hear a petition for a manor, or promise you a barony in his feud."

    # test: NextRewardWordsTests.For_PromisesABaronyInAFeudShouldOneCome_WhenTheLordIsAtNoPrivateWar
    Scenario: A lord at no private war promises a barony in a feud to come
      Given the player is a knight and the man of a lord at no private war
      When his lord's row reads his favour of 50
      Then it reads "Would promise you a barony in a feud, should one come. At 60 he would grant a manor."

    # test: NextRewardWordsTests.For_SpeaksOfThePromiseAndThenTheManor_ToAKnightBelowTheManorsFavour
    Scenario Outline: A knight below the manor's favour hears of the promise first
      Given the player is a knight and the man of a lord
      When his lord's row reads his favour of <favour>
      Then it reads "<text>"

      Examples:
        | favour | text                                                                          |
        | 50     | Would promise you a barony in his feud. At 60 he would grant a manor.         |
        | 49     | At 50 favour he would promise you a barony in his feud, at 60 grant a manor.  |

    # test: NextRewardWordsTests.For_SpeaksOfKnighthood_ToAnEsquire
    Scenario: An esquire hears of knighthood
      Given the player is an esquire and the man of a lord
      When his lord's row reads his favour of 39
      Then it reads "At 40 favour he would dub you after a battle won at his side against another lord's men."
      And once he has won such a battle at 45 favour it reads "Would dub you now: you won a battle at his side against another lord's men."

    # test: NextRewardWordsTests.For_SpeaksOfAManorAndTheOffices_ToARetainedGentleman
    Scenario: A retained gentleman hears of a manor and the offices
      Given the player is a gentleman and the man of a lord
      When his lord's row reads his favour of 20
      Then it reads "At 60 favour he would grant a manor. Favour also opens the offices in his gift."

  Rule: A hero may enlist in a lord's company unless he is of the lord's house, at war with it, a baron, already serving, or the lord keeps no company

    # test: EnlistUseCaseTests.Execute_ReturnsEnlistedAndSavesTheEnlistment_WhenTheHeroJoinsALordsCompany
    Scenario: A hero joins a lord's company
      Given a hero of one house and a lord of another house at peace
      When the hero enlists with the lord on day 15
      Then the hero is enlisted
      And the enlistment starts on day 15 with 0 days served and last attendance on day 15

    # test: EnlistUseCaseTests.Execute_ReturnsEnlisted_WhenTheHeroBelongsToNoHouse
    Scenario: A hero with no house may enlist
      Given a wanderer who belongs to no house
      When he enlists with a lord
      Then he is enlisted

    # test: EnlistUseCaseTests.Execute_ReturnsEnlisted_WhenTheTwoHousesAreAtPeace
    Scenario: Houses that made peace may serve each other
      Given a hero whose house made peace with the lord's house after a war
      When the hero enlists with the lord
      Then the hero is enlisted

    # test: EnlistUseCaseTests.Execute_ReturnsEnlisted_WhenTheHeroIsBelowBaron
    Scenario Outline: Any hero below baron may enlist
      Given a hero who is a <rank>
      When the hero enlists with a lord
      Then the hero is enlisted

      Examples:
        | rank      |
        | commoner  |
        | gentleman |
        | esquire   |
        | knight    |

    # test: EnlistUseCaseTests.Execute_ReturnsTooGreatAndSavesNothing_WhenTheHeroIsABaronOrHigher
    Scenario Outline: A baron or higher leads men of his own
      Given a hero who is a <rank>
      When the hero enlists with a lord
      Then the hero is too great to enlist
      And no enlistment is saved

      Examples:
        | rank  |
        | baron |
        | earl  |
        | duke  |
        | king  |

    # test: EnlistUseCaseTests.Execute_ReturnsAlreadyEnlistedAndKeepsTheFirstEnlistment_WhenTheHeroServesAnotherLord
    Scenario: A soldier cannot serve two lords
      Given a hero enlisted with a lord on day 15
      When the hero enlists with another lord on day 40
      Then the hero is already enlisted
      And the hero still serves the first lord since day 15

    # test: EnlistUseCaseTests.Execute_ReturnsOwnHouseAndSavesNothing_WhenTheLordIsOfTheHerosOwnHouse
    Scenario: A hero does not enlist in his own house
      Given a hero and a lord of the same house
      When the hero enlists with the lord
      Then the lord is of the hero's own house
      And no enlistment is saved

    # test: EnlistUseCaseTests.Execute_ReturnsHostileAndSavesNothing_WhenTheHousesAreAtWarEitherWay
    Scenario Outline: A hero does not enlist with an enemy
      Given the house of the hero and the house of the lord are at war, declared by <declarer>
      When the hero enlists with the lord
      Then the lord is hostile
      And no enlistment is saved

      Examples:
        | declarer      |
        | the hero's house |
        | the lord's house |

    # test: EnlistUseCaseTests.Execute_ReturnsAlreadyEnlisted_BeforeAnyOtherCheck_WhenTheHeroIsEnlistedAndAlsoTooGreat
    Scenario: Being already enlisted is reported first
      Given an enlisted hero who has since become a baron
      When the hero enlists again with the same lord
      Then the hero is already enlisted

    # test: EnlistUseCaseTests.Execute_ReturnsOwnHouse_BeforeTooGreat_WhenABaronOffersToServeHisOwnHouse
    Scenario: A baron offering to serve his own house is told it is his house
      Given a baron who offers to serve a lord of his own house
      When the hero enlists
      Then the lord is of the hero's own house

    # test: EnlistUseCaseTests.Execute_ReturnsHostile_BeforeTooGreat_WhenABaronOffersToServeAnEnemy
    Scenario: A baron offering to serve an enemy is told the lord is hostile
      Given a baron whose house is at war with the lord's house
      When the hero enlists
      Then the lord is hostile

    # test: EnlistUseCaseTests.Execute_ReturnsNoCompanyAndSavesNothing_WhenTheLordKeepsNoCompany
    Scenario: Nobody enlists with a lord who keeps no company
      Given a hero and a lord of another house at peace, and the lord leads no men in the field
      When the hero enlists with the lord
      Then the lord keeps no company
      And no enlistment is saved

    # test: EnlistUseCaseTests.Execute_ReturnsEnlisted_WhenAnotherLordKeepsNoCompany
    Scenario: A lord without company does not close other lords' companies
      Given a lord who keeps no company and another lord who keeps one
      When the hero enlists with the lord who keeps one
      Then the hero is enlisted

    # test: EnlistUseCaseTests.Execute_ReturnsAlreadyEnlisted_BeforeNoCompany_WhenTheHeroServesAnotherLord
    # test: EnlistUseCaseTests.Execute_ReturnsOwnHouse_BeforeNoCompany_WhenTheLordIsOfTheHerosOwnHouse
    # test: EnlistUseCaseTests.Execute_ReturnsHostile_BeforeNoCompany_WhenTheHousesAreAtWar
    # test: EnlistUseCaseTests.Execute_ReturnsTooGreat_BeforeNoCompany_WhenABaronOffersToServeALordWithoutCompany
    Scenario: A missing company is the last reason to refuse
      Given a lord who keeps no company and a hero who is already enlisted, of the lord's house, at war with it, or a baron
      When the hero enlists with the lord
      Then the refusal is already enlisted, own house, hostile or too great, never no company

  Rule: A soldier leaves the company, and leaving before 21 days costs 10 favour

    # test: DischargeUseCaseTests.Execute_ReturnsNotEnlisted_WhenTheHeroServesNobody
    Scenario: A hero who serves nobody cannot be discharged
      Given a hero who serves nobody
      When the hero is discharged
      Then the hero is not enlisted
      And no deed is recorded

    # test: DischargeUseCaseTests.Execute_ReturnsHonourableAndRemovesTheEnlistment_WhenTheMinimumTermIsServedExactly
    Scenario: 21 days is a full term
      Given a soldier who has served 21 days
      When the soldier is discharged
      Then the discharge is honourable
      And the soldier is no longer enlisted

    # test: DischargeUseCaseTests.Execute_CostsNoFavour_WhenTheDischargeIsHonourable
    Scenario: An honourable discharge costs no favour
      Given a soldier who has served 21 days and has 30 favour with his lord
      When the soldier is discharged
      Then the soldier still has 30 favour with his lord
      And no deed is recorded

    # test: DischargeUseCaseTests.Execute_ReturnsHonourable_WhenTheTermIsServedOneDayOver
    Scenario: 22 days is also honourable
      Given a soldier who has served 22 days
      When the soldier is discharged
      Then the discharge is honourable

    # test: DischargeUseCaseTests.Execute_ReturnsEarlyAndRemovesTheEnlistment_WhenTheTermIsOneDayShort
    Scenario: 20 days is an early discharge
      Given a soldier who has served 20 days
      When the soldier is discharged
      Then the discharge is early
      And the soldier is no longer enlisted

    # test: DischargeUseCaseTests.Execute_RecordsAnEarlyDischargeDeedWithTheLordsHouse_WhenTheDischargeIsEarly
    Scenario: An early discharge is recorded against the lord's house
      Given a soldier who has served 5 days
      When the soldier is discharged on day 50
      Then an early discharge deed is recorded with the lord's house on day 50

    # test: DischargeUseCaseTests.Execute_CostsTenFavour_WhenTheDischargeIsEarly
    Scenario: An early discharge costs 10 favour
      Given a soldier who has served 5 days and has 30 favour with his lord
      When the soldier is discharged
      Then the soldier has 20 favour with his lord

    # test: DischargeUseCaseTests.Execute_LeavesFavourAtZero_WhenAnEarlyDischargeComesWithLittleFavour
    Scenario: An early discharge cannot take favour below zero
      Given a soldier who has served 5 days and has 4 favour with his lord
      When the soldier is discharged
      Then the soldier has 0 favour with his lord

    # test: DischargeUseCaseTests.Execute_ReturnsEarly_WhenTheHeroHasServedNoDaysAtAll
    Scenario: Leaving at once is early
      Given a soldier who has served 0 days
      When the soldier is discharged
      Then the discharge is early

    # test: DischargeUseCaseTests.Execute_ReturnsNotEnlisted_WhenTheHeroIsDischargedTwice
    Scenario: A second discharge changes nothing
      Given a soldier who was discharged early on day 50
      When the soldier is discharged again on day 51
      Then the hero is not enlisted
      And only one deed is recorded

    # test: DischargeUseCaseTests.Execute_ReturnsReleasedAndRemovesTheEnlistment_WhenTheTermIsShortAndTheLordKeepsNoCompany
    Scenario: A soldier is released when the lord keeps no company
      Given a soldier who has served 5 days whose lord keeps no company
      When the soldier is discharged
      Then the soldier is released
      And the soldier is no longer enlisted

    # test: DischargeUseCaseTests.Execute_CostsNoFavourAndRecordsNoDeed_WhenTheSoldierIsReleased
    Scenario: A released soldier loses no favour
      Given a soldier who has served 5 days and has 30 favour with his lord, who keeps no company
      When the soldier is discharged
      Then the soldier still has 30 favour with his lord
      And no deed is recorded

    # test: DischargeUseCaseTests.Execute_ReturnsHonourable_WhenTheTermIsServedAndTheLordKeepsNoCompany
    Scenario: A served term is honourable even when the lord keeps no company
      Given a soldier who has served 21 days whose lord keeps no company
      When the soldier is discharged
      Then the discharge is honourable
      And no deed is recorded

    # test: DischargeUseCaseTests.Execute_ReturnsEarlyAndRecordsTheDeed_WhenAnotherLordKeepsNoCompanyButTheSoldiersLordDoes
    Scenario: Leaving a lord who keeps company is still early
      Given a soldier who has served 5 days whose lord keeps company while another lord does not
      When the soldier is discharged
      Then the discharge is early
      And an early discharge deed is recorded

  Rule: A soldier with the lord is paid and counted each day, rewarded every 7th day, and struck off as a deserter after more than 5 days away, unless the lord keeps no company

    # test: ServiceRulesTests.DaysAway_IsNone_WhileTheSoldierIsWithHisLord_HoweverLongSinceTheDayWasCounted
    Scenario: A soldier in the same town as his lord is not called away
      Given an enlisted player in the same town as his lord, just after a load
      When the Service page is shown
      Then it does not say he is away, but "Leave early and he will remember it."

    # test: ServiceRulesTests.DaysAway_IsAtLeastOne_OnceTheSoldierHasLeftHisLord
    # test: ServiceRulesTests.DaysAway_CountsTheWholeDaysSinceTheDayWasLastCounted_WhenHeIsAway
    Scenario: A soldier away from his lord is told how long, in good grammar
      Given an enlisted player who has ridden away from his lord
      When the Service page is shown
      Then it reads "Away 1 day, unpaid: after 5 you are struck off as a deserter." on the first day
      And "Away 3 days, unpaid: after 5 you are struck off as a deserter." three days on

    # test: TickEnlistmentUseCaseTests.Execute_ReturnsNotEnlisted_WhenTheHeroServesNobody
    Scenario: A day passes for a hero who serves nobody
      Given a hero who serves nobody but stands beside a lord
      When a day of service passes
      Then the hero is not enlisted
      And the hero is paid nothing
      And no service is counted

    # test: TickEnlistmentUseCaseTests.Execute_ReturnsServed_WhenTheSoldierIsWithTheLord
    Scenario: A soldier with the lord serves the day
      Given a soldier who is with his lord
      When a day of service passes
      Then the day is served

    # test: TickEnlistmentUseCaseTests.Execute_CountsTheDayAndRecordsTheAttendance_WhenTheSoldierIsServed
    Scenario: A served day is counted and his attendance recorded
      Given a soldier with 3 days served who is with his lord
      When a day of service passes on day 9
      Then he has 4 days served
      And he was last with the lord on day 9
      And his enlistment still began on day 1

    # test: TickEnlistmentUseCaseTests.Execute_AddsADayToTheServiceRollOfTheLordsHouse_WhenTheSoldierIsServed
    Scenario: A served day is added to the lifetime roll of the lord's house
      Given a soldier with 40 lifetime days served to his lord's house who is with his lord
      When a day of service passes
      Then he has 41 lifetime days served to that house

    # test: TickEnlistmentUseCaseTests.Execute_PaysTheDailyWageOfTheRank_WhenTheSoldierIsServed
    Scenario Outline: A served day is paid by rank
      Given a <rank> soldier with 100 gold who is with his lord
      When a day of service passes
      Then he has <gold> gold

      Examples:
        | rank      | gold |
        | commoner  | 115  |
        | gentleman | 130  |
        | esquire   | 150  |
        | knight    | 190  |

    # test: TickEnlistmentUseCaseTests.Execute_PaysNoWageAndCountsNoDay_WhenTheSoldierIsAbsent
    Scenario: An absent soldier is not paid and nothing is counted
      Given a soldier with 3 days served who is away from his lord
      When a day of service passes within the grace period
      Then he is paid nothing
      And no lifetime service is counted
      And his enlistment is unchanged

    # test: TickEnlistmentUseCaseTests.Execute_RewardsNothing_WhenTheSixthDayIsServed
    Scenario: No reward on the 6th day
      Given a soldier with 5 days served who is with his lord
      When a day of service passes
      Then no deed is recorded
      And he has 0 favour with his lord

    # test: TickEnlistmentUseCaseTests.Execute_RewardsAWeekOfService_WhenTheSeventhDayIsServed
    Scenario: A week of service is rewarded on the 7th day
      Given a soldier with 6 days served who is with his lord
      When a day of service passes on day 8
      Then a week of service deed is recorded with his lord's house on day 8
      And he has 4 favour with his lord

    # test: TickEnlistmentUseCaseTests.Execute_RewardsNothing_WhenTheEighthDayIsServed
    Scenario: No reward on the 8th day
      Given a soldier with 7 days served who is with his lord
      When a day of service passes
      Then no deed is recorded

    # test: TickEnlistmentUseCaseTests.Execute_RewardsAWeekOfService_WhenTheFourteenthDayIsServed
    Scenario: The reward comes again on the 14th day
      Given a soldier with 13 days served and 10 favour with his lord who is with his lord
      When a day of service passes
      Then a week of service deed is recorded
      And he has 14 favour with his lord

    # test: TickEnlistmentUseCaseTests.Execute_ReturnsAbsentAndKeepsTheEnlistment_WhenTheSoldierHasBeenAwayExactlyFiveDays
    Scenario: Five days away is still only absence
      Given a soldier last seen with his lord on day 10 who is away
      When a day of service passes on day 15
      Then the soldier is absent
      And he is still enlisted
      And no deed is recorded

    # test: TickEnlistmentUseCaseTests.Execute_ReturnsDesertedAndStrikesTheSoldierOff_WhenTheSoldierHasBeenAwaySixDays
    Scenario: Six days away is desertion
      Given a soldier last seen with his lord on day 10 who is away
      When a day of service passes on day 16
      Then the soldier deserts
      And he is no longer enlisted

    # test: TickEnlistmentUseCaseTests.Execute_RecordsADesertionDeedAndLosesTwentyFiveFavour_WhenTheSoldierDeserts
    Scenario: Desertion costs 25 favour
      Given a soldier with 60 favour with his lord last seen on day 10 who is away
      When a day of service passes on day 16
      Then a desertion deed is recorded with his lord's house on day 16
      And he has 35 favour with his lord

    # test: TickEnlistmentUseCaseTests.Execute_ClampsFavourAtZero_WhenTheSoldierDesertsWithLittleFavour
    Scenario: Desertion cannot take favour below zero
      Given a soldier with 10 favour with his lord last seen on day 10 who is away
      When a day of service passes on day 16
      Then he has 0 favour with his lord

    # test: TickEnlistmentUseCaseTests.Execute_ReturnsNotEnlisted_WhenTheDeserterIsTickedAgain
    Scenario: A deserter is not struck off twice
      Given a soldier who deserted on day 16
      When a day of service passes on day 17
      Then the hero is not enlisted
      And only one deed is recorded

    # test: TickEnlistmentUseCaseTests.Execute_StartsTheAbsenceCountAgain_WhenTheSoldierReturnsToTheLord
    Scenario: Returning to the lord clears the absence
      Given a soldier who was away until day 15, returned on day 16, and is away again
      When a day of service passes on day 21
      Then the soldier is absent and not a deserter

    # test: TickEnlistmentUseCaseTests.Execute_ReturnsAbsent_WhenTheSoldierWasJustEnlistedAndIsNotYetWithTheLord
    Scenario: A soldier just enlisted is not yet a deserter
      Given a soldier enlisted today who is not yet with his lord
      When a day of service passes
      Then the soldier is absent

    # test: TickEnlistmentUseCaseTests.Execute_ReturnsIdle_WhenTheLordKeepsNoCompany
    Scenario: A day passes idle while the lord keeps no company
      Given a soldier whose lord keeps no company
      When a day of service passes
      Then the day is idle

    # test: TickEnlistmentUseCaseTests.Execute_MovesTheLastAttendedDayToToday_WhenTheDayIsIdle
    Scenario: An idle day moves the last attendance to today
      Given a soldier with 3 days served last seen with his lord on day 1, whose lord keeps no company
      When a day of service passes on day 9
      Then he was last with the lord on day 9
      And he still has 3 days served

    # test: TickEnlistmentUseCaseTests.Execute_PaysNoWageAndPutsNoDayOnTheRoll_WhenTheDayIsIdle
    Scenario: An idle day is not paid and not counted
      Given a soldier with 100 gold and 40 lifetime days served to his lord's house, whose lord keeps no company
      When a day of service passes
      Then he still has 100 gold
      And he still has 40 lifetime days served to that house

    # test: TickEnlistmentUseCaseTests.Execute_RecordsNoDeed_WhenTheSeventhDayFallsIdle
    Scenario: An idle day earns no week of service
      Given a soldier with 6 days served whose lord keeps no company
      When a day of service passes
      Then no deed is recorded
      And he still has 6 days served

    # test: TickEnlistmentUseCaseTests.Execute_NeverStrikesTheSoldierOff_WhenTheLordKeepsNoCompanyForMonths
    Scenario: A soldier never deserts while the lord keeps no company
      Given a soldier who is away from his lord, whose lord keeps no company for 120 days
      When a day of service passes each day
      Then every day is idle
      And he is still enlisted
      And no deed is recorded

    # test: TickEnlistmentUseCaseTests.Execute_StartsTheAbsenceCountFromTheLastIdleDay_WhenTheLordKeepsCompanyAgain
    Scenario: The desertion clock starts from the last idle day
      Given a soldier who is away, whose lord kept no company until day 50 and keeps it again
      When a day of service passes on day 55
      Then the soldier is absent
      When a day of service passes on day 56
      Then the soldier deserts

    # test: TickEnlistmentUseCaseTests.Execute_ServesTheDay_WhenTheLordKeepsCompanyAgainAndTheSoldierIsWithHim
    Scenario: Service resumes when the lord keeps company again
      Given a soldier with 3 days served who is with his lord, whose lord kept no company a day ago
      When a day of service passes
      Then the day is served
      And he has 4 days served

  Rule: Only a knight or greater makes a knight

    # test: DubKnightUseCaseTests.Execute_RefusesWithLordNotAKnight_WhenTheLordsHouseIsBelowAKnights
    Scenario: An esquire's house cannot dub
      Given an esquire with the favour and the battle a dubbing asks, and a lord whose house is an esquire's
      When he asks the lord to dub him
      Then he is refused because the lord is no knight
      And he is still an esquire

    # test: DubKnightUseCaseTests.Execute_SpendsNoFavour_WhenTheLordIsNoKnight
    Scenario: A dubbing refused for the lord's degree costs no favour
      Given an esquire with the favour and the battle a dubbing asks, and a lord whose house is an esquire's
      When he asks the lord to dub him
      Then his favour with the lord is unchanged

    # test: DubKnightUseCaseTests.Execute_Dubs_WhenTheLordsHouseIsAKnightsOrGreater
    Scenario Outline: A knight or greater dubs
      Given an esquire with the favour and the battle a dubbing asks, and a lord whose house is a <degree>'s
      When he asks the lord to dub him
      Then he is dubbed a knight

      Examples:
        | degree |
        | knight |
        | baron  |

    # test: DubKnightUseCaseTests.Refusal_IsNotAnEsquire_BeforeLordNotAKnight
    Scenario: A man who is no esquire is told so first
      Given a gentleman and a lord whose house is an esquire's
      When the dubbing is weighed
      Then the refusal is that he is not an esquire

    # test: DubKnightUseCaseTests.Refusal_IsLordNotAKnight_BeforeFavourTooLow
    Scenario: The lord's degree is weighed before the favour
      Given an esquire with too little favour and a lord whose house is an esquire's
      When the dubbing is weighed
      Then the refusal is that the lord is no knight

    # test: DubKnightUseCaseTests.MakesKnights_IsTrueOnlyForAKnightsHouseOrGreater
    Scenario Outline: A lord offers to dub only when his house can make a knight
      Given a lord whose house is a <degree>'s
      Then he <offers> a dubbing in talk and after a victory

      Examples:
        | degree  | offers         |
        | esquire | does not offer |
        | knight  | offers         |

  Rule: A baron whose house holds no title any more is a knight again

    # test: LapseBaronyUseCaseTests.Execute_MakesABaronAKnightAgain_WhenHisHouseHoldsNoTitle
    Scenario: A barony lapses with the title
      Given a baron whose house holds no title
      When the baronies are looked over
      Then he is a knight

    # test: LapseBaronyUseCaseTests.Execute_LeavesABaron_WhileHisHouseHoldsATitle
    Scenario: A baron whose house holds a title stays a baron
      Given a baron whose house holds a barony
      When the baronies are looked over
      Then he is still a baron

    # test: LapseBaronyUseCaseTests.Execute_LeavesTheLowerRungsAlone_WhenTheHouseHoldsNoTitle
    Scenario Outline: The lower rungs need no title
      Given a <rank> whose house holds no title
      When the baronies are looked over
      Then he is still a <rank>

      Examples:
        | rank      |
        | commoner  |
        | gentleman |
        | esquire   |
        | knight    |

    # test: LapseBaronyUseCaseTests.Execute_LowersARankAboveBaronToo_WhenTheHouseHoldsNoTitle
    Scenario: A rank above baron lapses the same way
      Given a hero placed above a baron whose house holds no title
      When the baronies are looked over
      Then he is a knight

    # test: LapseBaronyUseCaseTests.Execute_LeavesABaronOfNoHouseAsHeIs
    Scenario: A baron of no house is left as he is
      Given a baron who belongs to no house
      When the baronies are looked over
      Then he is still a baron

    # test: LapseBaronyUseCaseTests.Execute_ProclaimsNothing_WhenABaronyLapses
    Scenario: A lapsed barony is not proclaimed
      Given a baron whose house holds no title
      When the baronies are looked over
      Then nothing is proclaimed

    # test: LapseBaronyUseCaseTests.Execute_MakesTheHouseReadAsAKnights_OnceItsBaronyHasLapsed
    Scenario: The house reads as a knight's again
      Given a house whose head is a baron and which holds no title
      When the baronies are looked over
      Then the house is a knight's house

    # test: LapseBaronyUseCaseTests.Execute_LeavesTheBaronAKeptPromiseJustMade_BecauseTheBaronyCameWithItsTitle
    Scenario: A baron made by a kept promise is not undone
      Given a knight raised to baron by a kept promise, whose house was given the barony with it
      When the baronies are looked over
      Then he is still a baron

  Rule: A soldier held prisoner is neither paid nor counted absent

    # test: TickEnlistmentUseCaseTests.Execute_ReturnsIdle_WhenTheSoldierIsHeldAPrisoner
    Scenario: A day in captivity is an idle day
      Given a soldier who is held a prisoner
      When a day of service passes
      Then the day is idle

    # test: TickEnlistmentUseCaseTests.Execute_PaysNoWageAndCountsNoDay_WhileTheSoldierIsHeld
    Scenario: A held soldier draws no wage and serves no day
      Given a soldier who is held a prisoner
      When a day of service passes
      Then he is paid nothing and his days served are unchanged

    # test: TickEnlistmentUseCaseTests.Execute_RecordsNoDesertion_HoweverLongTheSoldierIsHeld
    Scenario: A held soldier is never struck off as a deserter
      Given a soldier who has been held a prisoner far longer than the days a soldier may be away
      When a day of service passes
      Then no desertion is recorded and he is still enlisted

    # test: TickEnlistmentUseCaseTests.Execute_StartsTheAbsenceCountFromTheLastDayHeld_WhenTheSoldierIsFreeAgain
    Scenario: The days away are counted from his release
      Given a soldier freed after a long captivity who has not yet rejoined his lord
      When a day of service passes
      Then he is absent, not a deserter

  Rule: A company lets a soldier go without blame when the lord is dead, of another realm, or at war with him, or when the soldier rises to lead men of his own

    # test: EnlistmentReleaseTests.Of_IsNull_WhileTheLordLivesAndTheHousesAreAtPeaceInOneRealm
    Scenario: A soldier of a living lord of his own realm stays enlisted
      Given a soldier and his lord, both of one realm and at peace, the lord alive
      Then the company has no reason to let him go

    # test: EnlistmentReleaseTests.Of_IsNull_WhenNeitherHouseIsOfARealm
    Scenario: Two houses of no realm are of one mind
      Given a soldier and his lord, neither of any realm
      Then the company has no reason to let him go

    # test: EnlistmentReleaseTests.Of_IsLordDied_WhenTheLordIsDead
    Scenario: The lord is dead
      Given a soldier whose lord has died
      Then he is let go because the lord died

    # test: EnlistmentReleaseTests.Of_IsAtWarWithLord_WhenTheTwoHousesAreHostile
    Scenario: The two houses are at war
      Given a soldier whose house is at war with his lord's
      Then he is let go because he is at war with his lord

    # test: EnlistmentReleaseTests.Of_IsLordOfAnotherRealm_WhenTheLordsHouseHasGoneOverToAnotherRealm
    Scenario: The lord has gone over to another realm
      Given a soldier whose lord's house has joined another realm
      Then he is let go because his lord is of another realm

    # test: EnlistmentReleaseTests.Of_IsLordOfAnotherRealm_WhenTheSoldiersHouseHasLeftTheLordsRealm
    Scenario: The soldier's house has left the lord's realm
      Given a soldier whose own house has left the realm of his lord
      Then he is let go because his lord is of another realm

    # test: EnlistmentReleaseTests.Of_IsNull_WhenTheSoldierServesHisLordsRealmForPay
    Scenario: A soldier taken into his lord's realm for pay is held by the company
      Given a soldier of no realm of his own, serving his lord's realm for pay
      Then the company still holds him

    # test: EnlistmentReleaseTests.Of_IsLordOfAnotherRealm_WhenTheSoldierNowServesAnotherRealmForPay
    Scenario: A soldier who now serves another realm for pay is let go
      Given a soldier who serves for pay a realm that is not his lord's
      Then he is let go because his lord is of another realm

    # test: EnlistmentReleaseTests.Of_IsAtWarWithLord_BeforeLordOfAnotherRealm
    Scenario: War is the reason given before the realm
      Given a soldier whose lord is of another realm and at war with his house
      Then he is let go because he is at war with his lord

    # test: EnlistmentReleaseTests.Of_IsLordDied_BeforeAnyOtherReason
    Scenario: The lord's death is the reason given before any other
      Given a soldier whose dead lord's house is of another realm and at war with his own
      Then he is let go because the lord died

    # test: EnlistmentReleaseTests.Of_IsNull_WhenTheSoldierIsOfNoHouse
    Scenario: A soldier of no house is judged only by whether his lord lives
      Given a soldier of no house whose lord is alive
      Then the company has no reason to let him go

    # test: TickEnlistmentUseCaseTests.Execute_EndsTheEnlistmentWithoutBlame_WhenTheCompanyCanHoldTheSoldierNoLonger
    Scenario Outline: A release ends the enlistment and records no desertion
      Given a soldier whose <reason>
      When a day of service passes
      Then the day is reported as a release for that reason
      And he is enlisted no longer and no deed is recorded against him

      Examples:
        | reason                                 |
        | lord has died                          |
        | house is at war with his lord's        |
        | lord's house has joined another realm  |
        | own rise has made him a baron          |

    # test: TickEnlistmentUseCaseTests.Execute_PaysNoWageForTheDay_WhenTheSoldierIsReleased
    Scenario: The day of the release is not paid
      Given a soldier who is with a lord whose house has joined another realm
      When a day of service passes
      Then he is paid nothing for the day

    # test: TickEnlistmentUseCaseTests.Execute_ReleasesTheSoldierRatherThanStrikingHimOff_WhenTheLordIsDeadAndTheSoldierLongAway
    Scenario: A soldier long away from a dead lord is released, not struck off
      Given a soldier away for more days than a soldier may be, whose lord has died
      When a day of service passes
      Then he is released because the lord died and no desertion is recorded

    # test: EnlistmentReleaseTests.Of_IsLeadsOwnCompany_WhenTheSoldierHasRisenToADegreeThatCouldNotEnlist
    Scenario Outline: A soldier who rises to a degree that could not enlist is let go
      Given a soldier who has become a <rank> since he enlisted
      Then he is let go because he leads men of his own

      Examples:
        | rank  |
        | baron |
        | earl  |
        | duke  |
        | king  |

    # test: EnlistmentReleaseTests.Of_IsNull_WhenTheSoldierHasRisenButCouldStillEnlist
    Scenario Outline: A soldier who rises to a degree that could still enlist stays in the company
      Given a soldier who has become a <rank> since he enlisted
      Then the company has no reason to let him go

      Examples:
        | rank      |
        | gentleman |
        | esquire   |
        | knight    |

    # test: EnlistmentReleaseTests.Of_IsLeadsOwnCompany_ForExactlyTheDegreesEnlistingRefusesAsTooGreat
    Scenario: The degrees let go are exactly the degrees refused a place
      Given a soldier of each degree in turn
      Then he is let go as one who leads men of his own exactly when enlisting would refuse him as too great

    # test: EnlistmentReleaseTests.Of_IsLeadsOwnCompany_BeforeWarOrRealm
    Scenario: His own rise is the reason given before war or the realm
      Given a soldier become a baron whose lord is of another realm and at war with his house
      Then he is let go because he leads men of his own

    # test: ServiceRulesTests.KeepsRealmOnRelease_IsTrue_ForASoldierReleasedBecauseHeLeadsMenOfHisOwn
    Scenario: A soldier released because he has risen stays in the realm he served
      Given a soldier taken into his lord's realm for pay, who has become a baron holding a seat there
      When the company lets him go because he leads men of his own
      Then he stays in that realm, sworn to it instead of hired

    # test: ServiceRulesTests.KeepsRealmOnRelease_IsFalse_ForEveryOtherEndOfService
    Scenario Outline: Every other end of service lets go of the realm with the wages
      Given a soldier taken into his lord's realm for pay
      When his service ends because <reason>
      Then he leaves that realm as he came into it

      Examples:
        | reason                                 |
        | his lord died                          |
        | his house is at war with his lord's    |
        | his lord is of another realm           |
        | he was struck off as a deserter        |

    # test: ServiceAffairsTests.Release_SaysHeRemainsSwornToTheRealm_WhenHeIsReleasedForLeadingMenOfHisOwn
    Scenario: The tiding of a release for his rise says he remains sworn to the realm
      Given a soldier of "neville" who has become a baron
      When the company lets him go
      Then he is told "You lead men of your own now. You are released from neville's company, and remain sworn to the realm."

    # test: ServiceAffairsTests.Release_SaysNothingOfTheRealm_WhenTheLordOfTheCompanyIsDead
    Scenario: The tiding of any other release says nothing of the realm
      Given a soldier of "neville", whose lord has died
      When the company lets him go
      Then he is told "The lord you soldiered for is dead. You are released from neville's company."

    # test: EnlistmentReleaseTests.Of_IsLordDied_BeforeLeadsOwnCompany
    Scenario: The lord's death is the reason given before the soldier's rise
      Given a soldier become a baron whose lord has died
      Then he is let go because the lord died

    # test: TickEnlistmentRiseTests.Execute_ReleasesTheSoldierRatherThanStrikingHimOff_WhenHeBecameABaronWhileLongAway
    Scenario: A soldier who became a baron while long away is released, not struck off
      Given a soldier with 60 favour, away for more days than a soldier may be, who has become a baron
      When a day of service passes
      Then he is released because he leads men of his own
      And no desertion is recorded and his favour is still 60

    # test: TickEnlistmentRiseTests.Execute_RecordsNoDesertionOnAnyLaterDay_OnceTheSoldierHasBecomeABaron
    Scenario: No desertion is ever recorded after the rise
      Given a soldier with 60 favour who is away from his lord and becomes a baron
      When every day of the next five weeks passes without him returning
      Then no desertion is recorded and his favour is still 60

    # test: TickEnlistmentRiseTests.Execute_PaysNoWage_OnTheDayASoldierWithHisLordIsReleasedAsABaron
    Scenario: A baron draws no soldier's wage on the day he is released
      Given a soldier who is with his lord and has become a baron
      When a day of service passes
      Then he is paid nothing and no day is added to the service roll
