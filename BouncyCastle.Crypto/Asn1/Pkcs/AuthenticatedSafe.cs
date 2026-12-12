using System;

namespace Org.BouncyCastle.Asn1.Pkcs
{
	// Token: 0x020000DD RID: 221
	public class AuthenticatedSafe : Asn1Encodable
	{
		// Token: 0x060005BD RID: 1469 RVA: 0x00017060 File Offset: 0x00016060
		public AuthenticatedSafe(Asn1Sequence seq)
		{
			this.info = new ContentInfo[seq.Count];
			for (int num = 0; num != this.info.Length; num++)
			{
				this.info[num] = ContentInfo.GetInstance(seq[num]);
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x000170AC File Offset: 0x000160AC
		public AuthenticatedSafe(ContentInfo[] info)
		{
			this.info = (ContentInfo[])info.Clone();
		}

		// Token: 0x060005BF RID: 1471 RVA: 0x000170D0 File Offset: 0x000160D0
		public ContentInfo[] GetContentInfo()
		{
			return (ContentInfo[])this.info.Clone();
		}

		// Token: 0x060005C0 RID: 1472 RVA: 0x000170F0 File Offset: 0x000160F0
		public override Asn1Object ToAsn1Object()
		{
			return new BerSequence(this.info);
		}

		// Token: 0x040003AB RID: 939
		private readonly ContentInfo[] info;
	}
}
