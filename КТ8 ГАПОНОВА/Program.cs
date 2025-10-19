using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace КТ8_ГАПОНОВА
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("ОБОБЩЁННЫЙ КЛАСС BOX");
            //создаем коробку для целых чисел
            Box<int> numberBox = new Box<int>();
            numberBox.Put(42);
            numberBox.Look();
            int number = numberBox.Get();
            // создаем коробку для строк
            Box<string> stringBox = new Box<string>();
            stringBox.Put("Hello");
            stringBox.Look();
            string text = stringBox.Get();

            Console.WriteLine("\nОБОБЩЁННЫЙ МЕТОД SWAP");
            // тестируем Swap на числах
            int x = 5;
            int y = 10;
            Console.WriteLine($"до swap: x = {x}, y = {y}");
            Utils.Swap(ref x, ref y); // меняем местами два числа
            Console.WriteLine($"после swap: x = {x}, y = {y}");
            //swap на строках
            string str1 = "Hello";
            string str2 = "World";
            Console.WriteLine($"до Swap: str1 = {str1}, str2 = {str2}");
            Utils.Swap(ref str1, ref str2); // Меняем местами две строки
            Console.WriteLine($"после Swap: str1 = {str1}, str2 = {str2}");

            Console.WriteLine("\nПАРА ЗНАЧЕНИЙ");
            // создаем пару из числа и строки
            Pair<int, string> pair1 = new Pair<int, string>(5, "Hello");
            pair1.Print();
            // пара из двух разных типов
            Pair<double, bool> pair2 = new Pair<double, bool>(3.14, true);
            pair2.Print();
            Console.WriteLine("\nпрограмма завершена!");
            Console.ReadKey();
        }
    }
    //1. обобщенный класс
    // обобщенный класс Box может хранить элемент ЛЮБОГО типа T
    public class Box<T>
    {
        private T _item; // поле для хранения

        public void Put(T item)
        {
            _item = item;
            Console.WriteLine($"положили в коробку: {item}");
        }

        //достаем элемент из коробки
        public T Get()
        {
            Console.WriteLine($"достали из коробки: {_item}");
            return _item;
        }
        public void Look()
        {
            Console.WriteLine($"в коробке лежит: {_item}");
        }
    }

    // 2. обобщенный метод
    public static class Utils
    {
        // обобщенный метод для обмена значений двух переменных
        // ref - мы меняем оригинальные переменные, а не их копии
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
            Console.WriteLine($"обменяли: {a} <--> {b}");
        }
    }

    //3. пара значений
    // обобщенный класс для хранения двух значений РАЗНЫХ типов
    public class Pair<T1, T2>
    {
        public T1 First;  // первое значение
        public T2 Second; // второе значение

        public Pair(T1 first, T2 second)
        {
            First = first;
            Second = second;
        }

        // метод для вывода пары значений
        public void Print()
        {
            Console.WriteLine($"первое значение: {First}, второе значение: {Second}");
        }
    }
}
    
           
