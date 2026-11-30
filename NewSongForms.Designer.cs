namespace MusicPlaylist_HND
{
    partial class NewSongForms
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
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtBoxSongDuration = new System.Windows.Forms.TextBox();
            this.lblSongDuration = new System.Windows.Forms.Label();
            this.lblSongName = new System.Windows.Forms.Label();
            this.txtBoxSongName = new System.Windows.Forms.TextBox();
            this.txtBoxSongAuthor = new System.Windows.Forms.TextBox();
            this.lblSongAuthor = new System.Windows.Forms.Label();
            this.btnAddNewSong = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnCancel);
            this.groupBox1.Controls.Add(this.btnAddNewSong);
            this.groupBox1.Controls.Add(this.txtBoxSongDuration);
            this.groupBox1.Controls.Add(this.lblSongDuration);
            this.groupBox1.Controls.Add(this.lblSongName);
            this.groupBox1.Controls.Add(this.txtBoxSongName);
            this.groupBox1.Controls.Add(this.txtBoxSongAuthor);
            this.groupBox1.Controls.Add(this.lblSongAuthor);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(360, 337);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Add a Song";
            // 
            // txtBoxSongDuration
            // 
            this.txtBoxSongDuration.Location = new System.Drawing.Point(12, 172);
            this.txtBoxSongDuration.Name = "txtBoxSongDuration";
            this.txtBoxSongDuration.Size = new System.Drawing.Size(342, 20);
            this.txtBoxSongDuration.TabIndex = 5;
            // 
            // lblSongDuration
            // 
            this.lblSongDuration.AutoSize = true;
            this.lblSongDuration.Location = new System.Drawing.Point(9, 155);
            this.lblSongDuration.Name = "lblSongDuration";
            this.lblSongDuration.Size = new System.Drawing.Size(75, 13);
            this.lblSongDuration.TabIndex = 4;
            this.lblSongDuration.Text = "Song Duration";
            // 
            // lblSongName
            // 
            this.lblSongName.AutoSize = true;
            this.lblSongName.Location = new System.Drawing.Point(9, 90);
            this.lblSongName.Name = "lblSongName";
            this.lblSongName.Size = new System.Drawing.Size(35, 13);
            this.lblSongName.TabIndex = 3;
            this.lblSongName.Text = "Name";
            // 
            // txtBoxSongName
            // 
            this.txtBoxSongName.Location = new System.Drawing.Point(9, 109);
            this.txtBoxSongName.Name = "txtBoxSongName";
            this.txtBoxSongName.Size = new System.Drawing.Size(345, 20);
            this.txtBoxSongName.TabIndex = 2;
            // 
            // txtBoxSongAuthor
            // 
            this.txtBoxSongAuthor.Location = new System.Drawing.Point(9, 48);
            this.txtBoxSongAuthor.Name = "txtBoxSongAuthor";
            this.txtBoxSongAuthor.Size = new System.Drawing.Size(345, 20);
            this.txtBoxSongAuthor.TabIndex = 1;
            // 
            // lblSongAuthor
            // 
            this.lblSongAuthor.AutoSize = true;
            this.lblSongAuthor.Location = new System.Drawing.Point(6, 32);
            this.lblSongAuthor.Name = "lblSongAuthor";
            this.lblSongAuthor.Size = new System.Drawing.Size(38, 13);
            this.lblSongAuthor.TabIndex = 0;
            this.lblSongAuthor.Text = "Author";
            // 
            // btnAddNewSong
            // 
            this.btnAddNewSong.Location = new System.Drawing.Point(12, 263);
            this.btnAddNewSong.Name = "btnAddNewSong";
            this.btnAddNewSong.Size = new System.Drawing.Size(75, 23);
            this.btnAddNewSong.TabIndex = 6;
            this.btnAddNewSong.Text = "Add Song";
            this.btnAddNewSong.UseVisualStyleBackColor = true;
            this.btnAddNewSong.Click += new System.EventHandler(this.btnAddNewSong_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(263, 262);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 7;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // NewSongForms
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 361);
            this.Controls.Add(this.groupBox1);
            this.Name = "NewSongForms";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "NewSongForms";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.TextBox txtBoxSongAuthor;
        private System.Windows.Forms.Label lblSongAuthor;
        private System.Windows.Forms.TextBox txtBoxSongDuration;
        private System.Windows.Forms.Label lblSongDuration;
        private System.Windows.Forms.Label lblSongName;
        private System.Windows.Forms.TextBox txtBoxSongName;
        private System.Windows.Forms.Button btnAddNewSong;
        private System.Windows.Forms.Button btnCancel;
    }
}