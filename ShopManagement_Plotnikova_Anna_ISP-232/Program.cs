namespace ShopManagement_Plotnikova_Anna_ISP_232
{
    internal class Program
    {
      
            static void Main()
            {
                Shop shop = new Shop();

                // Тестовые товары
                shop.AddProduct("Молоко", 80, 10);
                shop.AddProduct("Хлеб", 45, 15);

                while (true)
                {
                    Console.WriteLine("\n1. Добавить товар");
                    Console.WriteLine("2. Все товары");
                    Console.WriteLine("3. Продать");
                    Console.WriteLine("4. Выход");
                    Console.Write("Выберите: ");

                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Console.Write("Название: ");
                        string name = Console.ReadLine();
                        Console.Write("Цена: ");
                        decimal price = decimal.Parse(Console.ReadLine());
                        Console.Write("Количество: ");
                        int quantity = int.Parse(Console.ReadLine());

                        shop.AddProduct(name, price, quantity);
                        Console.WriteLine("Добавлено!");
                    }
                    else if (choice == "2")
                    {
                        shop.ShowProducts();
                    }
                    else if (choice == "3")
                    {
                        shop.ShowProducts();
                        Console.Write("ID товара: ");
                        int id = int.Parse(Console.ReadLine());
                        Console.Write("Количество: ");
                        int quantity = int.Parse(Console.ReadLine());

                        if (shop.Sell(id, quantity))
                            Console.WriteLine("Продано!");
                        else
                            Console.WriteLine("Ошибка!");
                    }
                    else if (choice == "4")
                    {
                        break;
                    }
                }
            }
        }
    }


       