namespace Business.Interfaces.Usuarios;

public interface ICurrentActor
{
    int UserId
    {
        get;
    }
    int BranchId
    {
        get;
    }
    bool IsAdministrator
    {
        get;
    }
    bool IsEmployee
    {
        get;
    }
    bool IsCustomer
    {
        get;
    }
}