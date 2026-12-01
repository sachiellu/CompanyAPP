using CompanyAPP.Controllers.Api;
using CompanyAPP.Services.Common;
using CompanyAPP.Services.Companies;
using CompanyAPP.Services.Employees;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Moq;

namespace CompanyAPP.Tests;

public class ExportSelectionTests
{
    [Fact]
    public async Task EmployeesExport_ShouldReject_WhenNoIds()
    {
        var store = new Mock<IUserStore<IdentityUser>>();
        var users = new Mock<UserManager<IdentityUser>>(
            store.Object, null, null, null, null, null, null, null, null);
        var controller = new EmployeesApiController(
            Mock.Of<IEmployeeService>(),
            Mock.Of<IEmployeeExcelService>(),
            Mock.Of<IEmailSender>(),
            Mock.Of<IConfiguration>(),
            users.Object);

        var empty = await controller.Export(new List<int>());
        var missing = await controller.Export(null);

        var emptyResult = Assert.IsType<BadRequestObjectResult>(empty);
        var missingResult = Assert.IsType<BadRequestObjectResult>(missing);
        Assert.Equal(400, emptyResult.StatusCode);
        Assert.Equal(400, missingResult.StatusCode);
    }

    [Fact]
    public async Task CompaniesExport_ShouldReject_WhenNoIds()
    {
        var controller = new CompaniesApiController(
            Mock.Of<ICompanyService>(),
            Mock.Of<IImageService>(),
            TestDb.CreateContext());

        var empty = await controller.Export(new List<int>());
        var missing = await controller.Export(null);

        Assert.IsType<BadRequestObjectResult>(empty);
        Assert.IsType<BadRequestObjectResult>(missing);
    }
}
