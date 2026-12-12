using System;
using System.IO;
using Org.BouncyCastle.Crypto;
using Org.BouncyCastle.Crypto.IO;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200058E RID: 1422
	public abstract class PgpEncryptedData
	{
		// Token: 0x06002C63 RID: 11363 RVA: 0x000EA474 File Offset: 0x000E9474
		internal PgpEncryptedData(InputStreamPacket encData)
		{
			this.encData = encData;
		}

		// Token: 0x06002C64 RID: 11364 RVA: 0x000EA490 File Offset: 0x000E9490
		public virtual Stream GetInputStream()
		{
			return this.encData.GetInputStream();
		}

		// Token: 0x06002C65 RID: 11365 RVA: 0x000EA4A8 File Offset: 0x000E94A8
		public bool IsIntegrityProtected()
		{
			return this.encData is SymmetricEncIntegrityPacket;
		}

		// Token: 0x06002C66 RID: 11366 RVA: 0x000EA4C4 File Offset: 0x000E94C4
		public bool Verify()
		{
			if (!this.IsIntegrityProtected())
			{
				throw new PgpException("data not integrity protected.");
			}
			DigestStream digestStream = (DigestStream)this.encStream;
			while (this.encStream.ReadByte() >= 0)
			{
			}
			byte[] lookAhead = this.truncStream.GetLookAhead();
			IDigest digest = digestStream.ReadDigest();
			digest.BlockUpdate(lookAhead, 0, 2);
			byte[] array = DigestUtilities.DoFinal(digest);
			byte[] array2 = new byte[array.Length];
			Array.Copy(lookAhead, 2, array2, 0, array2.Length);
			return Arrays.ConstantTimeAreEqual(array, array2);
		}

		// Token: 0x04001654 RID: 5716
		internal InputStreamPacket encData;

		// Token: 0x04001655 RID: 5717
		internal Stream encStream;

		// Token: 0x04001656 RID: 5718
		internal PgpEncryptedData.TruncatedStream truncStream;

		// Token: 0x0200058F RID: 1423
		internal class TruncatedStream : BaseInputStream
		{
			// Token: 0x06002C67 RID: 11367 RVA: 0x000EA544 File Offset: 0x000E9544
			internal TruncatedStream(Stream inStr)
			{
				int num = Streams.ReadFully(inStr, this.lookAhead, 0, this.lookAhead.Length);
				if (num < 22)
				{
					throw new EndOfStreamException();
				}
				this.inStr = inStr;
				this.bufStart = 0;
				this.bufEnd = num - 22;
			}

			// Token: 0x06002C68 RID: 11368 RVA: 0x000EA5A0 File Offset: 0x000E95A0
			private int FillBuffer()
			{
				if (this.bufEnd < 490)
				{
					return 0;
				}
				Array.Copy(this.lookAhead, 490, this.lookAhead, 0, 22);
				this.bufEnd = Streams.ReadFully(this.inStr, this.lookAhead, 22, 490);
				this.bufStart = 0;
				return this.bufEnd;
			}

			// Token: 0x06002C69 RID: 11369 RVA: 0x000EA600 File Offset: 0x000E9600
			public override int ReadByte()
			{
				if (this.bufStart < this.bufEnd)
				{
					return (int)this.lookAhead[this.bufStart++];
				}
				if (this.FillBuffer() < 1)
				{
					return -1;
				}
				return (int)this.lookAhead[this.bufStart++];
			}

			// Token: 0x06002C6A RID: 11370 RVA: 0x000EA658 File Offset: 0x000E9658
			public override int Read(byte[] buf, int off, int len)
			{
				int num = this.bufEnd - this.bufStart;
				int num2 = off;
				while (len > num)
				{
					Array.Copy(this.lookAhead, this.bufStart, buf, num2, num);
					this.bufStart += num;
					num2 += num;
					len -= num;
					if ((num = this.FillBuffer()) < 1)
					{
						return num2 - off;
					}
				}
				Array.Copy(this.lookAhead, this.bufStart, buf, num2, len);
				this.bufStart += len;
				return num2 + len - off;
			}

			// Token: 0x06002C6B RID: 11371 RVA: 0x000EA6DC File Offset: 0x000E96DC
			internal byte[] GetLookAhead()
			{
				byte[] array = new byte[22];
				Array.Copy(this.lookAhead, this.bufStart, array, 0, 22);
				return array;
			}

			// Token: 0x04001657 RID: 5719
			private const int LookAheadSize = 22;

			// Token: 0x04001658 RID: 5720
			private const int LookAheadBufSize = 512;

			// Token: 0x04001659 RID: 5721
			private const int LookAheadBufLimit = 490;

			// Token: 0x0400165A RID: 5722
			private readonly Stream inStr;

			// Token: 0x0400165B RID: 5723
			private readonly byte[] lookAhead = new byte[512];

			// Token: 0x0400165C RID: 5724
			private int bufStart;

			// Token: 0x0400165D RID: 5725
			private int bufEnd;
		}
	}
}
