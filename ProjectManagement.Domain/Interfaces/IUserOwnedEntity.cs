namespace ProjectManagement.Domain.Entities;

public interface IUserOwnedEntity
{
    Guid UserId { get; set; }
}
