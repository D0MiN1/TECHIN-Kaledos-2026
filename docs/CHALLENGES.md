# Oficialūs Grinčo trukdžiai

Šiame registre yra tik autoriaus pateikti oficialūs konkurso trukdžiai. Pagal pateiktas konkurso sąlygas trukdžiai skelbiami gruodžio 2–22 d. Jų įgyvendinimas sudaro 40 % vertinimo. Kūrimo pradžia – 2026-12-01.

## Integravimo tvarka

1. Įrašyti numerį, gavimo datą ir tikslų originalų tekstą. Jei paskelbimo data žinoma atskirai, nurodyti ir ją.
2. Susieti sąlygą su kelrode žvaigžde, šukių paieška arba kelione iki vidurnakčio. Aprašyti žaidėjo pasirinkimą ir pamatuojamą mechanikos rezultatą.
3. Parinkti stabilų ID. Patikrinti esamus komponentus ir pritaikyti mechaniką konkrečiai vietai ar situacijai.
4. Pagal poreikį susieti aktyvavimą ir progresą su pasaulio įvykiais, užduočių žurnalu ir kontroliniu tašku.
5. Patikrinti naują mechaniką, ankstesnes funkcijas ir našumą. Įrašyti tik faktinius bandymų rezultatus, matavimo sąlygas ir nepatikrintus aspektus.
6. Sukurti atskirą `challenge-NN: implement ...` commit angliška žinute. Įregistruoti jo ID ir po testų išsiųsti į GitHub.

## 01 · Klampios pusnys

**Užregistruota** 2026-12-03. **ID** `challenge-01`.

> Klampios pusnys. Grinčas supustė sniegą ant kelių. Užduotis: sukurti zonas, kuriose veikėjas juda dvigubai lėčiau.

**Interpretacija.** Grinčas užpustė kelią į trobelę, rytų ir šiaurės kelius. Ant keterų liko trijų pirštų pėdsakai. Prieš Kūčių vidurnaktį žaidėjas sprendžia, ar bristi trumpesniu keliu, ar rinktis ilgesnį miško taką ir prisirinkti malkų.

**Mechanika.** Pusnyje horizontalus ėjimo, bėgimo ir pritūpusio veikėjo greitis sumažėja iki 50 %. Persidengiant kelios pusnys poveikio nesumuoja. Išėjus grįžta įprastas greitis. Pusnys aktyvios nuo žaidimo pradžios. Zonos formą nustato jos padėtis ir mastelis, o vertikalų diapazoną – `StickySnowChallenge` duomenys.

**Progresas.** Pirmas įžengimas registruoja `challenge-01.encountered`, išėjimas už visų pusnių ribų registruoja `challenge-01.completed`. Pastarasis įvykis užbaigia pasirenkamą istorijos žurnalo tikslą. Kitą kartą įžengus pusnis ir toliau lėtina. Kontroliniame taške įrašytas progresas atkuriamas ir išsaugojus pusnies viduje.

**Patikra.** 2026-12-03 praėjo 21 iš 21 Unity testo. Du Play Mode bandymai tikrino zonų ribas, apėjimą, greičio santykį trimis judėjimo būdais, persidengimą, ištvermę ir greičio atkūrimą. 2026-12-04 praėjo 30 iš 30 Unity testų. Sistemos testai apima aktyvavimo sąlygą, įvykių vienkartiškumą, žurnalo tikslą ir dviejų būsenų atkūrimą po scenos perkrovimo.

**Našumas.** Unity redaktoriaus Play Mode, turgaus scena su trimis pusnimis. Tikrinti trys centrų taškai ir vienas taškas už zonų. Po apšilimo atlikta 15 serijų po 10 000 geometrijos ir aktyvavimo patikrų. Serijų mediana – 0,230 µs vienai patikrai, matuotame cikle skirta 0 B valdomos atminties. Tai trukdžio skaičiavimo matavimas.

**Istorija.** Pirmasis mechanikos commit – `1f023a2` („Implement Grinch challenge 01: sticky snowdrifts“). Integracija su žurnalu ir kontroliniais taškais – `f9a1711`. Bendra infrastruktūra – `a2f7e7c`.


## 02 · Varvekliai

**Gauta** 2026-12-04. **ID** `challenge-02`.

> Varvekliai. Grinčas apkalė uolas aštriais varvekliais. Užduotis: veikėjui priartėjus, varveklis sudreba ir po sekundės nukrenta.

**Interpretacija ir mechanika.** Prie abiejų tarpeklio tiltų po apsnigta atbraila slepiasi po tris varveklius. Ledas pradeda drebėti, kai veikėjas priartėja iki 2,4 m arba kai jo greitis ir kryptis rodo, kad kritimo metu jis bus po atbraila. Plyšiai ant žemės žymi tris fiksuotas smūgio vietas. Ledas krenta po vienos žaidimo sekundės. Galima sustoti arba pasitraukti į šoną. Visa grupė atima daugiausia 15 procentinių punktų sveikatos. Modelis sukurtas šiam projektui.

**Progresas.** Pirmas drebėjimas registruoja susidūrimą. Pirmas kritimas iki žemės įvykdo pasirenkamą žurnalo tikslą. Žaidėjas gali jį pasiekti iš saugios vietos. Kiekvienos atbrailos būsena, praėjęs laikas ir jau pritaikyta žala įrašomi į istorijos kontrolinį tašką. Senesniame įraše varvekliai pradeda kabėdami.

**Patikra.** 2026-12-04 Unity redaktoriuje praėjo 32 iš 32 testų. Du nauji Play Mode testai patikrino priartėjimo ribą, matomą svyravimą, vienos sekundės terminą, pauzę, išsisukimą, vienkartinę žalą ir kontrolinio taško atkūrimą drebant bei po kritimo.

**Ankstesnės versijos našumas.** Istorijos scenoje matuotos dvi laukiančios atbrailos. Po apšilimo, per 15 serijų po 10 000 patikrų, serijų mediana buvo 0,197 µs vienai patikrai. Matuotame cikle skirta 0 B valdomos atminties. Nukritusio objekto atnaujinimas išjungiamas.

**Mechanikos commit** `b7f30ba`.

## Žiemos perėja · 03–15

„StoryTrial“ scenoje pradėk žaidimą ir prie žalio žibinto kairėje naudok sąveikos klavišą (pradinis E). Perėjoje eik į kairę aukštyn (W + A esant pradinei kamerai). Abiejuose tako galuose žibintai grąžina į miestelį. Pasirenkamų tikslų būseną rodo žurnalas (J). Pagrindinei misijai tebėra reikalingos 12 tikrų šukių. Perėjoje laikas ir išgyvenimo rodikliai toliau keičiasi.

