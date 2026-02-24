using GestionUtilisateur.model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.repository
{
    public class UserRepositoryImplement : IUserRepository
    {

        // définition de la liste prenant en parametre un id
        public readonly List<User> utilisateur = new List<User>();

        public void DeleteUser(long id)
        {
            User? user = utilisateur.Find(u => u.Id == id);
            if (user == null)
            {
                return;
            }
            else
            {
                utilisateur.Remove(user);
            }
            throw new NotImplementedException();
        }

         public List<User> GetAllUser()
        {
            return utilisateur;

        }

        public User? getUserById(long id)
        {
            User? user = utilisateur.Find(u => u.Id == id);
            if (user == null)
            {
                return null;
            }
            else
            {
                return user;
            }

        }

        public void save(User user)
        {
            if (user != null)
            {
                utilisateur.Add(user);
            }

        }

        //    public User? UpdateUser(long id)
        //    {
        //       User? user = utilisateur.Find(u=> u.Id==id);
        //        if (user == null)
        //        {
        //            return null;
        //        }
        //        else {
        //            utilisateur.Update
        //          }


        //        }

        public void UpdateUser(User user)
        {
            User? userExist = utilisateur.Find(us => us.Id == user.Id);
            if (userExist == null)
            {  return; }
            else
            {
                userExist.FirstName = user.FirstName;
                userExist.LastName = user.LastName;
                userExist.Email = user.Email;
                save(userExist);
            }
            throw new NotImplementedException();
        }
    }
}
