using ClosedXML.Excel;
using CompanyAPP.Models;
using CompanyAPP.Services.Employees;

namespace CompanyAPP.Tests;

public class EmployeeExcelImportTests
{
    [Fact]
    public async Task Import_ShouldReportRowNumber_WhenEmailInvalid()
    {
        using var context = TestDb.CreateContext();
        context.Company.Add(new Company { Name = "示範廠商" });
        await context.SaveChangesAsync();

        using var stream = BuildSheet(("5919191", "121654", "示範廠商"));

        var service = new EmployeeExcelService(context, TestDb.CreateAuditMock().Object);
        var result = await service.ImportFromExcelAsync(stream);

        Assert.Equal(0, result.SuccessCount);
        var fail = Assert.Single(result.Reports);
        Assert.Equal(2, fail.RowNumber);
        Assert.Equal("5919191", fail.Name);
        Assert.Equal("121654", fail.Email);
        Assert.Contains("Email", fail.Message);
    }

    [Fact]
    public async Task Import_ShouldReportRowNumber_WhenCompanyMissing()
    {
        using var context = TestDb.CreateContext();
        using var stream = BuildSheet(("王小明", "ming@example.com", "不存在的公司"));

        var service = new EmployeeExcelService(context, TestDb.CreateAuditMock().Object);
        var result = await service.ImportFromExcelAsync(stream);

        Assert.Equal(0, result.SuccessCount);
        var fail = Assert.Single(result.Reports);
        Assert.Equal(2, fail.RowNumber);
        Assert.Contains("找不到公司", fail.Message);
    }

    private static MemoryStream BuildSheet(params (string name, string email, string company)[] rows)
    {
        var workbook = new XLWorkbook();
        var sheet = workbook.AddWorksheet("員工");
        sheet.Cell(1, 1).Value = "員工編號";
        sheet.Cell(1, 2).Value = "姓名";
        sheet.Cell(1, 3).Value = "職位";
        sheet.Cell(1, 4).Value = "Email";
        sheet.Cell(1, 5).Value = "所屬公司";
        for (var i = 0; i < rows.Length; i++)
        {
            var r = i + 2;
            sheet.Cell(r, 1).Value = "";
            sheet.Cell(r, 2).Value = rows[i].name;
            sheet.Cell(r, 3).Value = "職員";
            sheet.Cell(r, 4).Value = rows[i].email;
            sheet.Cell(r, 5).Value = rows[i].company;
        }

        var stream = new MemoryStream();
        workbook.SaveAs(stream);
        workbook.Dispose();
        stream.Position = 0;
        return stream;
    }
}
