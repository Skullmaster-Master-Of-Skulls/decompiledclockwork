using System;
using System.IO;

namespace Renci.SshNet.Compression
{
	/// <summary>
	/// Implements Zlib compression algorithm.
	/// </summary>
	// Token: 0x020000E2 RID: 226
	public class ZlibStream
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:Renci.SshNet.Compression.ZlibStream" /> class.
		/// </summary>
		/// <param name="stream">The stream.</param>
		/// <param name="mode">The mode.</param>
		// Token: 0x060009A8 RID: 2472 RVA: 0x000027FD File Offset: 0x000009FD
		public ZlibStream(Stream stream, CompressionMode mode)
		{
		}

		/// <summary>
		/// Writes the specified buffer.
		/// </summary>
		/// <param name="buffer">The buffer.</param>
		/// <param name="offset">The offset.</param>
		/// <param name="count">The count.</param>
		// Token: 0x060009A9 RID: 2473 RVA: 0x0000262A File Offset: 0x0000082A
		public void Write(byte[] buffer, int offset, int count)
		{
		}
	}
}
