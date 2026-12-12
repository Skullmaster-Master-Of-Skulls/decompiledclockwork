using System;
using System.IO;
using System.Threading;

namespace System.Net.Cache
{
	// Token: 0x0200031B RID: 795
	internal class CombinedReadStream : BaseWrapperStream, ICloseEx
	{
		// Token: 0x06001C40 RID: 7232 RVA: 0x00086644 File Offset: 0x00084844
		internal CombinedReadStream(Stream headStream, Stream tailStream)
			: base(tailStream)
		{
			this.m_HeadStream = headStream;
			this.m_HeadEOF = headStream == Stream.Null;
		}

		// Token: 0x170006EF RID: 1775
		// (get) Token: 0x06001C41 RID: 7233 RVA: 0x00086662 File Offset: 0x00084862
		public override bool CanRead
		{
			get
			{
				if (!this.m_HeadEOF)
				{
					return this.m_HeadStream.CanRead;
				}
				return base.WrappedStream.CanRead;
			}
		}

		// Token: 0x170006F0 RID: 1776
		// (get) Token: 0x06001C42 RID: 7234 RVA: 0x00086683 File Offset: 0x00084883
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006F1 RID: 1777
		// (get) Token: 0x06001C43 RID: 7235 RVA: 0x00086686 File Offset: 0x00084886
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006F2 RID: 1778
		// (get) Token: 0x06001C44 RID: 7236 RVA: 0x00086689 File Offset: 0x00084889
		public override long Length
		{
			get
			{
				return base.WrappedStream.Length + (this.m_HeadEOF ? this.m_HeadLength : this.m_HeadStream.Length);
			}
		}

		// Token: 0x170006F3 RID: 1779
		// (get) Token: 0x06001C45 RID: 7237 RVA: 0x000866B2 File Offset: 0x000848B2
		// (set) Token: 0x06001C46 RID: 7238 RVA: 0x000866DB File Offset: 0x000848DB
		public override long Position
		{
			get
			{
				return base.WrappedStream.Position + (this.m_HeadEOF ? this.m_HeadLength : this.m_HeadStream.Position);
			}
			set
			{
				throw new NotSupportedException(SR.GetString("net_noseek"));
			}
		}

		// Token: 0x06001C47 RID: 7239 RVA: 0x000866EC File Offset: 0x000848EC
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C48 RID: 7240 RVA: 0x000866FD File Offset: 0x000848FD
		public override void SetLength(long value)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C49 RID: 7241 RVA: 0x0008670E File Offset: 0x0008490E
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C4A RID: 7242 RVA: 0x0008671F File Offset: 0x0008491F
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C4B RID: 7243 RVA: 0x00086730 File Offset: 0x00084930
		public override void EndWrite(IAsyncResult asyncResult)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C4C RID: 7244 RVA: 0x00086741 File Offset: 0x00084941
		public override void Flush()
		{
		}

		// Token: 0x06001C4D RID: 7245 RVA: 0x00086744 File Offset: 0x00084944
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num;
			try
			{
				if (Interlocked.Increment(ref this.m_ReadNesting) != 1)
				{
					throw new NotSupportedException(SR.GetString("net_io_invalidnestedcall", new object[] { "Read", "read" }));
				}
				if (this.m_HeadEOF)
				{
					num = base.WrappedStream.Read(buffer, offset, count);
				}
				else
				{
					int num2 = this.m_HeadStream.Read(buffer, offset, count);
					this.m_HeadLength += (long)num2;
					if (num2 == 0 && count != 0)
					{
						this.m_HeadEOF = true;
						this.m_HeadStream.Close();
						num2 = base.WrappedStream.Read(buffer, offset, count);
					}
					num = num2;
				}
			}
			finally
			{
				Interlocked.Decrement(ref this.m_ReadNesting);
			}
			return num;
		}

