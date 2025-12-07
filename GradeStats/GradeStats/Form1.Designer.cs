namespace GradeStats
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
            studentListBox = new ListBox();
            label1 = new Label();
            label2 = new Label();
            studentTextBox = new TextBox();
            scoreTextBox = new TextBox();
            scoreButton = new Button();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            averageLabel = new Label();
            highLabel = new Label();
            lowLabel = new Label();
            startOverButton = new Button();
            SuspendLayout();
            // 
            // studentListBox
            // 
            studentListBox.FormattingEnabled = true;
            studentListBox.Location = new Point(38, 30);
            studentListBox.Name = "studentListBox";
            studentListBox.Size = new Size(194, 344);
            studentListBox.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(238, 30);
            label1.Name = "label1";
            label1.Size = new Size(63, 20);
            label1.TabIndex = 1;
            label1.Text = "Student:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(238, 69);
            label2.Name = "label2";
            label2.Size = new Size(49, 20);
            label2.TabIndex = 2;
            label2.Text = "Score:";
            // 
            // studentTextBox
            // 
            studentTextBox.Location = new Point(307, 27);
            studentTextBox.Name = "studentTextBox";
            studentTextBox.Size = new Size(125, 27);
            studentTextBox.TabIndex = 3;
            // 
            // scoreTextBox
            // 
            scoreTextBox.Location = new Point(307, 66);
            scoreTextBox.Name = "scoreTextBox";
            scoreTextBox.Size = new Size(125, 27);
            scoreTextBox.TabIndex = 4;
            // 
            // scoreButton
            // 
            scoreButton.Location = new Point(249, 112);
            scoreButton.Name = "scoreButton";
            scoreButton.Size = new Size(183, 29);
            scoreButton.TabIndex = 5;
            scoreButton.Text = "Add New Score";
            scoreButton.UseVisualStyleBackColor = true;
            scoreButton.Click += scoreButton_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(257, 210);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 6;
            label3.Text = "Average:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(257, 235);
            label4.Name = "label4";
            label4.Size = new Size(63, 20);
            label4.TabIndex = 7;
            label4.Text = "Highest:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(257, 260);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 8;
            label5.Text = "Lowest:";
            // 
            // averageLabel
            // 
            averageLabel.BorderStyle = BorderStyle.Fixed3D;
            averageLabel.Location = new Point(357, 209);
            averageLabel.Name = "averageLabel";
            averageLabel.Size = new Size(75, 25);
            averageLabel.TabIndex = 9;
            // 
            // highLabel
            // 
            highLabel.BorderStyle = BorderStyle.Fixed3D;
            highLabel.Location = new Point(357, 234);
            highLabel.Name = "highLabel";
            highLabel.Size = new Size(75, 25);
            highLabel.TabIndex = 10;
            // 
            // lowLabel
            // 
            lowLabel.BorderStyle = BorderStyle.Fixed3D;
            lowLabel.Location = new Point(357, 259);
            lowLabel.Name = "lowLabel";
            lowLabel.Size = new Size(75, 25);
            lowLabel.TabIndex = 11;
            // 
            // startOverButton
            // 
            startOverButton.Location = new Point(257, 308);
            startOverButton.Name = "startOverButton";
            startOverButton.Size = new Size(175, 29);
            startOverButton.TabIndex = 12;
            startOverButton.Text = "Start Over";
            startOverButton.UseVisualStyleBackColor = true;
            startOverButton.Click += startOverButton_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(460, 450);
            Controls.Add(startOverButton);
            Controls.Add(lowLabel);
            Controls.Add(highLabel);
            Controls.Add(averageLabel);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(scoreButton);
            Controls.Add(scoreTextBox);
            Controls.Add(studentTextBox);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(studentListBox);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox studentListBox;
        private Label label1;
        private Label label2;
        private TextBox studentTextBox;
        private TextBox scoreTextBox;
        private Button scoreButton;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label averageLabel;
        private Label highLabel;
        private Label lowLabel;
        private Button startOverButton;
    }
}
