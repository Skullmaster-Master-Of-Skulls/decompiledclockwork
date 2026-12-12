using System;
using System.IO;
using Org.BouncyCastle.Apache.Bzip2;
using Org.BouncyCastle.Utilities.Zlib;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x02000586 RID: 1414
	public class PgpCompressedData : PgpObject
	{
		// Token: 0x06002C22 RID: 11298 RVA: 0x000E7D08 File Offset: 0x000E6D08
		public PgpCompressedData(BcpgInputStream bcpgInput)
		{
			this.data = (CompressedDataPacket)bcpgInput.ReadPacket();
		}

		// Token: 0x1700076E RID: 1902
		// (get) Token: 0x06002C23 RID: 11299 RVA: 0x000E7D2C File Offset: 0x000E6D2C
		public CompressionAlgorithmTag Algorithm
		{
			get
			{
				return this.data.Algorithm;
			}
		}

		// Token: 0x06002C24 RID: 11300 RVA: 0x000E7D44 File Offset: 0x000E6D44
		public Stream GetInputStream()
		{
			return this.data.GetInputStream();
		}

		// Token: 0x06002C25 RID: 11301 RVA: 0x000E7D5C File Offset: 0x000E6D5C
		public Stream GetDataStream()
		{
			switch (this.Algorithm)
			{
			case CompressionAlgorithmTag.Uncompressed:
				return this.GetInputStream();
			case CompressionAlgorithmTag.Zip:
				return new ZInputStream(this.GetInputStream(), true);
			case CompressionAlgorithmTag.ZLib:
				return new ZInputStream(this.GetInputStream());
			case CompressionAlgorithmTag.BZip2:
				return new CBZip2InputStream(this.GetInputStream());
			default:
				throw new PgpException("can't recognise compression algorithm: " + this.Algorithm);
			}
		}

		// Token: 0x04001622 RID: 5666
		private readonly CompressedDataPacket data;
	}
}
