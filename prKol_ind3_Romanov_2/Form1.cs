using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace prKol_ind3_Romanov_2
{
    public partial class Form1 : Form
    {
        IntegerArray integerArray1 = new IntegerArray();
        IntegerArray integerArray2 = new IntegerArray();
        public Form1()
        {
            InitializeComponent();
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void fold_btn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(array1_textbox.Text) && !string.IsNullOrWhiteSpace(array2_textbox.Text))
            {


                integerArray1.CreateArray(array1_textbox.Text);
                integerArray2.CreateArray(array2_textbox.Text);

                integerArray1.FoldArray(integerArray2);

                label1.Text = integerArray1.ReturnArray(0);
                array1_textbox.Text = label1.Text;
            }
            else
            {
                MessageBox.Show("Введите числа в поля массивов");
            }
        }

        private void subtract_btn_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(array1_textbox.Text) && !string.IsNullOrWhiteSpace(array2_textbox.Text))
            {
                integerArray1.CreateArray(array1_textbox.Text);
                integerArray2.CreateArray(array2_textbox.Text);

                integerArray1.SubtractArray(integerArray2);

                label1.Text = integerArray1.ReturnArray(0);
                array1_textbox.Text = label1.Text;
            }
            else
                MessageBox.Show("Введите числа в поля массивов");

        }

        private void button2_Click(object sender, EventArgs e) // умножить
        {
            if (!string.IsNullOrWhiteSpace(array1_textbox.Text))
            {
                integerArray1.CreateArray(array1_textbox.Text);
                if (int.TryParse(num_textbox.Text, out int result))
                {
                    integerArray1.MultiplyArray(result);
                    label1.Text = integerArray1.ReturnArray(0);
                    array1_textbox.Text = label1.Text;
                    
                }
                else
                {
                    MessageBox.Show("Недопустимые символы в поле с числом");
                }
                
            }
            else
            {
                MessageBox.Show("Введите числа в поле первого массива");
            }

        }

        private void button1_Click(object sender, EventArgs e) // вернуть элемент
        {
            if (!string.IsNullOrWhiteSpace(array1_textbox.Text))
            {
                integerArray1.CreateArray(array1_textbox.Text);
                if (integerArray1.ReturnElement((int)numericUpDown1.Value, out int result))
                {
                    label2.Text = result.ToString();
                }
                else
                    MessageBox.Show("Элемент не найден");
            }
            else
            {
                MessageBox.Show("Введите числа в поле первого массива");
            }
            
        }

        private void button3_Click(object sender, EventArgs e) // вернуть массив, начиная с выбранного элемента
        {
            if (!string.IsNullOrWhiteSpace(array1_textbox.Text))
            {
                integerArray1.CreateArray(array1_textbox.Text);

                label2.Text = integerArray1.ReturnArray((int)numericUpDown1.Value);
            }
            else
            {
                MessageBox.Show("Введите числа в поле первого массива");
            }
        }
    }
}
