using pr1.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr1.Managers
{
    internal class pr1Manager
    {
        private List<TodoItem> _pr1 = new List<TodoItem>();
     
        private int _nextId = 4; 

        public pr1Manager()
        {

            // Инициализируем тестовыми данными при создании менеджера
            _pr1.Add(new TodoItem(1, "Buy groceries"));
            _pr1.Add(new TodoItem(2, "Read a book"));
            _pr1.Add(new TodoItem(3, "Go for a walk"));
        }


        // Метод для отображения списка дел в консоли
        public void Displaypr1()
        {
            Console.WriteLine("\n--- Your To-Do List ---");
            if (_pr1.Count == 0)
            {
                Console.WriteLine("Your list is empty!");
            }
            else
            {
                foreach (var item in _pr1)
                {
                    Console.WriteLine($"{item.Id}. {item.GetStatusDisplay()} {item.Description}");
                }
            }
            Console.WriteLine("----------------------");



        }
        public void AddTask(string description)
        {
            if (!string.IsNullOrWhiteSpace(description))
            {
                _pr1.Add(new TodoItem(_nextId++, description));
                Console.WriteLine("Task added successfully!");
            }
            else
            {
                Console.WriteLine("Task description cannot be empty.");
            }






        }


    }
}
        

