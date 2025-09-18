namespace Neighbors.Models
{
    public class Village
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public ICollection<House> Houses { get; set; }
    }
}
