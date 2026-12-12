using System;
using System.IO;

namespace System.Net.Mime
{
	// Token: 0x02000243 RID: 579
	internal class EightBitStream : DelegatedStream, IEncodableStream
	{
		// Token: 0x1700049E RID: 1182
		// (get) Token: 0x060015EB RID: 5611 RVA: 0x0007174C File Offset: 0x0006F94C
		private WriteStateInfoBase WriteState
		{
			get
			{
				if (this.writeState == null)
				{
					this.writeState = new WriteStateInfoBase();
				}
				return this.writeState;
			}
		}

		// Token: 0x060015EC RID: 5612 RVA: 0x00071767 File Offset: 0x0006F967
		internal EightBitStream(Stream stream)
			: base(stream)
		{
		}

		// Token: 0x060015ED RID: 5613 RVA: 0x00071770 File Offset: 0x0006F970
		internal EightBitStream(Stream stream, bool shouldEncodeLeadingDots)
			: this(stream)
		{
			this.shouldEncodeLeadingDots = shouldEncodeLeadingDots;
		}

		// Token: 0x060015EE RID: 5614 RVA: 0x00071780 File Offset: 0x0006F980
		public override IAsyncResult BeginWrite(byte[] buffer, int offset, int count, AsyncCallback callback, object state)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			IAsyncResult asyncResult;
			if (this.shouldEncodeLeadingDots)
			{
				this.EncodeLines(buffer, offset, count);
				asyncResult = base.BeginWrite(this.WriteState.Buffer, 0, this.WriteState.Length, callback, state);
			}
			else
			{
				asyncResult = base.BeginWrite(buffer, offset, count, callback, state);
			}
			return asyncResult;
		}

		// Token: 0x060015EF RID: 5615 RVA: 0x00071807 File Offset: 0x0006FA07
		public override void EndWrite(IAsyncResult asyncResult)
		{
			base.EndWrite(asyncResult);
			this.WriteState.BufferFlushed();
		}

		// Token: 0x060015F0 RID: 5616 RVA: 0x0007181C File Offset: 0x0006FA1C
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (buffer == null)
			{
				throw new ArgumentNullException("buffer");
			}
			if (offset < 0 || offset >= buffer.Length)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			if (offset + count > buffer.Length)
			{
				throw new ArgumentOutOfRangeException("count");
			}
			if (this.shouldEncodeLeadingDots)
			{
				this.EncodeLines(buffer, offset, count);
				base.Write(this.WriteState.Buffer, 0, this.WriteState.Length);
				this.WriteState.BufferFlushed();
				return;
			}
			base.Write(buffer, offset, count);
		}

		// Token: 0x060015F1 RID: 5617 RVA: 0x000718A4 File Offset: 0x0006FAA4
		private void EncodeLines(byte[] buffer, int offset, int count)
		{
			int num = offset;
			while (num < offset + count && num < buffer.Length)
			{
				if (buffer[num] == 13 && num + 1 < offset + count && buffer[num + 1] == 10)
				{
					this.WriteState.AppendCRLF(false);
					num++;
				}
				else if (this.WriteState.CurrentLineLength == 0 && buffer[num] == 46)
				{
					this.WriteState.Append(46);
					this.WriteState.Append(buffer[num]);
				}
				else
				{
					this.WriteState.Append(buffer[num]);
				}
				num++;
			}
		}

		// Token: 0x060015F2 RID: 5618 RVA: 0x0007192E File Offset: 0x0006FB2E
		public int DecodeBytes(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015F3 RID: 5619 RVA: 0x00071935 File Offset: 0x0006FB35
		public int EncodeBytes(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060015F4 RID: 5620 RVA: 0x0007193C File Offset: 0x0006FB3C
		public Stream GetStream()
		{
			return this;
		}

		// Token: 0x060015F5 RID: 5621 RVA: 0x0007193F File Offset: 0x0006FB3F
		public string GetEncodedString()
		{
			throw new NotImplementedException();
		}

		// Token: 0x040016F1 RID: 5873
		private WriteStateInfoBase writeState;

		// Token: 0x040016F2 RID: 5874
		private bool shouldEncodeLeadingDots;
	}
}
