# Affinities: from nobody to baron

Bastard feudalism for DADG. A man rises by service and patronage, not by conquering towns: he
soldiers for wages, earns a lord's favour, wears his livery, is knighted, gathers manors and
offices, and may be promised a barony out of his lord's enemy's lands. Lords do the same among
themselves, so the map fills with affinities that follow power, not tenure.

It ships as its own module, `Bannerlord.Affinities` (`src/submodules/Affinities/`), which knows
nothing of DADG. DADG describes its world to it through `IAffinitiesApi`.

## The ladder

| Degree | How you reach it | What it opens |
|---|---|---|
| Commoner | You start here | Soldiering for a lord's wages |
| Gentleman | 150 renown, or buy arms from the heralds in a town: 50000, less 500 for each day you have served a lord as a soldier, never below 5000 | Being retained; the office of bailiff |
| Esquire | Seal an indenture with a lord (20 favour with him) | Buying manors; steward, constable, justice of the peace |
| Knight | Dubbed by a lord who is himself a knight or greater, after a battle won at his side over another lord's men (40 favour; beating bandits does not count), or distrained when your manors bring 12000 a year | Sheriff, warden of the marches |
| Baron | Hold a barony: a lord's promise kept after a private war, or any grant. A baron whose house holds no title any more is a knight again at the next daily round | Peerage |

