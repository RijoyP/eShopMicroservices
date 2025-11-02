namespace BuildingBlocks.Exceptions
{
    public class NotFoundException : Exception
    {
        public NotFoundException(string message): base(message)
        {
        }
        public NotFoundException(string name, object key): base($"Enitity \"{name}\" ({key}) was not found")
        {
        }
    }
}
