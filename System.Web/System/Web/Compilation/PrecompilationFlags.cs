using System;

namespace System.Web.Compilation
{
	/// <summary>Provides flags that determine precompilation behavior.</summary>
	// Token: 0x02000827 RID: 2087
	[Flags]
	public enum PrecompilationFlags
	{
		/// <summary>The default value; no special behavior specified for precompilation.</summary>
		// Token: 0x04003395 RID: 13205
		Default = 0,
		/// <summary>The deployed application will be updatable. This field corresponds to the <see langword="-u" /> switch on Aspnet_compiler.exe.</summary>
		// Token: 0x04003396 RID: 13206
		Updatable = 1,
		/// <summary>The target directory can be overwritten. This field corresponds to the <see langword="-f" /> switch on Aspnet_compiler.exe for a previously precompiled target.</summary>
		// Token: 0x04003397 RID: 13207
		OverwriteTarget = 2,
		/// <summary>The compiler will emit debug information. This field corresponds to the <see langword="-d" /> switch on Aspnet_compiler.exe.</summary>
		// Token: 0x04003398 RID: 13208
		ForceDebug = 4,
		/// <summary>The application will be built "clean": Any previously compiled components will be recompiled. This field corresponds to the <see langword="-c" /> switch on Aspnet_compiler.exe.</summary>
		// Token: 0x04003399 RID: 13209
		Clean = 8,
		/// <summary>The <see langword="/define:CodeAnalysis" /> flag will be added as a compilation symbol.</summary>
		// Token: 0x0400339A RID: 13210
		CodeAnalysis = 16,
		/// <summary>An <see cref="T:System.Security.AllowPartiallyTrustedCallersAttribute" /> attribute is generated for the assemblies, which means the assemblies can be called by partially trusted code. The <see langword="/aptca" /> flag will be added as a compilation symbol.</summary>
		// Token: 0x0400339B RID: 13211
		AllowPartiallyTrustedCallers = 32,
		/// <summary>The assembly is not fully signed when created. The assembly can be signed later by a signing tool such as Sn.exe. The <see langword="/delaysign" /> flag will be added as a compilation symbol.</summary>
		// Token: 0x0400339C RID: 13212
		DelaySign = 64,
		/// <summary>The assembly is generated with fixed names for the Web pages. The files are not batched during compilation and instead are compiled individually to produce the fixed names. </summary>
		// Token: 0x0400339D RID: 13213
		FixedNames = 128,
		/// <summary>The compiler will ignore bad image format exceptions.</summary>
		// Token: 0x0400339E RID: 13214
		IgnoreBadImageFormatException = 256
	}
}
