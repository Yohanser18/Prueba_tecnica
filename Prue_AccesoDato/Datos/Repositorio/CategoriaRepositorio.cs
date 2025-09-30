using Prue_AccesoDato.Datos.Repositorio.IRepositorio;
using Prue_Modelos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prue_AccesoDato.Datos.Repositorio
{
    public class CategoriaRepositorio : Repositorio<Categoria>, ICategoriaRepositorio
    {
        //Aqui vamos hacer referencia a la base de datos //
        private readonly ApplicationDbContext _db;
        //Aqui etamos haciendo la inyeccion dependencia//
        public CategoriaRepositorio(ApplicationDbContext db) : base(db) 
        {
            _db = db;
        }

        public void Actualizar(Categoria categoria)
        {
            var anteriarcategoria = _db.Categorias.FirstOrDefault(c => c.Id == categoria.Id);

            if (anteriarcategoria != null)
            {
                anteriarcategoria.Nombre = anteriarcategoria.Nombre;
                anteriarcategoria.Nombre = anteriarcategoria.Nombre;
            }
        }
    }
}
