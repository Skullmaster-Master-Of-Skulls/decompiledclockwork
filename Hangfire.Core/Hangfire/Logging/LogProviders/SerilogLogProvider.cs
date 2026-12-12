using System;
using System.Linq.Expressions;
using System.Reflection;

namespace Hangfire.Logging.LogProviders
{
	// Token: 0x02000122 RID: 290
	public class SerilogLogProvider : ILogProvider
	{
		// Token: 0x0600076D RID: 1901 RVA: 0x0001840C File Offset: 0x0001660C
		public SerilogLogProvider()
		{
			if (!SerilogLogProvider.IsLoggerAvailable())
			{
				throw new InvalidOperationException("Serilog.Log not found");
			}
			this._getLoggerByNameDelegate = SerilogLogProvider.GetForContextMethodCall();
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x0600076E RID: 1902 RVA: 0x00018434 File Offset: 0x00016634
		// (set) Token: 0x0600076F RID: 1903 RVA: 0x0001843C File Offset: 0x0001663C
		public static bool ProviderIsAvailableOverride
		{
			get
			{
				return SerilogLogProvider._providerIsAvailableOverride;
			}
			set
			{
				SerilogLogProvider._providerIsAvailableOverride = value;
			}
		}

		// Token: 0x06000770 RID: 1904 RVA: 0x00018444 File Offset: 0x00016644
		public ILog GetLogger(string name)
		{
			return new SerilogLogProvider.SerilogLogger(this._getLoggerByNameDelegate(name));
		}

		// Token: 0x06000771 RID: 1905 RVA: 0x00018458 File Offset: 0x00016658
		public static bool IsLoggerAvailable()
		{
			return SerilogLogProvider.ProviderIsAvailableOverride && SerilogLogProvider.GetLogManagerType() != null;
		}

		// Token: 0x06000772 RID: 1906 RVA: 0x00018474 File Offset: 0x00016674
		private static Type GetLogManagerType()
		{
			return Type.GetType("Serilog.Log, Serilog");
		}

		// Token: 0x06000773 RID: 1907 RVA: 0x00018480 File Offset: 0x00016680
		private static Func<string, object> GetForContextMethodCall()
		{
			MethodInfo runtimeMethod = SerilogLogProvider.GetLogManagerType().GetRuntimeMethod("ForContext", new Type[]
			{
				typeof(string),
				typeof(object),
				typeof(bool)
			});
			ParameterExpression parameterExpression = Expression.Parameter(typeof(string), "propertyName");
			ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object), "value");
			ParameterExpression parameterExpression3 = Expression.Parameter(typeof(bool), "destructureObjects");
			MethodCallExpression methodCallExpression = Expression.Call(null, runtimeMethod, new Expression[] { parameterExpression, parameterExpression2, parameterExpression3 });
			Func<string, object, bool, object> func = Expression.Lambda<Func<string, object, bool, object>>(methodCallExpression, new ParameterExpression[] { parameterExpression, parameterExpression2, parameterExpression3 }).Compile();
			return (string name) => func("Name", name, false);
		}

		// Token: 0x0400024B RID: 587
		private readonly Func<string, object> _getLoggerByNameDelegate;

		// Token: 0x0400024C RID: 588
		private static bool _providerIsAvailableOverride = true;

		// Token: 0x020001E4 RID: 484
		internal class SerilogLogger : ILog
		{
			// Token: 0x06000C7B RID: 3195 RVA: 0x00027C5C File Offset: 0x00025E5C
			static SerilogLogger()
			{
				Type type = Type.GetType("Serilog.Events.LogEventLevel, Serilog");
				SerilogLogProvider.SerilogLogger.DebugLevel = Enum.Parse(type, "Debug");
				SerilogLogProvider.SerilogLogger.ErrorLevel = Enum.Parse(type, "Error");
				SerilogLogProvider.SerilogLogger.FatalLevel = Enum.Parse(type, "Fatal");
				SerilogLogProvider.SerilogLogger.InformationLevel = Enum.Parse(type, "Information");
				SerilogLogProvider.SerilogLogger.VerboseLevel = Enum.Parse(type, "Verbose");
				SerilogLogProvider.SerilogLogger.WarningLevel = Enum.Parse(type, "Warning");
				Type type2 = Type.GetType("Serilog.ILogger, Serilog");
				MethodInfo runtimeMethod = type2.GetRuntimeMethod("IsEnabled", new Type[] { type });
				ParameterExpression parameterExpression = Expression.Parameter(typeof(object));
				UnaryExpression unaryExpression = Expression.Convert(parameterExpression, type2);
				ParameterExpression parameterExpression2 = Expression.Parameter(typeof(object));
				UnaryExpression unaryExpression2 = Expression.Convert(parameterExpression2, type);
				SerilogLogProvider.SerilogLogger.IsEnabled = Expression.Lambda<Func<object, object, bool>>(Expression.Call(unaryExpression, runtimeMethod, new Expression[] { unaryExpression2 }), new ParameterExpression[] { parameterExpression, parameterExpression2 }).Compile();
				MethodInfo runtimeMethod2 = type2.GetRuntimeMethod("Write", new Type[]
				{
					type,
					typeof(string),
					typeof(object[])
				});
				ParameterExpression parameterExpression3 = Expression.Parameter(typeof(string));
				ConstantExpression constantExpression = Expression.Constant(new object[0]);
				SerilogLogProvider.SerilogLogger.Write = Expression.Lambda<Action<object, object, string>>(Expression.Call(unaryExpression, runtimeMethod2, unaryExpression2, parameterExpression3, constantExpression), new ParameterExpression[] { parameterExpression, parameterExpression2, parameterExpression3 }).Compile();
				MethodInfo runtimeMethod3 = type2.GetRuntimeMethod("Write", new Type[]
				{
					type,
					typeof(Exception),
					typeof(string),
					typeof(object[])
				});
				ParameterExpression parameterExpression4 = Expression.Parameter(typeof(Exception));
				SerilogLogProvider.SerilogLogger.WriteException = Expression.Lambda<Action<object, object, Exception, string>>(Expression.Call(unaryExpression, runtimeMethod3, new Expression[] { unaryExpression2, parameterExpression4, parameterExpression3, constantExpression }), new ParameterExpression[] { parameterExpression, parameterExpression2, parameterExpression4, parameterExpression3 }).Compile();
			}

