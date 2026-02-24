using GestionUtilisateur.model;
using GestionUtilisateur.repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace GestionUtilisateur.service
{
    public class UserServiceImp : IUserService
    {
        private readonly UserRepositoryImplement userRepositoryImplement = new UserRepositoryImplement();
        private IUserRepository repository;

        //public UserServiceImp(UserRepositoryImplement repository)
        //{
        //    repository = userRepositoryImplement;
        //}

        public UserServiceImp(IUserRepository repository)
        {
            this.repository = repository;
        }

        public void DeleteUser(long id)
        {
            userRepositoryImplement.DeleteUser(id);
        }

        public List<User> getAllUser()
        {
            return userRepositoryImplement.GetAllUser();

        }

        public User? getUserById(long id)
        {
           return userRepositoryImplement.getUserById(id);
        }
        
        public void save(User user)
        {
            if(user != null)
            {
                userRepositoryImplement.save(user);
            }
        }

        public void UpdateUser(User user)
        {
            userRepositoryImplement.UpdateUser(user);
        }
    }
}