**Patikra 2026-12-17.** „Unity“ redaktoriuje praėjo 49 iš 49 „Techin.EditTests“ testų. Kiekvieno trukdžio testas nurodytas žemiau. Papildomas „PassCheckpointTests“ patikrino žibintą, dalinai surinktą raktą ir apverstą valdymą po scenos perkrovimo. Įrašomi istorijos įvykiai ir atskirų trukdžių būsenos. Atkūrus eglių užduotį dabartinis etapas rodomas iš pradžių. Testai perkelia veikėją į atskiras vietas. Visas takas vienu žygiu rankiniu būdu nepatikrintas.

**Našumas.** Veikėjui stovint miestelyje matuoti visų 13 trukdžių „Tick“ iškvietimai po apšilimo. 15 serijų po 1 000 ciklų mediana siekė 1,73 µs vienam visų trukdžių ciklui. Cikluose skirta 0 B valdomos atminties. Matavimas neapima piešimo, fizikos, HUD ar aktyvių efektų.

Toliau nurodyta užduočių gavimo data. Atskiros paskelbimo datos nepateiktos.

### 03 · Anglių lietus

**Gauta** 2026-12-16. **ID** `challenge-03`. **Commit** `f083001`.

> Anglių lietus. Grinčas mėto anglis, kurios kelia juodus dūmus. Užduotis: anglis sudūžta ir kelias sekundes ekranas aptemsta.

Trys anglys krenta sekundę, skyla į gabaliukus ir pakelia juodus dūmus. Vaizdas pritemsta trims sekundėms ir palaipsniui pašviesėja.

**Patikra** `CoalRainTests` praėjo.

### 04 · Apversti ženklai

**Gauta** 2026-12-16. **ID** `challenge-04`. **Commit** `7b68de5`.

> Apversti ženklai. Grinčas apsuko kelio rodykles į priešingą pusę. Užduotis: veikėjui palietus apverstą ženklą, valdymas kelioms sekundėms susikeičia: kairė tampa dešine, o dešinė – kaire.

Palietus rodyklės stulpą keturioms sekundėms apsiverčia horizontali judėjimo ašis. Stovint vietoje poveikis nesikartoja.

**Patikra** `TwistedSignTests` praėjo.

### 05 · Trys rakto dalys

**Gauta** 2026-12-16. **ID** `challenge-05`. **Commit** `e6cea81`.

> Grinčas paslėpė tris rakto dalis. Užduotis: vartai atsidaro tik surinkus visas tris dalis.

Auksinės dalys renkamos sąveikos klavišu bet kuria tvarka. Kiekviena turi atskirą įvykį. Bandomojoje scenoje trečioji pašalina vartų kliūtį.

**„MainWorld“ atnaujinimas** `d97f321`. Kelionė prasideda už užrakinto miestelio. Tris dalis saugo miško, ežero ir dirbtuvių varpai. Suskambinus visiems trims, vartus reikia atrakinti klavišu **E**. Kol vartai užrakinti, keltuvas neveikia. Atkuriant įrašą įskaitomi ankstesni varpų ir rakto dalių įvykiai.

„MainWorldTests“ tikrina vartus, šukių pasirodymą, žygio atkūrimą ir pergalę. Praėjo visi 59 „Techin.EditTests“ testai. Atskirai „Unity Play Mode“ patikrinti trys keliai nuo pradžios iki varpų su užrakintais vartais naudojant „CharacterController“.

**Patikra** `KeyGateTests` praėjo.

### 06 · Pėdsakai

**Gauta** 2026-12-16. **ID** `challenge-06`. **Commit** `13c4a0e`.

> Grinčas palieka pėdsakus ant ledo. Užduotis: saugu eiti tik žaliais Grinčo pėdsakais, o kitur ledas lūžta.

„MainWorld“ scenoje žaliais pėdsakais pasiek salą nuo šiaurinio arba pietinio kranto. Nukrypus atsiveria eketė, veikėjas grįžta į krantą. „StoryTrial“ scenoje išliko ankstesnė 11 pėdsakų brasta.

**Patikra** `FrostTracksTests` praėjo.

### 07 · Netikra šukė

**Gauta** 2026-12-16. **ID** `challenge-07`. **Commit** `74c9846`.

> Grinčas sumaišė šukes. Užduotis: paimta netikra šukė pavirsta anglimi, o šalia pasirodo raštelis su užuomina apie tai, kas nutiko prieš 50 metų.

Vietoje šukės lieka anglis. Raštelyje užsimenama apie berniukui prieš 50 metų atsiųstą anglį ir laikrodį į rytus nuo archyvo. Tikrų šukių skaičius nesikeičia. Atnaujinta užuomina `8c8ecaa`. Praėjo `VerifyFalseStar` ir `MusicBoxesRewardExplorationOnceAndSurviveReload`.

**Patikra** `FalseStarTests` praėjo.

### 08 · Užpustytas kelias

**Gauta** 2026-12-16. **ID** `challenge-08`. **Commit** `6c88d68`.

> Grinčas sukėlė pūgą, kuri užpusto kelią. Užduotis: pūgos metu ant kelio atsiranda sniego kauburiai, kuriuos reikia peršokti.

Artėjant nuo bet kurio tilto vėjas per maždaug 2,6 sekundės iš kairės į dešinę supusto dvi pusnis. Antra pusnis pradeda kilti kiek vėliau. Kiekvienos atkarpos kliūties aukštis priklauso nuo susikaupusio sniego. Po stovinčiu veikėju sniegas nekyla. Abi pusnis peršok tarpo klavišu eidamas kalno link. Po antro šuolio vėjas per maždaug 1,7 sekundės nupučia sniegą. Viršutinės trukdžio užuominos pašalintos. Pagalba liko žemėlapyje ir paspaudus Q.

2026-12-30 · `56c4097` · Praėjo `VerifyBlizzardBanks`, `SnowLeavesRoomForStandingTravellerThenSettles`, `CrosswindBuildsBeforeArrivalAndClearsAfterTwoJumps` ir `RestoreWorldThenLightCaveBeacon`. Šuolių testas naudoja nustatytas veikėjo pozicijas virš keterų. Sniego augimas tikrintas ir „MainWorld“ kameros kadruose.

**Patikra** `BlizzardBanksTests` praėjo.

### 09 · Žalias rūkas

**Gauta** 2026-12-16. **ID** `challenge-09`. **Commit** `22d7dad`.

> Žalias rūkas. Grinčas leidžia žalią rūką. Užduotis: jei veikėjas patenka į rūką, jis teleportuojamas į žaidimo pradžią.

