# TECHIN-Kaledos-2026
Atmospheric 3D winter adventure developed with Unity and URP for the TECHIN Christmas Vibe Coding 2026 challenge.

## Paleidimas
Atidaryti projektą su Unity 6000.6.11f1. Pagrindinis pasaulis yra **Assets/Scenes/MainWorld.unity**. Paspausk Play. [Pagrindiniame meniu](docs/World/TitleBells.png) spausk Enter. Žygis prasideda [medžiotojų stovykloje](docs/World/HuntersCamp.png), priešais pirmąjį varpą. Prie trijų varpų rink rakto dalis su E, tada grįžk ir atrakink vartus. Q parodo kryptį, J rodo šukių pasirodymo sąlygas. Laikyk M, kad pamatytum žemėlapį. [Teritorijos, maršrutai ir ekrano nuotraukos](docs/World/README.md). WASD judėti pagal kamerą, kairysis Alt eiti lėtai, Shift sprintuoti, tarpas šokti, kairysis Ctrl pritūpti, pelė dairytis, C grąžinti kamerą, ratukas priartinti, E sąveikauti, Tab arba I inventorius, Esc meniu.

Nuotrauką iki jos perdavimo ir perskaitytą olos laišką galima peržiūrėti žurnale (**J**). Įžiebus kelrodį epilogo puslapius vartyk rodyklėmis **←** ir **→** arba spausk **Enter**. Trečiame puslapyje pasirink **Sujungti šukes**, kad pamatytum [žvaigždės įžiebimą virš miestelio](docs/World/GuidingStar.mp4). **Esc** skaitymo metu perkelia į paskutinį puslapį, o animacijos metu leidžia ją praleisti. Jame **R** grąžina į pirmą puslapį, o **Enter** ir **Esc** grąžina į pagrindinį meniu.

Naudojamas URP 17.6.0, Windows x64 ir Unity Input System. Projekto taisyklės AGENTS.md. Istorija ir darbų seka GAME_DESIGN.md ir ROADMAP.md. Veikiant redaktoriui testus vykdyti su Unity Test Runner (EditMode) arba Pipeline komanda unity command test run --mode EditMode. Atskirame projekto checkout galima naudoti unity test --mode EditMode.

[Septynios inventoriaus piktogramos](docs/World/InventoryIcons.png) atitinka daiktų užimamą plotą. Paspaudus **Tab** antrą kartą krepšys užsiveria.

## Laikrodis ir šukės

Pataisęs laikrodį senose dirbtuvėse rasi nuotrauką ir atskleisi Laikrodžio šukę į vakarus nuo viršutinės keltuvo stotelės. Peršokti dvi pusnis galima kaip papildomą užduotį. Kelrodei žvaigždei atkurti vis dar reikia 12 šukių.

## Sveikata

Laikyk **Shift** ir bėk, kiek nori. Oras keičia matomumą. Sužeidus [ekranas trumpai parausta](docs/World/Impact.png), o likus [30 % sveikatos ar mažiau](docs/World/LowHealth.png) raudoni kraštai išlieka. Vaistinėlė iš krepšio atkuria iki 45 sveikatos taškų. Pirmą kartą paskambinęs kiekvienu varpu atgausi iki 24 taškų. Žygis baigiasi praradus visą sveikatą arba sulaukus vidurnakčio.

## Veikėjo valdymo bandymas

Atverkite `Assets/Scenes/IsometricLab.unity`, spauskite **Play** ir pasirinkite **Game** langą. WASD arba kairioji pultelio svirtis juda pagal ekraną. Laikykite kairįjį Shift arba nuspaustą kairiąją svirtį bėgimui. Tarpas arba apatinis pultelio mygtukas šokdina. Kairysis Ctrl arba dešinysis pultelio mygtukas pritupia, kol laikomas. Esc atidaro meniu ir sustabdo valdymą.

Užlipkite šešiais laipteliais ir nuo aikštelės peršokite tarpą. Žemame praėjime atleiskite pritūpimą po sąrama. Veikėjas atsistos išėjęs į atvirą vietą. Pelės ratukas keičia izometrinės kameros mastelį. Kameros Inspector nustatymai **Mouse Sensitivity** ir **Smooth Camera** keičia priartinimo jautrumą ir sekimo bei mastelio glodinimą.
## Atsargos ir sąveika

