using System;

namespace Microsoft.Data.OData
{
	/// <summary>Supports custom resolution of URLs found in the payload.</summary>
	/// <remarks>
	/// This interface can be implemented on messages (see <see cref="T:Microsoft.Data.OData.IODataRequestMessage" /> and
	/// <see cref="T:Microsoft.Data.OData.IODataResponseMessage" />). When a message implementing this interface is
	/// passed to an <see cref="T:Microsoft.Data.OData.ODataMessageWriter" /> or <see cref="T:Microsoft.Data.OData.ODataMessageReader" />, the
	/// message writer/reader will use this interface for custom URL resolution.
	/// On writers this means that whenever a URI is written into the payload the resolution
	/// method on this interface is called to resolve a base URI and a payload URI to the
	/// actual URI to be written to the payload. If the method returns null from a resolution
	/// call the default resolution will be used.
	/// On readers this means that a base URI (either from the payload or the reader settings) and
	/// the URI read from the payload are passed to the method. The result is what is being reported
	/// on the OData OM instances. Again if the resolution method returns null the default resolution
	/// kicks in.
	/// </remarks>
	// Token: 0x020001E6 RID: 486
	public interface IODataUrlResolver
	{
		/// <summary>Implements a custom URL resolution scheme. This method returns null if no custom resolution is desired. If the method returns a non-null URL that value will be used without further validation.</summary>
		/// <returns>An instance that reflects the custom resolution of the method arguments into a URL or null if no custom resolution is desired; in that case the default resolution is used.</returns>
		/// <param name="baseUri">The (optional) base URI to use for the resolution.</param>
		/// <param name="payloadUri">The URI read from the payload.</param>
		// Token: 0x06000F07 RID: 3847
		Uri ResolveUrl(Uri baseUri, Uri payloadUri);
	}
}
