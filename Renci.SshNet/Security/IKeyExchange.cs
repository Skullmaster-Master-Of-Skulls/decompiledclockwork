using System;
using System.Security.Cryptography;
using Renci.SshNet.Common;
using Renci.SshNet.Compression;
using Renci.SshNet.Messages.Transport;
using Renci.SshNet.Security.Cryptography;

namespace Renci.SshNet.Security
{
	/// <summary>
	/// Represents a key exchange algorithm.
	/// </summary>
	// Token: 0x02000066 RID: 102
	public interface IKeyExchange : IDisposable
	{
		/// <summary>
		/// Occurs when the host key is received.
		/// </summary>
		// Token: 0x14000048 RID: 72
		// (add) Token: 0x06000631 RID: 1585
		// (remove) Token: 0x06000632 RID: 1586
		event EventHandler<HostKeyEventArgs> HostKeyReceived;

		/// <summary>
		/// Gets the name of the algorithm.
		/// </summary>
		/// <value>
		/// The name of the algorithm.
		/// </value>
		// Token: 0x1700017B RID: 379
		// (get) Token: 0x06000633 RID: 1587
		string Name { get; }

		/// <summary>
		/// Gets the exchange hash.
		/// </summary>
		/// <value>
		/// The exchange hash.
		/// </value>
		// Token: 0x1700017C RID: 380
		// (get) Token: 0x06000634 RID: 1588
		byte[] ExchangeHash { get; }

		/// <summary>
		/// Starts the key exchange algorithm.
		/// </summary>
		/// <param name="session">The session.</param>
		/// <param name="message">Key exchange init message.</param>
		// Token: 0x06000635 RID: 1589
		void Start(Session session, KeyExchangeInitMessage message);

		/// <summary>
		/// Finishes the key exchange algorithm.
		/// </summary>
		// Token: 0x06000636 RID: 1590
		void Finish();

		/// <summary>
		/// Creates the client-side cipher to use.
		/// </summary>
		/// <returns>
		/// The client cipher.
		/// </returns>
		// Token: 0x06000637 RID: 1591
		Cipher CreateClientCipher();

		/// <summary>
		/// Creates the server-side cipher to use.
		/// </summary>
		/// <returns>
		/// The server cipher.
		/// </returns>
		// Token: 0x06000638 RID: 1592
		Cipher CreateServerCipher();

		/// <summary>
		/// Creates the server-side hash algorithm to use.
		/// </summary>
		/// <returns>
		/// The server hash algorithm.
		/// </returns>
		// Token: 0x06000639 RID: 1593
		HashAlgorithm CreateServerHash();

		/// <summary>
		/// Creates the client-side hash algorithm to use.
		/// </summary>
		/// <returns>
		/// The client hash algorithm.
		/// </returns>
		// Token: 0x0600063A RID: 1594
		HashAlgorithm CreateClientHash();

		/// <summary>
		/// Creates the compression algorithm to use to deflate data.
		/// </summary>
		/// <returns>
		/// The compression method to deflate data.
		/// </returns>
		// Token: 0x0600063B RID: 1595
		Compressor CreateCompressor();

		/// <summary>
		/// Creates the compression algorithm to use to inflate data.
		/// </summary>
		/// <returns>
		/// The compression method to inflate data.
		/// </returns>
		// Token: 0x0600063C RID: 1596
		Compressor CreateDecompressor();
	}
}