Distraint is paid one of two ways: knighthood by wealth costs 30,000 denars in fees, or a fine of
15,000 buys a year's peace. The king's officers come at once when a manor bought or granted lifts
the rents past 12,000 a year, at the daily round otherwise, and then not again until 7 days after
the day they came. A man who can pay neither is told so with when they come again ("You cannot pay
the fine of 15000 denars. The king's officers come again in 7 days. A fine keeps them away for a
year."), and the Standing page's "Manor rents" row says the same while distraint is due, with
"Take knighthood" on it and a "Distraint fine" row beneath ("Or pay the fine now, and the king's
officers leave you in peace for a year.", 15000 denars, "Pay the fine (15000)"), so a liable man
need not wait for the officers to pay; one who cannot is answered as above. Once the fine is paid
the row says until when it keeps them away ("Your fine keeps the king's officers away until
<date>."). A manor bought or granted is told first, and the officers it brings speak after it. The
day they came is saved with the campaign, so a load brings them back on the day they would have come.
The officers' popup has two buttons, "Take knighthood" and a free "Not now" (the game also answers
Esc with it, so neither way out costs gold); its text says the fine is paid from the Standing page.

## How to play it

- **The ledger** (key `O` on the bare map, or "Consult your ledger" in any town, castle or
  village menu, including while waiting there): six pages (Standing, Service, Estates, Offices,
  Affinity, Shires) showing where you stand and with buttons for what you can do now. The
  campaign clock stands still while it is open and goes on at the speed it had when it closes.
  Opening it recognises at once a title or renown
  won since the last daily round, so the degree it shows is never a day behind. The degree it
  shows (its headline, the "Degree" row of the Standing page, and `affinities.status`) is the one
  his house counts as, as every other house's is read: the higher of his rung and the peerage his
  house's title gives, so a baron whose house holds a county reads as an earl. When a title makes
  his house an earl's or greater he is told so in the ladder's words ("You have risen from baron
  to earl."), and when it is lost ("You have fallen from earl to baron."); a knight who takes a
  county hears "from knight to baron" and then "from baron to earl". A change of degree is told
  after the tiding of what caused it ("You pay the fees and are knighted by distraint." before
  "You have risen from esquire to knight."), or at the next frame when no cause is
  told, even while the game is paused. The degree the herald last
  saw is saved with the campaign, so a change made right after a load is told too, however soon
  it comes; from a save made before he was saved, he takes his first look once the world is
  mustered. His own rung, which stops at
  baron, still decides what he may ask a lord, whether he is dubbed and whether a barony lapses.
  Navy and gold, like the rest of DADG.
- **Talk to a lord**: "I would speak of service and lordship" lets you enlist, ask for his
  livery, knighthood, a manor, the promise of a barony, or your release. Each line says what it
  needs and spends; the release says it gives up all your favour with him and any office he gave
  you. A line you have climbed
  past is not offered: a baron is shown neither the place in a company nor the promise of a
  barony, only an esquire is shown the knighthood line, and the livery line is not shown before a
  lord who does not outrank you. A line still ahead of you stays, and its refusal says what you
  lack. The opening line itself is offered only when at least one request under it would be, so a
  baron before a lord of no higher degree, with whom he has no dealings, is not offered it. A
  request granted is answered in words that fit it: "Then ride with my company. You will have your
  wages." for a place in his company, "Go, then. You have my leave." for leave to quit it, "Then
  wear my livery. You are my man, and I will be a good lord to you." for his livery, "Kneel. Rise a
  knight, and bear it well." for knighthood, "The land is yours, to hold of my gift." for a manor,
  "So be it. You have my word on it." for the promise of a barony, and "Go, then. I release you
  from your indenture." for a release.
- **Your lord's row** on the Service page says what his favour opens for you next, by your
  degree: an esquire hears of knighthood; a knight hears of the promise of a barony and of a
  manor, both at once when both are open ("Would hear a petition for a manor, or promise you a
  barony in his feud."; "in a feud, should one come" while the lord is at no private war, as the
  promise is made only in one); a gentleman, and a baron or greater who is past the promise, hears of a
  manor and that "Favour also opens the offices in his gift."
- **Favour** is earned per patron by deeds he can see: a battle at his side (+8 won, +3 lost), a
  tournament in his town (+6), a week in his company (+4), bandits beaten in his shire (+3), an
  office served out (+6), an offering to a bishop (+5, noticed once a week), a duty of an office
  done (+4) and a call to arms answered (+6). Desertion costs 25, a duty neglected 6 and a call to
  arms not answered 8 (see "Offices are jobs" and "The muster" for these and the judgements at court).
  A deed is remembered for 30 days, the longest any rule looks back (the log takes the longer of
  the dubbing window and the week between offerings from the rules), however many follow it.
  A fight won at his side against bandits alone, with no lord's men beaten, is a skirmish: it
  earns the same +8 and shows as "A skirmish won, no lord's men beaten", but it does not open
  knighthood. Only a battle won over another house does. A town or castle stormed is a battle
  won over the house that owns it, though only its garrison fought.
  Every change of favour is remembered with its cause and day: each deed, knighthood at a lord's
  hand, an office, a manor or a barony promised (each spends favour), an indenture you walk out of
  (favour falls to 0; "Your indenture broken", or "Released from your indenture at your asking"
  when the release was asked of him in talk and granted), the half an heir inherits, and the console. A change that leaves the favour
  where it was (already 100 or 0, or set to the same number) is not. Only the player's hero ever
  has favour moved, so each hero keeps his newest 20 changes. The Service page lists the newest 8
  under "Favour won and spent", newest first: the cause in the words of "Recent deeds" for a deed,
  "With <patron>, <date>. From 60 to 35.", and the change ("-25").
- **Soldiering**: daily wages by degree (15 to 90), a 21-day term, stay within reach of your lord
  or be struck off as a deserter after 5 days. Without a realm of your own you ride as his hired
  sword and share his wars. A lord who leads no men in the field keeps no company: nobody can
  enlist with him, and a soldier already in his service waits. Those days are idle: no wage, no day
  on the term or the service roll, no favour, and no desertion however long it lasts. When the lord
  takes the field again the 5 days start from the last idle day. Leaving such a lord before the
  21 days are served is a release and costs no favour; a served term is still an honourable
  discharge. A soldier taken prisoner is idle in the same way until he is free, and the Service
  page says so ("You are held captive: your term waits, unpaid, and you are not counted a
  deserter."). The company lets a soldier go, without blame and with a message, when his lord
  dies, when the two houses are no longer of one realm, or when they are at war. It also lets him
  go at the next daily round after he rises to a degree that could not enlist (a baron or higher:
  "You lead men of your own now. You are released from X's company, and remain sworn to the
  realm."), so a man who climbs past the company is never counted absent or struck off as a
  deserter afterwards. A hired sword released so is sworn to the realm he served instead of let
  go from it: a baron holding a seat there is that realm's man, and his retainers and his own
  indenture are judged as any sworn lord's. Every other end of service (a discharge, desertion,
  the lord's death, war with him, or the realm parting them) lets go of the realm with the wages.
- **Arms by service**: every day served as a soldier, under any lord, takes 500 denars off the
  heralds' price of a grant of arms, from 50,000 down to a floor of 5,000 after 90 days. Only
  days that count on the service roll count here, so idle and absent days do not. The days are
  the man's own: a discharge, a desertion or a change of lord does not lose them, and an heir
  does not inherit them. The town menu, the Standing page and the Service page all show the
  price he would pay today. 150 renown still grants arms for nothing.
- **Manors**: each village has one to three. A held manor pays rent every day (it comes out of
  the village lord's income, so no gold is minted), adds tenants to your party limit, and lets
  you call up tenants in the village (one man per 600 of a manor's yearly rent, 1 to 12 per
  manor). Being at odds with the village's lord for 30 days forfeits it. A manor in a village
  with no lord pays nothing, for nobody is there to pay it. Nobody buys into a village whose lord
  he is at war with, and a holder at war with the lord cannot sell back to him. The Estates page
  says why a manor pays no rent (ravaged, at war with its lord, no lord), and shows "Sell" only
  when the sale would go through; otherwise the row says what stands in the way. A lord's demesne
  is listed by its village and names the seat that village is bound to: "At Wainfleet. Your
  demesne: it goes with the lordship of Tattershall Castle. Its worth is counted, but no rent is paid for it: its yield comes with the village's taxes." Its value column still shows the worth a year. The demesne goes with the seat the
  moment the seat changes hands, as its offices do, and the daily round looks again as a safety
  net; a change of hands forfeits nothing, forfeiture waits for the daily round. A man who holds
  no land reads "Land is sold to an esquire or better, and a lord grants it to his own men. A seat
  brings with it the demesne of its villages."
- **Offices** pay a yearly fee from their patron and add to your weight in the shire. The Offices
  page opens on the shire you stand in. Under its offices, "The shires of your realm" lists every
  shire of your realm with its government and how many of its offices are held; "Show" turns the
  page to that shire and "Back" returns to where you stand. A petition is carried to
  the patron wherever you are, so the offices of a shire you are not in can be asked for too: his
  favour decides, not the road. No house asks an office of a lesser house ("Your house stands
  above its patron's"); a see has no degree, so a baron may hold a see's office. A house that
  falls below the degree an office asks loses it at the next daily round, as when a knight's heir
  takes the house as an esquire. An office the map no longer yields (the warden of a shire that
  is no longer a march, the constable of a seat that is now a town, the offices of a shire that
  is gone) is withdrawn at the next load, and its holder is told. Nothing is withdrawn when the
  host could not read what it draws the shires from (in DADG, a jurisdictions file that is
  missing, locked, broken or refused): the shires are then plain royal ones for that session, an
  office missing from them may still be on the map, and the log says so once. For the same
  reason the daily review takes no office for a changed patron in such a session: a see's
  officers keep their places though the plain drawing gives them to the Crown or a lay lord. A
  term that ran out, a house that is gone, a degree lost and war with the patron who gave the
  office still vacate it. An office the player holds is also a job: it lays duties on him, and
  two left undone in a row turn him out of it (see "Offices are jobs").
- **Offices are jobs** (see the section of that name): each office the player holds lays a duty
  every 14 days, done at its seat or in its shire within 10 days by a menu option there (courts
  with cases to judge, audits, food or men to hand over, walls to see to) or by a fight won in the
  shire. Done, it earns the patron's favour and the office's perquisites; neglected, it costs
  favour, and twice in a row the office.
- **People speak of it** (see the section of that name): the head of any house can be asked whose
  livery he wears, what manner of lord his lord is, who rules the shire, whether a place is going
  and what news there is; headmen and notables tell whose land it is. The talk of the shire
  remembers what happens to the houses and is told as news.
- **The muster** (see the section of that name): a lord at private war calls out his affinity and
  his men ride with him on the map. The player is summoned by his own lord and answers by riding
  to him, and as a lord calls out his own men from a settlement menu or in talk.
- **Things come to you** (see the section of that name): neighbours of different liveries fall
  out over a mill, a wood or the player's own manor; a messenger brings the quarrels that touch him
  (his man asks his maintenance, his holding is disputed, two houses come before his court), and
  lords' offers and houses seeking his fee, each answered there with its cost and what decides it.
- **Seen on the map** (see the section of that name): hovering over a lord's party or a
  settlement, and the encyclopedia's house and hero pages, show the affinity lines (livery,
  offices, officers, good lordship), and "Ask who holds office here" in a settlement menu lists
  its officers and vacant places, with a petition for one.
- **Inheritance**: your heir takes the manors in livery. He pays a relief (a year's rent) or serves
  the lord 20 days as a soldier ("1 of your manors awaits livery: pay the relief, or serve its lord
  as a soldier.", "2 of your manors await livery: ..."). An heir under 18 is in wardship until he
  comes of age. The heir
  of a titled house starts as a baron; any other heir loses a knight's or baron's degree and starts
  as an esquire. He is told the degree his house counts as, its title counted ("You succeed as
  duke." for a duke's house, though the ladder places him as a baron). The Estates page names the
  lord he would serve ("Serve Hastings as a soldier: 20 days still owed."), and so does the refusal
  while days are owed ("You still owe 20 days in Hastings's company.").

## People speak of it

What happens to the houses is talked of, and the player learns it, and much of what the ledger
shows, by asking people face to face.

- **The talk of the shire** is a log of the newest 60 rumours, saved with the campaign (a save
  made before it loads with none). Each rumour has its day, its kind, its houses, and the place
  and shire it is talked of in, read when it was spread, and the realm of its house (else of the
  other house, else of the shire's Crown). The weekly round adds the houses that took a lord's
  fee, changed livery ("They say Beaumont has left Willoughby's livery for Warwick's.") or gave
  it back, the heads of houses dubbed by their lords, the offices given and the manors bought,
  and once for each lord whose men left him because his name sank below 25 ("They say Willoughby
  is an ill lord to those who wear the badge, and they are leaving."). The daily round adds the offices that
  fell vacant, with whose gift each is now ("The bailiff's place at Kenilworth stands empty; it
  is Clarence's to give."); an office the map no longer has is not talked of, nor a house that is
  no more. The end of a private war adds the words of a barony kept or broken (a void one is
  not talked of). The player's own acts are talked of too: a livery sought, left or released,
  his dubbing, a house he retains or casts off, a house he dubs, an office he is given, grants
  or takes back, a manor he buys, a barony promised to him or by him, and a word he takes back.
  The duties add an officer turned out for neglect and a judgement sold (see "Offices are jobs"),
  and every muster called adds "They say Warwick has called out the affinity against
  Willoughby." (see "The muster"). One kind of rumour is spread at most 4 times on one day, and
  all kinds together at most 20, so one busy day never pushes the news of the days before out of
  the log. The numbers are in `RumourRules`. Every rumour goes through one door,
  `IRumourMill.Spread`, which logs a rumour it cannot write and lets it drop, so no round and no
  act of the player fails for the talk; the weekly round also spreads its talk only after the
  player's own tidings are told.
- **Any lord can be asked about himself.** The line "Whose livery do you wear, and what do you
  hold?" is offered before the head of any house who is not of the player's house, not a
  prisoner and not of a realm at war with his, whatever the player's degree; only the head is
  asked, for every answer speaks for the house. The lord names his lord ("I wear
  Warwick's livery."), or says he is no man's man or that he rules; the offices his house holds
  and of whose gift; how many houses wear his badge, three named and the rest counted; and how
  he and the player stand: "We wear the same badge, you and I.", "I am your man.", "And you are
  my man.", or, when their sides are at private war, "Your lord and mine are at feud. Mind how
  you ride." (each side is the house's lord, else the house). A lord who gave the player an
  office whose last duty was left undone ends on it: "You let your duty as Sheriff of
  Warwickshire lapse, and I have not forgotten it." (the player's own lord says it in his own
  answer instead, below; a see has no one to say it). From there the player can ask, and
  ask again, until "Enough of that.":
  - "What manner of lord is Warwick?" (or "What manner of lord are you?" of a lord with no lord):
    the name for good lordship in words, never the number, in five bands: an ill lord whose men
    are leaving (below 25, the leaving mark), a poor lord (to 39), a fair lord (to 59), a good
    lord (to 79), the best of lords (80 and up); whether his livery has room; and the fee he
    gives a man of the player's degree, or that he retains no man of it. The player's own
    retainer is asked "What do men say of me as a lord?" and answers to the player's face ("You
    are held a good lord to your men. Your livery has room for another house.").
  - "Who rules this shire?": for the shire the player stands in, its government and governor,
    its sheriff and its justice of the peace (or that the place stands empty), and the dominant
    house with the next two by power ("next comes" when only one follows), or the greatest three
    when no house rules; "Its sheriff's and its justice's places stand empty." when both do.
  - "Is there a place going for one like me?": at most three openings, one of each kind, the
    best kind first: a vacant office in the lord's own gift the player could ask for (the
    favour it wants, or that he has enough); the lord's livery, when he could retain the player;
    his company for wages, when enlisting with him now would be granted (the same bars as the
    request itself: a lord of a realm the player cannot fight for does not offer it); his lord's
    (or his own) private war with baronies to promise "to the knights of that livery who serve
    in it", told only to an esquire or a knight, as the way to a barony rather than a promise to
    the player; a vacant office of the shire
    in another's gift ("see Lancaster, whose gift it is"); and the cheapest manor of the shire the
    player could buy today, with its price and its holder. When the man to see is the lord
    himself he says so ("it is mine to sell, so speak to me of it"; "it is mine to give; speak to
    me of it"). An office counts when a petition would be granted or refused only for want of
    favour, so an office the player was turned out of for neglect is not told while its bar
    lasts. With nothing going: "None that I know."
  - **The player's own house** is never named to his face in any answer: "You are its sheriff.",
    "I wear your livery.", "of your gift", "2 houses wear my badge beside your own: Fitzhugh and
    Sutton.", "Your house is the greatest power there", "Warwick is your own land.", "Its other
    manors are held by Grey."
  - "What news of the affinities?": the newest rumour of the lord's realm, one of the shire they
    stand in first, that the player has not heard from anyone yet; the next on asking again; "I
    have heard nothing new." when there is none. Nobody tells the player of his own house's
    doings, whatever part the house has in the rumour (the lord a house left counts), nor of a
    house that is no more: such a rumour is counted heard and passed over (a see never falls).
    What he has heard is saved with the campaign.
- **Notables speak too.** A village headman or a town notable is asked "Whose land is this?" and
  answers for his settlement: what the player holds there himself first ("You hold Hall manor
  here yourself."), the lay lord, or the see on church land, who holds its manors (a village:
  three named, the rest counted), its bailiff, steward or constable, or that the place stands
  empty and whose gift it is, and the sheriff of the shire. "What news?" tells one rumour of his
  shire the player has not heard.
- **Your own lord and your own men.** To the lord whose livery he wears the player can say "What
  would you have of me, my lord?" ("my lady" to a lady): the lord says how his favour stands in
  words, what it opens next in the words of the Service page's lord row spoken in the first
  person ("I would promise you a barony in my feud. At 60 I would grant a manor."), and that the
  player's fee is paid, or that he is behind with his men's fees when he cannot show a week of
  them, and last, when an office of his gift had its last duty left undone, that he has not
  forgotten it. To the head of a house he retains: "How does your house fare?": its degree, its
  fee and whether the player is behind with his fees, and the last battle it won at his side when
  it is 30 days old or less.
- **Address by degree, and by sex.** One helper (`AddressWords`) hails everyone in the lines of
  this module (the talk and the muster; the duty and map lines hail nobody). A lord calls the player by what the player is, at
  the end of his first sentence: "fellow" or "good woman" for a commoner, "Master Harry" or
  "Mistress Joan" for a gentleman, "Harry" for an esquire, "Sir Harry" or "Dame Joan" for a
  knight, "my lord" or "my lady" for a baron or greater, by the degree the house counts as. Her
  own lord calls a man "my man" and a woman by her degree; a retainer calls the player "my lord"
  or "my lady". A lord or lady the player speaks to is "my lord" or "my lady" by the sex of the
  hero spoken to, filled in by the line's condition. A lady is never "my lord" nor "Sir". The
  game's own greetings are not changed.
- **Console.** `affinities.rumours` lists the talk of the shire, newest first, with each rumour's
  serial, day, kind, shire, realm, whether the player has heard it, and its sentence.
  `affinities.rumour_add <kind> <houseId> [otherHouseId|-] [placeId|-] [thingId|-]` stages a
  rumour through the same mill the rounds use (kinds: LiveryTaken, LiveryChanged, LiveryLeft,
  CastOff, Dubbed, OfficeGiven, OfficeTakenBack, OfficeVacant, ManorBought, BaronyPromised,
  PromiseKept, PromiseBroken, NameSunk, TurnedOutForNeglect, JudgementSold, MusterCalled; the
  fields each fills are listed on `RumourKind`); an id
  that names no house or see is refused. `affinities.talk <heroOrClanId>` prints every answer that
  hero (or the head of that house; another member of a house gets no lord blocks, as in the talk)
  would give the player now, one block per question; its news
  is looked at, not heard. Every line said in talk is also written to the mod's log as
  `Affinities talk: <speaker>: <words>`.

Left out: the lord whose livery the player wears still gives the game's own first-meeting lines.

## Power without ruling towns

Every shire has a government and a balance of power.

- **Government** decides who takes the farm of the shire (15% of its seats' taxes): the Crown in
  a royal shire, the palatine house in Lancaster and Chester, the see on church land, which no
  layman can buy. Configured in `src/technical-config/jurisdictions.config.xml`. A lord pays no
  farm to a governor he is at war with, and no douceur to a dominant house he is at war with; a
  see is at war with nobody, and a lord of another realm who is at peace pays as before. A
  `titleId` written twice or left blank makes the file be refused whole, like a village named
  twice: every shire is then royal, and the log says why.
  The ledger's Shires page tells a lord who pays the farm, under "The farm you pay", in which
  shires he pays it, on which of his towns and villages (three named, the rest counted; a place
  that yields no tax today stays named, though it pays nothing that day), to whom, and the rate.
  A town's tax is the game's daily town tax; a village's is the game's own daily village income,
  a fifth of the trade tax the village has gathered, which is what its lord collects that day.
  So the farm follows the village's real daily yield, which varies from day to day with the trade
  its villagers have done, and is small just after a siege, before they have traded again.
  The clan finance line reads "Farm paid to the shire's governor".
- **Church land**: nine sees are configured, over ten church shires. Durham is the one
  palatinate of the Church: the bishop holds his whole region as a county palatine, and the
  ledger calls it "Palatinate of the Church" (`palatinate="true"` on its entry). The other nine
  shires read "Liberty of the Church". Three
  of them are one seated title each, carved out of the shire around it, which keeps its lay
  government: the Liberty of St Edmund (the Abbot of Bury St Edmunds, out of Suffolk), the
  episcopal burgh of St Andrews (out of Fife) and the regality of Glasgow (out of Clydesdale).
  The see takes the farm the Crown took before, gives the sheriff's and justices' places of the
  liberty, and the manors of its villages have no lay lord and are not for sale. The house that
  holds the seat keeps it, and the steward of its town or the constable of its castle still
  answers to that house. The bailiffs of its villages answer to the see (see church bailiffs
  below). An
  entry names a region, a shire or one seated title; only the last makes a carve-out, and a
  seated title under a carved one stays in the shire around it. A campaign begun before a liberty
  was added takes the new shire, farm and offices at once, but the manors it had already surveyed
  stay lay land: they keep their lord, pay rent and can be bought.
- **Lay villages of a carved liberty**: a carved liberty takes its seat and every village the map
  binds to it, and some of those were never church land. `layVillages` on the entry names them,
  and they go back to the shire the title was carved out of. St Andrews gives back Cupar, the
  royal burgh where the sheriff of Fife sat, and Dirleton, a lay barony
  (`dadg_sco_cupar_village`, `dadg_sco_dirleton_castle`): the liberty is now the burgh alone, and
  the two villages are seats of the Sheriffdom of Fife. They are lay land under the Crown's
  shire: their manors are surveyed as lay, their bailiffs are counted in Fife, the Crown and not
  the see farms them, and no offering is taken there. The lord of St Andrews still owns them and
  gives their bailiffs' places. A village named there that is not bound to the liberty's seat is
  logged once and stays where it is, and so do the lay villages of an entry that is not a carved
  liberty. In a campaign already begun the shire, the farm, the bailiffs' offices and the
  offering change at the next load; manors already surveyed as church land stay church land.
- **Church bailiffs**: the bailiff of a village on church land is in the gift of the see of its
  shire, not of the lay lord the village is bound to. The land has no lay lord, so its bailiff is
  the bishop's or the abbot's man. Church land means here what it means for the manors: a village
  that is a seat of a church shire, as the shires are drawn today. So this covers the villages of
  Durham, of the three carved liberties and of every village liberty. Cupar and Dirleton are lay
  villages of Fife, and their bailiffs stay with the lord of St Andrews. The steward of a town
  and the constable of a castle are not changed: they answer to the lord of the seat, on church
  land too.

  What follows for a church bailiff's place:
  - The Offices page reads "In the gift of the Bishop of ...". The petition asks favour with the
    see (15) and costs favour with the see (7). Favour with the lay lord counts for nothing, and
    a war with him does not bar the petition.
  - The see pays the fee, out of what it earns: the charge is set against its farm and the rest
    goes to its treasury. The lay lord of the village pays nothing. A see pays no more than the
    day's takings and its treasury hold: when they fall short, every fee of that see is cut in
    the same proportion that day, down to nothing, and the treasury never goes below nothing. The
    Offices page then shows such a fee as "up to 1600 a year". A treasury an old save left in
    debt is filled from the farm before fees are paid in full again.
  - The bailiff serves at the see's pleasure. He can resign. Nobody takes the place back from
    him, and it does not fall vacant when the village changes its lord or when his house goes to
    war with that lord, since a see is at war with nobody. Like every office the player holds, it
    is a job too (see "Offices are jobs"): two duties left undone in a row turn him out of it.
  - The lay lord no longer has the place in his gift: it is not listed under "Offices in your
    gift" for a player who owns the town or castle, and he can neither give it nor take it back.
  - A see appoints nobody unasked. So a church bailiff's place stays vacant until the player
    petitions for it, as the sheriff's and the justice's places of a liberty do. No lord's house
    is given one by the weekly round of offices.
  - In a campaign already begun, a bailiff whom the lay lord appointed keeps his place. At the
    first load he holds it of the see from then on: the page reads "By grant of the Bishop of
    ...", the see pays him and the lay lord stops paying. The log line "Affinities mustered"
    counts the officers the sees kept.
- **Village liberties**: six more church shires are villages that the map gives no title of
  their own, each bound to a lay lord's town or castle. A `VillageLiberty` entry in the same
  file makes a church shire of each, with the villages it names for its only seats:

  | Liberty | See | Village | Taken out of |
  |---|---|---|---|
  | Isle of Ely | the Bishop of Ely | Ely Cathedral, bound to Bury St Edmunds | the Liberty of St Edmund |
  | Hexhamshire | the Archbishop of York | Hexham Abbey, bound to Newcastle upon Tyne | the East March |
  | Soke of Peterborough | the Abbot of Peterborough | Peterborough, bound to Fotheringhay | Northamptonshire |
  | Liberty of St Albans | the Abbot of St Albans | St Albans, bound to Berkhamsted | Essex and Hertford |
  | Islandshire | the Bishop of Durham | Lindisfarne Priory, bound to Bamburgh | Northumberland, in the East March |
  | Regality of Arbroath | the Abbot of Arbroath | Arbroath, bound to Dundee | Fife, Gowrie and Angus |

  A village is in one shire only, so the liberty's village is left out of the shire of the seat
  it is bound to. Its manors are church land. The see gives the sheriff's and the justice's place
  of the liberty, takes offerings at the village and keeps favour like any other patron. What it
  earns is small: the farm of a single village, 15% of that village's tax. The lord of the town
  or castle still owns the village and draws its tax. Its bailiff's place is the see's to give.
  None of the six is a march or a palatinate, so Hexhamshire and Islandshire have no warden of
  their own. Islandshire was a detached part of the bishop of Durham's palatinate: it is under
  the same see as Durham, `see_durham`, so one favour and one treasury serve both, but it reads
  "Liberty of the Church" as the other village liberties do. Their sheriffs read
  "Sheriff of Ely", "Sheriff of Hexhamshire", "Sheriff of Peterborough", "Sheriff of
  Islandshire", "Sheriff of Arbroath" and "Sheriff of the
  Liberty of St Albans": a shire called a liberty keeps its whole name, so St Edmund's is the
  "Sheriff of the Liberty of St Edmund". A village the map does not have, or a settlement that
  is not a village, is logged once and left out; a liberty left with no village is not drawn,
  and neither is one whose id is already the id of a title.

  In a campaign already begun the new shires, their farm, their sees and their offices appear at
  the next load. The village's bailiff moves to the liberty with whoever holds the place, and he
  holds it of the see from that load on. The new sheriff's and justice's places start vacant and
  stay so until the player petitions the see. The
  manors keep what they were when they were surveyed: those of Peterborough, St Albans,
  Hexham Abbey, Lindisfarne Priory and Arbroath stay lay land, and those of Ely Cathedral stay
  church land where the campaign began with the Liberty of St Edmund, lay land where it began
  before it.
- **Power** is counted per house from its manors, offices, seats and palatine right, plus half
  the power of the houses it retains. A house with 35% of a shire and a clear lead dominates it
  and draws douceurs from the others, whoever holds the castle.

## Offices are jobs

An office is held by doing it. Each office the player holds lays duties on its holder, one open
duty per office at a time, done by an act in the world at the office's seat or in its shire. AI
holders are taken to do their duty: no duties are raised for them.

- **The cadence.** The first duty of an office is laid 3 days after it is taken, the next 14 days
  after the last was laid, and each must be done within 10 days. The player is told on the map
  when a duty is laid ("Your duty as Sheriff of Warwickshire: hold the county court at Warwick,
  before 12 March. Ride there and take it up from the town's menu. Done, it earns 4 favour with
  York and 600 denars; left undone, it costs 6 favour.") and once more 2 days before it lapses
  ("2 days remain to hold the county court at Warwick, your duty as Sheriff of Warwickshire.").
  The message says how the duty is taken up: from the town's, castle's or village's menu, or, for
  a duty of the field, "Find a band in the shire and beat it."; the walls' message adds "Paying
  for the repair yourself costs 1,000 denars." The Offices page lists each open duty directly
  under the office it belongs to: "Duty: hold the county court at Warwick", with its day, what it
  earns and what leaving it costs.
- **What the duties are.** Two per office, laid in turn:

  | Office | First | Second |
  |---|---|---|
  | Bailiff | hold the manor court at the village (a case) | see the lord's rents gathered there |
  | Steward | audit the accounts at the town | victual the household: hand over 20 measures of food there |
  | Constable | strengthen the garrison: leave 10 men in the castle | see to the walls: pay the 1000 denars of the repair, or report the cost |
  | Justice of the peace | hold the sessions of the peace at a town of the shire (a case) | keep the peace: beat a band of ten or more outlaws in the shire |
  | Sheriff | hold the county court at a town of the shire (a case) | take an outlaw: beat a band of ten or more outlaws in the shire |
  | Warden of the Marches | ride the march: beat a band of ten or more outlaws or of a realm at war with his in the shire | leave 10 men in a castle of the march |

  A bailiff, steward or constable does his duty at his own seat. The sheriff and the justice sit
  at a town of the shire, or a castle where it has none; the warden's castle is one of the march.
  A place under siege, being raided or lying looted, or held by a house at war with the
  player's is not drawn. Which place, and the case at court, are drawn when the duty is laid and
  kept with it, so looking again or loading a save never changes them. A court with no house to
  be at law there, a march with no castle, or a duty whose every place is hindered gives way to
  the office's other duty.
- **Doing it.** While a duty is open its town, castle or village has a menu option, "Hold the
  county court (your duty as Sheriff of Warwickshire)": one option for each open duty there, two
  at most (a house holds two offices at most), the soonest due first. A duty laid, done or lapsed
  while the player stands in that settlement's menu adds or takes away its option at once
  (`GameMenuManager.RefreshMenuOptions`). The option opens a window that sets out the duty and
  its case; each way of doing it is labelled by its act alone ("Hand over 20 measures of food"),
  a closed one greyed with a short reason in brackets ("(you carry 7)"), and what each way costs
  and earns is in the way's hint, shown when it is pointed at, with the full reason when it is
  closed. The window's text is the matter alone: the game's window has a fixed height, and a
  long text leaves the list of choices no room. "Not now" leaves it open. Every way pays the office's
  perquisites: 150 denars for a bailiff, 400 for a steward or a constable, 300 for a justice,
  600 for a sheriff or a warden.
  - The audit: "The accounts are short." "Make good the shortfall yourself" costs 300 denars
    from the purse (greyed when it is lighter) and earns 4 favour with the office's patron; "Name
    the clerk who took it" costs nothing and earns half the favour (2), and the place's notable,
    or else the house holding the place (never the player's own or the patron's), thinks the
    less of the player (relation -5, "A shortfall laid on the clerk who took it"); "Take your
    pickings from the rolls" pays the perquisites twice over and earns no favour.
  - The rents: "Remit the rents of the poor" costs 2 favour with the patron ("The rents of the
    poor remitted") and the village's notable thinks the better of the player (+5); "Gather all
    the rents due" earns 4 favour; or take the pickings, as at the audit. Pickings are a corrupt
    act and count toward the same habit as a sold judgement (below); the option warns of it, and
    names the -8 when this time would make the habit.
  - Food and men: as many as asked, from the party's baggage (food items, not livestock) or its
    healthy common soldiers, the least seasoned (lowest tier) first, never a companion or any
    other hero, a wounded man or a prisoner ("Leave your 10 least seasoned men"). The option says
    how many are asked and how many the player has, and is greyed with the reason when he has too
    few. Food goes into the town's stores; men join the garrison, which is raised for a castle that
    has none yet, as the game raises one when troops are left there. Done, 4 favour.
  - The walls: pay the repair yourself (1000 denars, greyed when the purse is lighter) for 4
    favour; the sum goes into the place's building reserve (`Town.BoostBuildingProcess`, the
    reserve its owner fills from the management screen), which speeds its works in hand. Or
    report the cost to the patron: the walls are left as they are, the perquisites are paid, no
    favour. Both options say so. With no patron (an office in the player's own gift) there is
    nobody to report to, and only paying is offered.
  - A duty of the field is done by a fight won inside the office's shire (the nearest
    settlement's shire) over a band that counted at least 10 healthy men when the fight began
    (`OutlawBandAtLeast`), alone or inside another's army: bandits for the outlaw and the peace,
    bandits or a realm at war with the player's for the march. One fight does one duty, the one
    due soonest, and a fight that does a duty earns no "peace kept" deed besides: one fight, one
    reward. It has no menu option; the map tells it done.
- **Cases at court.** A case sets two houses that hold manors or offices there at law over a thing
  (the mill, the wood, the bounds of their lands, a wardship, the fishery), or a house against
  the commons of the place when only one is there (the common, the rents, the mill), and says
  with whom the right seems to lie. At a manor court the houses are those holding manors at the
  village and its lord; at the sessions and the county court those holding manors or offices in
  the shire. The player's own house is never a party, nor is the office's patron: he is not
  judged by his own officer. A case is never over the same thing as the office's last case, nor,
  where the shire has another town, at the same place (the cycle keeps both). When nobody is left
  to be at law, the tenants of two villages of the shire are at law over the common they share,
  the wood between them or the bounds between their lands; when one house alone is left, a draw
  decides between it and the tenants. With no house and fewer than two villages the court gives
  way to the office's other duty. Tenants have no lord to lean and no house to move: finding as
  the right lies is a duty done (+4); finding against it, for a gift of 100 denars in kind, is a
  corrupt act like any sold judgement, but moves no house's regard and sets no tongue wagging.
  - Find as the right lies: the duty is done in the patron's sight (+4 favour), and the loser
    thinks the less of the player (relation -5 with the head of his house).
  - Find for a house against the right: the judgement is sold. That house pays a douceur of up
    to 500 denars from its head's purse (when he has no gold, the choice says the house "offers
    you nothing for it", and the judgement is sold all the same) and thinks the better of the
    player (+5), the loser the less (-5), no favour is earned, and the talk of the shire hears of
    it ("They say the Sheriff of Warwickshire packed the jury for Beaumont."). When 2 of the last 4
    duties of that office were done corruptly (a judgement sold or pickings taken), this one
    counted, the patron hears of it too: -8 favour ("Known to be corrupt in office").
  - Find for the commons against the right: mercy. Nobody pays, no favour, no talk; the house
    thinks the less of the player.
  - When one party is on the side of the player's own lord (his own house, or a house of his
    livery) and the other is not, the lord leans: a second map message when the duty is laid
    ("Beauchamp lets you know that Beaumont, who wears the same badge as you, should win at the
    county court.", or "his own house is at law" when it is his), and the case says so. Finding
    for that side earns the lord's favour (+5, "Your lord's man upheld at law", or "Your lord's
    own cause upheld at law" when the party is his own house), whatever the right; finding against
    it costs it (-5, "Your lord's own cause found against at law" for his own house). The Crown's
    justice or one's lord. The lean is
    weighed again when judgement is given: if the player no longer wears that lord's livery, or
    the party is no longer his man, it is an ordinary case and the window says nothing of him.
  A case is made from two house ids (or one and the commons), a thing and a place
  (`CourtCases.Make`), and `JudgeCaseUseCase` does not ask where it came from, so a quarrel
  between houses can be brought to court as it stands.
- **Neglect.** A duty not done by its day costs 6 favour with the patron ("A duty of office
  neglected"). A second neglect in a row turns the player out of the office for neglect: it falls
  vacant as a patron's take-back empties it, but the patron's name for good lordship is not
  blamed for turning out a neglectful man, and the talk of the shire says so ("They say York has
  turned Beaumont out of the place of Sheriff of Warwickshire for neglect."). For a year
  (`DutyRules.BarredForNeglectDays`, 84 days) that patron will not hear the house for that office:
  a petition is refused ("York turned you out of it for neglect, and will not hear you for it
  until <date>."), and no lord tells of it as a place going. Another office, or the same office
  in another patron's gift, may be asked for at once. Until the next duty
  of the office is done the patron says so to the player's face, in one sentence at the end of
  an answer he gives anyway ("You let your duty as Sheriff of Warwickshire lapse, and I have not
  forgotten it."): the player's own lord in "What would you have of me", any other lord in his
  answer to "Whose livery do you wear" (see "People speak of it"). A see has nobody to say it. A
  duty done clears the count. A duty that could not be done when it lapsed is not neglect, and
  the map says why. The player a prisoner: the same duty is laid again for another 10 days. Its
  place under siege, being raided or lying looted, or held by a house at war with his: it is set
  aside without blame and the next is laid in its turn, at a place drawn afresh, so a lost place
  does not come back for ever. A duty of the field when no band of 10 or more (outlaws, or for the
  warden enemies too) is abroad in the shire as it lapses: it is discharged without blame, favour
  or perquisites ("No outlaws were to be found in Kent; your duty as Sheriff of Kent is discharged
  without blame, and without its perquisites.").
- **Whose favour.** The patron who gave the office, else whoever has it in his gift today; the
  player's own house is never its own patron. Favour is the player's hero's, so an heir who
  takes the house earns his own; the heir does not inherit the offices (succession empties them),
  and their duties go with them.
- **Offices lost and got back.** Whenever an office is emptied or given to another house
  (resigned, taken back, turned out, lost at succession or by the daily review), its open duty,
  its cycle and its count of neglects are dropped at once, without a word (the office register
  tells the duties through `IVacancyWatch`). An office lost and got back, even on the same day,
  starts its duties afresh: the first 3 days after it was got back, no neglect counted from
  before. A save made before duties loads with
  none: each office held lays its first duty 3 days after the first daily round.
- **Saved.** The open duties (their place and case included), each office's cycle (next duty,
  which kind is next, neglects in a row) and the last 20 duties of each office, corrupt or not,
  are saved with the campaign (`AffinitiesDuties`, `AffinitiesJudgements`; a save with the older
  roll of judgements loads with none). The cycle keeps the thing and the place of the last case,
  and a case says whether it is between tenants; an older save loads without them. The bars of
  neglect are saved as `AffinitiesPetitionBars`; an older save loads with none.
- **Told when done.** The map message names every change the duty made: what the player gave,
  what he received and from whom ("You receive 1100 denars: 600 from the office and 500 from
  Clinton."), the patron's favour ("rises by 4, to 34", "falls by 2", "does not move; it stands
  at 30"), the lord's favour when he leaned, and each house or notable that thinks the better or
  the less of him ("Clinton thinks the better of you (+5).").
- **The numbers** are in `DutyRules`: the cadence (3, 14, 10, warned 2 days before), favour
  (+4 done, -6 neglected, 2 neglects lose the office, +5 and -5 over the lord's man, -8 for the
  habit), the habit (2 corrupt of the last 4 of the office), the douceur (500), relations (+5,
  -5), the food (20), the men (10), the repair (1000), the band (10), the shortfall (300), the
  clerk named (+2), the rents remitted (-2), the tenants' gift (100), the bar of neglect (a
  year), and the perquisites by office. The deed tariff reads its duty
  deeds from the same rules.
- **Console.** `affinities.duty_lay <officeId> [kind]` lays a duty of an office the player holds
  now, the next in turn or the kind named (HoldManorCourt, GatherRents, AuditAccounts,
  VictualHousehold, StrengthenGarrison, SeeToWalls, HoldSessions, KeepThePeace, HoldCountyCourt,
  TakeOutlaw, RideTheMarch, StrengthenMarchCastle), and prints the map message; an office the
  player does not hold, or a kind that cannot be laid now, is refused. `affinities.duties` lists
  each cycle (next duty, turn, neglects in a row) and each open duty with its place, its day and
  the window it would open, one "Choice <id> | <words> | open" or "closed: <reason>" line per
  way. `affinities.duty_do <officeId>` prints that window; `affinities.duty_do <officeId>
  <choice>` does the duty that way (Faithfully, TakePickings, HandOver, Pay, Report, ForFirst,
  ForSecond, MakeGood, NameTheClerk, RemitRents, or Fight for a duty of the field) and prints
  what the map says.
  `affinities.duty_lapse <officeId>` lets the open duty lapse now, as the round does on its day,
  and prints Neglected, TurnedOut, Hindered or SetAside with the message. A duty laid, done or
  lapsed from the console closes that duty's window if it is open, and refreshes the settlement
  menu the player stands in. Every message also goes to the
  log as `Affinities tiding: ...`, the window as `Affinities tiding: <title>: <text> <choices>`.
- **Where the code is.** Rules in `Bannerlord.Affinities.Domain/Duties`; the saved state in
  `Registry/DutyRegistry.cs` and `Registry/JudgementRoll.cs`; the words in `Affairs/Duties`; the
  round in `Behaviours/DutyRoundCampaignBehavior.cs`, the fight in
  `Behaviours/DeedsCampaignBehavior.cs`, the menu in
  `Behaviours/DutyMenuCampaignBehavior.cs`, the rows in `Ledger/DutyRows.cs`, the console in
  `Cheats/DutyConsole.cs`, the wiring in `DI/DutyRegistrations.cs`.

Left out: AI officers do no duties and never neglect or sell justice, so the talk of the shire
hears only of the player's. The patron speaks of neglect only while the last duty stands
undone, and says nothing of a judgement sold or of the lord's man upheld. A case is drawn among the houses
there, not out of a quarrel yet. The relation moves are the game's own and show its own notice.
Victualling feeds the town's food stores, not a castle's (a steward's seat is always a town).
There is no menu option for a duty of the field, and a fight won counts only for the shire of the
settlement nearest to where it was fought; whether a band is abroad is read only as the duty
lapses. A duty laid at a place that later changes hands to a lord at war with the player is
excused only when it lapses, not withdrawn at once. The walls' money speeds whatever the place is
building, as the game's own boost does; it does not mend a breach.

## Lords use it too

Not every house is a knight's. When a campaign starts, the head of each lesser house is placed as
an esquire: in DADG, a house of a realm that holds no title and no town or castle (19 of the 91
houses of the four realms in the clan data). Every other house is a lord born, a knight's house
or greater by its titles. An esquire's house is retained for 2000 a year, a knight may take one
into his livery, and it is offered no barony until its head is knighted. A campaign begun before
this rule keeps its houses as they stood: nothing is placed again and nobody is demoted.

A battle that a retained house wins on the same side as its lord is written down, one line per
house, when a house of the map was on the losing side. Beating bandits is not written down: it
makes no knight. Each week a lord who is a knight or greater dubs the head of every
esquire's house of his livery that won such a battle in the last 30 days: the head is a knight,
the house reads as a knight's house, its fee is re-rated to 3500 in the same round, and the lord
is thought a better lord for it (3 points). When the head of a house dies, the new head takes his
place as an heir would: an esquire's heir is an esquire, and the heir of a man who was dubbed is
an esquire again, for knighthood is not inherited. A lord born is followed by a lord born.

Affinities are seeded from feudal allegiance when a campaign starts. Every week lords retain
willing lesser houses (a house that leaves its lord, for whatever reason, gives back the offices that lord gave it and
keeps what it holds of others; a man who walks away of his own will also loses the favour he had with that lord, so he
cannot ask for the same office back the next day), fill vacant offices with their own men (a lord with no man of his own turns to the gentry of the
shire, the houses that lord over its seats, and among those to a house that wears nobody's livery
before another lord's man), and buy manors, only in villages of their own realm (the realm of
the village's lord; a house of no realm buys only where the lord is of none). A patron never gives an office to a
house of greater degree than himself, so a king is not made a baron's constable; a house of equal
or lesser degree can be. The house that rules a realm counts as a king's whatever titles it holds,
so no ruler is taken into a subject's livery or office. A house that serves nobody takes the fee of the lord of its realm with the
best name for good lordship. No house, whether it serves nobody or would change lords, takes the
fee of a lord whose name is below 25: it would leave him at the
next review anyway. A house already retained leaves its lord for another lord of the same
realm whose good lordship is at least 10 points above his, if that lord is of greater degree, is
liked and is not an enemy or a loop; a smaller difference changes nothing. At most 3 houses change
lords in one week, and the player's house is never moved or chosen as a lord, though a house
retained by the player's house may leave him. No lord takes more houses into his livery than a man
of his degree can fee: a king 24, a duke 14, an earl 9, a baron 5, a knight 2, anyone lower 1. A lord
whose livery is full is passed over, both by a house that serves nobody and by a house that would
change lords; the house then takes the next best lord with room, or stays as it is when there is
none. Houses already beyond the limit when the campaign opens are not sent away.

A lord's good lordship rises with battles and wars won and promises kept, and falls with defeats
and broken words; below 25 his retainers leave him. A retainer whose house is sworn to a realm also
leaves a lord who is not of that realm, or of none; this costs nobody his name, the offices the
lord gave come back, and a promise of a barony does not hold the house (the promise itself
stands). An indenture also ends when the two houses are at war, be it a war of their realms or a private one, whether or not the retainer is sworn to a realm; the offices come back and nobody loses his name. A retainer of no realm is otherwise left alone, and so is one who only serves a realm for pay: a
soldier taken into his lord's realm as a mercenary keeps the indenture he has with a lord of
another realm. A retainer who has come to stand above his lord in degree leaves him on the same
terms, promise or no promise; a retainer of his lord's own degree stays, for a man his lord
raised stays his man. At the same weekly review every indenture is
re-rated to the fee of the retained house's present degree, up or down: a knight made a baron
draws 5000 a year from then on. When it is the player's own fee he is told ("Basset raises your
fee to 5000 denars a year, as befits a baron.", or "lowers" on a fall). A lord cannot cast off a house while the head of that house holds
his open promise of a barony; the house itself may still walk away. In a week in which nothing changed in his affinity, the player is told what it costs him ("Your 2 retainers keep your livery. Their fees come to 336 denars a week."); a week with a retainer joined, gone, dubbed or re-rated, or with fees unpaid, has its own tidings and gets no such line. Nor does a week in which any indenture of his was sealed in the last 7 days (even by his own hand on the Affinity page), or in which the retainers he keeps or their fees differ from the weekly round before (the first round after a new game or a load only remembers them). Each week a lord whose head cannot show one week of
all his retainers' fees in gold loses 3 points; no gold is taken for it, the fees themselves are
drawn in the daily accounts. The lords' own battles move it by 2, a town
or castle won adds 4 and one lost takes 4 away, and the head of the house being taken prisoner
costs 5. A lord who gives an office to one of his own retainers is thought a better lord for it
(3 points), though no more than three such gifts count in one week for any one lord, whether
the weekly round or his own hand gives them; an office
given to a house of the shire's gentry who is not his man earns nothing. Each week every name
fades one step back towards the middle (50), so that a good name must be kept up by new deeds
and a bad one can be lived down. The player's name fades with the rest, also while he is a
mercenary or of no realm. Retained houses, the player included, follow their lord into his
private wars.

The player's own indenture is looked over with the rest. Whether his lord's name has sunk too low
is his to judge, so that never ends it. It does end, with a message on the map, when he is sworn
to a realm his lord is not of (serving a realm for pay, as a soldier does, is not being sworn to
it), when he stands above his lord or rules a realm, and when his lord's house is no more. Any indenture ends, with nobody judged, when the retainer's house or the
lord's is destroyed. A destroyed house also loses its offices at the next daily round, is passed
over for new ones, and its manors go back to the lord of each village.

## The player as a lord

No house picks the player for its lord in the weekly round, and the round leaves the offices in
his gift vacant. He does both himself, from the ledger.

- **His own name** (Affinity page, first row under "Your affinity", for a house that could retain
  anyone): "Your name for good lordship", as "N of 100", with what raises and lowers it.
- **Retaining** (Affinity page, "Houses that would take your fee"): a house is listed when the
  weekly round would let it take his fee. It is of his realm and of lesser degree, is not his
  enemy, does not dislike him, and his livery has room at his degree. A house that serves another
  lord is listed only when the player's good lordship is at least 10 points above that lord's, and
  no house is listed while his good lordship is below 25. When nobody is listed the page says
  why: he is of no realm, his livery is full, his name is below 25, or houses of his realm think
  too ill of him, or, for a man below a knight with no gentle house of his realm beneath him, that
  he has nobody to retain: "A lord retains gentle houses of lesser degree than his own, and no house
  of your realm stands below an esquire's. A knight may retain an esquire's house." (nothing then
  of his name). Then the page names the houses that only their ill will keeps away, three at
  most and the rest counted, and what would mend it: "Percy, Neville, Grey and 2 more think too
  ill of you: their heads' relation with you must rise to 0 or more." (0 is the relation the
  rules ask of a willing house). When none of
  those is the reason it says where his name stands and what raises one ("A name rises with
  battles and wars won, a seat taken, a word kept and your own men rewarded."), and, when a house
  is kept away only by its present lord's name, the lowest name that would win a house today
  (that lord's name plus 10): "Your name for good lordship stands at 50: a house that serves a
  lord would leave him for you at 62."
  "Retain" seals the indenture for the yearly fee of the house's degree; a house that comes over
  from another lord gives back the offices that lord gave it, and the reply says so as the
  dismissal does: "They give back the livery of Courtenay and the 2 offices Courtenay gave them."
  To retain a house by his own hand
  he must hold one season of its fee in gold (21 days of the year's 84: 250 for a gentleman, 500
  for an esquire, 875 for a knight, 1250 for a baron). The gold is shown, not taken, and a house
  he cannot pay yet stays on the list. Each week he is told when more houses than the week before
  would take his fee. The count is taken in the first hour after the weekly round, when the names
  have faded and the houses have changed lords, so it counts the houses the page lists.
- **Paying them**: the fees leave his purse day by day. Each week that he holds less gold than one
  week of all his fees, his good lordship falls by 3 and he is told so. Nothing else happens until
  his name sinks below 25, when his retainers leave as they leave any lord.
- **Leaving the realm**: at the next weekly round every retainer whose house belongs to a realm
  leaves him if he is no longer of it, and he is told why. His good lordship does not change.
- **Offices given up**: whenever a retainer leaves him, for any reason, a second tiding names what
  it gives up of his gift: "Beaumont gives up the office of Constable of Sherborne Castle.", or
  "Beaumont gives up the 2 offices you gave them." when there are more.
- **Dismissing** (the "Dismiss" button beside each of his retainers): the house gives back his
  livery and the offices he gave it, and the reply names them ("They give back your livery and the
  office of Constable of Sherborne Castle."), and his good lordship falls by 5. A house whose head holds
  his open promise of a barony cannot be dismissed: its row has no button and says so, until he
  takes his word back or the war settles it.
- **Dubbing** (Affinity page, under his retainers): an esquire's house of his livery that won a
  battle on his side within 30 days gets a row of its own with the button "Dub knight".
  The battle must have been won over a house of the map: a fight with bandits does not
  count. He must be a knight himself; no favour is asked. The head is knighted, the house reads
  as a knight's house from then on, his good lordship rises by 3, and at the next weekly round
  the fee is re-rated to a knight's (3500) and he is told. Until then its row says so: "A knight's
  house now: at the next weekly round its fee becomes a knight's, 3500 a year." (any retainer whose
  degree has changed since its fee was set reads the same, by its new degree). Until the house can be dubbed its
  retainer row says why: "no battle won at your side in the last 30 days, so no knighting yet",
  or "only a knight can make a knight". The weekly round never dubs for him.
- **Offices in his gift** (Offices page): the offices of the seats he lords over, and of a shire
  he governs. Where the page lists such an office among the shire's, it reads "In your own gift."
  with no favour figure and no petition. The bailiffs of villages on church land are not among them: they are the see's. A
  vacant one shows up to three houses he could give it to, his retainers first, then
  the gentry of the shire who wear nobody's livery, then the gentry in another lord's livery (the
  row names that lord), under the same bars the lords apply. The office is named once, with its
  fee, on the row of the first house; the rows of the others are titled "Or give it to another
  house", each with its own Grant button, so one office does not read as three. Giving an office to his own
  retainer raises his good lordship by 3, for the first three offices his men are given in a week
  (a week ago or less, the weekly round's gifts counted with his own). "Take back" empties an
  office he gave and costs him 4, so giving and taking back never raises his name. A retainer who
  could take none of the vacant offices is named in a last row, "Retainers not offered", with the
  reason ("Berkeley holds 2 offices already.", "is at war with you", "is of greater degree than
  you", "is of too low a degree for the offices vacant in your gift"). When a seat passes to
  another house the offices he gave there leave his gift and fall vacant at the next daily round,
  and he is told in one tiding: each office and its holder when there are three or fewer ("2
  offices of your gift have passed from you with their seats and fall vacant: Steward of Newcastle
  upon Tyne, held by your retainer Berkeley; Bailiff of Craster, held by your retainer Blount."),
  and past three their count, their places and the retainers who lost what he gave them.
- **Promising a barony** (Affinity page, while he leads a side of a private war): under his
  retainers, each knight's house of his livery gets a row that names the barony of his enemy's
  that he could award, with the button "Give your word". The word is given to the head of the house and no favour is asked
  or spent. A house of any other degree is not offered one, nor a head who already holds a lord's
  open promise. One barony carries one promise: once his word for it is given he has nothing left
  to promise on that war, until he takes that word back. A house whose word he took back is not
  offered his word again on the same war, and its own row says so ("They will not take your word
  twice in one war."). He weighs every private war he leads, in the order of their ids, and gives
  his word on the first whose enemy holds a barony of his realm not yet promised. When he has a
  knight's house to promise but no barony,
  one row "No barony to promise" says why: his one barony is already promised, or his enemy holds
  no baron's seat that he could give away (holding the title without its seat is not enough, and
  a barony whose seat a house of another realm holds is none of his to give).
- **What the word buys**: while the promise is open the house holds to him. It does not leave when
  his good lordship sinks below 25, and it does not come over to a lord with a better name. The
  same holds for any lord whose open promise is held by the head of a house he retains. A player
  who holds a lord's promise can still leave that lord.
- **Taking it back** ("Your word given", "Take it back"): the promise is broken, the house
  is left a claim to the barony, his good lordship falls by 15, and the house is free to leave.
- **When the war ends**: if he wins, his word is kept whenever the barony can be granted, however
  low his name (another lord must stand at 40 or more). The head of the house is granted the
  barony and raised to baron, and the player's good lordship rises by 5. If the barony cannot be
  granted the promise is broken as above. If he loses, or the war ends with no winner, the promise
  is void and nobody is judged. He is told the outcome of each promise he gave. A barony is
  given only to a living man, and only while its seat is the lord's own or still held by the
  house he beat. A promise that cannot be kept through no doing of the lord is void, with nobody
  judged and no claim left: the promised man is dead with no heir holding the word, or a third
  house holds the seat. The player is told so on either side ("cannot be given, through no fault
  of yours"). A word is broken, with the judgement and the claim, only for a barony the lord
  could give and did not. A promise follows the head of the house, so when the head dies his
  heir holds it, the player's heir included. A private war that ends with nothing settled, as
  when one of its lords goes over to another realm, voids its promises at the next daily round,
  as a white peace does.
- **Only a barony of the lord's own realm**: a baron holds of the realm his barony lies in, and a
  lord's man stays in his lord's realm, so a lord promises only a barony whose seat a house of his
  own realm holds (or nobody does). Real private wars are fought only between houses of one realm,
  so this bars nothing in play; it guards a war staged across realms by console. A lord who leads
  several private wars weighs them all when asked for a promise: he promises from the first enemy,
  by war id, who holds a barony of his realm; with none, he answers on the war that tells most, an
  enemy who holds only the title his house is known by and no other title, which is never promised
  ("His enemies hold only the lands their houses are named for, and those are not his to promise."
  when he is at feud with two or more houses and every one is such, else "<House> holds only the
  lands the house is named for, and those are not his to promise."), else an enemy whose barony
  lies abroad (the refusal about another realm), else his first war ("His enemy holds no barony he
  could give you."). A lord asked for
  such a promise refuses before favour is weighed ("Courtenay's lands lie in another realm, and no
  barony there could be held of him."), the player has no such barony to give his word for, and a
  settlement gives none. An open promise whose barony comes to lie in another realm is void at the
  next daily round, with nobody judged and no claim left, and the player is told ("Lindsay cannot
  give you Barony of Okehampton: it lies outside his realm. His word to you is void.").
- **The new baron** stays in his livery while he is of the player's own degree or lower: a man
  his lord raised stays his man. At the next weekly round his fee is re-rated to a baron's, 5000
  a year, and the player is told. A retainer who comes to stand above the player leaves him at
  the weekly round, and the player is told; his good lordship does not change and an open promise
  does not hold such a house. A new indenture between equals would be refused, so if a house of
  his own degree ever leaves him he cannot retain it again until he outranks it.

## Where the code is

- `Bannerlord.Affinities.Domain`: the rules, no game types. One folder per subject (Standing,
  Service, Retaining, Patronage, Estates, Inheritance, Offices, Jurisdiction, Accounts, Talk,
  Duties, Mustering).
- The living world in the game layer: `Affairs/Talk` (the questions of the talk, one class per
  question, the rumour words and `AddressWords`, the one way anyone is hailed), `Affairs/Duties`,
  the muster's words in `Affairs`, `Seen/` (the map, the encyclopedia and the "who holds office"
  window), and `Behaviours/TalkPartner.cs`, the one check of whom the player is speaking to that
  every affinity line on the lord hub shares.
- `Bannerlord.Affinities`: saved registries, campaign adapters, behaviours, the two game models
  (clan finance, party size), the ledger pages and screen, console commands.
- `Bannerlord.Affinities.API`: `IAffinitiesApi` for a host mod.
- `DellarteDellaGuerra.Integration/Affinities/`: DADG's side. Shires from the title tree,
  peerage from titles, overlords from allegiance, baronies and claims (`ClaimOrigin.Promise`),
  feuds from private wars, the lesser gentry from titles and fiefs (`DadgLesserGentry`).
- Rules are pinned by Gherkin in `doc/features/affinities-*.feature`, one scenario per unit test.

## Things come to you

Neighbours fall out, and what the player holds, whom he retains and which offices he fills decide
what comes of it. Lords' offers and houses seeking his fee come to him by messenger too, instead of
only waiting in the ledger. The rules are in `Bannerlord.Affinities.Domain/Quarrels`, their numbers
in `QuarrelRules`.

- **Who quarrels.** Two houses of the map that are neighbours in a shire: each holds a manor
  (held outright, not the demesne, not church land) or an office there. They must be of one realm,
  at peace with each other, both standing, neither a see nor a house with itself, and wear
  different lords' liveries; one may wear none, not both, and neither may be the other's lord.
  Houses of one lord settle in his hall, houses at war settle in the field. The quarrel is over a
  named thing at a real place of the shire: the mill, the wood, the bounds of their lands, a
  wardship or the fishery at the village where both hold manors, else at a place where the first
  holds something (a shire office counts as held at the shire's town). The thing is drawn evenly
  from the five, never the thing the shire's last quarrel was over (that thing is saved with the
  campaign). With whom the right seems to lie is drawn when it begins.
- **How often.** Each week, each realm falls into one new quarrel with a chance of 40 in 100,
  while it has fewer than 3 open and the shire has none open (one at a time in a shire). Every
  quarrel is talked of at once ("They say Beaumont and Clinton are at law over the mill at
  Stoneleigh.").
- **How the law decides: one rule for everyone.** A side weighs what its lord counts for in the
  shire (the power of "Power without ruling towns") when the lord takes its part; that power
  already holds a share of his man's, so the house is not counted twice. A side whose lord does
  not take its part weighs what its own house counts for. A side weighs 10 more when its house or that lord holds the sheriff's
  place of the shire, and 6 more for the justice's. The first side's chance is its part of the two
  weights, never below 10 in 100 nor above 90: the law is never quite certain. With no weight on
  either side it is even. The player's own offices and manors count for his side like anyone's.
  Before he chooses he is told who holds the law and to which house the weight leans ("Willoughby
  holds the sheriff's place in Warwickshire; the weight is with Clinton."; "the weight is even"):
  "you" only when the favoured side is his own house or his man, and "You hold the sheriff's place"
  when he holds it, so a quarrel he is no party to never speaks of him. Each choice gives his
  chance in words ("about 7 in 10 to win").
- **Between other houses.** A quarrel is settled by that rule 7 to 14 days after it began, each
  house going to law with its own lord: between other houses the lords always take their men's
  part. Good lordship moves only for a lord who took a side's part: the winner's is thought a
  better lord for it (+1 good lordship), the loser's a worse one (-1); a side that went to law
  alone has no lord to judge. The player's own lord moves only when the player asked him and he
  agreed, the player as a lord only when he maintained his man. The talk of the shire hears who
  won ("They say Clinton has had the better of Beaumont over the mill at Stoneleigh."). A quarrel
  whose two houses could no longer begin one (they go to war, leave the realm or are gone, or come
  to wear one lord's livery, or one becomes the other's lord, as when the player retains the house
  that disputes his manor) is dropped at the next daily round with nobody the loser, anything
  withheld from the player's holding paid back, and is not talked of. Every quarrel is over 21 days after it began.
- **Before the player's court.** When the player holds the sheriff's or a justice's place of the
  shire, a quarrel between two other houses there is brought before him by messenger. It is a case
  at his court like any other ("Offices are jobs"): made by the court's own case maker from the
  two houses, the thing and the place, and judged by the court's own judgement, which earns and
  costs what any judgement does (as the right lies, +4 favour with his patron and the loser thinks
  the less of him; against the right, a douceur and talk, counted toward that office's habit like
  any sold judgement; the man of his own lord counted). When a court of that office is due (the
  county court, the sessions), the quarrel is the case it hears: judging it does that duty as
  doing it at its seat would, through the duties' own code (the perquisites, +4 favour for a just
  judgement), and the case drawn for that court is dropped; the messenger says "This will serve as
  your county court." When no court is due, judging it earns no duty done, no perquisites and no
  favour for it ("It earns you nothing but their regard."), though the judgement's own
  consequences stand. The winner of the judgement wins the quarrel, and the lords' names move as above.
  He may instead give no judgement, and the lords' weight decides it. Unjudged, it waits until its
  21 days are out, then the weight decides; if he leaves the bench first it goes back to the
  lords' weight on its day.
- **The player is drawn in** by the same weekly round, with a chance of 30 in 100, when no quarrel
  touches him and none began in the last 14 days: one quarrel at a time, at most one new one in a
  fortnight. A house of his livery falls out with a neighbour of another livery, or a neighbour
  disputes one of his own manors or offices. The player's men and his house are left out of the
  realms' own draw.
- **His man at law.** "Your man Beaumont is at law with Clinton, who wears Willoughby's badge,
  over the mill at Stoneleigh. Beaumont asks your maintenance." He may
  - maintain him: gold by the greater degree of the two houses (300 for an esquire's house or
    less, 500 a knight's, 800 a baron's, 1200 greater), his own weight goes with his man's, his
    name for good lordship rises by 1 for trying and by 3 if his man wins, and the other side's
    lord (else the other house) thinks the less of him (relation -5);
  - send them to a love-day: half of what maintaining would cost, only while the other side's
    lord (else the other house) does not dislike him (relation 0 or better); they are made
    friends, nobody loses, his name for good lordship neither rises nor falls, for his man takes
    it as half a loaf (the choice says so), and the talk of the shire hears of the love-day;
  - leave him to the law: his name falls by 2, his man thinks the less of him (relation -5), and
    his man goes to law with his own weight alone.
  Left unanswered until its 21 days are out, it ends as if he had left his man to the law.
- **His own holding contested.** "Clinton, who wears Willoughby's badge, disputes your right to
  Croft manor at Stoneleigh. Its rents are withheld while the quarrel lasts: 50 denars so far.
  Win, and what was withheld is paid to you; lose, let it lie or leave it unanswered, and it is
  forfeit, and Clinton keeps the rents a further 28 days." The rents of a manor (or the fee of an
  office) in quarrel are withheld, counted at what the accounts would pay him each whole day of the
  quarrel. Won (by suit or by his lord's maintenance), the withheld sum is paid to him and the
  income runs again. Lost, let lie, or unanswered at day 21, the sum is forfeit and the other house
  draws the income for a further season of 28 days, then it comes back to him. The Estates page
  says "Yours, but a neighbour disputes it at law, and its rents are withheld while the quarrel
  lasts." and then "Yours, but you lost it at law, and its rents are withheld until <date>: Clinton
  keeps them till then."; the Offices page says the same of an office, its fee shown "withheld" or
  "withheld until <date>". The map message at the end says what he got back or lost. He may
  - ask his lord's maintenance (offered only when he wears a lord's livery): the messenger's choice sends him to his lord, and the new line in
    talk to the lord whose livery he wears, "I ask your maintenance, my lord, against Clinton over
    Croft manor at Stoneleigh.", asks it. It spends 10 favour with the lord ("His maintenance
    asked in a quarrel at law" among the favour changes) and needs that much; the lord's weight
    goes with his. The lord answers in talk and the end is told. Having said he will ask, he may
    change his mind until he has asked: the messenger waits and comes again every 3 days ("do you
    still wait on the maintenance of Warwick, or will you sue or let it lie?") offering to sue or
    let it lie, or "I still wait on Warwick"; he comes back at once, the asking given up, when the
    lord can no longer help (dead, a prisoner, the player released, favour below 10), with every
    choice and the asking greyed with its reason;
  - sue at the sessions himself: 300 denars, decided by the one weight rule with his own house's
    weight and offices and no lord's part on his side, against the other side with its lord; the
    choice shows the chance, and the law line names whoever actually holds the sheriff's and the
    justice's places;
  - let it lie: the other side has the better of it, what was withheld is forfeit, the other house
    keeps the income a further season, and he loses 5 renown.
  Left unanswered (or asked of his lord but not spoken to) until its 21 days are out, it is let
  lie. A quarrel over a manor or office he no longer holds is dropped.
- **What it moves.** Gold comes out of the head of his house's purse; good lordship through the
  module's good lordship; favour through the favour book, with its cause; relations through the
  game's own relation change, with its notice; renown off his house's renown. Every end he had a
  part in is told on the map with what it cost and earned ("You maintain Beaumont at law, and
  Clinton gives way over the mill at Stoneleigh. It cost you 500 denars. Willoughby thinks the less
  of you (-5). Your name for good lordship is now 53."; a love-day and a suit say their cost, a man
  left to the law that he thinks the less of him), one that ran out unanswered prefixed "The
  quarrel's days ran out unanswered." The talk of the shire hears of every beginning and ending.
- **Offers come in person.** A lord who would dub the player after a battle won at his side, or
  retain a gentleman who fought well (the offers of "How to play it"), sends a messenger instead of
  asking at once: "Accept" runs the very request of his talk and the ledger, "Decline" lets it go,
  and "I will think on it" leaves it to be asked in person. The messenger waits 7 days, an offer
  the lord would no longer make when he is heard goes unheard, and an acceptance the request
  refuses all the same leaves the messenger waiting.
- **Suitors come in person.** Each week the greatest house that would take the player's fee (as
  the Affinity page lists them) sends to say so, at most one a week, passing over a house he
  refused or told to wait in the last 28 days: "Take Beauchamp into your livery" retains it as the
  page's button does, greyed with the reason when the player cannot (a season's fee he cannot show,
  a full livery), and a retaining refused leaves the messenger waiting; "Refuse Beauchamp" keeps
  it away for 28 days; "Let Beauchamp wait" leaves it on the page, and it does not send again for
  28 days. The count of suitors told each week goes on as before.
- **The messengers.** A messenger is kept, and saved with the campaign, until he is answered or his
  matter lapses (a quarrel's 21 days, an offer's 7, a suitor's week, or sooner when the matter is
  gone, as when a quarrel is settled). He is shown at the hour when the player can hear him: on the
  campaign map, on the open map or in the menu of a settlement he is in, never in a battle, a
  siege, a conversation, an encounter (the game's player encounter, unless it is his own stay in a
  settlement's menu), while a prisoner, or while another question is on the screen; and never two
  at once. The hour only marks that one may be heard: the window is raised at the next frame of
  the game, outside the campaign tick, and only if the moment still serves then, so it never opens
  in the tick an encounter begins. The window pauses the campaign, sets out the matter and offers
  each answer by its act alone ("Take Beauchamp into your livery: for 900 denars a year" is
  labelled "Take Beauchamp into your livery"), a closed one greyed with a short reason in
  brackets ("(not gold enough)"); what each answer costs and what decides it is in its hint,
  shown when it is pointed at, with the full reason when it is closed; the window's text is the
  matter alone, so the list of answers has room.
  Every window of choices in the module is laid out so (the duties, the messengers, "Ask who
  holds office here"). "Not yet" sends him away until the next day, as does an answer that
  cannot be given (too little gold).
- **Windows that outlive nothing.** When the campaign ends (back to the main menu, a load, a new
  game: `MBSubModuleBase.OnGameEnd`), every window of the module still open is closed
  (`InformationManager.HideInquiry`) and forgotten, with the windows and tidings waiting to be
  raised, so none acts on a campaign that is gone; a window forgotten does nothing if its button
  is pressed after. A matter settled from the console (a messenger answered, a duty done, laid or
  lapsed, an office petitioned) closes its own window without acting on it.
  `affinities.window` prints the module's window on the screen: its title, its text and one
  numbered line per choice ("2. Leave beaumont to the law | Beaumont goes alone.", a closed one
  marked "[closed]"), or "No window is open."; `affinities.window_answer <number|cancel>` takes
  that choice as a click on it and its button would ("You choose: Leave beaumont to the law."),
  refuses a closed one or one not there in a sentence, and with `cancel` leaves the window as Esc
  would.
  `affinities.messenger_recall <id>` calls a messenger back at once, as one waiting on the
  player's lord.
- **Saved.** The quarrels, the day the player was last drawn into one, the seasons other houses keep
  his lost holdings, the messengers waiting, the last suitor's day and the houses refused or told
  to wait are saved with the campaign (`AffinitiesQuarrels`, `AffinitiesMessengers`); a save made
  before them loads with no quarrel, season or messenger.
- **Console.** `affinities.quarrel_start <clanA> <clanB> [settlementId]` begins a quarrel between
  two houses as the round would, at the place given or one where both hold something; with the
  player's own house it is over his manor or office there ("Your house holds no manor or office
  there to quarrel over." when there is none), and a second quarrel touching him is refused (the
  fortnight is not kept): `affinities.quarrel_start beaumont clinton stoneleigh`.
  `affinities.quarrel_draw` runs the weekly draw now. `affinities.quarrels` lists every open
  quarrel with its houses, thing, place, part, days, where the right lies, the lords' weight, the
  law line, and one "Choice <id> | <words> | open" or "closed: <reason>" line per choice the
  player has. `affinities.quarrel_settle <id>` settles it now by the lords' weight;
  `affinities.quarrel_settle <id> <choice>` answers it (Maintain, LoveDay, LeaveToTheLaw, AskLord,
  Sue, LetItLie, ForFirst, ForSecond, LetTheLawRun; AskLord asks the lord as the talk does) and
  prints the end and what the map says. `affinities.offer_now [lordClanId]` sends the lord's offer
  now (the player's own lord when none is named) if he would make one, and the week's suitor
  whatever the week, then lists the messengers. `affinities.messengers` lists every messenger
  waiting, with the window he would show and one "Choice" line per answer (and "Choice later");
  `affinities.messenger_answer <id> <choice|later>` answers him, as the window does:
  `affinities.messenger_answer 3 Maintain`. An id that names no house, settlement, quarrel or
  messenger is refused in a sentence. The windows and the ends are written to the log as
  `Affinities tiding:` lines.
- **Where the code is.** Rules in `Bannerlord.Affinities.Domain/Quarrels`; the saved state in
  `Registry/QuarrelRegistry.cs` and `Registry/MessengerRegistry.cs`; the words and the messengers'
  matters in `Affairs/Quarrels`; the round in `Behaviours/QuarrelRoundCampaignBehavior.cs`, the
  messengers in `Behaviours/MessengerCampaignBehavior.cs` (the moment in
  `Adapters/MessengerMoment.cs`), the talk line in `Behaviours/QuarrelTalkCampaignBehavior.cs`, the
  consoles in `Cheats/QuarrelConsole.cs` and `Cheats/MessengerConsole.cs`, the wiring in
  `DI/QuarrelRegistrations.cs`.

Left out: a quarrel's loser loses nothing but the name of his lord and, for the player, the income
withheld and a season of it, and renown: no manor or office changes hands. The withheld sum paid to
the player when he wins is not taken back from the lord or patron who kept it meanwhile. AI lords never maintain their
men, send them to love-days or leave them to the law; their quarrels are only weighed. A house
quarrels only in a shire where it holds a manor or office, so a lord whose only stake is a seat he
lords over is weighed but never a party. The player as a lord is not asked about a quarrel between
two of his own men (they wear one livery and never quarrel). A quarrel that would touch the player
is not drawn while one already does, and the realms' draw never picks his house or his men, so in a
week he is not drawn in his men are at peace. The player cannot ride against the other side when
he loses (the "May" of the design): no host port declares a private war for him. The offer and
suitor messengers are not talked of in the shire, and declining an offer costs nothing. A
messenger raised in a settlement menu while the campaign stands still waits for the next hour of
campaign time.

## The muster

A lord calls out his affinity: for a fortnight the houses of his livery ride with him on the map.
The rules are in `Bannerlord.Affinities.Domain/Mustering`, with their numbers in `MusterRules`.

- **Why a lord calls his men out.** A lord who leads a side of a private war (the host's `IFeuds`)
  and retains any house calls out every house he retains, at the daily round, for 14 days. He calls
  them again for the same war only 14 days after the last muster ended. The player's own house is
  never called out for him: he calls his men himself (below). A muster ends early when its cause is
  gone: the private war is no longer fought, the lord's house is gone, or the player has sent every
  house home. The musters, the day each lord last called all his men and last saw them go home, and
  the muster the player last shirked are saved with the campaign; a save from before musters loads
  with nobody's men out.
- **How they ride.** While a muster runs, every lord party of a called house is ordered to escort
  its lord's party, as the game orders the parties it commands (`SetPartyAiAction.GetActionForEscortingParty`);
  when the lord is in a town, castle or village they ride into it after him, as the game's own
  escorts do. Each hour the muster judges every called party and sets it out, keeps it, lets it
  break off or calls it back (`MusterEscorts`). While it holds a party, the party's think (every
  six hours, `AiPartyThinkBehavior`) is told to change nothing (`PartyThinkParams.DoNotChangeBehavior`),
  and the escort is weighed at 1000 there, so the think raises no realm's army from it either. New
  decisions are not held (`SetDoNotMakeNewDecisions` would also stop the party fleeing or falling
  on an enemy): the game still makes it run from a stronger enemy and fall on one near its lord, so
  when its lord fights a battle within a short ride against the party's own enemies, the party
  joins on his side as any party near a battle does. A muster's enemy in a private war that the
  game does not count as an enemy (one realm, no war) is not fallen on of the party's own accord.
  An offered score alone, as at first, never won: the think takes the single highest score of all
  behaviours, and the realm's war (`AiMilitaryBehavior`, through
  `DefaultTargetScoreCalculatingModel.GetTargetScoreForFaction`, whose nearness factor alone runs
  from 0.9 to 10) and a lord's visits to towns (`AiVisitSettlementBehavior`, its own seat and a
  garrison to fill multiply it many times over) are routinely weighed far above 4, and the game's
  army food measure (15 days) halved it for most parties. A party breaks off when its food lasts
  fewer than 3 days and comes back once it lasts 8, or when it has fewer men against its limit than
  the game's army model asks of a party it calls to an army (`AIMobilePartySizeRatioToCallToArmy`,
  or `PlayerMobilePartySizeRatioToCallToArmy` when the lord is the player). A party in a battle is
  left to fight it. A party does not ride when its realm is at war with its lord's
  (the round has not yet ended the indenture), when it is in an army, besieging, shut in a besieged
  place or its house's seat is besieged, when its leader is a prisoner, when its lord leads no party
  or is a prisoner ("their lord is not in the field"), when he is shut in a besieged place, or when
  the way the game would ride to him is longer than 150 units of the map (a day's ride or more) or
  there is none: the reach is the length of the road, not the straight line, so a house across an
  estuary is not sent round it. The player's own party and the other parties of his house are never
  sent anywhere. When a lord's party is the player's, his called houses ride to the player's party,
  as the game's own escorts of the player do; the game then counts a party escorting the player's
  as under his command (`DefaultEncounterModel.IsPartyUnderPlayerCommand`), so in battle he commands his called-out retainers' troops too. A party
  sets out within the hour of the call; one let go (it broke off, its house was sent home, the
  muster ended) is stopped and thinks again at its next hour, so the game finds it new business
  at once. Which parties are held is kept for the session only: after a load every free called
  party sets out again. Each setting out, breaking off (with its reason), coming back and letting
  go is logged at information level ("Affinities muster: lord_3_1 of beaumont sets out to ride with
  warwick (40 map units of travel)", "... breaks off from warwick: short of food"). A lord at
  private war thus rides with his men around him.
- **The player as a lord calls out his men.** In a town, castle or village, "Send riders to call
  out your affinity" (shown when he retains any house) calls every house he retains for 14 days and
  says so: "Riders go out to your 2 retainers, Beaumont and Clinton. They will ride with you until
  <date>." He may do it once in 28 days, counted from the last such call, unless he leads a private
  war; until then the option is greyed and says when ("You called out your affinity not long ago,
  and men will not answer again so soon. Another call can go out in 8 days."), and while every house
  he retains is out it says "Your affinity is called out already. It stands until <date>." In talk
  with the head of a house he retains he may say "Ride with me. I have need of you." ("I will ride
  with you, my lord.", "my lady" to a woman) to call that house alone, which does not count as the
  general call, or to a called house "You have my leave to go home." ("Then I go home, my lord.").
  A general call takes in
  the houses already called one by one and gives the muster a fresh fortnight.
- **Men called for nothing.** A called house that stood on the same side as its lord in a battle,
  won or lost, while the muster ran, saw a battle. A called house that was ever sent riding to him
  (judged free to ride: not held in an army, at a siege, too far and so on) is written down as
  having ridden. At the end of the player's muster each called house still of his livery that rode
  and saw no battle thinks the less of him; a house that was never free to come is not held against
  him: his good lordship falls by 1 for
  each, told once ("Your muster is over. Beaumont and Grey saw no fighting at your side and think
  the less of you for it. Your name for good lordship is now 48."; one house "thinks"; "Your
  muster is over, and your men go home." when every one fought). A house he sends home is judged as it goes. A battle won
  beside them still counts as it does today. A lord at private war is not judged so.
- **The player as a retainer is summoned.** When the lord whose livery he wears calls out his
  affinity he is told "Warwick calls out their affinity. Join the company of Warwick within 5
  days." (a house's name always takes "of" in the muster's words, never "MacDonald of the Isles's").
  He answers by coming within reach of the lord, by the same test as a soldier's attendance (the same
  settlement, army or battle, or within a short ride): favour +6, told once ("You answer the call
  to arms of Warwick. Your favour with them is now 36."), a deed "A call to arms answered". When
  the 5 days pass first, favour -8, told once ("You did not answer the call to arms of Warwick in
  time. ..."), a deed "A call to arms not answered" (both figures in `MusterRules`, which the deed tariff
  reads as it reads the duty figures from `DutyRules`). Time in which nobody could have answered does not count:
  while the lord is a prisoner, leads no party or is shut in a besieged place, or while the player
  is held, the day to answer by moves back by as much, but by 5 days at most in all
  (`MaxSummonsDelayDays`), so a summons cannot be put off for ever. A lord at sea can be joined:
  in live run 57 a lord of the isles holding still for six days moved the day from 123583.2 to
  123589.2, and being at sea was the one reason a free lord with a party could not be joined. He is never made to follow. A
  summons lapses, with nothing held against him, when the muster is over first (its war ended, its
  days out, its lord's house gone, even between two daily rounds) or he leaves the lord's livery.
  To his lord he may say "You sent for me, my lord." ("my lady" to a lady, by the shared address
  helper of "People speak of it"; only the head of the house is asked, as in all the talk, and
  not while a prisoner): the lord tells him to come by the day, thanks him once he came
  ("You came when I called. I do not forget it."), or, for 28 days after a summons he shirked,
  reproaches him ("I called out my affinity, and you did not come. I will remember it.").
- **The talk of the shire** is told of a muster called for a private war and of the player's general
  call through `IMusterRumours.Called`, which `MusterGossip` turns into a rumour of the lord's
  realm ("They say Warwick has called out the affinity against Willoughby."; "They say Warwick
  has called out the affinity." when no war is named). Lords of that realm tell it as news (see
  "People speak of it"); the player never hears of his own call, as of any of his own doings.
- **Console**: `affinities.muster_call <lordClanId> [days]` calls a lord's affinity out (for his
  first private war when he has one, else a staged muster that runs its days and judges nobody; for
  the player's own house, the general call with its refusals), for 14 days or the days given:
  `affinities.muster_call warwick 3`. `affinities.muster_end <lordClanId>` ends it now as its
  fortnight would, with its judgement. `affinities.musters` lists every muster: the lord, cause,
  enemy, days, called houses and the player's summons; the lord's party and what it is doing; and
  for each called house whether it rode and saw battle and, for each of its lord parties, one line
  read from the party's own orders: what it truly does ("with their lord" when it escorts him
  within 3 map units or in his settlement, "riding to their lord" when it escorts him from
  farther, "kept away by other business" otherwise); what the muster holds it to ("held to their
  lord", "broke off, short of food", "not ordered"); how it is judged this hour ("rides to their
  lord", or why not: "too far from their lord", "no way to their lord", "at war with their lord",
  "in an army", "besieging", "defending a besieged seat", "a prisoner", "their lord is not in the
  field", "their lord is shut in a besieged place", "short of food", "short of men", "in a
  battle"); how far, with its measure ("40 map units of travel away", the game's own reckoning of the journey, which counts a passage by ship short; or "away in a straight line" for a
  lord beyond the reach, whom no road is asked for); and what the game has it doing, its short-term
  aim too ("EscortParty Warwick's party, for now EngageParty Willoughby's party"); last, the
  muster the player shirked.
  An id that names no house is refused as elsewhere.

Left out: a lord calls a muster only for a private war, not when one of his seats is besieged or
for a realm's war, and the player's house is never called out for his own private war unless he
calls it. AI lords are not judged for men called out for nothing. Only the parties of houses the
lord retains directly ride; their own retainers ride to them, not to him. A called party is
ordered, not persuaded: while held it does nothing of the realm's business, defends no town and
joins no army of its own accord (an army that summons it still takes it, and it then breaks off).
After a defeat the muster orders it back to its lord within the hour, even if the game had it
fleeing. Whether it truly joins its lord's battles rests on the game's own initiative near a battle
and could not be seen without a live game. A battle is seen only when the lord and the house were
both on the field on one side when one of them joined it, so a house that came after its lord's
party was beaten and gone is not counted. A muster is talked of in the lord's realm but not in a
shire, so a headman, who tells only the news of his own shire, never tells it; nor is the end of a
muster talked of, nor who answered or shirked it.

## Seen on the map

The ledger stays the book of record, but its facts now show where the player meets them: over a
party or a settlement on the campaign map, on the encyclopedia's pages, and in a settlement's menu.
Nothing shows before the shires are mustered, and only for houses of a realm (as the weekly rounds
count them) and the player's own, never for bandits.

- **A lord's party** (hover over it on the map, or over the army he leads or rides in, which shows its leader's house): under the game's owner lines, a block headed
  "Affinity" with up to three lines. "Livery: wears the badge of Warwick" for a house of another's
  livery, or "Livery: retains 3 houses" for a lord of no livery who retains some; "Office: Sheriff
  of Warwickshire" for the greatest office the house holds, greatest by its fee, with "+1 more"
  when it holds others; and for the player's circle "Your lord", "Your retainer" (a house of the
  player's livery) or "Of your affinity" (a house of the same lord's livery as the player's). A lord with none of
  these shows no block.
- **A town, castle or village** (hover over it): "Shire: Warwickshire (Royal shire)", "Governed
  by: York" (the Crown, the palatine lord or the see), "Sheriff: Beaumont", the place's own officer
  ("Steward", "Constable" or "Bailiff") as its holder, "you" when it is the player, or "vacant", and
  for a village "Manors: 3 manors, 2 held of the lord, most by Beaumont". A manor is held of the
  lord when a house other than the village's lord holds it; the demesne never is. A village whose
  manors no other house holds reads "all in the lord's hand", one on church land "church land". A
  hideout, or a place the host drew into no shire, shows nothing.
- **The encyclopedia**: a house's page gets five lines under the game's tier, strength and wealth:
  "Degree:", "Lord:" ("wears the badge of Warwick", "rules the realm, wears no lord's livery" for a ruling
  house, else "wears no lord's livery"), "Retains:" (three houses named, the rest counted, or "no house"),
  "Offices:" (two named, the rest counted, or "none") and "Good lordship:" in words, never as a
  number. A hero's page gets the same under the game's culture, age and occupation lines; the head
  of the house reads "Degree: Knight", anyone else of it "House: Beaumont, a knight's house".
- A hero's page that the game hides (a hero the player has not met) gets no lines. Offices are told of the shire or of the place by their kind (sheriff, justice and warden of the shire; bailiff, steward and constable of the place), never by comparing ids. A besieging party's hover is the game's own, without the lines.
- **Good lordship in words**, in five bands kept in one table, `ReputeBands` (the lord's talk and the map and encyclopedia both read it, each with its own words; the talk's "manner of lord" answer is a sentence per band): below 25, where retainers leave
  their lord, "thought a bad lord; men leave such a lord"; 25 to 39 "little trusted"; 40 to 59
  "neither praised nor blamed"; 60 to 79 "well thought of"; 80 and over "famed as a good lord".
- **Ask who holds office here** (town, castle and village menus): a window titled "Who holds office
  at Dover" says where the place lies ("Dover lies in Kent (Royal shire), governed by York."), then
  under "Of the shire:" and "Of Dover:" each office greatest first with its holder and whose gift
  it is today ("Sheriff of Kent: Beaumont, of York's gift.", "you hold it" for the player's own). A
  vacant place says whose it is to give ("vacant, Cobham's to give.", "yours to give.", "in nobody's
  gift.") and, when it is another's to give, either "You may petition for it (15 favour spent)." or
  the Offices page's own refusal ("It asks favour of 30.", "Your house stands above its patron's.").
  The last line counts the vacant places open to the player's petition. When one is open the window has
  "Petition for a place", which lists every vacant place in another's gift by its name, "Steward of
  Dover", with whose gift it is and the favour spent on the asking in the
  hint ("Steward of Dover: in the gift of Cobham; 15 of your favour is spent on the asking."); a
  closed one is greyed out with a short reason in brackets ("Steward of Dover (it asks favour of
  30)") and its whole refusal shown when pointed at. Choosing
  one runs the same petition as the Offices page, which weighs the player afresh, and its answer is told on
  the map. The window and the list are written to the log as `Affinities tiding:` lines.
- **How it is hooked** (only a live game shows it): the hovers re-register the game's own tooltip
  builders for parties, armies and settlements (`TooltipRefresherCollection.RefreshMobilePartyTooltip`,
  `RefreshArmyTooltip` and `RefreshSettlementTooltip`, registered by SandBox.View when it loads) with builders that run the
  game's first, untouched, then insert the block just under the owner block, or at the end when
  there is none. That uses the game's own `InformationManager.RegisterTooltip`, not Harmony. The
  encyclopedia lines are UIExtenderEx mixins in DADG's glue (`EncyclopediaClanPageVM.Refresh`,
  `EncyclopediaHeroPageVM.Refresh`) that add rows to the lists the pages already draw (`ClanInfo`,
  `Stats`), so no prefab is changed. Every hook shows nothing on a fault and logs it once.
  The two mixins are marked `IGameTimeMixin` and registered only once a game has finished
  initialising: UIExtender compiles the page's `Refresh` when a mixin is registered, `Refresh`
  reads `CampaignUIHelper`, and at the main menu that class's static initialiser fails for want of
  the game's texts and stays failed, which crashed character creation and loading (live run 56).
- **Console**: `affinities.party_lines <partyId|clanId>` prints the lines the hover over that party
  (or that house's lord's party) would show; `affinities.seat_lines <settlementId>` those of a
  settlement; `affinities.who_holds <settlementId>` the window's title and text and one line per
  place it would offer ("Choice dover:Steward | Steward of Dover (-15 favour) | open", or "closed:"
  and the refusal). An id that names nothing is refused ("No settlement called 'x'.", "No party or
  house called 'x'.").

Left out: the hovers and the menu go only where the game's own builders and menus go, so another
mod that registers its own party or settlement tooltip after this module replaces these lines.
The encyclopedia lines are DADG's (they live in its glue, which ships UIExtenderEx); the module run
on its own shows the hovers and the menu but not them. There is no mark on the map nameplates of
the player's circle. The menu offers vacant places only: a sitting officer can still be supplanted
from the Offices page, as before. AI houses are shown as they stand; nothing here moves them.
Hover lines and encyclopedia lines could not be read in the playtest (they need the mouse).

## Console commands (testing)

`affinities.status`, `affinities.page <name>`, `affinities.press <page> <row>` read and work the
ledger exactly as the screen does; `affinities.open_ledger [page]` opens the screen itself.
`affinities.set_rank`, `set_favour`, `set_good_lordship`, `grant_manor`, `deed`, `victory`,
`lord <verb> <clan>`, `settle_war`, `succession`, `draw_accounts` set the stage.
`set_rank` takes a degree by its name, Commoner to Baron; a Baron set this way is a knight again
at the next daily round unless the house holds a title, and so is a head set to Baron or above
with `set_house_rank`. Both commands say so in their answer when the house holds no title, and
say nothing of a lapse when it holds one. The daily round is the game's own
daily tick, which comes every 24 hours counted from the hour the campaign began and not at
midnight (a load re-times it from the hour of loading): a Baron set at hour 8 of one day can
still be a baron at hour 1 of the next, and is a knight within 24 hours of the command.
`grant_manor` refuses the lord's demesne and church land.
A command that takes a clan id or a see id refuses an id that names nothing instead of writing or
reading under it: "No house called 'player'. Your own house is 'player_faction'." where it wants a
house (`set_good_lordship`, `victory`, `settle_war` winners, `set_house_rank`, `house_victory`,
`add_days_served`, `lord <verb> <clan>`, `affinities <clan>`), and "No house or see called
'player'. Your own house is 'player_faction'." where a see will do as well (`set_favour`, `deed`,
`accounts`). An unknown id is not a mistake of usage, so every one of them answers with the
refusal alone and no usage line. A house is a clan with a head; the player's own clan id is read from the campaign.
`affinities.victory <clan>` stages a battle won over a house at that lord's side, the kind that
opens knighthood; `affinities.deed SkirmishWon <clan>` stages a fight with bandits won there.
`affinities.add_days_served <lordClanId> <1-1000>` writes down days the player served that house
as a soldier, and answers with his days in all and the heralds' price of arms.
`affinities.lord attendance` prints what the daily attendance test sees for the lord you
soldier under (his party, the distance, whether the day would count).
`affinities.set_house_rank <clanId> <rank>` places the head of any house on the ladder (an
esquire's house on a save begun before there were any), `affinities.house_victory <clanId>` writes
down a battle won today by a retained house at its lord's side, and `affinities.houses <rank>`
lists the houses of that degree.
`affinities.battles` lists the battles on the map that have a lord's party in them, nearest
first, with each side's parties and houses; `affinities.go_to <partyId>` puts your party where
that party stands, so a test can join a real battle; `affinities.bring <partyId>` puts a party
where yours stands; `affinities.to_main_menu` leaves the
campaign for the main menu without a key press, so a save can be loaded in the same game.
`affinities.shires`, `manors`, `offices`, `affinities`, `accounts` list the world.
`affinities.window` prints the module's window on the screen (title, text, numbered choices) and
`affinities.window_answer <number|cancel>` answers it as the mouse would, so a playtest gets
through any of them without the mouse (see "Things come to you").
Whatever the module tells the player, as a banner, a line in the game's log or a question, is
also written to the mod's log at Information level as `Affinities tiding: <text>`, one line
each, so a test can read what he was told.

## Sizes, as measured in play

Run 18 (2026-11-30, the DADG map) counted 101 houses, every one of them a knight's house or
greater, and 688 offices. A house holds two offices at most, so about 160 offices are held at any
time and the rest, mostly village bailiwicks, stay in their patrons' own hands. That is meant: the
houses of the map are the nobility, and the bailiwicks are the places a rising man asks for first.
The ledger says "Kept in its patron's own hand" for such an office. That run was played before the
lesser houses opened as esquire's houses and before the three liberties were carved out; a
campaign begun since has not been counted yet.

The money is of the same order as the game's own clan income, and it is paid through the game's
clan finances. Over 48 game days a king's house netted about 8,500 to 10,000 a day from the system
(the farm of his shires), an earl paid out about 1,300 to 1,600 a day in fees to his affinity, a
baron about 100 to 350, and a knight took in 60 to 100; the player, an esquire with one
bailiwick, took 19. A great affinity is a cost that land and office must carry.

## How long the climb takes, as measured in play

A game year is 84 days (four seasons of 21 days) and a week is 7.

### Measured (run 20, 2026-11-30)

A commoner with 1,000 denars, 20 renown and a party of one soldiered for lords for 67 game days
(Spring 14 to Winter 18, 1472) with no cheats. He followed his lord, and every battle was left to
the others: he fought none in person, entered no tournament and did no trade.

| What | Measured |
|---|---|
| Degree after 67 days | Still a commoner |
| Favour with the lord served | 0 to 35 in 38 days with one lord (about 6.4 a week): 16 from four weeks of service, 16 from two battles won, 3 from one lost |
| Favour for an indenture (20) | Reached after 26 days served with that lord |
| Favour with the other lords of his side | 19 each with seven houses, from the same three battles |
| Renown | 20 to 20. A party of one earned none from battles it left to the others |
| Money | 1,000 to 1,563 (about 59 a week net): wage of 15 a day on 43 days served, about 400 of loot, less a ransom of 397 |
| Days lost | 24 of the 67 were not served: two lords were taken prisoner within days, and he was struck off twice as a deserter when a lord's army rode away from him |

Battle favour goes to every house with a party on the player's side, so a soldier in a great
army is known to many lords at once. The week of service counts only with the lord he serves.

What held him back was the first rung. Favour ran well ahead of degree: he had the favour for an
indenture after 26 days, but a lord retains only gentlemen, and the grant of arms wanted 150 renown
or, at the time of the run, 5,000 denars. He had neither and was not moving towards the renown at
all. The price of bought arms has since been raised to 50,000: 5,000 was two or three small
fights' worth of loot, far less than 150 renown costs to earn. Soldiering now counts towards it
instead: his 43 days served would have brought the heralds' price down to 28,500.

### Projected, not measured

These follow from the rules and the rates above. No run has played them through.

| Rung | By this road | About |
|---|---|---|
| Gentleman | Service and wages alone, from 1,000 denars, served every day at the full commoner wage (15 a day, no losses) | 90 days served bring the price to its floor of 5,000, when the purse holds 2,350. The wage covers the rest after 267 days served: about 38 weeks, a little over 3 game years |
| Gentleman | Service and wages as the run had them (43 days served in 67, 59 a week net) | The floor after about 20 weeks, when the purse holds about 2,200. The purse reaches 5,000 after about 68 weeks, between 5 and 6 game years |
| Gentleman | Service and some loot | 90 days served, about 13 weeks of unbroken service, and 5,000 denars in hand. The run's soldier picked up about 400 of loot in 67 days without fighting in person; a man who fights closes the gap much sooner |
| Gentleman | Renown (150) from battles fought in person and tournaments | Not measured. This is the road a player is meant to take; the run did not try it |
| Gentleman | 50,000 denars from trade, loot and ransoms, with no service | Not measured. The purse alone is the dearer road: it buys arms for a man who has made his fortune some other way |
| Esquire | Ask the lord once a gentleman | The same day, when favour with him is already 20 (26 days of service in the run) |
| Knight | 40 favour with the lord, then a battle won at his side over another lord's men within 30 days | About 6 weeks of service with one lord at 6.4 a week, counted from no favour. Favour earned as a commoner counts |
| Baron | A lord's promise (knight, his man, 50 favour) kept after his private war is won | Depends on a private war being fought and won. Not measured |

So the pace is set by how fast the player makes his name, fills his purse or serves out his days
before he bears arms. A man who only soldiers now gets there: a little over a year of service
brings the heralds' price to 5,000, which his wage alone covers in about three years and a few
fights' loot covers at once. After the grant of arms the next two rungs are a matter of weeks.

## What it leaves out

These are known and were left as they are. None is a fault found in play.

- **No house of the map is below an esquire's.** The lesser houses open as esquire's houses; a
  gentleman's or a commoner's house is only the player's.
- **The lesser houses are chosen once, when the campaign opens.** A house that loses its last
  title or castle later is not made an esquire's house. A house that joins a realm or is created
  after the campaign has started is never one either: it reads as a knight's house, a lord born.
- **A campaign already begun has no esquire's houses.** A save made before the rule was seeded
  without them and is not seeded again, so every house in it stays a knight's house or greater
  until one is staged with `affinities.set_house_rank`.
- **A village liberty does not take the village itself.** A village liberty takes the land, the
  farm, the shire offices and the bailiff's place. The lay lord of the town or castle the village
  is bound to still owns the village: he draws its tax, and it changes hands with his seat.
- **Other church lands of the map are not yet liberties.** Beverley, Battle, Glastonbury,
  Westminster and the other abbeys' lands are villages under a lay seat and stay lay land until
  an entry names them. Norham and Bedlington, the other detached parts of Durham, are not on the
  map.
- **A see fills no office unasked.** The sheriff's and the justice's places of a liberty and the
  bailiffs' places of church land stay vacant until the player petitions for them. No lord's
  house holds one unless it held it before the land came to the see.
- **The steward and the constable of a church seat answer to its lay lord.** Only the bailiffs
  of the villages went to the sees. The stewards of Bury St Edmunds, St Andrews and Glasgow and
  the constables of Durham and Barnard Castle are in the gift of the houses that hold those
  seats.
- **In a campaign already begun, a village's bailiff and its manors can disagree.** The bailiff
  follows the shires as they are drawn today; the manors keep what they were surveyed as. So the
  bailiff of Peterborough answers to the abbot though its manors stay lay land in an old
  campaign, and the bailiff of Cupar answers to the lord of St Andrews though its manors stay
  church land in a campaign begun while St Andrews took them.
- **The regality of Glasgow still takes in Bothwell and Strathaven.** They were lay lordships,
  and on the map they are villages bound to Glasgow, as Cupar and Dirleton are to St Andrews.
  They are left church land for now: Glasgow waits on the titles.
- **Manors surveyed before a liberty was added keep what they were in that campaign.** Its shire,
  farm and offices follow the new entry; the land does not. Lay manors keep their lay lord, pay
  their rent and can be bought, as before, and church manors stay church land. So the manors of
  Cupar and Dirleton, in a campaign begun while St Andrews took them, stay church land that no
  layman holds or buys, though their shire is the Crown's again.
- **A player knighted by an esquire's house before the rule stands above that lord.** Only a
  knight makes a knight now. In a save where an esquire's house knighted the player, he outranks
  his lord, and the indenture ends as outgrown at the first weekly review.
- **A bandit fight written down before the rule stays a battle.** A save made earlier holds
  such a fight as a battle won and cannot tell it from a real one, so it still opens the
  player's knighting until it is 30 days old. Fights won from now on are told apart.
- **A barony is promised only when the enemy holds its seat.** Holding the title without the seat
  gives the lord nothing to hand over.
- **A lord does not offer the player land to enlist him.** A promise of a barony is asked by a
  knight of his livery with favour of 50, while the lord is at private war. He does not make the
  offer first.
- **The test command `affinities.settle_war` settles the promises of a war and leaves the war
  itself running.** It is a fixture for staging, not a way to end a war.
- **A party that leaves a battle before it ends is still counted on its side.** The game raises
  no event when a party leaves a battle, only when one joins, so the roll of a battle is closed
  with the battle and not before.
- **A lay patron with no gold still pays in the books.** The game keeps a hero's purse at nothing
  or more, so a lay lord who cannot pay a fee or a rent stays at nothing while the other house is
  credited in full. Only a see is held to what it has.
- **The talk of the shire misses some changes.** Offices given back when a house leaves its lord
  and offices emptied for a house that is no more are not talked of as vacant (the daily review
  does not list them); they are talked of when the weekly round fills them. Barony promises settled by the test command `affinities.settle_war` are
  not talked of; only a war ended through the host is.
- **News is per realm and per shire, not per speaker.** Every lord of a realm knows every rumour
  of it, and a rumour heard from one is heard from all. A rumour of a house with no realm and no
  place, such as a see's, is talked of in no realm.
- **Some talk still says "he" of a lady.** The rumours, the shire and the places going name no
  other hero by "he" or "she", and the answer about a lord's name for good lordship turns to "she"
  for a lady; but a few older lines (the lord's own requests and refusals, the Service page's
  lord row) still say "he" of a lord who may be a lady, and "a man of your degree" of the player. A lady is never hailed "my lord" or "Sir" in these lines. A tavern keeper sells no
  rumours, and a lord at private war with the player answers like any other (both were optional).
