using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace System.Web.Util
{
	// Token: 0x02000229 RID: 553
	internal class VersionInfo
	{
		// Token: 0x06001A6A RID: 6762 RVA: 0x000030B5 File Offset: 0x000012B5
		private VersionInfo()
		{
		}

		// Token: 0x06001A6B RID: 6763 RVA: 0x00052EE4 File Offset: 0x000510E4
		[FileIOPermission(SecurityAction.Assert, Unrestricted = true)]
		internal static string GetFileVersion(string filename)
		{
			string text;
			try
			{
				FileVersionInfo versionInfo = FileVersionInfo.GetVersionInfo(filename);
				text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}.{2}.{3}", new object[] { versionInfo.FileMajorPart, versionInfo.FileMinorPart, versionInfo.FileBuildPart, versionInfo.FilePrivatePart });
			}
			catch
			{
				text = string.Empty;
			}
			return text;
		}

		// Token: 0x06001A6C RID: 6764 RVA: 0x00052F64 File Offset: 0x00051164
		internal static string GetLoadedModuleFileName(string module)
		{
			IntPtr moduleHandle = UnsafeNativeMethods.GetModuleHandle(module);
			if (moduleHandle == IntPtr.Zero)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder(256);
			if (UnsafeNativeMethods.GetModuleFileName(moduleHandle, stringBuilder, 256) == 0)
			{
				return null;
			}
			string text = stringBuilder.ToString();
			if (StringUtil.StringStartsWith(text, "\\\\?\\"))
			{
				text = text.Substring(4);
			}
			return text;
		}

		// Token: 0x06001A6D RID: 6765 RVA: 0x00052FC0 File Offset: 0x000511C0
		internal static string GetLoadedModuleVersion(string module)
		{
			string loadedModuleFileName = VersionInfo.GetLoadedModuleFileName(module);
			if (loadedModuleFileName == null)
			{
				return null;
			}
			return VersionInfo.GetFileVersion(loadedModuleFileName);
		}

		// Token: 0x17000774 RID: 1908
		// (get) Token: 0x06001A6E RID: 6766 RVA: 0x00052FDF File Offset: 0x000511DF
		internal static string SystemWebVersion
		{
			get
			{
				return "4.0.30319.42000";
			}
		}

		// Token: 0x17000775 RID: 1909
		// (get) Token: 0x06001A6F RID: 6767 RVA: 0x00052FE8 File Offset: 0x000511E8
		internal static string EngineVersion
		{
			get
			{
				if (VersionInfo._engineVersion == null)
				{
					object @lock = VersionInfo._lock;
					lock (@lock)
					{
						if (VersionInfo._engineVersion == null)
						{
							VersionInfo._engineVersion = VersionInfo.GetLoadedModuleVersion("webengine4.dll");
						}
					}
				}
				return VersionInfo._engineVersion;
			}
		}

		// Token: 0x17000776 RID: 1910
		// (get) Token: 0x06001A70 RID: 6768 RVA: 0x00053044 File Offset: 0x00051244
		internal static string ClrVersion
		{
			get
			{
				if (VersionInfo._mscoreeVersion == null)
				{
					object @lock = VersionInfo._lock;
					lock (@lock)
					{
						if (VersionInfo._mscoreeVersion == null)
						{
							VersionInfo._mscoreeVersion = RuntimeEnvironment.GetSystemVersion().Substring(1);
						}
					}
				}
				return VersionInfo._mscoreeVersion;
			}
		}

		// Token: 0x17000777 RID: 1911
		// (get) Token: 0x06001A71 RID: 6769 RVA: 0x000530A0 File Offset: 0x000512A0
		internal static string ExeName
		{
			get
			{
				if (VersionInfo._exeName == null)
				{
					object @lock = VersionInfo._lock;
					lock (@lock)
					{
						if (VersionInfo._exeName == null)
						{
							string text = VersionInfo.GetLoadedModuleFileName(null);
							if (text == null)
							{
								text = string.Empty;
							}
							int num = text.LastIndexOf('\\');
							if (num >= 0)
							{
								text = text.Substring(num + 1);
							}
							num = text.LastIndexOf('.');
							if (num >= 0)
							{
								text = text.Substring(0, num);
							}
							VersionInfo._exeName = text.ToLower(CultureInfo.InvariantCulture);
						}
					}
				}
				return VersionInfo._exeName;
			}
		}

		// Token: 0x0400181E RID: 6174
		private static string _engineVersion;

		// Token: 0x0400181F RID: 6175
		private static string _mscoreeVersion;

		// Token: 0x04001820 RID: 6176
		private static string _exeName;

		// Token: 0x04001821 RID: 6177
		private static object _lock = new object();
	}
}
