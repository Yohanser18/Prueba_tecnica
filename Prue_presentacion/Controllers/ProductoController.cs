using Microsoft.AspNetCore.Mvc;
using Prue_AccesoDato.Datos.Repositorio.IRepositorio;
using Prue_Modelos;
using Prue_Modelos.ViewModels;

namespace Prue_presentacion.Controllers
{
    public class ProductoController : Controller
    {
        private readonly IProductoRepositorio _productoRepositorio;

        public ProductoController(IProductoRepositorio productoRepositorio)
        {
            _productoRepositorio = productoRepositorio;
        }
        public IActionResult ProductoIndex()
        {
            IEnumerable<Producto> Lista = _productoRepositorio.ObtenerTodo(incluirPropiedades: "Categoria");
            return View(Lista);
        }
        [HttpGet]
        public IActionResult Upsert(int? Id)
        {
            ProductoVM productoVM = new ProductoVM()
            {
                producto = new Producto(),
                ListaCategoria = _productoRepositorio.ObtenerCategoria()
            };

            if (Id == null)
            {
                return View(productoVM);
            }
            else
            {
                productoVM.producto = _productoRepositorio.Obtener(Id.GetValueOrDefault());
                if (productoVM.producto == null) 
                {
                   return NotFound();
                }
                return View(productoVM);
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Upsert(ProductoVM productoVM) 
        {
            if (!ModelState.IsValid)
            {
                if (productoVM.producto.Id == 0)
                {
                    _productoRepositorio.Agregar(productoVM.producto);
                }
                else
                {
                    _productoRepositorio.Actualizar(productoVM.producto);
                }
                _productoRepositorio.Grabar();
                return RedirectToAction("ProductoIndex");
            }
            productoVM.ListaCategoria = _productoRepositorio.ObtenerCategoria();
            return View(productoVM);
        }
        [HttpGet]
        public IActionResult ProductoEliminar(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            Producto producto = _productoRepositorio.ObtenerPrimero(c => c.Id == Id, incluirPropiedades: "Categoria");
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ProductoEliminar(Producto producto)
        {
            if (producto == null)
            {
                return NotFound();
            }
            _productoRepositorio.Remover(producto);
            _productoRepositorio.Grabar();
            return RedirectToAction("ProductoIndex");
        }
        [HttpGet]
        public IActionResult GenerarPDF(int? Id) 
        {
            if (Id == 0)
            {
                return NotFound();
            }

            List<Producto> lista = (List<Producto>)_productoRepositorio.ObtenerTodo(c => c.Id == Id, incluirPropiedades: "Categoria");

            return new Rotativa.AspNetCore.ViewAsPdf("GenerarPDF", lista)
            {
                FileName = $"Producto {Id}.pdf"
            };
        }
    }
}
