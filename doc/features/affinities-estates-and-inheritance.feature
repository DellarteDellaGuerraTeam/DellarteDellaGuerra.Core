# These scenarios are pinned by the xUnit tests named in the `# test:` comments in
# `Bannerlord.Affinities.Tests` (src/submodules/Affinities), and are not run by a Gherkin runner.
Feature: Estates and inheritance
  Every village has a demesne manor that belongs to its lord, and the bigger villages have one or
  two lesser manors that can be bought, sold back, inherited and forfeited. Church land never
  changes hands. When the head of a house that climbed the gentry ladder dies, his degree, his
  favour and his lands pass to an heir, on terms.

  Background:
    Given a village lorded over by the house "lord"
    And a house "holder" that holds land in that village

  Rule: The survey lays out the manors of a village by its hearths

    # test: ManorSurveyTests.Execute_CreatesManorsByHearths_AtTheSecondAndThirdManorThresholds
    Scenario Outline: The number of manors depends on the hearths
      Given a village with <hearths> hearths
      When the manors are surveyed
      Then <manors> manors are created in it

      Examples:
        | hearths | manors |
        | 1       | 1      |
        | 299     | 1      |
        | 300     | 2      |
        | 599     | 2      |
        | 600     | 3      |
        | 1000    | 3      |

    # test: ManorSurveyTests.Execute_CreatesOnlyTheDemesne_UnderThreeHundredHearths
    Scenario: A small village has only the demesne
      Given a village with 299 hearths
      When the manors are surveyed
      Then its only manor is the demesne

    # test: ManorSurveyTests.Execute_LaysOutDemesneAndGrange_AtThreeHundredHearths
    Scenario: A village of 300 hearths gets a grange
      Given a village with 300 hearths
      When the manors are surveyed
      Then it has a demesne and a lesser grange but no hall

    # test: ManorSurveyTests.Execute_LaysOutDemesneGrangeAndHall_AtSixHundredHearths
    Scenario: A village of 600 hearths gets a grange and a hall
      Given a village with 600 hearths
      When the manors are surveyed
      Then it has a demesne, a lesser grange and a lesser hall

    # test: ManorSurveyTests.Execute_SetsDemesneRentToTwentyPerHearth_ForAnyVillage
    # test: ManorSurveyTests.Execute_ChargesOneHearthOfRent_ForAVillageWithNoHearths
    Scenario: The demesne rent is twenty a year for every hearth
      Given a village with 299 hearths
      When the manors are surveyed
      Then the demesne rent is 5980 a year
      And a village with no hearths still pays the rent of one hearth

    # test: ManorSurveyTests.Execute_SetsLesserRentToSixtyPercentOfDemesne_AtThreeHundredHearths
    # test: ManorSurveyTests.Execute_SetsBothLesserManorsToSixtyPercent_AtSixHundredHearths
    Scenario: Lesser manors pay sixty percent of the demesne rent
      Given a village with 300 hearths and a demesne rent of 6000
      When the manors are surveyed
      Then the grange rent is 3600 a year
      And in a village of 600 hearths the grange and the hall each pay 7200 against a demesne of 12000

    # test: ManorSurveyTests.Execute_GivesEveryManorToTheLordOfTheVillage_WhenTheVillageIsLorded
    Scenario: A new manor belongs to the lord of its village
      Given a village with 600 hearths lorded over by "lord"
      When the manors are surveyed
      Then every manor of the village is held by "lord"

    # test: ManorSurveyTests.Execute_LeavesManorsHeldByNobody_WhenTheVillageHasNoLord
    Scenario: A village with no lord has manors nobody holds
      Given a village with 600 hearths that has no lord
      When the manors are surveyed
      Then no manor of the village has a holder

    # test: ManorSurveyTests.Execute_LeavesChurchManorsHeldByNobodyAndMarkedAsChurchLand_ForAChurchVillage
    Scenario: Church villages have church land that nobody holds
      Given a church village with 600 hearths
      When the manors are surveyed
      Then three manors are laid out, each marked as church land, and none has a lay holder

    # test: ManorSurveyTests.Execute_MarksNoManorAsChurchLand_ForALayVillage
    Scenario: Lay villages have no church land
      Given a lay village with 600 hearths
      When the manors are surveyed
      Then no manor of the village is church land

    # test: ManorSurveyTests.Execute_NamesManorsAfterTheVillage_ForEachKindOfManor
    Scenario: Manors are named after their village
      Given a village called "Wick" with 600 hearths
      When the manors are surveyed
      Then the manors are called "Wick Manor", "Wick Grange" and "Wick Hall"

    # test: ManorSurveyTests.Execute_StartsManorsHeldWithNoGuardianOrHostileClock_ForANewVillage
    Scenario: A new manor starts clean
      Given a village with 600 hearths
      When the manors are surveyed
      Then every manor is held outright with no guardian, no hostile clock and no levy on record

    # test: ManorSurveyTests.Execute_CreatesNothing_WhenTheSurveyIsRunAgain
    Scenario: The survey is idempotent
      Given a village that has already been surveyed
      When the manors are surveyed again
      Then no manors are created and the village keeps its three manors

    # test: ManorSurveyTests.Execute_LeavesAnAlteredManorAlone_WhenTheSurveyIsRunAgain
    Scenario: A second survey does not undo what happened to a manor
      Given a surveyed village whose grange has since been bought by "holder"
      When the manors are surveyed again
      Then the grange is still held by "holder"

    # test: ManorSurveyTests.Execute_SurveysOnlyTheNewVillages_WhenSomeAreAlreadySurveyed
    Scenario: A second survey picks up villages that are new
      Given a surveyed village with two manors and a new village of 600 hearths
      When the manors are surveyed
      Then three manors are created and only for the new village

    # test: ManorSurveyTests.Execute_ReturnsTheTotalOfManorsCreated_ForSeveralVillages
    Scenario: The survey counts the manors it creates across villages
      Given villages of 100, 300 and 600 hearths
      When the manors are surveyed
      Then six manors are created

    # test: ManorSurveyTests.Execute_CreatesNothing_WhenThereAreNoVillages
    Scenario: There is nothing to survey
      Given no villages
      When the manors are surveyed
      Then no manors exist

  Rule: A manor pays its rent to whoever collects it

    # test: EstateIncomeTests.AnnualIncomeOf_SumsTheRentOfEveryHeldManor_ForAHouseWithSeveral
    Scenario: A house's yearly income is the rent of its manors
      Given "holder" holds manors paying 3600 and 1200 a year
      When the income of "holder" is worked out
      Then it is 4800 a year

    # test: EstateIncomeTests.AnnualIncomeOf_IgnoresOtherHousesManors_ForAHouseWithNone
    Scenario: Another house's manors are not mine
      Given only "lord" holds a manor
      When the income of "holder" is worked out
      Then it is nothing

    # test: EstateIncomeTests.AnnualIncomeOf_ExcludesManors_InLiveryOrWardship
    Scenario Outline: A manor in livery or wardship is not yet the heir's income
      Given "holder" holds a manor that is <status>
      When the income of "holder" is worked out
      Then it is nothing

      Examples:
        | status      |
        | in livery   |
        | in wardship |

    # test: EstateIncomeTests.AnnualIncomeOf_CountsTheRentAnyway_WhenTheVillageIsRavaged
    Scenario: A ravaged village still counts toward the yearly income on paper
      Given "holder" holds a manor paying 3600 a year in a ravaged village
      When the income of "holder" is worked out
      Then it is 3600 a year

    # test: EstateIncomeTests.CollectorOf_ReturnsTheHolder_ForAnOrdinaryManor
    Scenario: The holder collects the rent of an ordinary manor
      Given "holder" holds a lesser manor
      When we ask who collects its rent
      Then "holder" does

    # test: EstateIncomeTests.CollectorOf_ReturnsTheLord_ForTheDemesneHeldByTheLord
    Scenario: The lord collects the rent of his own demesne
      Given "lord" holds the demesne
      When we ask who collects its rent
      Then "lord" does

    # test: EstateIncomeTests.CollectorOf_ReturnsNobody_ForChurchLand
    Scenario: Nobody collects the rent of church land
      Given a church manor
      When we ask who collects its rent
      Then nobody does

    # test: EstateIncomeTests.CollectorOf_ReturnsNobody_WhenTheVillageIsRavaged
    Scenario: Rents stop while the village is ravaged
      Given the village is ravaged and "holder" holds a lesser manor
      When we ask who collects its rent
      Then nobody does

    # test: EstateIncomeTests.CollectorOf_ReturnsTheHolderAgain_WhenTheVillageIsNoLongerRavaged
    Scenario: Rents resume when the village recovers
      Given the village was ravaged and has recovered
      When we ask who collects the rent of the manor of "holder"
      Then "holder" does

    # test: EstateIncomeTests.CollectorOf_ReturnsNobody_WhenTheHolderIsAtWarWithTheLord
    Scenario: Rents stop while the holder is at war with the lord of the village
      Given "holder" is at war with "lord"
      When we ask who collects the rent of the manor of "holder"
      Then nobody does

    # test: EstateIncomeTests.CollectorOf_ReturnsTheGuardian_ForAManorInLivery
    Scenario: The guardian collects the rent of a manor in livery
      Given a manor in livery whose guardian is "lord"
      When we ask who collects its rent
      Then "lord" does

    # test: EstateIncomeTests.CollectorOf_ReturnsTheGuardian_ForAManorInWardship
    Scenario: The guardian collects the rent of a manor in wardship
      Given a manor in wardship whose guardian is "lord"
      When we ask who collects its rent
      Then "lord" does

    # test: EstateIncomeTests.CollectorOf_ReturnsTheGuardian_ForAManorInLiveryWhoseHolderIsAtWarWithTheLord
    Scenario: A war does not take the guardian's rent from him
      Given a manor in livery whose guardian is "lord" and whose holder is at war with "lord"
      When we ask who collects its rent
      Then "lord" does

    # test: EstateIncomeTests.CollectorOf_ReturnsNobody_ForAManorInLiveryInARavagedVillage
    Scenario: A ravaged village pays even the guardian nothing
      Given a manor in livery in a ravaged village
      When we ask who collects its rent
      Then nobody does

    # test: EstateIncomeTests.CollectorOf_ReturnsNobody_ForAManorInLiveryWithNoGuardian
    Scenario: A manor in livery with no guardian pays nobody
      Given a manor in livery that has no guardian
      When we ask who collects its rent
      Then nobody does

    # test: EstateIncomeTests.IsAtOddsWithLord_IsTrue_WhenTheHolderIsAtWarWithTheLord
    # test: EstateIncomeTests.IsAtOddsWithLord_IsTrue_WhenTheWarWasDeclaredByTheLord
    Scenario: A holder at war with the lord is at odds with him, whoever declared the war
      Given "holder" and "lord" are at war
      When we ask whether the holder is at odds with the lord
      Then he is

    # test: EstateIncomeTests.IsAtOddsWithLord_IsFalse_WhenTheHolderIsAtPeaceWithTheLord
    Scenario: A holder at peace with the lord is not at odds with him
      Given "holder" and "lord" are at peace
      When we ask whether the holder is at odds with the lord
      Then he is not

    # test: EstateIncomeTests.IsAtOddsWithLord_IsFalse_WhenTheHolderIsAtWarWithSomeoneElse
    Scenario: A war with a third house does not matter
      Given "holder" is at war with another house but not with "lord"
      When we ask whether the holder is at odds with the lord
      Then he is not

    # test: EstateIncomeTests.IsAtOddsWithLord_IsFalse_WhenTheHolderIsTheLord
    Scenario: The lord is never at odds with himself
      Given the lord holds a lesser manor in his own village
      When we ask whether the holder is at odds with the lord
      Then he is not

    # test: EstateIncomeTests.IsAtOddsWithLord_IsFalse_WhenNobodyHoldsTheManor
    Scenario: A manor nobody holds is at odds with nobody
      Given a manor with no holder
      When we ask whether the holder is at odds with the lord
      Then he is not

    # test: EstateIncomeTests.IsAtOddsWithLord_IsFalse_WhenTheVillageHasNoLord
    Scenario: A village without a lord has nobody to be at odds with
      Given the village has no lord and "holder" is at war with "lord"
      When we ask whether the holder is at odds with the lord
      Then he is not

  Rule: A house of esquire degree or better buys a manor for three years' rent

    # test: PurchaseManorUseCaseTests.PriceOf_IsThreeYearsRent_ForAnyManor
    Scenario: The price of a manor is three years' rent
      Given a manor paying 3600 a year
      When we ask its price
      Then it is 10800

    # test: PurchaseManorUseCaseTests.Execute_ReturnsBought_WhenTheBuyerCanPay
    # test: PurchaseManorUseCaseTests.Execute_MakesTheBuyerTheHolder_WhenTheManorIsBought
    Scenario: A buyer who can pay gets the manor
      Given "holder" holds a lesser manor paying 3600 a year
      And the head of the house "buyer" has 10800 gold
      When "buyer" buys the manor
      Then the purchase goes through
      And "buyer" holds the manor

    # test: PurchaseManorUseCaseTests.Execute_TakesThePriceFromTheBuyersHead_WhenTheManorIsBought
    # test: PurchaseManorUseCaseTests.Execute_GivesThePriceToTheSellersHead_WhenTheManorIsBought
    Scenario: The gold moves from the buyer's head to the seller's head
      Given the head of "buyer" has 15000 gold and the head of "holder" has 100
      When "buyer" buys a manor paying 3600 a year from "holder"
      Then the head of "buyer" has 4200 gold
      And the head of "holder" has 10900 gold

    # test: PurchaseManorUseCaseTests.Execute_BuysTheManorFromTheLord_WhenTheLordIsTheHolder
    Scenario: A buyer can buy a lesser manor from the lord himself
      Given "lord" holds a lesser manor paying 3600 a year
      When "buyer" buys the manor
      Then the head of "lord" is paid 10800

    # test: PurchaseManorUseCaseTests.Execute_TakesGoldAndLeavesNobodyPaid_WhenNobodyHoldsTheManor
    Scenario: A manor nobody holds is bought from nobody
      Given a lesser manor with no holder
      When "buyer" buys the manor
      Then "buyer" pays the price and nobody is paid

    # test: PurchaseManorUseCaseTests.Execute_ClearsTheHostileClock_WhenTheManorIsBought
    Scenario: A new holder starts without a grudge on the clock
      Given a manor whose hostile clock is running
      When "buyer" buys the manor
      Then its hostile clock is cleared

    # test: PurchaseManorUseCaseTests.Execute_ReturnsBought_WhenTheBuyerHasExactlyThePrice
    Scenario: A buyer with exactly the price can buy
      Given the head of "buyer" has exactly 10800 gold and the manor costs 10800
      When "buyer" buys the manor
      Then the purchase goes through
      And the head of "buyer" has no gold left

    # test: PurchaseManorUseCaseTests.Execute_ReturnsCannotAfford_WhenTheBuyerIsOneGoldShort
    # test: PurchaseManorUseCaseTests.Execute_ChangesNothing_WhenTheBuyerCannotAfford
    Scenario: A buyer one gold short cannot afford the manor
      Given the head of "buyer" has 10799 gold and the manor costs 10800
      When "buyer" buys the manor
      Then the purchase is refused because he cannot afford it
      And the manor, the gold of both heads and the holder are unchanged

    # test: PurchaseManorUseCaseTests.Execute_ReturnsCannotAfford_WhenTheBuyerHouseHasNoHead
    Scenario: A house with no head cannot pay
      Given the house "buyer" has no head
      When "buyer" buys the manor
      Then the purchase is refused because he cannot afford it

    # test: PurchaseManorUseCaseTests.Execute_ReturnsNoSuchManor_WhenTheManorDoesNotExist
    Scenario: There is no such manor
      Given no manor called "missing"
      When "buyer" buys "missing"
      Then the purchase is refused because there is no such manor

    # test: PurchaseManorUseCaseTests.Execute_ReturnsNotForSale_ForTheDemesne
    # test: PurchaseManorUseCaseTests.Refusal_ReturnsNotForSale_WhenTheLordWantsToBuyBackHisOwnDemesne
    Scenario: The demesne is never for sale
      Given the lord's demesne
      When anyone, the lord included, tries to buy it
      Then the purchase is refused because it is not for sale

    # test: PurchaseManorUseCaseTests.Execute_ReturnsNotForSale_ForChurchLand
    Scenario: Church land is never for sale
      Given a church manor
      When "buyer" tries to buy it
      Then the purchase is refused because it is not for sale

    # test: PurchaseManorUseCaseTests.Execute_ReturnsNotForSale_ForAManorInLiveryOrWardship
    Scenario Outline: A manor in livery or wardship is not for sale
      Given a manor that is <status>
      When "buyer" tries to buy it
      Then the purchase is refused because it is not for sale

      Examples:
        | status      |
        | in livery   |
        | in wardship |

    # test: PurchaseManorUseCaseTests.Execute_ReturnsAlreadyYours_WhenTheBuyerHoldsTheManor
    Scenario: A house cannot buy what it already holds
      Given "holder" holds a lesser manor
      When "holder" tries to buy it
      Then the purchase is refused because it is already his

    # test: PurchaseManorUseCaseTests.Execute_ReturnsRankTooLow_WhenTheBuyerIsAGentleman
    # test: PurchaseManorUseCaseTests.Execute_ReturnsRankTooLow_WhenTheBuyerIsACommoner
    Scenario Outline: A buyer below esquire cannot buy land
      Given the head of "buyer" stands as a <degree> on the ladder
      When "buyer" tries to buy a manor
      Then the purchase is refused because his rank is too low

      Examples:
        | degree    |
        | gentleman |
        | commoner  |

    # test: PurchaseManorUseCaseTests.Execute_ReturnsBought_WhenTheBuyerIsAnEsquire
    # test: PurchaseManorUseCaseTests.Execute_ReturnsBought_WhenTheBuyerIsAKnight
    # test: PurchaseManorUseCaseTests.Execute_ReturnsBought_WhenTheBuyerHasNoLadderRecord
    Scenario Outline: An esquire or better can buy land
      Given the head of "buyer" is <degree>
      When "buyer" buys a manor
      Then the purchase goes through

      Examples:
        | degree                       |
        | an esquire                   |
        | a knight                     |
        | a lord born with no ladder   |

    # test: PurchaseManorUseCaseTests.Execute_ReturnsBought_WhenAPeerageLiftsACommonerBuyer
    Scenario: A peerage lifts the house above its head's ladder place
      Given the head of "buyer" is a commoner but the house holds a barony
      When "buyer" buys a manor
      Then the purchase goes through

    # test: PurchaseManorUseCaseTests.Execute_ReturnsSellerHostile_WhenTheBuyerIsAtWarWithTheHolder
    Scenario: Nobody sells land to an enemy
      Given "buyer" is at war with "holder"
      When "buyer" tries to buy the manor of "holder"
      Then the purchase is refused because the seller is hostile

    # test: PurchaseManorUseCaseTests.Execute_ReturnsRankTooLow_WhenTheBuyerIsBothLowAndAtWar
    Scenario: Rank is checked before the war
      Given the head of "buyer" is a gentleman and "buyer" is at war with "holder"
      When "buyer" tries to buy the manor of "holder"
      Then the purchase is refused because his rank is too low

    # test: PurchaseManorUseCaseTests.Refusal_ReturnsNull_WhenTheHouseCanBuy
    Scenario: Nothing stands in the way of a purchase
      Given a buyer who can buy a manor
      When we ask why he cannot buy it
      Then there is no reason

    # test: PurchaseManorUseCaseTests.Refusal_ReturnsTheReason_WhenTheHouseCannotBuy
    Scenario: The reason for a refusal is given
      Given a buyer with no gold
      When we ask why he cannot buy a manor
      Then the reason is that he cannot afford it

    # test: PurchaseManorUseCaseTests.Refusal_MovesNoGold_WhenTheHouseCanBuy
    Scenario: Asking is not buying
      Given a buyer who can buy a manor
      When we ask why he cannot buy it
      Then no gold moves and the holder is unchanged

  Rule: A house sells a manor back to the lord for two years' rent

    # test: SellManorUseCaseTests.ProceedsOf_IsTwoYearsRent_ForAnyManor
    Scenario: The resale price of a manor is two years' rent
      Given a manor paying 3600 a year
      When we ask what it fetches on resale
      Then it is 7200

    # test: SellManorUseCaseTests.Execute_ReturnsSold_WhenTheHolderSellsAHeldManor
    # test: SellManorUseCaseTests.Execute_PaysTheProceedsToTheSellersHead_WhenTheManorIsSold
    Scenario: The holder sells a manor and is paid
      Given the head of "holder" has 100 gold and holds a manor paying 3600 a year
      And the head of "lord" has 10000 gold
      When "holder" sells the manor
      Then the sale goes through
      And the head of "holder" has 7300 gold

    # test: SellManorUseCaseTests.Execute_TakesTheProceedsFromTheLordsHead_WhenTheManorIsSold
    # test: SellManorUseCaseTests.Execute_CreatesNoGold_WhenTheManorIsSold
    Scenario: The lord pays for the manor out of his own purse
      Given the head of "lord" has 10000 gold and the manor fetches 7200
      When "holder" sells the manor
      Then the head of "lord" has 2800 gold
      And no gold is created: what the seller gains the lord loses

    # test: SellManorUseCaseTests.Execute_ReturnsSold_WhenTheLordHasExactlyTheProceeds
    Scenario: A lord with exactly the price can buy
      Given the head of "lord" has exactly 7200 gold and the manor fetches 7200
      When "holder" sells the manor
      Then the sale goes through
      And the head of "lord" has no gold left and holds the manor

    # test: SellManorUseCaseTests.Execute_ReturnsLordCannotPay_WhenTheLordIsOneGoldShort
    # test: SellManorUseCaseTests.Execute_ChangesNothing_WhenTheLordIsOneGoldShort
    Scenario: A lord one gold short cannot buy
      Given the head of "lord" has 7199 gold and the manor fetches 7200
      When "holder" sells the manor
      Then the lord cannot pay
      And the manor stays with "holder" and no gold moves

    # test: SellManorUseCaseTests.Execute_KeepsTheHostileClock_WhenTheLordCannotPay
    Scenario: A refused sale leaves the hostile clock running
      Given a manor whose hostile clock is running and a lord without the gold
      When "holder" sells it
      Then the lord cannot pay
      And its hostile clock is still running

    # test: SellManorUseCaseTests.Execute_ReturnsNoBuyer_WhenTheVillageHasNoLord
    Scenario: A village with no lord has nobody to buy the manor back
      Given the village has no lord
      When "holder" sells his manor there
      Then there is no buyer
      And the manor stays with "holder" and no gold moves

    # test: SellManorUseCaseTests.Execute_ReturnsLordCannotPay_WhenTheLordHouseHasNoHead
    Scenario: A lord's house with no head cannot buy the manor back
      Given the house "lord" has no head
      When "holder" sells his manor
      Then the lord cannot pay
      And the manor stays with "holder" and no gold moves

    # test: SellManorUseCaseTests.Execute_ReturnsNoBuyer_WhenTheSellerIsTheLordOfTheVillage
    Scenario: A lord cannot sell a manor to himself
      Given "lord" holds a lesser manor in his own village
      When "lord" sells it
      Then there is no buyer
      And the manor stays with "lord" and no gold moves

    # test: SellManorUseCaseTests.Execute_ReturnsTheManorToTheLordOfTheVillage_WhenTheManorIsSold
    Scenario: The manor goes back to the lord of the village
      Given "holder" holds a lesser manor in the village of "lord"
      When "holder" sells the manor
      Then "lord" holds it

    # test: SellManorUseCaseTests.Execute_ReturnsTheManorToTheCurrentLordAndTakesHisGold_WhenTheLordshipHasChanged
    Scenario: The manor goes to whoever lords over the village today, and he pays
      Given the village has passed from "lord" to "newlord", whose head has 9000 gold
      When "holder" sells his manor there
      Then "newlord" holds it
      And the head of "newlord" has 1800 gold and the head of "lord" has lost nothing

    # test: SellManorUseCaseTests.Execute_ClearsTheHostileClock_WhenTheManorIsSold
    Scenario: A sold manor loses its hostile clock
      Given a manor whose hostile clock is running
      When "holder" sells it
      Then its hostile clock is cleared

    # test: SellManorUseCaseTests.Execute_ReturnsNotYours_WhenTheManorDoesNotExist
    Scenario: There is no such manor to sell
      Given no manor called "missing"
      When "holder" sells "missing"
      Then the manor is not the seller's to sell

    # test: SellManorUseCaseTests.Execute_ReturnsNotYours_WhenTheSellerHouseHasNoHead
    Scenario: A house with no head cannot sell
      Given the house "holder" has no head
      When "holder" sells its manor
      Then the manor is not the seller's to sell

    # test: SellManorUseCaseTests.Execute_ReturnsNotYours_ForTheDemesne
    Scenario: The demesne cannot be sold
      Given "holder" somehow holds a demesne manor
      When "holder" sells it
      Then the manor is not the seller's to sell

    # test: SellManorUseCaseTests.Execute_ReturnsNotYours_ForChurchLand
    Scenario: Church land cannot be sold
      Given a church manor
      When "holder" sells it
      Then the manor is not the seller's to sell

    # test: SellManorUseCaseTests.Execute_ReturnsNotYours_WhenTheSellerIsNotTheHolder
    # test: SellManorUseCaseTests.Execute_ChangesNothing_WhenTheSaleIsRefusedAsNotYours
    Scenario: A house cannot sell another house's manor
      Given "holder" holds a manor
      When "lord" tries to sell it
      Then the manor is not the seller's to sell
      And the holder and both heads' gold are unchanged

    # test: SellManorUseCaseTests.Execute_ReturnsNotYours_WhenTheManorIsNotTheSellersAndTheLordCannotPay
    Scenario: Ownership is judged before the lord's purse
      Given "holder" holds a manor and the head of "lord" has no gold
      When "lord" tries to sell it
      Then the manor is not the seller's to sell

    # test: SellManorUseCaseTests.Execute_ReturnsNotYours_ForAManorInLiveryOrWardship
    Scenario Outline: A manor in livery or wardship cannot be sold
      Given a manor that is <status>
      When its holder sells it
      Then the manor is not the seller's to sell

      Examples:
        | status      |
        | in livery   |
        | in wardship |

  Rule: The lord's demesne follows the lordship, and a holder at war with the lord forfeits after thirty days

    # test: ReviewManorsUseCaseTests.Execute_HandsTheDemesneToTheNewLord_WhenTheVillageChangesLord
    Scenario: The demesne follows a new lord
      Given the demesne is held by "lord"
      And the village passes to "newlord"
      When the manors are reviewed
      Then "newlord" holds the demesne

    # test: ReviewManorsUseCaseTests.Execute_LeavesTheDemesneWithTheLord_WhenTheLordshipIsUnchanged
    Scenario: The demesne stays with the lord who keeps the village
      Given the demesne is held by "lord" and he still lords over the village
      When the manors are reviewed
      Then "lord" still holds the demesne

    # test: ReviewManorsUseCaseTests.Execute_TakesTheDemesneFromItsHolder_WhenTheVillageHasNoLordLeft
    Scenario: A village without a lord leaves the demesne without a holder
      Given the demesne is held by "lord" and the village loses its lord
      When the manors are reviewed
      Then nobody holds the demesne

    # test: ReviewManorsUseCaseTests.Execute_LeavesChurchDemesneAlone_WhenTheVillageHasALord
    Scenario: Church demesne follows no lord
      Given a church demesne in a village that has a lord
      When the manors are reviewed
      Then nobody holds it

    # test: ReviewManorsUseCaseTests.Execute_ForfeitsNothingOfTheDemesne_WhenTheLordIsAtWarWithItsHolder
    Scenario: The demesne is never forfeited
      Given the demesne is held by "lord" who is at war with "holder"
      When the manors are reviewed
      Then nothing is forfeited and no hostile clock starts

    # test: ReviewManorsUseCaseTests.FollowTheLords_HandsTheDemesneToTheNewLord_WhenTheSeatChangesHands
    Scenario: The demesne follows a new lord the moment the seat changes hands
      Given the demesne is held by "lord"
      And the seat its village is bound to passes to "newlord"
      When the demesnes follow their lords on the change of owner, before any daily review
      Then "newlord" holds the demesne

    # test: ReviewManorsUseCaseTests.FollowTheLords_LeavesChurchDemesneAlone_WhenTheVillageHasALord
    Scenario: Church demesne follows no lord when a seat changes hands
      Given a church demesne in a village that has a lord
      When the demesnes follow their lords on a change of owner
      Then nobody holds it

    # test: ReviewManorsUseCaseTests.FollowTheLords_ForfeitsNothingAndStartsNoClock_ThoughAHolderIsLongAtWarWithTheLord
    Scenario: A change of owner forfeits nothing: forfeiture waits for the daily review
      Given "holder" holds a manor whose hostile clock started on day 10, and another with no clock, and is at war with "lord"
      When the demesnes follow their lords on a change of owner
      Then "holder" keeps both manors, the first clock still reads day 10, and no clock starts on the second

    # test: EstateAffairsTests.HowLandIsHad_SaysWhoBuysLandWhoGrantsItAndThatASeatBringsItsDemesne
    Scenario: The Estates page tells a man who holds no land how land is had, whatever his degree
      Given a player of any degree, a baron among them, whose house holds no manor
      When he reads the Estates page
      Then it reads "You hold no land" with "Land is sold to an esquire or better, and a lord grants it to his own men. A seat brings with it the demesne of its villages."

    # test: ReviewManorsUseCaseTests.Execute_StartsTheHostileClock_WhenTheHolderIsFirstFoundAtWarWithTheLord
    Scenario: The hostile clock starts the first day the holder is found at war with the lord
      Given "holder" holds a lesser manor and falls out with "lord" on day 10
      When the manors are reviewed on day 10
      Then nothing is forfeited
      And the hostile clock reads day 10 and "holder" still holds the manor

    # test: ReviewManorsUseCaseTests.Execute_KeepsTheClockWhereItWas_WhenTheWarContinues
    Scenario: The clock keeps its start while the war goes on
      Given the hostile clock started on day 10 and the war continues
      When the manors are reviewed on day 20
      Then the hostile clock still reads day 10

    # test: ReviewManorsUseCaseTests.Execute_KeepsTheManorWithItsHolder_OnTheTwentyNinthDayOfWar
    Scenario: Twenty-nine days of war do not forfeit the manor
      Given the hostile clock started on day 10 and the war continues
      When the manors are reviewed on day 39
      Then nothing is forfeited and "holder" still holds the manor

    # test: ReviewManorsUseCaseTests.Execute_ForfeitsTheManorToTheLord_OnTheThirtiethDayOfWar
    Scenario: Thirty days of war forfeit the manor to the lord
      Given the hostile clock started on day 10 and the war continues
      When the manors are reviewed on day 40
      Then one manor is forfeited
      And "lord" holds it

    # test: ReviewManorsUseCaseTests.Execute_ClearsTheHostileClockOfAForfeitedManor_WhenItPassesToTheLord
    Scenario: A forfeited manor starts clean in the lord's hands
      Given a manor is forfeited on day 40
      When the manors are reviewed
      Then its hostile clock is cleared

    # test: ReviewManorsUseCaseTests.Execute_ReturnsTheForfeitedManorAsItStoodBefore_WhenItPassesToTheLord
    Scenario: The forfeiture report shows the manor as it stood before
      Given the hostile clock started on day 10 and the war continues
      When the manors are reviewed on day 40
      Then the reported manor still names "holder" and day 10

    # test: ReviewManorsUseCaseTests.Execute_ForfeitsTheManorToTheCurrentLord_WhenTheLordshipChangedDuringTheWar
    Scenario: The manor is forfeit to the lord of the day, not the lord of the quarrel
      Given the village passed to "newlord" and "holder" is at war with him
      When the forfeiture falls due
      Then "newlord" holds the manor

    # test: ReviewManorsUseCaseTests.Execute_ResetsTheClock_WhenPeaceIsMade
    Scenario: Peace stops the clock
      Given the hostile clock started on day 10 and peace is made
      When the manors are reviewed on day 20
      Then nothing is forfeited and the hostile clock is cleared

    # test: ReviewManorsUseCaseTests.Execute_RestartsTheClockFromTheNewWar_WhenWarBreaksOutAfterPeace
    Scenario: A new war starts a new clock
      Given war on day 10, peace on day 20 and war again
      When the manors are reviewed on day 45
      Then nothing is forfeited and the hostile clock reads day 45

    # test: ReviewManorsUseCaseTests.Execute_LeavesChurchLandAlone_WhenItsNominalHolderIsAtWar
    Scenario: Church land is never forfeited
      Given a church manor whose nominal holder is at war with the lord
      When the manors are reviewed
      Then nothing is forfeited and no hostile clock starts

    # test: ReviewManorsUseCaseTests.Execute_DoesNotStartAHostileClock_ForAManorInLiveryOrWardship
    Scenario Outline: A manor in livery or wardship never starts a hostile clock
      Given "holder" holds a manor that is <status> and is at war with "lord"
      When the manors are reviewed
      Then nothing is forfeited and no hostile clock starts

      Examples:
        | status      |
        | in livery   |
        | in wardship |

    # test: ReviewManorsUseCaseTests.Execute_DoesNotForfeit_ForAManorInLiveryOrWardshipAfterALongWar
    Scenario Outline: A manor in livery or wardship is not forfeited however long the war lasts
      Given "holder" holds a manor that is <status> and has been at war with "lord" since day 10
      When the manors are reviewed on day 100
      Then nothing is forfeited and the manor is unchanged

      Examples:
        | status      |
        | in livery   |
        | in wardship |

    # test: ReviewManorsUseCaseTests.Execute_ForfeitsAHeldManorButNotOneInWardship_WhenBothHoldersAreLongAtWar
    Scenario: Only the manor held outright is forfeited
      Given "holder" is at war with "lord" for thirty days, holding one manor outright and one in wardship
      When the manors are reviewed
      Then only the manor held outright is forfeited and the ward stays with "holder"

    # test: ReviewManorsUseCaseTests.Execute_LeavesManorsAlone_WhenTheLordHoldsThemHimself
    Scenario: The lord's own lesser manor is not at odds with him
      Given "lord" holds a lesser manor in his own village
      When the manors are reviewed
      Then nothing is forfeited and no hostile clock starts

    # test: ReviewManorsUseCaseTests.Execute_ForfeitsOnlyTheManorsOfTheHostileHolder_WhenSeveralHoldersOweTheLord
    Scenario: Only the enemy's manor is forfeited
      Given "holder" is at war with "lord" for thirty days and "friend" is not
      When the manors are reviewed
      Then only the manor of "holder" is forfeited

  Rule: A holder calls up tenants as recruits once a season

    # test: TenantLevyUseCaseTests.Execute_CallsUpRentOverSixHundredMen_WithAtLeastOne
    Scenario Outline: A manor yields one man for every 600 of rent, and at least one
      Given a manor paying <rent> a year
      When the holder calls up his tenants
      Then <men> men answer

      Examples:
        | rent | men |
        | 0    | 1   |
        | 599  | 1   |
        | 600  | 1   |
        | 1199 | 1   |
        | 1200 | 2   |
        | 3600 | 6   |
        | 7200 | 12  |

    # test: TenantLevyUseCaseTests.Execute_CallsUpNoMoreThanTwelveMen_FromOneManor
    Scenario Outline: One manor never yields more than twelve men
      Given a manor paying <rent> a year
      When the holder calls up his tenants
      Then 12 men answer

      Examples:
        | rent  |
        | 7200  |
        | 7800  |
        | 30000 |

    # test: TenantLevyUseCaseTests.Execute_SumsTheMenOfEveryManorTheHouseHoldsInTheVillage_ForSeveralManors
    Scenario: Several manors in a village yield their men together
      Given "holder" holds manors paying 3600 and 7200 in the village
      When the holder calls up his tenants
      Then 18 men answer

    # test: TenantLevyUseCaseTests.Execute_RecordsTheLevyDay_WhenTenantsAreCalledUp
    Scenario: The levy is put on record
      Given "holder" holds a manor
      When the holder calls up his tenants on day 10
      Then the manor records day 10 as its last levy

    # test: TenantLevyUseCaseTests.Execute_ReturnsNobody_OnTheSameDayAgain
    Scenario: The tenants cannot be called up twice in a day
      Given the tenants were called up on day 10
      When the holder calls them up again on day 10
      Then nobody answers

    # test: TenantLevyUseCaseTests.Execute_ReturnsNobody_TwentyDaysAfterTheLastLevy
    Scenario: Twenty days is too soon
      Given the tenants were called up on day 10
      When the holder calls them up on day 30
      Then nobody answers

    # test: TenantLevyUseCaseTests.Execute_CallsTheTenantsUpAgain_TwentyOneDaysAfterTheLastLevy
    Scenario: A season later the tenants answer again
      Given the tenants were called up on day 10
      When the holder calls them up on day 31
      Then 6 men answer
      And the manor records day 31 as its last levy

    # test: TenantLevyUseCaseTests.Execute_CallsUpOnlyTheManorsThatAreReady_WhenOneWasLeviedRecently
    Scenario: A manor levied recently is skipped but the others answer
      Given one of two manors was levied on day 25
      When the holder calls up his tenants on day 30
      Then only the other manor's 6 men answer

    # test: TenantLevyUseCaseTests.Execute_LeavesTheLevyDayAlone_WhenNothingIsCalledUp
    Scenario: A refused levy does not move the clock
      Given a manor last levied on day 5
      When the holder calls up his tenants on day 10
      Then the manor still records day 5

    # test: TenantLevyUseCaseTests.Execute_ReturnsNobody_ForManorsInAnotherVillage
    Scenario: Tenants answer only in the village asked
      Given "holder" holds a manor in v1
      When the holder calls up the tenants of another village
      Then nobody answers

    # test: TenantLevyUseCaseTests.Execute_ReturnsNobody_ForManorsHeldByAnotherHouse
    Scenario: A house calls up only its own tenants
      Given "holder" holds the manor
      When "lord" calls up the tenants of the village
      Then nobody answers and the manor records no levy

    # test: TenantLevyUseCaseTests.Execute_ReturnsNobody_ForAManorInLiveryOrWardship
    Scenario Outline: A manor in livery or wardship yields no men to its holder
      Given a manor that is <status>
      When the holder calls up his tenants
      Then nobody answers

      Examples:
        | status      |
        | in livery   |
        | in wardship |

    # test: TenantLevyUseCaseTests.Execute_ReturnsNobody_WhenTheVillageIsRavaged
    Scenario: A ravaged village has no men to give
      Given the village is ravaged
      When the holder calls up his tenants
      Then nobody answers

    # test: TenantLevyUseCaseTests.Execute_ReturnsNobody_WhenTheHolderIsAtWarWithTheLord
    Scenario: Tenants will not follow a holder at war with their lord
      Given "holder" is at war with "lord"
      When the holder calls up his tenants
      Then nobody answers

    # test: TenantLevyUseCaseTests.Execute_ReturnsNobody_ForChurchLand
    Scenario: Church tenants are not called up
      Given a church manor
      When the holder calls up his tenants
      Then nobody answers

    # test: TenantLevyUseCaseTests.Available_CountsTheMenTheHouseCouldCallUp_ForItsManors
    Scenario: The men available are counted across the house's manors
      Given "holder" holds manors paying 3600 and 1200
      When we ask how many men he could call up
      Then 8 are available

    # test: TenantLevyUseCaseTests.Available_CallsUpNoMoreThanTwelveMen_FromOneManor
    Scenario: The men available from one manor are capped at twelve
      Given "holder" holds a manor paying 30000
      When we ask how many men he could call up
      Then 12 are available

    # test: TenantLevyUseCaseTests.Available_CallsNobodyUp_WhenAskedBeforeALevy
    Scenario: Asking does not call anybody up
      Given "holder" holds a manor
      When we ask how many men he could call up
      Then the manor records no levy

    # test: TenantLevyUseCaseTests.Available_AgreesWithTheLevy_ForTheSameDay
    Scenario: The men available are the men who answer
      Given "holder" holds a manor paying 7200
      When he calls up his tenants after asking how many are available
      Then as many answer as were available

    # test: TenantLevyUseCaseTests.Available_ReturnsNobody_ForTwentyDaysAfterALevy
    Scenario: No men are available twenty days after a levy
      Given the tenants were called up on day 10
      When we ask on day 30 how many are available
      Then none are

    # test: TenantLevyUseCaseTests.Available_ReturnsMen_TwentyOneDaysAfterALevy
    Scenario: Men are available again twenty-one days after a levy
      Given the tenants were called up on day 10
      When we ask on day 31 how many are available
      Then 6 are

    # test: TenantLevyUseCaseTests.Available_ReturnsNobody_ForAHouseThatDoesNotCollectTheRent
    Scenario: No men are available from a house that does not collect the rent
      Given "holder" is at war with "lord"
      When we ask how many men he could call up
      Then none are available

  Rule: Lords with spare gold buy manors, the dearest they can afford

    # test: LordsBuyManorsUseCaseTests.Execute_BuysOnlyManorsInVillagesOfTheBuyersOwnRealm
    Scenario: A lord buys only in villages of his own realm
      Given "buyer" is of England, a dearer manor lies in a village of a Scottish lord and a cheaper one in an English village
      When the lords buy manors
      Then "buyer" holds the English manor and the Scottish one is left to its holder

    # test: LordsBuyManorsUseCaseTests.Execute_BuysTheManor_WhenTheLordHasGoldAboveTheReserve
    # test: LordsBuyManorsUseCaseTests.Execute_ReturnsTheManorAsBought_WhenAPurchaseIsMade
    Scenario: A lord with spare gold buys a manor
      Given "buyer" has 60000 gold in reserve plus the 10800 price of a manor
      When the lords buy manors
      Then "buyer" holds the manor and it is reported as bought by him

    # test: LordsBuyManorsUseCaseTests.Execute_MovesTheGoldFromBuyerToSeller_WhenAPurchaseIsMade
    Scenario: The gold moves from the lord to the seller
      Given "buyer" has 72000 gold and "holder" 500
      When the lords buy a manor paying 3600 a year from "holder"
      Then "buyer" has 61200 gold
      And "holder" has 11300

    # test: LordsBuyManorsUseCaseTests.Execute_BuysTheManor_WhenTheLordHasExactlyTheReservePlusThePrice
    Scenario: A lord may spend down to his reserve
      Given "buyer" has exactly the 60000 reserve plus the price
      When the lords buy manors
      Then he buys the manor and is left with the reserve

    # test: LordsBuyManorsUseCaseTests.Execute_BuysNothing_WhenThePriceWouldDipIntoTheReserve
    Scenario: A lord never spends his reserve
      Given "buyer" has one gold less than the reserve plus the price
      When the lords buy manors
      Then nothing is bought and the gold and the manor are unchanged

    # test: LordsBuyManorsUseCaseTests.Execute_BuysNothing_WhenTheLordHasLessThanTheReserve
    Scenario: A lord below his reserve buys nothing
      Given "buyer" has 59999 gold
      When the lords buy manors
      Then nothing is bought

    # test: LordsBuyManorsUseCaseTests.Execute_NeverBuysFromTheProtectedSeller_WhenItsManorIsTheOnlyOneOnSale
    Scenario: The player's manors are never bought from under him
      Given only the protected "holder" has a manor on sale
      When the lords buy manors
      Then nothing is bought

    # test: LordsBuyManorsUseCaseTests.Execute_BuysFromAnotherSeller_WhenTheDearestManorBelongsToTheProtectedOne
    Scenario: A lord passes over the protected seller for a cheaper manor of another
      Given the dearest manor belongs to the protected "holder" and a cheaper one to "other"
      When the lords buy manors
      Then he buys the cheaper manor of "other"

    # test: LordsBuyManorsUseCaseTests.Execute_BuysFromAnyone_WhenNoSellerIsProtected
    Scenario: With no protected seller anyone's manor can be bought
      Given a manor of "holder" and no protected seller
      When the lords buy manors
      Then the manor is bought

    # test: LordsBuyManorsUseCaseTests.Execute_BuysFromTheLordOfTheVillage_WhenHeHoldsALesserManor
    Scenario: A lord may buy a lesser manor from the lord of its village
      Given "lord" holds a lesser manor
      When the lords buy manors
      Then it is bought and the head of "lord" is paid

    # test: LordsBuyManorsUseCaseTests.Execute_MakesAtMostOnePurchase_WhenSeveralManorsAreAffordable
    Scenario: A lord makes at most one purchase
      Given "buyer" is rich and three manors are on sale
      When the lords buy manors
      Then one manor is bought

    # test: LordsBuyManorsUseCaseTests.Execute_ChoosesTheDearestAffordableManor_WhenTheDearestIsBeyondHisMeans
    Scenario: A lord buys the dearest manor within his means
      Given "buyer" has 71000 gold and manors paying 6000, 3600 and 1200 are on sale
      When the lords buy manors
      Then he buys the one paying 3600

    # test: LordsBuyManorsUseCaseTests.Execute_ChoosesTheDearestManor_WhenAllAreAffordable
    Scenario: A rich lord buys the dearest manor of all
      Given "buyer" is rich and manors paying 1200, 6000 and 3600 are on sale
      When the lords buy manors
      Then he buys the one paying 6000

    # test: LordsBuyManorsUseCaseTests.Execute_ChoosesTheFirstByIdAmongEquallyDearManors_WhenRentsTie
    Scenario: Equal rents are settled by manor id
      Given manors "a" and "b" paying the same
      When the lords buy manors
      Then he buys "a"

    # test: LordsBuyManorsUseCaseTests.Execute_LetsEachBuyerBuyOnce_WhenSeveralBuyersCompete
    Scenario: Each buyer buys once and takes what he can afford
      Given one lord who is rich and another who can afford only the middling manor
      When the lords buy manors
      Then the first takes the dearest and the second the middling one

    # test: LordsBuyManorsUseCaseTests.Execute_BreaksARentTieByOrdinalId_WhenCultureOrderWouldDisagree
    Scenario: Equal rents are settled by plain letter order, capitals first
      Given manors "a" and "B" paying the same
      When the lords buy manors
      Then he buys "B"

    # test: LordsBuyManorsUseCaseTests.Execute_DoesNotLetALaterBuyerBuyTheManorAnEarlierBuyerJustBought_WhenItIsTheOnlyManorOnSale
    Scenario: A manor bought this round cannot be bought again this round
      Given two rich lords and one manor on sale
      When the lords buy manors
      Then only the first makes a purchase and the second keeps his gold

    # test: LordsBuyManorsUseCaseTests.Execute_GivesALaterBuyerHisNextBestManor_WhenTheDearestWasJustBought
    Scenario: A later buyer takes his next-best manor
      Given two rich lords and three manors on sale
      When the lords buy manors
      Then the first takes the dearest, the second takes the middling one, and the cheapest stays unsold

    # test: LordsBuyManorsUseCaseTests.Execute_BuysNothing_ForABuyerWithoutAHead
    Scenario: A house without a head cannot buy
      Given the house "buyer" has no head
      When the lords buy manors
      Then nothing is bought

    # test: LordsBuyManorsUseCaseTests.Execute_SkipsTheDemesneAndChurchLand_WhenChoosing
    Scenario: The demesne and church land are not on the market
      Given a costly demesne, costly church land and a cheap lesser manor
      When the lords buy manors
      Then he buys the lesser manor

    # test: LordsBuyManorsUseCaseTests.Execute_SkipsManorsInLiveryAndWardship_WhenChoosing
    Scenario: A manor in livery or wardship is not on the market
      Given the only manors are in livery and in wardship
      When the lords buy manors
      Then nothing is bought

    # test: LordsBuyManorsUseCaseTests.Execute_SkipsManorsTheBuyerAlreadyHolds_WhenChoosing
    Scenario: A lord does not buy what he already holds
      Given "buyer" holds the dearest manor himself
      When the lords buy manors
      Then he buys another manor

    # test: LordsBuyManorsUseCaseTests.Execute_SkipsManorsOfAnEnemy_WhenChoosing
    Scenario: A lord does not buy from an enemy
      Given "buyer" is at war with "holder" whose manor is the dearest
      When the lords buy manors
      Then he buys a manor of someone else

    # test: LordsBuyManorsUseCaseTests.Execute_BuysNothing_WhenTheBuyerIsBelowTheRankToBuy
    Scenario: A buyer below esquire buys nothing
      Given the head of "buyer" is a gentleman
      When the lords buy manors
      Then nothing is bought

    # test: LordsBuyManorsUseCaseTests.Execute_ReturnsNothing_WhenThereAreNoBuyers
    Scenario: No buyers, no sales
      Given a manor on sale and no buyers
      When the lords buy manors
      Then nothing is bought

    # test: LordsBuyManorsUseCaseTests.Execute_ReturnsNothing_WhenThereAreNoManors
    Scenario: No manors, no sales
      Given a rich buyer and no manors
      When the lords buy manors
      Then nothing is bought

  Rule: Rents change hands as zero-sum account lines

    # test: EstateAccountsTests.Draw_CreditsTheHolderTheDailyRent_ForAManorHeldByAnotherHouse
    Scenario: The holder is credited the daily rent
      Given "holder" holds a lesser manor paying 4200 a year in the village of "lord"
      When the day's accounts are drawn
      Then "holder" is credited 50 as manor rents

    # test: EstateAccountsTests.Draw_DebitsTheLordOfTheVillageTheSameAmount_ForAManorHeldByAnotherHouse
    Scenario: The lord of the village is debited the same rent
      Given "holder" holds a lesser manor paying 4200 a year in the village of "lord"
      When the day's accounts are drawn
      Then "lord" is debited 50 as manor rents paid

    # test: EstateAccountsTests.Draw_CreatesNoGold_ForAManorHeldByAnotherHouse
    Scenario: The rents create no gold
      Given "holder" holds a lesser manor paying 3600 a year
      When the day's accounts are drawn
      Then there are two lines and they sum to zero

    # test: EstateAccountsTests.Draw_RoundsTheDailyRentFromTheAnnualRentOverEightyFourDays
    Scenario Outline: The daily rent is the annual rent over eighty-four days, rounded
      Given a lesser manor paying <annual> a year held by another house
      When the day's accounts are drawn
      Then the holder is credited <daily>

      Examples:
        | annual | daily |
        | 3600   | 43    |
        | 4200   | 50    |
        | 6000   | 71    |
        | 1200   | 14    |
        | 41     | 0     |
        | 63     | 1     |

    # test: EstateAccountsTests.Draw_AddsTwoLinesPerManor_WhenTheHouseHoldsSeveral
    Scenario: Each manor adds its own two lines
      Given "holder" holds manors paying 4200 and 8400 a year
      When the day's accounts are drawn
      Then there are four lines, "holder" gains 150 and "lord" loses 150

    # test: EstateAccountsTests.Draw_IsEmpty_ForTheDemesne
    Scenario: The demesne moves no rent
      Given the lord's demesne
      When the day's accounts are drawn
      Then there are no lines

    # test: EstateAccountsTests.Draw_IsEmpty_ForALesserManorHeldByTheLordOfItsVillage
    Scenario: The lord's own lesser manor moves no rent
      Given "lord" holds a lesser manor in his own village
      When the day's accounts are drawn
      Then there are no lines

    # test: EstateAccountsTests.Draw_IsEmpty_ForChurchLand
    Scenario: Church land moves no rent
      Given a church manor
      When the day's accounts are drawn
      Then there are no lines

    # test: EstateAccountsTests.Draw_IsEmpty_ForAManorWithNoHolder
    Scenario: A manor nobody holds moves no rent
      Given a lesser manor with no holder
      When the day's accounts are drawn
      Then there are no lines

    # test: EstateAccountsTests.Draw_IsEmpty_ForAManorInLiveryOrWardship
    Scenario Outline: A manor in livery or wardship moves no rent
      Given a manor that is <status>
      When the day's accounts are drawn
      Then there are no lines

      Examples:
        | status      |
        | in livery   |
        | in wardship |

    # test: EstateAccountsTests.Draw_IsEmpty_WhenTheVillageIsRavaged
    Scenario: A ravaged village moves no rent
      Given the village is ravaged
      When the day's accounts are drawn
      Then there are no lines

    # test: EstateAccountsTests.Draw_IsEmpty_WhenTheHolderIsAtWarWithTheLord
    Scenario: A holder at war with the lord moves no rent
      Given "holder" is at war with "lord"
      When the day's accounts are drawn
      Then there are no lines

    # test: EstateAccountsTests.Draw_ResumesTheRent_WhenPeaceIsMade
    Scenario: Rent moves again after peace
      Given "holder" was at war with "lord" and peace is made
      When the day's accounts are drawn
      Then the two rent lines are back

    # test: EstateAccountsTests.Draw_MovesNothing_WhenTheVillageHasNoLord
    Scenario: A village with no lord has nobody to pay the holder out of
      Given the village has no lord
      When the day's accounts are drawn
      Then no rent is drawn, for the holder or anyone

    # test: EstateAccountsTests.Draw_IsEmpty_WhenThereAreNoManors
    Scenario: No manors, no accounts
      Given there are no manors
      When the day's accounts are drawn
      Then there are no lines

  Rule: Gentle blood is inherited, knighthood is not, and a peerage is inherited whole as a barony

    # test: InheritanceRulesTests.HeirRankFor_PassesGentleBloodButNotKnighthood_ForEveryDegree
    # test: SuccessionUseCaseTests.Execute_ReportsAndPlacesTheHeirRank_ForEveryDegreeOfTheDeadMan_WhenTheHouseHoldsNoPeerage
    Scenario Outline: The heir's degree by the dead man's degree, in a house without a title
      Given the dead man stood as <deceased>
      And his house holds no peerage
      When his heir inherits
      Then the heir stands as <heir>

      Examples:
        | deceased  | heir      |
        | commoner  | commoner  |
        | gentleman | gentleman |
        | esquire   | esquire   |
        | knight    | esquire   |
        | baron     | esquire   |
        | earl      | esquire   |
        | duke      | esquire   |
        | king      | esquire   |

    # test: SuccessionUseCaseTests.Execute_PlacesTheHeirAsBaron_WhenTheHouseHoldsAPeerage
    # test: SuccessionUseCaseTests.Execute_PlacesTheHeirAsBaron_WhateverTheDeadMansRank_WhenTheHouseHoldsAPeerage
    Scenario Outline: The heir of a titled house is a baron, whatever the dead man's degree
      Given his house holds a peerage
      And the dead man stood as <deceased>
      When his heir inherits
      Then the heir stands as baron

      Examples:
        | deceased |
        | commoner |
        | esquire  |
        | knight   |
        | baron    |
        | earl     |
        | duke     |

    # test: SuccessionUseCaseTests.Execute_PlacesTheHeirAsBaron_WhenTheTitledHouseHeadHadNoRecord
    Scenario: The heir of a titled house is a baron even when the dead head had no record
      Given his house holds a peerage
      And the dead man was never placed on the ladder
      When his heir inherits
      Then the heir stands as baron

    # test: SuccessionUseCaseTests.Execute_PlacesTheHeirAsEsquire_WhenAnUntitledKnightDies
    Scenario: The heir of an untitled knight is still an esquire
      Given a dead knight whose house holds no peerage
      When his heir inherits
      Then the heir stands as esquire

    # test: SuccessionUseCaseTests.Execute_LeavesAnotherHousesPeerageOutOfIt_WhenTheDeadMansHouseIsUntitled
    Scenario: Another house's title does not raise the heir
      Given a dead knight whose house holds no peerage, in a realm where another house is an earl's
      When his heir inherits
      Then the heir stands as esquire

    # test: InheritanceRulesTests.Defaults_AreEighteenYearsOneYearsReliefAndTwentyDaysOfService_ForANewRuleSet
    Scenario: The ordinary terms of an inheritance
      Given the ordinary rules
      Then the age of majority is 18, the relief is one year's rent and the livery service is 20 days

  Rule: At the death of the head of a house, his person's standing ends and the heir takes up his place

    # test: SuccessionUseCaseTests.Execute_DatesTheHeirsStandingFromTheDeath_WhenTheHeirIsPlaced
    Scenario: The heir's standing dates from the day of the death
      Given the head of a house dies on day 100
      When his heir inherits
      Then the heir's standing is dated day 100

    # test: SuccessionUseCaseTests.Execute_RemovesTheDeadMansStanding_WhenAnHeirInherits
    Scenario: The dead man's standing is removed
      Given the head of a house dies
      When his heir inherits
      Then the dead man has no standing on the ladder

    # test: SuccessionUseCaseTests.Execute_RemovesTheDeadMansStandingAndPlacesNobody_WhenThereIsNoHeir
    Scenario: With no heir nobody takes up the standing
      Given the head of a house dies with no heir
      When the estate is settled
      Then the dead man's standing is removed and nobody is placed on the ladder

    # test: SuccessionUseCaseTests.Execute_HalvesTheFavourWithEachPatron_WhenAnHeirInherits
    Scenario: The heir inherits half the favour with each patron
      Given the dead man had favour 10 with one patron and 40 with another
      When his heir inherits
      Then the heir has favour 5 with the first and 20 with the second

    # test: SuccessionUseCaseTests.Execute_RoundsTheInheritedFavourDown_WhenTheFavourIsOdd
    Scenario: An odd favour rounds down
      Given the dead man had favour 7 with a patron
      When his heir inherits
      Then the heir has favour 3 with him

    # test: SuccessionUseCaseTests.Execute_GivesNoFavour_WhenTheDeadManHadNone
    Scenario: No favour, none inherited
      Given the dead man had no favour with anyone
      When his heir inherits
      Then the heir has favour with nobody

    # test: SuccessionUseCaseTests.Execute_PassesNoFavour_WhenThereIsNoHeir
    Scenario: Favour passes to nobody when there is no heir
      Given the dead man had favour with a patron and no heir
      When the estate is settled
      Then nobody inherits any favour

    # test: SuccessionUseCaseTests.Execute_EndsTheIndenture_WhenTheHeadOfTheHouseDies
    Scenario: The house's indenture ends
      Given the house was indentured to a lord
      When the head of the house dies
      Then the indenture is ended

    # test: SuccessionUseCaseTests.Execute_LeavesOtherHousesIndenturesAlone_WhenTheHeadOfTheHouseDies
    Scenario: Other houses' indentures are untouched
      Given another house is indentured to the same lord
      When the head of the house dies
      Then that indenture stands

    # test: SuccessionUseCaseTests.Execute_EndsTheEnlistment_WhenTheDeadManWasServing
    Scenario: The dead man's enlistment ends
      Given the dead man was serving as a soldier
      When he dies
      Then he is no longer enlisted

    # test: SuccessionUseCaseTests.Execute_VacatesAndCountsTheOfficesOfTheHouse_WhenTheHeadDies
    Scenario: The house's offices fall vacant and are counted
      Given the house held two offices and another house one
      When the head of the house dies
      Then two offices are lost and are vacant, and the other house keeps its office

    # test: SuccessionUseCaseTests.Execute_ReportsNoOfficesLost_WhenTheHouseHeldNone
    Scenario: A house with no offices loses none
      Given the house held no offices
      When the head of the house dies
      Then no offices are lost

    # test: SuccessionUseCaseTests.Execute_VacatesTheOffices_WhenThereIsNoHeir
    Scenario: The offices fall vacant even when the house dies out
      Given the house held an office and has no heir
      When the estate is settled
      Then one office is lost and is vacant

    # test: SuccessionUseCaseTests.Execute_ReportsTheHeirRankEvenWithoutAnHeir_WhenTheHouseDiesOut
    Scenario: The heir's degree is reported even when there is no heir
      Given a dead knight with no heir
      When the estate is settled
      Then the degree that would have passed is esquire

    # test: SuccessionUseCaseTests.Execute_ReportsTheRankItWouldGive_WhenATitledHouseHasNoHeir
    Scenario: A titled house with no heir reports the baron's degree
      Given a dead knight with no heir whose house holds a peerage
      When the estate is settled
      Then the degree that would have passed is baron and nobody is placed

    # test: SuccessionTidingsTests.Wording_SaysHeSucceedsAsDuke_WhenTheLadderSaysBaronButTheHouseHoldsADukedom
    Scenario: The heir of a duke's house is told he succeeds as duke
      Given the player's widow takes up a house that holds a dukedom, placed on the ladder as a baron
      When she is told of her succession
      Then she is told "You succeed as duke."

    # test: SuccessionTidingsTests.Wording_SaysHeSucceedsAsHisRung_WhenTheHouseHoldsNoTitle
    Scenario: The heir of an untitled house is told his rung, and what waits on him
      Given the player's heir takes up an untitled house as an esquire, with 2 manors in livery and an office lost
      When he is told of his succession
      Then he is told "You succeed as esquire."
      And then "2 of your manors await livery: pay the relief, or serve their lord as a soldier."
      And then "The offices your predecessor held have fallen vacant."

    # test: SuccessionTidingsTests.Wording_SpeaksOfOneManorInTheSingular
    Scenario: One manor in livery or wardship is spoken of in the singular
      Given the player's heir takes up an untitled house as an esquire, with 1 manor in livery and 1 in wardship
      When he is told of his succession
      Then he is told "1 of your manors awaits livery: pay the relief, or serve its lord as a soldier."
      And then "1 of your manors is held in wardship until you come of age."

  Rule: When a house of the map changes its head, the new head takes the old head's place as an heir

    # test: PassOnStandingUseCaseTests.Execute_PlacesTheNewHeadAsAnHeirOfTheFormerHead
    Scenario Outline: The new head of a house stands as the heir of the old one
      Given a head of a house who stood as a <former>
      When another takes his place as head on day 40
      Then the new head stands as a <heir> since day 40

      Examples:
        | former    | heir      |
        | gentleman | gentleman |
        | esquire   | esquire   |
        | knight    | esquire   |
        | baron     | esquire   |

    # test: PassOnStandingUseCaseTests.Execute_KeepsAnEsquiresHouseAnEsquiresHouse_WhenItsHeadDies
    Scenario: An esquire's house stays an esquire's house when its head dies
      Given an esquire's house whose head dies
      When his heir becomes the head of the house
      Then the house still reads as an esquire's house

    # test: PassOnStandingUseCaseTests.Execute_PassesNothingOn_WhenTheFormerHeadWasNeverPlacedOnTheLadder
    Scenario: A lord born leaves nothing to pass on
      Given a head of a house who never had a place on the ladder
      When another takes his place as head
      Then the new head has no place on the ladder either

    # test: PassOnStandingUseCaseTests.Execute_KeepsThePlaceTheNewHeadAlreadyHas
    Scenario: A new head who already has a place keeps it
      Given an esquire whose successor already stands as a knight
      When the successor takes his place as head
      Then the successor is still a knight

    # test: PassOnStandingUseCaseTests.Execute_PlacesTheNewHeadAsACommoner_WhenTheFormerHeadWasACommoner
    Scenario: A commoner's successor is a commoner
      Given a head of a house who stood as a commoner
      When another takes his place as head
      Then the new head stands as a commoner

    # test: PassOnStandingUseCaseTests.Execute_LeavesAHeadAsHeStands_WhenHeIsNamedAsHisOwnSuccessor
    Scenario: A head named as his own successor stays as he stands
      Given a head of a house who stands as a knight since day 1
      When he is named as his own successor on day 40
      Then nothing is passed on and he is still a knight since day 1

    # test: PassOnStandingUseCaseTests.Execute_ProclaimsNothing
    Scenario: Passing on a place proclaims nothing
      Given a head of a house who stood as an esquire
      When another takes his place as head
      Then nothing is proclaimed

  Rule: A dead man's manors fall in to the lord of each village

    # test: SuccessionUseCaseTests.Execute_PutsManorsInLivery_WhenTheHeirIsEighteenOrOlder
    Scenario: A grown heir finds the manors in livery
      Given the house holds a lesser manor in the village of "lord"
      When the head dies and an heir aged 18 inherits
      Then the manor is in livery with "lord" as guardian and the house still its holder
      And one manor is counted in livery and none in wardship

    # test: SuccessionUseCaseTests.Execute_PutsManorsInWardship_WhenTheHeirIsUnderEighteen
    Scenario: A child heir's manors are in wardship
      Given the house holds a lesser manor in the village of "lord"
      When the head dies and an heir aged 17.9 inherits
      Then the manor is in wardship with "lord" as guardian
      And one manor is counted in wardship and none in livery

    # test: SuccessionUseCaseTests.Execute_EscheatsManorsToTheLord_WhenThereIsNoHeir
    Scenario: With no heir the manors escheat
      Given the house holds a lesser manor in the village of "lord"
      When the head dies and there is no heir
      Then "lord" holds the manor outright with its hostile clock cleared
      And one manor is counted as escheated

    # test: SuccessionUseCaseTests.Execute_RecordsTheDaysAlreadyServedToTheGuardian_AsTheLiveryBaseline
    Scenario: The days the heir has already served the guardian are the baseline
      Given the heir has already served "lord" for 7 days
      When the head dies and the manor falls in
      Then the manor's livery service baseline is 7

    # test: SuccessionUseCaseTests.Execute_RecordsEachGuardiansOwnBaseline_ForManorsUnderDifferentLords
    Scenario: Each guardian has his own baseline
      Given the heir has served "lord" for 7 days and another lord for 3
      When the head dies and manors in both villages fall in
      Then each manor carries the baseline of its own guardian

    # test: SuccessionUseCaseTests.Execute_LeavesManorsInTheHousesOwnVillageUntouched_WhenTheHouseLordsOverIt
    Scenario: Manors in a village the house lords over stay where they are
      Given the house itself lords over a village where it holds a lesser manor
      When the head dies
      Then the manor stays held outright and nothing is counted

    # test: SuccessionUseCaseTests.Execute_LeavesTheDemesneUntouched_WhenTheHouseIsTheLordOfTheVillage
    Scenario: The house keeps the demesne of its own village
      Given the house holds the demesne of a village it lords over
      When the head dies
      Then the demesne stays held outright by the house

    # test: SuccessionUseCaseTests.Execute_LeavesAnyDemesneUntouched_EvenWhenAnotherHouseLordsOverIt
    Scenario: A demesne is never put in livery
      Given the house holds a demesne in a village another house lords over
      When the head dies
      Then the demesne is not put in livery

    # test: SuccessionUseCaseTests.Execute_LeavesManorsAlone_WhenTheVillageHasNoLord
    Scenario: A village with no lord has nobody to take the manor in
      Given the house holds a lesser manor in a village with no lord
      When the head dies
      Then the manor stays held outright and nothing is counted

    # test: SuccessionUseCaseTests.Execute_LeavesManorsAlreadyInWardshipAlone_WhenTheHouseHeadDies
    Scenario: A manor already in wardship is not taken in again
      Given the house holds a manor already in wardship with a baseline of 4
      When the head dies
      Then the manor stays in wardship with its baseline and nothing is counted

    # test: SuccessionUseCaseTests.Execute_LeavesOtherHousesManorsAlone_WhenTheHeadOfTheHouseDies
    Scenario: Other houses' manors are untouched
      Given another house holds a lesser manor
      When the head of this house dies
      Then that manor stays held outright by the other house

    # test: SuccessionUseCaseTests.Execute_CountsEachKindOfManor_ForSeveralManorsUnderDifferentLords
    Scenario: Several manors under different lords are counted and guarded by their own lords
      Given the house holds a manor in one village and two in another under a different lord
      When the head dies and a child inherits
      Then three manors are counted in wardship, each guarded by the lord of its village

  Rule: A grown heir sues out livery by paying a relief or serving twenty days

    # test: SueLiveryUseCaseTests.ReliefOf_IsOneYearsRent_ForAnyManor
    Scenario: The relief is a year's rent
      Given a manor paying 3600 a year
      When we ask the relief
      Then it is 3600

    # test: SueLiveryUseCaseTests.ServiceOwedFor_IsTwentyDays_WhenTheHeirHasServedNothingSinceTheDeath
    Scenario: The heir owes twenty days when he has served none
      Given a manor in livery and an heir who has served the guardian not at all since the death
      When we ask the service owed
      Then it is 20 days

    # test: SueLiveryUseCaseTests.ServiceOwedFor_CountsDownFromTwenty_ForDaysServedToTheGuardianSinceTheDeath
    Scenario: The service owed counts down with the days served since the death
      Given a manor whose baseline is 10 and the heir has now served the guardian 15 days in all
      When we ask the service owed
      Then it is 15 days

    # test: SueLiveryUseCaseTests.ServiceOwedFor_IgnoresDaysServedBeforeTheDeath_ForTheBaseline
    Scenario: Days served before the death do not count
      Given a manor whose baseline is 30 and the heir has served the guardian 30 days in all
      When we ask the service owed
      Then it is 20 days

    # test: SueLiveryUseCaseTests.ServiceOwedFor_IgnoresDaysServedToOtherLords_ForTheGuardiansManor
    Scenario: Only the guardian's service counts
      Given the heir has served another lord for 50 days
      When we ask the service owed on the guardian's manor
      Then it is 20 days

    # test: SueLiveryUseCaseTests.ServiceOwedFor_IsOne_WhenNineteenDaysHaveBeenServed
    Scenario: Nineteen days served leaves one to go
      Given the heir has served the guardian 19 days since the death
      When we ask the service owed
      Then it is 1 day

    # test: SueLiveryUseCaseTests.ServiceOwedFor_IsZero_WhenTwentyDaysHaveBeenServed
    Scenario: Twenty days served leaves nothing owed
      Given the heir has served the guardian 20 days since the death
      When we ask the service owed
      Then it is nothing

    # test: SueLiveryUseCaseTests.ServiceOwedFor_NeverGoesBelowZero_WhenMoreThanTwentyDaysHaveBeenServed
    Scenario: More than twenty days served still leaves nothing owed
      Given the heir has served the guardian 45 days since the death
      When we ask the service owed
      Then it is nothing

    # test: SueLiveryUseCaseTests.ServiceOwedFor_IsZero_ForAManorWithNoGuardian
    Scenario: A manor with no guardian is owed no service
      Given a manor that has no guardian
      When we ask the service owed
      Then it is nothing

    # test: SueLiveryUseCaseTests.PayRelief_DeliversTheManor_WhenTheHeirPaysAYearsRent
    Scenario: Paying the relief delivers the manor
      Given an heir with 5000 gold and a manor in livery paying 3600
      When he pays the relief
      Then livery is delivered
      And the manor is held outright with no guardian and no baseline

    # test: SueLiveryUseCaseTests.PayRelief_TakesTheReliefFromTheHeir_WhenTheManorIsDelivered
    Scenario: The relief comes out of the heir's purse
      Given an heir with 5000 gold and a relief of 3600
      When he pays the relief
      Then he has 1400 gold

    # test: SueLiveryUseCaseTests.PayRelief_PaysTheReliefToTheGuardiansHead_WhenTheManorIsDelivered
    Scenario: The relief goes to the guardian's head
      Given an heir who pays a relief of 3600
      When he pays the relief
      Then the head of the guardian house has 3600 gold

    # test: SueLiveryUseCaseTests.PayRelief_DeliversTheManor_WhenTheHeirHasExactlyTheRelief
    Scenario: An heir with exactly the relief can pay it
      Given an heir with exactly 3600 gold
      When he pays the relief of 3600
      Then livery is delivered and he has no gold left

    # test: SueLiveryUseCaseTests.PayRelief_ReturnsCannotAfford_WhenTheHeirIsOneGoldShort
    # test: SueLiveryUseCaseTests.PayRelief_ChangesNothing_WhenTheHeirCannotAfford
    Scenario: An heir one gold short cannot pay the relief
      Given an heir with 3599 gold and a relief of 3600
      When he pays the relief
      Then he cannot afford it
      And the manor stays in livery and no gold moves

    # test: SueLiveryUseCaseTests.PayRelief_DeliversTheManor_WhenTheGuardianHasNoHead
    Scenario: Livery is delivered even if the guardian house has no head to receive the gold
      Given the guardian house has no head
      When the heir pays the relief
      Then livery is delivered

    # test: SueLiveryUseCaseTests.PayRelief_ReturnsNotInLivery_WhenTheManorDoesNotExist
    Scenario: There is no such manor to sue livery of
      Given no manor called "missing"
      When the heir pays the relief for it
      Then it is not in livery

    # test: SueLiveryUseCaseTests.PayRelief_ReturnsNotInLivery_WhenTheManorIsHeldOutright
    Scenario: A manor held outright needs no livery
      Given a manor held outright
      When the heir pays the relief for it
      Then it is not in livery and no gold is taken

    # test: SueLiveryUseCaseTests.PayRelief_ReturnsNotInLivery_WhenTheManorIsStillInWardship
    Scenario: A manor in wardship cannot be sued out yet
      Given a manor in wardship
      When the heir pays the relief for it
      Then it is not in livery

    # test: SueLiveryUseCaseTests.PayRelief_ReturnsNotInLivery_WhenTheManorBelongsToAnotherHouse
    Scenario: An heir cannot sue livery of another house's manor
      Given a manor in livery held by his house
      When another house pays the relief for it
      Then it is not in livery

    # test: SueLiveryUseCaseTests.ByService_DeliversTheManor_WhenTwentyDaysHaveBeenServed
    Scenario: Twenty days of service deliver the manor
      Given a manor with baseline 5 and the heir who has served the guardian 25 days in all
      When he sues livery by service
      Then livery is delivered
      And the manor is held outright with no guardian and no baseline

    # test: SueLiveryUseCaseTests.ByService_TakesNoGold_WhenTheManorIsDelivered
    Scenario: Livery by service costs no gold
      Given an heir who has served the guardian 20 days
      When he sues livery by service
      Then no gold moves

    # test: SueLiveryUseCaseTests.ByService_ReturnsServiceOwed_WhenNothingHasBeenServed
    Scenario: Livery by service is refused until the service is done
      Given an heir who has served the guardian not at all
      When he sues livery by service
      Then service is still owed and the manor stays in livery

    # test: SueLiveryUseCaseTests.ByService_ReturnsServiceOwed_WhenNineteenDaysHaveBeenServed
    Scenario: Nineteen days are not enough
      Given an heir who has served the guardian 19 days
      When he sues livery by service
      Then service is still owed

    # test: SueLiveryUseCaseTests.ByService_DeliversTheManor_WhenExactlyTwentyDaysHaveBeenServed
    Scenario: Exactly twenty days is enough
      Given an heir who has served the guardian exactly 20 days
      When he sues livery by service
      Then livery is delivered

    # test: SueLiveryUseCaseTests.ByService_ReturnsServiceOwed_WhenTheDaysWereServedBeforeTheDeath
    Scenario: Service rendered before the death does not buy livery
      Given a baseline of 40 and 40 days served in all
      When he sues livery by service
      Then service is still owed

    # test: SueLiveryUseCaseTests.ByService_ReturnsNotInLivery_WhenTheManorIsInWardship
    Scenario: Service cannot sue out a manor still in wardship
      Given a manor in wardship and an heir who has served a long time
      When he sues livery by service
      Then it is not in livery

    # test: SueLiveryUseCaseTests.ByService_ReturnsNotInLivery_WhenTheManorDoesNotExist
    Scenario: There is no such manor to sue livery of by service
      Given no manor called "missing"
      When the heir sues livery by service
      Then it is not in livery

    # test: SueLiveryUseCaseTests.ByService_ReturnsNotInLivery_WhenTheManorBelongsToAnotherHouse
    Scenario: Another house cannot sue livery by service of this manor
      Given a manor in livery held by his house
      When another house sues livery by service
      Then it is not in livery

    # test: EstateAffairsTests.ByService_NamesTheLordWhoHoldsTheManorInLivery
    Scenario: The row offering livery by service names the lord to serve
      Given Hawkhurst Grange in livery, held for the heir by "clan_hastings", with 20 days of service owed
      When the Estates page lists it
      Then its "Or have it by service" row reads "Serve clan_hastings as a soldier: 20 days still owed."

    # test: EstateAffairsTests.TenantsAnswer_AgreesWithHowManyAnswer
    Scenario Outline: The tenants called up are counted in words that agree
      Given <men> of the player's tenants at Aylesbury answer his summons
      Then he is told "<tiding>"

      Examples:
        | men | tiding                                             |
        | 1   | 1 of your tenants at Aylesbury answers your summons. |
        | 2   | 2 of your tenants at Aylesbury answer your summons.  |

    # test: EstateAffairsTests.ByService_SaysItsLord_WhenNoHouseHoldsTheManorInLivery
    Scenario: A manor in livery held by no house says its lord
      Given a manor in livery that no house holds for the heir
      When the Estates page lists it
      Then its "Or have it by service" row reads "Serve its lord as a soldier: 20 days still owed."

    # test: EstateAffairsTests.ServiceStillOwed_NamesTheLordsCompany
    Scenario: The refusal of livery by service names whose company the days are owed in
      Given Hawkhurst Grange in livery, held for the heir by "clan_hastings", with 20 days of service owed
      When the heir presses "Claim by service"
      Then he is told "You still owe 20 days in clan_hastings's company."

  Rule: A ward comes of age at eighteen

    # test: ComeOfAgeUseCaseTests.Execute_ReleasesTheWardshipIntoLivery_WhenTheHeadIsExactlyEighteen
    Scenario: A ward of exactly eighteen comes of age
      Given a manor in wardship
      When the head of the house is exactly 18
      Then one manor leaves wardship and is in livery

    # test: ComeOfAgeUseCaseTests.Execute_KeepsTheGuardian_WhenTheWardshipEnds
    Scenario: The guardian keeps the rents until livery is sued out
      Given a manor in wardship
      When the head of the house comes of age
      Then the guardian is still named on the manor

    # test: ComeOfAgeUseCaseTests.Execute_ReleasesNothing_WhenTheHeadIsJustUnderEighteen
    Scenario: A ward just under eighteen stays a ward
      Given a manor in wardship
      When the head of the house is 17.99
      Then nothing is released and the manor stays in wardship

    # test: ComeOfAgeUseCaseTests.Execute_ReleasesTheWardship_WhenTheHeadIsOlderThanEighteen
    Scenario: A ward older than eighteen comes of age
      Given a manor in wardship
      When the head of the house is 30
      Then one manor is released

    # test: ComeOfAgeUseCaseTests.Execute_CountsEveryManorReleased_ForSeveralWardships
    Scenario: Every manor in wardship is released and counted
      Given two manors in wardship
      When the head of the house comes of age
      Then two manors are released

    # test: ComeOfAgeUseCaseTests.Execute_LeavesManorsHeldOutrightAlone_WhenTheHeadComesOfAge
    Scenario: Manors held outright are not touched
      Given a manor in wardship and a manor held outright
      When the head of the house comes of age
      Then one manor is released and the other stays held outright

    # test: ComeOfAgeUseCaseTests.Execute_LeavesManorsAlreadyInLiveryAlone_WhenTheHeadComesOfAge
    Scenario: Manors already in livery are not counted again
      Given a manor in wardship and a manor already in livery
      When the head of the house comes of age
      Then one manor is released

    # test: ComeOfAgeUseCaseTests.Execute_LeavesOtherHousesWardsAlone_WhenOneHouseComesOfAge
    Scenario: Another house's ward stays a ward
      Given the manors in wardship of two houses
      When the head of one house comes of age
      Then the other house's manor stays in wardship

    # test: ComeOfAgeUseCaseTests.Execute_ReleasesNothing_WhenTheHouseHasNoManors
    Scenario: A house with no manors has nothing to release
      Given a house that holds no manors
      When its head comes of age
      Then nothing is released

  Rule: The manor market stops at a lord of the village who is an enemy

    # test: ManorMarketHostilityTests.Execute_ReturnsLordHostile_WhenTheBuyerIsAtWarWithTheLordOfTheVillage
    Scenario: Nobody buys into the village of a lord he is at war with
      Given a buyer with gold to spare who is at war with the lord of the village
      When he buys a manor another house holds there
      Then he is refused because the lord is his enemy
      And the manor stays with its holder and no gold moves

    # test: ManorMarketHostilityTests.Refusal_IsSellerHostile_BeforeLordHostile
    Scenario: War with the seller is the reason given first
      Given a buyer at war with the holder and with the lord of the village
      When the purchase is weighed
      Then the refusal is that the seller is his enemy

    # test: ManorMarketHostilityTests.Refusal_IsLordHostile_BeforeCannotAfford
    Scenario: War with the lord is the reason given before the price
      Given a buyer with no gold who is at war with the lord of the village
      When the purchase is weighed
      Then the refusal is that the lord is his enemy

    # test: ManorMarketHostilityTests.Execute_Buys_WhenTheVillageHasNoLordToBeAtWarWith
    Scenario: A village with no lord bars no buyer
      Given a buyer with gold to spare and a village that has no lord
      When he buys a manor another house holds there
      Then the manor is bought

    # test: ManorMarketHostilityTests.Execute_BuysNothingInAVillage_WhoseLordTheBuyingLordIsAtWarWith
    Scenario: A lord with gold to spare buys nothing under an enemy lord
      Given a rich house at war with the lord of the only village with a manor for sale
      When the lords buy manors
      Then nothing is bought

    # test: ManorMarketHostilityTests.Execute_BuysTheManorOfAnotherVillageInstead_WhenTheLordOfTheDearerOneIsAnEnemy
    Scenario: A lord passes over the dearer manor under an enemy lord
      Given a rich house at war with the lord of the village of the dearest manor, and a cheaper manor under another lord
      When the lords buy manors
      Then the house buys the cheaper manor

    # test: ManorMarketHostilityTests.Execute_ReturnsAtWarWithLord_WhenTheSellerIsAtWarWithTheLordOfTheVillage
    Scenario: A holder at war with the lord cannot sell to him
      Given "holder" is at war with the lord of the village, who has the gold
      When "holder" sells his manor
      Then he is refused because he is at war with the lord
      And the manor stays with "holder" and no gold moves

    # test: ManorMarketHostilityTests.Refusal_IsAtWarWithLord_BeforeLordCannotPay
    Scenario: War with the lord is the reason given before his purse
      Given "holder" is at war with a lord of the village who has no gold
      When the sale is weighed
      Then the refusal is that he is at war with the lord

    # test: ManorMarketHostilityTests.Refusal_IsNull_WhenTheSaleWouldGoThrough
    Scenario: A sale that would go through is not refused
      Given "holder" at peace with a lord of the village who has the gold
      When the sale is weighed
      Then nothing stands in its way

    # test: ManorMarketHostilityTests.Refusal_IsLordCannotPay_WhenTheLordIsShortOfTheProceeds
    Scenario: A lord one gold short is the bar to the sale
      Given a lord of the village with 7199 gold and a manor worth 7200 to sell back
      When the sale is weighed
      Then the refusal is that the lord cannot pay

    # test: ManorMarketHostilityTests.Execute_ReturnsNotYours_ForChurchLandALaymanHolds
    Scenario: Church land is not sold, whoever has it
      Given church land that a lay house holds
      When that house sells it
      Then it is refused as not his to sell and the manor does not move

  Rule: A manor of a house that is no more goes back to the lord of its village

    # test: ReviewManorsHouseGoneTests.Execute_ReturnsTheManorToTheLordOfTheVillage_WhenItsHoldersHouseIsNoMore
    Scenario: The manor of a destroyed house falls to the lord
      Given a manor whose holder's house has been destroyed
      When the manors are reviewed
      Then the lord of the village holds it outright, with no hostile clock

    # test: ReviewManorsHouseGoneTests.Execute_ReturnsAManorInTheLordsHandsToHimOutright_WhenItsHoldersHouseIsNoMore
    Scenario Outline: A manor already in the lord's hands becomes his outright
      Given a manor <status> whose holder's house has been destroyed
      When the manors are reviewed
      Then the lord of the village holds it outright and is its guardian no longer

      Examples:
        | status      |
        | in livery   |
        | in wardship |

    # test: ReviewManorsHouseGoneTests.Execute_DoesNotCountAManorOfAHouseThatIsNoMoreAsForfeit
    Scenario: Such a manor is not reported as forfeit
      Given a manor whose holder's house has been destroyed
      When the manors are reviewed
      Then no manor is reported as forfeited

    # test: ReviewManorsHouseGoneTests.Execute_LeavesTheManorWithNoHolder_WhenTheHouseIsNoMoreAndTheVillageHasNoLord
    Scenario: With no lord to fall to, the manor is left without a holder
      Given a manor whose holder's house has been destroyed, in a village with no lord
      When the manors are reviewed
      Then the manor has no holder

    # test: ReviewManorsHouseGoneTests.Execute_LeavesTheManorWithItsHolder_WhileTheHouseStands
    Scenario: A house that still stands keeps its manor
      Given a manor whose holder's house still stands
      When the manors are reviewed
      Then the manor is still its holder's

  Rule: A holder is told why a manor brings him no rent

    # test: WhyNoRentTests.WhyNoRent_IsNull_WhenTheLordOfTheVillagePaysTheRent
    Scenario: Nothing bars the rent the lord of the village pays
      Given a manor held in a village with a lord, at peace and unravaged
      Then nothing bars its rent

    # test: WhyNoRentTests.WhyNoRent_IsRavaged_WhenTheVillageIsRavaged
    Scenario: A ravaged village pays no rent
      Given a manor in a ravaged village
      Then its rent is barred because the village is ravaged

    # test: WhyNoRentTests.WhyNoRent_IsAtWarWithLord_WhenTheHolderIsAtWarWithTheLordOfTheVillage
    Scenario: An enemy lord pays no rent
      Given a manor whose holder is at war with the lord of the village
      Then its rent is barred because of the war with the lord

    # test: WhyNoRentTests.WhyNoRent_IsNoLord_WhenTheVillageHasNoLord
    Scenario: A village with no lord pays no rent
      Given a manor in a village with no lord
      Then its rent is barred because there is no lord to pay it

    # test: WhyNoRentTests.WhyNoRent_IsNull_ForAManorInTheHoldersOwnVillage
    Scenario: A manor in the holder's own village is barred by nothing
      Given a lesser manor held by the lord of its village
      Then nothing bars its rent

    # test: WhyNoRentTests.WhyNoRent_IsRavaged_BeforeTheWarWithTheLord
    Scenario: The ravaging is the reason given first
      Given a manor in a ravaged village whose holder is at war with its lord
      Then its rent is barred because the village is ravaged
