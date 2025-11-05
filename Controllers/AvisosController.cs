using Microsoft.AspNetCore.Mvc;
using Projeto._05._11._25.Models;
using System.Linq;

namespace Projeto._05._11._25.Controllers
{
    public class AvisosController : Controller
    {
        public IActionResult Index()
        {
            var avisos = Aviso.ObterAvisos()
                .OrderByDescending(a => a.DataPublicacao)
                .ToList();
            return View(avisos);
        }
    }
}
