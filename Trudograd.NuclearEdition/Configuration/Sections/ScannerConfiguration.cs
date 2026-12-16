using System;
using System.Collections.Generic;

namespace Trudograd.NuclearEdition
{
    [ConfigurationSection("Changes behavior when a character is holding a scanner in the main or belt slot.")]
    public sealed class ScannerConfiguration
    {
        [ConfigurationValue("0", "disables the green scanner wave ring")]
        [ConfigurationValue("10", "[default] vanilla wave brightness")]
        [ConfigurationValue("20", "wave alpha is multiplied by 2 (brighter than vanilla)")]
        public Int32 WaveBrightness { get; set; } = 10;

        [ConfigurationValue("false", "[default] scanner beep plays at its normal volume")]
        [ConfigurationValue("true ", "mutes the scanner loop beep")]
        public Boolean MuteSound { get; set; } = false;

        [ConfigurationValue("false", "[vanilla] empty containers will be highlighted")]
        [ConfigurationValue("true ", "[default] empty containers will not be highlighted")]
        public Boolean DoNotHighlightEmptyContainers { get; set; } = true;

        [ConfigurationValue("Trash Item 1; Trash Item 2", "semicolon-delimited list of localized item names that will not be highlighted")]
        public HashSet<String> DoNotHighlightItems { get; set; } = new HashSet<String>();
    }
}
