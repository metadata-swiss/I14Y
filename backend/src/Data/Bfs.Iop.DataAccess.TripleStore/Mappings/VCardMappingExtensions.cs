using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.TripleStore.Helpers;
using Bfs.Iop.DataAccess.TripleStore.Rdf;

namespace Bfs.Iop.DataAccess.TripleStore.Mappings;

internal static class VCardMappingExtensions
{
    public static void MapFromVCardModel(this VCard vCard, VCardModel? model)
    {
        ArgumentNullException.ThrowIfNull(vCard, nameof(vCard));
        
        if (model is null)
        {
            return;
        }

        vCard.HasEmail = model.HasEmail;
        vCard.HasTelephone = model.HasTelephone;
        vCard.Fn.MapFromMultiLanguageModel(model.Fn);
        vCard.Note.MapFromMultiLanguageModel(model.Note);

        if (model.HasAddress is null || model.HasAddress.IsContentNullOrWhiteSpace())
        {
            vCard.HasAddress = null;
        }
        else
        {
            vCard.HasAddress ??= vCard.Model.CreateResource<VCardAddress>(UriHelper.CreateUri(vCard.Uri, VCardAddress.RdfResourceName));
            vCard.HasAddress.MapFromMultiLanguageModel(model.HasAddress);
        }   
    }

    private static void MapFromMultiLanguageModel(this VCardAddress vCardAddress, MultiLanguageModel model)
    {
        // ToDo: Map all properties of VCardAddress from MultiLanguageModel
        vCardAddress.StreetAddress = model.De;
    }
}