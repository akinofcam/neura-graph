namespace NeuraGraph.Dto
{
    public class Dto32
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DateTime Created { get; set; }
    }

    public class CreateDto32
    {
        public string Name { get; set; }
    }

    public class UpdateDto32
    {
        public string Name { get; set; }
    }
}
