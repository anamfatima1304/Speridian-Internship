namespace DependencyInjection.Options
{
    public class BookRepositoryOptions
    {
        public const string SectionName = "BookRepository";
        public bool EnableNewFormatter { get; set; }
        public string StoragePath { get; set; }
    }
}
