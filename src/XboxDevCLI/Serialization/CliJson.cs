// Copyright (c) Microsoft Corporation.
// Licensed under the MIT License.

using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization.Metadata;

namespace XboxDevCLI;

/// <summary>
/// Serializes through <see cref="Resolver"/>, whose source-generated metadata keeps the CLI
/// free of reflection so it can be published with Native AOT. Every <see cref="JsonSerializerOptions"/>
/// the CLI serializes with sets <c>TypeInfoResolver = CliJson.Resolver</c>; the options still
/// decide naming, casing, escaping, and which nulls are written.
/// </summary>
internal static class CliJson
{
    /// <summary>The metadata for every type the CLI serializes. Set it as each options instance's <see cref="JsonSerializerOptions.TypeInfoResolver"/>.</summary>
    public static IJsonTypeInfoResolver Resolver { get; } = JsonTypeInfoResolver.Combine(
        CliJsonContext.Default,
        PlayFabAdminJsonContext.Default,
        PlayFabCloudScriptJsonContext.Default,
        PlayFabDataJsonContext.Default,
        PlayFabEconomyJsonContext.Default,
        PlayFabExperimentationJsonContext.Default,
        PlayFabStudioJsonContext.Default,
        PlayFabGroupsJsonContext.Default);

    /// <summary>The serializer's defaults.</summary>
    public static JsonSerializerOptions Default { get; } = new() { TypeInfoResolver = CliJson.Resolver };

    /// <summary>The web defaults, which <see cref="JsonContent"/> uses when given no options.</summary>
    public static JsonSerializerOptions Web { get; } = new(JsonSerializerDefaults.Web) { TypeInfoResolver = CliJson.Resolver };

    /// <summary>The metadata for <typeparamref name="T"/>; throws if no context declares it.</summary>
    public static JsonTypeInfo<T> TypeInfo<T>(this JsonSerializerOptions options) =>
        (JsonTypeInfo<T>)options.GetTypeInfo(typeof(T));

    public static string Serialize<T>(T value, JsonSerializerOptions? options = null) =>
        JsonSerializer.Serialize(value, (options ?? Default).TypeInfo<T>());

    public static JsonElement SerializeToElement<T>(T value, JsonSerializerOptions? options = null) =>
        JsonSerializer.SerializeToElement(value, (options ?? Default).TypeInfo<T>());

    public static JsonNode? ToNode<T>(T value, JsonSerializerOptions? options = null) =>
        JsonSerializer.SerializeToNode(value, (options ?? Default).TypeInfo<T>());

    public static Task SerializeAsync<T>(Stream stream, T value, JsonSerializerOptions options, CancellationToken cancellationToken) =>
        JsonSerializer.SerializeAsync(stream, value, options.TypeInfo<T>(), cancellationToken);

    public static T? Deserialize<T>(string json, JsonSerializerOptions? options = null) =>
        JsonSerializer.Deserialize(json, (options ?? Default).TypeInfo<T>());

    public static T? Deserialize<T>(ReadOnlySpan<byte> utf8Json, JsonSerializerOptions? options = null) =>
        JsonSerializer.Deserialize(utf8Json, (options ?? Default).TypeInfo<T>());

    public static T? Deserialize<T>(Stream utf8Json, JsonSerializerOptions? options = null) =>
        JsonSerializer.Deserialize(utf8Json, (options ?? Default).TypeInfo<T>());

    public static T? Deserialize<T>(JsonElement element, JsonSerializerOptions? options = null) =>
        element.Deserialize((options ?? Default).TypeInfo<T>());

    /// <summary>A request body, with the web defaults unless <paramref name="options"/> is given.</summary>
    public static JsonContent Content<T>(T value, JsonSerializerOptions? options = null) =>
        JsonContent.Create(value, (options ?? Web).TypeInfo<T>());
}
