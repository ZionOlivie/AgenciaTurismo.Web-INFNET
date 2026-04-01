using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages
{
    public class CreatePacoteModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;
        public CreatePacoteModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        [BindProperty]
        public PacoteTuristico Pacote { get; set; } = new PacoteTuristico();
        public void OnGet()
        {
        }
        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Se passou na validação, salva no banco
            _context.Pacotes.Add(Pacote);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Index");
        }
    }
}