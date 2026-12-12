using System;
using System.IO;

namespace Microsoft.Web.Services3.Mime
{
	// Token: 0x020000D7 RID: 215
	internal class BufferedReadStream : DelegatedStream
	{
		// Token: 0x060006E8 RID: 1768 RVA: 0x0001E51E File Offset: 0x0001D51E
		public BufferedReadStream(Stream stream)
			: this(stream, false)
		{
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001E528 File Offset: 0x0001D528
		public BufferedReadStream(Stream stream, bool readMore)
			: base(stream)
		{
			this.readMore = readMore;
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x060006EA RID: 1770 RVA: 0x0001E538 File Offset: 0x0001D538
		public override bool CanWrite
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000181 RID: 385
		// (get) Token: 0x060006EB RID: 1771 RVA: 0x0001E53B File Offset: 0x0001D53B
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0001E540 File Offset: 0x0001D540
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = 0;
			if (this.storedOffset < this.storedLength)
			{
				num = Math.Min(count, this.storedLength - this.storedOffset);
				Buffer.BlockCopy(this.storedBuffer, this.storedOffset, buffer, offset, num);
				this.storedOffset += num;
				if (num == count || !this.readMore)
				{
					return num;
				}
				offset += num;
				count -= num;
			}
			return num + base.Read(buffer, offset, count);
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001E5B8 File Offset: 0x0001D5B8
		public override int ReadByte()
		{
			if (this.storedOffset < this.storedLength)
			{
				return (int)this.storedBuffer[this.storedOffset++];
			}
			return base.ReadByte();
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001E5F4 File Offset: 0x0001D5F4
		public int ReadBlock(byte[] buffer, int offset, int count)
		{
			int num = 0;
			int num2;
			while (num < count && (num2 = this.Read(buffer, offset + num, count - num)) != 0)
			{
				num += num2;
			}
			return num;
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001E620 File Offset: 0x0001D620
		public void Push(byte[] buffer, int offset, int count)
		{
			if (count == 0)
			{
				return;
			}
			if (this.storedOffset == this.storedLength)
			{
				if (this.storedBuffer == null || this.storedBuffer.Length < count)
				{
					this.storedBuffer = new byte[count];
				}
				this.storedOffset = 0;
				this.storedLength = count;
			}
			else if (count <= this.storedOffset)
			{
				this.storedOffset -= count;
			}
			else if (count <= this.storedBuffer.Length - this.storedLength + this.storedOffset)
			{
				Buffer.BlockCopy(this.storedBuffer, this.storedOffset, this.storedBuffer, count, this.storedLength - this.storedOffset);
				this.storedLength += count - this.storedOffset;
				this.storedOffset = 0;
			}
			else
			{
				byte[] array = new byte[count + this.storedLength - this.storedOffset];
				Buffer.BlockCopy(this.storedBuffer, this.storedOffset, array, count, this.storedLength - this.storedOffset);
				this.storedLength += count - this.storedOffset;
				this.storedOffset = 0;
				this.storedBuffer = array;
			}
			Buffer.BlockCopy(buffer, offset, this.storedBuffer, this.storedOffset, count);
		}

		// Token: 0x0400056D RID: 1389
		private byte[] storedBuffer;

		// Token: 0x0400056E RID: 1390
		private int storedLength;

		// Token: 0x0400056F RID: 1391
		private int storedOffset;

		// Token: 0x04000570 RID: 1392
		private bool readMore;
	}
}
