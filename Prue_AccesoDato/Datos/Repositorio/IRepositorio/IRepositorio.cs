using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Prue_AccesoDato.Datos.Repositorio.IRepositorio
{
    public interface IRepositorio<T> where T : class
    {
        // este metodo es para que busque por el Id//
        T Obtener(int id);

        // este es el metodo dondo vamos a mostrardo los datos //
        IEnumerable<T> ObtenerTodo(
            Expression<Func<T, bool>> filtro = null,
            Func<IQueryable<T>, IOrderedQueryable<T>> orderBay = null,
            string incluirPropiedades = null,
            bool isTracking = true
            );

        // este es que va hacer la busqueda de ese campo en especifico//
        T ObtenerPrimero(
            Expression<Func<T, bool>> filtro = null,
             string incluirPropiedades = null,
             bool isTracking = true
            );

        //este es para agregar campos a la base de datos //
        void Agregar(T entidad);
        // este es para eliminar campos de la base de datos//
        void Remover(T entidad);
        // este es para grabar  los cambios en la base de datos //
        void Grabar();

    }
}
