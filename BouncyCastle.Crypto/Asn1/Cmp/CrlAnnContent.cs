using System;
using Org.BouncyCastle.Asn1.X509;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Asn1.Cmp
{
	// Token: 0x02000014 RID: 20
	public class CrlAnnContent : Asn1Encodable
	{
		// Token: 0x06000059 RID: 89 RVA: 0x0000346C File Offset: 0x0000246C
		private CrlAnnContent(Asn1Sequence seq)
		{
			this.content = seq;
		}

		// Token: 0x0600005A RID: 90 RVA: 0x00003488 File Offset: 0x00002488
		public static CrlAnnContent GetInstance(object obj)
		{
			if (obj is CrlAnnContent)
			{
				return (CrlAnnContent)obj;
			}
			if (obj is Asn1Sequence)
			{
				return new CrlAnnContent((Asn1Sequence)obj);
			}
			throw new ArgumentException("Invalid object: " + Platform.GetTypeName(obj), "obj");
		}

		// Token: 0x0600005B RID: 91 RVA: 0x000034D4 File Offset: 0x000024D4
		public virtual CertificateList[] ToCertificateListArray()
		{
			CertificateList[] array = new CertificateList[this.content.Count];
			for (int num = 0; num != array.Length; num++)
			{
				array[num] = CertificateList.GetInstance(this.content[num]);
			}
			return array;
		}

		// Token: 0x0600005C RID: 92 RVA: 0x00003518 File Offset: 0x00002518
		public override Asn1Object ToAsn1Object()
		{
			return this.content;
		}

		// Token: 0x0400004B RID: 75
		private readonly Asn1Sequence content;
	}
}
