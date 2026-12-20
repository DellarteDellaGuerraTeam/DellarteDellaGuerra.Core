# Affinities in the living world: things come to you. Quarrels between neighbours, and the
# messengers who bring quarrels, lords' offers and houses seeking the player's fee.
#
# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `Bannerlord.Affinities.Tests` (src/submodules/Affinities, folder Quarrels), and are not run by a
# Gherkin runner. The moment a messenger is shown can only be seen in a live game; the tests pin
# the rules, what each messenger says and what each answer does, which the game layer only shows.
#
# Vocabulary: a "house" is a clan. The world of the tests: Warwickshire, with the town Warwick, the
# castle Kenilworth and the village Stoneleigh, all York's; Beaumont (a knight's house, Warwick's
# man) holds Hall manor and Clinton (a knight's house, Willoughby's man) Grange manor at Stoneleigh.

Feature: Things come to you

  # ---------------------------------------------------------------------------------------------
  # Who quarrels
  # ---------------------------------------------------------------------------------------------

  Rule: Two neighbours of one realm at peace, wearing different liveries, may fall out

    # test: QuarrelBarTests.MayQuarrel_TwoHousesOfOneRealmAtPeace_WearingDifferentLiveries
    Scenario: Beaumont and Clinton may quarrel
      Given Beaumont wears Warwick's livery and Clinton Willoughby's, both of England, at peace
      Then they may fall into a quarrel

    # test: QuarrelBarTests.MayQuarrel_OneHouseOfNoLivery_WithAHouseOfALordsLivery
    Scenario: One house may wear no livery
      Given Clinton wears no lord's livery
      Then Beaumont and Clinton may still quarrel

    # test: QuarrelBarTests.MayQuarrel_NotTwoHousesOfOneLivery_NorTwoOfNone
    Scenario: Men of one lord, or two houses of no lord, do not go to law
      Given Beaumont and Clinton both wear Warwick's livery
      Then they may not quarrel
      And neither may they when neither wears a livery

    # test: QuarrelBarTests.MayQuarrel_NotAHouseWithItself_NorWithItsOwnLord
    Scenario: Never a house with itself nor with its lord
      Then Beaumont may quarrel neither with Beaumont nor with Warwick

    # test: QuarrelBarTests.MayQuarrel_NotAtWar_NorOfTwoRealms_NorAHouseThatIsGone
    Scenario: Houses at war, of two realms, or gone do not go to law
      Then Beaumont may not quarrel with Clinton while they are at war, of two realms, or Clinton is gone

    # test: QuarrelBarTests.MayQuarrel_NeverASee
    Scenario: A see never quarrels
      Then Beaumont may not quarrel with the see of Ely

    # test: QuarrelBarTests.PairsIn_FindsNeighboursWithManorsInOneVillage_AboutThatVillage
    Scenario: Neighbours with manors in one village quarrel about it
      Then Beaumont and Clinton are the one pair of Warwickshire, about Stoneleigh

    # test: QuarrelBarTests.HoldingsIn_PlacesAShireOffice_AtTheTownOfTheShire
    Scenario: A shire office is held at the shire's town
      Given Willoughby is sheriff of Warwickshire
      Then Willoughby holds something at Warwick

  # ---------------------------------------------------------------------------------------------
  # The weight of the law
  # ---------------------------------------------------------------------------------------------

  Rule: One rule decides every quarrel: each side's weight in the shire, the law's places tipping it

    # test: QuarrelWeightTests.Weigh_TwoLordsOfEqualWeight_AreEven
    Scenario: Equal weights are even
      Then Beaumont with Warwick against Clinton with Willoughby is 50 in 100

    # test: QuarrelWeightTests.Weigh_TheLordWhoCountsForMoreInTheShire_HasTheBetterChance_ButNeverACertainOne
    Scenario: The heavier lord has the better chance, never a certain one
      Given Warwick lords over Kenilworth
      Then Beaumont's side has 90 in 100

    # test: QuarrelWeightTests.Weigh_TheSheriffsPlace_TipsTheScalesToItsHoldersSide
    Scenario: The sheriff's place tips the scales
      Given Willoughby is sheriff of Warwickshire
      Then Beaumont's side has 10 in 100

    # test: QuarrelWeightTests.Weigh_TheJusticesPlace_HeldByTheHouseItself_CountsForItsSide
    Scenario: The justice's place held by the house itself counts
      Given Beaumont is a justice of Warwickshire
      Then Beaumont's side has the better chance

    # test: QuarrelWeightTests.Weigh_AHouseGoingToLawAlone_WeighsOnlyItself
    Scenario: A house going alone weighs only itself
      Given Warwick lords over Kenilworth
      Then Beaumont and Clinton going to law alone are even

    # test: QuarrelWeightTests.FirstWins_ByTheFirstSidesChance
    Scenario: The draw decides by the chance
      Given the first side has 30 in 100
      Then it wins on a draw of 29 and loses on a draw of 30

  # ---------------------------------------------------------------------------------------------
  # A quarrel begins
  # ---------------------------------------------------------------------------------------------

  Rule: A quarrel is over a named thing at a place, and the shire talks of it

    # test: BeginQuarrelUseCaseTests.Begin_NamesAThingAtThePlace_DrawsItsDays_AndTheShireTalksOfIt
    Scenario: Beaumont and Clinton fall out over the wood at Stoneleigh
      When their quarrel begins on day 10
      Then it is over the wood at Stoneleigh, to be settled on day 20 and over on day 31
      And the shire talks of it, and no messenger rides to the player

    # test: BeginQuarrelUseCaseTests.Begin_AQuarrelOfThePlayersMan_PutsHisManFirst_AndSendsHimAMessenger
    Scenario: A quarrel of the player's man sends him a messenger
      Given Clinton wears the player's livery
      When Clinton and Beaumont fall out on day 10
      Then the player's man is the first party and a messenger asks his maintenance until day 31

    # test: BeginQuarrelUseCaseTests.Begin_InAShireWhereThePlayerIsSheriff_BringsTheQuarrelBeforeHisCourt
    Scenario: A quarrel in the player's shire comes before his court
      Given the player is sheriff of Warwickshire
      When Beaumont and Clinton fall out
      Then a messenger brings their quarrel before his court

    # test: BeginQuarrelUseCaseTests.Begin_OverThePlayersManor_StopsItsRents_WhileTheQuarrelLasts
    Scenario: A neighbour disputes the player's manor and its rents are withheld
      Given the player wears Warwick's livery and holds Croft manor at Stoneleigh
      When Clinton disputes it
      Then a messenger tells him, and Croft manor pays him no rent until the quarrel ends

    # test: BeginQuarrelUseCaseTests.OfficeAccounts_PayNoFee_ForAnOfficeInQuarrel
    Scenario: An office in quarrel pays no fee
      Given the player is sheriff of Warwickshire by York's gift
      When Clinton disputes the office
      Then York pays him no fee while it lasts

  Rule: Each week a realm may fall into a quarrel, and the player is drawn in now and then

    # test: DrawQuarrelsUseCaseTests.Execute_ARealmFallsIntoAQuarrel_WhenItsWeeklyChanceFalls
    Scenario: The realm's weekly chance falls
      Then Beaumont and Clinton fall out

    # test: DrawQuarrelsUseCaseTests.Execute_BeginsNothing_WhenTheChanceFails
    Scenario: The chance fails
      Then no quarrel begins

    # test: DrawQuarrelsUseCaseTests.Execute_AShireHoldsOneQuarrelAtATime
    Scenario: One quarrel at a time in a shire
      Given a quarrel is open in Warwickshire
      Then no second one begins there

    # test: DrawQuarrelsUseCaseTests.Execute_LeavesThePlayersMenOutOfTheRealmsDraw
    Scenario: The realm's draw leaves the player's men alone
      Given Beaumont wears the player's livery and the player's own chance fails
      Then no quarrel begins

    # test: DrawQuarrelsUseCaseTests.Execute_DrawsThePlayerIn_ThroughHisMan_WhenHisChanceFalls
    Scenario: The player is drawn in through his man
      Given Beaumont wears the player's livery
      Then Beaumont falls out with Clinton and the quarrel is his man's

    # test: DrawQuarrelsUseCaseTests.Execute_DrawsThePlayerIn_OverHisOwnManor
    Scenario: The player is drawn in over his own manor
      Given the player wears Warwick's livery and holds Croft manor at Stoneleigh
      Then Clinton disputes Croft manor

    # test: DrawQuarrelsUseCaseTests.MayDrawInThePlayer_NotWhileAQuarrelTouchesHim_NorWithinAFortnightOfTheLast
    Scenario: One quarrel at a time, and a fortnight between two
      Given a quarrel of the player's man began on day 10
      Then no other is drawn while it is open
      And after it ends none is drawn before day 24

  Rule: A quarrel can be begun by hand for a test

    # test: StageQuarrelUseCaseTests.Execute_BeginsAQuarrelBetweenTwoNeighbours_AtTheirSharedVillage
    Scenario: Staged at the village both hold
      Then a staged quarrel of Clinton and Beaumont is at Stoneleigh in Warwickshire

    # test: StageQuarrelUseCaseTests.Execute_RefusesTwoHousesThatMayNotQuarrel
    Scenario: Two men of one lord cannot be staged
      Then the console refuses them

    # test: StageQuarrelUseCaseTests.Execute_WithThePlayersHouse_IsOverHisHolding_OrRefusedWhenHeHoldsNothing
    Scenario: Staged with the player's house
      Then it is refused while he holds nothing at Stoneleigh, and is over Croft manor once he does

    # test: StageQuarrelUseCaseTests.Execute_RefusesASecondQuarrelTouchingThePlayer
    Scenario: A second quarrel touching the player is refused
      Then the console refuses it

  # ---------------------------------------------------------------------------------------------
  # The daily round
  # ---------------------------------------------------------------------------------------------

  Rule: Quarrels between other houses are settled by their lords' weight

    # test: QuarrelRoundUseCaseTests.Execute_SettlesAQuarrelOfOthersOnItsDay_ByTheWeightOfTheirLords
    Scenario: Settled on its day
      Given Beaumont and Clinton fell out on day 10
      Then nothing is settled on day 16 and the weight settles it on day 17

    # test: QuarrelRoundUseCaseTests.Execute_TheWinnersLordIsThoughtTheBetterLord_TheLosersTheWorse_AndTheShireHearsWhoWon
    Scenario: The lords' names move and the shire hears
      When Beaumont wins
      Then Warwick's name rises to 51, Willoughby's falls to 49, and the shire hears who won

    # test: QuarrelRoundUseCaseTests.Execute_DropsAQuarrel_WhenItsHousesGoToWar
    Scenario: A quarrel is dropped when its houses go to war
      Then nobody wins and no name moves

    # test: QuarrelRoundUseCaseTests.Execute_HisMansQuarrelUnansweredWhenItsDaysRunOut_EndsAsIfHeLeftHisManToTheLaw
    Scenario: The player's man's quarrel runs out unanswered
      Then it ends as if he left his man to the law, his name falls to 48, and the messenger goes

    # test: QuarrelRoundUseCaseTests.Execute_AQuarrelBeforeHisCourt_WaitsForHisJudgement_UntilItsDaysRunOut
    Scenario: A quarrel before his court waits for his judgement
      Then it is not settled on day 20, and the weight settles it on day 31

    # test: QuarrelRoundUseCaseTests.Execute_AQuarrelBeforeHisCourt_GoesBackToTheLordsWeight_WhenHeLeavesTheBench
    Scenario: The player leaves the bench
      Then the quarrel goes back to the lords' weight on its day and the messenger goes

    # test: QuarrelRoundUseCaseTests.Execute_LetsTheMessengersWhoseMatterLapsedGo
    Scenario: Lapsed messengers go
      Then a suitor's messenger who waited his week is gone

  # ---------------------------------------------------------------------------------------------
  # The player's man at law
  # ---------------------------------------------------------------------------------------------

  Rule: A lord maintains his man, sends both to a love-day, or leaves him to the law

    # test: HisMansQuarrelUseCaseTests.Stakes_StatesWhatEachWayCosts_AndTheChanceOfEach
    Scenario: The three ways with their costs and chances
      Then maintaining costs 500 at 50 in 100, a love-day 250, and the law alone 67 in 100

    # test: HisMansQuarrelUseCaseTests.Maintain_CostsGoldByTheDegreeOfTheHouses_AndRaisesHisNameMore_WhenHisManWins
    Scenario: He maintains his man, who wins
      Then he pays 500, his name rises to 53, Willoughby thinks the less of him and loses a point

    # test: HisMansQuarrelUseCaseTests.Maintain_RaisesHisNameForTrying_WhenHisManLoses
    Scenario: He maintains his man, who loses
      Then his name rises to 51 and Willoughby's too

    # test: HisMansQuarrelUseCaseTests.Maintain_IsRefused_WhenThePlayerCannotPay
    Scenario: He cannot pay
      Then maintenance is refused and the quarrel stays open

    # test: HisMansQuarrelUseCaseTests.LoveDay_CostsHalfOfMaintaining_MakesThemFriends_WithNobodyTheLoser_AndLeavesHisNameAsItWas
    Scenario: A love-day
      Then he pays 250, half of maintaining, nobody loses, his name stays at 50, and the shire hears of the love-day

    # test: HisMansQuarrelUseCaseTests.LoveDay_IsRefused_WhenTheOtherSidesLordDislikesThePlayer
    Scenario: Willoughby dislikes him
      Then the love-day is refused

    # test: HisMansQuarrelUseCaseTests.LeaveToTheLaw_LowersHisName_AndHisManThinksTheLessOfHim_AndGoesToLawAlone
    Scenario: He leaves his man to the law
      Then his name falls to 48, Beaumont thinks the less of him, and no gold is spent

    # test: HisMansQuarrelUseCaseTests.Maintain_ThePlayersOwnOffices_CountForHisSide
    Scenario: The player's own office counts for his side
      Given the player is sheriff of Warwickshire
      Then maintaining his man stands at 90 in 100, and the man alone at 67

  # ---------------------------------------------------------------------------------------------
  # The player's own holding
  # ---------------------------------------------------------------------------------------------

  Rule: The holder asks his lord's maintenance, sues, or lets it lie

    # test: HisHoldingQuarrelUseCaseTests.AskLord_SpendsFavourWithHim_AndHisWeightGoesWithThePlayers
    Scenario: Warwick maintains him
      Given his favour with Warwick is 30
      Then Warwick's weight gives him 71 in 100, his favour falls to 20 for "maintenance", he wins, Warwick's name rises and Willoughby's falls, and his rents come again

    # test: HisHoldingQuarrelUseCaseTests.AskLord_IsRefused_WhileTheLordIsHeldAPrisoner
    Scenario: His lord is a prisoner
      Then maintenance is refused because Warwick is held a prisoner

    # test: HisHoldingQuarrelUseCaseTests.AskLord_IsRefused_WithTooLittleFavour_OrWithNoLord
    Scenario: Too little favour, or no lord
      Then maintenance is refused, and the quarrel stays open

    # test: HisHoldingQuarrelUseCaseTests.Sue_CostsGold_AndTheOneWeightRuleDecides_WithNoLordOnThePlayersSide
    Scenario: He sues at the sessions
      Then he pays 300, the choice shows the chance of his own house's weight against Willoughby's, he wins, gets the withheld rents, and only Willoughby's name moves

    # test: HisHoldingQuarrelUseCaseTests.Sue_WhenTheOtherSidesLordHoldsTheSheriffsPlace_IsWeighed_NotLostForCertain
    Scenario: The other side's lord is sheriff
      Given Willoughby is sheriff of Warwickshire
      Then the suit is weighed by the one rule, between 10 and 49 in 100, and may still be won

    # test: HisHoldingQuarrelUseCaseTests.LetItLie_TheOtherSideHasItsWay_HeLosesALittleRenown_AndTheOtherHouseKeepsTheRentsASeason
    Scenario: He lets it lie
      Then Clinton has the better of it, he loses 5 renown, the 20 withheld are forfeit, and Clinton draws the rents until day 40

    # test: HisHoldingQuarrelUseCaseTests.WillAskLord_LeavesTheQuarrelOpen_UntilHeSpeaksToHisLord
    Scenario: He means to ask his lord
      Then the quarrel stays open and the rents stay stopped

    # test: HisHoldingQuarrelUseCaseTests.Round_AQuarrelOverHisHolding_UnansweredWhenItsDaysRunOut_IsLetLie
    Scenario: Unanswered, it is let lie
      Then on day 31 it ends as let lie and he loses 5 renown

    # test: HisHoldingQuarrelUseCaseTests.Round_DropsTheQuarrel_WhenThePlayerNoLongerHoldsTheThing
    Scenario: He no longer holds the manor
      Then the quarrel is dropped

  # ---------------------------------------------------------------------------------------------
  # At the player's court
  # ---------------------------------------------------------------------------------------------

  Rule: A quarrel before the player's court is a case judged as any other

    # test: CourtQuarrelUseCaseTests.Judge_AsTheRightLies_WithNoCourtDue_IsJudgedAtHisBench_ButEarnsNoDutyDone
    Scenario: He finds as the right lies, with no court due
      Then Beaumont wins, Clinton thinks the less of him, the judgement is written on the sheriff's roll, and York's favour and his purse are unmoved

    # test: CourtQuarrelUseCaseTests.Judge_WhenTheCountyCourtIsDue_ServesAsIt_PayingItsPerquisitesAndFavour_AndDroppingItsDrawnCase
    Scenario: The county court is due
      Given the county court is due with a case drawn between Beauchamp and the commons
      Then judging the quarrel does the court: 600 perquisites, York's favour rises by 4, the duty is closed and its drawn case dropped

    # test: CourtQuarrelUseCaseTests.Stakes_WithNoCourtDue_PromiseNoFavourForAJustJudgement
    Scenario: No court due, no favour promised
      Then the window promises no patron's favour for a just judgement

    # test: CourtQuarrelUseCaseTests.Judge_AgainstTheRight_CountsTowardTheOfficesHabit_LikeAnySoldJudgement
    Scenario: A sold judgement of a quarrel makes a habit
      Given one corrupt duty of the sheriff's office before
      Then the quarrel sold against the right makes the habit, and York's favour falls by 8

    # test: CourtQuarrelUseCaseTests.Judge_AgainstTheRight_IsASoldJudgement_WithItsDouceur
    Scenario: He sells the judgement
      Then Clinton wins, pays him 500, and the shire hears the jury was packed

    # test: CourtQuarrelUseCaseTests.Stakes_ShowWhatEachJudgementBrings_BeforeItIsGiven
    Scenario: The judgements are weighed before they are given
      Then the window shows a just judgement, a douceur of 500, and the lords' weight at 50 in 100

    # test: CourtQuarrelUseCaseTests.Judge_IsRefused_WhenThePlayerNoLongerSitsInThatShire
    Scenario: He has left the bench
      Then his judgement is refused

    # test: CourtQuarrelUseCaseTests.Answer_RefusesAChoiceThatIsNotThePlayersPart
    Scenario: A choice that is not his
      Then maintaining at his own court, or answering a quarrel that is over, is refused

  # ---------------------------------------------------------------------------------------------
  # What the player reads
  # ---------------------------------------------------------------------------------------------

  Rule: Every choice says what it costs and what decides it, and every end is told

    # test: WindowTests.Label_IsTheActAlone_WithTheShortReasonInBrackets_WhenTheChoiceIsClosed
    Scenario: A choice is labelled by its act alone
      Then "Hand over 20 measures of food (you carry 7)" is the label of a closed choice, under 60 letters
      And "Keep the rolls true" is the label of an open one

    # test: WindowTests.Hint_SaysWhatTheChoiceCostsAndEarns_AndTheFullReasonWhenClosed
    Scenario: A choice's hint says what it costs and earns, and why it is closed
      Then "400 denars, +4 favour with York. You carry 7 measures of food; 20 are asked."

    # test: WindowTests.Window_KeepsItsTextToTheMatter_SoTheChoicesHaveRoom
    Scenario: The window's text is the matter alone, so the list of choices has room
      Then the text is "What will you do?" and no choice's cost is repeated in it

    # test: WindowTests.Window_IsTheOpenChoice_WithItsShortLabels
    Scenario: The window on the screen is known with its text and short labels
      Then its choices read "Hand over 20 measures of food (you carry 7)" and "Keep the rolls true"

    # test: SuitorMessengersTests.Show_AHouseSeekingTheFee_SaysTheFee_AndOffersToTakeRefuseOrLetItWait
    Scenario: The suitor's choice says the fee after its act
      Then "Take Beauchamp into your livery: for ... denars a year"

    # test: WhoHoldsWordsTests.ChoiceLine_PutsThePlaceFirst_AndWhoseGiftAndTheFavourSpentAfter
    Scenario: A place to petition for is labelled by its name
      Then "Steward of Dover: in the gift of Cobham; 15 of your favour is spent on the asking." is labelled "Steward of Dover"

    # test: WhoHoldsWordsTests.ChoiceShortReason_IsTheRefusalUpToItsFirstPause
    Scenario: A closed place's short reason is its refusal up to its first pause
      Then "it asks favour of 30"

  Rule: The module's windows close with the campaign, and a test answers them from the console

    # test: WindowTests.ForgetWindows_ClosesTheOpenWindow_AndDropsTheWindowsWaitingToBeRaised
    Scenario: Leaving the campaign closes the module's windows
      Given a duty's window is open and a messenger's waits to be raised
      When the campaign ends
      Then neither is shown, and answering the old window does nothing

    # test: WindowTests.AWindowForgotten_DoesNothing_WhenItsOwnButtonIsPressedAfterwards
    Scenario: A forgotten window's button does nothing
      Then pressing it does not act

    # test: WindowTests.AWindowReplaced_DoesNothing_WhenItsOwnButtonIsPressed
    Scenario: A window replaced by another does nothing
      Then only the newer window acts

    # test: WindowTests.Settled_ClosesTheWindowOfThatMatterOnly_WithoutActing
    Scenario: A matter settled from the console closes its window
      When the stewardship's duty is done from the console
      Then its window closes without acting, and a window of another matter stays

    # test: WindowTests.AnswerWindow_TakesTheChoiceByItsPlace_AndTheWindowIsGone
    Scenario: A window answered by the number of its choice
      Then the choice is taken and the window is gone

    # test: WindowTests.AnswerWindow_RefusesAClosedChoice_OrAPlaceThatIsNotThere
    Scenario: A closed choice or one not there cannot be answered
      Then nothing is taken and the window stays

    # test: WindowTests.LeaveWindow_DoesWhatEscWould
    Scenario: A window left
      Then what Esc does is done and the window is gone

    # test: WindowConsoleTests.Window_SaysNoWindowIsOpen_WhenNoneIs
    Scenario: affinities.window with no window open
      Then "No window is open."

    # test: WindowConsoleTests.Window_ReadsTheTitleTheTextAndTheNumberedChoices
    Scenario: affinities.window reads the window
      Then it prints the title, the text and "2. Leave beaumont to the law | Beaumont goes alone."

    # test: WindowConsoleTests.Answer_TakesAnOpenChoice_AndRefusesAClosedOneOrOneNotThere
    Scenario: affinities.window_answer takes a choice
      Then "You choose: Leave beaumont to the law." and "The window has no choice 3; it has 2."

    # test: WindowConsoleTests.Answer_Cancel_LeavesTheWindowAsEscWould
    Scenario: affinities.window_answer cancel
      Then "You leave the window: A messenger."

    # test: WindowConsoleTests.Answer_GivesTheUsage_WhenNoNumberIsGiven
    Scenario: affinities.window_answer without a number
      Then "Usage: affinities.window_answer <number|cancel>"

    # test: QuarrelWordsTests.Text_TellsTheLordOfHisMansQuarrel_AndHowTheLawOfTheShireStands
    Scenario: The messenger of his man's quarrel
      Then he reads "Your man Beaumont is at law with Clinton, who wears Willoughby's badge, over the mill at Stoneleigh."

    # test: QuarrelWordsTests.Law_NamesWhoHoldsTheSheriffsPlace_AndTheHouseTheWeightIsWith
    Scenario: Who holds the law
      Given Willoughby is sheriff
      Then he reads "Willoughby holds the sheriff's place in Warwickshire; the weight is with Clinton."

    # test: QuarrelWordsTests.Law_NeverSpeaksOfThePlayer_InAQuarrelHeIsNoPartyTo_ButAsTheHolderOfThePlace
    Scenario: A quarrel the player is no party to never speaks of him
      Given I hold the sheriff's place and Beaumont, Warwick's man, is at law with Clinton
      Then the law line reads "You hold the sheriff's place in Warwickshire; the weight is with Clinton."
      And never "the weight is against you"

    # test: QuarrelWordsTests.Law_SaysTheWeightIsWithThePlayer_WhenHisManIsTheFavouredSide
    Scenario: The weight with the player's own side
      Given my man Beaumont is at law and the weight leans to him
      Then the law line ends "the weight is with you."

    # test: HisHoldingQuarrelUseCaseTests.Stakes_OfferNoLordsMaintenance_ToAManWhoWearsNoLivery
    Scenario: A man with no lord is not offered a lord's maintenance
      Given my manor is disputed and I wear nobody's livery
      Then I am offered to sue or to let it lie, and nothing about asking a lord

    # test: QuarrelWordsTests.Tiding_TellsHowAMaintainedQuarrelEnded_WithHisNameAfter
    # test: QuarrelWordsTests.Tiding_OfAManLeftToTheLaw_SaysHeThinksTheLessOfThePlayer
    # test: QuarrelWordsTests.Tiding_OfAHoldingWon_SaysWhatWasPaidBack
    Scenario: The end of a quarrel says what it cost and earned
      When a quarrel I answered ends
      Then the map says what it cost ("It cost you 500 denars."), whose regard changed ("Willoughby thinks the less of you (-5).") and my name for good lordship after

    # test: BeginQuarrelUseCaseTests.Begin_DrawsEveryThingOfTheList_ButNeverTheThingOfTheShiresLastQuarrel
    # test: QuarrelRegistryTests.WriteThenRead_KeepsTheThingOfEachShiresLastQuarrel_AndAnOlderSaveHasNone
    Scenario: A shire's quarrels are over different things
      Given the last quarrel of Warwickshire was over the fishery
      When a new quarrel begins there
      Then it is over the mill, the wood, the bounds or a wardship, drawn evenly

    # test: QuarrelWordsTests.Choice_StatesWhatEachWayCosts_AndWhatDecidesIt
    Scenario: The choices of a lord
      Then each choice gives its gold, its odds, and what it does to his name

    # test: QuarrelWordsTests.Choice_ToSue_ShowsTheChanceOfTheOneWeightRule_EvenWhenTheOtherSideHoldsTheLawOfTheShire
    Scenario: The suit against the sheriff's side
      Then the choice gives his own house's weight against Willoughby's with its odds, and the law line names Willoughby as sheriff

    # test: QuarrelWordsTests.Words_NameTheLord_AndNeverCallHimHeOrHim_SoTheyFitALady
    Scenario: The words fit a lady
      Then asking the lord's maintenance reads "Ride to Warwick and ask in person", with no "him" or "his"

    # test: QuarrelWordsTests.Tiding_OfAHoldingLetLie_SaysWhatWasForfeit_AndUntilWhenTheOtherHouseKeepsIt
    Scenario: The end of a holding let lie
      Then he reads that the 20 denars withheld are forfeit and Clinton keeps the rents until a date, and that he loses 5 renown

    # test: QuarrelWordsTests.Tiding_OfAHoldingWon_SaysWhatWasPaidBack
    Scenario: The end of a holding won
      Then he reads "The 30 denars withheld are paid to you, and the rents come to you again."

    # test: HoldingAtLawWordsTests.AnOfficeDisputed_SaysItsFeeIsWithheld_WhileTheQuarrelLasts
    Scenario: The Offices page shows a disputed office
      Then the office says its fee is withheld while the quarrel lasts, and the fee shows "withheld"

    # test: HoldingAtLawWordsTests.AHoldingLost_SaysWhoKeepsItsIncome_AndUntilWhen
    Scenario: The pages show a holding lost at law
      Then it reads "withheld until <date>" and who keeps the income till then

    # test: HoldingAtLawWordsTests.AHoldingNotAtLaw_SaysNothing
    Scenario: A holding at peace
      Then the pages say nothing of the law

    # test: QuarrelWordsTests.Tiding_TellsHowAMaintainedQuarrelEnded_WithHisNameAfter
    Scenario: The end is told on the map
      Then he reads "You maintain Beaumont at law, and Clinton gives way over the mill at Stoneleigh. Your name for good lordship is now 53."

    # test: QuarrelWordsTests.Tiding_TellsNothing_OfAQuarrelBetweenOthers
    Scenario: Others' quarrels are not told on the map
      Then the map says nothing

    # test: QuarrelWordsTests.RumourWords_TellOfAQuarrelBegun_Settled_AndMadeUpAtALoveDay
    Scenario: The talk of the shire
      Then people say who is at law, who had the better of whom, and who were made friends at a love-day

  # ---------------------------------------------------------------------------------------------
  # Messengers
  # ---------------------------------------------------------------------------------------------

  Rule: A messenger comes once about a matter, waits for his answer, and goes when it lapses

    # test: MessengerPostTests.Send_SendsOneMessengerAboutAMatter_NotTwo
    Scenario: One messenger per matter
      Then a second offer from Warwick is the same messenger

    # test: MessengerPostTests.Next_ShowsTheOldestFirst_OneAtATime
    Scenario: The oldest first
      Then the messenger who came first is heard first

    # test: MessengerPostTests.Hold_PutsAMessengerOffForADay_AndHeComesBack
    Scenario: "Not yet"
      Then he is not shown again until a day later

    # test: MessengerPostTests.LetLapse_SendsAwayTheMessengersWhoseMatterLapsed
    Scenario: His matter lapses
      Then he goes unheard

    # test: MessengerPostTests.QuarrelEnding_SendsAwayTheMessengersAboutTheQuarrel
    Scenario: The quarrel ends before he is heard
      Then he goes

    # test: QuarrelMessengersTests.Next_ShowsTheMessengerOfHisMansQuarrel_WithAChoiceForEachWay
    Scenario: The window of his man's quarrel
      Then it is titled "A messenger from Beaumont" and offers Maintain, LoveDay and LeaveToTheLaw, or "Not yet"

    # test: QuarrelMessengersTests.Answer_MaintainingHisMan_SettlesTheQuarrel_TellsIt_AndTheMessengerGoes
    Scenario: He answers by maintaining his man
      Then the quarrel is settled, told, and the messenger goes

    # test: QuarrelMessengersTests.Answer_AChoiceRefused_KeepsTheMessenger_AndHeComesAgainTomorrow
    Scenario: An answer he cannot give
      Then he reads "You have not the gold." and the messenger comes again the next day

    # test: QuarrelMessengersTests.Answer_AskingHisLordsMaintenance_LeavesTheQuarrelOpenForTheTalk_AndTheMessengerWaits
    Scenario: He answers that he will ask his lord
      Then the quarrel waits for the talk, where Warwick's maintenance costs him 10 favour, and the messenger waits 3 days

    # test: QuarrelMessengersTests.Next_TheMessengerComesAgain_WhileHeWaitsOnHisLord_OfferingToSueOrLetItLie
    Scenario: The messenger comes again while he waits on his lord
      Then on day 14 he offers Sue and LetItLie, or "I still wait on Warwick" for 3 more days

    # test: QuarrelMessengersTests.Recall_CallsTheMessengerBackAtOnce_AndSuingThenClearsTheAsking
    Scenario: He calls the messenger back
      Then the messenger is heard at once, and suing ends the quarrel

    # test: QuarrelMessengersTests.Next_TheMessengerComesBackByHimself_WhenHisLordCanNoLongerHelp_AndTheAskingIsGivenUp
    Scenario: His lord is taken prisoner while he waits
      Then the messenger comes back, says Warwick is held a prisoner, the asking is given up and greyed, and suing is open

    # test: QuarrelMessengersTests.Show_HisHoldingDisputed_SaysWhatIsWithheld_AndWhatBecomesOfIt
    Scenario: The messenger of his holding states the stakes
      Then he reads that 50 denars are withheld so far, paid to him if he wins, forfeit with 28 more days to Clinton if not

    # test: QuarrelMessengersTests.Show_AQuarrelBeforeHisCourt_SaysWhetherItServesAsTheCourtDue
    Scenario: The messenger of his court says whether it serves as the court
      Then with no court due he reads "It earns you nothing but their regard.", and with the county court due "This will serve as your county court."

    # test: QuarrelMessengersTests.Next_SendsAwayUnheard_AMessengerWhoseQuarrelIsOver
    Scenario: A messenger whose quarrel is over
      Then he is sent away unheard

  Rule: Houses seeking the player's fee come in person, one a week

    # test: MessengerPostTests.SuitorMessenger_SendsTheGreatestSuitor_AtMostOneAWeek
    Scenario: The week's suitor
      Given Beauchamp and Grey would take the player's fee
      Then Beauchamp's messenger comes on day 7, waits a week, and no other comes before day 14

    # test: MessengerPostTests.SuitorMessenger_PassesOverAHouseRefusedInTheLastFourWeeks
    Scenario: A refused house is passed over for four weeks
      Then Grey comes instead, and Beauchamp again after 28 days

    # test: SuitorMessengersTests.Show_AHouseSeekingTheFee_SaysTheFee_AndOffersToTakeRefuseOrLetItWait
    Scenario: The suitor's window
      Then it offers "Take Beauchamp into your livery: for ... denars a year", "Refuse Beauchamp" and "Let Beauchamp wait"

    # test: SuitorMessengersTests.Answer_Refuse_KeepsTheHouseAwayForFourWeeks_AndTheMessengerGoes
    Scenario: He refuses
      Then he reads "You refuse Beauchamp." and the refusal is remembered

    # test: SuitorMessengersTests.Next_SendsAwayUnheard_AHouseThatNoLongerSeeksTheFee
    Scenario: The house no longer seeks his fee
      Then its messenger goes unheard

  # ---------------------------------------------------------------------------------------------
  # Saving and wiring
  # ---------------------------------------------------------------------------------------------

  Rule: Quarrels and messengers are saved, and a save from before them loads with none

    # test: QuarrelRegistryTests.WriteThenRead_KeepsTheQuarrelsAndWhenThePlayerWasLastDrawnIn
    Scenario: Quarrels survive a save
      Then a quarrel over Croft manor, its part and its days come back, and the manor is still in quarrel

    # test: QuarrelRegistryTests.Read_HoldsNoQuarrel_ForASaveMadeBeforeQuarrels
    Scenario: An old save has no quarrel
      Then nothing is at law

    # test: QuarrelRegistryTests.WriteThenRead_KeepsTheMessengersWaiting_AndTheSuitorsRefused
    Scenario: Messengers survive a save
      Then the waiting messenger, the last suitor's day and the refused house come back

    # test: QuarrelRegistryTests.Read_HasNoMessengerWaiting_ForASaveMadeBeforeMessengers
    Scenario: An old save has no messenger
      Then nobody waits on the player

    # test: QuarrelRegistrationsTests.Build_ResolvesThingsThatComeToYou
    Scenario: The module wires the quarrels and the messengers
      Then the round, the talk, the messengers and the consoles are found

    # test: QuarrelRegistrationsTests.Build_KeepsOneRollForTheQuarrels_TheRentsTheyStop_AndTheSave
    Scenario: One roll for quarrels, rents and the save
      Then the roll is the contested holdings and a saved state, and the messengers are saved too

    # test: QuarrelRegistrationsTests.Build_StopsTheRentsAndFeesOfWhatIsInQuarrel_ThroughTheSameRoll
    Scenario: The rents and fees ask the same roll
      Then the estates and the office fees are given the quarrels' roll

    # test: QuarrelRegistrationsTests.Build_HearsEveryKindOfMessenger
    Scenario: Every kind of messenger is heard
      Then quarrels, offers and suitors each have their messenger

    # test: QuarrelRegistrationsTests.Console_GivesItsUsage_WithoutHouses
    Scenario: The console gives its usage
      Then quarrel_start and quarrel_settle answer with their usage when given nothing

  Rule: What is withheld from the player's holding is paid back, or forfeit with a season

    # test: WithheldIncomeTests.SoFar_CountsTheRentsOfEachWholeDayOfTheQuarrel
    Scenario: The withheld rents are counted
      Then on day 15.5 of a quarrel begun on day 10, 50 denars are withheld and nobody draws the rents

    # test: WithheldIncomeTests.Won_PaysTheWithheldSumToThePlayer_AndTheRentsRunAgain
    Scenario: He wins
      Then the 70 withheld are paid to him and the rents run again

    # test: WithheldIncomeTests.Lost_ForfeitsTheWithheldSum_AndTheOtherHouseDrawsTheRentsForASeason
    Scenario: He loses his suit
      Then the 70 withheld are forfeit and Clinton keeps the rents until day 45

    # test: WithheldIncomeTests.Accounts_PayTheRentsToTheHouseThatKeepsThem_DuringTheSeason
    Scenario: The accounts pay the keeper
      Then the manor's daily rent goes to Clinton

    # test: WithheldIncomeTests.Round_EndsTheSeasonOnItsDay_AndTheRentsComeBackToThePlayer
    Scenario: The season ends
      Then on day 40 the rents come back to the player

    # test: WithheldIncomeTests.Unanswered_AtItsLastDay_IsLetLie_AndTheSumIsForfeit
    Scenario: Unanswered at day 21
      Then the 210 withheld are forfeit, Clinton keeps the rents until day 59, and he loses 5 renown

    # test: WithheldIncomeTests.Dropped_PaysTheWithheldSumBack
    Scenario: He retains the house that disputes his manor
      Then the quarrel is dropped, as the two could no longer begin one, and the 40 withheld are paid back

    # test: WithheldIncomeTests.AnOfficesFee_GoesToTheHouseThatKeepsIt_DuringTheSeason
    Scenario: An office lost at law
      Then its fee goes to Clinton for the season

    # test: QuarrelRegistryTests.WriteThenRead_KeepsTheSeasonsOtherHousesKeepThePlayersHoldings
    Scenario: The seasons survive a save
      Then Clinton still keeps Croft until day 40.5

    # test: QuarrelRegistryTests.Read_HoldsNoSeason_ForASaveMadeBeforeSeasons
    Scenario: A save from before the seasons
      Then it loads with no season

    # test: QuarrelWeightTests.Weigh_ASideWithItsLord_WeighsTheLordsPowerInTheShire_WhichCountsHisManOnce
    Scenario: A side with its lord weighs the lord's power alone
      Then Beaumont's side weighs exactly Warwick's power in the shire

  Rule: Messengers of suitors and offers wait when their answer cannot be given

    # test: SuitorMessengersTests.Show_GreysTake_WithTheReason_WhenThePlayerCannotShowASeasonsFee
    Scenario: He cannot show a season's fee
      Then "Take" is greyed with "You cannot show them a season's fee"

    # test: RetainSuitorUseCaseTests.Refusal_TellsBeforehand_WhatExecuteWouldRefuse
    Scenario: The refusal is known before he answers
      Then the retaining's refusal is told without retaining anyone

    # test: SuitorMessengersTests.Answer_Wait_KeepsTheHouseFromSendingAgainForFourWeeks
    Scenario: A suitor told to wait
      Then the house does not send again until day 35

    # test: QuarrelRegistryTests.WriteThenRead_KeepsTheMessengersWaiting_AndTheSuitorsRefused
    Scenario: The houses told to wait survive a save
      Then Talbot is remembered as told to wait on day 9
