// Jakar.Json.Refit
// 10/17/2026

using System.Net.Http;
using System.Text;
using Jakar.Json.Http;
using Refit;



namespace Jakar.Json.Refit;


/// <summary>
///     Refit's content serializer on Jakar.Json: <c>RestService.ForGenerated&lt;IOrdersApi&gt;(client, new RefitSettings().UseJakarJson())</c>. Bodies of <c>[JsonModel]</c> types (and arrays, lists
///     and collection interfaces of them) are written and read by Jakar.Json; every other type goes to <see cref="Fallback"/>.
/// </summary>
/// <param name="fallback"> Serializes the types Jakar.Json can't. Defaults to Refit's <see cref="SystemTextJsonContentSerializer"/>. </param>
public sealed class JakarJsonContentSerializer( IHttpContentSerializer? fallback = null ) : IHttpContentSerializer, ISynchronousContentDeserializer, IContentSerializerNameStyle
{
    /// <summary> Handles every type Jakar.Json can't, and decides which attributes name query-string and form fields. </summary>
    public IHttpContentSerializer Fallback { get; } = fallback ?? new SystemTextJsonContentSerializer();


    public HttpContent ToHttpContent<T>( T item ) => JsonModels<T>.IsSupported
                                                         ? JakarJsonContent.Create(item)
                                                         : Fallback.ToHttpContent(item);

    public Task<T?> FromHttpContentAsync<T>( HttpContent content, CancellationToken cancellationToken = default ) => JsonModels<T>.IsSupported
                                                                                                                       ? content.ReadFromJakarJsonAsync<T>(cancellationToken)
                                                                                                                       : Fallback.FromHttpContentAsync<T>(content, cancellationToken);

    /// <summary> Delegated to <see cref="Fallback"/>: which attributes Refit's generated code reads query-string and form field names from (System.Text.Json's when the fallback doesn't say). </summary>
    public ContentSerializerNameStyle NameStyle => Fallback is IContentSerializerNameStyle style
                                                       ? style.NameStyle
                                                       : ContentSerializerNameStyle.SystemTextJson;

    /// <summary> Reads an already-buffered body synchronously (Refit's <c>ApiException.GetContentAs&lt;T&gt;</c> and <c>TryGetContentAs&lt;T&gt;</c>). </summary>
    /// <exception cref="NotSupportedException"> <typeparamref name="T"/> isn't a Jakar.Json type and <see cref="Fallback"/> can't deserialize synchronously. </exception>
    public T? DeserializeFromString<T>( string content )
    {
        if ( JsonModels<T>.IsSupported ) { return JsonModels<T>.Read(Encoding.UTF8.GetBytes(content)); }

        return Fallback is ISynchronousContentDeserializer synchronous
                   ? synchronous.DeserializeFromString<T>(content)
                   : throw new NotSupportedException($"{Fallback.GetType().FullName} can't deserialize {typeof(T).FullName} synchronously.");
    }
}



public static class JakarJsonRefitSettingsExtensions
{
    /// <summary> Uses <see cref="JakarJsonContentSerializer"/>, with the current content serializer as its fallback. Returns <paramref name="settings"/>. </summary>
    public static RefitSettings UseJakarJson( this RefitSettings settings )
    {
        ArgumentNullException.ThrowIfNull(settings);
        if ( settings.ContentSerializer is not JakarJsonContentSerializer ) { settings.ContentSerializer = new JakarJsonContentSerializer(settings.ContentSerializer); }

        return settings;
    }
}
