namespace Dictionary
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
            English = new TextBox();
            Монгол = new TextBox();
            Russian = new TextBox();
            haih = new Button();
            nemeh = new Button();
            zasah = new Button();
            ustgah = new Button();
            hadgalah = new Button();
            label2 = new Label();
            linkLabel1 = new LinkLabel();
            label3 = new Label();
            label4 = new Label();
            hoosloh = new Button();
            SuspendLayout();
            // 
            // English
            // 
            English.Location = new Point(127, 59);
            English.Name = "English";
            English.Size = new Size(125, 23);
            English.TabIndex = 0;
            English.TextChanged += Englsih_TextChanged;
            // 
            // Монгол
            // 
            Монгол.Location = new Point(127, 111);
            Монгол.Name = "Монгол";
            Монгол.Size = new Size(125, 23);
            Монгол.TabIndex = 1;
            Монгол.TextChanged += Монгол_TextChanged;
            // 
            // Russian
            // 
            Russian.Location = new Point(127, 152);
            Russian.Name = "Russian";
            Russian.Size = new Size(125, 23);
            Russian.TabIndex = 2;
            Russian.TextChanged += Russian_TextChanged;
            // 
            // haih
            // 
            haih.Location = new Point(127, 209);
            haih.Name = "haih";
            haih.Size = new Size(94, 29);
            haih.TabIndex = 3;
            haih.Text = "Хайх";
            haih.UseVisualStyleBackColor = true;
            haih.Click += haih_Click;
            // 
            // nemeh
            // 
            nemeh.Location = new Point(228, 209);
            nemeh.Name = "nemeh";
            nemeh.Size = new Size(94, 29);
            nemeh.TabIndex = 4;
            nemeh.Text = "Нэмэх";
            nemeh.UseVisualStyleBackColor = true;
            nemeh.Click += nemeh_Click;
            // 
            // zasah
            // 
            zasah.Location = new Point(328, 209);
            zasah.Name = "zasah";
            zasah.Size = new Size(94, 29);
            zasah.TabIndex = 5;
            zasah.Text = "Засах";
            zasah.UseVisualStyleBackColor = true;
            zasah.Click += zasah_Click;
            // 
            // ustgah
            // 
            ustgah.Location = new Point(127, 244);
            ustgah.Name = "ustgah";
            ustgah.Size = new Size(94, 29);
            ustgah.TabIndex = 6;
            ustgah.Text = "Устгах";
            ustgah.UseVisualStyleBackColor = true;
            ustgah.Click += ustgah_Click;
            // 
            // hadgalah
            // 
            hadgalah.Location = new Point(228, 244);
            hadgalah.Name = "hadgalah";
            hadgalah.Size = new Size(94, 29);
            hadgalah.TabIndex = 7;
            hadgalah.Text = "Хадгалах";
            hadgalah.UseVisualStyleBackColor = true;
            hadgalah.Click += hadgalah_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(66, 65);
            label2.Name = "label2";
            label2.Size = new Size(42, 17);
            label2.TabIndex = 9;
            label2.Text = "Англи";
            label2.Click += label2_Click;
            // 
            // linkLabel1
            // 
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(84, 82);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(0, 17);
            linkLabel1.TabIndex = 10;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(66, 111);
            label3.Name = "label3";
            label3.Size = new Size(55, 17);
            label3.TabIndex = 11;
            label3.Text = "Монгол";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(66, 158);
            label4.Name = "label4";
            label4.Size = new Size(40, 17);
            label4.TabIndex = 12;
            label4.Text = "Орос";
            // 
            // hoosloh
            // 
            hoosloh.Location = new Point(328, 244);
            hoosloh.Name = "hoosloh";
            hoosloh.Size = new Size(94, 29);
            hoosloh.TabIndex = 13;
            hoosloh.Text = "Хоослох";
            hoosloh.UseVisualStyleBackColor = true;
            hoosloh.Click += hoosloh_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(hoosloh);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(linkLabel1);
            Controls.Add(label2);
            Controls.Add(hadgalah);
            Controls.Add(ustgah);
            Controls.Add(zasah);
            Controls.Add(nemeh);
            Controls.Add(haih);
            Controls.Add(Russian);
            Controls.Add(Монгол);
            Controls.Add(English);
            Name = "Form1";
            Text = "Form1";
            Click += hadgalah_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox English;
        private TextBox Монгол;
        private TextBox Russian;
        private Button haih;
        private Button nemeh;
        private Button zasah;
        private Button ustgah;
        private Button hadgalah;
        private Label label2;
        private LinkLabel linkLabel1;
        private Label label3;
        private Label label4;
        private Button hoosloh;
    }
}
