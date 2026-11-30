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
| Gentleman | 150 renown, or buy arms from the heralds in a town (5000) | Being retained; the office of bailiff |
| Esquire | Seal an indenture with a lord (20 favour with him) | Buying manors; steward, constable, justice of the peace |
| Knight | Dubbed by a lord after a battle won at his side (40 favour), or distrained when your manors bring 12000 a year | Sheriff, warden of the marches |
| Baron | Hold a barony: a lord's promise kept after a private war, or any grant | Peerage |

## How to play it

- **The ledger** (key `O` on the bare map, or "Consult your ledger" in any town, castle or
  village menu, including while waiting there): six pages (Standing, Service, Estates, Offices,
  Affinity, Shires) showing where you stand and with buttons for what you can do now. The
  campaign clock stands still while it is open and goes on at the speed it had when it closes.
  Opening it recognises at once a title or renown
  won since the last daily round, so the degree it shows is never a day behind. Navy and gold,
  like the rest of DADG.
- **Talk to a lord**: "I would speak of service and lordship" lets you enlist, ask for his
  livery, knighthood, a manor, the promise of a barony, or your release.
- **Favour** is earned per patron by deeds he can see: a battle at his side (+8 won, +3 lost), a
  tournament in his town (+6), a week in his company (+4), bandits beaten in his shire (+3), an
  office served out (+6), an offering to a bishop (+5, noticed once a week). Desertion costs 25.
- **Soldiering**: daily wages by degree (15 to 90), a 21-day term, stay within reach of your lord
  or be struck off as a deserter after 5 days. Without a realm of your own you ride as his hired
  sword and share his wars. A lord who leads no men in the field keeps no company: nobody can
  enlist with him, and a soldier already in his service waits. Those days are idle: no wage, no day
  on the term or the service roll, no favour, and no desertion however long it lasts. When the lord
  takes the field again the 5 days start from the last idle day. Leaving such a lord before the
  21 days are served is a release and costs no favour; a served term is still an honourable
  discharge.
