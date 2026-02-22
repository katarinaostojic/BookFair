using System;
using System.Collections.Generic;
using System.Linq;

namespace BookFair.WPF.Services
{
    public static class PagingService
    {
        public static int GetTotalPages(int itemCount, int pageSize)
        {
            if (pageSize <= 0) throw new ArgumentOutOfRangeException(nameof(pageSize));
            return Math.Max(1, (int)Math.Ceiling(itemCount / (double)pageSize));
        }

        // 0-based paginacija
        public static List<T> Page<T>(IEnumerable<T> items, ref int pageIndex, int pageSize, out int totalPages)
        {
            var list = items?.ToList() ?? new List<T>();
            totalPages = GetTotalPages(list.Count, pageSize);

            pageIndex = Math.Max(0, Math.Min(pageIndex, totalPages - 1));
            return list.Skip(pageIndex * pageSize).Take(pageSize).ToList();
        }
    }
}