using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ListaProdutos.Models; 

namespace ListaProdutos.Controllers
{
    public class ProdutoController : Controller
    {
        public IActionResult Index()
        {
            List<string> nomes = new List<string>
            {
                "Mouse",
                "Celular",
                "Geladeira",
                "Televisão",
                "Notebook"  // corrigido o typo "Notebok"
            };

            List<double> precos = new List<double>
            {
                24.90,
                1079.10,  // era: 1.079,10
                2899.00,  // era: 2.899,00
                1899.00,  // era: 1.899,00
                2023.12
            };

            ViewBag.Nomes  = nomes;
            ViewBag.Precos = precos;

            return View();
        }
    }
}