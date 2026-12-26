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
public sealed class TableController : ControllerBase
{
    private const string AllItemsCacheKey = "all-table";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly ITableBusiness _tableBusiness;
    private readonly IMemoryCache _memoryCache;
    private readonly IDistributedCache _distributedCache;
    private readonly ILogger<ingredientController> _logger;

    public TableController(
        ITableBusiness tableBusiness,
        IMemoryCache memoryCache,
        IDistributedCache distributedCache,
        ILogger<ingredientController> logger)
    {
        _tableBusiness = tableBusiness;
        _memoryCache = memoryCache;
        _distributedCache = distributedCache;
        _logger = logger;
    }

    
    [HttpPost("create-table")]
    public async Task<ActionResult<TableModel>> CreateTable(
        [FromBody] TableModel model,
        CancellationToken cancellationToken)
    {
        model.tableid = _tableBusiness.Create(model);
        _memoryCache.Remove(AllItemsCacheKey);
        await _distributedCache.RemoveAsync($"table_{model.tableid}", cancellationToken);

        _logger.LogInformation(
            "Đã nhập thông tin bàn mới {tableid} - {Tablename}, số chỗ: {Tableize}",
            model.tableid,
            model.Tablename,
            model.Tablesize);
        return Ok(model);
    }

    [HttpPost("update-table")]
    public async Task<ActionResult<TableModel>> UpdateTable(
        [FromBody] TableModel model,
        CancellationToken cancellationToken)
    {
        if (model.tableid == Guid.Empty)
        {
            throw new ArgumentException("Mã bàn không được để trống.", nameof(model.tableid));
        }

        _tableBusiness.Update(model);
        _memoryCache.Remove(AllItemsCacheKey);
        await _distributedCache.RemoveAsync($"item_{model.tableid}", cancellationToken);

        _logger.LogInformation(
            "Đã cập nhật thông tin bàn {tableid} - {Tablename}, số chỗ: {Tableize}",
            model.tableid,
            model.Tablename,
            model.Tablesize);
        return Ok(model);
    }


    [HttpGet("get-all")]
    public ActionResult<IEnumerable<TableModel>> GetDatabAll()
    {
        if (_memoryCache.TryGetValue(AllItemsCacheKey, out List<TableModel>? items) && items is not null)
        {
            _logger.LogInformation("Memory cache hit cho danh sách xe");
            return Ok(items);
        }

        _logger.LogInformation("Memory cache miss cho danh sách xe");
        items = _tableBusiness.GetDataAll();
        var cacheOptions = new MemoryCacheEntryOptions()
            .SetAbsoluteExpiration(TimeSpan.FromMinutes(30))
            .SetSlidingExpiration(TimeSpan.FromMinutes(5));
        _memoryCache.Set(AllItemsCacheKey, items, cacheOptions);
        return Ok(items);
    }

    [HttpGet("get-by-id/{id}")]
    public async Task<ActionResult<TableModel>> GetById(
        string id,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(id))
        {
            throw new ArgumentException("Mã xe không được để trống.", nameof(id));
        }

        var cacheKey = $"item_{id}";
        var cachedData = await _distributedCache.GetStringAsync(cacheKey, cancellationToken);
        if (!string.IsNullOrWhiteSpace(cachedData))
        {
            _logger.LogInformation("Distributed cache hit cho xe {ItemId}", id);
            return Ok(JsonSerializer.Deserialize<TableModel>(cachedData, JsonOptions));
        }

        _logger.LogInformation("Distributed cache miss cho xe {ItemId}", id);
        var item = _tableBusiness.GetById(id)
            ?? throw new KeyNotFoundException($"Không tìm thấy xe có mã '{id}'.");

        await _distributedCache.SetStringAsync(
            cacheKey,
            JsonSerializer.Serialize(item, JsonOptions),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(1),
                SlidingExpiration = TimeSpan.FromMinutes(10)
            },
            cancellationToken);

        return Ok(item);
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