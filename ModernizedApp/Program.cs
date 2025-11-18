using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();

var app = builder.Build();

// Serve default wwwroot static files (if any)
app.UseStaticFiles();

// Also serve static asset folders from the parent project so existing Images, Content, Scripts and Styles keep working
var parentRoot = Path.GetFullPath(Path.Combine(Directory.GetCurrentDirectory(), ".."));

var imagesPath = Path.Combine(parentRoot, "Images");
var contentPath = Path.Combine(parentRoot, "Content");
var scriptsPath = Path.Combine(parentRoot, "Scripts");
var stylesPath = Path.Combine(parentRoot, "Styles");
var fontsPath = Path.Combine(parentRoot, "Fonts");

if (Directory.Exists(imagesPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(imagesPath),
        RequestPath = "/Images"
    });
}
if (Directory.Exists(contentPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(contentPath),
        RequestPath = "/Content"
    });
}
if (Directory.Exists(scriptsPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(scriptsPath),
        RequestPath = "/scripts"
    });
}
if (Directory.Exists(stylesPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(stylesPath),
        RequestPath = "/Styles"
    });
}
if (Directory.Exists(fontsPath))
{
    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(fontsPath),
        RequestPath = "/Fonts"
    });
}

app.MapRazorPages();

app.Run();
