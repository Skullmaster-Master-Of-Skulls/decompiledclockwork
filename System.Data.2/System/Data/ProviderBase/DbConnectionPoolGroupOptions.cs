using System;

namespace System.Data.ProviderBase
{
	// Token: 0x020002C9 RID: 713
	internal sealed class DbConnectionPoolGroupOptions
	{
		// Token: 0x06002B14 RID: 11028 RVA: 0x0011AF90 File Offset: 0x0011A390
		public DbConnectionPoolGroupOptions(bool poolByIdentity, int minPoolSize, int maxPoolSize, int creationTimeout, int loadBalanceTimeout, bool hasTransactionAffinity)
		{
			this._poolByIdentity = poolByIdentity;
			this._minPoolSize = minPoolSize;
			this._maxPoolSize = maxPoolSize;
			this._creationTimeout = creationTimeout;
			if (loadBalanceTimeout != 0)
			{
				this._loadBalanceTimeout = new TimeSpan(0, 0, loadBalanceTimeout);
				this._useLoadBalancing = true;
			}
			this._hasTransactionAffinity = hasTransactionAffinity;
		}

		// Token: 0x17000715 RID: 1813
		// (get) Token: 0x06002B15 RID: 11029 RVA: 0x0011AFE4 File Offset: 0x0011A3E4
		public int CreationTimeout
		{
			get
			{
				return this._creationTimeout;
			}
		}

		// Token: 0x17000716 RID: 1814
		// (get) Token: 0x06002B16 RID: 11030 RVA: 0x0011AFF8 File Offset: 0x0011A3F8
		public bool HasTransactionAffinity
		{
			get
			{
				return this._hasTransactionAffinity;
			}
		}

		// Token: 0x17000717 RID: 1815
		// (get) Token: 0x06002B17 RID: 11031 RVA: 0x0011B00C File Offset: 0x0011A40C
		public TimeSpan LoadBalanceTimeout
		{
			get
			{
				return this._loadBalanceTimeout;
			}
		}

		// Token: 0x17000718 RID: 1816
		// (get) Token: 0x06002B18 RID: 11032 RVA: 0x0011B020 File Offset: 0x0011A420
		public int MaxPoolSize
		{
			get
			{
				return this._maxPoolSize;
			}
		}

		// Token: 0x17000719 RID: 1817
		// (get) Token: 0x06002B19 RID: 11033 RVA: 0x0011B034 File Offset: 0x0011A434
		public int MinPoolSize
		{
			get
			{
				return this._minPoolSize;
			}
		}

		// Token: 0x1700071A RID: 1818
		// (get) Token: 0x06002B1A RID: 11034 RVA: 0x0011B048 File Offset: 0x0011A448
		public bool PoolByIdentity
		{
			get
			{
				return this._poolByIdentity;
			}
		}

		// Token: 0x1700071B RID: 1819
		// (get) Token: 0x06002B1B RID: 11035 RVA: 0x0011B05C File Offset: 0x0011A45C
		public bool UseLoadBalancing
		{
			get
			{
				return this._useLoadBalancing;
			}
		}

		// Token: 0x04001B8F RID: 7055
		private readonly bool _poolByIdentity;

		// Token: 0x04001B90 RID: 7056
		private readonly int _minPoolSize;

		// Token: 0x04001B91 RID: 7057
		private readonly int _maxPoolSize;

		// Token: 0x04001B92 RID: 7058
		private readonly int _creationTimeout;

		// Token: 0x04001B93 RID: 7059
		private readonly TimeSpan _loadBalanceTimeout;

		// Token: 0x04001B94 RID: 7060
		private readonly bool _hasTransactionAffinity;

		// Token: 0x04001B95 RID: 7061
		private readonly bool _useLoadBalancing;
	}
}
