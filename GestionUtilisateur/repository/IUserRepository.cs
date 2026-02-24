using GestionUtilisateur.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.repository
{
    public interface IUserRepository
    {
        public void save(User user); 

        public User? getUserById(long id);
        public void UpdateUser(User user);
        public void DeleteUser(long id);
        public List<User> GetAllUser();
    }
}
