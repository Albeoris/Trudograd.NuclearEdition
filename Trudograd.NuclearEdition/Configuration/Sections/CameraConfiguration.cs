using System;

namespace Trudograd.NuclearEdition
{
    [ConfigurationSection("Changes the behavior of the camera follow key.")]
    public sealed class CameraConfiguration
    {
        [ConfigurationValue("false", "[default] hold the key to follow the character (vanilla)")]
        [ConfigurationValue("true ", "press the key to toggle camera follow")]
        public Boolean ToggleFollow { get; set; } = false;
    }
}
