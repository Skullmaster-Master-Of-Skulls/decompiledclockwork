using System;

namespace System.Web
{
	/// <summary>Provides information about transport layer security (TLS) token binding.</summary>
	// Token: 0x020000AE RID: 174
	public interface ITlsTokenBindingInfo
	{
		/// <summary>Returns the provided token binding ID.</summary>
		/// <returns>The provided token binding ID.</returns>
		// Token: 0x06000B24 RID: 2852
		byte[] GetProvidedTokenBindingId();

		/// <summary>Returns the referred token binding ID.</summary>
		/// <returns>The referred token binding ID.</returns>
		// Token: 0x06000B25 RID: 2853
		byte[] GetReferredTokenBindingId();
	}
}
