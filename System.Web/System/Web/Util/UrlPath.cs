using System;
using System.Collections;
using System.IO;
using System.Text;

namespace System.Web.Util
{
	// Token: 0x02000228 RID: 552
	internal static class UrlPath
	{
		// Token: 0x06001A45 RID: 6725 RVA: 0x000523CC File Offset: 0x000505CC
		internal static bool IsRooted(string basepath)
		{
			return string.IsNullOrEmpty(basepath) || basepath[0] == '/' || basepath[0] == '\\';
		}

		// Token: 0x06001A46 RID: 6726 RVA: 0x000523F0 File Offset: 0x000505F0
		private static bool HasScheme(string virtualPath)
		{
			int num = virtualPath.IndexOf(':');
			if (num == -1)
			{
				return false;
			}
			int num2 = virtualPath.IndexOf('/');
			return num2 == -1 || num < num2;
		}

		// Token: 0x06001A47 RID: 6727 RVA: 0x0005241F File Offset: 0x0005061F
		internal static bool IsRelativeUrl(string virtualPath)
		{
			return !UrlPath.HasScheme(virtualPath) && !UrlPath.IsRooted(virtualPath);
		}

		// Token: 0x06001A48 RID: 6728 RVA: 0x00052434 File Offset: 0x00050634
		internal static bool IsAppRelativePath(string path)
		{
			if (path == null)
			{
				return false;
			}
			int length = path.Length;
			return length != 0 && path[0] == '~' && (length == 1 || path[1] == '\\' || path[1] == '/');
		}

		// Token: 0x06001A49 RID: 6729 RVA: 0x0005247D File Offset: 0x0005067D
		internal static bool IsValidVirtualPathWithoutProtocol(string path)
		{
			return path != null && !UrlPath.HasScheme(path);
		}

		// Token: 0x06001A4A RID: 6730 RVA: 0x00052490 File Offset: 0x00050690
		internal static string GetDirectory(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				throw new ArgumentException(SR.GetString("Empty_path_has_no_directory"));
			}
			if (path[0] != '/' && path[0] != '~')
			{
				throw new ArgumentException(SR.GetString("Path_must_be_rooted", new object[] { path }));
			}
			if (path.Length == 1)
			{
				return path;
			}
			int num = path.LastIndexOf('/');
			if (num < 0)
			{
				throw new ArgumentException(SR.GetString("Path_must_be_rooted", new object[] { path }));
			}
			return path.Substring(0, num + 1);
		}

		// Token: 0x06001A4B RID: 6731 RVA: 0x00052521 File Offset: 0x00050721
		private static bool IsDirectorySeparatorChar(char ch)
		{
			return ch == '\\' || ch == '/';
		}

		// Token: 0x06001A4C RID: 6732 RVA: 0x0005252F File Offset: 0x0005072F
		internal static bool IsAbsolutePhysicalPath(string path)
		{
			return path != null && path.Length >= 3 && ((path[1] == ':' && UrlPath.IsDirectorySeparatorChar(path[2])) || UrlPath.IsUncSharePath(path));
		}

		// Token: 0x06001A4D RID: 6733 RVA: 0x00052560 File Offset: 0x00050760
		internal static bool IsUncSharePath(string path)
		{
			return path.Length > 2 && UrlPath.IsDirectorySeparatorChar(path[0]) && UrlPath.IsDirectorySeparatorChar(path[1]);
		}

		// Token: 0x06001A4E RID: 6734 RVA: 0x0005258C File Offset: 0x0005078C
		internal static void CheckValidVirtualPath(string path)
		{
			if (UrlPath.IsAbsolutePhysicalPath(path))
			{
				throw new HttpException(SR.GetString("Physical_path_not_allowed", new object[] { path }));
			}
			int num = path.IndexOf('?');
			if (num >= 0)
			{
				path = path.Substring(0, num);
			}
			if (UrlPath.HasScheme(path))
			{
				throw new HttpException(SR.GetString("Invalid_vpath", new object[] { path }));
			}
		}

