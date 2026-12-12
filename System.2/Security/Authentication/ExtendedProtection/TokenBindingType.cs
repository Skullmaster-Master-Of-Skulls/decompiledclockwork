using System;

namespace System.Security.Authentication.ExtendedProtection
{
	/// <summary>Represents types of token binding.</summary>
	// Token: 0x02000446 RID: 1094
	public enum TokenBindingType
	{
		/// <summary>Used to establish a token binding when connecting to a server.</summary>
		// Token: 0x04002255 RID: 8789
		Provided,
		/// <summary>Used when requesting tokens to be presented to a different server.</summary>
		// Token: 0x04002256 RID: 8790
		Referred
	}
}
