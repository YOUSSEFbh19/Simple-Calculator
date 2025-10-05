namespace SimpleCalculator
{
    partial class Main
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
            this.digit3Btn = new System.Windows.Forms.Button();
            this.digit6Btn = new System.Windows.Forms.Button();
            this.digit9Btn = new System.Windows.Forms.Button();
            this.digit7Btn = new System.Windows.Forms.Button();
            this.digit8Btn = new System.Windows.Forms.Button();
            this.digit0Btn = new System.Windows.Forms.Button();
            this.digit5Btn = new System.Windows.Forms.Button();
            this.digit4Btn = new System.Windows.Forms.Button();
            this.digit1Btn = new System.Windows.Forms.Button();
            this.minusBtn = new System.Windows.Forms.Button();
            this.plusBtn = new System.Windows.Forms.Button();
            this.multiplyBtn = new System.Windows.Forms.Button();
            this.resultBtn = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.ClearBtn = new System.Windows.Forms.Button();
            this.TypingLabel = new System.Windows.Forms.Label();
            this.ResultLabel = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.button6 = new System.Windows.Forms.Button();
            this.backgroundWorker1 = new System.ComponentModel.BackgroundWorker();
            this.SuspendLayout();
            // 
            // digit3Btn
            // 
            this.digit3Btn.BackColor = System.Drawing.Color.Silver;
            this.digit3Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit3Btn.ForeColor = System.Drawing.Color.Black;
            this.digit3Btn.Location = new System.Drawing.Point(138, 319);
            this.digit3Btn.Name = "digit3Btn";
            this.digit3Btn.Size = new System.Drawing.Size(58, 58);
            this.digit3Btn.TabIndex = 4;
            this.digit3Btn.Text = "3";
            this.digit3Btn.UseVisualStyleBackColor = false;
            this.digit3Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // digit6Btn
            // 
            this.digit6Btn.BackColor = System.Drawing.Color.Silver;
            this.digit6Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit6Btn.ForeColor = System.Drawing.Color.Black;
            this.digit6Btn.Location = new System.Drawing.Point(138, 255);
            this.digit6Btn.Name = "digit6Btn";
            this.digit6Btn.Size = new System.Drawing.Size(58, 58);
            this.digit6Btn.TabIndex = 7;
            this.digit6Btn.Text = "6";
            this.digit6Btn.UseVisualStyleBackColor = false;
            this.digit6Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // digit9Btn
            // 
            this.digit9Btn.BackColor = System.Drawing.Color.Silver;
            this.digit9Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit9Btn.ForeColor = System.Drawing.Color.Black;
            this.digit9Btn.Location = new System.Drawing.Point(138, 191);
            this.digit9Btn.Name = "digit9Btn";
            this.digit9Btn.Size = new System.Drawing.Size(58, 58);
            this.digit9Btn.TabIndex = 10;
            this.digit9Btn.Text = "9";
            this.digit9Btn.UseVisualStyleBackColor = false;
            this.digit9Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // digit7Btn
            // 
            this.digit7Btn.BackColor = System.Drawing.Color.Silver;
            this.digit7Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit7Btn.ForeColor = System.Drawing.Color.Black;
            this.digit7Btn.Location = new System.Drawing.Point(10, 191);
            this.digit7Btn.Name = "digit7Btn";
            this.digit7Btn.Size = new System.Drawing.Size(58, 58);
            this.digit7Btn.TabIndex = 8;
            this.digit7Btn.Text = "7";
            this.digit7Btn.UseVisualStyleBackColor = false;
            this.digit7Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // digit8Btn
            // 
            this.digit8Btn.BackColor = System.Drawing.Color.Silver;
            this.digit8Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit8Btn.ForeColor = System.Drawing.Color.Black;
            this.digit8Btn.Location = new System.Drawing.Point(74, 191);
            this.digit8Btn.Name = "digit8Btn";
            this.digit8Btn.Size = new System.Drawing.Size(58, 58);
            this.digit8Btn.TabIndex = 9;
            this.digit8Btn.Text = "8";
            this.digit8Btn.UseVisualStyleBackColor = false;
            this.digit8Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // digit0Btn
            // 
            this.digit0Btn.BackColor = System.Drawing.Color.Silver;
            this.digit0Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit0Btn.ForeColor = System.Drawing.Color.Black;
            this.digit0Btn.Location = new System.Drawing.Point(10, 383);
            this.digit0Btn.Name = "digit0Btn";
            this.digit0Btn.Size = new System.Drawing.Size(122, 58);
            this.digit0Btn.TabIndex = 0;
            this.digit0Btn.Text = "0";
            this.digit0Btn.UseVisualStyleBackColor = false;
            this.digit0Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // digit5Btn
            // 
            this.digit5Btn.BackColor = System.Drawing.Color.Silver;
            this.digit5Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit5Btn.ForeColor = System.Drawing.Color.Black;
            this.digit5Btn.Location = new System.Drawing.Point(74, 255);
            this.digit5Btn.Name = "digit5Btn";
            this.digit5Btn.Size = new System.Drawing.Size(58, 58);
            this.digit5Btn.TabIndex = 6;
            this.digit5Btn.Text = "5";
            this.digit5Btn.UseVisualStyleBackColor = false;
            this.digit5Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // digit4Btn
            // 
            this.digit4Btn.BackColor = System.Drawing.Color.Silver;
            this.digit4Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit4Btn.ForeColor = System.Drawing.Color.Black;
            this.digit4Btn.Location = new System.Drawing.Point(10, 255);
            this.digit4Btn.Name = "digit4Btn";
            this.digit4Btn.Size = new System.Drawing.Size(58, 58);
            this.digit4Btn.TabIndex = 5;
            this.digit4Btn.Text = "4";
            this.digit4Btn.UseVisualStyleBackColor = false;
            this.digit4Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // digit1Btn
            // 
            this.digit1Btn.BackColor = System.Drawing.Color.Silver;
            this.digit1Btn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.digit1Btn.ForeColor = System.Drawing.Color.Black;
            this.digit1Btn.Location = new System.Drawing.Point(10, 319);
            this.digit1Btn.Name = "digit1Btn";
            this.digit1Btn.Size = new System.Drawing.Size(58, 58);
            this.digit1Btn.TabIndex = 2;
            this.digit1Btn.Text = "1";
            this.digit1Btn.UseVisualStyleBackColor = false;
            this.digit1Btn.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // minusBtn
            // 
            this.minusBtn.BackColor = System.Drawing.Color.Silver;
            this.minusBtn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.minusBtn.ForeColor = System.Drawing.Color.Black;
            this.minusBtn.Location = new System.Drawing.Point(266, 255);
            this.minusBtn.Name = "minusBtn";
            this.minusBtn.Size = new System.Drawing.Size(58, 58);
            this.minusBtn.TabIndex = 14;
            this.minusBtn.Text = "-";
            this.minusBtn.UseVisualStyleBackColor = false;
            this.minusBtn.Click += new System.EventHandler(this.operatorBtn_Click);
            // 
            // plusBtn
            // 
            this.plusBtn.BackColor = System.Drawing.Color.Silver;
            this.plusBtn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.plusBtn.ForeColor = System.Drawing.Color.Black;
            this.plusBtn.Location = new System.Drawing.Point(202, 255);
            this.plusBtn.Name = "plusBtn";
            this.plusBtn.Size = new System.Drawing.Size(58, 58);
            this.plusBtn.TabIndex = 13;
            this.plusBtn.Text = "+";
            this.plusBtn.UseVisualStyleBackColor = false;
            this.plusBtn.Click += new System.EventHandler(this.operatorBtn_Click);
            // 
            // multiplyBtn
            // 
            this.multiplyBtn.BackColor = System.Drawing.Color.Silver;
            this.multiplyBtn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.multiplyBtn.ForeColor = System.Drawing.Color.Black;
            this.multiplyBtn.Location = new System.Drawing.Point(394, 255);
            this.multiplyBtn.Name = "multiplyBtn";
            this.multiplyBtn.Size = new System.Drawing.Size(58, 58);
            this.multiplyBtn.TabIndex = 16;
            this.multiplyBtn.Text = "x";
            this.multiplyBtn.UseVisualStyleBackColor = false;
            this.multiplyBtn.Click += new System.EventHandler(this.operatorBtn_Click);
            // 
            // resultBtn
            // 
            this.resultBtn.BackColor = System.Drawing.Color.Silver;
            this.resultBtn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.resultBtn.ForeColor = System.Drawing.Color.Black;
            this.resultBtn.Location = new System.Drawing.Point(202, 383);
            this.resultBtn.Name = "resultBtn";
            this.resultBtn.Size = new System.Drawing.Size(250, 58);
            this.resultBtn.TabIndex = 19;
            this.resultBtn.Text = "=";
            this.resultBtn.UseVisualStyleBackColor = false;
            this.resultBtn.Click += new System.EventHandler(this.resultBtn_Click);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Silver;
            this.button1.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.ForeColor = System.Drawing.Color.Black;
            this.button1.Location = new System.Drawing.Point(330, 319);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(122, 58);
            this.button1.TabIndex = 18;
            this.button1.Text = "Erase";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.deleteBtn_Click);
            // 
            // ClearBtn
            // 
            this.ClearBtn.BackColor = System.Drawing.Color.Silver;
            this.ClearBtn.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ClearBtn.ForeColor = System.Drawing.Color.Black;
            this.ClearBtn.Location = new System.Drawing.Point(202, 319);
            this.ClearBtn.Name = "ClearBtn";
            this.ClearBtn.Size = new System.Drawing.Size(122, 58);
            this.ClearBtn.TabIndex = 17;
            this.ClearBtn.Text = "Clear";
            this.ClearBtn.UseVisualStyleBackColor = false;
            this.ClearBtn.Click += new System.EventHandler(this.clearBtn_Click);
            // 
            // TypingLabel
            // 
            this.TypingLabel.BackColor = System.Drawing.Color.DarkGray;
            this.TypingLabel.Font = new System.Drawing.Font("JetBrains Mono NL", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.TypingLabel.ForeColor = System.Drawing.Color.Black;
            this.TypingLabel.Location = new System.Drawing.Point(12, 9);
            this.TypingLabel.Name = "TypingLabel";
            this.TypingLabel.Size = new System.Drawing.Size(440, 103);
            this.TypingLabel.TabIndex = 19;
            this.TypingLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.TypingLabel.TextChanged += new System.EventHandler(this.TypingLabel_TextChanged);
            // 
            // ResultLabel
            // 
            this.ResultLabel.BackColor = System.Drawing.Color.DarkGray;
            this.ResultLabel.Font = new System.Drawing.Font("JetBrains Mono NL", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ResultLabel.ForeColor = System.Drawing.Color.Black;
            this.ResultLabel.Location = new System.Drawing.Point(10, 134);
            this.ResultLabel.Name = "ResultLabel";
            this.ResultLabel.Size = new System.Drawing.Size(442, 36);
            this.ResultLabel.TabIndex = 20;
            this.ResultLabel.Text = "0";
            this.ResultLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Silver;
            this.button2.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.ForeColor = System.Drawing.Color.Black;
            this.button2.Location = new System.Drawing.Point(330, 255);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(58, 58);
            this.button2.TabIndex = 15;
            this.button2.Text = "/";
            this.button2.UseVisualStyleBackColor = false;
            this.button2.Click += new System.EventHandler(this.operatorBtn_Click);
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Silver;
            this.button3.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button3.ForeColor = System.Drawing.Color.Black;
            this.button3.Location = new System.Drawing.Point(138, 383);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(58, 58);
            this.button3.TabIndex = 1;
            this.button3.Text = ".";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Silver;
            this.button4.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button4.ForeColor = System.Drawing.Color.Black;
            this.button4.Location = new System.Drawing.Point(202, 191);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(122, 58);
            this.button4.TabIndex = 11;
            this.button4.Text = "(";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.Color.Silver;
            this.button5.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.ForeColor = System.Drawing.Color.Black;
            this.button5.Location = new System.Drawing.Point(330, 191);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(122, 58);
            this.button5.TabIndex = 12;
            this.button5.Text = ")";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.Color.Silver;
            this.button6.Font = new System.Drawing.Font("JetBrains Mono NL", 20F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.ForeColor = System.Drawing.Color.Black;
            this.button6.Location = new System.Drawing.Point(74, 319);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(58, 58);
            this.button6.TabIndex = 3;
            this.button6.Text = "2";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.numberBtn_Click);
            // 
            // Form1
            // 
            this.AccessibleDescription = "";
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.ClientSize = new System.Drawing.Size(461, 452);
            this.Controls.Add(this.button6);
            this.Controls.Add(this.TypingLabel);
            this.Controls.Add(this.button5);
            this.Controls.Add(this.plusBtn);
            this.Controls.Add(this.digit3Btn);
            this.Controls.Add(this.minusBtn);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.multiplyBtn);
            this.Controls.Add(this.digit6Btn);
            this.Controls.Add(this.digit1Btn);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.resultBtn);
            this.Controls.Add(this.digit9Btn);
            this.Controls.Add(this.digit4Btn);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.digit7Btn);
            this.Controls.Add(this.digit5Btn);
            this.Controls.Add(this.ResultLabel);
            this.Controls.Add(this.ClearBtn);
            this.Controls.Add(this.digit8Btn);
            this.Controls.Add(this.digit0Btn);
            this.ForeColor = System.Drawing.Color.MediumTurquoise;
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button digit3Btn;
        private System.Windows.Forms.Button digit6Btn;
        private System.Windows.Forms.Button digit9Btn;
        private System.Windows.Forms.Button digit7Btn;
        private System.Windows.Forms.Button digit8Btn;
        private System.Windows.Forms.Button digit0Btn;
        private System.Windows.Forms.Button digit5Btn;
        private System.Windows.Forms.Button digit4Btn;
        private System.Windows.Forms.Button digit1Btn;
        private System.Windows.Forms.Button minusBtn;
        private System.Windows.Forms.Button plusBtn;
        private System.Windows.Forms.Button multiplyBtn;
        private System.Windows.Forms.Button resultBtn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button ClearBtn;
        private System.Windows.Forms.Label TypingLabel;
        private System.Windows.Forms.Label ResultLabel;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.Button button6;
        private System.ComponentModel.BackgroundWorker backgroundWorker1;
    }
}

