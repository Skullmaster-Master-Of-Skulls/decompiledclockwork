using System;
using System.Text;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Collections;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005D7 RID: 1495
	public class PkixBuilderParameters : PkixParameters
	{
		// Token: 0x06002F04 RID: 12036 RVA: 0x000F8E64 File Offset: 0x000F7E64
		public static PkixBuilderParameters GetInstance(PkixParameters pkixParams)
		{
			PkixBuilderParameters pkixBuilderParameters = new PkixBuilderParameters(pkixParams.GetTrustAnchors(), new X509CertStoreSelector(pkixParams.GetTargetCertConstraints()));
			pkixBuilderParameters.SetParams(pkixParams);
			return pkixBuilderParameters;
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x000F8E90 File Offset: 0x000F7E90
		public PkixBuilderParameters(ISet trustAnchors, IX509Selector targetConstraints)
			: base(trustAnchors)
		{
			this.SetTargetCertConstraints(targetConstraints);
		}

		// Token: 0x170007CB RID: 1995
		// (get) Token: 0x06002F06 RID: 12038 RVA: 0x000F8EC0 File Offset: 0x000F7EC0
		// (set) Token: 0x06002F07 RID: 12039 RVA: 0x000F8ED4 File Offset: 0x000F7ED4
		public virtual int MaxPathLength
		{
			get
			{
				return this.maxPathLength;
			}
			set
			{
				if (value < -1)
				{
					throw new InvalidParameterException("The maximum path length parameter can not be less than -1.");
				}
				this.maxPathLength = value;
			}
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000F8EF8 File Offset: 0x000F7EF8
		public virtual ISet GetExcludedCerts()
		{
			return new HashSet(this.excludedCerts);
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x000F8F10 File Offset: 0x000F7F10
		public virtual void SetExcludedCerts(ISet excludedCerts)
		{
			if (excludedCerts == null)
			{
				excludedCerts = new HashSet();
				return;
			}
			this.excludedCerts = new HashSet(excludedCerts);
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x000F8F34 File Offset: 0x000F7F34
		protected override void SetParams(PkixParameters parameters)
		{
			base.SetParams(parameters);
			if (parameters is PkixBuilderParameters)
			{
				PkixBuilderParameters pkixBuilderParameters = (PkixBuilderParameters)parameters;
				this.maxPathLength = pkixBuilderParameters.maxPathLength;
				this.excludedCerts = new HashSet(pkixBuilderParameters.excludedCerts);
			}
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x000F8F74 File Offset: 0x000F7F74
		public override object Clone()
		{
			PkixBuilderParameters pkixBuilderParameters = new PkixBuilderParameters(this.GetTrustAnchors(), this.GetTargetCertConstraints());
			pkixBuilderParameters.SetParams(this);
			return pkixBuilderParameters;
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x000F8F9C File Offset: 0x000F7F9C
		public override string ToString()
		{
			string newLine = Platform.NewLine;
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("PkixBuilderParameters [" + newLine);
			stringBuilder.Append(base.ToString());
			stringBuilder.Append("  Maximum Path Length: ");
			stringBuilder.Append(this.MaxPathLength);
			stringBuilder.Append(newLine + "]" + newLine);
			return stringBuilder.ToString();
		}

		// Token: 0x04001736 RID: 5942
		private int maxPathLength = 5;

		// Token: 0x04001737 RID: 5943
		private ISet excludedCerts = new HashSet();
	}
}
