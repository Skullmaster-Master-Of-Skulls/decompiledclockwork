using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.IO
{
	// Token: 0x02000359 RID: 857
	public class CipherStream : Stream
	{
		// Token: 0x060016B4 RID: 5812 RVA: 0x000823C4 File Offset: 0x000813C4
		public CipherStream(Stream stream, IBufferedCipher readCipher, IBufferedCipher writeCipher)
		{
			this.stream = stream;
			if (readCipher != null)
			{
				this.inCipher = readCipher;
				this.mInBuf = null;
			}
			if (writeCipher != null)
			{
				this.outCipher = writeCipher;
			}
		}

		// Token: 0x17000411 RID: 1041
		// (get) Token: 0x060016B5 RID: 5813 RVA: 0x000823FC File Offset: 0x000813FC
		public IBufferedCipher ReadCipher
		{
			get
			{
				return this.inCipher;
			}
		}

		// Token: 0x17000412 RID: 1042
		// (get) Token: 0x060016B6 RID: 5814 RVA: 0x00082410 File Offset: 0x00081410
		public IBufferedCipher WriteCipher
		{
			get
			{
				return this.outCipher;
			}
		}

		// Token: 0x060016B7 RID: 5815 RVA: 0x00082424 File Offset: 0x00081424
		public override int ReadByte()
		{
			if (this.inCipher == null)
			{
				return this.stream.ReadByte();
			}
			if ((this.mInBuf == null || this.mInPos >= this.mInBuf.Length) && !this.FillInBuf())
			{
				return -1;
			}
			return (int)this.mInBuf[this.mInPos++];
		}

		// Token: 0x060016B8 RID: 5816 RVA: 0x00082480 File Offset: 0x00081480
		public override int Read(byte[] buffer, int offset, int count)
		{
			if (this.inCipher == null)
			{
				return this.stream.Read(buffer, offset, count);
			}
			int num = 0;
			while (num < count && ((this.mInBuf != null && this.mInPos < this.mInBuf.Length) || this.FillInBuf()))
			{
				int num2 = Math.Min(count - num, this.mInBuf.Length - this.mInPos);
				Array.Copy(this.mInBuf, this.mInPos, buffer, offset + num, num2);
				this.mInPos += num2;
				num += num2;
			}
			return num;
		}

		// Token: 0x060016B9 RID: 5817 RVA: 0x00082510 File Offset: 0x00081510
		private bool FillInBuf()
		{
			if (this.inStreamEnded)
			{
				return false;
			}
			this.mInPos = 0;
			do
			{
				this.mInBuf = this.ReadAndProcessBlock();
			}
			while (!this.inStreamEnded && this.mInBuf == null);
			return this.mInBuf != null;
		}

		// Token: 0x060016BA RID: 5818 RVA: 0x00082558 File Offset: 0x00081558
		private byte[] ReadAndProcessBlock()
		{
			int blockSize = this.inCipher.GetBlockSize();
			int num = ((blockSize == 0) ? 256 : blockSize);
			byte[] array = new byte[num];
			int num2 = 0;
			for (;;)
			{
				int num3 = this.stream.Read(array, num2, array.Length - num2);
				if (num3 < 1)
				{
					break;
				}
				num2 += num3;
				if (num2 >= array.Length)
				{
					goto IL_004E;
				}
			}
			this.inStreamEnded = true;
			IL_004E:
			byte[] array2 = (this.inStreamEnded ? this.inCipher.DoFinal(array, 0, num2) : this.inCipher.ProcessBytes(array));
			if (array2 != null && array2.Length == 0)
			{
				array2 = null;
			}
			return array2;
		}

		// Token: 0x060016BB RID: 5819 RVA: 0x000825E8 File Offset: 0x000815E8
		public override void Write(byte[] buffer, int offset, int count)
		{
			int num = offset + count;
			if (this.outCipher == null)
			{
				this.stream.Write(buffer, offset, count);
				return;
			}
			byte[] array = this.outCipher.ProcessBytes(buffer, offset, count);
			if (array != null)
			{
				this.stream.Write(array, 0, array.Length);
			}
		}

		// Token: 0x060016BC RID: 5820 RVA: 0x00082634 File Offset: 0x00081634
		public override void WriteByte(byte b)
		{
			if (this.outCipher == null)
			{
				this.stream.WriteByte(b);
				return;
			}
			byte[] array = this.outCipher.ProcessByte(b);
			if (array != null)
			{
				this.stream.Write(array, 0, array.Length);
			}
		}

		// Token: 0x17000413 RID: 1043
		// (get) Token: 0x060016BD RID: 5821 RVA: 0x00082678 File Offset: 0x00081678
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead && this.inCipher != null;
			}
		}

		// Token: 0x17000414 RID: 1044
		// (get) Token: 0x060016BE RID: 5822 RVA: 0x000826A0 File Offset: 0x000816A0
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite && this.outCipher != null;
			}
		}

		// Token: 0x17000415 RID: 1045
		// (get) Token: 0x060016BF RID: 5823 RVA: 0x000826C8 File Offset: 0x000816C8
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x060016C0 RID: 5824 RVA: 0x000826D8 File Offset: 0x000816D8
		public sealed override long Length
		{
			get
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x060016C1 RID: 5825 RVA: 0x000826EC File Offset: 0x000816EC
		// (set) Token: 0x060016C2 RID: 5826 RVA: 0x00082700 File Offset: 0x00081700
		public sealed override long Position
		{
			get
			{
				throw new NotSupportedException();
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		// Token: 0x060016C3 RID: 5827 RVA: 0x00082714 File Offset: 0x00081714
		public override void Close()
		{
			if (this.outCipher != null)
			{
				byte[] array = this.outCipher.DoFinal();
				this.stream.Write(array, 0, array.Length);
				this.stream.Flush();
			}
			Platform.Dispose(this.stream);
			base.Close();
		}

		// Token: 0x060016C4 RID: 5828 RVA: 0x00082764 File Offset: 0x00081764
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x060016C5 RID: 5829 RVA: 0x0008277C File Offset: 0x0008177C
		public sealed override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060016C6 RID: 5830 RVA: 0x00082790 File Offset: 0x00081790
		public sealed override void SetLength(long length)
		{
			throw new NotSupportedException();
		}

		// Token: 0x04000E5C RID: 3676
		internal Stream stream;

		// Token: 0x04000E5D RID: 3677
		internal IBufferedCipher inCipher;

		// Token: 0x04000E5E RID: 3678
		internal IBufferedCipher outCipher;

		// Token: 0x04000E5F RID: 3679
		private byte[] mInBuf;

		// Token: 0x04000E60 RID: 3680
		private int mInPos;

		// Token: 0x04000E61 RID: 3681
		private bool inStreamEnded;
	}
}
