using System;
using System.IO;
using System.Net.Sockets;
using System.Security.Permissions;

namespace System.Net
{
	// Token: 0x020001B2 RID: 434
	internal class FtpDataStream : Stream, ICloseEx
	{
		// Token: 0x0600110B RID: 4363 RVA: 0x0005D180 File Offset: 0x0005B380
		internal FtpDataStream(NetworkStream networkStream, FtpWebRequest request, TriState writeOnly)
		{
			this.m_Readable = true;
			this.m_Writeable = true;
			if (writeOnly == TriState.True)
			{
				this.m_Readable = false;
			}
			else if (writeOnly == TriState.False)
			{
				this.m_Writeable = false;
			}
			this.m_NetworkStream = networkStream;
			this.m_Request = request;
		}

		// Token: 0x0600110C RID: 4364 RVA: 0x0005D1BC File Offset: 0x0005B3BC
		protected override void Dispose(bool disposing)
		{
			try
			{
				if (disposing)
				{
					((ICloseEx)this).CloseEx(CloseExState.Normal);
				}
				else
				{
					((ICloseEx)this).CloseEx(CloseExState.Abort | CloseExState.Silent);
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x0600110D RID: 4365 RVA: 0x0005D1F8 File Offset: 0x0005B3F8
		void ICloseEx.CloseEx(CloseExState closeState)
		{
			lock (this)
			{
				if (this.m_Closing)
				{
					return;
				}
				this.m_Closing = true;
				this.m_Writeable = false;
				this.m_Readable = false;
			}
			try
			{
				try
				{
					if ((closeState & CloseExState.Abort) == CloseExState.Normal)
					{
						this.m_NetworkStream.Close(-1);
					}
					else
					{
						this.m_NetworkStream.Close(0);
					}
				}
				finally
				{
					this.m_Request.DataStreamClosed(closeState);
				}
			}
			catch (Exception ex)
			{
				bool flag2 = true;
				WebException ex2 = ex as WebException;
				if (ex2 != null)
				{
					FtpWebResponse ftpWebResponse = ex2.Response as FtpWebResponse;
					if (ftpWebResponse != null && !this.m_IsFullyRead && ftpWebResponse.StatusCode == FtpStatusCode.ConnectionClosed)
					{
						flag2 = false;
					}
				}
				if (flag2 && (closeState & CloseExState.Silent) == CloseExState.Normal)
				{
					throw;
				}
			}
		}

		// Token: 0x0600110E RID: 4366 RVA: 0x0005D2E0 File Offset: 0x0005B4E0
		private void CheckError()
		{
			if (this.m_Request.Aborted)
			{
				throw new WebException(NetRes.GetWebStatusString("net_requestaborted", WebExceptionStatus.RequestCanceled), WebExceptionStatus.RequestCanceled);
			}
		}

		// Token: 0x170003AF RID: 943
		// (get) Token: 0x0600110F RID: 4367 RVA: 0x0005D301 File Offset: 0x0005B501
		public override bool CanRead
		{
			get
			{
				return this.m_Readable;
			}
		}

		// Token: 0x170003B0 RID: 944
		// (get) Token: 0x06001110 RID: 4368 RVA: 0x0005D309 File Offset: 0x0005B509
		public override bool CanSeek
		{
			get
			{
				return this.m_NetworkStream.CanSeek;
			}
		}

		// Token: 0x170003B1 RID: 945
		// (get) Token: 0x06001111 RID: 4369 RVA: 0x0005D316 File Offset: 0x0005B516
		public override bool CanWrite
		{
			get
			{
				return this.m_Writeable;
			}
		}

		// Token: 0x170003B2 RID: 946
		// (get) Token: 0x06001112 RID: 4370 RVA: 0x0005D31E File Offset: 0x0005B51E
		public override long Length
		{
			get
			{
				return this.m_NetworkStream.Length;
			}
		}

		// Token: 0x170003B3 RID: 947
		// (get) Token: 0x06001113 RID: 4371 RVA: 0x0005D32B File Offset: 0x0005B52B
		// (set) Token: 0x06001114 RID: 4372 RVA: 0x0005D338 File Offset: 0x0005B538
		public override long Position
		{
			get
			{
				return this.m_NetworkStream.Position;
			}
			set
			{
				this.m_NetworkStream.Position = value;
			}
		}

		// Token: 0x06001115 RID: 4373 RVA: 0x0005D348 File Offset: 0x0005B548
		public override long Seek(long offset, SeekOrigin origin)
		{
			this.CheckError();
			long num;
			try
			{
				num = this.m_NetworkStream.Seek(offset, origin);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return num;
		}

		// Token: 0x06001116 RID: 4374 RVA: 0x0005D388 File Offset: 0x0005B588
		public override int Read(byte[] buffer, int offset, int size)
		{
			this.CheckError();
			int num;
			try
			{
				num = this.m_NetworkStream.Read(buffer, offset, size);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			if (num == 0)
			{
				this.m_IsFullyRead = true;
				this.Close();
			}
			return num;
		}

		// Token: 0x06001117 RID: 4375 RVA: 0x0005D3D8 File Offset: 0x0005B5D8
		public override void Write(byte[] buffer, int offset, int size)
		{
			this.CheckError();
			try
			{
				this.m_NetworkStream.Write(buffer, offset, size);
			}
			catch
			{
				this.CheckError();
				throw;
			}
		}

		// Token: 0x06001118 RID: 4376 RVA: 0x0005D414 File Offset: 0x0005B614
		private void AsyncReadCallback(IAsyncResult ar)
		{
			LazyAsyncResult lazyAsyncResult = (LazyAsyncResult)ar.AsyncState;
			try
			{
				try
				{
					int num = this.m_NetworkStream.EndRead(ar);
					if (num == 0)
					{
						this.m_IsFullyRead = true;
						this.Close();
					}
					lazyAsyncResult.InvokeCallback(num);
				}
				catch (Exception ex)
				{
					if (!lazyAsyncResult.IsCompleted)
					{
						lazyAsyncResult.InvokeCallback(ex);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06001119 RID: 4377 RVA: 0x0005D48C File Offset: 0x0005B68C
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			this.CheckError();
			LazyAsyncResult lazyAsyncResult = new LazyAsyncResult(this, state, callback);
			try
			{
				this.m_NetworkStream.BeginRead(buffer, offset, size, new AsyncCallback(this.AsyncReadCallback), lazyAsyncResult);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return lazyAsyncResult;
		}

		// Token: 0x0600111A RID: 4378 RVA: 0x0005D4E4 File Offset: 0x0005B6E4
		public override int EndRead(IAsyncResult ar)
		{
			int num;
			try
			{
				object obj = ((LazyAsyncResult)ar).InternalWaitForCompletion();
				if (obj is Exception)
				{
					throw (Exception)obj;
				}
				num = (int)obj;
			}
			finally
			{
				this.CheckError();
			}
			return num;
		}

		// Token: 0x0600111B RID: 4379 RVA: 0x0005D530 File Offset: 0x0005B730
		[HostProtection(SecurityAction.LinkDemand, ExternalThreading = true)]
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback, object state)
		{
			this.CheckError();
			IAsyncResult asyncResult;
			try
			{
				asyncResult = this.m_NetworkStream.BeginWrite(buffer, offset, size, callback, state);
			}
			catch
			{
				this.CheckError();
				throw;
			}
			return asyncResult;
		}

		// Token: 0x0600111C RID: 4380 RVA: 0x0005D574 File Offset: 0x0005B774
		public override void EndWrite(IAsyncResult asyncResult)
		{
			try
			{
				this.m_NetworkStream.EndWrite(asyncResult);
			}
			finally
			{
				this.CheckError();
			}
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x0005D5A8 File Offset: 0x0005B7A8
		public override void Flush()
		{
			this.m_NetworkStream.Flush();
		}

		// Token: 0x0600111E RID: 4382 RVA: 0x0005D5B5 File Offset: 0x0005B7B5
		public override void SetLength(long value)
		{
			this.m_NetworkStream.SetLength(value);
		}

		// Token: 0x170003B4 RID: 948
		// (get) Token: 0x0600111F RID: 4383 RVA: 0x0005D5C3 File Offset: 0x0005B7C3
		public override bool CanTimeout
		{
			get
			{
				return this.m_NetworkStream.CanTimeout;
			}
		}

		// Token: 0x170003B5 RID: 949
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x0005D5D0 File Offset: 0x0005B7D0
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x0005D5DD File Offset: 0x0005B7DD
		public override int ReadTimeout
		{
			get
			{
				return this.m_NetworkStream.ReadTimeout;
			}
			set
			{
				this.m_NetworkStream.ReadTimeout = value;
			}
		}

		// Token: 0x170003B6 RID: 950
		// (get) Token: 0x06001122 RID: 4386 RVA: 0x0005D5EB File Offset: 0x0005B7EB
		// (set) Token: 0x06001123 RID: 4387 RVA: 0x0005D5F8 File Offset: 0x0005B7F8
		public override int WriteTimeout
		{
			get
			{
				return this.m_NetworkStream.WriteTimeout;
			}
			set
			{
				this.m_NetworkStream.WriteTimeout = value;
			}
		}

		// Token: 0x06001124 RID: 4388 RVA: 0x0005D606 File Offset: 0x0005B806
		internal void SetSocketTimeoutOption(SocketShutdown mode, int timeout, bool silent)
		{
			this.m_NetworkStream.SetSocketTimeoutOption(mode, timeout, silent);
		}

		// Token: 0x040013F5 RID: 5109
		private FtpWebRequest m_Request;

		// Token: 0x040013F6 RID: 5110
		private NetworkStream m_NetworkStream;

		// Token: 0x040013F7 RID: 5111
		private bool m_Writeable;

		// Token: 0x040013F8 RID: 5112
		private bool m_Readable;

		// Token: 0x040013F9 RID: 5113
		private bool m_IsFullyRead;

		// Token: 0x040013FA RID: 5114
		private bool m_Closing;
	}
}
