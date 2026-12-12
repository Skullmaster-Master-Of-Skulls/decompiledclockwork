using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200004C RID: 76
	public class KeyAgreeRecipientIdentifier : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x060001EE RID: 494 RVA: 0x000089E8 File Offset: 0x000079E8
		public static KeyAgreeRecipientIdentifier GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return KeyAgreeRecipientIdentifier.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x060001EF RID: 495 RVA: 0x00008A04 File Offset: 0x00007A04
		public static KeyAgreeRecipientIdentifier GetInstance(object obj)
		{
			if (obj == null || obj is KeyAgreeRecipientIdentifier)
			{
				return (KeyAgreeRecipientIdentifier)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new KeyAgreeRecipientIdentifier(IssuerAndSerialNumber.GetInstance(obj));
			}
			if (obj is Asn1TaggedObject && ((Asn1TaggedObject)obj).TagNo == 0)
			{
				return new KeyAgreeRecipientIdentifier(RecipientKeyIdentifier.GetInstance((Asn1TaggedObject)obj, false));
			}
			throw new ArgumentException("Invalid KeyAgreeRecipientIdentifier: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x00008A78 File Offset: 0x00007A78
		public KeyAgreeRecipientIdentifier(IssuerAndSerialNumber issuerSerial)
		{
			this.issuerSerial = issuerSerial;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x00008A94 File Offset: 0x00007A94
		public KeyAgreeRecipientIdentifier(RecipientKeyIdentifier rKeyID)
		{
			this.rKeyID = rKeyID;
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x060001F2 RID: 498 RVA: 0x00008AB0 File Offset: 0x00007AB0
		public IssuerAndSerialNumber IssuerAndSerialNumber
		{
			get
			{
				return this.issuerSerial;
			}
		}

		// Token: 0x17000080 RID: 128
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x00008AC4 File Offset: 0x00007AC4
		public RecipientKeyIdentifier RKeyID
		{
			get
			{
				return this.rKeyID;
			}
		}

		// Token: 0x060001F4 RID: 500 RVA: 0x00008AD8 File Offset: 0x00007AD8
		public override Asn1Object ToAsn1Object()
		{
			if (this.issuerSerial != null)
			{
				return this.issuerSerial.ToAsn1Object();
			}
			return new DerTaggedObject(false, 0, this.rKeyID);
		}

		// Token: 0x04000139 RID: 313
		private readonly IssuerAndSerialNumber issuerSerial;

		// Token: 0x0400013A RID: 314
		private readonly RecipientKeyIdentifier rKeyID;
	}
}
