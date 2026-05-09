using System.Threading.Channels;

namespace Task2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<int> number = new List<int>();
            char choice;
            Random random = new Random();

            do
            {

                Console.WriteLine("\nP - Print numbers");
                Console.WriteLine("A - Add a number");
                Console.WriteLine("M - Display mean");
                Console.WriteLine("S - Smallest number");
                Console.WriteLine("L - Largest number");
                Console.WriteLine("F - Find number");
                Console.WriteLine("C - Clear list");
                Console.WriteLine("D - Delete number");
                Console.WriteLine("R - Random number");
                Console.WriteLine("Q - Quit");

                Console.Write("Enter your choice: ");
                string input = Console.ReadLine();
                //choice = Char.ToUpper(input[0]);


                choice = Char.ToUpper(input[0]); // هنا لو عايز استخدم التحويل بدل م اكتب 2 case 

                switch (choice)
                {
                    case 'P':
                        //case 'p': 
                        if (number.Count == 0)
                            Console.WriteLine("[] - the list is empty");
                        else
                        {
                            Console.Write("[ ");
                            for (int i = 0; i < number.Count; i++)
                                Console.Write($"{number[i]}" + " ");
                            Console.WriteLine("]");
                        }
                        break;
                    case 'A':

                        Console.Write("Enter numbers separated by spaces: ");

                        string inputNumbers = Console.ReadLine();

                        string[] parts = inputNumbers.Split(' ');

                        for (int i = 0; i < parts.Length; i++)
                        {
                            int num = Convert.ToInt32(parts[i]);

                            bool exists = false;

                            // check duplicates
                            for (int j = 0; j < number.Count; j++)
                            {
                                if (number[j] == num)
                                {
                                    exists = true;
                                    break;
                                }
                            }

                            if (exists)
                            {
                                Console.WriteLine($"{num} already exists");
                            }
                            else
                            {
                                number.Add(num);

                                Console.WriteLine($"{num} added");
                            }
                        }

                        break;

                    case 'M':


                        if (number.Count == 0)
                        {
                            Console.WriteLine("no data");
                        }
                        else
                        {
                            int sum = 0;
                            for (int i = 0; i < number.Count; i++)
                            {
                                sum += number[i];
                            }

                            double avg = (double)sum / number.Count;
                            Console.WriteLine($"Mean : {avg}");
                        }
                        break;

                    case 'S':


                        if (number.Count == 0)
                        {
                            Console.WriteLine("no data");
                        }
                        else
                        {
                            int smallest = number[0];
                            for (int i = 1; i < number.Count; i++)
                            {
                                if (smallest > number[i])
                                {
                                    smallest = number[i];
                                }
                            }
                            Console.WriteLine($"the smaiest numbre is : {smallest}");
                        }
                        break;
                    case 'L':


                        if (number.Count == 0)
                        {
                            Console.WriteLine("no data");
                        }
                        else
                        {
                            int larglest = number[0];
                            for (int i = 1; i < number.Count; i++)
                            {
                                if (larglest < number[i])
                                {
                                    larglest = number[i];
                                }
                            }
                            Console.WriteLine($"the smaiest numbre is : {larglest}");
                        }
                        break;

                    case 'F':

                        if (number.Count == 0)
                        {
                            Console.WriteLine("The list is empty");
                        }
                        else
                        {
                            Console.Write("Enter number to search: ");

                            int target = Convert.ToInt32(Console.ReadLine());

                            bool found = false;

                            for (int i = 0; i < number.Count; i++)
                            {
                                if (number[i] == target)
                                {
                                    Console.WriteLine($"Number found at index {i}");

                                    found = true;

                                    break;
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Number not found");
                            }
                        }
                        break;

                    case 'C':

                        while (number.Count > 0)
                        {
                            number.RemoveAt(0);
                        }

                        Console.WriteLine("List cleared");

                        break;

                    case 'D':

                        if (number.Count == 0)
                        {
                            Console.WriteLine("The list is empty");
                        }
                        else
                        {
                            Console.Write("Enter number to delete: ");

                            int deleteNum = Convert.ToInt32(Console.ReadLine());

                            bool found = false;

                            for (int i = 0; i < number.Count; i++)
                            {
                                if (number[i] == deleteNum)
                                {
                                    number.RemoveAt(i);

                                    Console.WriteLine($"{deleteNum} deleted");

                                    found = true;

                                    break;
                                }
                            }

                            if (!found)
                            {
                                Console.WriteLine("Number not found");
                            }
                        }

                        break;

                    case 'R':

                        if (number.Count == 0)
                        {
                            Console.WriteLine("The list is empty");
                        }
                        else
                        {
                            int randomIndex = random.Next(0, number.Count);

                            Console.WriteLine($"Random number: {number[randomIndex]}");
                        }

                        break;
                    case 'Q':

                        Console.WriteLine("Good Bye");

                        return;



                }


            } while (choice != 'Q');

        }
    }
}
