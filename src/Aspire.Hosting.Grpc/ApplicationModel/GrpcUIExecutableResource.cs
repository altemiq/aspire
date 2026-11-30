// -----------------------------------------------------------------------
// <copyright file="GrpcUIExecutableResource.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Aspire.Hosting.ApplicationModel;

/// <summary>
/// Represents a executable resource for <c>GrpcUI</c>.
/// </summary>
/// <exception cref="InvalidOperationException">Could not find the gRPC executable.</exception>
public sealed class GrpcUIExecutableResource : ExecutableResource, IGrpcUIResource
{
    /// <summary>
    /// The primary endpoint name.
    /// </summary>
    internal const string PrimaryEndpointName = "http";

    private readonly Lazy<EndpointReference> primaryEndpoint;

    /// <summary>
    /// Initialises a new instance of the <see cref="GrpcUIExecutableResource"/> class.
    /// </summary>
    /// <param name="name">The name of the executable resource.</param>
    public GrpcUIExecutableResource(string name)
        : base(name, GetToolPath(), Environment.CurrentDirectory) => this.primaryEndpoint = new(() => new(this, PrimaryEndpointName));

    /// <inheritdoc/>
    public override string ResourceTypeDisplayName => "gRPC UI (Executable)";

    /// <summary>
    /// Gets the primary endpoint for gRPC UI.
    /// </summary>
    public EndpointReference PrimaryEndpoint => this.primaryEndpoint.Value;

    private static string GetToolPath() => Altemiq.Runtime.Resolve.Tool(System.Runtime.InteropServices.RuntimeEnvironment.CreateExecutableName("grpcui")) ?? throw new InvalidOperationException("Failed to find the grpcui executable");
}