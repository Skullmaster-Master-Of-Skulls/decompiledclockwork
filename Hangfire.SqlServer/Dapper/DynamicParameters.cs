using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Reflection.Emit;

namespace Dapper
{
	// Token: 0x0200003F RID: 63
	internal class DynamicParameters : SqlMapper.IDynamicParameters, SqlMapper.IParameterLookup, SqlMapper.IParameterCallbacks
	{
		// Token: 0x1700007D RID: 125
		object SqlMapper.IParameterLookup.this[string member]
		{
			get
			{
				DynamicParameters.ParamInfo paramInfo;
				if (!this.parameters.TryGetValue(member, out paramInfo))
				{
					return null;
				}
				return paramInfo.Value;
			}
		}

		// Token: 0x0600020E RID: 526 RVA: 0x0000A53C File Offset: 0x0000873C
		public DynamicParameters()
		{
			this.RemoveUnused = true;
		}

		// Token: 0x0600020F RID: 527 RVA: 0x0000A558 File Offset: 0x00008758
		public DynamicParameters(object template)
		{
			this.RemoveUnused = true;
			this.AddDynamicParams(template);
		}

		// Token: 0x06000210 RID: 528 RVA: 0x0000A57C File Offset: 0x0000877C
		public void AddDynamicParams(object param)
		{
			if (param != null)
			{
				DynamicParameters dynamicParameters = param as DynamicParameters;
				if (dynamicParameters == null)
				{
					IEnumerable<KeyValuePair<string, object>> enumerable = param as IEnumerable<KeyValuePair<string, object>>;
					if (enumerable == null)
					{
						this.templates = this.templates ?? new List<object>();
						this.templates.Add(param);
						return;
					}
					using (IEnumerator<KeyValuePair<string, object>> enumerator = enumerable.GetEnumerator())
					{
						while (enumerator.MoveNext())
						{
							KeyValuePair<string, object> keyValuePair = enumerator.Current;
							this.Add(keyValuePair.Key, keyValuePair.Value, null, null, null);
						}
						return;
					}
				}
				if (dynamicParameters.parameters != null)
				{
					foreach (KeyValuePair<string, DynamicParameters.ParamInfo> keyValuePair2 in dynamicParameters.parameters)
					{
						this.parameters.Add(keyValuePair2.Key, keyValuePair2.Value);
					}
				}
				if (dynamicParameters.templates != null)
				{
					this.templates = this.templates ?? new List<object>();
					foreach (object obj in dynamicParameters.templates)
					{
						this.templates.Add(obj);
					}
				}
			}
		}

		// Token: 0x06000211 RID: 529 RVA: 0x0000A71C File Offset: 0x0000891C
		public void Add(string name, object value, DbType? dbType, ParameterDirection? direction, int? size)
		{
			this.parameters[DynamicParameters.Clean(name)] = new DynamicParameters.ParamInfo
			{
				Name = name,
				Value = value,
				ParameterDirection = (direction ?? ParameterDirection.Input),
				DbType = dbType,
				Size = size
			};
		}

		// Token: 0x06000212 RID: 530 RVA: 0x0000A784 File Offset: 0x00008984
		public void Add(string name, object value = null, DbType? dbType = null, ParameterDirection? direction = null, int? size = null, byte? precision = null, byte? scale = null)
		{
			this.parameters[DynamicParameters.Clean(name)] = new DynamicParameters.ParamInfo
			{
				Name = name,
				Value = value,
				ParameterDirection = (direction ?? ParameterDirection.Input),
				DbType = dbType,
				Size = size,
				Precision = precision,
				Scale = scale
			};
		}

		// Token: 0x06000213 RID: 531 RVA: 0x0000A7FC File Offset: 0x000089FC
		private static string Clean(string name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				char c = name[0];
				if (c == ':' || c == '?' || c == '@')
				{
					return name.Substring(1);
				}
			}
			return name;
		}

		// Token: 0x06000214 RID: 532 RVA: 0x0000A844 File Offset: 0x00008A44
		void SqlMapper.IDynamicParameters.AddParameters(IDbCommand command, SqlMapper.Identity identity)
		{
			this.AddParameters(command, identity);
		}

