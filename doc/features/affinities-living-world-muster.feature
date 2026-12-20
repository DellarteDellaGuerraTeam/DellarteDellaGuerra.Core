# Affinities in the living world: the muster, when a lord calls out his affinity.
#
# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `Bannerlord.Affinities.Tests` (src/submodules/Affinities, folder Mustering), and are not run by a
# Gherkin runner. Parties riding on the map can only be seen in a live game; the tests pin the
# rules that decide who rides and the words the player reads, which the game layer only gathers
# and places.
#
# Vocabulary: a "house" is a clan; "called" houses are those a lord's muster names; "the player's
# lord" is the lord whose livery the player wears.

Feature: The muster

  # ---------------------------------------------------------------------------------------------
  # Calling a muster
  # ---------------------------------------------------------------------------------------------

  Rule: A lord at private war calls out every house he retains for a fortnight

    # test: CallMusterUseCaseTests.CallForFeud_CallsEveryRetainerForAFortnight_WhenTheLordLeadsAPrivateWar
    Scenario: Warwick at feud with Willoughby calls out his men
      Given Warwick retains Beaumont and Clinton and leads a private war against Willoughby
      When Warwick calls out his affinity on day 10
      Then Beaumont and Clinton are called until day 24, against Willoughby

    # test: CallMusterUseCaseTests.CallForFeud_CallsNobody_WhenTheLordIsAtPeace
    Scenario: A lord at peace calls nobody out
      Given Warwick retains Beaumont and is at peace
      Then no muster is called

    # test: CallFeudMustersUseCaseTests.Execute_CallsOutEveryLordAtPrivateWarWhoRetainsHouses
    Scenario: The daily round calls out only the lords at private war
      Given Warwick, at private war, and Percy, at peace, each retain a house
      When the day passes
      Then Warwick's men are called out and Percy's are not

    # test: CallFeudMustersUseCaseTests.Execute_CallsNobodyTwice_WhileAMusterRuns
    Scenario: A lord's men are not called twice at once
      Given Warwick's men are out
      When the next day passes
      Then no second muster is called

    # test: CallFeudMustersUseCaseTests.Execute_WaitsAFortnightAfterAMusterEnded_BeforeCallingTheSameLordsMenAgain
    Scenario: A lord still at war rests his men a fortnight before calling them again
      Given Warwick's muster ended on day 24 and his war goes on
      Then he does not call them on day 37
      And he calls them again on day 38

    # test: CallFeudMustersUseCaseTests.Execute_LeavesThePlayersHouseToCallItsOwnMen
    Scenario: The player's house is never called out for him
      Given I lead a private war and retain a house
      When the day passes
      Then my men are not called out unless I call them

    # test: CallMusterUseCaseTests.CallForFeud_TellsTheTalkOfTheShire
    Scenario: The talk of the shire hears of the muster
      When Warwick calls out his affinity against Willoughby
      Then the talk of the shire is told of it

  # ---------------------------------------------------------------------------------------------
  # Who rides
  # ---------------------------------------------------------------------------------------------

  Rule: A called house's party rides to its lord unless something holds it back

    # test: MusterRideTests.Judge_SendsACalledPartyToItsLord_WhenNothingHoldsItBack
    Scenario: A free party rides to its lord
      Given Beaumont is called and his party is free, 40 map units from Warwick in the field
      Then Beaumont's party rides to Warwick and escorts him

    # test: MusterRideTests.Judge_LetsAPartyBe_InAnArmyBesiegingDefendingItsSeatOrHeld
    Scenario: A party in an army, at a siege, defending its seat or held prisoner stays where it is
      Given Beaumont is called
      When his party is in the realm's army, besieging, defending a besieged seat or its leader is held
      Then it does not ride to Warwick

    # test: MusterRideTests.Judge_LetsAPartyBe_WhenItsLordLeadsNoPartyOrIsShutInABesiegedPlace
    Scenario: A party does not ride to a lord who leads no party or is shut in a siege
      Given Beaumont is called
      When Warwick is a prisoner, leads no party, or is inside a besieged town
      Then Beaumont's party goes about its business
      But when Warwick is in a town at peace, Beaumont rides into it after him

    # test: MusterRideTests.Judge_JudgesTheReachOnTheWayThere_AndSendsNobodyWhereThereIsNoWay
    Scenario: The reach is the length of the road, not the straight line
      Given Beaumont is called and Warwick is across an estuary
      When the way round is longer than 150 map units, or there is no way
      Then Beaumont's party does not ride

    # test: MusterRideTests.Judge_SendsNobodyToALordHisRealmIsAtWarWith
    Scenario: No house rides to a lord its realm is at war with
      Given Beaumont's realm went to war with Warwick's before the round ended the indenture
      Then Beaumont's party does not ride to Warwick

    # test: MusterRideTests.Judge_SendsAPartyShortOfFoodOrOfMen_ToSeeToItsNeedsFirst
    Scenario: A party short of food or men sees to its needs first
      Given Beaumont is called
      When his party's food lasts fewer than 3 days, or it has fewer men than the game asks of a party called to an army
      Then it is judged "short of food" or "short of men" and does not ride

    # test: MusterRideTests.Judge_BringsAPartyThatBrokeOffForFoodBack_OnlyWithEightDaysOfFood
    Scenario: A party that broke off for food comes back only well fed
      Given Beaumont's party broke off from Warwick short of food
      When its food lasts 5 days
      Then it is still short of food
      And with 8 days of food it rides again

    # test: MusterRideTests.Judge_LeavesAPartyInABattleToFightIt
    Scenario: A party in a battle is left to fight it
      Given Beaumont's party is in a battle
      Then the muster judges it "in a battle" and gives it no order

  Rule: A called party is ordered to its lord and held to him, not merely tempted

    # test: MusterEscortsTests.Decide_SetsAFreePartyOut_AndHoldsItToItsLord
    Scenario: A free party sets out within the hour
      Given Beaumont is called and his party is free
      When the hour passes
      Then his party is ordered to escort Warwick and held to it
      And the log reads "Affinities muster: <party> of beaumont sets out to ride with warwick (40 map units of travel)"

    # test: MusterEscortsTests.Decide_KeepsAPartyThatRidesWithItsLord_OnEveryHourAfter
    Scenario: A riding party is kept with its lord
      Given Beaumont's party rides with Warwick
      When the hours pass
      Then its order is kept, and given again if the game moved it

    # test: MusterEscortsTests.Decide_BreaksOff_WhenAReasonNowKeepsARidingPartyAway_AndSaysWhy
    Scenario: A riding party breaks off for a reason the rules give
      Given Beaumont's party rides with Warwick
      When its food runs short
      Then it is let go, and the log reads "... breaks off from warwick: short of food"

    # test: MusterEscortsTests.Decide_BringsAPartyBack_WhenTheReasonItBrokeOffForIsGone
    Scenario: A party that broke off comes back when the reason is gone
      Given Beaumont's party broke off to join the realm's army
      When the army releases it
      Then it is ordered back to Warwick, and the log reads "... comes back to ride with warwick"

    # test: MusterEscortsTests.Decide_LeavesAPartyNeverFreeToRide_ToTheGame
    Scenario: A party never free to ride is left alone
      Given Beaumont's party is too far from Warwick
      Then it is given no order until it is free

    # test: MusterEscortsTests.Decide_LeavesAPartyInABattleAsItIs_UntilTheBattleIsOver
    Scenario: A held party fights its battle and rides on
      Given Beaumont's party rides with Warwick and falls into a battle
      Then it is held to Warwick still and keeps riding with him after

    # test: MusterEscortsTests.Decide_LetsAPartyGo_WhenItsHouseIsNoLongerCalled
    # test: MusterEscortsTests.ReleaseAllBut_LetsGoEveryHeldPartyNoLongerCalled_WhenTheMusterEnds
    Scenario: The muster ends and the parties go about their business
      Given Beaumont's and Clinton's parties ride with Warwick
      When the muster ends, or Beaumont is sent home
      Then each party no longer called is let go and thinks again at its next hour

    # test: MusterEscortsTests.Forget_LetsGoOfEveryParty_ForAnotherCampaign
    Scenario: Another campaign starts with nobody held
      When another campaign is loaded
      Then no party is held, and the free called parties set out again

    # test: EscortSightingTests.Sight_SaysAPartyRidesWithItsLord_WhenItEscortsHimAtHisSideOrInHisTown
    # test: EscortSightingTests.Sight_SaysAPartyRidesToItsLord_WhenItEscortsHimFromAfar
    # test: EscortSightingTests.Sight_SaysAPartyIsElsewhere_WhenItsOwnOrdersAreAnythingButEscortingItsLord
    # test: MusterWordsTests.Sight_SaysWhatAPartyIsTrulyDoing
    Scenario: affinities.musters tells what each party truly does
      When I type "affinities.musters"
      Then each called party reads "with their lord", "riding to their lord" or "kept away by other business", by its own orders

    # test: NoteMusterRiderUseCaseTests.Execute_WritesDownACalledHouseSentToItsLord_Once
    # test: NoteMusterRiderUseCaseTests.Execute_WritesDownNothing_ForAHouseNotCalledOrALordWithNoMuster
    Scenario: A house sent riding is written down as having ridden
      Given Beaumont is called
      When his party is sent riding to me
      Then the muster writes down that Beaumont rode

    # test: MusterRideTests.Judge_NeverOrdersThePlayersOwnParty_NorAHouseNotCalled
    Scenario: The player's own party is never sent anywhere
      Given I wear Warwick's livery and he calls out his affinity
      Then nothing moves my party or my house's parties

  # ---------------------------------------------------------------------------------------------
  # The player as a lord
  # ---------------------------------------------------------------------------------------------

  Rule: The player calls out his men by riders or one house face to face

    # test: MusterAffairsTests.CallAll_SendsRidersToEveryRetainer_AndSaysUntilWhen
    Scenario: Sending riders from a settlement
      Given I retain Beaumont and Clinton
      When I choose "Send riders to call out your affinity" on day 10
      Then I am told "Riders go out to your 2 retainers, Beaumont and Clinton. They will ride with you until <day 24>."

    # test: CallMusterUseCaseTests.CallGeneral_CallsEveryHouseOfThePlayersLivery_AndJoinsThoseCalledOneByOne
    Scenario: A general call takes in the houses already called one by one
      Given I have called Beaumont alone
      When I send riders to all my men
      Then Beaumont and Clinton are both called for a fresh fortnight

    # test: CallMusterUseCaseTests.CallGeneral_IsRefused_WithinTwentyEightDaysOfTheLastGeneralCall
    # test: MusterAffairsTests.WhyNotCallAll_SaysWhenTheNextCallCanGoOut_WithinTwentyEightDays
    Scenario: One general muster in 28 days
      Given I called out my affinity on day 10
      When I would send riders again on day 30
      Then the option is greyed: "Another call can go out in 8 days."

    # test: CallMusterUseCaseTests.CallGeneral_MayBeCalledAgainAtOnce_WhileThePlayerLeadsAPrivateWar
    Scenario: At private war the player may call his men whenever he will
      Given I lead a private war and my last muster ended yesterday
      Then I may send riders again

    # test: CallMusterUseCaseTests.CallGeneral_IsRefused_WhenThePlayerRetainsNobodyOrHasCalledThemAll
    # test: MusterAffairsTests.WhyNotCallAll_SaysTheAffinityIsOutAlready_WhileEveryHouseIsCalled
    Scenario: Nobody to call, or all called already
      Given every house I retain is called out
      Then the option is greyed: "Your affinity is called out already. It stands until <day 24>."

    # test: CallMusterUseCaseTests.CallOne_CallsOneHouseOfThePlayersLivery_WithoutCountingAsAGeneralCall
    # test: MusterAffairsTests.CallOne_IsAnsweredByTheHeadOfTheHouse
    Scenario: Calling one house in talk
      Given I retain Beaumont
      When I tell Beaumont "Ride with me. I have need of you."
      Then he answers "I will ride with you, my lord."
      And my next general muster is not put off by it

    # test: CallMusterUseCaseTests.CallOne_IsRefused_ForAHouseOfAnotherLivery
    Scenario: A house of another's livery cannot be called
      Given Beaumont wears Warwick's livery
      Then I cannot call Beaumont out

    # test: MusterAffairsTests.SendHome_SaysOnlyThatTheHouseGoesHome_WhenItFoughtAtHisSide
    # test: NoteMusterBattleUseCaseTests.Execute_NotesTheCalledHousesThatStandOnTheirLordsSide
    Scenario: Giving a house leave to go home after a battle
      Given Beaumont is called and fought on my side
      When I tell him "You have my leave to go home."
      Then I am told "Beaumont goes home."

  Rule: Men called out who see no battle think the less of the player

    # test: EndMusterUseCaseTests.End_CostsThePlayerAPointOfGoodLordshipForEachHouseThatSawNoBattle
    Scenario: The muster ends with some houses idle
      Given I called out Beaumont, Clinton and Grey, all three rode to me, and only Clinton fought beside me
      When the muster ends
      Then my name for good lordship falls by 2
      And I am told "Your muster is over. Beaumont and Grey saw no fighting at your side and think the less of you for it. Your name for good lordship is now 48."

    # test: MusterWordsTests.MusterOver_GivesOneIdleHouseASingularVerb
    Scenario: One idle house takes a singular verb
      Given only Beaumont of my men saw no fighting at my side
      When the muster ends
      Then I am told "Your muster is over. Beaumont saw no fighting at your side and thinks the less of you for it. ..."

    # test: MusterAffairsTests.SendHome_SaysTheHouseThinksTheLessOfHim_WhenItSawNoBattle
    # test: EndMusterUseCaseTests.SendHome_JudgesThatHouseAlone_AndEndsTheMusterWithTheLast
    Scenario: A house sent home before it saw a battle is judged as it goes
      Given Beaumont is called, rode to me and has not fought
      When I give him leave to go home
      Then my name falls by 1 and I am told he thinks the less of me for it

    # test: NoteMusterBattleUseCaseTests.Execute_NotesNothing_WhenTheLordIsNotOnThatSide
    Scenario: A battle without the lord does not count
      Given Beaumont fights a battle that I am not in
      Then he has still seen no battle at my side

    # test: EndMusterUseCaseTests.End_DoesNotCountAHouseThatWasNeverFreeToRide
    Scenario: A house never free to ride is not held against the player
      Given I called out Beaumont and Clinton, and Beaumont was held in the realm's army throughout
      When the muster ends with no battle
      Then only Clinton thinks the less of me and my name falls by 1

    # test: EndMusterUseCaseTests.End_DoesNotCountAHouseThatHasLeftTheLivery
    Scenario: A house that left the livery is not counted
      Given Beaumont left my livery during the muster
      When the muster ends
      Then my name does not fall for him

    # test: EndMusterUseCaseTests.End_DoesNotJudgeALordAtPrivateWar
    Scenario: A lord at private war is not judged for idle men
      Given Warwick's men stood out for his war and saw no battle
      When the muster ends
      Then his name for good lordship is unchanged

  Rule: A muster ends at its fortnight or when its cause is gone

    # test: EndMusterUseCaseTests.EndDue_EndsAMuster_WhenItsFortnightIsOut
    Scenario: The fortnight runs out
      Given Warwick called his men on day 10
      Then the muster stands on day 23 and ends on day 24

    # test: EndMusterUseCaseTests.EndDue_EndsAMusterEarly_WhenItsPrivateWarIsOver
    Scenario: The war ends first
      Given Warwick's private war ends on day 11
      Then his muster ends that day

    # test: EndMusterUseCaseTests.EndDue_EndsAMusterEarly_WhenTheLordsHouseIsGone
    Scenario: The lord's house is gone
      Given the house that called the muster is destroyed
      Then the muster ends

  # ---------------------------------------------------------------------------------------------
  # The player as a retainer
  # ---------------------------------------------------------------------------------------------

  Rule: The player is summoned by his lord and answers by coming to him within 5 days

    # test: CallMusterUseCaseTests.CallForFeud_SummonsThePlayerToAnswerInFiveDays_WhenHeWearsTheLordsLivery
    # test: MusterWordsTests.Summoned_TellsThePlayerToJoinHisLordWithinFiveDays
    Scenario: The summons
      Given I wear Warwick's livery
      When Warwick calls out his affinity on day 10
      Then I am told "Warwick calls out their affinity. Join the company of Warwick within 5 days."

    # test: AnswerSummonsUseCaseTests.Execute_AnswersTheSummonsWithSixFavour_WhenThePlayerComesWithinReachInTime
    # test: MusterWordsTests.AnsweredAndShirked_GiveTheFavourAfter
    Scenario: Coming in time
      Given I have 30 favour with Warwick and he has summoned me
      When I come within reach of his party before day 15
      Then I am told "You answer the call to arms of Warwick. Your favour with them is now 36."

    # test: AnswerSummonsUseCaseTests.Execute_JudgesTheAnswerOnce
    Scenario: An answer is judged once
      Given I have answered Warwick's summons
      When I stay in his company
      Then no more favour is given for it

    # test: AnswerSummonsUseCaseTests.Execute_WaitsForThePlayer_UntilFiveDaysHavePassed
    Scenario: The summons waits five days
      Given Warwick summoned me on day 10
      Then nothing is held against me before day 15

    # test: AnswerSummonsUseCaseTests.Execute_CostsEightFavourAndIsRemembered_WhenThePlayerDoesNotCome
    Scenario: Not coming
      Given Warwick summoned me on day 10 and I stay away
      When day 15 comes
      Then my favour with Warwick falls by 8 and I am told "You did not answer the call to arms of Warwick in time."

    # test: AnswerSummonsUseCaseTests.Execute_GivesBackTheTime_WhileTheLordCannotBeJoined
    Scenario: Days in which the lord could not be reached do not count
      Given Warwick summoned me on day 10
      And from day 11 to day 14 he was a prisoner, without a party or shut in a siege
      Then I have until day 18 to come

    # test: AnswerSummonsUseCaseTests.Execute_GivesBackTheTime_WhileThePlayerIsHeld
    Scenario: Days I am held prisoner do not count
      Given Warwick summoned me on day 10 and I am held until day 13
      Then nothing is held against me, and I have until day 18

    # test: AnswerSummonsUseCaseTests.Execute_MovesTheDayBackByFiveDaysAtMost_SoASummonsCannotBePutOffForEver
    Scenario: The day to answer moves back by five days at most
      Given Warwick summoned me on day 10 and could not be joined until day 19.9
      Then I have until day 20 and no later
      And on day 20 I have shirked the summons

    # test: AnswerSummonsUseCaseTests.Execute_JudgesNothing_WhenTheMusterIsOverBeforeTheDailyRoundEndsIt
    Scenario: A muster over between two rounds judges nobody
      Given Warwick's war ends a few hours before my day to answer
      Then I am not fined at the deadline
      And the round lapses my summons with nothing held against me

    # test: AnswerSummonsUseCaseTests.Execute_ReleasesTheSummons_WhenThePlayerHasLeftTheLordsLivery
    Scenario: A man who has left the livery owes nothing
      Given I leave Warwick's livery while summoned
      Then nothing is held against me

    # test: EndMusterUseCaseTests.End_LapsesThePlayersSummons_WhenItIsStillAwaited
    Scenario: The muster ends before the five days
      Given Warwick's war ends two days after he summoned me
      Then my summons lapses and I am told nothing is held against me

    # test: MusterAffairsTests.LordSays_TellsTheSummonedPlayerToComeByTheDay_ThenThanksHim
    Scenario: The lord speaks of the summons in talk
      Given Warwick has summoned me
      When I say to him "You sent for me, my lord."
      Then he says "I have called out my affinity. Ride in my company, and do not be later than <day 15>."
      And after I have answered he says "You came when I called. I do not forget it."

    # test: MusterWordsTests.Address_HailsALadyAsMyLady_AndALordAsMyLord
    # test: MusterAffairsTests.CallOne_IsAnsweredByTheHeadOfTheHouse
    Scenario: Lords and ladies are hailed as such
      Given I am a woman and I call Beaumont out
      Then Beaumont answers "I will ride with you, my lady."
      And to a lady who is my lord I say "You sent for me, my lady."

    # test: MusterAffairsTests.LordSays_ReproachesAPlayerWhoShirkedHisMuster_ForTwentyEightDays
    Scenario: The lord's reproach
      Given I did not answer Warwick's summons
      When I speak to him within 28 days
      Then he says "I called out my affinity, and you did not come. I will remember it."

    # test: MusterAffairsTests.LordSays_Nothing_ToAPlayerWhoIsNotHisMan
    Scenario: A lord says nothing of musters to a man not his
      Given I do not wear Warwick's livery
      Then the line "You sent for me, my lord." is not offered to him

  # ---------------------------------------------------------------------------------------------
  # Saving and testing
  # ---------------------------------------------------------------------------------------------

  Rule: The musters are saved with the campaign

    # test: MusterRollTests.WriteThenRead_KeepsTheMustersAndWhatIsRememberedOfThePast
    Scenario: A load brings the musters back
      Given Warwick's muster is running, I called my own men on day 11 and I shirked Percy's muster
      When I save and load
      Then all of it is as it was

    # test: MusterRollTests.Read_TakesAMusterLineWrittenBeforeRidersWereKept_AsNobodyRiddenYet
    Scenario: A muster saved before riders were written down
      When I load such a muster
      Then nobody has ridden yet and the summons is weighed from the muster's first day

    # test: MusterRollTests.Read_ForgetsEverything_ForASaveMadeBeforeMusters
    Scenario: A save from before musters
      When I load a save made before musters existed
      Then nobody's men are out and nothing is remembered

    # test: MusterRegistrationsTests.Build_TellsTheTalkOfTheShireOfEveryMuster
    Scenario: The talk of the shire hears of musters
      When the module is wired together
      Then every muster called is told to the talk of the shire

    # test: DutyDeedTariffTests.FavourFor_ReadsTheMusterRulesItIsGiven
    Scenario: The favour of a summons answered or ignored is one of the muster's numbers
      Given the muster rules give +9 for a summons answered and -3 for one ignored
      Then the deed tariff prices "A call to arms answered" at 9 and "A call to arms not answered" at -3

    # test: MusterGossipTests.Called_TellsTheTalkOfTheShire_WhoCalledAndAgainstWhom
    Scenario: A muster for a private war becomes a rumour of the lord's realm
      Given Warwick of England is at private war with Willoughby
      When Warwick calls out the affinity
      Then the talk of England has a rumour that Warwick called out the affinity against Willoughby

    # test: RumourWordsTests.Sentence_TellsOfAMusterCalled_AndWhomItRidesAgainst
    Scenario: What people say of a muster
      When a lord tells me the news of a muster
      Then I hear "They say Warwick has called out the affinity against Willoughby."

    # test: CallMusterUseCaseTests.CallStaged_CallsTheRetainersOfALordAtPeace_ForTheDaysAsked
    Scenario: A test stages a muster for a lord at peace
      When I type "affinities.muster_call warwick 2" on day 10
      Then Warwick's retainers are called until day 12

    # test: MusterRegistrationsTests.Console_GivesItsUsage_WithoutALord
    Scenario: The console commands say how they are used
      When I type "affinities.muster_call" with no lord
      Then I read "Usage: affinities.muster_call <lordClanId> [days]"
