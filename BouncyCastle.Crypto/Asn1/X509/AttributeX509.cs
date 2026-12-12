using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x0200011E RID: 286
	public class AttributeX509 : Asn1Encodable
	{
		// Token: 0x06000709 RID: 1801 RVA: 0x0001C4FC File Offset: 0x0001B4FC
		public static AttributeX509 GetInstance(object obj)
		{
			if (obj == null || obj is AttributeX509)
			{
				return (AttributeX509)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AttributeX509((Asn1Sequence)obj);
			}
			throw new ArgumentException("unknown object in factory: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0001C54C File Offset: 0x0001B54C
		private AttributeX509(Asn1Sequence seq)
		{
			if (seq.Count != 2)
			{
				throw new ArgumentException("Bad sequence size: " + seq.Count);
			}
			this.attrType = DerObjectIdentifier.GetInstance(seq[0]);
			this.attrValues = Asn1Set.GetInstance(seq[1]);
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0001C5A8 File Offset: 0x0001B5A8
		public AttributeX509(DerObjectIdentifier attrType, Asn1Set attrValues)
		{
			this.attrType = attrType;
			this.attrValues = attrValues;
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x0600070C RID: 1804 RVA: 0x0001C5CC File Offset: 0x0001B5CC
		public DerObjectIdentifier AttrType
		{
			get
			{
				return this.attrType;
			}
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001C5E0 File Offset: 0x0001B5E0
		public Asn1Encodable[] GetAttributeValues()
		{
			return this.attrValues.ToArray();
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x0600070E RID: 1806 RVA: 0x0001C5F8 File Offset: 0x0001B5F8
		public Asn1Set AttrValues
		{
			get
			{
				return this.attrValues;
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0001C60C File Offset: 0x0001B60C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.attrType, this.attrValues });
		}

		// Token: 0x0400050E RID: 1294
		private readonly DerObjectIdentifier attrType;

		// Token: 0x0400050F RID: 1295
		private readonly Asn1Set attrValues;
	}
}
