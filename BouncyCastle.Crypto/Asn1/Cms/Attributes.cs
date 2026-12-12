using System;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000037 RID: 55
	public class Attributes : Asn1Encodable
	{
		// Token: 0x06000150 RID: 336 RVA: 0x000064F8 File Offset: 0x000054F8
		private Attributes(Asn1Set attributes)
		{
			this.attributes = attributes;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00006514 File Offset: 0x00005514
		public Attributes(Asn1EncodableVector v)
		{
			this.attributes = new BerSet(v);
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00006534 File Offset: 0x00005534
		public static Attributes GetInstance(object obj)
		{
			if (obj is Attributes)
			{
				return (Attributes)obj;
			}
			if (obj != null)
			{
				return new Attributes(Asn1Set.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00006560 File Offset: 0x00005560
		public virtual Attribute[] GetAttributes()
		{
			Attribute[] array = new Attribute[this.attributes.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = Attribute.GetInstance(this.attributes[num]);
			}
			return array;
		}

		// Token: 0x06000154 RID: 340 RVA: 0x000065A4 File Offset: 0x000055A4
		public override Asn1Object ToAsn1Object()
		{
			return this.attributes;
		}

		// Token: 0x040000E7 RID: 231
		private readonly Asn1Set attributes;
	}
}
