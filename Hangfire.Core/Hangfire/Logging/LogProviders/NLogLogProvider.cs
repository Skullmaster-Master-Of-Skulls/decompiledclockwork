using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;

namespace Hangfire.Logging.LogProviders
{
	// Token: 0x0200011F RID: 287
	public class NLogLogProvider : ILogProvider
	{
		// Token: 0x06000754 RID: 1876 RVA: 0x00017F34 File Offset: 0x00016134
		public NLogLogProvider()
		{
			if (!NLogLogProvider.IsLoggerAvailable())
			{
				throw new InvalidOperationException("NLog.LogManager not found");
			}
			this._getLoggerByNameDelegate = NLogLogProvider.GetGetLoggerMethodCall();
		}

		// Token: 0x17000227 RID: 551
		// (get) Token: 0x06000755 RID: 1877 RVA: 0x00017F5C File Offset: 0x0001615C
		// (set) Token: 0x06000756 RID: 1878 RVA: 0x00017F64 File Offset: 0x00016164
		public static bool ProviderIsAvailableOverride
		{
			get
			{
				return NLogLogProvider._providerIsAvailableOverride;
			}
			set
			{
				NLogLogProvider._providerIsAvailableOverride = value;
			}
		}

		// Token: 0x06000757 RID: 1879 RVA: 0x00017F6C File Offset: 0x0001616C
		public ILog GetLogger(string name)
		{
			return new NLogLogProvider.NLogLogger(this._getLoggerByNameDelegate(name));
		}

		// Token: 0x06000758 RID: 1880 RVA: 0x00017F80 File Offset: 0x00016180
		public static bool IsLoggerAvailable()
		{
			return NLogLogProvider.ProviderIsAvailableOverride && NLogLogProvider.GetLogManagerType() != null;
		}

		// Token: 0x06000759 RID: 1881 RVA: 0x00017F9C File Offset: 0x0001619C
		private static Type GetLogManagerType()
		{
			return Type.GetType("NLog.LogManager, NLog");
		}

		// Token: 0x0600075A RID: 1882 RVA: 0x00017FA8 File Offset: 0x000161A8
		private static Func<string, object> GetGetLoggerMethodCall()
		{
			MethodInfo runtimeMethod = NLogLogProvider.GetLogManagerType().GetRuntimeMethod("GetLogger", new Type[] { typeof(string) });
			ParameterExpression parameterExpression;
			return Expression.Lambda<Func<string, object>>(Expression.Call(null, runtimeMethod, new Expression[] { parameterExpression }), new ParameterExpression[] { parameterExpression }).Compile();
		}

		// Token: 0x04000241 RID: 577
		private readonly Func<string, object> _getLoggerByNameDelegate;

		// Token: 0x04000242 RID: 578
		private static bool _providerIsAvailableOverride = true;

		// Token: 0x020001E1 RID: 481
		internal class NLogLogger : ILog
		{
			// Token: 0x06000C6F RID: 3183 RVA: 0x00025B58 File Offset: 0x00023D58
			internal NLogLogger(dynamic logger)
			{
				this._logger = logger;
			}

