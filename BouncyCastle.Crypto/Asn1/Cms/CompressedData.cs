using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200003F RID: 63
	public class CompressedData : Asn1Encodable
	{
		// Token: 0x06000196 RID: 406 RVA: 0x00007884 File Offset: 0x00006884
		public CompressedData(AlgorithmIdentifier compressionAlgorithm, ContentInfo encapContentInfo)
		{
			this.version = new DerInteger(0);
			this.compressionAlgorithm = compressionAlgorithm;
			this.encapContentInfo = encapContentInfo;
		}

		// Token: 0x06000197 RID: 407 RVA: 0x000078B4 File Offset: 0x000068B4
		public CompressedData(Asn1Sequence seq)
		{
			this.version = (DerInteger)seq[0];
			this.compressionAlgorithm = AlgorithmIdentifier.GetInstance(seq[1]);
			this.encapContentInfo = ContentInfo.GetInstance(seq[2]);
		}

		// Token: 0x06000198 RID: 408 RVA: 0x00007900 File Offset: 0x00006900
		public static CompressedData GetInstance(Asn1TaggedObject ato, bool explicitly)
		{
			return CompressedData.GetInstance(Asn1Sequence.GetInstance(ato, explicitly));
		}

		// Token: 0x06000199 RID: 409 RVA: 0x0000791C File Offset: 0x0000691C
		public static CompressedData GetInstance(object obj)
		{
			if (obj == null || obj is CompressedData)
			{
				return (CompressedData)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CompressedData((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid CompressedData: " + Platform.GetTypeName(obj));
		}

		// Token: 0x1700005F RID: 95
		// (get) Token: 0x0600019A RID: 410 RVA: 0x00007964 File Offset: 0x00006964
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000060 RID: 96
		// (get) Token: 0x0600019B RID: 411 RVA: 0x00007978 File Offset: 0x00006978
		public AlgorithmIdentifier CompressionAlgorithmIdentifier
		{
			get
			{
				return this.compressionAlgorithm;
			}
		}

		// Token: 0x17000061 RID: 97
		// (get) Token: 0x0600019C RID: 412 RVA: 0x0000798C File Offset: 0x0000698C
		public ContentInfo EncapContentInfo
		{
			get
			{
				return this.encapContentInfo;
			}
		}

		// Token: 0x0600019D RID: 413 RVA: 0x000079A0 File Offset: 0x000069A0
		public override Asn1Object ToAsn1Object()
		{
			return new BerSequence(new Asn1Encodable[] { this.version, this.compressionAlgorithm, this.encapContentInfo });
		}

		// Token: 0x04000113 RID: 275
		private DerInteger version;

		// Token: 0x04000114 RID: 276
		private AlgorithmIdentifier compressionAlgorithm;

		// Token: 0x04000115 RID: 277
		private ContentInfo encapContentInfo;
	}
}
