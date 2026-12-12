using System;
using System.Data.SqlClient;
using System.Linq.Expressions;
using System.Reflection;

namespace Hangfire.SqlServer
{
	// Token: 0x02000024 RID: 36
	internal class SqlCommandSet : IDisposable
	{
		// Token: 0x060000C1 RID: 193 RVA: 0x00004AD0 File Offset: 0x00002CD0
		static SqlCommandSet()
		{
			try
			{
				SqlCommandSet.SqlCommandSetType = typeof(SqlCommand).GetTypeInfo().Assembly.GetType("System.Data.SqlClient.SqlCommandSet");
				if (!(SqlCommandSet.SqlCommandSetType == null))
				{
					ParameterExpression parameterExpression = Expression.Parameter(typeof(object));
					UnaryExpression unaryExpression = Expression.Convert(parameterExpression, SqlCommandSet.SqlCommandSetType);
					ParameterExpression parameterExpression2 = Expression.Parameter(typeof(SqlConnection));
					ParameterExpression parameterExpression3 = Expression.Parameter(typeof(SqlTransaction));
					ParameterExpression parameterExpression4 = Expression.Parameter(typeof(SqlCommand));
					SqlCommandSet.SetConnection = Expression.Lambda<Action<object, SqlConnection>>(Expression.Call(unaryExpression, "set_Connection", null, new Expression[] { parameterExpression2 }), new ParameterExpression[] { parameterExpression, parameterExpression2 }).Compile();
					SqlCommandSet.SetTransaction = Expression.Lambda<Action<object, SqlTransaction>>(Expression.Call(unaryExpression, "set_Transaction", null, new Expression[] { parameterExpression3 }), new ParameterExpression[] { parameterExpression, parameterExpression3 }).Compile();
					SqlCommandSet.GetBatchCommand = Expression.Lambda<Func<object, SqlCommand>>(Expression.Call(unaryExpression, "get_BatchCommand", null, new Expression[0]), new ParameterExpression[] { parameterExpression }).Compile();
					SqlCommandSet.AppendMethod = Expression.Lambda<Action<object, SqlCommand>>(Expression.Call(unaryExpression, "Append", null, new Expression[] { parameterExpression4 }), new ParameterExpression[] { parameterExpression, parameterExpression4 }).Compile();
					SqlCommandSet.ExecuteNonQueryMethod = Expression.Lambda<Func<object, int>>(Expression.Call(unaryExpression, "ExecuteNonQuery", null, new Expression[0]), new ParameterExpression[] { parameterExpression }).Compile();
					SqlCommandSet.DisposeMethod = Expression.Lambda<Action<object>>(Expression.Call(unaryExpression, "Dispose", null, new Expression[0]), new ParameterExpression[] { parameterExpression }).Compile();
					SqlCommandSet.IsAvailable = true;
				}
			}
			catch (Exception)
			{
				SqlCommandSet.IsAvailable = false;
			}
		}

		// Token: 0x060000C2 RID: 194 RVA: 0x00004CB4 File Offset: 0x00002EB4
		public SqlCommandSet()
		{
			if (!SqlCommandSet.IsAvailable)
			{
				throw new PlatformNotSupportedException("SqlCommandSet is not supported on this platform, use regular commands instead");
			}
			this._instance = Activator.CreateInstance(SqlCommandSet.SqlCommandSetType, true);
		}

		// Token: 0x17000037 RID: 55
		// (set) Token: 0x060000C3 RID: 195 RVA: 0x00004CE4 File Offset: 0x00002EE4
		public SqlConnection Connection
		{
			set
			{
				SqlCommandSet.SetConnection(this._instance, value);
			}
		}

		// Token: 0x17000038 RID: 56
		// (set) Token: 0x060000C4 RID: 196 RVA: 0x00004CF8 File Offset: 0x00002EF8
		public SqlTransaction Transaction
		{
			set
			{
				SqlCommandSet.SetTransaction(this._instance, value);
			}
		}

		// Token: 0x17000039 RID: 57
		// (get) Token: 0x060000C5 RID: 197 RVA: 0x00004D0C File Offset: 0x00002F0C
		public SqlCommand BatchCommand
		{
			get
			{
				return SqlCommandSet.GetBatchCommand(this._instance);
			}
		}

		// Token: 0x1700003A RID: 58
		// (get) Token: 0x060000C6 RID: 198 RVA: 0x00004D20 File Offset: 0x00002F20
		// (set) Token: 0x060000C7 RID: 199 RVA: 0x00004D28 File Offset: 0x00002F28
		public int CommandCount { get; private set; }

		// Token: 0x060000C8 RID: 200 RVA: 0x00004D34 File Offset: 0x00002F34
		public void Append(SqlCommand command)
		{
			SqlCommandSet.AppendMethod(this._instance, command);
			int commandCount = this.CommandCount;
			this.CommandCount = commandCount + 1;
		}

		// Token: 0x060000C9 RID: 201 RVA: 0x00004D68 File Offset: 0x00002F68
		public int ExecuteNonQuery()
		{
			if (this.CommandCount == 0)
			{
				return 0;
			}
			return SqlCommandSet.ExecuteNonQueryMethod(this._instance);
		}

		// Token: 0x060000CA RID: 202 RVA: 0x00004D88 File Offset: 0x00002F88
		public void Dispose()
		{
			SqlCommandSet.DisposeMethod(this._instance);
		}

		// Token: 0x0400004A RID: 74
		public static readonly bool IsAvailable;

		// Token: 0x0400004B RID: 75
		private static readonly Type SqlCommandSetType;

		// Token: 0x0400004C RID: 76
		private readonly object _instance;

		// Token: 0x0400004D RID: 77
		private static readonly Action<object, SqlConnection> SetConnection;

		// Token: 0x0400004E RID: 78
		private static readonly Action<object, SqlTransaction> SetTransaction;

		// Token: 0x0400004F RID: 79
		private static readonly Func<object, SqlCommand> GetBatchCommand;

		// Token: 0x04000050 RID: 80
		private static readonly Action<object, SqlCommand> AppendMethod;

		// Token: 0x04000051 RID: 81
		private static readonly Func<object, int> ExecuteNonQueryMethod;

		// Token: 0x04000052 RID: 82
		private static readonly Action<object> DisposeMethod;
	}
}
