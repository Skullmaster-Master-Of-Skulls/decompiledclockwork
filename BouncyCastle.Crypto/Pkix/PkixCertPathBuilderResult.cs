using System;
using System.Text;
using Org.BouncyCastle.Crypto;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005DD RID: 1501
	public class PkixCertPathBuilderResult : PkixCertPathValidatorResult
	{
		// Token: 0x06002F29 RID: 12073 RVA: 0x000F9C58 File Offset: 0x000F8C58
		public PkixCertPathBuilderResult(PkixCertPath certPath, TrustAnchor trustAnchor, PkixPolicyNode policyTree, AsymmetricKeyParameter subjectPublicKey)
			: base(trustAnchor, policyTree, subjectPublicKey)
		{
			if (certPath == null)
			{
				throw new ArgumentNullException("certPath");
			}
			this.certPath = certPath;
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06002F2A RID: 12074 RVA: 0x000F9C84 File Offset: 0x000F8C84
		public PkixCertPath CertPath
		{
			get
			{
				return this.certPath;
			}
		}

		// Token: 0x06002F2B RID: 12075 RVA: 0x000F9C98 File Offset: 0x000F8C98
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("SimplePKIXCertPathBuilderResult: [\n");
			stringBuilder.Append("  Certification Path: ").Append(this.CertPath).Append('\n');
			stringBuilder.Append("  Trust Anchor: ").Append(base.TrustAnchor.TrustedCert.IssuerDN.ToString()).Append('\n');
			stringBuilder.Append("  Subject Public Key: ").Append(base.SubjectPublicKey).Append("\n]");
			return stringBuilder.ToString();
		}

		// Token: 0x0400173E RID: 5950
		private PkixCertPath certPath;
	}
}
