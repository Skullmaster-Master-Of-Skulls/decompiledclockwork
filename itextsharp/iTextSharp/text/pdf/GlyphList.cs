using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.util;

namespace iTextSharp.text.pdf
{
	// Token: 0x0200063E RID: 1598
	public class GlyphList
	{
		// Token: 0x0600360F RID: 13839 RVA: 0x0014F85C File Offset: 0x0014E85C
		static GlyphList()
		{
			Stream stream = null;
			try
			{
				stream = BaseFont.GetResourceStream("iTextSharp.text.pdf.fonts.glyphlist.txt");
				if (stream == null)
				{
					string text = "glyphlist.txt not found as resource.";
					throw new Exception(text);
				}
				byte[] array = new byte[1024];
				MemoryStream memoryStream = new MemoryStream();
				for (;;)
				{
					int num = stream.Read(array, 0, array.Length);
					if (num == 0)
					{
						break;
					}
					memoryStream.Write(array, 0, num);
				}
				stream.Close();
				stream = null;
				string text2 = PdfEncodings.ConvertToString(memoryStream.ToArray(), null);
				StringTokenizer stringTokenizer = new StringTokenizer(text2, "\r\n");
				while (stringTokenizer.HasMoreTokens())
				{
					string text3 = stringTokenizer.NextToken();
					if (!text3.StartsWith("#"))
					{
						StringTokenizer stringTokenizer2 = new StringTokenizer(text3, " ;\r\n\t\f");
						if (stringTokenizer2.HasMoreTokens())
						{
							string text4 = stringTokenizer2.NextToken();
							if (stringTokenizer2.HasMoreTokens())
							{
								string text5 = stringTokenizer2.NextToken();
								int num2 = int.Parse(text5, NumberStyles.HexNumber);
								GlyphList.unicode2names[num2] = text4;
								GlyphList.names2unicode[text4] = new int[] { num2 };
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				Console.Error.WriteLine("glyphlist.txt loading error: " + ex.Message);
			}
			finally
			{
				if (stream != null)
				{
					try
					{
						stream.Close();
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x06003610 RID: 13840 RVA: 0x0014FA04 File Offset: 0x0014EA04
		public static int[] NameToUnicode(string name)
		{
			int[] array;
			GlyphList.names2unicode.TryGetValue(name, out array);
			return array;
		}

		// Token: 0x06003611 RID: 13841 RVA: 0x0014FA20 File Offset: 0x0014EA20
		public static string UnicodeToName(int num)
		{
			string text;
			GlyphList.unicode2names.TryGetValue(num, out text);
			return text;
		}

		// Token: 0x04002450 RID: 9296
		private static Dictionary<int, string> unicode2names = new Dictionary<int, string>();

		// Token: 0x04002451 RID: 9297
		private static Dictionary<string, int[]> names2unicode = new Dictionary<string, int[]>();
	}
}
