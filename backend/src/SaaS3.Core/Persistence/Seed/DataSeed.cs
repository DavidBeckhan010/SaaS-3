using Microsoft.EntityFrameworkCore;
using SaaS3.Core.Domain.Entities;
using SaaS3.Core.Infrastructure.Auth;

namespace SaaS3.Core.Persistence.Seed;

public static class DataSeed
{
    public static async Task SeedAsync(CoreDbContext context)
    {
        await SeedRoles(context);
        await SeedDepartments(context);
        await SeedAdminUser(context);
        await context.SaveChangesAsync();
    }

    private static async Task SeedRoles(CoreDbContext context)
    {
        if (await context.Roles.AnyAsync())
            return;

        var roles = new List<Role>
        {
            new() { Name = "Administrador", Slug = "admin", Description = "Acesso total ao sistema", IsSystem = true },
            new() { Name = "Gestor RH", Slug = "rh-manager", Description = "Gestão do departamento de RH" },
            new() { Name = "Analista RH", Slug = "rh-analyst", Description = "Tarefas operacionais de RH" },
            new() { Name = "Gerente", Slug = "manager", Description = "Gestão de equipe" },
            new() { Name = "Colaborador", Slug = "employee", Description = "Colaborador comum" },
        };

        context.Roles.AddRange(roles);
        await context.SaveChangesAsync();
    }

    private static async Task SeedDepartments(CoreDbContext context)
    {
        if (await context.Departments.AnyAsync())
            return;

        var departments = new List<Department>
        {
            new() { Name = "Administração", Slug = "administration", Description = "Administração da empresa" },
            new() { Name = "Recursos Humanos", Slug = "human-resources", Description = "Departamento de RH" },
            new() { Name = "Tecnologia", Slug = "technology", Description = "Departamento de TI" },
            new() { Name = "Financeiro", Slug = "finance", Description = "Departamento financeiro" },
            new() { Name = "Operações", Slug = "operations", Description = "Departamento de operações" },
        };

        context.Departments.AddRange(departments);
        await context.SaveChangesAsync();
    }

    private static async Task SeedAdminUser(CoreDbContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var adminRole = await context.Roles.FirstAsync(r => r.Slug == "admin");
        var adminDept = await context.Departments.FirstAsync(d => d.Slug == "administration");

        // Get or create default tenant
        var defaultTenant = await context.Tenants.FirstOrDefaultAsync(t => t.Slug == "default");
        if (defaultTenant is null)
        {
            defaultTenant = new Tenant
            {
                Name = "Default Company",
                Slug = "default",
                IsActive = true,
            };
            context.Tenants.Add(defaultTenant);
            await context.SaveChangesAsync();
        }

        var hasher = new PasswordHasher();

        var admin = new User
        {
            Name = "System Administrator",
            Email = "admin@saas3.com",
            PasswordHash = hasher.Hash("Admin@123"),
            IsActive = true,
            RoleId = adminRole.Id,
            DepartmentId = adminDept.Id,
            TenantId = defaultTenant.Id,
        };

        context.Users.Add(admin);
    }
}
