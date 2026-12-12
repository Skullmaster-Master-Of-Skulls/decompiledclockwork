using System;

namespace System.IO.Compression
{
	// Token: 0x0200042F RID: 1071
	internal class GZipFormatter : IFileFormatWriter
	{
		// Token: 0x0600281C RID: 10268 RVA: 0x000B8327 File Offset: 0x000B6527
		internal GZipFormatter()
			: this(3)
		{
		}

		// Token: 0x0600281D RID: 10269 RVA: 0x000B8330 File Offset: 0x000B6530
		internal GZipFormatter(int compressionLevel)
		{
			if (compressionLevel == 10)
			{
				this.headerBytes[8] = 2;
			}
		}

		// Token: 0x0600281E RID: 10270 RVA: 0x000B835E File Offset: 0x000B655E
		public byte[] GetHeader()
		{
			return this.headerBytes;
		}

		// Token: 0x0600281F RID: 10271 RVA: 0x000B8368 File Offset: 0x000B6568
		public void UpdateWithBytesRead(byte[] buffer, int offset, int bytesToCopy)
		{
			this._crc32 = Crc32Helper.UpdateCrc32(this._crc32, buffer, offset, bytesToCopy);
			long num = this._inputStreamSizeModulo + (long)((ulong)bytesToCopy);
			if (num >= 4294967296L)
			{
				num %= 4294967296L;
			}
			this._inputStreamSizeModulo = num;
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x000B83B4 File Offset: 0x000B65B4
		public byte[] GetFooter()
		{
			byte[] array = new byte[8];
			this.WriteUInt32(array, this._crc32, 0);
			this.WriteUInt32(array, (uint)this._inputStreamSizeModulo, 4);
			return array;
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x000B83E6 File Offset: 0x000B65E6
		internal void WriteUInt32(byte[] b, uint value, int startIndex)
		{
			b[startIndex] = (byte)value;
			b[startIndex + 1] = (byte)(value >> 8);
			b[startIndex + 2] = (byte)(value >> 16);
			b[startIndex + 3] = (byte)(value >> 24);
		}

		// Token: 0x040021CC RID: 8652
		private byte[] headerBytes = new byte[] { 31, 139, 8, 0, 0, 0, 0, 0, 4, 0 };

		// Token: 0x040021CD RID: 8653
		private uint _crc32;

		// Token: 0x040021CE RID: 8654
		private long _inputStreamSizeModulo;
	}
}
