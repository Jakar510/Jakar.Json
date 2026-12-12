# Jakar.Json

A reflection-free, allocation-free JSON serializer for .NET 11, with integrations for the frameworks and libraries .NET apps serialize through. **Contributions and ideas are welcome.**

| Package | What it is |
|---|---|
| [Jakar.Json](./src/Jakar.Json/README.md)  | `[JsonModel]` source-generates UTF-16 and UTF-8 readers and writers. It also includes a JSON tape and a DOM; no System.Text.Json dependency. It ships its source generator and code fixes. The design is in [SPEC.md](./src/Jakar.Json/SPEC.md). |

**Specification:** [SPEC.md](./src/Jakar.Json/SPEC.md) covers the design, the JSON rules, the generator, the guarantees and the benchmark results.

Jakar.Json depends on [Jakar.Spans](https://github.com/Jakar510/Jakar.Spans); [Jakar.Extensions](https://github.com/Jakar510/Jakar.Extensions) builds on Jakar.Json.

## Integrations

Each integration reads and writes `[JsonModel]` types, and arrays, lists and collection interfaces of them, with Jakar.Json. Other types are left to the host's own serializer, so you can adopt it one model at a time. [INTEGRATIONS.md](./INTEGRATIONS.md) has the full survey, including the hosts with no serializer seam.

| Area | Packages |
|---|---|
| **System.Text.Json hosts** | [SystemTextJson](./src/Integrations/System.Text.Json/Jakar.Json.SystemTextJson/README.md): one converter for every framework configured through `JsonSerializerOptions`, such as Npgsql, Blazor, Dapr and Microsoft.Extensions.AI |
| **ASP.NET Core** | [AspNetCore](./src/Integrations/AspNetCore/Jakar.Json.AspNetCore/README.md) (MVC, minimal APIs, TempData) · [OpenApi](./src/Integrations/AspNetCore/Jakar.Json.OpenApi/README.md) (Swashbuckle, Microsoft.AspNetCore.OpenApi) · [SignalR](./src/Integrations/AspNetCore/Jakar.Json.SignalR/README.md) |
| **HTTP clients** | [Http](./src/Integrations/Http/Jakar.Json.Http/README.md) (`HttpClient`) · [Refit](./src/Integrations/Http/Jakar.Json.Refit/README.md) · [RestSharp](./src/Integrations/Http/Jakar.Json.RestSharp/README.md) · [Flurl](./src/Integrations/Http/Jakar.Json.Flurl/README.md) · [GraphQLClient](./src/Integrations/Http/Jakar.Json.GraphQLClient/README.md) |
| **Caching** | [Caching](./src/Integrations/Caching/Jakar.Json.Caching/README.md) (HybridCache, `IDistributedCache`) · [FusionCache](./src/Integrations/Caching/Jakar.Json.FusionCache/README.md) · [StackExchangeRedis](./src/Integrations/Caching/Jakar.Json.StackExchangeRedis/README.md) |
| **Data** | [EntityFrameworkCore](./src/Integrations/Database/Jakar.Json.EntityFrameworkCore/README.md) · [Dapper](./src/Integrations/Database/Jakar.Json.Dapper/README.md) · [Marten](./src/Integrations/Database/Jakar.Json.Marten/README.md) · [Cosmos](./src/Integrations/Database/Jakar.Json.Cosmos/README.md) · [Elasticsearch](./src/Integrations/Search/Jakar.Json.Elasticsearch/README.md) · [OpenSearch](./src/Integrations/Search/Jakar.Json.OpenSearch/README.md) |
| **Messaging** | [Kafka](./src/Integrations/Messaging/Jakar.Json.Kafka/README.md) · [MassTransit](./src/Integrations/Messaging/Jakar.Json.MassTransit/README.md) · [NServiceBus](./src/Integrations/Messaging/Jakar.Json.NServiceBus/README.md) · [Wolverine](./src/Integrations/Messaging/Jakar.Json.Wolverine/README.md) · [Rebus](./src/Integrations/Messaging/Jakar.Json.Rebus/README.md) · [EasyNetQ](./src/Integrations/Messaging/Jakar.Json.EasyNetQ/README.md) · [Cap](./src/Integrations/Messaging/Jakar.Json.Cap/README.md) |
| **Cloud and workflows** | [AzureCore](./src/Integrations/Cloud/Jakar.Json.AzureCore/README.md) (Azure SDK `ObjectSerializer`) · [AwsLambda](./src/Integrations/Cloud/Jakar.Json.AwsLambda/README.md) · [Temporal](./src/Integrations/Workflows/Jakar.Json.Temporal/README.md) · [DurableTask](./src/Integrations/Workflows/Jakar.Json.DurableTask/README.md) · [Quartz](./src/Integrations/Workflows/Jakar.Json.Quartz/README.md) |
| **Actors** | [Orleans](./src/Integrations/Actors/Jakar.Json.Orleans/README.md) · [Akka](./src/Integrations/Actors/Jakar.Json.Akka/README.md) |
| **Logging** | [Serilog](./src/Integrations/Logging/Jakar.Json.Serilog/README.md) · [Logging](./src/Integrations/Logging/Jakar.Json.Logging/README.md) (Microsoft.Extensions.Logging JSON console) |

## Benchmarks

Mean time per operation at ≈ 200 B / 10 KB / 1 MB of JSON (an order with 1, 75 or 7,500 lines). BenchmarkDotNet 0.15.8, default job, in-process, .NET 11.0.0, x64 (Ryzen 9 3900X), 12/12/2026. Source: [`JakarJson_Benchmarks.cs`](./src/Jakar.Json.Benchmarks/JakarJson_Benchmarks.cs) (`--filter *JakarJson*`).

| Operation | Jakar.Json | System.Text.Json (source-generated) | Newtonsoft.Json |
|---|---|---|---|
| Serialize to `string` | **408 ns / 12.5 µs / 1.32 ms** | 512 ns / 18.1 µs / 1.92 ms | 1.62 µs / 48.7 µs / 5.12 ms |
| … into a caller `char` buffer | **403 ns / 11.7 µs / 1.07 ms**, 0 B | — | — |
| Serialize to UTF-8 `byte[]` | **423 ns / 15.9 µs / 1.61 ms** | 463 ns / 17.3 µs / 1.79 ms | 2.37 µs / 59.9 µs / 6.00 ms |
| … into a caller `byte` buffer | **442 ns / 15.7 µs / 1.53 ms**, 0 B | — | — |
| Serialize to a `Stream` | **402 ns / 16.0 µs / 1.56 ms**, 0 B | 500 ns / 16.8 µs / 2.34 ms | 2.36 µs / 58.5 µs / 5.64 ms |
| Deserialize from `string` | **963 ns / 30.7 µs / 3.08 ms** | 1.47 µs / 49.2 µs / 4.75 ms | 2.65 µs / 72.1 µs / 7.20 ms |
| Deserialize from UTF-8 | **982 ns / 32.4 µs / 3.23 ms** | 1.39 µs / 48.2 µs / 4.70 ms | 2.80 µs / 75.1 µs / 7.53 ms |
| Navigate read-only (`JsonTape` vs `JsonDocument`) | **675 ns / 21.5 µs / 2.16 ms** | 956 ns / 34.3 µs / 3.49 ms | — |
| DOM parse and sum (`JNode` vs `JsonNode` / `JObject`) | **1.56 µs / 51.5 µs / 7.02 ms** | 1.76 µs / 62.0 µs / 8.57 ms | 3.23 µs / 115 µs / 43.7 ms |

Jakar.Json is faster than System.Text.Json in every row and allocates the same or less, except the ≈ 200 B DOM row (4% more). System.Text.Json allocates 2.35× / 1.16× / 1.06× as much on deserialization. Relative figures and notes are in [SPEC.md §12.1](./src/Jakar.Json/SPEC.md#121-benchmark-results).

## Repository

Projects are under `src/`: the core (Jakar.Json, its generator, tests, benchmarks and the AOT check) at the top, next to `src/Shared/` (build props, shared sources and test models), and the integrations and their tests in `src/Integrations/<Area>/`, one folder per solution folder (AspNetCore, Http, Caching, Database, Search, Messaging, Cloud, Workflows, Actors, Logging, System.Text.Json). The solution, `Jakar.Json.slnx`, is at the root.

| Project | Purpose |
|---|---|
| `Jakar.Json.Generator`, `Jakar.Json.Generator.CodeFixes` | The source generator, analyzers and code fixes (packed into Jakar.Json). |
| `Jakar.Json.<Host>` | The integration packages. Most import `src/Shared/Integration.props`, which provides the package metadata, the Jakar.Json reference and the shared helpers in `src/Shared/*.cs`. |
| `Jakar.Json.Tests`, `Jakar.Json.Generator.Tests`, `Jakar.Json.<Host>.Tests` | NUnit test suites. The integration suites import `src/Shared/Tests.props` and share the models in `src/Shared/TestModels`. |
| `Jakar.Json.Tests.WebApi` | A sample ASP.NET Core app (MVC and minimal APIs) using Jakar.Json.AspNetCore. |
| `Jakar.Json.Benchmarks` | BenchmarkDotNet: Jakar.Json vs System.Text.Json vs Newtonsoft.Json (`--filter *JakarJson*`), and a `--profile` loop for dotnet-trace. |
| `AotCompatibility.TestApp` | Checks that Jakar.Json publishes with Native AOT and full trimming without warnings. |

The integrations reference Jakar.Json through `src/Shared/JakarJson.props`: in **Release**, the released package at the version in `Directory.Packages.props`; in any other configuration (Debug), the `Jakar.Json` project and its generator in this repository, so changes to them are used without packing. Building or testing in Release therefore needs that Jakar.Json version on a package feed; CI and the publish workflow pack it from the same commit first.

Jakar.Spans comes from NuGet. Until it's on nuget.org, `nuget.config` also reads the local feed `W:\WorkSpace\LocalNuGet`.

```sh
dotnet test Jakar.Json.slnx -c Release
dotnet pack Jakar.Json/Jakar.Json.csproj -c Release -o nupkg
dotnet pack Jakar.Json.Kafka/Jakar.Json.Kafka.csproj -c Release -o nupkg   # any package
```

Every push to `master` publishes all packages whose version isn't on nuget.org yet (`.github/workflows/publish.yml`).

## Versioning

Versions are **`<.NET major>.<library major>.<library minor>`**:

| Part | Meaning |
|---|---|
| .NET major | The .NET version the package targets (11 for .NET 11). |
| Library major | Breaking changes: removed or changed public API, or a different wire format. |
| Library minor | New features and fixes that don't break existing code. |

A new package starts at `<.NET major>.1.0`. Release order: Jakar.Spans, then Jakar.Json, then Jakar.Json.SystemTextJson and Jakar.Json.Http, then the other integrations.

## License

MIT. See [LICENSE.txt](./LICENSE.txt).
