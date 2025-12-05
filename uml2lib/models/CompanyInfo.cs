using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PizzaLibary.models
{
    public class CompanyInfo
    {
        private static  CompanyInfo _instance = new CompanyInfo();

       
        private int _cvr;
        private int _Vat;
        private int _name;
        private int _Clubdiscount;

        private CompanyInfo() 
        {
           
        }
        public static CompanyInfo Instance
        {
            get
            {
                return _instance;
            }
        }

        public int cvr
            { 
                get { return _cvr; }
                set { _cvr = value; } 
            }
        
        public int var
        {
            get { return _Vat; }
            set { _Vat = value; }
        }
        public int name
        {
            get { return _name; }
            set { _name = value; }
        }
        
        public int clubdiscount
        { 
             get { return _Clubdiscount; } 
            set { _Clubdiscount = value; }
        }

    }
}
