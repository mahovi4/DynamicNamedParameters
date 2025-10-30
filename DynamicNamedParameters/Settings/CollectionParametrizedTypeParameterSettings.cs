using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Interfaces;

namespace DynamicNamedParameters.Settings;

public sealed class CollectionParametrizedTypeParameterSettings : ParameterSettings, IParameterSettings
{
    public override void FromString(string value)
    {
        throw new NotImplementedException();
    }
}