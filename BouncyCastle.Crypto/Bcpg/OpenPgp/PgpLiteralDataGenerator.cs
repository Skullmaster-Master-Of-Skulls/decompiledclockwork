using System;
using System.IO;
using Org.BouncyCastle.Utilities;
using Org.BouncyCastle.Utilities.Date;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x0200059C RID: 1436
	public class PgpLiteralDataGenerator : IStreamGenerator
	{
		// Token: 0x06002CB3 RID: 11443 RVA: 0x000EBBDC File Offset: 0x000EABDC
		public PgpLiteralDataGenerator()
		{
		}

		// Token: 0x06002CB4 RID: 11444 RVA: 0x000EBBF0 File Offset: 0x000EABF0
		public PgpLiteralDataGenerator(bool oldFormat)
		{
			this.oldFormat = oldFormat;
		}

		// Token: 0x06002CB5 RID: 11445 RVA: 0x000EBC0C File Offset: 0x000EAC0C
		private void WriteHeader(BcpgOutputStream outStr, char format, byte[] encName, long modificationTime)
		{
			outStr.Write(new byte[]
			{
				(byte)format,
				(byte)encName.Length
			});
			outStr.Write(encName);
			long num = modificationTime / 1000L;
			outStr.Write(new byte[]
			{
				(byte)(num >> 24),
				(byte)(num >> 16),
				(byte)(num >> 8),
				(byte)num
			});
		}

		// Token: 0x06002CB6 RID: 11446 RVA: 0x000EBC70 File Offset: 0x000EAC70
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
			byte[] array = Strings.ToUtf8ByteArray(name);
			this.pkOut = new BcpgOutputStream(outStr, PacketTag.LiteralData, length + 2L + (long)array.Length + 4L, this.oldFormat);
			this.WriteHeader(this.pkOut, format, array, num);
			return new WrappedGeneratorStream(this, this.pkOut);
		}

		// Token: 0x06002CB7 RID: 11447 RVA: 0x000EBCEC File Offset: 0x000EACEC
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
			byte[] array = Strings.ToUtf8ByteArray(name);
			this.pkOut = new BcpgOutputStream(outStr, PacketTag.LiteralData, buffer);
			this.WriteHeader(this.pkOut, format, array, num);
			return new WrappedGeneratorStream(this, this.pkOut);
		}

		// Token: 0x06002CB8 RID: 11448 RVA: 0x000EBD54 File Offset: 0x000EAD54
		public Stream Open(Stream outStr, char format, FileInfo file)
		{
			return this.Open(outStr, format, file.Name, file.Length, file.LastWriteTime);
		}

		// Token: 0x06002CB9 RID: 11449 RVA: 0x000EBD7C File Offset: 0x000EAD7C
		public void Close()
		{
			if (this.pkOut != null)
			{
				this.pkOut.Finish();
				this.pkOut.Flush();
				this.pkOut = null;
			}
		}

		// Token: 0x04001688 RID: 5768
		public const char Binary = 'b';

		// Token: 0x04001689 RID: 5769
		public const char Text = 't';

		// Token: 0x0400168A RID: 5770
		public const char Utf8 = 'u';

		// Token: 0x0400168B RID: 5771
		public const string Console = "_CONSOLE";

		// Token: 0x0400168C RID: 5772
		private BcpgOutputStream pkOut;

		// Token: 0x0400168D RID: 5773
		private bool oldFormat;
	}
}
