# Affinities in the living world: offices are jobs.
#
# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `Bannerlord.Affinities.Tests` (src/submodules/Affinities, folder Duties), and are not run by a
# Gherkin runner. The menu option, the window and the map messages themselves can only be seen in a
# live game; the tests pin the rules and the words written, which the UI only places.
#
# Vocabulary: a "house" is a clan; a "patron" is the house, or the bishop's see, in whose gift an
# office lies; "the player's lord" is the lord whose livery the player wears.

Feature: Offices are jobs

  Background:
    Given the shire of Warwickshire, governed by York, with the town of Warwick, the castle of Kenilworth and the village of Stoneleigh
    And Beaumont and Clinton hold manors at Stoneleigh

  # ---------------------------------------------------------------------------------------------
  # The cadence
  # ---------------------------------------------------------------------------------------------

  Rule: Each office the player holds lays one duty at a time, 3 days after it is taken and every 14 days after

    # test: DutyRoundUseCaseTests.Execute_LaysTheFirstDuty_ThreeDaysAfterTheOfficeIsTaken
    Scenario: The first duty comes three days after the office is taken
      Given the player is made Sheriff of Warwickshire by York on day 10
      When the daily round comes on day 12 and on day 13
      Then nothing is laid on day 12
      And on day 13 he must hold the county court, before day 23, and York is the patron

    # test: DutyRoundUseCaseTests.Execute_LaysTheNextDuty_ACadenceAfterTheLast_AndTheOtherKindInTurn
    Scenario: The next duty comes fourteen days after the last, and is the office's other duty
      Given the player held the county court laid on day 3
      When the daily round comes on day 16 and on day 17
      Then nothing is laid on day 16
      And on day 17 he must take an outlaw

    # test: LayDutyUseCaseTests.KindsOf_GivesEveryOfficeTwoDuties_InTurn
    Scenario Outline: Every office has two duties, laid in turn
      Then the <office> lays "<first>" and then "<second>"

      Examples:
        | office             | first              | second                |
        | Bailiff            | HoldManorCourt     | GatherRents           |
        | Steward            | AuditAccounts      | VictualHousehold      |
        | Constable          | StrengthenGarrison | SeeToWalls            |
        | JusticeOfThePeace  | HoldSessions       | KeepThePeace          |
        | Sheriff            | HoldCountyCourt    | TakeOutlaw            |
        | WardenOfTheMarches | RideTheMarch       | StrengthenMarchCastle |

    # test: DutyRoundUseCaseTests.Execute_LaysNoDuty_ForAnOfficeTheHouseOfAnotherHolds
    Scenario: An office held by another house raises no duty
      Given Beaumont is Sheriff of Warwickshire
      When the daily round comes
      Then no duty is laid and no cycle of duties is begun

    # test: DutyRoundUseCaseTests.Execute_KeepsOneCycleForEachOfficeThePlayerHolds
    Scenario: Each office keeps its own cycle
      Given the player is sheriff since day 0 and steward of Warwick since day 5
      When the daily round comes on day 3 and on day 8
      Then the sheriff's duty is laid on day 3 and the steward's on day 8

    # test: DutyRoundUseCaseTests.Execute_WarnsOnce_TwoDaysBeforeTheDutyLapses
    Scenario: The player is warned once, two days before a duty lapses
      Given a duty laid on day 3 is due on day 13
      When the daily round comes on day 11 and on day 12
      Then he is warned on day 11 and not again on day 12

  # ---------------------------------------------------------------------------------------------
  # Where and what
  # ---------------------------------------------------------------------------------------------

  Rule: A duty is done at its seat, at a town of the shire, or in the field; its place and case are drawn once

    # test: LayDutyUseCaseTests.Execute_LaysTheDutyAtTheOfficersOwnSeat_WithWhatItAsksAndItsDay
    Scenario: A steward victuals the household at his own town
      When the steward of Warwick is laid the victualling on day 1
      Then he must hand over 20 measures of food at Warwick before day 11
      And the next duty is laid on day 15

    # test: LayDutyUseCaseTests.Execute_SeatsTheShiresCourt_AtATown_AndADutyOfTheFieldNowhere
    Scenario: The sheriff sits at a town of the shire, and takes an outlaw in the field
      When the sheriff's two duties are laid
      Then the county court sits at Warwick with a case before it
      And taking an outlaw has no place

    # test: LayDutyUseCaseTests.Execute_SeatsTheShiresCourt_AtACastle_WhenTheShireHasNoTown
    Scenario: A shire with no town holds its court at a castle
      Given Warwickshire has no town
      Then the county court sits at Kenilworth

    # test: LayDutyUseCaseTests.Execute_DrawsWhichCastleOfTheMarchToStrengthen
    Scenario: The warden strengthens a castle of the march, drawn among them
      Given the march has the castles of Kenilworth and Warkworth
      When the draw falls on the second
      Then the warden must leave men at Warkworth

    # test: LayDutyUseCaseTests.Execute_GivesACourtWithNoHouseAtLaw_WayToTheNextDuty
    Scenario: A court with nobody at law gives way to the office's other duty
      Given the player holds every manor of the shire
      Then the sheriff is laid the outlaw instead of the county court
      And the county court cannot be laid at all

    # test: LayDutyUseCaseTests.Execute_GivesAManorCourtWhereOnlyThePatronHoldsAnything_WayToTheRents
    Scenario: A manor court where only the patron is left gives way to the rents
      Given the player holds both manors of Stoneleigh, whose lord York is the bailiff's patron
      Then the bailiff is laid the rents instead of the manor court

    # test: LayDutyUseCaseTests.Execute_SeatsTheShiresCourt_AwayFromATownUnderSiege
    Scenario: A court is not seated at a town under siege
      Given Warwick is under siege
      Then the county court is laid at Kenilworth

    # test: LayDutyUseCaseTests.Execute_GivesADutyWhoseOnlyPlaceIsRaided_WayToTheNextDuty
    Scenario: A village being raided has no duty laid at it
      Given Stoneleigh is being raided
      Then the bailiff of Stoneleigh is laid no duty

    # test: LayDutyUseCaseTests.Execute_KeepsWhatWasDrawn_WhenTheDutyIsLookedAtAgain
    Scenario: Looking at a duty again does not draw it again
      Given a county court was laid with Clinton as the first party
      When its ways are worked out again with different draws waiting
      Then the case is the same, and nothing is drawn

  # ---------------------------------------------------------------------------------------------
  # Doing it
  # ---------------------------------------------------------------------------------------------

  Rule: Every way of doing a duty pays the perquisites and says what it costs and earns

    # test: DoDutyUseCaseTests.Execute_KeepingTheRollsTrue_PaysThePerquisites_AndEarnsFavourWithThePatron
    Scenario: Keeping the rolls true earns favour and the perquisites
      When the steward of Warwick audits the accounts faithfully
      Then he receives 400 denars and has 4 favour with York, and the duty is closed

    # test: DoDutyUseCaseTests.Execute_TakingPickings_PaysMore_AndEarnsNoFavour
    Scenario: Taking pickings pays more and earns no favour
      When the bailiff of Stoneleigh takes his pickings from the rents
      Then he receives 300 denars and no deed is written

    # test: DoDutyUseCaseTests.Execute_RefusesToVictualTheHousehold_WithTooLittleFood_AndKeepsTheDutyOpen
    Scenario: Too little food in the baggage is refused
      Given the player carries 12 measures of food
      When he tries to victual the household
      Then he is refused, 20 being asked and 12 had, and the duty stays open

    # test: DoDutyUseCaseTests.Execute_VictualsTheHousehold_FromTheBaggage_AtTheTown
    Scenario: The household is victualled from the baggage
      Given the player carries 30 measures of food
      When he victuals the household
      Then 20 are handed over at Warwick

    # test: DoDutyUseCaseTests.Execute_LeavesMenOfTheParty_InTheGarrison_OnlyWhenThereAreEnough
    Scenario: Men are left in the garrison only when there are enough
      Given the player has 9 common soldiers to spare, then 10
      Then he is refused with 9 and leaves 10 at Kenilworth with 10

    # test: DoDutyUseCaseTests.Execute_PayingForTheWalls_CostsTheRepair_AndEarnsFavour_WhileReportingItEarnsNone
    Scenario: Paying for the walls earns favour, reporting the cost earns none
      When the constable pays for the walls once and reports the cost once
      Then he has paid 1000, received 800, and has 4 favour with York

    # test: DoDutyUseCaseTests.Execute_PayingForTheWalls_PutsTheSumIntoThePlacesWorks_WhileReportingItPutsNothing
    Scenario: The walls' money goes into the place's works; a report changes nothing there
      When the constable pays for the walls once and reports the cost once
      Then 1000 denars go into Kenilworth's building reserve, and nothing more

    # test: DoDutyUseCaseTests.Execute_OffersNoReport_WhenThereIsNoPatronToReportTo
    Scenario: With no patron there is nobody to report the cost to
      Given the player holds the constableship of Kenilworth in his own gift
      Then reporting the cost of the walls is not offered

    # test: DutyChoiceWordsTests.Label_OfTheWalls_SaysWhatPayingCosts_AndThatReportingEarnsNoFavour
    Scenario: The walls' choices say what each does to the place
      Then paying says the 1000 denars go to the works of Kenilworth, and reporting says the walls are left as they are

    # test: DoDutyUseCaseTests.Execute_TakingPickingsTwiceInTheLastFourDutiesOfTheOffice_CostsThePatronsFavour
    Scenario: Pickings count toward the habit of corruption
      Given one of the steward's last three duties was done corruptly and he has 30 favour with York
      When he takes his pickings from the accounts
      Then his favour with York falls to 22, and the act is written on the office's roll

    # test: DutyChoiceWordsTests.Label_OfPickings_WarnsOfTheFavourTheyWouldCost_WhenTheyWouldMakeAHabit
    Scenario: The pickings choice warns of the habit
      Given the steward's last duty was done corruptly
      Then the pickings choice says he will be known to be corrupt in this office, for -8 favour with York

    # test: DoDutyUseCaseTests.Execute_RecordsEveryDutyDone_OnTheOfficesRoll
    Scenario: Every duty done is written on the office's roll
      When the steward audits the accounts faithfully
      Then an honest duty is written on the roll of the stewardship

    # test: DutyChoiceWordsTests.Label_OfFoodAndMen_SaysHowManyAreAsked_AndHowManyThePlayerHas_WithTheReasonWhenTooFew
    Scenario: The men's choice says the least seasoned go
      Then it reads "Leave your 10 least seasoned men", its short reason "you have 3 to spare", and companions, the wounded and prisoners are not given

    # test: DoDutyUseCaseTests.Execute_RefusesToPayForTheWalls_FromAPurseTooLight
    Scenario: A purse too light cannot pay for the walls
      Given the player has 999 denars
      Then paying for the walls is refused

    # test: DoDutyUseCaseTests.Execute_RefusesAWayTheDutyIsNotDone_AndADutyThatIsNotOpen
    Scenario: A duty not open, or a way it is not done, is refused
      Then auditing with no duty open is refused, and paying for an audit is refused

    # test: DoDutyUseCaseTests.Execute_DoesNoDuty_OfAnOfficeThePlayerNoLongerHolds
    Scenario: The duty of an office lost cannot be done
      Given the steward of Warwick has lost his office with a duty open
      Then the duty cannot be done

    # test: DoDutyUseCaseTests.FoughtIn_TakesTheSheriffsOutlaw_WithBanditsBeatenInHisShire
    Scenario: Bandits beaten inside the shire take the sheriff's outlaw
      When the player wins against bandits in Kent, against a realm's enemies in Warwickshire, then against bandits in Warwickshire
      Then only the last takes the outlaw, and he receives 600 denars

    # test: DoDutyUseCaseTests.FoughtIn_RidesTheMarch_WithTheRealmsEnemiesBeatenThere
    Scenario: A realm's enemies beaten in the march ride the march
      When the warden wins against a realm at war with his in the shire
      Then the march is ridden

    # test: DoDutyUseCaseTests.FoughtIn_DoesADutyOfTheField_OnlyWhenTheBeatenSideWasABandOfTen
    Scenario Outline: Only a band of ten or more does a duty of the field
      When the sheriff beats <men> bandits in Warwickshire
      Then the outlaw is <taken>

      Examples:
        | men | taken     |
        | 9   | not taken |
        | 10  | taken     |

    # test: DoDutyUseCaseTests.FoughtIn_DoesOneDutyAFight_TheOneDueSoonest
    Scenario: One fight does one duty, the one due soonest
      Given the sheriff's outlaw and the warden's march are both open, the march due sooner
      When the player beats a band of bandits in Warwickshire
      Then the march is ridden and the outlaw stays open, for the next fight

    # test: DutyWordsTests.Task_SaysWhatTheDutyAsks
    Scenario: A duty of the field says how big a band it asks
      Then taking an outlaw reads "by beating a band of ten or more outlaws there"

  # ---------------------------------------------------------------------------------------------
  # Cases at court
  # ---------------------------------------------------------------------------------------------

  Rule: A case sets houses at law; the player judges as the right lies, sells the judgement, or serves his lord

    # test: CourtCasesTests.Make_TakesAnyTwoHouses_SoAQuarrelCanBeBroughtToCourtAsItStands
    Scenario: A case is made from any two houses, a thing and a place
      When a case is made between Percy and Neville over the bounds at Warwick, the right with Neville
      Then it holds those parties, that thing and that right

    # test: CourtCasesTests.Make_NamesThePartyWhoWearsThePlayersLordsLivery_AndTheLord
    Scenario: The party of the player's lord's livery is marked
      Given the player and Clinton wear Beauchamp's livery
      Then a case between Beaumont and Clinton names Clinton as Beauchamp's man

    # test: CourtCasesTests.Make_NamesNoLordsMan_WhenBothOrNeitherPartyWearsHisLivery
    Scenario: Nobody is the lord's man when both or neither are
      Then a case where neither or both wear Beauchamp's livery names no man of his

    # test: CourtCasesTests.Make_TakesTheLordsOwnHouse_AsOnHisSide
    Scenario: The lord's own house at law is on his side
      Given the player wears Clinton's livery
      Then a case between Beaumont and Clinton marks Clinton as Clinton's own cause

    # test: CourtCasesTests.Draw_NeverPutsThePatronOfTheOfficeToLaw_BeforeHisOwnOfficer
    Scenario: The patron is never a party before his own officer
      Given York, the bailiff's patron, is lord of Stoneleigh
      Then however the draws fall, York is never a party at the manor court

    # test: CourtCasesTests.Draw_AtAManorCourt_SetsTwoHousesOfTheVillageAtLaw_AsTheDrawSays
    Scenario: A manor court draws two houses of the village
      When the draws fall on the second house, the first of the rest, the third thing and the second party's right
      Then Clinton and Beaumont are at law over the bounds, the right with Beaumont

    # test: CourtCasesTests.Draw_SetsAHouseAgainstTheCommons_WhenItStandsAloneThere
    Scenario: A house alone is at law with the commons
      Given Beaumont holds both manors
      Then the county court sets Beaumont against the commons over the common

    # test: CourtCasesTests.Draw_FindsNoCase_WhereNoHouseButThePlayersHoldsAnything
    Scenario: No case where only the player's house holds anything
      Then no case is drawn

    # test: JudgeCaseUseCaseTests.Execute_AJustJudgement_EarnsTheDutysFavour_AndTheLoserThinksTheLessOfThePlayer
    Scenario: A just judgement
      When the player finds for Beaumont, with whom the right lies
      Then he has 4 favour with York, Clinton thinks 5 the less of him, and nobody talks of it

    # test: JudgeCaseUseCaseTests.Execute_ASoldJudgement_TakesTheWinnersDouceur_AndTheShireTalksOfIt
    Scenario: A sold judgement
      When the player finds for Clinton against the right
      Then Clinton's head pays him 500 denars and thinks 5 the better of him, Beaumont 5 the less
      And no favour is earned, and the shire says the Sheriff of Warwickshire packed the jury for Clinton

    # test: JudgeCaseUseCaseTests.Stakes_TakesNoMoreDouceur_ThanTheWinnerHas
    Scenario: The douceur is no more than the winner has
      Given Clinton's head has 120 denars
      Then the douceur is 120

    # test: JudgeCaseUseCaseTests.Execute_SellingJudgementsTwiceInTheLastFour_IsAHabit_ThatCostsFavourWithThePatron
    Scenario: Selling judgements becomes a habit the patron hears of
      Given one of the player's last three judgements was sold and he has 30 favour with York
      When he sells another
      Then his favour with York falls to 22: he is known to sell judgements

    # test: JudgeCaseUseCaseTests.Stakes_ForgetsASaleOlderThanTheLastFourJudgements
    Scenario: A sale older than the last four is forgotten
      Given his only sale is four duties of the office back
      Then selling one now is no habit

    # test: JudgeCaseUseCaseTests.Stakes_CountsPickingsTakenInTheSameOffice_TowardTheHabit
    Scenario: Pickings taken in the same office count toward the habit
      Given one of the sheriff's last three duties was done corruptly
      Then selling a judgement now makes a habit

    # test: JudgeCaseUseCaseTests.Stakes_DoesNotCountWhatWasDoneInAnotherOffice
    Scenario: What was done in another office does not count
      Given three corrupt duties of the constableship of Warwick
      Then selling a judgement as sheriff makes no habit

    # test: JudgeCaseUseCaseTests.Execute_AJudgementSoldToAHouseWithNoGold_PaysNothing_ButIsStillSold
    Scenario: A judgement sold to a house with no gold is sold all the same
      Given Clinton's head has no gold
      When the player finds for Clinton against the right
      Then nobody pays, but Clinton thinks the better of him, the shire talks of it, and it is written as corrupt

    # test: CaseWordsTests.Judgement_SoldToAHouseWithNoGold_SaysItOffersNothing
    Scenario: The choice says a house with no gold offers nothing
      Then the choice reads "clinton offers you nothing for it, but thinks the better of you"

    # test: JudgeCaseUseCaseTests.Execute_FindingForTheCommonsAgainstTheRight_IsMercy_NobodyPaysAndThePatronIsNotPleased
    Scenario: Finding for the commons against the right is mercy
      When the player finds for the commons against Beaumont's right
      Then nobody pays, nobody talks, no favour is earned, and Beaumont thinks the less of him

    # test: JudgeCaseUseCaseTests.Execute_FindingForTheLordsMan_EarnsTheLordsFavour_WhateverTheRight
    Scenario: Finding for the lord's man earns the lord's favour, whatever the right
      Given the player and Clinton wear Beauchamp's livery
      When the player finds for Clinton against the right
      Then he has 5 favour with Beauchamp

    # test: JudgeCaseUseCaseTests.Execute_FindingAgainstTheLordsMan_CostsTheLordsFavour_EvenWhenTheRightLiesAgainstHim
    Scenario: Finding against the lord's man costs the lord's favour, even with the right
      Given the player and Clinton wear Beauchamp's livery, and he has 30 favour with Beauchamp
      When the player finds for Beaumont, with whom the right lies
      Then his favour with Beauchamp falls to 25 and he has 4 with York

    # test: JudgeCaseUseCaseTests.Execute_WhenTheLordsOwnHouseIsAParty_FindingForItEarnsHisFavour
    Scenario: Finding for the lord's own house earns his favour
      Given the player wears Clinton's livery
      When the player finds for Clinton against the right
      Then he has 5 favour with Clinton

    # test: JudgeCaseUseCaseTests.Execute_WhenThePlayerHasLeftTheLordSinceTheCaseWasMade_ItIsAnOrdinaryCase
    Scenario: A player who has left the lord since the case was made judges an ordinary case
      Given the case marked Clinton as Beauchamp's man, and the player has since left Beauchamp
      Then finding against Clinton moves no favour with Beauchamp

    # test: JudgeCaseUseCaseTests.Execute_WhenThePartyHasLeftTheLordSinceTheCaseWasMade_ItIsAnOrdinaryCase
    Scenario: A party who has left the lord since the case was made is an ordinary party
      Given the case marked Clinton as Beauchamp's man, and Clinton has since left Beauchamp
      Then finding for Clinton moves no favour with Beauchamp

    # test: DutyChoiceWordsTests.Text_SaysNothingOfTheLord_WhenHeNoLongerLeans
    Scenario: The window says nothing of a lord who no longer leans
      Then the case is set out without Beauchamp's wish

  # ---------------------------------------------------------------------------------------------
  # Neglect and hindrance
  # ---------------------------------------------------------------------------------------------

  Rule: A duty left undone is neglect; twice in a row loses the office; a hindered duty is no neglect

    # test: DutyRoundUseCaseTests.Execute_CountsADutyPastItsDay_AsNeglect_ThatCostsFavourWithThePatron
    Scenario: A duty past its day is neglect
      Given the player has 30 favour with York and a duty due on day 13
      When the daily round comes on day 13
      Then his favour with York falls to 24 and one neglect is counted

    # test: DutyRoundUseCaseTests.Execute_TurnsTheOfficerOut_AtTheSecondNeglectInARow_AndTheShireTalksOfIt
    Scenario: The second neglect in a row turns the player out
      Given the player let the county court lapse
      When he lets the outlaw lapse too
      Then he is no longer sheriff, his cycle is gone, and the shire says York turned him out for neglect

    # test: DutyRoundUseCaseTests.Execute_DoesNotBlameThePatron_ForTurningOutANeglectfulOfficer
    Scenario: The patron is not blamed for turning out a neglectful officer
      Then York's name for good lordship is what it was

    # test: DutyRoundUseCaseTests.Execute_ForgivesTheLastNeglect_OnceADutyIsDone
    Scenario: A duty done clears the neglect
      Given the player let the county court lapse
      When he takes the outlaw
      Then no neglect is counted

    # test: DutyRoundUseCaseTests.Execute_LaysADutyAgain_WhenThePlayerWasCaptive_InsteadOfCountingItNeglect
    Scenario: A duty lapsed while the player was captive is laid again
      Given the player is a prisoner when the county court lapses on day 13
      Then it is laid again, due on day 23, and no neglect or deed is written

    # test: DutyRoundUseCaseTests.Execute_SetsAsideADutyWhosePlaceCannotBeReached_WithoutBlame_AndLaysTheNextInItsTurn
    Scenario Outline: A duty whose place cannot be reached is set aside, and the next comes in its turn
      Given the duty's town is <hindrance> when it lapses on day 13
      Then it is set aside with no neglect or deed written
      And on day 17 the outlaw is laid in its turn

      Examples:
        | hindrance        |
        | besieged         |
        | held by an enemy |

    # test: DutyRoundUseCaseTests.Execute_SetsAsideADutyAtAVillageRaidedOrLooted_WithoutBlame
    Scenario: A duty at a village raided or looted is set aside without blame
      Given the bailiff's rents are due at Stoneleigh
      When Stoneleigh is being raided or lies looted as the duty lapses
      Then it is set aside and no neglect is counted; otherwise it is neglect

    # test: DutyRoundUseCaseTests.Execute_DischargesADutyOfTheField_WithoutBlameOrPerquisites_WhenNoBandIsAbroadInTheShire
    Scenario: A duty of the field with nobody to fight is discharged without blame
      Given no band of ten or more outlaws is abroad in Warwickshire when the outlaw lapses
      Then it is discharged with no neglect, no deed, and no perquisites

    # test: DutyRoundUseCaseTests.Execute_CountsADutyOfTheField_AsNeglect_WhenABandWasAbroadInTheShire
    Scenario: A duty of the field left undone with outlaws abroad is neglect
      Given a band of outlaws is abroad in Warwickshire when the outlaw lapses
      Then it is neglect

    # test: DutyTidingWordsTests.Of_ADutyOfTheFieldWithNobodyToFight_SaysItIsDischargedWithoutBlame
    Scenario: The map says when nobody was to be found
      Then it reads "No outlaws were to be found in warwickshire; your duty as Sheriff of warwickshire is discharged without blame, and without its perquisites."

    # test: DutyTidingWordsTests.Of_ADutySetAside_SaysWhatHinderedIt_AndThatItIsNoBlame
    Scenario: The map says why a duty was set aside
      Then it names the siege, the raid or the enemy's hold, and says another will be laid in its turn

    # test: DutyRoundUseCaseTests.LapseNow_LapsesTheOpenDuty_AsTheRoundWouldOnItsDay
    Scenario: A duty can be lapsed at once for testing
      When the console lapses the open duty
      Then it is neglected, and a second lapse finds nothing open

  # ---------------------------------------------------------------------------------------------
  # Offices lost, got back, and saved
  # ---------------------------------------------------------------------------------------------

  Rule: A duty of an office gone is dropped unspoken; an office got back starts afresh; old saves start clean

    # test: DutyRoundUseCaseTests.Execute_DropsTheDutyOfAnOfficeLost_Unspoken
    Scenario: The duty of an office lost is dropped without a word
      Given the player loses the shrievalty with a duty open
      When the daily round comes
      Then nothing is told, and neither duty nor cycle is left

    # test: DutyRoundUseCaseTests.Execute_DropsTheCycle_OfAnOfficeLostAndGotBackOnTheSameDay
    Scenario: An office lost and got back within one day starts afresh
      Given the player neglected a duty, lost the shrievalty and got it back the same day
      Then neither duty nor cycle is left from before

    # test: DutyRoundUseCaseTests.Execute_DropsTheDutyAndCycle_OfAnOfficeGivenStraightToAnotherHouse
    Scenario: An office given straight to another house takes its duty with it
      When York gives the shrievalty to Beaumont with the player's duty open
      Then neither duty nor cycle is left

    # test: DutyRegistrationsTests.Build_TellsTheDutiesWhenAnOfficeIsVacated
    Scenario: The module tells the duties when an office is vacated
      Then an office vacated through the register takes its cycle with it

    # test: DutyRoundUseCaseTests.Execute_StartsAfresh_ForAnOfficeLostAndGotBack
    Scenario: An office got back starts its duties afresh
      Given the player neglected a duty, lost the office and got it back on day 14
      When the daily round comes on day 15
      Then no duty is open, no neglect is counted, and the first is laid on day 17

    # test: DutyRoundUseCaseTests.Execute_StartsAnOldOfficeOfASaveMadeBeforeDuties_AFewDaysFromNow
    Scenario: An office of a save made before duties starts a few days from now
      Given the player has held the shrievalty since day 0
      When the first daily round comes on day 100
      Then the first duty is laid on day 103

    # test: DutyRegistryTests.Read_RestoresTheDutiesAndCyclesWritten_CaseAndAll
    Scenario: The duties are saved with their case
      Then a duty with its case, and a cycle, read back as they were written

    # test: DutyRegistryTests.Read_OfASaveMadeBeforeDuties_HoldsNone
    Scenario: A save made before duties holds none
      Then nothing is loaded

    # test: DutyRegistryTests.Read_LeavesOutADutyOfAKindThisBuildDoesNotKnow
    Scenario: A duty of an unknown kind is left out
      Then only the known duty is loaded

    # test: DutyRegistryTests.JudgementRoll_LoadsAnOldSaveWithoutOffices_AsEmpty
    Scenario: An older roll of judgements loads as none
      Then a save whose roll names no office loads with an empty roll

    # test: DutyRegistryTests.JudgementRoll_RestoresWhatWasWritten_AndKeepsOnlyTheNewest
    Scenario: The duties of each office are saved, the newest twenty
      Then twenty-five judgements read back as the newest twenty

    # test: DutyRegistryTests.Build_SavesEveryStateUnderAKeyOfItsOwn_TheDutiesIncluded
    Scenario: The duties are saved under keys of their own
      Then AffinitiesDuties and AffinitiesJudgements are among the saved keys, and no two keys are alike

  # ---------------------------------------------------------------------------------------------
  # The numbers
  # ---------------------------------------------------------------------------------------------

  Rule: The numbers of the duties are in one rules class

    # test: DutyDeedTariffTests.FavourFor_PricesTheDeedsOfDuty_AsTheDutyRulesSay
    Scenario Outline: The deeds of duty are priced by the duty rules
      Then a "<deed>" is worth <favour> favour

      Examples:
        | deed               | favour |
        | DutyDone           | 4      |
        | DutyNeglected      | -6     |
        | LordsManMaintained | 5      |
        | LordsManFailed     | -5     |
        | JusticeSold        | -8     |

    # test: DutyDeedTariffTests.DeedTariff_HasOneConstructor_ThatTakesItsRules
    Scenario: The tariff has one way to be made, from its rules
      Then the deed tariff is made only from the duty and muster rules

    # test: DutyDeedTariffTests.FavourFor_ReadsTheDutyRulesItIsGiven
    Scenario: The tariff reads the rules it is given
      Then with a duty worth 7 the tariff pays 7

    # test: DutyRegistrationsTests.Build_PricesTheDeedsOfDuty_WithTheOneSetOfDutyRules
    Scenario: The module prices duty deeds by its one set of duty rules
      Then the tariff and the rules agree

    # test: DutyDeedTariffTests.PerquisitesOf_PaysEachOfficeItsSum
    Scenario Outline: Each office has its perquisites
      Then the <office> receives <denars> denars for each duty done

      Examples:
        | office             | denars |
        | Bailiff            | 150    |
        | Steward            | 400    |
        | Constable          | 400    |
        | JusticeOfThePeace  | 300    |
        | Sheriff            | 600    |
        | WardenOfTheMarches | 600    |

  # ---------------------------------------------------------------------------------------------
  # Words
  # ---------------------------------------------------------------------------------------------

  Rule: The player reads what each duty asks, earns and costs

    # test: DutyWordsTests.Task_SaysWhatTheDutyAsks
    Scenario: Each duty says what it asks
      Then the county court reads "hold the county court at Warwick"

    # test: DutyWordsTests.MenuOption_NamesTheDutyAndTheOffice
    Scenario: The menu option names the duty and the office
      Then it reads "Hold the county court (your duty as Sheriff of Warwickshire)"

    # test: DutyWordsTests.RowOfTheOfficesPage_SaysTheDay_WhatItEarns_AndWhatLeavingItCosts
    Scenario: The Offices page row says the day, what it earns and what leaving it costs
      Then it reads "Duty: hold the county court at Warwick" and warns when the last one lapsed

    # test: DutyWordsTests.Stakes_SpeaksOfThePerquisitesAlone_WhenNobodysFavourIsMoved
    Scenario: With no patron only the perquisites are spoken of
      Then it reads "Done, it pays 600 denars."

    # test: DutyChoiceWordsTests.Text_SetsOutTheDuty_ItsDay_AndTheCase
    Scenario: The window sets out the duty, its day and its case
      Then it reads "Your duty as Sheriff of Warwickshire is to hold the county court at Warwick, before ..."

    # test: DutyChoiceWordsTests.Label_OfTheAudit_SaysWhatMakingGoodTheShortfall_NamingTheClerk_AndPickingsBring
    Scenario: The ways of the audit say what they cost and earn
      Then "Make good the shortfall yourself: you pay 300 denars; 400 denars from the office, +4 favour with York."
      And "Name the clerk who took it: 400 denars, +2 favour with York; Giles thinks the less of you."
      And "Take your pickings from the rolls: 800 denars, no favour with York; take them often and you will be known to be corrupt."
      And the window says "The accounts are short."

    # test: DutyChoiceWordsTests.Label_OfTheRents_SaysWhatRemittingThePoorsRents_GatheringAll_AndPickingsBring
    Scenario: The ways of the rents say what they cost and earn
      Then "Remit the rents of the poor: 150 denars, -2 favour with York; the headman thinks the better of you."
      And "Gather all the rents due: 150 denars, +4 favour with York."

    # test: DutyChoiceWordsTests.Label_OfFoodAndMen_SaysHowManyAreAsked_AndHowManyThePlayerHas_WithTheReasonWhenTooFew
    Scenario: Food and men say how many are asked and had
      Then "Leave your 10 least seasoned men" is greyed with "(you have 3 to spare)", and its hint says "Your companions, the wounded and prisoners are not given."

    # test: DutyChoiceWordsTests.Label_OfTheWalls_SaysWhatPayingCosts_AndThatReportingEarnsNoFavour
    Scenario: The walls say what paying costs
      Then paying is greyed with "The repair costs 1000 denars, and you have 600."

    # test: DutyChoiceWordsTests.Done_TellsWhatTheDutyBrought
    Scenario: The player is told what a duty brought
      Then "Your duty as Constable of Kenilworth is done. You pay 1000 denars toward the works of Kenilworth. You receive 400 denars. Your favour with York rises by 4, to 4."

    # test: DutyChoiceWordsTests.Done_NamesWhomTheJudgementFoundFor_AndEveryChangeItMade
    Scenario: A judgement done names whom it found for, and every change it made
      Then "Your duty as Sheriff of Warwickshire is done: you find for Clinton. You receive 1100 denars: 600 from the office and 500 from Clinton. Your favour with York does not move; it stands at 0. Your favour with Beauchamp falls by 5. Clinton thinks the better of you (+5). Beaumont thinks the less of you (-5)."

    # test: DutyChoiceWordsTests.Done_OfTheClerkNamed_SaysWhoThinksTheLessOfThePlayer
    Scenario: The clerk named, the notable thinks the less of the player
      Then "... Your favour with York rises by 2, to 2. Giles thinks the less of you (-5)."

    # test: DutyChoiceWordsTests.Refusal_SaysWhyTheDutyWasNotDone
    Scenario: A refusal says why
      Then "You carry 0 measures of food; 20 are asked."

    # test: CaseWordsTests.Describe_SaysWhoIsAtLawOverWhat_AndWithWhomTheRightSeemsToLie
    Scenario: A case says who is at law over what, and where the right lies
      Then "Beaumont and Clinton are at law over the mill at Stoneleigh. The right seems to lie with Beaumont."

    # test: CaseWordsTests.Describe_SaysWhatThePlayersLordWouldHaveOfIt
    Scenario: A case says what the player's lord would have
      Then it ends "Beauchamp would see his man Clinton win."

    # test: CaseWordsTests.Judgement_AsTheRightLies_SaysTheFavourItEarns_AndWhoThinksTheLessOfThePlayer
    Scenario: A just judgement says what it earns
      Then "Find for Beaumont, with whom the right lies: +4 favour with York, 600 denars from the office; Clinton thinks the less of you."

    # test: CaseWordsTests.Judgement_AgainstTheRight_SaysTheDouceur_AndThatTheShireWillTalk
    Scenario: A sold judgement says the douceur and the talk
      Then "Find for Clinton, against the right: Clinton pays you 500 denars and thinks the better of you, ..."

    # test: CaseWordsTests.Judgement_AgainstTheRight_WarnsOfTheHabit_AndWhatTheLordWouldHave
    Scenario: A sold judgement warns of the habit and of the lord
      Then it says "you are known to be corrupt in this office: -8 favour with York" and "Beauchamp sees his man win: +5 favour with him."

    # test: CaseWordsTests.Describe_WhenTheLordsOwnHouseIsAParty_SaysHeWouldSeeHisOwnCauseWin
    Scenario: A case says the lord would see his own cause win
      Then it ends "Clinton would see his own cause win."

    # test: CaseWordsTests.Describe_WhenTheLordNoLongerLeans_SaysNothingOfHim
    Scenario: A case says nothing of a lord who no longer leans
      Then it ends "The right seems to lie with Beaumont."

    # test: DutyTidingWordsTests.Of_ADutyLaid_SaysWhatItAsks_ByWhen_AndWhatItEarnsAndCosts
    Scenario: The map tells a duty laid
      Then "Your duty as Sheriff of Warwickshire: hold the county court at Warwick, before ... Ride there and take it up from the town's menu. Done, it earns 4 favour with York and 600 denars; left undone, it costs 6 favour."

    # test: DutyTidingWordsTests.Of_ADutyLaid_SaysWhoseMenuItIsTakenUpFrom
    Scenario: The map says whose menu a duty is taken up from
      Then a duty at Kenilworth says "Ride there and take it up from the castle's menu."
      And a duty at Stoneleigh says "Ride there and take it up from the village's menu."

    # test: DutyTidingWordsTests.Of_ADutyOfTheFieldLaid_SaysToFindABandAndBeatIt
    Scenario: The map says how a duty of the field is done
      Then it says "Find a band in the shire and beat it."

    # test: DutyTidingWordsTests.Of_TheWallsDutyLaid_SaysWhatPayingForTheRepairCosts
    Scenario: The map says what paying for the walls costs
      Then it ends "Paying for the repair yourself costs 1,000 denars."

    # test: DutyTidingWordsTests.Of_ADutyNearItsDay_SaysHowFewDaysRemain
    Scenario: The map warns of a duty near its day
      Then "2 days remain to hold the county court at Warwick, your duty as Sheriff of Warwickshire."

    # test: DutyTidingWordsTests.Of_ADutyHinderedByCaptivity_SaysItIsLaidAgain
    Scenario: The map tells a duty laid again after captivity
      Then "You were held captive, so your duty as Sheriff of Warwickshire is laid on you again: ..."

    # test: DutyTidingWordsTests.LordLeans_TellsThatTheLordsOwnHouseIsAtLaw
    Scenario: The map tells when the lord's own house is at law
      Then "Clinton lets you know that his own house is at law at the county court, and he would see it win."

    # test: DutyTidingWordsTests.Of_ADutyNeglected_SaysTheFavourLost_AndWhatTheNextNeglectWouldCost
    Scenario: The map tells a duty neglected
      Then "... Your favour with York falls to 24. Leave the next one undone and you will be turned out of the office."

    # test: DutyTidingWordsTests.Of_AnOfficeLostForNeglect_SaysWhoTurnedThePlayerOut
    Scenario: The map tells an office lost for neglect
      Then "York has turned you out of the office of Sheriff of Warwickshire for neglect."

    # test: DutyTidingWordsTests.LordLeans_TellsThatThePlayersLordWouldSeeHisManWin
    Scenario: The map tells the lord leaning on the player
      Then "Beauchamp lets you know that Clinton, who wears the same badge as you, should win at the county court."

    # test: DutyTidingWordsTests.RumourWords_TellOfAnOfficerTurnedOut_AndOfAJudgementSold
    Scenario: The talk of the shire tells of an officer turned out and of a judgement sold
      Then "They say York has turned ... out of the place of Sheriff of Warwickshire for neglect."
      And "They say the Sheriff of Warwickshire packed the jury for Clinton."

    # test: DutyTidingWordsTests.DeedWords_NameTheDeedsOfDuty
    Scenario: The ledger names the deeds of duty
      Then "A duty of office done", "A duty of office neglected", "Your lord's man upheld at law", "Your lord's man found against at law", "Known to be corrupt in office"
      And "Your lord's own cause upheld at law", "Your lord's own cause found against at law", "A shortfall laid on the clerk who took it", "The rents of the poor remitted"

  # ---------------------------------------------------------------------------------------------
  # Wiring
  # ---------------------------------------------------------------------------------------------

  Rule: The module wires the duties to the game

    # test: DutyRegistrationsTests.Build_ResolvesTheDuties
    Scenario: The round, the menu, the console and the Offices page rows are wired
      When the module is wired together
      Then each is found, once

    # test: DutyRegistrationsTests.Build_BindsThePortsOfTheDuties_ToTheGameAndTheSavedState
    Scenario: The duties' ports are bound to the saved state and the game
      Then the duties, the judgements, the draw and the party's provisions are the module's own

  # ---------------------------------------------------------------------------------------------
  # The menu, the audit and the rents, the bar of neglect, and cases between tenants
  # ---------------------------------------------------------------------------------------------

  Rule: Every open duty at a settlement has its own menu option, and the menu follows the duties

    # test: DutyAffairsTests.DueAtFor_GivesEveryOpenDutyAtTheSettlement_TheSoonestDueFirst
    Scenario: Two duties due at one town give two menu options
      Given the player is Sheriff of Warwickshire and Steward of Warwick, each with a duty due at Warwick
      Then Warwick's menu offers both, the stewardship's first as it is due sooner
      And Kenilworth's menu offers none

    # test: DutyAffairsTests.Touched_NamesThePlacesWhoseMenuGainedOrLostADuty_ButNotForAWarning
    Scenario: A duty laid or lapsed while the player stands in the menu changes its options at once
      When a duty is laid at Warwick and a warning is given at Kenilworth
      Then Warwick's menu is refreshed and Kenilworth's is not

  Rule: The audit and the rents are choices with a cost

    # test: DoDutyUseCaseTests.Execute_TheAuditsShortfall_MadeGoodFromThePurse_IsADutyDone
    Scenario: The shortfall made good from the purse
      When the steward makes good the shortfall of 300 denars
      Then it is a duty done, with 4 favour with York

    # test: DoDutyUseCaseTests.Execute_TheAuditsShortfall_CannotBeMadeGood_FromAPurseTooLight
    Scenario: A purse too light cannot make good the shortfall
      Then making it good is refused

    # test: DoDutyUseCaseTests.Execute_TheAuditsShortfall_LaidOnTheClerk_EarnsHalfTheFavour_AndTheNotableThinksTheLess
    Scenario: The clerk named
      When the steward names the clerk who took it
      Then York's favour rises by 2 and the notable of Warwick thinks the less of the player

    # test: DoDutyUseCaseTests.Execute_TheClerkNamed_WithNoNotableThere_TheHouseHoldingThePlaceThinksTheLess
    Scenario: The clerk named where there is no notable
      Then the head of the house holding the place thinks the less of the player

    # test: DoDutyUseCaseTests.Execute_TheRentsOfThePoorRemitted_CostThePatronsFavour_AndTheVillageThinksTheBetter
    Scenario: The rents of the poor remitted
      When the bailiff remits the rents of the poor
      Then York's favour falls by 2 and the headman of Stoneleigh thinks the better of the player

    # test: DoDutyUseCaseTests.Execute_TheAudit_IsNoLongerFreeMoney_ItsWaysAreTheShortfallsThree
    Scenario: The audit's ways are the shortfall's three
      Then the audit offers making good, naming the clerk and pickings, and no free way

  Rule: A house turned out for neglect is not heard for that office by that patron for a year

    # test: DutyRoundUseCaseTests.Execute_BarsTheHouseTurnedOut_FromThatOfficeOfThatPatron_ForAYear_AndLiftsTheBarAfter
    Scenario: The bar is laid when the player is turned out, and lifted after a year
      When the player is turned out of the shrievalty on day 27
      Then York will not hear him for it until day 111, and hears him again from that day

    # test: PetitionOfficeUseCaseTests.Execute_RefusesWithBarredForNeglect_WhileThePatronWillNotHearTheHouseForThatOffice
    Scenario: A petition for the office he was turned out of is refused
      Then it is refused as barred for neglect, while another office of the same patron is granted

    # test: PetitionOfficeUseCaseTests.Execute_HearsTheHouseAgain_OnceTheBarIsLifted
    Scenario: Heard again once the bar is lifted
      Then the petition is granted

    # test: PlacesGoingTests.Told_SaysNothingOfAnOffice_WhosePatronTurnedThePlayerOutOfItForNeglect
    Scenario: No lord tells of the barred office as a place going
      Then the office is not among the places going

    # test: PetitionBarRegistryTests.Read_RestoresEveryBarThatWasWritten
    Scenario: The bars survive a save
      Then each bar is read back with its day

    # test: PetitionBarRegistryTests.Read_OfASaveFromBeforeThereWereBars_LoadsNone_AndSkipsABrokenLine
    Scenario: An older save loads with no bar
      Then no house is barred

  Rule: A case never repeats the last, and tenants go to law when houses cannot

    # test: LayDutyUseCaseTests.Execute_NeverSeatsTheNextCase_AtTheSamePlace_OrOverTheSameThing_AsTheLast
    Scenario: The next case is at another place, over another thing
      Given the shire has the towns of Warwick and Coventry
      When two county courts are laid one after the other
      Then the second is at the other town and over another thing

    # test: CourtCasesTests.Draw_NeverRepeatsTheThingOfTheLastCase
    Scenario: The thing of the last case is never drawn again
      Then no case after one over the mill is over the mill

    # test: CourtCasesTests.Draw_SetsTheTenantsOfTwoVillagesAtLaw_WhenNoHouseCouldBe
    Scenario: No house could be at law
      Given the shire has the villages of Stoneleigh and Ashow and only the player's house holds anything
      Then the tenants of Ashow and of Stoneleigh are at law, with no lord to lean

    # test: CourtCasesTests.Draw_SetsTheTenantsAtLaw_ByADraw_WhenOneHouseAloneCouldBe
    Scenario: One house alone could be at law
      Then a draw decides between that house against the commons and the tenants

    # test: JudgeCaseUseCaseTests.Execute_ACaseBetweenTenants_SoldForAGift_IsCorrupt_ButMovesNoHouse
    Scenario: Tenants' judgement sold for a gift
      Then the player receives 100 denars in kind, it is a corrupt act, and no house's regard moves

    # test: JudgeCaseUseCaseTests.Execute_ACaseBetweenTenants_JudgedAsTheRightLies_IsADutyDone
    Scenario: Tenants' case judged as the right lies
      Then it is a duty done

    # test: DutyRegistryTests.Read_RestoresACaseBetweenTenants_AndTheLastCaseOfACycle
    Scenario: A tenants' case and the last case survive a save
      Then both are read back

    # test: DutyRegistryTests.Read_OfASaveMadeBeforeTenantsWentToLaw_TakesEveryCaseAsBetweenHouses
    Scenario: An older save's cases are between houses
      Then the case read is not between tenants

    # test: JudgeCaseUseCaseTests.Execute_WhenTheLordsOwnHouseIsFoundAgainst_TheCauseSaysHisOwnCause
    Scenario: The lord's own cause found against
      Then the deed is "Your lord's own cause found against at law"
