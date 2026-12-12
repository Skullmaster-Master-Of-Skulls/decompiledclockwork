using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;

namespace Hangfire.Logging.LogProviders
{
	// Token: 0x02000120 RID: 288
	public class Log4NetLogProvider : ILogProvider
	{
		// Token: 0x0600075C RID: 1884 RVA: 0x00018020 File Offset: 0x00016220
		public Log4NetLogProvider()
		{
			if (!Log4NetLogProvider.IsLoggerAvailable())
			{
				throw new InvalidOperationException("log4net.LogManager not found");
			}
			this._getLoggerByNameDelegate = Log4NetLogProvider.GetGetLoggerMethodCall();
		}

		// Token: 0x17000228 RID: 552
		// (get) Token: 0x0600075D RID: 1885 RVA: 0x00018048 File Offset: 0x00016248
		// (set) Token: 0x0600075E RID: 1886 RVA: 0x00018050 File Offset: 0x00016250
		public static bool ProviderIsAvailableOverride
		{
			get
			{
				return Log4NetLogProvider._providerIsAvailableOverride;
			}
			set
			{
				Log4NetLogProvider._providerIsAvailableOverride = value;
			}
		}

		// Token: 0x0600075F RID: 1887 RVA: 0x00018058 File Offset: 0x00016258
		public ILog GetLogger(string name)
		{
			return new Log4NetLogProvider.Log4NetLogger(this._getLoggerByNameDelegate(name));
		}

