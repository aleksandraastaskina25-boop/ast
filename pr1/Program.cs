using System;
using pr1.Models;
using pr1.Managers;

namespace TodoListApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the To-Do List Application!");

            // Создаем экземпляр менеджера списка дел
            var todoManager = new pr1Manager();

            // Теперь вызываем методы через экземпляр менеджера
            todoManager.Displaypr1();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
