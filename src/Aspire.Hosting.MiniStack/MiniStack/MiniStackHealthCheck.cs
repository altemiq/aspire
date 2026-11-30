// -----------------------------------------------------------------------
// <copyright file="MiniStackHealthCheck.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Aspire.Hosting.MiniStack;

using System.Net.Http.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

/// <summary>
/// The <see cref="MiniStack"/> <see cref="IHealthCheck"/>.
/// </summary>
/// <param name="httpClientFactory">The <see cref="HttpClient"/> factory.</param>
internal sealed class MiniStackHealthCheck(Func<HttpClient> httpClientFactory) : IHealthCheck
{
    /// <summary>
    /// Gets the Endpoint.
    /// </summary>
    public required EndpointReference Endpoint { get; init; }

    /// <summary>
    /// Gets the services.
    /// </summary>
    public required MiniStackServices? Services { get; init; }

    /// <inheritdoc/>
    public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        if (!this.Endpoint.Exists)
        {
            return HealthCheckResult.Unhealthy();
        }

        var builder = new UriBuilder(this.Endpoint.Url) { Path = "_ministack/health" };

        var httpClient = httpClientFactory();
        MiniStackHealthResponse? healthCheck = default;
        try
        {
            using var response = await httpClient.GetAsync(builder.Uri, cancellationToken).ConfigureAwait(false);

            if (!response.IsSuccessStatusCode)
            {
                return new(context.Registration.FailureStatus, description: $"Health endpoint is not responding with 200 OK, the current status is {response.StatusCode} and the content {await response.Content.ReadAsStringAsync(cancellationToken).ConfigureAwait(false)}");
            }

            if (this.Services == default)
            {
                // this is enough, we just care that the end point worked.
                return HealthCheckResult.Healthy();
            }

            healthCheck = await response.Content.ReadFromJsonAsync<MiniStackHealthResponse>(cancellationToken).ConfigureAwait(false);
        }
        catch (HttpRequestException ex)
        {
            return new(context.Registration.FailureStatus, description: ex.Message);
        }

        if (healthCheck is null)
        {
            return new(context.Registration.FailureStatus, description: "Failed to read health status from local stack");
        }

        if (MiniStackServerResource
            .GetServiceNames(this.Services)
            .FirstOrDefault(s => !healthCheck.Services.TryGetValue(s, out var value) || value is not ("available" or "running")) is { } serviceName)
        {
            return new(context.Registration.FailureStatus, description: $"Required service {serviceName} is not available");
        }

        return HealthCheckResult.Healthy();
    }

    private sealed class MiniStackHealthResponse
    {
        [System.Text.Json.Serialization.JsonPropertyName("edition")]
        public string? Edition { get; init; }

        [System.Text.Json.Serialization.JsonPropertyName("services")]
        public Dictionary<string, string> Services { get; init; } = [with(global::System.StringComparer.Ordinal)];

        [System.Text.Json.Serialization.JsonPropertyName("version")]
        public string? Version { get; init; }
    }
}