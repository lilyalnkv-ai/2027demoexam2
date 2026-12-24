using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2027demoexam2
{
    public class ClassSales
    {
        public int IdProd { get; set; }
        public double Razmer;
        public int Colvo;
        public  ClassSales ( int IdProd, double Razmer,int Colvo) // конструктор позиции корзины
        {
            this.IdProd = IdProd; 
            this.Razmer = Razmer;
            this.Colvo = Colvo;
        }
    }
}
