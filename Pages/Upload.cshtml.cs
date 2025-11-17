using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonalWebsiteTrial.Pages;

public class UploadModel : PageModel
{
    [BindProperty]
    public string? Name { get; set; }
    
    [BindProperty]
    public string? Subject { get; set; }
    
    [BindProperty]
    public string? Message { get; set; }
    
    [BindProperty]
    public IFormFile? File { get; set; }
    
    public string? StatusMessage { get; set; }

    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // TODO: Implement file upload logic here
        if (File != null && File.Length > 0)
        {
            // Example: Save file to a location
            // var filePath = Path.Combine("uploads", File.FileName);
            // using (var stream = new FileStream(filePath, FileMode.Create))
            // {
            //     await File.CopyToAsync(stream);
            // }
            StatusMessage = $"File '{File.FileName}' uploaded successfully!";
        }
        else
        {
            StatusMessage = "Message received. Thank you!";
        }

        return Page();
    }
}

