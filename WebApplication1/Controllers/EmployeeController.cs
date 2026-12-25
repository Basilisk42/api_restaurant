using Microsoft.AspNetCore.Mvc;
using BBL;
using Microsoft.Extensions.Caching.Memory;
using Asp.Versioning;
using Model;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class EmployeeController : ControllerBase
{
    private const string AllItemsCacheKey = "all-employee";
    private static readonly string[] Positions = { "admin", "waiter", "chef", "cashier", "out" };

    private readonly IEmployeeBusiness _employeeBusiness;
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<EmployeeController> _logger;

    public EmployeeController(
        IEmployeeBusiness employeeBusiness,
        IMemoryCache memoryCache,
        ILogger<EmployeeController> logger)
    {
        _employeeBusiness = employeeBusiness;
        _memoryCache = memoryCache;
        _logger = logger;
    }


    [HttpPost("create-employee")]
    public ActionResult<EmployeeModel> CreateEmployee([FromBody] EmployeeModel model)
    {
        if (string.IsNullOrWhiteSpace(model.epassword))
        {
            throw new ArgumentException("Mật khẩu không được để trống.", nameof(model.epassword));
        }
        CheckPosition(model.employeepos);

        model.employeeid = _employeeBusiness.Create(model);
        _memoryCache.Remove(AllItemsCacheKey);

        _logger.LogInformation(
            "Đã thêm nhân viên mới {employeeid} - {employeename}, vị trí: {employeepos}",
            model.employeeid,
            model.employeename,
            model.employeepos);
        model.epassword = null; // Không trả mật khẩu về client
        return Ok(model);
    }

    [HttpPost("update-employee")]
    public ActionResult<EmployeeModel> UpdateEmployee([FromBody] EmployeeModel model)
    {
        if (model.employeeid == Guid.Empty)
        {
            throw new ArgumentException("Mã nhân viên không được để trống.", nameof(model.employeeid));
        }
        CheckPosition(model.employeepos);

        // Để trống mật khẩu thì giữ nguyên mật khẩu cũ
        _employeeBusiness.Update(model);
        _memoryCache.Remove(AllItemsCacheKey);

        _logger.LogInformation(
            "Đã cập nhật nhân viên {employeeid} - {employeename}, vị trí: {employeepos}",
            model.employeeid,
            model.employeename,
            model.employeepos);
        model.epassword = null;
        return Ok(model);
    }


    [HttpGet("get-all")]
    public ActionResult<IEnumerable<EmployeeModel>> GetDatabAll()
    {
        if (_memoryCache.TryGetValue(AllItemsCacheKey, out List<EmployeeModel>? items) && items is not null)
        {
            _logger.LogInformation("Memory cache hit cho danh sách nhân viên");
            return Ok(items);
        }

        _logger.LogInformation("Memory cache miss cho danh sách nhân viên");
        items = _employeeBusiness.GetDataAll();
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(30))
            .SetSlidingExpiration(TimeSpan.FromMinutes(5));
        _memoryCache.Set(AllItemsCacheKey, items, cacheOptions);
        return Ok(items);
    }
    private static void CheckPosition(string employeepos)
    {
        if (!Positions.Contains(employeepos))
        {
            throw new ArgumentException($"Vị trí phải là một trong: {string.Join(", ", Positions)}.");
        }
    }
}
