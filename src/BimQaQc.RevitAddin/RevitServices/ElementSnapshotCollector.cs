using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using BimQaQc.Core.Profiles;
using BimQaQc.Core.Scanning;

namespace BimQaQc.RevitAddin.RevitServices
{
    public sealed class ElementSnapshotCollector
    {
        private const int BatchSize = 500;
        private readonly ParameterReader _parameterReader;

        public ElementSnapshotCollector()
            : this(new ParameterReader())
        {
        }

        public ElementSnapshotCollector(ParameterReader parameterReader)
        {
            _parameterReader = parameterReader ?? throw new ArgumentNullException(nameof(parameterReader));
        }

        public IReadOnlyList<ElementSnapshot> Collect(
            UIDocument uidoc,
            ScanOptions options,
            QaProfile? profile,
            Action<ElementCollectionProgress>? onProgress,
            CancellationToken cancellationToken)
        {
            if (uidoc?.Document == null)
            {
                return Array.Empty<ElementSnapshot>();
            }

            var doc = uidoc.Document;
            var elementIds = ResolveElementIds(uidoc, options).ToList();
            var snapshots = new List<ElementSnapshot>(elementIds.Count);
            var ruleParameterNames = GetRuleParameterNames(profile).ToList();
            var processed = 0;

            foreach (var batch in Batch(elementIds, BatchSize))
            {
                cancellationToken.ThrowIfCancellationRequested();

                foreach (var elementId in batch)
                {
                    cancellationToken.ThrowIfCancellationRequested();

                    var element = doc.GetElement(elementId);
                    if (element == null)
                    {
                        processed++;
                        continue;
                    }

                    snapshots.Add(CreateSnapshot(doc, element, ruleParameterNames));
                    processed++;
                }

                onProgress?.Invoke(new ElementCollectionProgress(
                    processed,
                    elementIds.Count,
                    "Collected " + processed + " of " + elementIds.Count + " elements"));
            }

            if (elementIds.Count == 0)
            {
                onProgress?.Invoke(new ElementCollectionProgress(0, 0, "No elements matched the selected scan scope."));
            }

            return snapshots;
        }

        private IEnumerable<ElementId> ResolveElementIds(UIDocument uidoc, ScanOptions options)
        {
            var doc = uidoc.Document;
            var safeOptions = options ?? new ScanOptions();

            if (safeOptions.Scope == ScanScope.CurrentSelection)
            {
                return uidoc.Selection.GetElementIds() ?? Array.Empty<ElementId>();
            }

            var collector = new FilteredElementCollector(doc).WhereElementIsNotElementType();
            if (safeOptions.Scope != ScanScope.SelectedCategories)
            {
                return collector.ToElementIds();
            }

            var categories = safeOptions.SelectedCategories ?? new List<string>();
            if (categories.Count == 0)
            {
                return Array.Empty<ElementId>();
            }

            if (categories.Any(IsWholeModelCategory))
            {
                return collector.ToElementIds();
            }

            var builtInCategories = categories
                .SelectMany(MapCategory)
                .Distinct()
                .ToList();

            if (builtInCategories.Count == 0)
            {
                return Array.Empty<ElementId>();
            }

            collector.WherePasses(new ElementMulticategoryFilter(builtInCategories));
            return collector.ToElementIds();
        }

        private ElementSnapshot CreateSnapshot(Document doc, Element element, IReadOnlyList<string> ruleParameterNames)
        {
            var parameters = _parameterReader.ReadInstanceParameters(element);
            var typeFallbackValues = _parameterReader.ReadRuleParametersWithTypeFallback(doc, element, ruleParameterNames);

            foreach (var pair in typeFallbackValues)
            {
                if (!parameters.ContainsKey(pair.Key) || string.IsNullOrWhiteSpace(parameters[pair.Key]))
                {
                    parameters[pair.Key] = pair.Value;
                }
            }

            var familyName = GetFamilyName(doc, element);
            var typeName = GetTypeName(doc, element);
            var levelName = GetLevelName(doc, element);
            var worksetName = GetWorksetName(doc, element);
            var name = GetElementName(element);

            AddMetadata(parameters, "Name", name);
            AddMetadata(parameters, "Family Name", familyName);
            AddMetadata(parameters, "Type Name", typeName);
            AddMetadata(parameters, "Level", levelName);
            AddMetadata(parameters, "Workset", worksetName);

            return new ElementSnapshot
            {
                ElementId = element.Id.Value,
                UniqueId = element.UniqueId ?? string.Empty,
                Category = element.Category?.Name ?? string.Empty,
                FamilyName = familyName,
                TypeName = typeName,
                Name = name,
                LevelName = levelName,
                WorksetName = worksetName,
                Parameters = parameters
            };
        }

