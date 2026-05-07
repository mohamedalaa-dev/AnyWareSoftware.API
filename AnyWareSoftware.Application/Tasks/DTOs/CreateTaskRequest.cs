namespace AnyWareSoftware.Application.Tasks.DTOs
{
    public record CreateTaskRequest(string Title, string Description, string Priority);
    public record UpdateTaskStatusRequest(string Status);

    public record TaskResponse(
        Guid Id,
        string Title,
        string Description,
        string Status,
        string Priority,
        Guid UserId,
        DateTime CreatedAt,
        DateTime? UpdatedAt);
}
