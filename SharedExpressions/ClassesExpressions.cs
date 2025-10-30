using System.Reflection;

namespace SharedExpressions
{
    public static class ClassesExpressions
    {
        public static bool CheckOnInterface(this Type type, string interfaceName)
        {
            if (type.Name.Equals(interfaceName)) return true;

            return type.GetInterfaces().Any(iface => iface.Name.Equals(interfaceName));
        }

        public static bool ContainsProperty(this Type type, string propName)
        {
            return type.GetProperties()
                .Any(prop => prop.Name.Equals(propName));
        }

        public static bool ContainsField(this Type type, string fieldName)
        {
            return type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic)
                .Any(field => field.Name.Equals(fieldName));
        }

        public static Dictionary<string, string> GetProperties(this object obj)
        {
            return obj.GetType()
                .GetProperties(BindingFlags.Public)
                .ToDictionary(prop => prop.Name, prop => prop.GetValue(obj)?.ToString() ?? "");
        }
    }
}
