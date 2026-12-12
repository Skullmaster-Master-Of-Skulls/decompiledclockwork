using System;
using System.IO;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000DC RID: 220
	internal class DelimittedStreamReader
	{
		// Token: 0x060006FD RID: 1789 RVA: 0x0001EA1C File Offset: 0x0001DA1C
		public DelimittedStreamReader(Stream stream)
		{
			this.stream = new BufferedReadStream(stream);
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001EA38 File Offset: 0x0001DA38
		private void Close(DelimittedStreamReader.DelimittedReadStream caller)
		{
			if (this.currentStream == caller)
			{
				if (this.delimitter == null)
				{
					this.stream.Close();
				}
				else
				{
					if (this.scratch == null)
					{
						this.scratch = new byte[1024];
					}
					while (this.Read(caller, this.scratch, 0, this.scratch.Length) != 0)
					{
					}
				}
				this.currentStream = null;
			}
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0001EA9C File Offset: 0x0001DA9C
		public Stream GetNextStream(byte[] delimit)
		{
			if (this.currentStream != null)
			{
				this.currentStream.Close();
				this.currentStream = null;
			}
			if (!this.canGetNextStream)
			{
				return null;
			}
			this.delimitter = delimit;
			if (this.delimitter != null)
			{
				this.matcher = new BMMatcher(delimit);
			}
			else
			{
				this.matcher = null;
			}
			this.canGetNextStream = delimit != null;
			this.currentStream = new DelimittedStreamReader.DelimittedReadStream(this);
			return this.currentStream;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0001EB10 File Offset: 0x0001DB10
		private int ProcessRead(byte[] buffer, int offset, int read)
		{
			if (read == 0)
			{
				return read;
			}
			int num = -1;
			if (this.matcher.Match(buffer, offset, read, ref num))
			{
				int num2 = num - offset;
				num += this.delimitter.Length;
				this.stream.Push(buffer, num, offset + read - num);
				this.currentStream = null;
				return num2;
			}
			if (!this.matcher.InsufficientData(buffer, offset, read, ref num))
			{
				return read;
			}
			int num3 = num - offset;
			if (num3 > 0)
			{
				this.stream.Push(buffer, num, offset + read - num);
				return num3;
			}
			return -1;
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0001EB94 File Offset: 0x0001DB94
		private DelimittedStreamReader.MatchState MatchDelimitter(byte[] buffer, int start, int end)
		{
			if (this.delimitter.Length > end - start)
			{
				for (int i = end - start - 1; i >= 1; i--)
				{
					if (buffer[start + i] != this.delimitter[i])
					{
						return DelimittedStreamReader.MatchState.False;
					}
				}
				return DelimittedStreamReader.MatchState.InsufficientData;
			}
			for (int j = this.delimitter.Length - 1; j >= 1; j--)
			{
				if (buffer[start + j] != this.delimitter[j])
				{
					return DelimittedStreamReader.MatchState.False;
				}
			}
			return DelimittedStreamReader.MatchState.True;
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0001EBF8 File Offset: 0x0001DBF8
		private int ProcessRead_old(byte[] buffer, int offset, int read)
		{
			if (read == 0)
			{
				return read;
			}
			int i = offset;
			int num = offset + read;
			while (i < num)
			{
				if (buffer[i] == this.delimitter[0])
				{
					switch (this.MatchDelimitter(buffer, i, num))
					{
					case DelimittedStreamReader.MatchState.True:
					{
						int num2 = i - offset;
						i += this.delimitter.Length;
						this.stream.Push(buffer, i, num - i);
						this.currentStream = null;
						return num2;
					}
					case DelimittedStreamReader.MatchState.InsufficientData:
					{
						int num3 = i - offset;
						if (num3 > 0)
						{
							this.stream.Push(buffer, i, num - i);
							return num3;
						}
						return -1;
					}
					}
				}
				i++;
			}
			return read;
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001EC8C File Offset: 0x0001DC8C
		private int Read(DelimittedStreamReader.DelimittedReadStream caller, byte[] buffer, int offset, int count)
		{
			if (count == 0)
			{
				return count;
			}
			if (this.currentStream != caller)
			{
				return 0;
			}
			int num = this.stream.Read(buffer, offset, count);
			if (num == 0)
			{
				this.canGetNextStream = false;
				this.currentStream = null;
				return num;
			}
			if (this.delimitter == null)
			{
				return num;
			}
			int num2 = this.ProcessRead(buffer, offset, num);
			if (num2 < 0)
			{
				if (this.matchBuffer == null || this.matchBuffer.Length < this.delimitter.Length - num)
				{
					this.matchBuffer = new byte[this.delimitter.Length - num];
				}
				int num3 = this.stream.ReadBlock(this.matchBuffer, 0, this.delimitter.Length - num);
				if (this.MatchRemainder(num, num3))
				{
					this.currentStream = null;
					num2 = 0;
				}
				else
				{
					this.stream.Push(this.matchBuffer, 0, num3);
					int num4 = 1;
					while (num4 < num && buffer[num4] != this.delimitter[0])
					{
						num4++;
					}
					if (num4 < num)
					{
						this.stream.Push(buffer, offset + num4, num - num4);
					}
					num2 = num4;
				}
			}
			return num2;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001ED91 File Offset: 0x0001DD91
		private bool MatchRemainder(int start, int count)
		{
			if (start + count != this.delimitter.Length)
			{
				return false;
			}
			for (count--; count >= 0; count--)
			{
				if (this.delimitter[start + count] != this.matchBuffer[count])
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0001EDC9 File Offset: 0x0001DDC9
		internal void Push(byte[] buffer, int offset, int count)
		{
			this.stream.Push(buffer, offset, count);
		}

		// Token: 0x04000583 RID: 1411
		private bool canGetNextStream = true;

		// Token: 0x04000584 RID: 1412
		private DelimittedStreamReader.DelimittedReadStream currentStream;

		// Token: 0x04000585 RID: 1413
		private byte[] delimitter;

		// Token: 0x04000586 RID: 1414
		private byte[] matchBuffer;

		// Token: 0x04000587 RID: 1415
		private byte[] scratch;

		// Token: 0x04000588 RID: 1416
		private BMMatcher matcher;

		// Token: 0x04000589 RID: 1417
		private BufferedReadStream stream;

		// Token: 0x020000DD RID: 221
		private enum MatchState
		{
			// Token: 0x0400058B RID: 1419
			True,
			// Token: 0x0400058C RID: 1420
			False,
			// Token: 0x0400058D RID: 1421
			InsufficientData
		}

		// Token: 0x020000DE RID: 222
		private class DelimittedReadStream : Stream
		{
			// Token: 0x06000706 RID: 1798 RVA: 0x0001EDD9 File Offset: 0x0001DDD9
			public DelimittedReadStream(DelimittedStreamReader reader)
			{
				if (reader == null)
				{
					throw new ArgumentNullException("reader");
				}
				this.reader = reader;
			}

			// Token: 0x17000187 RID: 391
			// (get) Token: 0x06000707 RID: 1799 RVA: 0x0001EDF6 File Offset: 0x0001DDF6
			public override bool CanRead
			{
				get
				{
					return true;
				}
			}

			// Token: 0x17000188 RID: 392
			// (get) Token: 0x06000708 RID: 1800 RVA: 0x0001EDF9 File Offset: 0x0001DDF9
			public override bool CanSeek
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000189 RID: 393
			// (get) Token: 0x06000709 RID: 1801 RVA: 0x0001EDFC File Offset: 0x0001DDFC
			public override bool CanWrite
			{
				get
				{
					return false;
				}
			}

			// Token: 0x1700018A RID: 394
			// (get) Token: 0x0600070A RID: 1802 RVA: 0x0001EDFF File Offset: 0x0001DDFF
			public override long Length
			{
				get
				{
					throw new NotSupportedException(SR.GetString("WSE2173"));
				}
			}

			// Token: 0x1700018B RID: 395
			// (get) Token: 0x0600070B RID: 1803 RVA: 0x0001EE10 File Offset: 0x0001DE10
			// (set) Token: 0x0600070C RID: 1804 RVA: 0x0001EE21 File Offset: 0x0001DE21
			public override long Position
			{
				get
				{
					throw new NotSupportedException(SR.GetString("WSE2173"));
				}
				set
				{
					throw new NotSupportedException(SR.GetString("WSE2173"));
				}
			}

			// Token: 0x0600070D RID: 1805 RVA: 0x0001EE32 File Offset: 0x0001DE32
			public override void Close()
			{
				this.reader.Close(this);
			}

			// Token: 0x0600070E RID: 1806 RVA: 0x0001EE40 File Offset: 0x0001DE40
			public override void Flush()
			{
				throw new NotSupportedException(SR.GetString("WSE2170"));
			}

			// Token: 0x0600070F RID: 1807 RVA: 0x0001EE54 File Offset: 0x0001DE54
			public override int Read(byte[] buffer, int offset, int count)
			{
				if (buffer == null)
				{
					throw new ArgumentNullException("buffer");
				}
				if (offset < 0 || offset > buffer.Length)
				{
					throw new ArgumentOutOfRangeException("offset");
				}
				if (offset + count > buffer.Length)
				{
					throw new ArgumentOutOfRangeException("count");
				}
				return this.reader.Read(this, buffer, offset, count);
			}

			// Token: 0x06000710 RID: 1808 RVA: 0x0001EEA6 File Offset: 0x0001DEA6
			public override long Seek(long offset, SeekOrigin origin)
			{
				throw new NotSupportedException(SR.GetString("WSE2173"));
			}

			// Token: 0x06000711 RID: 1809 RVA: 0x0001EEB7 File Offset: 0x0001DEB7
			public override void SetLength(long value)
			{
				throw new NotSupportedException(SR.GetString("WSE2170"));
			}

			// Token: 0x06000712 RID: 1810 RVA: 0x0001EEC8 File Offset: 0x0001DEC8
			public override void Write(byte[] buffer, int offset, int count)
			{
				throw new NotSupportedException(SR.GetString("WSE2170"));
			}

			// Token: 0x0400058E RID: 1422
			private DelimittedStreamReader reader;
		}
	}
}
