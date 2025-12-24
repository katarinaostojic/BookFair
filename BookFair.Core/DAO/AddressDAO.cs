using BookFair.Core.Models;
using BookFair.Core.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BookFair.Core.DAO;
public class AddressDAO
{

    private readonly List<Address> _addresses;
    private readonly Storage<Address> _storage;

    public AddressDAO()
    {
        _storage = new Storage<Address>("Addresses.csv");
        _addresses = _storage.Load();

    }

    private int GenerateId()
    {
        if (_addresses.Count == 0) return 1; //krecu id-evi od jedan
        return _addresses[^1].Id + 1;
    }

    public Address AddAddress(Address address) 
    {
        address.Id = GenerateId();
        _addresses.Add(address);
        _storage.Save(_addresses);
        return address;
    }

    //// Upitnik (?) oznacava 'nullable' tip - metoda vraca Address objekat ako postoji, 
    // ili 'null' ako adresa sa tim ID-em nije pronadjena u listi.
    public Address? RemoveAddress(int id)
    {
        Address? address = getAddressId(id);
        if (address == null) return null;

        _addresses.Remove(address);
        _storage.Save(_addresses);
        return address;

    }
    private Address? getAddressId(int id)
    {
        return _addresses.Find(a => a.Id == id);
    }

    public Address? UpdateAddress(int id, string street, string number, string city, string country)
    {
        Address? oldAddress = getAddressId(id);
        if (oldAddress == null) return null;

        oldAddress.Street = street;
        oldAddress.Number = number;
        oldAddress.City = city;
        oldAddress.Country = country;

        _storage.Save(_addresses);
        return oldAddress;
    }
    public Address? UpdateAddress(Address a)
    {
        Address? oldAddress = getAddressId(a.Id);
        if (oldAddress == null) return null;

        oldAddress.Street = a.Street;
        oldAddress.Number = a.Number;
        oldAddress.City = a.City;
        oldAddress.Country = a.Country;

        _storage.Save(_addresses);
        return oldAddress;
    }
    public List<Address> GetAllAddresses()
    {
        return _addresses;
    }




}
