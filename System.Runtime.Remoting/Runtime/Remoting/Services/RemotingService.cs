using System;
using System.ComponentModel;
using System.Runtime.Remoting.Channels;
using System.Security.Principal;
using System.Web;
using System.Web.SessionState;

namespace System.Runtime.Remoting.Services
{
	// Token: 0x020000B7 RID: 183
	public class RemotingService : Component
	{
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x06000591 RID: 1425 RVA: 0x00020033 File Offset: 0x0001F033
		public HttpApplicationState Application
		{
			get
			{
				return this.Context.Application;
			}
		}

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x06000592 RID: 1426 RVA: 0x00020040 File Offset: 0x0001F040
		public HttpContext Context
		{
			get
			{
				HttpContext httpContext = HttpContext.Current;
				if (httpContext == null)
				{
					throw new RemotingException(CoreChannel.GetResourceString("Remoting_HttpContextNotAvailable"));
				}
				return httpContext;
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x06000593 RID: 1427 RVA: 0x00020067 File Offset: 0x0001F067
		public HttpSessionState Session
		{
			get
			{
				return this.Context.Session;
			}
		}

		// Token: 0x1700014B RID: 331
		// (get) Token: 0x06000594 RID: 1428 RVA: 0x00020074 File Offset: 0x0001F074
		public HttpServerUtility Server
		{
			get
			{
				return this.Context.Server;
			}
		}

		// Token: 0x1700014C RID: 332
		// (get) Token: 0x06000595 RID: 1429 RVA: 0x00020081 File Offset: 0x0001F081
		public IPrincipal User
		{
			get
			{
				return this.Context.User;
			}
		}
	}
}