		// Token: 0x06001A4F RID: 6735 RVA: 0x000525F4 File Offset: 0x000507F4
		private static string Combine(string appPath, string basepath, string relative)
		{
			if (string.IsNullOrEmpty(relative))
			{
				throw new ArgumentNullException("relative");
			}
			if (string.IsNullOrEmpty(basepath))
			{
				throw new ArgumentNullException("basepath");
			}
			if (basepath[0] == '~' && basepath.Length == 1)
			{
				basepath = "~/";
			}
			else
			{
				int num = basepath.LastIndexOf('/');
				if (num < basepath.Length - 1)
				{
					basepath = basepath.Substring(0, num + 1);
				}
			}
			UrlPath.CheckValidVirtualPath(relative);
			string text;
			if (UrlPath.IsRooted(relative))
			{
				text = relative;
			}
			else
			{
				if (relative.Length == 1 && relative[0] == '~')
				{
					return appPath;
				}
				if (UrlPath.IsAppRelativePath(relative))
				{
					if (appPath.Length > 1)
					{
						text = appPath + "/" + relative.Substring(2);
					}
					else
					{
						text = "/" + relative.Substring(2);
					}
				}
				else
				{
					text = UrlPath.SimpleCombine(basepath, relative);
				}
			}
			return UrlPath.Reduce(text);
		}

		// Token: 0x06001A50 RID: 6736 RVA: 0x000526D4 File Offset: 0x000508D4
		internal static string Combine(string basepath, string relative)
		{
			return UrlPath.Combine(HttpRuntime.AppDomainAppVirtualPathString, basepath, relative);
		}

		// Token: 0x06001A51 RID: 6737 RVA: 0x000526E2 File Offset: 0x000508E2
		internal static string SimpleCombine(string basepath, string relative)
		{
			if (UrlPath.HasTrailingSlash(basepath))
			{
				return basepath + relative;
			}
			return basepath + "/" + relative;
		}

		// Token: 0x06001A52 RID: 6738 RVA: 0x00052700 File Offset: 0x00050900
		internal static string Reduce(string path)
		{
			string text = null;
			if (path != null)
			{
				int num = path.IndexOf('?');
				if (num >= 0)
				{
					text = path.Substring(num);
					path = path.Substring(0, num);
				}
			}
			path = UrlPath.FixVirtualPathSlashes(path);
			path = UrlPath.ReduceVirtualPath(path);
			if (text == null)
			{
				return path;
			}
			return path + text;
		}

		// Token: 0x06001A53 RID: 6739 RVA: 0x00052750 File Offset: 0x00050950
		internal static string ReduceVirtualPath(string path)
		{
			int length = path.Length;
			int num = 0;
			for (;;)
			{
				num = path.IndexOf('.', num);
				if (num < 0)
				{
					break;
				}
				if ((num == 0 || path[num - 1] == '/') && (num + 1 == length || path[num + 1] == '/' || (path[num + 1] == '.' && (num + 2 == length || path[num + 2] == '/'))))
				{
					goto IL_0062;
				}
				num++;
			}
			return path;
			IL_0062:
			ArrayList arrayList = new ArrayList();
			StringBuilder stringBuilder = new StringBuilder();
			num = 0;
			for (;;)
			{
				int num2 = num;
				num = path.IndexOf('/', num2 + 1);
				if (num < 0)
				{
					num = length;
				}
				if (num - num2 <= 3 && (num < 1 || path[num - 1] == '.') && (num2 + 1 >= length || path[num2 + 1] == '.'))
				{
					if (num - num2 == 3)
					{
						if (arrayList.Count == 0)
						{
							break;
						}
						if (arrayList.Count == 1 && UrlPath.IsAppRelativePath(path))
						{
							goto Block_14;
						}
						stringBuilder.Length = (int)arrayList[arrayList.Count - 1];
						arrayList.RemoveRange(arrayList.Count - 1, 1);
					}
				}
				else
				{
					arrayList.Add(stringBuilder.Length);
					stringBuilder.Append(path, num2, num - num2);
				}
				if (num == length)
				{
					goto Block_15;
				}
			}
			throw new HttpException(SR.GetString("Cannot_exit_up_top_directory"));
			Block_14:
			return UrlPath.ReduceVirtualPath(UrlPath.MakeVirtualPathAppAbsolute(path));
			Block_15:
			string text = stringBuilder.ToString();
			if (text.Length == 0)
			{
				if (length > 0 && path[0] == '/')
				{
					text = "/";
				}
				else
				{
					text = ".";
				}
			}
			return text;
		}

