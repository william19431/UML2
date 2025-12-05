
using PizzaLibary.Interfaces;
using PizzaLibary.models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibary.services
{
    public class MenuItemRepository : IMenuItemRepository
    {
        private List<MenuItem> _items;
     
        

        public MenuItemRepository()
        {
             _items = new List<MenuItem>();
          
        }
        public void MenuCard()
        {
            foreach (var item in _items)
            {
               if(item.TheMenuType == MenuType.Sandwiches)
                {
                    Console.WriteLine($"under {item.TheMenuType} there is{item.Name} " );
                }
                 if (item.TheMenuType == MenuType.Bruchetta_crostino)
                    {
                    Console.WriteLine($"under {item.TheMenuType} there is{item.Name} ");
                    }
                if (item.TheMenuType == MenuType.pastaalforno)
                {
                    Console.WriteLine($"under {item.TheMenuType} there is{item.Name} ");
                }
                if (item.TheMenuType == MenuType.PIZZECLASSSICHE)
                {
                    Console.WriteLine($"under {item.TheMenuType} there is {item.Name} ");
                }
                if (item.TheMenuType == MenuType.pizzaspeciali)
                {
                    Console.WriteLine($"under {item.TheMenuType} there is {item.Name} ");
                }
                if (item.TheMenuType == MenuType.Salater)
                {
                    Console.WriteLine($"under {item.TheMenuType} there is {item.Name} ");
                }
            }
        }


        public void mostexpensivePizza()
        {
            double mostamount = 0;
            foreach (var item in _items)
            {
                if ((item.TheMenuType == MenuType.pizzaspeciali || item.TheMenuType == MenuType.PIZZECLASSSICHE) && item.Price > mostamount)
                   
                    {
                        mostamount = item.Price;
                    }
            }
            Console.WriteLine(mostamount+ "test");
        }

        public void mostexpensive()
        {
            
            double mostamount = 0;

            foreach (MenuItem item in _items)
            {
                if(item.Price > mostamount)
                {
                    mostamount = item.Price;
                }
            }
            Console.WriteLine(mostamount);

        }


        int IMenuItemRepository.Count
        {
            get { return _items.Count; }
        }



        public void AddMenuItem(MenuItem menuItem)
        {
            _items.Add(menuItem);
        }

        public List<MenuItem> GetAll()
        {
            return _items.ToList();
        }

        public MenuItem GetMenuItemByNo(int no)
        {
            int counter = 0;
             foreach (MenuItem item in _items) 
            {
                counter++;
                if(counter == no)
                {  return item; } 
            }
            return null;
        }

        public void PrintAllMenuItems()
        {
            foreach (MenuItem item in _items)

            {
                Console.WriteLine(item);
            }
        }

        public void RemoveMenuItem(int no)
        {
            int counter = 0;
            foreach (MenuItem item in _items)
            {
                counter++;
                if (counter == no)
                {
                  _items.Remove(item);
                }
            }
        }
    }
}
