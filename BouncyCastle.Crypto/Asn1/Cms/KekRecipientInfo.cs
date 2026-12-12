using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200004B RID: 75
	public class KekRecipientInfo : Asn1Encodable
	{
		// Token: 0x060001E5 RID: 485 RVA: 0x00008864 File Offset: 0x00007864
		public KekRecipientInfo(KekIdentifier kekID, AlgorithmIdentifier keyEncryptionAlgorithm, Asn1OctetString encryptedKey)
		{
			this.version = new DerInteger(4);
			this.kekID = kekID;
			this.keyEncryptionAlgorithm = keyEncryptionAlgorithm;
			this.encryptedKey = encryptedKey;
		}

		// Token: 0x060001E6 RID: 486 RVA: 0x00008898 File Offset: 0x00007898
		public KekRecipientInfo(Asn1Sequence seq)
		{
			this.version = (DerInteger)seq[0];
			this.kekID = KekIdentifier.GetInstance(seq[1]);
			this.keyEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(seq[2]);
			this.encryptedKey = (Asn1OctetString)seq[3];
		}

		// Token: 0x060001E7 RID: 487 RVA: 0x000088F4 File Offset: 0x000078F4
		public static KekRecipientInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return KekRecipientInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x00008910 File Offset: 0x00007910
		public static KekRecipientInfo GetInstance(object obj)
		{
			if (obj == null || obj is KekRecipientInfo)
			{
				return (KekRecipientInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new KekRecipientInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid KekRecipientInfo: " + Platform.GetTypeName(obj));
		}

		// Token: 0x1700007B RID: 123
		// (get) Token: 0x060001E9 RID: 489 RVA: 0x00008958 File Offset: 0x00007958
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700007C RID: 124
		// (get) Token: 0x060001EA RID: 490 RVA: 0x0000896C File Offset: 0x0000796C
		public KekIdentifier KekID
		{
			get
			{
				return this.kekID;
			}
		}

		// Token: 0x1700007D RID: 125
		// (get) Token: 0x060001EB RID: 491 RVA: 0x00008980 File Offset: 0x00007980
		public AlgorithmIdentifier KeyEncryptionAlgorithm
		{
			get
			{
				return this.keyEncryptionAlgorithm;
			}
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x060001EC RID: 492 RVA: 0x00008994 File Offset: 0x00007994
		public Asn1OctetString EncryptedKey
		{
			get
			{
				return this.encryptedKey;
			}
		}

		// Token: 0x060001ED RID: 493 RVA: 0x000089A8 File Offset: 0x000079A8
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.version, this.kekID, this.keyEncryptionAlgorithm, this.encryptedKey });
		}

		// Token: 0x04000135 RID: 309
		private DerInteger version;

		// Token: 0x04000136 RID: 310
		private KekIdentifier kekID;

		// Token: 0x04000137 RID: 311
		private AlgorithmIdentifier keyEncryptionAlgorithm;

		// Token: 0x04000138 RID: 312
		private Asn1OctetString encryptedKey;
	}
}