„MainWorld“ oloje saugiai praeik pro slenkantį rūką vienu iš dviejų takų link kelrodžio. Tikslas įskaitomas tik kirtus tolimąją zonos ribą. Palietus rūką veikėjas grąžinamas į medžiotojų stovyklą. Tai galioja ir vėliau, kai tikslas jau įskaitytas. Uždirbtas įrašas išlieka.

2026-12-22 pataisa `d80cfee`. „Unity“ testas `OnlyASafeCrossingAwardsTheObjectiveAndTheMistStaysDangerous` praėjo. Patikrintas nutrauktas bandymas, įėjimas iš priešingos pusės, atkūrimas viduryje kelio ir grąžinimas į pradžią prieš įskaitymą bei po jo. Per visą žygį tikslas įskaitytas vakariniame take, likus 172,30 žaidimo minutės.

**Patikra** `EmeraldMistTests` praėjo.

### 10 · Šviesos bijantys šikšnosparniai

**Gauta** 2026-12-16. **ID** `challenge-10`. **Commit** `7197c91`.

> Šviesos bijantys šikšnosparniai. Šikšnosparniai saugo kelią olose. Užduotis: juos galima nubaidyti tik paėmus žibintą, kuris dega ribotą laiką.

„MainWorld“ žibintą pasiimk miestelio aikštėje prie šiaurinio tako (**E**). Žemėlapyje jo vietą iki paėmimo rodo auksinė žvaigždė. Žibintas išlieka išsaugojus ir įkėlus žaidimą. Prie olos jis automatiškai įsižiebia 8 sekundėms. Priėjus su šviesa būrys iškart atlaisvina praėjimą. Šikšnosparniai apsisuka po arka ir išsisklaido oloje. Jei šviesa užgeso per anksti, atsitrauk bent 6 metrus nuo būrio ir vėl prieik.

**Patikra** `CaveBatsTests` praėjo.

### 11 · Ledo kerai

**Gauta** 2026-12-16. **ID** `challenge-11`. **Commit** `6fba430`.

> Ledo kerai. Grinčas užkerėjo eglių mišką. Užduotis: veikėjui praeinant, eglės sustingsta į ledą ir paleidžia aštrias ledo adatas.

Šešios eglės pamėlynuoja ir po 0,7 s iššauna adatas skersai tako. Pataikymas atima 9 procentinius punktus sveikatos vieną kartą per salvę.

**Patikra** `FrozenSprucesTests` praėjo.

### 12 · Sargas su mįsle

**Gauta** 2026-12-16. **ID** `challenge-12`. **Commit** `bd68085`.

> Sargas su mįsle. Sniego senis užtveria kelią ir užduoda klausimą apie Kalėdas. Užduotis: teisingai atsakius jis pasitraukia, o neteisingai atsakius veikėjas grąžinamas atgal į žaidimo pradžią.

Pasirink vieną iš trijų gruodžio datų. Teisingai atsakius kelias lieka laisvas, klaida grąžina į miestelį.

**Patikra** `SnowKeeperTests` praėjo.

### 13 · Pikti pingvinai

**Gauta** 2026-12-16. **ID** `challenge-13`. **Commit** `565d6b6`.

> Pikti pingvinai. Kalėdų Senelis per Kalėdas pamiršo pingvinus. Užduotis: pingvinai puola veikėją, kol šis neatiduoda jiems dovanos - dalies surinktų taškų.

Trys pingvinai persekioja savo ruože. Pirmąkart sutikus skiriama po tašką už tikrą šukę ir įveiktą 03–12 trukdį. Dovana kainuoja trečdalį taškų, apvalinant žemyn, bent vieną. Šukės lieka.

**Patikra** `LostPenguinsTests` praėjo.

### 14 · Grinčo juokas

**Gauta** 2026-12-16. **ID** `challenge-14`. **Commit** `71d30fb`.

> Grinčo juokas. Grinčas garsiai juokiasi iš savo olos. Užduotis: iš dangaus krenta didelės raidės „CHA CHA CHA“, kurios yra kliūtys, ir nuo jų reikia išsisukti.

Pasigirsta sintezuotas garsas, auksinės žymės perspėja apie tris krentančių raidžių bangas. Raidės užstoja kelią, pataikius bandymas kartojamas.

**Patikra** `FallingLaughterTests` praėjo.

### 15 · Eglių atmintis

**Gauta** 2026-12-16. **ID** `challenge-15`. **Commit** `a83ef0f`.

> Grinčas užbūrė eglutes ir užrakino kelią per mišką. Užduotis: eglių lemputės sumirksi tam tikra tvarka, o veikėjas turi tą tvarką atsiminti ir paliesti egles ta pačia seka. Kiekvieną kartą seka pailgėja viena egle, o suklydus viskas prasideda iš naujo.

Stebėk keturias egles, tada paliesk jas parodyta tvarka. Etapai turi 3, 4 ir 5 prisilietimus. Suklydus vėl pradedama nuo trijų. Žibintas leidžia pakartoti demonstraciją.

**Patikra** `MemoryForestTests` praėjo.

## Pagrindinio pasaulio integracija 2026-12-17

„MainWorld“ trukdžiai išdėstyti aplinkoje pagal [teritorijų lentelę](World/README.md). Ankstesnė tiesi perėja prie žalio žibinto lieka „StoryTrial“ bandymams. Pusnys ir varvekliai naudoja savo komponentus, 03–15 naudoja perkeltus „Challenge N“ žymeklius. Pagrindinėje scenoje patikrinta eglių seka, rakto vartai, ledo brasta, žibintas, sargas, šukių sąlygos ir žygio atkūrimas. Integracijos įrašai `9114218` ir `ac58063`. Visi 51 redaktoriaus testai praėjo.

## 16 · Sunkėjanti dovana (challenge-16)
Gauta 2026-12-17. „16 Grinčo trukdis:  Veikėjas turi nunešti dovaną iki lygio pabaigos. Užduotis: kas kelias sekundes dovana sunkėja, todėl veikėjas juda vis sunkiau.“

Įminus sargo mįslę [dovana](World/Gift.png) keliauja ant nugaros iki olos kelrodžio. Kas 3 žaidimo sekundes svoris didėja nuo 2 iki 12 kg po 2 kg, greitis mažėja iki 60 %. E pristato dovaną ir grąžina greitį. Pergalei dar reikia visų 12 šukių. Įrašomas nešimo laikas ir pristatymas.
Commit 2e9d79a. Unity Edit Mode 54/54, įskaitant pusnį, tiltą, įrašo atkūrimą ir finalą.

## „MainWorld“ maršrutų peržiūra

