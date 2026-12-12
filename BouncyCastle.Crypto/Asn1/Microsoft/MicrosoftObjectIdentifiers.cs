using System;

namespace Org.BouncyCastle.Asn1.Microsoft
{
	// Token: 0x020000BC RID: 188
	public abstract class MicrosoftObjectIdentifiers
	{
		// Token: 0x040002F4 RID: 756
		public static readonly DerObjectIdentifier Microsoft = new DerObjectIdentifier("1.3.6.1.4.1.311");

		// Token: 0x040002F5 RID: 757
		public static readonly DerObjectIdentifier MicrosoftCertTemplateV1 = MicrosoftObjectIdentifiers.Microsoft.Branch("20.2");

		// Token: 0x040002F6 RID: 758
		public static readonly DerObjectIdentifier MicrosoftCAVersion = MicrosoftObjectIdentifiers.Microsoft.Branch("21.1");

		// Token: 0x040002F7 RID: 759
		public static readonly DerObjectIdentifier MicrosoftPrevCACertHash = MicrosoftObjectIdentifiers.Microsoft.Branch("21.2");

		// Token: 0x040002F8 RID: 760
		public static readonly DerObjectIdentifier MicrosoftCrlNextPublish = MicrosoftObjectIdentifiers.Microsoft.Branch("21.4");

		// Token: 0x040002F9 RID: 761
		public static readonly DerObjectIdentifier MicrosoftCertTemplateV2 = MicrosoftObjectIdentifiers.Microsoft.Branch("21.7");

		// Token: 0x040002FA RID: 762
		public static readonly DerObjectIdentifier MicrosoftAppPolicies = MicrosoftObjectIdentifiers.Microsoft.Branch("21.10");
	}
}
