// -----------------------------------------------------------------------
// <copyright file="AppHost.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

using Microsoft.Extensions.DependencyInjection;

const string BucketName = "aspire";
const string MirrorBucketName = "test-data";
const string MissingFolderBucketName = "missing-folder";
const string EmptyFolderBucketName = "empty-folder";
const string ProfileName = "ministack";

var builder = DistributedApplication.CreateBuilder(args);
_ = builder.Services.AddHttpClient();

var region = Amazon.RegionEndpoint.APSoutheast2;

var profiles = builder.AddAWSProfileConfig()
    .AsConfigurationFile()
    .WithProfile(ProfileName);

var config = builder.AddAWSSDKConfig()
    .WithRegion(region)
    .WithProfile(ProfileName);

builder.SetAWSConfig(config);

// create an empty folder
var emptyFolder = Path.Join(Path.GetTempPath(), Path.GetRandomFileName());
Directory.CreateDirectory(emptyFolder);

var ministack = builder
    .AddMiniStack("ministack", regionEndPoint: region, services: MiniStackServices.SimpleStorageService | MiniStackServices.SimpleNotificationService | MiniStackServices.SimpleQueueService)
    .WithStateVolume()
    .WithDataVolume()
    .WithSqsQueue(ProfileName)
    .EnsureBucket(BucketName, ProfileName, Amazon.S3.EventType.ObjectCreatedAll)
    .EnsureBucket(MissingFolderBucketName, ProfileName)
    .WithMirror(Path.Combine(builder.AppHostDirectory, "..", "..", ".data"), MirrorBucketName)
    .WithMirror(Path.Combine(builder.AppHostDirectory, MissingFolderBucketName), MissingFolderBucketName)
    .WithMirror(emptyFolder, EmptyFolderBucketName)
    .WithStackPort(profile: profiles.GetProfile(ProfileName));

builder.AddDotnetProject("ministack-apiservice", "..\\MiniStack.ApiService\\MiniStack.ApiService.csproj", opts => opts.ExcludeKestrelEndpoints = true)
    .WithUrls(callback =>
    {
        callback.Urls.Clear();
        var endpoint = callback.GetEndpoint(Uri.UriSchemeHttps);
        callback.Urls.Add(new() { Url = CreateUrl(endpoint).ToString(), Endpoint = endpoint, DisplayText = $"{Uri.UriSchemeHttps}" });
        callback.Urls.Add(new() { Url = CreateUrl(endpoint, "buckets").ToString(), Endpoint = endpoint, DisplayText = $"{Uri.UriSchemeHttps}-buckets" });
        callback.Urls.Add(new() { Url = CreateUrl(endpoint, "test-data").ToString(), Endpoint = endpoint, DisplayText = $"{Uri.UriSchemeHttps}-test-data" });

        endpoint = callback.GetEndpoint(Uri.UriSchemeHttp);
        callback.Urls.Add(new() { Url = CreateUrl(endpoint).ToString(), Endpoint = callback.GetEndpoint(Uri.UriSchemeHttps), DisplayText = $"{Uri.UriSchemeHttp}" });
        callback.Urls.Add(new() { Url = CreateUrl(endpoint, "buckets").ToString(), Endpoint = callback.GetEndpoint(Uri.UriSchemeHttp), DisplayText = $"{Uri.UriSchemeHttp}-buckets" });
        callback.Urls.Add(new() { Url = CreateUrl(endpoint, "test-data").ToString(), Endpoint = callback.GetEndpoint(Uri.UriSchemeHttp), DisplayText = $"{Uri.UriSchemeHttp}-test-data" });

        static Uri CreateUrl(EndpointReference? endpoint, string? path = null)
        {
            var builder = new UriBuilder(endpoint?.Scheme, endpoint?.Host, endpoint?.Port ?? -1)
            {
                Path = path,
            };

            return builder.Uri;
        }
    })
    .WithReference(ministack).WaitFor(ministack)
    .WithReference(profiles)
    .WithReference(config);

_ = builder.AddContainer("aws-container", "docker.io/amazon/aws-cli:latest")
    .WithReference(ministack).WaitFor(ministack)
    .WithExplicitStart()
    .WithReference(profiles)
    .WithReference(config)
    .WithArgs("s3", "ls");

const string SampleName = "sample.tif";

_ = builder
    .AddContainer("gdal-container", "ghcr.io/osgeo/gdal:alpine-small-latest")
    .WithReference(ministack).WaitFor(ministack)
    .WithExplicitStart()
    .WithReference(profiles)
    .WithEnvironment(callback =>
    {
        callback.EnvironmentVariables["AWS_VIRTUAL_HOSTING"] = bool.FalseString;
        callback.EnvironmentVariables["CPL_AWS_CREDENTIALS_FILE"] = callback.EnvironmentVariables[Amazon.Runtime.CredentialManagement.SharedCredentialsFile.SharedCredentialsFileEnvVar];
        callback.EnvironmentVariables["AWS_S3_ENDPOINT"] = ministack.GetEndpoint(Uri.UriSchemeHttp);
    })
    .WithReference(config)
    .WithArgs("gdalinfo", $"/vsis3/{MirrorBucketName}/{SampleName}");

await builder.Build().RunAsync().ConfigureAwait(false);

#pragma warning disable MA0047, RCS1110, SA1400, SA1649

/// <summary>
/// The static parameter default value provider.
/// </summary>
/// <param name="value">The value.</param>
sealed class StaticParameterDefault(string value) : ParameterDefault
{
    /// <inheritdoc/>
    public override string GetDefaultValue() => value;

    /// <inheritdoc/>
    public override void WriteToManifest(Aspire.Hosting.Publishing.ManifestPublishingContext context)
    {
    }
}