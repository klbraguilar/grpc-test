using Grpc.Core;

namespace grpc_server.Services;

public class GreeterService(ILogger<GreeterService> logger) : Greeter.GreeterBase
{
    public override Task<HelloReply> SayHello(HelloRequest request, ServerCallContext context)
    {
        logger.LogInformation("The message is received from {Name}", request.Name);

        return Task.FromResult(new HelloReply
        {
            Message = "Hello " + request.Name
        });
    }

    public override Task<HelloReply> GreetNewEmployee(Employee request, ServerCallContext context)
    {
        return Task.FromResult(new HelloReply
        {
            Message = "Welcome to the Company " + request.Name
        });
    }
}
