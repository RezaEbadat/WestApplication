using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Context;


namespace DataLayer.Repositories
{
    public interface IPageRepository : IDisposable
    {
        IEnumerable<Page> GetAllPage();
        Page GetPageById(int pageid);
        bool InsertPage(Page page);
        bool UpdatePage(Page page);
        bool DeletePage(int pageid);
        bool DeletePage(Page page);
        IEnumerable<Page> TopNews(int take = 4);
        IEnumerable<Page> PageInSlider();
        IEnumerable<Page> LastNews(int take = 4);
        IEnumerable<Page> ShowPageByGroupId(int groupid);
        IEnumerable<Page> SearchPage(string search);
        void save();
    }
}
