// -----------------------------------------------------------------------
// <copyright file="ExampleServer.cs" company="Altemiq">
// Copyright (c) Altemiq. All rights reserved.
// </copyright>
// -----------------------------------------------------------------------

namespace Grpc.ApiService;

/// <summary>
/// The example server.
/// </summary>
public class ExampleServer : Altemiq.Protobuf.Service.Example.ExampleBase
{
    /// <inheritdoc />
    public override Task<Altemiq.Protobuf.Service.ActualResponse> Accept(Altemiq.Protobuf.Service.ActualMessage request, Core.ServerCallContext context) => Task.FromResult(
        new Altemiq.Protobuf.Service.ActualResponse
        {
            Id = request.Id,
            Description = request.Description,
            Message = request.Message is { } message
                ? new() { Id = message.Id, Description = message.Description }
                : default,
        });
}