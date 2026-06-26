using ProjectManagement.Domain.Enums;

namespace ProjectManagement.Application.DTOs.Tasks;

public record UpdateTaskStatusRequest(ProjectTaskStatus Status);
