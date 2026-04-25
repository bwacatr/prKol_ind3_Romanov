
namespace prKol_ind3_Romanov_2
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
            this.array1_textbox = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.selectElement_btn = new System.Windows.Forms.Button();
            this.num_textbox = new System.Windows.Forms.TextBox();
            this.selectArrayElement_btn = new System.Windows.Forms.Button();
            this.multiply_btn = new System.Windows.Forms.Button();
            this.array2_textbox = new System.Windows.Forms.TextBox();
            this.fold_btn = new System.Windows.Forms.Button();
            this.subtract_btn = new System.Windows.Forms.Button();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            this.SuspendLayout();
            // 
            // array1_textbox
            // 
            this.array1_textbox.Location = new System.Drawing.Point(90, 68);
            this.array1_textbox.Name = "array1_textbox";
            this.array1_textbox.PlaceholderText = "Введите цифры в массив(1)";
            this.array1_textbox.Size = new System.Drawing.Size(180, 23);
            this.array1_textbox.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(333, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(38, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "label1";
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Location = new System.Drawing.Point(445, 218);
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(180, 23);
            this.numericUpDown1.TabIndex = 3;
            // 
            // selectElement_btn
            // 
            this.selectElement_btn.Location = new System.Drawing.Point(445, 270);
            this.selectElement_btn.Name = "selectElement_btn";
            this.selectElement_btn.Size = new System.Drawing.Size(75, 71);
            this.selectElement_btn.TabIndex = 4;
            this.selectElement_btn.Text = "Выбрать элемент";
            this.selectElement_btn.UseVisualStyleBackColor = true;
            this.selectElement_btn.Click += new System.EventHandler(this.button1_Click);
            // 
            // num_textbox
            // 
            this.num_textbox.Location = new System.Drawing.Point(90, 218);
            this.num_textbox.Name = "num_textbox";
            this.num_textbox.PlaceholderText = "Введите число";
            this.num_textbox.Size = new System.Drawing.Size(180, 23);
            this.num_textbox.TabIndex = 5;
            this.num_textbox.TextChanged += new System.EventHandler(this.textBox2_TextChanged);
            // 
            // selectArrayElement_btn
            // 
            this.selectArrayElement_btn.Location = new System.Drawing.Point(526, 270);
            this.selectArrayElement_btn.Name = "selectArrayElement_btn";
            this.selectArrayElement_btn.Size = new System.Drawing.Size(99, 71);
            this.selectArrayElement_btn.TabIndex = 7;
            this.selectArrayElement_btn.Text = "Выбрать элемент и вывести массив";
            this.selectArrayElement_btn.UseVisualStyleBackColor = true;
            this.selectArrayElement_btn.Click += new System.EventHandler(this.button3_Click);
            // 
            // multiply_btn
            // 
            this.multiply_btn.Location = new System.Drawing.Point(90, 268);
            this.multiply_btn.Name = "multiply_btn";
            this.multiply_btn.Size = new System.Drawing.Size(180, 42);
            this.multiply_btn.TabIndex = 8;
            this.multiply_btn.Text = "Умножить элементы массива на число";
            this.multiply_btn.UseVisualStyleBackColor = true;
            this.multiply_btn.Click += new System.EventHandler(this.button2_Click);
            // 
            // array2_textbox
            // 
            this.array2_textbox.Location = new System.Drawing.Point(445, 68);
            this.array2_textbox.Name = "array2_textbox";
            this.array2_textbox.PlaceholderText = "Введите цифры в массив(2)";
            this.array2_textbox.Size = new System.Drawing.Size(180, 23);
            this.array2_textbox.TabIndex = 9;
            // 
            // fold_btn
            // 
            this.fold_btn.Location = new System.Drawing.Point(268, 97);
            this.fold_btn.Name = "fold_btn";
            this.fold_btn.Size = new System.Drawing.Size(180, 26);
            this.fold_btn.TabIndex = 10;
            this.fold_btn.Text = "Сложить массивы";
            this.fold_btn.UseVisualStyleBackColor = true;
            this.fold_btn.Click += new System.EventHandler(this.fold_btn_Click);
            // 
            // subtract_btn
            // 
            this.subtract_btn.Location = new System.Drawing.Point(268, 129);
            this.subtract_btn.Name = "subtract_btn";
            this.subtract_btn.Size = new System.Drawing.Size(180, 26);
            this.subtract_btn.TabIndex = 11;
            this.subtract_btn.Text = "Вычесть массивы";
            this.subtract_btn.UseVisualStyleBackColor = true;
            this.subtract_btn.Click += new System.EventHandler(this.subtract_btn_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(510, 252);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(38, 15);
            this.label2.TabIndex = 12;
            this.label2.Text = "label2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.subtract_btn);
            this.Controls.Add(this.fold_btn);
            this.Controls.Add(this.array2_textbox);
            this.Controls.Add(this.multiply_btn);
            this.Controls.Add(this.selectArrayElement_btn);
            this.Controls.Add(this.num_textbox);
            this.Controls.Add(this.selectElement_btn);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.array1_textbox);
            this.Name = "Form1";
            this.Text = "Одномерный массив целых чисел";
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox array1_textbox;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.Button selectElement_btn;
        private System.Windows.Forms.TextBox num_textbox;
        private System.Windows.Forms.Button selectArrayElement_btn;
        private System.Windows.Forms.Button multiply_btn;
        private System.Windows.Forms.TextBox array2_textbox;
        private System.Windows.Forms.Button fold_btn;
        private System.Windows.Forms.Button subtract_btn;
        private System.Windows.Forms.Label label2;
    }
}

