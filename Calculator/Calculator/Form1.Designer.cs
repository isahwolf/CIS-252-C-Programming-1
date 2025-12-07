namespace Calculator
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
            firstTextBox = new TextBox();
            secondTextBox = new TextBox();
            totalLabel = new Label();
            addButton = new Button();
            subButton = new Button();
            multipleButton = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(49, 66);
            label1.Name = "label1";
            label1.Size = new Size(97, 20);
            label1.TabIndex = 0;
            label1.Text = "First Number:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(327, 66);
            label2.Name = "label2";
            label2.Size = new Size(119, 20);
            label2.TabIndex = 1;
            label2.Text = "Second Number:";
            // 
            // firstTextBox
            // 
            firstTextBox.Location = new Point(49, 122);
            firstTextBox.Name = "firstTextBox";
            firstTextBox.Size = new Size(97, 27);
            firstTextBox.TabIndex = 2;
            firstTextBox.TextChanged += firstTextBox_TextChanged;
            // 
            // secondTextBox
            // 
            secondTextBox.Location = new Point(349, 122);
            secondTextBox.Name = "secondTextBox";
            secondTextBox.Size = new Size(97, 27);
            secondTextBox.TabIndex = 3;
            secondTextBox.TextChanged += secondTextBox_TextChanged;
            // 
            // totalLabel
            // 
            totalLabel.BorderStyle = BorderStyle.Fixed3D;
            totalLabel.FlatStyle = FlatStyle.Flat;
            totalLabel.Location = new Point(135, 266);
            totalLabel.Name = "totalLabel";
            totalLabel.Size = new Size(206, 25);
            totalLabel.TabIndex = 4;
            // 
            // addButton
            // 
            addButton.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            addButton.Location = new Point(207, 34);
            addButton.Name = "addButton";
            addButton.Size = new Size(67, 58);
            addButton.TabIndex = 5;
            addButton.Text = "+";
            addButton.UseVisualStyleBackColor = true;
            addButton.Click += addButton_Click;
            // 
            // subButton
            // 
            subButton.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            subButton.Location = new Point(207, 98);
            subButton.Name = "subButton";
            subButton.Size = new Size(67, 58);
            subButton.TabIndex = 6;
            subButton.Text = "-";
            subButton.UseVisualStyleBackColor = true;
            subButton.Click += subButton_Click;
            // 
            // multipleButton
            // 
            multipleButton.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            multipleButton.Location = new Point(207, 162);
            multipleButton.Name = "multipleButton";
            multipleButton.Size = new Size(67, 58);
            multipleButton.TabIndex = 7;
            multipleButton.Text = "X";
            multipleButton.UseVisualStyleBackColor = true;
            multipleButton.Click += multipleButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(494, 339);
            Controls.Add(multipleButton);
            Controls.Add(subButton);
            Controls.Add(addButton);
            Controls.Add(totalLabel);
            Controls.Add(secondTextBox);
            Controls.Add(firstTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            Text = "Calculator";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox firstTextBox;
        private TextBox secondTextBox;
        private Label totalLabel;
        private Button addButton;
        private Button subButton;
        private Button multipleButton;
    }
}
