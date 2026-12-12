using System;
using System.Collections.Generic;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Infrastructure.DependencyResolution
{
	/// <summary>
	/// An <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> implementation used for resolving <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" />
	/// factories.
	/// </summary>
	/// <remarks>
	/// This class can be used by <see cref="T:System.Data.Entity.Core.Common.DbProviderServices" /> to aid in the resolving
	/// of <see cref="T:System.Data.Entity.Infrastructure.IDbExecutionStrategy" /> factories as a default service for the provider.
	/// </remarks>
	/// <typeparam name="T">The type of execution strategy that is resolved.</typeparam>
	// Token: 0x0200015E RID: 350
	public class ExecutionStrategyResolver<T> : IDbDependencyResolver where T : IDbExecutionStrategy
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.ExecutionStrategyResolver`1" />
		/// </summary>
		/// <param name="providerInvariantName">
		/// The ADO.NET provider invariant name indicating the type of ADO.NET connection for which this execution strategy will be used.
		/// </param>
		/// <param name="serverName">
		/// A string that will be matched against the server name in the connection string. <c>null</c> will match anything.
		/// </param>
		/// <param name="getExecutionStrategy">A function that returns a new instance of an execution strategy.</param>
		// Token: 0x06000B57 RID: 2903 RVA: 0x00038BD3 File Offset: 0x00036DD3
		public ExecutionStrategyResolver(string providerInvariantName, string serverName, Func<T> getExecutionStrategy)
		{
			Check.NotEmpty(providerInvariantName, "providerInvariantName");
			Check.NotNull<Func<T>>(getExecutionStrategy, "getExecutionStrategy");
			this._providerInvariantName = providerInvariantName;
			this._serverName = serverName;
			this._getExecutionStrategy = getExecutionStrategy;
		}

		/// <summary>
		/// If the given type is <see cref="T:System.Func`1" />, then this resolver will attempt
		/// to return the service to use, otherwise it will return null. When the given type is
		/// Func{IExecutionStrategy}, then the key is expected to be an <see cref="T:System.Data.Entity.Infrastructure.ExecutionStrategyKey" />.
		/// </summary>
		/// <param name="type">The service type to resolve.</param>
		/// <param name="key">A key used to make a determination of the service to return.</param>
		/// <returns>
		/// An <see cref="T:System.Func`1" />, or null.
		/// </returns>
		// Token: 0x06000B58 RID: 2904 RVA: 0x00038C08 File Offset: 0x00036E08
		public object GetService(Type type, object key)
		{
			if (!(type == typeof(Func<IDbExecutionStrategy>)))
			{
				return null;
			}
			ExecutionStrategyKey executionStrategyKey = key as ExecutionStrategyKey;
			if (executionStrategyKey == null)
			{
				throw new ArgumentException(Strings.DbDependencyResolver_InvalidKey(typeof(ExecutionStrategyKey).Name, "Func<IExecutionStrategy>"));
			}
			if (!executionStrategyKey.ProviderInvariantName.Equals(this._providerInvariantName, StringComparison.Ordinal))
			{
				return null;
			}
			if (this._serverName != null && !this._serverName.Equals(executionStrategyKey.ServerName, StringComparison.Ordinal))
			{
				return null;
			}
			return this._getExecutionStrategy;
		}

		/// <summary>
		/// If the given type is <see cref="T:System.Func`1" />, then this resolver will attempt
		/// to return the service to use, otherwise it will return an empty enumeration. When the given type is
		/// Func{IExecutionStrategy}, then the key is expected to be an <see cref="T:System.Data.Entity.Infrastructure.ExecutionStrategyKey" />.
		/// </summary>
		/// <param name="type">The service type to resolve.</param>
		/// <param name="key">A key used to make a determination of the service to return.</param>
		/// <returns>
		/// An enumerable of <see cref="T:System.Func`1" />, or an empty enumeration.
		/// </returns>
		// Token: 0x06000B59 RID: 2905 RVA: 0x00038C8C File Offset: 0x00036E8C
		public IEnumerable<object> GetServices(Type type, object key)
		{
			return this.GetServiceAsServices(type, key);
		}

		// Token: 0x0400031F RID: 799
		private readonly Func<T> _getExecutionStrategy;

		// Token: 0x04000320 RID: 800
		private readonly string _providerInvariantName;

		// Token: 0x04000321 RID: 801
		private readonly string _serverName;
	}
}