			// Token: 0x06000C70 RID: 3184 RVA: 0x00025B68 File Offset: 0x00023D68
			public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				if (messageFunc == null)
				{
					return this.IsLogLevelEnable(logLevel);
				}
				if (exception != null)
				{
					return this.LogException(logLevel, messageFunc, exception);
				}
				switch (logLevel)
				{
				case LogLevel.Debug:
				{
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__1 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__1 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target = NLogLogProvider.NLogLogger.<>o__2.<>p__1.Target;
					CallSite <>p__ = NLogLogProvider.NLogLogger.<>o__2.<>p__1;
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__0 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsDebugEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target(<>p__, NLogLogProvider.NLogLogger.<>o__2.<>p__0.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__0, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__2.<>p__2 == null)
						{
							NLogLogProvider.NLogLogger.<>o__2.<>p__2 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Debug", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__2.<>p__2.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__2, this._logger, messageFunc());
						return true;
					}
					break;
				}
				case LogLevel.Info:
				{
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__4 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__4 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target2 = NLogLogProvider.NLogLogger.<>o__2.<>p__4.Target;
					CallSite <>p__2 = NLogLogProvider.NLogLogger.<>o__2.<>p__4;
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__3 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__3 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsInfoEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target2(<>p__2, NLogLogProvider.NLogLogger.<>o__2.<>p__3.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__3, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__2.<>p__5 == null)
						{
							NLogLogProvider.NLogLogger.<>o__2.<>p__5 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Info", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__2.<>p__5.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__5, this._logger, messageFunc());
						return true;
					}
					break;
				}
				case LogLevel.Warn:
				{
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__7 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__7 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target3 = NLogLogProvider.NLogLogger.<>o__2.<>p__7.Target;
					CallSite <>p__3 = NLogLogProvider.NLogLogger.<>o__2.<>p__7;
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__6 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__6 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsWarnEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target3(<>p__3, NLogLogProvider.NLogLogger.<>o__2.<>p__6.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__6, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__2.<>p__8 == null)
						{
							NLogLogProvider.NLogLogger.<>o__2.<>p__8 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Warn", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__2.<>p__8.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__8, this._logger, messageFunc());
						return true;
					}
					break;
				}
				case LogLevel.Error:
				{
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__10 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__10 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target4 = NLogLogProvider.NLogLogger.<>o__2.<>p__10.Target;
					CallSite <>p__4 = NLogLogProvider.NLogLogger.<>o__2.<>p__10;
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__9 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__9 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsErrorEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target4(<>p__4, NLogLogProvider.NLogLogger.<>o__2.<>p__9.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__9, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__2.<>p__11 == null)
						{
							NLogLogProvider.NLogLogger.<>o__2.<>p__11 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Error", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__2.<>p__11.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__11, this._logger, messageFunc());
						return true;
					}
					break;
				}
				case LogLevel.Fatal:
				{
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__13 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__13 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target5 = NLogLogProvider.NLogLogger.<>o__2.<>p__13.Target;
					CallSite <>p__5 = NLogLogProvider.NLogLogger.<>o__2.<>p__13;
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__12 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__12 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsFatalEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target5(<>p__5, NLogLogProvider.NLogLogger.<>o__2.<>p__12.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__12, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__2.<>p__14 == null)
						{
							NLogLogProvider.NLogLogger.<>o__2.<>p__14 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Fatal", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__2.<>p__14.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__14, this._logger, messageFunc());
						return true;
					}
					break;
				}
				default:
				{
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__16 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__16 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target6 = NLogLogProvider.NLogLogger.<>o__2.<>p__16.Target;
					CallSite <>p__6 = NLogLogProvider.NLogLogger.<>o__2.<>p__16;
					if (NLogLogProvider.NLogLogger.<>o__2.<>p__15 == null)
					{
						NLogLogProvider.NLogLogger.<>o__2.<>p__15 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsTraceEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target6(<>p__6, NLogLogProvider.NLogLogger.<>o__2.<>p__15.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__15, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__2.<>p__17 == null)
						{
							NLogLogProvider.NLogLogger.<>o__2.<>p__17 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Trace", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__2.<>p__17.Target(NLogLogProvider.NLogLogger.<>o__2.<>p__17, this._logger, messageFunc());
						return true;
					}
					break;
				}
				}
				return false;
			}

