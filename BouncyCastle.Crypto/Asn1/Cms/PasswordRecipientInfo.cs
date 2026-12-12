using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000056 RID: 86
	public class PasswordRecipientInfo : Asn1Encodable
	{
		// Token: 0x0600023F RID: 575 RVA: 0x00009880 File Offset: 0x00008880
		public PasswordRecipientInfo(AlgorithmIdentifier keyEncryptionAlgorithm, Asn1OctetString encryptedKey)
		{
			this.version = new DerInteger(0);
			this.keyEncryptionAlgorithm = keyEncryptionAlgorithm;
			this.encryptedKey = encryptedKey;
		}

		// Token: 0x06000240 RID: 576 RVA: 0x000098B0 File Offset: 0x000088B0
		public PasswordRecipientInfo(AlgorithmIdentifier keyDerivationAlgorithm, AlgorithmIdentifier keyEncryptionAlgorithm, Asn1OctetString encryptedKey)
		{
			this.version = new DerInteger(0);
			this.keyDerivationAlgorithm = keyDerivationAlgorithm;
			this.keyEncryptionAlgorithm = keyEncryptionAlgorithm;
			this.encryptedKey = encryptedKey;
		}

		// Token: 0x06000241 RID: 577 RVA: 0x000098E4 File Offset: 0x000088E4
		public PasswordRecipientInfo(Asn1Sequence seq)
		{
			this.version = (DerInteger)seq[0];
			if (seq[1] is Asn1TaggedObject)
			{
				this.keyDerivationAlgorithm = AlgorithmIdentifier.GetInstance((Asn1TaggedObject)seq[1], false);
				this.keyEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(seq[2]);
				this.encryptedKey = (Asn1OctetString)seq[3];
				return;
			}
			this.keyEncryptionAlgorithm = AlgorithmIdentifier.GetInstance(seq[1]);
			this.encryptedKey = (Asn1OctetString)seq[2];
		}

		// Token: 0x06000242 RID: 578 RVA: 0x00009978 File Offset: 0x00008978
		public static PasswordRecipientInfo GetInstance(Asn1TaggedObject obj, bool explicitly)
		{
			return PasswordRecipientInfo.GetInstance(Asn1Sequence.GetInstance(obj, explicitly));
		}

		// Token: 0x06000243 RID: 579 RVA: 0x00009994 File Offset: 0x00008994
		public static PasswordRecipientInfo GetInstance(object obj)
		{
			if (obj == null || obj is PasswordRecipientInfo)
			{
				return (PasswordRecipientInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PasswordRecipientInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid PasswordRecipientInfo: " + Platform.GetTypeName(obj));
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000244 RID: 580 RVA: 0x000099DC File Offset: 0x000089DC
		public DerInteger Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000245 RID: 581 RVA: 0x000099F0 File Offset: 0x000089F0
		public AlgorithmIdentifier KeyDerivationAlgorithm
		{
			get
			{
				return this.keyDerivationAlgorithm;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000246 RID: 582 RVA: 0x00009A04 File Offset: 0x00008A04
		public AlgorithmIdentifier KeyEncryptionAlgorithm
		{
			get
			{
				return this.keyEncryptionAlgorithm;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x06000247 RID: 583 RVA: 0x00009A18 File Offset: 0x00008A18
		public Asn1OctetString EncryptedKey
		{
			get
			{
				return this.encryptedKey;
			}
		}

		// Token: 0x06000248 RID: 584 RVA: 0x00009A2C File Offset: 0x00008A2C
		public override Asn1Object ToAsn1Object()
		{
			Asn1EncodableVector asn1EncodableVector = new Asn1EncodableVector(new Asn1Encodable[] { this.version });
			if (this.keyDerivationAlgorithm != null)
			{
				asn1EncodableVector.Add(new Asn1Encodable[]
				{
					new DerTaggedObject(false, 0, this.keyDerivationAlgorithm)
				});
			}
			asn1EncodableVector.Add(new Asn1Encodable[] { this.keyEncryptionAlgorithm, this.encryptedKey });
			return new DerSequence(asn1EncodableVector);
		}

		// Token: 0x04000153 RID: 339
		private readonly DerInteger version;

		// Token: 0x04000154 RID: 340
		private readonly AlgorithmIdentifier keyDerivationAlgorithm;

		// Token: 0x04000155 RID: 341
		private readonly AlgorithmIdentifier keyEncryptionAlgorithm;

		// Token: 0x04000156 RID: 342
		private readonly Asn1OctetString encryptedKey;
	}
}
