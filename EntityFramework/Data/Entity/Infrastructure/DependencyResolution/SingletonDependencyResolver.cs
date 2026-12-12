using System;
using System.Collections.Generic;
using System.Data.Entity.Utilities;

namespace System.Data.Entity.Infrastructure.DependencyResolution
{
	/// <summary>
	/// Implements <see cref="T:System.Data.Entity.Infrastructure.DependencyResolution.IDbDependencyResolver" /> to resolve a dependency such that it always returns
	/// the same instance.
	/// </summary>
	/// <typeparam name="T"> The type that defines the contract for the dependency that will be resolved. </typeparam>
	/// <remarks>
	/// This class is immutable such that instances can be accessed by multiple threads at the same time.
	/// </remarks>
	// Token: 0x02000166 RID: 358
	public class SingletonDependencyResolver<T> : IDbDependencyResolver where T : class
	{
		/// <summary>
		/// Constructs a new resolver that will return the given instance for the contract type
		/// regardless of the key passed to the Get method.
		/// </summary>
		/// <param name="singletonInstance"> The instance to return. </param>
		// Token: 0x06000B94 RID: 2964 RVA: 0x0003966C File Offset: 0x0003786C
		public SingletonDependencyResolver(T singletonInstance)
			: this(singletonInstance, null)
		{
		}

		/// <summary>
		/// Constructs a new resolver that will return the given instance for the contract type
		/// if the given key matches exactly the key passed to the Get method.
		/// </summary>
		/// <param name="singletonInstance"> The instance to return. </param>
		/// <param name="key"> Optionally, the key of the dependency to be resolved. This may be null for dependencies that are not differentiated by key. </param>
		// Token: 0x06000B95 RID: 2965 RVA: 0x00039698 File Offset: 0x00037898
		public SingletonDependencyResolver(T singletonInstance, object key)
		{
			Check.NotNull<T>(singletonInstance, "singletonInstance");
			this._singletonInstance = singletonInstance;
			this._keyPredicate = (object k) => key == null || object.Equals(key, k);
		}

		/// <summary>
		/// Constructs a new resolver that will return the given instance for the contract type
		/// if the given key matches the key passed to the Get method based on the given predicate.
		/// </summary>
		/// <param name="singletonInstance"> The instance to return. </param>
		/// <param name="keyPredicate"> A predicate that takes the key object and returns true if and only if it matches. </param>
		// Token: 0x06000B96 RID: 2966 RVA: 0x000396E4 File Offset: 0x000378E4
		public SingletonDependencyResolver(T singletonInstance, Func<object, bool> keyPredicate)
		{
			Check.NotNull<T>(singletonInstance, "singletonInstance");
			Check.NotNull<Func<object, bool>>(keyPredicate, "keyPredicate");
			this._singletonInstance = singletonInstance;
			this._keyPredicate = keyPredicate;
		}

		/// <inheritdoc />
		// Token: 0x06000B97 RID: 2967 RVA: 0x00039714 File Offset: 0x00037914
		public object GetService(Type type, object key)
		{
			return (type == typeof(T) && this._keyPredicate(key)) ? this._singletonInstance : default(T);
		}

		/// <inheritdoc />
		// Token: 0x06000B98 RID: 2968 RVA: 0x00039757 File Offset: 0x00037957
		public IEnumerable<object> GetServices(Type type, object key)
		{
			return this.GetServiceAsServices(type, key);
		}

		// Token: 0x04000338 RID: 824
		private readonly T _singletonInstance;

		// Token: 0x04000339 RID: 825
		private readonly Func<object, bool> _keyPredicate;
	}
}
