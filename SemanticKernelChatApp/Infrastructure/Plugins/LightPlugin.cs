using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace SemanticKernelChatApp.Infrastructure.Plugins;

/// <summary>
/// Class that represents a controllable light bulb.
/// </summary>
[Description("Represents a controllable light bulb")]
public class LightPlugin
{
    private bool _turnedOn;

    public LightPlugin(bool turnedOn = false)
    {
        _turnedOn = turnedOn;
    }

    [KernelFunction, Description("Check if the light is currently on or off")]
    public string IsLightOn() => _turnedOn ? "The light is currently on" : "The light is currently off";

    [KernelFunction, Description("Turn on the light")]
    public string TurnOn() 
    { 
        _turnedOn = true;
        return "The light has been turned on successfully";
    }

    [KernelFunction, Description("Turn off the light")]
    public string TurnOff() 
    { 
        _turnedOn = false;
        return "The light has been turned off successfully";
    }

    [KernelFunction, Description("Get the current status of the light")]
    public string GetLightStatus()
    {
        return $"The light is currently {(_turnedOn ? "on" : "off")}";
    }
}