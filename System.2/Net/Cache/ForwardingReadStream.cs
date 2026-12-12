using System;
using System.IO;
using System.Threading;

namespace System.Net.Cache
{
	// Token: 0x0200031C RID: 796
	internal class ForwardingReadStream : BaseWrapperStream, ICloseEx
	{
		// Token: 0x06001C59 RID: 7257 RVA: 0x00086C2B File Offset: 0x00084E2B
		internal ForwardingReadStream(Stream originalStream, Stream shadowStream, long bytesToSkip, bool throwOnWriteError)
			: base(originalStream)
		{
			if (!shadowStream.CanWrite)
			{
				throw new ArgumentException(SR.GetString("net_cache_shadowstream_not_writable"), "shadowStream");
			}
			this.m_ShadowStream = shadowStream;
			this.m_BytesToSkip = bytesToSkip;
			this.m_ThrowOnWriteError = throwOnWriteError;
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x00086C67 File Offset: 0x00084E67
		public override bool CanRead
		{
			get
			{
				return base.WrappedStream.CanRead;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06001C5B RID: 7259 RVA: 0x00086C74 File Offset: 0x00084E74
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06001C5C RID: 7260 RVA: 0x00086C77 File Offset: 0x00084E77
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06001C5D RID: 7261 RVA: 0x00086C7A File Offset: 0x00084E7A
		public override long Length
		{
			get
			{
				return base.WrappedStream.Length - this.m_BytesToSkip;
			}
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x06001C5E RID: 7262 RVA: 0x00086C8E File Offset: 0x00084E8E
		// (set) Token: 0x06001C5F RID: 7263 RVA: 0x00086CA2 File Offset: 0x00084EA2
		public override long Position
		{
			get
			{
				return base.WrappedStream.Position - this.m_BytesToSkip;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("net_noseek"));
			}
		}

		// Token: 0x06001C60 RID: 7264 RVA: 0x00086CB3 File Offset: 0x00084EB3
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C61 RID: 7265 RVA: 0x00086CC4 File Offset: 0x00084EC4
		public override void SetLength(long value)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C62 RID: 7266 RVA: 0x00086CD5 File Offset: 0x00084ED5
		public override void Write(byte[] buffer, int offset, int count)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C63 RID: 7267 RVA: 0x00086CE6 File Offset: 0x00084EE6
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C64 RID: 7268 RVA: 0x00086CF7 File Offset: 0x00084EF7
		public override void EndWrite(IAsyncResult asyncResult)
		{
			throw new NotSupportedException(SR.GetString("net_noseek"));
		}

		// Token: 0x06001C65 RID: 7269 RVA: 0x00086D08 File Offset: 0x00084F08
		public override void Flush()
		{
		}

		// Token: 0x06001C66 RID: 7270 RVA: 0x00086D0C File Offset: 0x00084F0C
		public override int Read(byte[] buffer, int offset, int count)
		{
			bool flag = false;
			int num = -1;
			if (Interlocked.Increment(ref this.m_ReadNesting) != 1)
			{
				throw new NotSupportedException(SR.GetString("net_io_invalidnestedcall", new object[] { "Read", "read" }));
			}
			int num3;
			try
			{
				if (this.m_BytesToSkip != 0L)
				{
					byte[] array = new byte[4096];
					while (this.m_BytesToSkip != 0L)
					{
						int num2 = base.WrappedStream.Read(array, 0, (this.m_BytesToSkip < (long)array.Length) ? ((int)this.m_BytesToSkip) : array.Length);
						if (num2 == 0)
						{
							this.m_SeenReadEOF = true;
						}
						this.m_BytesToSkip -= (long)num2;
						if (!this.m_ShadowStreamIsDead)
						{
							this.m_ShadowStream.Write(array, 0, num2);
						}
					}
				}
				num = base.WrappedStream.Read(buffer, offset, count);
				if (num == 0)
				{
					this.m_SeenReadEOF = true;
				}
				if (this.m_ShadowStreamIsDead)
				{
					num3 = num;
				}
				else
				{
					flag = true;
					this.m_ShadowStream.Write(buffer, offset, num);
					num3 = num;
				}
			}
			catch (Exception ex)
			{
				if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
				{
					throw;
				}
				if (!this.m_ShadowStreamIsDead)
				{
					this.m_ShadowStreamIsDead = true;
					try
					{
						if (this.m_ShadowStream is ICloseEx)
						{
							((ICloseEx)this.m_ShadowStream).CloseEx(CloseExState.Abort | CloseExState.Silent);
						}
						else
						{
							this.m_ShadowStream.Close();
						}
					}
					catch (Exception ex2)
					{
						if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
						{
							throw;
						}
					}
				}
				if (!flag || this.m_ThrowOnWriteError)
				{
					throw;
				}
				num3 = num;
			}
			finally
			{
				Interlocked.Decrement(ref this.m_ReadNesting);
			}
			return num3;
		}

		// Token: 0x06001C67 RID: 7271 RVA: 0x00086EF0 File Offset: 0x000850F0
		private void ReadCallback(IAsyncResult transportResult)
		{
			if (transportResult.CompletedSynchronously)
			{
				return;
			}
			ForwardingReadStream.InnerAsyncResult innerAsyncResult = transportResult.AsyncState as ForwardingReadStream.InnerAsyncResult;
			this.ReadComplete(transportResult);
		}

		// Token: 0x06001C68 RID: 7272 RVA: 0x00086F1C File Offset: 0x0008511C
		private void ReadComplete(IAsyncResult transportResult)
		{
			for (;;)
			{
				ForwardingReadStream.InnerAsyncResult innerAsyncResult = transportResult.AsyncState as ForwardingReadStream.InnerAsyncResult;
				try
				{
					if (!innerAsyncResult.IsWriteCompletion)
					{
						innerAsyncResult.Count = base.WrappedStream.EndRead(transportResult);
						if (innerAsyncResult.Count == 0)
						{
							this.m_SeenReadEOF = true;
						}
						if (!this.m_ShadowStreamIsDead)
						{
							innerAsyncResult.IsWriteCompletion = true;
							transportResult = this.m_ShadowStream.BeginWrite(innerAsyncResult.Buffer, innerAsyncResult.Offset, innerAsyncResult.Count, this.m_ReadCallback, innerAsyncResult);
							if (transportResult.CompletedSynchronously)
							{
								continue;
							}
							break;
						}
					}
					else
					{
						this.m_ShadowStream.EndWrite(transportResult);
						innerAsyncResult.IsWriteCompletion = false;
					}
				}
				catch (Exception ex)
				{
					if (innerAsyncResult.InternalPeekCompleted)
					{
						throw;
					}
					try
					{
						this.m_ShadowStreamIsDead = true;
						if (this.m_ShadowStream is ICloseEx)
						{
							((ICloseEx)this.m_ShadowStream).CloseEx(CloseExState.Abort | CloseExState.Silent);
						}
						else
						{
							this.m_ShadowStream.Close();
						}
					}
					catch (Exception ex2)
					{
					}
					if (!innerAsyncResult.IsWriteCompletion || this.m_ThrowOnWriteError)
					{
						if (transportResult.CompletedSynchronously)
						{
							throw;
						}
						innerAsyncResult.InvokeCallback(ex);
						break;
					}
				}
				try
				{
					if (this.m_BytesToSkip != 0L)
					{
						this.m_BytesToSkip -= (long)innerAsyncResult.Count;
						innerAsyncResult.Count = ((this.m_BytesToSkip < (long)innerAsyncResult.Buffer.Length) ? ((int)this.m_BytesToSkip) : innerAsyncResult.Buffer.Length);
						if (this.m_BytesToSkip == 0L)
						{
							transportResult = innerAsyncResult;
							innerAsyncResult = innerAsyncResult.AsyncState as ForwardingReadStream.InnerAsyncResult;
						}
						transportResult = base.WrappedStream.BeginRead(innerAsyncResult.Buffer, innerAsyncResult.Offset, innerAsyncResult.Count, this.m_ReadCallback, innerAsyncResult);
						if (transportResult.CompletedSynchronously)
						{
							continue;
						}
					}
					else
					{
						innerAsyncResult.InvokeCallback(innerAsyncResult.Count);
					}
				}
				catch (Exception ex3)
				{
					if (innerAsyncResult.InternalPeekCompleted)
					{
						throw;
					}
					try
					{
						this.m_ShadowStreamIsDead = true;
						if (this.m_ShadowStream is ICloseEx)
						{
							((ICloseEx)this.m_ShadowStream).CloseEx(CloseExState.Abort | CloseExState.Silent);
						}
						else
						{
							this.m_ShadowStream.Close();
						}
					}
					catch (Exception ex4)
					{
					}
					if (transportResult.CompletedSynchronously)
					{
						throw;
					}
					innerAsyncResult.InvokeCallback(ex3);
				}
				break;
			}
		}

		// Token: 0x06001C69 RID: 7273 RVA: 0x00087154 File Offset: 0x00085354
		public override IAsyncResult BeginRead(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (Interlocked.Increment(ref this.m_ReadNesting) != 1)
			{
				throw new NotSupportedException(SR.GetString("net_io_invalidnestedcall", new object[] { "BeginRead", "read" }));
			}
			IAsyncResult asyncResult;
			try
			{
				if (this.m_ReadCallback == null)
				{
					this.m_ReadCallback = new AsyncCallback(this.ReadCallback);
				}
				if (this.m_ShadowStreamIsDead && this.m_BytesToSkip == 0L)
				{
					asyncResult = base.WrappedStream.BeginRead(buffer, offset, count, callback, state);
				}
				else
				{
					ForwardingReadStream.InnerAsyncResult innerAsyncResult = new ForwardingReadStream.InnerAsyncResult(state, callback, buffer, offset, count);
					if (this.m_BytesToSkip != 0L)
					{
						ForwardingReadStream.InnerAsyncResult innerAsyncResult2 = innerAsyncResult;
						innerAsyncResult = new ForwardingReadStream.InnerAsyncResult(innerAsyncResult2, null, new byte[4096], 0, (this.m_BytesToSkip < (long)buffer.Length) ? ((int)this.m_BytesToSkip) : buffer.Length);
					}
					IAsyncResult asyncResult2 = base.WrappedStream.BeginRead(innerAsyncResult.Buffer, innerAsyncResult.Offset, innerAsyncResult.Count, this.m_ReadCallback, innerAsyncResult);
					if (asyncResult2.CompletedSynchronously)
					{
						this.ReadComplete(asyncResult2);
					}
					asyncResult = innerAsyncResult;
				}
			}
			catch
			{
				Interlocked.Decrement(ref this.m_ReadNesting);
				throw;
			}
			return asyncResult;
		}

		// Token: 0x06001C6A RID: 7274 RVA: 0x00087274 File Offset: 0x00085474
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
			ForwardingReadStream.InnerAsyncResult innerAsyncResult = asyncResult as ForwardingReadStream.InnerAsyncResult;
			if (innerAsyncResult == null && base.WrappedStream.EndRead(asyncResult) == 0)
			{
				this.m_SeenReadEOF = true;
			}
			bool flag = false;
			try
			{
				innerAsyncResult.InternalWaitForCompletion();
				if (innerAsyncResult.Result is Exception)
				{
					throw (Exception)innerAsyncResult.Result;
				}
				flag = true;
			}
			finally
			{
				if (!flag && !this.m_ShadowStreamIsDead)
				{
					this.m_ShadowStreamIsDead = true;
					if (this.m_ShadowStream is ICloseEx)
					{
						((ICloseEx)this.m_ShadowStream).CloseEx(CloseExState.Abort | CloseExState.Silent);
					}
					else
					{
						this.m_ShadowStream.Close();
					}
				}
			}
			return (int)innerAsyncResult.Result;
		}

		// Token: 0x06001C6B RID: 7275 RVA: 0x00087368 File Offset: 0x00085568
		protected sealed override void Dispose(bool disposing)
		{
			this.Dispose(disposing, CloseExState.Normal);
		}

		// Token: 0x06001C6C RID: 7276 RVA: 0x00087374 File Offset: 0x00085574
		void ICloseEx.CloseEx(CloseExState closeState)
		{
			if (Interlocked.Increment(ref this._Disposed) == 1)
			{
				if (closeState == CloseExState.Silent)
				{
					try
					{
						int num = 0;
						int num2;
						while (num < ConnectStream.s_DrainingBuffer.Length && (num2 = this.Read(ConnectStream.s_DrainingBuffer, 0, ConnectStream.s_DrainingBuffer.Length)) > 0)
						{
							num += num2;
						}
					}
					catch (Exception ex)
					{
						if (ex is ThreadAbortException || ex is StackOverflowException || ex is OutOfMemoryException)
						{
							throw;
						}
					}
				}
				this.Dispose(true, closeState);
			}
		}

		// Token: 0x06001C6D RID: 7277 RVA: 0x000873F4 File Offset: 0x000855F4
		protected virtual void Dispose(bool disposing, CloseExState closeState)
		{
			try
			{
				if (disposing)
				{
					try
					{
						ICloseEx closeEx = base.WrappedStream as ICloseEx;
						if (closeEx != null)
						{
							closeEx.CloseEx(closeState);
						}
						else
						{
							base.WrappedStream.Close();
						}
					}
					finally
					{
						if (!this.m_SeenReadEOF)
						{
							closeState |= CloseExState.Abort;
						}
						if (this.m_ShadowStream is ICloseEx)
						{
							((ICloseEx)this.m_ShadowStream).CloseEx(closeState);
						}
						else
						{
							this.m_ShadowStream.Close();
						}
					}
				}
			}
			finally
			{
				base.Dispose(disposing);
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06001C6E RID: 7278 RVA: 0x00087488 File Offset: 0x00085688
		public override bool CanTimeout
		{
			get
			{
				return base.WrappedStream.CanTimeout && this.m_ShadowStream.CanTimeout;
			}
		}

		// Token: 0x170006FD RID: 1789
		// (get) Token: 0x06001C6F RID: 7279 RVA: 0x000874A4 File Offset: 0x000856A4
		// (set) Token: 0x06001C70 RID: 7280 RVA: 0x000874B4 File Offset: 0x000856B4
		public override int ReadTimeout
		{
			get
			{
				return base.WrappedStream.ReadTimeout;
			}
			set
			{
				Stream wrappedStream = base.WrappedStream;
				this.m_ShadowStream.ReadTimeout = value;
				wrappedStream.ReadTimeout = value;
			}
		}

		// Token: 0x170006FE RID: 1790
		// (get) Token: 0x06001C71 RID: 7281 RVA: 0x000874DB File Offset: 0x000856DB
		// (set) Token: 0x06001C72 RID: 7282 RVA: 0x000874E8 File Offset: 0x000856E8
		public override int WriteTimeout
		{
			get
			{
				return this.m_ShadowStream.WriteTimeout;
			}
			set
			{
				Stream wrappedStream = base.WrappedStream;
				this.m_ShadowStream.WriteTimeout = value;
				wrappedStream.WriteTimeout = value;
			}
		}

		// Token: 0x04001B80 RID: 7040
		private Stream m_ShadowStream;

		// Token: 0x04001B81 RID: 7041
		private int m_ReadNesting;

		// Token: 0x04001B82 RID: 7042
		private bool m_ShadowStreamIsDead;

		// Token: 0x04001B83 RID: 7043
		private AsyncCallback m_ReadCallback;

		// Token: 0x04001B84 RID: 7044
		private long m_BytesToSkip;

		// Token: 0x04001B85 RID: 7045
		private bool m_ThrowOnWriteError;

		// Token: 0x04001B86 RID: 7046
		private bool m_SeenReadEOF;

		// Token: 0x04001B87 RID: 7047
		private int _Disposed;

		// Token: 0x020007B8 RID: 1976
		private class InnerAsyncResult : LazyAsyncResult
		{
			// Token: 0x06004310 RID: 17168 RVA: 0x00119036 File Offset: 0x00117236
			public InnerAsyncResult(object userState, AsyncCallback userCallback, byte[] buffer, int offset, int count)
				: base(null, userState, userCallback)
			{
				this.Buffer = buffer;
				this.Offset = offset;
				this.Count = count;
			}

			// Token: 0x04003433 RID: 13363
			public byte[] Buffer;

			// Token: 0x04003434 RID: 13364
			public int Offset;

			// Token: 0x04003435 RID: 13365
			public int Count;

			// Token: 0x04003436 RID: 13366
			public bool IsWriteCompletion;
		}
	}
}
