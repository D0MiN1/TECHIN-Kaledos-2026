# Meninė kryptis

Patvirtinta stilizuota 3D cel-shading kryptis. Veikėjo siluetas turi išlikti aiškus judant, o sąveikos taškai turi išsiskirti įvairiu paros metu. [Unity stilių gidas](https://unity.com/blog/game-art-styles-guide) yra techninė nuoroda. Visi modeliai ir efektai kuriami projekte.

## 02 etapas · Veikėjai, judesiai ir žiemos šviesa

„MainWorld“ naudoja bendrą šaltos atspindėtos šviesos ir šilto kraštinio apšvietimo modelį. Vakaro apšvietimas išryškina siluetus. Snaigės pranyksta prie kameros, o ledo atspindžiai ir kristalų blyksniai priklauso nuo matymo kampo arba atstumo. Nustatymas „Pašvaistė, vėjas ir blyksniai“ valdo papildomus akcentus. Pavojingas rūkas lieka matomas ir išjungus efektus.

- **Veikėjai.** Keliautojo aprangoje kartojasi kelrodės motyvas. Perdirbti 12 judesio klipų, išlaikant tą pačią skeleto hierarchiją. Šuo juda įstrižomis letenų poromis, pingvinai skirtingai linguoja ir mosteli pelekais, sargas moja pirštine. Olų šikšnosparniai, liudininkas ir kaukėtas sergėtojas turi atskiras judančias dalis.
- **Aplinka.** Atnaujintos eglės, pusnys, uolos, kristalai, žibintas, siuntos, malkos, pašto dėžutės ir lavinos žaisliukai. 17 takų naudoja miško takų kreives. Klampiose pusnyse per vidurį sniego mažiau, kad matytųsi veikėjo kojos. Fizinė sulėtėjimo zona išliko.
- **Šukės.** Visų 12 šukių forma primena suskilusią kompaso rožę. Šukė pasirodo įvykdžius sąlygą ir sukasi apie vertikalią ašį. Sąveikos taškas lieka vietoje. Paėmus šukę kibirkščių lankas kyla virš keliautojo. Jis, žarijos ir nuo batų pakylantis sniegas naudoja tą patį efektų tinklelį.

### Antroji modelių peržiūra

Atnaujintas 91 likęs „MainWorld“ modelio tinklelis. Čia skaičiuojami unikalūs scenoje naudojami failai, įskaitant takų ir reljefo dalis. Pasikartojantys objektai dalijasi tuo pačiu tinkleliu.

- Šešios trobelės turi skirtingus amatų ženklus. Sklendės, langinės, židinių apdaila ir audiniai dera su šiltomis langų spalvomis.
- Raktų ženklai nurodo radimo vietas. Saulės spinduliai ir mėnulio fazės puošia nejudančią laikrodžių dalį. Rodyklės sukasi nepriklausomai.
- Miško vartų šonuose uolos atsitraukia nuo medinių atramų. Lapės ženklas ant medžio atkartoja take matomus pėdsakus. Medinio tilto pakraščius žymi lynai ir kniedės, ledo tilto kraštus – kristalai.
- „TrailSculptures“ papildytas 40 tinklelių. Jie naudojami muzikos dėžutėms, dirbtuvių laikrodžiui, dovanai, ledo ir sniego kliūtims, krintančioms raidėms, įspėjimams bei kitiems rekvizitams. Vienai pūgos užtvarai dabar pakanka vieno sniego paviršiaus vietoje 22 atskirų dalių.

Po bazinių modelių generavimo meniu „TECHIN → Art“ naudoti „Finish landmarks and crossings“, „Finish homes and village“, „Finish Frostwood and hedges“ ir „Finish alpine terrain and caves“. Įrankiai tikrina pradinį viršūnių skaičių ir neprideda antro apdailos sluoksnio. Pakeitus apdailos geometriją pirmiausia reikia atkurti atitinkamo modelio bazę. Trukdžių rekvizitai generuojami per „Bake trail sculptures“.

Antroje peržiūroje praėjo 32 skirtingi tiksliniai „Unity“ testai. Atskirai patikrinti 91 tinklelio indeksai, normalių ir spalvų masyvai bei medžiagų lizdai. Abu dangaus laikrodžiai telpa į 5 000 trikampių ribą. Saulės ciferblatas turi 4 744, mėnulio – 4 778 trikampius. Pradėjus žaidimą patikrinti 2 108 „MeshFilter“ komponentai su įjungtu atvaizdavimu, įtraukiant ir neaktyvių objektų komponentus. Nė vienam netrūko priskirtos medžiagos ar palaikomo šešėliavimo. Tai nėra kadrų dažnio matavimas.

### Antrosios peržiūros kadrai

| Dirbtuvių laikrodis | Miško vartai |
| --- | --- |
| [![Laikrodis](docs/World/Stage2ClockCase.png)](docs/World/Stage2ClockCase.png) | [![Vartai](docs/World/Stage2Branches.png)](docs/World/Stage2Branches.png) |
| [![Pėdsakai](docs/World/Stage2Tracks.png)](docs/World/Stage2Tracks.png) | [![Pusnys](docs/World/Stage2BanksFinal.png)](docs/World/Stage2BanksFinal.png) |

### Pirmosios peržiūros „Unity Game View“ kadrai

| Stovykla prieš pakeitimus | Stovykla po pakeitimų |
| --- | --- |
| [![Prieš](docs/World/Stage2CampBefore.png)](docs/World/Stage2CampBefore.png) | [![Po](docs/World/Stage2Camp.png)](docs/World/Stage2Camp.png) |

[Kelias į miestelį ir šuo](docs/World/Stage2Courier.png) · [Šukė prie ežero](docs/World/Stage2Waystar.png) · [Sniego sargas](docs/World/Stage2Summit.png) · [Olos takai](docs/World/Stage2Cave.png) · [Naktinis dangus](docs/World/Stage2Night.png)

Kadrai daryti redaktoriaus „Play Mode“ režimu. Atskirų vietų apžiūrai naudotos bandomosios veikėjo pozicijos. Ežero vaizdui suaktyvinta šukės pasirodymo sąlyga.

### Pakartotinis generavimas ir patikra

„TECHIN → Art“ meniu galima atskirai atnaujinti veikėjų modelius, keliautojo aprangą ir judesius, mišką, kelio objektus bei kelrodės šukę. Palikti esamus medžiagų lizdus ir kaulų pavadinimus. Keliautojo 13 dalių tinkleliuose suskaičiuota 11 566 viršūnės ir 18 088 trikampiai. Prieš etapą buvo 32 836 viršūnės ir 17 560 trikampių. Skaičiuota pagal „Assets/Toon/Courier“ modelius be pakartotinio kontūrų piešimo.

Per pirmąją peržiūrą tikslinėse „Unity“ patikrose praėjo 30 skirtingų testų. Tarp jų buvo klipų sandūros, visų septynių teritorijų kameros patikra, abu maršrutai ir šlaitai, penki grafikos profiliai, trukdžių veikimas, šukės paėmimas bei išsaugoto pasaulio atkūrimas iki olos švyturio. Atskiro „Windows“ leidimo našumas šiame etape nematuotas.

## Miestelio peržiūra

„MainWorld“ apima atnaujintą miestelį ir vartus. Ankstesnė peržiūros kopija pašalinta.

- Šviesai skiriamos dvi arba trys pakopos. Sniego šešėliai melsvai violetiniai, ledas turkio, augmenija sodri žalia.
- Šiltos gintaro ir kalėdinės raudonos detalės žymi saugias vietas. Nuodinga žalia skirta magijai.
- Naudoti subtilų tamsiai mėlyną kontūrą tik ten, kur jis padeda atskirti siluetą. Audinys matinis, metalas ir ledas turi aiškias šviesos dėmes.
- Tikrinti veikėją iš priekio ir nugaros, sniegą, skaitomus takus, šiltus langus, žibintus, rūką ir naktinį dangų.

### Kaip išbandyti

Atverti `Assets/Scenes/MainWorld.unity`, spausti Play ir Enter. F6 parodo saulėlydį, F7 naktį, F8 grąžina misijos laikrodžio valdomą perėjimą. Peržiūros klavišai nekeičia faktinio misijos laiko. Grafikos nuostatos bendros visam projektui.

„Low“ išjungia kontūrus, vėją, pašvaistę ir blyksnius. „Medium“, „High“ ir „Ultra“ juos įjungia. Kontūrų slankiklis ir papildomų efektų jungiklis pasiekiami grafikos nustatymuose. Nulis išjungia kontūrus. „Toon Ink“ nustato jų spalvą ir bazinį plotį pikseliais.

### Kadrai iš „Unity Game View“

[Pavakarys](docs/World/ToonDusk.png) · [Naktis](docs/World/ToonNight.png) · [Keliautojas](docs/World/ToonFace.png) · [Tvenkinys](docs/World/ToonPond.png) · [Varpinė](docs/World/ToonTower.png) · [Pašvaistė](docs/World/ToonAurora.png) · [Pūga](docs/World/ToonStorm.png)

Kadrai gauti „Play Mode“ režimu. Pirmi du rodo tą pačią vietą ir skirtingą bandomąjį apšvietimą. HUD rodo faktinį žygio laiką.

### Redagavimas

Medžiagų paletė yra `Assets/Toon`. „Winter Cel“ naudoja pagrindinės šviesos šešėlius, papildomus šaltinius, atmosferinį rūką ir išsaugo sąveikos švytėjimą bei šukių aidą. „Shadow threshold“ ir „Third tone“ valdo tonus. „Surface“ parenka sniego, ledo, vandens arba paprastą variantą. „Northern sky“ valdo horizonto, zenito, pašvaistės ir debesų atspalvius.

„Atlas“ generatorius sukuria vieną „MainWorld“ sceną, pritaiko miestelio paletę ir įrengia šiaurinius vartus.

## Ankstesnių bandymų archyvas

Toliau pateikti vaizdai ir medžiagų aprašai dokumentuoja senesnius bandymus.

## Žibintų giraitė

Atverk `Assets/Scenes/LanternGrove.unity` ir spausk Play. Pirmame kadre šiltas trobelės langas žymi prieglobstį. Nuo jo žvilgsnį prie upelio veda mėlynas takas, o žalsva šukės šviesa išsiskiria iš gintarinių žibintų. Stambios, asimetriškos eglių šakos ir raudonas stogo frontonas išlieka įskaitomi atitolinus kamerą.

Sniego pagrindas yra #E6ECFF, jo šešėlis #928ABF, ledas #65A9C2, spygliai #28685E, maumedis #B7794F, langai #FFBC59, o magijos akcentas #63EFAC. Šaltos šešėlių spalvos ir šviesūs šakų kraštai gaunami iš paviršiaus krypčių bei viršūnių spalvų. Senasis bendras įstrižų potėpių raštas išjungtas. Dangaus spalvas galima keisti medžiagoje `Violet hour`, rūką – scenos apšvietimo nustatymuose. Žaidimo metu matomumą taip pat valdo orų sistema.

Visi šio rinkinio modeliai ir šešėliavimo kodas sukurti projektui. Palyginimui išsaugoti du tikri Game View kadrai aplanke `Screenshots`. Prieš taikant stilių turgui vertinama trobelės ir veikėjo siluetų, tako bei šukės įskaitomumas.

## Žvaigždžių kurjeris

[Veidas ir apranga](docs/World/Courier.png) · [Kuprinė](docs/World/Pack.png) · [Sprinto poza](docs/World/Stride.png) · [Pralaimėjimas](docs/World/LastSnow.png)

Keliautojo siluetą išskiria palinkusi kepurė, šviesus kailio apvadas ir ilgas raudonas šalikas. Žalsvai mėlyną paltą juosia auksinis raštas. Aštuoniakampė žvaigždė kartojasi ant kepurės, šaliko ir kuprinės. Tinkleliai generuojami redaktoriuje, o spalvos įrašomos viršūnėse. Nuotraukos iš „MainWorld“ žaidimo režimo. Sprinto kadre peržiūrai sustabdyta 57 % klipo trukmės poza.

## Varpų takas

[Pagrindiniame meniu](docs/World/TitleBells.png) kamera žvelgia į pirmąjį miško varpą. Pradėjus žygį ji grįžta už veikėjo. Varpą, eglių šakas, žibintus ir trobelių stogus formuoja projekto 3D tinkleliai. Komanda `TECHIN/World/Carve winter landmarks` juos atnaujina vietoje. Sveikatos juosta su širdimi lieka apačioje kairėje. [Žalos efektas](docs/World/LowHealth.png) palieka atvirą vaizdo centrą.

[Stovykloje](docs/World/HuntersCamp.png) šilta ugnis įrėmina pirmąjį varpą. Takų dekoracijos retinamos generuojant teritorijas. „SpaceScenery“ išsaugo interaktyvias pusnis, resursus ir laužų akmenų žiedus.


## Senųjų dirbtuvių laikrodžiai

[Saulės ir Mėnulio diskus](docs/World/WorkshopDials.png) skiria siluetas ir spalva. Pusmėnulis su trimis žvaigždėmis šviečia melsvai, o Saulę žymi gintariniai spinduliai. Įprasti miestelio ir keltuvų laikrodžiai turi dvi žalvarines rodykles. Grindinio žvaigždės ilgiausias spindulys veda link archyvo.

[Atvertų vartų kadre](docs/World/WorkshopAlignment.png) Mėnulio rodyklė sutampa su viršutiniu ženklu. Abiem kadrams naudotas „Unity Game View“ su bandomuoju apšvietimu. Palyginimui atverk „MainWorld“ ir prieik prie dirbtuvių iš pietų. Diskai stovi ties X 14 ir 19, Z 76.

Komanda `TECHIN/World/Refit workshop dials` atnaujina ciferblatus, rodyklę, grindinį ir bendrą laikrodžių modelį. Ženklus ir jų vietas aprašo `AtlasDials.cs`, rodyklės judesį ir švytėjimą valdo `CelestialDial.cs`.

## Trobelių stogai ir įėjimai

Patikrink senąsias dirbtuves dviem kampais. [Žvelgiant iš apačios](docs/World/CottageEaves.png), tarp sijų turi matytis medinis stogo paklotas. [Žvelgiant nuo laiptų](docs/World/CottageEntry.png), pakopos turi jungtis su slenksčiu, o kristalai augti šalia tako.

Visos 12 trobelių naudoja `Gilt gable refuge`. Modelio pakopoms ir jų kolizijoms matmenis pateikia `CabinSteps`. Keičiant iškyšas patikrink ir `AddCabinCameraBounds` bei patį prefabą. Šios ribos pritraukia kamerą prie veikėjo ir palieka atvirą praėjimą.

## Sniego paviršiai ir miško pakraštys

[Prieš](docs/World/RampartBefore.png) ir [po](docs/World/RampartAfter.png) nufotografuota toje pačioje vietoje prie vakarinės miestelio sienos. Kamera nukreipta 267,77° kryptimi ir pakelta 5,62° virš horizonto. Ta pati eglė, akmuo ir tolima uola leidžia patikrinti, ar vis dar matyti juostų.

Eglės šakų apačia, spyglių kraštas ir sniego kepurė turi bendrą siluetą. Išlinkimą išryškina tolygiai kintančios normalės. Kalnus sudaro dvi atskiros keteros. Tolimoji šviesesnė, jos sniego riba leidžiasi tarpekliais. [Stovyklos](docs/World/HuntersCamp.png) takai virš užšalusio upelio išdėstyti skirtingame aukštyje, kad vienas paviršius nemirgėtų per kitą.

Po modelių pakeitimų naudok `TECHIN/World/Carve winter landmarks`. Ši komanda atnaujina bendrus tinklelius vietoje, išlaiko objektų nuorodas bei kolizijas. Visos scenos generuoti iš naujo nereikia.

## Kalėdų Senelio paslaptis

Laikrodyje rasta [nuotrauka](docs/World/EpilogueClock.png) vėl pasirodo [ant dėžutės dangtelio](docs/World/EpilogueBoxDetail.png). Ją su [vaiko laišku](docs/World/EpilogueLetter.png) sieja ta pati žvaigždė. [Paskutiniame puslapyje](docs/World/EpilogueLight.png) dvylika šukių susijungia virš rogių, o auksinę puslapių žymų spalvą pakeičia žalia.

Keturios originalios iliustracijos sukurtos su „OpenAI ImageGen“. Jos sudėtos į vieną `WinterMemories.png` tekstūrą. Tekstas, puslapių žymos ir žvaigždės animacija piešiami atskirai „Unity“. [Angliškas puslapis](docs/World/EpilogueEnglish.png) naudoja tą patį maketą.

Kadrai užfiksuoti „MainWorld“ scenos „Game View“ lange, 1477 × 637. Epilogo peržiūrai redaktoriuje tiesiogiai parinkta pergalės būsena. Dėžutės kadrui priartinta kamera ir išjungtas HUD. Pergalės sąlygas atskirai tikrina `RestoreWorldThenLightCaveBeacon`.

## Ledo perėjų tarpeklis

[Prieš](docs/World/GorgeBefore.png) ir [po](docs/World/GorgeAfter.png) užfiksuota „Unity Game View“ iš to paties taško tarp tiltų. [Medinio tilto vaizdas](docs/World/GorgeBridge.png) rodo uolų papėdes ir sienose įaugusius kristalus. Peržiūrai kamera pastatyta rankiniu būdu, HUD išjungtas.

Aukštis tarp krantų kinta tik ant tiltų. Šešiolika uolų remiasi į dugną ties −10 m, o kristalų padėtį lemia sienos nuolydis. Toliau už miestelio medžiai ir sniegas stovi ant metru žemesnės aikštelės. Prie šiaurinės giraitės arkos eglė pastumta ant apsnigtos atbrailos.

„TECHIN/World/Ground trail scenery“ atnaujina šių trijų teritorijų dekoracijas. Įrankis naudoja bendrą „Gorge spire“ modelį ir išsaugo esamas nuorodas. Po reljefo pakeitimų paleisk `SceneryMeetsTheGorgeWallsRiverbedAndSnowShelves`. Patikra naudoja laikinus „MeshCollider“ tik bandymo scenoje.