Išliko visi 16 paskelbtų trukdžių. Pradinė [medžiotojų stovykla](World/HuntersCamp.png) ir miestelio vidus palikti pailsėti. Trukdžių išdėstymas ir praretintos dekoracijos įrašytos 938e854. Varvekliai kabo prie tiltų prieigų, anglys krinta tarp dirbtuvių kaminų ir arkos, apsukta rodyklė stovi slėnių kryžkelėje, o netikra šukė vilioja prie archyvo. Vietinės varpų užuominos įrašytos 1559ace.

| Nr. | Mechanikos pokytis | Commit |
|---|---|---|
| 06 | Tikrinami visi 11 pėdsakų nuo pietinio kranto. Saugomas kitas žingsnis. | d417258 |
| 08 | Tikrinama, ar veikėjas iš tiltų pusės ore kirto abi pusnis. | b57938f |
| 09 | Rūko debesys ir kontakto zona slenka kartu per olos išsišakojimą. | 33eef33 |
| 11 | Prie perskilusio akmens adatos paleidžiamos anksčiau, kai žaidėjas artėja taku. | 0257f3d |
| 13 | Pabudęs varpas duoda du taškus. Gavę dovaną ir išgirdę ežero varpą pingvinai rodo kelią iki salos. | 05ce1e4 |
| 14 | [„CHA“ bangos](World/CaveLetters.png) leidžiasi iki olos grindų. Įspėjimai kartojasi kas 1,02 s. | 63eaab2 |

„Unity“ redaktoriuje praėjo 59 iš 59 testų. Papildomai žaidimo režimu „CharacterController“ perėjo 11 pėdsakų taką ir dviem šuoliais įveikė abi pusnis. Atskirai patikrintos varpų prieigos užrakintais vartais. Tai atskirų atkarpų bandymai. Visas žygis rankomis nepereitas.

## 17 · Žaisliukų lavina (challenge-17)

Gauta 2026-12-22. „17 Grinčo trukdis: Žaisliukų lavina. Kartu su sniegu nuo kalno rieda dideli eglutės žaisliukai. Užduotis: žaisliukai atšoka nuo kliūčių į šalis, o pataikęs į veikėją žaisliukas sudūžta ir atima vieną gyvybę.“

Kalno šlaitu rieda trys žaisliukai. Atšokę nuo dviejų akmenų jie keičia kryptį. Žaidėjas turi vieną gyvybę, todėl tiesioginis smūgis užbaigia bandymą. Pradinė versija `4dd5d35`.

2026-12-30 · `7a1f35f` · Pasitraukus žemyn, išėjus į šoną ar įveikus šlaitą nauji žaisliukai nebepaleidžiami. Jau riedantys toliau atšoka nuo akmenų, lygumoje sulėtėja ir sudūžta papėdėje. Grįžus į neįveiktą ruožą judantys žaisliukai išlaiko savo trajektorijas. Už ruožo ribų veikėjas saugus.

Praėjo trys `LaunchedOrnamentsFinishTheirRunAfterExit` atvejai, `ReturningToSlopeKeepsTheSameRollingOrnament` ir `OrnamentsBounceShatterAndCostOneLife`. „MainWorld“ kameros kadruose patikrinta, kaip trys žaisliukai baigia riedėti veikėjui stovint už apatinės ribos.

## 18 · Grinčo šuo (challenge-18)

Gauta 2026-12-22. „18 Grinčo trukdis: Grinčo šuo. Šuo eina veikėjo pėdsakais. Užduotis: kuo ilgiau veikėjas stovi vietoje, tuo arčiau prieina šuo, todėl reikia nuolat judėti. Priėjęs šuo pagriebia veikėjo batą ir nubėga. Be bato veikėjas eina lėčiau, kol jo neatgauna“

Šuo laukia medžiotojų stovykloje. Po 5 s jis ima sekti žaidėjo pėdsakais visame pasaulyje. Per 28 s greitis padidėja nuo 2,45 iki 6,35 m/s. Šuo juda aplink kliūtis, kerta tiltus ir lieka pasaulyje, net kai žaidėjas toli. Oloje sargas gali trumpam pagreitinti tą patį šunį iki 8,4 m/s. Įteikus nuotrauką persekiojimas baigiasi.

Pavogęs kairįjį batą šuo sprunka. Žaidėjui lieka 63 % įprasto greičio. Virš sveikatos juostos rodoma kryptis ir atstumas. Atsisuk į šunį ir priėjęs spausk **E** arba savo pasirinktą sąveikos klavišą. Atgavus batą greitis atsistato iškart. Artimiausias 32 s šuo laikosi atokiau, nebent jį pašaukia olos sargas. Įrašas išsaugo šuns vietą, pėdsakus, persekiojimo laiką ir bato būseną.

Pradinė versija `56d650d`. Persekiojimas `f910c84`, takų ir kliūčių derinimas `988de2d`, kryptis ir bato atsiėmimas `54e315d`.

## 19 · Užburtas laikrodis (challenge-19)

Gauta 2026-12-22. „19 Grinčo trukdis: Grinčas užbūrė laikrodį, ir šis ėmė skubėti, todėl žaidimo laikas bėga dvigubai greičiau. Užduotis: veikėjas turi surasti laikrodį ir atidaryti jo langelį, kad jį pataisytų, o viduje randa nuotrauką su Kalėdų Seneliu ir Grinču, darytą prieš 50 metų.“

Iki remonto laikas bėga dvigubai greičiau pagal pasirinktą sunkumą. Laikrodis pažymėtas atlase į rytus nuo archyvo. Paspaudus **E** atsidaro langelis, o žaidėjas randa nuotrauką, kurioje jaunas Kalėdų Senelis ir mažas žalias berniukas puošia eglutę. Iki perdavimo oloje ją galima atversti žurnale. Skaitant laikas sustoja. Pradinis commit `f81745d`, iliustruota nuotrauka ir epilogas `bbeb162`. Praėjo `RepairRunningClockAndKeepPhoto`.

## 20 · Pavogta šukė (challenge-20)

Gauta 2026-12-22. „20 Grinčo trukdis: Pavogta šukė. Veikėjui radus šukę, ją pagriebia paslaptingas šešėlis ir pabėga. Užduotis: veikėjas turi vytis šešėlį, o pasivijęs pamato, kad tai ne Grinčas, o elfas, kuris šnabžda: „Kalėdų Senelis liepė jos neatiduoti.““

Šešėlis pagriebia `postmark` šukę prie dirbtuvių arkos ir bėga į šiaurę. Jį sekti padeda **Q**. Pasivijus **E** atskleidžia elfą ir grąžina vienintelę šukę. Įrašas išlaiko gaudynių vietą. Commit `30780cf`. Praėjo `ChasePreservesExactlyOneShard`.

