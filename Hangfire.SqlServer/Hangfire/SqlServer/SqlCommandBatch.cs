using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Data.SqlClient;

namespace Hangfire.SqlServer
{
	// Token: 0x02000023 RID: 35
	internal class SqlCommandBatch : IDisposable
	{
		// Token: 0x060000B4 RID: 180 RVA: 0x000047C4 File Offset: 0x000029C4
		public SqlCommandBatch(bool preferBatching)
		{
			if (SqlCommandSet.IsAvailable && preferBatching)
			{
				try
				{
					this._commandSet = new SqlCommandSet();
					this._defaultTimeout = this._commandSet.BatchCommand.CommandTimeout;
				}
				catch (Exception)
				{
					this._commandSet = null;
				}
			}
		}

		// Token: 0x17000033 RID: 51
		// (get) Token: 0x060000B5 RID: 181 RVA: 0x00004834 File Offset: 0x00002A34
		// (set) Token: 0x060000B6 RID: 182 RVA: 0x0000483C File Offset: 0x00002A3C
		public DbConnection Connection { get; set; }

		// Token: 0x17000034 RID: 52
		// (get) Token: 0x060000B7 RID: 183 RVA: 0x00004848 File Offset: 0x00002A48
		// (set) Token: 0x060000B8 RID: 184 RVA: 0x00004850 File Offset: 0x00002A50
		public DbTransaction Transaction { get; set; }

		// Token: 0x17000035 RID: 53
		// (get) Token: 0x060000B9 RID: 185 RVA: 0x0000485C File Offset: 0x00002A5C
		// (set) Token: 0x060000BA RID: 186 RVA: 0x00004864 File Offset: 0x00002A64
		public int? CommandTimeout { get; set; }

		// Token: 0x17000036 RID: 54
		// (get) Token: 0x060000BB RID: 187 RVA: 0x00004870 File Offset: 0x00002A70
		// (set) Token: 0x060000BC RID: 188 RVA: 0x00004878 File Offset: 0x00002A78
		public int? CommandBatchMaxTimeout { get; set; }

		// Token: 0x060000BD RID: 189 RVA: 0x00004884 File Offset: 0x00002A84
		public void Dispose()
		{
			foreach (DbCommand dbCommand in this._commandList)
			{
				dbCommand.Dispose();
			}
			SqlCommandSet commandSet = this._commandSet;
			if (commandSet == null)
			{
				return;
			}
			commandSet.Dispose();
		}

		// Token: 0x060000BE RID: 190 RVA: 0x000048F0 File Offset: 0x00002AF0
		public void Append(string commandText, params SqlParameter[] parameters)
		{
			SqlCommand sqlCommand = new SqlCommand(commandText);
			foreach (SqlParameter sqlParameter in parameters)
			{
				sqlCommand.Parameters.Add(sqlParameter);
			}
			this.Append(sqlCommand);
		}

		// Token: 0x060000BF RID: 191 RVA: 0x00004938 File Offset: 0x00002B38
		public void Append(DbCommand command)
		{
			if (this._commandSet != null && command is SqlCommand)
			{
				this._commandSet.Append((SqlCommand)command);
				return;
			}
			this._commandList.Add(command);
		}

		// Token: 0x060000C0 RID: 192 RVA: 0x00004970 File Offset: 0x00002B70
		public void ExecuteNonQuery()
		{
			if (this._commandSet != null && this._commandSet.CommandCount > 0)
			{
				this._commandSet.Connection = this.Connection as SqlConnection;
				this._commandSet.Transaction = this.Transaction as SqlTransaction;
				int num = this.CommandTimeout ?? this._defaultTimeout;
				if (num > 0)
				{
					num *= this._commandSet.CommandCount;
					if (this.CommandBatchMaxTimeout != null)
					{
						num = Math.Min(this.CommandBatchMaxTimeout.Value, num);
					}
				}
				this._commandSet.BatchCommand.CommandTimeout = num;
				this._commandSet.ExecuteNonQuery();
			}
			foreach (DbCommand dbCommand in this._commandList)
			{
				dbCommand.Connection = this.Connection;
				dbCommand.Transaction = this.Transaction;
				if (this.CommandTimeout != null)
				{
					dbCommand.CommandTimeout = this.CommandTimeout.Value;
				}
				dbCommand.ExecuteNonQuery();
			}
		}

		// Token: 0x04000043 RID: 67
		private readonly List<DbCommand> _commandList = new List<DbCommand>();

		// Token: 0x04000044 RID: 68
		private readonly SqlCommandSet _commandSet;

		// Token: 0x04000045 RID: 69
		private readonly int _defaultTimeout;
	}
}
