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

        agent.AdmsIdentifiers.Clear();

        if (!string.IsNullOrWhiteSpace(input.Uid))
        {
            var admsIdentifierUri = UriHelper.CreateUriForResource(agent.Uri, $"{AdmsIdentifier.RdfResourceName}_0");
            var admsIdentifier = agent.Model.CreateResource<AdmsIdentifier>(admsIdentifierUri);

            admsIdentifier.Notation = input.Uid;
            admsIdentifier.SchemaAgency = "UID";

            agent.AdmsIdentifiers.Add(admsIdentifier);
        }

        agent.ContactPoint ??= agent.Model.CreateResource<VCard>(UriHelper.CreateUriForResource(agent.Uri, VCard.RdfResourceName));
        agent.ContactPoint.MapFromVCardModel(input.ContactPoint);

        agent.Description.MapFromMultiLanguageModel(input.Description);
        agent.Identifier = input.Identifier;

        agent.Images.Clear();
        foreach (var image in input.Images)
        {
            agent.Images.Add(new UriRef(image.Uri));
        }

        agent.HomePage = string.IsNullOrWhiteSpace(input.HomePage) ? null : new UriRef(input.HomePage);
        agent.Name.MapFromMultiLanguageModel(input.Name);
        agent.PrefLabel.MapFromMultiLanguageModel(input.PrefLabel);

        agent.Spatial.Clear();
        foreach (var spatial in input.Spatial)
        {
            agent.Spatial.Add(spatial);
        }

        agent.SubOrganizationOf = input.SubOrganizationOf is null
            ? null
            : UriHelper.CreateUriForMainResource(Agent.RdfNamespace, Agent.RdfResourceName, input.SubOrganizationOf.Id);

        // ToDo: map Classification and SpatialCH (CodeInputModel.Code) once the code to vocabulary URI resolution is defined.
    }
}
