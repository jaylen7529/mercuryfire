using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/myofficeacpd")]
public class MyOfficeAcpdController : ControllerBase
{
    private readonly MyOfficeRepository _repo;

    public MyOfficeAcpdController(MyOfficeRepository repo)
    {
        _repo = repo;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _repo.GetAll());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(string id)
    {
        var data = await _repo.GetById(id);

        if (data == null)
            return NotFound();

        return Ok(data);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMyOfficeDto dto)
    {
        var id = await _repo.Create(dto);

        return Created($"/api/myofficeacpd/{id}", new { id });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, UpdateMyOfficeDto dto)
    {
        var result = await _repo.Update(id, dto);

        if (result == 0)
            return NotFound();

        return Ok();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var result = await _repo.Delete(id);

        if (result == 0)
            return NotFound();

        return NoContent();
    }
}