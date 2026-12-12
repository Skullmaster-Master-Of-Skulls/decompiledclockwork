using System;

namespace System.Security.Cryptography.Pkcs
{
	/// <summary>The <see cref="T:System.Security.Cryptography.Pkcs.KeyAgreeKeyChoice" /> enumeration defines the type of key used in a key agreement protocol.</summary>
	// Token: 0x0200007C RID: 124
	public enum KeyAgreeKeyChoice
	{
		/// <summary>The key agreement key type is unknown.</summary>
		// Token: 0x040004EA RID: 1258
		Unknown,
		/// <summary>The key agreement key is ephemeral, existing only for the duration of the key agreement protocol.</summary>
		// Token: 0x040004EB RID: 1259
		EphemeralKey,
		/// <summary>The key agreement key is static, existing for an extended period of time.</summary>
		// Token: 0x040004EC RID: 1260
		StaticKey
	}
}
