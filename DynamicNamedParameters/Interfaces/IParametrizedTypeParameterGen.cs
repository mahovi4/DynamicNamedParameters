namespace DynamicNamedParameters.Interfaces;

public interface IParametrizedTypeParameterGen<TV, TS> : IParameter
where TV : IParametrizedType, new()
where TS : IParameterSettings, new()
{
    public TV Value { get; set; }

    public TV DefaultValue { get; set; }

    public TS Settings { get; }

    public bool IsEqualValue(TV value);
    public bool IsValidValue(TV newValue);

    public bool IsEqualSettings(TS settings);

    public TV ValueFromObj(object obj);
    public TS SettingsFromObj(object obj);
}