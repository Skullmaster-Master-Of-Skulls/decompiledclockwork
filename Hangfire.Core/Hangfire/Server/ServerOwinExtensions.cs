using System;
using System.Collections.Concurrent;
using System.Threading;
using Microsoft.Owin;
using Owin;

namespace Hangfire.Server
{
	/// <exclude />
	// Token: 0x0200007F RID: 127
	[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
	public static class ServerOwinExtensions
	{
		/// <summary>
		/// Starts the specified background job server and registers the call
		/// to its `Dispose` method at OWIN application's shutdown event.
		/// </summary>
		/// <param name="app">The app builder</param>
		/// <param name="server">The background job server to start</param>
		// Token: 0x060003F8 RID: 1016 RVA: 0x0000A360 File Offset: 0x00008560
		[Obsolete("Please use `IAppBuilder.UseHangfireServer` OWIN extension method instead. Will be removed in version 2.0.0.")]
		public static void RunHangfireServer(this IAppBuilder app, BackgroundJobServer server)
		{
			ServerOwinExtensions.Servers.Add(server);
			server.Start();
			CancellationToken cancellationToken = new OwinContext(app.Properties).Get<CancellationToken>("host.OnAppDisposing");
			if (cancellationToken != CancellationToken.None)
			{
				cancellationToken.Register(new Action(server.Dispose));
			}
		}

		// Token: 0x04000134 RID: 308
		private static readonly ConcurrentBag<BackgroundJobServer> Servers = new ConcurrentBag<BackgroundJobServer>();
	}
}
