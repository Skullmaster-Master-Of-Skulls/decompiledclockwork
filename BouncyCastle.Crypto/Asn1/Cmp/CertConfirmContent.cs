using System;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x0200000A RID: 10
	public class CertConfirmContent : Asn1Encodable
	{
		// Token: 0x06000023 RID: 35 RVA: 0x0000274C File Offset: 0x0000174C
		private CertConfirmContent(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002768 File Offset: 0x00001768
		public static CertConfirmContent GetInstance(object obj)
		{
			if (obj is CertConfirmContent)
			{
				return (CertConfirmContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CertConfirmContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000027B4 File Offset: 0x000017B4
		public virtual CertStatus[] ToCertStatusArray()
		{
			CertStatus[] array = new CertStatus[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CertStatus.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000027F8 File Offset: 0x000017F8
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x0400001D RID: 29
		private readonly Asn1Sequence content;
	}
}
