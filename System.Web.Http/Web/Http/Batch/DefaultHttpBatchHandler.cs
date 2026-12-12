using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Batch
{
	/// <summary>Represents the default implementation of <see cref="T:System.Web.Http.Batch.HttpBatchHandler" /> that encodes the HTTP request/response messages as MIME multipart.</summary>
	// Token: 0x02000025 RID: 37
	public class DefaultHttpBatchHandler : HttpBatchHandler
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Http.Batch.DefaultHttpBatchHandler" /> class.</summary>
		/// <param name="httpServer">The <see cref="T:System.Web.Http.HttpServer" /> for handling the individual batch requests.</param>
		// Token: 0x060000F1 RID: 241 RVA: 0x00005084 File Offset: 0x00003284
		public DefaultHttpBatchHandler(HttpServer httpServer)
			: base(httpServer)
		{
			this.ExecutionOrder = BatchExecutionOrder.Sequential;
			this.SupportedContentTypes = new List<string> { "multipart/mixed" };
		}

		/// <summary>Gets or sets the execution order for the batch requests. The default execution order is sequential.</summary>
		/// <returns>The execution order for the batch requests. The default execution order is sequential.</returns>
		// Token: 0x17000038 RID: 56
		// (get) Token: 0x060000F2 RID: 242 RVA: 0x000050B7 File Offset: 0x000032B7
		// (set) Token: 0x060000F3 RID: 243 RVA: 0x000050BF File Offset: 0x000032BF
		public BatchExecutionOrder ExecutionOrder
		{
			get
			{
				return this._executionOrder;
			}
			set
			{
				if (!Enum.IsDefined(typeof(BatchExecutionOrder), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(BatchExecutionOrder));
				}
				this._executionOrder = value;
			}
		}

		/// <summary>Gets the supported content types for the batch request.</summary>
		/// <returns>The supported content types for the batch request.</returns>
		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000F4 RID: 244 RVA: 0x000050F5 File Offset: 0x000032F5
		// (set) Token: 0x060000F5 RID: 245 RVA: 0x000050FD File Offset: 0x000032FD
		public IList<string> SupportedContentTypes { get; private set; }

		/// <summary>Creates the batch response message.</summary>
		/// <returns>The batch response message.</returns>
		/// <param name="responses">The responses for the batch requests.</param>
		/// <param name="request">The original request containing all the batch requests.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		// Token: 0x060000F6 RID: 246 RVA: 0x00005108 File Offset: 0x00003308
		public virtual Task<HttpResponseMessage> CreateResponseMessageAsync(IList<HttpResponseMessage> responses, HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (responses == null)
			{
				throw Error.ArgumentNull("responses");
			}
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			MultipartContent multipartContent = new MultipartContent("mixed");
			foreach (HttpResponseMessage httpResponseMessage in responses)
			{
				multipartContent.Add(new HttpMessageContent(httpResponseMessage));
			}
			HttpResponseMessage httpResponseMessage2 = request.CreateResponse();
			httpResponseMessage2.Content = multipartContent;
			return Task.FromResult<HttpResponseMessage>(httpResponseMessage2);
		}

		/// <summary>Processes the batch requests.</summary>
		/// <returns>The result of the operation.</returns>
		/// <param name="request">The batch request.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		// Token: 0x060000F7 RID: 247 RVA: 0x00005458 File Offset: 0x00003658
		public override async Task<HttpResponseMessage> ProcessBatchAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			this.ValidateRequest(request);
			IList<HttpRequestMessage> subRequests = await this.ParseBatchRequestsAsync(request, cancellationToken);
			HttpResponseMessage httpResponseMessage;
			try
			{
				IList<HttpResponseMessage> responses = await this.ExecuteRequestMessagesAsync(subRequests, cancellationToken);
				httpResponseMessage = await this.CreateResponseMessageAsync(responses, request, cancellationToken);
			}
			finally
			{
				IEnumerator<HttpRequestMessage> enumerator = subRequests.GetEnumerator();
				try
				{
					while (enumerator.MoveNext())
					{
						HttpRequestMessage httpRequestMessage = enumerator.Current;
						request.RegisterForDispose(httpRequestMessage.GetResourcesForDisposal());
						request.RegisterForDispose(httpRequestMessage);
					}
				}
				finally
				{
					bool flag;
					if (flag && enumerator != null)
					{
						enumerator.Dispose();
					}
				}
			}
			return httpResponseMessage;
		}

		/// <summary>Executes the batch request messages.</summary>
		/// <returns>A collection of <see cref="T:System.Net.Http.HttpResponseMessage" /> for the batch requests.</returns>
		/// <param name="requests">The collection of batch request messages.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		// Token: 0x060000F8 RID: 248 RVA: 0x0000583C File Offset: 0x00003A3C
		public virtual async Task<IList<HttpResponseMessage>> ExecuteRequestMessagesAsync(IEnumerable<HttpRequestMessage> requests, CancellationToken cancellationToken)
		{
			if (requests == null)
			{
				throw Error.ArgumentNull("requests");
			}
			List<HttpResponseMessage> responses = new List<HttpResponseMessage>();
			try
			{
				switch (this.ExecutionOrder)
				{
				case BatchExecutionOrder.Sequential:
				{
					using (IEnumerator<HttpRequestMessage> enumerator = requests.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							HttpRequestMessage request2 = enumerator.Current;
							responses.Add(await base.Invoker.SendAsync(request2, cancellationToken));
						}
						goto IL_0273;
					}
					break;
				}
				case BatchExecutionOrder.NonSequential:
					break;
				default:
					goto IL_0273;
				}
				responses.AddRange(await Task.WhenAll<HttpResponseMessage>(requests.Select<HttpRequestMessage, Task<HttpResponseMessage>>((HttpRequestMessage request) => this.Invoker.SendAsync(request, cancellationToken))));
				IL_0273:;
			}
			catch
			{
				List<HttpResponseMessage>.Enumerator enumerator2 = responses.GetEnumerator();
				try
				{
					while (enumerator2.MoveNext())
					{
						HttpResponseMessage httpResponseMessage = enumerator2.Current;
						if (httpResponseMessage != null)
						{
							httpResponseMessage.Dispose();
						}
					}
				}
				finally
				{
					bool flag;
					if (flag)
					{
						((IDisposable)enumerator2).Dispose();
					}
				}
				throw;
			}
			return responses;
		}

		/// <summary>Converts the incoming batch request into a collection of request messages.</summary>
		/// <returns>A collection of <see cref="T:System.Net.Http.HttpRequestMessage" />.</returns>
		/// <param name="request">The request containing the batch request messages.</param>
		/// <param name="cancellationToken">The cancellation token.</param>
		// Token: 0x060000F9 RID: 249 RVA: 0x00005ADC File Offset: 0x00003CDC
		public virtual async Task<IList<HttpRequestMessage>> ParseBatchRequestsAsync(HttpRequestMessage request, CancellationToken cancellationToken)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			List<HttpRequestMessage> requests = new List<HttpRequestMessage>();
			cancellationToken.ThrowIfCancellationRequested();
			MultipartStreamProvider streamProvider = await request.Content.ReadAsMultipartAsync();
			foreach (HttpContent httpContent in streamProvider.Contents)
			{
				cancellationToken.ThrowIfCancellationRequested();
				HttpRequestMessage innerRequest = await httpContent.ReadAsHttpRequestMessageAsync();
				innerRequest.CopyBatchRequestProperties(request);
				requests.Add(innerRequest);
			}
			return requests;
		}

		/// <summary>Validates the incoming request that contains the batch request messages.</summary>
		/// <param name="request">The request containing the batch request messages.</param>
		// Token: 0x060000FA RID: 250 RVA: 0x00005B34 File Offset: 0x00003D34
		public virtual void ValidateRequest(HttpRequestMessage request)
		{
			if (request == null)
			{
				throw Error.ArgumentNull("request");
			}
			if (request.Content == null)
			{
				throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BatchRequestMissingContent));
			}
			MediaTypeHeaderValue contentType = request.Content.Headers.ContentType;
			if (contentType == null)
			{
				throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BatchContentTypeMissing));
			}
			if (!this.SupportedContentTypes.Contains(contentType.MediaType, StringComparer.OrdinalIgnoreCase))
			{
				throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.BadRequest, Error.Format(SRResources.BatchMediaTypeNotSupported, new object[] { contentType.MediaType })));
			}
		}

		// Token: 0x04000047 RID: 71
		private const string MultiPartContentSubtype = "mixed";

		// Token: 0x04000048 RID: 72
		private const string MultiPartMixed = "multipart/mixed";

		// Token: 0x04000049 RID: 73
		private BatchExecutionOrder _executionOrder;
	}
}
