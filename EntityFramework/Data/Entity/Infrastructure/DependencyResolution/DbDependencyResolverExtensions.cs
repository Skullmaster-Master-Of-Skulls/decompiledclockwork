using System;
using System.Collections.Generic;
using System.Data.Entity.Utilities;
using System.Linq;

namespace System.Data.Entity.Infrastructure.DependencyResolution
{
	/// <summary>
	/// Extension methods to call the <see cref="M:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver.GetService(System.Type,System.Object)" /> method using
	/// a generic type parameter and/or no name.
	/// </summary>
	// Token: 0x0200015F RID: 351
	public static class DbDependencyResolverExtensions
	{
		/// <summary>
		/// Calls <see cref="M:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver.GetService(System.Type,System.Object)" /> passing the generic type of the method and the given
		/// name as arguments.
		/// </summary>
		/// <typeparam name="T"> The contract type to resolve. </typeparam>
		/// <param name="resolver"> The resolver to use. </param>
		/// <param name="key"> The key of the dependency to resolve. </param>
		/// <returns> The resolved dependency, or null if the resolver could not resolve it. </returns>
		// Token: 0x06000B5A RID: 2906 RVA: 0x00038C96 File Offset: 0x00036E96
		public static T GetService<T>(this IDbDependencyResolver resolver, object key)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			return (T)((object)resolver.GetService(typeof(T), key));
		}

		/// <summary>
		/// Calls <see cref="M:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver.GetService(System.Type,System.Object)" /> passing the generic type of the method as
		/// the type argument and null for the name argument.
		/// </summary>
		/// <typeparam name="T"> The contract type to resolve. </typeparam>
		/// <param name="resolver"> The resolver to use. </param>
		/// <returns> The resolved dependency, or null if the resolver could not resolve it. </returns>
		// Token: 0x06000B5B RID: 2907 RVA: 0x00038CBA File Offset: 0x00036EBA
		public static T GetService<T>(this IDbDependencyResolver resolver)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			return (T)((object)resolver.GetService(typeof(T), null));
		}

		/// <summary>
		/// Calls <see cref="M:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver.GetService(System.Type,System.Object)" /> passing the given type argument and using
		/// null for the name argument.
		/// </summary>
		/// <param name="resolver"> The resolver to use. </param>
		/// <param name="type"> The contract type to resolve. </param>
		/// <returns> The resolved dependency, or null if the resolver could not resolve it. </returns>
		// Token: 0x06000B5C RID: 2908 RVA: 0x00038CDE File Offset: 0x00036EDE
		public static object GetService(this IDbDependencyResolver resolver, Type type)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			Check.NotNull<Type>(type, "type");
			return resolver.GetService(type, null);
		}

		/// <summary>
		/// Calls <see cref="M:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver.GetServices(System.Type,System.Object)" /> passing the generic type of the method and the given
		/// name as arguments.
		/// </summary>
		/// <typeparam name="T"> The contract type to resolve. </typeparam>
		/// <param name="resolver"> The resolver to use. </param>
		/// <param name="key"> The key of the dependency to resolve. </param>
		/// <returns> All resolved dependencies, or an <see cref="T:System.Collections.Generic.IEnumerable`1" /> if no services are resolved.</returns>
		// Token: 0x06000B5D RID: 2909 RVA: 0x00038D00 File Offset: 0x00036F00
		public static IEnumerable<T> GetServices<T>(this IDbDependencyResolver resolver, object key)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			return resolver.GetServices(typeof(T), key).OfType<T>();
		}

		/// <summary>
		/// Calls <see cref="M:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver.GetServices(System.Type,System.Object)" /> passing the generic type of the method as
		/// the type argument and null for the name argument.
		/// </summary>
		/// <typeparam name="T"> The contract type to resolve. </typeparam>
		/// <param name="resolver"> The resolver to use. </param>
		/// <returns> All resolved dependencies, or an <see cref="T:System.Collections.Generic.IEnumerable`1" /> if no services are resolved.</returns>
		// Token: 0x06000B5E RID: 2910 RVA: 0x00038D24 File Offset: 0x00036F24
		public static IEnumerable<T> GetServices<T>(this IDbDependencyResolver resolver)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			return resolver.GetServices(typeof(T), null).OfType<T>();
		}

		/// <summary>
		/// Calls <see cref="M:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver.GetServices(System.Type,System.Object)" /> passing the given type argument and using
		/// null for the name argument.
		/// </summary>
		/// <param name="resolver"> The resolver to use. </param>
		/// <param name="type"> The contract type to resolve. </param>
		/// <returns> All resolved dependencies, or an <see cref="T:System.Collections.Generic.IEnumerable`1" /> if no services are resolved.</returns>
		// Token: 0x06000B5F RID: 2911 RVA: 0x00038D48 File Offset: 0x00036F48
		public static IEnumerable<object> GetServices(this IDbDependencyResolver resolver, Type type)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			Check.NotNull<Type>(type, "type");
			return resolver.GetServices(type, null);
		}

		// Token: 0x06000B60 RID: 2912 RVA: 0x00038D6C File Offset: 0x00036F6C
		internal static IEnumerable<object> GetServiceAsServices(this IDbDependencyResolver resolver, Type type, object key)
		{
			object service = resolver.GetService(type, key);
			if (service != null)
			{
				return new object[] { service };
			}
			return Enumerable.Empty<object>();
		}
	}
}
