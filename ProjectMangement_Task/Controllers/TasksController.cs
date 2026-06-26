using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagement.Api.Extensions;
using ProjectManagement.Application.Common;
using ProjectManagement.Application.DTOs.Tasks;
using ProjectManagement.Application.Interfaces;

namespace ProjectManagement.Api.Controllers;

[ApiController]
[Authorize(Roles = "User")]
[Route("api")]
public class TasksController(ITaskService taskService) : ControllerBase
{
    [HttpPost("projects/{projectId:guid}/tasks")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status201Created)]
    public async Task<ActionResult<ApiResponse<TaskResponse>>> Create(Guid projectId, CreateTaskRequest request, CancellationToken cancellationToken)
    {
        var result = await taskService.CreateAsync(User.GetUserId(), projectId, request, cancellationToken);
        return CreatedAtAction(nameof(GetByProject), new { projectId }, ApiResponse<TaskResponse>.Ok(result, "Task created successfully."));
    }

    [HttpGet("projects/{projectId:guid}/tasks")]
    [ProducesResponseType(typeof(ApiResponse<IReadOnlyList<TaskResponse>>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<TaskResponse>>>> GetByProject(Guid projectId, CancellationToken cancellationToken)
    {
        var result = await taskService.GetByProjectAsync(User.GetUserId(), projectId, cancellationToken);
        return Ok(ApiResponse<IReadOnlyList<TaskResponse>>.Ok(result));
    }

    [HttpPatch("tasks/{taskId:guid}/status")]
    [ProducesResponseType(typeof(ApiResponse<TaskResponse>), StatusCodes.Status200OK)]
    public async Task<ActionResult<ApiResponse<TaskResponse>>> UpdateStatus(Guid taskId, UpdateTaskStatusRequest request, CancellationToken cancellationToken)
    {
        var result = await taskService.UpdateStatusAsync(User.GetUserId(), taskId, request, cancellationToken);
        return Ok(ApiResponse<TaskResponse>.Ok(result, "Task status updated successfully."));
    }

    [HttpDelete("tasks/{taskId:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Delete(Guid taskId, CancellationToken cancellationToken)
    {
        await taskService.DeleteAsync(User.GetUserId(), taskId, cancellationToken);
        return NoContent();
    }
}
