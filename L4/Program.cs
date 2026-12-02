namespace L4
{
    /// <summary>
    /// Main program class. Analyses the text in the data file and
    /// prints the results and the aligned text into result files.
    /// </summary>
    internal class Program
    {
        /// <summary>
        /// Program entry point. Creates the analysis objects, reads the data file and prints both result files.
        /// </summary>
        /// <param name="args">Command line arguments (not used)</param>
        static void Main(string[] args)
        {
            const string CFd = "Knyga.txt";
            const string CFr = "Rodikliai.txt";
            const string CFa = "ManoKnyga.txt";
            string punctuation = " .,!?:;()-";
            TextAnalyzer analyzer = new TextAnalyzer();
            TextAligner aligner = new TextAligner();
            InOut.Process(CFd, punctuation, analyzer, aligner);
            InOut.PrintResults(CFr, analyzer);
            InOut.PrintAligned(CFd, CFa, punctuation, aligner);
        }
    }
}
