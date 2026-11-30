namespace MusicPlaylist_HND
{
    partial class NewPlaylistForm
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
            this.lblChooseName = new System.Windows.Forms.Label();
            this.txtBoxPlaylistName = new System.Windows.Forms.TextBox();
            this.lblPremium = new System.Windows.Forms.Label();
            this.chkBoxPremium = new System.Windows.Forms.CheckBox();
            this.btnCreate = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // lblChooseName
            // 
            this.lblChooseName.AutoSize = true;
            this.lblChooseName.Location = new System.Drawing.Point(40, 41);
            this.lblChooseName.Name = "lblChooseName";
            this.lblChooseName.Size = new System.Drawing.Size(74, 13);
            this.lblChooseName.TabIndex = 0;
            this.lblChooseName.Text = "Choose Name";
            // 
            // txtBoxPlaylistName
            // 
            this.txtBoxPlaylistName.Location = new System.Drawing.Point(43, 75);
            this.txtBoxPlaylistName.Name = "txtBoxPlaylistName";
            this.txtBoxPlaylistName.Size = new System.Drawing.Size(207, 20);
            this.txtBoxPlaylistName.TabIndex = 1;
            // 
            // lblPremium
            // 
            this.lblPremium.AutoSize = true;
            this.lblPremium.Location = new System.Drawing.Point(265, 41);
            this.lblPremium.Name = "lblPremium";
            this.lblPremium.Size = new System.Drawing.Size(47, 13);
            this.lblPremium.TabIndex = 2;
            this.lblPremium.Text = "Premium";
            // 
            // chkBoxPremium
            // 
            this.chkBoxPremium.AutoSize = true;
            this.chkBoxPremium.Location = new System.Drawing.Point(268, 77);
            this.chkBoxPremium.Name = "chkBoxPremium";
            this.chkBoxPremium.Size = new System.Drawing.Size(15, 14);
            this.chkBoxPremium.TabIndex = 3;
            this.chkBoxPremium.UseVisualStyleBackColor = true;
            // 
            // btnCreate
            // 
            this.btnCreate.Location = new System.Drawing.Point(43, 126);
            this.btnCreate.Name = "btnCreate";
            this.btnCreate.Size = new System.Drawing.Size(75, 23);
            this.btnCreate.TabIndex = 4;
            this.btnCreate.Text = "Create";
            this.btnCreate.UseVisualStyleBackColor = true;
            this.btnCreate.Click += new System.EventHandler(this.btnCreate_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Location = new System.Drawing.Point(273, 126);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(75, 23);
            this.btnCancel.TabIndex = 5;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // NewPlaylistForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(384, 161);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnCreate);
            this.Controls.Add(this.chkBoxPremium);
            this.Controls.Add(this.lblPremium);
            this.Controls.Add(this.txtBoxPlaylistName);
            this.Controls.Add(this.lblChooseName);
            this.Name = "NewPlaylistForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "New Playlist";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblChooseName;
        private System.Windows.Forms.TextBox txtBoxPlaylistName;
        private System.Windows.Forms.Label lblPremium;
        private System.Windows.Forms.CheckBox chkBoxPremium;
        private System.Windows.Forms.Button btnCreate;
        private System.Windows.Forms.Button btnCancel;
    }
}