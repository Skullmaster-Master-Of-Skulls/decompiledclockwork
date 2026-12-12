using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000036 RID: 54
	public class Attribute : Asn1Encodable
	{
		// Token: 0x0600014A RID: 330 RVA: 0x000063F8 File Offset: 0x000053F8
		public static Attribute GetInstance(object obj)
		{
			if (obj == null || obj is Attribute)
			{
				return (Attribute)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Attribute((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600014B RID: 331 RVA: 0x00006448 File Offset: 0x00005448
		public Attribute(Asn1Sequence seq)
		{
			this.attrType = (DerObjectIdentifier)seq[0];
			this.attrValues = (Asn1Set)seq[1];
		}

		// Token: 0x0600014C RID: 332 RVA: 0x00006480 File Offset: 0x00005480
		public Attribute(DerObjectIdentifier attrType, Asn1Set attrValues)
		{
			this.attrType = attrType;
			this.attrValues = attrValues;
		}

		// Token: 0x17000049 RID: 73
		// (get) Token: 0x0600014D RID: 333 RVA: 0x000064A4 File Offset: 0x000054A4
		public DerObjectIdentifier AttrType
		{
			get
			{
				return this.attrType;
			}
		}

		// Token: 0x1700004A RID: 74
		// (get) Token: 0x0600014E RID: 334 RVA: 0x000064B8 File Offset: 0x000054B8
		public Asn1Set AttrValues
		{
			get
			{
				return this.attrValues;
			}
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000064CC File Offset: 0x000054CC
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.attrType, this.attrValues });
		}

		// Token: 0x040000E5 RID: 229
		private DerObjectIdentifier attrType;

		// Token: 0x040000E6 RID: 230
		private Asn1Set attrValues;
	}
}
