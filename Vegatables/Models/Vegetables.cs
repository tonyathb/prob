using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Vegatables.Models
{
    class Vegetables
    {
        private string vid;
        public string Vid
        {
            get { return vid; }
            set { vid = value; }
        }


        private int quantity;
        public int Quantity
        {
            get { return quantity; }
            set { quantity = value; }
        }
        
        
        private double price;
        public double Price { get; set; }

        public Vegetables(string type, int qty, double price)
        {
            this.Price = price;
            this.Quantity = qty;
            this.Vid = type;
        }

        public double CalculateTotal()
        {
            return this.Price * this.Quantity;
        }


    }
}