			// Token: 0x06000C7C RID: 3196 RVA: 0x00027E7C File Offset: 0x0002607C
			internal SerilogLogger(object logger)
			{
				this._logger = logger;
			}

			// Token: 0x06000C7D RID: 3197 RVA: 0x00027E8C File Offset: 0x0002608C
			public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				if (messageFunc == null)
				{
					return SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, logLevel);
				}
				if (exception != null)
				{
					return this.LogException(logLevel, messageFunc, exception);
				}
				switch (logLevel)
				{
				case LogLevel.Debug:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.DebugLevel))
					{
						SerilogLogProvider.SerilogLogger.Write(this._logger, SerilogLogProvider.SerilogLogger.DebugLevel, messageFunc());
						return true;
					}
					break;
				case LogLevel.Info:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.InformationLevel))
					{
						SerilogLogProvider.SerilogLogger.Write(this._logger, SerilogLogProvider.SerilogLogger.InformationLevel, messageFunc());
						return true;
					}
					break;
				case LogLevel.Warn:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.WarningLevel))
					{
						SerilogLogProvider.SerilogLogger.Write(this._logger, SerilogLogProvider.SerilogLogger.WarningLevel, messageFunc());
						return true;
					}
					break;
				case LogLevel.Error:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.ErrorLevel))
					{
						SerilogLogProvider.SerilogLogger.Write(this._logger, SerilogLogProvider.SerilogLogger.ErrorLevel, messageFunc());
						return true;
					}
					break;
				case LogLevel.Fatal:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.FatalLevel))
					{
						SerilogLogProvider.SerilogLogger.Write(this._logger, SerilogLogProvider.SerilogLogger.FatalLevel, messageFunc());
						return true;
					}
					break;
				default:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.VerboseLevel))
					{
						SerilogLogProvider.SerilogLogger.Write(this._logger, SerilogLogProvider.SerilogLogger.VerboseLevel, messageFunc());
						return true;
					}
					break;
				}
				return false;
			}

			// Token: 0x06000C7E RID: 3198 RVA: 0x00028038 File Offset: 0x00026238
			private bool LogException(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				switch (logLevel)
				{
				case LogLevel.Debug:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.DebugLevel))
					{
						SerilogLogProvider.SerilogLogger.WriteException(this._logger, SerilogLogProvider.SerilogLogger.DebugLevel, exception, messageFunc());
						return true;
					}
					break;
				case LogLevel.Info:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.InformationLevel))
					{
						SerilogLogProvider.SerilogLogger.WriteException(this._logger, SerilogLogProvider.SerilogLogger.InformationLevel, exception, messageFunc());
						return true;
					}
					break;
				case LogLevel.Warn:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.WarningLevel))
					{
						SerilogLogProvider.SerilogLogger.WriteException(this._logger, SerilogLogProvider.SerilogLogger.WarningLevel, exception, messageFunc());
						return true;
					}
					break;
				case LogLevel.Error:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.ErrorLevel))
					{
						SerilogLogProvider.SerilogLogger.WriteException(this._logger, SerilogLogProvider.SerilogLogger.ErrorLevel, exception, messageFunc());
						return true;
					}
					break;
				case LogLevel.Fatal:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.FatalLevel))
					{
						SerilogLogProvider.SerilogLogger.WriteException(this._logger, SerilogLogProvider.SerilogLogger.FatalLevel, exception, messageFunc());
						return true;
					}
					break;
				default:
					if (SerilogLogProvider.SerilogLogger.IsEnabled(this._logger, SerilogLogProvider.SerilogLogger.VerboseLevel))
					{
						SerilogLogProvider.SerilogLogger.WriteException(this._logger, SerilogLogProvider.SerilogLogger.VerboseLevel, exception, messageFunc());
						return true;
					}
					break;
				}
				return false;
			}

			// Token: 0x0400041C RID: 1052
			private readonly object _logger;

			// Token: 0x0400041D RID: 1053
			private static readonly object DebugLevel;

			// Token: 0x0400041E RID: 1054
			private static readonly object ErrorLevel;

			// Token: 0x0400041F RID: 1055
			private static readonly object FatalLevel;

			// Token: 0x04000420 RID: 1056
			private static readonly object InformationLevel;

			// Token: 0x04000421 RID: 1057
			private static readonly object VerboseLevel;

			// Token: 0x04000422 RID: 1058
			private static readonly object WarningLevel;

			// Token: 0x04000423 RID: 1059
			private static readonly Func<object, object, bool> IsEnabled;

			// Token: 0x04000424 RID: 1060
			private static readonly Action<object, object, string> Write;

			// Token: 0x04000425 RID: 1061
			private static readonly Action<object, object, Exception, string> WriteException;
		}
	}
}
