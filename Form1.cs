using ChessGUI.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChessGUI
{
    public partial class MainForm : Form
    {
        private const int squareUnit = 70;
        private const int boardLength = 8;

        private readonly Bitmap lightSquare = new Bitmap(squareUnit, squareUnit);
        private readonly Bitmap darkSquare = new Bitmap(squareUnit, squareUnit);

        private readonly Image[] images =
        {
            Resources.black_king,
            Resources.white_king,
            Resources.black_pawn,
            Resources.white_pawn,
            Resources.black_knight,
            Resources.white_knight,
            Resources.black_bishop,
            Resources.white_bishop,
            Resources.black_rook,
            Resources.white_rook,
            Resources.black_queen,
            Resources.white_queen        
        };

        private enum ImageIndex
        {
            bKing,
            wKing,
            bPawn,
            wPawn,
            bKnight,
            wKnight,
            bBishop,
            wBishop,
            bRook,
            wRook,
            bQueen,
            wQueen
        }

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            int side = squareUnit * boardLength;
            Size size = new Size(side, side);

            Board.Size = size;

            // Set up board
            for (int i = 0; i < side; i += squareUnit)
            {
                var col = new DataGridViewImageColumn();
                var row = new DataGridViewRow();

                col.Width = squareUnit;
                row.Height = squareUnit;

                col.CellTemplate = new DataGridViewImageCell();
                col.ImageLayout = DataGridViewImageCellLayout.Zoom;
                
                Board.Columns.Add(col);
                Board.Rows.Add(row);
            }

            // Set up square images
            FillSquare(darkSquare, false);
            FillSquare(lightSquare, true);

            bool isDark = false;

            // Color the board
            foreach (DataGridViewRow row in Board.Rows) 
            {
                isDark = !isDark;

                for(int i = 0; i < 8; i++)
                {
                    var style = new DataGridViewCellStyle();

                    Color color = isDark ? Color.OliveDrab : Color.White;

                    style.BackColor = color;
                    style.SelectionBackColor = color;

                    row.Cells[i].Style = style;
                    row.Cells[i].Value = isDark ? darkSquare : lightSquare;

                    isDark = !isDark;
                }
            }

            SetupPieces();


            Board.ClearSelection();
        }

        private void Board_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void SetupPieces()
        {
            // Pawns first
            for(int i = 0; i < boardLength; i++)
            {
                Board.Rows[1].Cells[i].Value = images[(int)ImageIndex.bPawn];
                Board.Rows[6].Cells[i].Value = images[(int)ImageIndex.wPawn];
            }

            int bRook = (int)ImageIndex.bRook;
            int bKnight = (int)ImageIndex.bKnight;
            int bBishop = (int)ImageIndex.bBishop;
            int bKing = (int)ImageIndex.bKing;
            int bQueen = (int)ImageIndex.bQueen;

            // Rooks
            Board.Rows[0].Cells[0].Value = images[bRook];
            Board.Rows[0].Cells[7].Value = images[bRook];

            Board.Rows[7].Cells[0].Value = images[bRook + 1];
            Board.Rows[7].Cells[7].Value = images[bRook + 1];

            // Knights
            Board.Rows[0].Cells[1].Value = images[bKnight];
            Board.Rows[0].Cells[6].Value = images[bKnight];

            Board.Rows[7].Cells[1].Value = images[bKnight + 1];
            Board.Rows[7].Cells[6].Value = images[bKnight + 1];

            // Bishops
            Board.Rows[0].Cells[2].Value = images[bBishop];
            Board.Rows[0].Cells[5].Value = images[bBishop];

            Board.Rows[7].Cells[2].Value = images[bBishop + 1];
            Board.Rows[7].Cells[5].Value = images[bBishop + 1];

            // King & Queen
            Board.Rows[0].Cells[3].Value = images[bKing];
            Board.Rows[0].Cells[4].Value = images[bQueen];

            Board.Rows[7].Cells[3].Value = images[bKing + 1];
            Board.Rows[7].Cells[4].Value = images[bQueen + 1];
        }

        private void FillSquare(Bitmap bmp, bool isLight)
        {
            using (Graphics gfx = Graphics.FromImage(bmp))
            {
                using (SolidBrush sb = new SolidBrush(isLight ? Color.White : Color.OliveDrab))
                {
                    gfx.FillRectangle(sb, 0, 0, squareUnit, squareUnit);
                }
            }
        }
    }
}
