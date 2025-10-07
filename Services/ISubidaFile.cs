using Microsoft.AspNetCore.Components.Forms;

namespace BlazorBienesRaices.Services
{
    public interface ISubidaFile
    {
        Task<string> SubirFile(IBrowserFile file);
        bool borrarFile(string nombreFile);
    }
}
