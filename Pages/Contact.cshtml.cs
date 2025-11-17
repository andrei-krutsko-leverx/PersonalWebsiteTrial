using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace PersonalWebsiteTrial.Pages;

public class ContactModel : PageModel
{
    [BindProperty]
    public string? Name { get; set; }
    
    [BindProperty]
    public string? Email { get; set; }
    
    [BindProperty]
    public string? MessageText { get; set; }
    
    public string? StatusMessage { get; set; }

    public void OnGet()
    {
    }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid)
        {
            return Page();
        }

        // TODO: Implement email sending logic here
        StatusMessage = "Your message has been received. Thank you for contacting us!";
        
        return Page();
    }
}

