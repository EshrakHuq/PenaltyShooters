namespace EshrakHCulminating_PenaltyShooters
{
    partial class MainMenu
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
            this.lblTitle = new System.Windows.Forms.Label();
            this.pcbTitleDesign1 = new System.Windows.Forms.PictureBox();
            this.pcbTitleDesign2 = new System.Windows.Forms.PictureBox();
            this.btnHowToPlay = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnHighScores = new System.Windows.Forms.Button();
            this.txbName = new System.Windows.Forms.TextBox();
            this.lblNameEnter = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pcbTitleDesign1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbTitleDesign2)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.DarkBlue;
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.SystemColors.Control;
            this.lblTitle.Location = new System.Drawing.Point(110, 30);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(592, 75);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Penalty Shooters";
            // 
            // pcbTitleDesign1
            // 
            this.pcbTitleDesign1.BackColor = System.Drawing.Color.DarkBlue;
            this.pcbTitleDesign1.BackgroundImage = global::EshrakHCulminating_PenaltyShooters.Resource1.soccerball;
            this.pcbTitleDesign1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pcbTitleDesign1.Location = new System.Drawing.Point(473, 56);
            this.pcbTitleDesign1.Name = "pcbTitleDesign1";
            this.pcbTitleDesign1.Size = new System.Drawing.Size(34, 34);
            this.pcbTitleDesign1.TabIndex = 1;
            this.pcbTitleDesign1.TabStop = false;
            // 
            // pcbTitleDesign2
            // 
            this.pcbTitleDesign2.BackColor = System.Drawing.Color.DarkBlue;
            this.pcbTitleDesign2.BackgroundImage = global::EshrakHCulminating_PenaltyShooters.Resource1.soccerball;
            this.pcbTitleDesign2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pcbTitleDesign2.Location = new System.Drawing.Point(511, 56);
            this.pcbTitleDesign2.Name = "pcbTitleDesign2";
            this.pcbTitleDesign2.Size = new System.Drawing.Size(34, 34);
            this.pcbTitleDesign2.TabIndex = 2;
            this.pcbTitleDesign2.TabStop = false;
            // 
            // btnHowToPlay
            // 
            this.btnHowToPlay.BackgroundImage = global::EshrakHCulminating_PenaltyShooters.Resource1.uclbg;
            this.btnHowToPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHowToPlay.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHowToPlay.ForeColor = System.Drawing.Color.White;
            this.btnHowToPlay.Location = new System.Drawing.Point(25, 280);
            this.btnHowToPlay.Name = "btnHowToPlay";
            this.btnHowToPlay.Size = new System.Drawing.Size(229, 89);
            this.btnHowToPlay.TabIndex = 3;
            this.btnHowToPlay.Text = "How to Play";
            this.btnHowToPlay.UseVisualStyleBackColor = true;
            this.btnHowToPlay.Click += new System.EventHandler(this.btnHowToPlay_Click);
            // 
            // btnPlay
            // 
            this.btnPlay.BackgroundImage = global::EshrakHCulminating_PenaltyShooters.Resource1.uclbg;
            this.btnPlay.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnPlay.Font = new System.Drawing.Font("Consolas", 48F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPlay.ForeColor = System.Drawing.Color.White;
            this.btnPlay.Location = new System.Drawing.Point(287, 280);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(229, 89);
            this.btnPlay.TabIndex = 4;
            this.btnPlay.Text = "Play";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            // 
            // btnHighScores
            // 
            this.btnHighScores.BackgroundImage = global::EshrakHCulminating_PenaltyShooters.Resource1.uclbg;
            this.btnHighScores.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.btnHighScores.Font = new System.Drawing.Font("Consolas", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHighScores.ForeColor = System.Drawing.Color.White;
            this.btnHighScores.Location = new System.Drawing.Point(544, 280);
            this.btnHighScores.Name = "btnHighScores";
            this.btnHighScores.Size = new System.Drawing.Size(229, 89);
            this.btnHighScores.TabIndex = 5;
            this.btnHighScores.Text = "High Scores";
            this.btnHighScores.UseVisualStyleBackColor = true;
            this.btnHighScores.Click += new System.EventHandler(this.btnHighScores_Click);
            // 
            // txbName
            // 
            this.txbName.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txbName.Location = new System.Drawing.Point(322, 176);
            this.txbName.Name = "txbName";
            this.txbName.Size = new System.Drawing.Size(162, 29);
            this.txbName.TabIndex = 6;
            // 
            // lblNameEnter
            // 
            this.lblNameEnter.AutoSize = true;
            this.lblNameEnter.BackColor = System.Drawing.Color.Transparent;
            this.lblNameEnter.Font = new System.Drawing.Font("Consolas", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNameEnter.ForeColor = System.Drawing.Color.White;
            this.lblNameEnter.Location = new System.Drawing.Point(212, 145);
            this.lblNameEnter.Name = "lblNameEnter";
            this.lblNameEnter.Size = new System.Drawing.Size(389, 28);
            this.lblNameEnter.TabIndex = 7;
            this.lblNameEnter.Text = "Enter a name then press play!";
            // 
            // MainMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::EshrakHCulminating_PenaltyShooters.Resource1.background;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.lblNameEnter);
            this.Controls.Add(this.txbName);
            this.Controls.Add(this.btnHighScores);
            this.Controls.Add(this.btnPlay);
            this.Controls.Add(this.btnHowToPlay);
            this.Controls.Add(this.pcbTitleDesign2);
            this.Controls.Add(this.pcbTitleDesign1);
            this.Controls.Add(this.lblTitle);
            this.Name = "MainMenu";
            this.Text = "MainMenu";
            ((System.ComponentModel.ISupportInitialize)(this.pcbTitleDesign1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pcbTitleDesign2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.PictureBox pcbTitleDesign1;
        private System.Windows.Forms.PictureBox pcbTitleDesign2;
        private System.Windows.Forms.Button btnHowToPlay;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnHighScores;
        private System.Windows.Forms.TextBox txbName;
        private System.Windows.Forms.Label lblNameEnter;
    }
}