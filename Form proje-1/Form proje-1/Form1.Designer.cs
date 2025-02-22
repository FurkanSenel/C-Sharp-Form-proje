namespace Form_proje_1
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
            Buton = new Button();
            label1 = new Label();
            label2 = new Label();
            butonn = new Button();
            SuspendLayout();
            // 
            // Buton
            // 
            Buton.Location = new Point(91, 71);
            Buton.Name = "Buton";
            Buton.Size = new Size(137, 54);
            Buton.TabIndex = 0;
            Buton.Text = "buton";
            Buton.UseVisualStyleBackColor = true;
            Buton.Click += button1_Click;
            Buton.MouseHover += button1_MouseHover;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label1.Location = new Point(620, 102);
            label1.Name = "label1";
            label1.Size = new Size(61, 21);
            label1.TabIndex = 1;
            label1.Text = "Düğme";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 162);
            label2.Location = new Point(620, 178);
            label2.Name = "label2";
            label2.Size = new Size(0, 21);
            label2.TabIndex = 2;
            label2.Click += label2_Click;
            // 
            // butonn
            // 
            butonn.Location = new Point(91, 147);
            butonn.Name = "butonn";
            butonn.Size = new Size(137, 52);
            butonn.TabIndex = 3;
            butonn.Text = "buton2";
            butonn.UseVisualStyleBackColor = true;
            butonn.Click += buton2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(butonn);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Buton);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Buton;
        private Label label1;
        private Label label2;
        private Button butonn;
    }
}
