using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Microsoft.Owin;

namespace Hangfire.Dashboard
{
	// Token: 0x020000AB RID: 171
	internal sealed class OwinDashboardResponse : DashboardResponse
	{
		// Token: 0x060004A1 RID: 1185 RVA: 0x0000B694 File Offset: 0x00009894
		public OwinDashboardResponse([NotNull] IDictionary<string, object> environment)
		{
			if (environment == null)
			{
				throw new ArgumentNullException("environment");
			}
			this._context = new OwinContext(environment);
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004A2 RID: 1186 RVA: 0x0000B6BC File Offset: 0x000098BC
		// (set) Token: 0x060004A3 RID: 1187 RVA: 0x0000B6D0 File Offset: 0x000098D0
		public override string ContentType
		{
			get
			{
				return this._context.Response.ContentType;
			}
			set
			{
				this._context.Response.ContentType = value;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004A4 RID: 1188 RVA: 0x0000B6E4 File Offset: 0x000098E4
		// (set) Token: 0x060004A5 RID: 1189 RVA: 0x0000B6F8 File Offset: 0x000098F8
		public override int StatusCode
		{
			get
			{
				return this._context.Response.StatusCode;
			}
			set
			{
				this._context.Response.StatusCode = value;
			}
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004A6 RID: 1190 RVA: 0x0000B70C File Offset: 0x0000990C
		public override Stream Body
		{
			get
			{
				return this._context.Response.Body;
			}
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0000B720 File Offset: 0x00009920
		public override void SetExpire(DateTimeOffset? value)
		{
			this._context.Response.Expires = value;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0000B734 File Offset: 0x00009934
		public override Task WriteAsync(string text)
		{
			return this._context.Response.WriteAsync(text);
		}

		// Token: 0x04000177 RID: 375
		private readonly IOwinContext _context;
	}
}
