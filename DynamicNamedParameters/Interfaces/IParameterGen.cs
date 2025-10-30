using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Interfaces;

namespace DynamicNamedParameters;

public interface IParameterGen<TV, TS> : IParameter
where TS : IParameterSettings
{
    public TV Value { get; set; }

    public TV DefaultValue { get; set; }

    public TS Settings { get; }

    public bool IsEqualValue(TV value);
    public bool IsValidValue(TV newValue);

    public bool IsEqualSettings(TS settings);

    public TV? ValueFromObj(object obj);
    public TS? SettingsFromObj(object obj);
}