using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Security;

namespace Org.BouncyCastle.Utilities
{
	// Token: 0x0200064F RID: 1615
	internal abstract class Platform
	{
		// Token: 0x06003303 RID: 13059 RVA: 0x00117AC4 File Offset: 0x00116AC4
		private static string GetNewLine()
		{
			return Environment.NewLine;
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x00117AD8 File Offset: 0x00116AD8
		internal static bool EqualsIgnoreCase(string a, string b)
		{
			return Platform.ToUpperInvariant(a) == Platform.ToUpperInvariant(b);
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x00117AF8 File Offset: 0x00116AF8
		internal static string GetEnvironmentVariable(string variable)
		{
			string text;
			try
			{
				text = Environment.GetEnvironmentVariable(variable);
			}
			catch (SecurityException)
			{
				text = null;
			}
			return text;
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x00117B30 File Offset: 0x00116B30
		internal static Exception CreateNotImplementedException(string message)
		{
			return new NotImplementedException(message);
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x00117B44 File Offset: 0x00116B44
		internal static IList CreateArrayList()
		{
			return new ArrayList();
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x00117B58 File Offset: 0x00116B58
		internal static IList CreateArrayList(int capacity)
		{
			return new ArrayList(capacity);
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x00117B6C File Offset: 0x00116B6C
		internal static IList CreateArrayList(ICollection collection)
		{
			return new ArrayList(collection);
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x00117B80 File Offset: 0x00116B80
		internal static IList CreateArrayList(IEnumerable collection)
		{
			ArrayList arrayList = new ArrayList();
			foreach (object obj in collection)
			{
				arrayList.Add(obj);
			}
			return arrayList;
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x00117BE4 File Offset: 0x00116BE4
		internal static IDictionary CreateHashtable()
		{
			return new Hashtable();
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x00117BF8 File Offset: 0x00116BF8
		internal static IDictionary CreateHashtable(int capacity)
		{
			return new Hashtable(capacity);
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x00117C0C File Offset: 0x00116C0C
		internal static IDictionary CreateHashtable(IDictionary dictionary)
		{
			return new Hashtable(dictionary);
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x00117C20 File Offset: 0x00116C20
		internal static string ToLowerInvariant(string s)
		{
			return s.ToLower(CultureInfo.InvariantCulture);
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x00117C38 File Offset: 0x00116C38
		internal static string ToUpperInvariant(string s)
		{
			return s.ToUpper(CultureInfo.InvariantCulture);
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x00117C50 File Offset: 0x00116C50
		internal static void Dispose(Stream s)
		{
			s.Close();
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x00117C64 File Offset: 0x00116C64
		internal static void Dispose(TextWriter t)
		{
			t.Close();
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x00117C78 File Offset: 0x00116C78
		internal static int IndexOf(string source, string value)
		{
			return Platform.InvariantCompareInfo.IndexOf(source, value, CompareOptions.Ordinal);
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x00117C98 File Offset: 0x00116C98
		internal static int LastIndexOf(string source, string value)
		{
			return Platform.InvariantCompareInfo.LastIndexOf(source, value, CompareOptions.Ordinal);
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x00117CB8 File Offset: 0x00116CB8
		internal static bool StartsWith(string source, string prefix)
		{
			return Platform.InvariantCompareInfo.IsPrefix(source, prefix, CompareOptions.Ordinal);
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x00117CD8 File Offset: 0x00116CD8
		internal static bool EndsWith(string source, string suffix)
		{
			return Platform.InvariantCompareInfo.IsSuffix(source, suffix, CompareOptions.Ordinal);
		}

		// Token: 0x06003316 RID: 13078 RVA: 0x00117CF8 File Offset: 0x00116CF8
		internal static string GetTypeName(object obj)
		{
			return obj.GetType().FullName;
		}

		// Token: 0x040019CC RID: 6604
		private static readonly CompareInfo InvariantCompareInfo = CultureInfo.InvariantCulture.CompareInfo;

		// Token: 0x040019CD RID: 6605
		internal static readonly string NewLine = Platform.GetNewLine();
	}
}
