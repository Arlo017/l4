using System.IO;
using System.Text;

namespace L4
{
    /// <summary>
    /// Static class for reading the data file and writing the result files.
    /// </summary>
    static class InOut
    {
        /// <summary>
        /// Reads the data file line by line and passes every line to the
        /// analyzer (digit words, longest fragment) and to the aligner
        /// (column widths). The whole file is never kept in memory.
        /// </summary>
        /// <param name="fin">Name of the data file</param>
        /// <param name="punctuation">Known set of separators</param>
        /// <param name="analyzer">Object that calculates the text indicators</param>
        /// <param name="aligner">Object that measures the column widths</param>
        public static void Process(string fin, string punctuation, TextAnalyzer analyzer, TextAligner aligner)
        {
            using (StreamReader reader = new StreamReader(fin, Encoding.UTF8))
            {
                string line;
                int lineNo = 0;
                while ((line = reader.ReadLine()) != null)
                {
                    lineNo++;
                    analyzer.CountDigits(line, punctuation);
                    analyzer.FindFragment(line, punctuation, lineNo);
                    aligner.Measure(line, punctuation);
                }
                analyzer.Finish();
            }
        }

        /// <summary>
        /// Prints the longest fragment, its word count and line numbers,
        /// the number of words made only of digits and their sum.
        /// Line numbers are printed only if a fragment was found.
        /// </summary>
        /// <param name="fout">Name of the results file</param>
        /// <param name="analyzer">Object that holds the calculated results</param>
        public static void PrintResults(string fout, TextAnalyzer analyzer)
        {
            using (StreamWriter writer = new StreamWriter(fout))
            {
                writer.WriteLine("Ilgiausias fragmentas: " + analyzer.GetBest());
                writer.WriteLine("{0,-6} {1,6}", "Žodžių skaičius: ", analyzer.GetBestWord());
                if (analyzer.GetBestWord() > 0)
                {
                    writer.WriteLine("{0,-26} {1}-{2}", "Eilutės, kuriose yra fragmentas: ", analyzer.GetBestStart(), analyzer.GetBestEnd());
                }
                writer.WriteLine("{0,-26} {1,6}", "Žodžiai sudaryti iš skaičių", analyzer.GetDigitCount());
                writer.WriteLine("{0,-26} {1,6}", "Žodžių sudarytų iš skaičių suma: ", analyzer.GetDigitSum());
            }
        }

        /// <summary>
        /// Reads the data file a second time and writes every line aligned
        /// into columns. The column widths must be measured before (Process).
        /// </summary>
        /// <param name="fin">Name of the data file</param>
        /// <param name="fout">Name of the aligned text file</param>
        /// <param name="punctuation">Known set of separators</param>
        /// <param name="aligner">Object that knows the column widths</param>
        public static void PrintAligned(string fin, string fout, string punctuation, TextAligner aligner)
        {
            using (StreamReader reader = new StreamReader(fin, Encoding.UTF8))
            {
                using (StreamWriter writer = new StreamWriter(fout))
                {
                    string line;
                    while ((line = reader.ReadLine()) != null)
                    {
                        writer.WriteLine(aligner.Align(line, punctuation));
                    }
                }
            }
        }
    }
}
