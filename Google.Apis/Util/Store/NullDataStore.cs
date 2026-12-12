using System;
using System.Threading.Tasks;

namespace Google.Apis.Util.Store
{
	/// <summary>
	/// A null datastore. Nothing is stored, nothing is retrievable.
	/// </summary>
	// Token: 0x0200000F RID: 15
	public class NullDataStore : IDataStore
	{
		// Token: 0x06000072 RID: 114 RVA: 0x00002E6C File Offset: 0x0000106C
		private static Task<T> CompletedTask<T>()
		{
			TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
			taskCompletionSource.SetResult(default(T));
			return taskCompletionSource.Task;
		}

		/// <inheritdoc />
		// Token: 0x06000074 RID: 116 RVA: 0x00002E92 File Offset: 0x00001092
		public Task ClearAsync()
		{
			return NullDataStore.s_completedTask;
		}

		/// <inheritdoc />
		// Token: 0x06000075 RID: 117 RVA: 0x00002E92 File Offset: 0x00001092
		public Task DeleteAsync<T>(string key)
		{
			return NullDataStore.s_completedTask;
		}

		/// <summary>
		/// Asynchronously returns the stored value for the given key or <c>null</c> if not found.
		/// This implementation of <see cref="T:Google.Apis.Util.Store.IDataStore" /> will always return a completed task
		/// with a result of <c>null</c>. 
		/// </summary>
		/// <typeparam name="T">The type to retrieve from the data store.</typeparam>
		/// <param name="key">The key to retrieve its value.</param>
		/// <returns>Always <c>null</c>.</returns>
		// Token: 0x06000076 RID: 118 RVA: 0x00002E99 File Offset: 0x00001099
		public Task<T> GetAsync<T>(string key)
		{
			return NullDataStore.CompletedTask<T>();
		}

		/// <summary>
		/// Asynchronously stores the given value for the given key (replacing any existing value).
		/// This implementation of <see cref="T:Google.Apis.Util.Store.IDataStore" /> does not store the value,
		/// and will not return it in future calls to <see cref="M:Google.Apis.Util.Store.NullDataStore.GetAsync``1(System.String)" />. 
		/// </summary>
		/// <typeparam name="T">The type to store in the data store.</typeparam>
		/// <param name="key">The key.</param>
		/// <param name="value">The value.</param>
		/// <returns>A task that completes immediately.</returns>
		// Token: 0x06000077 RID: 119 RVA: 0x00002E92 File Offset: 0x00001092
		public Task StoreAsync<T>(string key, T value)
		{
			return NullDataStore.s_completedTask;
		}

		// Token: 0x0400003D RID: 61
		private static readonly Task s_completedTask = NullDataStore.CompletedTask<int>();
	}
}
