using BookFair.Core.Models;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Windows.Data;

namespace BookFair.WPF.Services
{
    public static class SortService
    {
        public static ListSortDirection Toggle(ListSortDirection? current)
            => current == ListSortDirection.Ascending ? ListSortDirection.Descending : ListSortDirection.Ascending;

        public static void ApplySort(ICollectionView view, string sortMemberPath, ListSortDirection direction)
        {
            if (view == null) return;

            using (view.DeferRefresh())
            {
                view.SortDescriptions.Clear();
                view.SortDescriptions.Add(new SortDescription(sortMemberPath, direction));
            }
        }

        public static IEnumerable<Visitor> SortVisitors(IEnumerable<Visitor> source, string sortColumn, ListSortDirection direction)
        {
            source ??= Enumerable.Empty<Visitor>();

            if (direction == ListSortDirection.Ascending)
            {
                return sortColumn switch
                {
                    "FirstName" => source.OrderBy(v => v.FirstName),
                    "LastName" => source.OrderBy(v => v.LastName),
                    "VisitorStatus" => source.OrderBy(v => v.VisitorStatus),
                    "Address" => source.OrderBy(v => $"{v.Address.City} {v.Address.Street} {v.Address.Number}"),
                    "MembershipNumberCard" => source.OrderBy(v => v.MembershipNumberCard)
                                                   .ThenBy(v => v.CurrentYearOfMembership),
                    _ => source.OrderBy(v => v.LastName)
                };
            }

            return sortColumn switch
            {
                "FirstName" => source.OrderByDescending(v => v.FirstName),
                "LastName" => source.OrderByDescending(v => v.LastName),
                "VisitorStatus" => source.OrderByDescending(v => v.VisitorStatus),
                "Address" => source.OrderByDescending(v => $"{v.Address.City} {v.Address.Street} {v.Address.Number}"),
                "MembershipNumberCard" => source.OrderByDescending(v => v.MembershipNumberCard)
                                               .ThenByDescending(v => v.CurrentYearOfMembership),
                _ => source.OrderByDescending(v => v.LastName)
            };
        }
    }
}