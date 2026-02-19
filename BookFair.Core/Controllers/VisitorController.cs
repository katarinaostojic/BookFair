using BookFair.Core.DAO;
using BookFair.Core.Models;
using BookFair.Core.Observer;
using System.Collections.Generic;

namespace BookFair.Core.Controllers
{
    public class VisitorController
    {
        private readonly VisitorDAO _visitorDAO;
        private readonly AddressDAO _addressDAO;

        public VisitorController(VisitorDAO visitorDAO, AddressDAO addressDAO)
        {
            _visitorDAO = visitorDAO;
            _addressDAO = addressDAO;
        }

        public void Subscribe(IObserver observer) => _visitorDAO.Subscribe(observer);
        public void Unsubscribe(IObserver observer) => _visitorDAO.Unsubscribe(observer);

        public List<Visitor> GetAllVisitors() => _visitorDAO.getAllVisitors();

        public void AddVisitor(Visitor visitor, Address address)
        {
            var savedAddress = _addressDAO.AddAddress(address);
            visitor.AddressId = savedAddress.Id;
            _visitorDAO.AddVisitor(visitor);
        }

        public void UpdateVisitor(Visitor visitor, Address address)
        {
            _addressDAO.UpdateAddress(address);
            _visitorDAO.EditVisitor(visitor);
        }

        public void DeleteVisitor(int visitorId)
        {
            _visitorDAO.DeleteVisitor(visitorId);
        }
    }
}
