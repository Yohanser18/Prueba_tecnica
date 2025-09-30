 using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prue_Modelos.ViewModels
{
    public class ProductoVM
    {
        public Producto producto {  get; set; }

      public   IEnumerable<SelectListItem> ListaCategoria { get; set; }
    }
}
