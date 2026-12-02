namespace Bfs.Iop.DataAccess.Abstractions
{
    public sealed record DcatCatalogModel
    {
        public IReadOnlyCollection<IdTitleModel> DataServices { get; init; } = [];

        public IReadOnlyCollection<IdTitleModel> Datasets { get; init; } = [];

        public required MultiLanguageModel Description { get; init; }

        public Guid Id { get; init; }

        public required IdentifierNameModel Publisher { get; init; }        

        public required SystemInfoModel System {  get; init; }
        
        public required AgentModel Tenant { get; init; }

        public IReadOnlyCollection<string> ThemeTaxonomy { get; init; } = [];

        public required MultiLanguageModel Title { get; init; }
    }
}
