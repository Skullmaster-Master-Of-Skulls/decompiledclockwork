using System;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using Microsoft.CSharp.RuntimeBinder;

namespace Hangfire.Logging.LogProviders
{
	// Token: 0x02000125 RID: 293
	public class ElmahLogProvider : ILogProvider
	{
		// Token: 0x06000785 RID: 1925 RVA: 0x00018824 File Offset: 0x00016A24
		public ElmahLogProvider()
			: this(LogLevel.Error)
		{
		}

		// Token: 0x06000786 RID: 1926 RVA: 0x00018830 File Offset: 0x00016A30
		public ElmahLogProvider(LogLevel minLevel)
		{
			if (!ElmahLogProvider.IsLoggerAvailable())
			{
				throw new InvalidOperationException("`Elmah.ErrorLog` or `Elmah.Error` type not found");
			}
			this._minLevel = minLevel;
			this._errorType = ElmahLogProvider.GetErrorType();
			this._getErrorLogDelegate = ElmahLogProvider.GetGetErrorLogMethodCall();
		}

		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000787 RID: 1927 RVA: 0x0001886C File Offset: 0x00016A6C
		// (set) Token: 0x06000788 RID: 1928 RVA: 0x00018874 File Offset: 0x00016A74
		public static bool ProviderIsAvailableOverride
		{
			get
			{
				return ElmahLogProvider._providerIsAvailableOverride;
			}
			set
			{
				ElmahLogProvider._providerIsAvailableOverride = value;
			}
		}

		// Token: 0x06000789 RID: 1929 RVA: 0x0001887C File Offset: 0x00016A7C
		public ILog GetLogger(string name)
		{
			return new ElmahLogProvider.ElmahLog(this._minLevel, this._getErrorLogDelegate(), this._errorType);
		}

		// Token: 0x0600078A RID: 1930 RVA: 0x0001889C File Offset: 0x00016A9C
		public static bool IsLoggerAvailable()
		{
			return ElmahLogProvider.ProviderIsAvailableOverride && ElmahLogProvider.GetLogManagerType() != null && ElmahLogProvider.GetErrorType() != null;
		}

		// Token: 0x0600078B RID: 1931 RVA: 0x000188C8 File Offset: 0x00016AC8
		private static Type GetLogManagerType()
		{
			return Type.GetType("Elmah.ErrorLog, Elmah");
		}

		// Token: 0x0600078C RID: 1932 RVA: 0x000188D4 File Offset: 0x00016AD4
		private static Type GetHttpContextType()
		{
			return Type.GetType(string.Format("System.Web.HttpContext, System.Web, Version={0}, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", Environment.Version));
		}

		// Token: 0x0600078D RID: 1933 RVA: 0x000188EC File Offset: 0x00016AEC
		private static Type GetErrorType()
		{
			return Type.GetType("Elmah.Error, Elmah");
		}

		// Token: 0x0600078E RID: 1934 RVA: 0x000188F8 File Offset: 0x00016AF8
		private static Func<object> GetGetErrorLogMethodCall()
		{
			Type logManagerType = ElmahLogProvider.GetLogManagerType();
			Type httpContextType = ElmahLogProvider.GetHttpContextType();
			MethodInfo method = logManagerType.GetMethod("GetDefault", new Type[] { httpContextType });
			ConstantExpression constantExpression = Expression.Constant(null, httpContextType);
			return Expression.Lambda<Func<object>>(Expression.Call(null, method, new Expression[] { constantExpression }), new ParameterExpression[0]).Compile();
		}

		// Token: 0x04000251 RID: 593
		private static bool _providerIsAvailableOverride = true;

		// Token: 0x04000252 RID: 594
		private const LogLevel DefaultMinLevel = LogLevel.Error;

		// Token: 0x04000253 RID: 595
		private readonly Type _errorType;

		// Token: 0x04000254 RID: 596
		private readonly LogLevel _minLevel;

		// Token: 0x04000255 RID: 597
		private readonly Func<object> _getErrorLogDelegate;

