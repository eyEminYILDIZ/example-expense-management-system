using EEMS.Expense.Application.Temporary;
using Microsoft.EntityFrameworkCore;

namespace EEMS.Expense.Infrastructure.Persistence;

public class Seeder
{
    private static readonly Guid CommercialBank_TenantId = Guid.Parse("8e75b79b-72a0-45a6-9684-0491ba6310bc");
    private static readonly Guid TextileFactory_TenantId = Guid.Parse("8e75b79b-72a0-45a6-9684-0491ba6310bd");

    private static readonly Guid AdminRoleId = Guid.Parse("f1e2d3c4-b5a6-7890-1234-56789abcdef0");
    private static readonly Guid HrRoleId = Guid.Parse("a1b2c3d4-e5f6-7890-1234-56789abcdef1");
    private static readonly Guid PersonnelRoleId = Guid.Parse("b1c2d3e4-f5a6-7890-1234-56789abcdef2");

    private static readonly Guid CommercialBank_AdminUserId = Guid.Parse("d290f1ee-6c54-4b01-90e6-d701748f0851");
    private static readonly Guid TextileFactory_AdminUserId = Guid.Parse("d290f1ee-6c54-4b01-90e6-d701748f0852");
    private static readonly Guid CommercialBank_HrUserId = Guid.Parse("4e36a67c-20e8-4460-a3fb-c3a59a970368");
    private static readonly Guid TextileFactory_HrUserId = Guid.Parse("4e36a67c-20e8-4460-a3fb-c3a59a970369");
    private static readonly Guid CommercialBank_PersonnelUserId = Guid.Parse("b9868029-567c-42cb-99c4-76408be06e6b");
    private static readonly Guid TextileFactory_PersonnelUserId = Guid.Parse("b9868029-567c-42cb-99c4-76408be06e6c");

    private static readonly Guid CommercialBank_TravelCategoryId = Guid.Parse("1c2b3a4d-5e6f-7a8b-9c0d-1e2f3a4b5c6a");
    private static readonly Guid CommercialBank_SuppliesCategoryId = Guid.Parse("1c2b3a4d-5e6f-7a8b-9c0d-1e2f3a4b5c6c");
    private static readonly Guid CommercialBank_TrainingCategoryId = Guid.Parse("1c2b3a4d-5e6f-7a8b-9c0d-1e2f3a4b5c6b");
    private static readonly Guid CommercialBank_OtherCategoryId = Guid.Parse("1c2b3a4d-5e6f-7a8b-9c0d-1e2f3a4b5c6d");
    private static readonly Guid TextileFactory_TravelCategoryId = Guid.Parse("2c3b4a5d-6e7f-8a9b-0c1d-2e3f4a5b6c7a");
    private static readonly Guid TextileFactory_SuppliesCategoryId = Guid.Parse("2c3b4a5d-6e7f-8a9b-0c1d-2e3f4a5b6c7c");
    private static readonly Guid TextileFactory_TrainingCategoryId = Guid.Parse("2c3b4a5d-6e7f-8a9b-0c1d-2e3f4a5b6c7b");
    private static readonly Guid TextileFactory_OtherCategoryId = Guid.Parse("2c3b4a5d-6e7f-8a9b-0c1d-2e3f4a5b6c7d");


    public static async Task Seed(IExpenseDbContext _dbContext)
    {
        await SeedTenants(_dbContext);
        await SeedRoles(_dbContext);
        await SeedUsers(_dbContext);
        await SeedRoleBindings(_dbContext);
        await SeedCategories(_dbContext);
        await SeedExpenseRoots(_dbContext);
    }

    private static async Task SeedTenants(IExpenseDbContext _dbContext)
    {
        var tenants = new List<Tenant>()
        {
            new Tenant() { Id = CommercialBank_TenantId, Name = "Commercial Bank" },
            new Tenant() { Id = TextileFactory_TenantId, Name = "Textile Factory" }
        };

        var tenantsOnDb = await _dbContext.Tenants.IgnoreQueryFilters().ToListAsync();

        var missingTenants = tenants.Where(t => !tenantsOnDb.Any(dbT => dbT.Id == t.Id)).ToList();
        // Tenants
        if (missingTenants.Any())
        {
            _dbContext.Tenants.AddRange(missingTenants);
            await _dbContext.SaveChangesAsync();
        }
    }