		// Token: 0x06001C4E RID: 7246 RVA: 0x00086808 File Offset: 0x00084A08
		private void ReadCallback(IAsyncResult transportResult)
		{
			if (transportResult.CompletedSynchronously)
			{
				return;
			}
			CombinedReadStream.InnerAsyncResult innerAsyncResult = transportResult.AsyncState as CombinedReadStream.InnerAsyncResult;
			try
			{
				int num;
				if (!this.m_HeadEOF)
				{
					num = this.m_HeadStream.EndRead(transportResult);
					this.m_HeadLength += (long)num;
				}
				else
				{
					num = base.WrappedStream.EndRead(transportResult);
				}
				if (!this.m_HeadEOF && num == 0 && innerAsyncResult.Count != 0)
				{
					this.m_HeadEOF = true;
					this.m_HeadStream.Close();
					IAsyncResult asyncResult = base.WrappedStream.BeginRead(innerAsyncResult.Buffer, innerAsyncResult.Offset, innerAsyncResult.Count, this.m_ReadCallback, innerAsyncResult);
					if (!asyncResult.CompletedSynchronously)
					{
						return;
					}
					num = base.WrappedStream.EndRead(asyncResult);
				}
				innerAsyncResult.Buffer = null;
				innerAsyncResult.InvokeCallback(num);
			}
			catch (Exception ex)
			{
				if (innerAsyncResult.InternalPeekCompleted)
				{
					throw;
				}
				innerAsyncResult.InvokeCallback(ex);
			}
		}

