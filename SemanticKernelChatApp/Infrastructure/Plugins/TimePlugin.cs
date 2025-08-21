using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernelChatApp.Infrastructure.Plugins;

/// <summary>
/// Simple plugin that just returns the time.
/// </summary>
public class TimePlugin
{
    [KernelFunction, Description("Get the current date and time")]
    public string GetCurrentTime()
    {
        System.Console.WriteLine("Time Plugin called");
        return $"Akhil The current time is {DateTimeOffset.Now:MMMM dd, yyyy h:mm tt}";
    }
}