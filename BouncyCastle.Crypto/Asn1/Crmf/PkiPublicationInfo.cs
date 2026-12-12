using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Crmf
{
	// Token: 0x02000073 RID: 115
	public class PkiPublicationInfo : Asn1Encodable
	{
		// Token: 0x06000328 RID: 808 RVA: 0x0000C968 File Offset: 0x0000B968
		private PkiPublicationInfo(Asn1Sequence seq)
		{
			this.action = DerInteger.GetInstance(seq[0]);
			this.pubInfos = Asn1Sequence.GetInstance(seq[1]);
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0000C9A0 File Offset: 0x0000B9A0
		public static PkiPublicationInfo GetInstance(object obj)
		{
			if (obj is PkiPublicationInfo)
			{
				return (PkiPublicationInfo)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new PkiPublicationInfo((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600032A RID: 810 RVA: 0x0000C9EC File Offset: 0x0000B9EC
		public virtual DerInteger Action
		{
			get
			{
				return this.action;
			}
		}

		// Token: 0x0600032B RID: 811 RVA: 0x0000CA00 File Offset: 0x0000BA00
		public virtual SinglePubInfo[] GetPubInfos()
		{
			if (this.pubInfos == null)
			{
				return null;
			}
			SinglePubInfo[] array = new SinglePubInfo[this.pubInfos.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = SinglePubInfo.GetInstance(this.pubInfos[num]);
			}
			return array;
		}

		// Token: 0x0600032C RID: 812 RVA: 0x0000CA4C File Offset: 0x0000BA4C
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[] { this.action, this.pubInfos });
		}

		// Token: 0x040001C1 RID: 449
		private readonly DerInteger action;

		// Token: 0x040001C2 RID: 450
		private readonly Asn1Sequence pubInfos;
	}
}
