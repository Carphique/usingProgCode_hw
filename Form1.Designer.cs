namespace usingProgCode_hw
{
    partial class Form1 : Form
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
            buttonTask1 = new Button();
            buttonTask2 = new Button();
            buttonTask3 = new Button();
            SuspendLayout();
            // 
            // buttonTask1
            // 
            buttonTask1.Location = new Point(12, 12);
            buttonTask1.Name = "buttonTask1";
            buttonTask1.Size = new Size(403, 40);
            buttonTask1.TabIndex = 0;
            buttonTask1.Text = "Завдання 1 - MessageBox";
            buttonTask1.UseVisualStyleBackColor = true;
            buttonTask1.Click += buttonTask1_Click;
            // 
            // buttonTask2
            // 
            buttonTask2.Location = new Point(12, 58);
            buttonTask2.Name = "buttonTask2";
            buttonTask2.Size = new Size(403, 40);
            buttonTask2.TabIndex = 1;
            buttonTask2.Text = "Завдання 2 - FindWindow / SendMessage";
            buttonTask2.UseVisualStyleBackColor = true;
            buttonTask2.Click += buttonTask2_Click;
            // 
            // buttonTask3
            // 
            buttonTask3.Location = new Point(12, 104);
            buttonTask3.Name = "buttonTask3";
            buttonTask3.Size = new Size(403, 40);
            buttonTask3.TabIndex = 2;
            buttonTask3.Text = "Завдання 3 - Beep / MessageBeep";
            buttonTask3.UseVisualStyleBackColor = true;
            buttonTask3.Click += buttonTask3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(435, 158);
            Controls.Add(buttonTask3);
            Controls.Add(buttonTask2);
            Controls.Add(buttonTask1);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
        }

        #endregion

        private Button buttonTask1;
        private Button buttonTask2;
        private Button buttonTask3;
    }
}
