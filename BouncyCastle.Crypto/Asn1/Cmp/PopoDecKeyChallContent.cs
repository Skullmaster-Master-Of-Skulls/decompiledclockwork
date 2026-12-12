using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200002D RID: 45
	public class PopoDecKeyChallContent : Asn1Encodable
	{
		// Token: 0x06000115 RID: 277 RVA: 0x000058FC File Offset: 0x000048FC
		private PopoDecKeyChallContent(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00005918 File Offset: 0x00004918
		public static PopoDecKeyChallContent GetInstance(object obj)
		{
			if (obj is PopoDecKeyChallContent)
			{
				return (PopoDecKeyChallContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PopoDecKeyChallContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00005964 File Offset: 0x00004964
		public virtual Challenge[] ToChallengeArray()
		{
			Challenge[] array = new Challenge[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = Challenge.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x06000118 RID: 280 RVA: 0x000059A8 File Offset: 0x000049A8
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x040000D1 RID: 209
		private readonly Asn1Sequence content;
	}
}
