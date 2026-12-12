using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;

namespace System.ComponentModel.Design
{
	/// <summary>Utility for loading assemblies in a designer.</summary>
	// Token: 0x020001B2 RID: 434
	[ComVisible(false)]
	[Guid("665f0ba5-ce72-4e87-9ba0-3c461de74d0b")]
	[InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
	[ComImport]
	public interface IDesignTimeAssemblyLoader
	{
		/// <summary>Determines the load path for the specified assembly in the target framework.</summary>
		/// <param name="runtimeOrTargetAssemblyName">The full assembly name for the runtime or target assembly.</param>
		/// <param name="suggestedAssemblyPath">The suggested path from which to load the assembly.</param>
		/// <param name="targetFramework">The target framework for the designer.</param>
		/// <returns>The actual load path for the assembly, or <see langword="null" /> if the assembly is not loadable.</returns>
		// Token: 0x06000FD1 RID: 4049
		string GetTargetAssemblyPath(AssemblyName runtimeOrTargetAssemblyName, string suggestedAssemblyPath, FrameworkName targetFramework);

		/// <summary>Loads the specified runtime assembly.</summary>
		/// <param name="targetAssemblyName">The full target assembly name.</param>
		/// <returns>The loaded runtime assembly, or <see langword="null" /> if the assembly could not be loaded.</returns>
		// Token: 0x06000FD2 RID: 4050
		Assembly LoadRuntimeAssembly(AssemblyName targetAssemblyName);
	}
}
