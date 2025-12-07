namespace Calorie_Counter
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
            carbTextBox = new TextBox();
            fatTextBox = new TextBox();
            calculateButton = new Button();
            label3 = new Label();
            outputLabel = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(79, 46);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 0;
            label1.Text = "Carb (g)";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(79, 101);
            label2.Name = "label2";
            label2.Size = new Size(51, 20);
            label2.TabIndex = 1;
            label2.Text = "Fat (g)";
            // 
            // carbTextBox
            // 
            carbTextBox.Location = new Point(197, 43);
            carbTextBox.Name = "carbTextBox";
            carbTextBox.Size = new Size(51, 27);
            carbTextBox.TabIndex = 2;
            carbTextBox.TextChanged += carbTextBox_TextChanged;
            // 
            // fatTextBox
            // 
            fatTextBox.Location = new Point(197, 98);
            fatTextBox.Name = "fatTextBox";
            fatTextBox.Size = new Size(51, 27);
            fatTextBox.TabIndex = 3;
            fatTextBox.TextChanged += fatTextBox_TextChanged;
            // 
            // calculateButton
            // 
            calculateButton.Location = new Point(89, 165);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(137, 29);
            calculateButton.TabIndex = 4;
            calculateButton.Text = "Find Calories";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(89, 239);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 5;
            label3.Text = "Calories";
            // 
            // outputLabel
            // 
            outputLabel.BorderStyle = BorderStyle.Fixed3D;
            outputLabel.Location = new Point(184, 228);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(42, 40);
            outputLabel.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(326, 327);
            Controls.Add(outputLabel);
            Controls.Add(label3);
            Controls.Add(calculateButton);
            Controls.Add(fatTextBox);
            Controls.Add(carbTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Calorie Counter";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox carbTextBox;
        private TextBox fatTextBox;
        private Button calculateButton;
        private Label label3;
        private Label outputLabel;
    }
}
