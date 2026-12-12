using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000058 RID: 88
	public class RecipientIdentifier : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000250 RID: 592 RVA: 0x00009BB8 File Offset: 0x00008BB8
		public RecipientIdentifier(IssuerAndSerialNumber id)
		{
			this.id = id;
		}

		// Token: 0x06000251 RID: 593 RVA: 0x00009BD4 File Offset: 0x00008BD4
		public RecipientIdentifier(Asn1OctetString id)
		{
			this.id = new DerTaggedObject(false, 0, id);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x00009BF8 File Offset: 0x00008BF8
		public RecipientIdentifier(Asn1Object id)
		{
			this.id = id;
		}

		// Token: 0x06000253 RID: 595 RVA: 0x00009C14 File Offset: 0x00008C14
		public static RecipientIdentifier GetInstance(object o)
		{
			if (o == null || o is RecipientIdentifier)
			{
				return (RecipientIdentifier)o;
			}
			if (o is IssuerAndSerialNumber)
			{
				return new RecipientIdentifier((IssuerAndSerialNumber)o);
			}
			if (o is Asn1OctetString)
			{
				return new RecipientIdentifier((Asn1OctetString)o);
			}
			if (o is Asn1Object)
			{
				return new RecipientIdentifier((Asn1Object)o);
			}
			throw new ArgumentException("Illegal object in RecipientIdentifier: " + Platform.GetTypeName(o));
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x06000254 RID: 596 RVA: 0x00009C84 File Offset: 0x00008C84
		public bool IsTagged
		{
			get
			{
				return this.id is Asn1TaggedObject;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x06000255 RID: 597 RVA: 0x00009CA0 File Offset: 0x00008CA0
		public Asn1Encodable ID
		{
			get
			{
				if (this.id is Asn1TaggedObject)
				{
					return Asn1OctetString.GetInstance((Asn1TaggedObject)this.id, false);
				}
				return IssuerAndSerialNumber.GetInstance(this.id);
			}
		}

		// Token: 0x06000256 RID: 598 RVA: 0x00009CD8 File Offset: 0x00008CD8
		public override Asn1Object ToAsn1Object()
		{
			return this.id.ToAsn1Object();
		}

		// Token: 0x04000159 RID: 345
		private Asn1Encodable id;
	}
}
