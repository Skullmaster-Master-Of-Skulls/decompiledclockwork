using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData
{
	/// <summary>
	/// Implementation of the batch-specific URL resolver that resolves cross-referencing URLs properly.
	/// </summary>
	// Token: 0x020001E7 RID: 487
	internal sealed class ODataBatchUrlResolver : IODataUrlResolver
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="batchMessageUrlResolver">The URL resolver from the batch message.</param>
		// Token: 0x06000F08 RID: 3848 RVA: 0x00035BB8 File Offset: 0x00033DB8
		internal ODataBatchUrlResolver(IODataUrlResolver batchMessageUrlResolver)
		{
			this.batchMessageUrlResolver = batchMessageUrlResolver;
		}

		/// <summary>
		/// The URL resolver from the batch message.
		/// </summary>
		// Token: 0x17000322 RID: 802
		// (get) Token: 0x06000F09 RID: 3849 RVA: 0x00035BC7 File Offset: 0x00033DC7
		internal IODataUrlResolver BatchMessageUrlResolver
		{
			get
			{
				return this.batchMessageUrlResolver;
			}
		}

		/// <summary>
		/// Method to implement a custom URL resolution scheme.
		/// This method returns null if not custom resolution is desired.
		/// If the method returns a non-null URL that value will be used without further validation.
		/// </summary>
		/// <param name="baseUri">The (optional) base URI to use for the resolution.</param>
		/// <param name="payloadUri">The URI read from the payload.</param>
		/// <returns>
		/// A <see cref="T:System.Uri" /> instance that reflects the custom resolution of the method arguments
		/// into a URL or null if no custom resolution is desired; in that case the default resolution is used.
		/// </returns>
		// Token: 0x06000F0A RID: 3850 RVA: 0x00035BD0 File Offset: 0x00033DD0
		Uri IODataUrlResolver.ResolveUrl(Uri baseUri, Uri payloadUri)
		{
			ExceptionUtils.CheckArgumentNotNull<Uri>(payloadUri, "payloadUri");
			if (this.contentIdCache != null && !payloadUri.IsAbsoluteUri)
			{
				string text = UriUtilsCommon.UriToString(payloadUri);
				if (text.Length > 0 && text[0] == '$')
				{
					int num = text.IndexOf('/', 1);
					string text2;
					if (num > 0)
					{
						text2 = text.Substring(1, num - 1);
					}
					else
					{
						text2 = text.Substring(1);
					}
					if (this.contentIdCache.Contains(text2))
					{
						return payloadUri;
					}
				}
			}
			if (this.batchMessageUrlResolver != null)
			{
				return this.batchMessageUrlResolver.ResolveUrl(baseUri, payloadUri);
			}
			return null;
		}

		/// <summary>
		/// Add the content ID to the hashset of valid content IDs.
		/// </summary>
		/// <param name="contentId">The (non-null) content ID to add.</param>
		// Token: 0x06000F0B RID: 3851 RVA: 0x00035C5D File Offset: 0x00033E5D
		internal void AddContentId(string contentId)
		{
			if (this.contentIdCache == null)
			{
				this.contentIdCache = new HashSet<string>(StringComparer.Ordinal);
			}
			this.contentIdCache.Add(contentId);
		}

		/// <summary>
		/// Checks whether a given (non-null) content ID is already in the content ID cache.
		/// </summary>
		/// <param name="contentId">The content ID to check for.</param>
		/// <returns>true if the content ID cache already contains a content ID with value <paramref name="contentId" />; otherwise false.</returns>
		// Token: 0x06000F0C RID: 3852 RVA: 0x00035C84 File Offset: 0x00033E84
		internal bool ContainsContentId(string contentId)
		{
			return this.contentIdCache != null && this.contentIdCache.Contains(contentId);
		}

		/// <summary>
		/// Resets the cache of content IDs. This is called at the end of each changeset
		/// since content IDs are only unique within a changeset.
		/// </summary>
		// Token: 0x06000F0D RID: 3853 RVA: 0x00035C9C File Offset: 0x00033E9C
		internal void Reset()
		{
			if (this.contentIdCache != null)
			{
				this.contentIdCache.Clear();
			}
		}

		/// <summary>The URL resolver from the batch message.</summary>
		// Token: 0x04000535 RID: 1333
		private readonly IODataUrlResolver batchMessageUrlResolver;

		/// <summary>A hashset with all content IDs used so far in the batch; this is used for cross-referencing URL resolution.</summary>
		// Token: 0x04000536 RID: 1334
		private HashSet<string> contentIdCache;
	}
}
