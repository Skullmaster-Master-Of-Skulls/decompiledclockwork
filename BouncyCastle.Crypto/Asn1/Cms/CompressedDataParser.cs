using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000040 RID: 64
	public class CompressedDataParser
	{
		// Token: 0x0600019E RID: 414 RVA: 0x000079D8 File Offset: 0x000069D8
		public CompressedDataParser(Asn1SequenceParser seq)
		{
			this._version = (DerInteger)seq.ReadObject();
			this._compressionAlgorithm = AlgorithmIdentifier.GetInstance(seq.ReadObject().ToAsn1Object());
			this._encapContentInfo = new ContentInfoParser((Asn1SequenceParser)seq.ReadObject());
		}

		// Token: 0x17000062 RID: 98
		// (get) Token: 0x0600019F RID: 415 RVA: 0x00007A28 File Offset: 0x00006A28
		public DerInteger Version
		{
			get
			{
				return this._version;
			}
		}

		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060001A0 RID: 416 RVA: 0x00007A3C File Offset: 0x00006A3C
		public AlgorithmIdentifier CompressionAlgorithmIdentifier
		{
			get
			{
				return this._compressionAlgorithm;
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x00007A50 File Offset: 0x00006A50
		public ContentInfoParser GetEncapContentInfo()
		{
			return this._encapContentInfo;
		}

		// Token: 0x04000116 RID: 278
		private DerInteger _version;

		// Token: 0x04000117 RID: 279
		private AlgorithmIdentifier _compressionAlgorithm;

		// Token: 0x04000118 RID: 280
		private ContentInfoParser _encapContentInfo;
	}
}
