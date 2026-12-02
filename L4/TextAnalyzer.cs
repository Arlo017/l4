using System.Text;
using System.Text.RegularExpressions;

namespace L4
{
    /// <summary>
    /// Calculates the text indicators: the longest fragment where the last
    /// letter of a word matches the first letter of the next word, and the
    /// count and sum of words made only of digits.
    /// </summary>
    class TextAnalyzer
    {
        public int digitCount { get; private set; }
        public int digitSum { get; private set; }
        public string lastWord { get; private set; }
        public int currentWords { get; private set; }
        public int currentStart { get; private set; }
        public int currentEnd { get; private set; }
        public string best { get; private set; }
        public int bestWords { get; private set; }
        public int bestStart { get; private set; }
        public int bestEnd { get; private set; }
        public string separator { get; private set; }

        /// <summary>
        /// Creates an analyzer with empty results.
        /// </summary>
        public TextAnalyzer()
        {
            digitCount = 0;
            digitSum = 0;
            lastWord = "";
            currentWords = 0;
            currentStart = 0;
            currentEnd = 0;
            best = "";
            bestWords = 0;
            bestStart = 0;
            bestEnd = 0;
            separator = "";
        }

        /// <summary>
        /// Returns the count of words made only of digits.
        /// </summary>
        /// <returns>Count of digit words</returns>
        public int GetDigitCount()
        {
            return digitCount;
        }

        /// <summary>
        /// Returns the sum of words made only of digits.
        /// </summary>
        /// <returns>Sum of digit words</returns>
        public int GetDigitSum()
        {
            return digitSum;
        }

        /// <summary>
        /// Returns the text of the longest fragment with its separators.
        /// </summary>
        /// <returns>Longest fragment text</returns>
        public string GetBest()
        {
            return best;
        }

        /// <summary>
        /// Returns the word count of the longest fragment.
        /// </summary>
        /// <returns>Word count (0 if no fragment was found)</returns>
        public int GetBestWord()
        {
            return bestWords;
        }

        /// <summary>
        /// Returns the number of the line where the longest fragment starts.
        /// </summary>
        /// <returns>First line number</returns>
        public int GetBestStart()
        {
            return bestStart;
        }

        /// <summary>
        /// Returns the number of the line where the longest fragment ends.
        /// </summary>
        /// <returns>Last line number</returns>
        public int GetBestEnd()
        {
            return bestEnd;
        }

        StringBuilder current = new StringBuilder();

        /// <summary>
        /// Processes one line: continues the current chain if the last letter of the
        /// previous word matches the first letter of the word (case-insensitive),
        /// otherwise saves the chain if it is the longest and starts a new one.
        /// Separators between the words of the chain are kept.
        /// </summary>
        /// <param name="line">Text line</param>
        /// <param name="punctuation">Known set of separators</param>
        /// <param name="lineNo">Number of the line</param>
        public void FindFragment(string line, string punctuation, int lineNo)
        {

            string[] words = Regex.Split(line, "([" + Regex.Escape(punctuation) + "]+)");
            separator += " ";
            foreach (string word in words)
            {

                if (Regex.IsMatch(word, "^[" + Regex.Escape(punctuation) + "]+$"))
                {
                    separator += word;

                }
                else if (word.Length > 0)
                {
                    if (lastWord.Length > 0 && lastWord.ToLower()[lastWord.Length - 1] == word.ToLower()[0] && char.IsLetter(word[0]))
                    {
                        current.Append(separator + word);
                        currentWords++;
                    }
                    else
                    {
                        SaveIfBest();
                        current.Clear();
                        current.Append(word);
                        currentWords = 1;
                        currentStart = lineNo;
                    }
                    lastWord = word;
                    currentEnd = lineNo;
                    separator = "";
                }
            }
        }

        /// <summary>
        /// Saves the current chain as the longest fragment if it has more
        /// words than the saved one and more than 2 words.
        /// </summary>
        private void SaveIfBest()
        {
            if (currentWords > bestWords && currentWords > 2)
            {
                best = current.ToString();
                bestWords = currentWords;
                bestStart = currentStart;
                bestEnd = currentEnd;
            }
        }

        /// <summary>
        /// Checks the last chain of the file. Must be called after all lines are processed.
        /// </summary>
        public void Finish()
        {
            SaveIfBest();
        }

        /// <summary>
        /// Finds the words of the line made only of digits and adds
        /// them to the count and to the sum.
        /// </summary>
        /// <param name="line">Text line</param>
        /// <param name="punctuation">Known set of separators</param>
        public void CountDigits(string line, string punctuation)
        {
            string[] words = Regex.Split(line, "[" + Regex.Escape(punctuation) + "]+");
            foreach (string word in words)
            {
                if (word.Length > 0 && Regex.IsMatch(word, @"^\d+$"))
                {
                    digitCount++;
                    digitSum += int.Parse(word);
                }
            }

        }
    }
}
