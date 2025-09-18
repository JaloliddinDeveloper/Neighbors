namespace Neighbors.Models
{
    public class Person
    {
        public int Id { get; set; }
        public string FullName { get; set; }
        public int Age { get; set; }
        public int HouseId { get; set; }
        public House House { get; set; }
    }
}