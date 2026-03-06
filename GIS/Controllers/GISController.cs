using Microsoft.AspNetCore.Mvc;

namespace GIS.Controllers
{
    public class GISController : Controller
    {
        public IActionResult GISViewBaseMap()
        {
            return View();
        }
    }
}
