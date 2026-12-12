using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000016 RID: 22
	public class GenMsgContent : Asn1Encodable
	{
		// Token: 0x06000065 RID: 101 RVA: 0x000036B0 File Offset: 0x000026B0
		private GenMsgContent(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x000036CC File Offset: 0x000026CC
		public static GenMsgContent GetInstance(object obj)
		{
			if (obj is GenMsgContent)
			{
				return (GenMsgContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new GenMsgContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003718 File Offset: 0x00002718
		public GenMsgContent(params InfoTypeAndValue[] itv)
		{
			this.content = new DerSequence(itv);
		}

		// Token: 0x06000068 RID: 104 RVA: 0x00003738 File Offset: 0x00002738
		public virtual InfoTypeAndValue[] ToInfoTypeAndValueArray()
		{
			InfoTypeAndValue[] array = new InfoTypeAndValue[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = InfoTypeAndValue.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x0000377C File Offset: 0x0000277C
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x0400004F RID: 79
		private readonly Asn1Sequence content;
	}
}
