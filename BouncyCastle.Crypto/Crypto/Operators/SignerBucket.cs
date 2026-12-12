using System;
using System.IO;

namespace Org.BouncyCastle.Crypto.Operators
{
	// Token: 0x02000383 RID: 899
	internal class SignerBucket : Stream
	{
		// Token: 0x06001897 RID: 6295 RVA: 0x0008BC5C File Offset: 0x0008AC5C
		public SignerBucket(ISigner signer)
		{
			this.signer = signer;
		}

		// Token: 0x06001898 RID: 6296 RVA: 0x0008BC78 File Offset: 0x0008AC78
		public override int Read(byte[] buffer, int offset, int count)
		{
			throw new NotImplementedException();
		}

		// Token: 0x06001899 RID: 6297 RVA: 0x0008BC8C File Offset: 0x0008AC8C
		public override int ReadByte()
		{
			throw new NotImplementedException();
		}

		// Token: 0x0600189A RID: 6298 RVA: 0x0008BCA0 File Offset: 0x0008ACA0
		public override void Write(byte[] buffer, int offset, int count)
		{
			if (count > 0)
			{
				this.signer.BlockUpdate(buffer, offset, count);
			}
		}

		// Token: 0x0600189B RID: 6299 RVA: 0x0008BCC0 File Offset: 0x0008ACC0
		public override void WriteByte(byte b)
		{
			this.signer.Update(b);
		}

		// Token: 0x17000449 RID: 1097
		// (get) Token: 0x0600189C RID: 6300 RVA: 0x0008BCDC File Offset: 0x0008ACDC
		public override bool CanRead
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700044A RID: 1098
		// (get) Token: 0x0600189D RID: 6301 RVA: 0x0008BCEC File Offset: 0x0008ACEC
		public override bool CanWrite
		{
			get
			{
				return true;
			}
		}

		// Token: 0x1700044B RID: 1099
		// (get) Token: 0x0600189E RID: 6302 RVA: 0x0008BCFC File Offset: 0x0008ACFC
		public override bool CanSeek
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700044C RID: 1100
		// (get) Token: 0x0600189F RID: 6303 RVA: 0x0008BD0C File Offset: 0x0008AD0C
		public override long Length
		{
			get
			{
				return 0L;
			}
		}

		// Token: 0x1700044D RID: 1101
		// (get) Token: 0x060018A0 RID: 6304 RVA: 0x0008BD1C File Offset: 0x0008AD1C
		// (set) Token: 0x060018A1 RID: 6305 RVA: 0x0008BD30 File Offset: 0x0008AD30
		public override long Position
		{
			get
			{
				throw new NotImplementedException();
			}
			set
			{
				throw new NotImplementedException();
			}
		}

		// Token: 0x060018A2 RID: 6306 RVA: 0x0008BD44 File Offset: 0x0008AD44
		public override void Flush()
		{
		}

		// Token: 0x060018A3 RID: 6307 RVA: 0x0008BD54 File Offset: 0x0008AD54
		public override long Seek(long offset, SeekOrigin origin)
		{
			throw new NotImplementedException();
		}

		// Token: 0x060018A4 RID: 6308 RVA: 0x0008BD68 File Offset: 0x0008AD68
		public override void SetLength(long length)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04000F54 RID: 3924
		protected readonly ISigner signer;
	}
}
