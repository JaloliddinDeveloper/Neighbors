using Microsoft.AspNetCore.Mvc;
using Neighbors.Brokers.Storages;
using Neighbors.Services;
using System;

namespace Neighbors.Controllers
{
    public class GraphController:Controller
    {
        private readonly GraphService graphService;
        private readonly StorageBroker storageBroker;

        public GraphController(
            GraphService graphService, 
            StorageBroker storageBroker)
        {
            this.graphService = graphService;
            this.storageBroker = storageBroker;
        }

        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Result(string username)
        {
            if (string.IsNullOrWhiteSpace(username))
            {
                ViewData["Text"] = "Iltimos username kiriting.";
                return View("Result");
            }

            var graph = await this.graphService.GetGraphByUsernameAsync(username.Trim());

            if (graph == null)
            {
                ViewData["Text"] = $"Foydalanuvchi topilmadi: {username}";
                return View("Result");
            }

            // build plain text
            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Root: {graph.Root.Username} (Id: {graph.Root.Id})");
            sb.AppendLine();
            sb.AppendLine("Nodes:");
            foreach (var n in graph.Nodes)
            {
                sb.AppendLine($"  {n.Id} - {n.Username}");
            }

            sb.AppendLine();
            sb.AppendLine("Edges (followerId -> followingId):");
            foreach (var e in graph.Edges)
            {
                sb.AppendLine($"  {e.FromId} -> {e.ToId}");
            }

            ViewData["Text"] = sb.ToString();
            return View("Result");
        }
    }
}
