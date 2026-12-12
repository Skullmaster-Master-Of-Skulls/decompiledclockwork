using System;
using System.Diagnostics;
using Owin;

namespace Microsoft.Owin.Logging
{
	// Token: 0x02000164 RID: 356
	internal static class AppBuilderLoggerExtensions
	{
		// Token: 0x060009D8 RID: 2520 RVA: 0x0002039C File Offset: 0x0001E59C
		public static void SetLoggerFactory(this IAppBuilder app, ILoggerFactory loggerFactory)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			app.Properties["server.LoggerFactory"] = new Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>>((string name) => new Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>(loggerFactory.Create(name).WriteCore));
		}

		// Token: 0x060009D9 RID: 2521 RVA: 0x000203E8 File Offset: 0x0001E5E8
		public static ILoggerFactory GetLoggerFactory(this IAppBuilder app)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			object obj;
			if (app.Properties.TryGetValue("server.LoggerFactory", out obj))
			{
				Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>> func = obj as Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>>;
				if (func != null)
				{
					return new AppBuilderLoggerExtensions.WrapLoggerFactory(func);
				}
			}
			return null;
		}

		// Token: 0x060009DA RID: 2522 RVA: 0x00020438 File Offset: 0x0001E638
		public static ILogger CreateLogger(this IAppBuilder app, string name)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			return (app.GetLoggerFactory() ?? LoggerFactory.Default).Create(name);
		}

		// Token: 0x060009DB RID: 2523 RVA: 0x00020464 File Offset: 0x0001E664
		public static ILogger CreateLogger(this IAppBuilder app, Type component)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return app.CreateLogger(component.FullName);
		}

		// Token: 0x060009DC RID: 2524 RVA: 0x0002048C File Offset: 0x0001E68C
		public static ILogger CreateLogger<TType>(this IAppBuilder app)
		{
			return app.CreateLogger(typeof(TType));
		}

		// Token: 0x0200020A RID: 522
		private class WrapLoggerFactory : ILoggerFactory
		{
			// Token: 0x06000CE5 RID: 3301 RVA: 0x00029834 File Offset: 0x00027A34
			public WrapLoggerFactory(Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>> create)
			{
				if (create == null)
				{
					throw new ArgumentNullException("create");
				}
				this._create = create;
			}

			// Token: 0x06000CE6 RID: 3302 RVA: 0x00029854 File Offset: 0x00027A54
			public ILogger Create(string name)
			{
				return new AppBuilderLoggerExtensions.WrappingLogger(this._create(name));
			}

			// Token: 0x040004BD RID: 1213
			private readonly Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>> _create;
		}

		// Token: 0x0200020B RID: 523
		private class WrappingLogger : ILogger
		{
			// Token: 0x06000CE7 RID: 3303 RVA: 0x00029868 File Offset: 0x00027A68
			public WrappingLogger(Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool> write)
			{
				if (write == null)
				{
					throw new ArgumentNullException("write");
				}
				this._write = write;
			}

			// Token: 0x06000CE8 RID: 3304 RVA: 0x00029888 File Offset: 0x00027A88
			public bool WriteCore(TraceEventType eventType, int eventId, object state, Exception exception, Func<object, Exception, string> message)
			{
				return this._write(eventType, eventId, state, exception, message);
			}

			// Token: 0x040004BE RID: 1214
			private readonly Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool> _write;
		}
	}
}
