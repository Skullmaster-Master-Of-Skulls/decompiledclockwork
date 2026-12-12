using System;
using System.IO;
using System.Net;
using Microsoft.Data.OData;

namespace System.Data.Services.Client
{
	/// <summary>
	/// Class which implements the <see cref="T:System.IAsyncResult" /> for the GetReadStream operation.
	/// Note that this effectively behaves as a simple wrapper around the IAsyncResult returned
	/// by the underlying HttpWebRequest, although it's implemented fully on our own to get the same
	/// behavior as other IAsyncResult objects returned by the client library.
	/// </summary>
	// Token: 0x020000B4 RID: 180
	internal class GetReadStreamResult : BaseAsyncResult
	{
		/// <summary>
		/// Constructs a new async result object
		/// </summary>
		/// <param name="context">The source of the operation.</param>
		/// <param name="method">Name of the method which is invoked asynchronously.</param>
		/// <param name="request">The <see cref="T:System.Net.HttpWebRequest" /> object which is wrapped by this async result.</param>
		/// <param name="callback">User specified callback for the async operation.</param>
		/// <param name="state">User state for the async callback.</param>
		/// <param name="streamDescriptor">stream descriptor whose value is getting queried.</param>
		// Token: 0x060005C3 RID: 1475 RVA: 0x00015E4C File Offset: 0x0001404C
		internal GetReadStreamResult(DataServiceContext context, string method, ODataRequestMessageWrapper request, AsyncCallback callback, object state, StreamDescriptor streamDescriptor)
			: base(context, method, callback, state)
		{
			this.requestMessage = request;
			base.Abortable = request;
			this.streamDescriptor = streamDescriptor;
			this.requestInfo = new RequestInfo(context);
		}

		/// <summary>
		/// Begins the async request
		/// </summary>
		// Token: 0x060005C4 RID: 1476 RVA: 0x00015E7C File Offset: 0x0001407C
		internal void Begin()
		{
			try
			{
				IAsyncResult asyncResult = BaseAsyncResult.InvokeAsync(new Func<AsyncCallback, object, IAsyncResult>(this.requestMessage.BeginGetResponse), new AsyncCallback(this.AsyncEndGetResponse), null);
				base.SetCompletedSynchronously(asyncResult.CompletedSynchronously);
			}
			catch (Exception ex)
			{
				base.HandleFailure(ex);
				throw;
			}
			finally
			{
				base.HandleCompleted();
			}
		}

		/// <summary>
		/// Ends the request and creates the response object.
		/// </summary>
		/// <returns>The response object for this request.</returns>
		// Token: 0x060005C5 RID: 1477 RVA: 0x00015EEC File Offset: 0x000140EC
		internal DataServiceStreamResponse End()
		{
			if (this.responseMessage != null)
			{
				this.streamDescriptor.ETag = this.responseMessage.GetHeader("ETag");
				this.streamDescriptor.ContentType = this.responseMessage.GetHeader("Content-Type");
				return new DataServiceStreamResponse(this.responseMessage);
			}
			return null;
		}

		/// <summary>
		/// Executes the request synchronously.
		/// </summary>
		/// <returns>
		/// The response object for this request.
		/// </returns>
		// Token: 0x060005C6 RID: 1478 RVA: 0x00015F48 File Offset: 0x00014148
		internal DataServiceStreamResponse Execute()
		{
			try
			{
				this.responseMessage = this.requestInfo.GetSyncronousResponse(this.requestMessage, true);
			}
			catch (Exception ex)
			{
				base.HandleFailure(ex);
				throw;
			}
			finally
			{
				base.SetCompleted();
				this.CompletedRequest();
			}
			if (base.Failure != null)
			{
				throw base.Failure;
			}
			return this.End();
		}

		/// <summary>invoked for derived classes to cleanup before callback is invoked</summary>
		// Token: 0x060005C7 RID: 1479 RVA: 0x00015FBC File Offset: 0x000141BC
		protected override void CompletedRequest()
		{
			if (this.responseMessage != null)
			{
				InvalidOperationException ex = null;
				if (!WebUtil.SuccessStatusCode((HttpStatusCode)this.responseMessage.StatusCode))
				{
					ex = BaseSaveResult.GetResponseText(new Func<Stream>(this.responseMessage.GetStream), (HttpStatusCode)this.responseMessage.StatusCode);
				}
				if (ex != null)
				{
					WebUtil.DisposeMessage(this.responseMessage);
					base.HandleFailure(ex);
				}
			}
		}

		/// <summary>Set the AsyncWait and invoke the user callback.</summary>
		/// <param name="pereq">the request object</param>
		/// <remarks>This method is not implemented for this class.</remarks>
		// Token: 0x060005C8 RID: 1480 RVA: 0x0001601E File Offset: 0x0001421E
		protected override void HandleCompleted(BaseAsyncResult.PerRequest pereq)
		{
			Error.ThrowInternalError(InternalError.InvalidHandleCompleted);
		}

		/// <summary>
		/// Async callback registered with the underlying HttpWebRequest object.
		/// </summary>
		/// <param name="asyncResult">The async result associated with the HttpWebRequest operation.</param>
		// Token: 0x060005C9 RID: 1481 RVA: 0x00016028 File Offset: 0x00014228
		protected override void AsyncEndGetResponse(IAsyncResult asyncResult)
		{
			try
			{
				base.SetCompletedSynchronously(asyncResult.CompletedSynchronously);
				ODataRequestMessageWrapper odataRequestMessageWrapper = Util.NullCheck<ODataRequestMessageWrapper>(this.requestMessage, InternalError.InvalidEndGetResponseRequest);
				this.responseMessage = this.requestInfo.EndGetResponse(odataRequestMessageWrapper, asyncResult);
				base.SetCompleted();
			}
			catch (Exception ex)
			{
				if (base.HandleFailure(ex))
				{
					throw;
				}
			}
			finally
			{
				base.HandleCompleted();
			}
		}

		/// <summary>The web request this class wraps (effectively)</summary>
		// Token: 0x0400031C RID: 796
		private readonly ODataRequestMessageWrapper requestMessage;

		/// <summary>descriptor of the stream which is getting queried.</summary>
		// Token: 0x0400031D RID: 797
		private readonly StreamDescriptor streamDescriptor;

		/// <summary>RequestInfo for this request.</summary>
		// Token: 0x0400031E RID: 798
		private readonly RequestInfo requestInfo;

		/// <summary>IODataResponseMessage containing all the response information.</summary>
		// Token: 0x0400031F RID: 799
		private IODataResponseMessage responseMessage;
	}
}
