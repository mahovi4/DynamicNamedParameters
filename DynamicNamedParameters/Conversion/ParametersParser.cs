using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Interfaces;
using SharedExpressions;
using static DynamicNamedParameters.Conversion.StringConvertRules;

namespace DynamicNamedParameters.Conversion;

public static class ParametersParser
{
    public static string SettingsToString(this IParameterSettings settings)
    {
        var props = settings.GetProperties();
        var str = StartSettings.ToString();

        var index = 0;
        foreach (var prop in props)
        {
            str += $"{prop.Key}{IndicatorSettings}{prop.Value}";

            index++;

            if (index < props.Count)
                str += SeparatorSettings;
        }

        str += EndSettings;

        return str;
    }

    public static Dictionary<string, string> SettingsPropsPars(this string str)
    {
        if (str == null) 
            throw new NullReferenceException();

        if (str.Length == 0) 
            throw new ArgumentException("Строка пуста!");

        if(!str.StartsWith(StartSettings) || !str.EndsWith(EndSettings)) 
            throw new ArgumentException("Не обнаружены идентификаторы в строке!");

        return str
            .TrimStart(StartSettings)
            .TrimEnd(EndSettings)
            .Split(SeparatorSettings)
            .Select(prop => prop.Split(IndicatorSettings))
            .ToDictionary(keyVal => keyVal[0], keyVal => keyVal[1]);
    }
}