namespace MusicPlaylist_HND
{
    partial class CombineForm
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
            this.grpBoxChoosePl = new System.Windows.Forms.GroupBox();
            this.lblPlB = new System.Windows.Forms.Label();
            this.lblPlA = new System.Windows.Forms.Label();
            this.cmbBoxPlaylistB = new System.Windows.Forms.ComboBox();
            this.cmbBoxPlaylistA = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.RadioButton();
            this.btnExcept = new System.Windows.Forms.RadioButton();
            this.btnIntersect = new System.Windows.Forms.RadioButton();
            this.btnUnion = new System.Windows.Forms.RadioButton();
            this.btnShowResult = new System.Windows.Forms.Button();
            this.grpBoxCompare = new System.Windows.Forms.GroupBox();
            this.chkBoxEquals = new System.Windows.Forms.CheckBox();
            this.chkBoxOverlaps = new System.Windows.Forms.CheckBox();
            this.chkBoxSubset = new System.Windows.Forms.CheckBox();
            this.grpBoxResult = new System.Windows.Forms.GroupBox();
            this.btnSavePlaylist = new System.Windows.Forms.Button();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTotalLength = new System.Windows.Forms.Label();
            this.lblSongs = new System.Windows.Forms.Label();
            this.lstBoxResult = new System.Windows.Forms.ListView();
            this.Author = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colName = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Duration = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnClose = new System.Windows.Forms.Button();
            this.grpBoxChoosePl.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.grpBoxCompare.SuspendLayout();
            this.grpBoxResult.SuspendLayout();
            this.SuspendLayout();
            // 
            // grpBoxChoosePl
            // 
            this.grpBoxChoosePl.Controls.Add(this.lblPlB);
            this.grpBoxChoosePl.Controls.Add(this.lblPlA);
            this.grpBoxChoosePl.Controls.Add(this.cmbBoxPlaylistB);
            this.grpBoxChoosePl.Controls.Add(this.cmbBoxPlaylistA);
            this.grpBoxChoosePl.Location = new System.Drawing.Point(13, 13);
            this.grpBoxChoosePl.Name = "grpBoxChoosePl";
            this.grpBoxChoosePl.Size = new System.Drawing.Size(234, 74);
            this.grpBoxChoosePl.TabIndex = 0;
            this.grpBoxChoosePl.TabStop = false;
            this.grpBoxChoosePl.Text = "Choose Playlists";
            // 
            // lblPlB
            // 
            this.lblPlB.AutoSize = true;
            this.lblPlB.Location = new System.Drawing.Point(23, 47);
            this.lblPlB.Name = "lblPlB";
            this.lblPlB.Size = new System.Drawing.Size(49, 13);
            this.lblPlB.TabIndex = 3;
            this.lblPlB.Text = "Playlist B";
            // 
            // lblPlA
            // 
            this.lblPlA.AutoSize = true;
            this.lblPlA.Location = new System.Drawing.Point(23, 26);
            this.lblPlA.Name = "lblPlA";
            this.lblPlA.Size = new System.Drawing.Size(49, 13);
            this.lblPlA.TabIndex = 2;
            this.lblPlA.Text = "Playlist A";
            // 
            // cmbBoxPlaylistB
            // 
            this.cmbBoxPlaylistB.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBoxPlaylistB.FormattingEnabled = true;
            this.cmbBoxPlaylistB.Location = new System.Drawing.Point(107, 47);
            this.cmbBoxPlaylistB.Name = "cmbBoxPlaylistB";
            this.cmbBoxPlaylistB.Size = new System.Drawing.Size(121, 21);
            this.cmbBoxPlaylistB.TabIndex = 1;
            // 
            // cmbBoxPlaylistA
            // 
            this.cmbBoxPlaylistA.FormattingEnabled = true;
            this.cmbBoxPlaylistA.Location = new System.Drawing.Point(107, 20);
            this.cmbBoxPlaylistA.Name = "cmbBoxPlaylistA";
            this.cmbBoxPlaylistA.Size = new System.Drawing.Size(121, 21);
            this.cmbBoxPlaylistA.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnClear);
            this.groupBox1.Controls.Add(this.btnExcept);
            this.groupBox1.Controls.Add(this.btnIntersect);
            this.groupBox1.Controls.Add(this.btnUnion);
            this.groupBox1.Location = new System.Drawing.Point(13, 94);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(234, 119);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Operation";
            // 
            // btnClear
            // 
            this.btnClear.AutoSize = true;
            this.btnClear.Location = new System.Drawing.Point(7, 92);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(115, 17);
            this.btnClear.TabIndex = 3;
            this.btnClear.Text = "Clear (clear playlist)";
            this.btnClear.UseVisualStyleBackColor = true;
            // 
            // btnExcept
            // 
            this.btnExcept.AutoSize = true;
            this.btnExcept.Location = new System.Drawing.Point(7, 68);
            this.btnExcept.Name = "btnExcept";
            this.btnExcept.Size = new System.Drawing.Size(142, 17);
            this.btnExcept.TabIndex = 2;
            this.btnExcept.Text = "Except (in A but not in B)";
            this.btnExcept.UseVisualStyleBackColor = true;
            // 
            // btnIntersect
            // 
            this.btnIntersect.AutoSize = true;
            this.btnIntersect.Location = new System.Drawing.Point(7, 44);
            this.btnIntersect.Name = "btnIntersect";
            this.btnIntersect.Size = new System.Drawing.Size(138, 17);
            this.btnIntersect.TabIndex = 1;
            this.btnIntersect.Text = "Intersect (songs in both)";
            this.btnIntersect.UseVisualStyleBackColor = true;
            // 
            // btnUnion
            // 
            this.btnUnion.AutoSize = true;
            this.btnUnion.Location = new System.Drawing.Point(7, 20);
            this.btnUnion.Name = "btnUnion";
            this.btnUnion.Size = new System.Drawing.Size(156, 17);
            this.btnUnion.TabIndex = 0;
            this.btnUnion.Text = "Union ( all songs from both )";
            this.btnUnion.UseVisualStyleBackColor = true;
            // 
            // btnShowResult
            // 
            this.btnShowResult.Location = new System.Drawing.Point(13, 220);
            this.btnShowResult.Name = "btnShowResult";
            this.btnShowResult.Size = new System.Drawing.Size(234, 23);
            this.btnShowResult.TabIndex = 2;
            this.btnShowResult.Text = "Show Result";
            this.btnShowResult.UseVisualStyleBackColor = true;
            this.btnShowResult.Click += new System.EventHandler(this.btnShowResult_Click);
            // 
            // grpBoxCompare
            // 
            this.grpBoxCompare.Controls.Add(this.chkBoxEquals);
            this.grpBoxCompare.Controls.Add(this.chkBoxOverlaps);
            this.grpBoxCompare.Controls.Add(this.chkBoxSubset);
            this.grpBoxCompare.Location = new System.Drawing.Point(13, 250);
            this.grpBoxCompare.Name = "grpBoxCompare";
            this.grpBoxCompare.Size = new System.Drawing.Size(228, 140);
            this.grpBoxCompare.TabIndex = 3;
            this.grpBoxCompare.TabStop = false;
            this.grpBoxCompare.Text = "Compare";
            // 
            // chkBoxEquals
            // 
            this.chkBoxEquals.AutoCheck = false;
            this.chkBoxEquals.AutoSize = true;
            this.chkBoxEquals.Location = new System.Drawing.Point(7, 101);
            this.chkBoxEquals.Name = "chkBoxEquals";
            this.chkBoxEquals.Size = new System.Drawing.Size(77, 17);
            this.chkBoxEquals.TabIndex = 2;
            this.chkBoxEquals.Text = "A equals B";
            this.chkBoxEquals.UseVisualStyleBackColor = true;
            // 
            // chkBoxOverlaps
            // 
            this.chkBoxOverlaps.AutoCheck = false;
            this.chkBoxOverlaps.AutoSize = true;
            this.chkBoxOverlaps.Location = new System.Drawing.Point(7, 66);
            this.chkBoxOverlaps.Name = "chkBoxOverlaps";
            this.chkBoxOverlaps.Size = new System.Drawing.Size(86, 17);
            this.chkBoxOverlaps.TabIndex = 1;
            this.chkBoxOverlaps.Text = "A overlaps B";
            this.chkBoxOverlaps.UseVisualStyleBackColor = true;
            // 
            // chkBoxSubset
            // 
            this.chkBoxSubset.AutoCheck = false;
            this.chkBoxSubset.AutoSize = true;
            this.chkBoxSubset.Location = new System.Drawing.Point(6, 33);
            this.chkBoxSubset.Name = "chkBoxSubset";
            this.chkBoxSubset.Size = new System.Drawing.Size(99, 17);
            this.chkBoxSubset.TabIndex = 0;
            this.chkBoxSubset.Text = "A is subset of B";
            this.chkBoxSubset.UseVisualStyleBackColor = true;
            // 
            // grpBoxResult
            // 
            this.grpBoxResult.Controls.Add(this.btnSavePlaylist);
            this.grpBoxResult.Controls.Add(this.textBox1);
            this.grpBoxResult.Controls.Add(this.label1);
            this.grpBoxResult.Controls.Add(this.lblTotalLength);
            this.grpBoxResult.Controls.Add(this.lblSongs);
            this.grpBoxResult.Controls.Add(this.lstBoxResult);
            this.grpBoxResult.Location = new System.Drawing.Point(253, 22);
            this.grpBoxResult.Name = "grpBoxResult";
            this.grpBoxResult.Size = new System.Drawing.Size(300, 368);
            this.grpBoxResult.TabIndex = 4;
            this.grpBoxResult.TabStop = false;
            this.grpBoxResult.Text = "Result";
            // 
            // btnSavePlaylist
            // 
            this.btnSavePlaylist.Location = new System.Drawing.Point(13, 317);
            this.btnSavePlaylist.Name = "btnSavePlaylist";
            this.btnSavePlaylist.Size = new System.Drawing.Size(281, 23);
            this.btnSavePlaylist.TabIndex = 5;
            this.btnSavePlaylist.Text = "Save as Playlist";
            this.btnSavePlaylist.UseVisualStyleBackColor = true;
            this.btnSavePlaylist.Click += new System.EventHandler(this.btnSavePlaylist_Click);
            // 
            // textBox1
            // 
            this.textBox1.Location = new System.Drawing.Point(10, 278);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(284, 20);
            this.textBox1.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(10, 261);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(131, 13);
            this.label1.TabIndex = 3;
            this.label1.Text = "Save result as new playlist";
            // 
            // lblTotalLength
            // 
            this.lblTotalLength.AutoSize = true;
            this.lblTotalLength.Location = new System.Drawing.Point(124, 227);
            this.lblTotalLength.Name = "lblTotalLength";
            this.lblTotalLength.Size = new System.Drawing.Size(67, 13);
            this.lblTotalLength.TabIndex = 2;
            this.lblTotalLength.Text = "Total Length";
            // 
            // lblSongs
            // 
            this.lblSongs.AutoSize = true;
            this.lblSongs.Location = new System.Drawing.Point(7, 228);
            this.lblSongs.Name = "lblSongs";
            this.lblSongs.Size = new System.Drawing.Size(37, 13);
            this.lblSongs.TabIndex = 1;
            this.lblSongs.Text = "Songs";
            // 
            // lstBoxResult
            // 
            this.lstBoxResult.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Author,
            this.colName,
            this.Duration});
            this.lstBoxResult.HideSelection = false;
            this.lstBoxResult.Location = new System.Drawing.Point(7, 20);
            this.lstBoxResult.Name = "lstBoxResult";
            this.lstBoxResult.Size = new System.Drawing.Size(287, 201);
            this.lstBoxResult.TabIndex = 0;
            this.lstBoxResult.UseCompatibleStateImageBehavior = false;
            this.lstBoxResult.View = System.Windows.Forms.View.Details;
            // 
            // Author
            // 
            this.Author.Text = "Author";
            this.Author.Width = 80;
            // 
            // colName
            // 
            this.colName.Text = "Name";
            this.colName.Width = 150;
            // 
            // Duration
            // 
            this.Duration.Text = "Duration";
            // 
            // btnClose
            // 
            this.btnClose.Location = new System.Drawing.Point(478, 415);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(75, 23);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = true;
            // 
            // CombineForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(565, 450);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.grpBoxResult);
            this.Controls.Add(this.grpBoxCompare);
            this.Controls.Add(this.btnShowResult);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpBoxChoosePl);
            this.Name = "CombineForm";
            this.Text = "CombineForm";
            this.Load += new System.EventHandler(this.CombineForm_Load);
            this.grpBoxChoosePl.ResumeLayout(false);
            this.grpBoxChoosePl.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.grpBoxCompare.ResumeLayout(false);
            this.grpBoxCompare.PerformLayout();
            this.grpBoxResult.ResumeLayout(false);
            this.grpBoxResult.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox grpBoxChoosePl;
        private System.Windows.Forms.Label lblPlB;
        private System.Windows.Forms.Label lblPlA;
        private System.Windows.Forms.ComboBox cmbBoxPlaylistB;
        private System.Windows.Forms.ComboBox cmbBoxPlaylistA;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton btnClear;
        private System.Windows.Forms.RadioButton btnExcept;
        private System.Windows.Forms.RadioButton btnIntersect;
        private System.Windows.Forms.RadioButton btnUnion;
        private System.Windows.Forms.Button btnShowResult;
        private System.Windows.Forms.GroupBox grpBoxCompare;
        private System.Windows.Forms.CheckBox chkBoxEquals;
        private System.Windows.Forms.CheckBox chkBoxOverlaps;
        private System.Windows.Forms.CheckBox chkBoxSubset;
        private System.Windows.Forms.GroupBox grpBoxResult;
        private System.Windows.Forms.ListView lstBoxResult;
        private System.Windows.Forms.ColumnHeader Author;
        private System.Windows.Forms.ColumnHeader colName;
        private System.Windows.Forms.ColumnHeader Duration;
        private System.Windows.Forms.Button btnSavePlaylist;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblTotalLength;
        private System.Windows.Forms.Label lblSongs;
        private System.Windows.Forms.Button btnClose;
    }
}
