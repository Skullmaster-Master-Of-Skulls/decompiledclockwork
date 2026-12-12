using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Web.Util
{
	// Token: 0x020001FF RID: 511
	internal class FileUtil
	{
		// Token: 0x06001917 RID: 6423 RVA: 0x000030B5 File Offset: 0x000012B5
		private FileUtil()
		{
		}

		// Token: 0x06001918 RID: 6424 RVA: 0x0004D994 File Offset: 0x0004BB94
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.Read)]
		internal static bool FileExists(string filename)
		{
			bool flag = false;
			try
			{
				flag = File.Exists(filename);
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x06001919 RID: 6425 RVA: 0x0004D9C0 File Offset: 0x0004BBC0
		internal static string GetFirstExistingDirectory(string appRoot, string fileName)
		{
			if (FileUtil.IsBeneathAppRoot(appRoot, fileName))
			{
				string text = appRoot;
				for (;;)
				{
					int num = fileName.IndexOf(Path.DirectorySeparatorChar, text.Length + 1);
					if (num <= -1)
					{
						break;
					}
					string text2 = fileName.Substring(0, num);
					if (!FileUtil.DirectoryExists(text2, false))
					{
						break;
					}
					text = text2;
				}
				return text;
			}
			return null;
		}

		// Token: 0x0600191A RID: 6426 RVA: 0x0004DA09 File Offset: 0x0004BC09
		internal static bool IsBeneathAppRoot(string appRoot, string filePath)
		{
			return filePath.Length > appRoot.Length + 1 && filePath.IndexOf(appRoot, StringComparison.OrdinalIgnoreCase) > -1 && filePath[appRoot.Length] == Path.DirectorySeparatorChar;
		}

		// Token: 0x0600191B RID: 6427 RVA: 0x0004DA3C File Offset: 0x0004BC3C
		internal static string RemoveTrailingDirectoryBackSlash(string path)
		{
			if (path == null)
			{
				return null;
			}
			int length = path.Length;
			if (length > 3 && path[length - 1] == '\\')
			{
				path = path.Substring(0, length - 1);
			}
			return path;
		}

		// Token: 0x0600191C RID: 6428 RVA: 0x0004DA74 File Offset: 0x0004BC74
		internal static string TruncatePathIfNeeded(string path, int reservedLength)
		{
			int num = FileUtil._maxPathLength - reservedLength;
			if (path.Length > num)
			{
				path = path.Substring(0, num - 13) + path.GetHashCode().ToString(CultureInfo.InvariantCulture);
			}
			return path;
		}

		// Token: 0x0600191D RID: 6429 RVA: 0x0004DAB8 File Offset: 0x0004BCB8
		internal static string FixUpPhysicalDirectory(string dir)
		{
			if (dir == null)
			{
				return null;
			}
			dir = Path.GetFullPath(dir);
			if (!StringUtil.StringEndsWith(dir, "\\"))
			{
				dir += "\\";
			}
			return dir;
		}

		// Token: 0x0600191E RID: 6430 RVA: 0x0004DAE2 File Offset: 0x0004BCE2
		internal static void CheckSuspiciousPhysicalPath(string physicalPath)
		{
			if (FileUtil.IsSuspiciousPhysicalPath(physicalPath))
			{
				throw new HttpException(404, string.Empty);
			}
		}

		// Token: 0x0600191F RID: 6431 RVA: 0x0004DAFC File Offset: 0x0004BCFC
		internal static bool IsSuspiciousPhysicalPath(string physicalPath)
		{
			bool flag;
			if (!FileUtil.IsSuspiciousPhysicalPath(physicalPath, out flag))
			{
				return false;
			}
			if (!flag)
			{
				return true;
			}
			if (physicalPath.IndexOf('/') >= 0)
			{
				return true;
			}
			string text = "\\..";
			int num = physicalPath.IndexOf(text, StringComparison.Ordinal);
			if (num >= 0 && (physicalPath.Length == num + text.Length || physicalPath[num + text.Length] == '\\'))
			{
				return true;
			}
			for (int i = physicalPath.LastIndexOf('\\'); i >= 0; i = physicalPath.LastIndexOf('\\', i - 1))
			{
				string text2 = physicalPath.Substring(0, i);
				if (!FileUtil.IsSuspiciousPhysicalPath(text2, out flag))
				{
					return false;
				}
				if (!flag)
				{
					return true;
				}
			}
			return true;
		}

		// Token: 0x06001920 RID: 6432 RVA: 0x0004DB98 File Offset: 0x0004BD98
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		internal static bool IsSuspiciousPhysicalPath(string physicalPath, out bool pathTooLong)
		{
			if (physicalPath != null && (physicalPath.Length > FileUtil._maxPathLength || physicalPath.IndexOfAny(FileUtil.s_invalidPathChars) != -1 || (physicalPath.Length > 0 && physicalPath[0] == ':') || (physicalPath.Length > 2 && physicalPath.IndexOf(':', 2) > 0)))
			{
				pathTooLong = true;
				return true;
			}
			bool flag;
			try
			{
				flag = !string.IsNullOrEmpty(physicalPath) && string.Compare(physicalPath, Path.GetFullPath(physicalPath), StringComparison.OrdinalIgnoreCase) != 0;
				pathTooLong = false;
			}
			catch (PathTooLongException)
			{
				flag = true;
				pathTooLong = true;
			}
			catch (NotSupportedException)
			{
				flag = true;
				pathTooLong = true;
			}
			catch (ArgumentException)
			{
				flag = true;
				pathTooLong = true;
			}
			return flag;
		}

		// Token: 0x06001921 RID: 6433 RVA: 0x0004DC54 File Offset: 0x0004BE54
		private static bool HasInvalidLastChar(string physicalPath)
		{
			if (string.IsNullOrEmpty(physicalPath))
			{
				return false;
			}
			char c = physicalPath[physicalPath.Length - 1];
			return c == ' ' || c == '.';
		}

		// Token: 0x06001922 RID: 6434 RVA: 0x0004DC88 File Offset: 0x0004BE88
		internal static bool DirectoryExists(string dirname)
		{
			bool flag = false;
			dirname = FileUtil.RemoveTrailingDirectoryBackSlash(dirname);
			if (FileUtil.HasInvalidLastChar(dirname))
			{
				return false;
			}
			try
			{
				flag = Directory.Exists(dirname);
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x06001923 RID: 6435 RVA: 0x0004DCC8 File Offset: 0x0004BEC8
		internal static bool DirectoryAccessible(string dirname)
		{
			bool flag = false;
			dirname = FileUtil.RemoveTrailingDirectoryBackSlash(dirname);
			if (FileUtil.HasInvalidLastChar(dirname))
			{
				return false;
			}
			try
			{
				flag = new DirectoryInfo(dirname).Exists;
			}
			catch
			{
			}
			return flag;
		}

		// Token: 0x06001924 RID: 6436 RVA: 0x0004DD0C File Offset: 0x0004BF0C
		internal static bool IsValidDirectoryName(string name)
		{
			return !string.IsNullOrEmpty(name) && name.IndexOfAny(FileUtil._invalidFileNameChars, 0) == -1 && !name.Equals(".") && !name.Equals("..");
		}

		// Token: 0x06001925 RID: 6437 RVA: 0x0004DD48 File Offset: 0x0004BF48
		internal static void PhysicalPathStatus(string physicalPath, bool directoryExistsOnError, bool fileExistsOnError, out bool exists, out bool isDirectory)
		{
			exists = false;
			isDirectory = true;
			if (string.IsNullOrEmpty(physicalPath))
			{
				return;
			}
			using (new ApplicationImpersonationContext())
			{
				UnsafeNativeMethods.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA;
				bool fileAttributesEx = UnsafeNativeMethods.GetFileAttributesEx(physicalPath, 0, out win32_FILE_ATTRIBUTE_DATA);
				if (fileAttributesEx)
				{
					exists = true;
					isDirectory = (win32_FILE_ATTRIBUTE_DATA.fileAttributes & 16) == 16;
					if (isDirectory && FileUtil.HasInvalidLastChar(physicalPath))
					{
						exists = false;
					}
				}
				else if (directoryExistsOnError || fileExistsOnError)
				{
					int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
					if (hrforLastWin32Error != -2147024894 && hrforLastWin32Error != -2147024893)
					{
						exists = true;
						isDirectory = directoryExistsOnError;
					}
				}
			}
		}

		// Token: 0x06001926 RID: 6438 RVA: 0x0004DDDC File Offset: 0x0004BFDC
		internal static bool DirectoryExists(string filename, bool trueOnError)
		{
			filename = FileUtil.RemoveTrailingDirectoryBackSlash(filename);
			if (FileUtil.HasInvalidLastChar(filename))
			{
				return false;
			}
			UnsafeNativeMethods.WIN32_FILE_ATTRIBUTE_DATA win32_FILE_ATTRIBUTE_DATA;
			bool fileAttributesEx = UnsafeNativeMethods.GetFileAttributesEx(filename, 0, out win32_FILE_ATTRIBUTE_DATA);
			if (fileAttributesEx)
			{
				return (win32_FILE_ATTRIBUTE_DATA.fileAttributes & 16) == 16;
			}
			if (!trueOnError)
			{
				return false;
			}
			int hrforLastWin32Error = Marshal.GetHRForLastWin32Error();
			return hrforLastWin32Error != -2147024894 && hrforLastWin32Error != -2147024893;
		}

		// Token: 0x040017AB RID: 6059
		private static int _maxPathLength = 259;

		// Token: 0x040017AC RID: 6060
		private static readonly char[] s_invalidPathChars = Path.GetInvalidPathChars();

		// Token: 0x040017AD RID: 6061
		private static char[] _invalidFileNameChars = Path.GetInvalidFileNameChars();
	}
}
