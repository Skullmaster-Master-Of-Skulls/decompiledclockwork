using System;
using System.Collections.Generic;
using System.Net;

namespace System.Web.WebPages
{
	/// <summary>Defines extension methods for the <see cref="T:System.Web.HttpResponseBase" /> base class.</summary>
	// Token: 0x0200008C RID: 140
	public static class ResponseExtensions
	{
		/// <summary>Sets the HTTP status code of an HTTP response using the specified HTTP status code enumeration value.</summary>
		/// <param name="response">The HTTP response instance.</param>
		/// <param name="httpStatusCode">The HTTP status code</param>
		// Token: 0x06000459 RID: 1113 RVA: 0x0000D8E5 File Offset: 0x0000BAE5
		public static void SetStatus(this HttpResponseBase response, HttpStatusCode httpStatusCode)
		{
			response.SetStatus((int)httpStatusCode);
		}

		/// <summary>Sets the HTTP status code of an HTTP response using the specified integer value.</summary>
		/// <param name="response">The HTTP response instance.</param>
		/// <param name="httpStatusCode">The HTTP status code.</param>
		// Token: 0x0600045A RID: 1114 RVA: 0x0000D8EE File Offset: 0x0000BAEE
		public static void SetStatus(this HttpResponseBase response, int httpStatusCode)
		{
			response.StatusCode = httpStatusCode;
			response.End();
		}

		/// <summary>Writes a sequence of bytes that represent binary content of the specified MIME type to the output stream of an HTTP response.</summary>
		/// <param name="response">The receiving HTTP response instance.</param>
		/// <param name="data">An array that contains the bytes to write.</param>
		/// <param name="mimeType">The MIME type of the binary content.</param>
		// Token: 0x0600045B RID: 1115 RVA: 0x0000D8FD File Offset: 0x0000BAFD
		public static void WriteBinary(this HttpResponseBase response, byte[] data, string mimeType)
		{
			response.ContentType = mimeType;
			response.WriteBinary(data);
		}

		/// <summary>Writes a sequence of bytes that represent binary content of an unspecified type to the output stream of an HTTP response.</summary>
		/// <param name="response">The HTTP response instance.</param>
		/// <param name="data">An array that contains the bytes to write.</param>
		// Token: 0x0600045C RID: 1116 RVA: 0x0000D90D File Offset: 0x0000BB0D
		public static void WriteBinary(this HttpResponseBase response, byte[] data)
		{
			response.OutputStream.Write(data, 0, data.Length);
		}

		/// <summary>Configures the cache policy of an HTTP response instance.</summary>
		/// <param name="response">The HTTP response instance.</param>
		/// <param name="numberOfSeconds">The length of time, in seconds, before items expire from the cache.</param>
		/// <param name="sliding">true to indicate that items expire from the cache on a sliding basis; false to indicate that items expire when they reach the predefined expiration time.</param>
		/// <param name="varyByParams">The list of all parameters that can be received by a GET or POST operation that affect caching.</param>
		/// <param name="varyByHeaders">The list of all HTTP headers that affect caching.</param>
		/// <param name="varyByContentEncodings">The list of all Content-Encoding headers that affect caching.</param>
		/// <param name="cacheability">One of the enumeration values that specifies how items are cached.</param>
		// Token: 0x0600045D RID: 1117 RVA: 0x0000D91F File Offset: 0x0000BB1F
		public static void OutputCache(this HttpResponseBase response, int numberOfSeconds, bool sliding = false, IEnumerable<string> varyByParams = null, IEnumerable<string> varyByHeaders = null, IEnumerable<string> varyByContentEncodings = null, HttpCacheability cacheability = HttpCacheability.Public)
		{
			ResponseExtensions.OutputCache(new HttpContextWrapper(HttpContext.Current), response.Cache, numberOfSeconds, sliding, varyByParams, varyByHeaders, varyByContentEncodings, cacheability);
		}

		// Token: 0x0600045E RID: 1118 RVA: 0x0000D940 File Offset: 0x0000BB40
		internal static void OutputCache(HttpContextBase httpContext, HttpCachePolicyBase cache, int numberOfSeconds, bool sliding, IEnumerable<string> varyByParams, IEnumerable<string> varyByHeaders, IEnumerable<string> varyByContentEncodings, HttpCacheability cacheability)
		{
			cache.SetCacheability(cacheability);
			cache.SetExpires(httpContext.Timestamp.AddSeconds((double)numberOfSeconds));
			cache.SetMaxAge(new TimeSpan(0, 0, numberOfSeconds));
			cache.SetValidUntilExpires(true);
			cache.SetLastModified(httpContext.Timestamp);
			cache.SetSlidingExpiration(sliding);
			if (varyByParams != null)
			{
				foreach (string text in varyByParams)
				{
					cache.VaryByParams[text] = true;
				}
			}
			if (varyByHeaders != null)
			{
				foreach (string text2 in varyByHeaders)
				{
					cache.VaryByHeaders[text2] = true;
				}
			}
			if (varyByContentEncodings != null)
			{
				foreach (string text3 in varyByContentEncodings)
				{
					cache.VaryByContentEncodings[text3] = true;
				}
			}
		}
	}
}
