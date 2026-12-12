using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.IO
{
	// Token: 0x0200035C RID: 860
	public class SignerStream : Stream
	{
		// Token: 0x060016E9 RID: 5865 RVA: 0x00082BF4 File Offset: 0x00081BF4
		public SignerStream(Stream stream, ISigner readSigner, ISigner writeSigner)
		{
			this.stream = stream;
			this.inSigner = readSigner;
			this.outSigner = writeSigner;
		}

		// Token: 0x060016EA RID: 5866 RVA: 0x00082C1C File Offset: 0x00081C1C
		public virtual ISigner ReadSigner()
		{
			return this.inSigner;
		}

		// Token: 0x060016EB RID: 5867 RVA: 0x00082C30 File Offset: 0x00081C30
		public virtual ISigner WriteSigner()
		{
			return this.outSigner;
		}

		// Token: 0x060016EC RID: 5868 RVA: 0x00082C44 File Offset: 0x00081C44
		public override int Read(byte[] buffer, int offset, int count)
		{
			int num = this.stream.Read(buffer, offset, count);
			if (this.inSigner != null && num > 0)
			{
				this.inSigner.BlockUpdate(buffer, offset, num);
			}
			return num;
		}

		// Token: 0x060016ED RID: 5869 RVA: 0x00082C7C File Offset: 0x00081C7C
		public override int ReadByte()
		{
			int num = this.stream.ReadByte();
			if (this.inSigner != null && num >= 0)
			{
				this.inSigner.Update((byte)num);
			}
			return num;
		}

		// Token: 0x060016EE RID: 5870 RVA: 0x00082CB0 File Offset: 0x00081CB0
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (this.outSigner != null && count > 0)
			{
				this.outSigner.BlockUpdate(buffer, offset, count);
			}
			this.stream.Write(buffer, offset, count);
		}

		// Token: 0x060016EF RID: 5871 RVA: 0x00082CE8 File Offset: 0x00081CE8
		public override void WriteByte(byte b)
		{
			if (this.outSigner != null)
			{
				this.outSigner.Update(b);
			}
			this.stream.WriteByte(b);
		}

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x060016F0 RID: 5872 RVA: 0x00082D18 File Offset: 0x00081D18
		public override bool CanRead
		{
			get
			{
				return this.stream.CanRead;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x060016F1 RID: 5873 RVA: 0x00082D30 File Offset: 0x00081D30
		public override bool CanWrite
		{
			get
			{
				return this.stream.CanWrite;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x060016F2 RID: 5874 RVA: 0x00082D48 File Offset: 0x00081D48
		public override bool CanSeek
		{
			get
			{
				return this.stream.CanSeek;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x060016F3 RID: 5875 RVA: 0x00082D60 File Offset: 0x00081D60
		public override long Length
		{
			get
			{
				return this.stream.Length;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x060016F4 RID: 5876 RVA: 0x00082D78 File Offset: 0x00081D78
		// (set) Token: 0x060016F5 RID: 5877 RVA: 0x00082D90 File Offset: 0x00081D90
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

		// Token: 0x060016F6 RID: 5878 RVA: 0x00082DAC File Offset: 0x00081DAC
		public override void Close()
		{
			Platform.Dispose(this.stream);
			base.Close();
		}

		// Token: 0x060016F7 RID: 5879 RVA: 0x00082DCC File Offset: 0x00081DCC
		public override void Flush()
		{
			this.stream.Flush();
		}

		// Token: 0x060016F8 RID: 5880 RVA: 0x00082DE4 File Offset: 0x00081DE4
		public override long Seek(long offset, SeekOrigin origin)
		{
			return this.stream.Seek(offset, origin);
		}

		// Token: 0x060016F9 RID: 5881 RVA: 0x00082E00 File Offset: 0x00081E00
		public override void SetLength(long length)
		{
			this.stream.SetLength(length);
		}

		// Token: 0x04000E68 RID: 3688
		protected readonly Stream stream;

		// Token: 0x04000E69 RID: 3689
		protected readonly ISigner inSigner;

		// Token: 0x04000E6A RID: 3690
		protected readonly ISigner outSigner;
	}
}
