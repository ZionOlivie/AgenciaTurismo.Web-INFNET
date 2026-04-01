using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace AgenciaTurismo.Web.Pages
{
    public class ViewNotesModel : PageModel
    {
        private readonly IWebHostEnvironment _environment;
        public ViewNotesModel(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        [BindProperty]
        public string NomeArquivo { get; set; } = string.Empty;
        [BindProperty]
        public string ConteudoNota { get; set; } = string.Empty;
        public List<string> ArquivosDisponiveis { get; set; } = new List<string>();
        public string? NotaSelecionada { get; set; }
        public string? ConteudoSelecionado { get; set; }

        public void OnGet(string? fileName)
        {
            string folderPath = Path.Combine(_environment.WebRootPath, "files");

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            var files = Directory.GetFiles(folderPath, "*.txt");
            foreach (var file in files)
            {
                ArquivosDisponiveis.Add(Path.GetFileName(file));
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                string filePath = Path.Combine(folderPath, fileName);
                if (System.IO.File.Exists(filePath))
                {
                    NotaSelecionada = fileName;
                    ConteudoSelecionado = System.IO.File.ReadAllText(filePath);
                }
            }
        }

        public IActionResult OnPost()
        {
            if (string.IsNullOrWhiteSpace(NomeArquivo) || string.IsNullOrWhiteSpace(ConteudoNota))
            {
                ModelState.AddModelError("", "O nome do arquivo e texto são obrigatórios");
                OnGet(null); // Recarrega a lista
                return Page();
            }

            string folderPath = Path.Combine(_environment.WebRootPath, "files");
            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
            }

            // Adiciona a extensão .txt se o usuário esquecer
            if (!NomeArquivo.EndsWith(".txt")) NomeArquivo += ".txt";

            string filePath = Path.Combine(folderPath, NomeArquivo);

            // Grava o arquivo fisicamente no HD
            System.IO.File.WriteAllText(filePath, ConteudoNota);

            // Recarrega a página limpando a URL
            return RedirectToPage("/ViewNotes");
        }
    }
}

