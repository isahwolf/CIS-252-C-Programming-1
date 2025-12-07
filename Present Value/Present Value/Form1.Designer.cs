namespace Present_Value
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
            futureTextBox = new TextBox();
            interestTextBox = new TextBox();
            yearTextBox = new TextBox();
            outputLabel = new Label();
            calculateButton = new Button();
            label4 = new Label();
            label5 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(47, 39);
            label1.Name = "label1";
            label1.Size = new Size(93, 20);
            label1.TabIndex = 0;
            label1.Text = "Future Value:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(47, 97);
            label2.Name = "label2";
            label2.Size = new Size(145, 20);
            label2.TabIndex = 1;
            label2.Text = "Annual Interest Rate:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(47, 176);
            label3.Name = "label3";
            label3.Size = new Size(122, 20);
            label3.TabIndex = 2;
            label3.Text = "Number of Years:";
            // 
            // futureTextBox
            // 
            futureTextBox.Location = new Point(263, 36);
            futureTextBox.Name = "futureTextBox";
            futureTextBox.Size = new Size(125, 27);
            futureTextBox.TabIndex = 3;
            // 
            // interestTextBox
            // 
            interestTextBox.Location = new Point(263, 94);
            interestTextBox.Name = "interestTextBox";
            interestTextBox.Size = new Size(125, 27);
            interestTextBox.TabIndex = 4;
            // 
            // yearTextBox
            // 
            yearTextBox.Location = new Point(263, 173);
            yearTextBox.Name = "yearTextBox";
            yearTextBox.Size = new Size(125, 27);
            yearTextBox.TabIndex = 5;
            // 
            // outputLabel
            // 
            outputLabel.BorderStyle = BorderStyle.Fixed3D;
            outputLabel.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 0);
            outputLabel.Location = new Point(47, 289);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(341, 53);
            outputLabel.TabIndex = 6;
            // 
            // calculateButton
            // 
            calculateButton.FlatStyle = FlatStyle.System;
            calculateButton.Location = new Point(172, 232);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(94, 29);
            calculateButton.TabIndex = 7;
            calculateButton.Text = "Calculate";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(47, 117);
            label4.Name = "label4";
            label4.Size = new Size(108, 20);
            label4.TabIndex = 8;
            label4.Text = "(Enter Percent.)";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(47, 137);
            label5.Name = "label5";
            label5.Size = new Size(150, 20);
            label5.TabIndex = 9;
            label5.Text = "(No need to convert.)";
            // 
            // Form1
            // 
            AcceptButton = calculateButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(426, 398);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(calculateButton);
            Controls.Add(outputLabel);
            Controls.Add(yearTextBox);
            Controls.Add(interestTextBox);
            Controls.Add(futureTextBox);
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
        private TextBox futureTextBox;
        private TextBox interestTextBox;
        private TextBox yearTextBox;
        private Label outputLabel;
        private Button calculateButton;
        private Label label4;
        private Label label5;
    }
}
