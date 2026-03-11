using MyRow = Task_PingSys.Administration.LanguageRow;

namespace Task_PingSys.Administration;
public interface ILanguageListHandler : IListHandler<MyRow> { }

public class LanguageListHandler(IRequestContext context)
    : ListRequestHandler<MyRow>(context), ILanguageListHandler
{
}