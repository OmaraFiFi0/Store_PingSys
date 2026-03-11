
namespace Task_PingSys;

public interface IDirectoryService
{
    AppServices.DirectoryEntry Validate(string username, string password);
}