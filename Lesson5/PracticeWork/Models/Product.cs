using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace My_Rozetka.Models
{

  public class Product
  {
    public int Id { get; set; }
    public string Name { get; set; } = "None";
    public string Company { get; set; } = default!;
    public int Price { get; set; }

    public override string ToString()
    {
      return $"{Name} {Company} {Price}";
    }

    public int? SupplierId{get; set;}
    public virtual Supplier? Supplier { get; set; }
  }


  public enum BookGenre
  {
    Fiction = 1,
    Fantasy = 2,
    SciFi = 3,
    Detective = 4,
    Programming = 5,
    History = 6
  }

  public enum CoverType
  {
    Softcover = 1,
    Hardcover = 2,
    EBook = 3
  }

  public class Book : Product
  {
    public string Author { get; set; } = "Unknown";
    public string Publisher { get; set; } = "Unknown";
    public int Pages { get; set; }
    public int PublishYear { get; set; } = 2024;
    public BookGenre Genre { get; set; } = BookGenre.Fiction;
    public CoverType Cover { get; set; } = CoverType.Hardcover;

    public override string ToString()
    {
      return base.ToString() +
             $" | Author: {Author}, Genre: {Genre}, Pages: {Pages}, " +
             $"Cover: {Cover}, Publisher: {Publisher} ({PublishYear})";
    }
  }




  public enum ClothingSize
  {
    XS = 1,
    S = 2,
    M = 3,
    L = 4,
    XL = 5,
    XXL = 6
  }

  public enum GenderCategory
  {
    Unisex = 0,
    Men = 1,
    Women = 2,
    Kids = 3
  }

  public enum SeasonType
  {
    AllSeason = 0,
    Summer = 1,
    Winter = 2,
    DemiSeason = 3
  }

  public class Clothing : Product
  {
    public ClothingSize Size { get; set; } = ClothingSize.M;
    public GenderCategory Gender { get; set; } = GenderCategory.Unisex;
    public SeasonType Season { get; set; } = SeasonType.AllSeason;
    public string Color { get; set; } = "Black";
    public string Material { get; set; } = "Cotton";
    public string CountryOfOrigin { get; set; } = "Ukraine";

    public override string ToString()
    {
      return base.ToString() +
             $" | Size: {Size}, Gender: {Gender}, Season: {Season}, " +
             $"Color: {Color}, Material: {Material}, Made in: {CountryOfOrigin}";
    }
  }


  public enum EnergyClass
  {
    APlusPlus = 1,
    APlus = 2,
    A = 3,
    B = 4,
    C = 5
  }

  public class Technique : Product
  {
    public int WarrantyMonths { get; set; } = 12;
    public int PowerWatts { get; set; } = 1000;
    public EnergyClass EnergyEfficiency { get; set; } = EnergyClass.A;
    public string Color { get; set; } = "White";
    public bool IsSmart { get; set; } = false;

    public override string ToString()
    {
      return base.ToString() +
             $" | Warranty: {WarrantyMonths} мес., Power: {PowerWatts}W, " +
             $"Energy: {EnergyEfficiency}, Color: {Color}, Smart: {(IsSmart ? "Yes" : "No")}";
    }
  }













}