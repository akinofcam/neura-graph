namespace NeuraGraph.Dto
{
    public class Dto2
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public DateTime Created { get; set; }
    }

    public class CreateDto2
    {
        public string Name { get; set; }
    }

    public class UpdateDto2
    {
        public string Name { get; set; }
    }
}