    private static async Task SeedRoles(IExpenseDbContext _dbContext)
    {
        var roles = new List<Role>()
        {
            new Role() { Id = AdminRoleId, Name = Constants.AdminRole, Description="Administrator role with full access" },
            new Role() { Id = HrRoleId, Name = Constants.HrRole, Description="Human Resources role with HR related permissions" },
            new Role() { Id = PersonnelRoleId, Name = Constants.PersonnelRole, Description="Personnel role with limited access to personal data" }
        };

        var rolesOnDb = await _dbContext.Roles.IgnoreQueryFilters().ToListAsync();

        var missingRoles = roles.Where(r => !rolesOnDb.Any(dbR => dbR.Id == r.Id)).ToList();
        // Roles
        if (missingRoles.Any())
        {
            _dbContext.Roles.AddRange(missingRoles);
            await _dbContext.SaveChangesAsync();
        }
    }

    private static async Task SeedUsers(IExpenseDbContext _dbContext)
    {
        var users = new List<User>()
        {
            new User() {
                Id = CommercialBank_AdminUserId,
                TenantId = CommercialBank_TenantId,
                DisplayName = "CommercialBank Admin User",
                Email = "admin@commercialbank.com",
            },
            new User() {
                Id = CommercialBank_HrUserId,
                TenantId = CommercialBank_TenantId,
                DisplayName = "CommercialBank HR User", Email = "hr@commercialbank.com",
            },
            new User() {
                Id = CommercialBank_PersonnelUserId,
                TenantId = CommercialBank_TenantId,
                DisplayName = "CommercialBank Personnel User", Email = "personnel@commercialbank.com",
            },

            new User() {
                Id = TextileFactory_AdminUserId,
                TenantId = TextileFactory_TenantId,
                DisplayName = "TextileFactory Admin User", Email = "admin@textilefactory.com",
            },
            new User() {
                Id = TextileFactory_HrUserId,
                TenantId = TextileFactory_TenantId,
                DisplayName = "TextileFactory HR User", Email = "hr@textilefactory.com",
            },
            new User() {
                Id = TextileFactory_PersonnelUserId,
                TenantId = TextileFactory_TenantId,
                DisplayName = "TextileFactory Personnel User", Email = "personnel@textilefactory.com",
            }
        };

        var usersOnDb = await _dbContext.Users.IgnoreQueryFilters().ToListAsync();

        var missingUsers = users.Where(u => !usersOnDb.Any(dbU => dbU.Id == u.Id)).ToList();
        if (missingUsers.Any())
        {
            _dbContext.Users.AddRange(missingUsers);
            await _dbContext.SaveChangesAsync();
        }
    }

    private static async Task SeedRoleBindings(IExpenseDbContext _dbContext)
    {
        var roleBindings = new List<RoleBinding>()
        {
            new RoleBinding() {Id=Guid.Parse("7d78bf9d-f93d-48a8-b7c2-6aa7f32dd550"), UserId= CommercialBank_AdminUserId, TenantId = CommercialBank_TenantId,RoleId = PersonnelRoleId },
            new RoleBinding() {Id=Guid.Parse("acac4422-67e2-4c43-a3de-1c4db6b6acaa"), UserId= CommercialBank_AdminUserId, TenantId = CommercialBank_TenantId,RoleId = AdminRoleId },
            new RoleBinding() {Id=Guid.Parse("3df612eb-a8e2-4610-9c15-deed68983911"), UserId= CommercialBank_HrUserId, TenantId = CommercialBank_TenantId, RoleId = PersonnelRoleId },
            new RoleBinding() {Id=Guid.Parse("5dbf4728-1930-4cc3-8117-4ef083602ffc"), UserId= CommercialBank_HrUserId, TenantId = CommercialBank_TenantId, RoleId = HrRoleId },
            new RoleBinding() {Id=Guid.Parse("eaa58937-db0f-4b58-bfd3-01320b6706c8"), UserId= CommercialBank_PersonnelUserId, TenantId = CommercialBank_TenantId, RoleId = PersonnelRoleId },
            new RoleBinding() {Id=Guid.Parse("c83ba671-d0c5-41f2-afcf-0e20785a5d11"), UserId= TextileFactory_AdminUserId, TenantId = TextileFactory_TenantId, RoleId = PersonnelRoleId },
            new RoleBinding() {Id=Guid.Parse("3e6c4d9f-0eef-4667-ae4e-48a5ac165812"), UserId= TextileFactory_AdminUserId, TenantId = TextileFactory_TenantId, RoleId = AdminRoleId },
            new RoleBinding() {Id=Guid.Parse("1cf7f5c9-87a1-4f41-8f2a-091774e02536"), UserId= TextileFactory_HrUserId, TenantId = TextileFactory_TenantId, RoleId = PersonnelRoleId },
            new RoleBinding() {Id=Guid.Parse("eb7ab04a-c919-4a45-8f9d-310585052b8e"), UserId= TextileFactory_HrUserId, TenantId = TextileFactory_TenantId, RoleId = HrRoleId },
            new RoleBinding() {Id=Guid.Parse("a0bae516-76eb-4d8b-8a1d-cd3a95b2f6fc"), UserId= TextileFactory_PersonnelUserId, TenantId = TextileFactory_TenantId, RoleId = PersonnelRoleId }
        };

        var roleBindingsOnDb = await _dbContext.RoleBindings.IgnoreQueryFilters().ToListAsync();

        var missingRoleBindings = roleBindings.Where(rb => !roleBindingsOnDb.Any(dbRb => dbRb.Id == rb.Id)).ToList();
        if (missingRoleBindings.Any())
        {
            _dbContext.RoleBindings.AddRange(missingRoleBindings);
            await _dbContext.SaveChangesAsync();
        }
    }

