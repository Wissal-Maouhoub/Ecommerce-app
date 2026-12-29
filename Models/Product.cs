using System.ComponentModel.DataAnnotations;
/*
Elle permet d'utiliser des annotations pour :
- Vérifier les données saisies par l'utilisateur.
- Définir les champs obligatoires.
- Limiter la longueur des chaînes.
- Définir des intervalles de valeurs.
- Personnaliser les noms affichés dans les formulaires.
Par exemple : [Required], [StringLength], [Range], [Display].
*/
using System.ComponentModel.DataAnnotations.Schema;
//Elle permet d'utiliser des annotations liées à la structure de la base de données

namespace ECommerceApp.Models;
//Un namespace est un "dossier logique" qui évite les conflits de noms. Ici, la classe s'appelle en réalité ECommerceApp.Models.Product
public class Product
{
    public int Id { get; set; }
     //Les lignes entre crochets s'appellent des attributs. Ils décrivent la propriété sans écrire de if
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(30, ErrorMessage = "Le nom ne doit pas dépasser 30 caractères.")]
    [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ0-9 '\-]+$",
    ErrorMessage = "Le nom ne peut contenir que des lettres, chiffres, espaces, apostrophes et tirets.")]
    [Display(Name = "Nom")] //le libelle afficher dans le site
    public string? Name { get; set; }

    [Required(ErrorMessage = "La catégorie est obligatoire.")]
    [RegularExpression(@"^[A-Za-zÀ-ÖØ-öø-ÿ '\-]+$",
    ErrorMessage = "La catégorie ne peut contenir que des lettres.")]
    [Display(Name = "Catégorie")]
    public string? Category { get; set; }

    [Range(0.01, 1000000, ErrorMessage = "Le prix doit être compris entre 0,01 et 1 000 000.")]
[DataType(DataType.Currency)]
[DisplayFormat(DataFormatString = "{0:C}", ApplyFormatInEditMode = false)]
[Column(TypeName = "decimal(18, 2)")]
[Display(Name = "Prix")]
public decimal Price { get; set; }

    [Range(0, 10000, ErrorMessage = "Le stock doit être compris entre 0 et 10 000.")]
    public int Stock { get; set; }

    [Display(Name = "Image")]
public string? ImagePath { get; set; }
//ImagePath : du texte facultatif (string?, sans [Required]). Il contient le chemin de l'image, par exemple /images/products/abc123.jpg. Ce n'est pas l'image elle-même.
}

/*
 Ce que ce fichier produit en base
La migration en déduit cette table :
sql
CREATE TABLE Products (
    Id int IDENTITY(1,1) PRIMARY KEY,
    Name nvarchar(30) NOT NULL,
    Category nvarchar(max) NOT NULL,
    Price decimal(18,2) NOT NULL,
    Stock int NOT NULL,
    ImagePath nvarchar(max) NULL
);
Les attributs ont ici deux rôles à la fois :

Valider le formulaire côté serveur (ModelState.IsValid).
Définir la structure de la colonne en base (longueur, NOT NULL, précision).
*/