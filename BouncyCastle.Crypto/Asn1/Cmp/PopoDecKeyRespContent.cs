using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200002E RID: 46
	public class PopoDecKeyRespContent : Asn1Encodable
	{
		// Token: 0x06000119 RID: 281 RVA: 0x000059BC File Offset: 0x000049BC
		private PopoDecKeyRespContent(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x0600011A RID: 282 RVA: 0x000059D8 File Offset: 0x000049D8
		public static PopoDecKeyRespContent GetInstance(object obj)
		{
			if (obj is PopoDecKeyRespContent)
			{
				return (PopoDecKeyRespContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PopoDecKeyRespContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600011B RID: 283 RVA: 0x00005A24 File Offset: 0x00004A24
		public virtual DerInteger[] ToDerIntegerArray()
		{
			DerInteger[] array = new DerInteger[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = DerInteger.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x0600011C RID: 284 RVA: 0x00005A68 File Offset: 0x00004A68
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x040000D2 RID: 210
		private readonly Asn1Sequence content;
	}
}
