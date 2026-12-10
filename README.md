# .NET Pairing Exercise

This repository contains the Payment Engine exercise for your pairing session.

## Getting Started

Open the repository in [GitHub Codespaces](https://codespaces.new/clearbank/tech-test-dotnet-pairing?devcontainer_path=.devcontainer/payment-engine/devcontainer.json), or run it locally with the [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0):

```shell
dotnet restore
dotnet build
dotnet test
dotnet run --project src/ClearBank.PaymentEngine.Api
```

To collect code coverage, run:

```shell
dotnet test --collect:"XPlat Code Coverage"
```

Please familiarise yourself with the codebase before the session. You are welcome to explore and experiment locally, but please do not make or submit code changes before the guided pairing session.
