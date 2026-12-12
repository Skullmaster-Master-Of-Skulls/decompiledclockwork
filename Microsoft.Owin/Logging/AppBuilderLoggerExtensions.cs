using System;
using System.Diagnostics;
using Owin;

namespace Microsoft.Owin.Logging
{
	/// <summary>
	/// Logging extension methods for IAppBuilder.
	/// </summary>
	// Token: 0x02000038 RID: 56
	public static class AppBuilderLoggerExtensions
	{
		/// <summary>
		/// Sets the server.LoggerFactory in the Properties collection.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="loggerFactory"></param>
		// Token: 0x06000193 RID: 403 RVA: 0x000064A4 File Offset: 0x000046A4
		public static void SetLoggerFactory(this IAppBuilder app, ILoggerFactory loggerFactory)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			app.Properties["server.LoggerFactory"] = new Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>>((string name) => new Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>(loggerFactory.Create(name).WriteCore));
		}

		/// <summary>
		/// Retrieves the server.LoggerFactory from the Properties collection.
		/// </summary>
		/// <param name="app"></param>
		/// <returns></returns>
		// Token: 0x06000194 RID: 404 RVA: 0x000064E8 File Offset: 0x000046E8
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

		/// <summary>
		/// Creates a new ILogger instance from the server.LoggerFactory in the Properties collection.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="name"></param>
		/// <returns></returns>
		// Token: 0x06000195 RID: 405 RVA: 0x00006529 File Offset: 0x00004729
		public static ILogger CreateLogger(this IAppBuilder app, string name)
		{
			if (app == null)
			{
				throw new ArgumentNullException("app");
			}
			return (app.GetLoggerFactory() ?? LoggerFactory.Default).Create(name);
		}

		/// <summary>
		/// Creates a new ILogger instance from the server.LoggerFactory in the Properties collection.
		/// </summary>
		/// <param name="app"></param>
		/// <param name="component"></param>
		/// <returns></returns>
		// Token: 0x06000196 RID: 406 RVA: 0x0000654E File Offset: 0x0000474E
		public static ILogger CreateLogger(this IAppBuilder app, Type component)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return app.CreateLogger(component.FullName);
		}

		/// <summary>
		/// Creates a new ILogger instance from the server.LoggerFactory in the Properties collection.
		/// </summary>
		/// <typeparam name="TType"></typeparam>
		/// <param name="app"></param>
		/// <returns></returns>
		// Token: 0x06000197 RID: 407 RVA: 0x00006570 File Offset: 0x00004770
		public static ILogger CreateLogger<TType>(this IAppBuilder app)
		{
			return app.CreateLogger(typeof(TType));
		}

		// Token: 0x0200003A RID: 58
		private class WrapLoggerFactory : ILoggerFactory
		{
			// Token: 0x06000199 RID: 409 RVA: 0x00006582 File Offset: 0x00004782
			public WrapLoggerFactory(Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>> create)
			{
				if (create == null)
				{
					throw new ArgumentNullException("create");
				}
				this._create = create;
			}

			// Token: 0x0600019A RID: 410 RVA: 0x0000659F File Offset: 0x0000479F
			public ILogger Create(string name)
			{
				return new AppBuilderLoggerExtensions.WrappingLogger(this._create(name));
			}

			// Token: 0x040000AE RID: 174
			private readonly Func<string, Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool>> _create;
		}

		// Token: 0x0200003C RID: 60
		private class WrappingLogger : ILogger
		{
			// Token: 0x0600019C RID: 412 RVA: 0x000065B2 File Offset: 0x000047B2
			public WrappingLogger(Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool> write)
			{
				if (write == null)
				{
					throw new ArgumentNullException("write");
				}
				this._write = write;
			}

			// Token: 0x0600019D RID: 413 RVA: 0x000065CF File Offset: 0x000047CF
			public bool WriteCore(TraceEventType eventType, int eventId, object state, Exception exception, Func<object, Exception, string> message)
			{
				return this._write(eventType, eventId, state, exception, message);
			}

			// Token: 0x040000AF RID: 175
			private readonly Func<TraceEventType, int, object, Exception, Func<object, Exception, string>, bool> _write;
		}
	}
}
