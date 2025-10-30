using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Interfaces;
using DynamicNamedParameters.Settings;

namespace DynamicNamedParameters
{
    internal interface IBoolParameter : IParameterGen<bool, BoolParameterSettings>, IParameter
    {
    }
}
