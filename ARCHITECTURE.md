# Architektūra
Techin.Gameplay yra vykdymo C# modulis, naudojantis Unity Input System ir 3D Physics. ExplorerController valdo CharacterController, greitėjimą, šlaitus, pasukimą, ištvermę ir kritimo atstatymą. MainWorld naudoja ThirdPersonCamera, perspektyvinę projekciją ir sferinę kliūčių patikrą LateUpdate. Animator judėjimą sieja su faktiniu greičiu. Kameros yaw taip pat lemia judėjimo bazę.
ProximityTarget atrenka pasiekiamą MarketVendor pagal atstumą ir tiesioginį matomumą. MarketAdventure valdo dialogą, inventorių, gebėjimus, d20 atlygį ir LT/EN sąsają. Esami PlayerPrefs raktai TECHIN.WinterMarket.v1 ir TECHIN.Language išlaikyti. Grafikos profiliai yra ProjectSettings ir Assets/Settings.
Assets/Tests/EditMode tikrina kameros bazę, sąveikos atstumą, sienas ir prototipo turinį. IsometricLab yra izoliuota bandymų scena su tikru valdikliu, kiosku, siena ir 15° rampa.

ExplorerInput skaito klaviatūrą ir analoginę pultelio svirtį. ExplorerController naudoja ExplorerCamera.GroundDirection ir valdo CharacterController kapsulę. Keičiant projekciją galima priskirti kitą ExplorerCamera komponentą. Kamera valdo žymeklį, o perspektyvinis režimas gali naudoti Perspective Fov. IsometricCamera naudoja ortografinį dydį. ExplorerStamina valdo bėgimo sąnaudas, atsigavimą ir išsekimo slenkstį. MarketAdventure.BlocksInput sustabdo veikėjo ir kameros įvestį meniu metu.

Senose izometrinėse scenose WallDissolve atvaizduoja 256 × 256 ortografinį pasaulio fragmentą ties veikėju. Gylio testas ir apskrita kaukė su 80 % skaidrumu rodo šį vaizdą tik ant veikėją užstojančių paviršių. Pagrindinės kameros kirpimo plokštuma išlieka stabili.

WorldTarget registruoja aktyvius sąveikos objektus. ProximityTarget atrenka artimiausią pasiekiamą tašką ir tikrina matomumą nuo veikėjo. MarketVendor ir SupplyTarget dalijasi šia atranka. Kamera naudojama užuominai ekrane išdėstyti.

WinterItems yra ItemCatalog ScriptableObject su stabiliais ID, LT/EN pavadinimais, kategorijomis, veiksmais, svoriu gramais ir krūvelės riba. ItemStore naudojamas ir krepšiui, ir skrynioms. Perkėlimas patikrina visą kiekį bei paskirties talpą prieš keisdamas šaltinį. Capture ir Restore perduoda JSON tinkamą ID ir kiekių kopiją. Būsimame išsaugojime krepšį reikės susieti su įrangos būsena, pasaulio paėmimais ir konkrečių konteinerių ID tame pačiame įraše. Turgaus dovanoms toliau naudojamas esamas užduočių progreso įrašas.
ItemSpec saugo stačiakampio matmenis ir originalią ikoną. ItemStore tikrina langelių užimtumą, sukimą, svorio ribą ir krūvelių sujungimą. Pirmos versijos Snapshot išsaugo koordinates bei pasukimą. Ankstesnės kopijos be koordinačių automatiškai išdėstomos, jeigu telpa.

WinterBalance aprašo tris sunkumus, penkis orus, atsargas, laikrodį, poveikį ir ištvermę. WinterSession naudoja valdiklio laiką ir pagal nutylėjimą kas 0,5 s atnaujina WinterVitals, kurą, orus ir šilumos zonas. Sąrašai surenkami pradžioje. Poilsis vykdo tą pačią simuliaciją. Žiemai sukurtas vienas vietinis sniego emiteris. Rūko ir dalelių nustatymai keičiami keičiantis orui arba įeinant į patalpą. HUD naudoja tas pačias žaidimo reikšmes. Būsena priklauso dabartiniam seansui.