## 21 · Nuotrauka oloje (challenge-21)

Gauta 2026-12-22. „21 Grinčo trukdis: Grinčo oloje veikėjas susiduria su pačiu Grinču, kuris saugo paskutinę, dvyliktąją šukę. Užduotis: Grinčas puola naudodamas ankstesnius trukdžius (varveklius, anglis, žalią rūką, savo šunį), tačiau jo nugalėti neįmanoma. Kova baigiasi tik tada, kai veikėjas paduoda Grinčui rastą seną nuotrauką: Grinčas nuleidžia rankas, ir šalia šukės atsiveria dėžutė su jo laišku Kalėdų Seneliui.“

Olos vakarinėje nišoje kaukėtas sargas pradeda atakas, kai žaidėjas surenka kitas 11 šukių ir nubaido šikšnosparnius. Nuotraukos perdavimas klavišu **E** sustabdo atakas, atveria laiško dėžutę ir atskleidžia `hearth` šukę. Nuotrauka prisitvirtina prie dangtelio. Vaiko laišką galima skaityti čia ir po įrašo atkūrimo žurnale. Įžiebus kelrodį su 12 šukių ir pristatyta dovana iki vidurnakčio, visa istorija parodoma net praleidus dėžutę. Pradinis commit `1d16b64`, dėžutė ir oficialus laiškas `2c3ff29`. Praėjo `WardenRelentsOnlyForPhotograph`, `RestoreWorldThenLightCaveBeacon`, `OfficialEndingKeepsTheLetterInBothLanguages` ir `MidnightClosesTheFinaleAndFiresOnce`. Patikrų papildymai `46f2bd3`.

## 2026-12-22 · Visų 21 trukdžio patikra

„Unity 6000.6.11f1“ redaktoriuje per kelis tikslinius paleidimus praėjo 24 iš 24 skirtingų testų. Visas projekto testų rinkinys nekartotas.

| Aprėptis | Praėjo | Tikrinta |
|---|---:|---|
| 01 | 1 | Ėjimas, bėgimas ir pritūpimas pusnims persidengiant, greitis ×0,5 |
| 02 | 2 | Sekundės įspėjimas, pauzė, išsisukimas, vienkartinė žala ir atkūrimas |
| 03–15 | 13 | Po vieną `Verify` scenarijų kiekvienam trukdžiui „StoryTrial“ scenoje |
| 16 | 1 | Dovanos svoris, pauzė, išsaugojimas ir vienkartinis pristatymas |
| 17–21 | 5 | Aukščiau nurodyti `LastTrailTests` scenarijai „MainWorld“ scenoje |
| Integracija | 2 | `RestoreWorldThenLightCaveBeacon` ir `LightPreviewPreservesMissionAndRespondsToQuality` |

