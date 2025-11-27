using Supermercado.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supermercado.Datos
{
    public class RepositorioProductos
    {       
        
            public static List<Producto> Productos = new List<Producto>
        {
            new Producto { Id = 1, Nombre = "Atun Van Camps", Precio = 15, Imagen = "atun.jpg" },
            new Producto { Id = 2, Nombre = "Queso menonita", Precio = 34, Imagen = "queso.jpg" }
        };
        
    }

}
