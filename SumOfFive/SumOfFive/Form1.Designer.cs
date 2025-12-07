namespace SumOfFive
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
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            sumButton = new Button();
            outputLabel = new Label();
            SuspendLayout();
            // 
            // textBox1
            // 
            textBox1.Location = new Point(227, 42);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(125, 27);
            textBox1.TabIndex = 0;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(227, 91);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(125, 27);
            textBox2.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(227, 142);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(125, 27);
            textBox3.TabIndex = 2;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(227, 195);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(125, 27);
            textBox4.TabIndex = 3;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(227, 250);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(125, 27);
            textBox5.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(185, 45);
            label1.Name = "label1";
            label1.Size = new Size(26, 20);
            label1.TabIndex = 5;
            label1.Text = "#1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(185, 94);
            label2.Name = "label2";
            label2.Size = new Size(26, 20);
            label2.TabIndex = 6;
            label2.Text = "#2";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(185, 145);
            label3.Name = "label3";
            label3.Size = new Size(26, 20);
            label3.TabIndex = 7;
            label3.Text = "#3";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(185, 198);
            label4.Name = "label4";
            label4.Size = new Size(26, 20);
            label4.TabIndex = 8;
            label4.Text = "#4";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(185, 253);
            label5.Name = "label5";
            label5.Size = new Size(26, 20);
            label5.TabIndex = 9;
            label5.Text = "#5";
            // 
            // sumButton
            // 
            sumButton.Location = new Point(185, 310);
            sumButton.Name = "sumButton";
            sumButton.Size = new Size(167, 29);
            sumButton.TabIndex = 10;
            sumButton.Text = "Find Sum";
            sumButton.UseVisualStyleBackColor = true;
            sumButton.Click += sumButton_Click;
            // 
            // outputLabel
            // 
            outputLabel.BorderStyle = BorderStyle.Fixed3D;
            outputLabel.Location = new Point(112, 373);
            outputLabel.Name = "outputLabel";
            outputLabel.Size = new Size(306, 25);
            outputLabel.TabIndex = 11;
            // 
            // Form1
            // 
            AcceptButton = sumButton;
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(546, 450);
            Controls.Add(outputLabel);
            Controls.Add(sumButton);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox5);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private TextBox textBox4;
        private TextBox textBox5;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Button sumButton;
        private Label outputLabel;
    }
}
