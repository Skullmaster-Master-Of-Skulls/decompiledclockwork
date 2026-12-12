using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Microsoft.Owin.Host.SystemWeb.CallStreams
{
	// Token: 0x0200000C RID: 12
	internal class OutputStream : DelegatingStream
	{
		// Token: 0x06000076 RID: 118 RVA: 0x00003D7B File Offset: 0x00001F7B
		internal OutputStream(HttpResponseBase response, Stream stream, Action start, Action faulted)
			: base(stream)
		{
			this._response = response;
			this._start = start;
			this._faulted = faulted;
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003D9C File Offset: 0x00001F9C
		private void Start(bool force)
		{
			Action start = this._start;
			if (start == null || (!force && this._response.BufferOutput))
			{
				return;
			}
			start();
			this._start = null;
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003DD7 File Offset: 0x00001FD7
		private void Faulted()
		{
			Interlocked.Exchange<Action>(ref this._faulted, delegate
			{
			})();
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003E08 File Offset: 0x00002008
		public override void Write(byte[] buffer, int offset, int count)
		{
			try
			{
				this.Start(false);
				base.Write(buffer, offset, count);
			}
			catch (HttpException)
			{
				this.Faulted();
				throw;
			}
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003E40 File Offset: 0x00002040
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult;
			try
			{
				this.Start(false);
				asyncResult = base.BeginWrite(buffer, offset, count, callback, state);
			}
			catch (HttpException)
			{
				this.Faulted();
				throw;
			}
			return asyncResult;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x00003E80 File Offset: 0x00002080
		public override void EndWrite(IAsyncResult asyncResult)
		{
			try
			{
				base.EndWrite(asyncResult);
			}
			catch (HttpException)
			{
				this.Faulted();
				throw;
			}
		}

		// Token: 0x0600007C RID: 124 RVA: 0x00003EB0 File Offset: 0x000020B0
		public override void WriteByte(byte value)
		{
			try
			{
				this.Start(false);
				base.WriteByte(value);
			}
			catch (HttpException)
			{
				this.Faulted();
				throw;
			}
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00003EE8 File Offset: 0x000020E8
		public override Task WriteAsync(byte[] buffer, int offset, int count, CancellationToken cancellationToken)
		{
			Task task;
			try
			{
				this.Start(false);
				task = base.WriteAsync(buffer, offset, count, cancellationToken);
			}
			catch (HttpException)
			{
				this.Faulted();
				throw;
			}
			return task;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x00003F24 File Offset: 0x00002124
		public override void Flush()
		{
			try
			{
				this.Start(true);
				this._response.Flush();
			}
			catch (HttpException)
			{
				this.Faulted();
				throw;
			}
		}

		// Token: 0x0600007F RID: 127 RVA: 0x00004098 File Offset: 0x00002298
		public override async Task FlushAsync(CancellationToken cancellationToken)
		{
			try
			{
				this.Start(true);
				await Task.Factory.FromAsync(new Func<AsyncCallback, object, IAsyncResult>(this._response.BeginFlush), new Action<IAsyncResult>(this._response.EndFlush), TaskCreationOptions.None);
			}
			catch (HttpException)
			{
				this.Faulted();
				throw;
			}
		}

		// Token: 0x0400001B RID: 27
		private readonly HttpResponseBase _response;

		// Token: 0x0400001C RID: 28
		private volatile Action _start;

		// Token: 0x0400001D RID: 29
		private Action _faulted;
	}
}
