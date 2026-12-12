using System;
using Org.BouncyCastle.Asn1.X509;

namespace Org.BouncyCastle.Asn1.Icao
{
	// Token: 0x020000A8 RID: 168
	public class CscaMasterList : Asn1Encodable
	{
		// Token: 0x06000479 RID: 1145 RVA: 0x000120B8 File Offset: 0x000110B8
		public static CscaMasterList GetInstance(object obj)
		{
			if (obj is CscaMasterList)
			{
				return (CscaMasterList)obj;
			}
			if (obj != null)
			{
				return new CscaMasterList(Asn1Sequence.GetInstance(obj));
			}
			return null;
		}

		// Token: 0x0600047A RID: 1146 RVA: 0x000120E4 File Offset: 0x000110E4
		private CscaMasterList(Asn1Sequence seq)
		{
			if (seq == null || seq.Count == 0)
			{
				throw new ArgumentException("null or empty sequence passed.");
			}
			if (seq.Count != 2)
			{
				throw new ArgumentException("Incorrect sequence size: " + seq.Count);
			}
			this.version = DerInteger.GetInstance(seq[0]);
			Asn1Set instance = Asn1Set.GetInstance(seq[1]);
			this.certList = new X509CertificateStructure[instance.Count];
			for (int i = 0; i < this.certList.Length; i++)
			{
				this.certList[i] = X509CertificateStructure.GetInstance(instance[i]);
			}
		}

		// Token: 0x0600047B RID: 1147 RVA: 0x00012194 File Offset: 0x00011194
		public CscaMasterList(X509CertificateStructure[] certStructs)
		{
			this.certList = CscaMasterList.CopyCertList(certStructs);
		}

		// Token: 0x17000132 RID: 306
		// (get) Token: 0x0600047C RID: 1148 RVA: 0x000121C0 File Offset: 0x000111C0
		public virtual int Version
		{
			get
			{
				return this.version.Value.IntValue;
			}
		}

		// Token: 0x0600047D RID: 1149 RVA: 0x000121E0 File Offset: 0x000111E0
		public X509CertificateStructure[] GetCertStructs()
		{
			return CscaMasterList.CopyCertList(this.certList);
		}

		// Token: 0x0600047E RID: 1150 RVA: 0x000121F8 File Offset: 0x000111F8
		private static X509CertificateStructure[] CopyCertList(X509CertificateStructure[] orig)
		{
			return (X509CertificateStructure[])orig.Clone();
		}

		// Token: 0x0600047F RID: 1151 RVA: 0x00012210 File Offset: 0x00011210
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(new Asn1Encodable[]
			{
				this.version,
				new DerSet(this.certList)
			});
		}

		// Token: 0x04000291 RID: 657
		private DerInteger version = new DerInteger(0);

		// Token: 0x04000292 RID: 658
		private X509CertificateStructure[] certList;
	}
}
