using System;
using System.ComponentModel;
using System.Data.Entity.Utilities;
using System.Diagnostics.CodeAnalysis;

namespace System.Data.Entity.Infrastructure.DependencyResolution
{
	/// <summary>
	/// Event arguments passed to <see cref="E:System.Data.Entity.DbConfiguration.Loaded" /> event handlers.
	/// </summary>
	// Token: 0x02000156 RID: 342
	public class DbConfigurationLoadedEventArgs : EventArgs
	{
		// Token: 0x06000B23 RID: 2851 RVA: 0x00038002 File Offset: 0x00036202
		internal DbConfigurationLoadedEventArgs(InternalConfiguration configuration)
		{
			this._internalConfiguration = configuration;
		}

		/// <summary>
		/// Returns a snapshot of the <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> that is about to be locked.
		/// Use the GetService methods on this object to get services that have been registered.
		/// </summary>
		// Token: 0x170000CE RID: 206
		// (get) Token: 0x06000B24 RID: 2852 RVA: 0x00038011 File Offset: 0x00036211
		public IDbDependencyResolver DependencyResolver
		{
			get
			{
				return this._internalConfiguration.ResolverSnapshot;
			}
		}

		/// <summary>
		/// Call this method to add a <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> instance to the Chain of
		/// Responsibility of resolvers that are used to resolve dependencies needed by the Entity Framework.
		/// </summary>
		/// <remarks>
		/// Resolvers are asked to resolve dependencies in reverse order from which they are added. This means
		/// that a resolver can be added to override resolution of a dependency that would already have been
		/// resolved in a different way.
		/// The only exception to this is that any dependency registered in the application's config file
		/// will always be used in preference to using a dependency resolver added here, unless the
		/// overrideConfigFile is set to true in which case the resolver added here will also override config
		/// file settings.
		/// </remarks>
		/// <param name="resolver"> The resolver to add. </param>
		/// <param name="overrideConfigFile">If true, then the resolver added will take precedence over settings in the config file.</param>
		// Token: 0x06000B25 RID: 2853 RVA: 0x0003801E File Offset: 0x0003621E
		public void AddDependencyResolver(IDbDependencyResolver resolver, bool overrideConfigFile)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			this._internalConfiguration.CheckNotLocked("AddDependencyResolver");
			this._internalConfiguration.AddDependencyResolver(resolver, overrideConfigFile);
		}

		/// <summary>
		/// Call this method to add a <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> instance to the Chain of Responsibility
		/// of resolvers that are used to resolve dependencies needed by the Entity Framework. Unlike the AddDependencyResolver
		/// method, this method puts the resolver at the bottom of the Chain of Responsibility such that it will only
		/// be used to resolve a dependency that could not be resolved by any of the other resolvers.
		/// </summary>
		/// <param name="resolver"> The resolver to add. </param>
		// Token: 0x06000B26 RID: 2854 RVA: 0x00038049 File Offset: 0x00036249
		public void AddDefaultResolver(IDbDependencyResolver resolver)
		{
			Check.NotNull<IDbDependencyResolver>(resolver, "resolver");
			this._internalConfiguration.CheckNotLocked("AddDefaultResolver");
			this._internalConfiguration.AddDefaultResolver(resolver);
		}

		/// <summary>
		/// Adds a wrapping resolver to the configuration that is about to be locked. A wrapping
		/// resolver is a resolver that incepts a service would have been returned by the resolver
		/// chain and wraps or replaces it with another service of the same type.
		/// </summary>
		/// <typeparam name="TService">The type of service to wrap or replace.</typeparam>
		/// <param name="serviceInterceptor">A delegate that takes the unwrapped service and key and returns the wrapped or replaced service.</param>
		// Token: 0x06000B27 RID: 2855 RVA: 0x00038073 File Offset: 0x00036273
		public void ReplaceService<TService>(Func<TService, object, TService> serviceInterceptor)
		{
			Check.NotNull<Func<TService, object, TService>>(serviceInterceptor, "serviceInterceptor");
			this.AddDependencyResolver(new WrappingDependencyResolver<TService>(this.DependencyResolver, serviceInterceptor), true);
		}

		/// <inheritdoc />
		// Token: 0x06000B28 RID: 2856 RVA: 0x00038094 File Offset: 0x00036294
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override string ToString()
		{
			return base.ToString();
		}

		/// <inheritdoc />
		// Token: 0x06000B29 RID: 2857 RVA: 0x0003809C File Offset: 0x0003629C
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override bool Equals(object obj)
		{
			return base.Equals(obj);
		}

		/// <inheritdoc />
		// Token: 0x06000B2A RID: 2858 RVA: 0x000380A5 File Offset: 0x000362A5
		[EditorBrowsable(EditorBrowsableState.Never)]
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		/// <inheritdoc />
		// Token: 0x06000B2B RID: 2859 RVA: 0x000380AD File Offset: 0x000362AD
		[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate")]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new Type GetType()
		{
			return base.GetType();
		}

		// Token: 0x0400030D RID: 781
		private readonly InternalConfiguration _internalConfiguration;
	}
}
