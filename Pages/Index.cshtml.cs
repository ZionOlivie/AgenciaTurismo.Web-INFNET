using AgenciaTurismo.Web.Data;
using AgenciaTurismo.Web.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace AgenciaTurismo.Web.Pages
{
    public class IndexModel : PageModel
    {
        private readonly AgenciaTurismoContext _context;

        public IndexModel(AgenciaTurismoContext context)
        {
            _context = context;
        }

        public List<PacoteTuristico> Pacotes { get; set; } = new List<PacoteTuristico>();

        public async Task OnGetAsync()
        {
            Pacotes = await _context.Pacotes.ToListAsync();
        }
    }
}