		// Token: 0x1700007E RID: 126
		// (get) Token: 0x06000215 RID: 533 RVA: 0x0000A850 File Offset: 0x00008A50
		// (set) Token: 0x06000216 RID: 534 RVA: 0x0000A858 File Offset: 0x00008A58
		public bool RemoveUnused { get; set; }

		// Token: 0x06000217 RID: 535 RVA: 0x0000A864 File Offset: 0x00008A64
		protected void AddParameters(IDbCommand command, SqlMapper.Identity identity)
		{
			IList<SqlMapper.LiteralToken> literalTokens = SqlMapper.GetLiteralTokens(identity.sql);
			if (this.templates != null)
			{
				foreach (object obj in this.templates)
				{
					SqlMapper.Identity identity2 = identity.ForDynamicParameters(obj.GetType());
					Dictionary<SqlMapper.Identity, Action<IDbCommand, object>> dictionary = DynamicParameters.paramReaderCache;
					Action<IDbCommand, object> action;
					lock (dictionary)
					{
						if (!DynamicParameters.paramReaderCache.TryGetValue(identity2, out action))
						{
							action = SqlMapper.CreateParamInfoGenerator(identity2, true, this.RemoveUnused, literalTokens);
							DynamicParameters.paramReaderCache[identity2] = action;
						}
					}
					action(command, obj);
				}
				foreach (object obj2 in command.Parameters)
				{
					IDbDataParameter dbDataParameter = (IDbDataParameter)obj2;
					if (!this.parameters.ContainsKey(dbDataParameter.ParameterName))
					{
						this.parameters.Add(dbDataParameter.ParameterName, new DynamicParameters.ParamInfo
						{
							AttachedParam = dbDataParameter,
							CameFromTemplate = true,
							DbType = new DbType?(dbDataParameter.DbType),
							Name = dbDataParameter.ParameterName,
							ParameterDirection = dbDataParameter.Direction,
							Size = new int?(dbDataParameter.Size),
							Value = dbDataParameter.Value
						});
					}
				}
				List<Action> list = this.outputCallbacks;
				if (list != null)
				{
					foreach (Action action2 in list)
					{
						action2();
					}
				}
			}
			foreach (DynamicParameters.ParamInfo paramInfo in this.parameters.Values)
			{
				if (!paramInfo.CameFromTemplate)
				{
					DbType? dbType = paramInfo.DbType;
					object value = paramInfo.Value;
					string text = DynamicParameters.Clean(paramInfo.Name);
					bool flag2 = value is SqlMapper.ICustomQueryParameter;
					SqlMapper.ITypeHandler typeHandler = null;
					if (dbType == null && value != null && !flag2)
					{
						dbType = new DbType?(SqlMapper.LookupDbType(value.GetType(), text, true, out typeHandler));
					}
					if (flag2)
					{
						((SqlMapper.ICustomQueryParameter)value).AddParameter(command, text);
					}
					else if (dbType == (DbType)(-1))
					{
						SqlMapper.PackListParameters(command, text, value);
					}
					else
					{
						bool flag3 = !command.Parameters.Contains(text);
						IDbDataParameter dbDataParameter2;
						if (flag3)
						{
							dbDataParameter2 = command.CreateParameter();
							dbDataParameter2.ParameterName = text;
						}
						else
						{
							dbDataParameter2 = (IDbDataParameter)command.Parameters[text];
						}
						dbDataParameter2.Direction = paramInfo.ParameterDirection;
						if (typeHandler == null)
						{
							dbDataParameter2.Value = SqlMapper.SanitizeParameterValue(value);
							if (dbType != null && dbDataParameter2.DbType != dbType)
							{
								dbDataParameter2.DbType = dbType.Value;
							}
							string text2 = value as string;
							if (text2 != null && text2.Length <= 4000)
							{
								dbDataParameter2.Size = 4000;
							}
							if (paramInfo.Size != null)
							{
								dbDataParameter2.Size = paramInfo.Size.Value;
							}
							if (paramInfo.Precision != null)
							{
								dbDataParameter2.Precision = paramInfo.Precision.Value;
							}
							if (paramInfo.Scale != null)
							{
								dbDataParameter2.Scale = paramInfo.Scale.Value;
							}
						}
						else
						{
							if (dbType != null)
							{
								dbDataParameter2.DbType = dbType.Value;
							}
							if (paramInfo.Size != null)
							{
								dbDataParameter2.Size = paramInfo.Size.Value;
							}
							if (paramInfo.Precision != null)
							{
								dbDataParameter2.Precision = paramInfo.Precision.Value;
							}
							if (paramInfo.Scale != null)
							{
								dbDataParameter2.Scale = paramInfo.Scale.Value;
							}
							typeHandler.SetValue(dbDataParameter2, value ?? DBNull.Value);
						}
						if (flag3)
						{
							command.Parameters.Add(dbDataParameter2);
						}
						paramInfo.AttachedParam = dbDataParameter2;
					}
				}
			}
			if (literalTokens.Count != 0)
			{
				SqlMapper.ReplaceLiterals(this, command, literalTokens);
			}
		}