    private static async Task SeedCategories(IExpenseDbContext _dbContext)
    {
        var categories = new List<Category>()
        {
            new Category() { Id = CommercialBank_TravelCategoryId, TenantId=CommercialBank_TenantId, Name = "Travel" },
            new Category() { Id = TextileFactory_TravelCategoryId, TenantId=TextileFactory_TenantId, Name = "Travel" },
            new Category() { Id = CommercialBank_SuppliesCategoryId, TenantId=CommercialBank_TenantId, Name = "Supplies" },
            new Category() { Id = TextileFactory_SuppliesCategoryId, TenantId=TextileFactory_TenantId, Name = "Supplies" },
            new Category() { Id = CommercialBank_TrainingCategoryId, TenantId=CommercialBank_TenantId, Name = "Training" },
            new Category() { Id = TextileFactory_TrainingCategoryId, TenantId=TextileFactory_TenantId, Name = "Training" },
            new Category() { Id = CommercialBank_OtherCategoryId, TenantId=CommercialBank_TenantId, Name = "Other" },
            new Category() { Id = TextileFactory_OtherCategoryId, TenantId=TextileFactory_TenantId, Name = "Other" },
        };

        var categoriesOnDb = await _dbContext.Categories.IgnoreQueryFilters().ToListAsync();

        var missingCategories = categories.Where(c => !categoriesOnDb.Any(dbC => dbC.Id == c.Id)).ToList();
        if (missingCategories.Any())
        {
            _dbContext.Categories.AddRange(missingCategories);
            await _dbContext.SaveChangesAsync();
        }
    }

    private static async Task SeedExpenseRoots(IExpenseDbContext _dbContext)
    {
        var expenseRoots = new List<ExpenseRoot>()
        {
            new ExpenseRoot() {
                Id = Guid.Parse("4f5a6b7c-8d9e-0f1a-2b3c-4d5e6f7a8b9c"),
                TenantId = CommercialBank_TenantId,
                Description = "Commercial Bank, Taxi travel expense",
                Amount= 220,
                Currency = Currency.TRY,
                RequestedById = CommercialBank_PersonnelUserId,
                CategoryId = CommercialBank_TravelCategoryId,
                ExpenseStatus = ExpenseStatus.Pending,
                RequestDate = DateTime.Parse("2026-12-01"),
                Approvals = new List<ExpenseApproval>()
                {
                    new ExpenseApproval() {
                        Id = Guid.NewGuid(),
                        ApprovalStatus = ApprovalStatus.Pending,
                        TenantId = CommercialBank_TenantId
                    }
                }
            },
            new ExpenseRoot() {
                Id = Guid.Parse("5a6b7c8d-9e0f-1a2b-3c4d-5e6f7a8b9c0d"),
                TenantId = TextileFactory_TenantId,
                Description = "Textile Factory, Taxi travel expense",
                Amount= 330,
                Currency = Currency.TRY,
                RequestedById = TextileFactory_PersonnelUserId,
                CategoryId = TextileFactory_TravelCategoryId,
                ExpenseStatus = ExpenseStatus.Pending,
                RequestDate = DateTime.Parse("2026-12-01"),
                Approvals = new List<ExpenseApproval>()
                {
                    new ExpenseApproval() {
                        Id = Guid.NewGuid(),
                        ApprovalStatus = ApprovalStatus.Pending,
                        TenantId = TextileFactory_TenantId
                    }
                }
            },
        };

        var expenseRootsOnDb = await _dbContext.ExpenseRoots.IgnoreQueryFilters().ToListAsync();

        var missingExpenseRoots = expenseRoots.Where(er => !expenseRootsOnDb.Any(dbEr => dbEr.Id == er.Id)).ToList();
        if (missingExpenseRoots.Any())
        {
            _dbContext.ExpenseRoots.AddRange(missingExpenseRoots);
            await _dbContext.SaveChangesAsync();
        }
    }
}