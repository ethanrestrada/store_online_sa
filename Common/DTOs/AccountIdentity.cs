namespace Common.DTOs;

public sealed record AccountIdentity(int Id, 
    string ActorType, 
    string Name,
    int? BranchId = null, 
    int? RoleId = null, 
    string? Role = null
);
