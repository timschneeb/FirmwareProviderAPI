using System.ComponentModel;

namespace FirmwareProviderAPI
{
    public enum Models
    {
        [Description("Unknown model")]
        Unknown,
        [Description("Galaxy Buds")]
        Buds,
        [Description("Galaxy Buds+")]
        BudsPlus,
        [Description("Galaxy Buds Live")]
        BudsLive,
        [Description("Galaxy Buds Pro")]
        BudsPro,
        [Description("Galaxy Buds2")]
        Buds2,
        [Description("Galaxy Buds2 Pro")]
        Buds2Pro,
        [Description("Galaxy Buds FE")]
        BudsFe,
        [Description("Galaxy Buds3")]
        Buds3,
        [Description("Galaxy Buds3 Pro")]
        Buds3Pro,
        [Description("Galaxy Buds3 FE")]
        Buds3Fe, 
        [Description("Galaxy Buds Core")]
        BudsCore,
        [Description("Galaxy Buds4")]
        Buds4,
        [Description("Galaxy Buds4 Pro")]
        Buds4Pro,
        [Description("Galaxy Buds On")]
        BudsOn
    }
}