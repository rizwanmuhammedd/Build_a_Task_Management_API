using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("[controller]")]
public class TaskController : ControllerBase
{
    private readonly ITaskService _service;

    public TaskController(ITaskService service)
    {
        _service = service;
    }

    [Authorize(Roles = "Admin,User")]
    [HttpGet]
    public IActionResult GetAll() => Ok(_service.GetAll());

    [Authorize(Roles = "Admin,User")]
    [HttpGet("{id}")]
    public IActionResult GetById(int id) => Ok(_service.GetById(id));

    [Authorize(Roles = "Admin,User")]
    [HttpPost]
    public IActionResult Add(TaskItem task)
    {
        _service.Add(task);
        return Ok("Task Added");
    }

    [Authorize(Roles = "Admin,User")]
    [HttpPut]
    public IActionResult Update(TaskItem task)
    {
        _service.Update(task);
        return Ok("Updated");
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        _service.Delete(id);
        return Ok("Deleted");
    }
}
