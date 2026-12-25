using Microsoft.AspNetCore.Mvc;
using model;
using BBL;
using Microsoft.Extensions.Caching.Distributed;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;
using Asp.Versioning;
using Model;

namespace api_restaurant_admin.Controllers;
[ApiController]
[ApiVersion("1.0")]
[Route("api/[controller]")]
[Route("api/v{version:apiVersion}/[controller]")]
public sealed class ingredientController : ControllerBase
{
    private const string AllItemsCacheKey = "all-ingredient";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly IingredientBusiness _ingredientBusiness;
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<ingredientController> _logger;

    public ingredientController(
        IingredientBusiness ingredientBusiness,
        IMemoryCache memoryCache,
        IDistributedCache distributedCache,
        ILogger<ingredientController> logger)
    {
        _ingredientBusiness = ingredientBusiness;
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
        _logger = logger;
    }


    [HttpPost("create-ingredient")]
    public async Task<ActionResult<ingredientModel>> Createingredient(
        [FromBody] ingredientModel model,
        CancellationToken cancellationToken)
    {
        model.ingredientid = _ingredientBusiness.Create(model);
        _memoryCache.Remove(AllItemsCacheKey);
        await _distributedCache.RemoveAsync($"ingredient_{model.ingredientid}", cancellationToken);

        _logger.LogInformation(
            "Đã nhập thông tin bàn mới {ingredientid} - {ingredientname}, số chỗ: {ingredientize}",
            model.ingredientid,
            model.ingredientname,
            model.ingredientquantity);
        return Ok(model);
    }

    [HttpGet("get-all")]
    public ActionResult<IEnumerable<ingredientModel>> GetDatabAll()
    {
        if (_memoryCache.TryGetValue(AllItemsCacheKey, out List<ingredientModel>? items) && items is not null)
        {
            _logger.LogInformation("Memory cache hit cho danh sách xe");
            return Ok(items);
        }

        _logger.LogInformation("Memory cache miss cho danh sách xe");
        items = _ingredientBusiness.GetDataAll();
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(30))
            .SetSlidingExpiration(TimeSpan.FromMinutes(5));
        _memoryCache.Set(AllItemsCacheKey, items, cacheOptions);
        return Ok(items);
    }

    //[HttpPost("search")]
    //public ActionResult<ResponseModel> Search([FromBody] Dictionary<string, object> formData)
    //{
    //    var page = GetRequiredInt(formData, "page");
    //    var pageSize = GetRequiredInt(formData, "pageSize");
    //    if (page < 1 || pageSize < 1)
    //    {
    //        throw new ArgumentException("page và pageSize phải lớn hơn 0.");
    //    }

    //    var itemGroupId = GetOptionalString(formData, "item_group_id");
    //    var itemName = GetOptionalString(formData, "item_name");
    //    var data = _itemBusiness.Search(
    //        page,
    //        pageSize,
    //        out var total,
    //        itemGroupId,
    //        itemName);

    //    return Ok(new ResponseModel
    //    {
    //        TotalItems = total,
    //        Data = data,
    //        Page = page,
    //        PageSize = pageSize
    //    });
    //}

    //private static int GetRequiredInt(IReadOnlyDictionary<string, object> data, string key)
    //{
    //    if (!data.TryGetValue(key, out var value) ||
    //        !int.TryParse(Convert.ToString(value), out var result))
    //    {
    //        throw new ArgumentException($"Trường '{key}' không hợp lệ.");
    //    }

    //    return result;
    //}

    //private static string GetOptionalString(IReadOnlyDictionary<string, object> data, string key) =>
    //    data.TryGetValue(key, out var value) ? Convert.ToString(value) ?? string.Empty : string.Empty;
}