		// Token: 0x06000760 RID: 1888 RVA: 0x0001806C File Offset: 0x0001626C
		public static bool IsLoggerAvailable()
		{
			return Log4NetLogProvider.ProviderIsAvailableOverride && Log4NetLogProvider.GetLogManagerType() != null;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x00018088 File Offset: 0x00016288
		private static Type GetLogManagerType()
		{
			return Type.GetType("log4net.LogManager, log4net");
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x00018094 File Offset: 0x00016294
		private static Func<string, object> GetGetLoggerMethodCall()
		{
			MethodInfo runtimeMethod = Log4NetLogProvider.GetLogManagerType().GetRuntimeMethod("GetLogger", new Type[]
			{
				typeof(Assembly),
				typeof(string)
			});
			ParameterExpression parameterExpression;
			return Expression.Lambda<Func<string, object>>(Expression.Call(null, runtimeMethod, new Expression[]
			{
				Expression.Constant(typeof(Log4NetLogProvider).GetTypeInfo().Assembly),
				parameterExpression
			}), new ParameterExpression[] { parameterExpression }).Compile();
		}

		// Token: 0x04000243 RID: 579
		private readonly Func<string, object> _getLoggerByNameDelegate;

		// Token: 0x04000244 RID: 580
		private static bool _providerIsAvailableOverride = true;

		// Token: 0x020001E2 RID: 482
		internal class Log4NetLogger : ILog
		{
			// Token: 0x06000C73 RID: 3187 RVA: 0x00026C7C File Offset: 0x00024E7C
			internal Log4NetLogger(dynamic logger)
			{
				this._logger = logger;
			}

			// Token: 0x06000C74 RID: 3188 RVA: 0x00026C8C File Offset: 0x00024E8C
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
				case LogLevel.Info:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__1 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__1 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__1.Target;
					CallSite <>p__ = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__1;
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__0 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsInfoEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target(<>p__, Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__0.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__0, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__2 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__2 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Info", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__2.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__2, this._logger, messageFunc());
						return true;
					}
					break;
				}
				case LogLevel.Warn:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__4 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__4 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target2 = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__4.Target;
					CallSite <>p__2 = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__4;
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__3 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__3 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsWarnEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target2(<>p__2, Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__3.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__3, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__5 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__5 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Warn", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__5.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__5, this._logger, messageFunc());
						return true;
					}
					break;
				}
				case LogLevel.Error:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__7 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__7 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target3 = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__7.Target;
					CallSite <>p__3 = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__7;
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__6 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__6 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsErrorEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target3(<>p__3, Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__6.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__6, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__8 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__8 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Error", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__8.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__8, this._logger, messageFunc());
						return true;
					}
					break;
				}
				case LogLevel.Fatal:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__10 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__10 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target4 = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__10.Target;
					CallSite <>p__4 = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__10;
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__9 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__9 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsFatalEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target4(<>p__4, Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__9.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__9, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__11 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__11 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Fatal", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__11.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__11, this._logger, messageFunc());
						return true;
					}
					break;
				}
				default:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__13 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__13 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target5 = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__13.Target;
					CallSite <>p__5 = Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__13;
					if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__12 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__12 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsDebugEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target5(<>p__5, Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__12.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__12, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__14 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__14 = CallSite<Action<CallSite, object, string>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Debug", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__14.Target(Log4NetLogProvider.Log4NetLogger.<>o__2.<>p__14, this._logger, messageFunc());
						return true;
					}
					break;
				}
				}
				return false;
			}

			// Token: 0x06000C75 RID: 3189 RVA: 0x00027218 File Offset: 0x00025418
			private bool LogException(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				switch (logLevel)
				{
				case LogLevel.Info:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__1 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__1 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__1.Target;
					CallSite <>p__ = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__1;
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__0 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsDebugEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target(<>p__, Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__0.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__0, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__2 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__2 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Info", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__2.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__2, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				case LogLevel.Warn:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__4 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__4 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target2 = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__4.Target;
					CallSite <>p__2 = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__4;
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__3 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__3 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsWarnEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target2(<>p__2, Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__3.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__3, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__5 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__5 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Warn", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__5.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__5, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				case LogLevel.Error:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__7 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__7 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target3 = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__7.Target;
					CallSite <>p__3 = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__7;
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__6 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__6 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsErrorEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target3(<>p__3, Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__6.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__6, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__8 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__8 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Error", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__8.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__8, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				case LogLevel.Fatal:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__10 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__10 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target4 = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__10.Target;
					CallSite <>p__4 = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__10;
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__9 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__9 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsFatalEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target4(<>p__4, Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__9.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__9, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__11 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__11 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Fatal", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__11.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__11, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				default:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__13 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__13 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.UnaryOperation(CSharpBinderFlags.None, ExpressionType.IsTrue, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					Func<CallSite, object, bool> target5 = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__13.Target;
					CallSite <>p__5 = Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__13;
					if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__12 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__12 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsDebugEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					if (target5(<>p__5, Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__12.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__12, this._logger)))
					{
						if (Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__14 == null)
						{
							Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__14 = CallSite<Action<CallSite, object, string, Exception>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Debug", null, typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[]
							{
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null),
								CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
							}));
						}
						Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__14.Target(Log4NetLogProvider.Log4NetLogger.<>o__3.<>p__14, this._logger, messageFunc(), exception);
						return true;
					}
					break;
				}
				}
				return false;
			}

			// Token: 0x06000C76 RID: 3190 RVA: 0x000277BC File Offset: 0x000259BC
			private bool IsLogLevelEnable(LogLevel logLevel)
			{
				switch (logLevel)
				{
				case LogLevel.Debug:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__1 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__1 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Log4NetLogProvider.Log4NetLogger)));
					}
					Func<CallSite, object, bool> target = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__1.Target;
					CallSite <>p__ = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__1;
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__0 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__0 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsDebugEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target(<>p__, Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__0.Target(Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__0, this._logger));
				}
				case LogLevel.Info:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__3 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__3 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Log4NetLogProvider.Log4NetLogger)));
					}
					Func<CallSite, object, bool> target2 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__3.Target;
					CallSite <>p__2 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__3;
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__2 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__2 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsInfoEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target2(<>p__2, Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__2.Target(Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__2, this._logger));
				}
				case LogLevel.Warn:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__5 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__5 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Log4NetLogProvider.Log4NetLogger)));
					}
					Func<CallSite, object, bool> target3 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__5.Target;
					CallSite <>p__3 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__5;
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__4 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__4 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsWarnEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target3(<>p__3, Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__4.Target(Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__4, this._logger));
				}
				case LogLevel.Error:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__7 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__7 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Log4NetLogProvider.Log4NetLogger)));
					}
					Func<CallSite, object, bool> target4 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__7.Target;
					CallSite <>p__4 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__7;
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__6 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__6 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsErrorEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target4(<>p__4, Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__6.Target(Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__6, this._logger));
				}
				case LogLevel.Fatal:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__9 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__9 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Log4NetLogProvider.Log4NetLogger)));
					}
					Func<CallSite, object, bool> target5 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__9.Target;
					CallSite <>p__5 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__9;
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__8 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__8 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsFatalEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target5(<>p__5, Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__8.Target(Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__8, this._logger));
				}
				default:
				{
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__11 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__11 = CallSite<Func<CallSite, object, bool>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.Convert(CSharpBinderFlags.None, typeof(bool), typeof(Log4NetLogProvider.Log4NetLogger)));
					}
					Func<CallSite, object, bool> target6 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__11.Target;
					CallSite <>p__6 = Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__11;
					if (Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__10 == null)
					{
						Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__10 = CallSite<Func<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.GetMember(CSharpBinderFlags.None, "IsDebugEnabled", typeof(Log4NetLogProvider.Log4NetLogger), new CSharpArgumentInfo[] { CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null) }));
					}
					return target6(<>p__6, Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__10.Target(Log4NetLogProvider.Log4NetLogger.<>o__4.<>p__10, this._logger));
				}
				}
			}

			// Token: 0x04000418 RID: 1048
			[Dynamic]
			private readonly dynamic _logger;
		}
	}
}