		// Token: 0x1700007F RID: 127
		// (get) Token: 0x06000218 RID: 536 RVA: 0x0000AE04 File Offset: 0x00009004
		public IEnumerable<string> ParameterNames
		{
			get
			{
				return this.parameters.Select<KeyValuePair<string, DynamicParameters.ParamInfo>, string>((KeyValuePair<string, DynamicParameters.ParamInfo> p) => p.Key);
			}
		}

		// Token: 0x06000219 RID: 537 RVA: 0x0000AE34 File Offset: 0x00009034
		public T Get<T>(string name)
		{
			DynamicParameters.ParamInfo paramInfo = this.parameters[DynamicParameters.Clean(name)];
			IDbDataParameter attachedParam = paramInfo.AttachedParam;
			object obj = ((attachedParam == null) ? paramInfo.Value : attachedParam.Value);
			if (obj != DBNull.Value)
			{
				return (T)((object)obj);
			}
			if (default(T) != null)
			{
				throw new ApplicationException("Attempting to cast a DBNull to a non nullable type! Note that out/return parameters will not have updated values until the data stream completes (after the 'foreach' for Query(..., buffered: false), or after the GridReader has been disposed for QueryMultiple)");
			}
			return default(T);
		}

		// Token: 0x0600021A RID: 538 RVA: 0x0000AEB0 File Offset: 0x000090B0
		public DynamicParameters Output<T>(T target, Expression<Func<T, object>> expression, DbType? dbType = null, int? size = null)
		{
			string failMessage = "Expression must be a property/field chain off of a(n) {0} instance";
			failMessage = string.Format(failMessage, typeof(T).Name);
			Action action = delegate
			{
				throw new InvalidOperationException(failMessage);
			};
			MemberExpression lastMemberAccess = expression.Body as MemberExpression;
			if (lastMemberAccess == null || (!(lastMemberAccess.Member is PropertyInfo) && !(lastMemberAccess.Member is FieldInfo)))
			{
				if (expression.Body.NodeType == ExpressionType.Convert && expression.Body.Type == typeof(object) && ((UnaryExpression)expression.Body).Operand is MemberExpression)
				{
					lastMemberAccess = (MemberExpression)((UnaryExpression)expression.Body).Operand;
				}
				else
				{
					action();
				}
			}
			MemberExpression memberExpression = lastMemberAccess;
			List<string> list = new List<string>();
			List<MemberExpression> list2 = new List<MemberExpression>();
			do
			{
				list.Insert(0, (memberExpression != null) ? memberExpression.Member.Name : null);
				list2.Insert(0, memberExpression);
				ParameterExpression parameterExpression = ((memberExpression != null) ? memberExpression.Expression : null) as ParameterExpression;
				memberExpression = ((memberExpression != null) ? memberExpression.Expression : null) as MemberExpression;
				if (parameterExpression != null && parameterExpression.Type == typeof(T))
				{
					break;
				}
				if (memberExpression == null || (!(memberExpression.Member is PropertyInfo) && !(memberExpression.Member is FieldInfo)))
				{
					action();
				}
			}
			while (memberExpression != null);
			string dynamicParamName = string.Join(string.Empty, list.ToArray());
			string text = string.Join("|", list.ToArray());
			Hashtable cache = DynamicParameters.CachedOutputSetters<T>.Cache;
			Action<object, DynamicParameters> setter = (Action<object, DynamicParameters>)cache[text];
			if (setter == null)
			{
				DynamicMethod dynamicMethod = new DynamicMethod("ExpressionParam" + Guid.NewGuid().ToString(), null, new Type[]
				{
					typeof(object),
					base.GetType()
				}, true);
				ILGenerator ilgenerator = dynamicMethod.GetILGenerator();
				ilgenerator.Emit(OpCodes.Ldarg_0);
				ilgenerator.Emit(OpCodes.Castclass, typeof(T));
				for (int i = 0; i < list2.Count - 1; i++)
				{
					MemberInfo member = list2[0].Member;
					if (member is PropertyInfo)
					{
						MethodInfo getMethod = ((PropertyInfo)member).GetGetMethod(true);
						ilgenerator.Emit(OpCodes.Callvirt, getMethod);
					}
					else
					{
						ilgenerator.Emit(OpCodes.Ldfld, (FieldInfo)member);
					}
				}
				MethodInfo methodInfo = base.GetType().GetMethod("Get", new Type[] { typeof(string) }).MakeGenericMethod(new Type[] { lastMemberAccess.Type });
				ilgenerator.Emit(OpCodes.Ldarg_1);
				ilgenerator.Emit(OpCodes.Ldstr, dynamicParamName);
				ilgenerator.Emit(OpCodes.Callvirt, methodInfo);
				MemberInfo member2 = lastMemberAccess.Member;
				if (member2 is PropertyInfo)
				{
					MethodInfo setMethod = ((PropertyInfo)member2).GetSetMethod(true);
					ilgenerator.Emit(OpCodes.Callvirt, setMethod);
				}
				else
				{
					ilgenerator.Emit(OpCodes.Stfld, (FieldInfo)member2);
				}
				ilgenerator.Emit(OpCodes.Ret);
				setter = (Action<object, DynamicParameters>)dynamicMethod.CreateDelegate(typeof(Action<object, DynamicParameters>));
				Hashtable hashtable = cache;
				lock (hashtable)
				{
					cache[text] = setter;
				}
			}
			List<Action> list3;
			if ((list3 = this.outputCallbacks) == null)
			{
				list3 = (this.outputCallbacks = new List<Action>());
			}
			list3.Add(delegate
			{
				MemberExpression lastMemberAccess2 = lastMemberAccess;
				Type type = ((lastMemberAccess2 != null) ? lastMemberAccess2.Type : null);
				int num = ((size == null && type == typeof(string)) ? 4000 : (size ?? 0));
				DynamicParameters.ParamInfo paramInfo;
				if (this.parameters.TryGetValue(dynamicParamName, out paramInfo))
				{
					paramInfo.ParameterDirection = (paramInfo.AttachedParam.Direction = ParameterDirection.InputOutput);
					if (paramInfo.AttachedParam.Size == 0)
					{
						paramInfo.Size = new int?(paramInfo.AttachedParam.Size = num);
					}
				}
				else
				{
					SqlMapper.ITypeHandler typeHandler;
					dbType = ((dbType == null) ? new DbType?(SqlMapper.LookupDbType(type, (type != null) ? type.Name : null, true, out typeHandler)) : dbType);
					this.Add(dynamicParamName, expression.Compile()(target), null, new ParameterDirection?(ParameterDirection.InputOutput), new int?(num));
				}
				paramInfo = this.parameters[dynamicParamName];
				paramInfo.OutputCallback = setter;
				paramInfo.OutputTarget = target;
			});
			return this;
		}

