using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PR4
{
    internal static class Program
    {
        /// <summary>
        /// Главная точка входа для приложения.
        /// </summary>
        [STAThread]

        //protected void MyMethod()
        //{

        //    return 0;
        //}

        static void Main()
        {
            //char[] chars;
            //Console.WriteLine("Введите слово и выберите язык, на котором слово будет написано.");
            //string userWord = Console.ReadLine();
            //chars = userWord.ToCharArray();
            //string value = null;


            



            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }
    }
}
