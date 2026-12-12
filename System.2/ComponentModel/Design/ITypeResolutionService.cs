using System;
using System.Reflection;

namespace System.ComponentModel.Design
{
	/// <summary>Provides an interface to retrieve an assembly or type by name.</summary>
	// Token: 0x020005F9 RID: 1529
	public interface ITypeResolutionService
	{
		/// <summary>Gets the requested assembly.</summary>
		/// <param name="name">The name of the assembly to retrieve.</param>
		/// <returns>An instance of the requested assembly, or <see langword="null" /> if no assembly can be located.</returns>
		// Token: 0x06003843 RID: 14403
		Assembly GetAssembly(AssemblyName name);

		/// <summary>Gets the requested assembly.</summary>
		/// <param name="name">The name of the assembly to retrieve.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> if this method should throw an exception if the assembly cannot be located; otherwise, <see langword="false" />, and this method returns <see langword="null" /> if the assembly cannot be located.</param>
		/// <returns>An instance of the requested assembly, or <see langword="null" /> if no assembly can be located.</returns>
		// Token: 0x06003844 RID: 14404
		Assembly GetAssembly(AssemblyName name, bool throwOnError);

		/// <summary>Loads a type with the specified name.</summary>
		/// <param name="name">The name of the type. If the type name is not a fully qualified name that indicates an assembly, this service will search its internal set of referenced assemblies.</param>
		/// <returns>An instance of <see cref="T:System.Type" /> that corresponds to the specified name, or <see langword="null" /> if no type can be found.</returns>
		// Token: 0x06003845 RID: 14405
		Type GetType(string name);

		/// <summary>Loads a type with the specified name.</summary>
		/// <param name="name">The name of the type. If the type name is not a fully qualified name that indicates an assembly, this service will search its internal set of referenced assemblies.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> if this method should throw an exception if the assembly cannot be located; otherwise, <see langword="false" />, and this method returns <see langword="null" /> if the assembly cannot be located.</param>
		/// <returns>An instance of <see cref="T:System.Type" /> that corresponds to the specified name, or <see langword="null" /> if no type can be found.</returns>
		// Token: 0x06003846 RID: 14406
		Type GetType(string name, bool throwOnError);

		/// <summary>Loads a type with the specified name.</summary>
		/// <param name="name">The name of the type. If the type name is not a fully qualified name that indicates an assembly, this service will search its internal set of referenced assemblies.</param>
		/// <param name="throwOnError">
		///   <see langword="true" /> if this method should throw an exception if the assembly cannot be located; otherwise, <see langword="false" />, and this method returns <see langword="null" /> if the assembly cannot be located.</param>
		/// <param name="ignoreCase">
		///   <see langword="true" /> to ignore case when searching for types; otherwise, <see langword="false" />.</param>
		/// <returns>An instance of <see cref="T:System.Type" /> that corresponds to the specified name, or <see langword="null" /> if no type can be found.</returns>
		// Token: 0x06003847 RID: 14407
		Type GetType(string name, bool throwOnError, bool ignoreCase);

		/// <summary>Adds a reference to the specified assembly.</summary>
		/// <param name="name">An <see cref="T:System.Reflection.AssemblyName" /> that indicates the assembly to reference.</param>
		// Token: 0x06003848 RID: 14408
		void ReferenceAssembly(AssemblyName name);

		/// <summary>Gets the path to the file from which the assembly was loaded.</summary>
		/// <param name="name">The name of the assembly.</param>
		/// <returns>The path to the file from which the assembly was loaded.</returns>
		// Token: 0x06003849 RID: 14409
		string GetPathOfAssembly(AssemblyName name);
	}
}
