using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net.Http;
using System.Web.Http.Controllers;
using System.Web.Http.Hosting;
using System.Web.Http.Routing;

namespace System.Web.Http.Batch
{
	/// <summary> Provides extension methods for the <see cref="T:System.Net.Http.HttpRequestMessage" /> class. </summary>
	// Token: 0x02000026 RID: 38
	[EditorBrowsable(EditorBrowsableState.Never)]
	public static class BatchHttpRequestMessageExtensions
	{
		/// <summary> Copies the properties from another <see cref="T:System.Net.Http.HttpRequestMessage" />. </summary>
		/// <param name="subRequest">The sub-request.</param>
		/// <param name="batchRequest">The batch request that contains the properties to copy.</param>
		// Token: 0x060000FB RID: 251 RVA: 0x00005BDC File Offset: 0x00003DDC
		public static void CopyBatchRequestProperties(this HttpRequestMessage subRequest, HttpRequestMessage batchRequest)
		{
			if (subRequest == null)
			{
				throw new ArgumentNullException("subRequest");
			}
			if (batchRequest == null)
			{
				throw new ArgumentNullException("batchRequest");
			}
			foreach (KeyValuePair<string, object> keyValuePair in batchRequest.Properties)
			{
				if (!BatchHttpRequestMessageExtensions.BatchRequestPropertyExclusions.Contains(keyValuePair.Key))
				{
					subRequest.Properties.Add(keyValuePair);
				}
			}
			HttpRequestContext requestContext = subRequest.GetRequestContext();
			if (requestContext != null)
			{
				BatchHttpRequestContext batchHttpRequestContext = new BatchHttpRequestContext(requestContext)
				{
					Url = new UrlHelper(subRequest)
				};
				subRequest.SetRequestContext(batchHttpRequestContext);
			}
		}

		// Token: 0x0400004B RID: 75
		private const string HttpBatchContextKey = "MS_HttpBatchContext";

		// Token: 0x0400004C RID: 76
		private static readonly string[] BatchRequestPropertyExclusions = new string[]
		{
			HttpPropertyKeys.HttpRouteDataKey,
			HttpPropertyKeys.DisposableRequestResourcesKey,
			HttpPropertyKeys.SynchronizationContextKey,
			HttpPropertyKeys.HttpConfigurationKey,
			"MS_RoutingContext",
			"MS_HttpBatchContext"
		};
	}
}
