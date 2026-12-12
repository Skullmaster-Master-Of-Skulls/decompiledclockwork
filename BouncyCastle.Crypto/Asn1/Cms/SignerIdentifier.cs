using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x0200005E RID: 94
	public class SignerIdentifier : Asn1Encodable, IAsn1Choice
	{
		// Token: 0x06000289 RID: 649 RVA: 0x0000A9F8 File Offset: 0x000099F8
		public SignerIdentifier(IssuerAndSerialNumber id)
		{
			this.id = id;
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000AA14 File Offset: 0x00009A14
		public SignerIdentifier(Asn1OctetString id)
		{
			this.id = new DerTaggedObject(false, 0, id);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000AA38 File Offset: 0x00009A38
		public SignerIdentifier(Asn1Object id)
		{
			this.id = id;
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000AA54 File Offset: 0x00009A54
		public static SignerIdentifier GetInstance(object o)
		{
			if (o == null || o is SignerIdentifier)
			{
				return (SignerIdentifier)o;
			}
			if (o is IssuerAndSerialNumber)
			{
				return new SignerIdentifier((IssuerAndSerialNumber)o);
			}
			if (o is Asn1OctetString)
			{
				return new SignerIdentifier((Asn1OctetString)o);
			}
			if (o is Asn1Object)
			{
				return new SignerIdentifier((Asn1Object)o);
			}
			throw new ArgumentException("Illegal object in SignerIdentifier: " + Platform.GetTypeName(o));
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x0600028D RID: 653 RVA: 0x0000AAC4 File Offset: 0x00009AC4
		public bool IsTagged
		{
			get
			{
				return this.id is Asn1TaggedObject;
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x0600028E RID: 654 RVA: 0x0000AAE0 File Offset: 0x00009AE0
		public Asn1Encodable ID
		{
			get
			{
				if (this.id is Asn1TaggedObject)
				{
					return Asn1OctetString.GetInstance((Asn1TaggedObject)this.id, false);
				}
				return this.id;
			}
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000AB14 File Offset: 0x00009B14
		public override Asn1Object ToAsn1Object()
		{
			return this.id.ToAsn1Object();
		}

		// Token: 0x04000171 RID: 369
		private Asn1Encodable id;
	}
}
