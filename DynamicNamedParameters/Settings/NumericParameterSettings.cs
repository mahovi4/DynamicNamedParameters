using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Conversion;
using DynamicNamedParameters.Interfaces;

namespace DynamicNamedParameters.Settings;

public sealed class NumericParameterSettings : ParameterSettings, IParameterSettings
{
    public double MinValue { get; set; }
    public double MaxValue { get; set; }
    public double Step { get; set; }
    public int Digress { get; set; }

    public override void FromString(string value)
    {
        base.FromString(value);

        var props = value.SettingsPropsPars();

        foreach (var prop in props)
        {
            switch (prop.Key)
            {
                case "MinValue":
                    MinValue = double.Parse(prop.Value);
                    break;
                case "MaxValue":
                    MaxValue = double.Parse(prop.Value);
                    break;
                case "Step":
                    Step = double.Parse(prop.Value);
                    break;
                case "Digress":
                    Digress = int.Parse(prop.Value);
                    break;
            }
        }
    }
}