using DynamicNamedParameters.Delegates;

namespace DynamicNamedParameters.Interfaces;

public interface IParameter
{
    public event MessageDelegate Error;
    public event MessageDelegate Problem;
    public event ValueChangedDelegate Changed;
    public event SettingsChangedDelegate SettingsChanged;

    public string Name { get; }
    public string Description { get; set; }

    public object ValueObj { get; set; }
    public object DefaultValueObj { get; set; }
    public IParameterSettings SettingsObj { get; set; }

    public bool IsEqualValue(object obj);
    public bool IsValidValue(object obj);

    public bool IsEqualSettings(IParameterSettings otherSettings);
}