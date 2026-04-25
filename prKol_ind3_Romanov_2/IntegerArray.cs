using System;
using System.Collections;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prKol_ind3_Romanov_2
{
    class IntegerArray
    {
        ArrayList list = new ArrayList();

        public void CreateArray(string line)
        {
            this.list.Clear();

            string[] array = line.Split(" ",StringSplitOptions.RemoveEmptyEntries);

            foreach (var item in array)
            {
                if (int.TryParse(item, out int result))
                {
                    this.list.Add(result);
                }
                
            }
        }

        private void Subtract(IntegerArray integerArray, int index)
        {
            if (index <= integerArray.list.Count - 1 && index <= this.list.Count - 1)
            {
                int num1 = (int)this.list[index];
                int num2 = (int)integerArray.list[index];

                int result = num1 - num2;
                this.list[index] = result;
            }
        }
        public void SubtractArray(IntegerArray integerArray)
        {   
            for (int i = 0; i < this.list.Count; i++)
            {
                this.Subtract(integerArray,i);

            } 
        }

        private void Fold(IntegerArray integerArray, int index)
        {
            if (index <= integerArray.list.Count - 1 && index <= this.list.Count - 1)
            {
                int num1 = (int)this.list[index];
                int num2 = (int)integerArray.list[index];

                int result = num1 + num2;
                this.list[index] = result;
            }
        }

        public void FoldArray(IntegerArray integerArray)
        {
            for (int i = 0; i < this.list.Count; i++)
            {
                this.Fold(integerArray, i);

            }
        }

        public void MultiplyArray(int mult)
        {
            for (int i = 0; i < this.list.Count; i++)
            {
                int num = (int)this.list[i];

                int result = num * mult;

                this.list[i] = result;
            }
        }

        public bool ReturnElement(int index, out int result)
        {
            if (this.list.Count - 1 >= index)
            {
                result = (int)this.list[index];
                return true;
            }
            else
            {
                result = 0;
                return false;
            }
        }

        public string ReturnArray(int index)
        {
            string line = "";
            if (ReturnElement(index, out int result) == true)
            {
                

                for (int i = index; i < this.list.Count; i++)
                {
                    line += $"{this.list[i].ToString()} ";
                }
                
            }
            return line;
        }
    }
}