- **Manors**: each village has one to three. A held manor pays rent every day (it comes out of
  the village lord's income, so no gold is minted), adds tenants to your party limit, and lets
  you call up tenants in the village (one man per 600 of a manor's yearly rent, 1 to 12 per
  manor). Being at odds with the village's lord for 30 days forfeits it.
- **Offices** pay a yearly fee from their patron and add to your weight in the shire.
- **Inheritance**: your heir takes the manors in livery. He pays a relief (a year's rent) or serves
  the lord 20 days as a soldier. An heir under 18 is in wardship until he comes of age. The heir
  of a titled house starts as a baron; any other heir loses a knight's or baron's degree and starts
  as an esquire.

## Power without ruling towns

Every shire has a government and a balance of power.

- **Government** decides who takes the farm of the shire (15% of its seats' taxes): the Crown in
  a royal shire, the palatine house in Lancaster and Chester, the Bishop of Durham in his
  palatinate, whose land no layman can buy. Configured in `src/technical-config/jurisdictions.config.xml`.
- **Power** is counted per house from its manors, offices, seats and palatine right, plus half
  the power of the houses it retains. A house with 35% of a shire and a clear lead dominates it
  and draws douceurs from the others, whoever holds the castle.

## Lords use it too

Affinities are seeded from feudal allegiance when a campaign starts. Every week lords retain
willing lesser houses (a house that leaves its lord, for whatever reason, gives back the offices that lord gave it and
keeps what it holds of others; a man who walks away of his own will also loses the favour he had with that lord, so he
cannot ask for the same office back the next day), fill vacant offices with their own men (a lord with no man of his own turns to the gentry of the
shire, the houses that lord over its seats, and among those to a house that wears nobody's livery
before another lord's man), and buy manors. A patron never gives an office to a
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
and broken words; below 25 his retainers leave him. A retainer whose house belongs to a realm also
leaves a lord who is not of that realm, or of none; this costs nobody his name, the offices the
lord gave come back, and a promise of a barony does not hold the house (the promise itself
stands). A retainer of no realm is left alone. A retainer who has come to stand above his lord in
degree leaves him on the same terms, promise or no promise; a retainer of his lord's own degree
stays, for a man his lord raised stays his man. At the same weekly review every indenture is
re-rated to the fee of the retained house's present degree, up or down: a knight made a baron
draws 5000 a year from then on. A lord cannot cast off a house while the head of that house holds
his open promise of a barony; the house itself may still walk away. Each week a lord whose head cannot show one week of
all his retainers' fees in gold loses 3 points; no gold is taken for it, the fees themselves are
drawn in the daily accounts. The lords' own battles move it by 2, a town
or castle won adds 4 and one lost takes 4 away, and the head of the house being taken prisoner
costs 5. A lord who gives an office to one of his own retainers is thought a better lord for it
(3 points), though no more than three such gifts count in one week for any one lord; an office
given to a house of the shire's gentry who is not his man earns nothing. Each week every name
fades one step back towards the middle (50), so that a good name must be kept up by new deeds
and a bad one can be lived down. The player's name fades with the rest, also while he is a
mercenary or of no realm. Retained houses, the player included, follow their lord into his
private wars.

## The player as a lord

No house picks the player for its lord in the weekly round, and the round leaves the offices in
his gift vacant. He does both himself, from the ledger.

- **Retaining** (Affinity page, "Houses that would take your fee"): a house is listed when the
  weekly round would let it take his fee. It is of his realm and of lesser degree, is not his
  enemy, does not dislike him, and his livery has room at his degree. A house that serves another
  lord is listed only when the player's good lordship is at least 10 points above that lord's, and
  no house is listed while his good lordship is below 25. When nobody is listed the page says
  why: he is of no realm, his livery is full, his name is below 25, or houses of his realm think
  too ill of him (the page counts the houses that only their ill will keeps away).
  "Retain" seals the indenture for the yearly fee of the house's degree; a house that comes over
  from another lord gives back the offices that lord gave it. To retain a house by his own hand
  he must hold one season of its fee in gold (21 days of the year's 84: 250 for a gentleman, 500
  for an esquire, 875 for a knight, 1250 for a baron). The gold is shown, not taken, and a house
  he cannot pay yet stays on the list. Each week he is told when more houses than the week before
  would take his fee.
- **Paying them**: the fees leave his purse day by day. Each week that he holds less gold than one
  week of all his fees, his good lordship falls by 3 and he is told so. Nothing else happens until
  his name sinks below 25, when his retainers leave as they leave any lord.
- **Leaving the realm**: at the next weekly round every retainer whose house belongs to a realm
  leaves him if he is no longer of it, and he is told why. His good lordship does not change.
- **Dismissing** (the "Dismiss" button beside each of his retainers): the house gives back his
  livery and the offices he gave it, and his good lordship falls by 5. A house whose head holds
  his open promise of a barony cannot be dismissed: its row has no button and says so, until he
  takes his word back or the war settles it.
- **Offices in his gift** (Offices page): the offices of the seats he lords over, and of a shire
  he governs. A vacant one shows up to three houses he could give it to, his retainers first, then
  the gentry of the shire who wear nobody's livery, then the gentry in another lord's livery (the
  row names that lord), under the same bars the lords apply. Giving an office to his own
  retainer raises his good lordship by 3. "Take back" empties an office he gave and costs him 4,
  so giving and taking back never raises his name.
- **Promising a barony** (Affinity page, while he leads a side of a private war): under his
  retainers, each knight's house of his livery gets a row "Promise <barony>", the barony of his
  enemy's that he could award. The word is given to the head of the house and no favour is asked
  or spent. A house of any other degree is not offered one, nor a head who already holds a lord's
  open promise. One barony carries one promise: once his word for it is given he has nothing left
  to promise on that war, until he takes that word back. A house whose word he took back is not
  offered his word again on the same war, and its own row says so ("They will not take your word
  twice in one war."). When he has a knight's house to promise but no barony,
  one row "No barony to promise" says why: his one barony is already promised, or his enemy holds
  no baron's seat that he could give away (holding the title without its seat is not enough).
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
  is void and nobody is judged. He is told the outcome of each promise he gave.
- **The new baron** stays in his livery while he is of the player's own degree or lower: a man
  his lord raised stays his man. At the next weekly round his fee is re-rated to a baron's, 5000
  a year, and the player is told. A retainer who comes to stand above the player leaves him at
  the weekly round, and the player is told; his good lordship does not change and an open promise
  does not hold such a house. A new indenture between equals would be refused, so if a house of
  his own degree ever leaves him he cannot retain it again until he outranks it.

## Where the code is

- `Bannerlord.Affinities.Domain`: the rules, no game types. One folder per subject (Standing,
  Service, Retaining, Patronage, Estates, Inheritance, Offices, Jurisdiction, Accounts).
- `Bannerlord.Affinities`: saved registries, campaign adapters, behaviours, the two game models
  (clan finance, party size), the ledger pages and screen, console commands.
- `Bannerlord.Affinities.API`: `IAffinitiesApi` for a host mod.
- `DellarteDellaGuerra.Integration/Affinities/`: DADG's side. Shires from the title tree,
  peerage from titles, overlords from allegiance, baronies and claims (`ClaimOrigin.Promise`),
  feuds from private wars.
- Rules are pinned by Gherkin in `doc/features/affinities-*.feature`, one scenario per unit test.

## Console commands (testing)

`affinities.status`, `affinities.page <name>`, `affinities.press <page> <row>` read and work the
ledger exactly as the screen does; `affinities.open_ledger [page]` opens the screen itself.
`affinities.set_rank`, `set_favour`, `set_good_lordship`, `grant_manor`, `deed`, `victory`,
`lord <verb> <clan>`, `settle_war`, `succession`, `draw_accounts` set the stage.
`affinities.lord attendance` prints what the daily attendance test sees for the lord you
soldier under (his party, the distance, whether the day would count).
`affinities.shires`, `manors`, `offices`, `affinities`, `accounts` list the world.

## Sizes, as measured in play

Run 18 (2026-11-30, the DADG map) counted 101 houses, every one of them a knight's house or
greater, and 688 offices. A house holds two offices at most, so about 160 offices are held at any
time and the rest, mostly village bailiwicks, stay in their patrons' own hands. That is meant: the
houses of the map are the nobility, and the bailiwicks are the places a rising man asks for first.
The ledger says "Kept in its patron's own hand" for such an office.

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
indenture after 26 days, but a lord retains only gentlemen, and the grant of arms wants 150 renown
or 5,000 denars. He had neither and was not moving towards the renown at all.

### Projected, not measured

These follow from the rules and the rates above. No run has played them through.

| Rung | By this road | About |
|---|---|---|
| Gentleman | Wages alone, from 1,000 denars, at the full commoner wage (105 a week, no losses) | 38 weeks, a little over 3 game years |
| Gentleman | Wages as the run earned them (59 a week net) | 68 weeks, over 5 game years |
| Gentleman | Renown (150) from battles fought in person, tournaments, or money from trade and loot | Not measured. This is the road a player is meant to take; the run did not try it |
| Esquire | Ask the lord once a gentleman | The same day, when favour with him is already 20 (26 days of service in the run) |
| Knight | 40 favour with the lord, then a battle won at his side within 30 days | About 6 weeks of service with one lord at 6.4 a week, counted from no favour. Favour earned as a commoner counts |
| Baron | A lord's promise (knight, his man, 50 favour) kept after his private war is won | Depends on a private war being fought and won. Not measured |

So the pace is set almost wholly by how fast the player makes his name or his purse before he
bears arms. A man who only draws his wage waits years; after the grant of arms the next two rungs
are a matter of weeks.

## What it leaves out

These are known and were left as they are. None is a fault found in play.

- **Every house of the map is a knight's house or greater.** The gentry below that is only the
  player. So a lord who is the player has no esquire's house to dub, and dubbing by the player is
  not built. Dubbing the player by his lord is.
- **The Offices page lists the shire the player stands in.** "Offices in your gift" lists every
  seat he lords over and the shire he governs, wherever he is. The Shires page lists the realm.
- **One see is configured, the palatinate of Durham.** It was the one ecclesiastical palatinate of
  the time. Another is a config entry, not code.
- **A barony is promised only when the enemy holds its seat.** Holding the title without the seat
  gives the lord nothing to hand over.
- **Soldiering does not count towards the grant of arms.** Wages do, slowly, through the purse.
  The pace of the first rung was measured in run 20 and kept as it is.
- **A lord does not offer the player land to enlist him.** A promise of a barony is asked by a
  knight of his livery with favour of 50, while the lord is at private war. He does not make the
  offer first.
- **The test command `affinities.settle_war` settles the promises of a war and leaves the war
  itself running.** It is a fixture for staging, not a way to end a war.
