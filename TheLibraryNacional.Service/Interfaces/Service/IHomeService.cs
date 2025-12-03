using TheLibraryNacional.Service.ViewModels;

namespace TheLibraryNacional.Service.Interfaces.Service;

public interface IHomeService
{
    public Task<HomeVM> GetHomeVMAsync();
}