Bandymų scenoje „SampleScene“ prie veikėjo pradžios yra atsargų skrynia, degtukai, malkų krūva, laužavietė, vartai su svirtimi, laiškas ir viena žvaigždės šukė. Priartėkite ir spauskite E pagal užuominą. Klavišu Tab atversite krepšį, Esc grąžins į aikštę. Skrynioje galima perkelti po vieną daiktą abiem kryptimis.

Krepšyje yra 16 vietų ir telpa 18 kg. Kirvis leidžia surinkti po dvi malkas. Laužui užkurti reikia vienų malkų ir degtuko. Žibintui įjungti reikia baterijos. Vaistinėlę galima naudoti tik susižeidus. Šukės lieka krepšyje ir skaičiuojamos iki 12.
Inventoriaus tinklelis: krepšys 4 × 4, skrynia 8 × 4. Spustelėkite ikoną, kad pamatytumėte daikto veiksmus. Tempkite visą krūvelę pele; R pasuka daiktą 90°. Žalia vieta tinka, raudona užimta arba per maža. Skrynioje vieną vienetą galima perkelti atskiru mygtuku.

## Žarijos šukė

Miestelyje paimk malkų ir degtukų. Prie krosnelės spausk **E**. Šukė pasirodys iškart. Sudėtingumas keičia laikrodžio greitį ir malkų išeigą. Nustatymai saugomi `Assets/Gameplay/Resources/WinterBalance.asset`.

## 07 · Istorija ir progresas

Atverk `Assets/Scenes/StoryTrial.unity` ir spausk **Play → Naujas žaidimas**. Tai tik redaktoriaus testų scena. Klavišu **E** paimk degtukus, perskaityk laišką prie vartų ir ieškok laiškanešio vakariniame take. **Esc** atveria užduotis, radinių sąlygas ir išsaugojimo mygtuką. Iš naujo atidaręs sceną pasirink automatinį arba rankinį įrašą.

Pergalei reikia 12 skirtingų šukių ir sąveikos su auksiniu kelrodžiu prie vartų. Neprivaloma užduotis veda prie seno dirbtuvių žurnalo į rytus nuo vartų. Greitam pralaimėjimo bandymui šiaurinėje trobelėje prie tamsaus stovo pasirink **Laukti iki vidurnakčio**. Jei nori grįžti į tą pačią vietą, prieš laukdamas išsaugok žygį.

## 09 · Meniu, nustatymai ir žygio įrašai

Pirmoji scena kūrimo nustatymuose yra `MainWorld`. Laikinas pavadinimas „Kelrodės šukės“. Pasirink **Naujas žygis** arba vieną iš dviejų išsaugoto žygio kortelių. Žaidime **Esc** atveria pauzę ir rankinį išsaugojimą, **J** – užduotis bei šukių sąlygas, **Tab** – inventorių. Sąveikai galima pasirinkti E, F arba R. Žygis automatiškai išsaugomas surinkus naują žvaigždės šukę arba pirmą kartą įveikus Grinčo trukdį. Po šukių skaitikliu trumpam pasirodo užrašas [**Automatiškai išsaugota**](docs/World/Autosave.png).

[Pagrindiniame meniu](docs/World/TitleBells.png) ir [mirus](docs/World/DefeatHint.png) gali rinktis **Tęsti · Automatinis įrašas** arba **Tęsti · Rankinis įrašas**. Abiejose kortelėse matysi vietovę, surinktų šukių skaičių iš 12 ir iki vidurnakčio likusias žaidimo valandas bei minutes. Spustelėk kortelę pele arba pasirink rodyklėmis ir spausk **Enter**.

Mirus iš pradžių pažymimas naujausias tinkamas įrašas. Kiekvienas įrašas turi atskirą atsarginę kopiją. Jei abi pasirinkto tipo kopijos sugadintos arba įrašo nėra, jo kortelė neaktyvi.

Nustatymuose spausk reikšmę, kad pasirinktum kitą variantą. **Taikyti** įrašo nuostatas, **Atšaukti** atmeta pakeitimus. Pakeitus raišką ar lango režimą, pasirinkimą patvirtink per 15 sekundžių. V-Sync perduoda kadrų dažnio valdymą ekranui. Glotninimui ir švytėjimui reikia įjungtų vaizdo efektų. MainWorld kameros kryptį keisk pele arba dešiniąja svirtimi, atstumą ratuku arba pultelio kryžmės viršumi ir apačia. C arba R3 grąžina kamerą už nugaros. Nustatymuose reguliuojami jautrumas ir FOV.
