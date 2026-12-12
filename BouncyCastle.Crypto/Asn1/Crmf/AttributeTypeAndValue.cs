using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000065 RID: 101
	public class AttributeTypeAndValue : Asn1Encodable
	{
		// Token: 0x060002BE RID: 702 RVA: 0x0000B5B0 File Offset: 0x0000A5B0
		private AttributeTypeAndValue(Asn1Sequence seq)
		{
			this.type = (DerObjectIdentifier)seq[0];
			this.value = seq[1];
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000B5E4 File Offset: 0x0000A5E4
		public static AttributeTypeAndValue GetInstance(object obj)
		{
			if (obj is AttributeTypeAndValue)
			{
				return (AttributeTypeAndValue)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new AttributeTypeAndValue((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000B630 File Offset: 0x0000A630
		public AttributeTypeAndValue(string oid, Asn1Encodable value)
			: this(new DerObjectIdentifier(oid), value)
		{
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000B64C File Offset: 0x0000A64C
		public AttributeTypeAndValue(DerObjectIdentifier type, Asn1Encodable value)
		{
			this.type = type;
			this.value = value;
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x060002C2 RID: 706 RVA: 0x0000B670 File Offset: 0x0000A670
		public virtual DerObjectIdentifier Type
		{
			get
			{
				return this.type;
			}
		}

		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002C3 RID: 707 RVA: 0x0000B684 File Offset: 0x0000A684
		public virtual Asn1Encodable Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000B698 File Offset: 0x0000A698
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.type, this.value });
		}

		// Token: 0x04000188 RID: 392
		private readonly DerObjectIdentifier type;

		// Token: 0x04000189 RID: 393
		private readonly Asn1Encodable value;
	}
}
