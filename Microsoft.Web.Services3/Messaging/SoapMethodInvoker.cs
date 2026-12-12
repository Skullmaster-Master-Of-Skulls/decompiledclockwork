using System;
using System.Threading;
using System.Web;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000BC RID: 188
	public abstract class SoapMethodInvoker
	{
		// Token: 0x060005FD RID: 1533
		public abstract SoapEnvelope Invoke(SoapEnvelope message);

		// Token: 0x060005FE RID: 1534 RVA: 0x00018AD8 File Offset: 0x00017AD8
		public void InvokeBackground(SoapEnvelope message)
		{
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			if (!this.OneWay)
			{
				throw new InvalidOperationException(SR.GetString("WSE2130"));
			}
			SoapMethodInvoker.BackgroundState backgroundState = new SoapMethodInvoker.BackgroundState();
			backgroundState.Context = HttpContext.Current;
			backgroundState.Message = message;
			ThreadPool.QueueUserWorkItem(new WaitCallback(this.OnInvokeBackground), backgroundState);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x00018B38 File Offset: 0x00017B38
		private void OnInvokeBackground(object state)
		{
			if (state != null && state is SoapMethodInvoker.BackgroundState)
			{
				SoapMethodInvoker.BackgroundState backgroundState = state as SoapMethodInvoker.BackgroundState;
				HttpContext.Current = backgroundState.Context;
				try
				{
					this.Invoke(backgroundState.Message);
				}
				catch
				{
				}
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x06000600 RID: 1536
		public abstract bool OneWay { get; }

		// Token: 0x020000BD RID: 189
		private class BackgroundState
		{
			// Token: 0x040004FA RID: 1274
			public HttpContext Context;

			// Token: 0x040004FB RID: 1275
			public SoapEnvelope Message;
		}
	}
}
