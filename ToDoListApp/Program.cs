using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace ToDoListApp
    {
        internal class Program
        {
            static void Main(string[] args)
            {
                Console.Title = "ToDoListApp";

                List<string> toDoItems = new List<string>();


                bool isRuning = true;

                while (isRuning)
                {
                    Console.WriteLine("1. Add Task\n2. View Tasks \n3. Delete Task \n4. Mark as Done \n5. Exit");
                    string choose = Console.ReadLine();

                    if (choose == "1")
                    {
                        Console.WriteLine($"Enter Your Tasks : ");
                        string tasks = Console.ReadLine();


                        if (!tasks.Equals(""))
                        {
                            toDoItems.Add(tasks);
                            Console.WriteLine("Taske Added!");
                            Console.WriteLine("");

                        }
                        else
                        {
                            Console.WriteLine("Nothing Added!");
                        }
                    }

                    Console.WriteLine("");

                    if (choose == "2")
                    {
                        if (toDoItems.Count  ==  0)
                        {
                            Console.WriteLine("No Task Added!");
                        }else
                        {
                            for (int i = 0; i < toDoItems.Count; i++)
                            {
                                Console.WriteLine($"{i + 1}  {toDoItems[i]}");

                            }
                                  Console.WriteLine("Perss any Key To Exit ");
                                     Console.ReadLine();
                                
                        }

                        
                            
                    }

                         Console.WriteLine("");

                if (choose == "3")
                {
                    if (toDoItems.Count == 0)
                    {
                        Console.WriteLine("No tasks to delete.");
                    }else
                    {
                        Console.WriteLine("Enter the task number you want to delete:");
                        string input = Console.ReadLine();

                        if (int.TryParse(input, out int taskNumber))
                        {
                            if (taskNumber >= 1 && taskNumber <= toDoItems.Count)
                            {
                                toDoItems.RemoveAt(taskNumber - 1);

                                Console.WriteLine($"Task {taskNumber} deleted successfully");

                            }else
                            {
                                Console.WriteLine("Task number is out of range.");
                            }

                        }else
                        {

                            Console.WriteLine("Invalid input. Please enter a valid number.");
                        }
                    }

                }

                Console.WriteLine("");

                if (choose == "4")
                {
                    if (toDoItems.Count == 0)
                    {
                        Console.WriteLine("No tasks to mark as done.");
                    }
                    else
                    {
                        Console.WriteLine("Enter the task number to mark as done :");
                        string taskNum = Console.ReadLine();

                        if (int.TryParse(taskNum, out int taskNumber))
                        {
                            if (taskNumber >= 1 && taskNumber <= toDoItems.Count)
                            {
                                int index = taskNumber - 1;

                                if (!toDoItems[index].StartsWith("[Done]"))
                                {
                                    toDoItems[index] = "[Done] " + toDoItems[index];
                                    Console.WriteLine($"Task {taskNumber} marked as done!");
                                }
                                else
                                {
                                    Console.WriteLine("Task is already marked as done.");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Task number is out of range.");
                            }
                        }else
                        {
                            Console.WriteLine("Invalid input. Please enter a valid number.");

                        }
                    }
                    
                    
                }else if (choose == "5")
                {
                    isRuning = false;
                    Console.WriteLine("GoodBye!");
                }



                 }
            }
        }
    }


                
                
           
           

        
    

