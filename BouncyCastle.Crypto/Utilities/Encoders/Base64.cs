using System;
using System.IO;

namespace Org.BouncyCastle.Utilities.Encoders
{
	// Token: 0x02000626 RID: 1574
	public sealed class Base64
	{
		// Token: 0x060031AE RID: 12718 RVA: 0x0010BE80 File Offset: 0x0010AE80
		private Base64()
		{
		}

		// Token: 0x060031AF RID: 12719 RVA: 0x0010BE94 File Offset: 0x0010AE94
		public static string ToBase64String(byte[] data)
		{
			return Convert.ToBase64String(data, 0, data.Length);
		}

		// Token: 0x060031B0 RID: 12720 RVA: 0x0010BEAC File Offset: 0x0010AEAC
		public static string ToBase64String(byte[] data, int off, int length)
		{
			return Convert.ToBase64String(data, off, length);
		}

		// Token: 0x060031B1 RID: 12721 RVA: 0x0010BEC4 File Offset: 0x0010AEC4
		public static byte[] Encode(byte[] data)
		{
			return Base64.Encode(data, 0, data.Length);
		}

		// Token: 0x060031B2 RID: 12722 RVA: 0x0010BEDC File Offset: 0x0010AEDC
		public static byte[] Encode(byte[] data, int off, int length)
		{
			string text = Convert.ToBase64String(data, off, length);
			return Strings.ToAsciiByteArray(text);
		}

		// Token: 0x060031B3 RID: 12723 RVA: 0x0010BEF8 File Offset: 0x0010AEF8
		public static int Encode(byte[] data, Stream outStream)
		{
			byte[] array = Base64.Encode(data);
			outStream.Write(array, 0, array.Length);
			return array.Length;
		}

		// Token: 0x060031B4 RID: 12724 RVA: 0x0010BF1C File Offset: 0x0010AF1C
		public static int Encode(byte[] data, int off, int length, Stream outStream)
		{
			byte[] array = Base64.Encode(data, off, length);
			outStream.Write(array, 0, array.Length);
			return array.Length;
		}

		// Token: 0x060031B5 RID: 12725 RVA: 0x0010BF40 File Offset: 0x0010AF40
		public static byte[] Decode(byte[] data)
		{
			string text = Strings.FromAsciiByteArray(data);
			return Convert.FromBase64String(text);
		}

		// Token: 0x060031B6 RID: 12726 RVA: 0x0010BF5C File Offset: 0x0010AF5C
		public static byte[] Decode(string data)
		{
			return Convert.FromBase64String(data);
		}

		// Token: 0x060031B7 RID: 12727 RVA: 0x0010BF70 File Offset: 0x0010AF70
		public static int Decode(string data, Stream outStream)
		{
			byte[] array = Base64.Decode(data);
			outStream.Write(array, 0, array.Length);
			return array.Length;
		}
	}
}
