using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000034 RID: 52
	public class RevReqContent : Asn1Encodable
	{
		// Token: 0x0600013E RID: 318 RVA: 0x000061D0 File Offset: 0x000051D0
		private RevReqContent(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x0600013F RID: 319 RVA: 0x000061EC File Offset: 0x000051EC
		public static RevReqContent GetInstance(object obj)
		{
			if (obj is RevReqContent)
			{
				return (RevReqContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new RevReqContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00006238 File Offset: 0x00005238
		public RevReqContent(params RevDetails[] revDetails)
		{
			this.content = new DerSequence(revDetails);
		}

		// Token: 0x06000141 RID: 321 RVA: 0x00006258 File Offset: 0x00005258
		public virtual RevDetails[] ToRevDetailsArray()
		{
			RevDetails[] array = new RevDetails[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = RevDetails.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x06000142 RID: 322 RVA: 0x0000629C File Offset: 0x0000529C
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x040000E2 RID: 226
		private readonly Asn1Sequence content;
	}
}
