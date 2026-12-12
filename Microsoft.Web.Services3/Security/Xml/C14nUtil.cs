using System;
using System.Xml;

namespace Microsoft.Web.Services3.Security.Xml
{
	// Token: 0x02000278 RID: 632
	internal class C14nUtil
	{
		// Token: 0x06001224 RID: 4644 RVA: 0x0004FD01 File Offset: 0x0004ED01
		public static bool IsDefaultNamespaceNode(XmlAttribute a)
		{
			return a.Prefix.Length == 0 && a.LocalName.Equals("xmlns");
		}

		// Token: 0x06001225 RID: 4645 RVA: 0x0004FD22 File Offset: 0x0004ED22
		public static bool IsEmptyDefaultNamespaceNode(XmlAttribute a)
		{
			return C14nUtil.IsDefaultNamespaceNode(a) && a.Value.Length == 0;
		}

		// Token: 0x06001226 RID: 4646 RVA: 0x0004FD3C File Offset: 0x0004ED3C
		public static bool IsEmptyDefaultNamespaceDeclaration(string prefix, string value)
		{
			return prefix.Length == 0 && value.Length == 0;
		}

		// Token: 0x06001227 RID: 4647 RVA: 0x0004FD54 File Offset: 0x0004ED54
		public static bool IsNamespaceNode(XmlAttribute a, ref string prefix, ref string value)
		{
			if (a.Prefix == "xmlns")
			{
				prefix = a.LocalName;
				value = a.Value;
				return true;
			}
			if (a.Prefix.Length == 0 && a.LocalName == "xmlns")
			{
				prefix = string.Empty;
				value = a.Value;
				return true;
			}
			return false;
		}

		// Token: 0x06001228 RID: 4648 RVA: 0x0004FDB6 File Offset: 0x0004EDB6
		public static bool IsNamespaceNode(string prefix, string localName, out string nsPrefix)
		{
			if (prefix == "xmlns")
			{
				nsPrefix = localName;
				return true;
			}
			if (prefix.Length == 0 && localName == "xmlns")
			{
				nsPrefix = string.Empty;
				return true;
			}
			nsPrefix = null;
			return false;
		}

		// Token: 0x06001229 RID: 4649 RVA: 0x0004FDEC File Offset: 0x0004EDEC
		public static bool IsXmlPrefixDeclaration(string prefix, string value)
		{
			return prefix == "xml" && value == "http://www.w3.org/XML/1998/namespace";
		}

		// Token: 0x0600122A RID: 4650 RVA: 0x0004FE08 File Offset: 0x0004EE08
		public static string[] TokenizeString(string s)
		{
			if (s == null)
			{
				return null;
			}
			string[] array = s.Split(null);
			int num = 0;
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i];
				if (text == "#default")
				{
					array[num++] = string.Empty;
				}
				else if (array[i].Length > 0)
				{
					array[num++] = text;
				}
			}
			if (num == array.Length)
			{
				return array;
			}
			string[] array2 = new string[num];
			Array.Copy(array, array2, num);
			return array2;
		}

		// Token: 0x04000AF8 RID: 2808
		public const string NamespaceUrlForXmlPrefix = "http://www.w3.org/XML/1998/namespace";
	}
}