		// Token: 0x020001EA RID: 490
		internal class ElmahLog : ILog
		{
			// Token: 0x06000C90 RID: 3216 RVA: 0x0002835C File Offset: 0x0002655C
			public ElmahLog(LogLevel minLevel, dynamic errorLog, Type errorType)
			{
				this._minLevel = minLevel;
				this._errorType = errorType;
				this._errorLog = errorLog;
			}

			// Token: 0x06000C91 RID: 3217 RVA: 0x0002837C File Offset: 0x0002657C
			public bool Log(LogLevel logLevel, Func<string> messageFunc, Exception exception)
			{
				if (messageFunc == null)
				{
					return logLevel >= this._minLevel;
				}
				string text = messageFunc();
				object obj = ((exception == null) ? Activator.CreateInstance(this._errorType) : Activator.CreateInstance(this._errorType, new object[] { exception }));
				if (ElmahLogProvider.ElmahLog.<>o__4.<>p__0 == null)
				{
					ElmahLogProvider.ElmahLog.<>o__4.<>p__0 = CallSite<Func<CallSite, object, string, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.SetMember(CSharpBinderFlags.None, "Message", typeof(ElmahLogProvider.ElmahLog), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				ElmahLogProvider.ElmahLog.<>o__4.<>p__0.Target(ElmahLogProvider.ElmahLog.<>o__4.<>p__0, obj, text);
				if (ElmahLogProvider.ElmahLog.<>o__4.<>p__1 == null)
				{
					ElmahLogProvider.ElmahLog.<>o__4.<>p__1 = CallSite<Func<CallSite, object, string, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.SetMember(CSharpBinderFlags.None, "Type", typeof(ElmahLogProvider.ElmahLog), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				ElmahLogProvider.ElmahLog.<>o__4.<>p__1.Target(ElmahLogProvider.ElmahLog.<>o__4.<>p__1, obj, logLevel.ToString());
				if (ElmahLogProvider.ElmahLog.<>o__4.<>p__2 == null)
				{
					ElmahLogProvider.ElmahLog.<>o__4.<>p__2 = CallSite<Func<CallSite, object, DateTime, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.SetMember(CSharpBinderFlags.None, "Time", typeof(ElmahLogProvider.ElmahLog), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType, null)
					}));
				}
				ElmahLogProvider.ElmahLog.<>o__4.<>p__2.Target(ElmahLogProvider.ElmahLog.<>o__4.<>p__2, obj, DateTime.Now);
				if (ElmahLogProvider.ElmahLog.<>o__4.<>p__3 == null)
				{
					ElmahLogProvider.ElmahLog.<>o__4.<>p__3 = CallSite<Func<CallSite, object, string, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.SetMember(CSharpBinderFlags.None, "ApplicationName", typeof(ElmahLogProvider.ElmahLog), new CSharpArgumentInfo[]
					{
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
						CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.UseCompileTimeType | CSharpArgumentInfoFlags.Constant, null)
					}));
				}
				ElmahLogProvider.ElmahLog.<>o__4.<>p__3.Target(ElmahLogProvider.ElmahLog.<>o__4.<>p__3, obj, "Hangfire");
				try
				{
					if (ElmahLogProvider.ElmahLog.<>o__4.<>p__4 == null)
					{
						ElmahLogProvider.ElmahLog.<>o__4.<>p__4 = CallSite<Action<CallSite, object, object>>.Create(Microsoft.CSharp.RuntimeBinder.Binder.InvokeMember(CSharpBinderFlags.ResultDiscarded, "Log", null, typeof(ElmahLogProvider.ElmahLog), new CSharpArgumentInfo[]
						{
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null),
							CSharpArgumentInfo.Create(CSharpArgumentInfoFlags.None, null)
						}));
					}
					ElmahLogProvider.ElmahLog.<>o__4.<>p__4.Target(ElmahLogProvider.ElmahLog.<>o__4.<>p__4, this._errorLog, obj);
				}
				catch (Exception)
				{
				}
				return true;
			}

			// Token: 0x0400042D RID: 1069
			private readonly LogLevel _minLevel;

			// Token: 0x0400042E RID: 1070
			private readonly Type _errorType;

			// Token: 0x0400042F RID: 1071
			[Dynamic]
			private readonly dynamic _errorLog;
		}
	}
}
