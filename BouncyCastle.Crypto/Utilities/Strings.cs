using System;
using System.Text;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x02000650 RID: 1616
	public abstract class Strings
	{
		// Token: 0x06003319 RID: 13081 RVA: 0x00117D4C File Offset: 0x00116D4C
		internal static bool IsOneOf(string s, params string[] candidates)
		{
			foreach (string text in candidates)
			{
				if (s == text)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x0600331A RID: 13082 RVA: 0x00117D80 File Offset: 0x00116D80
		public static string FromByteArray(byte[] bs)
		{
			char[] array = new char[bs.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToChar(bs[i]);
			}
			return new string(array);
		}

		// Token: 0x0600331B RID: 13083 RVA: 0x00117DB8 File Offset: 0x00116DB8
		public static byte[] ToByteArray(char[] cs)
		{
			byte[] array = new byte[cs.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(cs[i]);
			}
			return array;
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x00117DE8 File Offset: 0x00116DE8
		public static byte[] ToByteArray(string s)
		{
			byte[] array = new byte[s.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = Convert.ToByte(s[i]);
			}
			return array;
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x00117E20 File Offset: 0x00116E20
		public static string FromAsciiByteArray(byte[] bytes)
		{
			return Encoding.ASCII.GetString(bytes, 0, bytes.Length);
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x00117E3C File Offset: 0x00116E3C
		public static byte[] ToAsciiByteArray(char[] cs)
		{
			return Encoding.ASCII.GetBytes(cs);
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x00117E54 File Offset: 0x00116E54
		public static byte[] ToAsciiByteArray(string s)
		{
			return Encoding.ASCII.GetBytes(s);
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x00117E6C File Offset: 0x00116E6C
		public static string FromUtf8ByteArray(byte[] bytes)
		{
			return Encoding.UTF8.GetString(bytes, 0, bytes.Length);
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x00117E88 File Offset: 0x00116E88
		public static byte[] ToUtf8ByteArray(char[] cs)
		{
			return Encoding.UTF8.GetBytes(cs);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x00117EA0 File Offset: 0x00116EA0
		public static byte[] ToUtf8ByteArray(string s)
		{
			return Encoding.UTF8.GetBytes(s);
		}
	}
}
