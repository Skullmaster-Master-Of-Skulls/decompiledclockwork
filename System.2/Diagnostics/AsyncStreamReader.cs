using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;

namespace System.Diagnostics
{
	// Token: 0x020004BD RID: 1213
	internal class AsyncStreamReader : IDisposable
	{
		// Token: 0x06002D44 RID: 11588 RVA: 0x000CBD70 File Offset: 0x000C9F70
		internal AsyncStreamReader(Process process, Stream stream, UserCallBack callback, Encoding encoding)
			: this(process, stream, callback, encoding, 1024)
		{
		}

		// Token: 0x06002D45 RID: 11589 RVA: 0x000CBD82 File Offset: 0x000C9F82
		internal AsyncStreamReader(Process process, Stream stream, UserCallBack callback, Encoding encoding, int bufferSize)
		{
			this.Init(process, stream, callback, encoding, bufferSize);
			this.messageQueue = new Queue();
		}

		// Token: 0x06002D46 RID: 11590 RVA: 0x000CBDA4 File Offset: 0x000C9FA4
		private void Init(Process process, Stream stream, UserCallBack callback, Encoding encoding, int bufferSize)
		{
			this.process = process;
			this.stream = stream;
			this.encoding = encoding;
			this.userCallBack = callback;
			this.decoder = encoding.GetDecoder();
			if (bufferSize < 128)
			{
				bufferSize = 128;
			}
			this.byteBuffer = new byte[bufferSize];
			this._maxCharsPerBuffer = encoding.GetMaxCharCount(bufferSize);
			this.charBuffer = new char[this._maxCharsPerBuffer];
			this.cancelOperation = false;
			this.eofEvent = new ManualResetEvent(false);
			this.sb = null;
			this.bLastCarriageReturn = false;
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x000CBE39 File Offset: 0x000CA039
		public virtual void Close()
		{
			this.Dispose(true);
		}

		// Token: 0x06002D48 RID: 11592 RVA: 0x000CBE42 File Offset: 0x000CA042
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002D49 RID: 11593 RVA: 0x000CBE54 File Offset: 0x000CA054
		protected virtual void Dispose(bool disposing)
		{
			if (disposing && this.stream != null)
			{
				this.stream.Close();
			}
			if (this.stream != null)
			{
				this.stream = null;
				this.encoding = null;
				this.decoder = null;
				this.byteBuffer = null;
				this.charBuffer = null;
			}
			if (this.eofEvent != null)
			{
				this.eofEvent.Close();
				this.eofEvent = null;
			}
		}

		// Token: 0x17000AEE RID: 2798
		// (get) Token: 0x06002D4A RID: 11594 RVA: 0x000CBEBC File Offset: 0x000CA0BC
		public virtual Encoding CurrentEncoding
		{
			get
			{
				return this.encoding;
			}
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002D4B RID: 11595 RVA: 0x000CBEC4 File Offset: 0x000CA0C4
		public virtual Stream BaseStream
		{
			get
			{
				return this.stream;
			}
		}

		// Token: 0x06002D4C RID: 11596 RVA: 0x000CBECC File Offset: 0x000CA0CC
		internal void BeginReadLine()
		{
			if (this.cancelOperation)
			{
				this.cancelOperation = false;
			}
			if (this.sb == null)
			{
				this.sb = new StringBuilder(1024);
				this.stream.BeginRead(this.byteBuffer, 0, this.byteBuffer.Length, new AsyncCallback(this.ReadBuffer), null);
				return;
			}
			this.FlushMessageQueue();
		}

		// Token: 0x06002D4D RID: 11597 RVA: 0x000CBF2F File Offset: 0x000CA12F
		internal void CancelOperation()
		{
			this.cancelOperation = true;
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x000CBF38 File Offset: 0x000CA138
		private void ReadBuffer(IAsyncResult ar)
		{
			int num;
			try
			{
				num = this.stream.EndRead(ar);
			}
			catch (IOException)
			{
				num = 0;
			}
			catch (OperationCanceledException)
			{
				num = 0;
			}
			if (num == 0)
			{
				Queue queue = this.messageQueue;
				lock (queue)
				{
					if (this.sb.Length != 0)
					{
						this.messageQueue.Enqueue(this.sb.ToString());
						this.sb.Length = 0;
					}
					this.messageQueue.Enqueue(null);
				}
				try
				{
					this.FlushMessageQueue();
					return;
				}
				finally
				{
					this.eofEvent.Set();
				}
			}
			int chars = this.decoder.GetChars(this.byteBuffer, 0, num, this.charBuffer, 0);
			this.sb.Append(this.charBuffer, 0, chars);
			this.GetLinesFromStringBuilder();
			this.stream.BeginRead(this.byteBuffer, 0, this.byteBuffer.Length, new AsyncCallback(this.ReadBuffer), null);
		}

		// Token: 0x06002D4F RID: 11599 RVA: 0x000CC060 File Offset: 0x000CA260
		private void GetLinesFromStringBuilder()
		{
			int i = this.currentLinePos;
			int num = 0;
			int length = this.sb.Length;
			if (this.bLastCarriageReturn && length > 0 && this.sb[0] == '\n')
			{
				i = 1;
				num = 1;
				this.bLastCarriageReturn = false;
			}
			while (i < length)
			{
				char c = this.sb[i];
				if (c == '\r' || c == '\n')
				{
					string text = this.sb.ToString(num, i - num);
					num = i + 1;
					if (c == '\r' && num < length && this.sb[num] == '\n')
					{
						num++;
						i++;
					}
					Queue queue = this.messageQueue;
					lock (queue)
					{
						this.messageQueue.Enqueue(text);
					}
				}
				i++;
			}
			if (length > 0 && this.sb[length - 1] == '\r')
			{
				this.bLastCarriageReturn = true;
			}
			if (num < length)
			{
				if (num == 0)
				{
					this.currentLinePos = i;
				}
				else
				{
					this.sb.Remove(0, num);
					this.currentLinePos = 0;
				}
			}
			else
			{
				this.sb.Length = 0;
				this.currentLinePos = 0;
			}
			this.FlushMessageQueue();
		}

		// Token: 0x06002D50 RID: 11600 RVA: 0x000CC1AC File Offset: 0x000CA3AC
		private void FlushMessageQueue()
		{
			while (this.messageQueue.Count > 0)
			{
				Queue queue = this.messageQueue;
				lock (queue)
				{
					if (this.messageQueue.Count > 0)
					{
						string text = (string)this.messageQueue.Dequeue();
						if (!this.cancelOperation)
						{
							this.userCallBack(text);
						}
					}
					continue;
				}
				break;
			}
		}

		// Token: 0x06002D51 RID: 11601 RVA: 0x000CC228 File Offset: 0x000CA428
		internal void WaitUtilEOF()
		{
			if (this.eofEvent != null)
			{
				this.eofEvent.WaitOne();
				this.eofEvent.Close();
				this.eofEvent = null;
			}
		}

		// Token: 0x040026F9 RID: 9977
		internal const int DefaultBufferSize = 1024;

		// Token: 0x040026FA RID: 9978
		private const int MinBufferSize = 128;

		// Token: 0x040026FB RID: 9979
		private Stream stream;

		// Token: 0x040026FC RID: 9980
		private Encoding encoding;

		// Token: 0x040026FD RID: 9981
		private Decoder decoder;

		// Token: 0x040026FE RID: 9982
		private byte[] byteBuffer;

		// Token: 0x040026FF RID: 9983
		private char[] charBuffer;

		// Token: 0x04002700 RID: 9984
		private int _maxCharsPerBuffer;

		// Token: 0x04002701 RID: 9985
		private Process process;

		// Token: 0x04002702 RID: 9986
		private UserCallBack userCallBack;

		// Token: 0x04002703 RID: 9987
		private bool cancelOperation;

		// Token: 0x04002704 RID: 9988
		private ManualResetEvent eofEvent;

		// Token: 0x04002705 RID: 9989
		private Queue messageQueue;

		// Token: 0x04002706 RID: 9990
		private StringBuilder sb;

		// Token: 0x04002707 RID: 9991
		private bool bLastCarriageReturn;

		// Token: 0x04002708 RID: 9992
		private int currentLinePos;
	}
}
