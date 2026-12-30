using System.Text;

namespace PersFinanceManager.Import
{
    /// <summary>
    /// Reads the cells of a CSV file.
    /// </summary>
    internal static class CsvReader
    {
        private const char QUOTE = '"';
        private const int WINDOWS_1252_CODE_PAGE = 1252;

        /// <summary>
        /// Reads a text file. If it is not valid UTF-8, the Windows code page used by many banks is assumed.
        /// </summary>
        public static async Task<string> ReadTextAsync(string path)
        {
            // Also works while the file is open in Excel.
            await using FileStream file = new(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
            using MemoryStream content = new();
            await file.CopyToAsync(content);

            try
            {
                return Decode(content, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true));
            }
            catch (DecoderFallbackException)
            {
                return Decode(content, CodePagesEncodingProvider.Instance.GetEncoding(WINDOWS_1252_CODE_PAGE)!);
            }
        }

        /// <summary>
        /// Splits a text into rows and cells. Empty lines are kept, so the row numbers match those in other programs.
        /// </summary>
        public static List<string[]> Parse(string text, char delimiter)
        {
            List<string[]> rows = [];
            List<string> cells = [];
            StringBuilder cell = new();
            bool isQuoted = false;

            for (int i = 0; i < text.Length; i++)
            {
                char character = text[i];

                if (isQuoted)
                {
                    if (character != QUOTE)
                    {
                        cell.Append(character);
                    }
                    else if (i + 1 < text.Length && text[i + 1] == QUOTE)
                    {
                        // Two quotes stand for a single one that is part of the text.
                        cell.Append(QUOTE);
                        i++;
                    }
                    else
                    {
                        isQuoted = false;
                    }
                }
                else if (character == QUOTE && cell.Length == 0)
                {
                    isQuoted = true;
                }
                else if (character == delimiter)
                {
                    EndCell();
                }
                else if (character is '\r' or '\n')
                {
                    if (character == '\r' && i + 1 < text.Length && text[i + 1] == '\n')
                        i++;

                    EndRow();
                }
                else
                {
                    cell.Append(character);
                }
            }

            if (cell.Length > 0 || cells.Count > 0)
                EndRow();

            return rows;

            void EndCell()
            {
                cells.Add(cell.ToString().Trim());
                cell.Clear();
            }

            void EndRow()
            {
                EndCell();
                rows.Add([.. cells]);
                cells.Clear();
            }
        }

        /// <summary>
        /// Gets a cell. Missing cells are treated as empty, as some files omit them at the end of a row.
        /// </summary>
        public static string GetCell(string[] row, int? column)
            => column is int index && index >= 0 && index < row.Length ? row[index] : "";

        private static string Decode(MemoryStream content, Encoding encoding)
        {
            content.Position = 0;
            using StreamReader reader = new(content, encoding, detectEncodingFromByteOrderMarks: true, leaveOpen: true);
            return reader.ReadToEnd();
        }
    }
}
