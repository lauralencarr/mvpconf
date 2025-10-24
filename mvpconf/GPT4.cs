using Azure.AI.OpenAI;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace mvpconf
{
    internal class GPT4
    {
        // Cliente do Azure OpenAI para fazer chamadas à API
        private readonly AzureOpenAIClient _client;
        
        // Nome do modelo de deployment no Azure (ex: gpt-4o, gpt-35-turbo)
        private readonly string _deploymentName = "gpt-4o";
        
        // Histórico de mensagens da conversa (inclui mensagens do sistema, usuário e assistente)
        private readonly List<ChatMessage> _historico = new();
        
        // Controla a criatividade das respostas (0.0 = determinístico, 2.0 = muito criativo)
        private readonly float _temperature;

        /// <summary>
        /// Construtor da classe GPT4
        /// </summary>
        /// <param name="temperature">Temperatura para controlar a criatividade (0.0 a 2.0)</param>
        /// <param name="systemPrompt">Mensagem do sistema que define o comportamento e personalidade da IA</param>
        public GPT4(float temperature = 0.7f, string? systemPrompt = null)
        {
            // Conecta ao Azure OpenAI usando as credenciais configuradas
            _client = new ConfigConexaoAzure().Conectar();
            
            // Garante que a temperatura está entre 0.0 e 2.0
            _temperature = Math.Clamp(temperature, 0.0f, 2.0f);
            
            // Adiciona a mensagem do sistema ao histórico para definir o comportamento da IA
            if (!string.IsNullOrEmpty(systemPrompt))
                _historico.Add(new SystemChatMessage(systemPrompt));
        }

        /// <summary>
        /// Inicia o loop de conversação com o usuário
        /// </summary>
        public async Task IniciarAsync()
        {
            // Obtém o cliente de chat específico para o modelo deployado
            var chatClient = _client.GetChatClient(_deploymentName);
            
            Console.WriteLine($"Chat iniciado (temperatura: {_temperature})");
            Console.WriteLine("Digite 'sair' para encerrar\n");

            // Loop principal de conversação
            while (true)
            {
                Console.Write("> ");
                string? input = Console.ReadLine();

                // Verifica se o usuário quer encerrar o chat
                if (string.IsNullOrEmpty(input) || string.Equals(input, "sair", StringComparison.OrdinalIgnoreCase))
                    break;

                // Adiciona a mensagem do usuário ao histórico
                _historico.Add(new UserChatMessage(input));

                try
                {
                    // Configura as opções da chamada à API
                    var options = new ChatCompletionOptions
                    {
                        Temperature = _temperature
                    };

                    // Envia o histórico completo e recebe a resposta da IA
                    var response = await chatClient.CompleteChatAsync(_historico, options);
                    string resposta = response.Value.Content[0].Text;

                    // Adiciona a resposta da IA ao histórico
                    _historico.Add(new AssistantChatMessage(resposta));
                    Console.WriteLine($"\nGPT-4: {resposta}\n");
                }
                catch (Exception ex)
                {
                    // Captura e exibe erros de comunicação com a API
                    Console.WriteLine($"Erro: {ex.Message}");
                }
            }

            Console.WriteLine("Chat encerrado!");
        }
    }
}
