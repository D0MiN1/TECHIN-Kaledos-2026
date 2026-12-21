# Našumas
Tikslinė darbo stotis: Ryzen 7 5700G, RX 7700 XT 12 GB, 32 GB RAM, NVMe. Prieš leidimą matuoti Windows x64 Development Build per Unity Profiler. Fiksuoti raišką, grafikos profilį, kadrų CPU/GPU laiką ir GC paskirstymus vaikštant turgaus centre, sukant bei artinant kamerą. Patikrinti šviesų kainą prie kioskų. FPS matavimas šiame etape neatliktas.

2026-12-03 Unity redaktoriuje po vieno parengiamojo kvietimo 10 000 izoliuotų WinterVitals.Advance žingsnių einamojoje gijoje paskirstė 0 valdomos atminties baitų (GC.GetAllocatedBytesForCurrentThread). Matavimas apima rodiklių skaičiavimą. HUD, fizikos, orų atvaizdavimo ir viso kadro sąnaudos matuojamos atskirai.

## LanternGrove

Unity redaktoriaus Game View, PC kokybė, 1970 × 902, pradinis kadras. Po apšilimo išmatuota 180 kadrų. Kadro trukmės mediana 5,19 ms, 95-asis procentilis 6,63 ms. Tai vienos kameros padėties matavimas redaktoriuje. Trobelės vietinis šviesos šaltinis nemeta šešėlių, o šukės efektas apribotas iki 24 dalelių.

## VillageTrail

Miestelio vartai, įprastas kameros mastelis, sningant. Unity redaktoriaus Game View, 1970 × 902. Po 30 apšilimo kadrų per 240 kadrų mediana buvo 5,20 ms, 95-asis procentilis 6,68 ms. Matuoti intervalai tarp redaktoriaus atnaujinimų, kai pasikeitė žaidimo kadras. Atskiros Windows versijos našumas dar nematuotas.


## „MainWorld“ geometrija prie vakarinės sienos

Palyginti [pradinis vaizdas](docs/World/RampartBefore.png) ir [atnaujintas vaizdas](docs/World/RampartAfter.png) iš tos pačios žaidėjo ir kameros pozicijos. Skaičiuota „Unity“ žaidimo režimu, įtraukiant visus „MainWorld“ scenos `MeshFilter` komponentus su priskirtu tinkleliu, įskaitant neaktyvius. Kiekvieno bendro tinklelio trikampių skaičius padaugintas iš jo egzempliorių skaičiaus.

| Tinklelis | Egzemplioriai | Trikampiai prieš | Trikampiai po |
| --- | ---: | ---: | ---: |
| Quill spruce | 335 | 933 980 | 409 035 |
| Snowcap boulder | 331 | 27 142 | 20 853 |
| Wind pillow | 229 | 18 778 | 14 427 |
| Rose hip spray | 66 | 30 096 | 20 592 |
| Candle reed | 89 | 19 224 | 13 706 |
| Visa scena su kitais objektais | | 1 435 463 | 889 020 |

Scenos tinkleliuose yra 38,1 % mažiau trikampių. Kiek konkrečiu kadru apdoroja vaizdo plokštė, priklauso nuo kameros, matomumo ir šešėlių. FPS pokytis šiame etape nematuotas.
