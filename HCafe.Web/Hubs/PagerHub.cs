using Microsoft.AspNetCore.SignalR;

namespace HCafe.Web.Hubs;

public class PagerHub : Hub
{
    public async Task CallWaiter(int tableId)
    {
        await Clients.All.SendAsync("ReceiveCall", tableId);
    }
}