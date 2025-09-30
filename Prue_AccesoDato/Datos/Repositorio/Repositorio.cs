///using Microsoft.Analytics.Interfaces;
//using Microsoft.Analytics.Types.Sql;
using Microsoft.EntityFrameworkCore;
using Prue_AccesoDato.Datos.Repositorio.IRepositorio;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Text;

namespace Prue_AccesoDato.Datos.Repositorio
{
    public class Repositorio<T> : IRepositorio<T> where T : class
    {
        // Aqui la referecia a la conxion de la base de datos //
        private readonly ApplicationDbContext _db;
        // esta es la variable que va hacer toada la funcionalidad del crud//
        internal DbSet<T> dbset;
        public Repositorio(ApplicationDbContext db)
        {
            _db = db;
            this.dbset = _db.Set<T>();
        }
        public void Agregar(T entidad)
        {
           dbset.Add(entidad);
        }

        public void Grabar()
        {
            _db.SaveChanges();
        }

        public T Obtener(int id)
        {
            return dbset.Find(id);
        }

        public T ObtenerPrimero(Expression<Func<T, bool>> filtro = null, string incluirPropiedades = null, bool isTracking = true)
        {
            IQueryable<T> query = dbset;

            if (filtro != null) 
            {
                query = query.Where(filtro);
            }

            if(incluirPropiedades != null)
            {
                foreach (var incluirpropiededes in incluirPropiedades.Split(new char[] {','}, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(incluirpropiededes);
                }
            }
            return query.FirstOrDefault();
        }

        public IEnumerable<T> ObtenerTodo(Expression<Func<T, bool>> filtro = null, Func<IQueryable<T>, IOrderedQueryable<T>> orderBay = null, string incluirPropiedades = null, bool isTracking = true)
        {
            IQueryable<T> query = dbset;

            if(filtro != null)
            {
                query = query.Where(filtro);
            }

            if (incluirPropiedades != null)
            {
                foreach (var incluirpropiedades in incluirPropiedades.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(incluirpropiedades);
                }
            }
            if (orderBay != null)
            {
                query = orderBay(query);
            }
            if (!isTracking)
            {
                query = query.AsNoTracking();
            }
            return query.ToList();
        }

        public void Remover(T entidad)
        {
            dbset.Remove(entidad);
        }
    }
}