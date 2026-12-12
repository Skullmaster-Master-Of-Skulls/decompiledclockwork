using System;
using System.IO;
using System.Threading.Tasks;
using Google.Apis.Json;

namespace Google.Apis.Util.Store
{
	/// <summary>
	/// File data store that implements <see cref="T:Google.Apis.Util.Store.IDataStore" />. This store creates a different file for each 
	/// combination of type and key. This file data store stores a JSON format of the specified object.
	/// </summary>
	// Token: 0x02000002 RID: 2
	public class FileDataStore : IDataStore
	{
		/// <summary>Gets the full folder path.</summary>
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		public string FolderPath
		{
			get
			{
				return this.folderPath;
			}
		}

		/// <summary>
		/// Constructs a new file data store. If <c>fullPath</c> is <c>false</c> the path will be used as relative to 
		/// <see cref="F:System.Environment.SpecialFolder.ApplicationData" />, otherwise the input folder will be treated as
		/// absolute.
		/// The folder is created if it doesn't exist yet.
		/// </summary>
		/// <param name="folder">Folder path.</param>
		/// <param name="fullPath">
		/// Defines weather the folder parameter is absolute or relative to
		/// <see cref="F:System.Environment.SpecialFolder.ApplicationData" />.
		/// </param>
		// Token: 0x06000002 RID: 2 RVA: 0x00002058 File Offset: 0x00000258
		public FileDataStore(string folder, bool fullPath = false)
		{
			this.folderPath = (fullPath ? folder : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), folder));
			if (!Directory.Exists(this.folderPath))
			{
				Directory.CreateDirectory(this.folderPath);
			}
		}

		/// <summary>
		/// Stores the given value for the given key. It creates a new file (named <see cref="M:Google.Apis.Util.Store.FileDataStore.GenerateStoredKey(System.String,System.Type)" />) in 
		/// <see cref="P:Google.Apis.Util.Store.FileDataStore.FolderPath" />.
		/// </summary>
		/// <typeparam name="T">The type to store in the data store.</typeparam>
		/// <param name="key">The key.</param>
		/// <param name="value">The value to store in the data store.</param>
		// Token: 0x06000003 RID: 3 RVA: 0x00002094 File Offset: 0x00000294
		public Task StoreAsync<T>(string key, T value)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("Key MUST have a value");
			}
			string text = NewtonsoftJsonSerializer.Instance.Serialize(value);
			File.WriteAllText(Path.Combine(this.folderPath, FileDataStore.GenerateStoredKey(key, typeof(T))), text);
			return Task.Delay(0);
		}

		/// <summary>
		/// Deletes the given key. It deletes the <see cref="M:Google.Apis.Util.Store.FileDataStore.GenerateStoredKey(System.String,System.Type)" /> named file in 
		/// <see cref="P:Google.Apis.Util.Store.FileDataStore.FolderPath" />.
		/// </summary>
		/// <param name="key">The key to delete from the data store.</param>
		// Token: 0x06000004 RID: 4 RVA: 0x000020EC File Offset: 0x000002EC
		public Task DeleteAsync<T>(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("Key MUST have a value");
			}
			string text = Path.Combine(this.folderPath, FileDataStore.GenerateStoredKey(key, typeof(T)));
			if (File.Exists(text))
			{
				File.Delete(text);
			}
			return Task.Delay(0);
		}

		/// <summary>
		/// Returns the stored value for the given key or <c>null</c> if the matching file (<see cref="M:Google.Apis.Util.Store.FileDataStore.GenerateStoredKey(System.String,System.Type)" />
		/// in <see cref="P:Google.Apis.Util.Store.FileDataStore.FolderPath" /> doesn't exist.
		/// </summary>
		/// <typeparam name="T">The type to retrieve.</typeparam>
		/// <param name="key">The key to retrieve from the data store.</param>
		/// <returns>The stored object.</returns>
		// Token: 0x06000005 RID: 5 RVA: 0x0000213C File Offset: 0x0000033C
		public Task<T> GetAsync<T>(string key)
		{
			if (string.IsNullOrEmpty(key))
			{
				throw new ArgumentException("Key MUST have a value");
			}
			TaskCompletionSource<T> taskCompletionSource = new TaskCompletionSource<T>();
			string text = Path.Combine(this.folderPath, FileDataStore.GenerateStoredKey(key, typeof(T)));
			if (File.Exists(text))
			{
				try
				{
					string text2 = File.ReadAllText(text);
					taskCompletionSource.SetResult(NewtonsoftJsonSerializer.Instance.Deserialize<T>(text2));
					goto IL_0071;
				}
				catch (Exception ex)
				{
					taskCompletionSource.SetException(ex);
					goto IL_0071;
				}
			}
			taskCompletionSource.SetResult(default(T));
			IL_0071:
			return taskCompletionSource.Task;
		}

		/// <summary>
		/// Clears all values in the data store. This method deletes all files in <see cref="P:Google.Apis.Util.Store.FileDataStore.FolderPath" />.
		/// </summary>
		// Token: 0x06000006 RID: 6 RVA: 0x000021D0 File Offset: 0x000003D0
		public Task ClearAsync()
		{
			if (Directory.Exists(this.folderPath))
			{
				Directory.Delete(this.folderPath, true);
				Directory.CreateDirectory(this.folderPath);
			}
			return Task.Delay(0);
		}

		/// <summary>Creates a unique stored key based on the key and the class type.</summary>
		/// <param name="key">The object key.</param>
		/// <param name="t">The type to store or retrieve.</param>
		// Token: 0x06000007 RID: 7 RVA: 0x000021FD File Offset: 0x000003FD
		public static string GenerateStoredKey(string key, Type t)
		{
			return string.Format("{0}-{1}", t.FullName, key);
		}

		// Token: 0x04000001 RID: 1
		private readonly string folderPath;
	}
}
