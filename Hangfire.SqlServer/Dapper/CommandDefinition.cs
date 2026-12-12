using System;
using System.Data;
using System.Reflection;
using System.Reflection.Emit;
using System.Threading;

namespace Dapper
{
	// Token: 0x02000039 RID: 57
	internal struct CommandDefinition
	{
		// Token: 0x060001DD RID: 477 RVA: 0x00009954 File Offset: 0x00007B54
		internal static CommandDefinition ForCallback(object parameters)
		{
			if (parameters is DynamicParameters)
			{
				return new CommandDefinition(parameters);
			}
			return default(CommandDefinition);
		}

		// Token: 0x060001DE RID: 478 RVA: 0x00009980 File Offset: 0x00007B80
		internal void OnCompleted()
		{
			SqlMapper.IParameterCallbacks parameterCallbacks = this.Parameters as SqlMapper.IParameterCallbacks;
			if (parameterCallbacks == null)
			{
				return;
			}
			parameterCallbacks.OnCompleted();
		}

		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001DF RID: 479 RVA: 0x0000999C File Offset: 0x00007B9C
		public string CommandText { get; }

		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001E0 RID: 480 RVA: 0x000099A4 File Offset: 0x00007BA4
		public object Parameters { get; }

		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001E1 RID: 481 RVA: 0x000099AC File Offset: 0x00007BAC
		public IDbTransaction Transaction { get; }

		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001E2 RID: 482 RVA: 0x000099B4 File Offset: 0x00007BB4
		public int? CommandTimeout { get; }

		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001E3 RID: 483 RVA: 0x000099BC File Offset: 0x00007BBC
		public CommandType? CommandType { get; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001E4 RID: 484 RVA: 0x000099C4 File Offset: 0x00007BC4
		public bool Buffered
		{
			get
			{
				return (this.Flags & CommandFlags.Buffered) > CommandFlags.None;
			}
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001E5 RID: 485 RVA: 0x000099D4 File Offset: 0x00007BD4
		internal bool AddToCache
		{
			get
			{
				return (this.Flags & CommandFlags.NoCache) == CommandFlags.None;
			}
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x060001E6 RID: 486 RVA: 0x000099E4 File Offset: 0x00007BE4
		public CommandFlags Flags { get; }

		// Token: 0x17000074 RID: 116
		// (get) Token: 0x060001E7 RID: 487 RVA: 0x000099EC File Offset: 0x00007BEC
		public bool Pipelined
		{
			get
			{
				return (this.Flags & CommandFlags.Pipelined) > CommandFlags.None;
			}
		}

		// Token: 0x060001E8 RID: 488 RVA: 0x000099FC File Offset: 0x00007BFC
		public CommandDefinition(string commandText, object parameters = null, IDbTransaction transaction = null, int? commandTimeout = null, CommandType? commandType = null, CommandFlags flags = CommandFlags.Buffered, CancellationToken cancellationToken = default(CancellationToken))
		{
			this.CommandText = commandText;
			this.Parameters = parameters;
			this.Transaction = transaction;
			this.CommandTimeout = commandTimeout;
			this.CommandType = commandType;
			this.Flags = flags;
			this.CancellationToken = cancellationToken;
		}

		// Token: 0x060001E9 RID: 489 RVA: 0x00009A34 File Offset: 0x00007C34
		private CommandDefinition(object parameters)
		{
			this = default(CommandDefinition);
			this.Parameters = parameters;
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x060001EA RID: 490 RVA: 0x00009A44 File Offset: 0x00007C44
		public CancellationToken CancellationToken { get; }

		// Token: 0x060001EB RID: 491 RVA: 0x00009A4C File Offset: 0x00007C4C
		internal IDbCommand SetupCommand(IDbConnection cnn, Action<IDbCommand, object> paramReader)
		{
			IDbCommand dbCommand = cnn.CreateCommand();
			Action<IDbCommand> init = CommandDefinition.GetInit(dbCommand.GetType());
			if (init != null)
			{
				init(dbCommand);
			}
			if (this.Transaction != null)
			{
				dbCommand.Transaction = this.Transaction;
			}
			dbCommand.CommandText = this.CommandText;
			if (this.CommandTimeout != null)
			{
				dbCommand.CommandTimeout = this.CommandTimeout.Value;
			}
			else if (SqlMapper.Settings.CommandTimeout != null)
			{
				dbCommand.CommandTimeout = SqlMapper.Settings.CommandTimeout.Value;
			}
			if (this.CommandType != null)
			{
				dbCommand.CommandType = this.CommandType.Value;
			}
			if (paramReader != null)
			{
				paramReader(dbCommand, this.Parameters);
			}
			return dbCommand;
		}

		// Token: 0x060001EC RID: 492 RVA: 0x00009B30 File Offset: 0x00007D30
		private static Action<IDbCommand> GetInit(Type commandType)
		{
			if (commandType == null)
			{
				return null;
			}
			Action<IDbCommand> action;
			if (SqlMapper.Link<Type, Action<IDbCommand>>.TryGet(CommandDefinition.commandInitCache, commandType, out action))
			{
				return action;
			}
			MethodInfo basicPropertySetter = CommandDefinition.GetBasicPropertySetter(commandType, "BindByName", typeof(bool));
			MethodInfo basicPropertySetter2 = CommandDefinition.GetBasicPropertySetter(commandType, "InitialLONGFetchSize", typeof(int));
			action = null;
			if (basicPropertySetter != null || basicPropertySetter2 != null)
			{
				DynamicMethod dynamicMethod = new DynamicMethod(commandType.Name + "_init", null, new Type[] { typeof(IDbCommand) });
				ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
				if (basicPropertySetter != null)
				{
					ilgenerator.Emit(OpCodes.Ldarg_0);
					ilgenerator.Emit(OpCodes.Castclass, commandType);
					ilgenerator.Emit(OpCodes.Ldc_I4_1);
					ilgenerator.EmitCall(OpCodes.Callvirt, basicPropertySetter, null);
				}
				if (basicPropertySetter2 != null)
				{
					ilgenerator.Emit(OpCodes.Ldarg_0);
					ilgenerator.Emit(OpCodes.Castclass, commandType);
					ilgenerator.Emit(OpCodes.Ldc_I4_M1);
					ilgenerator.EmitCall(OpCodes.Callvirt, basicPropertySetter2, null);
				}
				ilgenerator.Emit(OpCodes.Ret);
				action = (Action<IDbCommand>)dynamicMethod.CreateDelegate(typeof(Action<IDbCommand>));
			}
			SqlMapper.Link<Type, Action<IDbCommand>>.TryAdd(ref CommandDefinition.commandInitCache, commandType, ref action);
			return action;
		}

		// Token: 0x060001ED RID: 493 RVA: 0x00009C80 File Offset: 0x00007E80
		private static MethodInfo GetBasicPropertySetter(Type declaringType, string name, Type expectedType)
		{
			PropertyInfo property = declaringType.GetProperty(name, BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.CanWrite && property.PropertyType == expectedType && property.GetIndexParameters().Length == 0)
			{
				return property.GetSetMethod();
			}
			return null;
		}

		// Token: 0x040000BE RID: 190
		private static SqlMapper.Link<Type, Action<IDbCommand>> commandInitCache;
	}
}
