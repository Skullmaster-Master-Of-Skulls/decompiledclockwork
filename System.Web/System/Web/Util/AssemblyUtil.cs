using System;
using System.Reflection;

namespace System.Web.Util
{
	// Token: 0x020001ED RID: 493
	internal static class AssemblyUtil
	{
		// Token: 0x060018AE RID: 6318 RVA: 0x0004C738 File Offset: 0x0004A938
		public static string GetAssemblyFileVersion(Assembly assembly)
		{
			AssemblyFileVersionAttribute[] array = (AssemblyFileVersionAttribute[])assembly.GetCustomAttributes(typeof(AssemblyFileVersionAttribute), false);
			string text;
			if (array.Length != 0)
			{
				text = array[0].Version;
				if (string.IsNullOrEmpty(text))
				{
					text = "0.0.0.0";
				}
			}
			else
			{
				text = "0.0.0.0";
			}
			return text;
		}

		// Token: 0x0400177C RID: 6012
		private const string _emptyFileVersion = "0.0.0.0";
	}
}
