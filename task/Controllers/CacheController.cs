using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/cache")]
public class CacheController : ControllerBase
{
    private static LRUCache _cache = new LRUCache(4); 


    [HttpGet]
    public IActionResult Get([FromQuery] int key)
    {
        int result = _cache.Get(key);
        return Ok(result);
    }

   
    [HttpPut]
    public IActionResult Put([FromQuery] int key, [FromQuery] int value)
    {
        _cache.Put(key, value);
        return Ok();
    }
}