using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000DC RID: 220
	public class AttributePkcs : Asn1Encodable
	{
		// Token: 0x060005B7 RID: 1463 RVA: 0x00016F50 File Offset: 0x00015F50
		public static AttributePkcs GetInstance(object obj)
		{
			AttributePkcs attributePkcs = obj as AttributePkcs;
			if (obj == null || attributePkcs != null)
			{
				return attributePkcs;
			}
			Asn1Sequence asn1Sequence = obj as Asn1Sequence;
			if (asn1Sequence != null)
			{
				return new AttributePkcs(asn1Sequence);
			}
			throw new ArgumentException("Unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060005B8 RID: 1464 RVA: 0x00016F98 File Offset: 0x00015F98
		private AttributePkcs(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Wrong number of elements in sequence", "seq");
			}
			this.attrType = DerObjectIdentifier.GetInstance(seq[0]);
			this.attrValues = Asn1Set.GetInstance(seq[1]);
		}

		// Token: 0x060005B9 RID: 1465 RVA: 0x00016FE8 File Offset: 0x00015FE8
		public AttributePkcs(DerObjectIdentifier attrType, Asn1Set attrValues)
		{
			this.attrType = attrType;
			this.attrValues = attrValues;
		}

		// Token: 0x17000183 RID: 387
		// (get) Token: 0x060005BA RID: 1466 RVA: 0x0001700C File Offset: 0x0001600C
		public DerObjectIdentifier AttrType
		{
			get
			{
				return this.attrType;
			}
		}

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x060005BB RID: 1467 RVA: 0x00017020 File Offset: 0x00016020
		public Asn1Set AttrValues
		{
			get
			{
				return this.attrValues;
			}
		}

		// Token: 0x060005BC RID: 1468 RVA: 0x00017034 File Offset: 0x00016034
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.attrType, this.attrValues });
		}

		// Token: 0x040003A9 RID: 937
		private readonly DerObjectIdentifier attrType;

		// Token: 0x040003AA RID: 938
		private readonly Asn1Set attrValues;
	}
}
