using System.Collections.Generic;
using BookFair.Core.DAO;
using BookFair.Core.Models;

namespace BookFair.WPF.Controllers
{
    public class AppData
    {
        public AddressDAO AddressDAO { get; }
        public AuthorDAO AuthorDAO { get; }

        public AppData()
        {
            AddressDAO = new AddressDAO();
            AuthorDAO = new AuthorDAO(AddressDAO);
        }

        public List<Author> LoadAuthors()
        {
            return AuthorDAO.GetAllAuthors();
        }
    }
}
