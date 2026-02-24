using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionUtilisateur.model
{
    public class User
    {

        // definition des attributs propres à toutes personnes
        private long _id;
        private string _firstName;
        private string _lastName;
        private string _email;

        // définition des getters et setters
        public long Id { get { return _id; } set { _id = value; } }
        public string FirstName { get { return _firstName; } set { _firstName = value; } }
        public string LastName { get { return _lastName; } set { _lastName = value; } }
        public string Email { get { return _email; } set { _email = value; } }

        // Définition du constructeur de la classe
        public User (long id, string nom, string prenom, string email)
        {
            _id = Id;
            _firstName = nom;
            _lastName = prenom;
            _email = email;

        }

        // Définition re la methode ToString
        public string ToString()
        {
            return "id :"+ _id + " nom :" + _firstName + " \nprenom :" + _lastName + " email :" +_email;
        }
    }
}
