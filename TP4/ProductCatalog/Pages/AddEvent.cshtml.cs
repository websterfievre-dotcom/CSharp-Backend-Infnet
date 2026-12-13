using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace ProductCatalog.Pages;

public class AddEventModel : PageModel
{
    [BindProperty]
    [Required]
    public string Title { get; set; } = "";

    [BindProperty]
    public DateTime Date { get; set; } = DateTime.Today;

    [BindProperty]
    [Required]
    public string Location { get; set; } = "";

    public bool Submitted { get; private set; }

    private event Action<Event>? EventCreated;

    public AddEventModel()
    {
        EventCreated += e =>
            Console.WriteLine($"Evento criado: {e.Title}, {e.Date:d}, {e.Location}");
    }

    public void OnPost()
    {
        if (!ModelState.IsValid)
        {
            return;
        }

        var item = new Event
        {
            Title = Title,
            Date = Date,
            Location = Location
        };

        EventCreated?.Invoke(item);
        Submitted = true;
    }
}
