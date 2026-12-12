using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000057 RID: 87
	public class RecipientEncryptedKey : Asn1Encodable
	{
		// Token: 0x06000249 RID: 585 RVA: 0x00009A9C File Offset: 0x00008A9C
		private RecipientEncryptedKey(Asn1Sequence seq)
		{
			this.identifier = KeyAgreeRecipientIdentifier.GetInstance(seq[0]);
			this.encryptedKey = (Asn1OctetString)seq[1];
		}

		// Token: 0x0600024A RID: 586 RVA: 0x00009AD4 File Offset: 0x00008AD4
		public static RecipientEncryptedKey GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return RecipientEncryptedKey.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x0600024B RID: 587 RVA: 0x00009AF0 File Offset: 0x00008AF0
		public static RecipientEncryptedKey GetInstance(object obj)
		{
			if (obj == null || obj is RecipientEncryptedKey)
			{
				return (RecipientEncryptedKey)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RecipientEncryptedKey((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid RecipientEncryptedKey: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600024C RID: 588 RVA: 0x00009B40 File Offset: 0x00008B40
		public RecipientEncryptedKey(KeyAgreeRecipientIdentifier id, Asn1OctetString encryptedKey)
		{
			this.identifier = id;
			this.encryptedKey = encryptedKey;
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x0600024D RID: 589 RVA: 0x00009B64 File Offset: 0x00008B64
		public KeyAgreeRecipientIdentifier Identifier
		{
			get
			{
				return this.identifier;
			}
		}

		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x0600024E RID: 590 RVA: 0x00009B78 File Offset: 0x00008B78
		public Asn1OctetString EncryptedKey
		{
			get
			{
				return this.encryptedKey;
			}
		}

		// Token: 0x0600024F RID: 591 RVA: 0x00009B8C File Offset: 0x00008B8C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.identifier, this.encryptedKey });
		}

		// Token: 0x04000157 RID: 343
		private readonly KeyAgreeRecipientIdentifier identifier;

		// Token: 0x04000158 RID: 344
		private readonly Asn1OctetString encryptedKey;
	}
}
