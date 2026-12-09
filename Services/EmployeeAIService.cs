using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.Google;

namespace AIPractise_exercise.Services
{
    public class EmployeeAIService
    {
        private readonly Kernel kernel;
        public EmployeeAIService(Kernel _kernel)
        {
            kernel = _kernel;
        }
        public async Task<string> AskEmployeeQuestion(string question)
        {
            var chat = kernel.GetRequiredService<IChatCompletionService>();
            var prompt = $"""
                    You are an Employee Database AI Assistant.

                    Answer employee-related questions using the
                    available Employee plugin functions.
                    
                    Rules:
                    1. Never invent employee information.
                    2. Use database functions to retrieve information.
                    3. If an employee is not found, say so.
                    4. Do not generate SQL queries.
                    5. Do not modify employee records.
                    6. Return clear and concise answers.
                    
                    User Question:
                    {question}
                """;
            var executionSetting = new GeminiPromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };
            var result = await kernel.InvokePromptAsync(prompt, new KernelArguments(executionSetting));
            //var result = await kernel.InvokePromptAsync("Hello");
            return result.ToString();
        }
    }
}
