using CommunityFabs.NET.Generator;
using CommunityFabs.NET.Generator.Templates.Models;

var arguments = CommandArguments.Parse(args);

var commonOutPath = Path.Combine(arguments.OutputDirectory, "CommunityFabs.NET.Common");
var instanceOutPath = Path.Combine(arguments.OutputDirectory, "CommunityFabs.NET.Instance");
var sdkOutPath = Path.Combine(arguments.OutputDirectory, "CommunityFabs.NET");

// Everything the generator owns lives under Generated/, so the wipe can stay
// blanket without any risk of reaching hand-authored files.
var commonGeneratedPath = Path.Combine(commonOutPath, "Generated");
var instanceGeneratedPath = Path.Combine(instanceOutPath, "Generated");
var sdkGeneratedPath = Path.Combine(sdkOutPath, "Generated");

Utils.RecursiveDelete(commonGeneratedPath, "*.cs");
Utils.RecursiveDelete(instanceGeneratedPath, "*.cs");
Utils.RecursiveDelete(sdkGeneratedPath, "*.cs");

var toc = await ApiDetails.GetTableOfContents();
var sdkNotesRef = toc.Documents!.Where(docRef => docRef.Format?.Equals("SdkManualNotes") ?? false).Single();
var sdkNotes = await ApiDetails.GetSdkManualNotes(sdkNotesRef.RelPath!);
Console.WriteLine("Fetched SDK Manual Notes");

var combinedSdkApiRefs = toc.Documents!
    .Where(docRef => docRef.SdkGenMakeMethods != null && docRef.SdkGenMakeMethods.Contains("makeCombinedAPI"));
Console.WriteLine("Fetched Table of Contents with {0} documents to process", combinedSdkApiRefs.Count());

var apiData = await Task.WhenAll(combinedSdkApiRefs.Select(docRef => ApiDetails.GetLegacyDocument(docRef.RelPath!)));

foreach (var apiDoc in apiData)
{
    Console.WriteLine("Processing PlayFab{0}Api with {1} methods and {2} data types", apiDoc.Name, apiDoc.Calls!.Count, apiDoc.Datatypes!.Count);

    var modelFilePath = Path.Combine(commonGeneratedPath, "Models", $"PlayFab{apiDoc.Name}ApiModels.cs");
    await Utils.RenderToFile(modelFilePath, "/Views/Models/ApiModel.cshtml", apiDoc);

    var interfaceFilePath = Path.Combine(commonGeneratedPath, "Interfaces", $"IPlayFab{apiDoc.Name}Api.cs");
    await Utils.RenderToFile(interfaceFilePath, "/Views/Interface.cshtml", apiDoc);

    var instanceFilePath = Path.Combine(instanceGeneratedPath, $"PlayFab{apiDoc.Name}InstanceApi.cs");
    await Utils.RenderToFile(instanceFilePath, "/Views/InstanceApi.cshtml", apiDoc);

    var sdkInterfaceFilePath = Path.Combine(sdkGeneratedPath, "Interfaces", $"IPlayFab{apiDoc.Name}Api.cs");
    await Utils.RenderToFile(sdkInterfaceFilePath, "/Views/ApiInterface.cshtml", apiDoc);

    var sdkApiFilePath = Path.Combine(sdkGeneratedPath, $"PlayFab{apiDoc.Name}Api.cs");
    await Utils.RenderToFile(sdkApiFilePath, "/Views/Api.cshtml", apiDoc);
}

var errorsFilePath = Path.Combine(commonGeneratedPath, "PlayFabErrors.cs");
await Utils.RenderToFile(errorsFilePath, "/Views/PlayFabErrors.cshtml", apiData.First());

// One JSON context for the whole client package rather than one per area: the same model
// type appears in several areas' documents, and the context is a single flat registry.
//
// Every registration carries an explicit TypeInfoPropertyName. PlayFab reuses type names
// across areas (EmptyResponse alone is declared once per area), and where two registered
// types would want the same property name the generator emits metadata for the first and
// silently leaves the rest with none (SYSLIB1031). A missing registration is worse than a
// warning: GetTypeInfo throws while configuring the model that reaches it, so the hole
// shows up as a runtime failure on one area's endpoint. The collections and the nullable
// enums are registered too for the same reason, because the generator has to name those as
// well, and List<X> is only unique while X is.
var jsonSerializableTypes = JsonSerializableType.All(apiData)
    .GroupBy(type => type.TypeName, StringComparer.Ordinal)
    .Select(group => group.OrderBy(type => type.TypeInfoPropertyName, StringComparer.Ordinal).First())
    .OrderBy(type => type.TypeName, StringComparer.Ordinal)
    .ToList();

var jsonContextFilePath = Path.Combine(sdkGeneratedPath, "PlayFabJsonSerializerContextTypes.cs");
await Utils.RenderToFile(jsonContextFilePath, "/Views/JsonContext.cshtml", jsonSerializableTypes);

var sdkConstants = new SdkConstants()
{
    BuildIdentifier = "custom_community-playfab-csharp-sdk",
    SdkVersion = sdkNotes.SdkVersion!["csharp"],
    BuildOffset = arguments.BuildOffset
};
var constantsFilePath = Path.Combine(commonGeneratedPath, "Constants.cs");
await Utils.RenderToFile(constantsFilePath, "/Views/Constants.cshtml", sdkConstants);

var buildPropsFilePath = Path.Combine(arguments.OutputDirectory, "Directory.Build.props");
await Utils.RenderToFile(buildPropsFilePath, "/Views/Directory.Build.props.cshtml", sdkConstants);
