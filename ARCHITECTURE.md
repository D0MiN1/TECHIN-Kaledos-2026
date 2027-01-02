# Architektūra
Techin.Gameplay yra vykdymo C# modulis, naudojantis Unity Input System ir 3D Physics. ExplorerController valdo CharacterController, greitėjimą, šlaitus, pasukimą ir kritimo atstatymą. MainWorld naudoja ThirdPersonCamera, perspektyvinę projekciją ir sferinę kliūčių patikrą LateUpdate. Animator judėjimą sieja su faktiniu greičiu. Kameros yaw taip pat lemia judėjimo bazę.
ProximityTarget atrenka pasiekiamą MarketVendor pagal atstumą ir tiesioginį matomumą. MarketAdventure valdo dialogą, inventorių, d20 atlygį ir LT/EN sąsają. Esami PlayerPrefs raktai TECHIN.WinterMarket.v1 ir TECHIN.Language išlaikyti. Grafikos profiliai yra ProjectSettings ir Assets/Settings.
Assets/Tests/EditMode tikrina kameros bazę, sąveikos atstumą, sienas ir prototipo turinį. IsometricLab yra izoliuota bandymų scena su tikru valdikliu, kiosku, siena ir 15° rampa.

ExplorerInput skaito klaviatūrą ir analoginę pultelio svirtį. ExplorerController naudoja ExplorerCamera.GroundDirection ir valdo CharacterController kapsulę. Keičiant projekciją galima priskirti kitą ExplorerCamera komponentą. Kamera valdo žymeklį, o perspektyvinis režimas gali naudoti Perspective Fov. IsometricCamera naudoja ortografinį dydį. MarketAdventure.BlocksInput sustabdo veikėjo ir kameros įvestį meniu metu.

Senose izometrinėse scenose WallDissolve atvaizduoja 256 × 256 ortografinį pasaulio fragmentą ties veikėju. Gylio testas ir apskrita kaukė su 80 % skaidrumu rodo šį vaizdą tik ant veikėją užstojančių paviršių. Pagrindinės kameros kirpimo plokštuma išlieka stabili.

WorldTarget registruoja aktyvius sąveikos objektus. ProximityTarget atrenka artimiausią pasiekiamą tašką ir tikrina matomumą nuo veikėjo. MarketVendor ir SupplyTarget dalijasi šia atranka. Kamera naudojama užuominai ekrane išdėstyti.

WinterItems yra ItemCatalog ScriptableObject su stabiliais ID, LT/EN pavadinimais, kategorijomis, veiksmais, svoriu gramais ir krūvelės riba. ItemStore naudojamas ir krepšiui, ir skrynioms. Perkėlimas patikrina visą kiekį bei paskirties talpą prieš keisdamas šaltinį. Capture ir Restore perduoda JSON tinkamą ID ir kiekių kopiją. Būsimame išsaugojime krepšį reikės susieti su įrangos būsena, pasaulio paėmimais ir konkrečių konteinerių ID tame pačiame įraše. Turgaus dovanoms toliau naudojamas esamas užduočių progreso įrašas.
ItemSpec saugo stačiakampio matmenis ir originalią ikoną. ItemStore tikrina langelių užimtumą, sukimą, svorio ribą ir krūvelių sujungimą. Pirmos versijos Snapshot išsaugo koordinates bei pasukimą. Ankstesnės kopijos be koordinačių automatiškai išdėstomos, jeigu telpa.

`WinterBalance` nustato pradinę sveikatą, vaistinėlės poveikį, penkias oro būsenas, laikrodį ir krosnelės užduoties sąnaudas. `WinterSession` kas 0,5 s atnaujina orus ir laikrodį. `WinterVitals.TakeDamage` sumažina sveikatą ir pažymi smūgio laiką. `WinterHud` po smūgio 0,48 s rodo blėstantį raudoną sluoksnį. Likus iki 30 % sveikatos kraštai išlieka raudoni. Laikinas smūgio efektas neįrašomas į išsaugojimo failą.

## Meninės scenos sandara

`LanternGrove` naudoja `IsometricLab` veikėją ir jo ortografinę kamerą. `Assets/Storybook` saugo bendrus 3D tinklelius, prefab objektus, tekstūrą, medžiagas ir URP šešėliuoklius. `TECHIN/Bake Lantern Grove art slice` redaktoriuje iš naujo sugeneruoja šią sceną ir jos rinkinį. Ranka padaryti pakeitimai generuojamoje scenoje bus perrašyti. Įprastam žaidimui pakanka atverti išsaugotą sceną. Šukė naudoja `SupplyTarget`, turintį pasirenkamą vietinį sąveikos tašką ir paryškinamą paviršių.

## Teritorijų moduliai

Pirmą teritoriją sudaro atskiras `Assets/World/VillageTrail.prefab` ir žaidžiama `VillageTrail` scena. Modulis saugo vietines objektų koordinates, kelius, kliūtis, žibintus, slėptuvę ir resursus. Scenoje lieka bendras veikėjas, kamera ir apšvietimas. Naują teritoriją galima projektuoti atskiroje scenoje ir pakartotinai naudoti tuos pačius modelius. Kelionės tarp būsimų teritorijų ir įkėlimas dalimis dar neįgyvendinti.

