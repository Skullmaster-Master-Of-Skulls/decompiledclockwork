using System;
using System.Collections;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Cms;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.X509;
using Org.BouncyCastle.X509.Store;

namespace Org.BouncyCastle.Cms
{
	// Token: 0x02000292 RID: 658
	public class OriginatorInfoGenerator
	{
		// Token: 0x0600101D RID: 4125 RVA: 0x00040F6C File Offset: 0x0003FF6C
		public OriginatorInfoGenerator(X509Certificate origCert)
		{
			this.origCerts = Platform.CreateArrayList(1);
			this.origCrls = null;
			this.origCerts.Add(origCert.CertificateStructure);
		}

		// Token: 0x0600101E RID: 4126 RVA: 0x00040FA4 File Offset: 0x0003FFA4
		public OriginatorInfoGenerator(IX509Store origCerts)
			: this(origCerts, null)
		{
		}

		// Token: 0x0600101F RID: 4127 RVA: 0x00040FBC File Offset: 0x0003FFBC
		public OriginatorInfoGenerator(IX509Store origCerts, IX509Store origCrls)
		{
			this.origCerts = CmsUtilities.GetCertificatesFromStore(origCerts);
			this.origCrls = ((origCrls == null) ? null : CmsUtilities.GetCrlsFromStore(origCrls));
		}

		// Token: 0x06001020 RID: 4128 RVA: 0x00040FF0 File Offset: 0x0003FFF0
		public virtual OriginatorInfo Generate()
		{
			Asn1Set asn1Set = CmsUtilities.CreateDerSetFromList(this.origCerts);
			Asn1Set asn1Set2 = ((this.origCrls == null) ? null : CmsUtilities.CreateDerSetFromList(this.origCrls));
			return new OriginatorInfo(asn1Set, asn1Set2);
		}

		// Token: 0x040009ED RID: 2541
		private readonly IList origCerts;

		// Token: 0x040009EE RID: 2542
		private readonly IList origCrls;
	}
}
