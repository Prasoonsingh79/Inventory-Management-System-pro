using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InventoryManagementWeb.Data;
using Microsoft.EntityFrameworkCore;
using InventoryManagementWeb.ViewModels;

namespace InventoryManagementWeb.Services
{
    public class SalesService
    {
        private readonly ApplicationDbContext _context;

        public SalesService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<decimal> GetTotalSalesAsync()
        {
            // Get all invoices with their items
            var invoices = await _context.Invoices
                .Include(i => i.InvoiceItems)
                .ToListAsync();

            // Calculate and return total sales
            return invoices.Sum(i => i.TotalPrice);
        }

        public async Task<List<DailySalesViewModel>> GetDailySalesAsync()
        {
            // First, get all invoices with their items
            var invoices = await _context.Invoices
                .Include(i => i.InvoiceItems)
                .ToListAsync();

            // Then perform the grouping and calculations in memory
            var dailySales = invoices
                .GroupBy(i => i.Date.Date)
                .Select(g => new DailySalesViewModel
                {
                    Date = g.Key,
                    TotalSales = g.Sum(i => i.TotalPrice),
                    InvoiceCount = g.Count()
                })
                .OrderByDescending(d => d.Date)
                .ToList();

            return dailySales;
        }
    }
}
