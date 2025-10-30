using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Delegates;

namespace DynamicNamedParameters.Interfaces;

public interface IParametrizedType
{
    public event MessageDelegate ParameterError;
    public event MessageDelegate ParameterProblem;
    public event ValueChangedDelegate ParameterValueChanged;
    public event SettingsChangedDelegate ParameterSettingsChanged;
    public event ParametrizedTypeSignatureChangedDelegate SignatureChanged;

    public IParameter[] Parameters { get; }

    public IParameter this[string parameterName] { get; set; }

    public IParameter GetParameter(string parameterName);

    public bool SetParameter(string parameterName, object parameterValue);

    public bool AddParameter(IParameter parameter);

    public bool RemoveParameter(IParameter parameter);
}