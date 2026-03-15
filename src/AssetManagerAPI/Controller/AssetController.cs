using AssetManagerAPI.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace AssetManagerAPI.Controller
{
  [Route("api/[controller]")]
  [ApiController]
  public class AssetController : ControllerBase
  {
    private readonly List<Asset> _assets = [
      new (){ Id = 1, Name = "Asset 1", Description = "Asset 1", Type = "Type 1", Price = 100, SerialNumber = "123456", Status = AssetStatus.Available },
      new (){ Id = 2, Name = "Asset 2", Description = "Asset 2", Type = "Type 2", Price = 200, SerialNumber = "123456", Status = AssetStatus.Available }
    ];
    [HttpGet()]
    public async Task<ActionResult<List<Asset>>> GetAssets()
    {
      return await Task.FromResult(Ok(_assets));
    }

  }
}
