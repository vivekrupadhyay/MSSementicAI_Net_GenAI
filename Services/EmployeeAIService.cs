using Microsoft.SemanticKernel;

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
                    7. Answer only what the user asks.
                    8. Do not reveal salary unless specifically asked.
                    9. Do not reveal email unless specifically asked.
                    10. Keep answers concise.
                    11. Do not provide additional employee information.
                    
                    User Question:
                    {question}
                """;
            var executionSetting = new PromptExecutionSettings
            {
                FunctionChoiceBehavior = FunctionChoiceBehavior.Auto()
            };
            FunctionResult result;
            try
            {
                result = await kernel.InvokePromptAsync(prompt, new KernelArguments(executionSetting));
            }
            catch (HttpOperationException ex)
            {
                // Surface Gemini's real error body instead of a bare "400 Bad Request"
                throw new InvalidOperationException(
                    $"Gemini returned {ex.StatusCode}: {ex.ResponseContent}", ex);
            }
            //var result = await kernel.InvokePromptAsync("Hello");
            return result.ToString();
        }
    }
}
