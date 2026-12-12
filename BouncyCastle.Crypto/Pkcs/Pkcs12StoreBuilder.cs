using System;
using Org.BouncyCastle.Asn1;
using Org.BouncyCastle.Asn1.Pkcs;

namespace Org.BouncyCastle.Pkcs
{
	// Token: 0x020005CE RID: 1486
	public class Pkcs12StoreBuilder
	{
		// Token: 0x06002EB8 RID: 11960 RVA: 0x000F77E4 File Offset: 0x000F67E4
		public Pkcs12Store Build()
		{
			return new Pkcs12Store(this.keyAlgorithm, this.certAlgorithm, this.useDerEncoding);
		}

		// Token: 0x06002EB9 RID: 11961 RVA: 0x000F7808 File Offset: 0x000F6808
		public Pkcs12StoreBuilder SetCertAlgorithm(DerObjectIdentifier certAlgorithm)
		{
			this.certAlgorithm = certAlgorithm;
			return this;
		}

		// Token: 0x06002EBA RID: 11962 RVA: 0x000F7820 File Offset: 0x000F6820
		public Pkcs12StoreBuilder SetKeyAlgorithm(DerObjectIdentifier keyAlgorithm)
		{
			this.keyAlgorithm = keyAlgorithm;
			return this;
		}

		// Token: 0x06002EBB RID: 11963 RVA: 0x000F7838 File Offset: 0x000F6838
		public Pkcs12StoreBuilder SetUseDerEncoding(bool useDerEncoding)
		{
			this.useDerEncoding = useDerEncoding;
			return this;
		}

		// Token: 0x04001717 RID: 5911
		private DerObjectIdentifier keyAlgorithm = PkcsObjectIdentifiers.PbeWithShaAnd3KeyTripleDesCbc;

		// Token: 0x04001718 RID: 5912
		private DerObjectIdentifier certAlgorithm = PkcsObjectIdentifiers.PbewithShaAnd40BitRC2Cbc;

		// Token: 0x04001719 RID: 5913
		private bool useDerEncoding = false;
	}
}
