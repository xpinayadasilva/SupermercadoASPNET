using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supermercado.Models
{
	public class Producto
	{
		public int Id { get; set; }
		public string Nombre { get; set; }
		public double Precio { get; set; }
		public string Imagen { get; set; }
	}
}