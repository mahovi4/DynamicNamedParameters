using DynamicNamedParameters.Interfaces;

namespace DynamicNamedParameters.Delegates;

public delegate void MessageDelegate(IParameter parameter, string parameterFullName, string message);