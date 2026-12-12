using System;

namespace MailBee.Security
{
	/// <summary>
	/// Defines purposes of cryptographic algorithms.
	/// <seealso cref="P:MailBee.Security.Algorithm.Category" />
	/// </summary>
	/// <remarks>
	/// <para>In WinAPI, algorithm category is known as algorithm class.</para>
	/// <para>To determine the purpose of a certain algorithm represented by <see cref="T:MailBee.Security.Algorithm" /> object, examine its <see cref="P:MailBee.Security.Algorithm.Category" /> property.</para>
	/// </remarks>
	// Token: 0x0200011A RID: 282
	public enum AlgorithmCategory
	{
		/// <summary>
		/// The purpose is data encryption, corresponds to ALG_CLASS_DATA_ENCRYPT in WinAPI. Typical examples are RC2 and RC4.
		/// </summary>
		// Token: 0x04000717 RID: 1815
		DataEncryption,
		/// <summary>
		/// The purpose is creating an irreversible hash of some data, corresponds to ALG_CLASS_HASH in WinAPI. Typical examples are MD2, MD5, SHA-1, and MAC.
		/// </summary>
		// Token: 0x04000718 RID: 1816
		Hash,
		/// <summary>
		/// The purpose is key exchange, corresponds to ALG_CLASS_KEY_EXCHANGE in WinAPI. A typical example is RSA_KEYX.
		/// </summary>
		// Token: 0x04000719 RID: 1817
		KeyExchange,
		/// <summary>
		/// The purpose is creating a signature of some data, corresponds to ALG_CLASS_SIGNATURE in WinAPI. A typical example is RSA_SIGN.
		/// </summary>
		// Token: 0x0400071A RID: 1818
		Signature,
		/// <summary>
		/// The purpose is unknown.
		/// </summary>
		// Token: 0x0400071B RID: 1819
		Unknown
	}
}
