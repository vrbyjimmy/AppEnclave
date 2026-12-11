using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace AppEnclave;

public class TenantEnvironment : IWebHostEnvironment
{
    public string ApplicationName { get; set; } = null!;
    public string EnvironmentName { get; set; } = "Production";
    public string ContentRootPath { get; set; } = null!;
    public IFileProvider ContentRootFileProvider { get; set; } = null!;
    public string WebRootPath { get; set; } = null!;
    public IFileProvider WebRootFileProvider { get; set; } = null!;
}