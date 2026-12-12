using System;

namespace Microsoft.Exchange.WebServices.Auth.Validation
{
	/// <summary>
	/// Definition of the PublicKeyInfo class
	/// </summary>
	// Token: 0x02000010 RID: 16
	public class PublicKeyInfo
	{
		/// <summary>
		/// Initializes a new instance of the PublicKeyInfo class
		/// </summary>
		/// <param name="key">name of key as string</param>
		/// <param name="value">value of key as string</param>
		// Token: 0x0600004C RID: 76 RVA: 0x00003388 File Offset: 0x00001588
		internal PublicKeyInfo(string key, string value = null)
		{
			this.Key = key;
			this.Value = value;
		}

		/// <summary>
		/// string containing the key's name
		/// </summary>
		// Token: 0x0400002C RID: 44
		public readonly string Key;

		/// <summary>
		/// string containing the key's value
		/// </summary>
		// Token: 0x0400002D RID: 45
		public readonly string Value;
	}
}
