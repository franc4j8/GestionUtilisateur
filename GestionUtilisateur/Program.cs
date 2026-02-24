using GestionUtilisateur.controller;
using GestionUtilisateur.model;
using GestionUtilisateur.service;
using GestionUtilisateur.repository;
using System;

namespace GestionUtilisateur
{
    class Program
    {
    public static void Main(string[] args)
        {
            //cablage des dépendances

            //1 Création du repository (concret)
            UserRepositoryImplement repository = new UserRepositoryImplement();

            //2 création du service en lui passant le repository
            UserServiceImp service = new UserServiceImp(repository);

            //3 création du controlleur en lui passant le service

            UserController controller = new UserController(service);

            Console.WriteLine(" Gestion des Utilisateurs: \n");
            controller.CreateUser(1, "FAMEN", "franc", "franc@gmail.fr");
            Console.WriteLine();

            controller.CreateUser(2, "SMITH", "jadel", "smith@gmail.fr");
            Console.WriteLine();

            Console.WriteLine("Affichage de tous les utilisateurs \n");
            controller.AfficherUsers();
            Console.WriteLine();

            Console.WriteLine("Affichage de l'utilisateur id=1\n");
              controller.getUserById(1);
            
            Console.ReadLine();
        }

    } 
}