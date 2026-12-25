using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using BLL;
using DAL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Model;
using Asp.Versioning;
using BBL;
using Microsoft.Extensions.Caching.Distributed;

namespace API.Controllers
{
    [ApiController]
    [ApiVersion("1.0")]
    [Route("api/[controller]")]
    [Route("api/v{version:apiVersion}/[controller]")]
    public class ModifierController : ControllerBase
    {
        private IModifierBusiness _modifierBusiness;
        private readonly IItemBusiness _checkBusiness;
        private readonly ILogger<ModifierController> _logger;
        private readonly IDistributedCache _distributedCache;
        public ModifierController(IModifierBusiness ModifierBusiness, IItemBusiness checkbusiness
            , ILogger<ModifierController> logger, IDistributedCache distributedCache)
        {
            _distributedCache = distributedCache;
            _modifierBusiness = ModifierBusiness;
            _checkBusiness = checkbusiness;
            _logger = logger;
        }

        [Route("createmodifier")]
        [HttpPost]
        public ModifierModel CreateItem(
        [FromBody] ModifierModel model)
        {
            if (model == null || model.itemid == Guid.Empty)
            {
                throw new ArgumentException("Menu Item ID cannot be empty.");
            }

            // Check against your database via your business layer
            var existingItem = _checkBusiness.GetDataByID(model.itemid.ToString());
            if (existingItem == null)
            {
                throw new KeyNotFoundException($"Menu Item with ID {model.itemid} does not exist.");
            }
            _modifierBusiness.Create(model, model.itemid);
            return model;
        }

        [Route("updatemodifier")]
        [HttpPost]
        public ModifierModel UpdateItem([FromBody] ModifierModel model)
        {
            if (model == null || model.modifierid == Guid.Empty)
            {
                throw new ArgumentException("Modifier ID cannot be empty.");
            }

            var existing = _modifierBusiness.GetDatabyID(model.modifierid.ToString());
            if (existing == null)
            {
                throw new KeyNotFoundException($"Modifier with ID {model.modifierid} does not exist.");
            }
            model.itemid = existing.itemid; // Không cho chuyển modifier sang món khác
            _modifierBusiness.Update(model);
            _distributedCache.Remove($"item_{model.itemid}");
            _logger.LogInformation("Đã cập nhật modifier {modifierid}", model.modifierid);
            return _modifierBusiness.GetDatabyID(model.modifierid.ToString());
        }

        [Route("get-by-id/{id}")]
        [HttpGet]
        public ModifierModel GetDatabyID(string id)
        {
            return _modifierBusiness.GetDatabyID(id)
                ?? throw new KeyNotFoundException($"Không tìm thấy modifier có mã '{id}'.");
        }
    }
}
