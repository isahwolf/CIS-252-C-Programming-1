
namespace Chocolates
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.chocPictureBox = new System.Windows.Forms.PictureBox();
            this.chocListBox = new System.Windows.Forms.ListBox();
            this.Label1 = new System.Windows.Forms.Label();
            this.enterButton = new System.Windows.Forms.Button();
            this.chocPerBoxTextBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.chocPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // chocPictureBox
            // 
            this.chocPictureBox.Image = ((System.Drawing.Image)(resources.GetObject("chocPictureBox.Image")));
            this.chocPictureBox.Location = new System.Drawing.Point(36, 63);
            this.chocPictureBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chocPictureBox.Name = "chocPictureBox";
            this.chocPictureBox.Size = new System.Drawing.Size(187, 210);
            this.chocPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.chocPictureBox.TabIndex = 12;
            this.chocPictureBox.TabStop = false;
            // 
            // chocListBox
            // 
            this.chocListBox.FormattingEnabled = true;
            this.chocListBox.ItemHeight = 16;
            this.chocListBox.Location = new System.Drawing.Point(228, 63);
            this.chocListBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chocListBox.Name = "chocListBox";
            this.chocListBox.Size = new System.Drawing.Size(172, 212);
            this.chocListBox.TabIndex = 11;
            // 
            // Label1
            // 
            this.Label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Label1.Location = new System.Drawing.Point(20, 25);
            this.Label1.Name = "Label1";
            this.Label1.Size = new System.Drawing.Size(168, 34);
            this.Label1.TabIndex = 10;
            this.Label1.Text = "Box Size (doz/box)";
            this.Label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // enterButton
            // 
            this.enterButton.Location = new System.Drawing.Point(228, 31);
            this.enterButton.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.enterButton.Name = "enterButton";
            this.enterButton.Size = new System.Drawing.Size(171, 27);
            this.enterButton.TabIndex = 9;
            this.enterButton.Text = "Enter";
            this.enterButton.UseVisualStyleBackColor = true;
            this.enterButton.Click += new System.EventHandler(this.enterButton_Click);
            // 
            // chocPerBoxTextBox
            // 
            this.chocPerBoxTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chocPerBoxTextBox.Location = new System.Drawing.Point(195, 28);
            this.chocPerBoxTextBox.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.chocPerBoxTextBox.Name = "chocPerBoxTextBox";
            this.chocPerBoxTextBox.Size = new System.Drawing.Size(27, 26);
            this.chocPerBoxTextBox.TabIndex = 8;
            this.chocPerBoxTextBox.TextChanged += new System.EventHandler(this.chocPerBoxTextBox_TextChanged);
            // 
            // Form1
            // 
            this.AcceptButton = this.enterButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(435, 298);
            this.Controls.Add(this.chocPictureBox);
            this.Controls.Add(this.chocListBox);
            this.Controls.Add(this.Label1);
            this.Controls.Add(this.enterButton);
            this.Controls.Add(this.chocPerBoxTextBox);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Milk Chocolates";
            ((System.ComponentModel.ISupportInitialize)(this.chocPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        internal System.Windows.Forms.PictureBox chocPictureBox;
        internal System.Windows.Forms.ListBox chocListBox;
        internal System.Windows.Forms.Label Label1;
        internal System.Windows.Forms.Button enterButton;
        internal System.Windows.Forms.TextBox chocPerBoxTextBox;
    }
}