Integracijos testas patikrina visus 21 žurnalo įrašus, žaidimo atkūrimą, 12 šukių ir pergalę. Jis perkelia veikėją tarp tikrinamų vietų. Atskirame [žygyje be teleportacijų](World/README.md#žygis-be-teleportacijų) įprastais žaidimo valdikliais įveiktas visas maršrutas nuo naujo žaidimo iki pergalės.

## Persekiojimo ir matomumo patikra

2026-12-22 po vaizdo įrašo peržiūros praėjo 17 skirtingų tikslinių „Unity“ testų. Visas žygis su nauju persekiojimu šį kartą nekartotas. Testuose žaidėjas perkeliamas tarp tikrinamų vietų.

- 18 ir 21. Praėjo `HoundTracksStealsAndReturnsBoot`, `HoundPursuesBeyondTheForestWithoutWarping`, `RecoverVisibleBootAmongPenguins` ir `WardenRelentsOnlyForPhotograph`. Patikrintas judėjimas per tiltą iki olos, greitėjimas, pauzė, atkūrimas, bato atsiėmimas ir persekiojimo pabaiga.
- 04, 06, 07, 08, 13 ir 15. Praėjo atitinkami šeši `Verify` testai. Pakeisti ženklai (`a777635`), pėdsakai (`eaacb4f`), netikra šukė ir raštelis (`47133e3`), pusnys (`4688825`), pingvinai ir priėjimas prie jų (`2c02682`, `b5d6d8e`), eglių šviesos ir sekos kartojimas (`8aab730`).
- Dar septyni testai apėmė abi maršruto šakas, namų įėjimus, kamerą, judėjimą ir kritimą ant šlaito, sąveikos matomumą bei įrašo atkūrimą iki olos švyturio. Susiję pakeitimai `988de2d`, `1188dff` ir `063ae66`.
- „MainWorld“ žaidimo lange patikrinta, kaip šuo [pagriebia batą prie stovyklos](World/CampHound.png) ir kaip [jį atsiimti tarp pingvinų](World/LakeCrowd.png). Atsiėmus batą vėl galima sąveikauti su pingvinais. Patikrintas pauzės langas ir eglių seka. Debesų kraštai sušvelninti pakeitimu `cf5b09c`.

## 2026-12-22–23 · Miško takai ir trukdžių užuominos

| Nr. | Pakeitimas | Patikra ir versija |
|---|---|---|
| 03 | Prie dirbtuvių anglys išlekia iš trijų kaminų. Po smūgio jos skyla, o dūmai trumpam aptemdo ekraną. | `VerifyCoalRain`, `CindersLeaveTheFurnacesAndLandOnTheTradeRoad` · `31144aa` |
| 07 | Priėjus prie netikros šukės užuomina apie anglį neatsiranda. Užtrukus pagalba pasirodo tik po sąveikos. | `VerifyFalseStar` · `c273dbe` |
| 11 | Rytiniame take šerkšnas ir šakų judėjimas iš anksto parodo, iš kurios pusės atskries adatos. Trys eglių poros šaudo paeiliui. | `VerifyFrozenSpruces` tikrina įspėjimą, šuolį, atkūrimą ir vienkartinę žalą · `d8ac5b1` |
| 13 | Pasidalijus taškais vienas pingvinas nešasi dovaną. Būrys eina prie varpo, o jam suskambus veda iki Šerkšno šukės. Atsilikus palaukia. | `VerifyLostPenguins`, `GiftTurnsTheFlockIntoGuides`, `RecoverVisibleBootAmongPenguins` · `2e856fe` |
| 15 | Keturios eglės turi skirtingas natas. Po trijų vis ilgėjančių sekų atsiveria abu Lapių giraitės vartai. Pėdsakai veda prie seno medžio ir šukės, šiaurinis išėjimas veda prie ežero. | `VerifyMemoryForest`, `MelodyOpensBothEndsOfTheForestTrail`, `RestoreWorldThenLightCaveBeacon` · `8ea2f9c`, `5c9f23c` |

Per kelis šio atnaujinimo etapus praėjo 19 skirtingų tikslinių testų. Tarp jų buvo praėjimas tuneliu abiem kryptimis (`a7ad319`), aido kryptis prie uolos (`26bc396`) ir žingsnių bei vėjo garsų patikros (`849bc78`). Visas „Hardcore“ žygis po pakeitimų nekartotas. [Naujų takų vaizdai ir valdymas](World/README.md#du-nauji-takai).

## 2026-12-23–27 · Pasaulio peržiūra prieš išleidimą, 01 etapas

Numeriai nurodo anksčiau užregistruotus oficialius trukdžius. Toliau aprašyti jų patobulinimai. Maršrutų ir mechanikų patikros atliktos „Unity Editor“ su „MainWorld“ bei mažesnėmis bandymų scenomis.

| Nr. | Kas pasikeitė | Patikra | Commit |
|---|---|---|---|
| 01 | Pusnyje greitis lieka perpus mažesnis. Išbridus persekiojantis šuo iki 7 s lėčiau ieško pėdsakų. | WalkRunAndCrouchAtHalfSpeedInOverlappingDrifts, šuns būsenos testas | a95407b |
| 02 | Ledo įtrūkimai ant tako rodo vietą, į kurią po sekundės kris varveklis. | IcicleTests | ccc79f7 |
| 03 | Anglis aptemdo ekraną. Pasitraukus nuo smūgio vietos dūmų poveikis mažėja. | CoalRainTests, ExpeditionTests | 0026759 |
| 04 | Apverstas ženklas 4 s sukeičia kryptis, taip pat gali 6 s suklaidinti šunį. | VerifyTwistedSign, ExpeditionTests | ec687d2 |
| 05 | Trys antspaudai suskamba, vartai pakyla per 1,12 s. | RestoreWorldThenLightCaveBeacon, WalkBothBranchesAndBothSlopes | d66aa03 |
| 06 | Šviečiantys pėdsakai veda iš abiejų krantų. Įlūžus grįžtama į tą krantą, nuo kurio pradėta. | VerifyFrostTracks, ReverseCrossingReturnsToTheCorrectShoreAndPersists | e45d9db |
| 07 | Užrašas prie anglies sieja dingusį parašą ir laikrodžio langelį. | VerifyFalseStar | 11f48e8 |
| 08 | Po dviejų įskaitytų šuolių lieka atviras kelias, grįžus pūga iš naujo nesukeliama. | VerifyBlizzardBanks, RestoreWorldThenLightCaveBeacon | 78ff1e2 |
| 09 | Žibintas nušviečia vieną iš dviejų rūko apėjimų. Kristalai atitraukti nuo tako. Susilietus su rūku ir toliau grįžtama į stovyklą. | WalkBothLampTrailsWithTheCharacterController, OnlyASafeCrossingAwardsTheObjectiveAndTheMistStaysDangerous | fcc10a9, 1bad82b, 860ae69 |
| 10 | Uždegto žibinto šviesoje šikšnosparniai išsisklaido į abi puses. | VerifyCaveBats, ExpeditionTests | d378aec |
| 11 | Šerkšno banga prasideda toje pusėje, iš kurios įžengia žaidėjas. | VerifyFrozenSpruces | fc434b7 |
| 12 | Atsakymus galima rinktis ir klavišais 1–3. Sargas pasitraukia nuo tako. | VerifySnowKeeper, ExpeditionTests | 92bed45 |
| 13 | Matoma dovanos kaina. Palydėjus būrį į salą ir paėmus šukę, pingvinai vieną kartą padeda atgauti iki 18 % sveikatos. | LostPenguinsTests | 2e01a61 |
| 14 | Smūgio žymės parausta, juokas žemėja, sėkmė įskaitoma po paskutinio smūgio. | VerifyFallingLaughter, ExpeditionTests | a389d9f |
| 15 | Žiburių eilė seka kameros pusę, matyti paskutinis prisilietimas. | MelodyOpensBothEndsOfTheForestTrail | 1ccafc2 |
| 16 | Žibintui degant dovana vis sunkėja, bet greičio nuostolis sumažėja 45 %. Žibintui užgesus grįžta visa našta. | WeightPauseCheckpointAndOneDelivery, ExpeditionTests | 90d5632 |
| 17 | Blyksnis sniege rodo žaisliuko kryptį po atšokimo. Ties keteros viršumi naujas žaisliukas neatsiranda žaidėjui prieš pat kojas. | OrnamentsBounceShatterAndCostOneLife | 627d814 |
| 18 | Šuo seka ir pametęs kvapą. Kad jis vėl sulėtėtų, turi atsinaujinti persekiojimas. Būsena įrašoma. | HoundTracksStealsAndReturnsBoot, ExpeditionTests | 30fd68c |
| 19 | Erdvėje girdimas tiksėjimas padeda rasti laikrodį. Atvėrus langelį tiksėjimas sulėtėja. | RepairRunningClockAndKeepPhoto | a36ab7e |
| 20 | Pavogtos šukės kibirkštys žymi posūkius link bėgančio šešėlio. | ChasePreservesExactlyOneShard | 34e4f2e |
| 21 | Spalvotos žymės rodo smūgių zonas. Kai po varveklio, anglies ir rūko pašaukiamas šuo, jau galima įteikti seną nuotrauką. | WardenRelentsOnlyForPhotograph, RestoreWorldThenLightCaveBeacon | cdee42a |

Per etapą sėkmingai atlikti 33 skirtingi tiksliniai testai. Lentelėje nurodytos atitinkamų mechanikų patikros. Jos nevertina garso ar meninės kokybės. Nauji „ExpeditionTests“ ir vartų patikra įkelti su `08160c9`. Maršruto testai atskirais ruožais naudoja „CharacterController“. Kampanijos integracijos testas perkelia veikėją tarp užduočių, atkuria žygį su 8 šukėmis ir baigia jį su 12 šukių bei pristatyta dovana. Ankstesnio ištisinio „Hardcore“ žygio šioje versijoje nekartojome.

## 2026-12-29 · Atramos ir takų paviršiai

- 06 · `fde1d38` priartina 11 pėdsakų prie ledo, virš įtrūkimų. Praėjo `VerifyFrostTracks` ir `ReverseCrossingReturnsToTheCorrectShoreAndPersists`.
- 10 · `4a0999f` žibinto apačią sulygiuoja su olos taku prieš paėmimą ir išsekus šviesai. Praėjo `VerifyCaveBats` ir `LampRevealsAMistBypassAndOnlyEasesTheLoadWhileLit`.
- Po `ad67f47` reljefo pataisų praėjo `SceneryMeetsTheGorgeWallsRiverbedAndSnowShelves`, `WalkBothBranchesAndBothSlopes`, `LoadedWalkOnDriftAndBridge` ir `MelodyOpensBothEndsOfTheForestTrail`. Testų papildymai `9f09f93`.

## 2026-12-29 · Užšalusio ežero sala ir Ledo perėjos

- 06 · `71586b3` pakeičia ankstesnį „MainWorld“ taką. [Nuo abiejų krantų](World/LakeStart.png) iki salos veda po šešis prislopintos žalios spalvos pėdsakus. Užtenka vieno tako. Nukrypus nuo jo ledas lūžta, o veikėjas grįžta į pradinį krantą. [Mėlyno ledo šukė](World/IslandVisit.png) pasirodo saloje tik įveikus taką. Šukės ID ir bendras 12 šukių skaičius nepasikeitė.
- `IslandCrossingFromEitherShorePersistsAndRevealsOneShard` praėjo iš abiejų pusių. Patikrintas grąžinimas į krantą, tarpinių žingsnių atkūrimas, judėjimas su „CharacterController“, šukės paėmimas ir išėjimas priešingu taku. Taip pat praėjo `VerifyFrostTracks`, `EchoFollowsTheCutInsteadOfTheCliff` ir `RestoreWorldThenLightCaveBeacon`.
- `4cd7416` pratęsia [abiejų tarpeklio kraštų](World/PassFixed.png) uolų sienas iki dugno. Praėjo `SceneryMeetsTheGorgeWallsRiverbedAndSnowShelves` su 56 kraštinių uolų patikra ir `WalkBothBranchesAndBothSlopes` su abiem tiltais.

Iš viso praėjo 7 iš 7 tikslinių testų. Kampanijos integracijos testas atkuria žygį ir tikrina pergalę su 12 šukių, perkeldamas veikėją tarp užduočių. Vaizdai užfiksuoti „Unity Game View“ su bandymui nustatyta kamera ir išjungtu HUD.

## 2026-12-30 · Pasaulio kolizijos

- 04 · `1e5c1b9` sutvirtina rodyklės stulpą. Valdymas apsiverčia prisilietus prie jo krašto. Praėjo `VerifyTwistedSign` ir `SolidTrailPropsStillRespondAtContact`.
- 10 · `b6d4c8b` pritaiko olos angą ir skliautą prie matomų uolų. Praėjo `VerifyCaveBats` ir `WalkBothBranchesAndBothSlopes`.
- 12 · `039f0bb` perkelia sargo kolizijos kapsulę kartu su juo. Atsakius į mįslę keliu gali eiti veikėjas ir šuo. Praėjo `VerifySnowKeeper` ir `HoundPursuesBeyondTheForestWithoutWarping`.
- 15 · `f0bf071` prideda tvirtą melodijos kartojimo varpų pagrindą. Praėjo `SolidTrailPropsStillRespondAtContact` ir `MelodyOpensBothEndsOfTheForestTrail`.
- `de88b8a` priderina uolų, tvorų, žibintų ir paštininko kolizijas, atlaisvina tiltų prieigas ir pašto laiptus. `c3c24b2` užtvaras pašalina iškart atrakinus kelią arba atkūrus išsaugotą žaidimą.

Per keturis „Unity“ paleidimus praėjo 24 skirtingi tiksliniai testai, skaičiuojant paskutinį kiekvieno rezultatą. Testų pakeitimai įkelti su `21deafa`. „MainWorld“ scenoje aptikti 1 752 aktyvių objektų kolizijų komponentai. Patikrinta 618 uolų septyniose teritorijose, vieta prie 12 šukių ir galimybė pasiekti 58 aktyvius sąveikos taikinius. „CharacterController“ testai abiem kryptimis patikrino abu tiltus ir 12 namų įėjimus. Testai pradeda atskirus ruožus nustatytose vietose. Kampanijos patikra perkelia veikėją tarp užduočių ir pasiekia pergalę su 12 šukių.

## 2026-12-30 · Perėjų šukė ir laikrodis

- 08 · `3ed5466` palieka abu šuolius kaip papildomą užduotį. Pusnys nebeatrakina šukės. Praėjo `CrosswindClearsAfterTwoJumpsWithoutAwardingAShard` ir `JournalSeparatesTheOptionalCourierFromShardRequirements`.
- 19 · Laikrodžio taisymas atskleidžia Laikrodžio šukę į vakarus nuo viršutinės keltuvo stotelės. Išsaugotas ankstesnis ID `deep-snow`. Jau surinkta šukė lieka įraše. `e0487e5` didina bazinį greitį nuo 0,28 iki 0,35 žaidimo minutės per sekundę. Praėjo `RepairRunningClockAndKeepPhoto` ir `DeadlineStillEndsTheJourneyOnce`.
- `ca26801` prideda [žvaigždės įžiebimą](World/GuidingStar.mp4). Praėjo `RestoreWorldThenLightCaveBeacon`. Integracijos testas atkuria žygį su 8 šukėmis, patikrina abi perėjų šukes prieš šuolius, pasiekia pergalę su 12 šukių ir patikrina epilogo kameros perjungimą. Testas perkelia žaidėją tarp užduočių. Vaizdo įrašui atskirai paleista epilogo scena „MainWorld“ pasaulyje.

## 2027-01-01 · Tarpeklio ir olos trukdžiai

| Nr. | Pakeitimas | „MainWorld“ kameros kadrai |
| --- | --- | --- |
| 02 | `d8aeab4` Trys smūgio vietos po kiekviena atbraila. Suveikimo momentas priklauso nuo artėjimo greičio. Drebėjimas visada trunka 1 s. | [Ramybė](World/HiddenIcicles.png) · [Drebėjimas](World/IceWarning.png) |
| 10 | `09d768d`, `fe381a1` Nauji ausytųjų šikšnosparnių modeliai, atskirai judantys sparnų sąnariai ir skrydis pro arką. Šviesa kelią atlaisvina iškart. | [Sargyba](World/CaveBats.png) · [Pasitraukimas](World/FleeingBats.png) |
| 09 | `82ad647` Vienas tūrinis rūko debesis užpildo ir centrą. Švytintis kraštas žymi pavojų. Judėjimo kryptis, poveikio spindulys ir abu žibinto takai išliko. | [Žalias rūkas](World/EmeraldMist.png) |
| 21 | `1a28ca6` Olos finale tas pats rūkas atitinka mažesnę pažymėtos atakos zoną. Atkūrus įrašą jis grįžta į užfiksuotą smūgio vietą. | Tikrinta per `WardenRelentsOnlyForPhotograph` |

„Unity“ redaktoriuje praėjo 13 skirtingų tikslinių testų. Skaičiuojamas paskutinis kiekvieno testo rezultatas. Trys varveklių testai apėmė 5 ir 7,25 m/s priartėjimą, šoninį išsisukimą, pauzę, vienkartinę žalą ir įrašų atkūrimą. Patikrinta pulko animacija, žibintas, abu takai, rūko poveikis prieš ir po tikslo įskaitymo, šuns kelias, finalo ataka, modelių paviršiai ir šešėliavimo programos. Kadrai gauti atskirai iš „Unity“ kameros nustatytose vietose. Viso žaidimo perėjimas ir našumo matavimai į šią patikrą neįtraukti.

## 2027-01-01 · Trukdžių animacijos ir žibinto kelionė

Bendrai trukdžių bibliotekai sukurti 23 originalūs 3D modeliai ir efektų dalys (`f92aee7`). Juos galima sugeneruoti per **TECHIN → Art → Bake challenge details**. Varveklių ir žalio rūko išvaizdos pakeitimai aprašyti ankstesnėje patikroje.

| Nr. | Ką žaidėjas mato | Commit |
|---|---|---|
| 01 | Pusnių pakraščiuose susidaro vėjo supustytos keteros. Brendant nuo batų byra sniegas. | `189fc36` |
| 03 | Anglių žarijų šleifai rodo skrydžio kryptį nuo kaminų iki kelio. | `7ef916c` |
| 04 | Palietus ženklą apsisuka dviguba kompaso rodyklė. Jos šviesa pulsuoja, kol sukeistos kryptys. | `14f2520` |
| 05 | Trys vartų spynos keičia spalvą renkant rakto dalis ir pasisuka viena po kitos atrakinant vartus. | `a6488e8` |
| 06 | Saugų žingsnį lydi raibulys, o lūžtant ledui pažyra skeveldros. | `46fe9ab` |
| 07 | Užgesus netikrai šukei, šalia anglies nusileidžia raštelis su plunksna. | `d202169` |
| 08 | Vėjas perneša sniego sruogą palei augančią pusnies keterą. | `66d179d` |
| 10 | Žibintas stovi miestelio aikštėje ant postamento su žalvariniu apvadu. Žemėlapis ir aidas padeda jį rasti. | `948f744` |
| 11 | Ant šakų auga šerkšnas. Iššautos ledo adatos sukasi. | `e9fec99` |
| 12 | Sargo skrybėlę puošia bugienis. Sargui slystant į šalį supasi varpelis ir pakyla sniegas. | `a6bc671` |
| 13 | Pingvinai čiuožia pačiūžomis, pasvyra posūkiuose ir pažeria ledo drožlių. | `7ec7015` |
| 14 | Krintančios raidės sukasi, o atsitrenkusios ištaško sniegą. | `d31f505` |
| 15 | Girliandos ir eglių viršūnės rodo seką bei žaidėjo prisilietimus. | `139574c` |
| 16 | Penkios žymės ant dovanos rodo augantį svorį. Nešama dovana nebeužstoja sąveikos su daiktais. | `9a696cc` |
| 17 | Auksiniai ornamentai išryškina rutulių sukimąsi. Atšokdami jie pakelia sniego dulkių. | `153c25a` |
| 18 | Šuo seka kvapą nuleidęs galvą. Judant siūbuoja antkaklio ženklelis ir pagriebtas batas. | `fd6c4d7` |
| 19 | Pataisius laikrodį sulėtėja du susikabinę krumpliaračiai ir atsiveria langelis. | `f140dd6` |
| 20 | Bėglys laiko šukę pirštinėje. Plevėsuoja apsiausto juostos, iš po batų kyla sniegas. | `6cd641b` |
| 21 | Krintant anglims matyti žarijų pėdsakas. Perdavus nuotrauką sužimba spyna, pakyla dangtelis ir pasirodo laiškas. | `ae92e9e` |

**„Unity“ kameros kadrai** · [Miestelis ir miškas](World/VillageChallenges.png) · [Slėnis ir dirbtuvės](World/ValleyChallenges.png) · [Kalnas ir ola](World/SummitChallenges.png)

„Unity 6000.6.11f1“ redaktoriuje praėjo 45 skirtingi tiksliniai testai pagal paskutinį kiekvieno testo rezultatą. Jie apėmė modelių paviršius, kolizijas, sąveiką, trukdžių būsenas, žibinto paėmimą ir įsižiebimą, abu rūko takus, išsaugojimą bei pergalę su 12 šukių. Pirmą kartą `VillageLanternAndCheckpointPreserveGateAndSign` po įkėlimo nerado trečios rakto dalies. Kitą kartą testas praėjo dar iki pakeitimo. Teste po veikėjo perkėlimo pridėta fizikos sinchronizacija ir likusios rakto dalies patikra. Atnaujintas testas praėjo, pirminė priežastis liko nepatvirtinta.

Kadrams ir integracijos patikroms veikėjas buvo perkeliamas į pasirinktas vietas. Ši patikra neapėmė viso maršruto perėjimo rankiniu būdu ar našumo matavimų.


## 2027-01-02 · Užuomina po mirtino smūgio

Kai sveikata pasiekia nulį, žaidimas prisimena mirtino smūgio šaltinį (`a1f2b95`). Po veikėjo kritimo (`f73c213`) [ekranas užtemsta](World/DefeatFade.png) ir pasirodo [patarimas kitam bandymui](World/DefeatHint.png) pasirinkta kalba (`d97b87e`).

| Nr. | Apie ką primena užuomina | Commit |
|---|---|---|
| 02 | Per sekundę pasitraukti į šalį nuo drebančio varveklio | `179542e` |
| 11 | Peršokti nuo apšerkšnijusių eglių lekiančias adatas | `7e6d449` |
| 13 | Paskambinti varpu ir pasidalyti taškais su pingvinais | `3820414` |
| 14 | Pasitraukti iš raidžių kritimo vietų, kol auksinės žymės neparaudo | `92fcd8c` |
| 17 | Praleisti nuo uolos atšokusį žaisliuką | `a40b42d` |
| 21 | Išbėgti iš pažymėto žiedo prieš smūgį oloje | `28b6657` |

Praėjo 15 skirtingų tikslinių „Unity“ testų pagal paskutinį kiekvieno testo rezultatą. Du testai praėjo patikslinus, kada testas siunčia įvestį ir laukia užuominos. Patikrinta žala, kritimas po šuolio bei ant šlaito, užtemimas, pakartotinis paleidimas ir vidurnaktis. Kadrams panaudota „MainWorld“ scena ir programiškai sukeltas mirtinas žaisliuko smūgis.
