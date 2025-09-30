using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prue_Modelos
{
    public class Categoria
    {
        [Key]
        public int Id { get; set; }
        [Required(ErrorMessage = "este campo es requido")]
        public string Nombre { get; set; }
        [Required(ErrorMessage = "Este campo es requirdo")]
        public string Descripcion { get; set; }
    }
}
