using System;
using System.Text;

namespace Org.BouncyCastle.Asn1.X509
{
	// Token: 0x02000152 RID: 338
	public class CertificatePolicies : Asn1Encodable
	{
		// Token: 0x06000849 RID: 2121 RVA: 0x00021818 File Offset: 0x00020818
		public static CertificatePolicies GetInstance(object obj)
		{
			if (obj == null || obj is CertificatePolicies)
			{
				return (CertificatePolicies)obj;
			}
			return new CertificatePolicies(Asn1Sequence.GetInstance(obj));
		}

		// Token: 0x0600084A RID: 2122 RVA: 0x00021844 File Offset: 0x00020844
		public static CertificatePolicies GetInstance(Asn1TaggedObject obj, bool isExplicit)
		{
			return CertificatePolicies.GetInstance(Asn1Sequence.GetInstance(obj, isExplicit));
		}

		// Token: 0x0600084B RID: 2123 RVA: 0x00021860 File Offset: 0x00020860
		public CertificatePolicies(PolicyInformation name)
		{
			this.policyInformation = new PolicyInformation[] { name };
		}

		// Token: 0x0600084C RID: 2124 RVA: 0x00021888 File Offset: 0x00020888
		public CertificatePolicies(PolicyInformation[] policyInformation)
		{
			this.policyInformation = policyInformation;
		}

		// Token: 0x0600084D RID: 2125 RVA: 0x000218A4 File Offset: 0x000208A4
		private CertificatePolicies(Asn1Sequence seq)
		{
			this.policyInformation = new PolicyInformation[seq.Count];
			for (int i = 0; i < seq.Count; i++)
			{
				this.policyInformation[i] = PolicyInformation.GetInstance(seq[i]);
			}
		}

		// Token: 0x0600084E RID: 2126 RVA: 0x000218F0 File Offset: 0x000208F0
		public virtual PolicyInformation[] GetPolicyInformation()
		{
			return (PolicyInformation[])this.policyInformation.Clone();
		}

		// Token: 0x0600084F RID: 2127 RVA: 0x00021910 File Offset: 0x00020910
		public override Asn1Object ToAsn1Object()
		{
			return new DerSequence(this.policyInformation);
		}

		// Token: 0x06000850 RID: 2128 RVA: 0x00021928 File Offset: 0x00020928
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder("CertificatePolicies:");
			if (this.policyInformation != null && this.policyInformation.Length > 0)
			{
				stringBuilder.Append(' ');
				stringBuilder.Append(this.policyInformation[0]);
				for (int i = 1; i < this.policyInformation.Length; i++)
				{
					stringBuilder.Append(", ");
					stringBuilder.Append(this.policyInformation[i]);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040005B0 RID: 1456
		private readonly PolicyInformation[] policyInformation;
	}
}
