using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataLayer.Repositories;
using DataLayer.Context;

namespace DataLayer.Servicies
{
       
   public class LoginRepository : ILoginRepository
    {

        private MyContext db;
        public LoginRepository(MyContext context)
        {
            db = context;
        }
        public bool IsExistUser(string username, string password)
        {
           return db.AdminLogins.Any(p => p.UserName == username && p.Password == password);
        }
    }
}
