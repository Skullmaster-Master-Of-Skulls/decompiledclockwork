using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x0200062F RID: 1583
	public class UrlBase64
	{
		// Token: 0x060031E5 RID: 12773 RVA: 0x0010CEA8 File Offset: 0x0010BEA8
		public static byte[] Encode(byte[] data)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				UrlBase64.encoder.Encode(data, 0, data.Length, memoryStream);
			}
			catch (IOException ex)
			{
				throw new Exception("exception encoding URL safe base64 string: " + ex.Message, ex);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x060031E6 RID: 12774 RVA: 0x0010CF08 File Offset: 0x0010BF08
		public static int Encode(byte[] data, Stream outStr)
		{
			return UrlBase64.encoder.Encode(data, 0, data.Length, outStr);
		}

		// Token: 0x060031E7 RID: 12775 RVA: 0x0010CF28 File Offset: 0x0010BF28
		public static byte[] Decode(byte[] data)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				UrlBase64.encoder.Decode(data, 0, data.Length, memoryStream);
			}
			catch (IOException ex)
			{
				throw new Exception("exception decoding URL safe base64 string: " + ex.Message, ex);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x060031E8 RID: 12776 RVA: 0x0010CF88 File Offset: 0x0010BF88
		public static int Decode(byte[] data, Stream outStr)
		{
			return UrlBase64.encoder.Decode(data, 0, data.Length, outStr);
		}

		// Token: 0x060031E9 RID: 12777 RVA: 0x0010CFA8 File Offset: 0x0010BFA8
		public static byte[] Decode(string data)
		{
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				UrlBase64.encoder.DecodeString(data, memoryStream);
			}
			catch (IOException ex)
			{
				throw new Exception("exception decoding URL safe base64 string: " + ex.Message, ex);
			}
			return memoryStream.ToArray();
		}

		// Token: 0x060031EA RID: 12778 RVA: 0x0010D004 File Offset: 0x0010C004
		public static int Decode(string data, Stream outStr)
		{
			return UrlBase64.encoder.DecodeString(data, outStr);
		}

		// Token: 0x04001846 RID: 6214
		private static readonly IEncoder encoder = new UrlBase64Encoder();
	}
}
