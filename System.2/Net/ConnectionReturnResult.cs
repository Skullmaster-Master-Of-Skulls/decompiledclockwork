using System;
using System.Collections.Generic;
using System.Threading;

namespace System.Net
{
	// Token: 0x020001A2 RID: 418
	internal class ConnectionReturnResult
	{
		// Token: 0x06000FEB RID: 4075 RVA: 0x0005369B File Offset: 0x0005189B
		internal ConnectionReturnResult()
		{
			this.m_Context = new List<ConnectionReturnResult.RequestContext>(5);
		}

		// Token: 0x06000FEC RID: 4076 RVA: 0x000536AF File Offset: 0x000518AF
		internal ConnectionReturnResult(int capacity)
		{
			this.m_Context = new List<ConnectionReturnResult.RequestContext>(capacity);
		}

		// Token: 0x17000377 RID: 887
		// (get) Token: 0x06000FED RID: 4077 RVA: 0x000536C3 File Offset: 0x000518C3
		internal bool IsNotEmpty
		{
			get
			{
				return this.m_Context.Count != 0;
			}
		}

		// Token: 0x06000FEE RID: 4078 RVA: 0x000536D3 File Offset: 0x000518D3
		internal static void Add(ref ConnectionReturnResult returnResult, HttpWebRequest request, CoreResponseData coreResponseData)
		{
			if (coreResponseData == null)
			{
				throw new InternalException();
			}
			if (returnResult == null)
			{
				returnResult = new ConnectionReturnResult();
			}
			returnResult.m_Context.Add(new ConnectionReturnResult.RequestContext(request, coreResponseData));
		}

		// Token: 0x06000FEF RID: 4079 RVA: 0x000536FC File Offset: 0x000518FC
		internal static void AddExceptionRange(ref ConnectionReturnResult returnResult, HttpWebRequest[] requests, Exception exception)
		{
			ConnectionReturnResult.AddExceptionRange(ref returnResult, requests, 0, exception, exception);
		}

		// Token: 0x06000FF0 RID: 4080 RVA: 0x00053708 File Offset: 0x00051908
		internal static void AddExceptionRange(ref ConnectionReturnResult returnResult, HttpWebRequest[] requests, int abortedPipelinedRequestIndex, Exception exception, Exception firstRequestException)
		{
			if (exception == null)
			{
				throw new InternalException();
			}
			if (returnResult == null)
			{
				returnResult = new ConnectionReturnResult(requests.Length);
			}
			for (int i = 0; i < requests.Length; i++)
			{
				if (i == abortedPipelinedRequestIndex)
				{
					returnResult.m_Context.Add(new ConnectionReturnResult.RequestContext(requests[i], firstRequestException));
				}
				else
				{
					returnResult.m_Context.Add(new ConnectionReturnResult.RequestContext(requests[i], exception));
				}
			}
		}

		// Token: 0x06000FF1 RID: 4081 RVA: 0x0005376C File Offset: 0x0005196C
		internal static void SetResponses(ConnectionReturnResult returnResult)
		{
			if (returnResult == null)
			{
				return;
			}
			for (int i = 0; i < returnResult.m_Context.Count; i++)
			{
				try
				{
					HttpWebRequest request = returnResult.m_Context[i].Request;
					request.SetAndOrProcessResponse(returnResult.m_Context[i].CoreResponse);
				}
				catch (Exception ex)
				{
					returnResult.m_Context.RemoveRange(0, i + 1);
					if (returnResult.m_Context.Count > 0)
					{
						ThreadPool.UnsafeQueueUserWorkItem(ConnectionReturnResult.s_InvokeConnectionCallback, returnResult);
					}
					throw;
				}
			}
			returnResult.m_Context.Clear();
		}

		// Token: 0x06000FF2 RID: 4082 RVA: 0x00053808 File Offset: 0x00051A08
		private static void InvokeConnectionCallback(object objectReturnResult)
		{
			ConnectionReturnResult connectionReturnResult = (ConnectionReturnResult)objectReturnResult;
			ConnectionReturnResult.SetResponses(connectionReturnResult);
		}

		// Token: 0x0400131D RID: 4893
		private static readonly WaitCallback s_InvokeConnectionCallback = new WaitCallback(ConnectionReturnResult.InvokeConnectionCallback);

		// Token: 0x0400131E RID: 4894
		private List<ConnectionReturnResult.RequestContext> m_Context;

		// Token: 0x02000745 RID: 1861
		private struct RequestContext
		{
			// Token: 0x060041BF RID: 16831 RVA: 0x00111367 File Offset: 0x0010F567
			internal RequestContext(HttpWebRequest request, object coreResponse)
			{
				this.Request = request;
				this.CoreResponse = coreResponse;
			}

			// Token: 0x040031C2 RID: 12738
			internal HttpWebRequest Request;

			// Token: 0x040031C3 RID: 12739
			internal object CoreResponse;
		}
	}
}
