using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Delegates;
using DynamicNamedParameters.Interfaces;

namespace DynamicNamedParameters.Parameters;

public abstract class ElementaryParameter<TV, TS> : IParameterGen<TV, TS>, IParameter
    where TS : IParameterSettings, new()
{
    public event MessageDelegate? Error;
    public event MessageDelegate? Problem;
    public event ValueChangedDelegate? Changed;
    public event SettingsChangedDelegate? SettingsChanged;

    private TV value;
    private TV defValue;
    private TS settings;

    public string Name { get; }
    public string Description { get; set; }

    public TV Value
    {
        get => value;
        set
        {
            if (IsEqualValue(value)) return;
            if (!IsValidValue(value))
            {
                OnError("");
                return;
            }
            this.value = value;
            OnChanged();
        }
    }

    public TV DefaultValue
    {
        get => defValue;
        set
        {
            if(!IsValidValue(value)) return;
            defValue = value;
        }
    }

    public TS Settings
    {
        get => settings;
        set
        {
            if (IsEqualSettings(value)) return;
            settings = value;
            OnSettingsChanged();
        }
    }

    public object ValueObj
    {
        get => value 
               ?? throw new NullReferenceException();
        set => Value = ValueFromObj(value);
    }

    public object DefaultValueObj
    {
        get => defValue 
               ?? throw new NullReferenceException(nameof(DefaultValue)); 
        set => DefaultValue = ValueFromObj(value);
    }

    public IParameterSettings SettingsObj
    {
        get => settings;
        set => Settings = SettingsFromObj(value) 
                          ?? throw new NullReferenceException();
    }
    
    protected ElementaryParameter(string name, TV defaultValue, TV? value = default, TS? settings = default, string? description = null)
    {
        Name = name;
        defValue = defaultValue;
        this.value = value ?? defaultValue;
        this.settings = settings ?? new TS();
        Description = description ?? "";
    }

    public abstract bool IsEqualValue(TV value);
    public abstract bool IsValidValue(TV newValue);

    public abstract bool IsEqualSettings(TS settings);

    public abstract TV ValueFromObj(object obj);
    public abstract TS SettingsFromObj(object obj);

    public bool IsEqualValue(object obj)
    {
        return IsEqualValue(ValueFromObj(obj));
    }
    public bool IsValidValue(object obj)
    {
        return IsValidValue(ValueFromObj(obj));
    }

    public bool IsEqualSettings(IParameterSettings otherSettings)
    {
        return IsEqualSettings(SettingsFromObj(otherSettings));
    }

    protected void OnError(string message)
    {
        Error?.Invoke(this, Name, message);
    }
    protected void OnProblem(string message)
    {
        Problem?.Invoke(this, Name, message);
    }

    protected void OnChanged()
    {
        Changed?.Invoke(this, Name);
    }
    protected void OnSettingsChanged()
    {
        SettingsChanged?.Invoke(this, Name);
    }
}