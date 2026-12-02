# L4 – Teksto analizė ir lygiavimas

C# (.NET Framework 4.7.2) konsolinė programa, kuri skaito tekstinį failą, apskaičiuoja teksto rodiklius ir sulygiuoja tekstą stulpeliais.

## Ką daro programa

1. **Ilgiausias fragmentas.** Randa ilgiausią žodžių grandinę, kurioje kiekvieno žodžio paskutinė raidė sutampa su kito žodžio pirmąja raide (didžiosios ir mažosios raidės nesvarbios). Grandinė gali tęstis per kelias eilutes. Fragmentas įskaitomas tik jei jame daugiau nei 2 žodžiai.
2. **Skaičių žodžiai.** Suskaičiuoja, kiek tekste yra žodžių, sudarytų tik iš skaitmenų, ir kokia jų suma.
3. **Lygiavimas.** Perrašo tekstą taip, kad kiekvienos eilutės *n*-tasis žodis prasidėtų toje pačioje pozicijoje. Pasikartojantys vienodi skyrikliai (pvz. `,,,` ar `!!`) pakeičiami vienu.

Skyrikliai: tarpas ir `.,!?:;()-`.

## Failai

| Failas | Paskirtis |
|---|---|
| `Program.cs` | `Main`: sukuria objektus ir iškviečia skaitymą bei spausdinimą |
| `InOut.cs` | failo skaitymas eilutėmis ir rezultatų rašymas į failus |
| `TextAnalyzer.cs` | ilgiausio fragmento paieška ir skaičių žodžių skaičiavimas |
| `TextAligner.cs` | stulpelių pločių matavimas ir eilučių lygiavimas |
| `Knyga.txt` | pradiniai duomenys |
| `Knyga2.txt` | papildomas testinis duomenų failas |

Failas skaitomas du kartus: pirmą kartą skaičiuojami rodikliai ir matuojami stulpelių pločiai, antrą kartą rašomas sulygiuotas tekstas. Viso failo atmintyje nelaikoma.

## Rezultatai

Programa sukuria du failus `bin\Debug` aplanke:

- **`Rodikliai.txt`** – rodikliai, pvz.:
  ```
  Ilgiausias fragmentas: Antanas sakė, ėjęs su ubagu upe eidamas sodžiumi ir rytą
  Žodžių skaičius:      10
  Eilutės, kuriose yra fragmentas:  2-3
  Žodžiai sudaryti iš skaičių      9
  Žodžių sudarytų iš skaičių suma:    4233
  ```
- **`ManoKnyga.txt`** – sulygiuotas tekstas.

## Kaip paleisti

1. Atidaryti `L4.sln` su Visual Studio.
2. Paleisti (F5). `Knyga.txt` kompiliuojant automatiškai nukopijuojamas į `bin\Debug`.
3. Rezultatus rasti `L4\bin\Debug\Rodikliai.txt` ir `L4\bin\Debug\ManoKnyga.txt`.
