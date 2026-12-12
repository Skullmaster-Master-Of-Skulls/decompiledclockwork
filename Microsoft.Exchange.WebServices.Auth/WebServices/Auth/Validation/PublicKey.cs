using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition of the PublicKey class
	/// </summary>
	// Token: 0x0200000E RID: 14
	internal class PublicKey
	{
		/// <summary>
		/// Initializes a new instance of the PublicKey class
		/// </summary>
		/// <param name="type">type of key as string, e.g: x509Certificate</param>
		/// <param name="value">value of key as a Base64 encoded string</param>
		/// <param name="usage">intended usage of key</param>
		/// <param name="thumbprint">key thumbprint</param>
		// Token: 0x06000049 RID: 73 RVA: 0x0000324C File Offset: 0x0000144C
		internal PublicKey(string type, string value, string usage, string thumbprint)
		{
			this.Type = type;
			this.Value = value;
			this.Usage = usage;
			this.Thumbprint = thumbprint;
		}

		/// <summary>
		/// string containing the key's intended purpose
		/// </summary>
		// Token: 0x04000022 RID: 34
		public readonly string Usage;

		/// <summary>
		/// string containing the key's name
		/// </summary>
		// Token: 0x04000023 RID: 35
		public readonly string Type;

		/// <summary>
		/// string containing the key's value
		/// </summary>
		// Token: 0x04000024 RID: 36
		public readonly string Value;

		/// <summary>
		/// string containing the key's thumbprint
		/// </summary>
		// Token: 0x04000025 RID: 37
		public readonly string Thumbprint;
	}
}
