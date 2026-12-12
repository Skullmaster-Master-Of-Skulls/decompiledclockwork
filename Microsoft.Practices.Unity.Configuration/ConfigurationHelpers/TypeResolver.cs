using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity.Configuration.ConfigurationHelpers
{
	/// <summary>
	/// Type that manage access to a set of type aliases and implements
	/// the logic for converting aliases to their actual types.
	/// </summary>
	// Token: 0x0200003C RID: 60
	public static class TypeResolver
	{
		/// <summary>
		/// Set the set of aliases to use for resolution.
		/// </summary>
		/// <param name="section">Configuration section containing the various
		/// type aliases, namespaces and assemblies.</param>
		// Token: 0x060001DC RID: 476 RVA: 0x0000671C File Offset: 0x0000491C
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public static void SetAliases(UnityConfigurationSection section)
		{
			Guard.ArgumentNotNull(section, "section");
			TypeResolver.impl = new TypeResolverImpl(section.TypeAliases.Select<AliasElement, KeyValuePair<string, string>>((AliasElement e) => new KeyValuePair<string, string>(e.Alias, e.TypeName)), section.Namespaces.Select<NamespaceElement, string>((NamespaceElement e) => e.Name), section.Assemblies.Select<AssemblyElement, string>((AssemblyElement e) => e.Name));
		}

		/// <summary>
		/// Resolves a type alias or type FullName to a concrete type.
		/// </summary>
		/// <param name="typeNameOrAlias">Type alias or type FullName</param>
		/// <returns>Type object or null if resolve fails.</returns>
		/// <exception cref="T:System.InvalidOperationException">Thrown if alias lookup fails.</exception>
		// Token: 0x060001DD RID: 477 RVA: 0x000067B6 File Offset: 0x000049B6
		public static Type ResolveType(string typeNameOrAlias)
		{
			return TypeResolver.impl.ResolveType(typeNameOrAlias, true);
		}

		/// <summary>
		/// Resolves a type alias or type FullName to a concrete type.
		/// </summary>
		/// <param name="typeNameOrAlias">Alias or name to resolve.</param>
		/// <param name="throwIfResolveFails">if true and the alias does not
		/// resolve, throw an <see cref="T:System.InvalidOperationException" />, otherwise 
		/// return null on failure.</param>
		/// <returns>The type object or null if resolve fails and 
		/// <paramref name="throwIfResolveFails" /> is false.</returns>
		// Token: 0x060001DE RID: 478 RVA: 0x000067C4 File Offset: 0x000049C4
		public static Type ResolveType(string typeNameOrAlias, bool throwIfResolveFails)
		{
			return TypeResolver.impl.ResolveType(typeNameOrAlias, throwIfResolveFails);
		}

		/// <summary>
		/// Resolve a type alias or type full name to a concrete type.
		/// If <paramref name="typeNameOrAlias" /> is null or empty, return the
		/// given <paramref name="defaultValue" /> instead.
		/// </summary>
		/// <param name="typeNameOrAlias">Type alias or full name to resolve.</param>
		/// <param name="defaultValue">Value to return if typeName is null or empty.</param>
		/// <returns>The concrete <see cref="T:System.Type" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">Thrown if alias lookup fails.</exception>
		// Token: 0x060001DF RID: 479 RVA: 0x000067D2 File Offset: 0x000049D2
		public static Type ResolveTypeWithDefault(string typeNameOrAlias, Type defaultValue)
		{
			return TypeResolver.impl.ResolveTypeWithDefault(typeNameOrAlias, defaultValue, true);
		}

		/// <summary>
		/// Resolve a type alias or type full name to a concrete type.
		/// If <paramref name="typeNameOrAlias" /> is null or empty, return the
		/// given <paramref name="defaultValue" /> instead.
		/// </summary>
		/// <param name="typeNameOrAlias">Type alias or full name to resolve.</param>
		/// <param name="defaultValue">Value to return if typeName is null or empty.</param>
		/// <param name="throwIfResolveFails">if true and the alias does not
		/// resolve, throw an <see cref="T:System.InvalidOperationException" />, otherwise 
		/// return null on failure.</param>
		/// <returns>The concrete <see cref="T:System.Type" />.</returns>
		/// <exception cref="T:System.InvalidOperationException">Thrown if alias lookup fails and
		/// <paramref name="throwIfResolveFails" /> is true.</exception>
		// Token: 0x060001E0 RID: 480 RVA: 0x000067E1 File Offset: 0x000049E1
		public static Type ResolveTypeWithDefault(string typeNameOrAlias, Type defaultValue, bool throwIfResolveFails)
		{
			return TypeResolver.impl.ResolveTypeWithDefault(typeNameOrAlias, defaultValue, throwIfResolveFails);
		}

		// Token: 0x0400006A RID: 106
		[ThreadStatic]
		private static TypeResolverImpl impl;
	}
}
