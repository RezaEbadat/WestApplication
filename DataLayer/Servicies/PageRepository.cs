using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Repositories;
using DataLayer.Context;
using System.Data.Entity;

namespace DataLayer.Servicies
{
    public class PageRepository : IPageRepository
    {
        private MyContext db;
        public PageRepository(MyContext context)
        {
            this.db = context;
        }
        public bool DeletePage(int pageid)
        {
            try
            {
                var page = GetPageById(pageid);
                DeletePage(page);
                return true;
            }
            catch
            {
                return false;
            }

        }

        public bool DeletePage(Page page)
        {
            try
            {
                db.Entry(page).State = EntityState.Deleted;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            db.Dispose();
        }

        public IEnumerable<Page> GetAllPage()
        {
            return db.Pages;
        }

        public Page GetPageById(int pageid)
        {
            return db.Pages.Find(pageid);
        }

        public bool InsertPage(Page page)
        {
            try
            {
                db.Pages.Add(page);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public IEnumerable<Page> LastNews(int take = 4)
        {
            return db.Pages.OrderByDescending(p => p.CreateDate).Take(take);
        }

        public IEnumerable<Page> PageInSlider()
        {
            return db.Pages.Where(p => p.ShowInSlider == true);
        }

        public void save()
        {
            db.SaveChanges();
        }

        public IEnumerable<Page> SearchPage(string search)
        {
            return db.Pages.Where(p => p.Title.Contains(search) || p.ShortDescription.Contains(search) || p.Tags.Contains(search) || p.Text.Contains(search)).Distinct();
        }

        public IEnumerable<Page> ShowPageByGroupId(int groupid)
        {
            return db.Pages.Where(p => p.GroupId == groupid);
        }

        public IEnumerable<Page> TopNews(int take = 4)
        {
            return db.Pages.OrderByDescending(g => g.Visit).Take(take);
        }

        public bool UpdatePage(Page page)
        {
            try
            {
                db.Entry(page).State = EntityState.Modified;
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

