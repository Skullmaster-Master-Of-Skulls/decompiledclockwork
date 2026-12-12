using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	/// <remarks>Class for producing literal data packets.</remarks>
	// Token: 0x02000608 RID: 1544
	public class PgpLiteralDataGenerator : IStreamGenerator
	{
		// Token: 0x0600349C RID: 13468 RVA: 0x00147950 File Offset: 0x00146950
		public PgpLiteralDataGenerator()
		{
		}

		/// <summary>
		/// Generates literal data objects in the old format.
		/// This is important if you need compatibility with PGP 2.6.x.
		/// </summary>
		/// <param name="oldFormat">If true, uses old format.</param>
		// Token: 0x0600349D RID: 13469 RVA: 0x00147958 File Offset: 0x00146958
		public PgpLiteralDataGenerator(bool oldFormat)
		{
			this.oldFormat = oldFormat;
		}

		// Token: 0x0600349E RID: 13470 RVA: 0x00147968 File Offset: 0x00146968
		private void WriteHeader(BcpgOutputStream outStr, char format, string name, long modificationTime)
		{
			byte[] array = Strings.ToUtf8ByteArray(name);
			outStr.Write(new byte[]
			{
				(byte)format,
				(byte)array.Length
			});
			outStr.Write(array);
			long num = modificationTime / 1000L;
			outStr.Write(new byte[]
			{
				(byte)(num >> 24),
				(byte)(num >> 16),
				(byte)(num >> 8),
				(byte)num
			});
		}

		/// <summary>
		/// <p>
		/// Open a literal data packet, returning a stream to store the data inside the packet.
		/// </p>
		/// <p>
		/// The stream created can be closed off by either calling Close()
		/// on the stream or Close() on the generator. Closing the returned
		/// stream does not close off the Stream parameter <c>outStr</c>.
		/// </p>
		/// </summary>
		/// <param name="outStr">The stream we want the packet in.</param>
		/// <param name="format">The format we are using.</param>
		/// <param name="name">The name of the 'file'.</param>
		/// <param name="length">The length of the data we will write.</param>
		/// <param name="modificationTime">The time of last modification we want stored.</param>
		// Token: 0x0600349F RID: 13471 RVA: 0x001479D4 File Offset: 0x001469D4
		public Stream Open(Stream outStr, char format, string name, long length, DateTime modificationTime)
		{
			if (this.pkOut != null)
			{
				throw new InvalidOperationException("generator already in open state");
			}
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			long num = DateTimeUtilities.DateTimeToUnixMs(modificationTime);
			this.pkOut = new BcpgOutputStream(outStr, PacketTag.LiteralData, length + 2L + (long)name.Length + 4L, this.oldFormat);
			this.WriteHeader(this.pkOut, format, name, num);
			return new WrappedGeneratorStream(this, this.pkOut);
		}

		/// <summary>
		/// <p>
		/// Open a literal data packet, returning a stream to store the data inside the packet,
		/// as an indefinite length stream. The stream is written out as a series of partial
		/// packets with a chunk size determined by the size of the passed in buffer.
		/// </p>
		/// <p>
		/// The stream created can be closed off by either calling Close()
		/// on the stream or Close() on the generator. Closing the returned
		/// stream does not close off the Stream parameter <c>outStr</c>.
		/// </p>
		/// <p>
		/// <b>Note</b>: if the buffer is not a power of 2 in length only the largest power of 2
		/// bytes worth of the buffer will be used.</p>
		/// </summary>
		/// <param name="outStr">The stream we want the packet in.</param>
		/// <param name="format">The format we are using.</param>
		/// <param name="name">The name of the 'file'.</param>
		/// <param name="modificationTime">The time of last modification we want stored.</param>
		/// <param name="buffer">The buffer to use for collecting data to put into chunks.</param>
		// Token: 0x060034A0 RID: 13472 RVA: 0x00147A4C File Offset: 0x00146A4C
		public Stream Open(Stream outStr, char format, string name, DateTime modificationTime, byte[] buffer)
		{
			if (this.pkOut != null)
			{
				throw new InvalidOperationException("generator already in open state");
			}
			if (outStr == null)
			{
				throw new ArgumentNullException("outStr");
			}
			long num = DateTimeUtilities.DateTimeToUnixMs(modificationTime);
			this.pkOut = new BcpgOutputStream(outStr, PacketTag.LiteralData, buffer);
			this.WriteHeader(this.pkOut, format, name, num);
			return new WrappedGeneratorStream(this, this.pkOut);
		}

		/// <summary>
		/// <p>
		/// Open a literal data packet for the passed in <c>FileInfo</c> object, returning
		/// an output stream for saving the file contents.
		/// </p>
		/// <p>
		/// The stream created can be closed off by either calling Close()
		/// on the stream or Close() on the generator. Closing the returned
		/// stream does not close off the Stream parameter <c>outStr</c>.
		/// </p>
		/// </summary>
		/// <param name="outStr">The stream we want the packet in.</param>
		/// <param name="format">The format we are using.</param>
		/// <param name="file">The <c>FileInfo</c> object containg the packet details.</param>
		// Token: 0x060034A1 RID: 13473 RVA: 0x00147AAD File Offset: 0x00146AAD
		public Stream Open(Stream outStr, char format, FileInfo file)
		{
			return this.Open(outStr, format, file.Name, file.Length, file.LastWriteTime);
		}

		/// <summary>
		/// Close the literal data packet - this is equivalent to calling Close()
		/// on the stream returned by the Open() method.
		/// </summary>
		// Token: 0x060034A2 RID: 13474 RVA: 0x00147AC9 File Offset: 0x00146AC9
		public void Close()
		{
			if (this.pkOut != null)
			{
				this.pkOut.Finish();
				this.pkOut.Flush();
				this.pkOut = null;
			}
		}

		// Token: 0x04002359 RID: 9049
		public const char Binary = 'b';

		// Token: 0x0400235A RID: 9050
		public const char Text = 't';

		/// <summary>The special name indicating a "for your eyes only" packet.</summary>
		// Token: 0x0400235B RID: 9051
		public const string Console = "_CONSOLE";

		// Token: 0x0400235C RID: 9052
		private BcpgOutputStream pkOut;

		// Token: 0x0400235D RID: 9053
		private bool oldFormat;
	}
}
