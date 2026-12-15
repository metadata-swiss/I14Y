using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.TripleStore.Helpers;
using Bfs.Iop.DataAccess.TripleStore.Rdf;
using Semiodesk.Trinity;

namespace Bfs.Iop.DataAccess.TripleStore.Mappings;

internal static class AgentMappingExtensions
{
    public static void MapFromAgentInputModel(this Agent agent, AgentInputModel input)
    {
        ArgumentNullException.ThrowIfNull(agent, nameof(agent));
        ArgumentNullException.ThrowIfNull(input, nameof(input));

        agent.Identifier = input.Identifier;

        agent.ContactPoint ??= agent.Model.CreateResource<VCard>(UriHelper.CreateUri(agent.Uri, VCard.RdfResourceName));
        agent.ContactPoint.MapFromVCardModel(input.ContactPoint);

        agent.PrefLabel.MapFromMultiLanguageModel(input.PrefLabel);
        agent.Name.MapFromMultiLanguageModel(input.Name);
        agent.Description.MapFromMultiLanguageModel(input.Description);

        agent.HomePage = string.IsNullOrWhiteSpace(input.HomePage) ? null : new UriRef(input.HomePage);

        agent.SubOrganizationOf = input.SubOrganizationOf is null
            ? null
            : UriHelper.CreateUri(Agent.RdfNamespace, Agent.RdfResourceName, input.SubOrganizationOf.Id);

        agent.Images.Clear();
        foreach (var image in input.Images)
        {
            agent.Images.Add(new UriRef(image.Uri));
        }

        agent.Spatial.Clear();
        foreach (var spatial in input.Spatial)
        {
            agent.Spatial.Add(spatial);
        }

        agent.AdmsIdentifiers.Clear();
        
        if (!string.IsNullOrWhiteSpace(input.Uid))
        {
            var admsIdentifierUri = UriHelper.CreateUri(agent.Uri, $"{AdmsIdentifier.RdfResourceName}_0");
            var admsIdentifier = agent.Model.CreateResource<AdmsIdentifier>(admsIdentifierUri);

            admsIdentifier.Notation = input.Uid;
            admsIdentifier.SchemaAgency = "UID";

            agent.AdmsIdentifiers.Add(admsIdentifier);
        }

        // ToDo: map Classification and SpatialCH (CodeInputModel.Code) once the code to vocabulary URI resolution is defined.
    }
}
