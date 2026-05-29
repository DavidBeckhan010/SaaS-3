using MediatR;
using SaaS3.BuildingBlocks.Domain;

namespace SaaS3.Core.Application.Permissions.Queries;

public sealed record GetPermissionsQuery(string? Module) : IRequest<Result<List<PermissionItem>>>;

public sealed record PermissionItem(string Module, string Name, string Slug, string? Description);

public sealed class GetPermissionsHandler : IRequestHandler<GetPermissionsQuery, Result<List<PermissionItem>>>
{
    private static readonly List<PermissionItem> _permissions =
    [
        new("Core", "Visualizar Usuários", "users.view", "Listar e visualizar usuários"),
        new("Core", "Criar Usuários", "users.create", "Criar novos usuários"),
        new("Core", "Editar Usuários", "users.edit", "Editar usuários existentes"),
        new("Core", "Excluir Usuários", "users.delete", "Excluir usuários"),
        new("Core", "Visualizar Departamentos", "departments.view", "Listar e visualizar departamentos"),
        new("Core", "Gerenciar Departamentos", "departments.manage", "Criar, editar e excluir departamentos"),
        new("Core", "Visualizar Funções", "roles.view", "Listar e visualizar funções"),
        new("Core", "Gerenciar Funções", "roles.manage", "Criar, editar e excluir funções"),
        new("RH", "Visualizar Colaboradores", "employees.view", "Listar e visualizar colaboradores"),
        new("RH", "Gerenciar Colaboradores", "employees.manage", "CRUD completo de colaboradores"),
        new("RH", "Gerenciar Onboarding", "onboarding.manage", "Gerenciar processos de onboarding"),
        new("RH", "Aprovar Pré-cadastro", "preregistration.approve", "Aprovar pré-cadastros"),
        new("Workflow", "Visualizar Workflows", "workflows.view", "Listar e visualizar workflows"),
        new("Workflow", "Gerenciar Workflows", "workflows.manage", "Criar, editar e executar workflows"),
        new("Forms", "Gerenciar Formulários", "forms.manage", "CRUD de formulários"),
        new("Forms", "Visualizar Respostas", "forms.responses", "Visualizar respostas de formulários"),
        new("Assets", "Gerenciar Equipamentos", "assets.manage", "CRUD de equipamentos"),
        new("Assets", "Gerenciar Empréstimos", "assets.loans", "Gerenciar empréstimos"),
        new("Tasks", "Gerenciar Tarefas", "tasks.manage", "CRUD de tarefas"),
        new("Admin", "Acesso Total", "admin.full", "Acesso completo ao sistema"),
    ];

    public Task<Result<List<PermissionItem>>> Handle(GetPermissionsQuery request, CancellationToken ct)
    {
        var permissions = _permissions.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(request.Module))
            permissions = permissions.Where(p => p.Module == request.Module);

        return Task.FromResult(Result<List<PermissionItem>>.Success(permissions.ToList()));
    }
}
