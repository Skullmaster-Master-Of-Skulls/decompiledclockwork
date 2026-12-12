using System;

namespace System.Web.Configuration
{
	/// <summary>Defines the encryption format for storing passwords.</summary>
	// Token: 0x020006E0 RID: 1760
	public enum FormsAuthPasswordFormat
	{
		/// <summary>Specifies that passwords are not encrypted. This field is constant.</summary>
		// Token: 0x04002C6D RID: 11373
		Clear,
		/// <summary>Specifies that passwords are encrypted using the SHA1 hash algorithm. This field is constant.</summary>
		// Token: 0x04002C6E RID: 11374
		SHA1,
		/// <summary>Specifies that passwords are encrypted using the MD5 hash algorithm. This field is constant.</summary>
		// Token: 0x04002C6F RID: 11375
		MD5,
		/// <summary>Specifies that passwords are encrypted using the SHA256 hash algorithm. This field is constant.</summary>
		// Token: 0x04002C70 RID: 11376
		SHA256,
		/// <summary>Specifies that passwords are encrypted using the SHA384 hash algorithm. This field is constant.</summary>
		// Token: 0x04002C71 RID: 11377
		SHA384,
		/// <summary>Specifies that passwords are encrypted using the SHA512 hash algorithm. This field is constant.</summary>
		// Token: 0x04002C72 RID: 11378
		SHA512
	}
}
