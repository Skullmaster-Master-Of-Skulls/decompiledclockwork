using System;

namespace System.ComponentModel.Design
{
	/// <summary>Defines multi-target type name resolution services in a design-time environment.</summary>
	// Token: 0x020001B3 RID: 435
	public interface IMultitargetHelperService
	{
		/// <summary>Resolves a type for the target framework to an assembly-qualified name.</summary>
		/// <param name="type">The type to resolve.</param>
		/// <returns>The <see cref="P:System.Type.AssemblyQualifiedName" /> for <paramref name="type" /> in the target framework.</returns>
		// Token: 0x06000FD3 RID: 4051
		string GetAssemblyQualifiedName(Type type);
	}
}
