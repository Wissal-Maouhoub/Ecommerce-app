using Microsoft.EntityFrameworkCore;
/*
Elle permet d'utiliser les fonctionnalités d'Entity Framework Core.
C'est un ORM (Object-Relational Mapper)
Son rôle est de faire le lien entre :
- Les objets C# de ton application.
- Les tables de ta base de données.
*/
using ECommerceApp.Models;

namespace ECommerceApp.Data;

public class ECommerceContext : DbContext //signifie que notre classe hérite de la classe DbContext d'Entity Framework Core.
{ //DbContext est une classe fournie par Entity Framework Core qui permet de gérer les interactions avec la base de données(ajout,modification,suppression)
    public ECommerceContext(DbContextOptions<ECommerceContext> options)//DbContextOptions<ECommerceContext> : les réglages du contexte, c'est-à-dire quelle base utiliser (SQL Server) et comment s'y connecter (la chaîne de connexion).
        : base(options)
    {
    }

    public DbSet<Product> Products { get; set; } = default!;
    //DbSet<Product>	Représente un ensemble de produits
    //Products	Propriété représentant généralement la table Products
}

//public ECommerceContext(...)=>C'est le constructeur de la classe ECommerceContext.
/*
DbContextOptions<ECommerceContext> options

Ce paramètre représente la configuration de notre contexte de base de données.

Par exemple, il peut contenir :
- Le type de base de données utilisé (SQL Server, SQLite...).
- La chaîne de connexion.
- Le fournisseur de base de données.
Mais attention : ce constructeur ne configure pas lui-même la connexion. Il reçoit une configuration déjà préparée.
: base(options)

Nous savons que ECommerceContext hérite de DbContext.

base(options) permet donc d'appeler le constructeur de la classe parent DbContext en lui transmettant les options reçues.

Autrement dit :

Notre classe reçoit la configuration et la transmet à Entity Framework Core pour qu'il puisse l'utiliser.
DbSet<Product> Products représente la table. Dans le code, _context.Products veut dire "la table Products". 
Le constructeur reçoit les options (type de base, chaîne de connexion) depuis Program.cs.
*/