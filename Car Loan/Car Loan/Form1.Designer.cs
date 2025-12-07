namespace Car_Loan
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            monthlyLabel = new Label();
            totalInterestLabel = new Label();
            loanTextBox = new TextBox();
            interestTextBox = new TextBox();
            durationTextBox = new TextBox();
            analyzeButton = new Button();
            balanceListBox = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 55);
            label1.Name = "label1";
            label1.Size = new Size(119, 20);
            label1.TabIndex = 0;
            label1.Text = "Amount of Loan:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(68, 104);
            label2.Name = "label2";
            label2.Size = new Size(95, 20);
            label2.TabIndex = 1;
            label2.Text = "Interest Rate:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(68, 124);
            label3.Name = "label3";
            label3.Size = new Size(97, 20);
            label3.TabIndex = 2;
            label3.Text = "(such as 5.25)";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(68, 180);
            label4.Name = "label4";
            label4.Size = new Size(139, 20);
            label4.TabIndex = 3;
            label4.Text = "Duration in months:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(68, 309);
            label5.Name = "label5";
            label5.Size = new Size(126, 20);
            label5.TabIndex = 4;
            label5.Text = "Monthly Payment:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(68, 364);
            label6.Name = "label6";
            label6.Size = new Size(132, 20);
            label6.TabIndex = 5;
            label6.Text = "Total Interest paid:";
            // 
            // monthlyLabel
            // 
            monthlyLabel.BorderStyle = BorderStyle.Fixed3D;
            monthlyLabel.Location = new Point(252, 309);
            monthlyLabel.Name = "monthlyLabel";
            monthlyLabel.Size = new Size(108, 25);
            monthlyLabel.TabIndex = 6;
            // 
            // totalInterestLabel
            // 
            totalInterestLabel.BorderStyle = BorderStyle.Fixed3D;
            totalInterestLabel.Location = new Point(252, 364);
            totalInterestLabel.Name = "totalInterestLabel";
            totalInterestLabel.Size = new Size(108, 25);
            totalInterestLabel.TabIndex = 7;
            // 
            // loanTextBox
            // 
            loanTextBox.Location = new Point(252, 55);
            loanTextBox.Name = "loanTextBox";
            loanTextBox.Size = new Size(108, 27);
            loanTextBox.TabIndex = 8;
            loanTextBox.TextChanged += loanTextBox_TextChanged;
            // 
            // interestTextBox
            // 
            interestTextBox.Location = new Point(252, 104);
            interestTextBox.Name = "interestTextBox";
            interestTextBox.Size = new Size(108, 27);
            interestTextBox.TabIndex = 9;
            interestTextBox.TextChanged += interestTextBox_TextChanged;
            // 
            // durationTextBox
            // 
            durationTextBox.Location = new Point(252, 180);
            durationTextBox.Name = "durationTextBox";
            durationTextBox.Size = new Size(108, 27);
            durationTextBox.TabIndex = 10;
            durationTextBox.TextChanged += durationTextBox_TextChanged;
            // 
            // analyzeButton
            // 
            analyzeButton.FlatStyle = FlatStyle.Popup;
            analyzeButton.Location = new Point(68, 228);
            analyzeButton.Name = "analyzeButton";
            analyzeButton.Size = new Size(292, 49);
            analyzeButton.TabIndex = 11;
            analyzeButton.Text = "Analyze";
            analyzeButton.UseVisualStyleBackColor = true;
            analyzeButton.Click += analyzeButton_Click;
            // 
            // balanceListBox
            // 
            balanceListBox.FormattingEnabled = true;
            balanceListBox.Items.AddRange(new object[] { "Month\t\t\tBalance", "-------\t\t\t---------" });
            balanceListBox.Location = new Point(429, 55);
            balanceListBox.Name = "balanceListBox";
            balanceListBox.Size = new Size(318, 444);
            balanceListBox.TabIndex = 12;
            balanceListBox.SelectedIndexChanged += balanceListBox_SelectedIndexChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 670);
            Controls.Add(balanceListBox);
            Controls.Add(analyzeButton);
            Controls.Add(durationTextBox);
            Controls.Add(interestTextBox);
            Controls.Add(loanTextBox);
            Controls.Add(totalInterestLabel);
            Controls.Add(monthlyLabel);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label monthlyLabel;
        private Label totalInterestLabel;
        private TextBox loanTextBox;
        private TextBox interestTextBox;
        private TextBox durationTextBox;
        private Button analyzeButton;
        private ListBox balanceListBox;
    }
}
