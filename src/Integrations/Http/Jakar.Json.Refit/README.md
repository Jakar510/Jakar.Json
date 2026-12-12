# Jakar.Json.Refit

[Jakar.Json](https://github.com/Jakar510/Jakar.Json/blob/master/src/Jakar.Json/README.md) as [Refit](https://github.com/reactiveui/refit)'s content serializer.

```csharp
IOrdersApi api = RestService.ForGenerated<IOrdersApi>(httpClient, new RefitSettings().UseJakarJson());

// or with IHttpClientFactory
services.AddRefitGeneratedClient<IOrdersApi>(new RefitSettings().UseJakarJson());
```

- Request and response bodies of `[JsonModel]` types, and of arrays, lists and collection interfaces of them, are written and read by Jakar.Json. Requests use [Jakar.Json.Http](https://github.com/Jakar510/Jakar.Json/blob/master/src/Integrations/Http/Jakar.Json.Http/README.md)'s `JakarJsonContent`, and responses are streamed.
- Every other type goes to the fallback: the serializer the settings already had, or Refit's `SystemTextJsonContentSerializer`. You can pass your own with `new JakarJsonContentSerializer(fallback)`. Refit 18 builds no System.Text.Json metadata by reflection, so give the fallback a `JsonSerializerContext` (`RefitSettings.ForJsonContext`) or a `TypeInfoResolver` for those types.
- Query-string and form field names follow the fallback's attribute family (`IContentSerializerNameStyle`; System.Text.Json's `[JsonPropertyName]` by default), and `ApiException.GetContentAs<T>` / `TryGetContentAs<T>` read Jakar.Json types synchronously (`ISynchronousContentDeserializer`).

Refit's errors behave as usual: `ApiException`, and `IApiResponse<T>` for non-success statuses.
