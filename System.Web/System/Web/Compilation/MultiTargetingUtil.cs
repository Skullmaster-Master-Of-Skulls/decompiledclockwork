using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Runtime.Versioning;
using System.Security.Permissions;
using System.Web.Configuration;
using Microsoft.Build.Utilities;
using Microsoft.CSharp;
using Microsoft.VisualBasic;
using Microsoft.Win32;

namespace System.Web.Compilation
{
	// Token: 0x0200084B RID: 2123
	internal class MultiTargetingUtil
	{
		// Token: 0x17001C5C RID: 7260
		// (get) Token: 0x060064B7 RID: 25783 RVA: 0x001609AB File Offset: 0x0015EBAB
		// (set) Token: 0x060064B8 RID: 25784 RVA: 0x001609B7 File Offset: 0x0015EBB7
		internal static FrameworkName TargetFrameworkName
		{
			get
			{
				MultiTargetingUtil.EnsureFrameworkNamesInitialized();
				return MultiTargetingUtil.s_targetFrameworkName;
			}
			set
			{
				MultiTargetingUtil.s_targetFrameworkName = value;
			}
		}

		// Token: 0x17001C5D RID: 7261
		// (get) Token: 0x060064B9 RID: 25785 RVA: 0x001609BF File Offset: 0x0015EBBF
		internal static FrameworkName LatestFrameworkName
		{
			get
			{
				MultiTargetingUtil.EnsureFrameworkNamesInitialized();
				return MultiTargetingUtil.s_latestFrameworkName;
			}
		}

		// Token: 0x17001C5E RID: 7262
		// (get) Token: 0x060064BA RID: 25786 RVA: 0x001609CB File Offset: 0x0015EBCB
		internal static List<FrameworkName> KnownFrameworkNames
		{
			get
			{
				MultiTargetingUtil.EnsureFrameworkNamesInitialized();
				return MultiTargetingUtil.s_knownFrameworkNames;
			}
		}

		// Token: 0x060064BB RID: 25787 RVA: 0x001609D8 File Offset: 0x0015EBD8
		internal static void EnsureFrameworkNamesInitialized()
		{
			if (MultiTargetingUtil.s_targetFrameworkName == null)
			{
				object obj = MultiTargetingUtil.s_targetFrameworkNameLock;
				lock (obj)
				{
					if (MultiTargetingUtil.s_targetFrameworkName == null)
					{
						MultiTargetingUtil.InitializeKnownAndLatestFrameworkNames();
						MultiTargetingUtil.InitializeTargetFrameworkName();
					}
				}
			}
		}

		// Token: 0x060064BC RID: 25788 RVA: 0x00160A38 File Offset: 0x0015EC38
		private static void InitializeKnownAndLatestFrameworkNames()
		{
			IList<string> supportedTargetFrameworks = ToolLocationHelper.GetSupportedTargetFrameworks();
			Version version = null;
			MultiTargetingUtil.s_knownFrameworkNames = new List<FrameworkName>();
			foreach (string text in supportedTargetFrameworks)
			{
				FrameworkName frameworkName = new FrameworkName(text);
				MultiTargetingUtil.s_knownFrameworkNames.Add(frameworkName);
				Version frameworkNameVersion = MultiTargetingUtil.GetFrameworkNameVersion(frameworkName);
				if (MultiTargetingUtil.s_latestFrameworkName == null || version < frameworkNameVersion)
				{
					MultiTargetingUtil.s_latestFrameworkName = frameworkName;
					version = frameworkNameVersion;
				}
			}
		}

		// Token: 0x17001C5F RID: 7263
		// (get) Token: 0x060064BD RID: 25789 RVA: 0x00160ACC File Offset: 0x0015ECCC
		internal static string ConfigTargetFrameworkMoniker
		{
			get
			{
				if (!MultiTargetingUtil.s_initializedConfigTargetFrameworkMoniker)
				{
					object obj = MultiTargetingUtil.s_configTargetFrameworkMonikerLock;
					lock (obj)
					{
						if (!MultiTargetingUtil.s_initializedConfigTargetFrameworkMoniker)
						{
							RuntimeConfig appConfig = RuntimeConfig.GetAppConfig();
							CompilationSection compilation = appConfig.Compilation;
							string text = compilation.TargetFramework;
							if (text != null)
							{
								text = text.Trim();
							}
							MultiTargetingUtil.s_configTargetFrameworkMoniker = text;
							MultiTargetingUtil.s_initializedConfigTargetFrameworkMoniker = true;
						}
					}
				}
				return MultiTargetingUtil.s_configTargetFrameworkMoniker;
			}
		}

