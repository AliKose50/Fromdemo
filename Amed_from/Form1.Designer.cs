namespace Amed_from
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
            btnStream1 = new Button();
            btnStream2 = new Button();
            btnKes = new Button();
            listBox1 = new ListBox();
            btnStop_Click = new Button();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            label1 = new Label();
            label2 = new Label();
            button1 = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnStream1
            // 
            btnStream1.Location = new Point(220, 53);
            btnStream1.Name = "btnStream1";
            btnStream1.Size = new Size(143, 40);
            btnStream1.TabIndex = 0;
            btnStream1.Text = "Başlat";
            btnStream1.UseVisualStyleBackColor = true;
            btnStream1.Click += btnStream1_Click;
            // 
            // btnStream2
            // 
            btnStream2.Location = new Point(220, 190);
            btnStream2.Name = "btnStream2";
            btnStream2.Size = new Size(143, 40);
            btnStream2.TabIndex = 1;
            btnStream2.Text = "İndex_sirala";
            btnStream2.UseVisualStyleBackColor = true;
            btnStream2.Click += btnStream2_Click;
            // 
            // btnKes
            // 
            btnKes.Location = new Point(220, 327);
            btnKes.Name = "btnKes";
            btnKes.Size = new Size(156, 46);
            btnKes.TabIndex = 2;
            btnKes.Text = "Kes";
            btnKes.UseVisualStyleBackColor = true;
            btnKes.Click += btnKes_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(12, 32);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(202, 379);
            listBox1.TabIndex = 5;
            listBox1.SelectedIndexChanged += listBox1_SelectedIndexChanged;
            // 
            // btnStop_Click
            // 
            btnStop_Click.Location = new Point(220, 236);
            btnStop_Click.Name = "btnStop_Click";
            btnStop_Click.Size = new Size(143, 41);
            btnStop_Click.TabIndex = 6;
            btnStop_Click.Text = "Durdur";
            btnStop_Click.UseVisualStyleBackColor = true;
            btnStop_Click.Click += btnStop_Click_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(220, 161);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(143, 23);
            textBox1.TabIndex = 7;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(220, 283);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(143, 23);
            textBox2.TabIndex = 8;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(251, 143);
            label1.Name = "label1";
            label1.Size = new Size(52, 15);
            label1.TabIndex = 9;
            label1.Text = "İndex gir";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(235, 309);
            label2.Name = "label2";
            label2.Size = new Size(108, 15);
            label2.TabIndex = 10;
            label2.Text = "Kesilecek_index gir ";
            label2.Click += label2_Click;
            // 
            // button1
            // 
            button1.Location = new Point(220, 99);
            button1.Name = "button1";
            button1.Size = new Size(143, 41);
            button1.TabIndex = 11;
            button1.Text = "Durdur";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(21, 9);
            label3.Name = "label3";
            label3.Size = new Size(75, 15);
            label3.TabIndex = 12;
            label3.Text = "Son 10 değer";
            label3.Click += label3_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(510, 450);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(textBox2);
            Controls.Add(textBox1);
            Controls.Add(btnStop_Click);
            Controls.Add(listBox1);
            Controls.Add(btnKes);
            Controls.Add(btnStream2);
            Controls.Add(btnStream1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnStream1;
        private Button btnStream2;
        private Button btnKes;
        private ListBox listBox1;
        private Button btnStop_Click;
        private TextBox textBox1;
        private TextBox textBox2;
        private Label label1;
        private Label label2;
        private Button button1;
        private Label label3;
    }
}
