using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.IO
{
	// Token: 0x0200035B RID: 859
	public class MacStream : Stream
	{
		// Token: 0x060016D8 RID: 5848 RVA: 0x000829CC File Offset: 0x000819CC
		public MacStream(Stream stream, IMac readMac, IMac writeMac)
		{
			this.stream = stream;
			this.inMac = readMac;
			this.outMac = writeMac;
		}

		// Token: 0x060016D9 RID: 5849 RVA: 0x000829F4 File Offset: 0x000819F4
		public virtual IMac ReadMac()
		{
			return this.inMac;
		}

		// Token: 0x060016DA RID: 5850 RVA: 0x00082A08 File Offset: 0x00081A08
		public virtual IMac WriteMac()
		{
			return this.outMac;
		}

		// Token: 0x060016DB RID: 5851 RVA: 0x00082A1C File Offset: 0x00081A1C
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this.stream.Read(buffer, offset, count);
			if (this.inMac != null && num > 0)
			{
				this.inMac.BlockUpdate(buffer, offset, num);
			}
			return num;
		}

		// Token: 0x060016DC RID: 5852 RVA: 0x00082A54 File Offset: 0x00081A54
		public override int ReadByte()
		{
			int num = this.stream.ReadByte();
			if (this.inMac != null && num >= 0)
			{
				this.inMac.Update((byte)num);
			}
			return num;
		}

		// Token: 0x060016DD RID: 5853 RVA: 0x00082A88 File Offset: 0x00081A88
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.outMac != null && count > 0)
			{
				this.outMac.BlockUpdate(buffer, offset, count);
			}
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x060016DE RID: 5854 RVA: 0x00082AC0 File Offset: 0x00081AC0
		public override void WriteByte(byte b)
		{
			if (this.outMac != null)
			{
				this.outMac.Update(b);
			}
			this.stream.WriteByte(b);
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x060016DF RID: 5855 RVA: 0x00082AF0 File Offset: 0x00081AF0
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x060016E0 RID: 5856 RVA: 0x00082B08 File Offset: 0x00081B08
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x1700041F RID: 1055
		// (get) Token: 0x060016E1 RID: 5857 RVA: 0x00082B20 File Offset: 0x00081B20
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x17000420 RID: 1056
		// (get) Token: 0x060016E2 RID: 5858 RVA: 0x00082B38 File Offset: 0x00081B38
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x060016E3 RID: 5859 RVA: 0x00082B50 File Offset: 0x00081B50
		// (set) Token: 0x060016E4 RID: 5860 RVA: 0x00082B68 File Offset: 0x00081B68
		public override long Position
		{
			get
			{
				return this.stream.Position;
			}
			set
			{
				this.stream.Position = value;
			}
		}

		// Token: 0x060016E5 RID: 5861 RVA: 0x00082B84 File Offset: 0x00081B84
		public override void Close()
		{
			Platform.Dispose(this.stream);
			base.Close();
		}

		// Token: 0x060016E6 RID: 5862 RVA: 0x00082BA4 File Offset: 0x00081BA4
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x060016E7 RID: 5863 RVA: 0x00082BBC File Offset: 0x00081BBC
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x060016E8 RID: 5864 RVA: 0x00082BD8 File Offset: 0x00081BD8
		public override void SetLength(long length)
		{
			this.stream.SetLength(length);
		}

		// Token: 0x04000E65 RID: 3685
		protected readonly Stream stream;

		// Token: 0x04000E66 RID: 3686
		protected readonly IMac inMac;

		// Token: 0x04000E67 RID: 3687
		protected readonly IMac outMac;
	}
}
