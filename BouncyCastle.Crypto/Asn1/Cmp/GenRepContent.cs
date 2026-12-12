using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000017 RID: 23
	public class GenRepContent : Asn1Encodable
	{
		// Token: 0x0600006A RID: 106 RVA: 0x00003790 File Offset: 0x00002790
		private GenRepContent(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000037AC File Offset: 0x000027AC
		public static GenRepContent GetInstance(object obj)
		{
			if (obj is GenRepContent)
			{
				return (GenRepContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new GenRepContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000037F8 File Offset: 0x000027F8
		public GenRepContent(params InfoTypeAndValue[] itv)
		{
			this.content = new DerSequence(itv);
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003818 File Offset: 0x00002818
		public virtual InfoTypeAndValue[] ToInfoTypeAndValueArray()
		{
			InfoTypeAndValue[] array = new InfoTypeAndValue[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = InfoTypeAndValue.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x0000385C File Offset: 0x0000285C
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x04000050 RID: 80
		private readonly Asn1Sequence content;
	}
}