## Meninės scenos sandara

`LanternGrove` naudoja `IsometricLab` veikėją ir jo ortografinę kamerą. `Assets/Storybook` saugo bendrus 3D tinklelius, prefab objektus, tekstūrą, medžiagas ir URP šešėliuoklius. `TECHIN/Bake Lantern Grove art slice` redaktoriuje iš naujo sugeneruoja šią sceną ir jos rinkinį. Ranka padaryti pakeitimai generuojamoje scenoje bus perrašyti. Įprastam žaidimui pakanka atverti išsaugotą sceną. Šukė naudoja `SupplyTarget`, turintį pasirenkamą vietinį sąveikos tašką ir paryškinamą paviršių.

## Teritorijų moduliai

Pirmą teritoriją sudaro atskiras `Assets/World/VillageTrail.prefab` ir žaidžiama `VillageTrail` scena. Modulis saugo vietines objektų koordinates, kelius, kliūtis, šilumos šaltinius, slėptuvę ir resursus. Scenoje lieka bendras veikėjas, kamera ir apšvietimas. Naują teritoriją galima projektuoti atskiroje scenoje ir pakartotinai naudoti tuos pačius modelius. Kelionės tarp būsimų teritorijų ir įkėlimas dalimis dar neįgyvendinti.

`TECHIN/World/Bake village trail` redaktoriuje išsaugo rankomis išdėstytą modulį bei sceną. Pakartotinis generavimas perrašo šiuos du rezultatus. Žaidimo metu pasaulis jau būna paruoštas. Trukdį prie kelio valdo tas pats `StickySnowdrift` komponentas kaip ir turguje.

## Istorijos progresas

`WaystarStory` yra konfigūruojamas šukių ir užduočių katalogas. Šukės ID susieja įrašą su scenos objektu. Reikalaujamas įvykis ir mažiausia šiluma valdo paėmimą. Užduoties duomenys jungia šukių skaičių ir įvykių sąrašą. Laiškai, liudytojo pokalbis, krosnelė ir diskas registruoja įvykius per esamą E sąveiką. Žurnalas prieinamas pauzės meniu. `StoryCampaign` aktyvus istorijos scenoje. Pergalę patvirtina kelrodis po dvylikto unikalaus radinio.

Laikrodį valdo `WinterVitals.MinutesLeft`, `WinterBalance.gameMinutesPerSecond` ir sudėtingumo daugiklis. `WaystarStory.trialMinutes` nustato pradinį laiką iki vidurnakčio, o `searchSeconds` nustato šukės paieškos kainą simuliacijos sekundėmis. Skaitymas, pokalbiai, inventorius ir pauzė stabdo laikrodį. Poilsis bei laukimas praleidžia laiką per išgyvenimo simuliaciją.

Istorijos meniu leidžia ranka įrašyti vieną kontrolinį tašką. Jame saugomi unikalūs radiniai, istorijos įvykiai, inventorius, veikėjo padėtis, gyvybiniai rodikliai, likęs laikas, orai, sunkumas ir užregistruotų scenos objektų būsenos. Istorijos įrašas turi atskirą raktą nuo turgaus gebėjimų. Norint tęsti, pradiniame istorijos lange pasirenkamas išsaugotas žygis.

## Grinčo trukdžių infrastruktūra

`GrinchChallenge` yra konfigūracija su stabiliu ID, aprašymu ir pasirenkamu aktyvavimo įvykiu. Konkretaus trukdžio komponentas valdo poveikį ir nusprendžia, kada registruoti susidūrimą bei tikslo įvykdymą. Konkrečiai mechanikai reikalingi parametrai laikomi jos konfigūracijoje. Kiekvienas trukdis gali reaguoti į savo pasaulio įvykius ir naudoti savo užbaigimo kriterijų.

