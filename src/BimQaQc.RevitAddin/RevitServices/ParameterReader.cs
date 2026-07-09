using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Autodesk.Revit.DB;

namespace BimQaQc.RevitAddin.RevitServices
{
    public sealed class ParameterReader
    {
        public IDictionary<string, string?> ReadInstanceParameters(Element element)
        {
            var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            if (element == null)
            {
                return values;
            }

            foreach (Parameter parameter in element.Parameters)
            {
                if (parameter == null)
                {
                    continue;
                }

                var definitionName = parameter.Definition?.Name;
                if (string.IsNullOrWhiteSpace(definitionName))
                {
                    continue;
                }

                var key = definitionName!.Trim();
                if (!values.ContainsKey(key))
                {
                    values[key] = ReadParameterValue(parameter!);
                }
            }

            return values;
        }

        public string? ReadInstanceThenType(Document doc, Element element, string parameterName)
        {
            if (doc == null || element == null || string.IsNullOrWhiteSpace(parameterName))
            {
                return null;
            }

            var instanceValue = ReadByName(element, parameterName);
            if (instanceValue != null)
            {
                return instanceValue;
            }

            var typeId = element.GetTypeId();
            if (typeId == ElementId.InvalidElementId)
            {
                return null;
            }

            var typeElement = doc.GetElement(element.GetTypeId());
            return typeElement == null ? null : ReadByName(typeElement, parameterName);
        }

        public IDictionary<string, string?> ReadRuleParametersWithTypeFallback(Document doc, Element element, IEnumerable<string> parameterNames)
        {
            var values = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
            if (parameterNames == null)
            {
                return values;
            }

            foreach (var parameterName in parameterNames.Where(name => !string.IsNullOrWhiteSpace(name)).Distinct(StringComparer.OrdinalIgnoreCase))
            {
                values[parameterName] = ReadInstanceThenType(doc, element, parameterName);
            }

            return values;
        }

        public string? ReadByName(Element element, string parameterName)
        {
            if (element == null || string.IsNullOrWhiteSpace(parameterName))
            {
                return null;
            }

            var parameter = FindParameter(element, parameterName);
            return parameter == null ? null : ReadParameterValue(parameter);
        }

        private static Parameter? FindParameter(Element element, string parameterName)
        {
            var matches = element.GetParameters(parameterName);
            var firstReadable = matches?.FirstOrDefault(parameter => parameter != null && parameter.StorageType != StorageType.None);
            if (firstReadable != null)
            {
                return firstReadable;
            }

            return element.LookupParameter(parameterName);
        }

        private static string? ReadParameterValue(Parameter parameter)
        {
            if (parameter == null || !parameter.HasValue)
            {
                return null;
            }

            switch (parameter.StorageType)
            {
                case StorageType.String:
                    return Normalize(parameter.AsString());
                case StorageType.Integer:
                    return parameter.AsInteger().ToString(CultureInfo.InvariantCulture);
                case StorageType.Double:
                    var formatted = Normalize(parameter.AsValueString());
                    return formatted ?? parameter.AsDouble().ToString(CultureInfo.InvariantCulture);
                case StorageType.ElementId:
                    var elementId = parameter.AsElementId();
                    return elementId == ElementId.InvalidElementId
                        ? null
                        : elementId.Value.ToString(CultureInfo.InvariantCulture);
                case StorageType.None:
                default:
                    return null;
            }
        }

        private static string? Normalize(string? value)
        {
            var trimmed = value?.Trim();
            return string.IsNullOrEmpty(trimmed) ? null : trimmed;
        }
    }
}
