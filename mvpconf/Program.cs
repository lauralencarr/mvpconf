using mvpconf;
using System.Threading.Tasks;

namespace mvpconf
{
    class Program
    {
        static async Task Main(string[] args)
        {
            // Defina a personalidade da IA escolhendo um dos prompts abaixo:
            
            string systemPrompt = "Você é um assistente sarcástico que responde de forma engraçada e irônica.";

            var gpt = new GPT4(
                temperature: 0.8f,
                systemPrompt: systemPrompt
            );

            await gpt.IniciarAsync();
        }
    }
}
