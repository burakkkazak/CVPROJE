using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Web;
using CVPROJE.Models.Entity;

namespace CVPROJE.Repositories
{
    public class GenericRepository<T> where T : class, new()
    {
        DbCvEntities1 cv = new DbCvEntities1();

        public List<T> List()
        {
            return cv.Set<T>().ToList();
        }

        public void TAdd(T p)
        {
            cv.Set<T>().Add(p);
            cv.SaveChanges();
        }
        public void TDelete(T p) 
        {
            cv.Set<T>().Remove(p);
            cv.SaveChanges();
        } 
        public T TGet(int id)
        {
            return cv.Set<T>().Find(id);
        }
        public void TUpdate(T p) 
        {
            cv.SaveChanges();
        }
        public T Find(Expression<Func<T,bool>> where)
        {
            return cv.Set<T>().FirstOrDefault(where);
        }

    }
}