using System;
using System.Collections;
using System.Text;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000619 RID: 1561
	internal static class HtmlParameterEncoder
	{
		// Token: 0x06004DE4 RID: 19940 RVA: 0x0010E5AE File Offset: 0x0010C7AE
		internal static string QueryStringParameterEncode(string s, Encoding encoding)
		{
			return HtmlParameterEncoder.FormQueryEncode(s, encoding, EncodingType.QueryString);
		}

		// Token: 0x06004DE5 RID: 19941 RVA: 0x0010E5B8 File Offset: 0x0010C7B8
		internal static string FormStringParameterEncode(string s, Encoding encoding)
		{
			return HtmlParameterEncoder.FormQueryEncode(s, encoding, EncodingType.HtmlForm);
		}

		// Token: 0x06004DE6 RID: 19942 RVA: 0x0010E5C2 File Offset: 0x0010C7C2
		private static string FormQueryEncode(string s, Encoding encoding, EncodingType encodingType)
		{
			return HtmlParameterEncoder.FormQueryEncode(s, encoding, encodingType, HtmlParameterEncoder.characterValuesLazy);
		}

		// Token: 0x06004DE7 RID: 19943 RVA: 0x0010E5D4 File Offset: 0x0010C7D4
		private static string FormQueryEncode(string s, Encoding encoding, EncodingType encodingType, Lazy<char[][]> characterValuesLazy)
		{
			if (string.IsNullOrEmpty(s))
			{
				return s;
			}
			if (encoding == null)
			{
				throw new ArgumentNullException("encoding");
			}
			char[][] value = characterValuesLazy.Value;
			byte[] bytes = encoding.GetBytes(s.ToCharArray());
			char[] array = new char[bytes.Length * 3];
			int num = 0;
			foreach (byte b in bytes)
			{
				if (b == 0 || b == 32 || (int)b > value.Length || value[(int)b] != null)
				{
					char[] array2;
					if (b == 32)
					{
						if (encodingType != EncodingType.QueryString)
						{
							if (encodingType != EncodingType.HtmlForm)
							{
								throw new ArgumentOutOfRangeException("encodingType");
							}
							array2 = HtmlParameterEncoder.FormStringSpace;
						}
						else
						{
							array2 = HtmlParameterEncoder.QueryStringSpace;
						}
					}
					else
					{
						array2 = value[(int)b];
					}
					for (int j = 0; j < array2.Length; j++)
					{
						array[num++] = array2[j];
					}
				}
				else
				{
					array[num++] = (char)b;
				}
			}
			return new string(array, 0, num);
		}

		// Token: 0x06004DE8 RID: 19944 RVA: 0x0010E6B4 File Offset: 0x0010C8B4
		private static char[][] InitialiseSafeList()
		{
			char[][] array = SafeList.Generate(255, new SafeList.GenerateSafeValue(SafeList.PercentThenHexValueGenerator));
			SafeList.PunchSafeList(ref array, HtmlParameterEncoder.UrlParameterSafeList());
			return array;
		}

		// Token: 0x06004DE9 RID: 19945 RVA: 0x0010E6E5 File Offset: 0x0010C8E5
		private static IEnumerable UrlParameterSafeList()
		{
			yield return 45;
			yield return 46;
			int num;
			for (int i = 48; i <= 57; i = num + 1)
			{
				yield return i;
				num = i;
			}
			for (int i = 65; i <= 90; i = num + 1)
			{
				yield return i;
				num = i;
			}
			yield return 95;
			for (int i = 97; i <= 122; i = num + 1)
			{
				yield return i;
				num = i;
			}
			yield return 126;
			yield break;
		}

		// Token: 0x06004DEA RID: 19946 RVA: 0x0010E6EE File Offset: 0x0010C8EE
		internal static string UrlPathEncode(string s, Encoding encoding)
		{
			return HtmlParameterEncoder.FormQueryEncode(s, encoding, EncodingType.QueryString, HtmlParameterEncoder.pathCharacterValuesLazy);
		}

		// Token: 0x06004DEB RID: 19947 RVA: 0x0010E700 File Offset: 0x0010C900
		private static char[][] InitialisePathSafeList()
		{
			char[][] array = SafeList.Generate(255, new SafeList.GenerateSafeValue(SafeList.PercentThenHexValueGenerator));
			SafeList.PunchSafeList(ref array, HtmlParameterEncoder.UrlPathSafeList());
			return array;
		}

		// Token: 0x06004DEC RID: 19948 RVA: 0x0010E731 File Offset: 0x0010C931
		private static IEnumerable UrlPathSafeList()
		{
			foreach (object obj in HtmlParameterEncoder.UrlParameterSafeList())
			{
				yield return obj;
			}
			IEnumerator enumerator = null;
			yield return 35;
			yield return 37;
			yield return 47;
			yield return 92;
			yield return 40;
			yield return 41;
			yield break;
			yield break;
		}

		// Token: 0x04002A39 RID: 10809
		private static readonly char[] QueryStringSpace = "%20".ToCharArray();

		// Token: 0x04002A3A RID: 10810
		private static readonly char[] FormStringSpace = "+".ToCharArray();

		// Token: 0x04002A3B RID: 10811
		private static Lazy<char[][]> characterValuesLazy = new Lazy<char[][]>(new Func<char[][]>(HtmlParameterEncoder.InitialiseSafeList));

		// Token: 0x04002A3C RID: 10812
		private static Lazy<char[][]> pathCharacterValuesLazy = new Lazy<char[][]>(new Func<char[][]>(HtmlParameterEncoder.InitialisePathSafeList));
	}
}
