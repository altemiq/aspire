// -----------------------------------------------------------------------
// <copyright file="GarageServerResource.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Aspire.Hosting.ApplicationModel;

/// <summary>
/// A resource that represents a Garage container.
/// </summary>
public class GarageServerResource : ContainerResource, IResourceWithServiceDiscovery
{
    private const string DefaultRootUser = "garage";

    /// <summary>
    /// Initialises a new instance of the <see cref="GarageServerResource"/> class.
    /// </summary>
    /// <param name="name">The name of the resource.</param>
    /// <param name="userName">A parameter that contains the Garage server username, or <see langword="null"/> to use a default value.</param>
    /// <param name="password">A parameter that contains the Garage server password.</param>
    /// <param name="region">The region.</param>
    public GarageServerResource(string name, ParameterResource? userName, ParameterResource password, string? region)
        : base(name)
    {
        ArgumentNullException.ThrowIfNull(password);

        this.UserNameParameter = userName;
        this.PasswordParameter = password;
        this.Region = region;
    }

    /// <summary>
    /// Gets the region.
    /// </summary>
    public string? Region { get; }

    /// <summary>
    /// Gets the parameter that contains the Garage server username.
    /// </summary>
    public ParameterResource? UserNameParameter { get; }

    /// <summary>
    /// Gets the parameter that contains the Garage password.
    /// </summary>
    public ParameterResource PasswordParameter { get; }

    /// <inheritdoc/>
    public override string ResourceTypeDisplayName => "Garage (AWS)";

    /// <summary>
    /// Gets the username reference.
    /// </summary>
    internal ReferenceExpression UserNameReference
    {
        get
        {
            if (this.UserNameParameter is { } userNameParameter)
            {
                return ReferenceExpression.Create($"{userNameParameter}");
            }

            var builder = new ReferenceExpressionBuilder();
            builder.AppendLiteral(DefaultRootUser);
            return builder.Build();
        }
    }
}