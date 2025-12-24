using BookFair.Core.Serialization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Core.Models;
public class Address : ISerializable
{
    public int Id { get; set; }
    public string Street { get; set; }
    public string Number { get; set; } //string da bi se osigurali da ce serijalizacija dobro proci u slucaju da imamo npr. 55a i 55b 
    public string City { get; set; }
    public string Country { get; set; }

    public Address() {
        Id = -1;
        Street = string.Empty;
        Number = string.Empty;
        City = string.Empty;
        Country = string.Empty;
    }

    //Konstruktor sa ID-em - za ucitavanje vec postojecih objekata
    public Address(int id, string street, string number, string city, string country)
    {
        Id = id;
        Street = street;
        Number = number;
        City = city;
        Country = country;
    }

    //Konstruktor bez ID-a - za pravljenje novog objekta (ne zna se id jos)
    public Address(string street, string number, string city, string country)
    {
        Id = -1;
        Street = street;
        Number = number;
        City = city;
        Country = country;
    }
    public string[] ToCSV()
    {
        string[] csvValues = { Id.ToString(), Street, Number, City, Country };
        return csvValues;
    }

    public void FromCSV(string[] values)
    {
        Id = int.Parse(values[0]);
        Street = values[1];
        Number = values[2];
        City = values[3];
        Country = values[4];
    }
    public override string ToString()
    {
        StringBuilder sb = new StringBuilder();
        sb.Append($"Id: {Id} \n");
        sb.Append($"Street: {Street} \n");
        sb.Append($"Number: {Number} \n");
        sb.Append($"City: {City} \n");
        sb.Append($"Country: {Country} \n");
        return sb.ToString();
    }
}
