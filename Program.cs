using System;
using System.ClientModel;
using OpenAI;
using OpenAI.Chat;
using System.Collections.Generic;
using System.Threading.Tasks;

class Program 
{
    static async Task Main(string[] args)
    {
        // 1. Setup endpoint pointing to local Ollama instance
        // Note: Ollama provides an OpenAI-compatible API at /v1
        Uri endpoint = new Uri("http://localhost:11434/v1");
        
        // 2. Configure client options to use the local endpoint
        var options = new OpenAIClientOptions { Endpoint = endpoint };
        
        // 3. Initialize the OpenAIClient
        // A dummy API key is required by the SDK but ignored by Ollama
        var client = new OpenAIClient(new ApiKeyCredential("dummy-key"), options);
        
        // 4. Get the chat client for the specific model running in Ollama
        var chatClient = client.GetChatClient("llama3.2");

        // 5. Prepare the conversation messages
        var messages = new List<ChatMessage>
        {
            new SystemChatMessage("You are a concise and helpful assistant."),
            new UserChatMessage("Hello! Can you briefly introduce yourself?")
        };

        Console.WriteLine("Sending message to locally running Ollama (llama3.2)...");
        
        try
        {
            // 6. Send the message and get response
            var completion = await chatClient.CompleteChatAsync(messages);

            Console.WriteLine("\n--- Response ---");
            Console.WriteLine(completion.Value.Content[0].Text);
            Console.WriteLine("----------------");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"\nError connecting to Ollama: {ex.Message}");
            Console.WriteLine("Please ensure that Ollama is running and 'llama3.2' model is pulled (run: 'ollama run llama3.2').");
        }
    }
}
