using System;

namespace Org.BouncyCastle.Asn1.Icao
{
	// Token: 0x020000AA RID: 170
	public abstract class IcaoObjectIdentifiers
	{
		// Token: 0x04000295 RID: 661
		public static readonly DerObjectIdentifier IdIcao = new DerObjectIdentifier("2.23.136");

		// Token: 0x04000296 RID: 662
		public static readonly DerObjectIdentifier IdIcaoMrtd = IcaoObjectIdentifiers.IdIcao.Branch("1");

		// Token: 0x04000297 RID: 663
		public static readonly DerObjectIdentifier IdIcaoMrtdSecurity = IcaoObjectIdentifiers.IdIcaoMrtd.Branch("1");

		// Token: 0x04000298 RID: 664
		public static readonly DerObjectIdentifier IdIcaoLdsSecurityObject = IcaoObjectIdentifiers.IdIcaoMrtdSecurity.Branch("1");

		// Token: 0x04000299 RID: 665
		public static readonly DerObjectIdentifier IdIcaoCscaMasterList = IcaoObjectIdentifiers.IdIcaoMrtdSecurity.Branch("2");

		// Token: 0x0400029A RID: 666
		public static readonly DerObjectIdentifier IdIcaoCscaMasterListSigningKey = IcaoObjectIdentifiers.IdIcaoMrtdSecurity.Branch("3");

		// Token: 0x0400029B RID: 667
		public static readonly DerObjectIdentifier IdIcaoDocumentTypeList = IcaoObjectIdentifiers.IdIcaoMrtdSecurity.Branch("4");

		// Token: 0x0400029C RID: 668
		public static readonly DerObjectIdentifier IdIcaoAAProtocolObject = IcaoObjectIdentifiers.IdIcaoMrtdSecurity.Branch("5");

		// Token: 0x0400029D RID: 669
		public static readonly DerObjectIdentifier IdIcaoExtensions = IcaoObjectIdentifiers.IdIcaoMrtdSecurity.Branch("6");

		// Token: 0x0400029E RID: 670
		public static readonly DerObjectIdentifier IdIcaoExtensionsNamechangekeyrollover = IcaoObjectIdentifiers.IdIcaoExtensions.Branch("1");
	}
}
