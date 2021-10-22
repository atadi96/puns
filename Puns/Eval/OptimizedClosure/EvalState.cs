using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Puns.Eval.OptimizedClosure
{
    public class EvalState
    {
        private readonly Dictionary<string, object?> _variables = new Dictionary<string, object?>();
        public Random Random { get; } = new Random();

        public EvalState(object[] parameters)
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
            if (_variables.TryGetValue(variableName.ToLower(), out object? value))
            {
                return value;
            }
            else return null;
        }

        public void SetVariable(string variableName, object value)
        {
            _variables[variableName.ToLower()] = value;
        }

        public void RemoveVariable(string variableName)
        {
            _variables.Remove(variableName.ToLower());
        }

    }
}
