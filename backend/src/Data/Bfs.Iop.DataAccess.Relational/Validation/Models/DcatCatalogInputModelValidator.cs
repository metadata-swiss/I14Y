using Bfs.Iop.DataAccess.Abstractions;
using Bfs.Iop.DataAccess.Relational.Validation.Extensions;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace Bfs.Iop.DataAccess.Relational.Validation.Models;

internal sealed class DcatCatalogInputModelValidator : AbstractValidator<DcatCatalogInputModel>
{
    public DcatCatalogInputModelValidator(IopDbContext dbContext)
    {
        RuleFor(x => x.DataServices)
            .MustContainOnlyDistinctIds();

        RuleFor(x => x.DataServices).Custom((models, context) =>
        {
            var dataservicesTenants = dbContext.DataServices
                .Include(d => d.Tenant)
                .Where(d => models.Select(ds => ds.Id).Contains(d.Id))
                .ToDictionary(d => d.Id, d => d.Tenant.Identifier);

            foreach (var idModel in models)
            {
                if (!dataservicesTenants.TryGetValue(idModel.Id, out var tenantIdentifier) || tenantIdentifier != context.InstanceToValidate.Tenant.Identifier)
                {
                    context.AddFailure($"A data service with the id '{idModel.Id}' does not exist or doesn't have the same tenant as the catalog.");
                }
            }
        });

        RuleFor(x => x.Datasets)
            .MustContainOnlyDistinctIds();

        RuleFor(x => x.Datasets).Custom((models, context) =>
        {
            var datasetsTenants = dbContext.Datasets
                .Include(d => d.Tenant)
                .Where(d => models.Select(ds => ds.Id).Contains(d.Id))
                .ToDictionary(d => d.Id, d => d.Tenant.Identifier);

            foreach (var idModel in models)
            {
                if (!datasetsTenants.TryGetValue(idModel.Id, out var tenantIdentifier) || tenantIdentifier != context.InstanceToValidate.Tenant.Identifier)
                {
                    context.AddFailure($"A dataset with the id '{idModel.Id}' does not exist or doesn't have the same tenant as the catalog.");
                }
            }
        });

        RuleFor(x => x.Description)
            .MustHaveAtLeastOneLanguageNotNullEmptyOrWhiteSpace();

        RuleFor(x => x.Publisher)
            .MustBeValidPublisherInput();

        RuleFor(x => x.ThemeTaxonomy)
            .Must(x => x.Distinct().Count() == x.Count())
            .WithMessage(_ => "The collection cannot contain repeated items.");

        RuleFor(x => x.Tenant.Identifier)
            .MustBeValidIdentifier();

        RuleFor(x => x.Title)
            .MustHaveAtLeastOneLanguageNotNullEmptyOrWhiteSpace();
    }
}
