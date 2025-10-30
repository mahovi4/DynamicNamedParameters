using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Delegates;
using DynamicNamedParameters.Interfaces;
using DynamicNamedParameters.Settings;

namespace DynamicNamedParameters.Parameters;

public class ParametrizedTypeParameter<TV> 
    : IParametrizedTypeParameterGen<TV, ParametrizedTypeParameterSettings>, IParameter
where TV : IParametrizedType, new()
{
    public event MessageDelegate? Error;
    public event MessageDelegate? Problem;
    public event ValueChangedDelegate? Changed;
    public event SettingsChangedDelegate? SettingsChanged;

    private TV value;
    private TV defValue;
    private ParametrizedTypeParameterSettings settings;

    public string Name { get; }
    public string Description { get; set; }

    public TV Value { get; set; }
    public TV DefaultValue { get; set; }
    public ParametrizedTypeParameterSettings Settings { get; set; }

    #region IParameter

    public object ValueObj
    {
        get => value ?? throw new NullReferenceException();
        set => Value = ValueFromObj(value)
                       ?? throw new NullReferenceException();
    }

    public object DefaultValueObj
    {
        get => DefaultValue;
        set => DefaultValue = ValueFromObj(value)
                              ?? throw new NullReferenceException();
    }

    public IParameterSettings SettingsObj
    {
        get => settings;
        set => Settings = SettingsFromObj(value) ?? throw new NullReferenceException();
    }

    #endregion

    public bool IsEqualValue(TV value)
    {
        throw new NotImplementedException();
    }

    public bool IsValidValue(TV newValue)
    {
        throw new NotImplementedException();
    }

    public bool IsEqualSettings(ParametrizedTypeParameterSettings settings)
    {
        throw new NotImplementedException();
    }

    public TV ValueFromObj(object obj)
    {
        throw new NotImplementedException();
    }

    public ParametrizedTypeParameterSettings SettingsFromObj(object obj)
    {
        throw new NotImplementedException();
    }

    public bool IsEqualValue(object obj)
    {
        throw new NotImplementedException();
    }

    public bool IsValidValue(object obj)
    {
        throw new NotImplementedException();
    }

    public bool IsEqualSettings(IParameterSettings otherSettings)
    {
        throw new NotImplementedException();
    }
}