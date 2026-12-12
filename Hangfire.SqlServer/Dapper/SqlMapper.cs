using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Dynamic;
using System.Globalization;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SqlServer.Server;

namespace Dapper
{
	// Token: 0x02000045 RID: 69
	internal static class SqlMapper
	{
		// Token: 0x06000231 RID: 561 RVA: 0x0000B6A0 File Offset: 0x000098A0
		[return: Dynamic(new bool[] { false, false, true })]
		public static Task<IEnumerable<dynamic>> QueryAsync(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QueryAsync<object>(typeof(SqlMapper.DapperRow), new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken)));
		}

		// Token: 0x06000232 RID: 562 RVA: 0x0000B6D8 File Offset: 0x000098D8
		[return: Dynamic(new bool[] { false, false, true })]
		public static Task<IEnumerable<dynamic>> QueryAsync(this IDbConnection cnn, CommandDefinition command)
		{
			return cnn.QueryAsync<object>(typeof(SqlMapper.DapperRow), command);
		}

		// Token: 0x06000233 RID: 563 RVA: 0x0000B6EC File Offset: 0x000098EC
		[return: Dynamic(new bool[] { false, true })]
		public static Task<dynamic> QueryFirstAsync(this IDbConnection cnn, CommandDefinition command)
		{
			return cnn.QueryRowAsync<object>(SqlMapper.Row.First, typeof(SqlMapper.DapperRow), command);
		}

		// Token: 0x06000234 RID: 564 RVA: 0x0000B700 File Offset: 0x00009900
		[return: Dynamic(new bool[] { false, true })]
		public static Task<dynamic> QueryFirstOrDefaultAsync(this IDbConnection cnn, CommandDefinition command)
		{
			return cnn.QueryRowAsync<object>(SqlMapper.Row.FirstOrDefault, typeof(SqlMapper.DapperRow), command);
		}

		// Token: 0x06000235 RID: 565 RVA: 0x0000B714 File Offset: 0x00009914
		[return: Dynamic(new bool[] { false, true })]
		public static Task<dynamic> QuerySingleAsync(this IDbConnection cnn, CommandDefinition command)
		{
			return cnn.QueryRowAsync<object>(SqlMapper.Row.Single, typeof(SqlMapper.DapperRow), command);
		}

		// Token: 0x06000236 RID: 566 RVA: 0x0000B728 File Offset: 0x00009928
		[return: Dynamic(new bool[] { false, true })]
		public static Task<dynamic> QuerySingleOrDefaultAsync(this IDbConnection cnn, CommandDefinition command)
		{
			return cnn.QueryRowAsync<object>(SqlMapper.Row.SingleOrDefault, typeof(SqlMapper.DapperRow), command);
		}

		// Token: 0x06000237 RID: 567 RVA: 0x0000B73C File Offset: 0x0000993C
		public static Task<IEnumerable<T>> QueryAsync<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QueryAsync<T>(typeof(T), new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken)));
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0000B774 File Offset: 0x00009974
		public static Task<T> QueryFirstAsync<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QueryRowAsync<T>(SqlMapper.Row.First, typeof(T), new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken)));
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0000B7AC File Offset: 0x000099AC
		public static Task<T> QueryFirstOrDefaultAsync<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QueryRowAsync<T>(SqlMapper.Row.FirstOrDefault, typeof(T), new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken)));
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0000B7E4 File Offset: 0x000099E4
		public static Task<T> QuerySingleAsync<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QueryRowAsync<T>(SqlMapper.Row.Single, typeof(T), new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken)));
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0000B81C File Offset: 0x00009A1C
		public static Task<T> QuerySingleOrDefaultAsync<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QueryRowAsync<T>(SqlMapper.Row.SingleOrDefault, typeof(T), new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken)));
		}

		// Token: 0x0600023C RID: 572 RVA: 0x0000B854 File Offset: 0x00009A54
		public static Task<IEnumerable<object>> QueryAsync(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return cnn.QueryAsync<object>(type, new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken)));
		}

		// Token: 0x0600023D RID: 573 RVA: 0x0000B89C File Offset: 0x00009A9C
		public static Task<object> QueryFirstAsync(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return cnn.QueryRowAsync<object>(SqlMapper.Row.First, type, new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken)));
		}

		// Token: 0x0600023E RID: 574 RVA: 0x0000B8E4 File Offset: 0x00009AE4
		public static Task<object> QueryFirstOrDefaultAsync(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return cnn.QueryRowAsync<object>(SqlMapper.Row.FirstOrDefault, type, new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken)));
		}

		// Token: 0x0600023F RID: 575 RVA: 0x0000B92C File Offset: 0x00009B2C
		public static Task<object> QuerySingleAsync(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return cnn.QueryRowAsync<object>(SqlMapper.Row.Single, type, new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken)));
		}

		// Token: 0x06000240 RID: 576 RVA: 0x0000B974 File Offset: 0x00009B74
		public static Task<object> QuerySingleOrDefaultAsync(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			return cnn.QueryRowAsync<object>(SqlMapper.Row.SingleOrDefault, type, new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken)));
		}

		// Token: 0x06000241 RID: 577 RVA: 0x0000B9BC File Offset: 0x00009BBC
		public static Task<IEnumerable<T>> QueryAsync<T>(this IDbConnection cnn, CommandDefinition command)
		{
			return cnn.QueryAsync<T>(typeof(T), command);
		}

		// Token: 0x06000242 RID: 578 RVA: 0x0000B9D0 File Offset: 0x00009BD0
		public static Task<IEnumerable<object>> QueryAsync(this IDbConnection cnn, Type type, CommandDefinition command)
		{
			return cnn.QueryAsync<object>(type, command);
		}

		// Token: 0x06000243 RID: 579 RVA: 0x0000B9DC File Offset: 0x00009BDC
		public static Task<object> QueryFirstAsync(this IDbConnection cnn, Type type, CommandDefinition command)
		{
			return cnn.QueryRowAsync<object>(SqlMapper.Row.First, type, command);
		}

		// Token: 0x06000244 RID: 580 RVA: 0x0000B9E8 File Offset: 0x00009BE8
		public static Task<object> QueryFirstOrDefaultAsync(this IDbConnection cnn, Type type, CommandDefinition command)
		{
			return cnn.QueryRowAsync<object>(SqlMapper.Row.FirstOrDefault, type, command);
		}

		// Token: 0x06000245 RID: 581 RVA: 0x0000B9F4 File Offset: 0x00009BF4
		public static Task<object> QuerySingleAsync(this IDbConnection cnn, Type type, CommandDefinition command)
		{
			return cnn.QueryRowAsync<object>(SqlMapper.Row.Single, type, command);
		}

		// Token: 0x06000246 RID: 582 RVA: 0x0000BA00 File Offset: 0x00009C00
		public static Task<object> QuerySingleOrDefaultAsync(this IDbConnection cnn, Type type, CommandDefinition command)
		{
			return cnn.QueryRowAsync<object>(SqlMapper.Row.SingleOrDefault, type, command);
		}

		// Token: 0x06000247 RID: 583 RVA: 0x0000BA0C File Offset: 0x00009C0C
		private static Task<DbDataReader> ExecuteReaderWithFlagsFallbackAsync(DbCommand cmd, bool wasClosed, CommandBehavior behavior, CancellationToken cancellationToken)
		{
			Task<DbDataReader> task = cmd.ExecuteReaderAsync(SqlMapper.GetBehavior(wasClosed, behavior), cancellationToken);
			if (task.Status == TaskStatus.Faulted && SqlMapper.DisableCommandBehaviorOptimizations(behavior, task.Exception.InnerException))
			{
				task = cmd.ExecuteReaderAsync(SqlMapper.GetBehavior(wasClosed, behavior), cancellationToken);
			}
			return task;
		}

		// Token: 0x06000248 RID: 584 RVA: 0x0000BA60 File Offset: 0x00009C60
		private static async Task<IEnumerable<T>> QueryAsync<T>(this IDbConnection cnn, Type effectiveType, CommandDefinition command)
		{
			object parameters = command.Parameters;
			SqlMapper.Identity identity = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, effectiveType, (parameters != null) ? parameters.GetType() : null, null);
			SqlMapper.CacheInfo info = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			bool wasClosed = cnn.State == ConnectionState.Closed;
			CancellationToken cancel = command.CancellationToken;
			IEnumerable<T> enumerable;
			using (DbCommand cmd = (DbCommand)command.SetupCommand(cnn, info.ParamReader))
			{
				DbDataReader reader = null;
				try
				{
					if (wasClosed)
					{
						await ((DbConnection)cnn).OpenAsync(cancel).ConfigureAwait(false);
					}
					DbDataReader dbDataReader = (reader = await SqlMapper.ExecuteReaderWithFlagsFallbackAsync(cmd, wasClosed, CommandBehavior.SingleResult | CommandBehavior.SequentialAccess, cancel).ConfigureAwait(false));
					SqlMapper.DeserializerState deserializerState = info.Deserializer;
					int columnHash = SqlMapper.GetColumnHash(reader, 0, -1);
					if (deserializerState.Func == null || deserializerState.Hash != columnHash)
					{
						SqlMapper.CacheInfo cacheInfo = info;
						SqlMapper.DeserializerState deserializerState2 = new SqlMapper.DeserializerState(columnHash, SqlMapper.GetDeserializer(effectiveType, reader, 0, -1, false));
						cacheInfo.Deserializer = deserializerState2;
						deserializerState = deserializerState2;
						if (command.AddToCache)
						{
							SqlMapper.SetQueryCache(identity, info);
						}
					}
					Func<IDataReader, object> func = deserializerState.Func;
					if (command.Buffered)
					{
						List<T> buffer = new List<T>();
						Type convertToType = Nullable.GetUnderlyingType(effectiveType) ?? effectiveType;
						while (await reader.ReadAsync(cancel).ConfigureAwait(false))
						{
							object obj = func(reader);
							if (obj == null || obj is T)
							{
								buffer.Add((T)((object)obj));
							}
							else
							{
								buffer.Add((T)((object)Convert.ChangeType(obj, convertToType, CultureInfo.InvariantCulture)));
							}
						}
						while (await reader.NextResultAsync(cancel).ConfigureAwait(false))
						{
						}
						command.OnCompleted();
						enumerable = buffer;
					}
					else
					{
						wasClosed = false;
						IEnumerable<T> enumerable2 = SqlMapper.ExecuteReaderSync<T>(reader, func, command.Parameters);
						reader = null;
						enumerable = enumerable2;
					}
				}
				finally
				{
					DbDataReader dbDataReader = reader;
					try
					{
					}
					finally
					{
						int num;
						if (num < 0 && dbDataReader != null)
						{
							((IDisposable)dbDataReader).Dispose();
						}
					}
					if (wasClosed)
					{
						cnn.Close();
					}
				}
			}
			return enumerable;
		}

		// Token: 0x06000249 RID: 585 RVA: 0x0000BABC File Offset: 0x00009CBC
		private static async Task<T> QueryRowAsync<T>(this IDbConnection cnn, SqlMapper.Row row, Type effectiveType, CommandDefinition command)
		{
			object parameters = command.Parameters;
			SqlMapper.Identity identity = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, effectiveType, (parameters != null) ? parameters.GetType() : null, null);
			SqlMapper.CacheInfo info = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			bool wasClosed = cnn.State == ConnectionState.Closed;
			CancellationToken cancel = command.CancellationToken;
			T t;
			using (DbCommand cmd = (DbCommand)command.SetupCommand(cnn, info.ParamReader))
			{
				DbDataReader reader = null;
				try
				{
					if (wasClosed)
					{
						await ((DbConnection)cnn).OpenAsync(cancel).ConfigureAwait(false);
					}
					DbDataReader dbDataReader = (reader = await SqlMapper.ExecuteReaderWithFlagsFallbackAsync(cmd, wasClosed, ((row & SqlMapper.Row.Single) != SqlMapper.Row.First) ? (CommandBehavior.SingleResult | CommandBehavior.SequentialAccess) : (CommandBehavior.SingleResult | CommandBehavior.SingleRow | CommandBehavior.SequentialAccess), cancel).ConfigureAwait(false));
					T result = default(T);
					if (await reader.ReadAsync(cancel).ConfigureAwait(false) && reader.FieldCount != 0)
					{
						SqlMapper.DeserializerState deserializerState = info.Deserializer;
						int columnHash = SqlMapper.GetColumnHash(reader, 0, -1);
						if (deserializerState.Func == null || deserializerState.Hash != columnHash)
						{
							SqlMapper.CacheInfo cacheInfo = info;
							SqlMapper.DeserializerState deserializerState2 = new SqlMapper.DeserializerState(columnHash, SqlMapper.GetDeserializer(effectiveType, reader, 0, -1, false));
							cacheInfo.Deserializer = deserializerState2;
							deserializerState = deserializerState2;
							if (command.AddToCache)
							{
								SqlMapper.SetQueryCache(identity, info);
							}
						}
						object obj = deserializerState.Func(reader);
						if (obj == null || obj is T)
						{
							result = (T)((object)obj);
						}
						else
						{
							result = (T)((object)Convert.ChangeType(obj, Nullable.GetUnderlyingType(effectiveType) ?? effectiveType, CultureInfo.InvariantCulture));
						}
						bool flag = (row & SqlMapper.Row.Single) > SqlMapper.Row.First;
						if (flag)
						{
							flag = await reader.ReadAsync(cancel).ConfigureAwait(false);
						}
						if (flag)
						{
							SqlMapper.ThrowMultipleRows(row);
						}
						while (await reader.ReadAsync(cancel).ConfigureAwait(false))
						{
						}
					}
					else if ((row & SqlMapper.Row.FirstOrDefault) == SqlMapper.Row.First)
					{
						SqlMapper.ThrowZeroRows(row);
					}
					while (await reader.NextResultAsync(cancel).ConfigureAwait(false))
					{
					}
					t = result;
				}
				finally
				{
					DbDataReader dbDataReader = reader;
					try
					{
					}
					finally
					{
						int num;
						if (num < 0 && dbDataReader != null)
						{
							((IDisposable)dbDataReader).Dispose();
						}
					}
					if (wasClosed)
					{
						cnn.Close();
					}
				}
			}
			return t;
		}

		// Token: 0x0600024A RID: 586 RVA: 0x0000BB20 File Offset: 0x00009D20
		public static Task<int> ExecuteAsync(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.ExecuteAsync(new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken)));
		}

		// Token: 0x0600024B RID: 587 RVA: 0x0000BB50 File Offset: 0x00009D50
		public static Task<int> ExecuteAsync(this IDbConnection cnn, CommandDefinition command)
		{
			object parameters = command.Parameters;
			IEnumerable multiExec = SqlMapper.GetMultiExec(parameters);
			if (multiExec != null)
			{
				return SqlMapper.ExecuteMultiImplAsync(cnn, command, multiExec);
			}
			return SqlMapper.ExecuteImplAsync(cnn, command, parameters);
		}

		// Token: 0x0600024C RID: 588 RVA: 0x0000BB88 File Offset: 0x00009D88
		private static async Task<int> ExecuteMultiImplAsync(IDbConnection cnn, CommandDefinition command, IEnumerable multiExec)
		{
			bool isFirst = true;
			int total = 0;
			bool wasClosed = cnn.State == ConnectionState.Closed;
			try
			{
				if (wasClosed)
				{
					await ((DbConnection)cnn).OpenAsync(command.CancellationToken).ConfigureAwait(false);
				}
				SqlMapper.CacheInfo info = null;
				string masterSql = null;
				if ((command.Flags & CommandFlags.Pipelined) != CommandFlags.None)
				{
					Queue<SqlMapper.AsyncExecState> pending = new Queue<SqlMapper.AsyncExecState>(100);
					DbCommand cmd = null;
					try
					{
						foreach (object obj in multiExec)
						{
							if (isFirst)
							{
								isFirst = false;
								cmd = (DbCommand)command.SetupCommand(cnn, null);
								masterSql = cmd.CommandText;
								info = SqlMapper.GetCacheInfo(new SqlMapper.Identity(command.CommandText, new CommandType?(cmd.CommandType), cnn, null, obj.GetType(), null), obj, command.AddToCache);
							}
							else if (pending.Count >= 100)
							{
								SqlMapper.AsyncExecState recycled = pending.Dequeue();
								int num = total;
								total = num + await recycled.Task.ConfigureAwait(false);
								cmd = recycled.Command;
								cmd.CommandText = masterSql;
								cmd.Parameters.Clear();
								recycled = default(SqlMapper.AsyncExecState);
							}
							else
							{
								cmd = (DbCommand)command.SetupCommand(cnn, null);
							}
							info.ParamReader(cmd, obj);
							pending.Enqueue(new SqlMapper.AsyncExecState(cmd, cmd.ExecuteNonQueryAsync(command.CancellationToken)));
							cmd = null;
							obj = null;
						}
						IEnumerator enumerator = null;
						while (pending.Count != 0)
						{
							SqlMapper.AsyncExecState asyncExecState = pending.Dequeue();
							using (asyncExecState.Command)
							{
							}
							int num = total;
							total = num + await asyncExecState.Task.ConfigureAwait(false);
						}
					}
					finally
					{
						DbCommand dbCommand = cmd;
						int num2;
						try
						{
							goto IL_04D1;
						}
						finally
						{
							if (num2 < 0 && dbCommand != null)
							{
								((IDisposable)dbCommand).Dispose();
							}
						}
						IL_04A4:
						dbCommand = pending.Dequeue().Command;
						try
						{
						}
						finally
						{
							if (num2 < 0 && dbCommand != null)
							{
								((IDisposable)dbCommand).Dispose();
							}
						}
						IL_04D1:
						if (pending.Count != 0)
						{
							goto IL_04A4;
						}
					}
					pending = null;
					cmd = null;
				}
				else
				{
					using (DbCommand cmd2 = (DbCommand)command.SetupCommand(cnn, null))
					{
						foreach (object obj2 in multiExec)
						{
							if (isFirst)
							{
								masterSql = cmd2.CommandText;
								isFirst = false;
								info = SqlMapper.GetCacheInfo(new SqlMapper.Identity(command.CommandText, new CommandType?(cmd2.CommandType), cnn, null, obj2.GetType(), null), obj2, command.AddToCache);
							}
							else
							{
								cmd2.CommandText = masterSql;
								cmd2.Parameters.Clear();
							}
							info.ParamReader(cmd2, obj2);
							int num = total;
							total = num + await cmd2.ExecuteNonQueryAsync(command.CancellationToken).ConfigureAwait(false);
						}
						IEnumerator enumerator = null;
					}
					DbCommand cmd2 = null;
				}
				command.OnCompleted();
				info = null;
				masterSql = null;
			}
			finally
			{
				if (wasClosed)
				{
					cnn.Close();
				}
			}
			return total;
		}

		// Token: 0x0600024D RID: 589 RVA: 0x0000BBE4 File Offset: 0x00009DE4
		private static async Task<int> ExecuteImplAsync(IDbConnection cnn, CommandDefinition command, object param)
		{
			SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, null, (param != null) ? param.GetType() : null, null), param, command.AddToCache);
			bool wasClosed = cnn.State == ConnectionState.Closed;
			int num;
			using (DbCommand cmd = (DbCommand)command.SetupCommand(cnn, cacheInfo.ParamReader))
			{
				try
				{
					if (wasClosed)
					{
						await ((DbConnection)cnn).OpenAsync(command.CancellationToken).ConfigureAwait(false);
					}
					num = await cmd.ExecuteNonQueryAsync(command.CancellationToken).ConfigureAwait(false);
					command.OnCompleted();
				}
				finally
				{
					if (wasClosed)
					{
						cnn.Close();
					}
				}
			}
			return num;
		}

		// Token: 0x0600024E RID: 590 RVA: 0x0000BC40 File Offset: 0x00009E40
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMapAsync<TFirst, TSecond, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken)), map, splitOn);
		}

		// Token: 0x0600024F RID: 591 RVA: 0x0000BC80 File Offset: 0x00009E80
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TReturn>(this IDbConnection cnn, CommandDefinition command, Func<TFirst, TSecond, TReturn> map, string splitOn = "Id")
		{
			return cnn.MultiMapAsync<TFirst, TSecond, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(command, map, splitOn);
		}

		// Token: 0x06000250 RID: 592 RVA: 0x0000BC8C File Offset: 0x00009E8C
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken)), map, splitOn);
		}

		// Token: 0x06000251 RID: 593 RVA: 0x0000BCCC File Offset: 0x00009ECC
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TReturn>(this IDbConnection cnn, CommandDefinition command, Func<TFirst, TSecond, TThird, TReturn> map, string splitOn = "Id")
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(command, map, splitOn);
		}

		// Token: 0x06000252 RID: 594 RVA: 0x0000BCD8 File Offset: 0x00009ED8
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TFourth, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, TFourth, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken)), map, splitOn);
		}

		// Token: 0x06000253 RID: 595 RVA: 0x0000BD18 File Offset: 0x00009F18
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TReturn>(this IDbConnection cnn, CommandDefinition command, Func<TFirst, TSecond, TThird, TFourth, TReturn> map, string splitOn = "Id")
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, TFourth, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(command, map, splitOn);
		}

		// Token: 0x06000254 RID: 596 RVA: 0x0000BD24 File Offset: 0x00009F24
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, TFourth, TFifth, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken)), map, splitOn);
		}

		// Token: 0x06000255 RID: 597 RVA: 0x0000BD64 File Offset: 0x00009F64
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(this IDbConnection cnn, CommandDefinition command, Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> map, string splitOn = "Id")
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, TFourth, TFifth, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(command, map, splitOn);
		}

		// Token: 0x06000256 RID: 598 RVA: 0x0000BD70 File Offset: 0x00009F70
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, SqlMapper.DontMap, TReturn>(new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken)), map, splitOn);
		}

		// Token: 0x06000257 RID: 599 RVA: 0x0000BDB0 File Offset: 0x00009FB0
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(this IDbConnection cnn, CommandDefinition command, Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> map, string splitOn = "Id")
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, SqlMapper.DontMap, TReturn>(command, map, splitOn);
		}

		// Token: 0x06000258 RID: 600 RVA: 0x0000BDBC File Offset: 0x00009FBC
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken)), map, splitOn);
		}

		// Token: 0x06000259 RID: 601 RVA: 0x0000BDFC File Offset: 0x00009FFC
		public static Task<IEnumerable<TReturn>> QueryAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(this IDbConnection cnn, CommandDefinition command, Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> map, string splitOn = "Id")
		{
			return cnn.MultiMapAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(command, map, splitOn);
		}

		// Token: 0x0600025A RID: 602 RVA: 0x0000BE08 File Offset: 0x0000A008
		private static async Task<IEnumerable<TReturn>> MultiMapAsync<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(this IDbConnection cnn, CommandDefinition command, Delegate map, string splitOn)
		{
			object parameters = command.Parameters;
			SqlMapper.Identity identity = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, typeof(TFirst), (parameters != null) ? parameters.GetType() : null, new Type[]
			{
				typeof(TFirst),
				typeof(TSecond),
				typeof(TThird),
				typeof(TFourth),
				typeof(TFifth),
				typeof(TSixth),
				typeof(TSeventh)
			});
			SqlMapper.CacheInfo info = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			bool wasClosed = cnn.State == ConnectionState.Closed;
			IEnumerable<TReturn> enumerable2;
			try
			{
				if (wasClosed)
				{
					await ((DbConnection)cnn).OpenAsync(command.CancellationToken).ConfigureAwait(false);
				}
				using (DbCommand cmd = (DbCommand)command.SetupCommand(cnn, info.ParamReader))
				{
					using (DbDataReader dbDataReader = await SqlMapper.ExecuteReaderWithFlagsFallbackAsync(cmd, wasClosed, CommandBehavior.SingleResult | CommandBehavior.SequentialAccess, command.CancellationToken).ConfigureAwait(false))
					{
						if (!command.Buffered)
						{
							wasClosed = false;
						}
						IEnumerable<TReturn> enumerable = SqlMapper.MultiMapImpl<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>((IDbConnection)null, CommandDefinition.ForCallback(command.Parameters), map, splitOn, dbDataReader, identity, true);
						enumerable2 = (command.Buffered ? enumerable.ToList<TReturn>() : enumerable);
					}
				}
			}
			finally
			{
				if (wasClosed)
				{
					cnn.Close();
				}
			}
			return enumerable2;
		}

		// Token: 0x0600025B RID: 603 RVA: 0x0000BE6C File Offset: 0x0000A06C
		public static Task<IEnumerable<TReturn>> QueryAsync<TReturn>(this IDbConnection cnn, string sql, Type[] types, Func<object[], TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken));
			return cnn.MultiMapAsync<TReturn>(commandDefinition, types, map, splitOn);
		}

		// Token: 0x0600025C RID: 604 RVA: 0x0000BEB0 File Offset: 0x0000A0B0
		private static async Task<IEnumerable<TReturn>> MultiMapAsync<TReturn>(this IDbConnection cnn, CommandDefinition command, Type[] types, Func<object[], TReturn> map, string splitOn)
		{
			if (types.Length < 1)
			{
				throw new ArgumentException("you must provide at least one type to deserialize");
			}
			object parameters = command.Parameters;
			SqlMapper.Identity identity = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, types[0], (parameters != null) ? parameters.GetType() : null, types);
			SqlMapper.CacheInfo info = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			bool wasClosed = cnn.State == ConnectionState.Closed;
			IEnumerable<TReturn> enumerable2;
			try
			{
				if (wasClosed)
				{
					await ((DbConnection)cnn).OpenAsync().ConfigureAwait(false);
				}
				using (DbCommand cmd = (DbCommand)command.SetupCommand(cnn, info.ParamReader))
				{
					using (DbDataReader dbDataReader = await SqlMapper.ExecuteReaderWithFlagsFallbackAsync(cmd, wasClosed, CommandBehavior.SingleResult | CommandBehavior.SequentialAccess, command.CancellationToken).ConfigureAwait(false))
					{
						IEnumerable<TReturn> enumerable = SqlMapper.MultiMapImpl<TReturn>((IDbConnection)null, default(CommandDefinition), types, map, splitOn, dbDataReader, identity, true);
						enumerable2 = (command.Buffered ? enumerable.ToList<TReturn>() : enumerable);
					}
				}
			}
			finally
			{
				if (wasClosed)
				{
					cnn.Close();
				}
			}
			return enumerable2;
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0000BF1C File Offset: 0x0000A11C
		private static IEnumerable<T> ExecuteReaderSync<T>(IDataReader reader, Func<IDataReader, object> func, object parameters)
		{
			using (reader)
			{
				while (reader.Read())
				{
					yield return (T)((object)func(reader));
				}
				while (reader.NextResult())
				{
				}
				SqlMapper.IParameterCallbacks parameterCallbacks = parameters as SqlMapper.IParameterCallbacks;
				if (parameterCallbacks != null)
				{
					parameterCallbacks.OnCompleted();
				}
			}
			IDataReader dataReader = null;
			yield break;
			yield break;
		}

		// Token: 0x0600025E RID: 606 RVA: 0x0000BF3C File Offset: 0x0000A13C
		public static Task<SqlMapper.GridReader> QueryMultipleAsync(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			return cnn.QueryMultipleAsync(commandDefinition);
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0000BF6C File Offset: 0x0000A16C
		public static async Task<SqlMapper.GridReader> QueryMultipleAsync(this IDbConnection cnn, CommandDefinition command)
		{
			object parameters = command.Parameters;
			SqlMapper.Identity identity = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, typeof(SqlMapper.GridReader), (parameters != null) ? parameters.GetType() : null, null);
			SqlMapper.CacheInfo info = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			DbCommand cmd = null;
			IDataReader reader = null;
			bool wasClosed = cnn.State == ConnectionState.Closed;
			SqlMapper.GridReader gridReader;
			try
			{
				if (wasClosed)
				{
					await ((DbConnection)cnn).OpenAsync(command.CancellationToken).ConfigureAwait(false);
				}
				cmd = (DbCommand)command.SetupCommand(cnn, info.ParamReader);
				reader = await SqlMapper.ExecuteReaderWithFlagsFallbackAsync(cmd, wasClosed, CommandBehavior.SequentialAccess, command.CancellationToken).ConfigureAwait(false);
				gridReader = new SqlMapper.GridReader(cmd, reader, identity, command.Parameters as DynamicParameters, command.AddToCache, command.CancellationToken);
				wasClosed = false;
			}
			catch
			{
				if (reader != null)
				{
					if (!reader.IsClosed)
					{
						try
						{
							cmd.Cancel();
						}
						catch
						{
						}
					}
					reader.Dispose();
				}
				DbCommand dbCommand = cmd;
				if (dbCommand != null)
				{
					dbCommand.Dispose();
				}
				if (wasClosed)
				{
					cnn.Close();
				}
				throw;
			}
			return gridReader;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0000BFC0 File Offset: 0x0000A1C0
		public static Task<IDataReader> ExecuteReaderAsync(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			return SqlMapper.ExecuteReaderImplAsync(cnn, commandDefinition);
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0000BFF0 File Offset: 0x0000A1F0
		public static Task<IDataReader> ExecuteReaderAsync(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.ExecuteReaderImplAsync(cnn, command);
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0000BFFC File Offset: 0x0000A1FC
		private static async Task<IDataReader> ExecuteReaderImplAsync(IDbConnection cnn, CommandDefinition command)
		{
			Action<IDbCommand, object> parameterReader = SqlMapper.GetParameterReader(cnn, ref command);
			DbCommand cmd = null;
			bool wasClosed = cnn.State == ConnectionState.Closed;
			IDataReader dataReader;
			try
			{
				cmd = (DbCommand)command.SetupCommand(cnn, parameterReader);
				if (wasClosed)
				{
					await ((DbConnection)cnn).OpenAsync(command.CancellationToken).ConfigureAwait(false);
				}
				dataReader = await SqlMapper.ExecuteReaderWithFlagsFallbackAsync(cmd, wasClosed, CommandBehavior.Default, command.CancellationToken).ConfigureAwait(false);
				wasClosed = false;
			}
			finally
			{
				if (wasClosed)
				{
					cnn.Close();
				}
				DbCommand dbCommand = cmd;
				if (dbCommand != null)
				{
					dbCommand.Dispose();
				}
			}
			return dataReader;
		}

		// Token: 0x06000263 RID: 611 RVA: 0x0000C050 File Offset: 0x0000A250
		public static Task<object> ExecuteScalarAsync(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			return SqlMapper.ExecuteScalarImplAsync<object>(cnn, commandDefinition);
		}

		// Token: 0x06000264 RID: 612 RVA: 0x0000C080 File Offset: 0x0000A280
		public static Task<T> ExecuteScalarAsync<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			return SqlMapper.ExecuteScalarImplAsync<T>(cnn, commandDefinition);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0000C0B0 File Offset: 0x0000A2B0
		public static Task<object> ExecuteScalarAsync(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.ExecuteScalarImplAsync<object>(cnn, command);
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0000C0BC File Offset: 0x0000A2BC
		public static Task<T> ExecuteScalarAsync<T>(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.ExecuteScalarImplAsync<T>(cnn, command);
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0000C0C8 File Offset: 0x0000A2C8
		private static async Task<T> ExecuteScalarImplAsync<T>(IDbConnection cnn, CommandDefinition command)
		{
			Action<IDbCommand, object> action = null;
			object parameters = command.Parameters;
			if (parameters != null)
			{
				action = SqlMapper.GetCacheInfo(new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, null, parameters.GetType(), null), command.Parameters, command.AddToCache).ParamReader;
			}
			DbCommand cmd = null;
			bool wasClosed = cnn.State == ConnectionState.Closed;
			object obj;
			try
			{
				cmd = (DbCommand)command.SetupCommand(cnn, action);
				if (wasClosed)
				{
					await ((DbConnection)cnn).OpenAsync(command.CancellationToken).ConfigureAwait(false);
				}
				obj = await cmd.ExecuteScalarAsync(command.CancellationToken).ConfigureAwait(false);
				command.OnCompleted();
			}
			finally
			{
				if (wasClosed)
				{
					cnn.Close();
				}
				DbCommand dbCommand = cmd;
				if (dbCommand != null)
				{
					dbCommand.Dispose();
				}
			}
			return SqlMapper.Parse<T>(obj);
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0000C11C File Offset: 0x0000A31C
		private static int GetColumnHash(IDataReader reader, int startBound = 0, int length = -1)
		{
			int num = ((length < 0) ? reader.FieldCount : (startBound + length));
			int num2 = -37 * startBound + num;
			for (int i = startBound; i < num; i++)
			{
				object name = reader.GetName(i);
				int num3 = -79 * (num2 * 31 + ((name != null) ? name.GetHashCode() : 0));
				Type fieldType = reader.GetFieldType(i);
				num2 = num3 + ((fieldType != null) ? fieldType.GetHashCode() : 0);
			}
			return num2;
		}

		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000269 RID: 617 RVA: 0x0000C198 File Offset: 0x0000A398
		// (remove) Token: 0x0600026A RID: 618 RVA: 0x0000C1D0 File Offset: 0x0000A3D0
		public static event EventHandler QueryCachePurged;

		// Token: 0x0600026B RID: 619 RVA: 0x0000C208 File Offset: 0x0000A408
		private static void OnQueryCachePurged()
		{
			EventHandler queryCachePurged = SqlMapper.QueryCachePurged;
			if (queryCachePurged == null)
			{
				return;
			}
			queryCachePurged(null, EventArgs.Empty);
		}

		// Token: 0x0600026C RID: 620 RVA: 0x0000C224 File Offset: 0x0000A424
		private static void SetQueryCache(SqlMapper.Identity key, SqlMapper.CacheInfo value)
		{
			if (Interlocked.Increment(ref SqlMapper.collect) == 1000)
			{
				SqlMapper.CollectCacheGarbage();
			}
			SqlMapper._queryCache[key] = value;
		}

		// Token: 0x0600026D RID: 621 RVA: 0x0000C24C File Offset: 0x0000A44C
		private static void CollectCacheGarbage()
		{
			try
			{
				foreach (KeyValuePair<SqlMapper.Identity, SqlMapper.CacheInfo> keyValuePair in SqlMapper._queryCache)
				{
					if (keyValuePair.Value.GetHitCount() <= 0)
					{
						SqlMapper.CacheInfo cacheInfo;
						SqlMapper._queryCache.TryRemove(keyValuePair.Key, out cacheInfo);
					}
				}
			}
			finally
			{
				Interlocked.Exchange(ref SqlMapper.collect, 0);
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x0000C2DC File Offset: 0x0000A4DC
		private static bool TryGetQueryCache(SqlMapper.Identity key, out SqlMapper.CacheInfo value)
		{
			if (SqlMapper._queryCache.TryGetValue(key, out value))
			{
				value.RecordHit();
				return true;
			}
			value = null;
			return false;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x0000C2FC File Offset: 0x0000A4FC
		public static void PurgeQueryCache()
		{
			SqlMapper._queryCache.Clear();
			SqlMapper.TypeDeserializerCache.Purge();
			SqlMapper.OnQueryCachePurged();
		}

		// Token: 0x06000270 RID: 624 RVA: 0x0000C314 File Offset: 0x0000A514
		private static void PurgeQueryCacheByType(Type type)
		{
			foreach (KeyValuePair<SqlMapper.Identity, SqlMapper.CacheInfo> keyValuePair in SqlMapper._queryCache)
			{
				if (keyValuePair.Key.type == type)
				{
					SqlMapper.CacheInfo cacheInfo;
					SqlMapper._queryCache.TryRemove(keyValuePair.Key, out cacheInfo);
				}
			}
			SqlMapper.TypeDeserializerCache.Purge(type);
		}

		// Token: 0x06000271 RID: 625 RVA: 0x0000C394 File Offset: 0x0000A594
		public static int GetCachedSQLCount()
		{
			return SqlMapper._queryCache.Count;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x0000C3A0 File Offset: 0x0000A5A0
		public static IEnumerable<Tuple<string, string, int>> GetCachedSQL(int ignoreHitCountAbove = 2147483647)
		{
			IEnumerable<Tuple<string, string, int>> enumerable = SqlMapper._queryCache.Select<KeyValuePair<SqlMapper.Identity, SqlMapper.CacheInfo>, Tuple<string, string, int>>((KeyValuePair<SqlMapper.Identity, SqlMapper.CacheInfo> pair) => Tuple.Create<string, string, int>(pair.Key.connectionString, pair.Key.sql, pair.Value.GetHitCount()));
			if (ignoreHitCountAbove < 2147483647)
			{
				enumerable = enumerable.Where<Tuple<string, string, int>>((Tuple<string, string, int> tuple) => tuple.Item3 <= ignoreHitCountAbove);
			}
			return enumerable;
		}

		// Token: 0x06000273 RID: 627 RVA: 0x0000C410 File Offset: 0x0000A610
		public static IEnumerable<Tuple<int, int>> GetHashCollissions()
		{
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (SqlMapper.Identity identity in SqlMapper._queryCache.Keys)
			{
				int num;
				if (!dictionary.TryGetValue(identity.hashCode, out num))
				{
					dictionary.Add(identity.hashCode, 1);
				}
				else
				{
					dictionary[identity.hashCode] = num + 1;
				}
			}
			return from pair in dictionary
				where pair.Value > 1
				select Tuple.Create<int, int>(pair.Key, pair.Value);
		}

		// Token: 0x06000274 RID: 628 RVA: 0x0000C4EC File Offset: 0x0000A6EC
		static SqlMapper()
		{
			Dictionary<Type, DbType> dictionary = new Dictionary<Type, DbType>();
			Type typeFromHandle = typeof(byte);
			dictionary[typeFromHandle] = DbType.Byte;
			Type typeFromHandle2 = typeof(sbyte);
			dictionary[typeFromHandle2] = DbType.SByte;
			Type typeFromHandle3 = typeof(short);
			dictionary[typeFromHandle3] = DbType.Int16;
			Type typeFromHandle4 = typeof(ushort);
			dictionary[typeFromHandle4] = DbType.UInt16;
			Type typeFromHandle5 = typeof(int);
			dictionary[typeFromHandle5] = DbType.Int32;
			Type typeFromHandle6 = typeof(uint);
			dictionary[typeFromHandle6] = DbType.UInt32;
			Type typeFromHandle7 = typeof(long);
			dictionary[typeFromHandle7] = DbType.Int64;
			Type typeFromHandle8 = typeof(ulong);
			dictionary[typeFromHandle8] = DbType.UInt64;
			Type typeFromHandle9 = typeof(float);
			dictionary[typeFromHandle9] = DbType.Single;
			Type typeFromHandle10 = typeof(double);
			dictionary[typeFromHandle10] = DbType.Double;
			Type typeFromHandle11 = typeof(decimal);
			dictionary[typeFromHandle11] = DbType.Decimal;
			Type typeFromHandle12 = typeof(bool);
			dictionary[typeFromHandle12] = DbType.Boolean;
			Type typeFromHandle13 = typeof(string);
			dictionary[typeFromHandle13] = DbType.String;
			Type typeFromHandle14 = typeof(char);
			dictionary[typeFromHandle14] = DbType.StringFixedLength;
			Type typeFromHandle15 = typeof(Guid);
			dictionary[typeFromHandle15] = DbType.Guid;
			Type typeFromHandle16 = typeof(DateTime);
			dictionary[typeFromHandle16] = DbType.DateTime;
			Type typeFromHandle17 = typeof(DateTimeOffset);
			dictionary[typeFromHandle17] = DbType.DateTimeOffset;
			Type typeFromHandle18 = typeof(TimeSpan);
			dictionary[typeFromHandle18] = DbType.Time;
			Type typeFromHandle19 = typeof(byte[]);
			dictionary[typeFromHandle19] = DbType.Binary;
			Type typeFromHandle20 = typeof(byte?);
			dictionary[typeFromHandle20] = DbType.Byte;
			Type typeFromHandle21 = typeof(sbyte?);
			dictionary[typeFromHandle21] = DbType.SByte;
			Type typeFromHandle22 = typeof(short?);
			dictionary[typeFromHandle22] = DbType.Int16;
			Type typeFromHandle23 = typeof(ushort?);
			dictionary[typeFromHandle23] = DbType.UInt16;
			Type typeFromHandle24 = typeof(int?);
			dictionary[typeFromHandle24] = DbType.Int32;
			Type typeFromHandle25 = typeof(uint?);
			dictionary[typeFromHandle25] = DbType.UInt32;
			Type typeFromHandle26 = typeof(long?);
			dictionary[typeFromHandle26] = DbType.Int64;
			Type typeFromHandle27 = typeof(ulong?);
			dictionary[typeFromHandle27] = DbType.UInt64;
			Type typeFromHandle28 = typeof(float?);
			dictionary[typeFromHandle28] = DbType.Single;
			Type typeFromHandle29 = typeof(double?);
			dictionary[typeFromHandle29] = DbType.Double;
			Type typeFromHandle30 = typeof(decimal?);
			dictionary[typeFromHandle30] = DbType.Decimal;
			Type typeFromHandle31 = typeof(bool?);
			dictionary[typeFromHandle31] = DbType.Boolean;
			Type typeFromHandle32 = typeof(char?);
			dictionary[typeFromHandle32] = DbType.StringFixedLength;
			Type typeFromHandle33 = typeof(Guid?);
			dictionary[typeFromHandle33] = DbType.Guid;
			Type typeFromHandle34 = typeof(DateTime?);
			dictionary[typeFromHandle34] = DbType.DateTime;
			Type typeFromHandle35 = typeof(DateTimeOffset?);
			dictionary[typeFromHandle35] = DbType.DateTimeOffset;
			Type typeFromHandle36 = typeof(TimeSpan?);
			dictionary[typeFromHandle36] = DbType.Time;
			Type typeFromHandle37 = typeof(object);
			dictionary[typeFromHandle37] = DbType.Object;
			SqlMapper.typeMap = dictionary;
			SqlMapper.ResetTypeHandlers(false);
		}

		// Token: 0x06000275 RID: 629 RVA: 0x0000CA84 File Offset: 0x0000AC84
		public static void ResetTypeHandlers()
		{
			SqlMapper.ResetTypeHandlers(true);
		}

		// Token: 0x06000276 RID: 630 RVA: 0x0000CA8C File Offset: 0x0000AC8C
		private static void ResetTypeHandlers(bool clone)
		{
			SqlMapper.typeHandlers = new Dictionary<Type, SqlMapper.ITypeHandler>();
			SqlMapper.AddTypeHandlerImpl(typeof(DataTable), new DataTableHandler(), clone);
			try
			{
				SqlMapper.AddSqlDataRecordsTypeHandler(clone);
			}
			catch
			{
			}
			SqlMapper.AddTypeHandlerImpl(typeof(XmlDocument), new XmlDocumentHandler(), clone);
			SqlMapper.AddTypeHandlerImpl(typeof(XDocument), new XDocumentHandler(), clone);
			SqlMapper.AddTypeHandlerImpl(typeof(XElement), new XElementHandler(), clone);
			SqlMapper.allowedCommandBehaviors = (CommandBehavior)(-1);
		}

		// Token: 0x06000277 RID: 631 RVA: 0x0000CB20 File Offset: 0x0000AD20
		[MethodImpl(MethodImplOptions.NoInlining)]
		private static void AddSqlDataRecordsTypeHandler(bool clone)
		{
			SqlMapper.AddTypeHandlerImpl(typeof(IEnumerable<SqlDataRecord>), new SqlDataRecordHandler(), clone);
		}

		// Token: 0x06000278 RID: 632 RVA: 0x0000CB38 File Offset: 0x0000AD38
		public static void AddTypeMap(Type type, DbType dbType)
		{
			Dictionary<Type, DbType> dictionary = SqlMapper.typeMap;
			DbType dbType2;
			if (dictionary.TryGetValue(type, out dbType2) && dbType2 == dbType)
			{
				return;
			}
			Dictionary<Type, DbType> dictionary2 = new Dictionary<Type, DbType>(dictionary);
			dictionary2[type] = dbType;
			SqlMapper.typeMap = dictionary2;
		}

		// Token: 0x06000279 RID: 633 RVA: 0x0000CB7C File Offset: 0x0000AD7C
		public static void AddTypeHandler(Type type, SqlMapper.ITypeHandler handler)
		{
			SqlMapper.AddTypeHandlerImpl(type, handler, true);
		}

		// Token: 0x0600027A RID: 634 RVA: 0x0000CB88 File Offset: 0x0000AD88
		internal static bool HasTypeHandler(Type type)
		{
			return SqlMapper.typeHandlers.ContainsKey(type);
		}

		// Token: 0x0600027B RID: 635 RVA: 0x0000CB98 File Offset: 0x0000AD98
		public static void AddTypeHandlerImpl(Type type, SqlMapper.ITypeHandler handler, bool clone)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Type type2 = null;
			if (type.IsValueType())
			{
				Type underlyingType = Nullable.GetUnderlyingType(type);
				if (underlyingType == null)
				{
					type2 = typeof(Nullable<>).MakeGenericType(new Type[] { type });
				}
				else
				{
					type2 = type;
					type = underlyingType;
				}
			}
			Dictionary<Type, SqlMapper.ITypeHandler> dictionary = SqlMapper.typeHandlers;
			SqlMapper.ITypeHandler typeHandler;
			if (dictionary.TryGetValue(type, out typeHandler) && handler == typeHandler)
			{
				return;
			}
			Dictionary<Type, SqlMapper.ITypeHandler> dictionary2 = (clone ? new Dictionary<Type, SqlMapper.ITypeHandler>(dictionary) : dictionary);
			typeof(SqlMapper.TypeHandlerCache<>).MakeGenericType(new Type[] { type }).GetMethod("SetHandler", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { handler });
			if (type2 != null)
			{
				typeof(SqlMapper.TypeHandlerCache<>).MakeGenericType(new Type[] { type2 }).GetMethod("SetHandler", BindingFlags.Static | BindingFlags.NonPublic).Invoke(null, new object[] { handler });
			}
			if (handler == null)
			{
				dictionary2.Remove(type);
				if (type2 != null)
				{
					dictionary2.Remove(type2);
				}
			}
			else
			{
				dictionary2[type] = handler;
				if (type2 != null)
				{
					dictionary2[type2] = handler;
				}
			}
			SqlMapper.typeHandlers = dictionary2;
		}

		// Token: 0x0600027C RID: 636 RVA: 0x0000CCFC File Offset: 0x0000AEFC
		public static void AddTypeHandler<T>(SqlMapper.TypeHandler<T> handler)
		{
			SqlMapper.AddTypeHandlerImpl(typeof(T), handler, true);
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000CD10 File Offset: 0x0000AF10
		[Obsolete("This method is for internal use only", false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static DbType GetDbType(object value)
		{
			if (value == null || value is DBNull)
			{
				return DbType.Object;
			}
			SqlMapper.ITypeHandler typeHandler;
			return SqlMapper.LookupDbType(value.GetType(), "n/a", false, out typeHandler);
		}

		// Token: 0x0600027E RID: 638 RVA: 0x0000CD48 File Offset: 0x0000AF48
		[Obsolete("This method is for internal use only", false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static DbType LookupDbType(Type type, string name, bool demand, out SqlMapper.ITypeHandler handler)
		{
			handler = null;
			Type underlyingType = Nullable.GetUnderlyingType(type);
			if (underlyingType != null)
			{
				type = underlyingType;
			}
			if (type.IsEnum() && !SqlMapper.typeMap.ContainsKey(type))
			{
				type = Enum.GetUnderlyingType(type);
			}
			DbType dbType;
			if (SqlMapper.typeMap.TryGetValue(type, out dbType))
			{
				return dbType;
			}
			if (type.FullName == "System.Data.Linq.Binary")
			{
				return DbType.Binary;
			}
			if (SqlMapper.typeHandlers.TryGetValue(type, out handler))
			{
				return DbType.Object;
			}
			if (typeof(IEnumerable).IsAssignableFrom(type))
			{
				return (DbType)(-1);
			}
			string fullName = type.FullName;
			if (fullName == "Microsoft.SqlServer.Types.SqlGeography")
			{
				Type type2 = type;
				SqlMapper.ITypeHandler typeHandler;
				handler = (typeHandler = new SqlMapper.UdtTypeHandler("geography"));
				SqlMapper.AddTypeHandler(type2, typeHandler);
				return DbType.Object;
			}
			if (fullName == "Microsoft.SqlServer.Types.SqlGeometry")
			{
				Type type3 = type;
				SqlMapper.ITypeHandler typeHandler;
				handler = (typeHandler = new SqlMapper.UdtTypeHandler("geometry"));
				SqlMapper.AddTypeHandler(type3, typeHandler);
				return DbType.Object;
			}
			if (fullName == "Microsoft.SqlServer.Types.SqlHierarchyId")
			{
				Type type4 = type;
				SqlMapper.ITypeHandler typeHandler;
				handler = (typeHandler = new SqlMapper.UdtTypeHandler("hierarchyid"));
				SqlMapper.AddTypeHandler(type4, typeHandler);
				return DbType.Object;
			}
			if (demand)
			{
				throw new NotSupportedException(string.Format("The member {0} of type {1} cannot be used as a parameter value", name, type.FullName));
			}
			return DbType.Object;
		}

		// Token: 0x0600027F RID: 639 RVA: 0x0000CE90 File Offset: 0x0000B090
		public static List<T> AsList<T>(this IEnumerable<T> source)
		{
			if (source != null && !(source is List<T>))
			{
				return source.ToList<T>();
			}
			return (List<T>)source;
		}

		// Token: 0x06000280 RID: 640 RVA: 0x0000CEB0 File Offset: 0x0000B0B0
		public static int Execute(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			return cnn.ExecuteImpl(ref commandDefinition);
		}

		// Token: 0x06000281 RID: 641 RVA: 0x0000CEE4 File Offset: 0x0000B0E4
		public static int Execute(this IDbConnection cnn, CommandDefinition command)
		{
			return cnn.ExecuteImpl(ref command);
		}

		// Token: 0x06000282 RID: 642 RVA: 0x0000CEF0 File Offset: 0x0000B0F0
		public static object ExecuteScalar(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			return SqlMapper.ExecuteScalarImpl<object>(cnn, ref commandDefinition);
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000CF24 File Offset: 0x0000B124
		public static T ExecuteScalar<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			return SqlMapper.ExecuteScalarImpl<T>(cnn, ref commandDefinition);
		}

		// Token: 0x06000284 RID: 644 RVA: 0x0000CF58 File Offset: 0x0000B158
		public static object ExecuteScalar(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.ExecuteScalarImpl<object>(cnn, ref command);
		}

		// Token: 0x06000285 RID: 645 RVA: 0x0000CF64 File Offset: 0x0000B164
		public static T ExecuteScalar<T>(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.ExecuteScalarImpl<T>(cnn, ref command);
		}

		// Token: 0x06000286 RID: 646 RVA: 0x0000CF70 File Offset: 0x0000B170
		private static IEnumerable GetMultiExec(object param)
		{
			if (!(param is IEnumerable) || param is string || param is IEnumerable<KeyValuePair<string, object>> || param is SqlMapper.IDynamicParameters)
			{
				return null;
			}
			return (IEnumerable)param;
		}

		// Token: 0x06000287 RID: 647 RVA: 0x0000CFA8 File Offset: 0x0000B1A8
		private static int ExecuteImpl(this IDbConnection cnn, ref CommandDefinition command)
		{
			object parameters = command.Parameters;
			IEnumerable multiExec = SqlMapper.GetMultiExec(parameters);
			SqlMapper.CacheInfo cacheInfo = null;
			if (multiExec == null)
			{
				if (parameters != null)
				{
					cacheInfo = SqlMapper.GetCacheInfo(new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, null, parameters.GetType(), null), parameters, command.AddToCache);
				}
				return SqlMapper.ExecuteCommand(cnn, ref command, (parameters == null) ? null : cacheInfo.ParamReader);
			}
			if ((command.Flags & CommandFlags.Pipelined) != CommandFlags.None)
			{
				return SqlMapper.ExecuteMultiImplAsync(cnn, command, multiExec).Result;
			}
			bool flag = true;
			int num = 0;
			bool flag2 = cnn.State == ConnectionState.Closed;
			try
			{
				if (flag2)
				{
					cnn.Open();
				}
				using (IDbCommand dbCommand = command.SetupCommand(cnn, null))
				{
					string text = null;
					foreach (object obj in multiExec)
					{
						if (flag)
						{
							text = dbCommand.CommandText;
							flag = false;
							cacheInfo = SqlMapper.GetCacheInfo(new SqlMapper.Identity(command.CommandText, new CommandType?(dbCommand.CommandType), cnn, null, obj.GetType(), null), obj, command.AddToCache);
						}
						else
						{
							dbCommand.CommandText = text;
							dbCommand.Parameters.Clear();
						}
						cacheInfo.ParamReader(dbCommand, obj);
						num += dbCommand.ExecuteNonQuery();
					}
				}
				command.OnCompleted();
			}
			finally
			{
				if (flag2)
				{
					cnn.Close();
				}
			}
			return num;
		}

		// Token: 0x06000288 RID: 648 RVA: 0x0000D164 File Offset: 0x0000B364
		public static IDataReader ExecuteReader(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			IDbCommand dbCommand;
			IDataReader dataReader = SqlMapper.ExecuteReaderImpl(cnn, ref commandDefinition, CommandBehavior.Default, out dbCommand);
			return new WrappedReader(dbCommand, dataReader);
		}

		// Token: 0x06000289 RID: 649 RVA: 0x0000D1A0 File Offset: 0x0000B3A0
		public static IDataReader ExecuteReader(this IDbConnection cnn, CommandDefinition command)
		{
			IDbCommand dbCommand;
			IDataReader dataReader = SqlMapper.ExecuteReaderImpl(cnn, ref command, CommandBehavior.Default, out dbCommand);
			return new WrappedReader(dbCommand, dataReader);
		}

		// Token: 0x0600028A RID: 650 RVA: 0x0000D1C4 File Offset: 0x0000B3C4
		public static IDataReader ExecuteReader(this IDbConnection cnn, CommandDefinition command, CommandBehavior commandBehavior)
		{
			IDbCommand dbCommand;
			IDataReader dataReader = SqlMapper.ExecuteReaderImpl(cnn, ref command, commandBehavior, out dbCommand);
			return new WrappedReader(dbCommand, dataReader);
		}

		// Token: 0x0600028B RID: 651 RVA: 0x0000D1E8 File Offset: 0x0000B3E8
		[return: Dynamic(new bool[] { false, true })]
		public static IEnumerable<dynamic> Query(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.Query<SqlMapper.DapperRow>(sql, param, transaction, buffered, commandTimeout, commandType);
		}

		// Token: 0x0600028C RID: 652 RVA: 0x0000D1FC File Offset: 0x0000B3FC
		[return: Dynamic]
		public static dynamic QueryFirst(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QueryFirst<SqlMapper.DapperRow>(sql, param, transaction, commandTimeout, commandType);
		}

		// Token: 0x0600028D RID: 653 RVA: 0x0000D20C File Offset: 0x0000B40C
		[return: Dynamic]
		public static dynamic QueryFirstOrDefault(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QueryFirstOrDefault<SqlMapper.DapperRow>(sql, param, transaction, commandTimeout, commandType);
		}

		// Token: 0x0600028E RID: 654 RVA: 0x0000D21C File Offset: 0x0000B41C
		[return: Dynamic]
		public static dynamic QuerySingle(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QuerySingle<SqlMapper.DapperRow>(sql, param, transaction, commandTimeout, commandType);
		}

		// Token: 0x0600028F RID: 655 RVA: 0x0000D22C File Offset: 0x0000B42C
		[return: Dynamic]
		public static dynamic QuerySingleOrDefault(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.QuerySingleOrDefault<SqlMapper.DapperRow>(sql, param, transaction, commandTimeout, commandType);
		}

		// Token: 0x06000290 RID: 656 RVA: 0x0000D23C File Offset: 0x0000B43C
		public static IEnumerable<T> Query<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken));
			IEnumerable<T> enumerable = cnn.QueryImpl<T>(commandDefinition, typeof(T));
			if (!commandDefinition.Buffered)
			{
				return enumerable;
			}
			return enumerable.ToList<T>();
		}

		// Token: 0x06000291 RID: 657 RVA: 0x0000D29C File Offset: 0x0000B49C
		public static T QueryFirst<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken));
			return SqlMapper.QueryRowImpl<T>(cnn, SqlMapper.Row.First, ref commandDefinition, typeof(T));
		}

		// Token: 0x06000292 RID: 658 RVA: 0x0000D2D8 File Offset: 0x0000B4D8
		public static T QueryFirstOrDefault<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken));
			return SqlMapper.QueryRowImpl<T>(cnn, SqlMapper.Row.FirstOrDefault, ref commandDefinition, typeof(T));
		}

		// Token: 0x06000293 RID: 659 RVA: 0x0000D314 File Offset: 0x0000B514
		public static T QuerySingle<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken));
			return SqlMapper.QueryRowImpl<T>(cnn, SqlMapper.Row.Single, ref commandDefinition, typeof(T));
		}

		// Token: 0x06000294 RID: 660 RVA: 0x0000D350 File Offset: 0x0000B550
		public static T QuerySingleOrDefault<T>(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken));
			return SqlMapper.QueryRowImpl<T>(cnn, SqlMapper.Row.SingleOrDefault, ref commandDefinition, typeof(T));
		}

		// Token: 0x06000295 RID: 661 RVA: 0x0000D38C File Offset: 0x0000B58C
		public static IEnumerable<object> Query(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, bool buffered = true, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken));
			IEnumerable<object> enumerable = cnn.QueryImpl<object>(commandDefinition, type);
			if (!commandDefinition.Buffered)
			{
				return enumerable;
			}
			return enumerable.ToList<object>();
		}

		// Token: 0x06000296 RID: 662 RVA: 0x0000D3FC File Offset: 0x0000B5FC
		public static object QueryFirst(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken));
			return SqlMapper.QueryRowImpl<object>(cnn, SqlMapper.Row.First, ref commandDefinition, type);
		}

		// Token: 0x06000297 RID: 663 RVA: 0x0000D448 File Offset: 0x0000B648
		public static object QueryFirstOrDefault(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken));
			return SqlMapper.QueryRowImpl<object>(cnn, SqlMapper.Row.FirstOrDefault, ref commandDefinition, type);
		}

		// Token: 0x06000298 RID: 664 RVA: 0x0000D494 File Offset: 0x0000B694
		public static object QuerySingle(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken));
			return SqlMapper.QueryRowImpl<object>(cnn, SqlMapper.Row.Single, ref commandDefinition, type);
		}

		// Token: 0x06000299 RID: 665 RVA: 0x0000D4E0 File Offset: 0x0000B6E0
		public static object QuerySingleOrDefault(this IDbConnection cnn, Type type, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.None, default(CancellationToken));
			return SqlMapper.QueryRowImpl<object>(cnn, SqlMapper.Row.SingleOrDefault, ref commandDefinition, type);
		}

		// Token: 0x0600029A RID: 666 RVA: 0x0000D52C File Offset: 0x0000B72C
		public static IEnumerable<T> Query<T>(this IDbConnection cnn, CommandDefinition command)
		{
			IEnumerable<T> enumerable = cnn.QueryImpl<T>(command, typeof(T));
			if (!command.Buffered)
			{
				return enumerable;
			}
			return enumerable.ToList<T>();
		}

		// Token: 0x0600029B RID: 667 RVA: 0x0000D568 File Offset: 0x0000B768
		public static T QueryFirst<T>(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.QueryRowImpl<T>(cnn, SqlMapper.Row.First, ref command, typeof(T));
		}

		// Token: 0x0600029C RID: 668 RVA: 0x0000D580 File Offset: 0x0000B780
		public static T QueryFirstOrDefault<T>(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.QueryRowImpl<T>(cnn, SqlMapper.Row.FirstOrDefault, ref command, typeof(T));
		}

		// Token: 0x0600029D RID: 669 RVA: 0x0000D598 File Offset: 0x0000B798
		public static T QuerySingle<T>(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.QueryRowImpl<T>(cnn, SqlMapper.Row.Single, ref command, typeof(T));
		}

		// Token: 0x0600029E RID: 670 RVA: 0x0000D5B0 File Offset: 0x0000B7B0
		public static T QuerySingleOrDefault<T>(this IDbConnection cnn, CommandDefinition command)
		{
			return SqlMapper.QueryRowImpl<T>(cnn, SqlMapper.Row.SingleOrDefault, ref command, typeof(T));
		}

		// Token: 0x0600029F RID: 671 RVA: 0x0000D5C8 File Offset: 0x0000B7C8
		public static SqlMapper.GridReader QueryMultiple(this IDbConnection cnn, string sql, object param = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, CommandFlags.Buffered, default(CancellationToken));
			return cnn.QueryMultipleImpl(ref commandDefinition);
		}

		// Token: 0x060002A0 RID: 672 RVA: 0x0000D5FC File Offset: 0x0000B7FC
		public static SqlMapper.GridReader QueryMultiple(this IDbConnection cnn, CommandDefinition command)
		{
			return cnn.QueryMultipleImpl(ref command);
		}

		// Token: 0x060002A1 RID: 673 RVA: 0x0000D608 File Offset: 0x0000B808
		private static SqlMapper.GridReader QueryMultipleImpl(this IDbConnection cnn, ref CommandDefinition command)
		{
			object parameters = command.Parameters;
			SqlMapper.Identity identity = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, typeof(SqlMapper.GridReader), (parameters != null) ? parameters.GetType() : null, null);
			SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			IDbCommand dbCommand = null;
			IDataReader dataReader = null;
			bool flag = cnn.State == ConnectionState.Closed;
			SqlMapper.GridReader gridReader2;
			try
			{
				if (flag)
				{
					cnn.Open();
				}
				dbCommand = command.SetupCommand(cnn, cacheInfo.ParamReader);
				dataReader = SqlMapper.ExecuteReaderWithFlagsFallback(dbCommand, flag, CommandBehavior.SequentialAccess);
				SqlMapper.GridReader gridReader = new SqlMapper.GridReader(dbCommand, dataReader, identity, command.Parameters as DynamicParameters, command.AddToCache);
				dbCommand = null;
				flag = false;
				gridReader2 = gridReader;
			}
			catch
			{
				if (dataReader != null)
				{
					if (!dataReader.IsClosed)
					{
						try
						{
							if (dbCommand != null)
							{
								dbCommand.Cancel();
							}
						}
						catch
						{
						}
					}
					dataReader.Dispose();
				}
				if (dbCommand != null)
				{
					dbCommand.Dispose();
				}
				if (flag)
				{
					cnn.Close();
				}
				throw;
			}
			return gridReader2;
		}

		// Token: 0x060002A2 RID: 674 RVA: 0x0000D724 File Offset: 0x0000B924
		private static IDataReader ExecuteReaderWithFlagsFallback(IDbCommand cmd, bool wasClosed, CommandBehavior behavior)
		{
			IDataReader dataReader;
			try
			{
				dataReader = cmd.ExecuteReader(SqlMapper.GetBehavior(wasClosed, behavior));
			}
			catch (ArgumentException ex)
			{
				if (!SqlMapper.DisableCommandBehaviorOptimizations(behavior, ex))
				{
					throw;
				}
				dataReader = cmd.ExecuteReader(SqlMapper.GetBehavior(wasClosed, behavior));
			}
			return dataReader;
		}

		// Token: 0x060002A3 RID: 675 RVA: 0x0000D778 File Offset: 0x0000B978
		private static IEnumerable<T> QueryImpl<T>(this IDbConnection cnn, CommandDefinition command, Type effectiveType)
		{
			object parameters = command.Parameters;
			SqlMapper.Identity identity = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, effectiveType, (parameters != null) ? parameters.GetType() : null, null);
			SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			IDbCommand cmd = null;
			IDataReader reader = null;
			bool wasClosed = cnn.State == ConnectionState.Closed;
			try
			{
				cmd = command.SetupCommand(cnn, cacheInfo.ParamReader);
				if (wasClosed)
				{
					cnn.Open();
				}
				reader = SqlMapper.ExecuteReaderWithFlagsFallback(cmd, wasClosed, CommandBehavior.SingleResult | CommandBehavior.SequentialAccess);
				wasClosed = false;
				SqlMapper.DeserializerState deserializerState = cacheInfo.Deserializer;
				int columnHash = SqlMapper.GetColumnHash(reader, 0, -1);
				if (deserializerState.Func == null || deserializerState.Hash != columnHash)
				{
					if (reader.FieldCount == 0)
					{
						yield break;
					}
					deserializerState = (cacheInfo.Deserializer = new SqlMapper.DeserializerState(columnHash, SqlMapper.GetDeserializer(effectiveType, reader, 0, -1, false)));
					if (command.AddToCache)
					{
						SqlMapper.SetQueryCache(identity, cacheInfo);
					}
				}
				Func<IDataReader, object> func = deserializerState.Func;
				Type convertToType = Nullable.GetUnderlyingType(effectiveType) ?? effectiveType;
				while (reader.Read())
				{
					object val = func(reader);
					if (val == null || val is T)
					{
						yield return (T)((object)val);
					}
					else
					{
						yield return (T)((object)Convert.ChangeType(val, convertToType, CultureInfo.InvariantCulture));
					}
					val = null;
				}
				while (reader.NextResult())
				{
				}
				reader.Dispose();
				reader = null;
				command.OnCompleted();
				func = null;
				convertToType = null;
			}
			finally
			{
				if (reader != null)
				{
					if (!reader.IsClosed)
					{
						try
						{
							cmd.Cancel();
						}
						catch
						{
						}
					}
					reader.Dispose();
				}
				if (wasClosed)
				{
					cnn.Close();
				}
				IDbCommand dbCommand = cmd;
				if (dbCommand != null)
				{
					dbCommand.Dispose();
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x060002A4 RID: 676 RVA: 0x0000D798 File Offset: 0x0000B998
		private static void ThrowMultipleRows(SqlMapper.Row row)
		{
			if (row == SqlMapper.Row.Single)
			{
				SqlMapper.ErrTwoRows.Single<int>();
				return;
			}
			if (row != SqlMapper.Row.SingleOrDefault)
			{
				throw new InvalidOperationException();
			}
			SqlMapper.ErrTwoRows.SingleOrDefault<int>();
		}

		// Token: 0x060002A5 RID: 677 RVA: 0x0000D7CC File Offset: 0x0000B9CC
		private static void ThrowZeroRows(SqlMapper.Row row)
		{
			if (row == SqlMapper.Row.First)
			{
				SqlMapper.ErrZeroRows.First<int>();
				return;
			}
			if (row != SqlMapper.Row.Single)
			{
				throw new InvalidOperationException();
			}
			SqlMapper.ErrZeroRows.Single<int>();
		}

		// Token: 0x060002A6 RID: 678 RVA: 0x0000D800 File Offset: 0x0000BA00
		private static T QueryRowImpl<T>(IDbConnection cnn, SqlMapper.Row row, ref CommandDefinition command, Type effectiveType)
		{
			object parameters = command.Parameters;
			SqlMapper.Identity identity = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, effectiveType, (parameters != null) ? parameters.GetType() : null, null);
			SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			IDbCommand dbCommand = null;
			IDataReader dataReader = null;
			bool flag = cnn.State == ConnectionState.Closed;
			T t2;
			try
			{
				dbCommand = command.SetupCommand(cnn, cacheInfo.ParamReader);
				if (flag)
				{
					cnn.Open();
				}
				dataReader = SqlMapper.ExecuteReaderWithFlagsFallback(dbCommand, flag, ((row & SqlMapper.Row.Single) != SqlMapper.Row.First) ? (CommandBehavior.SingleResult | CommandBehavior.SequentialAccess) : (CommandBehavior.SingleResult | CommandBehavior.SingleRow | CommandBehavior.SequentialAccess));
				flag = false;
				T t = default(T);
				if (dataReader.Read() && dataReader.FieldCount != 0)
				{
					SqlMapper.DeserializerState deserializerState = cacheInfo.Deserializer;
					int columnHash = SqlMapper.GetColumnHash(dataReader, 0, -1);
					if (deserializerState.Func == null || deserializerState.Hash != columnHash)
					{
						deserializerState = (cacheInfo.Deserializer = new SqlMapper.DeserializerState(columnHash, SqlMapper.GetDeserializer(effectiveType, dataReader, 0, -1, false)));
						if (command.AddToCache)
						{
							SqlMapper.SetQueryCache(identity, cacheInfo);
						}
					}
					object obj = deserializerState.Func(dataReader);
					if (obj == null || obj is T)
					{
						t = (T)((object)obj);
					}
					else
					{
						Type type = Nullable.GetUnderlyingType(effectiveType) ?? effectiveType;
						t = (T)((object)Convert.ChangeType(obj, type, CultureInfo.InvariantCulture));
					}
					if ((row & SqlMapper.Row.Single) != SqlMapper.Row.First && dataReader.Read())
					{
						SqlMapper.ThrowMultipleRows(row);
					}
					while (dataReader.Read())
					{
					}
				}
				else if ((row & SqlMapper.Row.FirstOrDefault) == SqlMapper.Row.First)
				{
					SqlMapper.ThrowZeroRows(row);
				}
				while (dataReader.NextResult())
				{
				}
				dataReader.Dispose();
				dataReader = null;
				command.OnCompleted();
				t2 = t;
			}
			finally
			{
				if (dataReader != null)
				{
					if (!dataReader.IsClosed)
					{
						try
						{
							dbCommand.Cancel();
						}
						catch
						{
						}
					}
					dataReader.Dispose();
				}
				if (flag)
				{
					cnn.Close();
				}
				if (dbCommand != null)
				{
					dbCommand.Dispose();
				}
			}
			return t2;
		}

		// Token: 0x060002A7 RID: 679 RVA: 0x0000DA3C File Offset: 0x0000BC3C
		public static IEnumerable<TReturn> Query<TFirst, TSecond, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMap<TFirst, TSecond, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(sql, map, param, transaction, buffered, splitOn, commandTimeout, commandType);
		}

		// Token: 0x060002A8 RID: 680 RVA: 0x0000DA60 File Offset: 0x0000BC60
		public static IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMap<TFirst, TSecond, TThird, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(sql, map, param, transaction, buffered, splitOn, commandTimeout, commandType);
		}

		// Token: 0x060002A9 RID: 681 RVA: 0x0000DA84 File Offset: 0x0000BC84
		public static IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TFourth, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMap<TFirst, TSecond, TThird, TFourth, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(sql, map, param, transaction, buffered, splitOn, commandTimeout, commandType);
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000DAA8 File Offset: 0x0000BCA8
		public static IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMap<TFirst, TSecond, TThird, TFourth, TFifth, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(sql, map, param, transaction, buffered, splitOn, commandTimeout, commandType);
		}

		// Token: 0x060002AB RID: 683 RVA: 0x0000DACC File Offset: 0x0000BCCC
		public static IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMap<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, SqlMapper.DontMap, TReturn>(sql, map, param, transaction, buffered, splitOn, commandTimeout, commandType);
		}

		// Token: 0x060002AC RID: 684 RVA: 0x0000DAF0 File Offset: 0x0000BCF0
		public static IEnumerable<TReturn> Query<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(this IDbConnection cnn, string sql, Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			return cnn.MultiMap<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(sql, map, param, transaction, buffered, splitOn, commandTimeout, commandType);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000DB14 File Offset: 0x0000BD14
		public static IEnumerable<TReturn> Query<TReturn>(this IDbConnection cnn, string sql, Type[] types, Func<object[], TReturn> map, object param = null, IDbTransaction transaction = null, bool buffered = true, string splitOn = "Id", int? commandTimeout = null, CommandType? commandType = null)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken));
			IEnumerable<TReturn> enumerable = cnn.MultiMapImpl<TReturn>(commandDefinition, types, map, splitOn, null, null, true);
			if (!buffered)
			{
				return enumerable;
			}
			return enumerable.ToList<TReturn>();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000DB6C File Offset: 0x0000BD6C
		private static IEnumerable<TReturn> MultiMap<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(this IDbConnection cnn, string sql, Delegate map, object param, IDbTransaction transaction, bool buffered, string splitOn, int? commandTimeout, CommandType? commandType)
		{
			CommandDefinition commandDefinition = new CommandDefinition(sql, param, transaction, commandTimeout, commandType, buffered ? CommandFlags.Buffered : CommandFlags.None, default(CancellationToken));
			IEnumerable<TReturn> enumerable = cnn.MultiMapImpl<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(commandDefinition, map, splitOn, null, null, true);
			if (!buffered)
			{
				return enumerable;
			}
			return enumerable.ToList<TReturn>();
		}

		// Token: 0x060002AF RID: 687 RVA: 0x0000DBC4 File Offset: 0x0000BDC4
		private static IEnumerable<TReturn> MultiMapImpl<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(this IDbConnection cnn, CommandDefinition command, Delegate map, string splitOn, IDataReader reader, SqlMapper.Identity identity, bool finalize)
		{
			object parameters = command.Parameters;
			SqlMapper.Identity identity2;
			if ((identity2 = identity) == null)
			{
				identity2 = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, typeof(TFirst), (parameters != null) ? parameters.GetType() : null, new Type[]
				{
					typeof(TFirst),
					typeof(TSecond),
					typeof(TThird),
					typeof(TFourth),
					typeof(TFifth),
					typeof(TSixth),
					typeof(TSeventh)
				});
			}
			identity = identity2;
			SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			IDbCommand ownedCommand = null;
			IDataReader ownedReader = null;
			bool wasClosed = cnn != null && cnn.State == ConnectionState.Closed;
			try
			{
				if (reader == null)
				{
					ownedCommand = command.SetupCommand(cnn, cacheInfo.ParamReader);
					if (wasClosed)
					{
						cnn.Open();
					}
					ownedReader = SqlMapper.ExecuteReaderWithFlagsFallback(ownedCommand, wasClosed, CommandBehavior.SingleResult | CommandBehavior.SequentialAccess);
					reader = ownedReader;
				}
				SqlMapper.DeserializerState deserializerState = default(SqlMapper.DeserializerState);
				int columnHash = SqlMapper.GetColumnHash(reader, 0, -1);
				Func<IDataReader, object>[] array;
				if ((deserializerState = cacheInfo.Deserializer).Func == null || (array = cacheInfo.OtherDeserializers) == null || columnHash != deserializerState.Hash)
				{
					Func<IDataReader, object>[] array2 = SqlMapper.GenerateDeserializers(new Type[]
					{
						typeof(TFirst),
						typeof(TSecond),
						typeof(TThird),
						typeof(TFourth),
						typeof(TFifth),
						typeof(TSixth),
						typeof(TSeventh)
					}, splitOn, reader);
					deserializerState = (cacheInfo.Deserializer = new SqlMapper.DeserializerState(columnHash, array2[0]));
					array = (cacheInfo.OtherDeserializers = array2.Skip<Func<IDataReader, object>>(1).ToArray<Func<IDataReader, object>>());
					if (command.AddToCache)
					{
						SqlMapper.SetQueryCache(identity, cacheInfo);
					}
				}
				Func<IDataReader, TReturn> mapIt = SqlMapper.GenerateMapper<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(deserializerState.Func, array, map);
				if (mapIt != null)
				{
					while (reader.Read())
					{
						yield return mapIt(reader);
					}
					if (finalize)
					{
						while (reader.NextResult())
						{
						}
						command.OnCompleted();
					}
				}
				mapIt = null;
			}
			finally
			{
				try
				{
					IDataReader dataReader = ownedReader;
					if (dataReader != null)
					{
						dataReader.Dispose();
					}
				}
				finally
				{
					IDbCommand dbCommand = ownedCommand;
					if (dbCommand != null)
					{
						dbCommand.Dispose();
					}
					if (wasClosed)
					{
						cnn.Close();
					}
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x060002B0 RID: 688 RVA: 0x0000DC04 File Offset: 0x0000BE04
		private static bool DisableCommandBehaviorOptimizations(CommandBehavior behavior, Exception ex)
		{
			if (SqlMapper.allowedCommandBehaviors == (CommandBehavior)(-1) && (behavior & (CommandBehavior.SingleResult | CommandBehavior.SingleRow)) != CommandBehavior.Default && (ex.Message.Contains("SingleResult") || ex.Message.Contains("SingleRow")))
			{
				SqlMapper.allowedCommandBehaviors = ~(CommandBehavior.SingleResult | CommandBehavior.SingleRow);
				return true;
			}
			return false;
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000DC60 File Offset: 0x0000BE60
		private static CommandBehavior GetBehavior(bool close, CommandBehavior @default)
		{
			return (close ? (@default | CommandBehavior.CloseConnection) : @default) & SqlMapper.allowedCommandBehaviors;
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000DC78 File Offset: 0x0000BE78
		private static IEnumerable<TReturn> MultiMapImpl<TReturn>(this IDbConnection cnn, CommandDefinition command, Type[] types, Func<object[], TReturn> map, string splitOn, IDataReader reader, SqlMapper.Identity identity, bool finalize)
		{
			if (types.Length < 1)
			{
				throw new ArgumentException("you must provide at least one type to deserialize");
			}
			object parameters = command.Parameters;
			SqlMapper.Identity identity2;
			if ((identity2 = identity) == null)
			{
				identity2 = new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, types[0], (parameters != null) ? parameters.GetType() : null, types);
			}
			identity = identity2;
			SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(identity, parameters, command.AddToCache);
			IDbCommand ownedCommand = null;
			IDataReader ownedReader = null;
			bool wasClosed = cnn != null && cnn.State == ConnectionState.Closed;
			try
			{
				if (reader == null)
				{
					ownedCommand = command.SetupCommand(cnn, cacheInfo.ParamReader);
					if (wasClosed)
					{
						cnn.Open();
					}
					ownedReader = SqlMapper.ExecuteReaderWithFlagsFallback(ownedCommand, wasClosed, CommandBehavior.SingleResult | CommandBehavior.SequentialAccess);
					reader = ownedReader;
				}
				int columnHash = SqlMapper.GetColumnHash(reader, 0, -1);
				SqlMapper.DeserializerState deserializerState;
				Func<IDataReader, object>[] array;
				if ((deserializerState = cacheInfo.Deserializer).Func == null || (array = cacheInfo.OtherDeserializers) == null || columnHash != deserializerState.Hash)
				{
					Func<IDataReader, object>[] array2 = SqlMapper.GenerateDeserializers(types, splitOn, reader);
					deserializerState = (cacheInfo.Deserializer = new SqlMapper.DeserializerState(columnHash, array2[0]));
					array = (cacheInfo.OtherDeserializers = array2.Skip<Func<IDataReader, object>>(1).ToArray<Func<IDataReader, object>>());
					SqlMapper.SetQueryCache(identity, cacheInfo);
				}
				Func<IDataReader, TReturn> mapIt = SqlMapper.GenerateMapper<TReturn>(types.Length, deserializerState.Func, array, map);
				if (mapIt != null)
				{
					while (reader.Read())
					{
						yield return mapIt(reader);
					}
					if (finalize)
					{
						while (reader.NextResult())
						{
						}
						command.OnCompleted();
					}
				}
				mapIt = null;
			}
			finally
			{
				try
				{
					IDataReader dataReader = ownedReader;
					if (dataReader != null)
					{
						dataReader.Dispose();
					}
				}
				finally
				{
					IDbCommand dbCommand = ownedCommand;
					if (dbCommand != null)
					{
						dbCommand.Dispose();
					}
					if (wasClosed)
					{
						cnn.Close();
					}
				}
			}
			yield break;
			yield break;
		}

		// Token: 0x060002B3 RID: 691 RVA: 0x0000DCCC File Offset: 0x0000BECC
		private static Func<IDataReader, TReturn> GenerateMapper<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(Func<IDataReader, object> deserializer, Func<IDataReader, object>[] otherDeserializers, object map)
		{
			switch (otherDeserializers.Length)
			{
			case 1:
				return (IDataReader r) => ((Func<TFirst, TSecond, TReturn>)map)((TFirst)((object)deserializer(r)), (TSecond)((object)otherDeserializers[0](r)));
			case 2:
				return (IDataReader r) => ((Func<TFirst, TSecond, TThird, TReturn>)map)((TFirst)((object)deserializer(r)), (TSecond)((object)otherDeserializers[0](r)), (TThird)((object)otherDeserializers[1](r)));
			case 3:
				return (IDataReader r) => ((Func<TFirst, TSecond, TThird, TFourth, TReturn>)map)((TFirst)((object)deserializer(r)), (TSecond)((object)otherDeserializers[0](r)), (TThird)((object)otherDeserializers[1](r)), (TFourth)((object)otherDeserializers[2](r)));
			case 4:
				return (IDataReader r) => ((Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>)map)((TFirst)((object)deserializer(r)), (TSecond)((object)otherDeserializers[0](r)), (TThird)((object)otherDeserializers[1](r)), (TFourth)((object)otherDeserializers[2](r)), (TFifth)((object)otherDeserializers[3](r)));
			case 5:
				return (IDataReader r) => ((Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>)map)((TFirst)((object)deserializer(r)), (TSecond)((object)otherDeserializers[0](r)), (TThird)((object)otherDeserializers[1](r)), (TFourth)((object)otherDeserializers[2](r)), (TFifth)((object)otherDeserializers[3](r)), (TSixth)((object)otherDeserializers[4](r)));
			case 6:
				return (IDataReader r) => ((Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>)map)((TFirst)((object)deserializer(r)), (TSecond)((object)otherDeserializers[0](r)), (TThird)((object)otherDeserializers[1](r)), (TFourth)((object)otherDeserializers[2](r)), (TFifth)((object)otherDeserializers[3](r)), (TSixth)((object)otherDeserializers[4](r)), (TSeventh)((object)otherDeserializers[5](r)));
			default:
				throw new NotSupportedException();
			}
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000DD7C File Offset: 0x0000BF7C
		private static Func<IDataReader, TReturn> GenerateMapper<TReturn>(int length, Func<IDataReader, object> deserializer, Func<IDataReader, object>[] otherDeserializers, Func<object[], TReturn> map)
		{
			return delegate(IDataReader r)
			{
				object[] array = new object[length];
				array[0] = deserializer(r);
				for (int i = 1; i < length; i++)
				{
					array[i] = otherDeserializers[i - 1](r);
				}
				return map(array);
			};
		}

		// Token: 0x060002B5 RID: 693 RVA: 0x0000DDAC File Offset: 0x0000BFAC
		private static Func<IDataReader, object>[] GenerateDeserializers(Type[] types, string splitOn, IDataReader reader)
		{
			List<Func<IDataReader, object>> list = new List<Func<IDataReader, object>>();
			string[] array = (from s in splitOn.Split(new char[] { ',' })
				select s.Trim()).ToArray<string>();
			bool flag = array.Length > 1;
			if (types.First<Type>() == typeof(object))
			{
				bool flag2 = true;
				int num = 0;
				int num2 = 0;
				string text = array[num2];
				foreach (Type type in types)
				{
					if (type == typeof(SqlMapper.DontMap))
					{
						break;
					}
					int nextSplitDynamic = SqlMapper.GetNextSplitDynamic(num, text, reader);
					if (flag && num2 < array.Length - 1)
					{
						text = array[++num2];
					}
					list.Add(SqlMapper.GetDeserializer(type, reader, num, nextSplitDynamic - num, !flag2));
					num = nextSplitDynamic;
					flag2 = false;
				}
			}
			else
			{
				int num3 = reader.FieldCount;
				int num4 = array.Length - 1;
				string text2 = array[num4];
				for (int j = types.Length - 1; j >= 0; j--)
				{
					Type type2 = types[j];
					if (!(type2 == typeof(SqlMapper.DontMap)))
					{
						int num5 = 0;
						if (j > 0)
						{
							num5 = SqlMapper.GetNextSplit(num3, text2, reader);
							if (flag && num4 > 0)
							{
								text2 = array[--num4];
							}
						}
						list.Add(SqlMapper.GetDeserializer(type2, reader, num5, num3 - num5, j > 0));
						num3 = num5;
					}
				}
				list.Reverse();
			}
			return list.ToArray();
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000DF68 File Offset: 0x0000C168
		private static int GetNextSplitDynamic(int startIdx, string splitOn, IDataReader reader)
		{
			if (startIdx == reader.FieldCount)
			{
				throw SqlMapper.MultiMapException(reader);
			}
			if (splitOn == "*")
			{
				return ++startIdx;
			}
			for (int i = startIdx + 1; i < reader.FieldCount; i++)
			{
				if (string.Equals(splitOn, reader.GetName(i), StringComparison.OrdinalIgnoreCase))
				{
					return i;
				}
			}
			return reader.FieldCount;
		}

		// Token: 0x060002B7 RID: 695 RVA: 0x0000DFD4 File Offset: 0x0000C1D4
		private static int GetNextSplit(int startIdx, string splitOn, IDataReader reader)
		{
			if (splitOn == "*")
			{
				return --startIdx;
			}
			for (int i = startIdx - 1; i > 0; i--)
			{
				if (string.Equals(splitOn, reader.GetName(i), StringComparison.OrdinalIgnoreCase))
				{
					return i;
				}
			}
			throw SqlMapper.MultiMapException(reader);
		}

		// Token: 0x060002B8 RID: 696 RVA: 0x0000E028 File Offset: 0x0000C228
		private static SqlMapper.CacheInfo GetCacheInfo(SqlMapper.Identity identity, object exampleParameters, bool addToCache)
		{
			SqlMapper.CacheInfo cacheInfo;
			if (!SqlMapper.TryGetQueryCache(identity, out cacheInfo))
			{
				if (SqlMapper.GetMultiExec(exampleParameters) != null)
				{
					throw new InvalidOperationException("An enumerable sequence of parameters (arrays, lists, etc) is not allowed in this context");
				}
				cacheInfo = new SqlMapper.CacheInfo();
				if (identity.parametersType != null)
				{
					Action<IDbCommand, object> action;
					if (exampleParameters is SqlMapper.IDynamicParameters)
					{
						action = delegate(IDbCommand cmd, object obj)
						{
							((SqlMapper.IDynamicParameters)obj).AddParameters(cmd, identity);
						};
					}
					else if (exampleParameters is IEnumerable<KeyValuePair<string, object>>)
					{
						action = delegate(IDbCommand cmd, object obj)
						{
							((SqlMapper.IDynamicParameters)new DynamicParameters(obj)).AddParameters(cmd, identity);
						};
					}
					else
					{
						IList<SqlMapper.LiteralToken> list = SqlMapper.GetLiteralTokens(identity.sql);
						action = SqlMapper.CreateParamInfoGenerator(identity, false, true, list);
					}
					if ((identity.commandType == null || identity.commandType == CommandType.Text) && SqlMapper.ShouldPassByPosition(identity.sql))
					{
						Action<IDbCommand, object> tail = action;
						action = delegate(IDbCommand cmd, object obj)
						{
							tail(cmd, obj);
							SqlMapper.PassByPosition(cmd);
						};
					}
					cacheInfo.ParamReader = action;
				}
				if (addToCache)
				{
					SqlMapper.SetQueryCache(identity, cacheInfo);
				}
			}
			return cacheInfo;
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000E174 File Offset: 0x0000C374
		private static bool ShouldPassByPosition(string sql)
		{
			return sql != null && sql.IndexOf('?') >= 0 && SqlMapper.pseudoPositional.IsMatch(sql);
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000E198 File Offset: 0x0000C398
		private static void PassByPosition(IDbCommand cmd)
		{
			if (cmd.Parameters.Count == 0)
			{
				return;
			}
			Dictionary<string, IDbDataParameter> parameters = new Dictionary<string, IDbDataParameter>(StringComparer.Ordinal);
			foreach (object obj in cmd.Parameters)
			{
				IDbDataParameter dbDataParameter = (IDbDataParameter)obj;
				if (!string.IsNullOrEmpty(dbDataParameter.ParameterName))
				{
					parameters[dbDataParameter.ParameterName] = dbDataParameter;
				}
			}
			HashSet<string> consumed = new HashSet<string>(StringComparer.Ordinal);
			bool firstMatch = true;
			cmd.CommandText = SqlMapper.pseudoPositional.Replace(cmd.CommandText, delegate(Match match)
			{
				string value = match.Groups[1].Value;
				if (!consumed.Add(value))
				{
					throw new InvalidOperationException("When passing parameters by position, each parameter can only be referenced once");
				}
				IDbDataParameter dbDataParameter2;
				if (parameters.TryGetValue(value, out dbDataParameter2))
				{
					if (firstMatch)
					{
						firstMatch = false;
						cmd.Parameters.Clear();
					}
					cmd.Parameters.Add(dbDataParameter2);
					parameters.Remove(value);
					consumed.Add(value);
					return "?";
				}
				return match.Value;
			});
		}

		// Token: 0x060002BB RID: 699 RVA: 0x0000E290 File Offset: 0x0000C490
		private static Func<IDataReader, object> GetDeserializer(Type type, IDataReader reader, int startBound, int length, bool returnNullIfFirstMissing)
		{
			if (type == typeof(object) || type == typeof(SqlMapper.DapperRow))
			{
				return SqlMapper.GetDapperRowDeserializer(reader, startBound, length, returnNullIfFirstMissing);
			}
			Type type2 = null;
			if (SqlMapper.typeMap.ContainsKey(type) || type.IsEnum() || type.FullName == "System.Data.Linq.Binary" || (type.IsValueType() && (type2 = Nullable.GetUnderlyingType(type)) != null && type2.IsEnum()))
			{
				return SqlMapper.GetStructDeserializer(type, type2 ?? type, startBound);
			}
			SqlMapper.ITypeHandler typeHandler;
			if (SqlMapper.typeHandlers.TryGetValue(type, out typeHandler))
			{
				return SqlMapper.GetHandlerDeserializer(typeHandler, type, startBound);
			}
			return SqlMapper.GetTypeDeserializer(type, reader, startBound, length, returnNullIfFirstMissing);
		}

		// Token: 0x060002BC RID: 700 RVA: 0x0000E368 File Offset: 0x0000C568
		private static Func<IDataReader, object> GetHandlerDeserializer(SqlMapper.ITypeHandler handler, Type type, int startBound)
		{
			return (IDataReader reader) => handler.Parse(type, reader.GetValue(startBound));
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000E390 File Offset: 0x0000C590
		private static Exception MultiMapException(IDataRecord reader)
		{
			bool flag = false;
			try
			{
				flag = reader != null && reader.FieldCount != 0;
			}
			catch
			{
			}
			if (flag)
			{
				return new ArgumentException("When using the multi-mapping APIs ensure you set the splitOn param if you have keys other than Id", "splitOn");
			}
			return new InvalidOperationException("No columns were selected");
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000E3F0 File Offset: 0x0000C5F0
		internal static Func<IDataReader, object> GetDapperRowDeserializer(IDataRecord reader, int startBound, int length, bool returnNullIfFirstMissing)
		{
			int fieldCount = reader.FieldCount;
			if (length == -1)
			{
				length = fieldCount - startBound;
			}
			if (fieldCount <= startBound)
			{
				throw SqlMapper.MultiMapException(reader);
			}
			int effectiveFieldCount = Math.Min(fieldCount - startBound, length);
			SqlMapper.DapperTable table = null;
			return delegate(IDataReader r)
			{
				if (table == null)
				{
					string[] array = new string[effectiveFieldCount];
					for (int i = 0; i < effectiveFieldCount; i++)
					{
						array[i] = r.GetName(i + startBound);
					}
					table = new SqlMapper.DapperTable(array);
				}
				object[] array2 = new object[effectiveFieldCount];
				if (returnNullIfFirstMissing)
				{
					array2[0] = r.GetValue(startBound);
					if (array2[0] is DBNull)
					{
						return null;
					}
				}
				if (startBound == 0)
				{
					for (int j = 0; j < array2.Length; j++)
					{
						object value = r.GetValue(j);
						array2[j] = ((value is DBNull) ? null : value);
					}
				}
				else
				{
					for (int k = (returnNullIfFirstMissing ? 1 : 0); k < effectiveFieldCount; k++)
					{
						object value2 = r.GetValue(k + startBound);
						array2[k] = ((value2 is DBNull) ? null : value2);
					}
				}
				return new SqlMapper.DapperRow(table, array2);
			};
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000E468 File Offset: 0x0000C668
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This method is for internal use only", false)]
		public static char ReadChar(object value)
		{
			if (value == null || value is DBNull)
			{
				throw new ArgumentNullException("value");
			}
			string text = value as string;
			if (text == null || text.Length != 1)
			{
				throw new ArgumentException("A single-character was expected", "value");
			}
			return text[0];
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000E4C8 File Offset: 0x0000C6C8
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This method is for internal use only", false)]
		public static char? ReadNullableChar(object value)
		{
			if (value == null || value is DBNull)
			{
				return null;
			}
			string text = value as string;
			if (text == null || text.Length != 1)
			{
				throw new ArgumentException("A single-character was expected", "value");
			}
			return new char?(text[0]);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000E52C File Offset: 0x0000C72C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This method is for internal use only", true)]
		public static IDbDataParameter FindOrAddParameter(IDataParameterCollection parameters, IDbCommand command, string name)
		{
			IDbDataParameter dbDataParameter;
			if (parameters.Contains(name))
			{
				dbDataParameter = (IDbDataParameter)parameters[name];
			}
			else
			{
				dbDataParameter = command.CreateParameter();
				dbDataParameter.ParameterName = name;
				parameters.Add(dbDataParameter);
			}
			return dbDataParameter;
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000E574 File Offset: 0x0000C774
		internal static int GetListPaddingExtraCount(int count)
		{
			switch (count)
			{
			case 0:
			case 1:
			case 2:
			case 3:
			case 4:
			case 5:
				return 0;
			default:
			{
				if (count < 0)
				{
					return 0;
				}
				int num;
				if (count <= 150)
				{
					num = 10;
				}
				else if (count <= 750)
				{
					num = 50;
				}
				else if (count <= 2000)
				{
					num = 100;
				}
				else if (count <= 2070)
				{
					num = 10;
				}
				else
				{
					if (count <= 2100)
					{
						return 0;
					}
					num = 200;
				}
				int num2 = count % num;
				if (num2 != 0)
				{
					return num - num2;
				}
				return 0;
			}
			}
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000E624 File Offset: 0x0000C824
		private static string GetInListRegex(string name)
		{
			return "([?@:]" + Regex.Escape(name) + ")(?!\\w)(\\s+(?i)unknown(?-i))?";
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000E63C File Offset: 0x0000C83C
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("This method is for internal use only", false)]
		public static void PackListParameters(IDbCommand command, string namePrefix, object value)
		{
			if (FeatureSupport.Get(command.Connection).Arrays)
			{
				IDbDataParameter dbDataParameter = command.CreateParameter();
				dbDataParameter.Value = SqlMapper.SanitizeParameterValue(value);
				dbDataParameter.ParameterName = namePrefix;
				command.Parameters.Add(dbDataParameter);
				return;
			}
			IEnumerable enumerable = value as IEnumerable;
			int count = 0;
			bool flag = value is IEnumerable<string>;
			bool flag2 = value is IEnumerable<DbString>;
			DbType dbType = DbType.AnsiString;
			int inListStringSplitCount = SqlMapper.Settings.InListStringSplitCount;
			bool flag3 = inListStringSplitCount >= 0 && SqlMapper.TryStringSplit(ref enumerable, inListStringSplitCount, namePrefix, command);
			if (enumerable != null && !flag3)
			{
				object obj = null;
				foreach (object obj2 in enumerable)
				{
					int num = count + 1;
					count = num;
					if (num == 1)
					{
						if (obj2 == null)
						{
							throw new NotSupportedException("The first item in a list-expansion cannot be null");
						}
						if (!flag2)
						{
							SqlMapper.ITypeHandler typeHandler;
							dbType = SqlMapper.LookupDbType(obj2.GetType(), "", true, out typeHandler);
						}
					}
					string text = namePrefix + count.ToString();
					if (flag2 && obj2 is DbString)
					{
						(obj2 as DbString).AddParameter(command, text);
					}
					else
					{
						IDbDataParameter dbDataParameter2 = command.CreateParameter();
						dbDataParameter2.ParameterName = text;
						if (flag)
						{
							dbDataParameter2.Size = 4000;
							if (obj2 != null && ((string)obj2).Length > 4000)
							{
								dbDataParameter2.Size = -1;
							}
						}
						object obj3 = (dbDataParameter2.Value = SqlMapper.SanitizeParameterValue(obj2));
						if (obj3 != null && !(obj3 is DBNull))
						{
							obj = obj3;
						}
						if (dbDataParameter2.DbType != dbType)
						{
							dbDataParameter2.DbType = dbType;
						}
						command.Parameters.Add(dbDataParameter2);
					}
				}
				if (SqlMapper.Settings.PadListExpansions && !flag2 && obj != null)
				{
					int listPaddingExtraCount = SqlMapper.GetListPaddingExtraCount(count);
					for (int i = 0; i < listPaddingExtraCount; i++)
					{
						int num = count;
						count = num + 1;
						IDbDataParameter dbDataParameter3 = command.CreateParameter();
						dbDataParameter3.ParameterName = namePrefix + count.ToString();
						if (flag)
						{
							dbDataParameter3.Size = 4000;
						}
						dbDataParameter3.DbType = dbType;
						dbDataParameter3.Value = obj;
						command.Parameters.Add(dbDataParameter3);
					}
				}
			}
			if (!flag3)
			{
				string inListRegex = SqlMapper.GetInListRegex(namePrefix);
				if (count == 0)
				{
					command.CommandText = Regex.Replace(command.CommandText, inListRegex, delegate(Match match)
					{
						string value2 = match.Groups[1].Value;
						if (match.Groups[2].Success)
						{
							return match.Value;
						}
						return "(SELECT " + value2 + " WHERE 1 = 0)";
					}, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);
					IDbDataParameter dbDataParameter4 = command.CreateParameter();
					dbDataParameter4.ParameterName = namePrefix;
					dbDataParameter4.Value = DBNull.Value;
					command.Parameters.Add(dbDataParameter4);
					return;
				}
				command.CommandText = Regex.Replace(command.CommandText, inListRegex, delegate(Match match)
				{
					string value3 = match.Groups[1].Value;
					if (match.Groups[2].Success)
					{
						string value4 = match.Groups[2].Value;
						StringBuilder stringBuilder = SqlMapper.GetStringBuilder().Append(value3).Append(1)
							.Append(value4);
						for (int j = 2; j <= count; j++)
						{
							stringBuilder.Append(',').Append(value3).Append(j)
								.Append(value4);
						}
						return stringBuilder.__ToStringRecycle();
					}
					StringBuilder stringBuilder2 = SqlMapper.GetStringBuilder().Append('(').Append(value3)
						.Append(1);
					for (int k = 2; k <= count; k++)
					{
						stringBuilder2.Append(',').Append(value3).Append(k);
					}
					return stringBuilder2.Append(')').__ToStringRecycle();
				}, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);
			}
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000E99C File Offset: 0x0000CB9C
		private static bool TryStringSplit(ref IEnumerable list, int splitAt, string namePrefix, IDbCommand command)
		{
			if (list == null || splitAt < 0)
			{
				return false;
			}
			if (list is IEnumerable<int>)
			{
				return SqlMapper.TryStringSplit<int>(ref list, splitAt, namePrefix, command, "int", delegate(StringBuilder sb, int i)
				{
					sb.Append(i.ToString(CultureInfo.InvariantCulture));
				});
			}
			if (list is IEnumerable<long>)
			{
				return SqlMapper.TryStringSplit<long>(ref list, splitAt, namePrefix, command, "bigint", delegate(StringBuilder sb, long i)
				{
					sb.Append(i.ToString(CultureInfo.InvariantCulture));
				});
			}
			if (list is IEnumerable<short>)
			{
				return SqlMapper.TryStringSplit<short>(ref list, splitAt, namePrefix, command, "smallint", delegate(StringBuilder sb, short i)
				{
					sb.Append(i.ToString(CultureInfo.InvariantCulture));
				});
			}
			if (list is IEnumerable<byte>)
			{
				return SqlMapper.TryStringSplit<byte>(ref list, splitAt, namePrefix, command, "tinyint", delegate(StringBuilder sb, byte i)
				{
					sb.Append(i.ToString(CultureInfo.InvariantCulture));
				});
			}
			return false;
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000EAB4 File Offset: 0x0000CCB4
		private static bool TryStringSplit<T>(ref IEnumerable list, int splitAt, string namePrefix, IDbCommand command, string colType, Action<StringBuilder, T> append)
		{
			ICollection<T> collection = list as ICollection<T>;
			if (collection == null)
			{
				collection = ((IEnumerable<T>)list).ToList<T>();
				list = collection;
			}
			if (collection.Count < splitAt)
			{
				return false;
			}
			string varName = null;
			string inListRegex = SqlMapper.GetInListRegex(namePrefix);
			string text = Regex.Replace(command.CommandText, inListRegex, delegate(Match match)
			{
				string value = match.Groups[1].Value;
				if (match.Groups[2].Success)
				{
					return match.Value;
				}
				varName = value;
				return string.Concat(new string[] { "(select cast([value] as ", colType, ") from string_split(", value, ",','))" });
			}, RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant);
			if (varName == null)
			{
				return false;
			}
			command.CommandText = text;
			IDbDataParameter dbDataParameter = command.CreateParameter();
			dbDataParameter.ParameterName = namePrefix;
			dbDataParameter.DbType = DbType.AnsiString;
			dbDataParameter.Size = -1;
			string text2;
			using (IEnumerator<T> enumerator = collection.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					StringBuilder stringBuilder = SqlMapper.GetStringBuilder();
					append(stringBuilder, enumerator.Current);
					while (enumerator.MoveNext())
					{
						T t = enumerator.Current;
						append(stringBuilder.Append(','), t);
					}
					text2 = stringBuilder.ToString();
				}
				else
				{
					text2 = "";
				}
			}
			dbDataParameter.Value = text2;
			command.Parameters.Add(dbDataParameter);
			return true;
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000EBFC File Offset: 0x0000CDFC
		[Obsolete("This method is for internal use only", false)]
		public static object SanitizeParameterValue(object value)
		{
			if (value == null)
			{
				return DBNull.Value;
			}
			if (value is Enum)
			{
				TypeCode typeCode;
				if (value is IConvertible)
				{
					typeCode = ((IConvertible)value).GetTypeCode();
				}
				else
				{
					typeCode = TypeExtensions.GetTypeCode(Enum.GetUnderlyingType(value.GetType()));
				}
				switch (typeCode)
				{
				case TypeCode.SByte:
					return (sbyte)value;
				case TypeCode.Byte:
					return (byte)value;
				case TypeCode.Int16:
					return (short)value;
				case TypeCode.UInt16:
					return (ushort)value;
				case TypeCode.Int32:
					return (int)value;
				case TypeCode.UInt32:
					return (uint)value;
				case TypeCode.Int64:
					return (long)value;
				case TypeCode.UInt64:
					return (ulong)value;
				}
			}
			return value;
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000ECE0 File Offset: 0x0000CEE0
		private static IEnumerable<PropertyInfo> FilterParameters(IEnumerable<PropertyInfo> parameters, string sql)
		{
			return parameters.Where<PropertyInfo>((PropertyInfo p) => Regex.IsMatch(sql, "[?@:]" + p.Name + "([^a-z0-9_]+|$)", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.CultureInvariant));
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000ED10 File Offset: 0x0000CF10
		public static void ReplaceLiterals(this SqlMapper.IParameterLookup parameters, IDbCommand command)
		{
			IList<SqlMapper.LiteralToken> list = SqlMapper.GetLiteralTokens(command.CommandText);
			if (list.Count != 0)
			{
				SqlMapper.ReplaceLiterals(parameters, command, list);
			}
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000ED40 File Offset: 0x0000CF40
		[Obsolete("This method is for internal use only")]
		public static string Format(object value)
		{
			if (value == null)
			{
				return "null";
			}
			switch (TypeExtensions.GetTypeCode(value.GetType()))
			{
			case TypeCode.DBNull:
				return "null";
			case TypeCode.Boolean:
				if (!(bool)value)
				{
					return "0";
				}
				return "1";
			case TypeCode.SByte:
				return ((sbyte)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.Byte:
				return ((byte)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.Int16:
				return ((short)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.UInt16:
				return ((ushort)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.Int32:
				return ((int)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.UInt32:
				return ((uint)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.Int64:
				return ((long)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.UInt64:
				return ((ulong)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.Single:
				return ((float)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.Double:
				return ((double)value).ToString(CultureInfo.InvariantCulture);
			case TypeCode.Decimal:
				return ((decimal)value).ToString(CultureInfo.InvariantCulture);
			}
			IEnumerable multiExec = SqlMapper.GetMultiExec(value);
			if (multiExec == null)
			{
				throw new NotSupportedException(value.GetType().Name);
			}
			StringBuilder stringBuilder = null;
			bool flag = true;
			foreach (object obj in multiExec)
			{
				if (flag)
				{
					stringBuilder = SqlMapper.GetStringBuilder().Append('(');
					flag = false;
				}
				else
				{
					stringBuilder.Append(',');
				}
				stringBuilder.Append(SqlMapper.Format(obj));
			}
			if (flag)
			{
				return "(select null where 1=0)";
			}
			return stringBuilder.Append(')').__ToStringRecycle();
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000EF70 File Offset: 0x0000D170
		internal static void ReplaceLiterals(SqlMapper.IParameterLookup parameters, IDbCommand command, IList<SqlMapper.LiteralToken> tokens)
		{
			string text = command.CommandText;
			foreach (SqlMapper.LiteralToken literalToken in tokens)
			{
				string text2 = SqlMapper.Format(parameters[literalToken.Member]);
				text = text.Replace(literalToken.Token, text2);
			}
			command.CommandText = text;
		}

		// Token: 0x060002CC RID: 716 RVA: 0x0000EFEC File Offset: 0x0000D1EC
		internal static IList<SqlMapper.LiteralToken> GetLiteralTokens(string sql)
		{
			if (string.IsNullOrEmpty(sql))
			{
				return SqlMapper.LiteralToken.None;
			}
			if (!SqlMapper.literalTokens.IsMatch(sql))
			{
				return SqlMapper.LiteralToken.None;
			}
			MatchCollection matchCollection = SqlMapper.literalTokens.Matches(sql);
			HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
			List<SqlMapper.LiteralToken> list = new List<SqlMapper.LiteralToken>(matchCollection.Count);
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				string value = match.Value;
				if (hashSet.Add(match.Value))
				{
					list.Add(new SqlMapper.LiteralToken(value, match.Groups[1].Value));
				}
			}
			if (list.Count != 0)
			{
				return list;
			}
			return SqlMapper.LiteralToken.None;
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000F0DC File Offset: 0x0000D2DC
		public static Action<IDbCommand, object> CreateParamInfoGenerator(SqlMapper.Identity identity, bool checkForDuplicates, bool removeUnused)
		{
			return SqlMapper.CreateParamInfoGenerator(identity, checkForDuplicates, removeUnused, SqlMapper.GetLiteralTokens(identity.sql));
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000F0F4 File Offset: 0x0000D2F4
		internal static Action<IDbCommand, object> CreateParamInfoGenerator(SqlMapper.Identity identity, bool checkForDuplicates, bool removeUnused, IList<SqlMapper.LiteralToken> literals)
		{
			Type parametersType = identity.parametersType;
			bool flag = false;
			if (removeUnused && identity.commandType.GetValueOrDefault(CommandType.Text) == CommandType.Text)
			{
				flag = !SqlMapper.smellsLikeOleDb.IsMatch(identity.sql);
			}
			DynamicMethod dynamicMethod = new DynamicMethod("ParamInfo" + Guid.NewGuid().ToString(), null, new Type[]
			{
				typeof(IDbCommand),
				typeof(object)
			}, parametersType, true);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			bool flag2 = parametersType.IsValueType();
			bool flag3 = false;
			ilgenerator.Emit(OpCodes.Ldarg_1);
			if (flag2)
			{
				ilgenerator.DeclareLocal(parametersType.MakePointerType());
				ilgenerator.Emit(OpCodes.Unbox, parametersType);
			}
			else
			{
				ilgenerator.DeclareLocal(parametersType);
				ilgenerator.Emit(OpCodes.Castclass, parametersType);
			}
			ilgenerator.Emit(OpCodes.Stloc_0);
			ilgenerator.Emit(OpCodes.Ldarg_0);
			ilgenerator.EmitCall(OpCodes.Callvirt, typeof(IDbCommand).GetProperty("Parameters").GetGetMethod(), null);
			PropertyInfo[] array = (from p in parametersType.GetProperties()
				where p.GetIndexParameters().Length == 0
				select p).ToArray<PropertyInfo>();
			ConstructorInfo[] constructors = parametersType.GetConstructors();
			IEnumerable<PropertyInfo> enumerable = null;
			ParameterInfo[] parameters;
			if (constructors.Length == 1 && array.Length == (parameters = constructors[0].GetParameters()).Length)
			{
				bool flag4 = true;
				for (int i = 0; i < array.Length; i++)
				{
					if (!string.Equals(array[i].Name, parameters[i].Name, StringComparison.OrdinalIgnoreCase))
					{
						flag4 = false;
						break;
					}
				}
				if (flag4)
				{
					enumerable = array;
				}
				else
				{
					Dictionary<string, int> dictionary = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
					foreach (ParameterInfo parameterInfo in parameters)
					{
						dictionary[parameterInfo.Name] = parameterInfo.Position;
					}
					if (dictionary.Count == array.Length)
					{
						int[] array3 = new int[array.Length];
						flag4 = true;
						for (int k = 0; k < array.Length; k++)
						{
							int num;
							if (!dictionary.TryGetValue(array[k].Name, out num))
							{
								flag4 = false;
								break;
							}
							array3[k] = num;
						}
						if (flag4)
						{
							Array.Sort<int, PropertyInfo>(array3, array);
							enumerable = array;
						}
					}
				}
			}
			if (enumerable == null)
			{
				enumerable = array.OrderBy<PropertyInfo, string>((PropertyInfo x) => x.Name);
			}
			if (flag)
			{
				enumerable = SqlMapper.FilterParameters(enumerable, identity.sql);
			}
			OpCode opCode = (flag2 ? OpCodes.Call : OpCodes.Callvirt);
			foreach (PropertyInfo propertyInfo in enumerable)
			{
				if (typeof(SqlMapper.ICustomQueryParameter).IsAssignableFrom(propertyInfo.PropertyType))
				{
					ilgenerator.Emit(OpCodes.Ldloc_0);
					ilgenerator.Emit(opCode, propertyInfo.GetGetMethod());
					ilgenerator.Emit(OpCodes.Ldarg_0);
					ilgenerator.Emit(OpCodes.Ldstr, propertyInfo.Name);
					ilgenerator.EmitCall(OpCodes.Callvirt, propertyInfo.PropertyType.GetMethod("AddParameter"), null);
				}
				else
				{
					SqlMapper.ITypeHandler typeHandler;
					DbType dbType = SqlMapper.LookupDbType(propertyInfo.PropertyType, propertyInfo.Name, true, out typeHandler);
					if (dbType == (DbType)(-1))
					{
						ilgenerator.Emit(OpCodes.Ldarg_0);
						ilgenerator.Emit(OpCodes.Ldstr, propertyInfo.Name);
						ilgenerator.Emit(OpCodes.Ldloc_0);
						ilgenerator.Emit(opCode, propertyInfo.GetGetMethod());
						if (propertyInfo.PropertyType.IsValueType())
						{
							ilgenerator.Emit(OpCodes.Box, propertyInfo.PropertyType);
						}
						ilgenerator.EmitCall(OpCodes.Call, typeof(SqlMapper).GetMethod("PackListParameters"), null);
					}
					else
					{
						ilgenerator.Emit(OpCodes.Dup);
						ilgenerator.Emit(OpCodes.Ldarg_0);
						if (checkForDuplicates)
						{
							ilgenerator.Emit(OpCodes.Ldstr, propertyInfo.Name);
							ilgenerator.EmitCall(OpCodes.Call, typeof(SqlMapper).GetMethod("FindOrAddParameter"), null);
						}
						else
						{
							ilgenerator.EmitCall(OpCodes.Callvirt, typeof(IDbCommand).GetMethod("CreateParameter"), null);
							ilgenerator.Emit(OpCodes.Dup);
							ilgenerator.Emit(OpCodes.Ldstr, propertyInfo.Name);
							ilgenerator.EmitCall(OpCodes.Callvirt, typeof(IDataParameter).GetProperty("ParameterName").GetSetMethod(), null);
						}
						if (dbType != DbType.Time && typeHandler == null)
						{
							ilgenerator.Emit(OpCodes.Dup);
							if (dbType == DbType.Object && propertyInfo.PropertyType == typeof(object))
							{
								ilgenerator.Emit(OpCodes.Ldloc_0);
								ilgenerator.Emit(opCode, propertyInfo.GetGetMethod());
								ilgenerator.Emit(OpCodes.Call, typeof(SqlMapper).GetMethod("GetDbType", BindingFlags.Static | BindingFlags.Public));
							}
							else
							{
								SqlMapper.EmitInt32(ilgenerator, (int)dbType);
							}
							ilgenerator.EmitCall(OpCodes.Callvirt, typeof(IDataParameter).GetProperty("DbType").GetSetMethod(), null);
						}
						ilgenerator.Emit(OpCodes.Dup);
						SqlMapper.EmitInt32(ilgenerator, 1);
						ilgenerator.EmitCall(OpCodes.Callvirt, typeof(IDataParameter).GetProperty("Direction").GetSetMethod(), null);
						ilgenerator.Emit(OpCodes.Dup);
						ilgenerator.Emit(OpCodes.Ldloc_0);
						ilgenerator.Emit(opCode, propertyInfo.GetGetMethod());
						bool flag6;
						if (propertyInfo.PropertyType.IsValueType())
						{
							Type type = propertyInfo.PropertyType;
							Type underlyingType = Nullable.GetUnderlyingType(type);
							bool flag5 = false;
							if ((underlyingType ?? type).IsEnum())
							{
								if (underlyingType != null)
								{
									flag6 = (flag5 = true);
								}
								else
								{
									flag6 = false;
									switch (TypeExtensions.GetTypeCode(Enum.GetUnderlyingType(type)))
									{
									case TypeCode.SByte:
										type = typeof(sbyte);
										break;
									case TypeCode.Byte:
										type = typeof(byte);
										break;
									case TypeCode.Int16:
										type = typeof(short);
										break;
									case TypeCode.UInt16:
										type = typeof(ushort);
										break;
									case TypeCode.Int32:
										type = typeof(int);
										break;
									case TypeCode.UInt32:
										type = typeof(uint);
										break;
									case TypeCode.Int64:
										type = typeof(long);
										break;
									case TypeCode.UInt64:
										type = typeof(ulong);
										break;
									}
								}
							}
							else
							{
								flag6 = underlyingType != null;
							}
							ilgenerator.Emit(OpCodes.Box, type);
							if (flag5)
							{
								flag6 = false;
								ilgenerator.EmitCall(OpCodes.Call, typeof(SqlMapper).GetMethod("SanitizeParameterValue"), null);
							}
						}
						else
						{
							flag6 = true;
						}
						if (flag6)
						{
							if ((dbType == DbType.String || dbType == DbType.AnsiString) && !flag3)
							{
								ilgenerator.DeclareLocal(typeof(int));
								flag3 = true;
							}
							ilgenerator.Emit(OpCodes.Dup);
							Label label = ilgenerator.DefineLabel();
							Label? label2 = ((dbType == DbType.String || dbType == DbType.AnsiString) ? new Label?(ilgenerator.DefineLabel()) : null);
							ilgenerator.Emit(OpCodes.Brtrue_S, label);
							ilgenerator.Emit(OpCodes.Pop);
							ilgenerator.Emit(OpCodes.Ldsfld, typeof(DBNull).GetField("Value"));
							if (dbType == DbType.String || dbType == DbType.AnsiString)
							{
								SqlMapper.EmitInt32(ilgenerator, 0);
								ilgenerator.Emit(OpCodes.Stloc_1);
							}
							if (label2 != null)
							{
								ilgenerator.Emit(OpCodes.Br_S, label2.Value);
							}
							ilgenerator.MarkLabel(label);
							if (propertyInfo.PropertyType == typeof(string))
							{
								ilgenerator.Emit(OpCodes.Dup);
								ilgenerator.EmitCall(OpCodes.Callvirt, typeof(string).GetProperty("Length").GetGetMethod(), null);
								SqlMapper.EmitInt32(ilgenerator, 4000);
								ilgenerator.Emit(OpCodes.Cgt);
								Label label3 = ilgenerator.DefineLabel();
								Label label4 = ilgenerator.DefineLabel();
								ilgenerator.Emit(OpCodes.Brtrue_S, label3);
								SqlMapper.EmitInt32(ilgenerator, 4000);
								ilgenerator.Emit(OpCodes.Br_S, label4);
								ilgenerator.MarkLabel(label3);
								SqlMapper.EmitInt32(ilgenerator, -1);
								ilgenerator.MarkLabel(label4);
								ilgenerator.Emit(OpCodes.Stloc_1);
							}
							if (propertyInfo.PropertyType.FullName == "System.Data.Linq.Binary")
							{
								ilgenerator.EmitCall(OpCodes.Callvirt, propertyInfo.PropertyType.GetMethod("ToArray", BindingFlags.Instance | BindingFlags.Public), null);
							}
							if (label2 != null)
							{
								ilgenerator.MarkLabel(label2.Value);
							}
						}
						if (typeHandler != null)
						{
							ilgenerator.Emit(OpCodes.Call, typeof(SqlMapper.TypeHandlerCache<>).MakeGenericType(new Type[] { propertyInfo.PropertyType }).GetMethod("SetValue"));
						}
						else
						{
							ilgenerator.EmitCall(OpCodes.Callvirt, typeof(IDataParameter).GetProperty("Value").GetSetMethod(), null);
						}
						if (propertyInfo.PropertyType == typeof(string))
						{
							Label label5 = ilgenerator.DefineLabel();
							ilgenerator.Emit(OpCodes.Ldloc_1);
							ilgenerator.Emit(OpCodes.Brfalse_S, label5);
							ilgenerator.Emit(OpCodes.Dup);
							ilgenerator.Emit(OpCodes.Ldloc_1);
							ilgenerator.EmitCall(OpCodes.Callvirt, typeof(IDbDataParameter).GetProperty("Size").GetSetMethod(), null);
							ilgenerator.MarkLabel(label5);
						}
						if (checkForDuplicates)
						{
							ilgenerator.Emit(OpCodes.Pop);
						}
						else
						{
							ilgenerator.EmitCall(OpCodes.Callvirt, typeof(IList).GetMethod("Add"), null);
							ilgenerator.Emit(OpCodes.Pop);
						}
					}
				}
			}
			ilgenerator.Emit(OpCodes.Pop);
			if (literals.Count != 0 && array != null)
			{
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Ldarg_0);
				PropertyInfo property = typeof(IDbCommand).GetProperty("CommandText");
				ilgenerator.EmitCall(OpCodes.Callvirt, property.GetGetMethod(), null);
				Dictionary<Type, LocalBuilder> dictionary2 = null;
				LocalBuilder localBuilder = null;
				foreach (SqlMapper.LiteralToken literalToken in literals)
				{
					PropertyInfo propertyInfo2 = null;
					PropertyInfo propertyInfo3 = null;
					string member = literalToken.Member;
					for (int l = 0; l < array.Length; l++)
					{
						string name = array[l].Name;
						if (string.Equals(name, member, StringComparison.OrdinalIgnoreCase))
						{
							propertyInfo3 = array[l];
							if (string.Equals(name, member, StringComparison.Ordinal))
							{
								propertyInfo2 = propertyInfo3;
								break;
							}
						}
					}
					PropertyInfo propertyInfo4 = propertyInfo2 ?? propertyInfo3;
					if (propertyInfo4 != null)
					{
						ilgenerator.Emit(OpCodes.Ldstr, literalToken.Token);
						ilgenerator.Emit(OpCodes.Ldloc_0);
						ilgenerator.EmitCall(opCode, propertyInfo4.GetGetMethod(), null);
						Type propertyType = propertyInfo4.PropertyType;
						TypeCode typeCode = TypeExtensions.GetTypeCode(propertyType);
						switch (typeCode)
						{
						case TypeCode.Boolean:
						{
							Label label6 = ilgenerator.DefineLabel();
							Label label7 = ilgenerator.DefineLabel();
							ilgenerator.Emit(OpCodes.Brtrue_S, label6);
							ilgenerator.Emit(OpCodes.Ldstr, "0");
							ilgenerator.Emit(OpCodes.Br_S, label7);
							ilgenerator.MarkLabel(label6);
							ilgenerator.Emit(OpCodes.Ldstr, "1");
							ilgenerator.MarkLabel(label7);
							break;
						}
						case TypeCode.Char:
							goto IL_0D51;
						case TypeCode.SByte:
						case TypeCode.Byte:
						case TypeCode.Int16:
						case TypeCode.UInt16:
						case TypeCode.Int32:
						case TypeCode.UInt32:
						case TypeCode.Int64:
						case TypeCode.UInt64:
						case TypeCode.Single:
						case TypeCode.Double:
						case TypeCode.Decimal:
						{
							MethodInfo toString = SqlMapper.GetToString(typeCode);
							if (localBuilder == null || localBuilder.LocalType != propertyType)
							{
								if (dictionary2 == null)
								{
									dictionary2 = new Dictionary<Type, LocalBuilder>();
									localBuilder = null;
								}
								else if (!dictionary2.TryGetValue(propertyType, out localBuilder))
								{
									localBuilder = null;
								}
								if (localBuilder == null)
								{
									localBuilder = ilgenerator.DeclareLocal(propertyType);
									dictionary2.Add(propertyType, localBuilder);
								}
							}
							ilgenerator.Emit(OpCodes.Stloc, localBuilder);
							ilgenerator.Emit(OpCodes.Ldloca, localBuilder);
							ilgenerator.EmitCall(OpCodes.Call, SqlMapper.InvariantCulture, null);
							ilgenerator.EmitCall(OpCodes.Call, toString, null);
							break;
						}
						default:
							goto IL_0D51;
						}
						IL_0D7D:
						ilgenerator.EmitCall(OpCodes.Callvirt, SqlMapper.StringReplace, null);
						continue;
						IL_0D51:
						if (propertyType.IsValueType())
						{
							ilgenerator.Emit(OpCodes.Box, propertyType);
						}
						ilgenerator.EmitCall(OpCodes.Call, SqlMapper.format, null);
						goto IL_0D7D;
					}
				}
				ilgenerator.EmitCall(OpCodes.Callvirt, property.GetSetMethod(), null);
			}
			ilgenerator.Emit(OpCodes.Ret);
			return (Action<IDbCommand, object>)dynamicMethod.CreateDelegate(typeof(Action<IDbCommand, object>));
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000FF1C File Offset: 0x0000E11C
		private static MethodInfo GetToString(TypeCode typeCode)
		{
			MethodInfo methodInfo;
			if (!SqlMapper.toStrings.TryGetValue(typeCode, out methodInfo))
			{
				return null;
			}
			return methodInfo;
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000FF44 File Offset: 0x0000E144
		private static int ExecuteCommand(IDbConnection cnn, ref CommandDefinition command, Action<IDbCommand, object> paramReader)
		{
			IDbCommand dbCommand = null;
			bool flag = cnn.State == ConnectionState.Closed;
			int num2;
			try
			{
				dbCommand = command.SetupCommand(cnn, paramReader);
				if (flag)
				{
					cnn.Open();
				}
				int num = dbCommand.ExecuteNonQuery();
				command.OnCompleted();
				num2 = num;
			}
			finally
			{
				if (flag)
				{
					cnn.Close();
				}
				if (dbCommand != null)
				{
					dbCommand.Dispose();
				}
			}
			return num2;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000FFB0 File Offset: 0x0000E1B0
		private static T ExecuteScalarImpl<T>(IDbConnection cnn, ref CommandDefinition command)
		{
			Action<IDbCommand, object> action = null;
			object parameters = command.Parameters;
			if (parameters != null)
			{
				action = SqlMapper.GetCacheInfo(new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, null, parameters.GetType(), null), command.Parameters, command.AddToCache).ParamReader;
			}
			IDbCommand dbCommand = null;
			bool flag = cnn.State == ConnectionState.Closed;
			object obj;
			try
			{
				dbCommand = command.SetupCommand(cnn, action);
				if (flag)
				{
					cnn.Open();
				}
				obj = dbCommand.ExecuteScalar();
				command.OnCompleted();
			}
			finally
			{
				if (flag)
				{
					cnn.Close();
				}
				if (dbCommand != null)
				{
					dbCommand.Dispose();
				}
			}
			return SqlMapper.Parse<T>(obj);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x00010064 File Offset: 0x0000E264
		private static IDataReader ExecuteReaderImpl(IDbConnection cnn, ref CommandDefinition command, CommandBehavior commandBehavior, out IDbCommand cmd)
		{
			Action<IDbCommand, object> parameterReader = SqlMapper.GetParameterReader(cnn, ref command);
			cmd = null;
			bool flag = cnn.State == ConnectionState.Closed;
			bool flag2 = true;
			IDataReader dataReader2;
			try
			{
				cmd = command.SetupCommand(cnn, parameterReader);
				if (flag)
				{
					cnn.Open();
				}
				IDataReader dataReader = SqlMapper.ExecuteReaderWithFlagsFallback(cmd, flag, commandBehavior);
				flag = false;
				flag2 = false;
				dataReader2 = dataReader;
			}
			finally
			{
				if (flag)
				{
					cnn.Close();
				}
				if (cmd != null && flag2)
				{
					cmd.Dispose();
				}
			}
			return dataReader2;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x000100E4 File Offset: 0x0000E2E4
		private static Action<IDbCommand, object> GetParameterReader(IDbConnection cnn, ref CommandDefinition command)
		{
			object parameters = command.Parameters;
			bool multiExec = SqlMapper.GetMultiExec(parameters) != null;
			SqlMapper.CacheInfo cacheInfo = null;
			if (multiExec)
			{
				throw new NotSupportedException("MultiExec is not supported by ExecuteReader");
			}
			if (parameters != null)
			{
				cacheInfo = SqlMapper.GetCacheInfo(new SqlMapper.Identity(command.CommandText, command.CommandType, cnn, null, parameters.GetType(), null), parameters, command.AddToCache);
			}
			if (cacheInfo == null)
			{
				return null;
			}
			return cacheInfo.ParamReader;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x00010150 File Offset: 0x0000E350
		private static Func<IDataReader, object> GetStructDeserializer(Type type, Type effectiveType, int index)
		{
			if (type == typeof(char))
			{
				return (IDataReader r) => SqlMapper.ReadChar(r.GetValue(index));
			}
			if (type == typeof(char?))
			{
				return (IDataReader r) => SqlMapper.ReadNullableChar(r.GetValue(index));
			}
			if (type.FullName == "System.Data.Linq.Binary")
			{
				return (IDataReader r) => Activator.CreateInstance(type, new object[] { r.GetValue(index) });
			}
			if (effectiveType.IsEnum())
			{
				return delegate(IDataReader r)
				{
					object obj = r.GetValue(index);
					if (obj is float || obj is double || obj is decimal)
					{
						obj = Convert.ChangeType(obj, Enum.GetUnderlyingType(effectiveType), CultureInfo.InvariantCulture);
					}
					if (!(obj is DBNull))
					{
						return Enum.ToObject(effectiveType, obj);
					}
					return null;
				};
			}
			SqlMapper.ITypeHandler handler;
			if (SqlMapper.typeHandlers.TryGetValue(type, out handler))
			{
				return delegate(IDataReader r)
				{
					object value = r.GetValue(index);
					if (!(value is DBNull))
					{
						return handler.Parse(type, value);
					}
					return null;
				};
			}
			return delegate(IDataReader r)
			{
				object value2 = r.GetValue(index);
				if (!(value2 is DBNull))
				{
					return value2;
				}
				return null;
			};
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x00010244 File Offset: 0x0000E444
		private static T Parse<T>(object value)
		{
			if (value == null || value is DBNull)
			{
				return default(T);
			}
			if (value is T)
			{
				return (T)((object)value);
			}
			Type type = typeof(T);
			type = Nullable.GetUnderlyingType(type) ?? type;
			if (type.IsEnum())
			{
				if (value is float || value is double || value is decimal)
				{
					value = Convert.ChangeType(value, Enum.GetUnderlyingType(type), CultureInfo.InvariantCulture);
				}
				return (T)((object)Enum.ToObject(type, value));
			}
			SqlMapper.ITypeHandler typeHandler;
			if (SqlMapper.typeHandlers.TryGetValue(type, out typeHandler))
			{
				return (T)((object)typeHandler.Parse(type, value));
			}
			return (T)((object)Convert.ChangeType(value, type, CultureInfo.InvariantCulture));
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0001031C File Offset: 0x0000E51C
		public static SqlMapper.ITypeMap GetTypeMap(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			SqlMapper.ITypeMap typeMap = (SqlMapper.ITypeMap)SqlMapper._typeMaps[type];
			if (typeMap == null)
			{
				Hashtable typeMaps = SqlMapper._typeMaps;
				lock (typeMaps)
				{
					typeMap = (SqlMapper.ITypeMap)SqlMapper._typeMaps[type];
					if (typeMap == null)
					{
						typeMap = SqlMapper.TypeMapProvider(type);
						SqlMapper._typeMaps[type] = typeMap;
					}
				}
			}
			return typeMap;
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x000103BC File Offset: 0x0000E5BC
		public static void SetTypeMap(Type type, SqlMapper.ITypeMap map)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			Hashtable hashtable;
			if (map == null || map is DefaultTypeMap)
			{
				hashtable = SqlMapper._typeMaps;
				lock (hashtable)
				{
					SqlMapper._typeMaps.Remove(type);
					goto IL_0083;
				}
			}
			hashtable = SqlMapper._typeMaps;
			lock (hashtable)
			{
				SqlMapper._typeMaps[type] = map;
			}
			IL_0083:
			SqlMapper.PurgeQueryCacheByType(type);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x00010470 File Offset: 0x0000E670
		public static Func<IDataReader, object> GetTypeDeserializer(Type type, IDataReader reader, int startBound = 0, int length = -1, bool returnNullIfFirstMissing = false)
		{
			return SqlMapper.TypeDeserializerCache.GetReader(type, reader, startBound, length, returnNullIfFirstMissing);
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x00010480 File Offset: 0x0000E680
		private static LocalBuilder GetTempLocal(ILGenerator il, ref Dictionary<Type, LocalBuilder> locals, Type type, bool initAndLoad)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			if (locals == null)
			{
				locals = new Dictionary<Type, LocalBuilder>();
			}
			LocalBuilder localBuilder;
			if (!locals.TryGetValue(type, out localBuilder))
			{
				localBuilder = il.DeclareLocal(type);
				locals.Add(type, localBuilder);
			}
			if (initAndLoad)
			{
				il.Emit(OpCodes.Ldloca, (short)localBuilder.LocalIndex);
				il.Emit(OpCodes.Initobj, type);
				il.Emit(OpCodes.Ldloca, (short)localBuilder.LocalIndex);
				il.Emit(OpCodes.Ldobj, type);
			}
			return localBuilder;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0001051C File Offset: 0x0000E71C
		private static Func<IDataReader, object> GetTypeDeserializerImpl(Type type, IDataReader reader, int startBound = 0, int length = -1, bool returnNullIfFirstMissing = false)
		{
			Type type2 = (type.IsValueType() ? typeof(object) : type);
			DynamicMethod dynamicMethod = new DynamicMethod("Deserialize" + Guid.NewGuid().ToString(), type2, new Type[] { typeof(IDataReader) }, type, true);
			ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
			ilgenerator.DeclareLocal(typeof(int));
			ilgenerator.DeclareLocal(type);
			ilgenerator.Emit(OpCodes.Ldc_I4_0);
			ilgenerator.Emit(OpCodes.Stloc_0);
			if (length == -1)
			{
				length = reader.FieldCount - startBound;
			}
			if (reader.FieldCount <= startBound)
			{
				throw SqlMapper.MultiMapException(reader);
			}
			string[] names = (from i in Enumerable.Range(startBound, length)
				select reader.GetName(i)).ToArray<string>();
			SqlMapper.ITypeMap typeMap = SqlMapper.GetTypeMap(type);
			int num = startBound;
			ConstructorInfo specializedConstructor = null;
			bool flag = false;
			Dictionary<Type, LocalBuilder> dictionary = null;
			if (type.IsValueType())
			{
				ilgenerator.Emit(OpCodes.Ldloca_S, 1);
				ilgenerator.Emit(OpCodes.Initobj, type);
			}
			else
			{
				Type[] array = new Type[length];
				for (int k = startBound; k < startBound + length; k++)
				{
					array[k - startBound] = reader.GetFieldType(k);
				}
				ConstructorInfo constructorInfo = typeMap.FindExplicitConstructor();
				if (constructorInfo != null)
				{
					foreach (ParameterInfo parameterInfo in constructorInfo.GetParameters())
					{
						if (!parameterInfo.ParameterType.IsValueType())
						{
							ilgenerator.Emit(OpCodes.Ldnull);
						}
						else
						{
							SqlMapper.GetTempLocal(ilgenerator, ref dictionary, parameterInfo.ParameterType, true);
						}
					}
					ilgenerator.Emit(OpCodes.Newobj, constructorInfo);
					ilgenerator.Emit(OpCodes.Stloc_1);
					flag = typeof(ISupportInitialize).IsAssignableFrom(type);
					if (flag)
					{
						ilgenerator.Emit(OpCodes.Ldloc_1);
						ilgenerator.EmitCall(OpCodes.Callvirt, typeof(ISupportInitialize).GetMethod("BeginInit"), null);
					}
				}
				else
				{
					ConstructorInfo constructorInfo2 = typeMap.FindConstructor(names, array);
					if (constructorInfo2 == null)
					{
						string text = "(" + string.Join(", ", array.Select<Type, string>((Type t, int i) => t.FullName + " " + names[i]).ToArray<string>()) + ")";
						throw new InvalidOperationException(string.Format("A parameterless default constructor or one matching signature {0} is required for {1} materialization", text, type.FullName));
					}
					if (constructorInfo2.GetParameters().Length == 0)
					{
						ilgenerator.Emit(OpCodes.Newobj, constructorInfo2);
						ilgenerator.Emit(OpCodes.Stloc_1);
						flag = typeof(ISupportInitialize).IsAssignableFrom(type);
						if (flag)
						{
							ilgenerator.Emit(OpCodes.Ldloc_1);
							ilgenerator.EmitCall(OpCodes.Callvirt, typeof(ISupportInitialize).GetMethod("BeginInit"), null);
						}
					}
					else
					{
						specializedConstructor = constructorInfo2;
					}
				}
			}
			ilgenerator.BeginExceptionBlock();
			if (type.IsValueType())
			{
				ilgenerator.Emit(OpCodes.Ldloca_S, 1);
			}
			else if (specializedConstructor == null)
			{
				ilgenerator.Emit(OpCodes.Ldloc_1);
			}
			List<SqlMapper.IMemberMap> list = ((specializedConstructor != null) ? names.Select<string, SqlMapper.IMemberMap>((string n) => typeMap.GetConstructorParameter(specializedConstructor, n)) : names.Select<string, SqlMapper.IMemberMap>((string n) => typeMap.GetMember(n))).ToList<SqlMapper.IMemberMap>();
			bool flag2 = true;
			Label label = ilgenerator.DefineLabel();
			int num2 = -1;
			int localIndex = ilgenerator.DeclareLocal(typeof(object)).LocalIndex;
			bool applyNullValues = SqlMapper.Settings.ApplyNullValues;
			foreach (SqlMapper.IMemberMap memberMap in list)
			{
				if (memberMap != null)
				{
					if (specializedConstructor == null)
					{
						ilgenerator.Emit(OpCodes.Dup);
					}
					Label label2 = ilgenerator.DefineLabel();
					Label label3 = ilgenerator.DefineLabel();
					ilgenerator.Emit(OpCodes.Ldarg_0);
					SqlMapper.EmitInt32(ilgenerator, num);
					ilgenerator.Emit(OpCodes.Dup);
					ilgenerator.Emit(OpCodes.Stloc_0);
					ilgenerator.Emit(OpCodes.Callvirt, SqlMapper.getItem);
					ilgenerator.Emit(OpCodes.Dup);
					SqlMapper.StoreLocal(ilgenerator, localIndex);
					Type fieldType = reader.GetFieldType(num);
					Type memberType = memberMap.MemberType;
					if (memberType == typeof(char) || memberType == typeof(char?))
					{
						ilgenerator.EmitCall(OpCodes.Call, typeof(SqlMapper).GetMethod((memberType == typeof(char)) ? "ReadChar" : "ReadNullableChar", BindingFlags.Static | BindingFlags.Public), null);
					}
					else
					{
						ilgenerator.Emit(OpCodes.Dup);
						ilgenerator.Emit(OpCodes.Isinst, typeof(DBNull));
						ilgenerator.Emit(OpCodes.Brtrue_S, label2);
						Type underlyingType = Nullable.GetUnderlyingType(memberType);
						Type type3 = ((underlyingType != null && underlyingType.IsEnum()) ? underlyingType : memberType);
						if (type3.IsEnum())
						{
							Type underlyingType2 = Enum.GetUnderlyingType(type3);
							if (fieldType == typeof(string))
							{
								if (num2 == -1)
								{
									num2 = ilgenerator.DeclareLocal(typeof(string)).LocalIndex;
								}
								ilgenerator.Emit(OpCodes.Castclass, typeof(string));
								SqlMapper.StoreLocal(ilgenerator, num2);
								ilgenerator.Emit(OpCodes.Ldtoken, type3);
								ilgenerator.EmitCall(OpCodes.Call, typeof(Type).GetMethod("GetTypeFromHandle"), null);
								SqlMapper.LoadLocal(ilgenerator, num2);
								ilgenerator.Emit(OpCodes.Ldc_I4_1);
								ilgenerator.EmitCall(OpCodes.Call, SqlMapper.enumParse, null);
								ilgenerator.Emit(OpCodes.Unbox_Any, type3);
							}
							else
							{
								SqlMapper.FlexibleConvertBoxedFromHeadOfStack(ilgenerator, fieldType, type3, underlyingType2);
							}
							if (underlyingType != null)
							{
								ilgenerator.Emit(OpCodes.Newobj, memberType.GetConstructor(new Type[] { underlyingType }));
							}
						}
						else if (memberType.FullName == "System.Data.Linq.Binary")
						{
							ilgenerator.Emit(OpCodes.Unbox_Any, typeof(byte[]));
							ilgenerator.Emit(OpCodes.Newobj, memberType.GetConstructor(new Type[] { typeof(byte[]) }));
						}
						else
						{
							TypeCode typeCode = TypeExtensions.GetTypeCode(fieldType);
							TypeCode typeCode2 = TypeExtensions.GetTypeCode(type3);
							bool flag3;
							if ((flag3 = SqlMapper.typeHandlers.ContainsKey(type3)) || fieldType == type3 || typeCode == typeCode2 || typeCode == TypeExtensions.GetTypeCode(underlyingType))
							{
								if (flag3)
								{
									ilgenerator.EmitCall(OpCodes.Call, typeof(SqlMapper.TypeHandlerCache<>).MakeGenericType(new Type[] { type3 }).GetMethod("Parse"), null);
								}
								else
								{
									ilgenerator.Emit(OpCodes.Unbox_Any, type3);
								}
							}
							else
							{
								SqlMapper.FlexibleConvertBoxedFromHeadOfStack(ilgenerator, fieldType, underlyingType ?? type3, null);
								if (underlyingType != null)
								{
									ilgenerator.Emit(OpCodes.Newobj, type3.GetConstructor(new Type[] { underlyingType }));
								}
							}
						}
					}
					if (specializedConstructor == null)
					{
						if (memberMap.Property != null)
						{
							ilgenerator.Emit(type.IsValueType() ? OpCodes.Call : OpCodes.Callvirt, DefaultTypeMap.GetPropertySetter(memberMap.Property, type));
						}
						else
						{
							ilgenerator.Emit(OpCodes.Stfld, memberMap.Field);
						}
					}
					ilgenerator.Emit(OpCodes.Br_S, label3);
					ilgenerator.MarkLabel(label2);
					if (specializedConstructor != null)
					{
						ilgenerator.Emit(OpCodes.Pop);
						if (memberMap.MemberType.IsValueType())
						{
							int localIndex2 = ilgenerator.DeclareLocal(memberMap.MemberType).LocalIndex;
							SqlMapper.LoadLocalAddress(ilgenerator, localIndex2);
							ilgenerator.Emit(OpCodes.Initobj, memberMap.MemberType);
							SqlMapper.LoadLocal(ilgenerator, localIndex2);
						}
						else
						{
							ilgenerator.Emit(OpCodes.Ldnull);
						}
					}
					else if (applyNullValues && (!memberType.IsValueType() || Nullable.GetUnderlyingType(memberType) != null))
					{
						ilgenerator.Emit(OpCodes.Pop);
						if (memberType.IsValueType())
						{
							SqlMapper.GetTempLocal(ilgenerator, ref dictionary, memberType, true);
						}
						else
						{
							ilgenerator.Emit(OpCodes.Ldnull);
						}
						if (memberMap.Property != null)
						{
							ilgenerator.Emit(type.IsValueType() ? OpCodes.Call : OpCodes.Callvirt, DefaultTypeMap.GetPropertySetter(memberMap.Property, type));
						}
						else
						{
							ilgenerator.Emit(OpCodes.Stfld, memberMap.Field);
						}
					}
					else
					{
						ilgenerator.Emit(OpCodes.Pop);
						ilgenerator.Emit(OpCodes.Pop);
					}
					if (flag2 && returnNullIfFirstMissing)
					{
						ilgenerator.Emit(OpCodes.Pop);
						ilgenerator.Emit(OpCodes.Ldnull);
						ilgenerator.Emit(OpCodes.Stloc_1);
						ilgenerator.Emit(OpCodes.Br, label);
					}
					ilgenerator.MarkLabel(label3);
				}
				flag2 = false;
				num++;
			}
			if (type.IsValueType())
			{
				ilgenerator.Emit(OpCodes.Pop);
			}
			else
			{
				if (specializedConstructor != null)
				{
					ilgenerator.Emit(OpCodes.Newobj, specializedConstructor);
				}
				ilgenerator.Emit(OpCodes.Stloc_1);
				if (flag)
				{
					ilgenerator.Emit(OpCodes.Ldloc_1);
					ilgenerator.EmitCall(OpCodes.Callvirt, typeof(ISupportInitialize).GetMethod("EndInit"), null);
				}
			}
			ilgenerator.MarkLabel(label);
			ilgenerator.BeginCatchBlock(typeof(Exception));
			ilgenerator.Emit(OpCodes.Ldloc_0);
			ilgenerator.Emit(OpCodes.Ldarg_0);
			SqlMapper.LoadLocal(ilgenerator, localIndex);
			ilgenerator.EmitCall(OpCodes.Call, typeof(SqlMapper).GetMethod("ThrowDataException"), null);
			ilgenerator.EndExceptionBlock();
			ilgenerator.Emit(OpCodes.Ldloc_1);
			if (type.IsValueType())
			{
				ilgenerator.Emit(OpCodes.Box, type);
			}
			ilgenerator.Emit(OpCodes.Ret);
			Type funcType = Expression.GetFuncType(new Type[]
			{
				typeof(IDataReader),
				type2
			});
			return (Func<IDataReader, object>)dynamicMethod.CreateDelegate(funcType);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x00011074 File Offset: 0x0000F274
		private static void FlexibleConvertBoxedFromHeadOfStack(ILGenerator il, Type from, Type to, Type via)
		{
			if (from == (via ?? to))
			{
				il.Emit(OpCodes.Unbox_Any, to);
				return;
			}
			MethodInfo @operator;
			if ((@operator = SqlMapper.GetOperator(from, to)) != null)
			{
				il.Emit(OpCodes.Unbox_Any, from);
				il.Emit(OpCodes.Call, @operator);
				return;
			}
			bool flag = false;
			OpCode opCode = default(OpCode);
			switch (TypeExtensions.GetTypeCode(from))
			{
			case TypeCode.Boolean:
			case TypeCode.SByte:
			case TypeCode.Byte:
			case TypeCode.Int16:
			case TypeCode.UInt16:
			case TypeCode.Int32:
			case TypeCode.UInt32:
			case TypeCode.Int64:
			case TypeCode.UInt64:
			case TypeCode.Single:
			case TypeCode.Double:
				flag = true;
				switch (TypeExtensions.GetTypeCode(via ?? to))
				{
				case TypeCode.Boolean:
				case TypeCode.Int32:
					opCode = OpCodes.Conv_Ovf_I4;
					goto IL_015A;
				case TypeCode.SByte:
					opCode = OpCodes.Conv_Ovf_I1;
					goto IL_015A;
				case TypeCode.Byte:
					opCode = OpCodes.Conv_Ovf_I1_Un;
					goto IL_015A;
				case TypeCode.Int16:
					opCode = OpCodes.Conv_Ovf_I2;
					goto IL_015A;
				case TypeCode.UInt16:
					opCode = OpCodes.Conv_Ovf_I2_Un;
					goto IL_015A;
				case TypeCode.UInt32:
					opCode = OpCodes.Conv_Ovf_I4_Un;
					goto IL_015A;
				case TypeCode.Int64:
					opCode = OpCodes.Conv_Ovf_I8;
					goto IL_015A;
				case TypeCode.UInt64:
					opCode = OpCodes.Conv_Ovf_I8_Un;
					goto IL_015A;
				case TypeCode.Single:
					opCode = OpCodes.Conv_R4;
					goto IL_015A;
				case TypeCode.Double:
					opCode = OpCodes.Conv_R8;
					goto IL_015A;
				}
				flag = false;
				break;
			}
			IL_015A:
			if (flag)
			{
				il.Emit(OpCodes.Unbox_Any, from);
				il.Emit(opCode);
				if (to == typeof(bool))
				{
					il.Emit(OpCodes.Ldc_I4_0);
					il.Emit(OpCodes.Ceq);
					il.Emit(OpCodes.Ldc_I4_0);
					il.Emit(OpCodes.Ceq);
					return;
				}
			}
			else
			{
				il.Emit(OpCodes.Ldtoken, via ?? to);
				il.EmitCall(OpCodes.Call, typeof(Type).GetMethod("GetTypeFromHandle"), null);
				il.EmitCall(OpCodes.Call, typeof(Convert).GetMethod("ChangeType", new Type[]
				{
					typeof(object),
					typeof(Type)
				}), null);
				il.Emit(OpCodes.Unbox_Any, to);
			}
		}

		// Token: 0x060002DC RID: 732 RVA: 0x000112BC File Offset: 0x0000F4BC
		private static MethodInfo GetOperator(Type from, Type to)
		{
			if (to == null)
			{
				return null;
			}
			MethodInfo[] methods;
			MethodInfo methodInfo;
			MethodInfo[] methods2;
			if ((methodInfo = SqlMapper.ResolveOperator(methods = from.GetMethods(BindingFlags.Static | BindingFlags.Public), from, to, "op_Implicit")) == null && (methodInfo = SqlMapper.ResolveOperator(methods2 = to.GetMethods(BindingFlags.Static | BindingFlags.Public), from, to, "op_Implicit")) == null)
			{
				methodInfo = SqlMapper.ResolveOperator(methods, from, to, "op_Explicit") ?? SqlMapper.ResolveOperator(methods2, from, to, "op_Explicit");
			}
			return methodInfo;
		}

		// Token: 0x060002DD RID: 733 RVA: 0x00011338 File Offset: 0x0000F538
		private static MethodInfo ResolveOperator(MethodInfo[] methods, Type from, Type to, string name)
		{
			for (int i = 0; i < methods.Length; i++)
			{
				if (!(methods[i].Name != name) && !(methods[i].ReturnType != to))
				{
					ParameterInfo[] parameters = methods[i].GetParameters();
					if (parameters.Length == 1 && !(parameters[0].ParameterType != from))
					{
						return methods[i];
					}
				}
			}
			return null;
		}

		// Token: 0x060002DE RID: 734 RVA: 0x000113C0 File Offset: 0x0000F5C0
		private static void LoadLocal(ILGenerator il, int index)
		{
			if (index < 0 || index >= 32767)
			{
				throw new ArgumentNullException("index");
			}
			switch (index)
			{
			case 0:
				il.Emit(OpCodes.Ldloc_0);
				return;
			case 1:
				il.Emit(OpCodes.Ldloc_1);
				return;
			case 2:
				il.Emit(OpCodes.Ldloc_2);
				return;
			case 3:
				il.Emit(OpCodes.Ldloc_3);
				return;
			default:
				if (index <= 255)
				{
					il.Emit(OpCodes.Ldloc_S, (byte)index);
					return;
				}
				il.Emit(OpCodes.Ldloc, (short)index);
				return;
			}
		}

		// Token: 0x060002DF RID: 735 RVA: 0x00011460 File Offset: 0x0000F660
		private static void StoreLocal(ILGenerator il, int index)
		{
			if (index < 0 || index >= 32767)
			{
				throw new ArgumentNullException("index");
			}
			switch (index)
			{
			case 0:
				il.Emit(OpCodes.Stloc_0);
				return;
			case 1:
				il.Emit(OpCodes.Stloc_1);
				return;
			case 2:
				il.Emit(OpCodes.Stloc_2);
				return;
			case 3:
				il.Emit(OpCodes.Stloc_3);
				return;
			default:
				if (index <= 255)
				{
					il.Emit(OpCodes.Stloc_S, (byte)index);
					return;
				}
				il.Emit(OpCodes.Stloc, (short)index);
				return;
			}
		}

		// Token: 0x060002E0 RID: 736 RVA: 0x00011500 File Offset: 0x0000F700
		private static void LoadLocalAddress(ILGenerator il, int index)
		{
			if (index < 0 || index >= 32767)
			{
				throw new ArgumentNullException("index");
			}
			if (index <= 255)
			{
				il.Emit(OpCodes.Ldloca_S, (byte)index);
				return;
			}
			il.Emit(OpCodes.Ldloca, (short)index);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x00011554 File Offset: 0x0000F754
		[Obsolete("This method is for internal use only", false)]
		public static void ThrowDataException(Exception ex, int index, IDataReader reader, object value)
		{
			Exception ex3;
			try
			{
				string text = "(n/a)";
				string text2 = "(n/a)";
				if (reader != null && index >= 0 && index < reader.FieldCount)
				{
					text = reader.GetName(index);
					try
					{
						if (value == null || value is DBNull)
						{
							text2 = "<null>";
						}
						else
						{
							text2 = Convert.ToString(value) + " - " + TypeExtensions.GetTypeCode(value.GetType());
						}
					}
					catch (Exception ex2)
					{
						text2 = ex2.Message;
					}
				}
				ex3 = new DataException(string.Format("Error parsing column {0} ({1}={2})", index, text, text2), ex);
			}
			catch
			{
				ex3 = new DataException(ex.Message, ex);
			}
			throw ex3;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0001162C File Offset: 0x0000F82C
		private static void EmitInt32(ILGenerator il, int value)
		{
			switch (value)
			{
			case -1:
				il.Emit(OpCodes.Ldc_I4_M1);
				return;
			case 0:
				il.Emit(OpCodes.Ldc_I4_0);
				return;
			case 1:
				il.Emit(OpCodes.Ldc_I4_1);
				return;
			case 2:
				il.Emit(OpCodes.Ldc_I4_2);
				return;
			case 3:
				il.Emit(OpCodes.Ldc_I4_3);
				return;
			case 4:
				il.Emit(OpCodes.Ldc_I4_4);
				return;
			case 5:
				il.Emit(OpCodes.Ldc_I4_5);
				return;
			case 6:
				il.Emit(OpCodes.Ldc_I4_6);
				return;
			case 7:
				il.Emit(OpCodes.Ldc_I4_7);
				return;
			case 8:
				il.Emit(OpCodes.Ldc_I4_8);
				return;
			default:
				if (value >= -128 && value <= 127)
				{
					il.Emit(OpCodes.Ldc_I4_S, (sbyte)value);
					return;
				}
				il.Emit(OpCodes.Ldc_I4, value);
				return;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x00011714 File Offset: 0x0000F914
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x0001171C File Offset: 0x0000F91C
		public static IEqualityComparer<string> ConnectionStringComparer
		{
			get
			{
				return SqlMapper.connectionStringComparer;
			}
			set
			{
				SqlMapper.connectionStringComparer = value ?? StringComparer.Ordinal;
			}
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x00011730 File Offset: 0x0000F930
		public static SqlMapper.ICustomQueryParameter AsTableValuedParameter(this DataTable table, string typeName = null)
		{
			return new TableValuedParameter(table, typeName);
		}

		// Token: 0x060002E6 RID: 742 RVA: 0x0001173C File Offset: 0x0000F93C
		public static void SetTypeName(this DataTable table, string typeName)
		{
			if (table != null)
			{
				if (string.IsNullOrEmpty(typeName))
				{
					table.ExtendedProperties.Remove("dapper:TypeName");
					return;
				}
				table.ExtendedProperties["dapper:TypeName"] = typeName;
			}
		}

		// Token: 0x060002E7 RID: 743 RVA: 0x00011774 File Offset: 0x0000F974
		public static string GetTypeName(this DataTable table)
		{
			return ((table != null) ? table.ExtendedProperties["dapper:TypeName"] : null) as string;
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x00011798 File Offset: 0x0000F998
		public static SqlMapper.ICustomQueryParameter AsTableValuedParameter(this IEnumerable<SqlDataRecord> list, string typeName = null)
		{
			return new SqlDataRecordListTVPParameter(list, typeName);
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x000117A4 File Offset: 0x0000F9A4
		private static StringBuilder GetStringBuilder()
		{
			StringBuilder stringBuilder = SqlMapper.perThreadStringBuilderCache;
			if (stringBuilder != null)
			{
				SqlMapper.perThreadStringBuilderCache = null;
				stringBuilder.Length = 0;
				return stringBuilder;
			}
			return new StringBuilder();
		}

		// Token: 0x060002EA RID: 746 RVA: 0x000117D8 File Offset: 0x0000F9D8
		private static string __ToStringRecycle(this StringBuilder obj)
		{
			if (obj == null)
			{
				return "";
			}
			string text = obj.ToString();
			if (SqlMapper.perThreadStringBuilderCache == null)
			{
				SqlMapper.perThreadStringBuilderCache = obj;
			}
			return text;
		}

		// Token: 0x060002EB RID: 747 RVA: 0x000117FC File Offset: 0x0000F9FC
		public static IEnumerable<T> Parse<T>(this IDataReader reader)
		{
			if (reader.Read())
			{
				Func<IDataReader, object> deser = SqlMapper.GetDeserializer(typeof(T), reader, 0, -1, false);
				do
				{
					yield return (T)((object)deser(reader));
				}
				while (reader.Read());
				deser = null;
			}
			yield break;
		}

		// Token: 0x060002EC RID: 748 RVA: 0x0001180C File Offset: 0x0000FA0C
		public static IEnumerable<object> Parse(this IDataReader reader, Type type)
		{
			if (reader.Read())
			{
				Func<IDataReader, object> deser = SqlMapper.GetDeserializer(type, reader, 0, -1, false);
				do
				{
					yield return deser(reader);
				}
				while (reader.Read());
				deser = null;
			}
			yield break;
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00011824 File Offset: 0x0000FA24
		[return: Dynamic(new bool[] { false, true })]
		public static IEnumerable<dynamic> Parse(this IDataReader reader)
		{
			if (reader.Read())
			{
				Func<IDataReader, object> deser = SqlMapper.GetDapperRowDeserializer(reader, 0, -1, false);
				do
				{
					yield return deser(reader);
				}
				while (reader.Read());
				deser = null;
			}
			yield break;
		}

		// Token: 0x060002EE RID: 750 RVA: 0x00011834 File Offset: 0x0000FA34
		public static Func<IDataReader, object> GetRowParser(this IDataReader reader, Type type, int startIndex = 0, int length = -1, bool returnNullIfFirstMissing = false)
		{
			return SqlMapper.GetDeserializer(type, reader, startIndex, length, returnNullIfFirstMissing);
		}

		// Token: 0x060002EF RID: 751 RVA: 0x00011844 File Offset: 0x0000FA44
		public static Func<IDataReader, T> GetRowParser<T>(this IDataReader reader, Type concreteType = null, int startIndex = 0, int length = -1, bool returnNullIfFirstMissing = false)
		{
			if (concreteType == null)
			{
				concreteType = typeof(T);
			}
			Func<IDataReader, object> func = SqlMapper.GetDeserializer(concreteType, reader, startIndex, length, returnNullIfFirstMissing);
			if (concreteType.IsValueType())
			{
				return (IDataReader _) => (T)((object)func(_));
			}
			return (Func<IDataReader, T>)func;
		}

		// Token: 0x040000E1 RID: 225
		private static readonly ConcurrentDictionary<SqlMapper.Identity, SqlMapper.CacheInfo> _queryCache = new ConcurrentDictionary<SqlMapper.Identity, SqlMapper.CacheInfo>();

		// Token: 0x040000E2 RID: 226
		private const int COLLECT_PER_ITEMS = 1000;

		// Token: 0x040000E3 RID: 227
		private const int COLLECT_HIT_COUNT_MIN = 0;

		// Token: 0x040000E4 RID: 228
		private static int collect;

		// Token: 0x040000E5 RID: 229
		private static Dictionary<Type, DbType> typeMap;

		// Token: 0x040000E6 RID: 230
		private static Dictionary<Type, SqlMapper.ITypeHandler> typeHandlers;

		// Token: 0x040000E7 RID: 231
		internal const string LinqBinary = "System.Data.Linq.Binary";

		// Token: 0x040000E8 RID: 232
		private const string ObsoleteInternalUsageOnly = "This method is for internal use only";

		// Token: 0x040000E9 RID: 233
		private static readonly int[] ErrTwoRows = new int[2];

		// Token: 0x040000EA RID: 234
		private static readonly int[] ErrZeroRows = new int[0];

		// Token: 0x040000EB RID: 235
		private const CommandBehavior DefaultAllowedCommandBehaviors = (CommandBehavior)(-1);

		// Token: 0x040000EC RID: 236
		private static CommandBehavior allowedCommandBehaviors = (CommandBehavior)(-1);

		// Token: 0x040000ED RID: 237
		private static readonly Regex smellsLikeOleDb = new Regex("(?<![a-z0-9@_])[?@:](?![a-z0-9@_])", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		// Token: 0x040000EE RID: 238
		private static readonly Regex literalTokens = new Regex("(?<![a-z0-9_])\\{=([a-z0-9_]+)\\}", RegexOptions.IgnoreCase | RegexOptions.Multiline | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		// Token: 0x040000EF RID: 239
		private static readonly Regex pseudoPositional = new Regex("\\?([a-z_][a-z0-9_]*)\\?", RegexOptions.IgnoreCase | RegexOptions.Compiled | RegexOptions.CultureInvariant);

		// Token: 0x040000F0 RID: 240
		internal static readonly MethodInfo format = typeof(SqlMapper).GetMethod("Format", BindingFlags.Static | BindingFlags.Public);

		// Token: 0x040000F1 RID: 241
		private static readonly Dictionary<TypeCode, MethodInfo> toStrings = new Type[]
		{
			typeof(bool),
			typeof(sbyte),
			typeof(byte),
			typeof(ushort),
			typeof(short),
			typeof(uint),
			typeof(int),
			typeof(ulong),
			typeof(long),
			typeof(float),
			typeof(double),
			typeof(decimal)
		}.ToDictionary<Type, TypeCode, MethodInfo>((Type x) => TypeExtensions.GetTypeCode(x), (Type x) => x.GetPublicInstanceMethod("ToString", new Type[] { typeof(IFormatProvider) }));

		// Token: 0x040000F2 RID: 242
		private static readonly MethodInfo StringReplace = typeof(string).GetPublicInstanceMethod("Replace", new Type[]
		{
			typeof(string),
			typeof(string)
		});

		// Token: 0x040000F3 RID: 243
		private static readonly MethodInfo InvariantCulture = typeof(CultureInfo).GetProperty("InvariantCulture", BindingFlags.Static | BindingFlags.Public).GetGetMethod();

		// Token: 0x040000F4 RID: 244
		private static readonly MethodInfo enumParse = typeof(Enum).GetMethod("Parse", new Type[]
		{
			typeof(Type),
			typeof(string),
			typeof(bool)
		});

		// Token: 0x040000F5 RID: 245
		private static readonly MethodInfo getItem = (from p in typeof(IDataRecord).GetProperties(BindingFlags.Instance | BindingFlags.Public)
			where p.GetIndexParameters().Any<ParameterInfo>() && p.GetIndexParameters()[0].ParameterType == typeof(int)
			select p.GetGetMethod()).First<MethodInfo>();

		// Token: 0x040000F6 RID: 246
		public static Func<Type, SqlMapper.ITypeMap> TypeMapProvider = (Type type) => new DefaultTypeMap(type);

		// Token: 0x040000F7 RID: 247
		private static readonly Hashtable _typeMaps = new Hashtable();

		// Token: 0x040000F8 RID: 248
		private static IEqualityComparer<string> connectionStringComparer = StringComparer.Ordinal;

		// Token: 0x040000F9 RID: 249
		private const string DataTableTypeNameKey = "dapper:TypeName";

		// Token: 0x040000FA RID: 250
		[ThreadStatic]
		private static StringBuilder perThreadStringBuilderCache;

		// Token: 0x02000099 RID: 153
		private struct AsyncExecState
		{
			// Token: 0x06000413 RID: 1043 RVA: 0x000143F0 File Offset: 0x000125F0
			public AsyncExecState(DbCommand command, Task<int> task)
			{
				this.Command = command;
				this.Task = task;
			}

			// Token: 0x040001EE RID: 494
			public readonly DbCommand Command;

			// Token: 0x040001EF RID: 495
			public readonly Task<int> Task;
		}

		// Token: 0x0200009A RID: 154
		private class CacheInfo
		{
			// Token: 0x170000A3 RID: 163
			// (get) Token: 0x06000414 RID: 1044 RVA: 0x00014400 File Offset: 0x00012600
			// (set) Token: 0x06000415 RID: 1045 RVA: 0x00014408 File Offset: 0x00012608
			public SqlMapper.DeserializerState Deserializer { get; set; }

			// Token: 0x170000A4 RID: 164
			// (get) Token: 0x06000416 RID: 1046 RVA: 0x00014414 File Offset: 0x00012614
			// (set) Token: 0x06000417 RID: 1047 RVA: 0x0001441C File Offset: 0x0001261C
			public Func<IDataReader, object>[] OtherDeserializers { get; set; }

			// Token: 0x170000A5 RID: 165
			// (get) Token: 0x06000418 RID: 1048 RVA: 0x00014428 File Offset: 0x00012628
			// (set) Token: 0x06000419 RID: 1049 RVA: 0x00014430 File Offset: 0x00012630
			public Action<IDbCommand, object> ParamReader { get; set; }

			// Token: 0x0600041A RID: 1050 RVA: 0x0001443C File Offset: 0x0001263C
			public int GetHitCount()
			{
				return Interlocked.CompareExchange(ref this.hitCount, 0, 0);
			}

			// Token: 0x0600041B RID: 1051 RVA: 0x0001444C File Offset: 0x0001264C
			public void RecordHit()
			{
				Interlocked.Increment(ref this.hitCount);
			}

			// Token: 0x040001F3 RID: 499
			private int hitCount;
		}

		// Token: 0x0200009B RID: 155
		[Flags]
		internal enum Row
		{
			// Token: 0x040001F5 RID: 501
			First = 0,
			// Token: 0x040001F6 RID: 502
			FirstOrDefault = 1,
			// Token: 0x040001F7 RID: 503
			Single = 2,
			// Token: 0x040001F8 RID: 504
			SingleOrDefault = 3
		}

		// Token: 0x0200009C RID: 156
		private sealed class DapperRow : IDynamicMetaObjectProvider, IDictionary<string, object>, ICollection<KeyValuePair<string, object>>, IEnumerable<KeyValuePair<string, object>>, IEnumerable
		{
			// Token: 0x0600041D RID: 1053 RVA: 0x00014464 File Offset: 0x00012664
			public DapperRow(SqlMapper.DapperTable table, object[] values)
			{
				if (table == null)
				{
					throw new ArgumentNullException("table");
				}
				if (values == null)
				{
					throw new ArgumentNullException("values");
				}
				this.table = table;
				this.values = values;
			}

			// Token: 0x170000A6 RID: 166
			// (get) Token: 0x0600041E RID: 1054 RVA: 0x0001449C File Offset: 0x0001269C
			int ICollection<KeyValuePair<string, object>>.Count
			{
				get
				{
					int num = 0;
					for (int i = 0; i < this.values.Length; i++)
					{
						if (!(this.values[i] is SqlMapper.DapperRow.DeadValue))
						{
							num++;
						}
					}
					return num;
				}
			}

			// Token: 0x0600041F RID: 1055 RVA: 0x000144DC File Offset: 0x000126DC
			public bool TryGetValue(string name, out object value)
			{
				int num = this.table.IndexOfName(name);
				if (num < 0)
				{
					value = null;
					return false;
				}
				value = ((num < this.values.Length) ? this.values[num] : null);
				if (value is SqlMapper.DapperRow.DeadValue)
				{
					value = null;
					return false;
				}
				return true;
			}

			// Token: 0x06000420 RID: 1056 RVA: 0x00014538 File Offset: 0x00012738
			public override string ToString()
			{
				StringBuilder stringBuilder = SqlMapper.GetStringBuilder().Append("{DapperRow");
				foreach (KeyValuePair<string, object> keyValuePair in this)
				{
					bool value = keyValuePair.Value != null;
					stringBuilder.Append(", ").Append(keyValuePair.Key);
					if (value)
					{
						stringBuilder.Append(" = '").Append(keyValuePair.Value).Append('\'');
					}
					else
					{
						stringBuilder.Append(" = NULL");
					}
				}
				return stringBuilder.Append('}').__ToStringRecycle();
			}

			// Token: 0x06000421 RID: 1057 RVA: 0x000145F4 File Offset: 0x000127F4
			DynamicMetaObject IDynamicMetaObjectProvider.GetMetaObject(Expression parameter)
			{
				return new SqlMapper.DapperRowMetaObject(parameter, BindingRestrictions.Empty, this);
			}

			// Token: 0x06000422 RID: 1058 RVA: 0x00014604 File Offset: 0x00012804
			public IEnumerator<KeyValuePair<string, object>> GetEnumerator()
			{
				string[] names = this.table.FieldNames;
				int num;
				for (int i = 0; i < names.Length; i = num + 1)
				{
					object obj = ((i < this.values.Length) ? this.values[i] : null);
					if (!(obj is SqlMapper.DapperRow.DeadValue))
					{
						yield return new KeyValuePair<string, object>(names[i], obj);
					}
					num = i;
				}
				yield break;
			}

			// Token: 0x06000423 RID: 1059 RVA: 0x00014614 File Offset: 0x00012814
			IEnumerator IEnumerable.GetEnumerator()
			{
				return this.GetEnumerator();
			}

			// Token: 0x06000424 RID: 1060 RVA: 0x0001461C File Offset: 0x0001281C
			void ICollection<KeyValuePair<string, object>>.Add(KeyValuePair<string, object> item)
			{
				((IDictionary<string, object>)this).Add(item.Key, item.Value);
			}

			// Token: 0x06000425 RID: 1061 RVA: 0x00014634 File Offset: 0x00012834
			void ICollection<KeyValuePair<string, object>>.Clear()
			{
				for (int i = 0; i < this.values.Length; i++)
				{
					this.values[i] = SqlMapper.DapperRow.DeadValue.Default;
				}
			}

			// Token: 0x06000426 RID: 1062 RVA: 0x00014668 File Offset: 0x00012868
			bool ICollection<KeyValuePair<string, object>>.Contains(KeyValuePair<string, object> item)
			{
				object obj;
				return this.TryGetValue(item.Key, out obj) && object.Equals(obj, item.Value);
			}

			// Token: 0x06000427 RID: 1063 RVA: 0x0001469C File Offset: 0x0001289C
			void ICollection<KeyValuePair<string, object>>.CopyTo(KeyValuePair<string, object>[] array, int arrayIndex)
			{
				foreach (KeyValuePair<string, object> keyValuePair in this)
				{
					array[arrayIndex++] = keyValuePair;
				}
			}

			// Token: 0x06000428 RID: 1064 RVA: 0x000146F4 File Offset: 0x000128F4
			bool ICollection<KeyValuePair<string, object>>.Remove(KeyValuePair<string, object> item)
			{
				return ((IDictionary<string, object>)this).Remove(item.Key);
			}

			// Token: 0x170000A7 RID: 167
			// (get) Token: 0x06000429 RID: 1065 RVA: 0x00014704 File Offset: 0x00012904
			bool ICollection<KeyValuePair<string, object>>.IsReadOnly
			{
				get
				{
					return false;
				}
			}

			// Token: 0x0600042A RID: 1066 RVA: 0x00014708 File Offset: 0x00012908
			bool IDictionary<string, object>.ContainsKey(string key)
			{
				int num = this.table.IndexOfName(key);
				return num >= 0 && num < this.values.Length && !(this.values[num] is SqlMapper.DapperRow.DeadValue);
			}

			// Token: 0x0600042B RID: 1067 RVA: 0x00014750 File Offset: 0x00012950
			void IDictionary<string, object>.Add(string key, object value)
			{
				this.SetValue(key, value, true);
			}

			// Token: 0x0600042C RID: 1068 RVA: 0x0001475C File Offset: 0x0001295C
			bool IDictionary<string, object>.Remove(string key)
			{
				int num = this.table.IndexOfName(key);
				if (num < 0 || num >= this.values.Length || this.values[num] is SqlMapper.DapperRow.DeadValue)
				{
					return false;
				}
				this.values[num] = SqlMapper.DapperRow.DeadValue.Default;
				return true;
			}

			// Token: 0x170000A8 RID: 168
			object IDictionary<string, object>.this[string key]
			{
				get
				{
					object obj;
					this.TryGetValue(key, out obj);
					return obj;
				}
				set
				{
					this.SetValue(key, value, false);
				}
			}

			// Token: 0x0600042F RID: 1071 RVA: 0x000147DC File Offset: 0x000129DC
			public object SetValue(string key, object value)
			{
				return this.SetValue(key, value, false);
			}

			// Token: 0x06000430 RID: 1072 RVA: 0x000147E8 File Offset: 0x000129E8
			private object SetValue(string key, object value, bool isAdd)
			{
				if (key == null)
				{
					throw new ArgumentNullException("key");
				}
				int num = this.table.IndexOfName(key);
				if (num < 0)
				{
					num = this.table.AddField(key);
				}
				else if (isAdd && num < this.values.Length && !(this.values[num] is SqlMapper.DapperRow.DeadValue))
				{
					throw new ArgumentException("An item with the same key has already been added", "key");
				}
				int num2 = this.values.Length;
				if (num2 <= num)
				{
					Array.Resize<object>(ref this.values, this.table.FieldCount);
					for (int i = num2; i < this.values.Length; i++)
					{
						this.values[i] = SqlMapper.DapperRow.DeadValue.Default;
					}
				}
				this.values[num] = value;
				return value;
			}

			// Token: 0x170000A9 RID: 169
			// (get) Token: 0x06000431 RID: 1073 RVA: 0x000148BC File Offset: 0x00012ABC
			ICollection<string> IDictionary<string, object>.Keys
			{
				get
				{
					return this.Select<KeyValuePair<string, object>, string>((KeyValuePair<string, object> kv) => kv.Key).ToArray<string>();
				}
			}

			// Token: 0x170000AA RID: 170
			// (get) Token: 0x06000432 RID: 1074 RVA: 0x000148EC File Offset: 0x00012AEC
			ICollection<object> IDictionary<string, object>.Values
			{
				get
				{
					return this.Select<KeyValuePair<string, object>, object>((KeyValuePair<string, object> kv) => kv.Value).ToArray<object>();
				}
			}

			// Token: 0x040001F9 RID: 505
			private readonly SqlMapper.DapperTable table;

			// Token: 0x040001FA RID: 506
			private object[] values;

			// Token: 0x020000D1 RID: 209
			private sealed class DeadValue
			{
				// Token: 0x06000544 RID: 1348 RVA: 0x0001A384 File Offset: 0x00018584
				private DeadValue()
				{
				}

				// Token: 0x04000318 RID: 792
				public static readonly SqlMapper.DapperRow.DeadValue Default = new SqlMapper.DapperRow.DeadValue();
			}
		}

		// Token: 0x0200009D RID: 157
		private sealed class DapperRowMetaObject : DynamicMetaObject
		{
			// Token: 0x06000433 RID: 1075 RVA: 0x0001491C File Offset: 0x00012B1C
			public DapperRowMetaObject(Expression expression, BindingRestrictions restrictions)
				: base(expression, restrictions)
			{
			}

			// Token: 0x06000434 RID: 1076 RVA: 0x00014928 File Offset: 0x00012B28
			public DapperRowMetaObject(Expression expression, BindingRestrictions restrictions, object value)
				: base(expression, restrictions, value)
			{
			}

			// Token: 0x06000435 RID: 1077 RVA: 0x00014934 File Offset: 0x00012B34
			private DynamicMetaObject CallMethod(MethodInfo method, Expression[] parameters)
			{
				return new DynamicMetaObject(Expression.Call(Expression.Convert(base.Expression, base.LimitType), method, parameters), BindingRestrictions.GetTypeRestriction(base.Expression, base.LimitType));
			}

			// Token: 0x06000436 RID: 1078 RVA: 0x00014974 File Offset: 0x00012B74
			public override DynamicMetaObject BindGetMember(GetMemberBinder binder)
			{
				Expression[] array = new Expression[] { Expression.Constant(binder.Name) };
				return this.CallMethod(SqlMapper.DapperRowMetaObject.getValueMethod, array);
			}

			// Token: 0x06000437 RID: 1079 RVA: 0x000149A8 File Offset: 0x00012BA8
			public override DynamicMetaObject BindInvokeMember(InvokeMemberBinder binder, DynamicMetaObject[] args)
			{
				Expression[] array = new Expression[] { Expression.Constant(binder.Name) };
				return this.CallMethod(SqlMapper.DapperRowMetaObject.getValueMethod, array);
			}

			// Token: 0x06000438 RID: 1080 RVA: 0x000149DC File Offset: 0x00012BDC
			public override DynamicMetaObject BindSetMember(SetMemberBinder binder, DynamicMetaObject value)
			{
				Expression[] array = new Expression[]
				{
					Expression.Constant(binder.Name),
					value.Expression
				};
				return this.CallMethod(SqlMapper.DapperRowMetaObject.setValueMethod, array);
			}

			// Token: 0x040001FB RID: 507
			private static readonly MethodInfo getValueMethod = typeof(IDictionary<string, object>).GetProperty("Item").GetGetMethod();

			// Token: 0x040001FC RID: 508
			private static readonly MethodInfo setValueMethod = typeof(SqlMapper.DapperRow).GetMethod("SetValue", new Type[]
			{
				typeof(string),
				typeof(object)
			});
		}

		// Token: 0x0200009E RID: 158
		private sealed class DapperTable
		{
			// Token: 0x170000AB RID: 171
			// (get) Token: 0x0600043A RID: 1082 RVA: 0x00014A80 File Offset: 0x00012C80
			internal string[] FieldNames
			{
				get
				{
					return this.fieldNames;
				}
			}

			// Token: 0x0600043B RID: 1083 RVA: 0x00014A88 File Offset: 0x00012C88
			public DapperTable(string[] fieldNames)
			{
				if (fieldNames == null)
				{
					throw new ArgumentNullException("fieldNames");
				}
				this.fieldNames = fieldNames;
				this.fieldNameLookup = new Dictionary<string, int>(fieldNames.Length, StringComparer.Ordinal);
				for (int i = fieldNames.Length - 1; i >= 0; i--)
				{
					string text = fieldNames[i];
					if (text != null)
					{
						this.fieldNameLookup[text] = i;
					}
				}
			}

			// Token: 0x0600043C RID: 1084 RVA: 0x00014AF8 File Offset: 0x00012CF8
			internal int IndexOfName(string name)
			{
				int num;
				if (name == null || !this.fieldNameLookup.TryGetValue(name, out num))
				{
					return -1;
				}
				return num;
			}

			// Token: 0x0600043D RID: 1085 RVA: 0x00014B28 File Offset: 0x00012D28
			internal int AddField(string name)
			{
				if (name == null)
				{
					throw new ArgumentNullException("name");
				}
				if (this.fieldNameLookup.ContainsKey(name))
				{
					throw new InvalidOperationException("Field already exists: " + name);
				}
				int num = this.fieldNames.Length;
				Array.Resize<string>(ref this.fieldNames, num + 1);
				this.fieldNames[num] = name;
				this.fieldNameLookup[name] = num;
				return num;
			}

			// Token: 0x0600043E RID: 1086 RVA: 0x00014BA0 File Offset: 0x00012DA0
			internal bool FieldExists(string key)
			{
				return key != null && this.fieldNameLookup.ContainsKey(key);
			}

			// Token: 0x170000AC RID: 172
			// (get) Token: 0x0600043F RID: 1087 RVA: 0x00014BB8 File Offset: 0x00012DB8
			public int FieldCount
			{
				get
				{
					return this.fieldNames.Length;
				}
			}

			// Token: 0x040001FD RID: 509
			private string[] fieldNames;

			// Token: 0x040001FE RID: 510
			private readonly Dictionary<string, int> fieldNameLookup;
		}

		// Token: 0x0200009F RID: 159
		private struct DeserializerState
		{
			// Token: 0x06000440 RID: 1088 RVA: 0x00014BC4 File Offset: 0x00012DC4
			public DeserializerState(int hash, Func<IDataReader, object> func)
			{
				this.Hash = hash;
				this.Func = func;
			}

			// Token: 0x040001FF RID: 511
			public readonly int Hash;

			// Token: 0x04000200 RID: 512
			public readonly Func<IDataReader, object> Func;
		}

		// Token: 0x020000A0 RID: 160
		private class DontMap
		{
		}

		// Token: 0x020000A1 RID: 161
		public class GridReader : IDisposable
		{
			// Token: 0x06000442 RID: 1090 RVA: 0x00014BDC File Offset: 0x00012DDC
			internal GridReader(IDbCommand command, IDataReader reader, SqlMapper.Identity identity, DynamicParameters dynamicParams, bool addToCache, CancellationToken cancel)
				: this(command, reader, identity, dynamicParams, addToCache)
			{
				this.cancel = cancel;
			}

			// Token: 0x06000443 RID: 1091 RVA: 0x00014BF4 File Offset: 0x00012DF4
			[return: Dynamic(new bool[] { false, false, true })]
			public Task<IEnumerable<dynamic>> ReadAsync(bool buffered = true)
			{
				return this.ReadAsyncImpl<object>(typeof(SqlMapper.DapperRow), buffered);
			}

			// Token: 0x06000444 RID: 1092 RVA: 0x00014C08 File Offset: 0x00012E08
			[return: Dynamic(new bool[] { false, true })]
			public Task<dynamic> ReadFirstAsync()
			{
				return this.ReadRowAsyncImpl<object>(typeof(SqlMapper.DapperRow), SqlMapper.Row.First);
			}

			// Token: 0x06000445 RID: 1093 RVA: 0x00014C1C File Offset: 0x00012E1C
			[return: Dynamic(new bool[] { false, true })]
			public Task<dynamic> ReadFirstOrDefaultAsync()
			{
				return this.ReadRowAsyncImpl<object>(typeof(SqlMapper.DapperRow), SqlMapper.Row.FirstOrDefault);
			}

			// Token: 0x06000446 RID: 1094 RVA: 0x00014C30 File Offset: 0x00012E30
			[return: Dynamic(new bool[] { false, true })]
			public Task<dynamic> ReadSingleAsync()
			{
				return this.ReadRowAsyncImpl<object>(typeof(SqlMapper.DapperRow), SqlMapper.Row.Single);
			}

			// Token: 0x06000447 RID: 1095 RVA: 0x00014C44 File Offset: 0x00012E44
			[return: Dynamic(new bool[] { false, true })]
			public Task<dynamic> ReadSingleOrDefaultAsync()
			{
				return this.ReadRowAsyncImpl<object>(typeof(SqlMapper.DapperRow), SqlMapper.Row.SingleOrDefault);
			}

			// Token: 0x06000448 RID: 1096 RVA: 0x00014C58 File Offset: 0x00012E58
			public Task<IEnumerable<object>> ReadAsync(Type type, bool buffered = true)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadAsyncImpl<object>(type, buffered);
			}

			// Token: 0x06000449 RID: 1097 RVA: 0x00014C7C File Offset: 0x00012E7C
			public Task<object> ReadFirstAsync(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadRowAsyncImpl<object>(type, SqlMapper.Row.First);
			}

			// Token: 0x0600044A RID: 1098 RVA: 0x00014CA0 File Offset: 0x00012EA0
			public Task<object> ReadFirstOrDefaultAsync(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadRowAsyncImpl<object>(type, SqlMapper.Row.FirstOrDefault);
			}

			// Token: 0x0600044B RID: 1099 RVA: 0x00014CC4 File Offset: 0x00012EC4
			public Task<object> ReadSingleAsync(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadRowAsyncImpl<object>(type, SqlMapper.Row.Single);
			}

			// Token: 0x0600044C RID: 1100 RVA: 0x00014CE8 File Offset: 0x00012EE8
			public Task<object> ReadSingleOrDefaultAsync(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadRowAsyncImpl<object>(type, SqlMapper.Row.SingleOrDefault);
			}

			// Token: 0x0600044D RID: 1101 RVA: 0x00014D0C File Offset: 0x00012F0C
			public Task<IEnumerable<T>> ReadAsync<T>(bool buffered = true)
			{
				return this.ReadAsyncImpl<T>(typeof(T), buffered);
			}

			// Token: 0x0600044E RID: 1102 RVA: 0x00014D20 File Offset: 0x00012F20
			public Task<T> ReadFirstAsync<T>()
			{
				return this.ReadRowAsyncImpl<T>(typeof(T), SqlMapper.Row.First);
			}

			// Token: 0x0600044F RID: 1103 RVA: 0x00014D34 File Offset: 0x00012F34
			public Task<T> ReadFirstOrDefaultAsync<T>()
			{
				return this.ReadRowAsyncImpl<T>(typeof(T), SqlMapper.Row.FirstOrDefault);
			}

			// Token: 0x06000450 RID: 1104 RVA: 0x00014D48 File Offset: 0x00012F48
			public Task<T> ReadSingleAsync<T>()
			{
				return this.ReadRowAsyncImpl<T>(typeof(T), SqlMapper.Row.Single);
			}

			// Token: 0x06000451 RID: 1105 RVA: 0x00014D5C File Offset: 0x00012F5C
			public Task<T> ReadSingleOrDefaultAsync<T>()
			{
				return this.ReadRowAsyncImpl<T>(typeof(T), SqlMapper.Row.SingleOrDefault);
			}

			// Token: 0x06000452 RID: 1106 RVA: 0x00014D70 File Offset: 0x00012F70
			private async Task NextResultAsync()
			{
				if (await ((DbDataReader)this.reader).NextResultAsync(this.cancel).ConfigureAwait(false))
				{
					this.readCount++;
					this.gridIndex++;
					this.IsConsumed = false;
				}
				else
				{
					this.reader.Dispose();
					this.reader = null;
					SqlMapper.IParameterCallbacks parameterCallbacks = this.callbacks;
					if (parameterCallbacks != null)
					{
						parameterCallbacks.OnCompleted();
					}
					this.Dispose();
				}
			}

			// Token: 0x06000453 RID: 1107 RVA: 0x00014DBC File Offset: 0x00012FBC
			private Task<IEnumerable<T>> ReadAsyncImpl<T>(Type type, bool buffered)
			{
				if (this.reader == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName, "The reader has been disposed; this can happen after all data has been consumed");
				}
				if (this.IsConsumed)
				{
					throw new InvalidOperationException("Query results must be consumed in the correct order, and each result can only be consumed once");
				}
				SqlMapper.Identity identity = this.identity.ForGrid(type, this.gridIndex);
				SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(identity, null, this.addToCache);
				SqlMapper.DeserializerState deserializer = cacheInfo.Deserializer;
				int columnHash = SqlMapper.GetColumnHash(this.reader, 0, -1);
				if (deserializer.Func == null || deserializer.Hash != columnHash)
				{
					deserializer = new SqlMapper.DeserializerState(columnHash, SqlMapper.GetDeserializer(type, this.reader, 0, -1, false));
					cacheInfo.Deserializer = deserializer;
				}
				this.IsConsumed = true;
				if (buffered && this.reader is DbDataReader)
				{
					return this.ReadBufferedAsync<T>(this.gridIndex, deserializer.Func, identity);
				}
				IEnumerable<T> enumerable = this.ReadDeferred<T>(this.gridIndex, deserializer.Func, identity, type);
				if (buffered)
				{
					enumerable = enumerable.ToList<T>();
				}
				return Task.FromResult<IEnumerable<T>>(enumerable);
			}

			// Token: 0x06000454 RID: 1108 RVA: 0x00014ECC File Offset: 0x000130CC
			private Task<T> ReadRowAsyncImpl<T>(Type type, SqlMapper.Row row)
			{
				DbDataReader dbDataReader = this.reader as DbDataReader;
				if (dbDataReader != null)
				{
					return this.ReadRowAsyncImplViaDbReader<T>(dbDataReader, type, row);
				}
				return Task.FromResult<T>(this.ReadRow<T>(type, row));
			}

			// Token: 0x06000455 RID: 1109 RVA: 0x00014F08 File Offset: 0x00013108
			private async Task<T> ReadRowAsyncImplViaDbReader<T>(DbDataReader reader, Type type, SqlMapper.Row row)
			{
				if (reader == null)
				{
					throw new ObjectDisposedException(this.GetType().FullName, "The reader has been disposed; this can happen after all data has been consumed");
				}
				if (this.IsConsumed)
				{
					throw new InvalidOperationException("Query results must be consumed in the correct order, and each result can only be consumed once");
				}
				this.IsConsumed = true;
				T result = default(T);
				if (await reader.ReadAsync(this.cancel).ConfigureAwait(false) && reader.FieldCount != 0)
				{
					SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(this.identity.ForGrid(type, this.gridIndex), null, this.addToCache);
					SqlMapper.DeserializerState deserializer = cacheInfo.Deserializer;
					int columnHash = SqlMapper.GetColumnHash(reader, 0, -1);
					if (deserializer.Func == null || deserializer.Hash != columnHash)
					{
						deserializer = new SqlMapper.DeserializerState(columnHash, SqlMapper.GetDeserializer(type, reader, 0, -1, false));
						cacheInfo.Deserializer = deserializer;
					}
					result = (T)((object)deserializer.Func(reader));
					bool flag = (row & SqlMapper.Row.Single) > SqlMapper.Row.First;
					if (flag)
					{
						flag = await reader.ReadAsync(this.cancel).ConfigureAwait(false);
					}
					if (flag)
					{
						SqlMapper.ThrowMultipleRows(row);
					}
					while (await reader.ReadAsync(this.cancel).ConfigureAwait(false))
					{
					}
				}
				else if ((row & SqlMapper.Row.FirstOrDefault) == SqlMapper.Row.First)
				{
					SqlMapper.ThrowZeroRows(row);
				}
				await this.NextResultAsync().ConfigureAwait(false);
				return result;
			}

			// Token: 0x06000456 RID: 1110 RVA: 0x00014F6C File Offset: 0x0001316C
			private async Task<IEnumerable<T>> ReadBufferedAsync<T>(int index, Func<IDataReader, object> deserializer, SqlMapper.Identity typedIdentity)
			{
				object obj = null;
				int num = 0;
				IEnumerable<T> enumerable;
				try
				{
					DbDataReader reader = (DbDataReader)this.reader;
					List<T> buffer = new List<T>();
					for (;;)
					{
						bool flag = index == this.gridIndex;
						if (flag)
						{
							flag = await reader.ReadAsync(this.cancel).ConfigureAwait(false);
						}
						if (!flag)
						{
							break;
						}
						buffer.Add((T)((object)deserializer(reader)));
					}
					enumerable = buffer;
					num = 1;
				}
				catch (object obj)
				{
				}
				if (index == this.gridIndex)
				{
					await this.NextResultAsync().ConfigureAwait(false);
				}
				object obj2 = obj;
				if (obj2 != null)
				{
					Exception ex = obj2 as Exception;
					if (ex == null)
					{
						throw obj2;
					}
					ExceptionDispatchInfo.Capture(ex).Throw();
				}
				IEnumerable<T> enumerable2;
				if (num == 1)
				{
					enumerable2 = enumerable;
				}
				else
				{
					obj = null;
					enumerable = null;
				}
				return enumerable2;
			}

			// Token: 0x06000457 RID: 1111 RVA: 0x00014FC8 File Offset: 0x000131C8
			internal GridReader(IDbCommand command, IDataReader reader, SqlMapper.Identity identity, SqlMapper.IParameterCallbacks callbacks, bool addToCache)
			{
				this.Command = command;
				this.reader = reader;
				this.identity = identity;
				this.callbacks = callbacks;
				this.addToCache = addToCache;
			}

			// Token: 0x06000458 RID: 1112 RVA: 0x00014FF8 File Offset: 0x000131F8
			[return: Dynamic(new bool[] { false, true })]
			public IEnumerable<dynamic> Read(bool buffered = true)
			{
				return this.ReadImpl<object>(typeof(SqlMapper.DapperRow), buffered);
			}

			// Token: 0x06000459 RID: 1113 RVA: 0x0001500C File Offset: 0x0001320C
			[return: Dynamic]
			public dynamic ReadFirst()
			{
				return this.ReadRow<object>(typeof(SqlMapper.DapperRow), SqlMapper.Row.First);
			}

			// Token: 0x0600045A RID: 1114 RVA: 0x00015020 File Offset: 0x00013220
			[return: Dynamic]
			public dynamic ReadFirstOrDefault()
			{
				return this.ReadRow<object>(typeof(SqlMapper.DapperRow), SqlMapper.Row.FirstOrDefault);
			}

			// Token: 0x0600045B RID: 1115 RVA: 0x00015034 File Offset: 0x00013234
			[return: Dynamic]
			public dynamic ReadSingle()
			{
				return this.ReadRow<object>(typeof(SqlMapper.DapperRow), SqlMapper.Row.Single);
			}

			// Token: 0x0600045C RID: 1116 RVA: 0x00015048 File Offset: 0x00013248
			[return: Dynamic]
			public dynamic ReadSingleOrDefault()
			{
				return this.ReadRow<object>(typeof(SqlMapper.DapperRow), SqlMapper.Row.SingleOrDefault);
			}

			// Token: 0x0600045D RID: 1117 RVA: 0x0001505C File Offset: 0x0001325C
			public IEnumerable<T> Read<T>(bool buffered = true)
			{
				return this.ReadImpl<T>(typeof(T), buffered);
			}

			// Token: 0x0600045E RID: 1118 RVA: 0x00015070 File Offset: 0x00013270
			public T ReadFirst<T>()
			{
				return this.ReadRow<T>(typeof(T), SqlMapper.Row.First);
			}

			// Token: 0x0600045F RID: 1119 RVA: 0x00015084 File Offset: 0x00013284
			public T ReadFirstOrDefault<T>()
			{
				return this.ReadRow<T>(typeof(T), SqlMapper.Row.FirstOrDefault);
			}

			// Token: 0x06000460 RID: 1120 RVA: 0x00015098 File Offset: 0x00013298
			public T ReadSingle<T>()
			{
				return this.ReadRow<T>(typeof(T), SqlMapper.Row.Single);
			}

			// Token: 0x06000461 RID: 1121 RVA: 0x000150AC File Offset: 0x000132AC
			public T ReadSingleOrDefault<T>()
			{
				return this.ReadRow<T>(typeof(T), SqlMapper.Row.SingleOrDefault);
			}

			// Token: 0x06000462 RID: 1122 RVA: 0x000150C0 File Offset: 0x000132C0
			public IEnumerable<object> Read(Type type, bool buffered = true)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadImpl<object>(type, buffered);
			}

			// Token: 0x06000463 RID: 1123 RVA: 0x000150E4 File Offset: 0x000132E4
			public object ReadFirst(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadRow<object>(type, SqlMapper.Row.First);
			}

			// Token: 0x06000464 RID: 1124 RVA: 0x00015108 File Offset: 0x00013308
			public object ReadFirstOrDefault(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadRow<object>(type, SqlMapper.Row.FirstOrDefault);
			}

			// Token: 0x06000465 RID: 1125 RVA: 0x0001512C File Offset: 0x0001332C
			public object ReadSingle(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadRow<object>(type, SqlMapper.Row.Single);
			}

			// Token: 0x06000466 RID: 1126 RVA: 0x00015150 File Offset: 0x00013350
			public object ReadSingleOrDefault(Type type)
			{
				if (type == null)
				{
					throw new ArgumentNullException("type");
				}
				return this.ReadRow<object>(type, SqlMapper.Row.SingleOrDefault);
			}

			// Token: 0x06000467 RID: 1127 RVA: 0x00015174 File Offset: 0x00013374
			private IEnumerable<T> ReadImpl<T>(Type type, bool buffered)
			{
				if (this.reader == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName, "The reader has been disposed; this can happen after all data has been consumed");
				}
				if (this.IsConsumed)
				{
					throw new InvalidOperationException("Query results must be consumed in the correct order, and each result can only be consumed once");
				}
				SqlMapper.Identity identity = this.identity.ForGrid(type, this.gridIndex);
				SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(identity, null, this.addToCache);
				SqlMapper.DeserializerState deserializer = cacheInfo.Deserializer;
				int columnHash = SqlMapper.GetColumnHash(this.reader, 0, -1);
				if (deserializer.Func == null || deserializer.Hash != columnHash)
				{
					deserializer = new SqlMapper.DeserializerState(columnHash, SqlMapper.GetDeserializer(type, this.reader, 0, -1, false));
					cacheInfo.Deserializer = deserializer;
				}
				this.IsConsumed = true;
				IEnumerable<T> enumerable = this.ReadDeferred<T>(this.gridIndex, deserializer.Func, identity, type);
				if (!buffered)
				{
					return enumerable;
				}
				return enumerable.ToList<T>();
			}

			// Token: 0x06000468 RID: 1128 RVA: 0x00015258 File Offset: 0x00013458
			private T ReadRow<T>(Type type, SqlMapper.Row row)
			{
				if (this.reader == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName, "The reader has been disposed; this can happen after all data has been consumed");
				}
				if (this.IsConsumed)
				{
					throw new InvalidOperationException("Query results must be consumed in the correct order, and each result can only be consumed once");
				}
				this.IsConsumed = true;
				T t = default(T);
				if (this.reader.Read() && this.reader.FieldCount != 0)
				{
					SqlMapper.CacheInfo cacheInfo = SqlMapper.GetCacheInfo(this.identity.ForGrid(type, this.gridIndex), null, this.addToCache);
					SqlMapper.DeserializerState deserializer = cacheInfo.Deserializer;
					int columnHash = SqlMapper.GetColumnHash(this.reader, 0, -1);
					if (deserializer.Func == null || deserializer.Hash != columnHash)
					{
						deserializer = new SqlMapper.DeserializerState(columnHash, SqlMapper.GetDeserializer(type, this.reader, 0, -1, false));
						cacheInfo.Deserializer = deserializer;
					}
					object obj = deserializer.Func(this.reader);
					if (obj == null || obj is T)
					{
						t = (T)((object)obj);
					}
					else
					{
						Type type2 = Nullable.GetUnderlyingType(type) ?? type;
						t = (T)((object)Convert.ChangeType(obj, type2, CultureInfo.InvariantCulture));
					}
					if ((row & SqlMapper.Row.Single) != SqlMapper.Row.First && this.reader.Read())
					{
						SqlMapper.ThrowMultipleRows(row);
					}
					while (this.reader.Read())
					{
					}
				}
				else if ((row & SqlMapper.Row.FirstOrDefault) == SqlMapper.Row.First)
				{
					SqlMapper.ThrowZeroRows(row);
				}
				this.NextResult();
				return t;
			}

			// Token: 0x06000469 RID: 1129 RVA: 0x000153D4 File Offset: 0x000135D4
			private IEnumerable<TReturn> MultiReadInternal<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(Delegate func, string splitOn)
			{
				SqlMapper.Identity identity = this.identity.ForGrid(typeof(TReturn), new Type[]
				{
					typeof(TFirst),
					typeof(TSecond),
					typeof(TThird),
					typeof(TFourth),
					typeof(TFifth),
					typeof(TSixth),
					typeof(TSeventh)
				}, this.gridIndex);
				try
				{
					foreach (TReturn treturn in SqlMapper.MultiMapImpl<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>((IDbConnection)null, default(CommandDefinition), func, splitOn, this.reader, identity, false))
					{
						yield return treturn;
					}
					IEnumerator<TReturn> enumerator = null;
				}
				finally
				{
					this.NextResult();
				}
				yield break;
				yield break;
			}

			// Token: 0x0600046A RID: 1130 RVA: 0x000153F4 File Offset: 0x000135F4
			private IEnumerable<TReturn> MultiReadInternal<TReturn>(Type[] types, Func<object[], TReturn> map, string splitOn)
			{
				SqlMapper.Identity identity = this.identity.ForGrid(typeof(TReturn), types, this.gridIndex);
				try
				{
					foreach (TReturn treturn in SqlMapper.MultiMapImpl<TReturn>((IDbConnection)null, default(CommandDefinition), types, map, splitOn, this.reader, identity, false))
					{
						yield return treturn;
					}
					IEnumerator<TReturn> enumerator = null;
				}
				finally
				{
					this.NextResult();
				}
				yield break;
				yield break;
			}

			// Token: 0x0600046B RID: 1131 RVA: 0x0001541C File Offset: 0x0001361C
			public IEnumerable<TReturn> Read<TFirst, TSecond, TReturn>(Func<TFirst, TSecond, TReturn> func, string splitOn = "id", bool buffered = true)
			{
				IEnumerable<TReturn> enumerable = this.MultiReadInternal<TFirst, TSecond, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(func, splitOn);
				if (!buffered)
				{
					return enumerable;
				}
				return enumerable.ToList<TReturn>();
			}

			// Token: 0x0600046C RID: 1132 RVA: 0x00015448 File Offset: 0x00013648
			public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TReturn>(Func<TFirst, TSecond, TThird, TReturn> func, string splitOn = "id", bool buffered = true)
			{
				IEnumerable<TReturn> enumerable = this.MultiReadInternal<TFirst, TSecond, TThird, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(func, splitOn);
				if (!buffered)
				{
					return enumerable;
				}
				return enumerable.ToList<TReturn>();
			}

			// Token: 0x0600046D RID: 1133 RVA: 0x00015474 File Offset: 0x00013674
			public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TReturn>(Func<TFirst, TSecond, TThird, TFourth, TReturn> func, string splitOn = "id", bool buffered = true)
			{
				IEnumerable<TReturn> enumerable = this.MultiReadInternal<TFirst, TSecond, TThird, TFourth, SqlMapper.DontMap, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(func, splitOn);
				if (!buffered)
				{
					return enumerable;
				}
				return enumerable.ToList<TReturn>();
			}

			// Token: 0x0600046E RID: 1134 RVA: 0x000154A0 File Offset: 0x000136A0
			public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TReturn>(Func<TFirst, TSecond, TThird, TFourth, TFifth, TReturn> func, string splitOn = "id", bool buffered = true)
			{
				IEnumerable<TReturn> enumerable = this.MultiReadInternal<TFirst, TSecond, TThird, TFourth, TFifth, SqlMapper.DontMap, SqlMapper.DontMap, TReturn>(func, splitOn);
				if (!buffered)
				{
					return enumerable;
				}
				return enumerable.ToList<TReturn>();
			}

			// Token: 0x0600046F RID: 1135 RVA: 0x000154CC File Offset: 0x000136CC
			public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn>(Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TReturn> func, string splitOn = "id", bool buffered = true)
			{
				IEnumerable<TReturn> enumerable = this.MultiReadInternal<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, SqlMapper.DontMap, TReturn>(func, splitOn);
				if (!buffered)
				{
					return enumerable;
				}
				return enumerable.ToList<TReturn>();
			}

			// Token: 0x06000470 RID: 1136 RVA: 0x000154F8 File Offset: 0x000136F8
			public IEnumerable<TReturn> Read<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(Func<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn> func, string splitOn = "id", bool buffered = true)
			{
				IEnumerable<TReturn> enumerable = this.MultiReadInternal<TFirst, TSecond, TThird, TFourth, TFifth, TSixth, TSeventh, TReturn>(func, splitOn);
				if (!buffered)
				{
					return enumerable;
				}
				return enumerable.ToList<TReturn>();
			}

			// Token: 0x06000471 RID: 1137 RVA: 0x00015524 File Offset: 0x00013724
			public IEnumerable<TReturn> Read<TReturn>(Type[] types, Func<object[], TReturn> map, string splitOn = "id", bool buffered = true)
			{
				IEnumerable<TReturn> enumerable = this.MultiReadInternal<TReturn>(types, map, splitOn);
				if (!buffered)
				{
					return enumerable;
				}
				return enumerable.ToList<TReturn>();
			}

			// Token: 0x06000472 RID: 1138 RVA: 0x00015550 File Offset: 0x00013750
			private IEnumerable<T> ReadDeferred<T>(int index, Func<IDataReader, object> deserializer, SqlMapper.Identity typedIdentity, Type effectiveType)
			{
				try
				{
					Type convertToType = Nullable.GetUnderlyingType(effectiveType) ?? effectiveType;
					while (index == this.gridIndex && this.reader.Read())
					{
						object val = deserializer(this.reader);
						if (val == null || val is T)
						{
							yield return (T)((object)val);
						}
						else
						{
							yield return (T)((object)Convert.ChangeType(val, convertToType, CultureInfo.InvariantCulture));
						}
						val = null;
					}
					convertToType = null;
				}
				finally
				{
					if (index == this.gridIndex)
					{
						this.NextResult();
					}
				}
				yield break;
				yield break;
			}

			// Token: 0x170000AD RID: 173
			// (get) Token: 0x06000473 RID: 1139 RVA: 0x00015578 File Offset: 0x00013778
			// (set) Token: 0x06000474 RID: 1140 RVA: 0x00015580 File Offset: 0x00013780
			public bool IsConsumed { get; private set; }

			// Token: 0x170000AE RID: 174
			// (get) Token: 0x06000475 RID: 1141 RVA: 0x0001558C File Offset: 0x0001378C
			// (set) Token: 0x06000476 RID: 1142 RVA: 0x00015594 File Offset: 0x00013794
			public IDbCommand Command { get; set; }

			// Token: 0x06000477 RID: 1143 RVA: 0x000155A0 File Offset: 0x000137A0
			private void NextResult()
			{
				if (this.reader.NextResult())
				{
					this.readCount++;
					this.gridIndex++;
					this.IsConsumed = false;
					return;
				}
				this.reader.Dispose();
				this.reader = null;
				SqlMapper.IParameterCallbacks parameterCallbacks = this.callbacks;
				if (parameterCallbacks != null)
				{
					parameterCallbacks.OnCompleted();
				}
				this.Dispose();
			}

			// Token: 0x06000478 RID: 1144 RVA: 0x00015614 File Offset: 0x00013814
			public void Dispose()
			{
				if (this.reader != null)
				{
					if (!this.reader.IsClosed)
					{
						IDbCommand command = this.Command;
						if (command != null)
						{
							command.Cancel();
						}
					}
					this.reader.Dispose();
					this.reader = null;
				}
				if (this.Command != null)
				{
					this.Command.Dispose();
					this.Command = null;
				}
			}

			// Token: 0x04000201 RID: 513
			private CancellationToken cancel;

			// Token: 0x04000202 RID: 514
			private IDataReader reader;

			// Token: 0x04000203 RID: 515
			private SqlMapper.Identity identity;

			// Token: 0x04000204 RID: 516
			private bool addToCache;

			// Token: 0x04000205 RID: 517
			private int gridIndex;

			// Token: 0x04000206 RID: 518
			private int readCount;

			// Token: 0x04000207 RID: 519
			private SqlMapper.IParameterCallbacks callbacks;
		}

		// Token: 0x020000A2 RID: 162
		public interface ICustomQueryParameter
		{
			// Token: 0x06000479 RID: 1145
			void AddParameter(IDbCommand command, string name);
		}

		// Token: 0x020000A3 RID: 163
		public class Identity : IEquatable<SqlMapper.Identity>
		{
			// Token: 0x0600047A RID: 1146 RVA: 0x00015688 File Offset: 0x00013888
			internal SqlMapper.Identity ForGrid(Type primaryType, int gridIndex)
			{
				return new SqlMapper.Identity(this.sql, this.commandType, this.connectionString, primaryType, this.parametersType, null, gridIndex);
			}

			// Token: 0x0600047B RID: 1147 RVA: 0x000156AC File Offset: 0x000138AC
			internal SqlMapper.Identity ForGrid(Type primaryType, Type[] otherTypes, int gridIndex)
			{
				return new SqlMapper.Identity(this.sql, this.commandType, this.connectionString, primaryType, this.parametersType, otherTypes, gridIndex);
			}

			// Token: 0x0600047C RID: 1148 RVA: 0x000156D0 File Offset: 0x000138D0
			public SqlMapper.Identity ForDynamicParameters(Type type)
			{
				return new SqlMapper.Identity(this.sql, this.commandType, this.connectionString, this.type, type, null, -1);
			}

			// Token: 0x0600047D RID: 1149 RVA: 0x000156F4 File Offset: 0x000138F4
			internal Identity(string sql, CommandType? commandType, IDbConnection connection, Type type, Type parametersType, Type[] otherTypes)
				: this(sql, commandType, connection.ConnectionString, type, parametersType, otherTypes, 0)
			{
			}

			// Token: 0x0600047E RID: 1150 RVA: 0x0001571C File Offset: 0x0001391C
			private Identity(string sql, CommandType? commandType, string connectionString, Type type, Type parametersType, Type[] otherTypes, int gridIndex)
			{
				this.sql = sql;
				this.commandType = commandType;
				this.connectionString = connectionString;
				this.type = type;
				this.parametersType = parametersType;
				this.gridIndex = gridIndex;
				this.hashCode = 17;
				this.hashCode = this.hashCode * 23 + commandType.GetHashCode();
				this.hashCode = this.hashCode * 23 + gridIndex.GetHashCode();
				this.hashCode = this.hashCode * 23 + ((sql != null) ? sql.GetHashCode() : 0);
				this.hashCode = this.hashCode * 23 + ((type != null) ? type.GetHashCode() : 0);
				if (otherTypes != null)
				{
					foreach (Type type2 in otherTypes)
					{
						this.hashCode = this.hashCode * 23 + ((type2 != null) ? type2.GetHashCode() : 0);
					}
				}
				this.hashCode = this.hashCode * 23 + ((connectionString == null) ? 0 : SqlMapper.connectionStringComparer.GetHashCode(connectionString));
				this.hashCode = this.hashCode * 23 + ((parametersType != null) ? parametersType.GetHashCode() : 0);
			}

			// Token: 0x0600047F RID: 1151 RVA: 0x00015874 File Offset: 0x00013A74
			public override bool Equals(object obj)
			{
				return this.Equals(obj as SqlMapper.Identity);
			}

			// Token: 0x06000480 RID: 1152 RVA: 0x00015884 File Offset: 0x00013A84
			public override int GetHashCode()
			{
				return this.hashCode;
			}

			// Token: 0x06000481 RID: 1153 RVA: 0x0001588C File Offset: 0x00013A8C
			public bool Equals(SqlMapper.Identity other)
			{
				return other != null && this.gridIndex == other.gridIndex && this.type == other.type && this.sql == other.sql && this.commandType == other.commandType && SqlMapper.connectionStringComparer.Equals(this.connectionString, other.connectionString) && this.parametersType == other.parametersType;
			}

			// Token: 0x0400020A RID: 522
			public readonly string sql;

			// Token: 0x0400020B RID: 523
			public readonly CommandType? commandType;

			// Token: 0x0400020C RID: 524
			public readonly int hashCode;

			// Token: 0x0400020D RID: 525
			public readonly int gridIndex;

			// Token: 0x0400020E RID: 526
			public readonly Type type;

			// Token: 0x0400020F RID: 527
			public readonly string connectionString;

			// Token: 0x04000210 RID: 528
			public readonly Type parametersType;
		}

		// Token: 0x020000A4 RID: 164
		public interface IDynamicParameters
		{
			// Token: 0x06000482 RID: 1154
			void AddParameters(IDbCommand command, SqlMapper.Identity identity);
		}

		// Token: 0x020000A5 RID: 165
		public interface IMemberMap
		{
			// Token: 0x170000AF RID: 175
			// (get) Token: 0x06000483 RID: 1155
			string ColumnName { get; }

			// Token: 0x170000B0 RID: 176
			// (get) Token: 0x06000484 RID: 1156
			Type MemberType { get; }

			// Token: 0x170000B1 RID: 177
			// (get) Token: 0x06000485 RID: 1157
			PropertyInfo Property { get; }

			// Token: 0x170000B2 RID: 178
			// (get) Token: 0x06000486 RID: 1158
			FieldInfo Field { get; }

			// Token: 0x170000B3 RID: 179
			// (get) Token: 0x06000487 RID: 1159
			ParameterInfo Parameter { get; }
		}

		// Token: 0x020000A6 RID: 166
		public interface IParameterCallbacks : SqlMapper.IDynamicParameters
		{
			// Token: 0x06000488 RID: 1160
			void OnCompleted();
		}

		// Token: 0x020000A7 RID: 167
		public interface IParameterLookup : SqlMapper.IDynamicParameters
		{
			// Token: 0x170000B4 RID: 180
			object this[string name] { get; }
		}

		// Token: 0x020000A8 RID: 168
		public interface ITypeHandler
		{
			// Token: 0x0600048A RID: 1162
			void SetValue(IDbDataParameter parameter, object value);

			// Token: 0x0600048B RID: 1163
			object Parse(Type destinationType, object value);
		}

		// Token: 0x020000A9 RID: 169
		public interface ITypeMap
		{
			// Token: 0x0600048C RID: 1164
			ConstructorInfo FindConstructor(string[] names, Type[] types);

			// Token: 0x0600048D RID: 1165
			ConstructorInfo FindExplicitConstructor();

			// Token: 0x0600048E RID: 1166
			SqlMapper.IMemberMap GetConstructorParameter(ConstructorInfo constructor, string columnName);

			// Token: 0x0600048F RID: 1167
			SqlMapper.IMemberMap GetMember(string columnName);
		}

		// Token: 0x020000AA RID: 170
		internal class Link<TKey, TValue> where TKey : class
		{
			// Token: 0x06000490 RID: 1168 RVA: 0x0001594C File Offset: 0x00013B4C
			public static bool TryGet(SqlMapper.Link<TKey, TValue> link, TKey key, out TValue value)
			{
				while (link != null)
				{
					if (key == link.Key)
					{
						value = link.Value;
						return true;
					}
					link = link.Tail;
				}
				value = default(TValue);
				return false;
			}

			// Token: 0x06000491 RID: 1169 RVA: 0x0001598C File Offset: 0x00013B8C
			public static bool TryAdd(ref SqlMapper.Link<TKey, TValue> head, TKey key, ref TValue value)
			{
				TValue tvalue;
				for (;;)
				{
					SqlMapper.Link<TKey, TValue> link = Interlocked.CompareExchange<SqlMapper.Link<TKey, TValue>>(ref head, null, null);
					if (SqlMapper.Link<TKey, TValue>.TryGet(link, key, out tvalue))
					{
						break;
					}
					SqlMapper.Link<TKey, TValue> link2 = new SqlMapper.Link<TKey, TValue>(key, value, link);
					if (Interlocked.CompareExchange<SqlMapper.Link<TKey, TValue>>(ref head, link2, link) == link)
					{
						return true;
					}
				}
				value = tvalue;
				return false;
			}

			// Token: 0x06000492 RID: 1170 RVA: 0x000159E0 File Offset: 0x00013BE0
			private Link(TKey key, TValue value, SqlMapper.Link<TKey, TValue> tail)
			{
				this.Key = key;
				this.Value = value;
				this.Tail = tail;
			}

			// Token: 0x170000B5 RID: 181
			// (get) Token: 0x06000493 RID: 1171 RVA: 0x00015A00 File Offset: 0x00013C00
			public TKey Key { get; }

			// Token: 0x170000B6 RID: 182
			// (get) Token: 0x06000494 RID: 1172 RVA: 0x00015A08 File Offset: 0x00013C08
			public TValue Value { get; }

			// Token: 0x170000B7 RID: 183
			// (get) Token: 0x06000495 RID: 1173 RVA: 0x00015A10 File Offset: 0x00013C10
			public SqlMapper.Link<TKey, TValue> Tail { get; }
		}

		// Token: 0x020000AB RID: 171
		internal struct LiteralToken
		{
			// Token: 0x170000B8 RID: 184
			// (get) Token: 0x06000496 RID: 1174 RVA: 0x00015A18 File Offset: 0x00013C18
			public string Token { get; }

			// Token: 0x170000B9 RID: 185
			// (get) Token: 0x06000497 RID: 1175 RVA: 0x00015A20 File Offset: 0x00013C20
			public string Member { get; }

			// Token: 0x06000498 RID: 1176 RVA: 0x00015A28 File Offset: 0x00013C28
			internal LiteralToken(string token, string member)
			{
				this.Token = token;
				this.Member = member;
			}

			// Token: 0x04000216 RID: 534
			internal static readonly IList<SqlMapper.LiteralToken> None = new SqlMapper.LiteralToken[0];
		}

		// Token: 0x020000AC RID: 172
		public static class Settings
		{
			// Token: 0x0600049A RID: 1178 RVA: 0x00015A48 File Offset: 0x00013C48
			static Settings()
			{
				SqlMapper.Settings.SetDefaults();
			}

			// Token: 0x0600049B RID: 1179 RVA: 0x00015A58 File Offset: 0x00013C58
			public static void SetDefaults()
			{
				SqlMapper.Settings.CommandTimeout = null;
				SqlMapper.Settings.ApplyNullValues = false;
			}

			// Token: 0x170000BA RID: 186
			// (get) Token: 0x0600049C RID: 1180 RVA: 0x00015A80 File Offset: 0x00013C80
			// (set) Token: 0x0600049D RID: 1181 RVA: 0x00015A88 File Offset: 0x00013C88
			public static int? CommandTimeout { get; set; }

			// Token: 0x170000BB RID: 187
			// (get) Token: 0x0600049E RID: 1182 RVA: 0x00015A90 File Offset: 0x00013C90
			// (set) Token: 0x0600049F RID: 1183 RVA: 0x00015A98 File Offset: 0x00013C98
			public static bool ApplyNullValues { get; set; }

			// Token: 0x170000BC RID: 188
			// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00015AA0 File Offset: 0x00013CA0
			// (set) Token: 0x060004A1 RID: 1185 RVA: 0x00015AA8 File Offset: 0x00013CA8
			public static bool PadListExpansions { get; set; }

			// Token: 0x170000BD RID: 189
			// (get) Token: 0x060004A2 RID: 1186 RVA: 0x00015AB0 File Offset: 0x00013CB0
			// (set) Token: 0x060004A3 RID: 1187 RVA: 0x00015AB8 File Offset: 0x00013CB8
			public static int InListStringSplitCount { get; set; } = -1;
		}

		// Token: 0x020000AD RID: 173
		private class TypeDeserializerCache
		{
			// Token: 0x060004A4 RID: 1188 RVA: 0x00015AC0 File Offset: 0x00013CC0
			private TypeDeserializerCache(Type type)
			{
				this.type = type;
			}

			// Token: 0x060004A5 RID: 1189 RVA: 0x00015ADC File Offset: 0x00013CDC
			internal static void Purge(Type type)
			{
				Hashtable hashtable = SqlMapper.TypeDeserializerCache.byType;
				lock (hashtable)
				{
					SqlMapper.TypeDeserializerCache.byType.Remove(type);
				}
			}

			// Token: 0x060004A6 RID: 1190 RVA: 0x00015B28 File Offset: 0x00013D28
			internal static void Purge()
			{
				Hashtable hashtable = SqlMapper.TypeDeserializerCache.byType;
				lock (hashtable)
				{
					SqlMapper.TypeDeserializerCache.byType.Clear();
				}
			}

			// Token: 0x060004A7 RID: 1191 RVA: 0x00015B74 File Offset: 0x00013D74
			internal static Func<IDataReader, object> GetReader(Type type, IDataReader reader, int startBound, int length, bool returnNullIfFirstMissing)
			{
				SqlMapper.TypeDeserializerCache typeDeserializerCache = (SqlMapper.TypeDeserializerCache)SqlMapper.TypeDeserializerCache.byType[type];
				if (typeDeserializerCache == null)
				{
					Hashtable hashtable = SqlMapper.TypeDeserializerCache.byType;
					lock (hashtable)
					{
						typeDeserializerCache = (SqlMapper.TypeDeserializerCache)SqlMapper.TypeDeserializerCache.byType[type];
						if (typeDeserializerCache == null)
						{
							typeDeserializerCache = (SqlMapper.TypeDeserializerCache.byType[type] = new SqlMapper.TypeDeserializerCache(type));
						}
					}
				}
				return typeDeserializerCache.GetReader(reader, startBound, length, returnNullIfFirstMissing);
			}

			// Token: 0x060004A8 RID: 1192 RVA: 0x00015C00 File Offset: 0x00013E00
			private Func<IDataReader, object> GetReader(IDataReader reader, int startBound, int length, bool returnNullIfFirstMissing)
			{
				if (length < 0)
				{
					length = reader.FieldCount - startBound;
				}
				int num = SqlMapper.GetColumnHash(reader, startBound, length);
				if (returnNullIfFirstMissing)
				{
					num *= -27;
				}
				SqlMapper.TypeDeserializerCache.DeserializerKey deserializerKey = new SqlMapper.TypeDeserializerCache.DeserializerKey(num, startBound, length, returnNullIfFirstMissing, reader, false);
				Dictionary<SqlMapper.TypeDeserializerCache.DeserializerKey, Func<IDataReader, object>> dictionary = this.readers;
				Func<IDataReader, object> typeDeserializerImpl;
				lock (dictionary)
				{
					if (this.readers.TryGetValue(deserializerKey, out typeDeserializerImpl))
					{
						return typeDeserializerImpl;
					}
				}
				typeDeserializerImpl = SqlMapper.GetTypeDeserializerImpl(this.type, reader, startBound, length, returnNullIfFirstMissing);
				deserializerKey = new SqlMapper.TypeDeserializerCache.DeserializerKey(num, startBound, length, returnNullIfFirstMissing, reader, true);
				dictionary = this.readers;
				Func<IDataReader, object> func;
				lock (dictionary)
				{
					func = (this.readers[deserializerKey] = typeDeserializerImpl);
				}
				return func;
			}

			// Token: 0x0400021B RID: 539
			private static readonly Hashtable byType = new Hashtable();

			// Token: 0x0400021C RID: 540
			private readonly Type type;

			// Token: 0x0400021D RID: 541
			private Dictionary<SqlMapper.TypeDeserializerCache.DeserializerKey, Func<IDataReader, object>> readers = new Dictionary<SqlMapper.TypeDeserializerCache.DeserializerKey, Func<IDataReader, object>>();

			// Token: 0x020000DA RID: 218
			private struct DeserializerKey : IEquatable<SqlMapper.TypeDeserializerCache.DeserializerKey>
			{
				// Token: 0x06000573 RID: 1395 RVA: 0x0001B4B0 File Offset: 0x000196B0
				public DeserializerKey(int hashCode, int startBound, int length, bool returnNullIfFirstMissing, IDataReader reader, bool copyDown)
				{
					this.hashCode = hashCode;
					this.startBound = startBound;
					this.length = length;
					this.returnNullIfFirstMissing = returnNullIfFirstMissing;
					if (copyDown)
					{
						this.reader = null;
						this.names = new string[length];
						this.types = new Type[length];
						int num = startBound;
						for (int i = 0; i < length; i++)
						{
							this.names[i] = reader.GetName(num);
							this.types[i] = reader.GetFieldType(num++);
						}
						return;
					}
					this.reader = reader;
					this.names = null;
					this.types = null;
				}

				// Token: 0x06000574 RID: 1396 RVA: 0x0001B554 File Offset: 0x00019754
				public override int GetHashCode()
				{
					return this.hashCode;
				}

				// Token: 0x06000575 RID: 1397 RVA: 0x0001B55C File Offset: 0x0001975C
				public override string ToString()
				{
					if (this.names != null)
					{
						return string.Join(", ", this.names);
					}
					if (this.reader != null)
					{
						StringBuilder stringBuilder = new StringBuilder();
						int num = this.startBound;
						for (int i = 0; i < this.length; i++)
						{
							if (i != 0)
							{
								stringBuilder.Append(", ");
							}
							stringBuilder.Append(this.reader.GetName(num++));
						}
						return stringBuilder.ToString();
					}
					return base.ToString();
				}

				// Token: 0x06000576 RID: 1398 RVA: 0x0001B5F8 File Offset: 0x000197F8
				public override bool Equals(object obj)
				{
					return obj is SqlMapper.TypeDeserializerCache.DeserializerKey && this.Equals((SqlMapper.TypeDeserializerCache.DeserializerKey)obj);
				}

				// Token: 0x06000577 RID: 1399 RVA: 0x0001B614 File Offset: 0x00019814
				public bool Equals(SqlMapper.TypeDeserializerCache.DeserializerKey other)
				{
					if (this.hashCode != other.hashCode || this.startBound != other.startBound || this.length != other.length || this.returnNullIfFirstMissing != other.returnNullIfFirstMissing)
					{
						return false;
					}
					int i = 0;
					while (i < this.length)
					{
						string[] array = this.names;
						string text;
						if ((text = ((array != null) ? array[i] : null)) == null)
						{
							IDataReader dataReader = this.reader;
							text = ((dataReader != null) ? dataReader.GetName(this.startBound + i) : null);
						}
						string[] array2 = other.names;
						string text2;
						if ((text2 = ((array2 != null) ? array2[i] : null)) == null)
						{
							IDataReader dataReader2 = other.reader;
							text2 = ((dataReader2 != null) ? dataReader2.GetName(this.startBound + i) : null);
						}
						if (!(text != text2))
						{
							Type[] array3 = this.types;
							Type type;
							if ((type = ((array3 != null) ? array3[i] : null)) == null)
							{
								IDataReader dataReader3 = this.reader;
								type = ((dataReader3 != null) ? dataReader3.GetFieldType(this.startBound + i) : null);
							}
							Type[] array4 = other.types;
							Type type2;
							if ((type2 = ((array4 != null) ? array4[i] : null)) == null)
							{
								IDataReader dataReader4 = other.reader;
								type2 = ((dataReader4 != null) ? dataReader4.GetFieldType(this.startBound + i) : null);
							}
							if (!(type != type2))
							{
								i++;
								continue;
							}
						}
						return false;
					}
					return true;
				}

				// Token: 0x0400035A RID: 858
				private readonly int startBound;

				// Token: 0x0400035B RID: 859
				private readonly int length;

				// Token: 0x0400035C RID: 860
				private readonly bool returnNullIfFirstMissing;

				// Token: 0x0400035D RID: 861
				private readonly IDataReader reader;

				// Token: 0x0400035E RID: 862
				private readonly string[] names;

				// Token: 0x0400035F RID: 863
				private readonly Type[] types;

				// Token: 0x04000360 RID: 864
				private readonly int hashCode;
			}
		}

		// Token: 0x020000AE RID: 174
		public abstract class TypeHandler<T> : SqlMapper.ITypeHandler
		{
			// Token: 0x060004AA RID: 1194
			public abstract void SetValue(IDbDataParameter parameter, T value);

			// Token: 0x060004AB RID: 1195
			public abstract T Parse(object value);

			// Token: 0x060004AC RID: 1196 RVA: 0x00015D04 File Offset: 0x00013F04
			void SqlMapper.ITypeHandler.SetValue(IDbDataParameter parameter, object value)
			{
				if (value is DBNull)
				{
					parameter.Value = value;
					return;
				}
				this.SetValue(parameter, (T)((object)value));
			}

			// Token: 0x060004AD RID: 1197 RVA: 0x00015D28 File Offset: 0x00013F28
			object SqlMapper.ITypeHandler.Parse(Type destinationType, object value)
			{
				return this.Parse(value);
			}
		}

		// Token: 0x020000AF RID: 175
		public abstract class StringTypeHandler<T> : SqlMapper.TypeHandler<T>
		{
			// Token: 0x060004AF RID: 1199
			protected abstract T Parse(string xml);

			// Token: 0x060004B0 RID: 1200
			protected abstract string Format(T xml);

			// Token: 0x060004B1 RID: 1201 RVA: 0x00015D40 File Offset: 0x00013F40
			public override void SetValue(IDbDataParameter parameter, T value)
			{
				parameter.Value = ((value == null) ? DBNull.Value : this.Format(value));
			}

			// Token: 0x060004B2 RID: 1202 RVA: 0x00015D64 File Offset: 0x00013F64
			public override T Parse(object value)
			{
				if (value == null || value is DBNull)
				{
					return default(T);
				}
				return this.Parse((string)value);
			}
		}

		// Token: 0x020000B0 RID: 176
		[Obsolete("This method is for internal use only", false)]
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static class TypeHandlerCache<T>
		{
			// Token: 0x060004B4 RID: 1204 RVA: 0x00015DA4 File Offset: 0x00013FA4
			[Obsolete("This method is for internal use only", true)]
			public static T Parse(object value)
			{
				return (T)((object)SqlMapper.TypeHandlerCache<T>.handler.Parse(typeof(T), value));
			}

			// Token: 0x060004B5 RID: 1205 RVA: 0x00015DC0 File Offset: 0x00013FC0
			[Obsolete("This method is for internal use only", true)]
			public static void SetValue(IDbDataParameter parameter, object value)
			{
				SqlMapper.TypeHandlerCache<T>.handler.SetValue(parameter, value);
			}

			// Token: 0x060004B6 RID: 1206 RVA: 0x00015DD0 File Offset: 0x00013FD0
			internal static void SetHandler(SqlMapper.ITypeHandler handler)
			{
				SqlMapper.TypeHandlerCache<T>.handler = handler;
			}

			// Token: 0x0400021E RID: 542
			private static SqlMapper.ITypeHandler handler;
		}

		// Token: 0x020000B1 RID: 177
		public class UdtTypeHandler : SqlMapper.ITypeHandler
		{
			// Token: 0x060004B7 RID: 1207 RVA: 0x00015DD8 File Offset: 0x00013FD8
			public UdtTypeHandler(string udtTypeName)
			{
				if (string.IsNullOrEmpty(udtTypeName))
				{
					throw new ArgumentException("Cannot be null or empty", udtTypeName);
				}
				this.udtTypeName = udtTypeName;
			}

			// Token: 0x060004B8 RID: 1208 RVA: 0x00015E00 File Offset: 0x00014000
			object SqlMapper.ITypeHandler.Parse(Type destinationType, object value)
			{
				if (!(value is DBNull))
				{
					return value;
				}
				return null;
			}

			// Token: 0x060004B9 RID: 1209 RVA: 0x00015E10 File Offset: 0x00014010
			void SqlMapper.ITypeHandler.SetValue(IDbDataParameter parameter, object value)
			{
				parameter.Value = SqlMapper.SanitizeParameterValue(value);
				if (parameter is SqlParameter && !(value is DBNull))
				{
					((SqlParameter)parameter).SqlDbType = SqlDbType.Udt;
					((SqlParameter)parameter).UdtTypeName = this.udtTypeName;
				}
			}

			// Token: 0x0400021F RID: 543
			private readonly string udtTypeName;
		}
	}
}
