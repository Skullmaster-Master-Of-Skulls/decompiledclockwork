using System;
using System.Collections;
using System.Collections.Generic;
using System.Web.Hosting;

namespace System.Web.Caching
{
	/// <summary>Provides helper methods for configuring the output cache.</summary>
	// Token: 0x0200088B RID: 2187
	public static class OutputCacheUtility
	{
		/// <summary>Gets the kernel cache key.</summary>
		/// <param name="originalCacheUrl">The original cache URL.</param>
		/// <param name="response">The HTTP response.</param>
		/// <returns>The kernel cache key If the response can be kernel cached;
		///   otherwise <see langword="null" /> .  </returns>
		// Token: 0x060066D7 RID: 26327 RVA: 0x0016A3F7 File Offset: 0x001685F7
		public static string SetupKernelCaching(string originalCacheUrl, HttpResponse response)
		{
			return response.SetupKernelCaching(originalCacheUrl);
		}

		/// <summary>Flushes the kernel cache for a specific Uniform Resource Identifier (URI).</summary>
		/// <param name="cacheKey">A  string that contains the URI to flush.</param>
		// Token: 0x060066D8 RID: 26328 RVA: 0x0016A400 File Offset: 0x00168600
		public static void FlushKernelCache(string cacheKey)
		{
			UnsafeIISMethods.MgdFlushKernelCache(cacheKey);
		}

		/// <summary>Creates a cache dependency for the response.</summary>
		/// <param name="response">The HTTP response.</param>
		/// <returns>The dependency.</returns>
		// Token: 0x060066D9 RID: 26329 RVA: 0x0016A409 File Offset: 0x00168609
		public static CacheDependency CreateCacheDependency(HttpResponse response)
		{
			return response.CreateCacheDependencyForResponse();
		}

		/// <summary>Gets the response content buffers.</summary>
		/// <param name="response">The response.</param>
		/// <returns>The buffers.</returns>
		// Token: 0x060066DA RID: 26330 RVA: 0x0016A411 File Offset: 0x00168611
		public static ArrayList GetContentBuffers(HttpResponse response)
		{
			return response.GetSnapshot().Buffers;
		}

		/// <summary>Sets the content buffers.</summary>
		/// <param name="response">The HTTP response.</param>
		/// <param name="buffers">The buffers.</param>
		// Token: 0x060066DB RID: 26331 RVA: 0x0016A41E File Offset: 0x0016861E
		public static void SetContentBuffers(HttpResponse response, ArrayList buffers)
		{
			response.SetResponseBuffers(buffers);
		}

		/// <summary>Gets the cache policy validation callback information. </summary>
		/// <param name="response">The response.</param>
		/// <returns>The cache policy validation callback information. </returns>
		// Token: 0x060066DC RID: 26332 RVA: 0x0016A428 File Offset: 0x00168628
		public static IEnumerable<KeyValuePair<HttpCacheValidateHandler, object>> GetValidationCallbacks(HttpResponse response)
		{
			List<KeyValuePair<HttpCacheValidateHandler, object>> list = new List<KeyValuePair<HttpCacheValidateHandler, object>>();
			foreach (object obj in response.Cache.GetValidationCallbacks())
			{
				ValidationCallbackInfo validationCallbackInfo = (ValidationCallbackInfo)obj;
				list.Add(new KeyValuePair<HttpCacheValidateHandler, object>(validationCallbackInfo.handler, validationCallbackInfo.data));
			}
			return list;
		}
	}
}
