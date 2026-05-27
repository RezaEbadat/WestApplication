using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Repositories;
using DataLayer.Context;

namespace DataLayer.Servicies
{
    public class PageCommentRepository : IPageCommentRepository
    {
       private  MyContext db ;
     
        public PageCommentRepository(MyContext context)
        {
            db = context;
        }
        public bool AddComment(PageComment comment)
        {
            try 
            {
                db.PageComments.Add(comment);
                db.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<PageComment> GetCommentByNewsId(int pageid)
        {
            return db.PageComments.Where(c => c.PageId == pageid);
        }
    }
}
