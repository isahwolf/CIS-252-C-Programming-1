namespace Semester_Grade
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
            nameTextBox = new TextBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            firstTextBox = new TextBox();
            secondTextBox = new TextBox();
            thirdTextBox = new TextBox();
            calculateButton = new Button();
            outputLabel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 40);
            label1.Name = "label1";
            label1.Size = new Size(52, 20);
            label1.TabIndex = 0;
            label1.Text = "Name:";
            // 
            // nameTextBox
            // 
            nameTextBox.Location = new Point(106, 37);
            nameTextBox.Name = "nameTextBox";
            nameTextBox.Size = new Size(184, 27);
            nameTextBox.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(60, 95);
            label2.Name = "label2";
            label2.Size = new Size(83, 20);
            label2.TabIndex = 2;
            label2.Text = "First Grade:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(60, 140);
            label3.Name = "label3";
            label3.Size = new Size(105, 20);
            label3.TabIndex = 3;
            label3.Text = "Second Grade:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(60, 189);
            label4.Name = "label4";
            label4.Size = new Size(90, 20);
            label4.TabIndex = 4;
            label4.Text = "Third Grade:";
            // 
            // firstTextBox
            // 
            firstTextBox.Location = new Point(182, 92);
            firstTextBox.Name = "firstTextBox";
            firstTextBox.Size = new Size(50, 27);
            firstTextBox.TabIndex = 5;
            // 
            // secondTextBox
            // 
            secondTextBox.Location = new Point(182, 137);
            secondTextBox.Name = "secondTextBox";
            secondTextBox.Size = new Size(50, 27);
            secondTextBox.TabIndex = 6;
            // 
            // thirdTextBox
            // 
            thirdTextBox.Location = new Point(182, 182);
            thirdTextBox.Name = "thirdTextBox";
            thirdTextBox.Size = new Size(50, 27);
            thirdTextBox.TabIndex = 7;
            // 
            // calculateButton
            // 
            calculateButton.Location = new Point(45, 247);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(245, 29);
            calculateButton.TabIndex = 8;
            calculateButton.Text = "Determine Semester Grade";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // outputLabel
            // 
            outputLabel.BorderStyle = BorderStyle.Fixed3D;
            outputLabel.Location = new Point(60, 304);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(211, 25);
            outputLabel.TabIndex = 9;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(335, 370);
            Controls.Add(outputLabel);
            Controls.Add(calculateButton);
            Controls.Add(thirdTextBox);
            Controls.Add(secondTextBox);
            Controls.Add(firstTextBox);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(nameTextBox);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox nameTextBox;
        private Label label2;
        private Label label3;
        private Label label4;
        private TextBox firstTextBox;
        private TextBox secondTextBox;
        private TextBox thirdTextBox;
        private Button calculateButton;
        private Label outputLabel;
    }
}
