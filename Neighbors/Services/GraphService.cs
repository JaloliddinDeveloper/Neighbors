using Microsoft.EntityFrameworkCore;
using Neighbors.Brokers.Storages;
using Neighbors.Dtos;
using System;

namespace Neighbors.Services
{
    public class GraphService
    {
        private readonly StorageBroker storageBroker;

        public GraphService(StorageBroker storageBroker)
        {
            this.storageBroker = storageBroker;
        }

        public async Task<GraphResult> GetGraphByUsernameAsync(string username)
        {
            var rootUser = await this.storageBroker.Users.FirstOrDefaultAsync(u => u.Username == username);
            if (rootUser == null) return null;

            var result = new GraphResult
            {
                Root = new NodeDto { Id = rootUser.Id, Username = rootUser.Username }
            };

            var visited = new HashSet<int>();
            var queue = new Queue<int>();

            visited.Add(rootUser.Id);
            queue.Enqueue(rootUser.Id);

            var allUsers = await this.storageBroker.Users.AsNoTracking().ToListAsync();
            var allFollows = await this.storageBroker.Follows.AsNoTracking().ToListAsync();

            var userDict = allUsers.ToDictionary(u => u.Id, u => u);

            result.Nodes.Add(new NodeDto { Id = rootUser.Id, Username = rootUser.Username });

            while (queue.Count > 0)
            {
                var currentId = queue.Dequeue();

                var followings = allFollows.Where(f => f.FollowerId == currentId).ToList();
                foreach (var f in followings)
                {
                    result.Edges.Add(new EdgeDto { FromId = f.FollowerId, ToId = f.FollowingId });

                    if (!visited.Contains(f.FollowingId))
                    {
                        visited.Add(f.FollowingId);
                        queue.Enqueue(f.FollowingId);
                        if (userDict.TryGetValue(f.FollowingId, out var u))
                            result.Nodes.Add(new NodeDto { Id = u.Id, Username = u.Username });
                    }
                }

                var followers = allFollows.Where(f => f.FollowingId == currentId).ToList();
                foreach (var f in followers)
                {
                    result.Edges.Add(new EdgeDto { FromId = f.FollowerId, ToId = f.FollowingId });

                    if (!visited.Contains(f.FollowerId))
                    {
                        visited.Add(f.FollowerId);
                        queue.Enqueue(f.FollowerId);
                        if (userDict.TryGetValue(f.FollowerId, out var u))
                            result.Nodes.Add(new NodeDto { Id = u.Id, Username = u.Username });
                    }
                }
            }

            result.Nodes = result.Nodes.GroupBy(n => n.Id).Select(g => g.First()).ToList();

            result.Edges = result.Edges
                .GroupBy(e => (e.FromId, e.ToId))
                .Select(g => g.First())
                .ToList();

            return result;
        }
    }
}
