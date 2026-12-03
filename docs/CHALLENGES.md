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

**Mechanika.** Pusnyje horizontalus ėjimo, bėgimo ir pritūpusio veikėjo greitis sumažėja iki 50 %. Persidengiant kelios pusnys poveikio nesumuoja. Išėjus grįžta įprastas greitis. Bėgimui naudojama ištvermė. Pusnys aktyvios nuo žaidimo pradžios. Zonos formą nustato jos padėtis ir mastelis, o vertikalų diapazoną – `StickySnowChallenge` duomenys.

**Progresas.** Pirmas įžengimas registruoja `challenge-01.encountered`, išėjimas už visų pusnių ribų registruoja `challenge-01.completed`. Pastarasis įvykis užbaigia pasirenkamą istorijos žurnalo tikslą. Kitą kartą įžengus pusnis ir toliau lėtina. Kontroliniame taške įrašytas progresas atkuriamas ir išsaugojus pusnies viduje.

**Patikra.** 2026-12-03 praėjo 21 iš 21 Unity testo. Du Play Mode bandymai tikrino zonų ribas, apėjimą, greičio santykį trimis judėjimo būdais, persidengimą, ištvermę ir greičio atkūrimą. 2026-12-04 praėjo 30 iš 30 Unity testų. Sistemos testai apima aktyvavimo sąlygą, įvykių vienkartiškumą, žurnalo tikslą ir dviejų būsenų atkūrimą po scenos perkrovimo.

**Našumas.** Unity redaktoriaus Play Mode, turgaus scena su trimis pusnimis. Tikrinti trys centrų taškai ir vienas taškas už zonų. Po apšilimo atlikta 15 serijų po 10 000 geometrijos ir aktyvavimo patikrų. Serijų mediana – 0,230 µs vienai patikrai, matuotame cikle skirta 0 B valdomos atminties. Tai trukdžio skaičiavimo matavimas.

**Istorija.** Pirmasis mechanikos commit – `1f023a2` („Implement Grinch challenge 01: sticky snowdrifts“). Integracija su žurnalu ir kontroliniais taškais – `f9a1711`. Bendra infrastruktūra – `a2f7e7c`.


## 02 · Varvekliai

**Gauta** 2026-12-04. **ID** `challenge-02`.

> Varvekliai. Grinčas apkalė uolas aštriais varvekliais. Užduotis: veikėjui priartėjus, varveklis sudreba ir po sekundės nukrenta.

**Interpretacija ir mechanika.** Grinčas užtaisė dvi uolų atbrailas šukių paieškos kelyje. Viena kabo virš vakarinio miško tako, kita – ties perskilusiu akmeniu į rytus nuo trobelės. Priartėjus iki 2,4 m ledas ima svyruoti, o ekrane pasirodo įspėjimas. Praėjus vienai žaidimo sekundei varveklis atsiskiria ir krenta greitėdamas. Atsitraukimas kritimo neatšaukia. Pataikymas vieną kartą atima 15 procentinių punktų sveikatos. Nukritęs varveklis dingsta. Modelis sukurtas šiam projektui.

**Progresas.** Pirmas drebėjimas registruoja susidūrimą. Pirmas kritimas iki žemės įvykdo pasirenkamą žurnalo tikslą. Žaidėjas gali jį pasiekti iš saugios vietos. Kiekvienos atbrailos būsena, praėjęs laikas ir jau pritaikyta žala įrašomi į istorijos kontrolinį tašką. Senesniame įraše varvekliai pradeda kabėdami.

**Patikra.** 2026-12-04 Unity redaktoriuje praėjo 32 iš 32 testų. Du nauji Play Mode testai patikrino priartėjimo ribą, matomą svyravimą, vienos sekundės terminą, pauzę, išsisukimą, vienkartinę žalą ir kontrolinio taško atkūrimą drebant bei po kritimo.

**Našumas.** Istorijos scenoje matuotos dvi laukiančios atbrailos. Po apšilimo, per 15 serijų po 10 000 patikrų, serijų mediana buvo 0,197 µs vienai patikrai. Matuotame cikle skirta 0 B valdomos atminties. Nukritusio objekto atnaujinimas išjungiamas.

**Mechanikos commit** `b7f30ba`.
