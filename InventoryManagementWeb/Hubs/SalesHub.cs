using Microsoft.AspNetCore.SignalR;
using System.Threading.Tasks;

namespace InventoryManagementWeb.Hubs
{
    public class SalesHub : Hub
    {
        public async Task SendSalesUpdate(decimal totalSales)
        {
            await Clients.All.SendAsync("ReceiveSalesUpdate", totalSales);
        }
    }
}
