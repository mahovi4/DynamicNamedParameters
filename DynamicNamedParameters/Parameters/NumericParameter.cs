using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Interfaces;
using DynamicNamedParameters.Settings;
using SharedExpressions;

namespace DynamicNamedParameters.Parameters;

public class NumericParameter : ElementaryParameter<double, NumericParameterSettings>, INumericParameter
{
    public NumericParameter(string name, double defaultValue, double value = default, NumericParameterSettings? settings = default, string? description = null) : base(name, defaultValue, value, settings, description)
    {
    }

    public override bool IsEqualValue(double value)
    {
        return Value.EqualsDouble(value);
    }   
    public override bool IsValidValue(double newValue)
    {
        return newValue.MoreDouble(Settings.MinValue) && 
               newValue.LessDouble(Settings.MaxValue);
    }

    public override bool IsEqualSettings(NumericParameterSettings settings)
    {
        return Settings.Equals(settings);
    }

    public override double ValueFromObj(object obj)
    {
        if(obj == null) 
            throw new ArgumentNullException(nameof(obj));

        if(obj is not double value) 
            throw new ArgumentException("Не является числом", nameof(obj));

        return value;
    }

    public override NumericParameterSettings SettingsFromObj(object obj)
    {
        if(obj == null) 
            throw new ArgumentNullException(nameof(obj));

        if (obj is not NumericParameterSettings settings)
            throw new ArgumentException(nameof(Settings));

        return settings;
    }
}