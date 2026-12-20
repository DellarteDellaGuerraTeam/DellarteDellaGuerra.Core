# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `Bannerlord.Affinities.Tests` (src/submodules/Affinities), and are not run by a Gherkin runner.
Feature: Saved state, concluding a feud and the module wiring
  Everything the Affinities module remembers is written into the campaign save as lines of text and
  read back when the save is loaded. A private war that ends judges the lords who fought it and
  settles the promises made on it. The module is wired together in one place, and every part of
  it can be put together without a running game.

  Rule: Saved state is written as lines of text and reads back unchanged

    # test: SaveLineTests.Read_ReturnsTheTextFields_AfterWrite
    Scenario: A written line reads back as its fields
      Given the fields "hero_1" and "Sir Robert"
      When they are written as a line and the line is read
      Then the same two fields come back

    # test: SaveLineTests.Write_LeavesAnEmptyField_ForNull
    Scenario: A missing value is written as an empty field
      Given a line with a missing value between two others
      When the line is written and read
      Then the missing value is an empty field that reads back as nothing
      And its neighbours are unchanged

    # test: SaveLineTests.Flag_RoundTripsBothValues
    Scenario: Yes and no survive the save
      Given a yes and a no
      When they are written and read
      Then the yes is still yes and the no is still no

    # test: SaveLineTests.Whole_RoundTripsAnInt
    Scenario Outline: Whole numbers survive the save
      Given the whole number <number>
      When it is written and read
      Then the same number comes back

      Examples:
        | number     |
        | 0          |
        | 42         |
        | -7         |
        | 2147483647 |

    # test: SaveLineTests.Number_RoundTripsAFloat
    Scenario Outline: Days survive the save exactly
      Given the day <day>
      When it is written and read
      Then the same day comes back

      Examples:
        | day     |
        | 0       |
        | 1234.5  |
        | -0.25   |
        | 0.1     |

    # test: SaveLineTests.Number_SurvivesAFrenchCulture_WhenWritingAndReading
    Scenario: A day is saved the same way on a French computer
      Given a computer set to French, which writes a decimal comma
      When the day 1234.5 is written and read
      Then the saved text uses a decimal point
      And the same day comes back

    # test: SaveLineTests.Number_ReturnsNull_ForAnEmptyField
    Scenario: An empty field is no day at all
      Given an empty field
      When it is read as a day
      Then there is no day

    # test: SaveLineTests.Number_ReturnsNull_ForGarbage
    Scenario: Text that is not a day is no day at all
      Given the text "abc"
      When it is read as a day
      Then there is no day

    # test: SaveLineTests.Enum_RoundTripsAnEnumValue
    Scenario: A degree survives the save
      Given the degree of knight
      When it is written and read
      Then it is still a knight

    # test: SaveLineTests.Enum_ReturnsNull_ForAnUnknownOrOutOfRangeName
    Scenario Outline: A degree that does not exist reads as nothing
      Given the saved degree "<name>"
      When it is read as a degree
      Then there is no degree

      Examples:
        | name    |
        | Emperor |
        |         |
        | 99      |
        | -1      |

    # test: SaveLineTests.Whole_ReturnsZero_ForGarbage
    Scenario Outline: Text that is not a whole number reads as zero
      Given the saved number "<text>"
      When it is read as a whole number
      Then it reads as zero

      Examples:
        | text        |
        |             |
        | garbage     |
        | 12.5        |
        | 99999999999 |

    # test: SavedStateKeyTests.Key_IsUniqueAcrossEveryRegistry
    Scenario: Every register is saved under a key of its own
      Given the standings, deeds, favour, service, enlistments, indentures, good lordship, see treasuries, manors, offices and promises
      When their save keys are listed
      Then no key is empty
      And no two registers share a key

    # test: StandingRegistryTests.Find_ReturnsNull_ForAnUnknownHero
    Scenario: A hero not on the ladder has no standing
      Given a hero who was never placed on the ladder
      When his standing is looked up
      Then there is none

    # test: StandingRegistryTests.Save_ReplacesTheStandingOfTheSameHero
    Scenario: A new standing replaces the old one
      Given a hero standing as a gentleman
      When he is saved as a knight
      Then he stands as a knight
      And there is still only one standing for him

    # test: StandingRegistryTests.Remove_ForgetsTheHero
    Scenario: A hero taken off the ladder is forgotten
      Given a hero on the ladder
      When he is removed
      Then he has no standing and the ladder is empty

    # test: StandingRegistryTests.Read_ReproducesTheState_AfterWrite
    Scenario: The ladder reads back as it was written
      Given a knight fined until a day and an esquire who was never fined
      When the ladder is saved and loaded into a fresh game
      Then both stand as before
      And the esquire still has no fine

    # test: StandingRegistryTests.Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with an empty ladder
      Given a ladder with a knight on it
      When an empty save is loaded
      Then nobody is on the ladder

    # test: StandingRegistryTests.Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged standing line is skipped without losing its neighbours
      Given a save with a truncated line, a blank line and a line naming a degree that does not exist among two good ones
      When the ladder is loaded
      Then only the two good standings are on the ladder

    # test: DeedLogTests.DeedsOf_ReturnsOnlyThatHeroesDeeds_InTheOrderTheyWereRecorded
    Scenario: A hero is remembered by his own deeds in order
      Given deeds recorded for two heroes
      When the deeds of one hero are asked for
      Then only his deeds come back, oldest first

    # test: DeedLogTests.DeedsOf_ReturnsNothing_ForAnUnknownHero
    Scenario: A hero who did nothing has no deeds
      Given an empty deed log
      When the deeds of a stranger are asked for
      Then there are none

    # test: DeedLogTests.Record_ForgetsADeedOlderThanTheDaysRemembered_WhenANewOneIsRecorded
    Scenario: A deed more than thirty days old is forgotten when a new one is recorded
      Given a deed of day 10
      When a deed of day 40 and a half is recorded
      Then the old deed has been forgotten and the new one is kept

    # test: DeedLogTests.Record_KeepsADeedExactlyAsOldAsTheDaysRemembered
    Scenario: A deed exactly thirty days old is still remembered
      Given a deed of day 10
      When a deed of day 40 is recorded
      Then the old deed is still remembered

    # test: DeedLogTests.Record_KeepsEveryDeedOfTheDaysRemembered_HoweverManyOthersFollow
    Scenario: A busy month pushes no deed out
      Given a battle won on day 0
      When two hundred deeds of others are recorded over the next twenty days
      Then the battle is still remembered, and so are all two hundred

    # test: DeedLogTests.DaysRemembered_IsTheDubbingWindow_WhenItIsTheLongerOfTheTwo
    Scenario: A deed is remembered for the dubbing window when that is the longer
      Given rules by which a battle counts toward a dubbing for 45 days and a see notices an offering every 7
      Then a deed is remembered for 45 days

    # test: DeedLogTests.DaysRemembered_IsTheOfferingInterval_WhenItIsTheLongerOfTheTwo
    Scenario: A deed is remembered for the offering interval when that is the longer
      Given rules by which a battle counts toward a dubbing for 30 days and a see notices an offering every 60
      Then a deed is remembered for 60 days

    # test: DeedLogTests.Record_KeepsADeedForTheDaysTheRulesLookBack_WhenTheyLookBackFurther
    Scenario: The log follows the rules when they look back further
      Given rules by which a battle counts toward a dubbing for 45 days, and a deed of day 10
      When another deed is recorded on day 50
      Then the deed of day 10 is still remembered

    # test: DeedLogTests.Read_ReproducesTheState_AfterWrite
    Scenario: The deeds read back as they were written
      Given a tournament won for a house and a desertion from a see
      When the log is saved and loaded into a fresh game
      Then both deeds are remembered as before

    # test: DeedLogTests.Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with no deeds
      Given a log holding a deed
      When an empty save is loaded
      Then no deed is remembered

    # test: DeedLogTests.Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged deed line is skipped without losing its neighbours
      Given a save with a truncated line, a stray word and a deed of an unknown kind among two good deeds
      When the log is loaded
      Then only the two good deeds are remembered

    # test: DeedLogTests.Read_TakesDayZero_WhenTheDayIsNotANumber
    Scenario: A deed whose day is unreadable is dated to the beginning
      Given a deed line whose day is not a number
      When the log is loaded
      Then the deed is remembered on day zero

    # test: TallyLedgerTests.FavourLedger_ReturnsZero_ForAPairNeverSet
    Scenario: A hero has no favour with a patron he never dealt with
      Given a hero and a patron with no history
      When his favour is asked for
      Then it is zero
      And he has no patrons

    # test: TallyLedgerTests.FavourLedger_KeepsFavourPerPatron
    Scenario: Favour is kept separately for each patron
      Given a hero with favour 10 with one patron and -4 with another
      When his favour is asked for
      Then each patron has his own figure
      And both patrons are listed for the hero

    # test: TallyLedgerTests.FavourLedger_Read_ReproducesTheState_AfterWrite
    Scenario: Favour reads back as it was written
      Given a hero with favour 10 with one patron and -4 with another
      When the ledger is saved and loaded into a fresh game
      Then the favour with each patron is as before

    # test: TallyLedgerTests.FavourLedger_Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with no favour
      Given a hero with favour with a patron
      When an empty save is loaded
      Then he has no favour and no patrons

    # test: TallyLedgerTests.FavourLedger_Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged favour line is skipped without losing its neighbours
      Given a save with a truncated line and a stray word between good lines
      When the ledger is loaded
      Then the good favours are present and the damaged one is zero

    # test: TallyLedgerTests.ServiceRoll_CountsOneDayPerCall_ForEachHouse
    Scenario: Each day of service is counted for the house served
      Given a hero who soldiers two days for one house and one day for another
      When the service roll is read
      Then the days are counted per house
      And a stranger has served no days

    # test: TallyLedgerTests.ServiceRoll_TotalsTheDaysOfAHeroOverEveryHouse
    Scenario: The days of a hero are totalled over every house he served
      Given a hero who soldiers two days for one house and one day for another, and a fellow who soldiers one day
      When the service roll is asked for each man's days in all
      Then the hero has served three days, the fellow one, and a stranger none

    # test: TallyLedgerTests.ServiceRoll_Read_KeepsTheTotalOfAHero_AfterWrite
    Scenario: A hero's days in all read back as they were written
      Given a hero who soldiered a day for each of two houses
      When the roll is saved and loaded into a fresh game
      Then he has still served two days in all

    # test: TallyLedgerTests.ServiceRoll_Read_ReproducesTheState_AfterWrite
    Scenario: Days of service read back as they were written
      Given a hero who soldiered two days for a house
      When the roll is saved and loaded into a fresh game
      Then he has still served two days

    # test: TallyLedgerTests.ServiceRoll_Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with no service
      Given a hero who soldiered a day for a house
      When an empty save is loaded
      Then he has served no days

    # test: TallyLedgerTests.ServiceRoll_Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged service line is skipped without losing its neighbours
      Given a save with a truncated line between two good ones
      When the roll is loaded
      Then both good lines are present

    # test: TallyLedgerTests.GoodLordshipLedger_ReturnsNull_ForALordNeverJudged
    Scenario: A lord never judged has no recorded name for good lordship
      Given a lord who was never judged
      When his good lordship is looked up
      Then nothing is recorded

    # test: TallyLedgerTests.GoodLordshipLedger_KeepsTheLatestScore
    Scenario: The latest score is the one kept
      Given a lord whose good lordship was set to 30
      When it is set to 45
      Then it is 45

    # test: TallyLedgerTests.GoodLordshipLedger_Read_ReproducesTheState_AfterWrite
    Scenario: Good lordship reads back as it was written
      Given one lord at 0 and another at 100
      When the ledger is saved and loaded into a fresh game
      Then both scores are as before

    # test: TallyLedgerTests.GoodLordshipLedger_Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with no judged lords
      Given a lord with a recorded score
      When an empty save is loaded
      Then nothing is recorded for him

    # test: TallyLedgerTests.GoodLordshipLedger_Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged lordship line is skipped without losing its neighbours
      Given a save with a lonely word between two good lines
      When the ledger is loaded
      Then both good scores are present
      And nothing is recorded for the lonely word

    # test: TallyLedgerTests.SeeTreasury_StartsEmpty_AndAddsEachDeposit
    Scenario: A see's treasury grows with each offering
      Given a see with an empty treasury
      When 100 and then 250 gold are deposited
      Then the see holds 350 gold
      And another see holds nothing

    # test: TallyLedgerTests.SeeTreasury_Read_ReproducesTheState_AfterWrite
    Scenario: Treasuries read back as they were written
      Given a see holding 350 gold and another holding 5
      When the treasuries are saved and loaded into a fresh game
      Then each holds what it did

    # test: TallyLedgerTests.SeeTreasury_Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with empty treasuries
      Given a see holding gold
      When an empty save is loaded
      Then it holds nothing

    # test: TallyLedgerTests.SeeTreasury_Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged treasury line is skipped without losing its neighbours
      Given a save with a blank line between two good ones
      When the treasuries are loaded
      Then both sees hold their gold

    # test: EnlistmentRegistryTests.Find_ReturnsNull_ForAHeroWhoIsNotSoldiering
    Scenario: A hero who is not soldiering has no enlistment
      Given a hero in no lord's company
      When his enlistment is looked up
      Then there is none

    # test: EnlistmentRegistryTests.Save_ReplacesTheEnlistmentOfTheSameHero
    Scenario: A new enlistment replaces the old one
      Given a soldier with no days served
      When his enlistment is saved again with four days served
      Then he has four days served

    # test: EnlistmentRegistryTests.Remove_DischargesTheHero
    Scenario: A discharged soldier is forgotten
      Given a soldier in a lord's company
      When he is discharged
      Then he has no enlistment

    # test: EnlistmentRegistryTests.Remove_DoesNothing_ForAnUnknownHero
    Scenario: Discharging a man who never enlisted changes nothing
      Given a roll of soldiers with nobody on it
      When a stranger is discharged
      Then the roll is still empty

    # test: EnlistmentRegistryTests.Read_ReproducesTheState_AfterWrite
    Scenario: Enlistments read back as they were written
      Given two soldiers in two lords' companies
      When the roll is saved and loaded into a fresh game
      Then each soldier is enlisted exactly as before

    # test: EnlistmentRegistryTests.Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with no soldiers
      Given a soldier in a lord's company
      When an empty save is loaded
      Then nobody is soldiering

    # test: EnlistmentRegistryTests.Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged enlistment line is skipped without losing its neighbours
      Given a save with a truncated line and a stray word among good lines
      When the roll is loaded
      Then the good soldiers are enlisted
      And the damaged one is not

    # test: IndentureRegistryTests.FindByRetainer_ReturnsNull_ForAHouseWithNoLord
    Scenario: A house with no lord has no indenture
      Given a house that serves nobody
      When its indenture is looked up
      Then there is none

    # test: IndentureRegistryTests.Save_ReplacesTheIndentureOfTheSameRetainer_BecauseAHouseServesOneLord
    Scenario: A house serves one lord at a time
      Given a house indentured to one lord
      When it is indentured to another
      Then it serves the second lord only
      And there is one indenture in force

    # test: IndentureRegistryTests.GetByLord_ReturnsOnlyTheRetainersOfThatLord
    Scenario: A lord's retainers are those indentured to him
      Given two houses indentured to one lord and a third to another
      When the first lord's retainers are asked for
      Then he has the two houses
      And a lord with nobody has none

    # test: IndentureRegistryTests.Remove_EndsTheIndenture
    Scenario: A broken indenture is forgotten
      Given two houses indentured to a lord
      When one indenture is ended
      Then that house serves nobody
      And the other still serves the lord

    # test: IndentureRegistryTests.Read_ReproducesTheState_AfterWrite
    Scenario: Indentures read back as they were written
      Given two houses indentured with their fees and sealing days
      When the indentures are saved and loaded into a fresh game
      Then both are in force as before

    # test: IndentureRegistryTests.Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with no indentures
      Given a house indentured to a lord
      When an empty save is loaded
      Then no indenture is in force

    # test: IndentureRegistryTests.Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged indenture line is skipped without losing its neighbours
      Given a save with a truncated line and a stray word among good lines
      When the indentures are loaded
      Then only the good indentures are in force

    # test: ManorRegistryTests.Find_ReturnsNull_ForAnUnknownManor
    Scenario: A manor that does not exist cannot be found
      Given a realm with no such manor
      When it is looked up
      Then there is none

    # test: ManorRegistryTests.InVillage_ReturnsTheManorsOfThatVillage_InTheOrderTheyWereFirstSaved
    Scenario: A village's manors are listed in the order they were laid out
      Given the demesne and a farm in one village and a grange in another
      When the manors of the first village are asked for
      Then the demesne and the farm come back in that order
      And a village with no manors has none

    # test: ManorRegistryTests.Save_ReplacesAManorWithoutIndexingItTwice
    Scenario: A manor that changes hands stays in its village once
      Given a manor held by one house
      When it is saved as held by another
      Then the village lists it once, held by the new house

    # test: ManorRegistryTests.HeldBy_ReturnsTheManorsOfThatHolder_AcrossVillages
    Scenario: A house's manors are found across every village
      Given a house holding manors in two villages, another house holding one, and a church manor
      When the manors held by the first house are asked for
      Then only its own manors come back
      And a house holding nothing has none

    # test: ManorRegistryTests.Read_ReproducesTheState_AfterWrite_IncludingEveryOptionalField
    Scenario: Manors read back as they were written, church land and wardships included
      Given a held demesne and a church manor in wardship with a guardian, a quarrel day and a levy day
      When the manors are saved and loaded into a fresh game
      Then both manors are exactly as before
      And the demesne still has no guardian, quarrel or levy day
      And the church manor still has no holder

    # test: ManorRegistryTests.Read_RebuildsTheVillageIndex
    Scenario: Loading a save rebuilds the lists by village and by holder
      Given two manors in one village held by one house
      When the manors are saved and loaded into a fresh game
      Then the village lists both
      And the house holds both

    # test: ManorRegistryTests.Read_ClearsThePreviousStateAndIndex_WhenTheListIsEmpty
    Scenario: A new campaign starts with no manors
      Given a manor in a village
      When an empty save is loaded
      Then there are no manors
      And the village lists none

    # test: ManorRegistryTests.Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged manor line is skipped without losing its neighbours
      Given a save with a truncated line, a stray word and a manor of an unknown status among two good manors
      When the manors are loaded
      Then only the two good manors are present
      And the second one is in livery

    # test: OfficeRegistryTests.Find_ReturnsNull_ForAnUnknownOffice
    Scenario: An office that does not exist cannot be found
      Given a realm with no such office
      When it is looked up
      Then there is none

    # test: OfficeRegistryTests.InShire_ReturnsTheOfficesOfThatShire_InTheOrderTheyWereFirstSaved
    Scenario: A shire's offices are listed in the order they were created
      Given a sheriff and a justice of the peace in one shire and a bailiff in another
      When the offices of the first shire are asked for
      Then the sheriff and the justice come back in that order
      And a shire with no offices has none

    # test: OfficeRegistryTests.Save_ReplacesAnOfficeWithoutIndexingItTwice
    Scenario: An office that changes holder stays in its shire once
      Given a vacant shrievalty
      When it is saved with a holder
      Then the shire lists it once, with that holder

    # test: OfficeRegistryTests.Save_ListsAnOfficeUnderItsNewShireOnly_WhenItMovesToAnotherShire
    Scenario: An office that moves to another shire is listed there only
      Given a stewardship held in one shire
      When it is saved under another shire
      Then the old shire no longer lists it and the new shire lists it once, with its holder

    # test: OfficeRegistryTests.HeldBy_ReturnsTheOfficesOfThatHolder_AcrossShires
    Scenario: A house's offices are found across every shire
      Given a house holding two offices in two shires, another holding one and a vacant constableship
      When the offices held by the first house are asked for
      Then only its own offices come back
      And a house holding nothing has none

    # test: OfficeRegistryTests.Read_ReproducesTheState_AfterWrite_IncludingVacantOffices
    Scenario: Offices read back as they were written, vacant ones included
      Given a held shrievalty with its patron and dates and a vacant wardenship of the marches
      When the offices are saved and loaded into a fresh game
      Then both offices are exactly as before
      And the vacant one still has no holder, patron or dates

    # test: OfficeRegistryTests.Read_RebuildsTheShireIndex
    Scenario: Loading a save rebuilds the lists by shire and by holder
      Given two offices in one shire held by one house
      When the offices are saved and loaded into a fresh game
      Then the shire lists both
      And the house holds both

    # test: OfficeRegistryTests.Read_ClearsThePreviousStateAndIndex_WhenTheListIsEmpty
    Scenario: A new campaign starts with no offices
      Given an office in a shire
      When an empty save is loaded
      Then there are no offices
      And the shire lists none

    # test: OfficeRegistryTests.Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged office line is skipped without losing its neighbours
      Given a save with a truncated line, a stray word and an office of an unknown kind among two good offices
      When the offices are loaded
      Then only the two good offices are present

    # test: PromiseRegistryTests.GetAll_ReturnsNothing_ForANewRegistry
    Scenario: A new realm has no promises
      Given a realm where no patron has promised anything
      When the promises are listed
      Then there are none

    # test: PromiseRegistryTests.Save_ReplacesThePromiseWithTheSameId
    Scenario: A promise that is settled replaces the open one
      Given an open promise
      When the same promise is saved as kept
      Then there is one promise and it is kept

    # test: PromiseRegistryTests.Read_ReproducesTheState_AfterWrite_IncludingEveryStatus
    Scenario: Promises read back as they were written, whether open, kept, broken or void
      Given four promises, one in each state
      When the promises are saved and loaded into a fresh game
      Then all four are exactly as before

    # test: PromiseRegistryTests.Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: A new campaign starts with no promises
      Given an open promise
      When an empty save is loaded
      Then there are no promises

    # test: PromiseRegistryTests.Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: A damaged promise line is skipped without losing its neighbours
      Given a save with a truncated line, a stray word and a promise of an unknown state among two good promises
      When the promises are loaded
      Then only the two good promises are present

    # test: VictoryRollTests.Find_ReturnsNull_ForAHouseWithNoVictoryWrittenDown
    Scenario: A house with no victory written down has none
      Given an empty roll of shared victories
      When I look up a house
      Then no victory is found

    # test: VictoryRollTests.Save_KeepsOneVictoryAHouse_TheLatestSaved
    Scenario: The roll keeps one victory a house
      Given a house with a shared victory written down
      When a later victory at another lord's side is saved for it
      Then the roll holds that later victory alone

    # test: VictoryRollTests.Read_ReproducesTheState_AfterWrite
    Scenario: The roll of shared victories reads back unchanged
      Given a roll with the victories of two houses
      When it is written and read back
      Then both victories are as they were

    # test: VictoryRollTests.Read_ClearsThePreviousState_WhenTheListIsEmpty
    Scenario: Reading an empty save empties the roll
      Given a roll with one victory
      When an empty save is read
      Then the roll holds nothing

    # test: VictoryRollTests.Read_SkipsMalformedLinesAndKeepsTheValidOnes
    Scenario: Broken lines of the roll are skipped
      Given saved lines of which one lacks a field, one is garbage and one has no day
      When the save is read
      Then only the well-formed victories are kept

  Rule: A private war that ends judges the lords who fought it and settles the promises made on it

    Background:
      Given a patron "patron" and his ally "ally" who led the winning side of "war-1"
      And an enemy lord "enemy" who led the losing side
      And every lord starts with a good lordship of 50

    # test: ConcludeFeudUseCaseTests.Execute_RaisesEachWinnersGoodLordshipByTen
    Scenario: Each winning lord stands ten points higher
      When the war is concluded
      Then both winning lords have a good lordship of 60

    # test: ConcludeFeudUseCaseTests.Execute_LowersEachLosersGoodLordshipByTen
    Scenario: Each losing lord stands ten points lower
      When the war is concluded with two losing lords
      Then both losing lords have a good lordship of 40

    # test: ConcludeFeudUseCaseTests.Execute_CapsAWinnersGoodLordshipAtOneHundred
    Scenario: A lord's good lordship never rises above one hundred
      Given the patron's good lordship is 95
      When the war is concluded
      Then the patron's good lordship is 100

    # test: ConcludeFeudUseCaseTests.Execute_NeverLowersALosersGoodLordshipBelowZero
    Scenario: A lord's good lordship never falls below zero
      Given the enemy's good lordship is 4
      When the war is concluded
      Then the enemy's good lordship is 0

    # test: ConcludeFeudUseCaseTests.Execute_JudgesNobody_WhenTheWarEndedInAWhitePeace
    Scenario: A white peace judges nobody
      Given the patron's good lordship is 70
      When the war ends in a white peace with no winners and no losers
      Then the patron's good lordship is still 70
      And nothing is recorded for the enemy

    # test: ConcludeFeudUseCaseTests.Execute_VoidsEveryOpenPromiseOfTheWar_WhenTheWarEndedInAWhitePeace
    Scenario: A white peace voids every open promise of the war
      Given two heroes each promised a barony by a different patron on the war
      When the war ends in a white peace
      Then both promises are void
      And no barony is granted and no claim is left

    # test: ConcludeFeudUseCaseTests.Execute_LeavesThePromisesOfAnotherWarUntouched
    Scenario: Promises made on another war stay open
      Given a hero promised a barony on this war and the same hero on another war
      When this war ends in a white peace
      Then only the promise on this war is settled
      And the promise on the other war is still open

    # test: ConcludeFeudUseCaseTests.Execute_VoidsThePromiseOfALosingPatron_WithoutAClaim
    Scenario: A patron who lost has nothing to give
      Given a hero was promised a barony by the enemy
      When the war is concluded
      Then the promise is void
      And the hero is left no claim
      And the enemy's good lordship is 40

    # test: ConcludeFeudUseCaseTests.Execute_KeepsThePromise_WhenTheWarWonBonusLiftsThePatronToTheThreshold
    Scenario: Winning the war can lift a patron high enough to keep his word
      Given the patron's good lordship is 30, ten short of what keeping a promise needs
      And a hero was promised a barony by the patron
      When the war is concluded
      Then the victory brings him to 40 and the promise is kept
      And the barony is granted
      And keeping his word brings his good lordship to 45

    # test: ConcludeFeudUseCaseTests.Execute_KeepsThePromise_WhenThePatronWasOnePointBelowTheThreshold
    Scenario: A patron one point short before the war keeps his word after winning it
      Given the patron's good lordship is 39
      And a hero was promised a barony by the patron
      When the war is concluded
      Then the promise is kept
      And the patron's good lordship is 54

    # test: ConcludeFeudUseCaseTests.Execute_BreaksThePromise_WhenThePatronStaysBelowTheThresholdEvenWithTheBonus
    Scenario: A patron who is still short after the victory breaks his word
      Given the patron's good lordship is 29
      And a hero was promised a barony by the patron
      When the war is concluded
      Then the victory brings him only to 39 and the promise is broken
      And the hero is left a claim and no barony is granted
      And breaking his word brings his good lordship to 24

    # test: ConcludeFeudUseCaseTests.Execute_ReturnsNothing_WhenNoPromiseWasMadeOnTheWar
    Scenario: A war nobody promised anything on settles no promises
      Given no promise was made on the war
      When the war is concluded
      Then no promise is settled

  Rule: The module is wired together in one place and can be built without a running game

    # test: AffinitiesServiceContainerTests.Build_ResolvesEachCampaignBehaviour
    Scenario Outline: Every campaign behaviour is available, and is the same one each time
      When the module is wired together
      Then the <behaviour> can be taken from it
      And it is the same one on a second request

      Examples:
        | behaviour                        |
        | saved state behaviour            |
        | estate round behaviour           |
        | office round behaviour           |
        | affinity round behaviour         |
        | ladder behaviour                 |
        | deeds behaviour                  |
        | good lordship behaviour          |
        | succession behaviour             |
        | accounts behaviour               |
        | ledger access behaviour          |
        | settlement affairs behaviour     |
        | lord talk behaviour              |

    # test: AffinitiesServiceContainerTests.Build_ResolvesTheClanFinanceModel
    Scenario: The clan finance model is available
      When the module is wired together
      Then the clan finance model can be taken from it

    # test: AffinitiesServiceContainerTests.Build_ResolvesThePartySizeLimitModel
    Scenario: The party size limit model is available
      When the module is wired together
      Then the party size limit model can be taken from it

    # test: AffinitiesServiceContainerTests.Build_ResolvesTheLedgerOpenerWithItsSixPagesInOrder
    Scenario: The ledger has six pages in a fixed order
      When the module is wired together
      Then the ledger opener has the pages Standing, Service, Estates, Offices, Affinity and Shires
      And they come in that order

    # test: AffinitiesServiceContainerTests.Build_ResolvesEachConsole
    Scenario Outline: Every console command set is available
      When the module is wired together
      Then the <console> can be taken from it

      Examples:
        | console         |
        | ledger console  |
        | fixture console |
        | favour console  |
        | survey console  |
        | lord console    |
        | house console   |
        | field console   |
        | service console |

    # test: HouseConsoleTests.SetHouseRank_SaysInItsUsage_ThatABaronsRankLapsesWithoutATitle
    Scenario: The house console says that a baron's rank lapses without a title
      When the house console is asked to set a house's rank with nothing given
      Then its usage says that Baron or above lapses to Knight at the next daily tick, within 24 hours, unless the house holds a title

    # test: HouseConsoleTests.LapseNote_SaysTheRankLapsesWithoutATitle_WhenTheHouseHoldsNone
    Scenario Outline: Setting the head of an untitled house to baron or above warns of the lapse
      Given a house with a head that holds no title
      When the house console sets the rank of that house to <rank>
      Then its answer ends " Without a title the rank lapses to Knight at the next daily tick: within 24 hours, not at midnight."

      Examples:
        | rank  |
        | Baron |
        | Earl  |

    # test: HouseConsoleTests.LapseNote_SaysNothingOfALapse_WhenTheHouseHoldsATitle
    Scenario Outline: Setting the head of a titled house to baron or above gives no warning of a lapse
      Given a house with a head that holds a barony
      When the house console sets the rank of that house to <rank>
      Then its answer says nothing of a lapse, as with "The head of greater stands as Baron; the house reads as Earl's."

      Examples:
        | rank  |
        | Baron |
        | Earl  |

    # test: HouseConsoleTests.LapseNote_SaysNothingOfALapse_BelowABaronsRung
    Scenario: Setting a head below a baron's rung gives no warning of a lapse
      When the house console sets the rank of an untitled house to Knight
      Then its answer says nothing of a lapse

    # test: HouseConsoleTests.SetHouseRank_AnswersWithItsUsageAndPlacesNobody_WhenTheRankIsNoDegree
    # test: HouseConsoleTests.Houses_AnswersWithItsUsage_WhenTheRankIsNoDegree
    Scenario Outline: The house console takes only a degree by its name
      Given a house with a head
      When the house console is given the rank "<rank>"
      Then setting the rank of the house answers with its usage and places nobody
      And listing the houses of that rank answers with its usage

      Examples:
        | rank            |
        | 99              |
        | 3               |
        | -1              |
        | Duke of Nowhere |

    # test: FixtureConsoleTests.GrantManor_RefusesTheLordsDemesne
    Scenario: The fixture console grants no demesne
      Given the demesne of a village
      When the fixture console is asked to grant it to the player
      Then it answers that the lord's demesne cannot be granted, and the manor is as it was

    # test: FixtureConsoleTests.GrantManor_RefusesChurchLand
    Scenario: The fixture console grants no church land
      Given a manor that is church land
      When the fixture console is asked to grant it to the player
      Then it answers that church land cannot be granted, and the manor is as it was

    # test: FixtureConsoleTests.GrantManor_AnswersWithItsUsage_WhenThereIsNoSuchManor
    Scenario: Granting a manor needs a manor
      When the fixture console is asked to grant a manor that does not exist
      Then it answers with its usage

    # test: HouseConsoleTests.SetRank_AnswersWithItsUsage_WhenTheRankIsNoDegreeByName
    Scenario Outline: The player's rank is set by the name of a degree
      Given the player on a rung of the ladder
      When the house console sets his rank to "<rank>"
      Then it answers with its usage and he stays where he was

      Examples:
        | rank            |
        | 99              |
        | 4               |
        | -1              |
        | Duke of Nowhere |

    # test: HouseConsoleTests.SetRank_AnswersWithItsUsage_WhenTheDegreeIsAboveBaron
    Scenario Outline: The player's rank is set no higher than baron
      Given the player on a rung of the ladder
      When the house console sets his rank to "<rank>"
      Then it answers with its usage and he stays where he was

      Examples:
        | rank |
        | Earl |
        | Duke |
        | King |

    # test: HouseConsoleTests.SetRank_AnswersWithItsUsage_WhenNoRankIsGiven
    Scenario: Setting the player's rank needs a rank
      When the house console sets the player's rank with no rank given
      Then it answers with its usage

    # test: HouseConsoleTests.Houses_ListsTheHousesOfTheDegree_WhenTheRankIsNamed
    Scenario Outline: The house console lists the houses of a degree
      Given an esquire's house that wears nobody's livery and a house whose head was never placed
      When the house console lists the houses of the rank "<rank>"
      Then it answers "1 of 2 houses are Esquire's houses:" and the line "lesser | lord -"

      Examples:
        | rank    |
        | Esquire |
        | esquire |

    # test: ServiceConsoleTests.AddDaysServed_AnswersWithItsUsage_WhenTheDaysAreNoWholeNumberFromOneToAThousand
    # test: ServiceConsoleTests.AddDaysServed_AnswersWithItsUsage_WhenTheDaysAreLeftOut
    Scenario Outline: The service console takes only a whole number of days from 1 to 1000
      When the service console is told to add "<days>" days served under a house
      Then it answers with its usage

      Examples:
        | days       |
        | 0          |
        | -5         |
        | 1001       |
        | ten        |
        | 2.5        |
        | (empty)    |
        | (left out) |

    # test: ServiceConsoleTests.AddDaysServed_NamesTheHouse_WhenNoSuchHouseIsKnown
    Scenario: The service console refuses a house nobody knows
      When the service console is told to add 5 days served under a house called "nobody"
      Then it answers "No house called 'nobody'." alone, without its usage

    # test: KnownIdsTests.IsHouse_IsTrue_ForAClanWithAHead
    # test: KnownIdsTests.IsHouse_IsFalse_ForAnIdThatNamesNoClan
    Scenario Outline: An id names a house when it is a clan with a head
      Given the house "clan_percy" with its head, and the see "see_durham" of a shire
      When a console command is given the id "<id>" for a house
      Then the id <names> a house

      Examples:
        | id         | names         |
        | clan_percy | names         |
        | player     | does not name |
        | see_durham | does not name |
        | (empty)    | does not name |

    # test: KnownIdsTests.IsHouseOrSee_IsTrue_ForAHouseAndForTheSeeOfAShire
    # test: KnownIdsTests.IsHouseOrSee_IsFalse_ForAnIdThatNamesNeither
    Scenario Outline: An id names a patron when it is a house or the see of a shire
      Given the house "clan_percy" with its head, and the see "see_durham" of the shire "durham"
      When a console command is given the id "<id>" for a house or a see
      Then the id <names> one

      Examples:
        | id         | names         |
        | clan_percy | names         |
        | see_durham | names         |
        | player     | does not name |
        | durham     | does not name |
        | see_york   | does not name |

    # test: KnownIdsTests.NoHouse_SaysThatTheIdNamesNoHouse
    # test: KnownIdsTests.NoHouseOrSee_SaysThatTheIdNamesNeitherAHouseNorASee
    Scenario: A refused id is named in the answer
      When a console command refuses the id "player"
      Then it answers "No house called 'player'." where it wants a house
      And "No house or see called 'player'." where it wants a house or a see
      And in a campaign the answer goes on to give the player's own clan id

    # test: FavourConsoleTests.SetGoodLordship_RefusesAnIdThatNamesNoHouse_AndWritesNoScore
    Scenario: A name for good lordship is not written for a house that does not exist
      When the favour console sets the good lordship of "player" to 90
      Then it answers "No house called 'player'." and no score is written

    # test: FavourConsoleTests.SetGoodLordship_SetsTheScore_WhenTheIdNamesAHouse
    Scenario: A name for good lordship is written for a house of the map
      Given the house "clan_percy" with its head
      When the favour console sets the good lordship of "clan_percy" to 90
      Then it answers "Good lordship of clan_percy is now 90." and the score is 90

    # test: FavourConsoleTests.SetGoodLordship_AnswersWithItsUsage_WhenTheScoreIsNoNumber
    Scenario: Setting a name for good lordship needs a number
      When the favour console sets the good lordship of "clan_percy" to "high"
      Then it answers with its usage

    # test: FavourConsoleTests.SetFavour_RefusesAnIdThatNamesNeitherAHouseNorASee
    Scenario: Favour is not set with a patron that does not exist
      When the favour console sets the player's favour with "player" to 60
      Then it answers "No house or see called 'player'."

    # test: FavourConsoleTests.Deed_RefusesAnIdThatNamesNeitherAHouseNorASee_AndRecordsNoDeed
    Scenario: No deed is recorded for a patron that does not exist
      When the favour console records a battle won for "player"
      Then it answers "No house or see called 'player'." and no deed is recorded

    # test: FavourConsoleTests.Victory_RefusesAnIdThatNamesNoHouse_AndRecordsNoDeed
    Scenario: No victory is staged beside a lord that does not exist
      When the favour console stages a victory beside "player"
      Then it answers "No house called 'player'." and no deed is recorded

    # test: FavourConsoleTests.Victory_AnswersWithItsUsage_WhenNoLordIsNamed
    Scenario: Staging a victory needs a lord
      When the favour console stages a victory with no lord named
      Then it answers with its usage

    # test: FixtureConsoleTests.SettleWar_RefusesAWinnerThatNamesNoHouse_AndSettlesNothing
    Scenario: A war is not settled for a winner that does not exist
      Given an open promise made in the war "war-1"
      When the fixture console settles "war-1" for the winners "patron" and "player"
      Then it answers "No house called 'player'." and the promise is still open

    # test: HouseConsoleTests.SetHouseRank_SaysTheIdNamesNoHouseAndPlacesNobody_WhenThereIsNoSuchHouse
    Scenario: The house console places the head of no house that does not exist
      When the house console sets the rank of the house "player" to Knight
      Then it answers "No house called 'player'." alone, without its usage, and nobody is placed

    # test: HouseConsoleTests.HouseVictory_SaysTheIdNamesNoHouseAndWritesNoVictory_WhenThereIsNoSuchHouse
    Scenario: The house console writes no victory for a house that does not exist
      When the house console writes down a victory of the house "player"
      Then it answers "No house called 'player'." alone, without its usage, and no victory is written

    # test: HouseConsoleTests.HouseVictory_AnswersWithItsUsageAlone_WhenTheHouseWearsNoLivery
    Scenario: A house that exists but wears no livery is told the usage alone
      Given a house that wears nobody's livery
      When the house console writes down a victory of that house
      Then it answers with its usage, which says the house must wear a lord's livery

    # test: LordConsoleTests.Ask_SaysTheIdNamesNoHouse_WhenTheLordsClanIsUnknown
    Scenario Outline: The lord console asks nothing of a lord that does not exist
      When the lord console is told to "<verb>" with the clan "player"
      Then it answers "No house called 'player'." alone, without its usage

      Examples:
        | verb      |
        | enlist    |
        | indenture |
        | dubbing   |
        | manor     |
        | promise   |

    # test: LordConsoleTests.Ask_AnswersWithItsUsage_WhenNoClanIsGiven
    Scenario Outline: The lord console wants a clan for a request made of a lord
      When the lord console is told to "<verb>" with no clan given
      Then it answers with its usage

      Examples:
        | verb    |
        | enlist  |
        | promise |

    # test: SurveyConsoleTests.Affinities_RefusesAnIdThatNamesNoHouse_RatherThanReadingItAsAHouseAtFifty
    Scenario: The survey console does not read out a house that does not exist
      When the survey console is asked for the affinity of "player"
      Then it answers "No house called 'player'." and not a good lordship of 50

    # test: SurveyConsoleTests.Affinities_ReadsTheHouse_WhenTheIdNamesOne
    Scenario: The survey console reads out a house of the map
      Given the house "clan_percy" with its head
      When the survey console is asked for the affinity of "clan_percy"
      Then it answers "clan_percy | degree Knight | lord - | good lordship 50 | retainers "

    # test: SurveyConsoleTests.Accounts_RefusesAnIdThatNamesNeitherAHouseNorASee
    Scenario: The survey console reads no accounts of a party that does not exist
      When the survey console is asked for the accounts of "player"
      Then it answers "No house or see called 'player'."

    # test: SurveyConsoleTests.Accounts_SaysTheBookHasNoLinesAndIsNotYetDrawnUp_ForAHouseOrASeeWithNone
    Scenario Outline: A house or a see with no lines is told so, and which day the book is for
      Given the house "clan_percy" and the see "see_durham", neither with a line in a book not yet drawn up
      When the survey console is asked for the accounts of "<id>"
      Then it answers "<id> has no lines in the book, which is not yet drawn up."
      And once the book is drawn up the answer names the day it was drawn up on

      Examples:
        | id         |
        | clan_percy |
        | see_durham |

    # test: AffinitiesServiceContainerTests.Build_ResolvesTheConcludeFeudUseCase
    Scenario: Concluding a feud is available to the host
      When the module is wired together
      Then the way to conclude a feud can be taken from it

    # test: AffinitiesServiceContainerTests.Build_YieldsTwentyFiveSavedStatesWithDistinctKeys
    Scenario: Twenty-five things are saved, each under its own key
      When the module is wired together
      Then twenty-five saved registers are found, the day the king's officers last pressed knighthood, the degree the herald last saw, the talk of the shire, the rumours the player has heard, the duties of his offices, his judgements at court, the musters, the quarrels, the messengers waiting on the player and the bars of neglect among them
      And no two share a save key

    # test: AffinitiesServiceContainerTests.Build_YieldsFourAccountSources
    Scenario: The daily accounts have four sources
      When the module is wired together
      Then the estates, the retainers, the offices and the shire farms are the four sources of the accounts

    # test: AffinitiesServiceContainerTests.Build_ReturnsTheSameRegistry_ForThePortAndForTheSavedState
    Scenario: The register the rules use is the register that is saved
      When the module is wired together
      Then the manors the rules work on are the very manors that are written into the save

  Rule: The drawing of the shires is thrown away when another campaign is taken up

    # test: HostShiresTests.IsAuthoritative_IsTrue_WhenNoHostDrawsTheShires
    Scenario: The game's own fiefs are all the map yields
      Given no host draws the shires
      Then the drawing is taken to be all the map yields

    # test: HostShiresTests.IsAuthoritative_IsTrue_WhenTheHostDoesNotSay
    Scenario: A host that does not say is taken at its word
      Given a host that draws the shires and does not say whether its drawing is all the map yields
      Then the drawing is taken to be all the map yields

    # test: HostShiresTests.IsAuthoritative_IsWhatTheHostSays_WhenItSays
    Scenario Outline: A host that says whether its drawing is all the map yields is believed
      Given a host that <read> what it draws the shires from
      Then the drawing <is> taken to be all the map yields

      Examples:
        | read           | is     |
        | read           | is     |
        | could not read | is not |

    # test: HostShiresTests.Forget_TellsTheHostToForgetItsDrawing_WhenTheHostKeepsOne
    Scenario: A host that keeps its drawing is told to forget it
      Given a host whose shires are drawn once and kept
      When the shires are forgotten, as on a new game or a load
      Then the host is told to forget its drawing

    # test: HostShiresTests.Forget_LeavesAHostAlone_ThatKeepsNoDrawing
    Scenario: A host that draws afresh every time is left alone
      Given a host that keeps no drawing
      When the shires are forgotten
      Then nothing happens to it

    # test: HostShiresTests.Forget_IsSafe_WhenNoHostDrawsTheShires
    Scenario: Forgetting is safe without a host
      Given no host draws the shires
      When the shires are forgotten
      Then nothing fails

  Rule: Whatever the player is told is written to the module's log too

    # test: NotifierTests.Log_WritesTheTidingToTheModulesLog_AtInformationLevel
    Scenario: A tiding is written to the log
      When the player is told "You are a knight again."
      Then the log has the line "Affinities tiding: You are a knight again." at Information level

    # test: NotifierTests.Announce_WritesTheTidingOnce_ThoughItIsShownTwice
    Scenario: A tiding shown as a banner and as a line is written once
      When a tiding is announced across the screen
      Then the log has it once

    # test: NotifierTests.Show_WritesTheOutcome_WhetherItSucceededOrNot
    Scenario Outline: The answer to what the player did is written to the log
      When the player is shown an answer that <outcome>
      Then the log has the line "Affinities tiding: The company lets you go."

      Examples:
        | outcome   |
        | succeeded |
        | failed    |

    # test: NotifierTests.Ask_WritesTheQuestionWithItsTitle
    Scenario: A question put to the player is written to the log
      When the player is asked "Will you take it?" under the title "Knighthood"
      Then the log has the line "Affinities tiding: Knighthood: Will you take it?"

    # test: NotifierTests.AnnounceConsequence_IsToldAfterTheCauseThatFollowsIt
    # test: NotifierTests.AnnounceConsequence_KeepsTheOrderOfSeveralConsequences
    Scenario: A rise is told after what raised him
      Given the player pays the fees of knighthood under distraint and rises from esquire to knight
      When he is told of it
      Then he reads "You pay the fees and are knighted by distraint." first
      And "You have risen from esquire to knight." after it

    # test: NotifierTests.AnnounceConsequence_WaitsUntilTheConsequencesAreTold_WhenNoCauseIsTold
    Scenario: A rise with no tiding of its cause is told at the next frame, once
      Given the player rises from knight to baron and nothing else is told
      When the game draws its next frame, paused or not
      Then he reads "You have risen from knight to baron." once
