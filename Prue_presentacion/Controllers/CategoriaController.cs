using Microsoft.AspNetCore.Mvc;
using Prue_AccesoDato.Datos.Repositorio.IRepositorio;
using Prue_Modelos;

namespace Prue_presentacion.Controllers
{
    public class CategoriaController : Controller
    {
        private readonly ICategoriaRepositorio _categoriaRepositorio;


        public CategoriaController(ICategoriaRepositorio categoriaRepositorio)
        {
            _categoriaRepositorio = categoriaRepositorio;
        }
        public IActionResult CotegoriaIndex()
        {
            IEnumerable<Categoria> Lista = _categoriaRepositorio.ObtenerTodo();
            return View(Lista);
        }

        [HttpGet]
        public IActionResult CrearCategoria()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CrearCategoria(Categoria categoria)
        {
            if (ModelState.IsValid)
            {
                _categoriaRepositorio.Agregar(categoria);
                _categoriaRepositorio.Grabar();
                return RedirectToAction("CotegoriaIndex");
            }
            return View(categoria);
        }
        [HttpGet]
        public IActionResult EditarCategoria(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }

            var categoriaDb = _categoriaRepositorio.Obtener(Id.GetValueOrDefault());

            if (categoriaDb == null)
            {
                return NotFound();
            }

            return View(categoriaDb);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarCategoria (Categoria categoria)
        {
            if (ModelState.IsValid) 
            {
               _categoriaRepositorio.Actualizar(categoria);
                _categoriaRepositorio.Grabar();
                return RedirectToAction("CotegoriaIndex");
            }
            return View(categoria);
        }
        [HttpGet]
        public IActionResult EliminarCategoria(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }

            var categoriaDb = _categoriaRepositorio.Obtener(Id.GetValueOrDefault());

            if (categoriaDb == null)
            {
                return NotFound();
            }

            return View(categoriaDb);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarCategoria(Categoria categoria)
        {
            if (categoria == null)
            {
                return NotFound();
            }

            _categoriaRepositorio.Remover(categoria);
            _categoriaRepositorio.Grabar();
            return RedirectToAction("CotegoriaIndex");

        }
    }
}
