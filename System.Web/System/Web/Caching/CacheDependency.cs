using System;
using System.Globalization;
using System.Text;
using System.Web.Util;

namespace System.Web.Caching
{
	/// <summary>Establishes a dependency relationship between an item stored in an ASP.NET application's <see cref="T:System.Web.Caching.Cache" /> object and a file, cache key, an array of either, or another <see cref="T:System.Web.Caching.CacheDependency" /> object. The <see cref="T:System.Web.Caching.CacheDependency" /> class monitors the dependency relationships so that when any of them changes, the cached item will be automatically removed.</summary>
	// Token: 0x0200087C RID: 2172
	public class CacheDependency : IDisposable
	{
		// Token: 0x06006625 RID: 26149 RVA: 0x000030B5 File Offset: 0x000012B5
		private CacheDependency(int bogus)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class.</summary>
		// Token: 0x06006626 RID: 26150 RVA: 0x001678B8 File Offset: 0x00165AB8
		protected CacheDependency()
		{
			this.Init(true, null, null, null, DateTime.MaxValue);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that monitors a file or directory for changes.</summary>
		/// <param name="filename">The path to a file or directory that the cached object is dependent upon. When this resource changes, the cached object becomes obsolete and is removed from the cache. </param>
		// Token: 0x06006627 RID: 26151 RVA: 0x001678CF File Offset: 0x00165ACF
		public CacheDependency(string filename)
			: this(filename, DateTime.MaxValue)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that monitors a file or directory for changes.</summary>
		/// <param name="filename">The path to a file or directory that the cached object is dependent upon. When this resource changes, the cached object becomes obsolete and is removed from the cache. </param>
		/// <param name="start">The time against which to check the last modified date of the directory or file. </param>
		// Token: 0x06006628 RID: 26152 RVA: 0x001678E0 File Offset: 0x00165AE0
		public CacheDependency(string filename, DateTime start)
		{
			if (filename == null)
			{
				return;
			}
			DateTime dateTime = DateTimeUtil.ConvertToUniversalTime(start);
			string[] array = new string[] { filename };
			this.Init(true, array, null, null, dateTime);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that monitors an array of paths (to files or directories) for changes.</summary>
		/// <param name="filenames">An array of paths (to files or directories) that the cached object is dependent upon. When any of these resources changes, the cached object becomes obsolete and is removed from the cache. </param>
		// Token: 0x06006629 RID: 26153 RVA: 0x00167914 File Offset: 0x00165B14
		public CacheDependency(string[] filenames)
		{
			this.Init(true, filenames, null, null, DateTime.MaxValue);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that monitors an array of paths (to files or directories) for changes and specifies a time when change monitoring begins.</summary>
		/// <param name="filenames">An array of paths (to files or directories) that the cached object is dependent upon. When any of these resources changes, the cached object becomes obsolete and is removed from the cache. </param>
		/// <param name="start">The time against which to check the last modified date of the objects in the array. </param>
		// Token: 0x0600662A RID: 26154 RVA: 0x0016792C File Offset: 0x00165B2C
		public CacheDependency(string[] filenames, DateTime start)
		{
			DateTime dateTime = DateTimeUtil.ConvertToUniversalTime(start);
			this.Init(true, filenames, null, null, dateTime);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that monitors an array of paths (to files or directories), an array of cache keys, or both for changes.</summary>
		/// <param name="filenames">An array of paths (to files or directories) that the cached object is dependent upon. When any of these resources changes, the cached object becomes obsolete and is removed from the cache. </param>
		/// <param name="cachekeys">An array of cache keys that the new object monitors for changes. When any of these cache keys changes, the cached object associated with this dependency object becomes obsolete and is removed from the cache. </param>
		// Token: 0x0600662B RID: 26155 RVA: 0x00167951 File Offset: 0x00165B51
		public CacheDependency(string[] filenames, string[] cachekeys)
		{
			this.Init(true, filenames, cachekeys, null, DateTime.MaxValue);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that monitors an array of paths (to files or directories), an array of cache keys, or both for changes.</summary>
		/// <param name="filenames">An array of paths (to files or directories) that the cached object is dependent upon. When any of these resources changes, the cached object becomes obsolete and is removed from the cache. </param>
		/// <param name="cachekeys">An array of cache keys that the new object monitors for changes. When any of these cache keys changes, the cached object associated with this dependency object becomes obsolete and is removed from the cache. </param>
		/// <param name="start">The date and time against which to check the last modified date of the objects passed in the <paramref name="filenames" /> and <paramref name="cachekeys" /> arrays. </param>
		// Token: 0x0600662C RID: 26156 RVA: 0x00167968 File Offset: 0x00165B68
		public CacheDependency(string[] filenames, string[] cachekeys, DateTime start)
		{
			DateTime dateTime = DateTimeUtil.ConvertToUniversalTime(start);
			this.Init(true, filenames, cachekeys, null, dateTime);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that monitors an array of paths (to files or directories), an array of cache keys, or both for changes. It also makes itself dependent upon a separate instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class.</summary>
		/// <param name="filenames">An array of paths (to files or directories) that the cached object is dependent upon. When any of these resources changes, the cached object becomes obsolete and is removed from the cache. </param>
		/// <param name="cachekeys">An array of cache keys that the new object monitors for changes. When any of these cache keys changes, the cached object associated with this dependency object becomes obsolete and is removed from the cache. </param>
		/// <param name="dependency">Another instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that this instance is dependent upon. </param>
		// Token: 0x0600662D RID: 26157 RVA: 0x0016798D File Offset: 0x00165B8D
		public CacheDependency(string[] filenames, string[] cachekeys, CacheDependency dependency)
		{
			this.Init(true, filenames, cachekeys, dependency, DateTime.MaxValue);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that monitors an array of paths (to files or directories), an array of cache keys, or both for changes. It also makes itself dependent upon another instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class and a time when the change monitoring begins.</summary>
		/// <param name="filenames">An array of paths (to files or directories) that the cached object is dependent upon. When any of these resources changes, the cached object becomes obsolete and is removed from the cache. </param>
		/// <param name="cachekeys">An array of cache keys that the new object monitors for changes. When any of these cache keys changes, the cached object associated with this dependency object becomes obsolete and is removed from the cache. </param>
		/// <param name="dependency">Another instance of the <see cref="T:System.Web.Caching.CacheDependency" /> class that this instance is dependent upon. </param>
		/// <param name="start">The time against which to check the last modified date of the objects in the arrays and the <see cref="T:System.Web.Caching.CacheDependency" /> object. </param>
		// Token: 0x0600662E RID: 26158 RVA: 0x001679A4 File Offset: 0x00165BA4
		public CacheDependency(string[] filenames, string[] cachekeys, CacheDependency dependency, DateTime start)
		{
			DateTime dateTime = DateTimeUtil.ConvertToUniversalTime(start);
			this.Init(true, filenames, cachekeys, dependency, dateTime);
		}

		// Token: 0x0600662F RID: 26159 RVA: 0x001679CA File Offset: 0x00165BCA
		internal CacheDependency(int dummy, string filename)
			: this(dummy, filename, DateTime.MaxValue)
		{
		}

		// Token: 0x06006630 RID: 26160 RVA: 0x001679DC File Offset: 0x00165BDC
		internal CacheDependency(int dummy, string filename, DateTime utcStart)
		{
			if (filename == null)
			{
				return;
			}
			string[] array = new string[] { filename };
			this.Init(false, array, null, null, utcStart);
		}

		// Token: 0x06006631 RID: 26161 RVA: 0x00167A09 File Offset: 0x00165C09
		internal CacheDependency(int dummy, string[] filenames)
		{
			this.Init(false, filenames, null, null, DateTime.MaxValue);
		}

		// Token: 0x06006632 RID: 26162 RVA: 0x00167A20 File Offset: 0x00165C20
		internal CacheDependency(int dummy, string[] filenames, DateTime utcStart)
		{
			this.Init(false, filenames, null, null, utcStart);
		}

		// Token: 0x06006633 RID: 26163 RVA: 0x00167A33 File Offset: 0x00165C33
		internal CacheDependency(int dummy, string[] filenames, string[] cachekeys)
		{
			this.Init(false, filenames, cachekeys, null, DateTime.MaxValue);
		}

		// Token: 0x06006634 RID: 26164 RVA: 0x00167A4A File Offset: 0x00165C4A
		internal CacheDependency(int dummy, string[] filenames, string[] cachekeys, DateTime utcStart)
		{
			this.Init(false, filenames, cachekeys, null, utcStart);
		}

		// Token: 0x06006635 RID: 26165 RVA: 0x00167A5E File Offset: 0x00165C5E
		internal CacheDependency(int dummy, string[] filenames, string[] cachekeys, CacheDependency dependency)
		{
			this.Init(false, filenames, cachekeys, dependency, DateTime.MaxValue);
		}

		// Token: 0x06006636 RID: 26166 RVA: 0x00167A76 File Offset: 0x00165C76
		internal CacheDependency(int dummy, string[] filenames, string[] cachekeys, CacheDependency dependency, DateTime utcStart)
		{
			this.Init(false, filenames, cachekeys, dependency, utcStart);
		}

		// Token: 0x06006637 RID: 26167 RVA: 0x00167A8C File Offset: 0x00165C8C
		private void Init(bool isPublic, string[] filenamesArg, string[] cachekeysArg, CacheDependency dependency, DateTime utcStart)
		{
			CacheDependency.DepFileInfo[] array = CacheDependency.s_depFileInfosEmpty;
			CacheDependency.DepCacheInfo[] array2 = CacheDependency.s_entriesEmpty;
			this._bits = new SafeBitVector32(0);
			string[] array3;
			if (filenamesArg != null)
			{
				array3 = (string[])filenamesArg.Clone();
			}
			else
			{
				array3 = null;
			}
			string[] array4;
			if (cachekeysArg != null)
			{
				array4 = (string[])cachekeysArg.Clone();
			}
			else
			{
				array4 = null;
			}
			this._utcLastModified = DateTime.MinValue;
			try
			{
				if (array3 == null)
				{
					array3 = CacheDependency.s_stringsEmpty;
				}
				else
				{
					foreach (string text in array3)
					{
						if (text == null)
						{
							throw new ArgumentNullException("filenamesArg");
						}
						if (isPublic)
						{
							InternalSecurityPermissions.PathDiscovery(text).Demand();
						}
					}
				}
				if (array4 == null)
				{
					array4 = CacheDependency.s_stringsEmpty;
				}
				else
				{
					string[] array6 = array4;
					for (int j = 0; j < array6.Length; j++)
					{
						if (array6[j] == null)
						{
							throw new ArgumentNullException("cachekeysArg");
						}
					}
				}
				if (dependency == null)
				{
					dependency = CacheDependency.s_dependencyEmpty;
				}
				else
				{
					if (dependency.GetType() != CacheDependency.s_dependencyEmpty.GetType())
					{
						throw new ArgumentException(SR.GetString("Invalid_Dependency_Type"));
					}
					object depFileInfos = dependency._depFileInfos;
					object entries = dependency._entries;
					DateTime utcLastModified = dependency._utcLastModified;
					if (dependency._bits[4])
					{
						this._bits[4] = true;
						this.DisposeInternal();
						return;
					}
					if (depFileInfos != null)
					{
						if (depFileInfos is CacheDependency.DepFileInfo)
						{
							array = new CacheDependency.DepFileInfo[] { (CacheDependency.DepFileInfo)depFileInfos };
						}
						else
						{
							array = (CacheDependency.DepFileInfo[])depFileInfos;
						}
						foreach (CacheDependency.DepFileInfo depFileInfo in array)
						{
							string filename = depFileInfo._filename;
							if (filename == null)
							{
								this._bits[4] = true;
								this.DisposeInternal();
								return;
							}
							if (isPublic)
							{
								InternalSecurityPermissions.PathDiscovery(filename).Demand();
							}
						}
					}
					if (entries != null)
					{
						if (entries is CacheDependency.DepCacheInfo)
						{
							array2 = new CacheDependency.DepCacheInfo[] { (CacheDependency.DepCacheInfo)entries };
						}
						else
						{
							array2 = (CacheDependency.DepCacheInfo[])entries;
							CacheDependency.DepCacheInfo[] array8 = array2;
							for (int l = 0; l < array8.Length; l++)
							{
								if (array8[l] == null)
								{
									this._bits[4] = true;
									this.DisposeInternal();
									return;
								}
							}
						}
					}
					this._utcLastModified = utcLastModified;
				}
				int num = array.Length + array3.Length;
				if (num > 0)
				{
					CacheDependency.DepFileInfo[] array9 = new CacheDependency.DepFileInfo[num];
					FileChangeEventHandler fileChangeEventHandler = new FileChangeEventHandler(this.FileChange);
					FileChangesMonitor fileChangesMonitor = HttpRuntime.FileChangesMonitor;
					int m;
					for (m = 0; m < num; m++)
					{
						array9[m] = new CacheDependency.DepFileInfo();
					}
					m = 0;
					foreach (CacheDependency.DepFileInfo depFileInfo2 in array)
					{
						string filename2 = depFileInfo2._filename;
						fileChangesMonitor.StartMonitoringPath(filename2, fileChangeEventHandler, out array9[m]._fad);
						array9[m]._filename = filename2;
						m++;
					}
					DateTime dateTime = DateTime.MinValue;
					foreach (string text2 in array3)
					{
						DateTime dateTime2 = fileChangesMonitor.StartMonitoringPath(text2, fileChangeEventHandler, out array9[m]._fad);
						array9[m]._filename = text2;
						m++;
						if (dateTime2 > this._utcLastModified)
						{
							this._utcLastModified = dateTime2;
						}
						if (utcStart < DateTime.MaxValue)
						{
							if (dateTime == DateTime.MinValue)
							{
								dateTime = DateTime.UtcNow;
							}
							if (dateTime2 >= utcStart && !(dateTime2 - dateTime > CacheDependency.FUTURE_FILETIME_BUFFER))
							{
								this._bits[4] = true;
								break;
							}
						}
					}
					if (array9.Length == 1)
					{
						this._depFileInfos = array9[0];
					}
					else
					{
						this._depFileInfos = array9;
					}
				}
				int num3 = array2.Length + array4.Length;
				if (num3 > 0 && !this._bits[4])
				{
					CacheDependency.DepCacheInfo[] array12 = new CacheDependency.DepCacheInfo[num3];
					int num4 = 0;
					foreach (CacheDependency.DepCacheInfo depCacheInfo in array2)
					{
						DateTime dateTime3;
						depCacheInfo._cacheStore.AddDependent(depCacheInfo._key, this, out dateTime3);
						array12[num4++] = depCacheInfo;
					}
					CacheStoreProvider cacheStoreProvider = (isPublic ? HttpRuntime.Cache.ObjectCache : HttpRuntime.Cache.InternalCache);
					foreach (string text3 in array4)
					{
						DateTime dateTime3;
						if (!cacheStoreProvider.AddDependent(text3, this, out dateTime3))
						{
							this._bits[4] = true;
							break;
						}
						array12[num4++] = new CacheDependency.DepCacheInfo
						{
							_cacheStore = cacheStoreProvider,
							_key = text3
						};
						if (dateTime3 > this._utcLastModified)
						{
							this._utcLastModified = dateTime3;
						}
						if (dateTime3 > utcStart)
						{
							this._bits[4] = true;
							break;
						}
					}
					if (array12.Length == 1)
					{
						this._entries = array12[0];
					}
					else
					{
						this._entries = array12;
					}
				}
				this._bits[1] = true;
				if (dependency._bits[4])
				{
					this._bits[4] = true;
				}
				if (this._bits[16] || this._bits[4])
				{
					this.DisposeInternal();
				}
			}
			catch
			{
				this._bits[1] = true;
				this.DisposeInternal();
				throw;
			}
			finally
			{
				this.InitUniqueID();
			}
		}

		/// <summary>Releases the resources used by the <see cref="T:System.Web.Caching.CacheDependency" /> object.</summary>
		// Token: 0x06006638 RID: 26168 RVA: 0x00168000 File Offset: 0x00166200
		public void Dispose()
		{
			this._bits[32] = true;
			if (this.TakeOwnership())
			{
				this.DisposeInternal();
			}
		}

		/// <summary>Completes initialization of the <see cref="T:System.Web.Caching.CacheDependency" /> object.</summary>
		// Token: 0x06006639 RID: 26169 RVA: 0x0016801E File Offset: 0x0016621E
		protected internal void FinishInit()
		{
			this._bits[32] = true;
			if (this._bits[16])
			{
				this.DisposeInternal();
			}
		}

		// Token: 0x0600663A RID: 26170 RVA: 0x00168044 File Offset: 0x00166244
		internal void DisposeInternal()
		{
			this._bits[16] = true;
			if (this._bits[32] && this._bits.ChangeValue(64, true))
			{
				this.DependencyDispose();
			}
			if (this._bits[1] && this._bits.ChangeValue(8, true))
			{
				this.DisposeOurself();
			}
		}

		/// <summary>Releases the resources used by the <see cref="T:System.Web.Caching.CacheDependency" /> class and any classes that derive from <see cref="T:System.Web.Caching.CacheDependency" />.</summary>
		// Token: 0x0600663B RID: 26171 RVA: 0x00006164 File Offset: 0x00004364
		protected virtual void DependencyDispose()
		{
		}

		// Token: 0x0600663C RID: 26172 RVA: 0x001680A8 File Offset: 0x001662A8
		private void DisposeOurself()
		{
			object depFileInfos = this._depFileInfos;
			object entries = this._entries;
			this._objNotify = null;
			this._depFileInfos = null;
			this._entries = null;
			if (depFileInfos != null)
			{
				FileChangesMonitor fileChangesMonitor = HttpRuntime.FileChangesMonitor;
				CacheDependency.DepFileInfo depFileInfo = depFileInfos as CacheDependency.DepFileInfo;
				if (depFileInfo != null)
				{
					fileChangesMonitor.StopMonitoringPath(depFileInfo._filename, this);
				}
				else
				{
					CacheDependency.DepFileInfo[] array = (CacheDependency.DepFileInfo[])depFileInfos;
					foreach (CacheDependency.DepFileInfo depFileInfo2 in array)
					{
						string filename = depFileInfo2._filename;
						if (filename != null)
						{
							fileChangesMonitor.StopMonitoringPath(filename, this);
						}
					}
				}
			}
			if (entries != null)
			{
				CacheDependency.DepCacheInfo depCacheInfo = entries as CacheDependency.DepCacheInfo;
				if (depCacheInfo != null)
				{
					depCacheInfo._cacheStore.RemoveDependent(depCacheInfo._key, this);
					return;
				}
				CacheDependency.DepCacheInfo[] array3 = (CacheDependency.DepCacheInfo[])entries;
				foreach (CacheDependency.DepCacheInfo depCacheInfo2 in array3)
				{
					if (depCacheInfo2 != null)
					{
						depCacheInfo2._cacheStore.RemoveDependent(depCacheInfo2._key, this);
					}
				}
			}
		}

		/// <summary>Allows the first user to declare exclusive ownership of this dependency.</summary>
		/// <returns>
		///     <see langword="true" />
		///     <see langword="true" /> if the item was the first to take ownership
		/// otherwise <see langword="false" />. <see langword="false" />.</returns>
		// Token: 0x0600663D RID: 26173 RVA: 0x00168198 File Offset: 0x00166398
		public bool TakeOwnership()
		{
			return this._bits.ChangeValue(2, true);
		}

		/// <summary>Gets a value indicating whether the <see cref="T:System.Web.Caching.CacheDependency" /> object has changed.</summary>
		/// <returns>
		///     <see langword="true" /> if the <see cref="T:System.Web.Caching.CacheDependency" /> object has changed; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x17001C99 RID: 7321
		// (get) Token: 0x0600663E RID: 26174 RVA: 0x001681A7 File Offset: 0x001663A7
		public bool HasChanged
		{
			get
			{
				return this._bits[4];
			}
		}

		/// <summary>Gets the time when the dependency was last changed.</summary>
		/// <returns>The time when the dependency was last changed.</returns>
		// Token: 0x17001C9A RID: 7322
		// (get) Token: 0x0600663F RID: 26175 RVA: 0x001681B5 File Offset: 0x001663B5
		public DateTime UtcLastModified
		{
			get
			{
				return this._utcLastModified;
			}
		}

		/// <summary>Marks the time when a dependency last changed.</summary>
		/// <param name="utcLastModified">The time when the dependency last changed. </param>
		// Token: 0x06006640 RID: 26176 RVA: 0x001681BD File Offset: 0x001663BD
		protected void SetUtcLastModified(DateTime utcLastModified)
		{
			this._utcLastModified = utcLastModified;
		}

		/// <summary>Updates the last access time of every cache item that depends on this item.</summary>
		// Token: 0x06006641 RID: 26177 RVA: 0x001681C8 File Offset: 0x001663C8
		public void KeepDependenciesAlive()
		{
			object entries = this._entries;
			if (entries != null)
			{
				CacheDependency.DepCacheInfo depCacheInfo = entries as CacheDependency.DepCacheInfo;
				if (depCacheInfo != null)
				{
					depCacheInfo._cacheStore.Get(depCacheInfo._key);
					return;
				}
				foreach (CacheDependency.DepCacheInfo depCacheInfo2 in (CacheDependency.DepCacheInfo[])entries)
				{
					if (depCacheInfo2 != null)
					{
						object obj = depCacheInfo2._cacheStore.Get(depCacheInfo2._key);
					}
				}
			}
		}

		/// <summary>Adds an Action method to handle notifying interested party in changes to this dependency.</summary>
		/// <param name="dependencyChangedAction">The dependency changed action.</param>
		// Token: 0x06006642 RID: 26178 RVA: 0x0016822F File Offset: 0x0016642F
		public void SetCacheDependencyChanged(Action<object, EventArgs> dependencyChangedAction)
		{
			this._bits[32] = true;
			if (!this._bits[8])
			{
				this._objNotify = dependencyChangedAction;
			}
		}

		// Token: 0x06006643 RID: 26179 RVA: 0x00168254 File Offset: 0x00166454
		internal void AppendFileUniqueId(CacheDependency.DepFileInfo depFileInfo, StringBuilder sb)
		{
			FileAttributesData fileAttributesData = depFileInfo._fad;
			if (fileAttributesData == null)
			{
				fileAttributesData = FileAttributesData.NonExistantAttributesData;
			}
			sb.Append(depFileInfo._filename);
			sb.Append(fileAttributesData.UtcLastWriteTime.Ticks.ToString("d", NumberFormatInfo.InvariantInfo));
			sb.Append(fileAttributesData.FileSize.ToString(CultureInfo.InvariantCulture));
		}

		// Token: 0x06006644 RID: 26180 RVA: 0x001682C0 File Offset: 0x001664C0
		private void InitUniqueID()
		{
			StringBuilder stringBuilder = null;
			object depFileInfos = this._depFileInfos;
			if (depFileInfos != null)
			{
				CacheDependency.DepFileInfo depFileInfo = depFileInfos as CacheDependency.DepFileInfo;
				if (depFileInfo != null)
				{
					stringBuilder = new StringBuilder();
					this.AppendFileUniqueId(depFileInfo, stringBuilder);
				}
				else
				{
					CacheDependency.DepFileInfo[] array = (CacheDependency.DepFileInfo[])depFileInfos;
					foreach (CacheDependency.DepFileInfo depFileInfo2 in array)
					{
						if (depFileInfo2._filename != null)
						{
							if (stringBuilder == null)
							{
								stringBuilder = new StringBuilder();
							}
							this.AppendFileUniqueId(depFileInfo2, stringBuilder);
						}
					}
				}
			}
			object entries = this._entries;
			if (entries != null)
			{
				CacheDependency.DepCacheInfo depCacheInfo = entries as CacheDependency.DepCacheInfo;
				if (depCacheInfo != null)
				{
					if (stringBuilder == null)
					{
						stringBuilder = new StringBuilder();
					}
					stringBuilder.Append(depCacheInfo._key);
					stringBuilder.Append(depCacheInfo.GetHashCode().ToString(CultureInfo.InvariantCulture));
				}
				else
				{
					CacheDependency.DepCacheInfo[] array3 = (CacheDependency.DepCacheInfo[])entries;
					foreach (CacheDependency.DepCacheInfo depCacheInfo2 in array3)
					{
						if (depCacheInfo2 != null)
						{
							if (stringBuilder == null)
							{
								stringBuilder = new StringBuilder();
							}
							stringBuilder.Append(depCacheInfo2._key);
							stringBuilder.Append(depCacheInfo2.GetHashCode().ToString(CultureInfo.InvariantCulture));
						}
					}
				}
			}
			if (stringBuilder != null)
			{
				this._uniqueID = stringBuilder.ToString();
			}
		}

		/// <summary>Retrieves a unique identifier for a <see cref="T:System.Web.Caching.CacheDependency" /> object.</summary>
		/// <returns>The unique identifier for the <see cref="T:System.Web.Caching.CacheDependency" /> object.</returns>
		// Token: 0x06006645 RID: 26181 RVA: 0x001683EE File Offset: 0x001665EE
		public virtual string GetUniqueID()
		{
			return this._uniqueID;
		}

		/// <summary>Notifies the base <see cref="T:System.Web.Caching.CacheDependency" /> object that the dependency represented by a derived <see cref="T:System.Web.Caching.CacheDependency" /> class has changed.</summary>
		/// <param name="sender">The source of the event. </param>
		/// <param name="e">An <see cref="T:System.EventArgs" /> object that contains the event data. </param>
		// Token: 0x06006646 RID: 26182 RVA: 0x001683F8 File Offset: 0x001665F8
		protected void NotifyDependencyChanged(object sender, EventArgs e)
		{
			if (this._bits.ChangeValue(4, true))
			{
				this._utcLastModified = DateTime.UtcNow;
				Action<object, EventArgs> objNotify = this._objNotify;
				if (objNotify != null && !this._bits[8])
				{
					objNotify(sender, e);
				}
				this.DisposeInternal();
			}
		}

		/// <summary>Called when a monitored cache entry is removed.</summary>
		// Token: 0x06006647 RID: 26183 RVA: 0x00168445 File Offset: 0x00166645
		public void ItemRemoved()
		{
			this.NotifyDependencyChanged(this, EventArgs.Empty);
		}

		// Token: 0x06006648 RID: 26184 RVA: 0x00168453 File Offset: 0x00166653
		private void FileChange(object sender, FileChangeEvent e)
		{
			this.NotifyDependencyChanged(sender, e);
		}

		// Token: 0x06006649 RID: 26185 RVA: 0x00168460 File Offset: 0x00166660
		internal virtual bool IsFileDependency()
		{
			object entries = this._entries;
			if (entries != null)
			{
				CacheDependency.DepCacheInfo depCacheInfo = entries as CacheDependency.DepCacheInfo;
				if (depCacheInfo != null)
				{
					return false;
				}
				CacheDependency.DepCacheInfo[] array = (CacheDependency.DepCacheInfo[])entries;
				if (array != null && array.Length != 0)
				{
					return false;
				}
			}
			object depFileInfos = this._depFileInfos;
			if (depFileInfos != null)
			{
				CacheDependency.DepFileInfo depFileInfo = depFileInfos as CacheDependency.DepFileInfo;
				if (depFileInfo != null)
				{
					return true;
				}
				CacheDependency.DepFileInfo[] array2 = (CacheDependency.DepFileInfo[])depFileInfos;
				if (array2 != null && array2.Length != 0)
				{
					return true;
				}
			}
			return false;
		}

		/// <summary>Gets the file dependencies.</summary>
		/// <returns>The file dependencies.</returns>
		// Token: 0x0600664A RID: 26186 RVA: 0x001684C0 File Offset: 0x001666C0
		public virtual string[] GetFileDependencies()
		{
			object depFileInfos = this._depFileInfos;
			if (depFileInfos == null)
			{
				return null;
			}
			CacheDependency.DepFileInfo depFileInfo = depFileInfos as CacheDependency.DepFileInfo;
			if (depFileInfo != null)
			{
				return new string[] { depFileInfo._filename };
			}
			CacheDependency.DepFileInfo[] array = (CacheDependency.DepFileInfo[])depFileInfos;
			string[] array2 = new string[array.Length];
			for (int i = 0; i < array.Length; i++)
			{
				array2[i] = array[i]._filename;
			}
			return array2;
		}

		// Token: 0x040034A1 RID: 13473
		private string _uniqueID;

		// Token: 0x040034A2 RID: 13474
		private object _depFileInfos;

		// Token: 0x040034A3 RID: 13475
		private object _entries;

		// Token: 0x040034A4 RID: 13476
		private Action<object, EventArgs> _objNotify;

		// Token: 0x040034A5 RID: 13477
		private SafeBitVector32 _bits;

		// Token: 0x040034A6 RID: 13478
		private DateTime _utcLastModified;

		// Token: 0x040034A7 RID: 13479
		private static readonly string[] s_stringsEmpty = new string[0];

		// Token: 0x040034A8 RID: 13480
		private static readonly CacheDependency.DepCacheInfo[] s_entriesEmpty = new CacheDependency.DepCacheInfo[0];

		// Token: 0x040034A9 RID: 13481
		private static readonly CacheDependency s_dependencyEmpty = new CacheDependency(0);

		// Token: 0x040034AA RID: 13482
		private static readonly CacheDependency.DepFileInfo[] s_depFileInfosEmpty = new CacheDependency.DepFileInfo[0];

		// Token: 0x040034AB RID: 13483
		private static readonly TimeSpan FUTURE_FILETIME_BUFFER = new TimeSpan(0, 1, 0);

		// Token: 0x040034AC RID: 13484
		private const int BASE_INIT = 1;

		// Token: 0x040034AD RID: 13485
		private const int USED = 2;

		// Token: 0x040034AE RID: 13486
		private const int CHANGED = 4;

		// Token: 0x040034AF RID: 13487
		private const int BASE_DISPOSED = 8;

		// Token: 0x040034B0 RID: 13488
		private const int WANTS_DISPOSE = 16;

		// Token: 0x040034B1 RID: 13489
		private const int DERIVED_INIT = 32;

		// Token: 0x040034B2 RID: 13490
		private const int DERIVED_DISPOSED = 64;

		// Token: 0x02000A72 RID: 2674
		internal class DepFileInfo
		{
			// Token: 0x04003BA8 RID: 15272
			internal string _filename;

			// Token: 0x04003BA9 RID: 15273
			internal FileAttributesData _fad;
		}

		// Token: 0x02000A73 RID: 2675
		internal class DepCacheInfo
		{
			// Token: 0x04003BAA RID: 15274
			internal CacheStoreProvider _cacheStore;

			// Token: 0x04003BAB RID: 15275
			internal string _key;
		}
	}
}