`TECHIN/World/Bake village trail` redaktoriuje išsaugo rankomis išdėstytą modulį bei sceną. Pakartotinis generavimas perrašo šiuos du rezultatus. Žaidimo metu pasaulis jau būna paruoštas. Trukdį prie kelio valdo tas pats `StickySnowdrift` komponentas kaip ir turguje.

## Istorijos progresas

`WaystarStory` yra konfigūruojamas šukių ir užduočių katalogas. Šukės ID susieja įrašą su scenos objektu. Reikalaujamas įvykis atrakina šukę. Užduoties duomenys jungia šukių skaičių ir įvykių sąrašą. Laiškai, liudytojo pokalbis, krosnelė ir diskas registruoja įvykius per esamą E sąveiką. Žurnalas prieinamas pauzės meniu. `StoryCampaign` aktyvus istorijos scenoje. Pergalę patvirtina kelrodis po dvylikto unikalaus radinio.

Laikrodį valdo `WinterVitals.MinutesLeft`, `WinterBalance.gameMinutesPerSecond` ir sudėtingumo daugiklis. Bazinis tempas yra 0,35 žaidimo minutės per sekundę. Iki laikrodžio pataisymo taikomas dvigubas daugiklis. `WaystarStory.trialMinutes` nustato pradinį laiką iki vidurnakčio, o `searchSeconds` nustato šukės paieškos kainą simuliacijos sekundėmis. Skaitymas, pokalbiai, inventorius ir pauzė stabdo laikrodį. Laukimas bandymų scenoje pasuka laikrodį iki vidurnakčio.

Istorijos meniu leidžia ranka įrašyti vieną kontrolinį tašką. Jame saugomi unikalūs radiniai, istorijos įvykiai, inventorius, veikėjo padėtis, sveikata, likęs laikas, orai, sunkumas ir užregistruotų scenos objektų būsenos. Istorijos įrašas turi atskirą raktą nuo turgaus dovanų. Norint tęsti, pradiniame istorijos lange pasirenkamas išsaugotas žygis.

## Grinčo trukdžių infrastruktūra

`GrinchChallenge` yra konfigūracija su stabiliu ID, aprašymu ir pasirenkamu aktyvavimo įvykiu. Konkretaus trukdžio komponentas valdo poveikį ir nusprendžia, kada registruoti susidūrimą bei tikslo įvykdymą. Konkrečiai mechanikai reikalingi parametrai laikomi jos konfigūracijoje. Kiekvienas trukdis gali reaguoti į savo pasaulio įvykius ir naudoti savo užbaigimo kriterijų.

Fazės yra užrakinta, prieinama, sutikta ir įvykdyta. Istorijos režime jos nustatomos pagal esamą įvykių registrą. Įžengimas ir užbaigimas siunčia viešus istorijos įvykius su ID priesagomis `.encountered` ir `.completed`. Užduočių tikslai gali naudoti šiuos raktus tiesiogiai. V1 kontrolinis taškas jau saugo registrą, tad senesnis įrašas be šių raktų pradeda nuo įprastos aktyvavimo sąlygos. Scenose be istorijos kampanijos besąlyginiai trukdžiai išlaiko savo fizinį poveikį. Oficialus registras laikomas [docs/CHALLENGES.md](docs/CHALLENGES.md).

## Žygio failai ir nustatymai

Kai `StoryCampaign.Collect` priima naują šukę arba `Record` pirmą kartą užregistruoja `challenge-NN.completed`, žaidimas pažymi, kad reikia išsaugoti žygį. `ChallengeTrail.LateUpdate` išsaugo užbaigtą veiksmą su daiktais ir trukdžių būsenomis, net jei veiksmas atvėrė laišką ar nuotrauką ir sustabdė žaidimą. Keli to paties kadro įvykiai sukuria vieną įrašą. Pristačius dovaną prie kelrodžio, `Finish` išsaugo laukiančius pakeitimus prieš pergalę. Pasibaigus laikui ar praradus visą sveikatą ankstesnis įrašas išlieka.

`JourneyFiles` saugo rankinį (`.journey`) ir automatinį (`.journey.auto`) žygio įrašus Unity `persistentDataPath` kataloge. Failo vardas nustatomas pagal lizdo rakto SHA-256. Įrašomas laikinas failas, patikrinama turinio kontrolinė suma, tada pakeičiamas pagrindinis failas ir išlaikoma ankstesnė kopija su plėtiniu `.bak`. Pirmam įrašui sukuriama identiška kopija. „SaveChoices“ perskaito abi korteles atvėrus meniu, pasikeitus žygio raktui arba kalbai. „StoryCampaign.Preview“ naudoja tą pačią patikrą kaip įkėlimas, bet krepšį atkuria laikinoje kopijoje. „WorldRoute.AreaAt“ nustato vietovę pagal įrašytą poziciją. Šukių skaičius imamas iš patikrinto unikalių šukių sąrašo, likusios minutės apvalinamos aukštyn kaip HUD laikrodyje.

