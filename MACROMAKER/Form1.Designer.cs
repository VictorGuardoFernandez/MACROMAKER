namespace MACROMAKER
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
            button4 = new Button();
            lblStatus = new Label();
            SuspendLayout();
            // 
            // button4
            // 
            button4.Location = new Point(12, 53);
            button4.Name = "button4";
            button4.Size = new Size(234, 94);
            button4.TabIndex = 3;
            button4.Text = "Ibai MAMAÑEMA";
            button4.UseVisualStyleBackColor = true;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(12, 177);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(49, 15);
            lblStatus.TabIndex = 4;
            lblStatus.Text = "ESTADO";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(257, 238);
            Controls.Add(lblStatus);
            Controls.Add(button4);
            Name = "Form1";
            Text = "MACROMAKER";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button4;
        private Label lblStatus;
    }
}
