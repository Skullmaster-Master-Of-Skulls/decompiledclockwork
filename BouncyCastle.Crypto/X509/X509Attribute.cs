using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.X509
{
	// Token: 0x02000666 RID: 1638
	public class X509Attribute : Asn1Encodable
	{
		// Token: 0x060033C3 RID: 13251 RVA: 0x0011A350 File Offset: 0x00119350
		internal X509Attribute(Asn1Encodable at)
		{
			this.attr = AttributeX509.GetInstance(at);
		}

		// Token: 0x060033C4 RID: 13252 RVA: 0x0011A370 File Offset: 0x00119370
		public X509Attribute(string oid, Asn1Encodable value)
		{
			this.attr = new AttributeX509(new DerObjectIdentifier(oid), new DerSet(value));
		}

		// Token: 0x060033C5 RID: 13253 RVA: 0x0011A39C File Offset: 0x0011939C
		public X509Attribute(string oid, Asn1EncodableVector value)
		{
			this.attr = new AttributeX509(new DerObjectIdentifier(oid), new DerSet(value));
		}

		// Token: 0x17000877 RID: 2167
		// (get) Token: 0x060033C6 RID: 13254 RVA: 0x0011A3C8 File Offset: 0x001193C8
		public string Oid
		{
			get
			{
				return this.attr.AttrType.Id;
			}
		}

		// Token: 0x060033C7 RID: 13255 RVA: 0x0011A3E8 File Offset: 0x001193E8
		public Asn1Encodable[] GetValues()
		{
			Asn1Set attrValues = this.attr.AttrValues;
			Asn1Encodable[] array = new Asn1Encodable[attrValues.Count];
			for (int num = 0; num != attrValues.Count; num++)
			{
				array[num] = attrValues[num];
			}
			return array;
		}

		// Token: 0x060033C8 RID: 13256 RVA: 0x0011A42C File Offset: 0x0011942C
		public override Asn1Object ToAsn1Object()
		{
			return this.attr.ToAsn1Object();
		}

		// Token: 0x040019F0 RID: 6640
		private readonly AttributeX509 attr;
	}
}
