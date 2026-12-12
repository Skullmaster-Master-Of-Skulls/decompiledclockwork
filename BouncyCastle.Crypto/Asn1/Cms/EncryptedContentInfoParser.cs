using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000044 RID: 68
	public class EncryptedContentInfoParser
	{
		// Token: 0x060001B3 RID: 435 RVA: 0x00007DD0 File Offset: 0x00006DD0
		public EncryptedContentInfoParser(Asn1SequenceParser seq)
		{
			this._contentType = (DerObjectIdentifier)seq.ReadObject();
			this._contentEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(seq.ReadObject().ToAsn1Object());
			this._encryptedContent = (Asn1TaggedObjectParser)seq.ReadObject();
		}

		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001B4 RID: 436 RVA: 0x00007E1C File Offset: 0x00006E1C
		public DerObjectIdentifier ContentType
		{
			get
			{
				return this._contentType;
			}
		}

		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001B5 RID: 437 RVA: 0x00007E30 File Offset: 0x00006E30
		public AlgorithmIdentifier ContentEncryptionAlgorithm
		{
			get
			{
				return this._contentEncryptionAlgorithm;
			}
		}

		// Token: 0x060001B6 RID: 438 RVA: 0x00007E44 File Offset: 0x00006E44
		public IAsn1Convertible GetEncryptedContent(int tag)
		{
			return this._encryptedContent.GetObjectParser(tag, false);
		}

		// Token: 0x04000120 RID: 288
		private DerObjectIdentifier _contentType;

		// Token: 0x04000121 RID: 289
		private AlgorithmIdentifier _contentEncryptionAlgorithm;

		// Token: 0x04000122 RID: 290
		private Asn1TaggedObjectParser _encryptedContent;
	}
}
