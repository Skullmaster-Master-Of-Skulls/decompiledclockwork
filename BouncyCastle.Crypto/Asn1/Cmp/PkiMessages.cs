using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000027 RID: 39
	public class PkiMessages : Asn1Encodable
	{
		// Token: 0x060000F5 RID: 245 RVA: 0x000052D0 File Offset: 0x000042D0
		private PkiMessages(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x060000F6 RID: 246 RVA: 0x000052EC File Offset: 0x000042EC
		public static PkiMessages GetInstance(object obj)
		{
			if (obj is PkiMessages)
			{
				return (PkiMessages)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PkiMessages((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x060000F7 RID: 247 RVA: 0x00005338 File Offset: 0x00004338
		public PkiMessages(params PkiMessage[] msgs)
		{
			this.content = new DerSequence(msgs);
		}

		// Token: 0x060000F8 RID: 248 RVA: 0x00005358 File Offset: 0x00004358
		public virtual PkiMessage[] ToPkiMessageArray()
		{
			PkiMessage[] array = new PkiMessage[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = PkiMessage.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x060000F9 RID: 249 RVA: 0x0000539C File Offset: 0x0000439C
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x040000B9 RID: 185
		private Asn1Sequence content;
	}
}
