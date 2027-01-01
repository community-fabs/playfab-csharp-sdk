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

    // One JSON context per area rather than one flat registry. The registrations are the
    // area's own types plus the collections and nullable enums its properties imply, so the
    // closures do not overlap: what an application does not call, it does not carry.
    var jsonContextFilePath = Path.Combine(sdkGeneratedPath, $"PlayFab{apiDoc.Name}JsonContext.cs");
    await Utils.RenderToFile(jsonContextFilePath, "/Views/JsonContext.cshtml", apiDoc);
}

var errorsFilePath = Path.Combine(commonGeneratedPath, "PlayFabErrors.cs");
await Utils.RenderToFile(errorsFilePath, "/Views/PlayFabErrors.cshtml", apiData.First());

// The props file is about to be overwritten, and it is also where the client's version record
// lives, so it has to be read before anything is rendered.
var buildPropsFilePath = Path.Combine(arguments.OutputDirectory, "Directory.Build.props");
var (recordedVersion, recordedFingerprint) = ClientVersion.Read(buildPropsFilePath);
var fingerprint = ClientVersion.Fingerprint(ApiDetails.RawDocuments);
Console.WriteLine("Upstream API fingerprint {0}", fingerprint);

var sdkConstants = new SdkConstants()
{
    BuildIdentifier = "custom_community-playfab-csharp-sdk",
    SdkVersion = sdkNotes.SdkVersion!["csharp"],
    BuildOffset = arguments.BuildOffset,
    ClientVersion = ClientVersion.Next(recordedVersion, recordedFingerprint, fingerprint, arguments.BuildOffset),
    ApiFingerprint = fingerprint
};
var constantsFilePath = Path.Combine(commonGeneratedPath, "Constants.cs");
await Utils.RenderToFile(constantsFilePath, "/Views/Constants.cshtml", sdkConstants);

// The client reports its own version, so that string is generated too rather than being kept
// in step with the props file by hand.
var clientInfoFilePath = Path.Combine(sdkGeneratedPath, "ClientInfo.cs");
await Utils.RenderToFile(clientInfoFilePath, "/Views/ClientInfo.cshtml", sdkConstants);

await Utils.RenderToFile(buildPropsFilePath, "/Views/Directory.Build.props.cshtml", sdkConstants);
