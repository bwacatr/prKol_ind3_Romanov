using System;
using System.IO;
using System.Linq;
using System.Collections;


namespace prKol_ind3_Romanov
{
    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("Запишите путь к файлу");
                string filePath = Console.ReadLine();

                ArrayList list = new ArrayList();

                if (File.Exists(filePath))
                {
                    using (StreamReader sr = File.OpenText(filePath))
                    {
                        while (!sr.EndOfStream)
                        {
                            string line = sr.ReadLine();

                            var num = from c in line where char.IsDigit(c) select c;

                            foreach (var item in num)
                            {
                                list.Add(item);
                            }
                        }
                    }
                    if (list.Count > 0)
                    {
                        using (StreamWriter sw = File.CreateText("result.txt"))
                        {

                            for (int i = (list.Count - 1); i >= 0; i--)
                            {
                                Console.Write((char)list[i]);
                                sw.Write((char)list[i]);
                            }

                        }
                    }
                    else
                    {
                        Console.WriteLine("В файле нет цифр");
                    }
                }
                else
                {
                    Console.WriteLine("Файл не существует");
                }
            }
            catch (Exception)
            {
                Console.WriteLine("Ошибка");
                throw;
            }
        }
    }
}
