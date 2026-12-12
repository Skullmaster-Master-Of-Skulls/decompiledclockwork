using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200004D RID: 77
	public class KeyAgreeRecipientInfo : Asn1Encodable
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x00008B08 File Offset: 0x00007B08
		public KeyAgreeRecipientInfo(OriginatorIdentifierOrKey originator, Asn1OctetString ukm, AlgorithmIdentifier keyEncryptionAlgorithm, Asn1Sequence recipientEncryptedKeys)
		{
			this.version = new DerInteger(3);
			this.originator = originator;
			this.ukm = ukm;
			this.keyEncryptionAlgorithm = keyEncryptionAlgorithm;
			this.recipientEncryptedKeys = recipientEncryptedKeys;
		}

		// Token: 0x060001F6 RID: 502 RVA: 0x00008B44 File Offset: 0x00007B44
		public KeyAgreeRecipientInfo(Asn1Sequence seq)
		{
			int num = 0;
			this.version = (DerInteger)seq[num++];
			this.originator = OriginatorIdentifierOrKey.GetInstance((Asn1TaggedObject)seq[num++], true);
			if (seq[num] is Asn1TaggedObject)
			{
				this.ukm = Asn1OctetString.GetInstance((Asn1TaggedObject)seq[num++], true);
			}
			this.keyEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(seq[num++]);
			this.recipientEncryptedKeys = (Asn1Sequence)seq[num++];
		}

		// Token: 0x060001F7 RID: 503 RVA: 0x00008BE4 File Offset: 0x00007BE4
		public static KeyAgreeRecipientInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return KeyAgreeRecipientInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x060001F8 RID: 504 RVA: 0x00008C00 File Offset: 0x00007C00
		public static KeyAgreeRecipientInfo GetInstance(object obj)
		{
			if (obj == null || obj is KeyAgreeRecipientInfo)
			{
				return (KeyAgreeRecipientInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new KeyAgreeRecipientInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Illegal object in KeyAgreeRecipientInfo: " + Platform.GetTypeName(obj));
		}

		// Token: 0x17000081 RID: 129
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x00008C48 File Offset: 0x00007C48
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000082 RID: 130
		// (get) Token: 0x060001FA RID: 506 RVA: 0x00008C5C File Offset: 0x00007C5C
		public OriginatorIdentifierOrKey Originator
		{
			get
			{
				return this.originator;
			}
		}

		// Token: 0x17000083 RID: 131
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00008C70 File Offset: 0x00007C70
		public Asn1OctetString UserKeyingMaterial
		{
			get
			{
				return this.ukm;
			}
		}

		// Token: 0x17000084 RID: 132
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00008C84 File Offset: 0x00007C84
		public AlgorithmIdentifier KeyEncryptionAlgorithm
		{
			get
			{
				return this.keyEncryptionAlgorithm;
			}
		}

		// Token: 0x17000085 RID: 133
		// (get) Token: 0x060001FD RID: 509 RVA: 0x00008C98 File Offset: 0x00007C98
		public Asn1Sequence RecipientEncryptedKeys
		{
			get
			{
				return this.recipientEncryptedKeys;
			}
		}

		// Token: 0x060001FE RID: 510 RVA: 0x00008CAC File Offset: 0x00007CAC
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[]
			{
				this.version,
				new DerTaggedObject(true, 0, this.originator)
			});
			if (this.ukm != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(true, 1, this.ukm)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.keyEncryptionAlgorithm, this.recipientEncryptedKeys });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x0400013B RID: 315
		private DerInteger version;

		// Token: 0x0400013C RID: 316
		private OriginatorIdentifierOrKey originator;

		// Token: 0x0400013D RID: 317
		private Asn1OctetString ukm;

		// Token: 0x0400013E RID: 318
		private AlgorithmIdentifier keyEncryptionAlgorithm;

		// Token: 0x0400013F RID: 319
		private Asn1Sequence recipientEncryptedKeys;
	}
}
