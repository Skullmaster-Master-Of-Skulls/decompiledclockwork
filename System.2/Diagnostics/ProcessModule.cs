using System;
using System.ComponentModel;
using System.Globalization;
using System.Security.Permissions;

namespace System.Diagnostics
{
	/// <summary>Represents a.dll or .exe file that is loaded into a particular process.</summary>
	// Token: 0x020004FA RID: 1274
	[Designer("System.Diagnostics.Design.ProcessModuleDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class ProcessModule : Component
	{
		// Token: 0x06003042 RID: 12354 RVA: 0x000DAF64 File Offset: 0x000D9164
		internal ProcessModule(ModuleInfo moduleInfo)
		{
			this.moduleInfo = moduleInfo;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003043 RID: 12355 RVA: 0x000DAF79 File Offset: 0x000D9179
		internal void EnsureNtProcessInfo()
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(SR.GetString("WinNTRequired"));
			}
		}

		/// <summary>Gets the name of the process module.</summary>
		/// <returns>The name of the module.</returns>
		// Token: 0x17000BC4 RID: 3012
		// (get) Token: 0x06003044 RID: 12356 RVA: 0x000DAF98 File Offset: 0x000D9198
		[MonitoringDescription("ProcModModuleName")]
		public string ModuleName
		{
			get
			{
				return this.moduleInfo.baseName;
			}
		}

		/// <summary>Gets the full path to the module.</summary>
		/// <returns>The fully qualified path that defines the location of the module.</returns>
		// Token: 0x17000BC5 RID: 3013
		// (get) Token: 0x06003045 RID: 12357 RVA: 0x000DAFA5 File Offset: 0x000D91A5
		[MonitoringDescription("ProcModFileName")]
		public string FileName
		{
			get
			{
				return this.moduleInfo.fileName;
			}
		}

		/// <summary>Gets the memory address where the module was loaded.</summary>
		/// <returns>The load address of the module.</returns>
		// Token: 0x17000BC6 RID: 3014
		// (get) Token: 0x06003046 RID: 12358 RVA: 0x000DAFB2 File Offset: 0x000D91B2
		[MonitoringDescription("ProcModBaseAddress")]
		public IntPtr BaseAddress
		{
			get
			{
				return this.moduleInfo.baseOfDll;
			}
		}

		/// <summary>Gets the amount of memory that is required to load the module.</summary>
		/// <returns>The size, in bytes, of the memory that the module occupies.</returns>
		// Token: 0x17000BC7 RID: 3015
		// (get) Token: 0x06003047 RID: 12359 RVA: 0x000DAFBF File Offset: 0x000D91BF
		[MonitoringDescription("ProcModModuleMemorySize")]
		public int ModuleMemorySize
		{
			get
			{
				return this.moduleInfo.sizeOfImage;
			}
		}

		/// <summary>Gets the memory address for the function that runs when the system loads and runs the module.</summary>
		/// <returns>The entry point of the module.</returns>
		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06003048 RID: 12360 RVA: 0x000DAFCC File Offset: 0x000D91CC
		[MonitoringDescription("ProcModEntryPointAddress")]
		public IntPtr EntryPointAddress
		{
			get
			{
				this.EnsureNtProcessInfo();
				return this.moduleInfo.entryPoint;
			}
		}

		/// <summary>Gets version information about the module.</summary>
		/// <returns>A <see cref="T:System.Diagnostics.FileVersionInfo" /> that contains the module's version information.</returns>
		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06003049 RID: 12361 RVA: 0x000DAFDF File Offset: 0x000D91DF
		[Browsable(false)]
		public FileVersionInfo FileVersionInfo
		{
			get
			{
				if (this.fileVersionInfo == null)
				{
					this.fileVersionInfo = FileVersionInfo.GetVersionInfo(this.FileName);
				}
				return this.fileVersionInfo;
			}
		}

		/// <summary>Converts the name of the module to a string.</summary>
		/// <returns>The value of the <see cref="P:System.Diagnostics.ProcessModule.ModuleName" /> property.</returns>
		// Token: 0x0600304A RID: 12362 RVA: 0x000DB000 File Offset: 0x000D9200
		public override string ToString()
		{
			return string.Format(CultureInfo.CurrentCulture, "{0} ({1})", new object[]
			{
				base.ToString(),
				this.ModuleName
			});
		}

		// Token: 0x04002876 RID: 10358
		internal ModuleInfo moduleInfo;

		// Token: 0x04002877 RID: 10359
		private FileVersionInfo fileVersionInfo;
	}
}