		// Token: 0x06001A54 RID: 6740 RVA: 0x000528D4 File Offset: 0x00050AD4
		internal static string FixVirtualPathSlashes(string virtualPath)
		{
			virtualPath = virtualPath.Replace('\\', '/');
			for (;;)
			{
				string text = virtualPath.Replace("//", "/");
				if (text == virtualPath)
				{
					break;
				}
				virtualPath = text;
			}
			return virtualPath;
		}

		// Token: 0x06001A55 RID: 6741 RVA: 0x00052908 File Offset: 0x00050B08
		internal static string MakeRelative(string from, string to)
		{
			from = UrlPath.MakeVirtualPathAppAbsolute(from);
			to = UrlPath.MakeVirtualPathAppAbsolute(to);
			if (!UrlPath.IsRooted(from))
			{
				throw new ArgumentException(SR.GetString("Path_must_be_rooted", new object[] { from }));
			}
			if (!UrlPath.IsRooted(to))
			{
				throw new ArgumentException(SR.GetString("Path_must_be_rooted", new object[] { to }));
			}
			string text = null;
			if (to != null)
			{
				int num = to.IndexOf('?');
				if (num >= 0)
				{
					text = to.Substring(num);
					to = to.Substring(0, num);
				}
			}
			Uri uri = new Uri("file://foo" + from);
			Uri uri2 = new Uri("file://foo" + to);
			string text2;
			if (uri.Equals(uri2))
			{
				int num2 = to.LastIndexOfAny(UrlPath.s_slashChars);
				if (num2 >= 0)
				{
					if (num2 == to.Length - 1)
					{
						text2 = "./";
					}
					else
					{
						text2 = to.Substring(num2 + 1);
					}
				}
				else
				{
					text2 = to;
				}
			}
			else
			{
				text2 = uri.MakeRelative(uri2);
			}
			return text2 + text + uri2.Fragment;
		}

		// Token: 0x06001A56 RID: 6742 RVA: 0x00052A08 File Offset: 0x00050C08
		internal static string GetDirectoryOrRootName(string path)
		{
			string text = Path.GetDirectoryName(path);
			if (text == null)
			{
				text = Path.GetPathRoot(path);
			}
			return text;
		}

		// Token: 0x06001A57 RID: 6743 RVA: 0x00052A28 File Offset: 0x00050C28
		internal static string GetFileName(string virtualPath)
		{
			if (virtualPath != null)
			{
				int length = virtualPath.Length;
				int num = length;
				while (--num >= 0)
				{
					char c = virtualPath[num];
					if (c == '/')
					{
						return virtualPath.Substring(num + 1, length - num - 1);
					}
				}
			}
			return virtualPath;
		}

		// Token: 0x06001A58 RID: 6744 RVA: 0x00052A68 File Offset: 0x00050C68
		internal static string GetFileNameWithoutExtension(string virtualPath)
		{
			virtualPath = UrlPath.GetFileName(virtualPath);
			if (virtualPath == null)
			{
				return null;
			}
			int num;
			if ((num = virtualPath.LastIndexOf('.')) == -1)
			{
				return virtualPath;
			}
			return virtualPath.Substring(0, num);
		}

		// Token: 0x06001A59 RID: 6745 RVA: 0x00052A9C File Offset: 0x00050C9C
		internal static string GetExtension(string virtualPath)
		{
			if (virtualPath == null)
			{
				return null;
			}
			int length = virtualPath.Length;
			int num = length;
			while (--num >= 0)
			{
				char c = virtualPath[num];
				if (c == '.')
				{
					if (num != length - 1)
					{
						return virtualPath.Substring(num, length - num);
					}
					return string.Empty;
				}
				else if (c == '/')
				{
					break;
				}
			}
			return string.Empty;
		}

