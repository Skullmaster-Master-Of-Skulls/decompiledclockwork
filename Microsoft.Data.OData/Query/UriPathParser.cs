using System;
using System.Collections.Generic;

namespace Microsoft.Data.OData.Query
{
	/// <summary>
	/// Parser which consumes the URI path and produces the lexical object model.
	/// </summary>
	// Token: 0x020000E0 RID: 224
	internal sealed class UriPathParser
	{
		/// <summary>
		/// Constructor.
		/// </summary>
		/// <param name="maxSegments">The maximum number of segments for each part of the query.</param>
		// Token: 0x06000577 RID: 1399 RVA: 0x00013496 File Offset: 0x00011696
		internal UriPathParser(int maxSegments)
		{
			this.maxSegments = maxSegments;
		}

		/// <summary>
		/// Parses the <paramref name="escapedRelativePathUri" /> and returns a list of strings for each segment.
		/// </summary>
		/// <param name="escapedRelativePathUri">The relative URI which holds the query to parse.</param>
		/// <returns>a list of strings for each segment in the uri.</returns>
		// Token: 0x06000578 RID: 1400 RVA: 0x000134A8 File Offset: 0x000116A8
		internal string[] ParsePath(string escapedRelativePathUri)
		{
			if (escapedRelativePathUri == null || string.IsNullOrEmpty(escapedRelativePathUri.Trim()))
			{
				return new string[0];
			}
			string[] array = escapedRelativePathUri.Split(new char[] { '/' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length >= this.maxSegments)
			{
				throw new ODataException(Strings.UriQueryPathParser_TooManySegments);
			}
			return array;
		}

		/// <summary>
		/// Returns list of segments in the specified path (eg: /abc/pqr -&gt; abc, pqr).
		/// </summary>
		/// <param name="absoluteUri">The absolute URI of the request.</param>
		/// <param name="serviceBaseUri">The service base URI for the request.</param>
		/// <returns>List of unescaped segments.</returns>
		// Token: 0x06000579 RID: 1401 RVA: 0x000134F8 File Offset: 0x000116F8
		internal ICollection<string> ParsePathIntoSegments(Uri absoluteUri, Uri serviceBaseUri)
		{
			if (!UriUtils.UriInvariantInsensitiveIsBaseOf(serviceBaseUri, absoluteUri))
			{
				throw new ODataException(Strings.UriQueryPathParser_RequestUriDoesNotHaveTheCorrectBaseUri(absoluteUri, serviceBaseUri));
			}
			ICollection<string> collection;
			try
			{
				int num = serviceBaseUri.Segments.Length;
				string[] segments = absoluteUri.Segments;
				List<string> list = new List<string>();
				for (int i = num; i < segments.Length; i++)
				{
					string text = segments[i];
					if (text.Length != 0 && text != "/")
					{
						if (text[text.Length - 1] == '/')
						{
							text = text.Substring(0, text.Length - 1);
						}
						if (list.Count == this.maxSegments)
						{
							throw new ODataException(Strings.UriQueryPathParser_TooManySegments);
						}
						list.Add(Uri.UnescapeDataString(text));
					}
				}
				collection = list.ToArray();
			}
			catch (UriFormatException ex)
			{
				throw new ODataException(Strings.UriQueryPathParser_SyntaxError, ex);
			}
			return collection;
		}

		/// <summary>
		/// The maximum number of segments allowed.
		/// </summary>
		// Token: 0x04000255 RID: 597
		private readonly int maxSegments;
	}
}
