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
| **System.Text.Json hosts** | [SystemTextJson](./src/Jakar.Json.SystemTextJson/README.md): one converter for every framework configured through `JsonSerializerOptions`, such as Npgsql, Blazor, Dapr and Microsoft.Extensions.AI |
| **ASP.NET Core** | [AspNetCore](./src/Jakar.Json.AspNetCore/README.md) (MVC, minimal APIs, TempData) · [OpenApi](./src/Jakar.Json.OpenApi/README.md) (Swashbuckle, Microsoft.AspNetCore.OpenApi) · [SignalR](./src/Jakar.Json.SignalR/README.md) |
| **HTTP clients** | [Http](./src/Jakar.Json.Http/README.md) (`HttpClient`) · [Refit](./src/Jakar.Json.Refit/README.md) · [RestSharp](./src/Jakar.Json.RestSharp/README.md) · [Flurl](./src/Jakar.Json.Flurl/README.md) · [GraphQLClient](./src/Jakar.Json.GraphQLClient/README.md) |
| **Caching** | [Caching](./src/Jakar.Json.Caching/README.md) (HybridCache, `IDistributedCache`) · [FusionCache](./src/Jakar.Json.FusionCache/README.md) · [StackExchangeRedis](./src/Jakar.Json.StackExchangeRedis/README.md) |
| **Data** | [EntityFrameworkCore](./src/Jakar.Json.EntityFrameworkCore/README.md) · [Dapper](./src/Jakar.Json.Dapper/README.md) · [Marten](./src/Jakar.Json.Marten/README.md) · [Cosmos](./src/Jakar.Json.Cosmos/README.md) · [Elasticsearch](./src/Jakar.Json.Elasticsearch/README.md) · [OpenSearch](./src/Jakar.Json.OpenSearch/README.md) |
| **Messaging** | [Kafka](./src/Jakar.Json.Kafka/README.md) · [MassTransit](./src/Jakar.Json.MassTransit/README.md) · [NServiceBus](./src/Jakar.Json.NServiceBus/README.md) · [Wolverine](./src/Jakar.Json.Wolverine/README.md) · [Rebus](./src/Jakar.Json.Rebus/README.md) · [EasyNetQ](./src/Jakar.Json.EasyNetQ/README.md) · [Cap](./src/Jakar.Json.Cap/README.md) |
| **Cloud and workflows** | [AzureCore](./src/Jakar.Json.AzureCore/README.md) (Azure SDK `ObjectSerializer`) · [AwsLambda](./src/Jakar.Json.AwsLambda/README.md) · [Temporal](./src/Jakar.Json.Temporal/README.md) · [DurableTask](./src/Jakar.Json.DurableTask/README.md) · [Quartz](./src/Jakar.Json.Quartz/README.md) |
| **Actors** | [Orleans](./src/Jakar.Json.Orleans/README.md) · [Akka](./src/Jakar.Json.Akka/README.md) |
| **Logging** | [Serilog](./src/Jakar.Json.Serilog/README.md) · [Logging](./src/Jakar.Json.Logging/README.md) (Microsoft.Extensions.Logging JSON console) |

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

Every project is under `src/`, next to `src/Shared/` (build props, shared sources and test models). The solution, `Jakar.Json.slnx`, is at the root.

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
