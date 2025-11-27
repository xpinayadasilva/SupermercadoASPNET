using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Supermercado.Datos;
using Supermercado.Models;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Supermercado.Controllers
{
    public class HomeController : Controller
    {
        [Route("")]
        [Route("index")]
        public IActionResult Index()
        {
            return (IActionResult)View(RepositorioProductos.Productos);
        }
    }
    public IActionResult Comprar(int id)
        {
            var producto = RepositorioProductos.Productos.First(x => x.Id == id);

            List<Elemento> carrito;

            if (HttpContext.Session.GetString("carrito") == null)
            {
                carrito = new List<Elemento>();
            }
            else
            {
                carrito = JsonConvert.DeserializeObject<List<Elemento>>(HttpContext.Session.GetString("carrito"));
            }

            var existente = carrito.FirstOrDefault(x => x.Producto.Id == id);

            if (existente == null)
                carrito.Add(new Elemento { Producto = producto, Cantidad = 1 });
            else
                existente.Cantidad++;

            HttpContext.Session.SetString("carrito", JsonConvert.SerializeObject(carrito));

            return RedirectToAction("Index");
        }
       


    }