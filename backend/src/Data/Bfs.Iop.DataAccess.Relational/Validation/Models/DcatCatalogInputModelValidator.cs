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

        RuleForEach(x => x.DataServices)
           .Must((catalog, idModel) =>
           {
               var dataservice = dbContext.DataServices
                   .Include(d => d.Tenant)
                   .Where(x => x.Id == idModel.Id)
                   .FirstOrDefault();

               return dataservice is not null && catalog.Tenant.Identifier == dataservice.Tenant.Identifier;
           })
           .WithMessage((_, id) => $"A data service with the id '{id.Id}' does not exist or doesn't have the same tenant as the catalog.");

        RuleFor(x => x.Datasets)
            .MustContainOnlyDistinctIds();

        RuleForEach(x => x.Datasets)
            .Must((catalog, idModel) =>
            {
                var dataset = dbContext.Datasets
                    .Include(d => d.Tenant)
                    .Where(x => x.Id == idModel.Id)
                    .FirstOrDefault();

                return dataset is not null && catalog.Tenant.Identifier == dataset.Tenant.Identifier;
            })
            .WithMessage((_, id) => $"A dataset with the id '{id.Id}' does not exist or doesn't have the same tenant as the catalog.");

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
