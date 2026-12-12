using System;

namespace Org.BouncyCastle.Cms
{
	/// <remarks>
	/// The 'Signature' parameter is only available when generating unsigned attributes.
	/// </remarks>
	// Token: 0x0200050F RID: 1295
	public enum CmsAttributeTableParameter
	{
		// Token: 0x04001E87 RID: 7815
		ContentType,
		// Token: 0x04001E88 RID: 7816
		Digest,
		// Token: 0x04001E89 RID: 7817
		Signature,
		// Token: 0x04001E8A RID: 7818
		DigestAlgorithmIdentifier
	}
}
