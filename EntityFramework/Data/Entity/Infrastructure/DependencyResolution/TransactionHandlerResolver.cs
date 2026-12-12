using System;
using System.Collections.Generic;
using System.Data.Entity.Resources;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Infrastructure.DependencyResolution
{
	/// <summary>
	/// An <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> implementation used for resolving <see cref="T:System.Data.Entity.Infrastructure.TransactionHandler" />
	/// factories.
	/// </summary>
	// Token: 0x02000146 RID: 326
	public class TransactionHandlerResolver : IDbDependencyResolver
	{
		/// <summary>
		/// Initializes a new instance of <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.TransactionHandlerResolver" />
		/// </summary>
		/// <param name="transactionHandlerFactory">A function that returns a new instance of a transaction handler.</param>
		/// <param name="providerInvariantName">
		/// The ADO.NET provider invariant name indicating the type of ADO.NET connection for which the transaction handler will be used.
		/// <c>null</c> will match anything.
		/// </param>
		/// <param name="serverName">
		/// A string that will be matched against the server name in the connection string. <c>null</c> will match anything.
		/// </param>
		// Token: 0x06000ABA RID: 2746 RVA: 0x00036C82 File Offset: 0x00034E82
		public TransactionHandlerResolver(Func<TransactionHandler> transactionHandlerFactory, string providerInvariantName, string serverName)
		{
			Check.NotNull<Func<TransactionHandler>>(transactionHandlerFactory, "transactionHandlerFactory");
			this._providerInvariantName = providerInvariantName;
			this._serverName = serverName;
			this._transactionHandlerFactory = transactionHandlerFactory;
		}

		/// <summary>
		/// If the given type is <see cref="T:System.Func`1" />, then this method will attempt
		/// to return the service to use, otherwise it will return <c>null</c>. When the given type is
		/// <see cref="T:System.Func`1" />, then the key is expected to be a <see cref="T:System.Data.Entity.Infrastructure.ExecutionStrategyKey" />.
		/// </summary>
		/// <param name="type">The service type to resolve.</param>
		/// <param name="key">A key used to make a determination of the service to return.</param>
		/// <returns>
		/// An <see cref="T:System.Func`1" />, or null.
		/// </returns>
		// Token: 0x06000ABB RID: 2747 RVA: 0x00036CAC File Offset: 0x00034EAC
		public object GetService(Type type, object key)
		{
			if (!(type == typeof(Func<TransactionHandler>)))
			{
				return null;
			}
			ExecutionStrategyKey executionStrategyKey = key as ExecutionStrategyKey;
			if (executionStrategyKey == null)
			{
				throw new ArgumentException(Strings.DbDependencyResolver_InvalidKey(typeof(ExecutionStrategyKey).Name, "Func<TransactionHandler>"));
			}
			if (this._providerInvariantName != null && !executionStrategyKey.ProviderInvariantName.Equals(this._providerInvariantName, StringComparison.Ordinal))
			{
				return null;
			}
			if (this._serverName != null && !this._serverName.Equals(executionStrategyKey.ServerName, StringComparison.Ordinal))
			{
				return null;
			}
			return this._transactionHandlerFactory;
		}

		/// <summary>
		/// If the given type is <see cref="T:System.Func`1" />, then this resolver will attempt
		/// to return the service to use, otherwise it will return an empty enumeration. When the given type is
		/// <see cref="T:System.Func`1" />, then the key is expected to be an <see cref="T:System.Data.Entity.Infrastructure.ExecutionStrategyKey" />.
		/// </summary>
		/// <param name="type">The service type to resolve.</param>
		/// <param name="key">A key used to make a determination of the service to return.</param>
		/// <returns>
		/// An enumerable of <see cref="T:System.Func`1" />, or an empty enumeration.
		/// </returns>
		// Token: 0x06000ABC RID: 2748 RVA: 0x00036D38 File Offset: 0x00034F38
		public IEnumerable<object> GetServices(Type type, object key)
		{
			return this.GetServiceAsServices(type, key);
		}

		/// <inheritdoc />
		// Token: 0x06000ABD RID: 2749 RVA: 0x00036D44 File Offset: 0x00034F44
		public override bool Equals(object obj)
		{
			TransactionHandlerResolver transactionHandlerResolver = obj as TransactionHandlerResolver;
			return transactionHandlerResolver != null && (this._transactionHandlerFactory == transactionHandlerResolver._transactionHandlerFactory && this._providerInvariantName == transactionHandlerResolver._providerInvariantName) && this._serverName == transactionHandlerResolver._serverName;
		}

		/// <inheritdoc />
		// Token: 0x06000ABE RID: 2750 RVA: 0x00036D98 File Offset: 0x00034F98
		public override int GetHashCode()
		{
			int num = this._transactionHandlerFactory.GetHashCode();
			if (this._providerInvariantName != null)
			{
				num = num * 41 + this._providerInvariantName.GetHashCode();
			}
			if (this._serverName != null)
			{
				num = num * 41 + this._serverName.GetHashCode();
			}
			return num;
		}

		// Token: 0x040002DF RID: 735
		private readonly Func<TransactionHandler> _transactionHandlerFactory;

		// Token: 0x040002E0 RID: 736
		private readonly string _providerInvariantName;

		// Token: 0x040002E1 RID: 737
		private readonly string _serverName;
	}
}
