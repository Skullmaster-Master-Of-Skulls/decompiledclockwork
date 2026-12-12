using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000043 RID: 67
	public class EncryptedContentInfo : Asn1Encodable
	{
		// Token: 0x060001AC RID: 428 RVA: 0x00007C70 File Offset: 0x00006C70
		public EncryptedContentInfo(DerObjectIdentifier contentType, AlgorithmIdentifier contentEncryptionAlgorithm, Asn1OctetString encryptedContent)
		{
			this.contentType = contentType;
			this.contentEncryptionAlgorithm = contentEncryptionAlgorithm;
			this.encryptedContent = encryptedContent;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00007C98 File Offset: 0x00006C98
		public EncryptedContentInfo(Asn1Sequence seq)
		{
			this.contentType = (DerObjectIdentifier)seq[0];
			this.contentEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(seq[1]);
			if (seq.Count > 2)
			{
				this.encryptedContent = Asn1OctetString.GetInstance((Asn1TaggedObject)seq[2], false);
			}
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00007CF0 File Offset: 0x00006CF0
		public static EncryptedContentInfo GetInstance(object obj)
		{
			if (obj == null || obj is EncryptedContentInfo)
			{
				return (EncryptedContentInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new EncryptedContentInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid EncryptedContentInfo: " + Platform.GetTypeName(obj));
		}

		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060001AF RID: 431 RVA: 0x00007D38 File Offset: 0x00006D38
		public DerObjectIdentifier ContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001B0 RID: 432 RVA: 0x00007D4C File Offset: 0x00006D4C
		public AlgorithmIdentifier ContentEncryptionAlgorithm
		{
			get
			{
				return this.contentEncryptionAlgorithm;
			}
		}

		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001B1 RID: 433 RVA: 0x00007D60 File Offset: 0x00006D60
		public Asn1OctetString EncryptedContent
		{
			get
			{
				return this.encryptedContent;
			}
		}

		// Token: 0x060001B2 RID: 434 RVA: 0x00007D74 File Offset: 0x00006D74
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.contentType, this.contentEncryptionAlgorithm });
			if (this.encryptedContent != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new BerTaggedObject(false, 0, this.encryptedContent)
				});
			}
			return new BerSequence(asn1EncodableVector);
		}

		// Token: 0x0400011D RID: 285
		private DerObjectIdentifier contentType;

		// Token: 0x0400011E RID: 286
		private AlgorithmIdentifier contentEncryptionAlgorithm;

		// Token: 0x0400011F RID: 287
		private Asn1OctetString encryptedContent;
	}
}
