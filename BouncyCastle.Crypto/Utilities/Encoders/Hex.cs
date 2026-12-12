using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x0200062B RID: 1579
	public sealed class Hex
	{
		// Token: 0x060031CA RID: 12746 RVA: 0x0010C918 File Offset: 0x0010B918
		private Hex()
		{
		}

		// Token: 0x060031CB RID: 12747 RVA: 0x0010C92C File Offset: 0x0010B92C
		public static string ToHexString(byte[] data)
		{
			return Hex.ToHexString(data, 0, data.Length);
		}

		// Token: 0x060031CC RID: 12748 RVA: 0x0010C944 File Offset: 0x0010B944
		public static string ToHexString(byte[] data, int off, int length)
		{
			byte[] array = Hex.Encode(data, off, length);
			return Strings.FromAsciiByteArray(array);
		}

		// Token: 0x060031CD RID: 12749 RVA: 0x0010C960 File Offset: 0x0010B960
		public static byte[] Encode(byte[] data)
		{
			return Hex.Encode(data, 0, data.Length);
		}

		// Token: 0x060031CE RID: 12750 RVA: 0x0010C978 File Offset: 0x0010B978
		public static byte[] Encode(byte[] data, int off, int length)
		{
			MemoryStream memoryStream = new MemoryStream(length * 2);
			Hex.encoder.Encode(data, off, length, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x060031CF RID: 12751 RVA: 0x0010C9A4 File Offset: 0x0010B9A4
		public static int Encode(byte[] data, Stream outStream)
		{
			return Hex.encoder.Encode(data, 0, data.Length, outStream);
		}

		// Token: 0x060031D0 RID: 12752 RVA: 0x0010C9C4 File Offset: 0x0010B9C4
		public static int Encode(byte[] data, int off, int length, Stream outStream)
		{
			return Hex.encoder.Encode(data, off, length, outStream);
		}

		// Token: 0x060031D1 RID: 12753 RVA: 0x0010C9E0 File Offset: 0x0010B9E0
		public static byte[] Decode(byte[] data)
		{
			MemoryStream memoryStream = new MemoryStream((data.Length + 1) / 2);
			Hex.encoder.Decode(data, 0, data.Length, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x060031D2 RID: 12754 RVA: 0x0010CA14 File Offset: 0x0010BA14
		public static byte[] Decode(string data)
		{
			MemoryStream memoryStream = new MemoryStream((data.Length + 1) / 2);
			Hex.encoder.DecodeString(data, memoryStream);
			return memoryStream.ToArray();
		}

		// Token: 0x060031D3 RID: 12755 RVA: 0x0010CA44 File Offset: 0x0010BA44
		public static int Decode(string data, Stream outStream)
		{
			return Hex.encoder.DecodeString(data, outStream);
		}

		// Token: 0x04001842 RID: 6210
		private static readonly IEncoder encoder = new HexEncoder();
	}
}