		// Token: 0x06001A5A RID: 6746 RVA: 0x00052AEF File Offset: 0x00050CEF
		internal static bool HasTrailingSlash(string virtualPath)
		{
			return virtualPath[virtualPath.Length - 1] == '/';
		}

		// Token: 0x06001A5B RID: 6747 RVA: 0x00052B04 File Offset: 0x00050D04
		internal static string AppendSlashToPathIfNeeded(string path)
		{
			if (path == null)
			{
				return null;
			}
			int length = path.Length;
			if (length == 0)
			{
				return path;
			}
			if (path[length - 1] != '/')
			{
				path += "/";
			}
			return path;
		}

		// Token: 0x06001A5C RID: 6748 RVA: 0x00052B40 File Offset: 0x00050D40
		internal static string RemoveSlashFromPathIfNeeded(string path)
		{
			if (string.IsNullOrEmpty(path))
			{
				return null;
			}
			int length = path.Length;
			if (length <= 1 || path[length - 1] != '/')
			{
				return path;
			}
			return path.Substring(0, length - 1);
		}

		// Token: 0x06001A5D RID: 6749 RVA: 0x00052B7C File Offset: 0x00050D7C
		private static bool VirtualPathStartsWithVirtualPath(string virtualPath1, string virtualPath2)
		{
			if (virtualPath1 == null)
			{
				throw new ArgumentNullException("virtualPath1");
			}
			if (virtualPath2 == null)
			{
				throw new ArgumentNullException("virtualPath2");
			}
			if (!StringUtil.StringStartsWithIgnoreCase(virtualPath1, virtualPath2))
			{
				return false;
			}
			int length = virtualPath2.Length;
			return virtualPath1.Length == length || length == 1 || virtualPath2[length - 1] == '/' || virtualPath1[length] == '/';
		}

		// Token: 0x06001A5E RID: 6750 RVA: 0x00052BE5 File Offset: 0x00050DE5
		internal static bool VirtualPathStartsWithAppPath(string virtualPath)
		{
			return UrlPath.VirtualPathStartsWithVirtualPath(virtualPath, HttpRuntime.AppDomainAppVirtualPathString);
		}

		// Token: 0x06001A5F RID: 6751 RVA: 0x00052BF2 File Offset: 0x00050DF2
		internal static string MakeVirtualPathAppRelative(string virtualPath)
		{
			return UrlPath.MakeVirtualPathAppRelative(virtualPath, HttpRuntime.AppDomainAppVirtualPathString, false);
		}

		// Token: 0x06001A60 RID: 6752 RVA: 0x00052C00 File Offset: 0x00050E00
		internal static string MakeVirtualPathAppRelativeOrNull(string virtualPath)
		{
			return UrlPath.MakeVirtualPathAppRelative(virtualPath, HttpRuntime.AppDomainAppVirtualPathString, true);
		}

