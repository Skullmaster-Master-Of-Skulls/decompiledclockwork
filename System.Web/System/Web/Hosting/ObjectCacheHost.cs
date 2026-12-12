using System;
using System.Collections.Generic;
using System.Runtime.Caching;
using System.Runtime.Caching.Hosting;
using System.Web.Util;

namespace System.Web.Hosting
{
	// Token: 0x020007D4 RID: 2004
	internal sealed class ObjectCacheHost : IServiceProvider, IApplicationIdentifier, IFileChangeNotificationSystem, IMemoryCacheManager
	{
		// Token: 0x06006019 RID: 24601 RVA: 0x0014BF44 File Offset: 0x0014A144
		object IServiceProvider.GetService(Type service)
		{
			if (service == typeof(IFileChangeNotificationSystem))
			{
				return this;
			}
			if (service == typeof(IMemoryCacheManager))
			{
				return this;
			}
			if (service == typeof(IApplicationIdentifier))
			{
				return this;
			}
			return null;
		}

		// Token: 0x0600601A RID: 24602 RVA: 0x0014BF83 File Offset: 0x0014A183
		string IApplicationIdentifier.GetApplicationId()
		{
			return HttpRuntime.AppDomainAppId;
		}

		// Token: 0x0600601B RID: 24603 RVA: 0x0014BF8C File Offset: 0x0014A18C
		void IFileChangeNotificationSystem.StartMonitoring(string filePath, OnChangedCallback onChangedCallback, out object state, out DateTimeOffset lastWrite, out long fileSize)
		{
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			if (onChangedCallback == null)
			{
				throw new ArgumentNullException("onChangedCallback");
			}
			ObjectCacheHost.FileChangeEventTarget fileChangeEventTarget = new ObjectCacheHost.FileChangeEventTarget(onChangedCallback);
			FileAttributesData nonExistantAttributesData;
			HttpRuntime.FileChangesMonitor.StartMonitoringPath(filePath, fileChangeEventTarget.Handler, out nonExistantAttributesData);
			if (nonExistantAttributesData == null)
			{
				nonExistantAttributesData = FileAttributesData.NonExistantAttributesData;
			}
			state = fileChangeEventTarget;
			lastWrite = nonExistantAttributesData.UtcLastWriteTime;
			fileSize = nonExistantAttributesData.FileSize;
		}

		// Token: 0x0600601C RID: 24604 RVA: 0x0014BFF7 File Offset: 0x0014A1F7
		void IFileChangeNotificationSystem.StopMonitoring(string filePath, object state)
		{
			if (filePath == null)
			{
				throw new ArgumentNullException("filePath");
			}
			if (state == null)
			{
				throw new ArgumentNullException("state");
			}
			HttpRuntime.FileChangesMonitor.StopMonitoringPath(filePath, state);
		}

		// Token: 0x0600601D RID: 24605 RVA: 0x0014C024 File Offset: 0x0014A224
		void IMemoryCacheManager.ReleaseCache(MemoryCache memoryCache)
		{
			if (memoryCache == null)
			{
				throw new ArgumentNullException("memoryCache");
			}
			object @lock = this._lock;
			lock (@lock)
			{
				if (this._cacheInfos != null)
				{
					ObjectCacheHost.MemoryCacheInfo memoryCacheInfo = null;
					if (this._cacheInfos.TryGetValue(memoryCache, out memoryCacheInfo))
					{
						this._cacheInfos.Remove(memoryCache);
					}
				}
			}
		}

		// Token: 0x0600601E RID: 24606 RVA: 0x0014C094 File Offset: 0x0014A294
		void IMemoryCacheManager.UpdateCacheSize(long size, MemoryCache memoryCache)
		{
			if (memoryCache == null)
			{
				throw new ArgumentNullException("memoryCache");
			}
			object @lock = this._lock;
			lock (@lock)
			{
				if (this._cacheInfos == null)
				{
					this._cacheInfos = new Dictionary<MemoryCache, ObjectCacheHost.MemoryCacheInfo>();
				}
				ObjectCacheHost.MemoryCacheInfo memoryCacheInfo = null;
				if (!this._cacheInfos.TryGetValue(memoryCache, out memoryCacheInfo))
				{
					memoryCacheInfo = new ObjectCacheHost.MemoryCacheInfo();
					memoryCacheInfo.Cache = memoryCache;
					this._cacheInfos[memoryCache] = memoryCacheInfo;
				}
				memoryCacheInfo.Size = size;
			}
		}

		// Token: 0x0600601F RID: 24607 RVA: 0x0014C124 File Offset: 0x0014A324
		internal long TrimCache(int percent)
		{
			long num = 0L;
			MemoryCache[] array = null;
			object @lock = this._lock;
			lock (@lock)
			{
				if (this._cacheInfos != null && this._cacheInfos.Count > 0)
				{
					array = new MemoryCache[this._cacheInfos.Keys.Count];
					this._cacheInfos.Keys.CopyTo(array, 0);
				}
			}
			if (array != null)
			{
				foreach (MemoryCache memoryCache in array)
				{
					num += memoryCache.Trim(percent);
				}
			}
			return num;
		}

		// Token: 0x04003242 RID: 12866
		private object _lock = new object();

		// Token: 0x04003243 RID: 12867
		private Dictionary<MemoryCache, ObjectCacheHost.MemoryCacheInfo> _cacheInfos;

		// Token: 0x02000A62 RID: 2658
		internal sealed class FileChangeEventTarget
		{
			// Token: 0x06006EEF RID: 28399 RVA: 0x0018AF44 File Offset: 0x00189144
			private void OnChanged(object sender, FileChangeEvent e)
			{
				this._onChangedCallback(null);
			}

			// Token: 0x17001E3F RID: 7743
			// (get) Token: 0x06006EF0 RID: 28400 RVA: 0x0018AF52 File Offset: 0x00189152
			internal FileChangeEventHandler Handler
			{
				get
				{
					return this._handler;
				}
			}

			// Token: 0x06006EF1 RID: 28401 RVA: 0x0018AF5A File Offset: 0x0018915A
			internal FileChangeEventTarget(OnChangedCallback onChangedCallback)
			{
				this._onChangedCallback = onChangedCallback;
				this._handler = new FileChangeEventHandler(this.OnChanged);
			}

			// Token: 0x04003B84 RID: 15236
			private OnChangedCallback _onChangedCallback;

			// Token: 0x04003B85 RID: 15237
			private FileChangeEventHandler _handler;
		}

		// Token: 0x02000A63 RID: 2659
		internal sealed class MemoryCacheInfo
		{
			// Token: 0x04003B86 RID: 15238
			internal MemoryCache Cache;

			// Token: 0x04003B87 RID: 15239
			internal long Size;
		}
	}
}
