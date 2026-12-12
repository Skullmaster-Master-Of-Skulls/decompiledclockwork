using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.IO
{
	// Token: 0x0200035A RID: 858
	public class DigestStream : Stream
	{
		// Token: 0x060016C7 RID: 5831 RVA: 0x000827A4 File Offset: 0x000817A4
		public DigestStream(Stream stream, IDigest readDigest, IDigest writeDigest)
		{
			this.stream = stream;
			this.inDigest = readDigest;
			this.outDigest = writeDigest;
		}

		// Token: 0x060016C8 RID: 5832 RVA: 0x000827CC File Offset: 0x000817CC
		public virtual IDigest ReadDigest()
		{
			return this.inDigest;
		}

		// Token: 0x060016C9 RID: 5833 RVA: 0x000827E0 File Offset: 0x000817E0
		public virtual IDigest WriteDigest()
		{
			return this.outDigest;
		}

		// Token: 0x060016CA RID: 5834 RVA: 0x000827F4 File Offset: 0x000817F4
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this.stream.Read(buffer, offset, count);
			if (this.inDigest != null && num > 0)
			{
				this.inDigest.BlockUpdate(buffer, offset, num);
			}
			return num;
		}

		// Token: 0x060016CB RID: 5835 RVA: 0x0008282C File Offset: 0x0008182C
		public override int ReadByte()
		{
			int num = this.stream.ReadByte();
			if (this.inDigest != null && num >= 0)
			{
				this.inDigest.Update((byte)num);
			}
			return num;
		}

		// Token: 0x060016CC RID: 5836 RVA: 0x00082860 File Offset: 0x00081860
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.outDigest != null && count > 0)
			{
				this.outDigest.BlockUpdate(buffer, offset, count);
			}
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x060016CD RID: 5837 RVA: 0x00082898 File Offset: 0x00081898
		public override void WriteByte(byte b)
		{
			if (this.outDigest != null)
			{
				this.outDigest.Update(b);
			}
			this.stream.WriteByte(b);
		}

		// Token: 0x17000418 RID: 1048
		// (get) Token: 0x060016CE RID: 5838 RVA: 0x000828C8 File Offset: 0x000818C8
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x17000419 RID: 1049
		// (get) Token: 0x060016CF RID: 5839 RVA: 0x000828E0 File Offset: 0x000818E0
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x1700041A RID: 1050
		// (get) Token: 0x060016D0 RID: 5840 RVA: 0x000828F8 File Offset: 0x000818F8
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x060016D1 RID: 5841 RVA: 0x00082910 File Offset: 0x00081910
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x060016D2 RID: 5842 RVA: 0x00082928 File Offset: 0x00081928
		// (set) Token: 0x060016D3 RID: 5843 RVA: 0x00082940 File Offset: 0x00081940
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

		// Token: 0x060016D4 RID: 5844 RVA: 0x0008295C File Offset: 0x0008195C
		public override void Close()
		{
			Platform.Dispose(this.stream);
			base.Close();
		}

		// Token: 0x060016D5 RID: 5845 RVA: 0x0008297C File Offset: 0x0008197C
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x060016D6 RID: 5846 RVA: 0x00082994 File Offset: 0x00081994
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x060016D7 RID: 5847 RVA: 0x000829B0 File Offset: 0x000819B0
		public override void SetLength(long length)
		{
			this.stream.SetLength(length);
		}

		// Token: 0x04000E62 RID: 3682
		protected readonly Stream stream;

		// Token: 0x04000E63 RID: 3683
		protected readonly IDigest inDigest;

		// Token: 0x04000E64 RID: 3684
		protected readonly IDigest outDigest;
	}
}