		// Token: 0x0600021B RID: 539 RVA: 0x0000B328 File Offset: 0x00009528
		void SqlMapper.IParameterCallbacks.OnCompleted()
		{
			foreach (DynamicParameters.ParamInfo paramInfo in this.parameters.Select<KeyValuePair<string, DynamicParameters.ParamInfo>, DynamicParameters.ParamInfo>((KeyValuePair<string, DynamicParameters.ParamInfo> p) => p.Value))
			{
				Action<object, DynamicParameters> outputCallback = paramInfo.OutputCallback;
				if (outputCallback != null)
				{
					outputCallback(paramInfo.OutputTarget, this);
				}
			}
		}

		// Token: 0x040000D0 RID: 208
		internal const DbType EnumerableMultiParameter = (DbType)(-1);

		// Token: 0x040000D1 RID: 209
		private static Dictionary<SqlMapper.Identity, Action<IDbCommand, object>> paramReaderCache = new Dictionary<SqlMapper.Identity, Action<IDbCommand, object>>();

		// Token: 0x040000D2 RID: 210
		private Dictionary<string, DynamicParameters.ParamInfo> parameters = new Dictionary<string, DynamicParameters.ParamInfo>();

		// Token: 0x040000D3 RID: 211
		private List<object> templates;

		// Token: 0x040000D5 RID: 213
		private List<Action> outputCallbacks;

