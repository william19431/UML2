using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibary.models
{
    internal class Beverage:MenuItem
    {
        private string _name;
        private double _price;
        private string _description;
        private MenuType _menutype;
        private int _Number;
        private bool _alochol;


        public Beverage(bool alcohol, string name, double price, string description, MenuType menutype):base(name, price, description, menutype) 

        {
            _alochol = alcohol;
            _name = name;
            _price = price;
            _description = description;
            _menutype = menutype;
            _Number++;
        }
        public bool alchol
        {
            get { return _alochol; }
            set { _alochol = value; }
        }
        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int No
        {
            get { return _Number; }
            set { _Number = value; }
        }

        public double Price
        {
            get { return _price; }
            set { _price = value; }
        }
        public MenuType TheMenuType
        {
            get { return _menutype; }
            set { _menutype = value; }
        }
        public override string ToString()

        {
            return $"this is the name {_name} this is the price {_price} this is the description {_description} this is the " +
                $"menutype {_menutype} this is the number {_Number}";
        }
            
            
    }
      
    }