		// Token: 0x06001C4F RID: 7247 RVA: 0x000868F8 File Offset: 0x00084AF8
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			IAsyncResult asyncResult;
			try
			{
				if (Interlocked.Increment(ref this.m_ReadNesting) != 1)
				{
					throw new NotSupportedException(SR.GetString("net_io_invalidnestedcall", new object[] { "BeginRead", "read" }));
				}
				if (this.m_ReadCallback == null)
				{
					this.m_ReadCallback = new AsyncCallback(this.ReadCallback);
				}
				if (this.m_HeadEOF)
				{
					asyncResult = base.WrappedStream.BeginRead(buffer, offset, count, callback, state);
				}
				else
				{
					CombinedReadStream.InnerAsyncResult innerAsyncResult = new CombinedReadStream.InnerAsyncResult(state, callback, buffer, offset, count);
					IAsyncResult asyncResult2 = this.m_HeadStream.BeginRead(buffer, offset, count, this.m_ReadCallback, innerAsyncResult);
					if (!asyncResult2.CompletedSynchronously)
					{
						asyncResult = innerAsyncResult;
					}
					else
					{
						int num = this.m_HeadStream.EndRead(asyncResult2);
						this.m_HeadLength += (long)num;
						if (num == 0 && innerAsyncResult.Count != 0)
						{
							this.m_HeadEOF = true;
							this.m_HeadStream.Close();
							asyncResult = base.WrappedStream.BeginRead(buffer, offset, count, callback, state);
						}
						else
						{
							innerAsyncResult.Buffer = null;
							innerAsyncResult.InvokeCallback(count);
							asyncResult = innerAsyncResult;
						}
					}
				}
			}
			catch
			{
				Interlocked.Decrement(ref this.m_ReadNesting);
				throw;
			}
			return asyncResult;
		}

		// Token: 0x06001C50 RID: 7248 RVA: 0x00086A34 File Offset: 0x00084C34
		public override int EndRead(IAsyncResult asyncResult)
		{
			if (Interlocked.Decrement(ref this.m_ReadNesting) != 0)
			{
				Interlocked.Increment(ref this.m_ReadNesting);
				throw new InvalidOperationException(SR.GetString("net_io_invalidendcall", new object[] { "EndRead" }));
			}
			if (asyncResult == null)
			{
				throw new ArgumentNullException("asyncResult");
			}
			CombinedReadStream.InnerAsyncResult innerAsyncResult = asyncResult as CombinedReadStream.InnerAsyncResult;
			if (innerAsyncResult == null)
			{
				if (!this.m_HeadEOF)
				{
					return this.m_HeadStream.EndRead(asyncResult);
				}
				return base.WrappedStream.EndRead(asyncResult);
			}
			else
			{
				innerAsyncResult.InternalWaitForCompletion();
				if (innerAsyncResult.Result is Exception)
				{
					throw (Exception)innerAsyncResult.Result;
				}
				return (int)innerAsyncResult.Result;
			}
		}

		// Token: 0x06001C51 RID: 7249 RVA: 0x00086ADD File Offset: 0x00084CDD
		protected sealed override void Dispose(bool disposing)
		{
			this.Dispose(disposing, CloseExState.Normal);
		}

		// Token: 0x06001C52 RID: 7250 RVA: 0x00086AE7 File Offset: 0x00084CE7
		void ICloseEx.CloseEx(CloseExState closeState)
		{
			this.Dispose(true, closeState);
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x00086AF4 File Offset: 0x00084CF4
		protected virtual void Dispose(bool disposing, CloseExState closeState)
		{
			try
			{
				if (disposing)
				{
					try
					{
						if (!this.m_HeadEOF)
						{
							ICloseEx closeEx = this.m_HeadStream as ICloseEx;
							if (closeEx != null)
							{
								closeEx.CloseEx(closeState);
							}
							else
							{
								this.m_HeadStream.Close();
							}
						}
					}
					finally
					{
						ICloseEx closeEx2 = base.WrappedStream as ICloseEx;
						if (closeEx2 != null)
						{
							closeEx2.CloseEx(closeState);
						}
						else
						{
							base.WrappedStream.Close();
						}
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06001C54 RID: 7252 RVA: 0x00086B7C File Offset: 0x00084D7C
		public override bool CanTimeout
		{
			get
			{
				return base.WrappedStream.CanTimeout && this.m_HeadStream.CanTimeout;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06001C55 RID: 7253 RVA: 0x00086B98 File Offset: 0x00084D98
		// (set) Token: 0x06001C56 RID: 7254 RVA: 0x00086BBC File Offset: 0x00084DBC
		public override int ReadTimeout
		{
			get
			{
				if (!this.m_HeadEOF)
				{
					return this.m_HeadStream.ReadTimeout;
				}
				return base.WrappedStream.ReadTimeout;
			}
			set
			{
				Stream wrappedStream = base.WrappedStream;
				this.m_HeadStream.ReadTimeout = value;
				wrappedStream.ReadTimeout = value;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06001C57 RID: 7255 RVA: 0x00086BE3 File Offset: 0x00084DE3
		// (set) Token: 0x06001C58 RID: 7256 RVA: 0x00086C04 File Offset: 0x00084E04
		public override int WriteTimeout
		{
			get
			{
				if (!this.m_HeadEOF)
				{
					return this.m_HeadStream.WriteTimeout;
				}
				return base.WrappedStream.WriteTimeout;
			}
			set
			{
				Stream wrappedStream = base.WrappedStream;
				this.m_HeadStream.WriteTimeout = value;
				wrappedStream.WriteTimeout = value;
			}
		}

		// Token: 0x04001B7B RID: 7035
		private Stream m_HeadStream;

		// Token: 0x04001B7C RID: 7036
		private bool m_HeadEOF;

		// Token: 0x04001B7D RID: 7037
		private long m_HeadLength;

		// Token: 0x04001B7E RID: 7038
		private int m_ReadNesting;

		// Token: 0x04001B7F RID: 7039
		private AsyncCallback m_ReadCallback;

		// Token: 0x020007B7 RID: 1975
		private class InnerAsyncResult : LazyAsyncResult
		{
			// Token: 0x0600430F RID: 17167 RVA: 0x00119014 File Offset: 0x00117214
			public InnerAsyncResult(object userState, AsyncCallback userCallback, byte[] buffer, int offset, int count)
				: base(null, userState, userCallback)
			{
				this.Buffer = buffer;
				this.Offset = offset;
				this.Count = count;
			}

			// Token: 0x04003430 RID: 13360
			public byte[] Buffer;

			// Token: 0x04003431 RID: 13361
			public int Offset;

			// Token: 0x04003432 RID: 13362
			public int Count;
		}
	}
}
