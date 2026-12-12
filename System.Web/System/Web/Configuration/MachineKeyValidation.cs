using System;

namespace System.Web.Configuration
{
	/// <summary>Specifies the hashing algorithm that ASP.NET uses for forms authentication and for validating view state data, and for out-of-process session state identification.</summary>
	// Token: 0x02000714 RID: 1812
	public enum MachineKeyValidation
	{
		/// <summary>Specifies that ASP.NET uses the Message Digest 5 (<see langword="MD5" />) hashing algorithm. </summary>
		// Token: 0x04002E6D RID: 11885
		MD5,
		/// <summary>Specifies that ASP.NET uses the <see langword="HMACSHA1" /> hash algorithm.</summary>
		// Token: 0x04002E6E RID: 11886
		SHA1,
		/// <summary>Specifies that ASP.NET uses the TripleDES (<see langword="3DES" />) encryption algorithm. </summary>
		// Token: 0x04002E6F RID: 11887
		TripleDES,
		/// <summary>Specifies that ASP.NET uses the <see langword="AES" /> (Rijndael) encryption algorithm.</summary>
		// Token: 0x04002E70 RID: 11888
		AES,
		/// <summary>Specifies that ASP.NET uses the <see langword="HMACSHA256" /> hashing algorithm.  This is the default value.</summary>
		// Token: 0x04002E71 RID: 11889
		HMACSHA256,
		/// <summary>Specifies that ASP.NET uses the <see langword="HMACSHA384" /> hashing algorithm.</summary>
		// Token: 0x04002E72 RID: 11890
		HMACSHA384,
		/// <summary>Specifies that ASP.NET uses the <see langword="HMACSHA512" /> hashing algorithm.</summary>
		// Token: 0x04002E73 RID: 11891
		HMACSHA512,
		/// <summary>Specifies that ASP.NET uses a custom hashing algorithm. </summary>
		// Token: 0x04002E74 RID: 11892
		Custom
	}
}
