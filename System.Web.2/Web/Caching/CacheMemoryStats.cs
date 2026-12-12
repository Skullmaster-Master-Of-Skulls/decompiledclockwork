using System;
using System.Web.Configuration;

namespace System.Web.Caching
{
	// Token: 0x0200010D RID: 269
	internal class CacheMemoryStats
	{
		// Token: 0x06000C84 RID: 3204 RVA: 0x00031BFF File Offset: 0x00030BFF
		internal CacheMemoryStats()
		{
			CacheMemoryPressure.GetMemoryStatusOnce();
			this._pressureTotalMemory = new CacheMemoryTotalMemoryPressure();
			this._pressurePrivateBytes = new CacheMemoryPrivateBytesPressure();
		}

		// Token: 0x1700036E RID: 878
		// (get) Token: 0x06000C85 RID: 3205 RVA: 0x00031C2A File Offset: 0x00030C2A
		internal CacheMemoryPrivateBytesPressure PrivateBytesPressure
		{
			get
			{
				return this._pressurePrivateBytes;
			}
		}

		// Token: 0x1700036F RID: 879
		// (get) Token: 0x06000C86 RID: 3206 RVA: 0x00031C32 File Offset: 0x00030C32
		internal CacheMemoryTotalMemoryPressure TotalMemoryPressure
		{
			get
			{
				return this._pressureTotalMemory;
			}
		}

		// Token: 0x06000C87 RID: 3207 RVA: 0x00031C3A File Offset: 0x00030C3A
		internal bool IsGcCollectIneffective(long totalMemoryChange)
		{
			if (this._minTotalMemoryChange == -1L && this._pressurePrivateBytes.HasLimit())
			{
				this._minTotalMemoryChange = this._pressurePrivateBytes.MemoryLimit / 100L;
			}
			this._lastTotalMemoryChange = totalMemoryChange;
			return totalMemoryChange < this._minTotalMemoryChange;
		}

		// Token: 0x06000C88 RID: 3208 RVA: 0x00031C78 File Offset: 0x00030C78
		internal bool IsAboveHighPressure()
		{
			return this._pressureTotalMemory.IsAboveHighPressure() || this._pressurePrivateBytes.IsAboveHighPressure();
		}

		// Token: 0x06000C89 RID: 3209 RVA: 0x00031C94 File Offset: 0x00030C94
		internal bool IsAboveMediumPressure()
		{
			return this._pressureTotalMemory.IsAboveMediumPressure() || this._pressurePrivateBytes.IsAboveMediumPressure();
		}

		// Token: 0x06000C8A RID: 3210 RVA: 0x00031CB0 File Offset: 0x00030CB0
		internal void ReadConfig(CacheSection cacheSection)
		{
			this._pressureTotalMemory.ReadConfig(cacheSection);
			this._pressurePrivateBytes.ReadConfig(cacheSection);
		}

		// Token: 0x06000C8B RID: 3211 RVA: 0x00031CCA File Offset: 0x00030CCA
		internal void Update()
		{
			this._pressureTotalMemory.Update();
			this._pressurePrivateBytes.Update();
		}

		// Token: 0x04001447 RID: 5191
		private CacheMemoryTotalMemoryPressure _pressureTotalMemory;

		// Token: 0x04001448 RID: 5192
		private CacheMemoryPrivateBytesPressure _pressurePrivateBytes;

		// Token: 0x04001449 RID: 5193
		private long _minTotalMemoryChange = -1L;

		// Token: 0x0400144A RID: 5194
		private long _lastTotalMemoryChange;
	}
}
