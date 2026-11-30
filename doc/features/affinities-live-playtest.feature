# Live scenarios for the affinities system, run in the game by the playtester agent.
# Each scenario carries its outcome as comments: "# result:" (PASS, FAIL or NOT RUN, with the date)
# and "# evidence:" (the command output, log line or screenshot that shows it).
# The rules themselves are pinned to unit tests in the other affinities-*.feature files.

Feature: Rising from nobody to baron in a live DADG campaign

  Rule: The module loads with DADG and describes its world

    Scenario: A new campaign musters the shires, manors and offices
      # result: PASS (2026-11-29)
      # evidence: fresh DADGNewGame campaign (English, Spring 4 1471), slot 2. affinities.status -> "Edmund, commoner, no lord's man" right on the map, no muster wait needed.
      # evidence: affinities.shires lists 64 shires; affinities.manors village_Rugby -> "Rugby Manor | holder clan_neville_of_middleham | 7300 a year | Held demesne" + "Rugby Grange | 4380 a year" (2 manors); village_Auckland and dadg_sco_paisley_abbey also 2 each.
      # evidence: affinities.offices shire_warwick_leicester lists 15 offices (bailiffs, constables, steward, sheriff, JP), all vacant at day 0.
      # evidence: screenshot runtime-evidence/affinities/00_map_baseline.jpg
      Given a new DADG campaign
      When the campaign map is reached
      Then the player is a commoner and no lord's man
      And the shires are drawn from the title tree, with a manor in every village

    Scenario: Durham is the bishop's, Lancaster and Chester are palatine, the marches have wardens
      # result: PASS (2026-11-29)
      # evidence: affinities.shires -> "region_durham | County Palatine of Durham | Ecclesiastical | governor see_durham | dominant -"
      # evidence: "region_lancaster | County Palatine of Lancaster | Palatine | governor clan_lancaster"; "region_chester | County Palatine of Chester | Palatine | governor clan_woodville"
      # evidence: "region_east_march | East March | Royal march", "region_west_march | West March | Royal march"; also shire_cumberland and shire_northumberland "Royal march".
      # evidence: note: Durham church manors (e.g. village_Auckland) show "holder -", not see_durham.
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): affinities.shires unchanged: "region_durham | County Palatine of Durham | Ecclesiastical | governor see_durham"; Lancaster and Chester "Palatine"; East/West March, Cumberland, Northumberland "Royal march".
      Given a new DADG campaign
      When the shires are listed
      Then the County Palatine of Durham is ecclesiastical and governed by the see of Durham
      And Lancaster and Chester are palatine and governed by a house
      And the east and west marches are marches

    Scenario: The lords start the campaign with affinities of their own
      # result: PASS (2026-11-29)
      # evidence: affinities.affinities at day 0 -> 13 affinities, e.g. "clan_lancaster (good lordship 50): clan_bourchier, clan_de_la_pole, ... clan_neville_of_middleham" (15 houses), "clan_stewart (good lordship 50): 12 houses", "clan_macdonald_isles: 11 houses", "clan_york (good lordship 50): clan_scrope_of_bolton".
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): new DADGNewGame campaign (Edward of Braxton, Spring 4 1471, slot 1). dadg.log 08:49:06 "Affinities seeded: 50 indentures sealed, 140 offices filled." then "Affinities mustered: 60 shires, 692 new manors, 688 new offices."
      # evidence (run 2): affinities.affinities at day 0: lancaster 15, stewart 12, macdonald_isles 11, plus 10 smaller affinities of 1-2 houses (neville_of_middleham: fitzhugh, sutton; courtenay: blount, harrington; ...).
      Given a new DADG campaign
      When the affinities are listed
      Then great lords retain lesser houses by indenture

  Rule: The ledger shows the player where he stands, in navy and gold

    Scenario: The ledger opens from the map and from a settlement menu
      # result: FAIL (2026-11-29) - the town menu, console and Close button work; the O key works only while campaign time runs, and Escape does not close the ledger
      # evidence: keys were posted with PostMessage to the slot-2 Bannerlord window only (no focus change, no SendInput). The same injected Escape opened the vanilla map escape menu, so injected keys reach the game.
      # evidence: O with the campaign paused (speed 0, bare NavalMapScreen): nothing happens (tried 3 times; get_screen unchanged). O with speed 1: LedgerScreen opens (20_ledger_opened_by_O_key_baron.jpg). LedgerAccessCampaignBehavior.OnTick polls the key from the campaign tick, which does not run while the map is paused - and a player normally pauses before opening a screen.
      # evidence: Escape posted 3 times with the ledger open: the ledger stays open (LedgerScreen.OnFrameTick checks _gauntletLayer.Input.IsHotKeyReleased("Exit")).
      # evidence: affinities.open_ledger -> screen "LedgerScreen", movie AffinitiesLedger, LedgerVM, 6 tab buttons + Close (01_ledger_standing_commoner.jpg): navy panel, gold frame, gold title "The Ledger", subtitle "Edmund, commoner, no lord's man"
      # evidence: town menu option affinities_ledger_town "Consult your ledger" in Coventry opens the same screen (09_ledger_from_town_menu_gentleman.jpg)
      # evidence: Close button (ExecuteClose) returns to NavalMapScreen from the map, and to menu_active:town from the town menu
      # result (run 2): FAIL (2026-11-29) - O now works paused and running, and Escape closes the ledger; but O also opens the ledger over a settlement menu, and the open ledger does not pause the campaign
      # evidence (run 2): keys posted with PostMessage WM_KEYDOWN/UP (O: vk 0x4F scan 24; Escape: vk 0x1B scan 1) to PID 12176's window only, no focus change.
      # evidence (run 2): O on the paused bare map (speed Stop) -> LedgerScreen opens (r2_B_O_key_opened_ledger_paused_bare_map.jpg). O with speed 1 -> opens. O over the vanilla clan screen -> nothing (correct).
      # evidence (run 2): FAIL: O in Oxford's town_wait_menus -> the ledger opens over the wait menu (r2_B_O_key_opened_ledger_over_oxford_wait_menu.jpg); O in the plain Oxford town menu -> also opens. Expected: not over a settlement menu.
      # evidence (run 2): Escape with the ledger open closed it all 4 times and did not open the escape menu behind it; the same injected Escape on the bare map opens the vanilla escape menu (PASS for C).
      # evidence (run 2): the ledger does not pause time: affinities.open_ledger at speed 1, 12 s real time -> campaign Spring 16 h21 -> Spring 17 h4. Left open at speed 2 in an earlier attempt, the campaign ran to Summer 7 and the player was struck off as a deserter behind the screen.
      # evidence (run 2): affinities.open_ledger Shires opened on the Standing tab (the page argument is ignored).
      # result (run 3): PASS (2026-11-29) - O opens the ledger only on the bare map (paused and running), Escape closes it without the escape menu, and the open ledger stops the clock
      # evidence (run 3): new DADGNewGame campaign, slot 1, PID 33048, Release DLL 09:48. Keys posted with PostMessage to the game window only (no focus change).
      # evidence (run 3): O on the bare map at speed 1 -> LedgerScreen, time mode Stop (r3_A1_ledger_open_by_O_speed1_clock_stopped_standing_commoner.jpg); paused bare map -> opens; Escape closes it every time and the escape menu does not open behind it.
      # evidence (run 3): O does nothing over: Coventry town menu (r3_B1), Coventry town_wait_menus (r3_B2), Thornbury village menu (r3_B3), a conversation with Anne Beauchamp (get_screen shows MapConversation only), the escape menu (r3_B4), the encyclopedia (r3_B5), the clan screen (r3_B6).
      # evidence (run 3): affinities.open_ledger Shires opens on the Shires tab (r3_C_open_ledger_Shires_opens_on_Shires_tab.jpg); with no argument Standing is selected.
      # evidence (run 3): note: the town and village wait menus offer no "Consult your ledger" option (only "Stop waiting"), so the ledger cannot be opened from a wait menu except with the console.
      # result (run 4): PASS (2026-11-29) for the menus and wait menus; the O-key checks are INCONCLUSIVE this run
      # evidence (run 4): new DADGNewGame campaign, slot 1, PID 35732, Release DLL 10:59:47. "Consult your ledger" is in the village menu (Rugby, affinities_ledger_village, r4_1a), the village wait menu (affinities_ledger_village_wait_menus, r4_1b), the town menu (Coventry, affinities_ledger_town) and the town wait menu (affinities_ledger_town_wait_menus, r4_1e).
      # evidence (run 4): from Rugby's wait menu at speed 1: ledger opens, mode Stop, Spring 18 h12 before and after 15 s real time (r4_1c); Close -> UnstoppablePlay, back in village_wait_menus, the clock ran on (h16). From Coventry's wait menu: Spring 20 h22 before and after 15 s (r4_1f); Close -> UnstoppablePlay, back in town_wait_menus.
      # evidence (run 4): INCONCLUSIVE: O posted with PostMessage did nothing over Rugby's wait menu and plain village menu (r4_1d), but it also did nothing on the bare paused map (positive control failed): the game window was not in the foreground (Discord was) and focus was not forced. The castle menu was not visited.
      # result (run 6): PASS (2026-11-29) for the key checks; the "resume fast-forward after closing" part is under "The open ledger stops the clock"
      # evidence (run 6): DLL Bannerlord.Affinities.dll 12:26:13; slot 1, PID 27436 (relaunched after a crash, see Rule "Sixth run"). The game window (our PID only) was brought to the foreground and keys were sent with SendInput scan codes (O = 0x18, Escape = 0x01, N = 0x31) only after checking the foreground window belonged to PID 27436.
      # evidence (run 6): positive control: O on the paused bare map -> ledger "The Ledger / William, commoner, no lord's man" (r6_4b); Escape -> ledger closed, no escape menu, still PAUSED (r6_4c). O on the bare map at fast-forward (UnstoppableFastForward) -> ledger opens, mode Stop (r6_5a).
      # evidence (run 6): O did nothing over: Oxford town_wait_menus (get_screen: no AffinitiesLedger layer), Oxford town menu (r6_4a), Lincoln town menu, the escape menu (r6_4d), a map conversation with Robert Harrington (r6_4e), the encyclopedia (r6_4f), Selby village menu (r6_4g), Pontefract castle menu (r6_4h).
      # evidence (run 6): the castle menu lists affinities_ledger_castle "Consult your ledger" (r6_4h; reaching it needed campaign.capture_settlement dadg_Pontefract_castle player_faction because the castle refused entry).
      Given the player is on the campaign map
      When he presses O, or chooses "Consult your ledger" in a town
      Then a navy panel in a gold frame opens with six tabs
      And Escape closes it

    Scenario: Every page of the ledger can be read
      # result: FAIL (2026-11-29) - every tab renders and is readable, but the screen lists each page's rows in REVERSE order
      # evidence: tab screenshots 01_ledger_standing_commoner.jpg, 02_ledger_service.jpg, 03_ledger_estates.jpg, 04_ledger_offices.jpg, 05_ledger_affinity.jpg, 06_ledger_shires.jpg
      # evidence: affinities.page Standing = "== Your degree ==, [1] Degree, [2] Renown, [3] Manor rents, [4] Retinue, == Recent deeds ==, [6] Nothing yet"; the screen shows Nothing yet, "Recent deeds" heading, Retinue, Manor rents, Renown, Degree, then the "Your degree" heading at the very bottom with nothing under it. Same on Service ("Soldiering" heading last), Shires (York and the East Riding first, Argyll last, the "Warwick and Leicester" summary block at the bottom), Affinity (1-house lords first, Lancaster last).
      # evidence: LedgerVM.Rewrite adds rows in page order, so the reversal is in the prefab: AffinitiesLedger.xml:45 RowsList uses StackLayout.LayoutMethod="VerticalBottomToTop" (vanilla lists such as QuestsScreen.xml use VerticalTopToBottom).
      # evidence: navy ground, gold frame/headings/values readable; nothing overflowing; long lists scroll with a gold scrollbar; Offices detail wraps to 2 lines and touches the row's bottom edge.
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): all six tabs list rows top to bottom in affinities.page order, heading first: r2_A1_ledger_standing.jpg, r2_A2_ledger_service.jpg, r2_A3_ledger_estates.jpg, r2_A4_ledger_offices.jpg, r2_A5_ledger_affinity_lords_word.jpg, r2_A6_ledger_shires.jpg
      # evidence (run 2): UI notes: navy panel, thin gold frame, gold title/headings/values; row titles and details are cream, not gold. The panel sits on an opaque black full-screen backdrop that hides the map. Buttons are navy with gold text and no frame. On Shires, rows with no detail line show the value lower than the title. "Or have it by service" reads like a separate manor (not indented). DADG name dots leak into text ("Steward of · Coventry ·", "Bailiff of · St. Albans ·").
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): LedgerScreen buttons Standing, Service, Estates, Offices, Affinity, Shires, Close; rows read top to bottom, heading first (r3_A1, r3_C, r3_L1). No dots in names ("Bailiff of Malmesbury Abbey", "Warwick and Leicester").
      # result (run 4): PASS (2026-11-29)
      # evidence (run 4): tabs Standing, Service, Estates, Offices, Affinity, Shires in that order; every tab lists its rows top to bottom in affinities.page order, heading first: r4_1c (Standing), r4_5 (Service), r4_8a (Estates), r4_3a (Offices), r4_8b (Affinity), r4_3b (Shires).
      Given the ledger is open
      When each tab is chosen in turn
      Then Standing, Service, Estates, Offices, Affinity and Shires each show their lines

  Rule: A commoner rises by arms, service and a lord's favour

    Scenario: A commoner buys a grant of arms from the heralds
      # result: PASS (2026-11-29)
      # evidence: inventory.add_gold 5000 -> 6000; entered Coventry_town; town menu shows "Seek a grant of arms from the heralds (5000 denars)" (runtime-evidence/affinities/07_arms_before_coventry_menu.jpg)
      # evidence: menu.select_option index 2 -> gold 6000 -> 1000 (HUD), affinities.status "Edmund, gentleman, no lord's man", option no longer rendered (08_arms_after_gold1000_option_gone.jpg); Standing page "Degree | Gentleman", Retinue "+5 men" (09_ledger_from_town_menu_gentleman.jpg)
      # evidence: no confirmation inquiry before spending 5000 - the menu option charges immediately.
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): new campaign, Coventry menu "Seek a grant of arms" (index 2) -> gold 41000 -> 36000, affinities.status "Edward, gentleman, no lord's man".
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): Bristol menu "Seek a grant of arms from the heralds (5000 denars)" -> gold 15318 -> 10318, affinities.status "Thomas, gentleman, no lord's man".
      Given a commoner with 5000 denars in a town
      When he seeks a grant of arms
      Then he pays 5000 denars and is a gentleman

    Scenario: A man enlists in a lord's company and draws his wages
      # result: PASS (2026-11-29) (desertion not tested)
      # evidence: real dialogue with John Willoughby (clan_willoughby) on the map: "I would speak of service and lordship." -> "Take me into your company. I will fight for your wages." -> "So be it. You have my word on it."
      # evidence: before: player clan Wainwright, faction "Wainwright" (no kingdom); after: kingdom.get_player_kingdom -> kingdom "House of Lancaster" (Willoughby's realm)
      # evidence: Service page "[1] In the company of John Willoughby | 30 a day | 0 days served of a term of 21 | <Take your leave>"
      # evidence: party.follow_party Willoughby; gold 1000 (Spring 5 h16) -> 1030 (day 1) -> 1120 (day 4) -> 1210 (day 7) = exactly 30/day at gentleman degree
      # evidence: day 7: Service "[3] Willoughby | 2 / 100 | Knows your face. 18 more favour and he would retain you."; Standing "[6] A week of service | +2 | Seen by Willoughby, day 123575." (raw day number shown instead of a date)
      # result (run 2): FAIL (2026-11-29) - wages, away days and the unpaid rule work, but a lord with no party can be enlisted with, and the +4 weekly favour was not observed
      # evidence (run 2): John Neville, Marquess of Montagu (dadg_lord_9_2, not a clan leader, partyName null) in Coventry offered "enlist" and accepted. Waiting in Coventry Spring 4 h11 -> Spring 6 h10: Service "0 days served ... Away 1 days, unpaid: after 5 you are struck off as a deserter."; gold 36000 flat -> unpaid while away works, but with a partyless lord the player cannot ever be "with" him, so the term can only end in desertion.
      # evidence (run 2): Willoughby: follow_party; Spring 8 h4 36000 -> Spring 9 h6 36062 (+50 esquire wage +12 retaining fee), "1 days served"; as a knight +136/day (90 wage + 12 fee + ~34 likely vanilla mercenary pay). Away days paid about +24/day (fee and rents only).
      # evidence (run 2): quirks: "Away" days were counted while following Willoughby with follow_party and while waiting outside the castle he was inside (Spring 17, both at Kenilworth: Away 4); the Away count fell 4 -> 3 after a served day.
      # evidence (run 2): struck off on Summer 2: Standing "[7] Desertion | -25 | Seen by Willoughby, Summer 2, 1471."; favour 33 -> 8; the player's clan left the realm (faction "Braxton") but he stays "of the affinity of Willoughby".
      # evidence (run 2): Service favour row after the indenture now starts "Your lord." ("Willoughby | 25 / 100 | Your lord. At 40 favour he would dub you..."), fixing run 1's stale "Would retain you" wording.
      # evidence (run 2): leaving early (Service 1 "Take your leave") -> "OK: You leave Neville of Middleham before your term is out. He will remember it." deed "Service cut short -10"; the player also leaves the realm and Willoughby then greets "I heard that you renounced your allegiance to Henry VI".
      # evidence (run 2): NOT OBSERVED: +4 favour for a week of service (only 6 consecutive days were served before the run moved on). The run-1 deed "A week of service" from an old save now displays +4 (it recorded +2).
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): affinities.lord enlist clan_willoughby at day 123595.00 beside his party (King's army) -> "OK: You take John Willoughby's wages: 15 denars a day while you ride with him."
      # evidence (run 3): affinities.lord attendance each day: days served 1 (595.3), 2, 4 (598.3), 5 (599.3), 7 (601.3), distance 0.0-3.3, "attending True"; no "Away" text while attending.
      # evidence (run 3): after the 7th day Standing "[6] A week of service | +4 | Seen by Willoughby, Summer 17, 1471." and Service "Willoughby | 4 / 100"; after the 14th "A week of service | +4 | ... Autumn 8, 1471." and favour 8.
      # evidence (run 3): the army marched off while the player held a point: Service "Away 2 days, unpaid: after 5 you are struck off as a deserter." (distance 110). Followed back: 607.4 days served 8, 608.3 9, 609.3 10 and the text back to "Leave early and he will remember it."
      # evidence (run 3): wage: with 23 hired troops the purse fell 359 on every served day and 374 on every away day; 26433 -> 24234 over 3 away + 3 served days = 3x374 + 3x359 exactly, so the 15-denar wage is paid only on served days.
      # evidence (run 3): earlier attempt: enlisted with Clinton 75 away and the game raced 9 days at speed 2 -> "Desertion | -25 | Seen by Clinton, Spring 19, 1471." (correct by the rule). Speed 2 ("Stoppable") and even speed 3 kept pausing while the player escorted a besieging army.
      Given a man with no lord
      When he asks a lord to take him into his company
      Then he rides with the lord as a hired sword of his realm
      And each day in the lord's company pays his wage
      And a week of service raises his favour with the lord

    Scenario: A gentleman in a lord's favour seals an indenture and becomes an esquire
      # result: PASS (2026-11-29)
      # evidence: at 0 favour the real dialogue option "I would wear your livery..." is refused: "No. Not as things stand." (no reason given)
      # evidence: affinities.set_favour clan_willoughby 25; conversation.start Willoughby at Donnington Castle -> "I would speak of service and lordship." -> "I would wear your livery and be your man, in peace and war." -> "So be it. You have my word on it."
      # evidence: affinities.status -> "Edmund, esquire, of the affinity of Willoughby"; Affinity page "[1] Willoughby | 1000 a year | Good lordship 50 of 100. Your favour with him: 25. | <Leave his service>"
      # evidence: affinities.draw_accounts -> "Accounts drawn up for 93 parties."; affinities.accounts player_faction -> "RetainingFees 12 / Net 12 a day"; clan_willoughby -> "RetainingFeesPaid -12"
      # evidence: gold 1210 (Spring 13 h7, 7 days served) -> 1334 (Spring 14 h12, 9 days served) = 2 daily ticks x (50 esquire wage + 12 retaining fee)
      # evidence: Service page favour row still says "Would retain you by indenture." after he has retained the player (stale wording)
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): affinities.set_favour clan_willoughby 25; real dialogue livery line "(Needs 20 favour)" -> "So be it" -> "Edward, esquire, of the affinity of Willoughby".
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): affinities.lord indenture clan_beaufort at favour 0 -> "REFUSED: Beaufort does not know you well enough yet. He wants favour of 20."; set_favour clan_beaufort 25 -> "OK: You seal an indenture with Beaufort and wear his livery."; status "Thomas, esquire, of the affinity of Beaufort".
      Given a gentleman with 20 favour with a lord
      When he asks to wear the lord's livery
      Then he is the lord's retainer and an esquire
      And the lord's retaining fee shows in his clan's daily gold

    Scenario: A lord offers knighthood on the field after a victory at his side
      # result: PASS (2026-11-29)
      # evidence: esquire retained by Willoughby; affinities.set_favour clan_willoughby 45; affinities.victory clan_willoughby -> "Battle won beside clan_willoughby. Favour 53. He makes you an offer."
      # evidence: check_blockers inquiry_active; screenshot 11_knighthood_on_the_field_inquiry.jpg: "Knighthood on the field - Willoughby calls you forward before the host. He would dub you knight for this day's work." [Decline] [Kneel]
      # evidence: answer_inquiry affirmative (Kneel) -> affinities.status "Edmund, knight, of the affinity of Willoughby"; favour 53 -> 33 (-20); wage 50 -> 90 a day; Standing "[6] A battle won | +8"
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): set_favour 45; affinities.victory clan_willoughby -> inquiry "Knighthood on the field" (r2_M_knighthood_inquiry.jpg) -> Kneel -> knight, favour 53 -> 33, wage 90.
      Given an esquire with 40 favour with a lord
      When they win a battle together
      Then the lord offers to dub him
      And accepting makes him a knight

  Rule: Land and office bring income and power without ruling a town

    Scenario: An esquire buys a manor and draws its rent
      # result: PASS (2026-11-29) (bought as a knight; the party size limit itself was not read from the game, only the ledger's Retinue line)
      # evidence: at Donnington Castle (Oxford and Berks) Estates page offers "Aylesbury Grange | 4068 a year | Held by de Vere | <Buy (12204)>" (price = 3 years' rent); grange rows are for sale, demesne manors "not for sale"
      # evidence: clicked "Buy (12204)" on the real Gauntlet ledger -> NoticeText "You buy Aylesbury Grange for 12204 denars." (12_estates_buy_aylesbury_grange_notice.jpg)
      # evidence: player gold 21334 -> 9130 (-12204); John de Vere, Earl of Oxford (clan leader, a prisoner) gold 187778 -> 199982 (+12204)
      # evidence: draw_accounts -> player_faction "ManorRents 48 / RetainingFees 12 / Net 60 a day"; clan_de_vere "ManorRentsPaid -48"
      # evidence: next daily tick gold 9130 -> 9280 = +150 = 90 knight wage + 48 rent + 12 retaining fee
      # evidence: Standing "Retinue | +22 men | 20 by your degree, 2 tenants, 0 from retained houses." (knight 20 + 2 per manor)
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): bought Priory Hardwick Grange from the real ledger: notice "You buy Priory Hardwick Grange for 27000 denars." (r2_M_estates_buy_priory_hardwick_grange.jpg); player gold 36656 -> 9656; Warwick 426114 -> 453114 (+27000); row then "Yours, and paying rent. | <Sell (18000)>".
      Given an esquire with gold, in a shire with a manor for sale
      When he buys the manor from the ledger
      Then the price passes from him to the village's lord
      And the manor's rent shows in his clan's daily gold the next day

    Scenario: A manor's holder calls up his tenants
      # result: PASS (2026-11-29)
      # evidence: village_Aylesbury menu shows "Call up your tenants (2 men)" (13_tenants_option_aylesbury_before.jpg); roster before: Edmund only (1)
      # evidence: selected it -> log "2 of your tenants at Aylesbury answer your summons."; roster: Edmund + 2 "English Shire Levy" (tier 1); option no longer rendered (14_tenants_answered_option_gone.jpg)
      # evidence: in village_Auckland (no manor held) get_current lists "Call up your tenants (0 men)" but the screenshot shows it hidden (correct)
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): Priory Hardwick Grange, 9000 a year: village menu "Call up your tenants (12 men)" (r2_I_tenants_option_12_men_priory_hardwick.jpg) -> 12 English Shire Levy joined. 9000/600 = 15, capped at 12: the 1-12 rule holds.
      # evidence (run 2): note: the Standing Retinue line still says "2 tenants" for the same manor (party-size bonus), which reads as a contradiction next to a 12-man call-up; after succession it still says "2 tenants" with manor rents 0.
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): affinities.grant_manor village_Thornbury:grange Held (3708 a year); Thornbury menu "Call up your tenants (6 men)" (r3_B3) -> party 23 -> 29. The Retinue line still says "2 for your manors".
      Given a man who holds a manor in a village
      When he calls up his tenants in the village menu
      Then tenants join his party, once a season

    Scenario: A man in favour petitions for an office
      # result: PASS (2026-11-29)
      # evidence: Offices page (Oxford and Berks) at favour 0: "[6] Steward of Oxford | 4000 a year | Vacant. In the gift of de Vere: 30 favour needed, you have 0. de Vere wants favour of 30." (no button)
      # evidence: affinities.set_favour clan_de_vere 30 -> row gains "<Petition>"; affinities.press Offices 6 -> "OK: You are appointed Steward of Oxford."
      # evidence: affinities.offices player_faction -> "Oxford_town:Steward | Steward of Oxford | holder player_faction | by clan_de_vere | term ends -"
      # evidence: draw_accounts -> player_faction "ManorRents 48 / RetainingFees 12 / OfficeFees 48 / Net 108 a day"
      # evidence: favour with de Vere fell 30 -> 15 on appointment (not announced as a cost); the term shows "-"
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): Offices buttons now show the cost: "<Petition (-7 favour)>" (bailiff), "<Petition (-15 favour)>" (steward). affinities.press Offices 12 -> "OK: You are appointed Bailiff of Uffington. It costs you 7 favour with de Vere." (de Vere 15 -> 8); new campaign: "You are appointed Steward of · Coventry ·. It costs you 15 favour with Neville of Middleham." (r2_F_M_office_petition_cost_message.jpg)
      # evidence (run 2): refused rows give the reason: "Vacant. In the gift of Lancaster. Your favour: 0. It asks favour of 50."; at 2 offices every row reads "You hold as many offices as one man may."
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): Gloucestershire and Bristol rows "<Petition (-7 favour)>"; affinities.press Offices 11 -> "OK: You are appointed Bailiff of Thornbury. It costs you 7 favour with Beaufort." (25 -> 18); clicking Petition in the ledger -> notice "You are appointed Bailiff of Malmesbury Abbey. It costs you 7 favour with Beaufort." (18 -> 11, r3_L1_office_petition_granted_message_minus7_favour.jpg); then "You hold as many offices as one man may."
      Given a man of the right degree with enough favour with an office's patron
      When he petitions for the office from the ledger
      Then he holds it and draws its fee

    Scenario: An offering wins the favour of the Bishop of Durham
      # result: PASS (2026-11-29)
      # evidence: village_Auckland (Durham, owned by York's Greystoke, hostile) shows "Make an offering to the Bishop of Durham (1000 denars)" (15_durham_offering_menu.jpg); in Coventry/Aylesbury the option is hidden
      # evidence: menu offering: gold 9280 -> 8280, Service "[5] the Bishop of Durham | 5 / 100"
      # evidence: second offering via affinities.press Shires 1 -> "OK: You lay 1000 denars on the altar of the the Bishop of Durham." (doubled "the"); treasury "3572 denars" -> "4572 denars", favour 5 -> 10, gold 8280 -> 7280
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): village_Harwood (Barnard Castle's village, Durham palatinate; Barnard Castle itself was under siege). Menu "Make an offering to the Bishop of Durham (1000 denars)" (r2_G1_harwood_offering_option_before.jpg) -> message "You make an offering of 1000 denars to the Bishop of Durham." (no doubled "the"); gold 9603 -> 8603; deed "An offering +5 Seen by the Bishop of Durham, Summer 3, 1471"; bishop favour 0 -> 5 (r2_G3_standing_offering_deed_plus5.jpg).
      # evidence (run 2): straight after, the option is greyed with tooltip "Your last offering is fresh in mind. Another will be noticed in 7 days." (r2_G2_offering_made_option_greyed.jpg); menu.select_option refused with the same text; affinities.press Shires 1 -> "REFUSED: Your last offering is fresh in mind. Another will be noticed in 7 days."; gold stayed 8603.
      # evidence (run 2): the cooldown survived save + menu load (r2_M_after_menu_load_offering_still_greyed.jpg). After the wait at Summer 10 h3: affinities.press Shires 1 -> "OK: You make an offering of 1000 denars to the Bishop of Durham."; favour 5 -> 10.
      # evidence (run 2): oddity: that second deed is dated "Summer 12, 1471" although the campaign clock read Summer 10 when it was made.
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): village_Harwood menu offering -> "You make an offering of 1000 denars to the Bishop of Durham." gold 70.3k -> 69.3k, deed "An offering | +5 | Seen by the Bishop of Durham, Winter 7, 1471.", map label "Winter 7, 1471" (r3_K2_L_offering_made_map_label_Winter_7_1471.jpg); option then disabled "Your last offering is fresh in mind. Another will be noticed in 7 days."; after save and load it read "5 days".
      Given a man with 1000 denars in the palatinate of Durham
      When he makes an offering
      Then the see's treasury grows and his favour with the see rises by 5

    Scenario: A rich esquire is distrained to knighthood
      # result: PASS (2026-11-29) ("Take knighthood" branch)
      # evidence: affinities.set_rank Esquire; affinities.grant_manor village_Wallingford:demesne Held -> "Wallingford Manor is yours (Held), worth 15000 a year."; Standing "Manor rents | 19068 a year | The king's officers press knighthood on you. Fees: 3000 denars. | <Take knighthood>"
      # evidence: waited at Donnington Castle at speed 2; on the next daily tick inquiry "Distraint of knighthood ... The fees come to 3000 denars. Or pay a fine of 1500 denars and be left in peace for a year." [Pay the fine] [Take knighthood] (16_distraint_of_knighthood_inquiry.jpg)
      # evidence: answer_inquiry affirmative -> "Edmund, knight, of the affinity of Willoughby"; gold 7330 -> 4613 (-3000 fee + ~283 of that day's rents/fees)
      Given an esquire whose manors bring 12000 denars a year
      When a day passes
      Then the king's officers require him to take knighthood or pay a fine

  Rule: A lord's promise is kept or broken when his private war ends

    Scenario: A lord at private war promises a barony and keeps his word
      # result: PASS (2026-11-29) - promise KEPT, settled through the real private-war resolution (DADG bridge exercised live, affinities.settle_war not used)
      # evidence: knight retained by Willoughby; campaign.declare_private_war clan_willoughby clan_bourchier (id pw_clan_willoughby_clan_bourchier_dc01db8507474a4d84ee3c2708694aa5); affinities.set_favour clan_willoughby 55
      # evidence: affinities.lord promise clan_willoughby -> "OK: Willoughby promises you Barony of Windsor when the war is won." (favour 55 -> 25 after the promise; Windsor Castle owned by Henry Bourchier). Willoughby's good lordship 50.
      # evidence: war driven to its natural end: campaign.capture_settlement Colchester_town clan_willoughby (goal), a real field battle won by Willoughby (battle 0 -> 21), 4x campaign.capture_lord clan_bourchier clan_willoughby, waited in Oxford's wait menu; dadg log: "[PW] ... resolved AttackerVictory at score=100"
      # evidence: dadg.20261129.15.log 06:00:50 "[PW] realm change player_faction: sturgia -> sturgia detail=JoinKingdom" (mercenary -> vassal) from DadgBaronies.Grant <- SettlePromisesUseCase <- AffinitiesApi.NotifyWarEnded <- AffinitiesFeatureInstaller.OnWarResolved; then "Title 'barony_windsor' reassigned from 'clan_bourchier' to 'player_faction'"
      # evidence: settlement.get_settlement dadg_Windsor_castle -> owner "Edmund", ownerClan "Wainwright"; affinities.status "Edmund, baron, of the affinity of Willoughby" immediately; Standing "Degree | Baron | You sit among the peers of the realm.", Retinue +34 (30 by degree)
      # evidence: the promise is not shown anywhere on the ledger while it is pending; the kept promise and the war are not listed under Recent deeds
      # result (run 2): PASS (2026-11-29) - via affinities.settle_war (console), not a natural war end; see the run-2 scenario "A pending promise shows on the Affinity page"
      # evidence (run 2): from agent_affinities_before_settle_20261129_0557: affinities.settle_war pw_clan_willoughby_clan_bourchier_dc01db8507474a4d84ee3c2708694aa5 clan_willoughby -> "1 promises settled: barony_windsor Kept"; status baron; Windsor owner Edmund/Wainwright; log trace DadgBaronies.Grant <- SettlePromisesUseCase <- FixtureConsole.SettleWar. The DADG private war itself stays Active on this console path.
      Given a knight with 50 favour with a lord who is at private war
      When the lord promises him a barony and wins the war
      Then the knight is given the barony's seat and is a baron of the realm

    Scenario: A retained man is on his lord's side of a private war
      # result: PASS (2026-11-29)
      # evidence: player (mercenary of House of Lancaster) retained by Willoughby; campaign.declare_private_war clan_willoughby clan_bourchier -> "Private war declared ... goal 'Colchester_town'. Id=pw_clan_willoughby_clan_bourchier_dc01db8507474a4d84ee3c2708694aa5"
      # evidence: Windsor Castle (Bourchier, same kingdom) castle_outside menu: "You cannot enter because the castle belongs to the enemy." (17_windsor_enemy_castle_private_war_side.jpg); hero.get_relationships shows -1 with the Bourchier heroes
      # evidence: campaign.list_private_wars does not print sides, so the side was inferred from hostility only
      Given a man retained by a lord of his own realm
      When the lord goes to private war
      Then the man's house fights on the lord's side

  Rule: Extra checks made during the live run (2026-11-29)

    Scenario: Asking a lord for his livery without enough favour is refused
      # result: PASS (2026-11-29), with a usability note
      # evidence: Willoughby at favour 0: "I would wear your livery and be your man, in peace and war." -> "No. Not as things stand." The answer gives no reason; the Service page says "18 more favour and he would retain you" only after a week of service.
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): Willoughby at favour 0: "No. Not as things stand. (Willoughby does not know you well enough yet. He wants favour of 20. Your favour with him: 0.)" (r2_F_refusal_with_reason.jpg). The same reason is also echoed in the message log, where it overlaps the dialogue box.
      # evidence (run 2): promise asked as an esquire: "(Such a promise is made to a knight. Your favour with him: 25.)"
      Given a gentleman soldiering for a lord with no favour
      When he asks to wear the lord's livery
      Then the lord refuses

    Scenario: Offering and tenant menu options are hidden where they do not apply
      # result: PASS (2026-11-29)
      # evidence: menu.get_current lists affinities_offering_town "Make an offering to  ( denars)" in Coventry and affinities_call_tenants "(0 men)" in Auckland, but screenshots (07_arms_before_coventry_menu.jpg, 15_durham_offering_menu.jpg) show both hidden; in Oxford after the Durham visit the option text reads "...Bishop of Durham (1000 denars)" in get_current but is still hidden on screen.
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): village_Harwood (no manor held): get_current lists "Call up your tenants (0 men)" but the screenshot r2_G1_harwood_offering_option_before.jpg shows it hidden; the offering option is shown there, as Harwood is in Durham.
      Given the player is in a settlement outside Durham, or a village where he holds no manor
      When the settlement menu opens
      Then the offering and tenant options are not shown

    Scenario: Becoming a baron raises a vanilla "joined the kingdom" scene notification
      # result: PASS (2026-11-29), with a note
      # evidence: after the barony grant (ChangeKingdomAction.ApplyByJoinToKingdom from DadgBaronies.Grant) a full-screen black panel "On the first day of Summer, 1471, Wainwright joined the House of Lancaster. Click to continue" appeared; it is a global layer GABS cannot see, the game stays paused behind it and core.save_game waited until it was clicked away. The panel has no picture (black).
      # result (run 2): PASS (2026-11-29) - the notification is gone, which is the intended fix
      # evidence (run 2): after affinities.settle_war granted Windsor, no scene notification appeared (r2_E_after_settle_no_scene_notification_windsor_granted.jpg) and core.save_game agent_affinities_r2_after_settle_20261129_0846 wrote at once (6.18 MB). Vanilla scene notifications for AI defections ("Herbert joined the House of Lancaster") still block time until clicked.
      Given a knight whose lord's promise is kept
      When the barony is granted
      Then the player is told he joined the realm

    Scenario: The player's lord is drawn into another lord's affinity
      # result: PASS (2026-11-29) (observation)
      # evidence: affinities.affinities on Summer 1: "clan_sutton (good lordship 50): clan_willoughby" and "clan_neville_of_middleham: clan_fitzhugh, clan_sutton"; "clan_willoughby (good lordship 65): player_faction". Nested retaining works; the Affinity page counts indirect houses ("Lancaster | 22 houses" while the raw list shows 15 direct).
      Given lords retain lesser houses every week
      When the player's own lord is retained
      Then the player sits two levels below a great lord

    Scenario: An heir who inherits a barony is shown as a commoner until the next day
      # result: FAIL (2026-11-29) - the displayed degree is stale for up to a day after succession, and contradicts what the rules let him do
      # evidence: from save agent_affinities_before_succession_20261129_0625 (Baron, holds barony_windsor): affinities.succession 25 -> "Heir is Commoner..."; affinities.status -> "Edmund, commoner, no lord's man"; Standing Retinue "+38 men | 0 by your degree, 8 tenants" (the parts do not add up to the total)
      # evidence: while shown as a commoner, the Estates page offers Buy buttons and affinities.press Estates 7 -> "OK: You buy Avebury Grange for 14256 denars." (buying needs Esquire; PurchaseManorUseCase reads the dignity roll, which counts the barony)
      # evidence: after one campaign day in Oxford's wait menu (speed 2, then 0): affinities.status -> "Edmund, baron, no lord's man". The heir's degree is recomputed only on the daily tick, and the succession message itself says "Commoner"
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): same save; affinities.succession 25 -> "Heir is Baron. In livery 2, in wardship 0, escheated 0, offices lost 1."; affinities.status at once "Edmund, baron, no lord's man"; Retinue "+38 men" = 30 by degree + 8 tenants + 0 (r2_D_standing_after_succession_heir_baron.jpg).
      # evidence (run 2): minor: the Manor rents detail "An esquire worth 12000 a year is distrained to knighthood." is still shown to a baron (and to a knight).
      Given a baron whose barony passes to his adult heir
      When the heir succeeds
      Then the heir is shown as a baron at once
      And the succession message names the degree he actually holds

  Rule: Inheritance, saving and the passing of time

    Scenario: An heir takes his manors in livery and pays the relief
      # result: PASS (2026-11-29) for livery, relief and wardship; see the extra scenario for the degree the heir is given
      # evidence: save agent_affinities_before_succession_20261129_0625; holding Aylesbury Grange + Wallingford Manor (Held) and Reading/Weybridge demesnes; affinities.succession 25 -> "Heir is Commoner. In livery 2, in wardship 0, escheated 0, offices lost 1."
      # evidence: Estates: "[2] Aylesbury Grange | 4068 a year | Awaiting livery: pay the relief to enter on it. | <Pay relief (4068)>" followed by a title-less row "[3]  |  | Or serve its lord as a soldier: 20 days still owed. | <Claim by service>"; same for Wallingford Manor (Pay relief (15000))
      # evidence: affinities.press Estates 2 -> "OK: You pay the relief and have livery of Aylesbury Grange."; gold 43777 -> 39709 (-4068 = one year's rent); affinities.manors -> Aylesbury Grange "Held", Wallingford Manor "InLivery"
      # evidence: affinities.succession 12 -> "In wardship 1"; Aylesbury Grange "InWardship", Estates "In wardship until you come of age." (22_estates_after_succession_livery_wardship.jpg shows the bottom-up order: the player's own manors end up at the bottom of the scroll list)
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): untitled knight, affinities.succession 25 -> Estates "[1] Priory Hardwick Grange | 9000 a year | Awaiting livery: pay the relief to enter on it. | <Pay relief (9000)>" then "[2] Or have it by service |  | Serve its lord as a soldier: 20 days still owed. | <Claim by service>" (the service row now has a title; r2_J_estates_livery_or_have_it_by_service.jpg from the baron save).
      Given a man who holds a manor
      When his heir succeeds him
      Then the manor awaits livery
      And paying the relief makes it his

    Scenario: The state of the system survives a save and a load
      # result: PASS (2026-11-29)
      # evidence: before: status "Edmund, baron, of the affinity of Willoughby"; favour Willoughby 25, de Vere 15, Bishop of Durham 10; manors "Aylesbury Grange | Held" + "Wallingford Manor | Held"; office "Steward of Oxford | by clan_de_vere"; Willoughby good lordship 65; 16 days served; gold 6118
      # evidence: core.save_game agent_affinities_baron_before_load_20261129_0605 (file written; an earlier save attempt waited behind the vanilla "Wainwright joined the House of Lancaster" scene notification, see extra scenario)
      # evidence: loaded through the in-game Escape menu -> Load -> SaveLoadScreen "Saved Campaigns" with the save selected (screenshot taken but rotated out of the shared GABS folder before it was copied) -> LoadButton; not the GABS load_save tool
      # evidence: after load: status, Standing, Service, Affinity pages, affinities.manors player_faction and affinities.offices player_faction are identical, line for line, to the values before the save
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): new campaign, Summer 3 at Harwood: core.save_game agent_affinities_r2_before_soak_20261129_0930 (6.16 MB); Escape -> Load -> SaveLoadScreen SaveGroups[0].SavedGamesList[0] ExecuteSelection -> LoadButton (GABS load_save not used).
      # evidence (run 2): Standing, Service, Affinity and Offices pages identical line for line after load (knight of Willoughby, favour Neville 15 / Willoughby 8 / Bishop 5, Steward of Coventry, deeds); the offering option was still greyed "fresh in mind ... 7 days" (r2_M_after_menu_load_offering_still_greyed.jpg).
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): knight of the affinity of Beaufort (favour 11), Bishop 5, Thornbury Grange, Bailiff of Thornbury + Malmesbury Abbey, 5 deeds. core.save_game agent_affinities_r3_before_load_20261129_1050; Escape -> Load -> SaveLoadScreen (selected save = that one) -> LoadButton (GABS load_save not used).
      # evidence (run 3): Standing, Service, Affinity and Offices pages identical line for line after the load; offering cooldown kept.
      # result (run 4): NOT RUN (2026-11-29) - the save was made, the load through the Escape menu was blocked
      # evidence (run 4): core.save_game agent_affinities_r4_before_load_20261129_1149 (listed as activeSave by core.list_saves); Standing, Service (Hamilton 7), Offices (Edinburgh) and Affinity (Stafford 11 houses, good lordship 90; Courtenay 30) recorded before it.
      # evidence (run 4): the Escape menu could not be opened: GABS has no key tool, the map bar is not among the layers get_screen/call_viewmodel_method can reach ("Layer 'MapBar' not found"), and keys posted with PostMessage did not reach the game because its window was not in the foreground (Discord was, for the whole of a 100 s wait); focus was not forced and GABS load_save was not used.
      # result (run 6): PASS (2026-11-29), including the lords' good lordship scores
      # evidence (run 6): state: commoner holding Pontefract Castle (cheat) and with it duchy_lancaster, favour Stafford 45 (affinities.set_favour), Pontefract's offices in his own gift. Recorded Standing, Service, Affinity, Offices pages and the full affinities.affinities listing (19 lords with scores, e.g. clan_lancaster 57, clan_stafford 90 with 14 retainers, clan_holland 52), Autumn 20 1472 h13.
      # evidence (run 6): core.save_game agent_affinities_r6_before_load_20261129_1337 (6.2 MB); Escape key -> MapEscapeMenu -> "Load" -> SaveLoadScreen with that save selected -> LoadButton (GABS load_save not used).
      # evidence (run 6): after load (Autumn 20 1472 h13): all four pages and the full listing identical line for line, including every good lordship score. Earlier in the run the after-soak save was reloaded from the main menu after a crash and its listing was also identical.
      Given a man with a degree, favour, an indenture and a manor
      When the campaign is saved and loaded again
      Then he has the same degree, favour, indenture and manor

    Scenario: Three weeks pass without error and the lords keep using the system
      # result: FAIL (2026-11-29) - stable and error-free, but over the three weeks the lords barely used the system: one new indenture, no office filled, no manor bought in the clans sampled
      # evidence: player parked in Oxford's wait menu, speed 2 (UnstoppableFastForward) with campaign.set_campaign_speed_multiplier 8, speed re-checked on every poll; Summer 1 h9 -> Autumn 1 h16 (21 days). Process alive and responding throughout; no crash.
      # evidence: logs: no "| E |", "| F |" or "Exception" lines in dadg.20261129.15.log / dadg.log during the run; the load muster logged "Affinities mustered: 60 shires, 0 new manors, 0 new offices." (Configs/ModLogs held no mod log). Both slot games write the same dadg.log, so lines were matched by clan ids and times.
      # evidence: affinities.affinities before vs after: identical except "clan_stafford" added to clan_lancaster's list (Stafford had defected York -> Lancaster by vanilla JoinKingdomByDefection, relation -66, on Summer 1); good lordship drifted for Scottish lords (Stewart 48, MacDonald 52). Most growth happened in the first week (Lancaster 15 -> 22 counted houses, Stafford 1 -> 17 on the Affinity page by Spring 13).
      # evidence: offices: Oxford and Berks, Warwick and Leicester, West Riding: every office vacant before and after (except the player's Steward of Oxford); clan_neville_of_middleham still "Sheriff of East March, Bailiff of Settle" only. FillVacanciesUseCase only appoints the patron's own retainers, and after muster ("50 indentures sealed, 100 offices filled") most patrons have none, so ~588 of 688 offices look permanently vacant.
      # evidence: manors: affinities.manors clan_stafford identical (16 manors) before and after.
      # evidence: clan leaders' gold did not collapse: de Vere 238670 -> 303460, Warwick 429989 -> 576096, Willoughby 136400 -> 395002, even though affinities.accounts clan_neville_of_middleham shows "ShireFarmPaid -2261 ... Net -2357 a day" - vanilla income swamps the affinities flows.
      # evidence: the player was struck off as a deserter during the soak (away from Willoughby): Standing "[6] Desertion | -25 | Seen by Willoughby", favour 25 -> 0, Service "You serve in no lord's company"; he stays "of the affinity of Willoughby". The demesne manors of Windsor's villages (Reading Manor, Weybridge Manor) passed to the player as their village lord (manor rents 19068 -> 38508 a year).
      # result (run 2): FAIL (2026-11-29) - stable and error-free; the lords now use the system in the first week, but during the soak itself no new indenture was sealed and offices filled only 4 every other week
      # evidence (run 2): player waited in village_Harwood's wait menu, speed 4 (UnstoppableFastForward, multiplier 8), speed/blockers/time/process checked every ~10 s; Summer 3 -> Autumn 6 (24 days), no interruption, process responding throughout.
      # evidence (run 2): dadg.log weekly lines, new campaign: 09:09:36 "Affinities week: 0 indentures ended, 34 sealed." / "47 offices filled by their patrons." / "6 manors bought by lords."; 09:12:46 "0 ended, 0 sealed" / "0 offices" / "6 manors". Soak: 09:31:35 "0, 0" / "4 offices" / "6 manors"; 09:32:12 "0, 0" / "0 offices" / "6 manors"; 09:33:21 "0, 0" / "4 offices" / "6 manors"; 09:33:59 "0, 0" / "0 offices" / "6 manors". Exactly 6 manors every week looks like a cap.
      # evidence (run 2): errors: no "| E |" or "| F |" lines and 0 "Exception" lines in dadg.log (4672 W lines, all NavmeshDiagnostics); ModLogs/default20261129.log has nothing after 08:25.
      # evidence (run 2): affinities day 0 -> Autumn 6: stafford 1 -> 4 houses (st_leger, courtenay, woodville, stanley), mowbray 1 -> 5, grey_of_ruthin 1 -> 4, york 1 -> 3 (now retaining grey_of_ruthin), neville_of_middleham 2 -> 3 (herbert), new small affinities (fitzhugh retains willoughby; basset, hastings, tudor, lumley ...). Lancaster good lordship 50 -> 48.
      # evidence (run 2): offices day 0 -> Autumn 6: oxford_berks 0/14 -> 0/14; warwick_leicester 0/15 -> 1/15 (the player's); west_riding 2/17 -> 2/17; kent 4/13 -> 6/13 (Dynham: Canterbury + Faversham, by grey_of_ruthin); essex_hertford 2/18 -> 2/18. AI-held 8 -> 10 of 77.
      # evidence (run 2): manors day 0 -> Autumn 6: stafford 16 -> 16, de_vere 9 -> 9, neville_of_middleham 43 -> 39.
      # evidence (run 2): gold day 0 -> Autumn 6 (about 44 days): de Vere 92310 -> 259347, Willoughby 91678 -> 149195 (now Fugitive, no party), Warwick 88347 -> 728750 (+14.5k a day). Lords' gold climbs very fast; the affinities flows are not what drives it.
      # result (run 3): PARTIAL (2026-11-29) - stable and error-free over ~10 game weeks; affinities kept moving through week 5 without any fixture, offices barely moved; the weekly log lines could not be read
      # evidence (run 3): the Release build deploys config/nlog.config = technical-config/nlog.prod.config (minlevel Warn, file Modules/DellarteDellaGuerra/log/dadg.log), so the Info lines "Affinities seeded/mustered/week" were never written. Core/log/dadg.log was not touched by this process.
      # evidence (run 3): Modules/DellarteDellaGuerra/log/dadg.log today: 3027 lines, all "W NavmeshDiagnostics"; 0 "| E |", 0 "| F |", 0 "Exception", 0 lines from Affinities. Game alive and responsive from Spring 4 to Winter 9 1471.
      # evidence (run 3): affinities day 0 -> Autumn 5 (no fixture): lancaster 15 -> 16 (+clinton), macdonald_isles 11 -> 12, woodville 1 -> 6, courtenay 2 -> 5, stafford 1 -> 4, york 1 -> 3, ~13 new small affinities (lumley, douglas_lochleven, de_vere, vernon, devereux, harrington, sutton ...); good lordship 48-52.
      # evidence (run 3): offices day 0 -> Autumn 5 -> Winter 6: kent 4/13 -> 4 -> 4, west_riding 2/17 -> 2, norfolk 4/15 -> 4, region_lancaster 12/16 -> 12, warwick_leicester 0/15 -> 0, richmondshire 0/10 -> 0, essex_hertford 0/18 -> 2 (beaumont by de_vere) -> 2. Offices go quiet after the seed.
      # evidence (run 3): the soak was not "player waiting in one town" throughout: weeks 1-5 the player was soldiering/travelling, weeks 6-8 waited in Bristol with the G fixture active.
      # result (run 4): PARTIAL (2026-11-29) - stable and error-free over one continuous 5-week wait with every weekly line read; offices keep being filled and 6 manors are bought every week, but after week 1 the lords seal almost no indentures (1 in 7 weeks)
      # evidence (run 4): our process logs to Core/log/dadg.20261129.18.log (another session's game, PID 23920, started 11:09:36 and rotated dadg.log; our process kept writing the rotated file). 11:04:30 "Affinities seeded: 50 indentures sealed, 132 offices filled." / "Affinities mustered: 60 shires, 692 new manors, 688 new offices."
      # evidence (run 4): weeks before the soak: 11:12:51 "0 indentures ended, 34 sealed, 0 of them by houses changing lords." / "42 offices filled by their patrons." / "6 manors bought by lords."; 11:14:30 "0, 0 sealed, 0" / "0 offices" / "6 manors"; 11:24:55 "0, 0, 0" / "0 offices" / "6 manors"; 11:26:53 "0, 0, 0" / "0 offices" / "6 manors" (a first wait in Coventry, Spring 20 -> Summer 7, ended when York's Grey of Ruthin besieged Coventry, r4_6x).
      # evidence (run 4): the soak: one continuous wait in Edinburgh's town_wait_menus at speed 4 (UnstoppableFastForward, re-checked every poll, no popup), Summer 15 h21 -> Winter 11 h4 1471 (~37 days). Weekly lines: 11:28:32 "0 ended, 0 sealed, 0 changing" / "6 offices" / "6 manors"; 11:29:25 "0, 0, 0" / "11 offices" / "6 manors"; 11:31:22 "0, 0, 0" / "0 offices" / "6 manors"; 11:33:45 "0, 1 sealed, 0" / "3 offices" / "6 manors"; 11:36:12 "0, 0, 0" / "5 offices" / "6 manors".
      # evidence (run 4): affinities day 0 (Spring 4) 13 affinities (lancaster 15, stewart 12, macdonald_isles 11, neville_of_middleham 2, courtenay 2, eight of 1); soak start (Spring 20) 28 affinities; soak end (Winter 11) the same 28, the only change clan_york added to clan_stafford's list. Good lordship drifted 48-52.
      # evidence (run 4): offices day 0 -> soak end: kent 4/13 -> 8/13 (stourton by fiennes: Tonbridge, Crawley; scrope_of_masham by grey_of_ruthin: Canterbury, Faversham); west_riding 2/17 -> 2/17; essex_hertford 0/18 -> 0/18; norfolk 4/15 -> 0/15 (mowbray's and howard's four offices all vacated); region_lancaster 12/16 -> 14/16 (berkeley by stanley: Cartmel, Millom).
      # evidence (run 4): "6 manors bought by lords." in every one of the 11 weekly rounds of the run, which looks like a fixed cap rather than demand. Save agent_affinities_r4_after_soak_20261129_1139.
      # result (run 6): PASS (2026-11-29) for the mod (0 errors, the weekly rounds keep running), with a vanilla-looking native crash; the soak itself is reported under Rule "Sixth run"
      # evidence (run 6): 14 weekly rounds on one campaign, every line read; offices filled in 7 of the 13 rounds after week 1; "6 manors bought by lords." in every round again.
      # evidence (run 6): crash: PID 28744 died at 13:05:30 with "Unhandled Exception Code 0xC0000005" right after "Before Daily Tick: Spring 19, 1472" and "creating hero from template with id: spc_wanderer_battania_4" (rgl_log_28744.txt; dump canceled). dadg.log ends at 13:05:30 with navmesh lines; no managed exception. Reloading agent_affinities_r6_after_soak_20261129_1301 passed the same day without a crash.
      Given a campaign with the affinities system
      When three weeks pass at speed
      Then no error is logged
      And lords retain, fill offices and buy manors along the way

  Rule: Second run after fixes (2026-11-29)

    Scenario: An untitled knight's heir succeeds as an esquire
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): new campaign, Autumn 6: "Edward, knight, of the affinity of Willoughby", no barony, holds Priory Hardwick Grange. affinities.succession 25 -> "Heir is Esquire. In livery 1, in wardship 0, escheated 0, offices lost 1."
      # evidence (run 2): affinities.status at once "Edward, esquire, no lord's man"; Standing "Degree | Esquire | Next: knight..."; Retinue "+12 men | 10 by your degree, 2 tenants" while Manor rents reads "0 a year" (the grange awaits livery).
      Given a knight who holds no barony
      When his adult heir succeeds
      Then the heir is an esquire at once

    Scenario: A pending promise shows on the Affinity page and leaves quietly when it is kept
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): save agent_affinities_before_settle_20261129_0557 loaded through Escape -> Load: Affinity page "[2] A lord's word | Promised | Willoughby has promised you Barony of Windsor when his private war is won." (r2_A5_ledger_affinity_lords_word.jpg)
      # evidence (run 2): affinities.settle_war pw_clan_willoughby_clan_bourchier_dc01db8507474a4d84ee3c2708694aa5 clan_willoughby -> "1 promises settled: barony_windsor Kept"; the "A lord's word" row is gone; Willoughby good lordship 50 -> 55; status baron; no scene notification (r2_E_after_settle_no_scene_notification_windsor_granted.jpg)
      # evidence (run 2): core.save_game agent_affinities_r2_after_settle_20261129_0846 written straight away (6.18 MB)
      Given a knight holding a lord's promise of a barony
      When the lord's private war is settled in his favour
      Then the promise row leaves the Affinity page
      And no notification blocks the game, and the game saves at once

    Scenario: Conversation lines name the favour they need and spend
      # result (run 2): PASS (2026-11-29)
      # evidence (run 2): Willoughby dialogue: livery "(Needs 20 favour)"; as retainer: knighthood "(Needs 40 favour, spends 20)", manor "(Needs 60 favour, spends 40)", promise "(Needs 50 favour, spends 30)" (r2_F_conversation_lines_needs_favour.jpg, r2_F_retainer_lines_knighthood_manor_promise_costs.jpg)
      # evidence (run 2): John Neville, Marquess of Montagu (not a clan leader) offers only the enlist line, no livery line.
      Given a man speaking with a lord about service and lordship
      When the lord's lines are listed
      Then each line says how much favour it needs and spends

    Scenario: A lord with no party can be enlisted with, and the term can only end in desertion
      # result (run 2): FAIL (2026-11-29)
      # evidence (run 2): John Neville, Marquess of Montagu (dadg_lord_9_2) in Coventry: hero.get_hero partyName null, state Traveling. The enlist line was offered and accepted.
      # evidence (run 2): Spring 6: Service "0 days served ... Away 1 days, unpaid: after 5 you are struck off as a deserter."; gold flat at 36000. Nothing the player can do lets him be "with" a lord who has no party.
      # result (run 3): PASS (2026-11-29) - fixed: a lord with no party refuses
      # evidence (run 3): Anne Beauchamp (dadg_lord_9_10, partyless governor of Coventry; Montagu had left Coventry): "Take me into your company" -> "No. Not as things stand. (He leads no company in the field just now. Your favour with him: 0.)" (r3_D1); Service still "You serve in no lord's company". Note: "He"/"him" for a lady.
      # evidence (run 3): console: Warwick (clan leader, prisoner, no party) affinities.lord enlist clan_neville_of_middleham -> "REFUSED: He leads no company in the field just now."; attendance -> "You are in nobody's company."
      # result (run 4): PASS (2026-11-29) - and a lady is now spoken of as "she"
      # evidence (run 4): Anne Beauchamp (dadg_lord_9_10, female, in Coventry, partyName null), "Take me into your company" -> "No. Not as things stand. (She leads no company in the field just now. Your favour with her: 0.)" (r4_2a).
      # evidence (run 4): Thomas Parr Junior (dadg_lord_39_4, male, not a clan leader, in Coventry, no party) -> "No. Not as things stand. (He leads no company in the field just now. Your favour with him: 0.)" (r4_2b).
      Given a lord who leads no party
      When the player asks to take his wages
      Then the lord should decline, or the service should count while the player waits where the lord is

    Scenario: The ledger texts read as English
      # result (run 2): PASS (2026-11-29), with notes
      # evidence (run 2): deeds carry calendar dates ("A battle won | +8 | Seen by Willoughby, Spring 9, 1471."); Renown "Your name as it stands in the realm."; Estates has no doubled spaces and the "Or have it by service" row has a title; the offering message has no doubled "the"; great affinities read "Lancaster | 15 houses | Good lordship 48 of 100. Your favour: 0. 23 houses with their retainers' men."
      # evidence (run 2): notes: the great-affinity list is sorted by retainers' men, not by the house count shown (Stafford 4 houses / 10 men above Mowbray 5 houses / 8 men; in run 1's state Stafford's 5 sat above Stewart's 12); affinities.offices prints "term ends 123651" as a raw day; the deed "A week of service" from the run-1 save now shows +4 (it recorded +2); DADG name dots appear in office names ("Steward of · Coventry ·").
      # result (run 3): PASS (2026-11-29), with notes
      # evidence (run 3): Retinue "0 by your degree, 0 for your manors, 0 from retained houses." (commoner) / "10 by your degree, 2 for your manors, 0 from retained houses." (esquire); Manor rents as esquire "An esquire worth 12000 a year is distrained to knighthood.", as knight "What your manors are worth to you in a year."
      # evidence (run 3): great affinities ordered by houses shown: Lancaster 16, Stewart 12, York 12, MacDonald 12, Fitzalan 5, Mowbray 3, then 2s. Office names without dots; affinities.offices prints "term ends Spring 4, 1472".
      # evidence (run 3): refusal shown in the dialogue and not in the message log (r3_D1); granted petition notice carries the cost (r3_L1).
      # evidence (run 3): notes: refusal pronoun is "He/him" for a female lord; "Sheriff of Lordship of Gower", "Sheriff of Sheriffdom of Edinburgh" read awkwardly; Clinton's favour row after a desertion still says "Knows your face. 20 more favour and he would retain you."
      # result (run 4): PASS (2026-11-29), with one new note
      # evidence (run 4): Retinue "+0 men | Added to your party's limit: 0 by your degree, 0 for your manors, 0 from retained houses." (commoner, r4_1c) and "+5 men | Added to your party's limit: 5 by your degree, 0 for your manors, 0 from retained houses." (gentleman, r4_1f).
      # evidence (run 4): favour row: set_favour clan_hamilton 7 -> "Hamilton | 7 / 100 | Knows your face. 13 more favour and he would retain you."; set_favour clan_hamilton 0 (row still listed) -> "Hamilton | 0 / 100 | Has no cause to think well of you. 20 more favour and he would retain you." (r4_5).
      # evidence (run 4): shire offices: "Sheriff of Gower", "Justice of the Peace of Gower" (Lordship of Gower), "Sheriff of Edinburgh" (Sheriffdom of Edinburgh), "Sheriff of Durham" (County Palatine of Durham), "Sheriff of Caithness" (Earldom of Caithness), "Sheriff of Lancaster"; seats unchanged: "Constable of Dover Castle", "Constable of Swansea Castle", "Bailiff of Neath", "Constable of Dunbar"; no dots. Edinburgh ledger pages: Offices heading "Offices of Sheriffdom of Edinburgh", rows "Sheriff of Edinburgh", "Justice of the Peace of Edinburgh" (r4_3a); Shires heading "Sheriffdom of Edinburgh" (r4_3b).
      # evidence (run 4): NEW note: office rows read "It asks for a esquire or better." ("an esquire"); the knight row reads correctly "It asks for a knight or better." Also "Sheriff of Cinque Ports" lacks "the".
      Given the ledger and its messages
      When they are read
      Then dates are calendar dates and the sentences have no doubled words or spaces

    Scenario: The AI seeds affinities and offices but leaves plenty for the player
      # result (run 2): PASS (2026-11-29), with notes
      # evidence (run 2): dadg.log 08:49:06 "Affinities seeded: 50 indentures sealed, 140 offices filled." (run 1: 100 offices)
      # evidence (run 2): day-0 samples: oxford_berks 0/14, warwick_leicester 0/15, west_riding 2/17, kent 4/13, essex_hertford 2/18 -> 8 of 77 filled; no house holds more than 2 (lancaster, grey_of_ruthin, neville_of_middleham, stewart, york hold 2 each)
      # evidence (run 2): notes: kings serve lesser lords: Lancaster is de Vere's Constable of Hedingham and Bailiff of Chelmsford; York is Herbert's bailiff; Stewart is Sinclair's. Grey of Ruthin and Fiennes appoint each other while Fiennes is Grey's retainer.
      # result (run 3): PASS (2026-11-29), seeded counts not readable (prod log level)
      # evidence (run 3): day-0 affinities identical to run 2 (lancaster 15, stewart 12, macdonald_isles 11, ten 1-2 house affinities). The kings no longer hold offices: affinities.offices clan_lancaster / clan_york / clan_stewart -> "No offices ... held by a clan called ...".
      Given a new DADG campaign
      When the AI seeds the affinities
      Then lords hold a few offices each, at most 2 per house
      And most offices stay open for the player

  Rule: Third run after fixes (2026-11-29)

    Scenario: The open ledger stops the clock and the speed comes back when it closes
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): speed 1 (UnstoppablePlay), O -> mode Stop; campaign time Spring 4 h8 before and after 15 s real time; Escape -> UnstoppablePlay and the clock ran on (h12).
      # evidence (run 3): speed 2 (UnstoppableFastForward), O -> Stop; Spring 5 h7 before and after 15 s; Escape -> UnstoppableFastForward.
      # evidence (run 3): paused (Stop), O -> ledger, Escape -> still Stop, no escape menu.
      # evidence (run 3): affinities.open_ledger Shires at speed 1 -> Stop; Spring 8 h3 before and after 15 s; Close -> UnstoppablePlay. affinities.open_ledger while paused -> Close -> still Stop.
      # evidence (run 3): from village_wait_menus at speed 1 (console, the wait menu has no ledger option): Stop; Winter 9 h15 before and after 15 s; Close -> UnstoppablePlay, still waiting.
      # result (run 6): PARTIAL (2026-11-29) - the clock never moved with the ledger open and a paused game stayed paused; on the bare map fast-forward did NOT come back after closing, but the map also stopped by itself without the ledger, so that part is inconclusive; run 4's "3 days passed" was not reproduced
      # evidence (run 6): paused bare map (Stop), O -> ledger, 15 s, Escape -> mode Stop; 20 s later Summer 20 1472 h18, unchanged, mode Stop. Same with affinities.open_ledger and the Close button: h18 before and after, mode Stop.
      # evidence (run 6): bare map at fast-forward: Autumn 16 h4 mode UnstoppableFastForward (running 3 s), O -> mode Stop, Autumn 17 h10 at open and after 15 s; Escape -> mode Stop, map PAUSED (r6_5b), time still h10. Expected: UnstoppableFastForward again.
      # evidence (run 6): but without the ledger the bare map stopped by itself in 4 of 5 tries (speed 2 or 1 set, Stop 2-5 s later; causes seen: a "No Country for the Afflicted" incident popup, arriving in a town, unknown). The one other try (13:17, speed 2) went Stop after the ledger closed too. A cleaner test needs a map without incidents.
      # evidence (run 6): Lincoln town_wait_menus at fast-forward: "Consult your ledger" -> mode Stop, Autumn 6 1472 h10 before and after 15 s; Escape -> UnstoppableFastForward, still town_wait_menus, clock ran on to Autumn 10 h23.
      # evidence (run 6): York town_wait_menus paused (speed 0): "Consult your ledger", 15 s, Escape -> mode Stop; 20 s later Autumn 18 1472 h9 unchanged, still Stop (a candidate for run 4's 3 days; not reproduced).
      # result (run 7): PASS (2026-11-29) on the bare map - fast-forward comes back after closing in 6 of 7 cycles; the 7th resumed, ran about 2 game hours, then something else stopped the map
      # evidence (run 7): DLL Bannerlord.Affinities.dll 13:47:04 (rgl_log_2532 "Loading assembly ... Bannerlord.Affinities.dll" 13:50:06), PID 2532, slot 1, launched directly, no debugger. Fixture: after_soak save, left Oxford to open map 768,238, campaign.set_main_party_attackable 0 after cycle 2. Pre-check: speed 2 held UnstoppableFastForward for 20 s twice on the first try (Spring 20 h3 -> Summer 4 h1 -> Summer 10 h2).
      # evidence (run 7): affinities.open_ledger + LedgerVM.ExecuteClose, mode / hour at close, +5 s, +15 s: cycle 1 Stop Summer 11 h17 (unchanged 10 s) -> FF Summer 12 h18 / FF Summer 16 h2 / FF Summer 19 h3; cycle 3 Stop Autumn 9 h23 -> FF Autumn 11 h3 / Autumn 12 h19 / Autumn 15 h20; cycle 4 Stop Winter 2 h6 -> FF Winter 2 h13 / Winter 3 h4 / Winter 3 h23.
      # evidence (run 7): cycle 2: Stop Autumn 1 h7 (unchanged 10 s) -> Stop Autumn 1 h9 at close, +5 s and +15 s (time ran 2 h after close, then stopped). Blockers only "paused"; looters_2490 (10 men) at distance 4.7 and a VassalOfferMapNotificationItemVM had just arrived (r7_B_console_cycle2_stopped_vassal_offer_bandits_near.jpg). After set_main_party_attackable 0 a re-check held FF 20 s (Autumn 1 -> 6). Cause not proven.
      # evidence (run 7): O + Escape (game window in front, checked by PID): cycle 1 Stop Winter 6 h2 -> FF Winter 6 h10 / Winter 7 h0 / Winter 7 h19; cycle 2 Stop Winter 9 h3 -> FF Winter 9 h11 / Winter 10 h4 / Winter 10 h23, no escape menu (r7_B_O_escape_cycle2_running_after_close.jpg); cycle 3 Stop Winter 13 h0 -> FF Winter 13 h8 / Winter 13 h21 / Winter 14 h17.
      # evidence (run 7): paused: speed 0, open_ledger at Winter 15 h8, ExecuteClose -> Stop, h8 5 s later; O then Escape -> Stop, h8, no escape menu (r7_B5_paused_stays_paused_after_O_escape.jpg).
      # result (run 8): PASS (2026-11-29) for speed 1 and for the Stoppable modes; the O + Escape cycles at speed 1 were blocked (the game window could not be brought to the front)
      # evidence (run 8): DLLs Bannerlord.Affinities 14:21:48, Domain 14:21:44 (rgl_log_2468 "Loading assembly ... Bannerlord.Affinities.dll" 14:23:26), PID 2468. Bare map 768,238, set_main_party_attackable 0, +40 grain (food 0, morale 0 after the soak). Speed 1 held UnstoppablePlay 20 s (Spring 5 h21 -> Spring 6 h6 1472).
      # evidence (run 8): speed 1, open_ledger + ExecuteClose, mode / hour at close, +5 s, +15 s (Stop and the hour unchanged for 10 s while open, every time): c1 Spring 6 h8 -> UnstoppablePlay h11 / h15 / h20; c2 Spring 7 h2 -> UnstoppablePlay h3 / h7 / h11; c3 Spring 7 h17 -> UnstoppablePlay h19 / h22 / Spring 8 h3.
      # evidence (run 8): O pressed with the game in front -> Stop, Spring 8 h13 unchanged 10 s; the Escape was refused by the foreground guard (another application in front, pid 9572 then 16072) and Windows refused to bring the game forward; closed with ExecuteClose -> UnstoppablePlay h15 / +5 s h18. O + Escape cycles 2-3 not run.
      # evidence (run 8): moving to Sheffield_town at speed 1 -> StoppablePlay; open_ledger -> Stop Spring 9 h14, same 10 s later; ExecuteClose -> StoppablePlay h16 / +5 s StoppablePlay h20. Speed 2 -> StoppableFastForward; open -> Stop Spring 10 h5, same 10 s; close -> StoppableFastForward h12 / +5 s Spring 11 h0. The mode comes back as it was.
      # result (run 9): BLOCKED (2026-11-29) - O + Escape at speed 1 could not be run: the game window was never in front long enough to send a key
      # evidence (run 9): PID 26028 (15:30:54), loaded agent_affinities_r8_after_soak_20261129_1450, bare map 768,238 then 762.4,288, attackable 0, grain +40 (food 39.9), speed 1 UnstoppablePlay. Foreground checks without stealing focus from 15:36 to 15:55 (about 12 minutes in four windows of 60-150 s): in front were TaleWorlds.MountAndBlade.Launcher pid 35256 (Win64_Shipping_wEditor, started 15:36:03, not launched by me), Discord 16072, setup 2260, rider64 14228, explorer 12584 and claude 9572. The game came to the front twice (15:39:41, 15:55:12) but another window took the focus back within a few seconds, before the guarded key send (aborts at 15:40:13 Discord, 15:55:17 setup). One SetForegroundWindow attempt (the run 7 method) was refused. No ledger cycle, StoppablePlay or speed 2 key cycle was run.
      # evidence (run 9): note: another process (the launcher pid 35256) loaded DADG at 15:40:37 and rotated dadg.log, so this run's lines are in dadg.20261129.26.log.
      # result (run 10): BLOCKED (2026-11-29) - neither key method reached the game: SendInput never had the game in front, and keys posted to the game window are ignored by the game (posted O did not open the ledger, posted Escape did not close it); no Escape-closed cycle could be run
      # evidence (run 10): PID 4816 (started 15:59:04, direct exe, Standalone.WarSails.Audit, no debugger), rgl_log_4816 "Loading assembly ... Bannerlord.Affinities.dll" 15:59:44; loaded agent_affinities_r8_after_soak_20261129_1450 via Saved Games; left Oxford, attackable 0, grain +40 (food 39.9), held at 768,238, speed 1 UnstoppablePlay (set_time_speed answered Stop for about 40 s after leaving the town, then worked). The editor process TaleWorlds.MountAndBlade.Launcher pid 35256 ("Edit Mode", started 15:36:03) was still running and was not touched.
      # evidence (run 10): method 1, guarded SendInput: 16:05:23-16:07:23 the game was never in front (explorer 12584, Discord 16072, TreeSizeFree 35316, firefox 4560, setup 9060); no key sent.
      # evidence (run 10): method 2, PostMessage WM_KEYDOWN/WM_KEYUP to MainWindowHandle 1118062 (vk 0x4F scan 0x18 for O; vk 0x1B scan 0x01 for Escape; both posts returned true): O posted 16:08:00 and 16:08:21 -> mode stayed UnstoppablePlay, no ledger layer, blockers clear. Then affinities.open_ledger at Spring 8 h11 -> Stop, LedgerScreen; Escape posted 16:08:50 and 16:09:15 -> LedgerScreen still open, Stop, hour still h11 (r10_ledger_still_open_after_two_posted_escapes.jpg). Closed with ExecuteClose -> UnstoppablePlay, Spring 8 h14 (the run 8 result again). The game reads keys from its own input layer, not from window messages.
      # result (run 11): BLOCKED (2026-11-29) - the injected O opened the ledger (LedgerScreen, Stop, hour held), but the Rider debugger wedged on the injected Escape and the game stayed suspended with the ledger open; no Escape-closed cycle was observed and no cycle at speed 1, moving or speed 2 was run
      # evidence (run 11): game pid 35272 under Rider session dc568e61 (DellarteDellaGuerra.Integration: Standalone.WarSails.Audit, slot 1), Bannerlord.Affinities.dll 14:21:48. Method 1 checked at 16:18:50: Discord in front, so injection. Save agent_affinities_r8_after_soak_20261129_1450 loaded via Saved Games; Stop waiting, Leave; attackable 0, grain 40 (food 40), party Hold, speed 1 = UnstoppablePlay at Spring 5 h0, NavalMapScreen.
      # evidence (run 11): the non-suspending variant (log message {Input.PressKey(InputKey.O)}, suspend none) did nothing, three tries 16:23-16:25. The game window was in front 16:24:21-16:26:30 (rgl FocusChange) and the O still did nothing, so the log-message expression is not evaluated in this Rider setup: a File.AppendAllText probe in a log message never wrote its file. The Rider console is a terminal and cannot be read through MCP. Several line breakpoints set at the same line merge into one ID.
      # evidence (run 11): the variant that worked: a suspending breakpoint at CompilingShaderNotifier.cs:37 plus evaluate_expression TaleWorlds.InputSystem.Input.PressKey(InputKey.O), then resume, with a pause of about 2 s. No ClearKeys was needed: on the next frame IsKeyDown/IsKeyPressed/IsKeyReleased(O) were all False, so the native call presses and releases. rgl: focus False at 16:26:30.707, then LedgerScreen HandleInitialize at 16:26:30.729, so the press was handled with the window not focused. GABS: Stop, isPaused true, Spring 7 h12 at 16:26:57 and still h12 at 16:27:15 (r11_ledger_open_by_injected_O.jpg).
      # evidence (run 11): the injected Escape: the same suspending breakpoint and evaluate PressKey(InputKey.Escape) returned void with no error. Afterwards the session stayed paused at line 37 (reason "step", same frame object, _tickCount 126.125 unchanged) through six resume_execution calls, one step_over, and adding then removing a breakpoint at line 37. No breakpoint was left at that line. The game used about 0.1-0.2 s of CPU per second. A last evaluation read LedgerScreen / Stop: the Escape had not been processed. After more than 3 min suspended with GABS connected the session was stopped; the game exited with it. No r11 map-after-Escape screenshot exists.
      # evidence (run 11): logs: dadg.log 16:16-16:26, 0 E/F lines (144 W). rgl_log_35272 after 16:20:05: no errors; the load-time XML schema errors at 16:20 are the known ones.
      # result (run 12): FAIL for the key method (2026-11-29) - affinities.key (Input.PressKey at the engine input layer, game window not in front) reaches neither key handler: affinities.key O did not open the ledger on the bare map (3 tries), and affinities.key Escape did not close it (2 tries from the Oxford town menu, 1 from the bare map at speed 1). The speed-1, moving and speed-2 Escape cycles could not be run. The Escape-key close is still unverified by any delivery method
      # evidence (run 12): game pid 35392, direct exe on slot 1 with the Standalone.WarSails.Audit module list, no debugger, started 16:35:39. Bannerlord.Affinities.dll 16:34:31 loaded at 16:38:01 (rgl); affinities.key was present (it printed its usage line), and every call answered "Pressed O." / "Pressed Escape." with no "Load a campaign first". Save agent_affinities_r8_after_soak_20261129_1450 loaded via Saved Games.
      # evidence (run 12): settlement cycle: Oxford town menu, mode Stop. "Consult your ledger" opened LedgerScreen at 16:46:09. affinities.key Escape at about 16:47 and again at 16:47:40: LedgerScreen still on top 3 s and 2 s later (r12_town_ledger_still_open_after_two_key_escapes.jpg). Closed with ExecuteClose: the town menu came back intact (20 options, MapMenuView/GameMenu layer, no escape menu).
      # evidence (run 12): bare map: after Leave, a vanilla map incident ("No Country for the Afflicted") was dismissed (Don't get involved). Attackable 0, food 40, Hold, speed 1 = UnstoppablePlay at Spring 5 h9. affinities.key O at 16:53:13 and 16:53:49: still UnstoppablePlay with no ledger layer 2 s later; an earlier O at 16:49 had been taken by the incident popup. affinities.open_ledger: Stop, Spring 6 h14. affinities.key Escape at 16:55:48: 5 s later still Stop, h14, LedgerScreen (r12_map_ledger_still_open_after_key_escape.jpg). ExecuteClose: UnstoppablePlay, Spring 7 h1 5 s later.
      # evidence (run 12): reading: PressKey alone gives no released edge for IsKeyReleased while the window is unfocused. The run 11 O open came 22 ms after an rgl "OnGameWindowFocusChange: False", when the debugger pause and resume moved focus, which suggests that focus-change release made the edge, not the PressKey by itself. The game window was in front only at 16:42:47-16:44:37 (during the load) and at 16:52:46-16:52:53, and a check at 16:54:44 found firefox in front, so no real SendInput cycle was run.
      # evidence (run 12): logs: dadg.log 16:38-16:57, 0 E/F/W lines. rgl_log_35392: no errors after 16:45; the 16:42 duplicate-key schema errors at save load are known content data.
      # result (run 16): PASS (2026-11-29) - the real Escape key closes a ledger opened from the town, town-wait, village and castle menus; the same menu comes back with the clock as before and no escape menu; a real O inside a town menu opens nothing; see Rule: Sixteenth run
      # result (run 15): BLOCKED (2026-11-29) for the settlement-menu Escape closes and the in-town O negative check - the game window never came to the front in 18 minutes of polling and the user was never idle 240 s (max 99 s), so no key was sent; see Rule: Fifteenth run
      # result (run 14): PASS (2026-11-29) - the real Escape key closes the ledger and the clock comes back at speed 1 holding (3 cycles), moving (StoppablePlay) and at speed 2 (UnstoppableFastForward), with no escape menu behind it; see Rule: Fourteenth run
      Given the campaign runs at any speed, or is paused, or the player is waiting in a settlement
      When the ledger is open
      Then the campaign clock does not move
      And closing the ledger brings back the speed it had

    Scenario: A lord who loses his company does not make his soldier a deserter
      # result (run 3): PASS (2026-11-29) (that no wage is paid while the term waits was not isolated from troop upkeep)
      # evidence (run 3): enlisted with Jasper Tudor (clan_tudor); he was taken prisoner in a battle of Clinton's army (hero.get_hero isPrisoner true, partyName null). attendance "party none | keeps company False | attending False | days served 0".
      # evidence (run 3): Service "He leads no company just now: your term waits, and you may take your leave without blame." for 9.4 days (123583.1 -> 123592.5) waiting in Coventry; no "Away" text, no Desertion deed. Tudor was later released (state Traveling, still no party).
      # evidence (run 3): affinities.press Service 1 -> "OK: You take your leave of Tudor. He keeps no company to hold you to your term."; no deed added, no favour change.
      Given a man serving in a lord's company
      When the lord is taken and leads no party
      Then the term waits without away days or desertion
      And the man may take his leave without blame

    Scenario: Houses change lords for a clearly better name, a few a week
      # result (run 3): PASS (2026-11-29) for what the state shows; the weekly log lines could not be read (prod log level), so the "{Changed}" counts are inferred from affinities.affinities
      # evidence (run 3): Autumn 5: set_good_lordship clan_woodville 30 (Earl; vernon, herbert, greystoke, morley, lovell, grey_of_codnor), clan_york 90 (Duke), clan_courtenay 10 (Earl; blount, harrington, hastings, devereux, burgh). Player waited in Bristol at speed 3.
      # evidence (run 3): week 1 (by Autumn 12): vernon -> fitzalan (gl 50), herbert -> york; courtenay itself stafford -> york. Courtenay at 10 lost all 5 retainers, each re-sealed the same week (blount, hastings -> york; harrington -> mowbray; devereux, burgh -> fitzalan).
      # evidence (run 3): week 2 (by Autumn 20): greystoke woodville -> york; grey_of_ruthin stafford -> york; dynham vernon -> york. Week 3 (by Winter 6): morley -> york, lovell -> mowbray; fiennes grey_of_ruthin -> york.
      # evidence (run 3): woodville 6 -> 4 -> 3 -> 1 houses; york 3 -> 7 -> 10 -> 12. Lord changes that are not "ended" indentures: 3, 3, 3 per week. Every mover is a Baron or Earl, below York (Duke). Save agent_affinities_r3_after_G_3weeks_20261129_1045.
      # evidence (run 3): note: offices do not follow the move: fiennes still holds Rochester and Maidstone "by clan_grey_of_ruthin", burgh holds Skipton and Burnley "by clan_stanley".
      # result (run 4): PASS (2026-11-29), now with the log count
      # evidence (run 4): after the soak (Winter 11, same campaign): L1 clan_courtenay (Earl, retainers blount, harrington, hastings, herbert, grey_of_groby - hastings and herbert are Barons) and L2 clan_stafford (Duke, Courtenay's own lord). affinities.set_good_lordship clan_courtenay 30 -> "Good lordship of clan_courtenay is now 30."; clan_stafford 90 -> "... now 90." Waited in Edinburgh at speed 4.
      # evidence (run 4): week 1, 11:40:48 "Affinities week: 0 indentures ended, 3 sealed, 3 of them by houses changing lords." -> hastings and herbert Courtenay -> Stafford, percy York -> Stafford; courtenay "retainers clan_blount, clan_harrington, clan_grey_of_groby".
      # evidence (run 4): week 2, 11:43:31 "Affinities week: 0 indentures ended, 3 sealed, 3 of them by houses changing lords." -> grey_of_ruthin and stanley York -> Stafford, grey_of_wilton Grey of Ruthin -> Stafford. Stafford 5 -> 8 -> 11 houses (Affinity page "Stafford | 11 houses | Good lordship 90 of 100 ... 24 houses with their retainers' men.", r4_8b); York 5 -> 2.
      # result (run 6): PASS (2026-11-29), and the Duke's limit of 14 held
      # evidence (run 6): Summer 6 1472: set_good_lordship clan_stafford 95 (Duke, 6 retainers), clan_york 26 (3 retainers). 13:11:19 "Affinities week: 0 indentures ended, 3 sealed, 3 of them by houses changing lords." (herbert Courtenay -> Stafford, courtenay York -> Stafford, hastings York -> Mowbray 53); 13:12:19 "0, 3, 3" (vernon Woodville -> Stafford, greystoke Courtenay -> Stafford, grey_of_ruthin Mowbray -> Stafford); 13:21:28 "0, 3, 3" (stanley, dynham, scrope_of_bolton -> Stafford).
      # evidence (run 6): Stafford 6 -> 8 -> 11 -> 14 houses; then 13:22:41 and 13:32:02 "0 indentures ended, 0 sealed" although Stafford stood at 91 and 90 against 45-52 for every other English lord: at 14 (Duke) he takes no more.
      # result (run 8): PASS (2026-11-29) with the 10-point margin - see Rule "Eighth run", "With a 10-point margin houses keep changing lords now and then"
      Given a lord with a poor name and a lord of the same realm with a clearly better one
      When the weeks pass
      Then at most 3 houses a week change to the better lord
      And a lord whose name falls below 25 loses his retainers

    Scenario: Nobody takes office from a lesser patron
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): day 0, 10 shires sampled (essex_hertford, gower, kent, west_riding, richmondshire, region_east_march, norfolk, region_clydesdale, shire_edinburgh, region_lancaster): 31 filled offices. Holder vs patron: fiennes (Baron) by grey_of_ruthin (Earl); grey_of_ruthin (Earl) by york (Duke); mowbray (Duke) by york (Duke); howard (Baron) by mowbray (Duke); burgh (Baron) by stanley (Baron); stanley <-> hastings (Barons); kennedy <-> hamilton (Barons); campbell (Earl), douglas_angus by stewart (King); 12 offices by lancaster (King). None outranks his patron.
      # evidence (run 3): the kings of Lancaster, York and Scotland hold no office (affinities.offices clan_lancaster/clan_york/clan_stewart). Later: beaumont (Baron) by de_vere (Earl).
      Given a new campaign after the muster
      When the offices are listed
      Then no holder outranks the patron who appointed him

    Scenario: The ledger's dates agree with the map's date label
      # result (run 3): PASS (2026-11-29)
      # evidence (run 3): the 14th service day deed "A week of service | +4 | Seen by Willoughby, Autumn 8, 1471." with the map label reading "Autumn 8, 1471" (r3_K_map_label_Autumn_8_1471_same_as_newest_deed.jpg).
      # evidence (run 3): offering at Harwood: deed "Winter 7, 1471", map label "Winter 7, 1471" (r3_K2_L_offering_made_map_label_Winter_7_1471.jpg).
      Given a deed is recorded
      When the newest deed row and the map's date label are read at the same moment
      Then they show the same date

  Rule: Fourth run, final smoke (2026-11-29)

    Scenario: The ledger can be consulted from a wait menu and stops the clock there
      # result (run 4): PASS (2026-11-29)
      # evidence (run 4): village_wait_menus (Rugby) and town_wait_menus (Coventry) both offer "Consult your ledger"; with the ledger open the clock stood still for 15 s real time (Spring 18 h12 -> h12; Spring 20 h22 -> h22), mode Stop; Close returned to the wait menu in UnstoppablePlay and waiting went on (r4_1b, r4_1c, r4_1e, r4_1f).
      # result (run 6): PASS (2026-11-29) - see "The open ledger stops the clock" (Lincoln at fast-forward resumes; York paused stays paused)
      Given the player is waiting in a town or a village
      When he chooses "Consult your ledger"
      Then the ledger opens and the clock stands still
      And closing it returns him to the wait menu, still waiting

    Scenario: A lady lord is spoken of as "she"
      # result (run 4): PASS (2026-11-29)
      # evidence (run 4): Anne Beauchamp -> "No. Not as things stand. (She leads no company in the field just now. Your favour with her: 0.)" (r4_2a); Thomas Parr Junior -> "(He leads no company in the field just now. Your favour with him: 0.)" (r4_2b).
      # evidence (run 4): the livery refusal of a male clan leader at 0 favour was read from the console, not the dialogue (no clan leader could be reached in a settlement; a pursuit of Charles MacAlister was abandoned): affinities.lord indenture clan_parr -> "REFUSED: Parr does not know you well enough yet. He wants favour of 20."
      Given a female lord who leads no company
      When the player asks to join her company
      Then her refusal says "she" and "her"
      And a male lord's refusal still says "he" and "him"

    Scenario: The weekly affinity rounds are logged at Info level
      # result (run 4): PASS (2026-11-29)
      # evidence (run 4): the deployed dev nlog config writes Info: "Affinities seeded/mustered" at 11:04:30 and the three "Affinities week:" lines (AffinityRound, OfficeRound, EstateRound) in each of 11 weekly rounds; quoted under "Three weeks pass ..." and "Houses change lords ...".
      # evidence (run 4): errors: 0 "| E |", 0 "| F |", 0 "Exception" lines in dadg.20261129.18.log (7173 lines, 11:02:58 -> 11:47:21, our process only); the 4894 "| W |" lines are all NavmeshDiagnostics "navmesh nudge reason=stuck".
      # result (run 6): PASS (2026-11-29) - the new fade line is written each week next to the other three
      # evidence (run 6): "Affinities week: {Faded} names for good lordship faded a step; they run from {Lowest} to {Highest}." in all 20 rounds of the run (GoodLordshipCampaignBehavior), always in the same second as the AffinityRound, OfficeRound and EstateRound lines.
      # evidence (run 6): errors: 0 "| E |", 0 "| F |", 0 "Exception" in dadg.20261129.22.log (PID 28744, 12:28:36 -> 13:05:30, 5807 lines) and dadg.log (PID 27436, 13:06:43 -> 13:37:37, 4169 lines). W lines are NavmeshDiagnostics and KeepBannerMeshAliveUntilTextureReadyPatch "Suppressed banner crash".
      # result (run 7): PASS (2026-11-29)
      # evidence (run 7): dadg.log (PID 2532, 13:50:20 -> 14:13, 5465 lines): 0 "| E |", 0 "| F |", 0 "Exception"; weekly lines still written (e.g. 14:10:48 AffinityRound "0 indentures ended, 1 sealed", OfficeRound "13 offices filled", EstateRound "6 manors"). rgl_log_2532.txt: no Exception / 0xC0000005 / Unhandled (2 hits are only the BetterExceptionWindow module name). No crash: six "creating hero from template" lines, including spc_wanderer_battania_4 at 13:59:45 (the template of the run 6 crash), all passed.
      # result (run 8): PASS (2026-11-29)
      # evidence (run 8): dadg.log (PID 2468, 14:23:30 -> 15:24:04, 8784 lines): 0 "| E |", 0 "| F |", 0 "Exception"; all 5477 "| W |" lines are NavmeshDiagnostics. The four weekly lines in every round (13 rounds, last 15:23:11). rgl_log_2468.txt: the only "Unhandled" is the deliberate crash of "The run 6 crash ..." (Eighth run); the other two hits are the BetterExceptionWindow module name.
      # result (run 9): PASS (2026-11-29)
      # evidence (run 9): dadg.20261129.26.log (PID 26028, 15:31:32 -> 15:56:26, 1621 lines; dadg.log was rotated by another process at 15:40:37): 0 "| E |", 0 "| F |", 0 "Exception", no warning other than NavmeshDiagnostics; weekly rounds 15:46:02 ("43 ... 37 to 71" / "0, 0, 0" / "6 offices" / "6 manors") and 15:54:13 ("53 ... 33 to 73" / "0 ended, 1 sealed, 1 of them by houses changing lords" / "0" / "6"). rgl_log_26028.txt: no Exception, 0xC0000005 or Unhandled (only the BetterExceptionWindow module name).
      Given a campaign running with the dev log config
      When each game week passes
      Then the log has one line each for indentures, offices and manors

    Scenario: A reigning king who loses his ducal title can be retained by his own duke
      # result (run 4): OBSERVED (2026-11-29) - probably unintended
      # evidence (run 4): log 11:31:28 "Title 'duchy_york' reassigned from 'clan_york' to 'clan_beaumont'"; the next affinity round (11:33:45) sealed 1 indenture: affinities.affinities clan_york -> "clan_york | degree Earl | lord clan_stafford | good lordship 50 | retainers clan_scrope_of_bolton, clan_percy, clan_woodville, clan_grey_of_ruthin, clan_stanley".
      # evidence (run 4): clan_york's leader is Edward IV (hero.get_hero dadg_lord_1_1: isKingdomLeader true, House of York). The king is rated an Earl and wears the livery of his own subject, the Duke of Stafford (Buckingham).
      # result (run 5): PASS for "rulers are kings and are never retained" under pressure (2026-11-29); the exact trigger (duchy_york reassigned) did not recur, so the title-loss path itself was not exercised
      # evidence (run 5): DLL Bannerlord.Affinities.dll 11:59:06; new DADGNewGame campaign, slot 1, PID 32036 (started 12:00:15, launched directly, no debugger). Kingdom leaders: Henry VI (Lancaster), Edward IV (York), James III Stewart (Scotland), John MacDonald (Isles). Day 0 (Spring 4): "clan_lancaster | degree King | lord - | ... 15 retainers", "clan_york | degree King | lord - | good lordship 50 | retainers clan_scrope_of_bolton", "clan_stewart | degree King | lord - | ... 12", "clan_macdonald_isles | degree King | lord - | ... 11"; clan_stafford "degree Duke | lord -".
      # evidence (run 5): pressure: set_good_lordship clan_stafford 95, the four rulers 26. Waited in Rugby's village_wait_menus at speed 4. Weekly lines 12:09:55 "0 indentures ended, 39 sealed, 3 of them by houses changing lords.", 12:10:32 "0, 3 sealed, 3 changing", 12:11:47 "0, 3 sealed, 3 changing". After each week all four rulers read "degree King | lord -"; no ruler appears as a retainer in the full listing. Stafford 1 -> 17 -> 18 houses and is itself "degree Duke | lord clan_york" (retained by its own king). Changers: wk1 bourchier, talbot (Lancaster -> de_la_pole), neville_of_raby (-> holland); wk2 scrope_of_bolton (York -> Stafford), neville_of_bergavenny (-> de_la_pole), basset (-> holland); wk3 west, parr (-> holland), paston (-> tudor).
      # evidence (run 5): rulers' retainers day 0 -> end (Summer 6): Lancaster 15 -> 7, York 1 -> 3 (stafford, woodville, mowbray), Stewart 12 -> 12, MacDonald 11 -> 11. affinities.offices clan_lancaster/clan_york/clan_stewart/clan_macdonald_isles -> "No offices ... held by a clan called ..." at day 0 and at the end. Log: 0 "| E |", 0 "| F |", 0 "Exception" (dadg.log 12:00:54 -> 12:11:56, our process only). Saves agent_affinities_r5_before_soak_20261129_1207, agent_affinities_r5_after_soak_20261129_1213. Screenshots r5_1, r5_2, r5_5.
      # evidence (run 5): grammar: Offices of Warwick and Leicester as a commoner: "Constable of Kenilworth Castle | ... It asks for an esquire or better.", Steward of Coventry and JP the same, "Sheriff of Warwick and Leicester | ... It asks for a knight or better." (console and ledger, r5_5_offices_esquire_knight_grammar.jpg).
      # result (run 6): PASS (2026-11-29), with the title-loss path exercised
      # evidence (run 6): duchy_york's seat is dadg_Fotheringhay_castle (config/titles.config.xml). campaign.capture_settlement dadg_Fotheringhay_castle clan_mowbray -> owner "John de Mowbray, Duke of Norfolk"; log 13:10:02 "Title 'duchy_york' reassigned from 'clan_york' to 'clan_mowbray'". affinities.affinities clan_york -> "clan_york | degree King | lord - | good lordship 44 | retainers clan_scrope_of_bolton, clan_hastings, clan_courtenay".
      # evidence (run 6): then set_good_lordship clan_stafford 95, clan_york 26 and three weekly rounds (13:11:19, 13:12:19, 13:21:28, each "3 sealed, 3 of them by houses changing lords"): clan_york read "degree King | lord -" after each (27, 28 ... 31 by Autumn 20), lost all three retainers to Stafford and Mowbray, never appeared in anyone's retainer list, and affinities.offices clan_york -> "No offices in a shire or held by a clan called 'clan_york'." every time.
      # evidence (run 6): the same held for Lancaster: Pontefract given to the player moved duchy_lancaster (13:34:32 "Title 'duchy_lancaster' reassigned from 'clan_lancaster' to 'player_faction'") and clan_lancaster still read "degree King | lord -" with its 19 retainers.
      Given the king of a realm whose house loses its ducal title
      When the weekly affinity round runs
      Then the king should not be retained by one of his own lords

    Scenario: Offices fall vacant when their patron loses the seat
      # result (run 4): OBSERVED (2026-11-29)
      # evidence (run 4): Norfolk day 0: Steward of Lynn and Bailiff of Castle Acre (howard by mowbray), Sheriff and JP of Norfolk (mowbray by york, sheriff's term "ends Spring 4, 1472"); by Winter 11 all four read "holder - | by -". Not traced to a cause (likely seats changing hands in the Lancaster-York war); the sheriff's term had not run out.
      Given offices held under a patron
      When the war moves the seats
      Then the offices may fall vacant

  Rule: Sixth run (2026-11-29)

    Scenario: The lords' names and affinities move by themselves, without a fixture
      # result (run 6): PASS (2026-11-29) - the names move every week and houses do still change hands after week 1, but rarely: in 13 rounds after week 1, houses changed lords in one (2 houses) and one new indenture was sealed in another
      # evidence (run 6): DLL Bannerlord.Affinities.dll 12:26:13; new DADGNewGame campaign (William of Hyde, commoner), slot 1, PID 28744 started 12:28:08, launched directly with the Standalone.WarSails.Audit module list, no debugger. 12:29:33 "Affinities seeded: 50 indentures sealed, 132 offices filled." / "Affinities mustered: 60 shires, 691 new manors, 688 new offices."
      # evidence (run 6): day 0 (Spring 4 1471) affinities.affinities: lancaster (good lordship 59) 15 houses, stewart (59) 12, macdonald_isles (59) 11, neville_of_middleham (59) 2, courtenay (59) 2; stafford, woodville, york, fitzalan, grey_of_ruthin, mowbray, percy, beaufort (all 56) 1 each. Scores are already 56/59 at day 0 (+3 per office granted to a retainer at the muster). Save agent_affinities_r6_day0_20261129_1230.
      # evidence (run 6): the first wait (Coventry) began late: the party sat in Coventry's town menu at fast-forward through Spring 4 -> 18, then waited until Summer 2 when "John Stafford, Earl of Wiltshire's Party" laid siege (encounter_interrupted_siege_preparations); the player left and travelled to Oxford (r6_1a). Rounds 1-6 fall in that stretch.
      # evidence (run 6): weeks 1-6: 12:35:47 "13 names ... faded a step; they run from 50 to 58." / "0 indentures ended, 34 sealed, 0 of them by houses changing lords." / "42 offices filled" / "6 manors"; 12:37:08 "21, 50-66" / "0, 0, 0" / "0 offices" / "6"; 12:42:17 "32, 41-65" / "0, 0, 0" / "0" / "6"; 12:42:55 "31, 42-64" / "0, 0, 0" / "0" / "6"; 12:43:33 "31, 43-63" / "0, 0, 0" / "0" / "6"; 12:44:11 "31, 44-62" / "0, 0, 0" / "0" / "6".
      # evidence (run 6): the soak: ONE continuous wait in Oxford's town_wait_menus at speed 4 (UnstoppableFastForward, checked each poll, no popup), Autumn 5 1471 -> Spring 19 1472, 8 rounds: 12:44:49 "41, 44-61" / "0, 0, 0" / "0 offices" / "6"; 12:46:21 "40, 45-60" / "0, 0, 0" / "0" / "6"; 12:48:41 "58, 44-59" / "0, 0, 0" / "14" / "6"; 12:51:01 "61, 43-65" / "0 ended, 2 sealed, 2 of them by houses changing lords" / "7" / "6"; 12:53:22 "51, 42-66" / "0, 0, 0" / "2" / "6"; 12:55:44 "58, 43-65" / "0, 0, 0" / "20" / "6"; 12:58:04 "50, 39-73" / "0, 0, 0" / "1" / "6"; 13:00:28 "53, 40-72" / "0 ended, 1 sealed, 0 changing" / "5" / "6".
      # evidence (run 6): soak start (Autumn 5) -> end (Spring 19 1472): lancaster 17 -> 19 houses, good lordship 62 -> 72 (gained beauchamp from Beaufort and lovell from Fitzalan in the 12:51:01 round); beaufort 1 -> 0; fitzalan 4 -> 3, 56 -> 49, and itself sealed to Holland (Duke, 56) in the 13:00:28 round; macdonald_isles 15 -> 15 (62 -> 66); stewart 12 (53); courtenay 9 (62 -> 50); stafford 6 (59 -> 54); york 3 (45 -> 47); mowbray 3 (50). Save agent_affinities_r6_after_soak_20261129_1301, r6_1b.
      # evidence (run 6): day 0 -> end of soak: lancaster 15 -> 19, macdonald_isles 11 -> 15, courtenay 2 -> 9, stafford 1 -> 6, fitzalan 1 -> 3, york 1 -> 3, mowbray 1 -> 3, grey_of_ruthin 1 -> 2, beaufort 1 -> 0, and ten new one-house affinities (holland, beauchamp, ross, calder, maxwell, lindsay, ruthven, sinclair, douglas_lochleven ...). Most of it happened in round 1 (34 sealed).
      # evidence (run 6): no lord who gained houses ended above his degree's limit: lancaster and macdonald_isles (King, 24) 19 and 15, courtenay (Earl, 9) exactly 9, stafford (Duke, 14) 6, holland (Duke) 1, york (King) 3.
      Given a new campaign left to run with the player waiting in a town
      When eight weeks pass
      # result (run 8): PASS (2026-11-29) with the 10-point margin, same day-0 save: 8 houses changed lords in 3 of 11 rounds after week 1 (run 6: 2 in 1 of 13); see Rule "Eighth run"
      Then the lords' names for good lordship spread and fade back each week
      And now and then a house changes lords or a new indenture is sealed
      And no lord gathers more houses than his degree allows

    Scenario: A lord's name for good lordship rises and falls with what happens to his house
      # result (run 6): PASS (2026-11-29) for capture, towns and castles and the weekly fade; the village case could not be made to happen
      # evidence (run 6): head taken: clan_holland 56 (Duke, lord clan_lancaster); campaign.capture_lord clan_holland clan_york -> "Captured dadg_lord_17_1 (Henry Holland, Duke of Exeter) ... IsPrisoner=True."; hero.get_hero: isClanLeader true, isPrisoner true, state Prisoner; clan_holland -> good lordship 51 (-5).
      # evidence (run 6): member taken: clan_stafford 54; campaign.capture_lord clan_stafford clan_lancaster took dadg_lord_15_1 (John Stafford, Earl of Wiltshire): hero.get_hero isClanLeader false, isPrisoner true; clan_stafford still 54.
      # evidence (run 6): town: campaign.capture_settlement Sheffield_town clan_mowbray -> owner "John de Mowbray, Duke of Norfolk" (settlement.get_settlement), log "Title 'county_hallamshire' reassigned from 'clan_talbot' to 'clan_mowbray'"; clan_mowbray 50 -> 54, clan_talbot 46 -> 42.
      # evidence (run 6): castles: dadg_Fotheringhay_castle clan_york -> clan_mowbray: york 48 -> 44, mowbray 50 -> 54; dadg_Pontefract_castle clan_lancaster -> player_faction: lancaster 61 -> 57.
      # evidence (run 6): village: campaign.capture_settlement village_Chesterfield clan_talbot answered "'village_Chesterfield' is now owned by clan_talbot." but settlement.get_settlement still showed owner Mowbray (a village follows its bound town); talbot 42 and mowbray 54 unchanged. So "no change" was seen, but a village never really changed hands.
      # evidence (run 6): fade: those cheats were lost to the crash; on the reloaded after-soak save one round passed (13:09:21) with no fixture: holland 56 -> 55, stafford 54 -> 53, stewart 53 -> 52, macdonald_isles 66 -> 65 (above 50: -1); york 47 -> 48, fitzalan 49 -> 50, woodville 48 -> 49, talbot 46 -> 47, ross/maxwell/lindsay/ruthven 46 -> 47, sinclair/douglas_lochleven 47 -> 48 (below 50: +1); mowbray, courtenay, percy, beauchamp, neville_of_middleham, calder 50 -> 50. Two moved by more, from events of that week: lancaster 72 -> 66, grey_of_ruthin 50 -> 46. clan_york later faded 26 -> 27 -> 28 -> 31 over five rounds.
      # result (run 8): PASS (2026-11-29) for the village case
      # evidence (run 8): Summer 1 1472, paused. Sheffield_town and its villages Chesterfield, Huddersfield, Worksop owned by Talbot; talbot 50, mowbray 46. campaign.capture_settlement Sheffield_town clan_mowbray -> town and all three villages owner Mowbray (settlement.get_settlement); log 15:18:16 "Title 'county_hallamshire' reassigned from 'clan_talbot' to 'clan_mowbray'"; talbot 46, mowbray 50: exactly -4 / +4, once.
      # evidence (run 8): campaign.capture_settlement village_Chesterfield clan_talbot -> "'village_Chesterfield' is now owned by clan_talbot." but the owner stays Mowbray (it follows Sheffield); talbot 46, mowbray 50 unchanged. The log has a Debug line 15:19:00 "No title found for settlement 'village_Chesterfield'", so DADG's title handler was called for the village, but Affinities moved nothing.
      Given a lord whose name for good lordship is known
      When the head of his house is taken, or he wins or loses a town or a castle, or a week passes
      Then his name falls by 5, rises or falls by 4, or fades one step towards 50
      And the capture of a lesser member of his house changes nothing

    Scenario: A lord takes no more houses than his degree allows
      # result (run 6): PASS (2026-11-29) for Duke (14) and Earl (9); King, Baron and Knight limits were not reached
      # evidence (run 6): Stafford (Duke) at good lordship 95 drew 3 houses a week: 6 -> 8 -> 11 -> 14, then two rounds in a row (13:22:41, 13:32:02) "0 indentures ended, 0 sealed" while it stood at 91 and 90 and other English lords at 45-52. affinities.page Affinity: "Stafford | 14 houses | Good lordship 90 of 100 ... 23 houses with their retainers' men."
      # evidence (run 6): Courtenay (Earl) went from 2 seeded houses to exactly 9 in round 1 and no further while at 62.
      # evidence (run 6): observation: after the player was given Pontefract (and duchy_lancaster) by cheat, Standing read "Degree | Commoner" but "Retinue | +30 men | Added to your party's limit: 30 by your degree" (it was "+0 men" before). The degree label and the retinue bonus disagree for a commoner holding a ducal title.
      # result (run 7): the run 6 mismatch is FIXED - see Rule "Seventh run", "The degree follows a title or renown at once"
      Given a lord with a far better name than his neighbours
      When houses keep seeking him out
      Then he takes no more than his degree allows: King 24, Duke 14, Earl 9, Baron 5, Knight 2

    Scenario: The ruling house stays a King after losing its highest title
      # result (run 6): PASS (2026-11-29)
      # evidence (run 6): see "A reigning king who loses his ducal title ...": duchy_york moved to clan_mowbray (13:10:02) and clan_york stayed "degree King | lord -" through three rounds against a Stafford at 95, lost its own retainers and held no office; duchy_lancaster moved to the player (13:34:32) and clan_lancaster stayed "degree King | lord -".
      # evidence (run 6): saves agent_affinities_r6_before_ruler_20261129_1311 (before the rounds, after the title moved), agent_affinities_r6_after_ruler_20261129_1313; r6_3_affinity_page_after_ruler_test_summer20.jpg.
      Given the house that rules a realm
      When the seat of its highest title is taken by another house
      Then it is still rated King
      And no lord of its realm can retain it or grant it an office

  Rule: Seventh run (2026-11-29)

    Scenario: The degree follows a title or renown at once
      # result (run 7): PASS (2026-11-29)
      # evidence (run 7): DLL Bannerlord.Affinities.dll 13:47:04, PID 2532. Loaded agent_affinities_r6_after_soak_20261129_1301 through Escape > Load and kept the game paused (Spring 19 1472 h1). Before: Standing "Degree | Commoner", "Retinue | +0 men ... 0 by your degree"; status "William, commoner, no lord's man".
      # evidence (run 7): title: campaign.capture_settlement dadg_Pontefract_castle player_faction -> settlement.get_settlement owner William (Hyde); log 13:53:23 "Title 'duchy_lancaster' reassigned from 'clan_lancaster' to 'player_faction'"; clock still h1, paused.
      # evidence (run 7): first read at once: status "William, baron, no lord's man"; Standing "Degree | Baron | You sit among the peers of the realm.", "Renown | 20 | Your name as it stands in the realm." (no Buy arms), "Retinue | +30 men ... 30 by your degree"; one message "You have risen from commoner to baron." (r7_A4_first_read_one_risen_to_baron_message.jpg). Second read: same rows, no second message (r7_A4_second_read_no_second_message.jpg). The only map notification was vanilla's settlement owner change.
      # evidence (run 7): through the screen: reloaded, Pontefract taken again, the ledger's Standing page reads Baron, "You sit among the peers of the realm.", +30 by your degree, with the one "risen" message (r7_A5_ledger_standing_baron_after_title_paused.jpg).
      # evidence (run 7): renown: reloaded (Commoner, renown 20, several reads all Commoner). campaign.add_renown_to_clan (no argument = +100) -> Renown 120, still Commoner with Buy arms (below 150 stays Commoner). campaign.add_renown_to_clan 50 -> read at once, paused: "Degree | Gentleman | Next: esquire ...", "Renown | 170 | Your name as it stands in the realm." (no Buy arms), "Retinue | +5 men"; status "William, gentleman, no lord's man". No "risen" message was seen for the renown step (only checked in a screenshot about 20 s later).
      # result (run 8): PASS (2026-11-29) for the renown proclamation
      # evidence (run 8): same campaign (no reload: Escape > Load needs a key press and the game window could not be brought to the front), paused, Summer 1 1472; Standing "Commoner", "Renown | 20 | ... <Buy arms (5000)>", "Retinue | +0 men". campaign.add_renown_to_clan 150 -> screenshot at once shows only vanilla's "William's Party has gained 150 renown. Hyde's new renown is 170." (r8_D1). affinities.page Standing at once: "Degree | Gentleman | Next: esquire ...", "Renown | 170 | Your name as it stands in the realm.", "Retinue | +5 men"; screenshot right after: one line "You have risen from commoner to gentleman." (r8_D2). Second read: same rows, no second message (r8_D3).
      Given the player is a commoner with no title, renown 20 and the game paused
      When he is given a castle that carries a ducal title
      Then the ledger reads Baron at once with "You sit among the peers of the realm." and 30 by his degree
      And one proclamation is made, and a second read makes no other
      When instead his renown goes above 150 without a title
      Then he reads Gentleman at once and is not offered to buy arms
      And below 150 without a title he stays a Commoner

  Rule: Eighth run (2026-11-29)

    Scenario: With a 10-point margin houses keep changing lords now and then
      # result (run 8): PASS (2026-11-29) - 8 houses changed lords in 3 of the 11 rounds after week 1 (run 6 with the 15-point margin: 2 houses in 1 of 13 rounds), plus 2 new indentures; all limits held
      # evidence (run 8): DLLs Bannerlord.Affinities 14:21:48, Domain 14:21:44, PID 2468 (started 14:23:10, direct exe, Standalone.WarSails.Audit modules, no debugger). Loaded agent_affinities_r6_day0_20261129_1230 via Saved Games, travelled to Oxford and waited in town_wait_menus at speed 4 (UnstoppableFastForward) without a break from Spring 5 1471 to Spring 4 1472 (12 rounds). No cheat or fixture during the soak.
      # evidence (run 8): weekly lines (faded, range | ended, sealed, changing | offices | manors): W1 14:27:21 43, 44-58 | 0, 34, 0 | 44 | 6; W2 14:28:00 61, 43-66 | 0, 3, 3 | 0 | 6; W3 14:28:42 64, 42-65 | 0, 4, 3 | 5 | 6; W4 14:30:32 67, 38-64 | 0, 0, 0 | 6 | 6; W5 14:32:53 68, 39-68 | 0, 0, 0 | 9 | 6; W6 14:35:14 60, 40-65 | 0, 1, 0 | 3 | 6; W7 14:37:34 52, 36-68 | 0, 2, 2 | 6 | 6; W8 14:39:54 53, 37-67 | 0, 0, 0 | 0 | 6; W9 14:42:14 52, 38-66 | 0, 0, 0 | 0 | 6; W10 14:44:35 44, 34-65 | 0, 0, 0 | 0 | 6; W11 14:46:55 44, 35-64 | 0, 0, 0 | 4 | 6; W12 14:49:16 43, 36-65 | 0, 0, 0 | 19 | 6.
      # evidence (run 8): changes (old lord's score after the previous round -> read after this round; new lord the same): W2 beauchamp beaufort (55 -> 54) -> lancaster (67 -> 66); vernon woodville (55 -> 50) -> stafford (64 -> 63); scrope_of_bolton york (50 -> 47) -> stafford (64 -> 63). W3 howard, grey_of_ruthin, stanley mowbray (54 -> 50) -> stafford (63 -> 62). W7 sutton neville_of_middleham (50 -> 53) -> stafford (59 -> 64); macphee cameron (47 -> 48) -> macdonald_isles (65 -> 64), cameron's own lord. Every gap was 10 or more when it moved.
      # evidence (run 8): new indentures (no lord before): W3 fitzalan -> stafford; W6 stafford (59) -> lancaster (69). Most of round 1 (34 sealed) is the seeding of new affinities, as in run 6.
      # evidence (run 8): no house went back to its old lord. End of soak: lancaster (King, 24) 20 houses, macdonald_isles (King) 16, stafford (Duke, 14) 14 - it reached its limit in W7 and took no more although it stood 15-20 above the others - stewart 12, courtenay (Earl, 9) 9. Rulers: clan_york "degree King | lord - | 47", lancaster, stewart, macdonald_isles never appear as anyone's retainer. player_faction "degree Commoner | lord -" never moved. Natural title changes during the soak: duchy_york clan_york -> clan_willoughby (14:27:51), barony_urquhart macdonald_isles -> erskine (14:28:23) and others.
      # evidence (run 8): save agent_affinities_r8_after_soak_20261129_1450 (Spring 4 1472), r8_A_after_12_weeks_oxford_wait_spring4_1472.jpg.
      Given a new campaign left to run with the player waiting in a town
      When twelve weeks pass with a 10-point margin
      Then houses change to a lord at least 10 points better in some weeks after the first
      And no house goes straight back, no lord passes his degree's limit, no ruler is retained and the player's house is never moved

    Scenario: What stops the bare map when the ledger is never opened
      # result (run 8): every stop seen had a hostile party behind it; none with no hostile near, no menu, no incident, no popup and no notification inspected
      # evidence (run 8): 762.5,287.4 near Rugby, attackable ON, party holding, speed 2. Stop 1 (Spring 12 h1): conversation "bandit_start_defender" with looters_2450 (18) at 0.5, which had engaged us (r8_C_stop1). Paid -> conversation over -> mode Stop (PlayerEncounter.Finish).
      # evidence (run 8): Stop 2 (Spring 13 h12): looters_2450 engaged again ("bandit_start_defender", 0.5; r8_C_stop2); paid 2000 (add_gold 5000 as a fixture) -> Stop again on finish.
      # evidence (run 8): Stop 3 (Spring 15 h11): Stop with NO conversation, no menu, game_state campaign_map, only the usual map layers, 0 map notifications; looters_2554 (16) had closed from 16 to 8.8 in 3 game hours and engaged 3 game hours later (Stop 4, Spring 15 h14, "bandit_start_defender" at 0.5). r8_C_stop3_no_ui_looters_closing_8_8.jpg shows the map "PAUSED" with no popup. Its trigger is the hostile party closing in: the stop is the GABS bridge's own pursuit auto-pause (Bannerlord.GABS CheckForPursuers, event "campaign/party_pursuing_player"), not a vanilla call.
      # evidence (run 8): oddity before Stop 1: 15:03-15:05 GABS reported StoppableFastForward then UnstoppableFastForward (isPaused false) while the hour stayed at Spring 11 h22 and the screen read "PAUSED" (r8_C_map_paused_while_gabs_says_fastforward.jpg); looters_2450 was at 8.6. Setting speed 1 made time run, and the encounter came within 3 game hours.
      # evidence (run 8): control, same spot, attackable OFF, speed 2: 3 runs of 20 s, all UnstoppableFastForward with time running (Spring 15 h18 -> 17 h11 -> 19 h9 -> 21 h4) while looters_2450 (8.7-9.8), looters_2554 (17.7) and deserters_2664 (16.8) were near. No stop.
      # evidence (run 8): GABS games_get_attention -> supported false; bannerlord.ui.get_inquiry fails with MissingMethodException Incident.GetOptionHint (GABS built against another game version), so a pending inquiry cannot be read through GABS.
      # result (run 9): the no-UI stop seen again; the bridge's "campaign/party_pursuing_player" event could not be observed, because no GABS tool exposes bridge events
      # evidence (run 9): PID 26028, Bannerlord.Affinities.dll 14:21:48 (rgl_log_26028 "Loading assembly ..." 15:31:28), loaded agent_affinities_r8_after_soak_20261129_1450. Attackable 1, speed 2, moving from 762.5,287.4 towards 757,366: 25 s later (15:50:11) mode Stop, Spring 17 1472 h22, the party had barely moved (762.4,288), looters_2409 (17) at 7.5 and looters_2649 (18) at 8.8, no conversation, no menu, 0 map notifications, screen "PAUSED" with no popup (r9_B_pursuit_stop_no_ui_looters_7_5.jpg).
      # evidence (run 9): tools searched: games_tool_names "event", "attention", "subscribe", "pursu" -> none; "history" -> bannerlord.history.get_recent_events / get_events_by_type, which return vanilla log entries (newest TakePrisonerLogEntry), not bridge events; games_get_attention -> supported false. rgl_log_26028 has no "pursu" or "chasing" line. The run 8 A/B (attackable on: stops; attackable off: none in 3 x 20 s) stands.
      # result (run 16): PASS (2026-11-29) - observed through a subscribed bridge connection: campaign/party_pursuing_player (looters_3066, distance 6.22, canOutrun false) at 20:10:34 with the clock going from UnstoppableFastForward to Stop at the same moment, then campaign/party_stopped_pursuing (reason PatrolAroundPoint) at 20:11:23; see Rule: Sixteenth run
      # result (run 15): the no-UI stop seen again (18:48:51, looters_2770 at 4.2), but the event still cannot be read: GABS mirrors only the resource gab://bannerlord2/state, and the game advertises only the event channels system/status and system/log, although the bridge DLL contains campaign/party_pursuing_player and campaign/party_stopped_pursuing; see Rule: Fifteenth run
      Given the player holds still on the bare map at fast-forward, attackable, with bandits about
      When the map stops by itself
      Then a hostile party is engaging or closing in on the player
      And with the player made unattackable the map does not stop

    Scenario: The run 6 crash is a leaderless party left in an army by the capture cheat
      # result (run 8): CONFIRMED (2026-11-29) - capturing an army member by cheat reproduced the run 6 native crash with a byte-identical stack
      # evidence (run 8): run 6 used campaign.capture_lord clan_stafford clan_lancaster at 13:02:32 (took dadg_lord_15_1 John Stafford, Earl of Wiltshire, who had led the siege of Coventry) and campaign.capture_lord clan_holland clan_york at 13:03:27 (Henry Holland, Duke of Exeter); army membership was not checked then; the crash came at 13:05:30.
      # evidence (run 8): save agent_affinities_r8_before_crash_test_20261129_1519 (Summer 1 1472). Control: Thomas Stanley the Second (army null, in Skipton Castle) captured by campaign.capture_lord clan_stanley clan_lancaster; his party stayed with leader null, army null; 3 game days at speed 2 (Summer 1 h3 -> Summer 4 h4): no crash.
      # evidence (run 8): army member: Henry VI's Army (leader dadg_lord_2_1_party_1, members incl. Talbot, Paston, de la Pole, Neville of Raby, Fitzhugh, Warwick). campaign.capture_lord clan_talbot clan_york took Elizabeth Butler first (the cheat picks the hero), then dadg_lord_19_1 John Talbot, Earl of Shrewsbury. Without time passing his party dadg_lord_19_1_party_1 still existed, still in "Henry VI, The Lancastrian King's Army", leader null, EscortParty to Henry VI's party.
      # evidence (run 8): speed 2 from Summer 4 h4: native crash at 15:24:05 (Summer 6 h22, ~66 game hours later, not within an hour): rgl_log_errors_2468 "Unhandled Exception Code 0xC0000005"; last log lines "Before Daily Tick: Summer 6, 1472", "Release Sound Event"; dadg.log has nothing unusual (last lines the 15:23:11 weekly round).
      # evidence (run 8): stack tokens, identical to rgl_log_errors_28744 in token and IL offset, 19 managed frames (13 in TaleWorlds.CampaignSystem): 100663331:0 (DotNet.AutoGenerated) 100669505:24 100669504:12 100669132:0 100669135:52 100669134:9 100663740:0 100663742:138 100664325:23 100664327:27 100665466:72 100664037:68 100677404:140 100677402:77 (CampaignSystem) 100665379:47 100665233:25 100665276:76 (Core) 100674230:477 (MountAndBlade) 100663475:51 (DotNet).
      Given a lord who is a member of an army
      When the capture cheat takes him and leaves his party in the army without a leader
      Then the game dies natively in the army's hourly tick with the run 6 stack
      And a lord outside any army can be captured the same way without a crash

  Rule: Thirteenth run (2026-11-29) - from the worktree

    Scenario: The game runs Affinities from the worktree module DellarteDellaGuerra.Core.Affinities
      # result (run 13): BLOCKED (2026-11-29) - the game loaded every DADG assembly from the worktree module, then died during the XML load before the main menu, while the machine was almost out of memory; B to E were not run
      # evidence (run 13): before launch: no Bannerlord.exe running, port 4826 free, ~/.gabs/bannerlord2/bridge.json port 4826 and token matching Standalone.WarSails.Slot2, games_list shows bannerlord2. The junction Modules\DellarteDellaGuerra.Core.Affinities points to D:\Bannerlord\worktrees\affinities. Worktree DLLs: Bannerlord.Affinities.dll 17:16:51, API 17:16:52, Domain 16:59:19, DellarteDellaGuerra.Integration.dll 17:17:14.
      # evidence (run 13): A (partial): direct exe, slot-2 environment, module list with DellarteDellaGuerra.Core.Affinities; pid 33336 started 17:20:14. rgl_log_33336 loaded DellarteDellaGuerra.Integration, Bannerlord.Cannons, Bannerlord.PrivateWars, Bannerlord.Affinities, PocColor.Integration and Bannerlord.ExpandedTemplate.Integration from ..\..\Modules\DellarteDellaGuerra.Core.Affinities\bin\Win64_Shipping_Client\ (17:21:18-17:21:24), and nothing from ..\..\Modules\DellarteDellaGuerra.Core\bin. No module-dependency warning appears in the rgl or ButterLib logs, even though the content module declares DependedModule DellarteDellaGuerra.Core. The many "Unable to find item to add dependency" lines are the usual item lines.
      # evidence (run 13): crash: 17:22:48.373 "Unhandled Exception Code 0xE0434352" (a managed exception), right after "opening ..\..\Modules\DellarteDellaGuerra/ModuleData/Animations/dadg_action_sets.xml". The managed tokens run through TaleWorlds.ObjectSystem (100663387:253, 100663389:54, 100663390:71), System.Xml 100674463:21 and System.Data.SqlXml 100663347:102 (XSLT), called from TaleWorlds.MountAndBlade 100674279:0. Then "Dump generation canceled by the user" at 17:22:50 (AssertAutoIgnore), process gone. WER APPCRASH 17:22:58, KERNELBASE e0434352. The main menu never came up and GABP never listened on 4826. The worktree log D:\Bannerlord\worktrees\affinities\log\dadg.log was never created, and no ButterLib crash report was written.
      # evidence (run 13): likely cause, not proven: at the time two TaleWorlds.MountAndBlade.Launcher processes held 7.7 GB (35256) and 7.5 GB (33696, a second one that appeared during this run, not started by this agent). Free physical memory was 2.5 GB of 31.9 and free commit 5.5 GB. Two dotnet.exe processes died of System.OutOfMemoryException at 17:22:52 and 17:24:00 (.NET Runtime event log), within seconds of the game's crash. The same module list with module id DellarteDellaGuerra.Core loaded past this point in run 12 (pid 35392). The exception message was not captured (no debugger by brief), so OutOfMemoryException inside the XSLT load is the reading, not a fact.
      # evidence (run 13): not run: B (save agent_affinities_r8_after_soak_20261129_1450 under the new module id, affinities.status/page, ledger look and close), C (one week, four "Affinities week:" lines in the worktree log), D (affinities.key O / Escape with the new pre-read press), E (save agent_affinities_r13_worktree_*). No relaunch was tried while the user's two editor instances held most of the memory. No r13 screenshots exist.
      # result (run 13, third attempt): BLOCKED (2026-11-29) before launch - C:\Users\Joe\.gabs\bannerlord2\ is empty: bridge.json (port 4826, token b3b957b5...) and runtime.json are gone, and the brief forbids recreating it; GABS reports bannerlord2 stopped. Memory was fine: 11.9 GB free physical, 26.3 GB free commit; no Bannerlord.exe or editor launcher running; port 4826 free. The game was not launched.
      # evidence (run 13, second attempt): pid 26700 launched 17:33:26 with 13.1 GB free physical and 25.3 GB free commit; rgl_log_26700 ends at 17:34:06 with no exception (the run was cut off when the agent session restarted, not by a crash).
      # result (run 13, fourth attempt): A PASS, B PASS, C PASS (with a log-location defect), D FAIL, E PASS (2026-11-29)
      # evidence (run 13, fourth attempt): before launch 11.7 GB free physical and 26.1 GB free commit, no game or editor running, port 4826 free, ~/.gabs/bannerlord2/bridge.json port 4826 / game id bannerlord2 / token equal to the Slot2 profile (recreated by the coordinator; still present at the end). pid 14284 started 17:47:43, direct exe, slot-2 environment, DellarteDellaGuerra.Core.Affinities module list. GABS driven by the direct client gabs.py (game id bannerlord2).
      # evidence (run 13, fourth attempt): A: rgl_log_14284 loaded DellarteDellaGuerra.Integration, Bannerlord.Cannons, Bannerlord.PrivateWars, Bannerlord.Affinities, PocColor.Integration and Bannerlord.ExpandedTemplate.Integration from ..\..\Modules\DellarteDellaGuerra.Core.Affinities\bin\Win64_Shipping_Client\ (17:49:12-17:49:13), nothing from DellarteDellaGuerra.Core\bin, no unhandled exception. The main menu came up at about 17:50 with Saved Games, Continue Campaign and "Start Dell'arte della Guerra" (r13_A_main_menu_from_worktree.jpg). No module-dependency warning in the rgl log. With memory free, the load passed the point where the first attempt died, so that crash was memory, not the module alias.
      # evidence (run 13, fourth attempt): B: loading agent_affinities_r8_after_soak_20261129_1450 showed "Module Mismatch" - "These modules have been removed from the game: - DellarteDellaGuerra.Core. These modules are new in the game: - DellarteDellaGuerra.Core.Affinities. Do you want to load the saved game with different modules?" (r13_B_module_mismatch_prompt.jpg). The first answer_inquiry used a wrong argument and cancelled; Load again, then Yes: campaign map, Spring 4 1472, Oxford town_wait_menus. affinities.status: "William, commoner, no lord's man / Pages: Standing, Service, Estates, Offices, Affinity, Shires". affinities.page Standing: Degree Commoner, Renown 20 <Buy arms (5000)>, Manor rents 0 a year, Retinue +0 men, Recent deeds "Nothing yet". affinities.open_ledger: LedgerScreen, navy and gold, six page buttons plus Buy arms and Close (r13_B_ledger_navy_gold_six_pages.jpg). ExecuteClose: map with the town wait menu back (2 options).
      # evidence (run 13, fourth attempt): C: speed 4 (UnstoppableFastForward) in the Oxford wait from Spring 4 h22 at 17:54:12; at 17:55:05 the four lines "Affinities week: 42 names for good lordship faded a step; they run from 37 to 71." / "0 indentures ended, 0 sealed, 0 of them by houses changing lords." / "5 offices filled by their patrons." / "6 manors bought by lords."; 0 E/F lines. DEFECT: they were not in the worktree log. config\nlog.config in the worktree has fileName="${basedir}/../../Modules/DellarteDellaGuerra.Core/log/dadg.log", so the worktree game writes into the main checkout's log. D:\Bannerlord\worktrees\affinities\log\ was never created. A second Bannerlord.exe (pid 30456, started 17:53:08, not this agent's) shares the same file: it rotated it at 17:57, and the four lines are now in Modules\DellarteDellaGuerra.Core\log\dadg.20261129.34.log.
      # evidence (run 13, fourth attempt): D: affinities.key Escape with the ledger open (town wait, paused) answered "Queued Escape: it is pressed on the next frame."; 3 s later still LedgerScreen. On the bare map (attackable 0, food 40, Hold, speed 1 = UnstoppablePlay, Spring 13 h16) affinities.key O answered "Queued O: ..."; 3 s later NavalMapScreen, UnstoppablePlay, blockers clear (r13_D_map_after_key_O_no_ledger.jpg). Neither key works with the press made right before the read. The run 12 reading holds: no released edge while the window is unfocused (rgl focus False since 17:58:30; Discord in front at 17:59). The game was never in front, so no real SendInput cycle was run.
      # evidence (run 13, fourth attempt): E: core.save_game agent_affinities_r13_worktree_20261129_1759 -> Game Saves\agent_affinities_r13_worktree_20261129_1759.sav, 6420271 bytes, 17:59:22. rgl_log_14284 errors after 17:52 are all load-time schema messages ('battle'/'siege'/'pool' attribute not declared, oar_count 0, MBPartyTemplates). Game pid 14284 closed after checking pid, path and start time; pid 30456 left running.
      Given the worktree module DellarteDellaGuerra.Core.Affinities is linked into the game
      When the game starts with it in place of DellarteDellaGuerra.Core on slot 2
      Then every DADG assembly loads from the worktree's bin folder
      And the game reaches the main menu and runs a saved campaign

  Rule: Fourteenth run (2026-11-29) - real keys from the worktree

    Scenario: The O key opens the ledger and the Escape key closes it, with the clock coming back
      # result (run 14): Part 1 PASS, Part 2 PASS (2026-11-29)
      # evidence (run 14): worktree build Bannerlord.Affinities.dll 18:03:32 (affinities.key removed); config\nlog.config line 7 -> .../Modules/DellarteDellaGuerra.Core.Affinities/log/dadg.log. Free commit was 9.3 GB at 18:12 (launch held), 13.1 GB at 18:13; game pid 4228 started 18:13:52, direct exe, slot 2 (bannerlord2), DellarteDellaGuerra.Core.Affinities module list, no debugger; GABS through gabs.py.
      # evidence (run 14): Part 1: D:\Bannerlord\worktrees\affinities\log\dadg.log created at 18:16:40 with this game's lines (958 lines by the end); the main checkout's Modules\DellarteDellaGuerra.Core\log\dadg.log stayed at 17:57:32 with 0 lines from 18:13 on. Loaded agent_affinities_r13_worktree_20261129_1759 via Saved Games (no module-mismatch prompt now that the save is under the alias): Spring 14 1472 h7, bare map at 758.32,222.8, attackable 0, food 40, Hold, held at speed 0 while waiting.
      # evidence (run 14): Part 2 waiting: idle/foreground polled every ~45 s from 18:22 (user active: idle 0-37 s, claude / explorer in front, so no SetForegroundWindow call was ever made). At 18:32:06 the game window was in front by itself (idle 37 s). Every key went through the guarded sender (foreground pid == 4228 checked before each key), SendInput by scan code (O 0x18, Escape 0x01); no focus call, no hack.
      # evidence (run 14): cycle 1 (speed 1, holding): before UnstoppablePlay Spring 14 h9; O 18:32:44 -> LedgerScreen, Stop, h10; +10 s Stop h10; Escape 18:33:07 -> NavalMapScreen, UnstoppablePlay, h13, blockers []; +5 s UnstoppablePlay h19; +15 s UnstoppablePlay Spring 15 h1 (r14_c1_ledger_open_by_O_key.jpg, r14_c1_map_after_escape_close.jpg: map, no escape menu).
      # evidence (run 14): cycle 2 (speed 1, holding): O 18:34:26 -> LedgerScreen Stop Spring 15 h10, +10 s h10; Escape 18:34:47 -> NavalMapScreen UnstoppablePlay h12, +5 s h18, +15 s Spring 16 h0, blockers [].
      # evidence (run 14): cycle 3 (speed 1, holding): O 18:35:49 -> LedgerScreen Stop Spring 16 h5, +10 s h5; Escape 18:36:10 -> NavalMapScreen UnstoppablePlay h7, +5 s h12, +15 s h18, blockers [].
      # evidence (run 14): cycle 4 (moving to 800,270, StoppablePlay): O 18:37:49 -> LedgerScreen Stop Spring 17 h10, +10 s h10; Escape 18:38:13 -> NavalMapScreen StoppablePlay h12, +5 s h16, +15 s h21, party still moving (r14_c4move_ledger_open_by_O_key.jpg, r14_c4move_map_after_escape_close.jpg).
      # evidence (run 14): cycle 5 (speed 2, stopped in place, UnstoppableFastForward): O 18:40:13 -> LedgerScreen Stop Spring 19 h7, +10 s h7; Escape 18:40:34 -> NavalMapScreen UnstoppableFastForward h15, +5 s Spring 20 h8, +15 s Spring 21 h6, blockers [].
      # evidence (run 14): the reading time per GABS poll is several seconds, so "right after" readings are about 1 s after the key and the +5/+15 s readings land later than nominal; every reading after an Escape showed the map on top and no blocker (no escape menu). Worktree dadg.log 0 E/F lines (404 W); rgl_log_4228 no unhandled exception and no errors after 18:23. Game pid 4228 closed after checking pid, path and start time; the user's game pid 30456 was no longer running at that point (not touched by this run).
      Given the game window is in front and the campaign runs at speed 1, moving, or speed 2
      When the player presses O on the bare map
      Then the ledger opens and the clock stops
      When the player presses Escape
      Then the ledger closes, no escape menu opens, and the clock runs again at the same speed

  Rule: Fifteenth run (2026-11-29) - settlement menus and the pursuit event

    Scenario: The Escape key closes a ledger opened from a settlement menu, and the pursuit stop is visible as an event
      # result (run 15): A BLOCKED, B BLOCKED (event not exposed), C PASS (2026-11-29)
      # evidence (run 15): worktree build Bannerlord.Affinities.dll 18:03:32, config\nlog.config -> DellarteDellaGuerra.Core.Affinities\log\dadg.log. 14.5 GB free physical / 20.8 GB free commit at launch; game pid 37252 started 18:44:21, direct exe, slot 2 (bannerlord2), DellarteDellaGuerra.Core.Affinities module list, no debugger; GABS through gabs.py. Loaded agent_affinities_r13_worktree_20261129_1759 via Saved Games (Spring 14 1472, bare map near Oxford).
      # evidence (run 15): B: `gabs.py resources` with the game connected lists one resource, gab://bannerlord2/state ("Current state and capabilities of game"). Its capabilities.events are ["system/status", "system/log"]; resources/templates/list is "Method not found"; gab://bannerlord2/events, .../events/log and .../log are "Resource not found"; games_get_attention says the game "does not advertise attention support yet". The bridge DLL Bannerlord.GABS.v1.3.13.dll contains the strings campaign/party_pursuing_player and campaign/party_stopped_pursuing (with about 80 other campaign/* event names), so the mod knows the event, but this GABS setup does not mirror it.
      # evidence (run 15): B stop: attackable 1, holding, speed 2 (UnstoppableFastForward) from Spring 14 h18 at 18:48:07; at 18:48:51 the clock went to Stop at Spring 20 h4 with blockers ['paused'] only (no menu, conversation or popup); detect_threats: looters_2770 "Bandits", 13 troops, distance 4.2, speed 4.5, canOutrun false. The resource list right after the stop was unchanged (state only). history.get_recent_events could not be read (the reply is cut at 20000 characters by the client; in run 9 it carried vanilla log entries only). Attackable set back to 0 at 18:49.
      # evidence (run 15): A: the party entered Oxford (town menu, 20 options, held at speed 0) by 18:52, ready for the menu cycles (cycle scripts with the guarded sender prepared). Idle and foreground polled every ~42 s from 18:47 to 19:10 (34 polls): the foreground was claude (17 polls), rider64 (9), Discord (4), explorer, devenv and others; never the game; the longest user idle was 99 s (19:07), short of the 240 s needed for the one allowed SetForegroundWindow, and the user was active again at 19:07:49. No key was sent and no focus call was made. Not run: Escape close from the town menu, the town wait menu, a village menu and a castle menu; the O negative check in a town menu; no r15_* screenshots exist.
      # evidence (run 15): C: worktree dadg.log (Modules\DellarteDellaGuerra.Core.Affinities\log, first line 18:45:21, 912 lines at 19:00) 0 E/F lines (478 W); the main checkout's dadg.log stayed at 17:57:32; rgl_log_37252 no unhandled exception and no errors after 18:47. Game pid 37252 closed after checking pid, path and start time.
      Given the ledger is opened from a town, town-wait, village or castle menu
      When the player presses Escape
      Then the same settlement menu is back with the clock as before
      And the bridge reports campaign/party_pursuing_player when a hostile party stops the bare-map clock

  Rule: Sixteenth run (2026-11-29) - settlement menus and the pursuit event

    Scenario: The Escape key closes a ledger opened from a settlement menu, and the pursuit stop arrives as a bridge event
      # result (run 16): A PASS (all five sub-checks), B PASS, C PASS (2026-11-29)
      # evidence (run 16): worktree commit cc0567c9 build, Bannerlord.Affinities.dll 18:03:32, config\nlog.config -> DellarteDellaGuerra.Core.Affinities\log\dadg.log. 11.1 GB free physical / 14.0 GB free commit at launch; game pid 25348 started 19:46:11, direct exe, slot 2 (bannerlord2), DellarteDellaGuerra.Core.Affinities module list, no debugger; GABS through gabs.py; agent_affinities_r13_worktree_20261129_1759 loaded via Saved Games (Spring 14 1472).
      # evidence (run 16): focus: at 19:48:57 the user had been idle 280 s and the foreground was claude, so one plain ShowWindow(SW_RESTORE) + SetForegroundWindow brought the game forward; it stayed in front for the whole of part A (checked before every key). Every key: guarded SendInput by scan code (Escape 0x01, O 0x18), foreground pid == 25348.
      # evidence (run 16): script slip, not a mod defect: on the first town attempt the cycle script failed to read the menu (its menu helper parsed the wrong field), the menu option was not selected, and the guarded Escape at 19:50:41 went to the plain town menu, where vanilla opened its escape menu (MapEscapeMenu layer). One more guarded Escape closed it; the script was fixed to send Escape only after LedgerScreen is confirmed on top, and the town cycle was rerun.
      # evidence (run 16): A1 town menu (town, 20 options, UnstoppablePlay, Spring 15 h14): option 3 "Consult your ledger" -> LedgerScreen, Stop, h16, +10 s h16; Escape 19:53:20 -> map, menu town 20, UnstoppablePlay h20, +5 s Spring 16 h2, +15 s h8, blockers [menu_active:town]; rgl HandleInitialize 19:52:59.009, PopScreen 19:53:20.901 (r16_A_town_ledger_open_over_menu.jpg, r16_A_town_menu_after_escape_close.jpg).
      # evidence (run 16): A5 negative: real O at 19:54:29 in the town menu -> still NavalMapScreen, town 20, UnstoppablePlay, no escape menu, no LedgerScreen line in rgl at that time (r16_A5_town_menu_after_O_no_ledger.jpg).
      # evidence (run 16): A2 town wait ("Wait here for some time"; town_wait_menus, 2 options, UnstoppableFastForward, Spring 17 h21): option 0 -> LedgerScreen, Stop, Spring 18 h8, +10 s h8; Escape 19:55:26 -> map, town_wait_menus 2, UnstoppableFastForward Spring 19 h2, +5 s Spring 20 h15, +15 s Summer 2 h6; rgl 19:55:03.316 / 19:55:26.001 (r16_A_townwait_ledger_open_over_menu.jpg, r16_A_townwait_menu_after_escape_close.jpg).
      # evidence (run 16): A3 village Woodstock (village, 15 options, Stop, Summer 10 h8): option 2 -> LedgerScreen, Stop, h8; Escape 19:58:19 -> map, village 15, Stop, h8 (as before), no escape menu; rgl 19:57:55.859 / 19:58:19.223 (r16_A_village_ledger_open_over_menu.jpg, r16_A_village_menu_after_escape_close.jpg).
      # evidence (run 16): A4 castle Warwick Castle (entered after an 800-denar gate bribe; castle, 17 options, Stop, Summer 10 h8): option 1 -> LedgerScreen, Stop; Escape 20:02:42 -> map, castle 17, Stop, h8, no escape menu; rgl 20:02:19.637 / 20:02:42.059 (r16_A_castle_ledger_open_over_menu.jpg, r16_A_castle_menu_after_escape_close.jpg).
      # evidence (run 16): reviewer's note on A4: the after-close screenshot (20:02:59, 17 s after the Escape) shows the castle menu back with "Consult your ledger" first, and over it the vanilla map incident "No Country for the Afflicted" that part B later dismissed. It is a vanilla incident layer, not the escape menu; whether it was already up before the ledger opened was not recorded.
      # evidence (run 16): B: gabp_events.py listener (second, read-only bridge connection) started after the map was up: welcome listed 82 channels including campaign/party_pursuing_player; subscribe reply {"subscribed": ["campaign/party_pursuing_player", "campaign/party_stopped_pursuing"]} (19:49:00, again 20:04:35 after a restart). Two false starts were not pursuit stops: the post-settlement speed lock and a vanilla map incident ("No Country for the Afflicted", dismissed with Don't get involved).
      # evidence (run 16): B stop: near Warwick Castle, attackable 1, holding, speed 2 UnstoppableFastForward from 20:08:21 (Summer 10 h16); poll 20:10:32 still UnstoppableFastForward Summer 16 h21, poll 20:10:44 Stop at Summer 17 h0 with blockers ['paused'] only and no incident layer. Event line: {"event": "campaign/party_pursuing_player", "seq": 1, partyId "looters_3066", partyName "Bandits", troopCount 12, speed 2.46, distance 6.22, position 736.53,257.81, playerSpeed 1.0, canOutrun false, timestamp 2026-11-29T19:10:34.46Z = 20:10:34 local}; detect_threats agreed (looters_3066, 6.2). Then {"event": "campaign/party_stopped_pursuing", "seq": 1, partyId "looters_3066", reason "PatrolAroundPoint", 20:11:23} (r16_B_pursuit_events.jsonl, r16_B_pursuit_stop_looters_3066.jpg). history.get_recent_events with GABS_MAX=400000 read in full: 30 vanilla log entries (TakePrisonerLogEntry, CharacterBornLogEntry), no bridge events. Attackable set back to 0.
      # evidence (run 16): C: worktree dadg.log (first line 19:47:12, 2609 lines) 0 E/F lines (1691 W); the main checkout's dadg.log stayed at 17:57:32; rgl_log_25348 no unhandled exception and no errors after 19:50. Game pid 25348 closed after checking pid, path and start time.
      Given the ledger is opened from a town, town-wait, village or castle menu
      When the player presses Escape
      Then the same settlement menu is back with the clock as before, and O in a settlement menu opens nothing
      And a subscribed bridge connection receives campaign/party_pursuing_player when a hostile party stops the bare-map clock

  Rule: Seventeenth run (2026-11-29) - the plain module id from a private game root

    Scenario: The committed Affinities build runs as DellarteDellaGuerra.Core, loads a plain-id save, keeps its weekly rounds and saves
      # result (run 17): first check GOOD, A PASS, B PASS, C PASS, D PASS, E PASS, F PASS (2026-11-29)
      # evidence (run 17): setup by the coordinator: private game root D:\Bannerlord\worktrees\affinities-plainrun (junctions only; Modules\DellarteDellaGuerra.Core -> the worktree), worktree HEAD d5ccca6e, root SubModule.xml id DellarteDellaGuerra.Core, DLLs 18:03:32, config\nlog.config -> D:/Bannerlord/worktrees/affinities/log/dadg.log; alias junction DellarteDellaGuerra.Core.Affinities out of the real install for the run. No build was run.
      # evidence (run 17): launch: direct exe D:\Bannerlord\worktrees\affinities-plainrun\bin\Win64_Shipping_Client\Bannerlord.exe, working directory that folder, slot 2 (bannerlord2, port 4826, Standalone.WarSails.Slot2 environment), no debugger, module list with DellarteDellaGuerra.Core (plain id). bridge.json checked present right before each launch.
      # evidence (run 17): relaunches: attempt 1 (pid 27856, 23:27:36) reached the DADG main menu at 23:29:16 and was closed from outside at 23:29:39 when the user asked for a pause; no check recorded. Attempt 2 (pid 23620, 23:35:51) was closed at the user's request at 23:39:25 while still loading (rgl at Native prefab xml, 23:39:19; the window was not in front, so no screenshot was taken: a screen grab would have shown the user's desktop). Attempt 3 is this record: pid 17028, started 23:39:51.
      # evidence (run 17): first check: rgl_log_17028 "Loading xml file: $BASE/Modules/DellarteDellaGuerra.Core/SubModule.xml" (23:40:07) and "LoadWithFullPath subModulePath = ..\..\Modules\DellarteDellaGuerra.Core/SubModule.xml" (23:41:49), then "Loading assembly: ..\..\Modules\DellarteDellaGuerra.Core\bin\Win64_Shipping_Client\DellarteDellaGuerra.Integration.dll" 23:41:50.918 and "...\Bannerlord.Affinities.dll" 23:41:51.157, relative to the private root's bin\Win64_Shipping_Client, i.e. D:\Bannerlord\worktrees\affinities-plainrun\Modules\DellarteDellaGuerra.Core\bin = the worktree. Window title base: D:/Bannerlord/worktrees/affinities-plainrun/bin/Modules/. Corroboration: the worktree dadg.log restarted at 23:41:53 with this game's lines, and the main checkout's dadg.log stayed at 20:53:09 / 57373 bytes. Process.Modules lists no module DLLs at all (the game runs managed code on Mono, which loads assemblies outside the Windows loader), so the rgl assembly lines are the folder evidence.
      # evidence (run 17): A: main menu (InitialState, DadgInitialScreen with Saved Games, Continue Campaign, "Start Dell'arte della Guerra") at 23:42; affinities.status answered "Load a campaign first." there (r17_A_main_menu_plain_id.jpg) and, after the load, "William, gentleman, no lord's man / Pages: Standing, Service, Estates, Offices, Affinity, Shires".
      # evidence (run 17): B: Saved Games -> agent_affinities_r8_before_crash_test_20261129_1519 (latest run 6-12 save, made under the plain id before the worktree move) selected (SaveLoadVM CurrentSelectedSave) and Load clicked at 23:44:05: the screen went straight to GameLoadingScreen with no Module Mismatch prompt (r17_B_loading_no_mismatch_prompt.jpg); campaign_map at 23:44:40, Summer 1 1472 h3, blockers [paused] only (r17_B_loaded_campaign_map.jpg).
      # evidence (run 17): C: affinities.open_ledger -> LedgerScreen (rgl HandleInitialize 23:45:29.626); all six tabs clicked in turn (Service, Estates, Offices, Affinity, Shires, Standing; each reported Selected), and affinities.page printed each page's rows; clock Stop throughout. Navy-and-gold screen, Standing page (r17_C_ledger_standing_navy_gold.jpg). Closed with the Close button at 23:46:35 (rgl PopScreen 23:46:35.926), back on the map.
      # evidence (run 17): D: attackable 0 ("Main party is NOT attackable."), moved to Coventry (House of Lancaster, governed by Warwick) at speed 2 (r17_D_coventry_town_menu.jpg), "Wait here for some time" -> town_wait_menus at UnstoppableFastForward from Summer 2 h12 to Summer 12 h17 (r17_D_coventry_wait_after_week.jpg). Two weekly rounds in the worktree log, each four "Affinities week:" lines in one second: 23:51:46 (50 names faded, 34-72; 0 indentures ended/sealed; 1 office filled; 6 manors bought) and 23:52:26 (68 faded, 33-71; 0/0; 2 offices; 6 manors). affinities.status unchanged before and after (William, gentleman, no lord's man); affinities.affinities: same 14 lords, good lordship moved (Lancaster 73 -> 71, MacDonald of the Isles 61 -> 68, Stafford 63 -> 61, Courtenay 50 -> 46, ...). 0 E/F lines.
      # evidence (run 17): script slip, not a mod defect: the first menu.select_option call used a wrong parameter name, so GABS fell back to index 0 ("Talk to the garrison commander") and threw a GABS-side invocation error; the town menu stayed up (time passed in it from Summer 2 to Summer 7), no dadg.log error, no rgl error. The corrected call (index 17) selected "Wait here for some time".
      # evidence (run 17): E: core.save_game "agent_affinities_r17_plain_20261129_2353" -> Game Saves\agent_affinities_r17_plain_20261129_2353.sav, 6603967 bytes, 23:53:17, present in the folder.
      # evidence (run 17): F: worktree dadg.log first line 23:41:53, 1088 lines, 0 E/F (523 W), 8 "Affinities week" lines; rgl_log_17028: no unhandled exception, no Error/Exception line after 23:45 (all 6620 Error lines are XML schema attribute/element notices from the load at 23:44, e.g. undeclared 'siege'/'battle', oar_count 0); the main checkout's dadg.log unchanged at 2026-11-29 20:53:09, 57373 bytes. Game pid 17028 closed at 23:53:46 after checking pid, path and start time; no Bannerlord.exe or editor left running.
      Given the worktree is mounted as DellarteDellaGuerra.Core in a private game root
      When Bannerlord starts with the plain module id and loads a save made under that id
      Then Bannerlord.Affinities.dll loads from the worktree with no Module Mismatch prompt
      And the ledger, the weekly rounds and saving work as they did under the alias

  Rule: Eighteenth run (2026-11-30) - offices given back, place names, the capture cheat

    Scenario: A house that leaves its lord gives back his offices, shire offices take "the" where English does, and capture_lord leaves no leaderless party in an army
      # result (run 18): A PASS, B PASS, C PARTIAL (no natural case in 6 weeks; PASS with a good-lordship fixture), D PASS, E facts recorded, F PASS (2026-11-30)
      # evidence (run 18): uncommitted worktree build on HEAD 8df31261, Bannerlord.Affinities.dll and Bannerlord.PrivateWars.dll 00:05:30 (rebuilt by the coordinator; no build in this run). Alias setup: real install junction Modules\DellarteDellaGuerra.Core.Affinities -> D:\Bannerlord\worktrees\affinities, SubModule id DellarteDellaGuerra.Core.Affinities. Game pid 2296 started 00:07:54, real exe, slot 2 (bannerlord2), alias module list, no debugger; bridge.json checked present before launch. rgl 00:12:28-00:12:29 loaded DellarteDellaGuerra.Integration, Bannerlord.PrivateWars and Bannerlord.Affinities from ..\..\Modules\DellarteDellaGuerra.Core.Affinities\bin\Win64_Shipping_Client\. Main menu at about 00:18 (shader recompile made the start slow).
      # evidence (run 18): load: Saved Games -> agent_affinities_r17_plain_20261129_2353 -> Load at 00:18:55 showed "Module Mismatch": removed DellarteDellaGuerra.Core, new DellarteDellaGuerra.Core.Affinities (r18_load_module_mismatch_prompt.jpg); answered Yes (ui.answer_inquiry affirmative) at 00:19:16; campaign_map 00:19:27, Summer 12 1472, Coventry town_wait_menus, attackable set 0.
      # evidence (run 18): A names (affinities.offices <shire>): "Sheriff of the Cinque Ports", "Justice of the Peace of the Cinque Ports"; "Sheriff of the East March", "Justice of the Peace of the East March", "Warden of the Marches of the East March"; "Sheriff of the West March"; "Sheriff of the North Riding", "Justice of the Peace of the North Riding"; "Sheriff of the Scottish Marches"; "Sheriff of the Home Circuit", "Sheriff of the Oxford Circuit", "Sheriff of the Western Circuit"; unchanged: "Sheriff of Kent", "Justice of the Peace of Kent", "Sheriff of Gower" (Lordship of Gower), "Sheriff of Wales" (March of Wales, cut after "of"); no article for pairs: "Sheriff of York and the East Riding", "Sheriff of Warwick and Leicester", "Sheriff of Clydesdale and the Principality". Shires page lists the shires by name (Cinque Ports, East March, North Riding, Kent, Lordship of Gower ...). In-game Offices page for Warwick and Leicester (r18_A_offices_page_warwick.jpg).
      # evidence (run 18): A observations for the author: "Warden of the Marches of the East March" repeats "Marches"; "Sheriff of The Long Island" keeps a capital "The" from the shire name.
      # evidence (run 18): B fixture (module cheats): affinities.set_favour clan_neville_of_middleham 100 -> affinities.lord indenture clan_neville_of_middleham -> "OK: You seal an indenture with Neville of Middleham and wear his livery." (headline "William, esquire, of the affinity of Neville of Middleham"); affinities.press Offices 5 -> "OK: You are appointed Constable of Warwick Castle. It costs you 20 favour with Neville of Middleham."; affinities.set_favour clan_lancaster 100 -> affinities.press Offices 8 -> "OK: You are appointed Bailiff of Kidderminster. It costs you 7 favour with Lancaster." Offices page before: Bailiff of Kidderminster "By grant of Lancaster", Constable of Warwick Castle "By grant of Neville of Middleham" (r18_B_offices_before_leaving.jpg).
      # evidence (run 18): B leave: affinities.press Affinity 1 ("Leave his service") at 00:23:21 -> "OK: You give back Neville of Middleham's livery, and with it any office he gave you." Headline "William, esquire, no lord's man". affinities.offices shire_warwick_leicester: dadg_Warwick_castle:Constable "holder - | by -" (vacant); village_Kidderminster:Bailiff "holder player_faction | by clan_lancaster" (kept). Offices page after (r18_B_offices_after_leaving.jpg). Observation: right after giving it back, Constable of Warwick Castle again offers "Petition (-20 favour)" to the player (favour 80, no longer Neville's man).
      # evidence (run 18): C list before the rounds (census at Summer 16 1472): 113 offices held by 60 houses of the lord they serve, e.g. clan_willoughby (lord clan_paston): Constable of Baconsthorpe Castle and Bailiff of Walsingham Abbey by clan_paston; clan_lumley (lord clan_percy): Steward of Warkworth, Bailiff of Holystone; clan_halyburton (lord clan_sinclair): Constable of Dornoch, Bailiff of Forres; full list kept in the run's census output.
      # evidence (run 18): C natural rounds: town_wait_menus in Coventry, attackable 0, speed 2, Summer 16 h7 -> Winter 16 h10 1472 (1011 game hours, 6 rounds). AffinityRound lines: "0 indentures ended, 0 sealed, 0 of them by houses changing lords" in five rounds and "0 indentures ended, 1 sealed, 1 of them by houses changing lords" at 00:34:15. The one change: clan_courtenay clan_stafford -> clan_lancaster; it held no office of Stafford (Sheriff of Cornwall by clan_york now held by clan_tuchet; Justice of the Peace of Devon now by clan_lancaster), so no natural case of a house with its old lord's office changing lords in 6 weeks.
      # evidence (run 18): C fixture: affinities.set_good_lordship clan_paston 0 at Winter 16 h10; next round 00:47:16: "1 indentures ended, 0 sealed, 0 of them by houses changing lords". clan_willoughby now "lord -"; Constable of Baconsthorpe Castle and Bailiff of Walsingham Abbey "holder - | by -" (vacant, never still Willoughby's of Paston); in the same round's office pass Willoughby was given Sheriff and Justice of the Peace of Northamptonshire by clan_lancaster. Paston was left at good lordship 1.
      # evidence (run 18): D: lords in armies found with party.get_party over 102 lord parties (5 English and Scottish armies). John Clinton (dadg_lord_48_1_party_1, clan_clinton) in "John Beaufort, Marquess of Dorset's Army", not its leader. campaign.capture_lord clan_clinton clan_woodville at 00:25:36 (Summer 12 h17) -> "Captured dadg_lord_48_1 (John Clinton) of clan_clinton into clan_woodville's party 'dadg_lord_21_1_party_1'. IsPrisoner=True."; is_prisoner: "IS a prisoner of clan_woodville"; his party: leader null, army null, Hold; Beaufort's army still listed for Beaufort's own party. Then 86 game hours (to Summer 16 h7) and the rest of the run (to Winter 19): no crash, no error. By Summer 16 Clinton was free again ("is NOT a prisoner") and his party sat in Stafford Castle with army null.
      # evidence (run 18): E houses: 101 clans listed (campaign.capture_lord's clan list, minor factions included), all of gentle degree or better by affinities.affinities: King 4, Duke 6, Earl 17, Baron 43, Knight 30, Gentleman 1 (the player) at the start; Knight 31, Baron 42, Esquire 1 (the player) at the end. Offices: 688; filled 165 at the start (Summer 12), 163 (Summer 16), 158 (Autumn 12), 153 (Winter 16), 157 at the end (Winter 19, player's Kidderminster included).
      # evidence (run 18): E money, affinities.accounts net a day (t0 Summer 12 h17 / end Winter 19 h6) beside the clan leader's gold change a day over the 48.5 days (vanilla clan income is not readable: GABS kingdom.get_clan fails with "Method not found ... Clan.get_CommanderLimit()", so vanilla = gold change minus the Affinities net, war and loot included): player Esquire 0 (no lines yet) / 19 a day (Bailiff of Kidderminster), gold 2777 -> 3689 = +18.8 a day, vanilla about 0; Lancaster King 8568 / 10022 (ShireFarm 11408-12723, OfficeFeesPaid about -1500, RetainingFeesPaid about -1250), gold +5265 a day, vanilla about -3600; Beaufort Duke -635 / -602 (ShireFarmPaid about -650), gold -376 a day, vanilla about +230; Neville of Middleham Earl -1645 / -1343 (ShireFarmPaid about -1400), gold +1812 a day, vanilla about +3300; Clifford Baron -96 / -352, gold +179 a day, vanilla about +340; Harrington Knight 98 / 60, gold -677 a day, vanilla about -760. No AI gentleman exists.
      # evidence (run 18): F: worktree alias log (first line 00:12:41, 4234 lines) 0 E/F, 2482 W, 28 "Affinities week" lines; rgl_log_2296 no unhandled exception, no runtime error (the 6624 Error lines are XML schema notices at the 00:19 load); main checkout dadg.log unchanged at 2026-11-29 20:53:09, 57373 bytes. Save agent_affinities_r18_after_20261130_0049 (6548667 bytes). Game pid 2296 closed at 00:50:14 after checking pid, path and start time.
      Given a house holds offices of its lord and of another patron
      When it leaves its lord, by its own choice or because his name for good lordship is gone
      Then the offices that lord gave it fall vacant and the others stay its own
      And shire offices read "Sheriff of the Cinque Ports" but "Sheriff of Kent", and a captured lord's party leaves its army

  Rule: Nineteenth run (2026-11-30) - warden names, offices in hand, favour lost on leaving

    Scenario: Wardens are named for their march, unheld offices are kept in the patron's hand, and a man who walks away loses his lord's favour
      # result (run 19): A PASS, B PASS (no office without a patron found), C PASS, D PASS, E PASS (2026-11-30)
      # evidence (run 19): build Bannerlord.Affinities.dll 00:54:02 (coordinator's rebuild; no build in this run), alias setup as run 18. Game pid 27876 started 00:55:35, real exe, slot 2, alias module list, no debugger; bridge.json checked before launch. rgl 00:56:00-00:56:02 loaded DellarteDellaGuerra.Integration, Bannerlord.PrivateWars, Bannerlord.Affinities from ..\..\Modules\DellarteDellaGuerra.Core.Affinities\bin\. Main menu 00:56:31. Saved Games -> agent_affinities_r18_after_20261130_0049 -> Load 00:56:44: no Module Mismatch prompt (straight to GameLoadingScreen); campaign_map 00:57:05, Winter 19 1472, Coventry town_wait_menus, attackable 0.
      # evidence (run 19): A (affinities.offices over all 60 shires): "Warden of the East March", "Warden of the West March", "Warden of the Marches of Cumberland", "Warden of the Marches of Northumberland" (the only four warden offices; Scottish Marches and March of Wales have none); "Sheriff of the Long Island"; controls "Sheriff of the Cinque Ports", "Sheriff of Kent".
      # evidence (run 19): B Warwick and Leicester page: unheld with patron "Constable of Kenilworth Castle | 5000 a year | Kept in its patron's own hand. In the gift of Lancaster. Your favour: 93." with <Petition (-20 favour)>; held by the player "Bailiff of Kidderminster | 1600 a year | By grant of Lancaster. Held at your patron's pleasure." <Resign>. Oxford Circuit page (Hereford, r19_B_offices_page_oxford_circuit.jpg): held "Sheriff of the Oxford Circuit | 6000 a year | Held by Stafford. In the gift of Lancaster. Your favour: 93. It asks for a knight or better."; "Constable of Worcester Castle | 5000 a year | Held by Neville of Bergavenny. In the gift of Sutton. Your favour: 0. It asks favour of 60."; unheld "Steward of Hereford | 4000 a year | Kept in its patron's own hand. In the gift of Neville of Bergavenny. Your favour: 0. It asks favour of 30." No office without a patron on either page, so no "Vacant" row was seen. Observation: the page heading reads "Offices of Oxford Circuit" (no "the"), while the office reads "Sheriff of the Oxford Circuit".
      # evidence (run 19): C: affinities.set_favour clan_neville_of_middleham 100 -> affinities.lord indenture clan_neville_of_middleham "OK: You seal an indenture with Neville of Middleham and wear his livery." -> affinities.press Offices 5 "OK: You are appointed Constable of Warwick Castle. It costs you 20 favour with Neville of Middleham." The other patron's office was Bailiff of Kidderminster (Lancaster, held since run 18). Favour before leaving: Neville 80 ("Your favour with him: 80"), Lancaster 93 (r19_C_before_offices_page.jpg).
      # evidence (run 19): C leave: affinities.press Affinity 1 at 00:59:58 -> "OK: You give back Neville of Middleham's livery, and with it any office he gave you and the favour you had with him." After: headline "William, esquire, no lord's man"; dadg_Warwick_castle:Constable "holder - | by -"; its row "Constable of Warwick Castle | 5000 a year | Kept in its patron's own hand. In the gift of Neville of Middleham. Your favour: 0. It asks favour of 40." with no Petition button; every Neville office now shows "Your favour: 0"; Lancaster rows still "Your favour: 93" with Petition; Bailiff of Kidderminster still "holder player_faction | by clan_lancaster" (r19_C_after_offices_page.jpg).
      # evidence (run 19): D: waiting in Coventry (town_wait_menus, attackable 0) Winter 19 1472 -> Spring 18 1473, then the road to Hereford (a vanilla incident "No Country for the Afflicted" stopped the clock after leaving and was dismissed with "Don't get involved"). Three rounds, each four lines in one second: 01:01:05 "38 names for good lordship faded a step; they run from 2 to 79." / "0 indentures ended, 0 sealed, 0 of them by houses changing lords." / "16 offices filled by their patrons." / "6 manors bought by lords."; 01:01:45 (41 faded, 3-87; 0/0/0; 0 offices; 6 manors); 01:07:42 (45 faded, 4-86; 0/0/0; 2 offices; 6 manors). 0 E/F.
      # evidence (run 19): E: worktree alias log (first line 00:56:04, 2722 lines) 0 E/F, 1596 W, 12 "Affinities week" lines; rgl_log_27876 no unhandled exception, no runtime error (6624 XML schema notices at load only); the main checkout dadg.log unchanged at 2026-11-29 20:53:09, 57373 bytes. Game pid 27876 closed at 01:10:48 after checking pid, path and start time. No save made.
      Given the player holds an office of his lord and one of another patron
      When he leaves his lord's service of his own will
      Then he gives back his lord's offices and the favour he had with him, and that office no longer offers him a petition
      And wardens read "Warden of the East March", and an unheld office reads "Kept in its patron's own hand"

  Rule: Twentieth run (2026-11-30) - the climb at natural pace

    Scenario: A commoner who soldiers for a lord by ordinary play, with no favour, rank, renown or gold cheats
      # result (run 20): no errors (PASS on errors). Measurement: no rung reached in 67 game days / 61 minutes; stopped at Winter 18 1472, still a commoner, blocked by the grant of arms (2026-11-30)
      # evidence (run 20): build a44e0087 (Bannerlord.Affinities.dll 00:54:02), alias setup, real exe, slot 2, no debugger, no build. bridge.json checked before each launch.
      # evidence (run 20): attempt 1 discarded: game pid 28348 (01:14:39). -25 favour at Spring 20 1472 (Desertion, Talbot 0 -> 0, the floor). The log shows the desertion at 01:19:11, before any outside input: the party was overloaded (39 grain = 390 weight against capacity 30, map speed 1) and never reached Talbot, whose army then broke. Outside input came later in that window (InventoryScreen 01:26:23-01:26:36 with grain moved out, LedgerScreen 01:29:03-01:31:12 and 01:31:20, the party sent to Birmingham), with the game in front and the user active (idle 0-1 s). Closed 01:38:11.
      # evidence (run 20): attempt 2: game pid 28348 closed, relaunched as pid 7536 (01:38:18); Saved Games -> agent_affinities_r13_worktree_20261129_1759 at 01:39:30 (no prompt). Start figures, Spring 14 1472 h7: "William, commoner, no lord's man", renown 20, gold 1000, 1 man, favour "Nobody knows your name", 39 grain (speed 1, overloaded). Wall clock from 01:40.
      # evidence (run 20): actions: entered Oxford and sold 36 grain (108 denars) to make the party able to move (speed 5.98); enlisted through affinities.lord enlist <clan> (the same ServiceAffairs.Enlist the lord's "Take me into your company" dialogue line runs); followed with party.follow_party; battles resolved with the encounter menu's "Leave it to the others." (simulation) and the scoreboard's Done; incidents answered with their last option. No cheat used; campaign.set_main_party_attackable was not used.
      # evidence (run 20): lords: John Talbot (enlisted Spring 14 at Oxford; struck off as a deserter Spring 20: his army was ~40 units off and was destroyed, he was taken prisoner; "Desertion -25, Seen by Talbot, Spring 20"); Jasper Tudor (Summer 3; captured Summer 4; "You take your leave of Tudor. He keeps no company to hold you to your term."); William Stourton (Summer 4, 88 units away; deserted Summer 10 before the escort caught up at his army's 2.6 speed, "Desertion -25, Seen by Stourton, Summer 10"; re-enlisted Summer 11 standing beside him; served 34 days; captured after Winter 7; left "with your term served"); Edward IV (Winter 8, served 9 days to the stop).
      # evidence (run 20): weekly table (date | favour with the lord served | renown | gold | days served | lord): Summer 4 h5 | 0 | 20 | 1108 | 0 | Tudor; Summer 12 h22 | 0 | 20 | 1108 | 1 | Stourton; Summer 20 h2 | 0 | 20 | 1213 | 7 | Stourton; Autumn 6 | 4 | 20 | 1273 | 11 | Stourton; Autumn 13 | 8 | 20 | 1393 | 19 | Stourton; Autumn 20 | 20 | 20 | 1498 | 26 | Stourton; Winter 6 | 32 | 20 | 1810 | 33 | Stourton; Winter 13 | 0 | 20 | 1488 | 5 | Edward IV; stop Winter 18 h7 | York 4 (Stourton 35) | 20 | 1563 | 9 | Edward IV.
      # evidence (run 20): favour events with Stourton: week of service +4 (Summer 19, Autumn 1, Autumn 9, Winter 1); "A battle won +8" Autumn 15 (field battle fought by George Lumley's army, the player in it, no menu); +8 Winter 3-5 (siege of Gloucester Castle, encounter menu "Leave it to the others.", castle taken); "A battle lost, but fought +3" Winter 7 (Lumley's army beaten near Kenilworth; scoreboard "Defeat"). Each battle also gave +8 / +3 to every lord present (Lumley, st. Leger, Percy, Herbert, Fienne of Dacre, Scrope of Bolton, Scrope of Masham: 19 each at the stop). Battles joined: 2 won, 1 lost.
      # evidence (run 20): refusal: affinities.lord indenture clan_stourton at favour 20 (Autumn 17) -> "REFUSED: A lord retains gentlemen. Win a grant of arms first." No lord made an offer unasked. The degree never changed from commoner; the gentleman rung needs 150 renown or 5000 gold for a grant of arms.
      # evidence (run 20): awkward points: enlisting from afar (the console action needs no meeting) let the lord ride off, and the 5-day desertion rule struck the player off twice (Spring 20, Summer 10); two lords were captured within days (Lancaster's armies were broken early); the player's party was taken into George Lumley's army (army_wait menu, Autumn 14), so the army chose the battles; captive Winter 7-8 after the lost battle, ransomed for 397 denars by the captor's offer (1 day lost); renown never moved (a one-man party earns no battle renown).
      # evidence (run 20): outside input in attempt 2: LedgerScreen opened at 02:21:46 (rgl) without a call of mine (only O or the menu option opens it), game date Winter 12 1472; at 02:22:33 the foreground was TaleWorlds.MountAndBlade.Launcher pid 35252, and another Bannerlord.exe (pid 39456, not mine) was running; closed with the ledger's Close button. No favour drop came with it. From Winter 18 h7 the clock would not run (set_time_speed accepted the call but get_time_speed read back Stop at once; player wounded, food 0, morale 0, a siege tooltip shown on screen); the run stopped there.
      # evidence (run 20): rates at the stop (67 game days, Spring 14 -> Winter 18 1472): favour with the lord served about 6.4 a week over Stourton's 38 days (0 -> 35: 16 from weeks, 16 from two wins, 3 from a loss); renown 0 a week (20 -> 20); gold net +59 a week (1000 -> 1563: wages of 15 a day while attending, the biggest single rise (+312) across the Gloucester siege week, +108 from grain, -397 ransom; not split item by item).
      # evidence (run 20): blocker at the stop: commoner -> gentleman: renown 20 of 150 (no progress) or gold 1563 of 5000 (3437 short). PROJECTION, not measured: at +59 a week net the 5000 comes in about 58 more weeks (at the full commoner wage of 105 a week with no losses, about 33 weeks), so gentleman around 1473-1474; esquire then needs only an ask (Stourton's favour was already 35, Lumley and others 19); knight a month or two after that at about 6 favour a week (40 favour, 20 spent, plus a battle won at his side in the last 30 days).
      # evidence (run 20): errors: worktree alias log attempt 2 (first line 01:38:46, 6338 lines) 0 E/F; attempt 1 log (3066 lines) 0 E/F; rgl_log_7536 no unhandled exception, no runtime error; rgl_log_28348 one line "Error: Non-Zero Device Reference Count! (ERC12593)" at close. The main checkout's dadg.log moved to 2026-11-30 02:15:27, 25820 bytes: the user ran his own game (Bannerlord.exe pid 39456 and the launcher were running, not mine). Save agent_affinities_r20_natural_20261130_0241 (6756814 bytes). Game pid 7536 closed at 02:42:19; pid 39456 left alone.
      Given a commoner with 1000 denars and 20 renown soldiers for a lord with no cheats
      When he serves, follows and fights at his side for 67 days
      Then favour runs well ahead of degree, and the grant of arms is the rung that holds him back
      # evidence (run 20) screenshots: r20_B_stuck_paused_kenilworth.jpg (the stop, Winter 18). The 02:00-02:07 GABS screenshots of the Gloucester encounter menu, the simulation and the Defeat scoreboard were no longer in the GABS screenshot folder when copied; those steps rest on the menu ids, the mod log deeds and the driver log.

  Rule: Twenty-first run (2026-11-30) - the player as a lord

    Scenario: The player retains houses, gives and takes back offices in his gift, and the Service page names the real bar
      # result (run 21): PASS on C, D, A1-A7, B1, B2, B3 (retainer), B4, B5, B6. B3 for a gentry house that is not a retainer: listed but not pressed. No Affinities errors. Several rules play oddly; see the evidence lines (2026-11-30)
      # evidence (run 21): build Bannerlord.Affinities.dll 02:46:53 (uncommitted, on bbaec3bc), alias setup, real exe, slot 2, no debugger, no build. Game 1 pid 38924 (02:48:08-03:12, closed by me). Game 2 pid 6840 (03:12:24-03:46:35, closed by me). Both loaded through Saved Games. In game 2 the user's new PocColor module raised a native "Module ../../Modules/PocColor can't be loaded ... Wrong version as string" box; I pressed its OK with a BM_CLICK to my own pid's dialog, no keys sent. Cheats used for staging: affinities.set_rank Earl, affinities.set_good_lordship player_faction 90/10/56/90, campaign.set_main_party_attackable 0, campaign.join_kingdom House of York (game 1), campaign.give_settlement_to_player dadg_Helmsley_castle, affinities.set_favour clan_neville_of_middleham 60 (for B6).
      # evidence (run 21) C: save agent_affinities_r20_natural_20261130_0241, Service page: "[3] Stourton | 35 / 100 | Thinks well of you, but would not retain you. A lord retains gentlemen. Win a grant of arms first." The lords at 19 read "Knows your face, but would not retain you. A lord retains gentlemen. Win a grant of arms first." York 4 reads the same. Talbot 0 reads "Has no cause to think well of you, and would not retain you. A lord retains gentlemen. Win a grant of arms first." No row says "Would retain you by indenture".
      # evidence (run 21) D: at Winter 18 1472 h7: no menu, no army, no siege, party Hold at speed 4.75, not a prisoner, 1 troop wounded, hero hp 0, food 0, morale 0. set_time_speed 1 at 02:53:32, 02:53:44 and 02:53:57 answered UnstoppablePlay, but get_time_speed read Stop within a second and the hour stayed h7. The gabp_events.py listener caught campaign/party_pursuing_player at 02:53:36 (John Beauchamp's Party, 98 men, distance 7.13), 02:53:47 (John Beaufort, Marquess of Dorset's Party, 95, 7.31) and 02:54:00 (John Neville, Marquess of Montagu's Party, 107, 6.98), all House of Lancaster, canOutrun true. After campaign.set_main_party_attackable 0, at 02:54:30, the clock held UnstoppablePlay and ran h7 -> h9 -> h12 with no pursuit event. Verdict: the bridge's pause on pursuit, set off by real Lancastrian lords closing on a lone wounded party. It is not the base game's doing and not Affinities. The Space press was not tried: the PC was locked (LockApp and LogonUI in front).
      # evidence (run 21) incident: in game 1, audit.fast_forward (the CampaignAudit cheat) was called with no argument to read its usage. It started fast-forward x15 instead, and 17 days ran (Winter 18 1472 -> Spring 14 1473). Three weekly rounds came in that span (02:55:45, 02:56:28, 02:57:50), each "0 indentures ended, 0 sealed, 0 of them by houses changing lords". The player was already Earl with good lordship 90 and no retainers for the first two, and the AI round did not pick him as anyone's lord.
      # evidence (run 21) A1: Earl, good lordship 90, mercenary of York. 19 suitors: 10 baron houses at 5000 a year (e.g. "[10] Herbert | 5000 a year | Baron's house. Serves Courtenay now. | <Retain (5000 a year)>") and 9 knight houses at 3500. Every suitor served a lord; none served nobody. Houses in York not listed: Tuchet (serves Courtenay), Vernon (Stafford), Grey of Codnor, Grey of Groby, Fienne of Dacre (Fitzalan 50), Mowbray (Duke), York (King).
      # evidence (run 21) A3: "OK: Herbert take your fee of 5000 a year and wear your livery. They give back the livery of Courtenay." After that, affinities.affinities clan_herbert reads "lord player_faction". Herbert's Bailiff of Beer (given by Courtenay) was vacated; Bailiff of Oswestry (given by York) was kept. The same held for every later retention. Blount lost both Courtenay offices, Lumley both Percy offices, Greystoke Steward of Exeter (Courtenay). Hastings and Burgh (offices by Stanley), Howard (Mowbray), Scrope of Bolton (York) and Devereux (Woodville) kept theirs. The message names the old lord's livery but not the offices given back.
      # evidence (run 21) A3 accounts: affinities.accounts player_faction showed "RetainingFeesPaid -60" after Herbert. After draw_accounts with nine retainers it showed -540 a day against 1458 gold. Nothing checks that the player can pay: in game 2 gold reached 0 with fees of -222 a day still running, and no retainer left.
      # evidence (run 21) A4: "[13] No house would take your fee |  | Your livery is full: an earl fees 9 houses at most."
      # evidence (run 21) B1: Helmsley's owner became William / Hyde. In game 1 this came after join_kingdom; give_settlement had first refused with "Player cannot take ownership of a settlement during mercenary service.". Section on receipt: "[3] Constable of Helmsley Castle | 5000 a year | Held by Stourton. Given by York before it came into your gift." "[4] Bailiff of Malton | 1600 a year | Held by Stourton. Given by York before it came into your gift." "[5] Bailiff of Rievaulx Abbey | 1600 a year | Vacant. Blount, your retainer, holds 0 offices. | <Grant to Blount>" (then Greystoke, Lumley). Game 2, after one day (Summer 16 -> 17 1473): the daily review emptied both of Stourton's offices, with no log line. The section then offered "Constable of Helmsley Castle | Vacant. Stourton, of the gentry of the shire, holds 0 offices. | <Grant to Stourton>".
      # evidence (run 21) B2: game 2 weekly round at 03:38:01 ("8 offices filled by their patrons"). Afterwards Constable of Helmsley, Bailiff of Malton and Bailiff of Rievaulx were all still vacant in the player's gift.
      # evidence (run 21) B3: "OK: You give Blount the office of Bailiff of Rievaulx Abbey. Rewarding your own man raises your name for good lordship to 97." (from 94). Game 2: "OK: You give Herbert the office of Constable of Helmsley Castle. Rewarding your own man raises your name for good lordship to 97." (from 94). The held row reads "Held by Herbert. Taking it back costs your name for good lordship. | <Take back>". When no candidate has room, the rows read "Vacant. No house of the right degree would take it." The real reason was that every candidate already held two offices. Gentry grant: Stourton was offered at Summer 17 but not pressed; by Autumn 4 he held two offices from Scrope of Bolton and was gone from the list. With only 2 retainers, game 1 offered just those two.
      # evidence (run 21) B4: "OK: You take back the office of Bailiff of Rievaulx Abbey from Blount. Your name for good lordship falls from 97 to 93." Game 2: "OK: You take back the office of Constable of Helmsley Castle from Herbert. Your name for good lordship falls from 97 to 93." Both offices were vacant again and offered again.
      # evidence (run 21) B5: a held office from the former patron and a filled office carry no button. "affinities.press Offices 3" on Stourton's York-given Constable row -> "Row 3 of Offices has nothing to press."
      # evidence (run 21) B6: with "Offices in your gift" on the page, "affinities.press Offices 15" (the Bailiff of Rugby row) -> "OK: You are appointed Bailiff of Rugby. It costs you 7 favour with Neville of Middleham." Row [1] then read "Bailiff of Rugby | 1600 a year | By grant of Neville of Middleham. Held at your patron's pleasure. | <Resign>". "affinities.press Offices 1" -> "OK: You resign as Bailiff of Rugby." Rugby was back at row 15 with <Petition (-7 favour)> and favour 53.
      # evidence (run 21) A5: Blount was given Rievaulx, then dismissed: "OK: You cast off Blount. They give back your livery and any office you gave them. Your name for good lordship falls from 96 to 91." Blount: lord -, no offices, and Rievaulx vacant. Seven more dismissals each cost 5 (91 -> 56).
      # evidence (run 21) A2: the dismissed Blount was listed as "[12] Blount | 5000 a year | Baron's house. Serves nobody. | <Retain (5000 a year)>". Pressed: "OK: Blount take your fee of 5000 a year and wear your livery." (no old lord named), and his lord became player_faction.
      # evidence (run 21) A6: at good lordship 10 and at 56, only the seven houses just cast off ("Serves nobody") were left. Every house serving another lord was gone. A house cast off a moment ago would take the fee again at once, even at 10.
      # evidence (run 21) A7: game 2 from agent_affinities_r21_staged_20261130_0300, Earl, good lordship 90, retainers Herbert, Blount, Lumley, Berkeley, 32 game days (Spring 14 -> Summer 16 1473). Three weekly rounds (03:26:27, 03:28:49, 03:31:10), then a fourth (03:38:01); every one was "0 indentures ended, 0 sealed". All four retainers stayed. No house was given to the player by the round, no notice "N houses would take your fee." appeared, and no departure was announced. At 03:26:07 the 21-day term with Edward IV ended (SoldierCompany.Leave -> ApplyByLeaveKingdomAsMercenary), so the player had no realm through those rounds. York houses kept his fee anyway. The empty section read "[8] No house would take your fee |  | You belong to no realm. A house takes the fee of a lord of its own realm." The Service page read "You serve in no lord's company | Speak to a lord to take his wages: 90 denars a day at your degree."
      # evidence (run 21) odd: within those weeks Percy gave Lumley back Steward of Warkworth and Bailiff of Holystone, and Courtenay gave Blount back Bailiff of Beer, so the offices taken on retaining returned. The player's good lordship stayed at 90 through every weekly fade ("they run from 40 to 79"). It rose 90 -> 94 over a week twice, with no log line for the cause.
      # evidence (run 21) blockers: in game 1, join_kingdom raised the vanilla JoinKingdom scene notification (a global layer GABS cannot reach). It stopped campaign time: the mode read FastForward but the hour stayed put. It also stopped core.save_game: agent_affinities_r21_seat_20261130_0315 was never written. With the PC locked no click was possible, so game 1 was closed and game 2 staged the seat after the term ended instead (r21_join_kingdom_scene_notification_blocks_clock.jpg). Also, GABS dropped once in game 2 (about 03:31) while fast-forward ran on to Summer 16; games_connect brought it back.
      # evidence (run 21) screens: affinities.open_ledger Offices -> r21_offices_in_your_gift_ledger.jpg ("Your offices", then "Offices in your gift" with three Grant to Herbert rows, then "Offices of Warwick and Leicester": no overlap or clipping). Affinity tab -> r21_affinity_retainers_ledger.jpg (four retainer rows with fee and Dismiss buttons, aligned).
      # evidence (run 21) errors: alias log game 1 (02:48:59, 1912 lines) 0 E/F; game 2 (03:17:53, 2529 lines) 0 E/F. The only stack trace was a D-level PrivateWars realm-change line. rgl_log_38924 and rgl_log_6840 hold only the known load-time XML schema errors (duplicate keys, undeclared battle/siege attributes, oar_count 0); there is no runtime exception. The main checkout's dadg.log moved to 03:45:17 (64031 bytes): the user's own Bannerlord (pid 26264, started 03:19:55) was running, and I did not touch it.
      # evidence (run 21) saves: agent_affinities_r21_staged_20261130_0300 (Earl, good lordship 90, Herbert retained, before the seat) and agent_affinities_r21_patron_20261130_0346 (final: Earl, no realm, Helmsley held, 4 retainers, offices in his gift vacant).
      Given a player of a lord's degree with a good name and a seat of his own
      When he retains houses, casts one off, and gives and takes back the offices in his gift
      Then houses come and go as the rules say, his offices stay in his own hand through the weekly round, and each act moves his good lordship by the stated step
