using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicNamedParameters.Conversion;

internal static class StringConvertRules
{
    internal static char SeparatorParameters = ';';
    internal static char StartType = '{';
    internal static char EndType = '}';
    internal static char StartParameter = '[';
    internal static char EndParameter = ']';
    internal static char StartSettings = '<';
    internal static char EndSettings = '>';
    internal static char SeparatorSettings = '_';
    internal static char IndicatorSettings = ':';
    internal static char StartDescription = '(';
    internal static char EndDescription = ')';
}