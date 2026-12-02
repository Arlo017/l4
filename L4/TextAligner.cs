using System.Text;
using System.Text.RegularExpressions;

namespace L4
{
    /// <summary>
    /// Aligns the text into columns: every word of every line starts at the
    /// same position, using the minimal number of spaces. Repeated identical
    /// separators are replaced by one.
    /// </summary>
    class TextAligner
    {
        private int[] widths;

        /// <summary>
        /// Creates an aligner. A line has at most 80 symbols,
        /// so it can have at most 40 words.
        /// </summary>
        public TextAligner()
        {
            widths = new int[40];
        }

        /// <summary>
        /// Removes repeated identical separators and splits the line into
        /// pieces: a word together with the separators after it.
        /// </summary>
        /// <param name="line">Text line</param>
        /// <param name="punctuation">Known set of separators</param>
        /// <returns>Pieces of the line</returns>
        private MatchCollection GetPieces(string line, string punctuation)
        {
            string clean = Regex.Replace(line, "([" + Regex.Escape(punctuation) + @"])\1+", "$1");
            return Regex.Matches(clean, "[^" + Regex.Escape(punctuation) + "]+" + "[" + Regex.Escape(punctuation) + "]*");
        }

        /// <summary>
        /// Updates the column widths with the pieces of one line.
        /// Called for every line during the first reading of the file.
        /// </summary>
        /// <param name="line">Text line</param>
        /// <param name="punctuation">Known set of separators</param>
        public void Measure(string line, string punctuation)
        {
            MatchCollection pieces = GetPieces(line, punctuation);
            for (int i = 0; i < pieces.Count; i++)
            {
                if (pieces[i].Value.Length > widths[i])
                {
                    widths[i] = pieces[i].Value.Length;
                }
            }
        }

        /// <summary>
        /// Builds the aligned line: every piece is padded with spaces
        /// up to the width of its column.
        /// </summary>
        /// <param name="line">Text line</param>
        /// <param name="punctuation">Known set of separators</param>
        /// <returns>Aligned line</returns>
        public string Align(string line, string punctuation)
        {
            MatchCollection pieces = GetPieces(line, punctuation);
            StringBuilder result = new StringBuilder();
            for (int i = 0; i < pieces.Count; i++)
            {
                result.Append(pieces[i].Value.PadRight(widths[i]));
            }
            return result.ToString().TrimEnd();
        }
    }
}
