namespace Neighbors.Dtos
{
    public class GraphResult
    {
        public NodeDto Root { get; set; }
        public List<NodeDto> Nodes { get; set; } = new List<NodeDto>();
        public List<EdgeDto> Edges { get; set; } = new List<EdgeDto>();
    }
}
