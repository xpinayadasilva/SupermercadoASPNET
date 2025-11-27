using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supermercado.Models
{
    public class Elemento
    {
        public Producto Producto { get; set; }
        public int Cantidad { get; set; }
    }
}