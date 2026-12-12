using System;
using System.Collections;
using System.Text;

namespace System.Web.Security.AntiXss
{
	// Token: 0x02000617 RID: 1559
	internal static class CssEncoder
	{
		// Token: 0x06004DE0 RID: 19936 RVA: 0x0010E4D8 File Offset: 0x0010C6D8
		internal static string Encode(string input)
		{
			if (string.IsNullOrEmpty(input))
			{
				return input;
			}
			char[][] value = CssEncoder.characterValuesLazy.Value;
			StringBuilder outputStringBuilder = EncoderUtil.GetOutputStringBuilder(input.Length, 7);
			Utf16StringReader utf16StringReader = new Utf16StringReader(input);
			for (;;)
			{
				int num = utf16StringReader.ReadNextScalarValue();
				if (num < 0)
				{
					break;
				}
				if (num >= value.Length)
				{
					char[] array = SafeList.SlashThenSixDigitHexValueGenerator(num);
					outputStringBuilder.Append(array);
				}
				else if (value[num] != null)
				{
					char[] array2 = value[num];
					outputStringBuilder.Append(array2);
				}
				else
				{
					outputStringBuilder.Append((char)num);
				}
			}
			return outputStringBuilder.ToString();
		}

		// Token: 0x06004DE1 RID: 19937 RVA: 0x0010E55C File Offset: 0x0010C75C
		private static char[][] InitialiseSafeList()
		{
			char[][] array = SafeList.Generate(255, new SafeList.GenerateSafeValue(SafeList.SlashThenSixDigitHexValueGenerator));
			SafeList.PunchSafeList(ref array, CssEncoder.CssSafeList());
			return array;
		}

		// Token: 0x06004DE2 RID: 19938 RVA: 0x0010E58D File Offset: 0x0010C78D
		private static IEnumerable CssSafeList()
		{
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
			for (int i = 97; i <= 122; i = num + 1)
			{
				yield return i;
				num = i;
			}
			yield break;
		}

		// Token: 0x04002A35 RID: 10805
		private static Lazy<char[][]> characterValuesLazy = new Lazy<char[][]>(new Func<char[][]>(CssEncoder.InitialiseSafeList));
	}
}
