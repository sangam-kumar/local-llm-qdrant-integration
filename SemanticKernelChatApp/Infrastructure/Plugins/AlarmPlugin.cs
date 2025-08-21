using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernelChatApp.Infrastructure.Plugins;

/// <summary>
/// Class that represents a controllable alarm.
/// </summary>
public class AlarmPlugin
{
    private string _hour;

    public AlarmPlugin(string providedHour = "7:00 AM")
    {
        this._hour = providedHour;
    }

    [KernelFunction, Description("Set an alarm for a specific time")]
    public string SetAlarm([Description("The time to set the alarm (e.g., '8:00 AM', '6', '18:30')")] string time)
    {
        this._hour = time;
        return $"Alarm has been successfully set for {_hour}";
    }

    [KernelFunction, Description("Check what time the current alarm is set for")]
    public string GetCurrentAlarm()
    {
        return $"The alarm is currently set for {_hour}";
    }
}