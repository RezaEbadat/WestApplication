using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Repositories;
using System.Data.Entity;
using DataLayer.Context;
using DataLayer.ViewModels;

namespace DataLayer.Servicies
{
    public class PageGroupRepository : IPageGroupRepository
    {
      private  MyContext db ;
        public PageGroupRepository(MyContext context)
        {
            this.db = context;
        }
        public bool DeleteGroup(PageGroup pageGroup)
        {
            try
            {
                db.Entry(pageGroup).State = EntityState.Deleted;
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool DeleteGroup(int groupid)
        {
            try
            {
                var group = GetGroupById(groupid);
                DeleteGroup(group);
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

        public IEnumerable<PageGroup> GetAllGroups()
        {
            return db.PageGroups;
        }

        public PageGroup GetGroupById(int groupid)
        {
            return db.PageGroups.Find(groupid);
        }

        public IEnumerable<ShowGroupViewModel> GetGroupsForView()
        {
            return db.PageGroups.Select(g => new ShowGroupViewModel()
            {
                GroupId=g.GroupId,
                GroupTitle=g.GroupTitle,
                PageCount=g.Pages.Count

            });
        }

        public bool InsertGroup(PageGroup pageGroup)
        {
            try
            {
                db.PageGroups.Add(pageGroup);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public void save()
        {
            db.SaveChanges();
        }

        public bool UpdateGroup(PageGroup pageGroup)
        {
            try
            {
                db.Entry(pageGroup).State = EntityState.Modified;
                return true;
            }
            catch
            {
                return false;
            }

        }
    }
}
