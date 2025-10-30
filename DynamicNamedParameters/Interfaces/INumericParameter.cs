using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Settings;
using SharedExpressions;

namespace DynamicNamedParameters.Interfaces
{
    public interface INumericParameter : IParameterGen<double, NumericParameterSettings>, IParameter
    {
    }
}
