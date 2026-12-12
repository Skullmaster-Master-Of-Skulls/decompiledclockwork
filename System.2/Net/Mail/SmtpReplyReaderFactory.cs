using System;
using System.Collections;
using System.IO;
using System.Text;

namespace System.Net.Mail
{
	// Token: 0x02000294 RID: 660
	internal class SmtpReplyReaderFactory
	{
		// Token: 0x06001882 RID: 6274 RVA: 0x0007C886 File Offset: 0x0007AA86
		internal SmtpReplyReaderFactory(Stream stream)
		{
			this.bufferedStream = new BufferedReadStream(stream);
		}

		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x06001883 RID: 6275 RVA: 0x0007C89A File Offset: 0x0007AA9A
		internal SmtpReplyReader CurrentReader
		{
			get
			{
				return this.currentReader;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x06001884 RID: 6276 RVA: 0x0007C8A2 File Offset: 0x0007AAA2
		internal SmtpStatusCode StatusCode
		{
			get
			{
				return this.statusCode;
			}
		}

		// Token: 0x06001885 RID: 6277 RVA: 0x0007C8AC File Offset: 0x0007AAAC
		internal IAsyncResult BeginReadLines(SmtpReplyReader caller, AsyncCallback callback, object state)
		{
			SmtpReplyReaderFactory.ReadLinesAsyncResult readLinesAsyncResult = new SmtpReplyReaderFactory.ReadLinesAsyncResult(this, callback, state);
			readLinesAsyncResult.Read(caller);
			return readLinesAsyncResult;
		}

		// Token: 0x06001886 RID: 6278 RVA: 0x0007C8CC File Offset: 0x0007AACC
		internal IAsyncResult BeginReadLine(SmtpReplyReader caller, AsyncCallback callback, object state)
		{
			SmtpReplyReaderFactory.ReadLinesAsyncResult readLinesAsyncResult = new SmtpReplyReaderFactory.ReadLinesAsyncResult(this, callback, state, true);
			readLinesAsyncResult.Read(caller);
			return readLinesAsyncResult;
		}

		// Token: 0x06001887 RID: 6279 RVA: 0x0007C8EC File Offset: 0x0007AAEC
		internal void Close(SmtpReplyReader caller)
		{
			if (this.currentReader == caller)
			{
				if (this.readState != SmtpReplyReaderFactory.ReadState.Done)
				{
					if (this.byteBuffer == null)
					{
						this.byteBuffer = new byte[256];
					}
					while (this.Read(caller, this.byteBuffer, 0, this.byteBuffer.Length) != 0)
					{
					}
				}
				this.currentReader = null;
			}
		}

		// Token: 0x06001888 RID: 6280 RVA: 0x0007C942 File Offset: 0x0007AB42
		internal LineInfo[] EndReadLines(IAsyncResult result)
		{
			return SmtpReplyReaderFactory.ReadLinesAsyncResult.End(result);
		}

		// Token: 0x06001889 RID: 6281 RVA: 0x0007C94C File Offset: 0x0007AB4C
		internal LineInfo EndReadLine(IAsyncResult result)
		{
			LineInfo[] array = SmtpReplyReaderFactory.ReadLinesAsyncResult.End(result);
			if (array != null && array.Length != 0)
			{
				return array[0];
			}
			return default(LineInfo);
		}

		// Token: 0x0600188A RID: 6282 RVA: 0x0007C978 File Offset: 0x0007AB78
		internal SmtpReplyReader GetNextReplyReader()
		{
			if (this.currentReader != null)
			{
				this.currentReader.Close();
			}
			this.readState = SmtpReplyReaderFactory.ReadState.Status0;
			this.currentReader = new SmtpReplyReader(this);
			return this.currentReader;
		}

		// Token: 0x0600188B RID: 6283 RVA: 0x0007C9A8 File Offset: 0x0007ABA8
		private unsafe int ProcessRead(byte[] buffer, int offset, int read, bool readLine)
		{
			if (read == 0)
			{
				throw new IOException(SR.GetString("net_io_readfailure", new object[] { "net_io_connectionclosed" }));
			}
			byte* ptr;
			if (buffer == null || buffer.Length == 0)
			{
				ptr = null;
			}
			else
			{
				ptr = &buffer[0];
			}
			byte* ptr2 = ptr + offset;
			byte* ptr3 = ptr2;
			byte* ptr4 = ptr3 + read;
			switch (this.readState)
			{
			case SmtpReplyReaderFactory.ReadState.Status0:
				goto IL_007C;
			case SmtpReplyReaderFactory.ReadState.Status1:
				goto IL_00C1;
			case SmtpReplyReaderFactory.ReadState.Status2:
				goto IL_010D;
			case SmtpReplyReaderFactory.ReadState.ContinueFlag:
				goto IL_0156;
			case SmtpReplyReaderFactory.ReadState.ContinueCR:
				break;
			case SmtpReplyReaderFactory.ReadState.ContinueLF:
				goto IL_01A9;
			case SmtpReplyReaderFactory.ReadState.LastCR:
				goto IL_01F1;
			case SmtpReplyReaderFactory.ReadState.LastLF:
				goto IL_01FF;
			case SmtpReplyReaderFactory.ReadState.Done:
				goto IL_0227;
			default:
				goto IL_023A;
			}
			IL_0198:
			while (ptr3 < ptr4)
			{
				if (*(ptr3++) == 13)
				{
					goto IL_01A9;
				}
			}
			this.readState = SmtpReplyReaderFactory.ReadState.ContinueCR;
			goto IL_023A;
			IL_01F1:
			while (ptr3 < ptr4)
			{
				if (*(ptr3++) == 13)
				{
					goto IL_01FF;
				}
			}
			this.readState = SmtpReplyReaderFactory.ReadState.LastCR;
			goto IL_023A;
			IL_007C:
			if (ptr3 >= ptr4)
			{
				this.readState = SmtpReplyReaderFactory.ReadState.Status0;
				goto IL_023A;
			}
			byte b = *(ptr3++);
			if (b < 48 && b > 57)
			{
				throw new FormatException(SR.GetString("SmtpInvalidResponse"));
			}
			this.statusCode = (SmtpStatusCode)(100 * (b - 48));
			IL_00C1:
			if (ptr3 >= ptr4)
			{
				this.readState = SmtpReplyReaderFactory.ReadState.Status1;
				goto IL_023A;
			}
			byte b2 = *(ptr3++);
			if (b2 < 48 && b2 > 57)
			{
				throw new FormatException(SR.GetString("SmtpInvalidResponse"));
			}
			this.statusCode += (int)(10 * (b2 - 48));
			IL_010D:
			if (ptr3 >= ptr4)
			{
				this.readState = SmtpReplyReaderFactory.ReadState.Status2;
				goto IL_023A;
			}
			byte b3 = *(ptr3++);
			if (b3 < 48 && b3 > 57)
			{
				throw new FormatException(SR.GetString("SmtpInvalidResponse"));
			}
			this.statusCode += (int)(b3 - 48);
			IL_0156:
			if (ptr3 >= ptr4)
			{
				this.readState = SmtpReplyReaderFactory.ReadState.ContinueFlag;
				goto IL_023A;
			}
			byte b4 = *(ptr3++);
			if (b4 == 32)
			{
				goto IL_01F1;
			}
			if (b4 != 45)
			{
				throw new FormatException(SR.GetString("SmtpInvalidResponse"));
			}
			goto IL_0198;
			IL_01A9:
			if (ptr3 >= ptr4)
			{
				this.readState = SmtpReplyReaderFactory.ReadState.ContinueLF;
				goto IL_023A;
			}
			if (*(ptr3++) != 10)
			{
				throw new FormatException(SR.GetString("SmtpInvalidResponse"));
			}
			if (readLine)
			{
				this.readState = SmtpReplyReaderFactory.ReadState.Status0;
				return (int)((long)(ptr3 - ptr2));
			}
			goto IL_007C;
			IL_01FF:
			if (ptr3 >= ptr4)
			{
				this.readState = SmtpReplyReaderFactory.ReadState.LastLF;
				goto IL_023A;
			}
			if (*(ptr3++) != 10)
			{
				throw new FormatException(SR.GetString("SmtpInvalidResponse"));
			}
			IL_0227:
			int num = (int)((long)(ptr3 - ptr2));
			this.readState = SmtpReplyReaderFactory.ReadState.Done;
			return num;
			IL_023A:
			return (int)((long)(ptr3 - ptr2));
		}

		// Token: 0x0600188C RID: 6284 RVA: 0x0007CBF8 File Offset: 0x0007ADF8
		internal int Read(SmtpReplyReader caller, byte[] buffer, int offset, int count)
		{
			if (count == 0 || this.currentReader != caller || this.readState == SmtpReplyReaderFactory.ReadState.Done)
			{
				return 0;
			}
			int num = this.bufferedStream.Read(buffer, offset, count);
			int num2 = this.ProcessRead(buffer, offset, num, false);
			if (num2 < num)
			{
				this.bufferedStream.Push(buffer, offset + num2, num - num2);
			}
			return num2;
		}

		// Token: 0x0600188D RID: 6285 RVA: 0x0007CC50 File Offset: 0x0007AE50
		internal LineInfo ReadLine(SmtpReplyReader caller)
		{
			LineInfo[] array = this.ReadLines(caller, true);
			if (array != null && array.Length != 0)
			{
				return array[0];
			}
			return default(LineInfo);
		}

		// Token: 0x0600188E RID: 6286 RVA: 0x0007CC7E File Offset: 0x0007AE7E
		internal LineInfo[] ReadLines(SmtpReplyReader caller)
		{
			return this.ReadLines(caller, false);
		}

		// Token: 0x0600188F RID: 6287 RVA: 0x0007CC88 File Offset: 0x0007AE88
		internal LineInfo[] ReadLines(SmtpReplyReader caller, bool oneLine)
		{
			if (caller != this.currentReader || this.readState == SmtpReplyReaderFactory.ReadState.Done)
			{
				return new LineInfo[0];
			}
			if (this.byteBuffer == null)
			{
				this.byteBuffer = new byte[256];
			}
			StringBuilder stringBuilder = new StringBuilder();
			ArrayList arrayList = new ArrayList();
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			for (;;)
			{
				if (num2 == num3)
				{
					num3 = this.bufferedStream.Read(this.byteBuffer, 0, this.byteBuffer.Length);
					num2 = 0;
				}
				int num4 = this.ProcessRead(this.byteBuffer, num2, num3 - num2, true);
				if (num < 4)
				{
					int num5 = Math.Min(4 - num, num4);
					num += num5;
					num2 += num5;
					num4 -= num5;
					if (num4 == 0)
					{
						continue;
					}
				}
				stringBuilder.Append(Encoding.UTF8.GetString(this.byteBuffer, num2, num4));
				num2 += num4;
				if (this.readState == SmtpReplyReaderFactory.ReadState.Status0)
				{
					num = 0;
					arrayList.Add(new LineInfo(this.statusCode, stringBuilder.ToString(0, stringBuilder.Length - 2)));
					if (oneLine)
					{
						break;
					}
					stringBuilder = new StringBuilder();
				}
				else if (this.readState == SmtpReplyReaderFactory.ReadState.Done)
				{
					goto Block_7;
				}
			}
			this.bufferedStream.Push(this.byteBuffer, num2, num3 - num2);
			return (LineInfo[])arrayList.ToArray(typeof(LineInfo));
			Block_7:
			arrayList.Add(new LineInfo(this.statusCode, stringBuilder.ToString(0, stringBuilder.Length - 2)));
			this.bufferedStream.Push(this.byteBuffer, num2, num3 - num2);
			return (LineInfo[])arrayList.ToArray(typeof(LineInfo));
		}

		// Token: 0x0400184F RID: 6223
		private BufferedReadStream bufferedStream;

		// Token: 0x04001850 RID: 6224
		private byte[] byteBuffer;

		// Token: 0x04001851 RID: 6225
		private SmtpReplyReader currentReader;

		// Token: 0x04001852 RID: 6226
		private const int DefaultBufferSize = 256;

		// Token: 0x04001853 RID: 6227
		private SmtpReplyReaderFactory.ReadState readState;

		// Token: 0x04001854 RID: 6228
		private SmtpStatusCode statusCode;

		// Token: 0x020007A0 RID: 1952
		private enum ReadState
		{
			// Token: 0x040033A2 RID: 13218
			Status0,
			// Token: 0x040033A3 RID: 13219
			Status1,
			// Token: 0x040033A4 RID: 13220
			Status2,
			// Token: 0x040033A5 RID: 13221
			ContinueFlag,
			// Token: 0x040033A6 RID: 13222
			ContinueCR,
			// Token: 0x040033A7 RID: 13223
			ContinueLF,
			// Token: 0x040033A8 RID: 13224
			LastCR,
			// Token: 0x040033A9 RID: 13225
			LastLF,
			// Token: 0x040033AA RID: 13226
			Done
		}

		// Token: 0x020007A1 RID: 1953
		private class ReadLinesAsyncResult : LazyAsyncResult
		{
			// Token: 0x060042DD RID: 17117 RVA: 0x0011832B File Offset: 0x0011652B
			internal ReadLinesAsyncResult(SmtpReplyReaderFactory parent, AsyncCallback callback, object state)
				: base(null, state, callback)
			{
				this.parent = parent;
			}

			// Token: 0x060042DE RID: 17118 RVA: 0x0011833D File Offset: 0x0011653D
			internal ReadLinesAsyncResult(SmtpReplyReaderFactory parent, AsyncCallback callback, object state, bool oneLine)
				: base(null, state, callback)
			{
				this.oneLine = oneLine;
				this.parent = parent;
			}

			// Token: 0x060042DF RID: 17119 RVA: 0x00118358 File Offset: 0x00116558
			internal void Read(SmtpReplyReader caller)
			{
				if (this.parent.currentReader != caller || this.parent.readState == SmtpReplyReaderFactory.ReadState.Done)
				{
					base.InvokeCallback();
					return;
				}
				if (this.parent.byteBuffer == null)
				{
					this.parent.byteBuffer = new byte[256];
				}
				this.builder = new StringBuilder();
				this.lines = new ArrayList();
				this.Read();
			}

			// Token: 0x060042E0 RID: 17120 RVA: 0x001183C8 File Offset: 0x001165C8
			internal static LineInfo[] End(IAsyncResult result)
			{
				SmtpReplyReaderFactory.ReadLinesAsyncResult readLinesAsyncResult = (SmtpReplyReaderFactory.ReadLinesAsyncResult)result;
				readLinesAsyncResult.InternalWaitForCompletion();
				return (LineInfo[])readLinesAsyncResult.lines.ToArray(typeof(LineInfo));
			}

			// Token: 0x060042E1 RID: 17121 RVA: 0x00118400 File Offset: 0x00116600
			private void Read()
			{
				for (;;)
				{
					IAsyncResult asyncResult = this.parent.bufferedStream.BeginRead(this.parent.byteBuffer, 0, this.parent.byteBuffer.Length, SmtpReplyReaderFactory.ReadLinesAsyncResult.readCallback, this);
					if (!asyncResult.CompletedSynchronously)
					{
						break;
					}
					this.read = this.parent.bufferedStream.EndRead(asyncResult);
					if (!this.ProcessRead())
					{
						return;
					}
				}
			}

			// Token: 0x060042E2 RID: 17122 RVA: 0x00118468 File Offset: 0x00116668
			private static void ReadCallback(IAsyncResult result)
			{
				if (!result.CompletedSynchronously)
				{
					Exception ex = null;
					SmtpReplyReaderFactory.ReadLinesAsyncResult readLinesAsyncResult = (SmtpReplyReaderFactory.ReadLinesAsyncResult)result.AsyncState;
					try
					{
						readLinesAsyncResult.read = readLinesAsyncResult.parent.bufferedStream.EndRead(result);
						if (readLinesAsyncResult.ProcessRead())
						{
							readLinesAsyncResult.Read();
						}
					}
					catch (Exception ex2)
					{
						ex = ex2;
					}
					if (ex != null)
					{
						readLinesAsyncResult.InvokeCallback(ex);
					}
				}
			}

			// Token: 0x060042E3 RID: 17123 RVA: 0x001184D4 File Offset: 0x001166D4
			private bool ProcessRead()
			{
				if (this.read == 0)
				{
					throw new IOException(SR.GetString("net_io_readfailure", new object[] { "net_io_connectionclosed" }));
				}
				int num = 0;
				while (num != this.read)
				{
					int num2 = this.parent.ProcessRead(this.parent.byteBuffer, num, this.read - num, true);
					if (this.statusRead < 4)
					{
						int num3 = Math.Min(4 - this.statusRead, num2);
						this.statusRead += num3;
						num += num3;
						num2 -= num3;
						if (num2 == 0)
						{
							continue;
						}
					}
					this.builder.Append(Encoding.UTF8.GetString(this.parent.byteBuffer, num, num2));
					num += num2;
					if (this.parent.readState == SmtpReplyReaderFactory.ReadState.Status0)
					{
						this.lines.Add(new LineInfo(this.parent.statusCode, this.builder.ToString(0, this.builder.Length - 2)));
						this.builder = new StringBuilder();
						this.statusRead = 0;
						if (this.oneLine)
						{
							this.parent.bufferedStream.Push(this.parent.byteBuffer, num, this.read - num);
							base.InvokeCallback();
							return false;
						}
					}
					else if (this.parent.readState == SmtpReplyReaderFactory.ReadState.Done)
					{
						this.lines.Add(new LineInfo(this.parent.statusCode, this.builder.ToString(0, this.builder.Length - 2)));
						this.parent.bufferedStream.Push(this.parent.byteBuffer, num, this.read - num);
						base.InvokeCallback();
						return false;
					}
				}
				return true;
			}

			// Token: 0x040033AB RID: 13227
			private StringBuilder builder;

			// Token: 0x040033AC RID: 13228
			private ArrayList lines;

			// Token: 0x040033AD RID: 13229
			private SmtpReplyReaderFactory parent;

			// Token: 0x040033AE RID: 13230
			private static AsyncCallback readCallback = new AsyncCallback(SmtpReplyReaderFactory.ReadLinesAsyncResult.ReadCallback);

			// Token: 0x040033AF RID: 13231
			private int read;

			// Token: 0x040033B0 RID: 13232
			private int statusRead;

			// Token: 0x040033B1 RID: 13233
			private bool oneLine;
		}
	}
}
