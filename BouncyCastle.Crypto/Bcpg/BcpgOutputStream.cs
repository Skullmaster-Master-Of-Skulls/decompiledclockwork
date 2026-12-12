using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg
{
	// Token: 0x0200021E RID: 542
	public class BcpgOutputStream : BaseOutputStream
	{
		// Token: 0x06000D73 RID: 3443 RVA: 0x0003520C File Offset: 0x0003420C
		internal static BcpgOutputStream Wrap(Stream outStr)
		{
			if (outStr is BcpgOutputStream)
			{
				return (BcpgOutputStream)outStr;
			}
			return new BcpgOutputStream(outStr);
		}

		// Token: 0x06000D74 RID: 3444 RVA: 0x00035230 File Offset: 0x00034230
		public BcpgOutputStream(Stream outStr)
		{
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			this.outStr = outStr;
		}

		// Token: 0x06000D75 RID: 3445 RVA: 0x00035258 File Offset: 0x00034258
		public BcpgOutputStream(Stream outStr, PacketTag tag)
		{
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			this.outStr = outStr;
			this.WriteHeader(tag, true, true, 0L);
		}

		// Token: 0x06000D76 RID: 3446 RVA: 0x0003528C File Offset: 0x0003428C
		public BcpgOutputStream(Stream outStr, PacketTag tag, long length, bool oldFormat)
		{
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			this.outStr = outStr;
			if (length > (long)((ulong)(-1)))
			{
				this.WriteHeader(tag, false, true, 0L);
				this.partialBufferLength = 65536;
				this.partialBuffer = new byte[this.partialBufferLength];
				this.partialPower = 16;
				this.partialOffset = 0;
				return;
			}
			this.WriteHeader(tag, oldFormat, false, length);
		}

		// Token: 0x06000D77 RID: 3447 RVA: 0x000352FC File Offset: 0x000342FC
		public BcpgOutputStream(Stream outStr, PacketTag tag, long length)
		{
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			this.outStr = outStr;
			this.WriteHeader(tag, false, false, length);
		}

		// Token: 0x06000D78 RID: 3448 RVA: 0x00035330 File Offset: 0x00034330
		public BcpgOutputStream(Stream outStr, PacketTag tag, byte[] buffer)
		{
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			this.outStr = outStr;
			this.WriteHeader(tag, false, true, 0L);
			this.partialBuffer = buffer;
			uint num = (uint)this.partialBuffer.Length;
			this.partialPower = 0;
			while (num != 1U)
			{
				num >>= 1;
				this.partialPower++;
			}
			if (this.partialPower > 30)
			{
				throw new IOException("Buffer cannot be greater than 2^30 in length.");
			}
			this.partialBufferLength = 1 << this.partialPower;
			this.partialOffset = 0;
		}

		// Token: 0x06000D79 RID: 3449 RVA: 0x000353C0 File Offset: 0x000343C0
		private void WriteNewPacketLength(long bodyLen)
		{
			if (bodyLen < 192L)
			{
				this.outStr.WriteByte((byte)bodyLen);
				return;
			}
			if (bodyLen <= 8383L)
			{
				bodyLen -= 192L;
				this.outStr.WriteByte((byte)(((bodyLen >> 8) & 255L) + 192L));
				this.outStr.WriteByte((byte)bodyLen);
				return;
			}
			this.outStr.WriteByte(byte.MaxValue);
			this.outStr.WriteByte((byte)(bodyLen >> 24));
			this.outStr.WriteByte((byte)(bodyLen >> 16));
			this.outStr.WriteByte((byte)(bodyLen >> 8));
			this.outStr.WriteByte((byte)bodyLen);
		}

		// Token: 0x06000D7A RID: 3450 RVA: 0x00035470 File Offset: 0x00034470
		private void WriteHeader(PacketTag tag, bool oldPackets, bool partial, long bodyLen)
		{
			int num = 128;
			if (this.partialBuffer != null)
			{
				this.PartialFlush(true);
				this.partialBuffer = null;
			}
			if (oldPackets)
			{
				num |= (int)((int)tag << 2);
				if (partial)
				{
					this.WriteByte((byte)(num | 3));
					return;
				}
				if (bodyLen <= 255L)
				{
					this.WriteByte((byte)num);
					this.WriteByte((byte)bodyLen);
					return;
				}
				if (bodyLen <= 65535L)
				{
					this.WriteByte((byte)(num | 1));
					this.WriteByte((byte)(bodyLen >> 8));
					this.WriteByte((byte)bodyLen);
					return;
				}
				this.WriteByte((byte)(num | 2));
				this.WriteByte((byte)(bodyLen >> 24));
				this.WriteByte((byte)(bodyLen >> 16));
				this.WriteByte((byte)(bodyLen >> 8));
				this.WriteByte((byte)bodyLen);
				return;
			}
			else
			{
				num |= (int)((PacketTag)64 | tag);
				this.WriteByte((byte)num);
				if (partial)
				{
					this.partialOffset = 0;
					return;
				}
				this.WriteNewPacketLength(bodyLen);
				return;
			}
		}

		// Token: 0x06000D7B RID: 3451 RVA: 0x00035554 File Offset: 0x00034554
		private void PartialFlush(bool isLast)
		{
			if (isLast)
			{
				this.WriteNewPacketLength((long)this.partialOffset);
				this.outStr.Write(this.partialBuffer, 0, this.partialOffset);
			}
			else
			{
				this.outStr.WriteByte((byte)(224 | this.partialPower));
				this.outStr.Write(this.partialBuffer, 0, this.partialBufferLength);
			}
			this.partialOffset = 0;
		}

		// Token: 0x06000D7C RID: 3452 RVA: 0x000355C4 File Offset: 0x000345C4
		private void WritePartial(byte b)
		{
			if (this.partialOffset == this.partialBufferLength)
			{
				this.PartialFlush(false);
			}
			this.partialBuffer[this.partialOffset++] = b;
		}

		// Token: 0x06000D7D RID: 3453 RVA: 0x00035600 File Offset: 0x00034600
		private void WritePartial(byte[] buffer, int off, int len)
		{
			if (this.partialOffset == this.partialBufferLength)
			{
				this.PartialFlush(false);
			}
			if (len <= this.partialBufferLength - this.partialOffset)
			{
				Array.Copy(buffer, off, this.partialBuffer, this.partialOffset, len);
				this.partialOffset += len;
				return;
			}
			int num = this.partialBufferLength - this.partialOffset;
			Array.Copy(buffer, off, this.partialBuffer, this.partialOffset, num);
			off += num;
			len -= num;
			this.PartialFlush(false);
			while (len > this.partialBufferLength)
			{
				Array.Copy(buffer, off, this.partialBuffer, 0, this.partialBufferLength);
				off += this.partialBufferLength;
				len -= this.partialBufferLength;
				this.PartialFlush(false);
			}
			Array.Copy(buffer, off, this.partialBuffer, 0, len);
			this.partialOffset += len;
		}

		// Token: 0x06000D7E RID: 3454 RVA: 0x000356E0 File Offset: 0x000346E0
		public override void WriteByte(byte value)
		{
			if (this.partialBuffer != null)
			{
				this.WritePartial(value);
				return;
			}
			this.outStr.WriteByte(value);
		}

		// Token: 0x06000D7F RID: 3455 RVA: 0x0003570C File Offset: 0x0003470C
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.partialBuffer != null)
			{
				this.WritePartial(buffer, offset, count);
				return;
			}
			this.outStr.Write(buffer, offset, count);
		}

		// Token: 0x06000D80 RID: 3456 RVA: 0x0003573C File Offset: 0x0003473C
		internal virtual void WriteShort(short n)
		{
			this.Write(new byte[]
			{
				(byte)(n >> 8),
				(byte)n
			});
		}

		// Token: 0x06000D81 RID: 3457 RVA: 0x00035764 File Offset: 0x00034764
		internal virtual void WriteInt(int n)
		{
			this.Write(new byte[]
			{
				(byte)(n >> 24),
				(byte)(n >> 16),
				(byte)(n >> 8),
				(byte)n
			});
		}

		// Token: 0x06000D82 RID: 3458 RVA: 0x0003579C File Offset: 0x0003479C
		internal virtual void WriteLong(long n)
		{
			this.Write(new byte[]
			{
				(byte)(n >> 56),
				(byte)(n >> 48),
				(byte)(n >> 40),
				(byte)(n >> 32),
				(byte)(n >> 24),
				(byte)(n >> 16),
				(byte)(n >> 8),
				(byte)n
			});
		}

		// Token: 0x06000D83 RID: 3459 RVA: 0x000357F4 File Offset: 0x000347F4
		public void WritePacket(ContainedPacket p)
		{
			p.Encode(this);
		}

		// Token: 0x06000D84 RID: 3460 RVA: 0x00035808 File Offset: 0x00034808
		internal void WritePacket(PacketTag tag, byte[] body, bool oldFormat)
		{
			this.WriteHeader(tag, oldFormat, false, (long)body.Length);
			this.Write(body);
		}

		// Token: 0x06000D85 RID: 3461 RVA: 0x0003582C File Offset: 0x0003482C
		public void WriteObject(BcpgObject bcpgObject)
		{
			bcpgObject.Encode(this);
		}

		// Token: 0x06000D86 RID: 3462 RVA: 0x00035840 File Offset: 0x00034840
		public void WriteObjects(params BcpgObject[] v)
		{
			foreach (BcpgObject bcpgObject in v)
			{
				bcpgObject.Encode(this);
			}
		}

		// Token: 0x06000D87 RID: 3463 RVA: 0x00035868 File Offset: 0x00034868
		public override void Flush()
		{
			this.outStr.Flush();
		}

		// Token: 0x06000D88 RID: 3464 RVA: 0x00035880 File Offset: 0x00034880
		public void Finish()
		{
			if (this.partialBuffer != null)
			{
				this.PartialFlush(true);
				this.partialBuffer = null;
			}
		}

		// Token: 0x06000D89 RID: 3465 RVA: 0x000358A4 File Offset: 0x000348A4
		public override void Close()
		{
			this.Finish();
			this.outStr.Flush();
			Platform.Dispose(this.outStr);
			base.Close();
		}

		// Token: 0x04000828 RID: 2088
		private const int BufferSizePower = 16;

		// Token: 0x04000829 RID: 2089
		private Stream outStr;

		// Token: 0x0400082A RID: 2090
		private byte[] partialBuffer;

		// Token: 0x0400082B RID: 2091
		private int partialBufferLength;

		// Token: 0x0400082C RID: 2092
		private int partialPower;

		// Token: 0x0400082D RID: 2093
		private int partialOffset;
	}
}
