# Kelrodės žvaigždės kelias

Atverk **Assets/Scenes/MainWorld.unity** ir pasirink **Play → Naujas žaidimas**. Laikyk **M**, kad matytum savo vietą bei likusių šukių skaičių. **J** rodo sąlygas, **E** leidžia sąveikauti, **I** atveria krepšį, **Esc** leidžia išsaugoti žygį. Esant pradiniam kameros kampui šiaurė yra į kairę aukštyn (**W + A**).

![Maršrutų schema](Map.svg)

Miestelyje paimk degtukų, malkų ir paltą. Perskaityk laišką, pakalbėk su laiškanešiu ir užkurk laužą į vakarus nuo aikštės. Sek taką į mišką. Abiejuose slėniuose yra šukių, todėl aplankyk abu. Į kalną galima kilti vienu iš dviejų tiltų. Viršuje esantis keltuvas pirmiausia turi būti panaudotas nusileisti į miestelį. Po to jis veikia abiem kryptimis.

## Teritorijos ir „Unity Game View“

Šiose nuotraukose veikėjas buvo perkeltas į apžvalgos vietas per „Unity Pipeline“. Matomi skirtingi to paties projekto bandymai. Skaitikliai neatspindi vieno nuoseklaus žygio.

| Teritorija | Šukės | Orientyrai ir užduotys | Trukdžiai | Commit |
|---|---|---|---|---|
| [Miestelis](01-Village.png) | gate, ember | Vartai ir laužas. Žarijos šukei reikia bent 65 % šilumos. | 01, 03 | 832473d |
| [Miškas](02-Forest.png) | split-stone, fox-track | Rytuose perskilęs akmuo, vakaruose eglių seka. Reikia liudytojo. | 01, 02, 04, 11, 15 | fc8af81 |
| [Ežeras](03-Lake.png) | blue-ice, hoarfrost | Brasta iš pietų į šiaurę, sala ir ilgesnė vakarinė pakrantė. | 06, 13 | e9eefec |
| [Dirbtuvės](04-Workshop.png) | old-dial, postmark | Mėnulio diskas atveria archyvą. Trys rakto dalys atrakina vartus ir ledo tiltą. | 05, 07 | 7131c52 |
| [Perėjos](05-Pass.png) | deep-snow, moon | Medinis ir ledinis tiltas, šukės abipus tarpeklio viršutinės aikštelės. | 01, 08 | 93b0381 |
| [Kalnas](06-Summit.png) | north | Sniego senis, observatorijos griuvėsiai ir pastogė. | 01, 12 | b8f1fe5 |
| [Ola](07-Lair.png) | hearth | Nubaidyk šikšnosparnius, ieškok vakarinės nišos. Su 12 šukių įžiebk kelrodį šiaurėje. | 09, 10, 14 | 27c535f |

## Kaip redaguoti

Septyni numeruoti „prefab“ failai yra **Assets/World/Atlas**. Jų šaknys turi bendrą koordinačių pradžią. Scenoje galima keisti objektų vietas ir išsaugoti vietinius pakeitimus. Pakeitus šukės vietą žemėlapis priskiria ją teritorijai pagal koordinates. Išlaikyk vienareikšmius „storyNode“ identifikatorius ir nuorodas iš „WorldRoute“. Judinant „Challenge N“ žymeklį keičiasi atitinkamo trukdžio atsiradimo vieta.

**TECHIN → World → Rebuild MainWorld from atlas** iš naujo įrašo pagrindinę sceną ir generuojamus teritorijų failus iš „Atlas“ C# aprašų. Prieš regeneravimą išsaugok rankines pataisas „Git“ ir perkelk jas į aprašus, jei jos turi išlikti. Žaidimo paleidimui regeneruoti nereikia. Bandymų scenos ir jų įrašai atskiri.

## Patikra 2026-12-17

„Unity“ redaktoriuje praėjo 51 iš 51 „Techin.EditTests“ testų. „WalkBothBranchesAndBothSlopes“ naudoja tikrą „CharacterController“ atskiruose tako ruožuose, tikrina kamerą, pastogę ir vietinių orų pasikeitimus. „RestoreWorldThenLightCaveBeacon“ naudoja sąveikas, atkuria žygį su 8 šukėmis po scenos perkrovimo, patikrina vartus, keltuvą, 12 šukių inventoriuje ir pergalę. Testai perkelia veikėją tarp kai kurių vietų ir valdo atskirų galvosūkių laiką. Visas žygis rankomis dar nepereitas. Galutiniai našumo matavimai ir „Windows Release“ atidėti.
