using System;
using System.Collections;
using System.Threading;
using Microsoft.Web.Services3.Addressing;

namespace Microsoft.Web.Services3.Messaging
{
	// Token: 0x020000A4 RID: 164
	public abstract class SoapInputChannel : SoapChannel, ISoapInputChannel, ISoapChannel
	{
		// Token: 0x0600050E RID: 1294 RVA: 0x00014678 File Offset: 0x00013678
		protected SoapInputChannel(EndpointReference endpoint)
		{
			if (endpoint == null)
			{
				throw new ArgumentNullException("endpoint");
			}
			this._endpoint = (EndpointReference)endpoint.Clone();
			this._queue = new Queue();
			this._syncRoot = new object();
			this._waitHandle = new ManualResetEvent(false);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x000146D2 File Offset: 0x000136D2
		public override void Close()
		{
			base.Close();
			if (this._waitHandle != null)
			{
				this._waitHandle.Close();
				this._waitHandle = null;
			}
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x000146F4 File Offset: 0x000136F4
		public virtual IAsyncResult BeginReceive(AsyncCallback callback, object state)
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException(SR.GetString("WSE801"));
			}
			IAsyncResult asyncResult;
			lock (this._syncRoot)
			{
				asyncResult = new WaitHandleAsyncResult(this._waitHandle, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x00014750 File Offset: 0x00013750
		public virtual SoapEnvelope EndReceive(IAsyncResult result)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			if (this.IsClosed)
			{
				throw new InvalidOperationException(SR.GetString("WSE801"));
			}
			SoapEnvelope soapEnvelope2;
			lock (this._syncRoot)
			{
				SoapEnvelope soapEnvelope = this._queue.Dequeue() as SoapEnvelope;
				if (this._queue.Count == 0)
				{
					this._waitHandle.Reset();
				}
				soapEnvelope2 = soapEnvelope;
			}
			return soapEnvelope2;
		}

		// Token: 0x17000124 RID: 292
		// (get) Token: 0x06000512 RID: 1298 RVA: 0x000147D8 File Offset: 0x000137D8
		public virtual EndpointReference LocalEndpoint
		{
			get
			{
				return this._endpoint;
			}
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x000147E0 File Offset: 0x000137E0
		public virtual SoapEnvelope Receive()
		{
			this._waitHandle.WaitOne();
			if (this.IsClosed)
			{
				throw new InvalidOperationException(SR.GetString("WSE801"));
			}
			SoapEnvelope soapEnvelope2;
			lock (this._syncRoot)
			{
				SoapEnvelope soapEnvelope = this._queue.Dequeue() as SoapEnvelope;
				if (this._queue.Count == 0)
				{
					this._waitHandle.Reset();
				}
				soapEnvelope2 = soapEnvelope;
			}
			return soapEnvelope2;
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x00014864 File Offset: 0x00013864
		public virtual void Enqueue(SoapEnvelope message)
		{
			if (this.IsClosed)
			{
				throw new InvalidOperationException(SR.GetString("WSE801"));
			}
			if (message == null)
			{
				throw new ArgumentNullException("message");
			}
			lock (this._syncRoot)
			{
				this._queue.Enqueue(message);
				if (this._queue.Count == 1)
				{
					this._waitHandle.Set();
				}
			}
		}

		// Token: 0x040004B0 RID: 1200
		private EndpointReference _endpoint;

		// Token: 0x040004B1 RID: 1201
		private object _syncRoot;

		// Token: 0x040004B2 RID: 1202
		private Queue _queue;

		// Token: 0x040004B3 RID: 1203
		private ManualResetEvent _waitHandle;
	}
}
