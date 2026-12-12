using System;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Smime
{
	// Token: 0x02000122 RID: 290
	public class SmimeEncryptionKeyPreferenceAttribute : AttributeX509
	{
		// Token: 0x0600071D RID: 1821 RVA: 0x0001C8C0 File Offset: 0x0001B8C0
		public SmimeEncryptionKeyPreferenceAttribute(IssuerAndSerialNumber issAndSer)
			: base(SmimeAttributes.EncrypKeyPref, new DerSet(new DerTaggedObject(false, 0, issAndSer)))
		{
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0001C8E8 File Offset: 0x0001B8E8
		public SmimeEncryptionKeyPreferenceAttribute(RecipientKeyIdentifier rKeyID)
			: base(SmimeAttributes.EncrypKeyPref, new DerSet(new DerTaggedObject(false, 1, rKeyID)))
		{
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001C910 File Offset: 0x0001B910
		public SmimeEncryptionKeyPreferenceAttribute(Asn1OctetString sKeyID)
			: base(SmimeAttributes.EncrypKeyPref, new DerSet(new DerTaggedObject(false, 2, sKeyID)))
		{
		}
	}
}
