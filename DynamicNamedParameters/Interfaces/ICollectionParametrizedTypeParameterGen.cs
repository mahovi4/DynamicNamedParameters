namespace DynamicNamedParameters.Interfaces;

public interface ICollectionParametrizedTypeParameterGen<TV, TS> : IParameter
where TV : IParametrizedType, new()
where TS : IParameterSettings, new()
{
    public TV[] Value { get; set; }

    public TS Settings { get; }

    public bool IsValidElement(TV element);

    public bool AddElement(TV element);
    public bool RemoveElement(TV element);

    public bool IsEqualValue(TV[] value);
    public bool IsValidValue(TV[] newValue);

    public bool IsEqualSettings(TS settings);

    public TV[]? ValueFromObj(object obj);
    public TS? SettingsFromObj(object obj);
}