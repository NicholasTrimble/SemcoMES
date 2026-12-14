using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace SemcoMes.Hubs
{
    [Authorize]
    public class ShopFloorHub : Hub
    {
        public async Task JoinPlantGroup(string plantCode)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, plantCode.ToUpper());
        }
    }
}