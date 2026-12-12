using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200002C RID: 44
	public class PollReqContent : Asn1Encodable
	{
		// Token: 0x06000110 RID: 272 RVA: 0x00005800 File Offset: 0x00004800
		private PollReqContent(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x06000111 RID: 273 RVA: 0x0000581C File Offset: 0x0000481C
		public static PollReqContent GetInstance(object obj)
		{
			if (obj is PollReqContent)
			{
				return (PollReqContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PollReqContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00005868 File Offset: 0x00004868
		public virtual DerInteger[][] GetCertReqIDs()
		{
			DerInteger[][] array = new DerInteger[this.content.Count][];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = PollReqContent.SequenceToDerIntegerArray((Asn1Sequence)this.content[num]);
			}
			return array;
		}

		// Token: 0x06000113 RID: 275 RVA: 0x000058B0 File Offset: 0x000048B0
		private static DerInteger[] SequenceToDerIntegerArray(Asn1Sequence seq)
		{
			DerInteger[] array = new DerInteger[seq.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = DerInteger.GetInstance(seq[num]);
			}
			return array;
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000058E8 File Offset: 0x000048E8
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x040000D0 RID: 208
		private readonly Asn1Sequence content;
	}
}
