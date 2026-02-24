using System.Drawing;
using ScintillaNET;

namespace EditorOpenI8.Editor
{
    public class SyntaxHighlighter
    {
        // Style index constants for BASIC+ lexer
        private const int STYLE_DEFAULT = 0;
        private const int STYLE_COMMENT = 1;
        private const int STYLE_NUMBER = 2;
        private const int STYLE_KEYWORD = 3;
        private const int STYLE_STRING = 4;
        private const int STYLE_OPERATOR = 5;

        /// <summary>
        /// Applies BASIC+ syntax highlighting and editor settings to a Scintilla control
        /// </summary>
        public static void Apply(Scintilla editor)
        {
            // Use container lexer for manual highlighting
            editor.Lexer = Lexer.Container;

            // Reset default style and set base font
            editor.StyleResetDefault();
            editor.Styles[Style.Default].Font = "Consolas";
            editor.Styles[Style.Default].Size = 10;
            editor.Styles[Style.Default].BackColor = Color.FromArgb(30, 30, 30);
            editor.Styles[Style.Default].ForeColor = Color.FromArgb(220, 220, 220);
            editor.StyleClearAll();

            // Selection highlight color
            editor.SetSelectionBackColor(true, Color.FromArgb(38, 79, 120));

            // Style 0 - Default text (white)
            editor.Styles[STYLE_DEFAULT].ForeColor = Color.FromArgb(220, 220, 220);
            editor.Styles[STYLE_DEFAULT].BackColor = Color.FromArgb(30, 30, 30);

            // Style 1 - Comments (green italic)
            editor.Styles[STYLE_COMMENT].ForeColor = Color.FromArgb(87, 166, 74);
            editor.Styles[STYLE_COMMENT].Italic = true;
            editor.Styles[STYLE_COMMENT].BackColor = Color.FromArgb(30, 30, 30);

            // Style 2 - Numbers (light green)
            editor.Styles[STYLE_NUMBER].ForeColor = Color.FromArgb(181, 206, 168);
            editor.Styles[STYLE_NUMBER].BackColor = Color.FromArgb(30, 30, 30);

            // Style 3 - Keywords (blue bold)
            editor.Styles[STYLE_KEYWORD].ForeColor = Color.FromArgb(86, 156, 214);
            editor.Styles[STYLE_KEYWORD].Bold = true;
            editor.Styles[STYLE_KEYWORD].BackColor = Color.FromArgb(30, 30, 30);

            // Style 4 - Strings (orange)
            editor.Styles[STYLE_STRING].ForeColor = Color.FromArgb(206, 145, 120);
            editor.Styles[STYLE_STRING].BackColor = Color.FromArgb(30, 30, 30);

            // Style 5 - Operators (light gray)
            editor.Styles[STYLE_OPERATOR].ForeColor = Color.FromArgb(180, 180, 180);
            editor.Styles[STYLE_OPERATOR].BackColor = Color.FromArgb(30, 30, 30);

            // Line number margin
            editor.Margins[0].Width = 40;
            editor.Margins[0].Type = MarginType.Number;
            editor.Styles[Style.LineNumber].BackColor = Color.FromArgb(30, 30, 30);
            editor.Styles[Style.LineNumber].ForeColor = Color.FromArgb(100, 100, 100);

            // Current line highlight
            editor.CaretLineBackColor = Color.FromArgb(40, 40, 40);
            editor.CaretLineVisible = true;
            editor.CaretForeColor = Color.White;

            // Indentation settings
            editor.TabWidth = 3;
            editor.IndentationGuides = IndentView.LookBoth;
        }
    }
}