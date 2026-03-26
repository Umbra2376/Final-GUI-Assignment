namespace Final_GUI_Assignment
{
    partial class HighLow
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(HighLow));
            this.lblRules = new System.Windows.Forms.Label();
            this.upDownBet = new System.Windows.Forms.NumericUpDown();
            this.lblBet = new System.Windows.Forms.Label();
            this.btnBet = new System.Windows.Forms.Button();
            this.btnChoice = new System.Windows.Forms.Button();
            this.lblGuess = new System.Windows.Forms.Label();
            this.boxGuess = new System.Windows.Forms.ComboBox();
            this.lblValue = new System.Windows.Forms.Label();
            this.tmr = new System.Windows.Forms.Timer(this.components);
            this.btnStart = new System.Windows.Forms.Button();
            this.btnResult = new System.Windows.Forms.Button();
            this.imgDie2 = new System.Windows.Forms.PictureBox();
            this.imgDie1 = new System.Windows.Forms.PictureBox();
            this.imgTable = new System.Windows.Forms.PictureBox();
            this.btnQuit = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.upDownBet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgDie2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgDie1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgTable)).BeginInit();
            this.SuspendLayout();
            // 
            // lblRules
            // 
            this.lblRules.BackColor = System.Drawing.Color.ForestGreen;
            this.lblRules.Font = new System.Drawing.Font("Poor Richard", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRules.Location = new System.Drawing.Point(391, 0);
            this.lblRules.Name = "lblRules";
            this.lblRules.Size = new System.Drawing.Size(339, 85);
            this.lblRules.TabIndex = 1;
            this.lblRules.Text = resources.GetString("lblRules.Text");
            // 
            // upDownBet
            // 
            this.upDownBet.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.upDownBet.Location = new System.Drawing.Point(632, 174);
            this.upDownBet.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.upDownBet.Name = "upDownBet";
            this.upDownBet.Size = new System.Drawing.Size(110, 31);
            this.upDownBet.TabIndex = 4;
            this.upDownBet.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.upDownBet.Visible = false;
            // 
            // lblBet
            // 
            this.lblBet.Font = new System.Drawing.Font("Segoe Script", 21.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBet.Location = new System.Drawing.Point(544, 176);
            this.lblBet.Name = "lblBet";
            this.lblBet.Size = new System.Drawing.Size(73, 40);
            this.lblBet.TabIndex = 5;
            this.lblBet.Text = "Bet";
            this.lblBet.Visible = false;
            // 
            // btnBet
            // 
            this.btnBet.Font = new System.Drawing.Font("Segoe Script", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBet.Location = new System.Drawing.Point(623, 210);
            this.btnBet.Name = "btnBet";
            this.btnBet.Size = new System.Drawing.Size(130, 56);
            this.btnBet.TabIndex = 6;
            this.btnBet.Text = "Confirm";
            this.btnBet.UseVisualStyleBackColor = true;
            this.btnBet.Visible = false;
            this.btnBet.Click += new System.EventHandler(this.btnBet_Click);
            // 
            // btnChoice
            // 
            this.btnChoice.Font = new System.Drawing.Font("Segoe Script", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnChoice.Location = new System.Drawing.Point(316, 216);
            this.btnChoice.Name = "btnChoice";
            this.btnChoice.Size = new System.Drawing.Size(130, 56);
            this.btnChoice.TabIndex = 8;
            this.btnChoice.Text = "Confirm";
            this.btnChoice.UseVisualStyleBackColor = true;
            this.btnChoice.Visible = false;
            this.btnChoice.Click += new System.EventHandler(this.btnChoice_Click);
            // 
            // lblGuess
            // 
            this.lblGuess.Font = new System.Drawing.Font("Segoe Script", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblGuess.Location = new System.Drawing.Point(275, 174);
            this.lblGuess.Name = "lblGuess";
            this.lblGuess.Size = new System.Drawing.Size(102, 37);
            this.lblGuess.TabIndex = 9;
            this.lblGuess.Text = "Guess";
            this.lblGuess.Visible = false;
            // 
            // boxGuess
            // 
            this.boxGuess.Font = new System.Drawing.Font("Monotype Corsiva", 15.75F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.boxGuess.FormattingEnabled = true;
            this.boxGuess.Items.AddRange(new object[] {
            "High",
            "7",
            "Low"});
            this.boxGuess.Location = new System.Drawing.Point(396, 177);
            this.boxGuess.Name = "boxGuess";
            this.boxGuess.Size = new System.Drawing.Size(105, 33);
            this.boxGuess.TabIndex = 10;
            this.boxGuess.Visible = false;
            // 
            // lblValue
            // 
            this.lblValue.Font = new System.Drawing.Font("Monotype Corsiva", 24F, System.Drawing.FontStyle.Italic, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblValue.Location = new System.Drawing.Point(309, 104);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(353, 46);
            this.lblValue.TabIndex = 11;
            this.lblValue.Text = "Bank: ";
            this.lblValue.Visible = false;
            // 
            // tmr
            // 
            this.tmr.Interval = 500;
            this.tmr.Tick += new System.EventHandler(this.tmr_Tick);
            // 
            // btnStart
            // 
            this.btnStart.BackColor = System.Drawing.Color.ForestGreen;
            this.btnStart.Font = new System.Drawing.Font("Segoe Script", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStart.Location = new System.Drawing.Point(396, 199);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(142, 83);
            this.btnStart.TabIndex = 12;
            this.btnStart.Text = "Begin!";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.btnStart_Click);
            // 
            // btnResult
            // 
            this.btnResult.BackColor = System.Drawing.Color.Chartreuse;
            this.btnResult.Font = new System.Drawing.Font("Segoe Script", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnResult.Location = new System.Drawing.Point(219, 1);
            this.btnResult.Name = "btnResult";
            this.btnResult.Size = new System.Drawing.Size(434, 289);
            this.btnResult.TabIndex = 13;
            this.btnResult.Text = "You Win!!!! Click to play again";
            this.btnResult.UseVisualStyleBackColor = false;
            this.btnResult.Visible = false;
            this.btnResult.Click += new System.EventHandler(this.btnResult_Click);
            // 
            // imgDie2
            // 
            this.imgDie2.BackColor = System.Drawing.Color.Transparent;
            this.imgDie2.BackgroundImage = global::Final_GUI_Assignment.Properties.Resources.DieBackground;
            this.imgDie2.Image = global::Final_GUI_Assignment.Properties.Resources.Roll;
            this.imgDie2.Location = new System.Drawing.Point(552, 296);
            this.imgDie2.Name = "imgDie2";
            this.imgDie2.Size = new System.Drawing.Size(148, 142);
            this.imgDie2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgDie2.TabIndex = 3;
            this.imgDie2.TabStop = false;
            this.imgDie2.Visible = false;
            // 
            // imgDie1
            // 
            this.imgDie1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.imgDie1.BackColor = System.Drawing.Color.Transparent;
            this.imgDie1.BackgroundImage = global::Final_GUI_Assignment.Properties.Resources.DieBackground;
            this.imgDie1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.imgDie1.Image = global::Final_GUI_Assignment.Properties.Resources.Roll;
            this.imgDie1.Location = new System.Drawing.Point(246, 296);
            this.imgDie1.Name = "imgDie1";
            this.imgDie1.Size = new System.Drawing.Size(145, 142);
            this.imgDie1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgDie1.TabIndex = 2;
            this.imgDie1.TabStop = false;
            this.imgDie1.Visible = false;
            // 
            // imgTable
            // 
            this.imgTable.Image = global::Final_GUI_Assignment.Properties.Resources.PokerTable;
            this.imgTable.Location = new System.Drawing.Point(0, 0);
            this.imgTable.Name = "imgTable";
            this.imgTable.Size = new System.Drawing.Size(802, 452);
            this.imgTable.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.imgTable.TabIndex = 0;
            this.imgTable.TabStop = false;
            // 
            // btnQuit
            // 
            this.btnQuit.BackColor = System.Drawing.Color.Red;
            this.btnQuit.Location = new System.Drawing.Point(736, 1);
            this.btnQuit.Name = "btnQuit";
            this.btnQuit.Size = new System.Drawing.Size(66, 21);
            this.btnQuit.TabIndex = 14;
            this.btnQuit.Text = "Quit";
            this.btnQuit.UseVisualStyleBackColor = false;
            this.btnQuit.Click += new System.EventHandler(this.btnQuit_Click);
            // 
            // HighLow
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnQuit);
            this.Controls.Add(this.btnResult);
            this.Controls.Add(this.btnStart);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.boxGuess);
            this.Controls.Add(this.lblGuess);
            this.Controls.Add(this.btnChoice);
            this.Controls.Add(this.btnBet);
            this.Controls.Add(this.lblBet);
            this.Controls.Add(this.upDownBet);
            this.Controls.Add(this.imgDie2);
            this.Controls.Add(this.imgDie1);
            this.Controls.Add(this.lblRules);
            this.Controls.Add(this.imgTable);
            this.Name = "HighLow";
            this.Text = "High/Low";
            this.Load += new System.EventHandler(this.HighLow_Load);
            ((System.ComponentModel.ISupportInitialize)(this.upDownBet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgDie2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgDie1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.imgTable)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox imgTable;
        private System.Windows.Forms.Label lblRules;
        private System.Windows.Forms.PictureBox imgDie1;
        private System.Windows.Forms.PictureBox imgDie2;
        private System.Windows.Forms.NumericUpDown upDownBet;
        private System.Windows.Forms.Label lblBet;
        private System.Windows.Forms.Button btnBet;
        private System.Windows.Forms.Button btnChoice;
        private System.Windows.Forms.Label lblGuess;
        private System.Windows.Forms.ComboBox boxGuess;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.Timer tmr;
        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Button btnResult;
        private System.Windows.Forms.Button btnQuit;
    }
}