		// Token: 0x060064BE RID: 25790 RVA: 0x00160B48 File Offset: 0x0015ED48
		private static void InitializeTargetFrameworkName()
		{
			string configTargetFrameworkMoniker = MultiTargetingUtil.ConfigTargetFrameworkMoniker;
			if (!MultiTargetingUtil.WebConfigExists)
			{
				MultiTargetingUtil.s_targetFrameworkName = MultiTargetingUtil.FrameworkNameV40;
				MultiTargetingUtil.ValidateCompilerVersionFor40AndAbove();
				return;
			}
			if (configTargetFrameworkMoniker != null)
			{
				MultiTargetingUtil.InitializeTargetFrameworkNameFor40AndAbove(configTargetFrameworkMoniker);
				return;
			}
			if (BuildManagerHost.SupportsMultiTargeting)
			{
				MultiTargetingUtil.InitializeTargetFrameworkNameFor20Or35();
				return;
			}
			MultiTargetingUtil.s_targetFrameworkName = MultiTargetingUtil.FrameworkNameV40;
		}

		// Token: 0x060064BF RID: 25791 RVA: 0x00160B94 File Offset: 0x0015ED94
		private static void ValidateTargetFrameworkMoniker(string targetFrameworkMoniker)
		{
			CompilationSection compilation = RuntimeConfig.GetAppConfig().Compilation;
			int lineNumber = compilation.ElementInformation.LineNumber;
			string source = compilation.ElementInformation.Source;
			try
			{
				string text = targetFrameworkMoniker;
				Version version = MultiTargetingUtil.GetVersion(targetFrameworkMoniker);
				if (version != null)
				{
					text = ".NETFramework,Version=v" + text;
				}
				MultiTargetingUtil.s_targetFrameworkName = MultiTargetingUtil.CreateFrameworkName(text);
			}
			catch (ArgumentException ex)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_target_framework_version", new object[]
				{
					MultiTargetingUtil.s_configTargetFrameworkAttributeName,
					targetFrameworkMoniker,
					ex.Message
				}), source, lineNumber);
			}
			Version frameworkNameVersion = MultiTargetingUtil.GetFrameworkNameVersion(MultiTargetingUtil.s_targetFrameworkName);
			if (frameworkNameVersion < MultiTargetingUtil.Version40)
			{
				throw new ConfigurationErrorsException(SR.GetString("Invalid_lower_target_version", new object[] { MultiTargetingUtil.s_configTargetFrameworkAttributeName }), source, lineNumber);
			}
			Version frameworkNameVersion2 = MultiTargetingUtil.GetFrameworkNameVersion(MultiTargetingUtil.LatestFrameworkName);
			if (frameworkNameVersion2 != null && frameworkNameVersion2 >= frameworkNameVersion)
			{
				return;
			}
			int major = frameworkNameVersion.Major;
			Version installedTargetVersion = MultiTargetingUtil.GetInstalledTargetVersion(major);
			if (installedTargetVersion != null && installedTargetVersion >= frameworkNameVersion)
			{
				return;
			}
			if (MultiTargetingUtil.IsSupportedVersion(MultiTargetingUtil.s_targetFrameworkName))
			{
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Invalid_higher_target_version", new object[] { MultiTargetingUtil.s_configTargetFrameworkAttributeName }), source, lineNumber);
		}

		// Token: 0x060064C0 RID: 25792 RVA: 0x00160CE0 File Offset: 0x0015EEE0
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		private static Version GetInstalledTargetVersion(int majorVersion)
		{
			string text = "HKEY_LOCAL_MACHINE\\SOFTWARE\\Microsoft\\NET Framework Setup\\NDP\\v" + majorVersion.ToString() + "\\Full";
			try
			{
				object value = Registry.GetValue(text, "TargetVersion", null);
				string text2 = value as string;
				if (!string.IsNullOrEmpty(text2))
				{
					return new Version(text2);
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x060064C1 RID: 25793 RVA: 0x00160D48 File Offset: 0x0015EF48
		[RegistryPermission(SecurityAction.Assert, Unrestricted = true)]
		private static bool IsSupportedVersion(FrameworkName frameworkName)
		{
			try
			{
				FrameworkName frameworkName2 = new FrameworkName(frameworkName.Identifier, frameworkName.Version);
				Version version = Environment.Version;
				string text = string.Concat(new string[]
				{
					version.Major.ToString(),
					".",
					version.Minor.ToString(),
					".",
					version.Build.ToString()
				});
				string text2 = "SOFTWARE\\Microsoft\\.NETFramework\\v" + text + "\\SKUs";
				RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(text2);
				foreach (string text3 in registryKey.GetSubKeyNames())
				{
					try
					{
						FrameworkName frameworkName3 = MultiTargetingUtil.CreateFrameworkName(text3);
						FrameworkName frameworkName4 = new FrameworkName(frameworkName3.Identifier, frameworkName3.Version);
						if (string.Equals(frameworkName2.FullName, frameworkName4.FullName, StringComparison.OrdinalIgnoreCase))
						{
							return true;
						}
					}
					catch
					{
					}
				}
			}
			catch
			{
			}
			return false;
		}

		// Token: 0x17001C60 RID: 7264
		// (get) Token: 0x060064C2 RID: 25794 RVA: 0x00160E64 File Offset: 0x0015F064
		private static bool WebConfigExists
		{
			get
			{
				VirtualPath appDomainAppVirtualPathObject = HttpRuntime.AppDomainAppVirtualPathObject;
				if (appDomainAppVirtualPathObject != null)
				{
					string text = appDomainAppVirtualPathObject.SimpleCombine("web.config").MapPath();
					return File.Exists(text);
				}
				return false;
			}
		}

		// Token: 0x060064C3 RID: 25795 RVA: 0x00160E9C File Offset: 0x0015F09C
		private static string GetCompilerVersionFor20Or35()
		{
			string text = MultiTargetingUtil.GetCSharpCompilerVersion();
			string text2 = MultiTargetingUtil.GetVisualBasicCompilerVersion();
			text = MultiTargetingUtil.ReplaceCompilerVersionFor20Or35(text);
			text2 = MultiTargetingUtil.ReplaceCompilerVersionFor20Or35(text2);
			Version versionFromVString = CompilationUtil.GetVersionFromVString(text);
			Version versionFromVString2 = CompilationUtil.GetVersionFromVString(text2);
			if (versionFromVString > versionFromVString2)
			{
				return text;
			}
			return text2;
		}

		// Token: 0x060064C4 RID: 25796 RVA: 0x00160EE0 File Offset: 0x0015F0E0
		private static void InitializeTargetFrameworkNameFor20Or35()
		{
			string compilerVersionFor20Or = MultiTargetingUtil.GetCompilerVersionFor20Or35();
			if (CompilationUtil.IsCompilerVersion35(compilerVersionFor20Or))
			{
				MultiTargetingUtil.s_targetFrameworkName = MultiTargetingUtil.FrameworkNameV35;
				return;
			}
			if (compilerVersionFor20Or == "v2.0" || compilerVersionFor20Or == null)
			{
				MultiTargetingUtil.s_targetFrameworkName = MultiTargetingUtil.FrameworkNameV30;
				return;
			}
			throw new ConfigurationErrorsException(SR.GetString("Compiler_version_20_35_required", new object[] { MultiTargetingUtil.s_configTargetFrameworkAttributeName }));
		}

		// Token: 0x060064C5 RID: 25797 RVA: 0x00160F3E File Offset: 0x0015F13E
		private static string ReplaceCompilerVersionFor20Or35(string compilerVersion)
		{
			if (CompilationUtil.IsCompilerVersion35(compilerVersion))
			{
				return compilerVersion;
			}
			return "v2.0";
		}

		// Token: 0x060064C6 RID: 25798 RVA: 0x00160F4F File Offset: 0x0015F14F
		private static string GetCSharpCompilerVersion()
		{
			return CompilationUtil.GetCompilerVersion(typeof(CSharpCodeProvider));
		}

		// Token: 0x060064C7 RID: 25799 RVA: 0x00160F60 File Offset: 0x0015F160
		private static string GetVisualBasicCompilerVersion()
		{
			return CompilationUtil.GetCompilerVersion(typeof(VBCodeProvider));
		}

		// Token: 0x060064C8 RID: 25800 RVA: 0x00160F71 File Offset: 0x0015F171
		private static void ReportInvalidCompilerVersion(string compilerVersion)
		{
			throw new ConfigurationErrorsException(SR.GetString("Invalid_attribute_value", new object[] { compilerVersion, "system.codedom/compilers/compiler/ProviderOption/CompilerVersion" }));
		}

		// Token: 0x060064C9 RID: 25801 RVA: 0x00160F94 File Offset: 0x0015F194
		private static void InitializeTargetFrameworkNameFor40AndAbove(string targetFrameworkMoniker)
		{
			MultiTargetingUtil.ValidateTargetFrameworkMoniker(targetFrameworkMoniker);
			MultiTargetingUtil.ValidateCompilerVersionFor40AndAbove();
		}

		// Token: 0x060064CA RID: 25802 RVA: 0x00160FA1 File Offset: 0x0015F1A1
		private static void ValidateCompilerVersionFor40AndAbove()
		{
			MultiTargetingUtil.ValidateCompilerVersionFor40AndAbove(MultiTargetingUtil.GetCSharpCompilerVersion());
			MultiTargetingUtil.ValidateCompilerVersionFor40AndAbove(MultiTargetingUtil.GetVisualBasicCompilerVersion());
		}

		// Token: 0x060064CB RID: 25803 RVA: 0x00160FB8 File Offset: 0x0015F1B8
		private static void ValidateCompilerVersionFor40AndAbove(string compilerVersion)
		{
			if (compilerVersion != null)
			{
				Exception ex = null;
				if (compilerVersion.Length < 4 || compilerVersion[0] != 'v')
				{
					MultiTargetingUtil.ReportInvalidCompilerVersion(compilerVersion);
				}
				try
				{
					Version versionFromVString = CompilationUtil.GetVersionFromVString(compilerVersion);
					if (versionFromVString < MultiTargetingUtil.Version40)
					{
						throw new ConfigurationErrorsException(SR.GetString("Compiler_version_40_required", new object[] { MultiTargetingUtil.s_configTargetFrameworkAttributeName }));
					}
				}
				catch (ArgumentNullException ex2)
				{
					ex = ex2;
				}
				catch (ArgumentOutOfRangeException ex3)
				{
					ex = ex3;
				}
				catch (ArgumentException ex4)
				{
					ex = ex4;
				}
				catch (FormatException ex5)
				{
					ex = ex5;
				}
				catch (OverflowException ex6)
				{
					ex = ex6;
				}
				if (ex != null)
				{
					MultiTargetingUtil.ReportInvalidCompilerVersion(compilerVersion);
				}
			}
		}

		// Token: 0x17001C61 RID: 7265
		// (get) Token: 0x060064CC RID: 25804 RVA: 0x00161084 File Offset: 0x0015F284
		internal static bool IsTargetFramework35
		{
			get
			{
				return object.Equals(MultiTargetingUtil.TargetFrameworkName, MultiTargetingUtil.FrameworkNameV35);
			}
		}

		// Token: 0x17001C62 RID: 7266
		// (get) Token: 0x060064CD RID: 25805 RVA: 0x00161095 File Offset: 0x0015F295
		internal static bool IsTargetFramework20
		{
			get
			{
				return object.Equals(MultiTargetingUtil.TargetFrameworkName, MultiTargetingUtil.FrameworkNameV20) || object.Equals(MultiTargetingUtil.TargetFrameworkName, MultiTargetingUtil.FrameworkNameV30);
			}
		}

		// Token: 0x17001C63 RID: 7267
		// (get) Token: 0x060064CE RID: 25806 RVA: 0x001610B9 File Offset: 0x0015F2B9
		internal static Version TargetFrameworkVersion
		{
			get
			{
				return MultiTargetingUtil.GetFrameworkNameVersion(MultiTargetingUtil.TargetFrameworkName);
			}
		}

		// Token: 0x17001C64 RID: 7268
		// (get) Token: 0x060064CF RID: 25807 RVA: 0x001610C5 File Offset: 0x0015F2C5
		internal static bool IsTargetFramework40OrAbove
		{
			get
			{
				return MultiTargetingUtil.TargetFrameworkVersion.Major >= 4;
			}
		}

		// Token: 0x17001C65 RID: 7269
		// (get) Token: 0x060064D0 RID: 25808 RVA: 0x001610D7 File Offset: 0x0015F2D7
		internal static bool IsTargetFramework45OrAbove
		{
			get
			{
				return MultiTargetingUtil.IsTargetFramework40OrAbove && MultiTargetingUtil.TargetFrameworkVersion.Minor >= 5;
			}
		}

		// Token: 0x17001C66 RID: 7270
		// (get) Token: 0x060064D1 RID: 25809 RVA: 0x00143F04 File Offset: 0x00142104
		internal static bool EnableReferenceAssemblyResolution
		{
			get
			{
				return BuildManagerHost.InClientBuildManager;
			}
		}

		// Token: 0x060064D2 RID: 25810 RVA: 0x001610F2 File Offset: 0x0015F2F2
		internal static FrameworkName CreateFrameworkName(string name)
		{
			return new FrameworkName(name);
		}

		// Token: 0x060064D3 RID: 25811 RVA: 0x001610FA File Offset: 0x0015F2FA
		private static Version GetFrameworkNameVersion(FrameworkName name)
		{
			if (name == null)
			{
				return null;
			}
			return name.Version;
		}

		// Token: 0x060064D4 RID: 25812 RVA: 0x00161110 File Offset: 0x0015F310
		private static Version GetVersion(string version)
		{
			if (string.IsNullOrEmpty(version) || !char.IsDigit(version[0]))
			{
				return null;
			}
			try
			{
				return new Version(version);
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x040033F5 RID: 13301
		internal static readonly FrameworkName FrameworkNameV20 = MultiTargetingUtil.CreateFrameworkName(".NETFramework,Version=v2.0");

		// Token: 0x040033F6 RID: 13302
		internal static readonly FrameworkName FrameworkNameV30 = MultiTargetingUtil.CreateFrameworkName(".NETFramework,Version=v3.0");

		// Token: 0x040033F7 RID: 13303
		internal static readonly FrameworkName FrameworkNameV35 = MultiTargetingUtil.CreateFrameworkName(".NETFramework,Version=v3.5");

		// Token: 0x040033F8 RID: 13304
		internal static readonly FrameworkName FrameworkNameV40 = MultiTargetingUtil.CreateFrameworkName(".NETFramework,Version=v4.0");

		// Token: 0x040033F9 RID: 13305
		internal static readonly FrameworkName FrameworkNameV45 = MultiTargetingUtil.CreateFrameworkName(".NETFramework,Version=v4.5");

		// Token: 0x040033FA RID: 13306
		internal static Version Version40 = new Version(4, 0);

		// Token: 0x040033FB RID: 13307
		internal static Version Version35 = new Version(3, 5);

		// Token: 0x040033FC RID: 13308
		private static FrameworkName s_targetFrameworkName = null;

		// Token: 0x040033FD RID: 13309
		private static string s_configTargetFrameworkMoniker = null;

		// Token: 0x040033FE RID: 13310
		private static object s_configTargetFrameworkMonikerLock = new object();

		// Token: 0x040033FF RID: 13311
		private static bool s_initializedConfigTargetFrameworkMoniker = false;

		// Token: 0x04003400 RID: 13312
		private static object s_targetFrameworkNameLock = new object();

		// Token: 0x04003401 RID: 13313
		private static string s_configTargetFrameworkAttributeName = "targetFramework";

		// Token: 0x04003402 RID: 13314
		private static FrameworkName s_latestFrameworkName = null;

		// Token: 0x04003403 RID: 13315
		private static List<FrameworkName> s_knownFrameworkNames = null;
	}
}
