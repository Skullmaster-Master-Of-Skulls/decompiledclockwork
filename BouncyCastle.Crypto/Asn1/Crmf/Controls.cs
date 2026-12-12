using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x0200006C RID: 108
	public class Controls : Asn1Encodable
	{
		// Token: 0x060002F9 RID: 761 RVA: 0x0000BFE8 File Offset: 0x0000AFE8
		private Controls(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000C004 File Offset: 0x0000B004
		public static Controls GetInstance(object obj)
		{
			if (obj is Controls)
			{
				return (Controls)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new Controls((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060002FB RID: 763 RVA: 0x0000C050 File Offset: 0x0000B050
		public Controls(params AttributeTypeAndValue[] atvs)
		{
			this.content = new DerSequence(atvs);
		}

		// Token: 0x060002FC RID: 764 RVA: 0x0000C070 File Offset: 0x0000B070
		public virtual AttributeTypeAndValue[] ToAttributeTypeAndValueArray()
		{
			AttributeTypeAndValue[] array = new AttributeTypeAndValue[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = AttributeTypeAndValue.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x060002FD RID: 765 RVA: 0x0000C0B4 File Offset: 0x0000B0B4
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x040001A8 RID: 424
		private readonly Asn1Sequence content;
	}
}
