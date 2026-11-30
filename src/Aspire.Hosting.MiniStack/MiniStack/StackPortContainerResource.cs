// -----------------------------------------------------------------------
// <copyright file="StackPortContainerResource.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Aspire.Hosting.MiniStack;

/// <summary>
/// The StackPort container resource.
/// </summary>
public class StackPortContainerResource : ContainerResource
{
    /// <summary>
    /// The primary endpoint name.
    /// </summary>
    internal const string PrimaryEndpointName = "http";

    private readonly Lazy<EndpointReference> primaryEndpoint;

    /// <summary>
    /// Initialises a new instance of the <see cref="StackPortContainerResource"/> class.
    /// </summary>
    /// <param name="name">The name of the resource.</param>
    public StackPortContainerResource(string name)
        : base(name) => this.primaryEndpoint = new(() => new(this, PrimaryEndpointName));

    /// <inheritdoc/>
    public override string ResourceTypeDisplayName => "stackPort";

    /// <summary>
    /// Gets the primary endpoint for stackport.
    /// </summary>
    public EndpointReference PrimaryEndpoint => this.primaryEndpoint.Value;
}