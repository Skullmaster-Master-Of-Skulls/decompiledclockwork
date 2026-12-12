using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cms
{
	// Token: 0x02000053 RID: 83
	public class OtherKeyAttribute : Asn1Encodable
	{
		// Token: 0x0600022B RID: 555 RVA: 0x0000959C File Offset: 0x0000859C
		public static OtherKeyAttribute GetInstance(object obj)
		{
			if (obj == null || obj is OtherKeyAttribute)
			{
				return (OtherKeyAttribute)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new OtherKeyAttribute((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600022C RID: 556 RVA: 0x000095EC File Offset: 0x000085EC
		public OtherKeyAttribute(Asn1Sequence seq)
		{
			this.keyAttrId = (DerObjectIdentifier)seq[0];
			this.keyAttr = seq[1];
		}

		// Token: 0x0600022D RID: 557 RVA: 0x00009620 File Offset: 0x00008620
		public OtherKeyAttribute(DerObjectIdentifier keyAttrId, Asn1Encodable keyAttr)
		{
			this.keyAttrId = keyAttrId;
			this.keyAttr = keyAttr;
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600022E RID: 558 RVA: 0x00009644 File Offset: 0x00008644
		public DerObjectIdentifier KeyAttrId
		{
			get
			{
				return this.keyAttrId;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600022F RID: 559 RVA: 0x00009658 File Offset: 0x00008658
		public Asn1Encodable KeyAttr
		{
			get
			{
				return this.keyAttr;
			}
		}

		// Token: 0x06000230 RID: 560 RVA: 0x0000966C File Offset: 0x0000866C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.keyAttrId, this.keyAttr });
		}

		// Token: 0x0400014D RID: 333
		private DerObjectIdentifier keyAttrId;

		// Token: 0x0400014E RID: 334
		private Asn1Encodable keyAttr;
	}
}
