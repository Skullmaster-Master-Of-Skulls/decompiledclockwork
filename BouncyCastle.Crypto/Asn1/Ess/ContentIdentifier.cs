using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Ess
{
	// Token: 0x0200009F RID: 159
	public class ContentIdentifier : Asn1Encodable
	{
		// Token: 0x06000442 RID: 1090 RVA: 0x00011254 File Offset: 0x00010254
		public static ContentIdentifier GetInstance(object o)
		{
			if (o == null || o is ContentIdentifier)
			{
				return (ContentIdentifier)o;
			}
			if (o is Asn1OctetString)
			{
				return new ContentIdentifier((Asn1OctetString)o);
			}
			throw new ArgumentException("unknown object in 'ContentIdentifier' factory : " + Platform.GetTypeName(o) + ".");
		}

		// Token: 0x06000443 RID: 1091 RVA: 0x000112A4 File Offset: 0x000102A4
		public ContentIdentifier(Asn1OctetString value)
		{
			this.value = value;
		}

		// Token: 0x06000444 RID: 1092 RVA: 0x000112C0 File Offset: 0x000102C0
		public ContentIdentifier(byte[] value)
			: this(new DerOctetString(value))
		{
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x000112DC File Offset: 0x000102DC
		public Asn1OctetString Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06000446 RID: 1094 RVA: 0x000112F0 File Offset: 0x000102F0
		public override Asn1Object ToAsn1Object()
		{
			return this.value;
		}

		// Token: 0x04000266 RID: 614
		private Asn1OctetString value;
	}
}