			// Token: 0x06000C71 RID: 3185 RVA: 0x00026204 File Offset: 0x00024404
			private bool LogException(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				switch (logLevel)
				{
				case LogLevel.Debug:
				{
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__1 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__1 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target = NLogLogProvider.NLogLogger.<>o__3.<>p__1.Target;
					CallSite <>p__ = NLogLogProvider.NLogLogger.<>o__3.<>p__1;
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__0 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsDebugEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target(<>p__, NLogLogProvider.NLogLogger.<>o__3.<>p__0.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__0, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__3.<>p__2 == null)
						{
							NLogLogProvider.NLogLogger.<>o__3.<>p__2 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "DebugException", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__3.<>p__2.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__2, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				case LogLevel.Info:
				{
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__4 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__4 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target2 = NLogLogProvider.NLogLogger.<>o__3.<>p__4.Target;
					CallSite <>p__2 = NLogLogProvider.NLogLogger.<>o__3.<>p__4;
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__3 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__3 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsInfoEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target2(<>p__2, NLogLogProvider.NLogLogger.<>o__3.<>p__3.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__3, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__3.<>p__5 == null)
						{
							NLogLogProvider.NLogLogger.<>o__3.<>p__5 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "InfoException", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__3.<>p__5.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__5, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				case LogLevel.Warn:
				{
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__7 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__7 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target3 = NLogLogProvider.NLogLogger.<>o__3.<>p__7.Target;
					CallSite <>p__3 = NLogLogProvider.NLogLogger.<>o__3.<>p__7;
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__6 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__6 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsWarnEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target3(<>p__3, NLogLogProvider.NLogLogger.<>o__3.<>p__6.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__6, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__3.<>p__8 == null)
						{
							NLogLogProvider.NLogLogger.<>o__3.<>p__8 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "WarnException", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__3.<>p__8.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__8, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				case LogLevel.Error:
				{
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__10 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__10 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target4 = NLogLogProvider.NLogLogger.<>o__3.<>p__10.Target;
					CallSite <>p__4 = NLogLogProvider.NLogLogger.<>o__3.<>p__10;
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__9 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__9 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsErrorEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target4(<>p__4, NLogLogProvider.NLogLogger.<>o__3.<>p__9.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__9, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__3.<>p__11 == null)
						{
							NLogLogProvider.NLogLogger.<>o__3.<>p__11 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "ErrorException", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__3.<>p__11.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__11, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				case LogLevel.Fatal:
				{
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__13 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__13 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target5 = NLogLogProvider.NLogLogger.<>o__3.<>p__13.Target;
					CallSite <>p__5 = NLogLogProvider.NLogLogger.<>o__3.<>p__13;
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__12 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__12 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsFatalEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target5(<>p__5, NLogLogProvider.NLogLogger.<>o__3.<>p__12.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__12, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__3.<>p__14 == null)
						{
							NLogLogProvider.NLogLogger.<>o__3.<>p__14 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "FatalException", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__3.<>p__14.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__14, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				default:
				{
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__16 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__16 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target6 = NLogLogProvider.NLogLogger.<>o__3.<>p__16.Target;
					CallSite <>p__6 = NLogLogProvider.NLogLogger.<>o__3.<>p__16;
					if (NLogLogProvider.NLogLogger.<>o__3.<>p__15 == null)
					{
						NLogLogProvider.NLogLogger.<>o__3.<>p__15 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsTraceEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target6(<>p__6, NLogLogProvider.NLogLogger.<>o__3.<>p__15.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__15, this._logger)))
					{
						if (NLogLogProvider.NLogLogger.<>o__3.<>p__17 == null)
						{
							NLogLogProvider.NLogLogger.<>o__3.<>p__17 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "TraceException", null, typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						NLogLogProvider.NLogLogger.<>o__3.<>p__17.Target(NLogLogProvider.NLogLogger.<>o__3.<>p__17, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				}
				return false;
			}

			// Token: 0x06000C72 RID: 3186 RVA: 0x000268C4 File Offset: 0x00024AC4
			private bool IsLogLevelEnable(LogLevel logLevel)
			{
				switch (logLevel)
				{
				case LogLevel.Debug:
				{
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__1 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__1 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(NLogLogProvider.NLogLogger)));
					}
					Func<CallSite, object, bool> target = NLogLogProvider.NLogLogger.<>o__4.<>p__1.Target;
					CallSite <>p__ = NLogLogProvider.NLogLogger.<>o__4.<>p__1;
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__0 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsDebugEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target(<>p__, NLogLogProvider.NLogLogger.<>o__4.<>p__0.Target(NLogLogProvider.NLogLogger.<>o__4.<>p__0, this._logger));
				}
				case LogLevel.Info:
				{
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__3 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__3 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(NLogLogProvider.NLogLogger)));
					}
					Func<CallSite, object, bool> target2 = NLogLogProvider.NLogLogger.<>o__4.<>p__3.Target;
					CallSite <>p__2 = NLogLogProvider.NLogLogger.<>o__4.<>p__3;
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__2 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__2 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsInfoEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target2(<>p__2, NLogLogProvider.NLogLogger.<>o__4.<>p__2.Target(NLogLogProvider.NLogLogger.<>o__4.<>p__2, this._logger));
				}
				case LogLevel.Warn:
				{
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__5 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__5 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(NLogLogProvider.NLogLogger)));
					}
					Func<CallSite, object, bool> target3 = NLogLogProvider.NLogLogger.<>o__4.<>p__5.Target;
					CallSite <>p__3 = NLogLogProvider.NLogLogger.<>o__4.<>p__5;
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__4 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__4 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsWarnEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target3(<>p__3, NLogLogProvider.NLogLogger.<>o__4.<>p__4.Target(NLogLogProvider.NLogLogger.<>o__4.<>p__4, this._logger));
				}
				case LogLevel.Error:
				{
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__7 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__7 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(NLogLogProvider.NLogLogger)));
					}
					Func<CallSite, object, bool> target4 = NLogLogProvider.NLogLogger.<>o__4.<>p__7.Target;
					CallSite <>p__4 = NLogLogProvider.NLogLogger.<>o__4.<>p__7;
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__6 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__6 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsErrorEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target4(<>p__4, NLogLogProvider.NLogLogger.<>o__4.<>p__6.Target(NLogLogProvider.NLogLogger.<>o__4.<>p__6, this._logger));
				}
				case LogLevel.Fatal:
				{
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__9 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__9 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(NLogLogProvider.NLogLogger)));
					}
					Func<CallSite, object, bool> target5 = NLogLogProvider.NLogLogger.<>o__4.<>p__9.Target;
					CallSite <>p__5 = NLogLogProvider.NLogLogger.<>o__4.<>p__9;
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__8 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__8 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsFatalEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target5(<>p__5, NLogLogProvider.NLogLogger.<>o__4.<>p__8.Target(NLogLogProvider.NLogLogger.<>o__4.<>p__8, this._logger));
				}
				default:
				{
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__11 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__11 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(NLogLogProvider.NLogLogger)));
					}
					Func<CallSite, object, bool> target6 = NLogLogProvider.NLogLogger.<>o__4.<>p__11.Target;
					CallSite <>p__6 = NLogLogProvider.NLogLogger.<>o__4.<>p__11;
					if (NLogLogProvider.NLogLogger.<>o__4.<>p__10 == null)
					{
						NLogLogProvider.NLogLogger.<>o__4.<>p__10 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsTraceEnabled", typeof(NLogLogProvider.NLogLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target6(<>p__6, NLogLogProvider.NLogLogger.<>o__4.<>p__10.Target(NLogLogProvider.NLogLogger.<>o__4.<>p__10, this._logger));
				}
				}
			}

			// Token: 0x04000417 RID: 1047
			[Dynamic]
			private readonly dynamic _logger;
		}
	}
}
