using System;
using System.IO;
using System.Net;
using NLog.Common;

namespace NLog.Internal.NetworkSenders
{
	/// <summary>
	/// Network sender which uses HTTP or HTTPS POST.
	/// </summary>
	// Token: 0x0200009B RID: 155
	internal class HttpNetworkSender : NetworkSender
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Internal.NetworkSenders.HttpNetworkSender" /> class.
		/// </summary>
		/// <param name="url">The network URL.</param>
		// Token: 0x06000503 RID: 1283 RVA: 0x0000AC16 File Offset: 0x00008E16
		public HttpNetworkSender(string url)
			: base(url)
		{
		}

		/// <summary>
		/// Actually sends the given text over the specified protocol.
		/// </summary>
		/// <param name="bytes">The bytes to be sent.</param>
		/// <param name="offset">Offset in buffer.</param>
		/// <param name="length">Number of bytes to send.</param>
		/// <param name="asyncContinuation">The async continuation to be invoked after the buffer has been sent.</param>
		/// <remarks>To be overridden in inheriting classes.</remarks>
		// Token: 0x06000504 RID: 1284 RVA: 0x0000AD1C File Offset: 0x00008F1C
		protected override void DoSend(byte[] bytes, int offset, int length, AsyncContinuation asyncContinuation)
		{
			WebRequest webRequest = WebRequest.Create(new Uri(base.Address));
			webRequest.Method = "POST";
			AsyncCallback onResponse = delegate(IAsyncResult r)
			{
				try
				{
					using (webRequest.EndGetResponse(r))
					{
					}
					asyncContinuation(null);
				}
				catch (Exception ex)
				{
					if (ex.MustBeRethrown())
					{
						throw;
					}
					asyncContinuation(ex);
				}
			};
			AsyncCallback asyncCallback = delegate(IAsyncResult r)
			{
				try
				{
					using (Stream stream = webRequest.EndGetRequestStream(r))
					{
						stream.Write(bytes, offset, length);
					}
					webRequest.BeginGetResponse(onResponse, null);
				}
				catch (Exception ex2)
				{
					if (ex2.MustBeRethrown())
					{
						throw;
					}
					asyncContinuation(ex2);
				}
			};
			webRequest.BeginGetRequestStream(asyncCallback, null);
		}
	}
}