Fazės yra užrakinta, prieinama, sutikta ir įvykdyta. Istorijos režime jos nustatomos pagal esamą įvykių registrą. Įžengimas ir užbaigimas siunčia viešus istorijos įvykius su ID priesagomis `.encountered` ir `.completed`. Užduočių tikslai gali naudoti šiuos raktus tiesiogiai. V1 kontrolinis taškas jau saugo registrą, tad senesnis įrašas be šių raktų pradeda nuo įprastos aktyvavimo sąlygos. Scenose be istorijos kampanijos besąlyginiai trukdžiai išlaiko savo fizinį poveikį. Oficialus registras laikomas [docs/CHALLENGES.md](docs/CHALLENGES.md).

## Žygio failai ir nustatymai

`JourneyFiles` saugo vieną žygį Unity `persistentDataPath` kataloge. Failo vardas nustatomas pagal lizdo rakto SHA-256. Įrašomas laikinas failas, patikrinama turinio kontrolinė suma, tada pakeičiamas pagrindinis failas ir išlaikoma ankstesnė kopija su plėtiniu `.bak`. Pirmam įrašui sukuriama identiška kopija. Skaitymo eilė – pagrindinis failas, atsarginė kopija, senasis PlayerPrefs įrašas. V2 papildo V1 duomenis ištverme, apranga, įrankiu ir išmestais daiktais. Pusnių progresas lieka įvykių registre, varvekliai turi atskiras būsenas.

`TECHIN.Options.v1` yra atskiras PlayerPrefs raktas. Vaizdo nuostatos taikomos vykdymo metu sukurtai URP profilio kopijai, kamerai, apšvietimui ir orų efektams. Aplinkos šešėliavimo pasirinkimas priklauso nuo aktyvaus rendererio funkcijų. `WinterSound` kuria varpelių melodiją, vėjo foną ir istorijos įvykių skambesį.

## Pagrindinis pasaulis

„MainWorld“ naudoja atskirą „TECHIN.MainWorld.v1“ lizdą ir „Northern Star“ istorijos duomenis. „Atlas“ Editor įrankis įrašo septynis redaguojamus modulius ir scenos nuorodas. „WorldRoute“ valdo užtvaras, keltuvą ir žemėlapį. „WinterSession“ išlaiko bendrą orų ciklą ir atskirai pritaiko vietinę prognozę. „ChallengeTrail“ naudoja scenos žymeklius. „StoryTrial“ išlaiko kompaktišką bandymų išdėstymą. „TECHIN/World/Install third person“ susieja kamerą ir „Traveller.controller“ su esamu veikėju. „TravellerMotion“ sukuria du greičio medžius ir atskiras šuolio, kritimo, nusileidimo bei sąveikos būsenas. „TECHIN/World/Bake perspective scenery“ perkuria kalnų, skliauto ir sijų sluoksnį. „CameraObstacle“ leidžia kamerai aptikti šakas ir rodyklę nesustabdant keliautojo. [Redagavimo instrukcija](docs/World/README.md).

## Veikėjo judesiai

„CourierModel“ sugeneruoja aprangą ir sąnarių hierarchiją po „Traveller“. „TravellerMotion“ redaktoriuje apskaičiuoja kelių kampus pagal pėdų trajektoriją ir įrašo kreives į esamą „Traveller.controller“. Scenoje valdiklis išlaiko padėtį, o animacijos veikia tik jo vaikinius objektus. Keičiant generatorių „MainWorld“ scenoje pakartoti „TECHIN/World/Install third person“. Rankiniai procedūrinių dalių ir klipų pakeitimai bus pakeisti generuotais.

„LastSnow“ vieną kartą paleidžia „Death“ būseną ir pagal realų laiką parodo pralaimėjimo kortelę. Užrašas abiem kalboms vienodas. Priežastis ir mygtukas lokalizuoti. Užgesus sveikatai arba pasibaigus laikui rodoma ta pati scena, o pergalė turi atskirą ekraną.
