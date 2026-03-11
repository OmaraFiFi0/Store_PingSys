using MyRow = Task_PingSys.Administration.RoleRow;

namespace Task_PingSys.Administration;
public interface IRoleRetrieveHandler : IRetrieveHandler<MyRow> { }
public class RoleRetrieveHandler(IRequestContext context)
    : RetrieveRequestHandler<MyRow>(context), IRoleRetrieveHandler
{
}