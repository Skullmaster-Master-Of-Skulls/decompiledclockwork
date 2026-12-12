using System;
using System.IO;

namespace System.Configuration
{
	// Token: 0x0200009F RID: 159
	internal static class UrlPath
	{
		// Token: 0x06000642 RID: 1602 RVA: 0x0001D79C File Offset: 0x0001B99C
		internal static string GetDirectoryOrRootName(string path)
		{
			string text = Path.GetDirectoryName(path);
			if (text == null)
			{
				text = Path.GetPathRoot(path);
			}
			return text;
		}

		// Token: 0x06000643 RID: 1603 RVA: 0x0001D7BC File Offset: 0x0001B9BC
		internal static bool IsEqualOrSubdirectory(string dir, string subdir)
		{
			if (string.IsNullOrEmpty(dir))
			{
				return true;
			}
			if (string.IsNullOrEmpty(subdir))
			{
				return false;
			}
			int num = dir.Length;
			if (dir[num - 1] == '\\')
			{
				num--;
			}
			int num2 = subdir.Length;
			if (subdir[num2 - 1] == '\\')
			{
				num2--;
			}
			return num2 >= num && string.Compare(dir, 0, subdir, 0, num, StringComparison.OrdinalIgnoreCase) == 0 && (num2 <= num || subdir[num] == '\\');
		}

		// Token: 0x06000644 RID: 1604 RVA: 0x0001D834 File Offset: 0x0001BA34
		internal static bool IsEqualOrSubpath(string path, string subpath)
		{
			return UrlPath.IsEqualOrSubpathImpl(path, subpath, false);
		}

		// Token: 0x06000645 RID: 1605 RVA: 0x0001D83E File Offset: 0x0001BA3E
		internal static bool IsSubpath(string path, string subpath)
		{
			return UrlPath.IsEqualOrSubpathImpl(path, subpath, true);
		}

		// Token: 0x06000646 RID: 1606 RVA: 0x0001D848 File Offset: 0x0001BA48
		private static bool IsEqualOrSubpathImpl(string path, string subpath, bool excludeEqual)
		{
			if (string.IsNullOrEmpty(path))
			{
				return true;
			}
			if (string.IsNullOrEmpty(subpath))
			{
				return false;
			}
			int num = path.Length;
			if (path[num - 1] == '/')
			{
				num--;
			}
			int num2 = subpath.Length;
			if (subpath[num2 - 1] == '/')
			{
				num2--;
			}
			return num2 >= num && (!excludeEqual || num2 != num) && string.Compare(path, 0, subpath, 0, num, StringComparison.OrdinalIgnoreCase) == 0 && (num2 <= num || subpath[num] == '/');
		}

		// Token: 0x06000647 RID: 1607 RVA: 0x0001D8C9 File Offset: 0x0001BAC9
		private static bool IsDirectorySeparatorChar(char ch)
		{
			return ch == '\\' || ch == '/';
		}

		// Token: 0x06000648 RID: 1608 RVA: 0x0001D8D7 File Offset: 0x0001BAD7
		private static bool IsAbsoluteLocalPhysicalPath(string path)
		{
			return path != null && path.Length >= 3 && path[1] == ':' && UrlPath.IsDirectorySeparatorChar(path[2]);
		}

		// Token: 0x06000649 RID: 1609 RVA: 0x0001D900 File Offset: 0x0001BB00
		private static bool IsAbsoluteUNCPhysicalPath(string path)
		{
			return path != null && path.Length >= 3 && UrlPath.IsDirectorySeparatorChar(path[0]) && UrlPath.IsDirectorySeparatorChar(path[1]);
		}

		// Token: 0x0600064A RID: 1610 RVA: 0x0001D92C File Offset: 0x0001BB2C
		internal static string ConvertFileNameToUrl(string fileName)
		{
			string text;
			if (UrlPath.IsAbsoluteLocalPhysicalPath(fileName))
			{
				text = "file:///";
			}
			else
			{
				if (!UrlPath.IsAbsoluteUNCPhysicalPath(fileName))
				{
					throw ExceptionUtil.ParameterInvalid("filename");
				}
				text = "file:";
			}
			return text + fileName.Replace('\\', '/');
		}

		// Token: 0x04000364 RID: 868
		private const string FILE_URL_LOCAL = "file:///";

		// Token: 0x04000365 RID: 869
		private const string FILE_URL_UNC = "file:";
	}
}
