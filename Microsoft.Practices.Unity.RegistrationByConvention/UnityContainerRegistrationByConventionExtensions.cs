using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using Microsoft.Practices.ObjectBuilder2;
using Microsoft.Practices.Unity.Utility;

namespace Microsoft.Practices.Unity
{
	/// <summary>
	/// Provides a set of convenience overloads to the
	/// <see cref="T:Microsoft.Practices.Unity.IUnityContainer" /> interface to support registration of multiple types.
	/// </summary>
	// Token: 0x02000007 RID: 7
	public static class UnityContainerRegistrationByConventionExtensions
	{
		/// <summary>
		/// Registers the supplied types by using the specified rules for name, lifetime manager, injection members, and registration types.
		/// </summary>
		/// <param name="container">The container to configure.</param>
		/// <param name="types">The types to register. The methods in the <see cref="T:Microsoft.Practices.Unity.AllClasses" /> class can be used to scan assemblies to get types, and further filtering can be performed using LINQ queries.</param>
		/// <param name="getFromTypes">A function that gets the types that will be requested for each type to configure. It can be a method from the <see cref="T:Microsoft.Practices.Unity.WithMappings" /> class or a custom function. Defaults to no registration types, and registers only the supplied types.</param>
		/// <param name="getName">A function that gets the name to use for the registration of each type. It can be a method from the <see cref="T:Microsoft.Practices.Unity.WithName" /> or a custom function. Defaults to no name.</param>
		/// <param name="getLifetimeManager">A function that gets the <see cref="T:Microsoft.Practices.Unity.LifetimeManager" /> for the registration of each type. It can be a method from the <see cref="T:Microsoft.Practices.Unity.WithLifetime" /> class or a custom function. Defaults to no lifetime management.</param>
		/// <param name="getInjectionMembers">A function that gets the additional <see cref="T:Microsoft.Practices.Unity.InjectionMember" /> objects for the registration of each type. Defaults to no injection members.</param>
		/// <param name="overwriteExistingMappings"><see langword="true" /> to overwrite existing mappings; otherwise, <see langword="false" />. Defaults to <see langword="false" />.</param>
		/// <returns>
		/// The container that this method was called on.
		/// </returns>
		/// <exception cref="T:System.ArgumentException">A new registration would overwrite an existing mapping and <paramref name="overwriteExistingMappings" /> is <see langword="false" />.</exception>
		// Token: 0x06000027 RID: 39 RVA: 0x000027FC File Offset: 0x000009FC
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed", Justification = "Simplify API")]
		[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "API is easier to use with nested generics")]
		[SuppressMessage("Microsoft.Design", "CA1062:ValidateArgumentsOfPublicMethods", Justification = "Validation done by Guard class")]
		public static IUnityContainer RegisterTypes(this IUnityContainer container, IEnumerable<Type> types, Func<Type, IEnumerable<Type>> getFromTypes = null, Func<Type, string> getName = null, Func<Type, LifetimeManager> getLifetimeManager = null, Func<Type, IEnumerable<InjectionMember>> getInjectionMembers = null, bool overwriteExistingMappings = false)
		{
			Guard.ArgumentNotNull(container, "container");
			Guard.ArgumentNotNull(types, "types");
			if (getFromTypes == null)
			{
				getFromTypes = (Type t) => UnityContainerRegistrationByConventionExtensions.EmptyTypes;
			}
			if (getName == null)
			{
				getName = (Type t) => null;
			}
			if (getLifetimeManager == null)
			{
				getLifetimeManager = (Type t) => null;
			}
			if (getInjectionMembers == null)
			{
				getInjectionMembers = (Type t) => Enumerable.Empty<InjectionMember>();
			}
			Dictionary<NamedTypeBuildKey, Type> dictionary;
			if (overwriteExistingMappings)
			{
				dictionary = null;
			}
			else
			{
				dictionary = container.Registrations.Where<ContainerRegistration>((ContainerRegistration r) => r.RegisteredType != r.MappedToType).ToDictionary<ContainerRegistration, NamedTypeBuildKey, Type>((ContainerRegistration r) => new NamedTypeBuildKey(r.RegisteredType, r.Name), (ContainerRegistration r) => r.MappedToType);
			}
			Dictionary<NamedTypeBuildKey, Type> dictionary2 = dictionary;
			foreach (Type type in types)
			{
				IEnumerable<Type> enumerable = getFromTypes(type);
				string text = getName(type);
				LifetimeManager lifetimeManager = getLifetimeManager(type);
				InjectionMember[] array = getInjectionMembers(type).ToArray<InjectionMember>();
				UnityContainerRegistrationByConventionExtensions.RegisterTypeMappings(container, overwriteExistingMappings, type, text, enumerable, dictionary2);
				if (lifetimeManager != null || array.Length > 0)
				{
					container.RegisterType(type, text, lifetimeManager, array);
				}
			}
			return container;
		}

		/// <summary>
		/// Registers the types according to the <paramref name="convention" />.
		/// </summary>
		/// <param name="container">The container to configure.</param>
		/// <param name="convention">The convention to determine which types will be registered and how.</param>
		/// <param name="overwriteExistingMappings"><see langword="true" /> to overwrite existing mappings; otherwise, <see langword="false" />. Defaults to <see langword="false" />.</param>
		/// <returns>
		/// The container that this method was called on.
		/// </returns>
		// Token: 0x06000028 RID: 40 RVA: 0x000029A0 File Offset: 0x00000BA0
		[SuppressMessage("Microsoft.Design", "CA1062:Validate arguments of public methods", MessageId = "1", Justification = "Validated with Guard class")]
		[SuppressMessage("Microsoft.Design", "CA1026:DefaultParametersShouldNotBeUsed", Justification = "Simplify API")]
		public static IUnityContainer RegisterTypes(this IUnityContainer container, RegistrationConvention convention, bool overwriteExistingMappings = false)
		{
			Guard.ArgumentNotNull(convention, "convention");
			container.RegisterTypes(convention.GetTypes(), convention.GetFromTypes(), convention.GetName(), convention.GetLifetimeManager(), convention.GetInjectionMembers(), overwriteExistingMappings);
			return container;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x000029E8 File Offset: 0x00000BE8
		private static void RegisterTypeMappings(IUnityContainer container, bool overwriteExistingMappings, Type type, string name, IEnumerable<Type> fromTypes, Dictionary<NamedTypeBuildKey, Type> mappings)
		{
			foreach (Type type2 in fromTypes.Where<Type>((Type t) => t != typeof(IDisposable)))
			{
				if (!overwriteExistingMappings)
				{
					NamedTypeBuildKey namedTypeBuildKey = new NamedTypeBuildKey(type2, name);
					Type type3;
					if (mappings.TryGetValue(namedTypeBuildKey, out type3) && type != type3)
					{
						throw new DuplicateTypeMappingException(name, type2, type3, type);
					}
					mappings[namedTypeBuildKey] = type;
				}
				container.RegisterType(type2, type, name, new InjectionMember[0]);
			}
		}

		// Token: 0x0400000D RID: 13
		private static readonly Type[] EmptyTypes = new Type[0];
	}
}
