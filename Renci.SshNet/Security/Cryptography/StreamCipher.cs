using System;

namespace Renci.SshNet.Security.Cryptography
{
	/// <summary>
	/// Base class of stream cipher algorithms.
	/// </summary>
	// Token: 0x02000082 RID: 130
	public abstract class StreamCipher : SymmetricCipher
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Security.Cryptography.StreamCipher" /> class.
		/// </summary>
		/// <param name="key">The key.</param>
		/// <exception cref="T:System.ArgumentNullException"><paramref name="key" /> is <c>null</c>.</exception>
		// Token: 0x060006F2 RID: 1778 RVA: 0x000158FC File Offset: 0x00013AFC
		protected StreamCipher(byte[] key)
			: base(key)
		{
		}
	}
}