        private static IEnumerable<string> GetRuleParameterNames(QaProfile? profile)
        {
            if (profile?.Rules == null)
            {
                return Array.Empty<string>();
            }

            return profile.Rules
                .Select(rule => rule.ParameterName)
                .Where(name => !string.IsNullOrWhiteSpace(name))
                .Distinct(StringComparer.OrdinalIgnoreCase);
        }

        private static IEnumerable<IReadOnlyList<T>> Batch<T>(IReadOnlyList<T> items, int batchSize)
        {
            for (var index = 0; index < items.Count; index += batchSize)
            {
                yield return items.Skip(index).Take(batchSize).ToList();
            }
        }

        private static IReadOnlyList<BuiltInCategory> MapCategory(string category)
        {
            switch ((category ?? string.Empty).Trim().ToLowerInvariant())
            {
                case "doors":
                    return new[] { BuiltInCategory.OST_Doors };
                case "windows":
                    return new[] { BuiltInCategory.OST_Windows };
                case "walls":
                    return new[] { BuiltInCategory.OST_Walls };
                case "rooms":
                    return new[] { BuiltInCategory.OST_Rooms };
                case "sheets":
                    return new[] { BuiltInCategory.OST_Sheets };
                case "views":
                    return new[] { BuiltInCategory.OST_Views };
                case "levels":
                    return new[] { BuiltInCategory.OST_Levels };
                case "families":
                case "generic models":
                    return new[] { BuiltInCategory.OST_GenericModel };
                case "structural framing":
                    return new[] { BuiltInCategory.OST_StructuralFraming };
                case "structural columns":
                    return new[] { BuiltInCategory.OST_StructuralColumns };
                case "mechanical equipment":
                    return new[] { BuiltInCategory.OST_MechanicalEquipment };
                case "electrical equipment":
                    return new[] { BuiltInCategory.OST_ElectricalEquipment };
                case "mep elements":
                    return new[]
                    {
                        BuiltInCategory.OST_MechanicalEquipment,
                        BuiltInCategory.OST_DuctCurves,
                        BuiltInCategory.OST_PipeCurves,
                        BuiltInCategory.OST_ElectricalEquipment,
                        BuiltInCategory.OST_LightingFixtures,
                        BuiltInCategory.OST_PlumbingFixtures
                    };
                case "assets":
                    return new[]
                    {
                        BuiltInCategory.OST_MechanicalEquipment,
                        BuiltInCategory.OST_ElectricalEquipment,
                        BuiltInCategory.OST_Furniture,
                        BuiltInCategory.OST_SpecialityEquipment
                    };
                default:
                    return Array.Empty<BuiltInCategory>();
            }
        }

        private static bool IsWholeModelCategory(string category)
        {
            return string.Equals(category?.Trim(), "Model Elements", StringComparison.OrdinalIgnoreCase) ||
                   string.Equals(category?.Trim(), "All", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetFamilyName(Document doc, Element element)
        {
            if (element is FamilyInstance familyInstance)
            {
                return familyInstance.Symbol?.FamilyName ?? string.Empty;
            }

            var type = GetElementType(doc, element);
            return type?.FamilyName ?? string.Empty;
        }

        private static string GetTypeName(Document doc, Element element)
        {
            var type = GetElementType(doc, element);
            return type?.Name ?? string.Empty;
        }

        private static ElementType? GetElementType(Document doc, Element element)
        {
            var typeId = element.GetTypeId();
            return typeId == ElementId.InvalidElementId ? null : doc.GetElement(element.GetTypeId()) as ElementType;
        }

        private static string GetElementName(Element element)
        {
            try
            {
                return element.Name ?? string.Empty;
            }
            catch (Autodesk.Revit.Exceptions.InvalidOperationException)
            {
                return string.Empty;
            }
        }

        private static string? GetLevelName(Document doc, Element element)
        {
            var levelId = GetLevelId(element);
            if (levelId == ElementId.InvalidElementId)
            {
                return null;
            }

            return doc.GetElement(levelId)?.Name;
        }

        private static ElementId GetLevelId(Element element)
        {
            var parameter = element.get_Parameter(BuiltInParameter.INSTANCE_REFERENCE_LEVEL_PARAM)
                            ?? element.get_Parameter(BuiltInParameter.FAMILY_LEVEL_PARAM)
                            ?? element.get_Parameter(BuiltInParameter.SCHEDULE_LEVEL_PARAM);

            return parameter?.StorageType == StorageType.ElementId
                ? parameter.AsElementId()
                : ElementId.InvalidElementId;
        }

        private static string? GetWorksetName(Document doc, Element element)
        {
            if (!doc.IsWorkshared || element.WorksetId == WorksetId.InvalidWorksetId)
            {
                return null;
            }

            return doc.GetWorksetTable()?.GetWorkset(element.WorksetId)?.Name;
        }

        private static void AddMetadata(IDictionary<string, string?> values, string key, string? value)
        {
            if (!values.ContainsKey(key) && !string.IsNullOrWhiteSpace(value))
            {
                values[key] = value;
            }
        }
    }
}
