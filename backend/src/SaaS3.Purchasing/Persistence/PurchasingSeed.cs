using Microsoft.EntityFrameworkCore;
using SaaS3.Purchasing.Domain.Entities;

namespace SaaS3.Purchasing.Persistence;

public static class PurchasingSeed
{
    public static async Task SeedAsync(PurchasingDbContext context)
    {
        await SeedAssetCategories(context);
        await SeedPurchaseCategories(context);
        await SeedApprovalRules(context);
    }

    private static async Task SeedAssetCategories(PurchasingDbContext context)
    {
        if (await context.AssetCategories.AnyAsync())
            return;

        var categories = new List<AssetCategory>
        {
            new() { Name = "Informática", Slug = "informatica", Description = "Computadores, notebooks, monitores, periféricos" },
            new() { Name = "Mobiliário", Slug = "mobiliario", Description = "Cadeiras, mesas, armários, estantes" },
            new() { Name = "Telefonia", Slug = "telefonia", Description = "Celulares, tablets, acessórios" },
            new() { Name = "Equipamentos", Slug = "equipamentos", Description = "Equipamentos industriais e específicos" },
            new() { Name = "Veículos", Slug = "veiculos", Description = "Automóveis, motocicletas" },
        };

        context.AssetCategories.AddRange(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedPurchaseCategories(PurchasingDbContext context)
    {
        if (await context.PurchaseCategories.AnyAsync())
            return;

        var categories = new List<PurchaseCategory>
        {
            new() { Name = "Material de Escritório", Slug = "material-escritorio", Description = "Papelaria, canetas, toner" },
            new() { Name = "Tecnologia", Slug = "tecnologia", Description = "Computadores, software, licenças" },
            new() { Name = "Móveis", Slug = "moveis", Description = "Cadeiras, mesas, armários" },
            new() { Name = "Limpeza", Slug = "limpeza", Description = "Produtos de limpeza e higiene" },
            new() { Name = "Alimentação", Slug = "alimentacao", Description = "Gêneros alimentícios para copa" },
            new() { Name = "Manutenção", Slug = "manutencao", Description = "Peças, ferramentas, serviços" },
        };

        context.PurchaseCategories.AddRange(categories);
        await context.SaveChangesAsync();
    }

    private static async Task SeedApprovalRules(PurchasingDbContext context)
    {
        if (await context.PurchaseApprovalRules.AnyAsync())
            return;

        var rules = new List<PurchaseApprovalRule>
        {
            new()
            {
                Name = "Até R$ 5.000 — Gerente",
                MinAmount = 0,
                MaxAmount = 5000,
                RequiredRoleId = "manager",
                Order = 1,
            },
            new()
            {
                Name = "R$ 5.000 a R$ 50.000 — Diretor",
                MinAmount = 5000,
                MaxAmount = 50000,
                RequiredRoleId = "rh-manager",
                Order = 2,
            },
            new()
            {
                Name = "Acima de R$ 50.000 — CFO",
                MinAmount = 50000,
                MaxAmount = 999999999,
                RequiredRoleId = "admin",
                Order = 3,
            },
        };

        context.PurchaseApprovalRules.AddRange(rules);
        await context.SaveChangesAsync();
    }
}
