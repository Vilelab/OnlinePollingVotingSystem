using Microsoft.AspNetCore.SignalR;
using OnlinePollingVotingSystem.Models;

namespace OnlinePollingVotingSystem.Hubs
{
    public class VoteHub : Hub
    {
        public async Task BroadcastVoteUpdate(int pollId, List<Option> options)
        {
            await Clients.All.SendAsync("ReceiveVoteUpdate", pollId, options);
        }
    }
}
