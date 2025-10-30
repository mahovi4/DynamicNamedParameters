using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using DynamicNamedParameters.Delegates;
using DynamicNamedParameters.Interfaces;

namespace DynamicNamedParameters.Parameters;

public abstract class ParametrizedType : IParametrizedType
{
    public event MessageDelegate? ParameterError;
    public event MessageDelegate? ParameterProblem;
    public event ValueChangedDelegate? ParameterValueChanged;
    public event SettingsChangedDelegate? ParameterSettingsChanged;
    public event ParametrizedTypeSignatureChangedDelegate? SignatureChanged;

    private List<IParameter> parameters;

    public IParameter[] Parameters => 
        parameters.ToArray();

    protected ParametrizedType()
    {
        parameters = new List<IParameter>();
    }

    protected ParametrizedType(IEnumerable<IParameter> parameters)
    {
        this.parameters = new List<IParameter>();

        foreach (var parameter in parameters)
        {
            parameter.Error += OnParameterError;
            parameter.Problem += OnParameterProblem;
            parameter.Changed += OnParameterValueChanged;
            parameter.SettingsChanged += OnParameterSettingsChanged;

            this.parameters.Add(parameter);
        }
    }

    public IParameter GetParameter(string parameterName)
    {
        throw new NotImplementedException();
    }

    public bool SetParameter(string parameterName, object parameterValue)
    {
        throw new NotImplementedException();
    }

    public bool AddParameter(IParameter parameter)
    {
        throw new NotImplementedException();
    }

    public bool RemoveParameter(IParameter parameter)
    {
        throw new NotImplementedException();
    }

    public IParameter this[string parameterName]
    {
        get => GetParameter(parameterName);
        set => SetParameter(parameterName, value);
    }

    protected void OnSignatureChanged()
    {
        SignatureChanged?.Invoke(this);
    }

    protected void OnParameterError(IParameter parameter, string parameterFullName, string message)
    {
        ParameterError?.Invoke(parameter, parameterFullName, message);
    }
    protected void OnParameterProblem(IParameter parameter, string parameterFullName, string message)
    {
        ParameterProblem?.Invoke(parameter, parameterFullName, message);
    }
    protected void OnParameterValueChanged(IParameter parameter, string parameterFullName)
    {
        ParameterValueChanged?.Invoke(parameter, parameterFullName);
    }
    protected void OnParameterSettingsChanged(IParameter parameter, string parameterFullName)
    {
        ParameterSettingsChanged?.Invoke(parameter, parameterFullName);
    }
}