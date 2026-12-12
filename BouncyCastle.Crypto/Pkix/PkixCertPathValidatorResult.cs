using System;
using System.Text;
using Org.BouncyCastle.Crypto;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005DC RID: 1500
	public class PkixCertPathValidatorResult
	{
		// Token: 0x170007CE RID: 1998
		// (get) Token: 0x06002F23 RID: 12067 RVA: 0x000F9B30 File Offset: 0x000F8B30
		public PkixPolicyNode PolicyTree
		{
			get
			{
				return this.policyTree;
			}
		}

		// Token: 0x170007CF RID: 1999
		// (get) Token: 0x06002F24 RID: 12068 RVA: 0x000F9B44 File Offset: 0x000F8B44
		public TrustAnchor TrustAnchor
		{
			get
			{
				return this.trustAnchor;
			}
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06002F25 RID: 12069 RVA: 0x000F9B58 File Offset: 0x000F8B58
		public AsymmetricKeyParameter SubjectPublicKey
		{
			get
			{
				return this.subjectPublicKey;
			}
		}

		// Token: 0x06002F26 RID: 12070 RVA: 0x000F9B6C File Offset: 0x000F8B6C
		public PkixCertPathValidatorResult(TrustAnchor trustAnchor, PkixPolicyNode policyTree, AsymmetricKeyParameter subjectPublicKey)
		{
			if (subjectPublicKey == null)
			{
				throw new NullReferenceException("subjectPublicKey must be non-null");
			}
			if (trustAnchor == null)
			{
				throw new NullReferenceException("trustAnchor must be non-null");
			}
			this.trustAnchor = trustAnchor;
			this.policyTree = policyTree;
			this.subjectPublicKey = subjectPublicKey;
		}

		// Token: 0x06002F27 RID: 12071 RVA: 0x000F9BB0 File Offset: 0x000F8BB0
		public object Clone()
		{
			return new PkixCertPathValidatorResult(this.TrustAnchor, this.PolicyTree, this.SubjectPublicKey);
		}

		// Token: 0x06002F28 RID: 12072 RVA: 0x000F9BD4 File Offset: 0x000F8BD4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PKIXCertPathValidatorResult: [ \n");
			stringBuilder.Append("  Trust Anchor: ").Append(this.TrustAnchor).Append('\n');
			stringBuilder.Append("  Policy Tree: ").Append(this.PolicyTree).Append('\n');
			stringBuilder.Append("  Subject Public Key: ").Append(this.SubjectPublicKey).Append("\n]");
			return stringBuilder.ToString();
		}

		// Token: 0x0400173B RID: 5947
		private TrustAnchor trustAnchor;

		// Token: 0x0400173C RID: 5948
		private PkixPolicyNode policyTree;

		// Token: 0x0400173D RID: 5949
		private AsymmetricKeyParameter subjectPublicKey;
	}
}