		// Token: 0x02000095 RID: 149
		internal static class CachedOutputSetters<T>
		{
			// Token: 0x040001D6 RID: 470
			public static readonly Hashtable Cache = new Hashtable();
		}

		// Token: 0x02000096 RID: 150
		private sealed class ParamInfo
		{
			// Token: 0x17000098 RID: 152
			// (get) Token: 0x060003F5 RID: 1013 RVA: 0x00014134 File Offset: 0x00012334
			// (set) Token: 0x060003F6 RID: 1014 RVA: 0x0001413C File Offset: 0x0001233C
			public string Name { get; set; }

			// Token: 0x17000099 RID: 153
			// (get) Token: 0x060003F7 RID: 1015 RVA: 0x00014148 File Offset: 0x00012348
			// (set) Token: 0x060003F8 RID: 1016 RVA: 0x00014150 File Offset: 0x00012350
			public object Value { get; set; }

			// Token: 0x1700009A RID: 154
			// (get) Token: 0x060003F9 RID: 1017 RVA: 0x0001415C File Offset: 0x0001235C
			// (set) Token: 0x060003FA RID: 1018 RVA: 0x00014164 File Offset: 0x00012364
			public ParameterDirection ParameterDirection { get; set; }

			// Token: 0x1700009B RID: 155
			// (get) Token: 0x060003FB RID: 1019 RVA: 0x00014170 File Offset: 0x00012370
			// (set) Token: 0x060003FC RID: 1020 RVA: 0x00014178 File Offset: 0x00012378
			public DbType? DbType { get; set; }

			// Token: 0x1700009C RID: 156
			// (get) Token: 0x060003FD RID: 1021 RVA: 0x00014184 File Offset: 0x00012384
			// (set) Token: 0x060003FE RID: 1022 RVA: 0x0001418C File Offset: 0x0001238C
			public int? Size { get; set; }

			// Token: 0x1700009D RID: 157
			// (get) Token: 0x060003FF RID: 1023 RVA: 0x00014198 File Offset: 0x00012398
			// (set) Token: 0x06000400 RID: 1024 RVA: 0x000141A0 File Offset: 0x000123A0
			public IDbDataParameter AttachedParam { get; set; }

			// Token: 0x1700009E RID: 158
			// (get) Token: 0x06000401 RID: 1025 RVA: 0x000141AC File Offset: 0x000123AC
			// (set) Token: 0x06000402 RID: 1026 RVA: 0x000141B4 File Offset: 0x000123B4
			internal Action<object, DynamicParameters> OutputCallback { get; set; }

			// Token: 0x1700009F RID: 159
			// (get) Token: 0x06000403 RID: 1027 RVA: 0x000141C0 File Offset: 0x000123C0
			// (set) Token: 0x06000404 RID: 1028 RVA: 0x000141C8 File Offset: 0x000123C8
			internal object OutputTarget { get; set; }

			// Token: 0x170000A0 RID: 160
			// (get) Token: 0x06000405 RID: 1029 RVA: 0x000141D4 File Offset: 0x000123D4
			// (set) Token: 0x06000406 RID: 1030 RVA: 0x000141DC File Offset: 0x000123DC
			internal bool CameFromTemplate { get; set; }

			// Token: 0x170000A1 RID: 161
			// (get) Token: 0x06000407 RID: 1031 RVA: 0x000141E8 File Offset: 0x000123E8
			// (set) Token: 0x06000408 RID: 1032 RVA: 0x000141F0 File Offset: 0x000123F0
			public byte? Precision { get; set; }

			// Token: 0x170000A2 RID: 162
			// (get) Token: 0x06000409 RID: 1033 RVA: 0x000141FC File Offset: 0x000123FC
			// (set) Token: 0x0600040A RID: 1034 RVA: 0x00014204 File Offset: 0x00012404
			public byte? Scale { get; set; }
		}
	}
}
