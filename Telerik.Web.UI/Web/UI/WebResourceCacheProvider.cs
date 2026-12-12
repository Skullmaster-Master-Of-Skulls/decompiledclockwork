using System;
using System.Configuration.Provider;

namespace Telerik.Web.UI
{
	/// <summary>
	/// This abstract class defines the WebResourceCacheProvider object that 
	/// inherits ProviderBase.
	/// </summary>
	// Token: 0x02000E79 RID: 3705
	public abstract class WebResourceCacheProvider : ProviderBase
	{
		/// <summary>
		/// If the provider is created with code, put the initialization logic of the provider in this method.
		/// Optionally you can set the IsInitialized property to true after the initialization finishes.
		/// The <see cref="T:Telerik.Web.UI.ScriptCacheProviderManager" /> calls this method when the Provider property is set 
		/// if the IsInitialized property of the provider returns false.
		/// </summary>
		// Token: 0x06008C77 RID: 35959
		public abstract void Initialize();

		/// <summary>
		/// Gets or sets the is initialized.
		/// </summary>
		/// <value>The is initialized.</value>
		// Token: 0x17002C65 RID: 11365
		// (get) Token: 0x06008C78 RID: 35960 RVA: 0x001FE38E File Offset: 0x001FC58E
		// (set) Token: 0x06008C79 RID: 35961 RVA: 0x001FE396 File Offset: 0x001FC596
		public bool IsInitialized
		{
			get
			{
				return this._isInitialized;
			}
			protected set
			{
				this._isInitialized = value;
			}
		}

		/// <summary>
		/// Stores the combined web resources output for a given unique URL in cache.
		/// </summary>
		/// <param name="resourceUid">The unqiue URL of the requested combination of web resources.</param>
		/// <param name="output">The combined output of the requested web resources.</param>
		// Token: 0x06008C7A RID: 35962
		public abstract void Store(string resourceUid, string output);

		/// <summary>
		/// Associates the given unique key with a URL of a combination of web resources.
		/// One key can have many URLs associated with it.
		/// </summary>
		/// <param name="pageKey">The unique key with which the URL will be associated. The key is usually a unique identifier of a web page.</param>
		/// <param name="resourceUid">The URL of the requested combination of web resources.</param>
		// Token: 0x06008C7B RID: 35963
		public abstract void Associate(string pageKey, string resourceUid);

		/// <summary>
		/// Checks whether the given unique key and URL are associated in cache.
		/// </summary>
		/// <param name="pageKey">The unique key with which the URL will be associated. The key is usually a unique identifier of a web page.</param>
		/// <param name="resourceUid">The URL of the requested combination of web resources.</param>
		/// <returns>True if the key and URL are associated in cache; false otherwise.</returns>
		// Token: 0x06008C7C RID: 35964
		public abstract bool AreAssociated(string pageKey, string resourceUid);

		/// <summary>
		/// Gets the combined web resources output from cache for a given URL.
		/// The method reads the content of the entry in the cache. If you want to verify whether an entry exists, use the Exists method.
		/// </summary>
		/// <param name="resourceUid">The URL of the requested combination of web resources.</param>
		/// <returns>The combined output of the requested web resources from the cache. 
		/// Returns null if there is no entry for the requested URL in the cache.</returns>
		// Token: 0x06008C7D RID: 35965
		public abstract string Get(string resourceUid);

		/// <summary>
		/// Checks whether there is an entry for the requested URL in the cache.
		/// </summary>
		/// <param name="resourceUid">The URL of the requested combination of web resources.</param>
		/// <returns>True if there is an entry in the cache; false otherwise.</returns>
		// Token: 0x06008C7E RID: 35966
		public abstract bool Exists(string resourceUid);

		/// <summary>
		/// Deletes all URL entries for the given key from cache.
		/// </summary>
		/// <param name="pageKey">The unique key with which URLs are associated.
		/// (The key is usually a unique identifier of a web page.)</param>
		// Token: 0x06008C7F RID: 35967
		public abstract void Invalidate(string pageKey);

		/// <summary>
		/// Clears the cache.
		/// </summary>
		// Token: 0x06008C80 RID: 35968
		public abstract void Invalidate();

		// Token: 0x04002773 RID: 10099
		private bool _isInitialized;
	}
}
