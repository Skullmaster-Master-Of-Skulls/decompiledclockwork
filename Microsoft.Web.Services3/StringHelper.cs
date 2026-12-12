using System;
using System.Text;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000050 RID: 80
	internal class StringHelper
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x0000BC23 File Offset: 0x0000AC23
		private StringHelper()
		{
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000BC2B File Offset: 0x0000AC2B
		internal static string EscapeString(string s)
		{
			return StringHelper.EscapeStringInternal(s, new UTF8Encoding());
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000BC38 File Offset: 0x0000AC38
		internal static string EscapeString(string s, Encoding e)
		{
			return StringHelper.EscapeStringInternal(s, (e == null) ? new UTF8Encoding() : e);
		}

		// Token: 0x060002F7 RID: 759 RVA: 0x0000BC4B File Offset: 0x0000AC4B
		internal static string UnEscapeString(string s)
		{
			return StringHelper.UnEscapeStringInternal(s, new UTF8Encoding());
		}

		// Token: 0x060002F8 RID: 760 RVA: 0x0000BC58 File Offset: 0x0000AC58
		private static string EscapeStringInternal(string s, Encoding e)
		{
			if (s == null)
			{
				return null;
			}
			byte[] bytes = e.GetBytes(s);
			StringBuilder stringBuilder = new StringBuilder(bytes.Length);
			foreach (byte b in bytes)
			{
				char c = (char)b;
				if (b > 127 || b < 32 || c == '%')
				{
					StringHelper.HexEscape8(stringBuilder, c);
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}

		// Token: 0x060002F9 RID: 761 RVA: 0x0000BCBC File Offset: 0x0000ACBC
		private static string UnEscapeStringInternal(string s, Encoding e)
		{
			if (s == null)
			{
				return null;
			}
			byte[] array = new byte[s.Length];
			int num = 0;
			int i = 0;
			while (i < s.Length)
			{
				array[num++] = Convert.ToByte(Uri.HexUnescape(s, ref i));
			}
			byte[] array2 = new byte[num];
			Array.Copy(array, 0, array2, 0, num);
			return e.GetString(array2);
		}

		// Token: 0x060002FA RID: 762 RVA: 0x0000BD15 File Offset: 0x0000AD15
		private static void HexEscape8(StringBuilder sb, char c)
		{
			sb.Append('%');
			sb.Append(StringHelper.HexUpperChars[(int)((c >> 4) & '\u000f')]);
			sb.Append(StringHelper.HexUpperChars[(int)(c & '\u000f')]);
		}

		// Token: 0x040003CE RID: 974
		private const int Max16BitUtf8SequenceLength = 4;

		// Token: 0x040003CF RID: 975
		internal static readonly char[] HexUpperChars = new char[]
		{
			'0', '1', '2', '3', '4', '5', '6', '7', '8', '9',
			'A', 'B', 'C', 'D', 'E', 'F'
		};
	}
}
