namespace DynamicNamedParameters.Interfaces;

public interface IParameterSettings
{
    public bool IsBased { get; }

    public bool Readonly { get; }

    public bool Calculated { get; }

    public void FromString(string value);

    public 
}