Pasirinkus įrašą, „JourneyFiles“ tikrina tik jo pagrindinį failą ir atsarginę kopiją nuo naujausio iki seniausio pagal modifikacijos laiką (UTC). Senasis „PlayerPrefs“ įrašas priklauso rankiniams įrašams. Palyginimui naudojamas tos kopijos, kurią pavyko perskaityti, laikas. Jei abiejų kortelių laikai sutampa, mirus pažymimas rankinis įrašas. API be nurodyto tipo tebeieško naujausio tinkamo įrašo tarp abiejų tipų. V3 išlaiko V2 įrankį ir išmestus daiktus. Skaitant V1 ir V2 iš kuprinės bei išmestų daiktų pašalinami tik `food`, `water` ir `coat`. Senieji poreikių laukai ignoruojami. Pusnių progresas lieka įvykių registre, varvekliai turi atskiras būsenas.

`TECHIN.Options.v1` yra atskiras PlayerPrefs raktas. Vaizdo nuostatos taikomos vykdymo metu sukurtai URP profilio kopijai, kamerai, apšvietimui ir orų efektams. Aplinkos šešėliavimo pasirinkimas priklauso nuo aktyvaus rendererio funkcijų. `WinterSound` kuria varpelių melodiją, vėjo foną ir istorijos įvykių skambesį.

## Pagrindinis pasaulis

„MainWorld“ naudoja atskirą „TECHIN.MainWorld.v1“ lizdą ir „Northern Star“ istorijos duomenis. „Atlas“ Editor įrankis įrašo septynis redaguojamus modulius ir scenos nuorodas. „WorldRoute“ valdo užtvaras, keltuvą ir žemėlapį. „WinterSession“ išlaiko bendrą orų ciklą ir atskirai pritaiko vietinę prognozę. „ChallengeTrail“ naudoja scenos žymeklius. „StoryTrial“ išlaiko kompaktišką bandymų išdėstymą. „TECHIN/World/Install third person“ susieja kamerą ir „Traveller.controller“ su esamu veikėju. „TravellerMotion“ sukuria du greičio medžius ir atskiras šuolio, kritimo, nusileidimo bei sąveikos būsenas. „TECHIN/World/Bake perspective scenery“ perkuria kalnų, skliauto ir sijų sluoksnį. „CameraObstacle“ leidžia kamerai aptikti šakas ir rodyklę nesustabdant keliautojo. [Redagavimo instrukcija](docs/World/README.md).

## Veikėjo judesiai

„CourierModel“ sugeneruoja aprangą ir sąnarių hierarchiją po „Traveller“. „TravellerMotion“ redaktoriuje apskaičiuoja kelių kampus pagal pėdų trajektoriją ir įrašo kreives į esamą „Traveller.controller“. Scenoje valdiklis išlaiko padėtį, o animacijos veikia tik jo vaikinius objektus. Keičiant generatorių „MainWorld“ scenoje pakartoti „TECHIN/World/Install third person“. Rankiniai procedūrinių dalių ir klipų pakeitimai bus pakeisti generuotais.

„WinterVitals.TakeDamage“ įsimena tik smūgį, numušusį sveikatą iki nulio. „FatalHit“ galioja iki scenos perkrovimo ir nepatenka į išsaugojimo failą. „LastSnow“ vieną kartą parenka lietuvišką arba anglišką patarimą pagal šį smūgį. Pasibaigus laikui patarimas priklauso nuo dirbtuvių laikrodžio būsenos. Pergalė turi atskirą ekraną.

„Death“ klipas trunka 1,85 s. Veikėjas susvyruoja, suklumpa ir mėgina atsiremti rankomis. [Ekranas temsta](docs/World/DefeatFade.png) nuo 1,48 iki 2,46 s. Po 0,14 s juodo kadro pasirodo [užrašas ir patarimas](docs/World/DefeatHint.png). Mirties užrašas „you have perished“ abiem kalboms vienodas. Vidurnakčiui skirtas atskiras užrašas. Visą seką valdo nuo žaidimo greičio nepriklausantis laikas.

Nuo 3,66 s galima rinktis automatinį arba rankinį įrašą, pradėti žygį tuo pačiu sudėtingumu arba grįžti į pagrindinį meniu. Pasirinkimas veikia pele, rodyklėmis arba W ir S bei „Enter“, taip pat pultelio krypčių ir apatiniu veiksmų mygtuku. [Kai įrašo nėra](docs/World/DefeatWithoutSave.png), tęsti negalima ir pažymimas naujas žygis.

„LastSnow“ vienam scenos perkrovimui perduoda pasirinkimą, išsaugojimo rakto reikšmę ir žygio sudėtingumą. „StoryMenus“ jį pritaiko per pirmąjį meniu atnaujinimą, kai „StoryCampaign.Start“ jau sukūrė trukdžius. Tęsiant žaidimą „LoadCheckpoint“ atkuria įrašo būseną ir sudėtingumą. Jei pasirinktas įrašas tapo nepasiekiamas, žaidėjas lieka pagrindiniame meniu su pranešimu. Nė vienas pasirinkimas neperrašo išsaugojimo.
