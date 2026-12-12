using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200004E RID: 78
	public class KeyTransRecipientInfo : Asn1Encodable
	{
		// Token: 0x060001FF RID: 511 RVA: 0x00008D2C File Offset: 0x00007D2C
		public KeyTransRecipientInfo(RecipientIdentifier rid, AlgorithmIdentifier keyEncryptionAlgorithm, Asn1OctetString encryptedKey)
		{
			if (rid.ToAsn1Object() is Asn1TaggedObject)
			{
				this.version = new DerInteger(2);
			}
			else
			{
				this.version = new DerInteger(0);
			}
			this.rid = rid;
			this.keyEncryptionAlgorithm = keyEncryptionAlgorithm;
			this.encryptedKey = encryptedKey;
		}

		// Token: 0x06000200 RID: 512 RVA: 0x00008D7C File Offset: 0x00007D7C
		public KeyTransRecipientInfo(Asn1Sequence seq)
		{
			this.version = (DerInteger)seq[0];
			this.rid = RecipientIdentifier.GetInstance(seq[1]);
			this.keyEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(seq[2]);
			this.encryptedKey = (Asn1OctetString)seq[3];
		}

		// Token: 0x06000201 RID: 513 RVA: 0x00008DD8 File Offset: 0x00007DD8
		public static KeyTransRecipientInfo GetInstance(object obj)
		{
			if (obj == null || obj is KeyTransRecipientInfo)
			{
				return (KeyTransRecipientInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new KeyTransRecipientInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Illegal object in KeyTransRecipientInfo: " + Platform.GetTypeName(obj));
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000202 RID: 514 RVA: 0x00008E20 File Offset: 0x00007E20
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000203 RID: 515 RVA: 0x00008E34 File Offset: 0x00007E34
		public RecipientIdentifier RecipientIdentifier
		{
			get
			{
				return this.rid;
			}
		}

		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000204 RID: 516 RVA: 0x00008E48 File Offset: 0x00007E48
		public AlgorithmIdentifier KeyEncryptionAlgorithm
		{
			get
			{
				return this.keyEncryptionAlgorithm;
			}
		}

		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000205 RID: 517 RVA: 0x00008E5C File Offset: 0x00007E5C
		public Asn1OctetString EncryptedKey
		{
			get
			{
				return this.encryptedKey;
			}
		}

		// Token: 0x06000206 RID: 518 RVA: 0x00008E70 File Offset: 0x00007E70
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.version, this.rid, this.keyEncryptionAlgorithm, this.encryptedKey });
		}

		// Token: 0x04000140 RID: 320
		private DerInteger version;

		// Token: 0x04000141 RID: 321
		private RecipientIdentifier rid;

		// Token: 0x04000142 RID: 322
		private AlgorithmIdentifier keyEncryptionAlgorithm;

		// Token: 0x04000143 RID: 323
		private Asn1OctetString encryptedKey;
	}
}
