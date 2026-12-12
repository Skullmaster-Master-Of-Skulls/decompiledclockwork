using System;
using System.Globalization;
using System.IO;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Helper methods used by the ODataBatchWriter and ODataBatchReader (and related classes).
	/// </summary>
	// Token: 0x020001D8 RID: 472
	internal static class ODataBatchUtils
	{
		/// <summary>
		/// Creates the URI for a batch request operation.
		/// </summary>
		/// <param name="uri">The uri to process.</param>
		/// <param name="baseUri">The base Uri to use.</param>
		/// <param name="urlResolver">An optional custom URL resolver to resolve URLs for writing them into the payload.</param>
		/// <returns>An URI to be used in the request line of a batch request operation. It uses the <paramref name="urlResolver" />
		/// first and falls back to the defaullt URI building schema if the no URL resolver is specified or the URL resolver
		/// returns null. In the default scheme, the method either returns the specified <paramref name="uri" /> if it was absolute,
		/// or it's combination with the <paramref name="baseUri" /> if it was relative.</returns>
		/// <remarks>
		/// This method will fail if no custom resolution is implemented and the specified <paramref name="uri" /> is 
		/// relative and there's no base URI available.
		/// </remarks>
		// Token: 0x06000EA5 RID: 3749 RVA: 0x00033738 File Offset: 0x00031938
		internal static Uri CreateOperationRequestUri(Uri uri, Uri baseUri, IODataUrlResolver urlResolver)
		{
			Uri uri2;
			if (urlResolver != null)
			{
				uri2 = urlResolver.ResolveUrl(baseUri, uri);
				if (uri2 != null)
				{
					return uri2;
				}
			}
			if (uri.IsAbsoluteUri)
			{
				uri2 = uri;
			}
			else
			{
				if (baseUri == null)
				{
					string text = (UriUtilsCommon.UriToString(uri).StartsWith("$", StringComparison.Ordinal) ? Strings.ODataBatchUtils_RelativeUriStartingWithDollarUsedWithoutBaseUriSpecified(UriUtilsCommon.UriToString(uri)) : Strings.ODataBatchUtils_RelativeUriUsedWithoutBaseUriSpecified(UriUtilsCommon.UriToString(uri)));
					throw new ODataException(text);
				}
				uri2 = UriUtils.UriToAbsoluteUri(baseUri, uri);
			}
			return uri2;
		}

		/// <summary>
		/// Creates a batch operation stream from the specified batch stream.
		/// </summary>
		/// <param name="batchReaderStream">The batch stream to create the operation read stream for.</param>
		/// <param name="headers">The headers of the current part; based on the header we create different, optimized stream implementations.</param>
		/// <param name="operationListener">The operation listener to be passed to the newly created read stream.</param>
		/// <returns>A new <see cref="T:Microsoft.Data.OData.ODataBatchOperationReadStream" /> instance.</returns>
		// Token: 0x06000EA6 RID: 3750 RVA: 0x000337B0 File Offset: 0x000319B0
		internal static ODataBatchOperationReadStream CreateBatchOperationReadStream(ODataBatchReaderStream batchReaderStream, ODataBatchOperationHeaders headers, IODataBatchOperationListener operationListener)
		{
			string text;
			if (!headers.TryGetValue("Content-Length", out text))
			{
				return ODataBatchOperationReadStream.Create(batchReaderStream, operationListener);
			}
			int num = int.Parse(text, CultureInfo.InvariantCulture);
			if (num < 0)
			{
				throw new ODataException(Strings.ODataBatchReaderStream_InvalidContentLengthSpecified(text));
			}
			return ODataBatchOperationReadStream.Create(batchReaderStream, operationListener, num);
		}

		/// <summary>
		/// Creates a batch operation write stream over the specified output stream.
		/// </summary>
		/// <param name="outputStream">The output stream to create the operation write stream over.</param>
		/// <param name="operationListener">The operation listener to be passed to the newly created write stream.</param>
		/// <returns>A new <see cref="T:Microsoft.Data.OData.ODataBatchOperationWriteStream" /> instance.</returns>
		// Token: 0x06000EA7 RID: 3751 RVA: 0x000337F8 File Offset: 0x000319F8
		internal static ODataBatchOperationWriteStream CreateBatchOperationWriteStream(Stream outputStream, IODataBatchOperationListener operationListener)
		{
			return new ODataBatchOperationWriteStream(outputStream, operationListener);
		}

		/// <summary>
		/// Grows the specified byte array by the specified amount.
		/// </summary>
		/// <param name="buffer">The byte array to grow.</param>
		/// <param name="numberOfBytesInBuffer">The number of bytes currently in the buffer.</param>
		/// <param name="requiredByteCount">The number of bytes to be added to the array.</param>
		// Token: 0x06000EA8 RID: 3752 RVA: 0x00033804 File Offset: 0x00031A04
		internal static void EnsureArraySize(ref byte[] buffer, int numberOfBytesInBuffer, int requiredByteCount)
		{
			int num = buffer.Length - numberOfBytesInBuffer;
			if (requiredByteCount <= num)
			{
				return;
			}
			int num2 = requiredByteCount - num;
			byte[] array = buffer;
			buffer = new byte[buffer.Length + num2];
			Buffer.BlockCopy(array, 0, buffer, 0, numberOfBytesInBuffer);
		}
	}
}
