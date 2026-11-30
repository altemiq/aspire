// -----------------------------------------------------------------------
// <copyright file="GrpcUIContainerResource.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Aspire.Hosting.ApplicationModel;

/// <summary>
/// Represents a container resource for <c>GrpcUI</c>.
/// </summary>
public sealed class GrpcUIContainerResource : ContainerResource, IGrpcUIResource
{
    /// <summary>
    /// The primary endpoint name.
    /// </summary>
    internal const string PrimaryEndpointName = "http";

    private readonly Lazy<EndpointReference> primaryEndpoint;

    /// <summary>
    /// Initialises a new instance of the <see cref="GrpcUIContainerResource"/> class.
    /// </summary>
    /// <param name="name">The name of the container resource.</param>
    public GrpcUIContainerResource(string name)
        : base(name) => this.primaryEndpoint = new(() => new(this, PrimaryEndpointName));

    /// <inheritdoc/>
    public override string ResourceTypeDisplayName => "gRPC UI (Container)";

    /// <summary>
    /// Gets the primary endpoint for gRPC UI.
    /// </summary>
    public EndpointReference PrimaryEndpoint => this.primaryEndpoint.Value;
}