		// Token: 0x06001A61 RID: 6753 RVA: 0x00052C10 File Offset: 0x00050E10
		internal static string MakeVirtualPathAppRelative(string virtualPath, string applicationPath, bool nullIfNotInApp)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			int length = applicationPath.Length;
			int length2 = virtualPath.Length;
			if (length2 == length - 1 && StringUtil.StringStartsWithIgnoreCase(applicationPath, virtualPath))
			{
				return "~/";
			}
			if (!UrlPath.VirtualPathStartsWithVirtualPath(virtualPath, applicationPath))
			{
				if (nullIfNotInApp)
				{
					return null;
				}
				return virtualPath;
			}
			else
			{
				if (length2 == length)
				{
					return "~/";
				}
				if (length == 1)
				{
					return "~" + virtualPath;
				}
				return "~" + virtualPath.Substring(length - 1);
			}
		}

		// Token: 0x06001A62 RID: 6754 RVA: 0x00052C8B File Offset: 0x00050E8B
		internal static string MakeVirtualPathAppAbsolute(string virtualPath)
		{
			return UrlPath.MakeVirtualPathAppAbsolute(virtualPath, HttpRuntime.AppDomainAppVirtualPathString);
		}

		// Token: 0x06001A63 RID: 6755 RVA: 0x00052C98 File Offset: 0x00050E98
		internal static string MakeVirtualPathAppAbsolute(string virtualPath, string applicationPath)
		{
			if (virtualPath.Length == 1 && virtualPath[0] == '~')
			{
				return applicationPath;
			}
			if (virtualPath.Length >= 2 && virtualPath[0] == '~' && (virtualPath[1] == '/' || virtualPath[1] == '\\'))
			{
				if (applicationPath.Length > 1)
				{
					return applicationPath + virtualPath.Substring(2);
				}
				return "/" + virtualPath.Substring(2);
			}
			else
			{
				if (!UrlPath.IsRooted(virtualPath))
				{
					throw new ArgumentOutOfRangeException("virtualPath");
				}
				return virtualPath;
			}
		}

		// Token: 0x06001A64 RID: 6756 RVA: 0x00052D24 File Offset: 0x00050F24
		internal static string MakeVirtualPathAppAbsoluteReduceAndCheck(string virtualPath)
		{
			if (virtualPath == null)
			{
				throw new ArgumentNullException("virtualPath");
			}
			string text = UrlPath.Reduce(UrlPath.MakeVirtualPathAppAbsolute(virtualPath));
			if (!UrlPath.VirtualPathStartsWithAppPath(text))
			{
				throw new ArgumentException(SR.GetString("Invalid_app_VirtualPath", new object[] { virtualPath }));
			}
			return text;
		}

		// Token: 0x06001A65 RID: 6757 RVA: 0x00052D70 File Offset: 0x00050F70
		internal static bool PathEndsWithExtraSlash(string path)
		{
			if (path == null)
			{
				return false;
			}
			int length = path.Length;
			return length != 0 && path[length - 1] == '\\' && (length != 3 || path[1] != ':');
		}

		// Token: 0x06001A66 RID: 6758 RVA: 0x00052DB0 File Offset: 0x00050FB0
		internal static bool PathIsDriveRoot(string path)
		{
			if (path != null)
			{
				int length = path.Length;
				if (length == 3 && path[1] == ':' && path[2] == '\\')
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06001A67 RID: 6759 RVA: 0x00052DE4 File Offset: 0x00050FE4
		internal static bool IsEqualOrSubpath(string path, string subpath)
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
			return num2 >= num && StringUtil.EqualsIgnoreCase(path, 0, subpath, 0, num) && (num2 <= num || subpath[num] == '/');
		}

		// Token: 0x06001A68 RID: 6760 RVA: 0x00052E5C File Offset: 0x0005105C
		internal static bool IsPathOnSameServer(string absUriOrLocalPath, Uri currentRequestUri)
		{
			Uri uri;
			if (!Uri.TryCreate(absUriOrLocalPath, UriKind.Absolute, out uri))
			{
				return AppSettings.AllowRelaxedRelativeUrl || ((UrlPath.IsRooted(absUriOrLocalPath) || UrlPath.IsRelativeUrl(absUriOrLocalPath)) && !absUriOrLocalPath.TrimStart(new char[] { ' ' }).StartsWith("//", StringComparison.Ordinal));
			}
			return uri.IsLoopback || string.Equals(currentRequestUri.Host, uri.Host, StringComparison.OrdinalIgnoreCase);
		}

		// Token: 0x0400181A RID: 6170
		internal const char appRelativeCharacter = '~';

		// Token: 0x0400181B RID: 6171
		internal const string appRelativeCharacterString = "~/";

		// Token: 0x0400181C RID: 6172
		private static char[] s_slashChars = new char[] { '\\', '/' };

		// Token: 0x0400181D RID: 6173
		private const string dummyProtocolAndServer = "file://foo";
	}
}
