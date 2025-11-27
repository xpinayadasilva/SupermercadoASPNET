using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Supermercado.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Supermercado.Controllers
{
  
     public IActionResult Carrito()
        {
            var carrito = new List<Elemento>();

            if (HttpContext.Session.GetString("carrito") != null)
            {
                carrito = JsonConvert.DeserializeObject<List<Elemento>>(HttpContext.Session.GetString("carrito"));
            }

            return View(carrito);
        }
    }