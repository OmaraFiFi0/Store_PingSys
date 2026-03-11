using MyRow = Task_PingSys.Administration.RoleRow;

namespace Task_PingSys.Administration;
public interface IRoleListHandler : IListHandler<MyRow> { }

public class RoleListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), IRoleListHandler
{
}