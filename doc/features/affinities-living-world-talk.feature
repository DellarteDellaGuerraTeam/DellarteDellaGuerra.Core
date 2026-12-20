# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `Bannerlord.Affinities.Tests` (src/submodules/Affinities/Bannerlord.Affinities.Tests/Talk and Registry),
# and are not run by a Gherkin runner.
Feature: People speak of it: the talk of the shire, and what lords and notables tell the player
  What happens to the houses is talked of: who took whose livery, who was dubbed, which office
  was given or stands empty, who bought a manor, whose word was kept or broken, and whose men are
  leaving him. Any lord can be asked about himself, his lord, the shire, the places going and
  the news; a headman or a townsman about whose land it is. Each answer is built from the same
  registries as the ledger.

  Rule: The talk of the shire keeps the newest sixty rumours, each where it is talked of

    # test: TalkOfTheShireTests.Spread_WritesTheRumour_WithTheShireOfItsPlaceAndTheRealmOfItsHouse
    Scenario: A rumour is talked of in the shire of its place and the realm of its house
      Given Beaumont of England buys a manor at Stoneleigh in Warwickshire on day 3
      When the rumour is spread
      Then the talk of the shire holds it as rumour 1, of Warwickshire and of England

    # test: TalkOfTheShireTests.Spread_FindsTheShire_WhenThePlaceIsTheShireItself
    Scenario: The place of a shire office is the shire itself
      When the sheriff's place of Warwickshire is talked of
      Then it is talked of in Warwickshire

    # test: TalkOfTheShireTests.Spread_TakesTheRealmOfTheOtherHouse_WhenTheHouseHasNone
    # test: TalkOfTheShireTests.Spread_TakesTheRealmOfTheShiresCrown_WhenNeitherHouseHasOne
    Scenario: A rumour of a house of no realm, or of a see, is talked of in the realm nearest to it
      When a rumour's house has no realm
      Then it is talked of in the realm of the other house
      And when neither house has one, in the realm of the shire's Crown

    # test: TalkOfTheShireTests.Spread_ForgetsTheOldest_WhenMoreThanSixtyAreTold
    Scenario: The oldest rumours are forgotten
      When 65 rumours are spread
      Then the newest 60 are kept, rumours 6 to 65

    # test: TalkOfTheShireTests.Spread_LetsAKindDrop_WhenTheDayHasHadFourOfIt
    Scenario: One kind of rumour is spread at most four times a day
      When ten offices are given on one day
      Then four of them are talked of
      And a manor bought that day and an office given the next are still talked of

    # test: TalkOfTheShireTests.Spread_LetsAllKindsDrop_WhenTheDayHasHadTwenty
    # test: TalkOfTheShireTests.Spread_KeepsTheNewsOfTheDayBefore_ThroughTheBusiestDay
    Scenario: One busy day never pushes out the news of the days before
      When every kind of rumour is spread eight times on one day
      Then only twenty are talked of that day
      And a rumour of the day before is still remembered

    # test: CarefulRumourMillTests.Spread_LetsTheRumourDrop_WhenItCannotBeWritten
    # test: CarefulRumourMillTests.Build_SendsEveryRumourThroughTheCarefulMill
    Scenario: A rumour that cannot be written never stops a round or an act of the player
      Given the talk of the shire cannot be written
      When a rumour is spread
      Then it is logged and dropped, and whatever spread it carries on

    # test: RumourLogTests.Read_RestoresWhatWasWritten_InTheSameOrder
    # test: RumourLogTests.Read_OfASaveWithNoTalk_LeavesTheLogEmpty
    # test: RumourLogTests.Read_LeavesOutALineOfAKindThisBuildDoesNotKnow
    Scenario: The talk is saved with the campaign
      When a campaign is saved and loaded
      Then the same rumours are remembered in the same order
      And a save made before there was any talk loads with none
      And a saved rumour of a kind this build does not know is left out

  Rule: The rounds and the player's own acts feed the talk

    # test: RoundGossipTests.OfRetaining_TellsAHouseThatChangedLordsOnce_AsAChangeOfLivery
    # test: RoundGossipTests.OfRetaining_TellsAHouseThatServedNobody_AsTakingTheLordsFee
    Scenario: A house that takes a lord's livery in the weekly round is talked of once
      When Beaumont leaves Willoughby for Warwick in the weekly round
      Then the talk says Beaumont left Willoughby's livery for Warwick's
      And a house that served nobody is said to have taken its lord's fee

    # test: RoundGossipTests.OfReview_TellsEachHouseThatLeft_AndOnceOfEachLordWhoseNameSank
    Scenario: Houses that leave their lord are talked of, and so is a lord whose name sank
      When the weekly review ends two indentures of Willoughby for his poor name and one of Neville for the realm
      Then each house is said to have given back its lord's livery
      And Willoughby is talked of once as an ill lord whose men are leaving him
      And a house that is no more is not talked of

    # test: RoundGossipTests.OfVacancies_TellsWhoseGiftTheOfficeIsToday_AndNothingOfAnOfficeWithdrawn
    Scenario: An office fallen vacant is talked of with whose gift it is now
      When the bailiwick of Stoneleigh falls vacant and its village is now Clarence's
      Then the talk says it stands empty and is Clarence's to give
      And an office the map no longer has is not talked of

    # test: RoundGossipTests.OfOfficesGiven_TellsTheHolderAndThePatron
    # test: RoundGossipTests.OfManorsBought_TellsTheBuyerAndTheVillage
    # test: RoundGossipTests.OfDubbings_TellsTheHouseDubbedAndItsLord
    Scenario: Offices given, manors bought and heads dubbed in the rounds are talked of
      When the weekly rounds give an office, sell a manor and dub the head of a house
      Then each is talked of with its houses and its place

    # test: RoundGossipTests.OfPromisesSettled_TellsAWordKeptOrBroken_AndNothingOfAVoidOne
    Scenario: A word of a barony kept or broken is talked of when a private war ends
      When a private war ends with one promise kept, one broken and one void
      Then the kept word and the broken one are talked of
      And the void one is not

  Rule: A rumour is told in one sentence

    # test: RumourWordsTests.Sentence_TellsOfLiveries_TakenChangedLeftAndCastOff
    # test: RumourWordsTests.Sentence_TellsOfAHeadOfHouseDubbed_AtHisLordsHand
    # test: RumourWordsTests.Sentence_TellsOfAnOfficeGivenOrTakenBack
    # test: RumourWordsTests.Sentence_TellsOfAManorBought_ByItsNameAndVillage
    # test: RumourWordsTests.Sentence_TellsOfABaronyPromised_KeptOrBroken
    # test: RumourWordsTests.Sentence_TellsOfALordWhoseNameSankBelowTheLeavingMark
    Scenario: Each kind of rumour has its sentence
      Then a livery taken reads "They say Beaumont has taken Willoughby's fee."
      And a head dubbed reads "They say the head of Beaumont was dubbed knight at Willoughby's hand."
      And a manor bought reads "They say Beaumont has bought Hall manor at Kenilworth."

    # test: RumourWordsTests.Sentence_TellsOfAnOfficeEmpty_AndWhoseGiftItIs
    Scenario: An empty office says whose gift it is
      Then it reads "The bailiff's place at Kenilworth stands empty; it is Clarence's to give."

    # test: RumourWordsTests.Sentence_GivesEveryKindItsOwnWords
    Scenario: No kind of rumour is left without words
      Then every kind of rumour has a sentence of its own

  Rule: News is the newest rumour the player has not heard, of the speaker's realm or shire

    # test: NewsOfTheRealmTests.OfTheRealm_TellsTheNewestRumourOfTheShireFirst_ThenTheNewestOfTheRealm
    Scenario: A lord tells the news of the shire they stand in first
      Given an older rumour of Warwickshire and two newer of Kent
      When a lord of the realm is asked for news in Warwickshire
      Then he tells the rumour of Warwickshire
      And in Essex he tells the newest rumour of Kent

    # test: NewsOfTheRealmTests.OfTheRealm_TellsTheNextRumour_OnceTheFirstIsHeard
    # test: NewsOfTheRealmTests.OfTheRealm_IsNull_WhenEveryRumourOfTheRealmIsHeard
    # test: NewsOfTheRealmTests.OfTheShire_DoesNotMarkTheRumourHeard_UntilItIsTold
    Scenario: What the player has heard is not told again, by anyone
      When the player has heard the newest rumour
      Then the next one is told on asking again
      And when he has heard them all he is told "I have heard nothing new."
      And a rumour only looked at is not counted heard

    # test: NewsOfTheRealmTests.OfTheRealm_LeavesOutTheRumoursOfAnotherRealm
    # test: NewsOfTheRealmTests.OfTheRealm_LeavesOutTheDoingsOfThePlayersOwnHouse
    # test: NewsOfTheRealmTests.OfTheRealm_LeavesOutAChangeOfLivery_AwayFromThePlayersHouse
    Scenario: A lord tells nothing of another realm, nor of the player's own doings
      Then a rumour of Scotland is not told by a lord of England
      And a rumour that names the player's own house in any part, even as the lord a house left, is not told to the player

    # test: NewsOfTheRealmTests.OfTheRealm_LeavesOutTheRumoursOfAHouseThatIsNoMore_AndCountsThemHeard
    # test: NewsOfTheRealmTests.OfTheRealm_TellsTheRumoursOfASee_ThoughASeeIsNoHouseOfTheMap
    Scenario: Nobody tells of a house that is no more
      Given a rumour of Beaumont and Lancaster, and Lancaster has since been destroyed
      When a lord is asked for news
      Then he passes over that rumour, which counts as heard from then on
      And a rumour of a see is still told

    # test: NewsOfTheRealmTests.OfTheShire_TellsOnlyTheRumoursOfThatShire
    Scenario: A headman tells only the news of his shire
      Then a headman of Warwickshire tells rumours of Warwickshire and no other

    # test: RumourLogTests.HeardRumours_SavesOnlyTheRumoursStillTalkedOf
    Scenario: What the player has heard is saved with the campaign
      Then the rumours he has heard and that are still talked of are remembered after a load

  Rule: Any lord can be asked whose livery he wears and what he holds

    # test: HouseWordsTests.Answer_NeverNamesThePlayersHouseToHisFace_AmongTheHousesOfHisBadge
    Scenario: The player's house is spoken of beside the others of the badge
      Given Fitzhugh, the player's house and Sutton wear Warwick's livery
      Then Warwick says "2 houses wear my badge beside your own: Fitzhugh and Sutton."

    # test: HouseWordsTests.Answer_SpeaksOfThePlayerAsHisLord_AndOfAnOfficeOfThePlayersGift_ToHisFace
    Scenario: The player's man speaks of him to his face
      Given Beaumont wears the player's livery and is Bailiff of Kenilworth by the player's gift
      Then he says "I wear your livery. My house is Bailiff of Kenilworth, of your gift."

    # test: ShireWordsTests.Answer_SpeaksOfThePlayersOwnHouse_ToHisFace
    Scenario: The shire's sheriff is the player
      Then the answer says "You are its sheriff, and its justice's place stands empty." and never names his house

    # test: ShireWordsTests.Answer_SpeaksOfThePlayersHouseAmongThePowers_AsYourHouse
    Scenario: The player's house among the powers of the shire
      Then "Your house is the greatest power there; next comes Neville." or "next come your house and Neville"

    # test: ShireWordsTests.Answer_SaysNextComes_WhenOneHouseFollowsTheGreatest
    Scenario: One house follows the greatest
      Then "Percy is the greatest power there; next comes Neville."

    # test: ShireWordsTests.Answer_SpeaksOfTheDominantHouse_WithoutHeOrShe
    Scenario: Both of the shire's places stand empty
      Then "Its sheriff's and its justice's places stand empty."

    # test: LandWordsTests.Answer_NeverNamesThePlayersHouseToHisFace
    Scenario: A headman speaks of the player's own land to his face
      Then "Kenilworth is your own land. Its other manors are held by Grey. You are the sheriff of Warwickshire."

    # test: OpeningWordsTests.Answer_NeverSendsThePlayerToTheLordHimself_ForHisOwnManorOrOfficeOfHisGift
    Scenario: A lord never sends the player to himself
      Then "Hall manor at Kenilworth is to be had for 6000 denars; it is mine to sell, so speak to me of it."
      And "The place of Sheriff of Warwickshire stands empty, and it is mine to give; speak to me of it."

    # test: HouseWordsTests.Answer_NamesHisLord_HisOfficesOfWhoseGift_AndTheHousesThatWearHisBadge
    Scenario: A lord names his lord, his offices and his men
      Given Beaumont wears Warwick's livery, is bailiff of Kenilworth by Clarence's gift and retains Grey
      When the player asks "Whose livery do you wear, and what do you hold?"
      Then he says "I wear Warwick's livery. My house is Bailiff of Kenilworth, of Clarence's gift. One house wears my badge: Grey."

    # test: HouseWordsTests.Answer_SaysHeIsNoMansMan_HoldsNoOffice_AndCountsTheHousesPastThree
    # test: HouseWordsTests.Answer_SaysHeRules_WhenHisHouseRulesARealm
    Scenario: A lord of no man's livery, or a king, says so
      Then a lord with no lord says "I am no man's man." and names three of his men and counts the rest
      And a king says "I rule, and wear no man's livery."

    # test: HouseWordsTests.Answer_EndsOnTheBond_WhenTheyWearTheSameBadge
    # test: HouseWordsTests.Answer_EndsOnTheBond_WhenThePlayerIsHisLordOrHisMan
    Scenario: A lord says how he and the player stand
      Then a lord of the same livery adds "We wear the same badge, you and I."
      And the player's own man adds "I am your man."
      And the player's own lord adds "And you are my man."

    # test: HouseWordsTests.Answer_WarnsThePlayer_WhenTheirLordsAreAtFeud
    # test: HouseWordsTests.Answer_SaysWhoseFeudItIs_WhenOneSideHasNoLord
    Scenario: A lord warns the player when their sides are at private war
      Then a lord whose lord is at feud with the player's lord adds "Your lord and mine are at feud. Mind how you ride."
      And one whose lord is at feud with the player himself says "My lord is at feud with you."

    # test: AddressWordsTests.Hail_CallsThePlayerByWhatHeIs
    # test: AddressWordsTests.Hail_IsMyMan_FromHisOwnLord_AndMyLord_FromHisOwnRetainer
    # test: AddressWordsTests.Address_HailsThePlayerAtTheEndOfTheFirstSentence
    # test: AddressWordsTests.Address_HailsThePlayerAtTheEnd_WhenTheAnswerHasNoFullStop
    Scenario Outline: A lord calls the player by what he is
      Given the player is <degree> named Harry
      When a lord answers him
      Then the first sentence of the answer ends ", <hail>."

      Examples:
        | degree              | hail         |
        | a commoner          | fellow       |
        | a gentleman         | Master Harry |
        | an esquire          | Harry        |
        | a knight            | Sir Harry    |
        | a baron or greater  | my lord      |
        | his own lord's man  | my man       |
        | his own retainer's lord | my lord  |

    # test: AddressWordsTests.Hail_CallsAWomanByWhatSheIs_NeverMyLordNorSir
    # test: AddressWordsTests.Hail_IsByHerDegree_FromHerOwnLord_AndMyLady_FromHerOwnRetainer
    Scenario Outline: A lady is never hailed "my lord" nor "Sir"
      Given the player is a woman, <degree>, named Joan
      When a lord answers her
      Then the first sentence of the answer ends ", <hail>."

      Examples:
        | degree                  | hail          |
        | a commoner              | good woman    |
        | a gentleman             | Mistress Joan |
        | an esquire              | Joan          |
        | a knight                | Dame Joan     |
        | a baron or greater      | my lady       |
        | a knight, her lord's    | Dame Joan     |
        | her own retainer's lady | my lady       |

    # test: AddressWordsTests.Lordly_IsMyLady_ForALady_AndMyLord_ForALord
    # test: MusterWordsTests.Address_HailsALadyAsMyLady_AndALordAsMyLord
    Scenario: The player hails a lady "my lady"
      Given the lord whose livery the player wears is a lady
      When the player asks "What would you have of me, my lady?" or "You sent for me, my lady."
      Then the line is filled from the sex of the hero spoken to, the same way in the talk and the muster

  Rule: From his answer the player can go on asking

    # test: LordshipWordsTests.Answer_SpeaksOfHisLordsNameInWords_NeverTheNumber
    # test: LordshipWordsTests.Answer_SpeaksOfHimselfInTheFirstPerson_WhenHeHasNoLord
    # test: LordshipWordsTests.Answer_SaysHeRetainsNoManOfTheDegree_WhenThePlayerIsBelowAGentleman
    # test: ReputeBandsTests.Of_SortsANameIntoItsBand_TheLowestStartingWhereRetainersLeave
    Scenario: What manner of lord is his lord
      When the player asks what manner of lord the speaker's lord is, or the speaker when he has none
      Then the lord's name for good lordship is told in one of five bands, never as a number
      And whether his livery has room, and the fee he gives a man of the player's degree

    # test: LordshipWordsTests.Answer_SpeaksToThePlayersFace_WhenTheLordAskedAboutIsThePlayer
    Scenario: The player's own retainer speaks of the player to the player's face
      Given the speaker wears the player's livery
      When the player asks "What do men say of me as a lord?"
      Then he says "You are held a good lord to your men. Your livery has room for another house."

    # test: ShireWordsTests.Answer_SpeaksOfTheDominantHouse_WithoutHeOrShe
    # test: RumourWordsTests.Sentence_NeverSpeaksOfAnotherHeroAsHeOrShe
    # test: OpeningWordsTests.Answer_TellsOfAFeudWithBaroniesToPromise_HisOwnOrHisLords
    Scenario: The talk names other heroes without "he" or "she"
      Then the dominant house of a shire is one "none can stand against that house"
      And no rumour says "he", "his", "him", "she" or "her" of anyone
      And a feud's baronies are promised "to the knights of that livery who serve in it"

    # test: EnlistUseCaseTests.Refusal_IsEnlisted_AndSavesNothing_WhenNothingBarsTheHero
    # test: EnlistUseCaseTests.Refusal_GivesTheSameBarAsExecute_WhenTheLordKeepsNoCompany
    Scenario: A lord offers his company only when he would take the player into it
      When the player asks whether there is a place going
      Then the lord tells of his company only when enlisting with him now would be granted, by the same bars as the request itself

    # test: NeglectedOfficesTests.OfPatron_NamesTheOffice_WhoseLastDutyWasLeftUndone
    # test: NeglectedOfficesTests.OfPatron_IsEmpty_ForAnotherPatron_AndOnceTheNextDutyIsDone
    # test: NeglectedOfficesTests.OfPatron_IsEmpty_WhenNoDutyWasNeglected
    # test: NeglectedOfficesTests.Reproach_SaysTheDutyLapsed_InOneSentence_OrNothing
    Scenario: The patron of an office whose last duty was neglected says so
      Given the player let the last duty of his place as Sheriff of Warwickshire, of York's gift, lapse
      When the player speaks to the head of York's house
      Then York ends his answer "You let your duty as Sheriff of Warwickshire lapse, and I have not forgotten it."
      And says it in "What would you have of me" when he is the player's own lord, else in "Whose livery do you wear"
      And says nothing once the next duty of that office is done

    # test: ShireWordsTests.Answer_NamesTheGovernmentTheOfficersAndTheDominantHouseWithTheNextTwo
    # test: ShireWordsTests.Answer_NamesTheGreatestThree_WhenNoHouseRules
    # test: ShireWordsTests.Answer_SaysHeCannotTell_WhenTheyStandInNoShire
    Scenario: Who rules this shire
      When the player asks "Who rules this shire?" in Warwickshire
      Then the lord names its government and governor, its sheriff and justice, and the dominant house with the next two
      And with no dominant house, the greatest three

    # test: PlacesGoingTests.Told_PutsAVacantOfficeInHisOwnGiftFirst_WithTheFavourItAsks
    # test: PlacesGoingTests.Told_OffersHisLivery_ToAGentlemanHeCouldRetain
    # test: PlacesGoingTests.Told_OffersNoLivery_ToACommoner_ButHisCompany_WhenHeWouldEnlistHim
    # test: PlacesGoingTests.Told_TellsOfHisFeudAndItsBaronies_ToAKnight
    # test: PlacesGoingTests.Told_TellsOfHisOwnLordsFeud_WhenHeWearsALordsLivery
    # test: PlacesGoingTests.Told_SaysNothingOfBaronies_ToAGentleman
    # test: PlacesGoingTests.Told_TellsOfAVacantOfficeOfTheShireInAnothersGift_AndWhoseItIs
    # test: PlacesGoingTests.Told_TellsOfTheCheapestManorOfTheShireThePlayerCouldBuy
    # test: PlacesGoingTests.Told_TellsThreeAtMost_OneOfEachKind_TheBestFirst
    Scenario: Is there a place going for one like me
      When the player asks whether there is a place going
      Then the lord tells at most three openings, one of each kind, the best first:
        an office in his own gift, his livery, his company, his lord's feud with baronies to promise,
        an office of the shire in another's gift, a manor of the shire the player could buy

    # test: OpeningWordsTests.Answer_TellsOfAnOfficeInHisGift_AndTheFavourItWants
    # test: OpeningWordsTests.Answer_TellsOfHisLiveryAndHisCompany
    # test: OpeningWordsTests.Answer_TellsOfAFeudWithBaroniesToPromise_HisOwnOrHisLords
    # test: OpeningWordsTests.Answer_SaysWhoToSee_ForAnOfficeOfTheShireOrAManor
    # test: OpeningWordsTests.Answer_IsNoneThatIKnow_WhenNothingIsGoing
    # test: OpeningWordsTests.Answer_TellsEachOpening_InTheOrderGiven
    Scenario: Each opening is one sentence that says who to see
      Then an office in his gift reads "The bailiff's place at Kenilworth is mine to give, and it stands empty. Earn 15 of my favour and ask me for it."
      And an office of the shire reads "The place of Sheriff of Warwickshire stands empty; see Lancaster, whose gift it is."
      And with nothing going he says "None that I know."

  Rule: Notables speak of their own place

    # test: LandWordsTests.Answer_ForAVillage_NamesItsLordTheHoldersOfItsManorsItsEmptyBailiwickAndTheSheriff
    # test: LandWordsTests.Answer_ForATown_SpeaksOfNoManors_AndNamesItsSteward
    # test: LandWordsTests.Answer_SaysTheLandIsTheChurchs_OnChurchLand
    Scenario: Whose land is this
      When the player asks a headman "Whose land is this?"
      Then he names the lord or the see, who holds the manors, three named and the rest counted
      And the bailiff, or that the place stands empty and whose gift it is
      And the sheriff of the shire

    # test: LandWordsTests.Answer_SaysFirstWhatThePlayerHoldsThereHimself
    Scenario: What the player holds there is said first
      Given the player holds Hall manor and the bailiwick of Kenilworth
      Then the headman begins "You hold Hall manor here yourself."

  Rule: The player's own lord and his own men answer as such

    # test: ServiceWordsTests.FromYourLord_SpeaksTheServicePagesRowInTheFirstPerson_AndSaysTheFeeIsPaid
    # test: ServiceWordsTests.FromYourLord_OwnsHeIsBehindWithTheFees_WhenHeCannotShowAWeeksFees
    # test: ServiceWordsTests.FromYourLord_TellsAnEsquireAtWhatFavourHeWouldDubHim
    Scenario: What would you have of me, my lord (or my lady)
      When the player asks his own lord
      Then the lord says how his favour stands in words, what it opens next as the Service page's row has it, and whether fees are owed

    # test: ServiceWordsTests.FromYourMan_TellsHisDegreeHisFeeAndARecentBattleAtYourSide
    Scenario: How does your house fare
      When the player asks a house of his livery
      Then it tells its degree, whether its fee is paid, and a battle won at his side when it is recent
