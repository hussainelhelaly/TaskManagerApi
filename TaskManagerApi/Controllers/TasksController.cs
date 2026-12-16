using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManagerApi.DTOs.Requests;
using TaskManagerApi.DTOs.Responses;
using TaskManagerApi.Services;

namespace TaskManagerApi.Controllers;

[Authorize]
[Route("api/[controller]")]
public class TasksController : ApiControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<ActionResult<PagedResponse<TaskResponse>>> GetAll([FromQuery] TaskQueryParameters query)
    {
        var tasks = await _taskService.GetMyTasksAsync(CurrentUserId, query);
        return Ok(tasks);
    }

    [HttpGet("report/status")]
    public async Task<ActionResult<List<TaskStatusReportItem>>> GetStatusReport()
    {
        var report = await _taskService.GetStatusReportAsync(CurrentUserId);
        return Ok(report);
    }


    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var result = await _taskService.GetByIdAsync(id, CurrentUserId);
        return result.IsSuccess ? Ok(result.Data) : Failure(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskRequest request)
    {
        var result = await _taskService.CreateAsync(request, CurrentUserId);
        if (!result.IsSuccess) return Failure(result);

        return CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateTaskRequest request)
    {
        var result = await _taskService.UpdateAsync(id, request, CurrentUserId);
        return result.IsSuccess ? Ok(result.Data) : Failure(result);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _taskService.DeleteAsync(id, CurrentUserId);
        return result.IsSuccess ? NoContent() : Failure(result);
    }
}