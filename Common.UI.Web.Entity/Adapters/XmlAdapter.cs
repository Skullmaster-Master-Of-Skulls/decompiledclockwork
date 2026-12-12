using System;
using System.Collections.Generic;
using System.Xml.Linq;

namespace TechnoPro.Common.UI.Web.Entity.Adapters
{
	// Token: 0x0200005A RID: 90
	public static class XmlAdapter
	{
		// Token: 0x06000283 RID: 643 RVA: 0x00006080 File Offset: 0x00004280
		public static IList<int> ParseIntList(this string s)
		{
			string[] array = s.Split(new char[] { ',' });
			List<int> list = new List<int>();
			foreach (string text in array)
			{
				int num;
				bool flag = int.TryParse(text, out num);
				if (flag)
				{
					bool flag2 = !list.Contains(num);
					if (flag2)
					{
						list.Add(num);
					}
				}
			}
			return list;
		}

		// Token: 0x06000284 RID: 644 RVA: 0x000060F0 File Offset: 0x000042F0
		public static IList<string> ParseStringList(this string s)
		{
			string[] array = s.Split(new char[] { ',' });
			List<string> list = new List<string>();
			foreach (string text in array)
			{
				string text2 = text.Trim();
				bool flag = text2.Length > 0 && !list.Contains(text2);
				if (flag)
				{
					list.Add(text2);
				}
			}
			return list;
		}

		// Token: 0x06000285 RID: 645 RVA: 0x00006168 File Offset: 0x00004368
		public static int GetIntFromAttribute(this XElement element, int defaultValue = 0)
		{
			bool flag = element == null;
			int num;
			if (flag)
			{
				num = defaultValue;
			}
			else
			{
				int num2;
				bool flag2 = !int.TryParse(element.Value, out num2);
				if (flag2)
				{
					num = defaultValue;
				}
				else
				{
					num = num2;
				}
			}
			return num;
		}

		// Token: 0x06000286 RID: 646 RVA: 0x000061A0 File Offset: 0x000043A0
		public static int GetIntFromAttribute(this XElement element, string attributeName, int defaultValue = 0)
		{
			bool flag = element == null;
			int num;
			if (flag)
			{
				num = defaultValue;
			}
			else
			{
				XAttribute xattribute = element.Attribute(attributeName);
				bool flag2 = xattribute == null || string.IsNullOrEmpty(xattribute.Value);
				if (flag2)
				{
					num = defaultValue;
				}
				else
				{
					int num2;
					bool flag3 = !int.TryParse(element.Value, out num2);
					if (flag3)
					{
						num = defaultValue;
					}
					else
					{
						num = num2;
					}
				}
			}
			return num;
		}
	}
}
