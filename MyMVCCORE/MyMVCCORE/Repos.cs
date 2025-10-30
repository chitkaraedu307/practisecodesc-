namespace MyMVCCORE
{
    using MyMVCCORE.Models;
    using System.Data;
    public class Repos
    {
        ContactDBContext db;
        IConfiguration con;
        public Repos(IConfiguration c)
        {
            con = c;
            
        }
        public int Add<T>(T obj) where T : class
        {
           db.Set<T>().Add(obj);
            return db.SaveChanges();
        }
        public int Delete<T>(int id) where T : class
        {
            var res = db.Set<T>().Find(id);
          
                db.Set<T>().Remove(res);
                return db.SaveChanges();
           
        }

        public int Search<T>(int id) where T : class
        {
            var res = db.Set<T>().Find(id);
            return db.SaveChanges();
        }
    }
}
