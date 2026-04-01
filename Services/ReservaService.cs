using AgenciaTurismo.Web.Models;
using System.Diagnostics;

namespace AgenciaTurismo.Web.Services
{
    public delegate decimal CalculateDelegate(decimal precoOriginal);
    public class ReservaService
    {
        // alerta de limite
        public event Action<string>? CapacityReached;

        public void LogToConsole(string mensagem) => Console.WriteLine($"[LOG CONSOLE]: {mensagem}");
        public void LogToMemory(string mensagem) => Debug.WriteLine($"[LOG MEMORY]: {mensagem}");
        public void LogToFile(string mensagem)
        {
            string path = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "files", "log.txt");
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            File.AppendAllText(path, $"[LOG FILE] {DateTime.Now}: {mensagem}\n");
        }
   
        // teste
        public void ProcessarTentativaDeReserva(PacoteTuristico pacote, int qtdPessoas)
        {
            Action<string> logger = LogToConsole;
            logger += LogToMemory;
            logger += LogToFile;

            logger($"Iniciando tentativa de reserva para o pacote '{pacote.Titulo}' ({qtdPessoas} pessoas)");

            int ocupacaoAtual = pacote.Reservas.Sum(r => r.QuantidadeParticipantes);

            if (ocupacaoAtual + qtdPessoas > pacote.CapacidadeMaxima)
            {
                // Dispara o evento avisando que lotou
                CapacityReached?.Invoke($"ALERTA: A reserva de {qtdPessoas} vagas ultrapassa o limite do pacote '{pacote.Titulo}' (Restam {pacote.CapacidadeMaxima - ocupacaoAtual} vagas).");
                logger("Falha: Capacidade do pacote excedeu");
                return;
            }

            logger("Vagas disponíveis, a reserva pode prosseguir");
        }
        //desconto
        public decimal AplicarDesconto(decimal precoBase, CalculateDelegate metodoDesconto)
        {
            return metodoDesconto(precoBase);
        }
        public Func<int, decimal, decimal> CalcularValorTotal = (qtdParticipantes, precoPacote) => qtdParticipantes * precoPacote;
    }
}