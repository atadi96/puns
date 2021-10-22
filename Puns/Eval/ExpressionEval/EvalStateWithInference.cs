using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puns.Eval.ExpressionEval
{
    public class EvalStateWithInference
    {
        private readonly Dictionary<string, object?> _variables = new Dictionary<string, object?>();
        private readonly Dictionary<string, int> _intVariables = new();
        private readonly Dictionary<string, bool> _boolVariables = new();
        private readonly Dictionary<string, string> _stringVariables = new();
        public Random Random { get; } = new Random();

        public EvalStateWithInference(object[] parameters)
        {
            for (int i = 0; i < parameters.Length; i++)
            {
                object parameter = parameters[i];
                if (parameter is int || parameter is bool || parameter is string)
                {
                    _variables.Add($"param{i}", parameters[i]);
                }
                else
                {
                    throw new Exception($"Pun parameters can only be int, bool or string. Type was {parameter?.GetType()?.Name ?? "null"}.");
                }
            }
        }

        public object? GetVariable(string variableName)
        {
            if (_variables.TryGetValue(variableName, out object? value))
            {
                return value;
            }
            else return null;
        }

        public void SetVariable(string variableName, object value)
        {
            _variables[variableName] = value;
        }

        public void RemoveVariable(string variableName)
        {
            _variables.Remove(variableName);
        }

        public int GetIntVariable(string variableName) =>
            _intVariables.TryGetValue(variableName, out var result)
                ? result
                : throw new Exception($"The variable {variableName} does not exist");

        public void SetIntVariable(string variableName, int value) => _intVariables[variableName] = value;

        public bool GetBoolVariable(string variableName) =>
            _boolVariables.TryGetValue(variableName, out var result)
                ? result
                : throw new Exception($"The variable {variableName} does not exist");

        public void SetBoolVariable(string variableName, bool value) => _boolVariables[variableName] = value;

        public string GetStringVariable(string variableName) =>
            _stringVariables.TryGetValue(variableName, out var result)
                ? result
                : throw new Exception($"The variable {variableName} does not exist");

        public void SetStringVariable(string variableName, string value) => _stringVariables[variableName] = value;
    }
}
