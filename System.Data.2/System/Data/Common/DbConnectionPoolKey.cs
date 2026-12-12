using System;

namespace System.Data.Common
{
	// Token: 0x020002E6 RID: 742
	internal class DbConnectionPoolKey : ICloneable
	{
		// Token: 0x06002EE4 RID: 12004 RVA: 0x001296A8 File Offset: 0x00128AA8
		internal DbConnectionPoolKey(string connectionString)
		{
			this._connectionString = connectionString;
		}

		// Token: 0x06002EE5 RID: 12005 RVA: 0x001296C4 File Offset: 0x00128AC4
		protected DbConnectionPoolKey(DbConnectionPoolKey key)
		{
			this._connectionString = key.ConnectionString;
		}

		// Token: 0x06002EE6 RID: 12006 RVA: 0x001296E4 File Offset: 0x00128AE4
		object ICloneable.Clone()
		{
			return new DbConnectionPoolKey(this);
		}

		// Token: 0x1700079A RID: 1946
		// (get) Token: 0x06002EE7 RID: 12007 RVA: 0x001296F8 File Offset: 0x00128AF8
		// (set) Token: 0x06002EE8 RID: 12008 RVA: 0x0012970C File Offset: 0x00128B0C
		internal virtual string ConnectionString
		{
			get
			{
				return this._connectionString;
			}
			set
			{
				this._connectionString = value;
			}
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x00129720 File Offset: 0x00128B20
		public override bool Equals(object obj)
		{
			if (obj == null || obj.GetType() != typeof(DbConnectionPoolKey))
			{
				return false;
			}
			DbConnectionPoolKey dbConnectionPoolKey = obj as DbConnectionPoolKey;
			return dbConnectionPoolKey != null && this._connectionString == dbConnectionPoolKey._connectionString;
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x00129768 File Offset: 0x00128B68
		public override int GetHashCode()
		{
			if (this._connectionString != null)
			{
				return this._connectionString.GetHashCode();
			}
			return 0;
		}

		// Token: 0x04001CD6 RID: 7382
		private string _connectionString;
	}
}
