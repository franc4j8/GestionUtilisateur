using GestionUtilisateur.model;
using GestionUtilisateur.service;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.controller
{
    public class UserController
    {
        private readonly UserServiceImp _userServiceImpl;
        private IUserService service;

        public UserController(UserServiceImp userServiceImpl)
        {
            _userServiceImpl = userServiceImpl;
        }

        public UserController(IUserService service)
        {
            service = service;
        }

        public void CreateUser(long id, string firstName, string lastName, string email)
        {
            User user = new User(id, firstName, lastName, email);   
            _userServiceImpl.save(user);
        }
        public void DeleteUser(long id)
        {
            _userServiceImpl.DeleteUser(id);
        }
        public User getUserById(long id)
        {
           Console.WriteLine(_userServiceImpl.getUserById(id).ToString());
            return _userServiceImpl.getUserById(id);
           
        }
        public void AfficherUsers() 
        {
            List<User> users = _userServiceImpl.getAllUser();
            if (!users.Any())
            {
                Console.WriteLine("pas d'utilisateurs");
            }
            else
            {
                foreach (User user in users) 
                {
                    Console.WriteLine(user.ToString());
                }
            }
        }
    }
}
