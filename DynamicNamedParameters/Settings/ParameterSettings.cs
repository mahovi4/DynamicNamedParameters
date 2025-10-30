using DynamicNamedParameters.Conversion;
using DynamicNamedParameters.Interfaces;

namespace DynamicNamedParameters.Settings;

public abstract class ParameterSettings : IParameterSettings
{
    public bool IsBased { get; set; }
    public bool Readonly { get; set; }
    public bool Calculated { get; set; }

    protected ParameterSettings()
    {
        IsBased = false;
        Readonly = false;
        Calculated = false;
    }

    public override int GetHashCode()
    {
        return ToString().GetHashCode();
    }

    public override bool Equals(object? obj)
    {
        return obj is ParameterSettings<T> settings && 
               settings.GetHashCode().Equals(GetHashCode());
    }

    public override string ToString()
    {
        return this.SettingsToString();
    }

    public virtual void FromString(string value)
    {
        var props = value.SettingsPropsPars();

        foreach (var prop in props)
        {
            switch (prop.Key)
            {
                case "IsBased":
                    IsBased = prop.Value.Equals("true");
                    break;
                case "Readonly":
                    Readonly = prop.Value.Equals("true");
                    break;
                case "Calculated":
                    Calculated = prop.Value.Equals("true");
                    break;
            }
        }
    }
}