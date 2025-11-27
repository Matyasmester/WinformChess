namespace ChessGUI
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.Board = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.Board)).BeginInit();
            this.SuspendLayout();
            // 
            // Board
            // 
            this.Board.AccessibleRole = System.Windows.Forms.AccessibleRole.None;
            this.Board.AllowUserToAddRows = false;
            this.Board.AllowUserToDeleteRows = false;
            this.Board.AllowUserToResizeColumns = false;
            this.Board.AllowUserToResizeRows = false;
            this.Board.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.Board.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.None;
            this.Board.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.Board.ColumnHeadersVisible = false;
            this.Board.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.Board.Location = new System.Drawing.Point(12, 12);
            this.Board.MultiSelect = false;
            this.Board.Name = "Board";
            this.Board.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            this.Board.RowHeadersVisible = false;
            this.Board.RowHeadersWidth = 51;
            this.Board.RowHeadersWidthSizeMode = System.Windows.Forms.DataGridViewRowHeadersWidthSizeMode.DisableResizing;
            this.Board.RowTemplate.Height = 24;
            this.Board.ScrollBars = System.Windows.Forms.ScrollBars.None;
            this.Board.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.Board.Size = new System.Drawing.Size(720, 720);
            this.Board.TabIndex = 0;
            this.Board.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Board_CellContentClick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(1072, 753);
            this.Controls.Add(this.Board);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.Text = "Chess";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.Board)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataGridView Board;
    }
}

