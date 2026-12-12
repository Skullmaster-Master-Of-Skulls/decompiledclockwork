using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Hangfire.Annotations;
using Microsoft.Owin;

namespace Hangfire.Dashboard
{
	// Token: 0x020000AA RID: 170
	internal sealed class OwinDashboardRequest : DashboardRequest
	{
		// Token: 0x06000499 RID: 1177 RVA: 0x0000B56C File Offset: 0x0000976C
		public OwinDashboardRequest([NotNull] IDictionary<string, object> environment)
		{
			if (environment == null)
			{
				throw new ArgumentNullException("environment");
			}
			this._context = new OwinContext(environment);
		}

		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000B594 File Offset: 0x00009794
		public override string Method
		{
			get
			{
				return this._context.Request.Method;
			}
		}

		// Token: 0x17000142 RID: 322
		// (get) Token: 0x0600049B RID: 1179 RVA: 0x0000B5A8 File Offset: 0x000097A8
		public override string Path
		{
			get
			{
				return this._context.Request.Path.Value;
			}
		}

		// Token: 0x17000143 RID: 323
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x0000B5D4 File Offset: 0x000097D4
		public override string PathBase
		{
			get
			{
				return this._context.Request.PathBase.Value;
			}
		}

		// Token: 0x17000144 RID: 324
		// (get) Token: 0x0600049D RID: 1181 RVA: 0x0000B600 File Offset: 0x00009800
		public override string LocalIpAddress
		{
			get
			{
				return this._context.Request.LocalIpAddress;
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x0000B614 File Offset: 0x00009814
		public override string RemoteIpAddress
		{
			get
			{
				return this._context.Request.RemoteIpAddress;
			}
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0000B628 File Offset: 0x00009828
		public override string GetQuery(string key)
		{
			return this._context.Request.Query[key];
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0000B640 File Offset: 0x00009840
		public override async Task<IList<string>> GetFormValuesAsync(string key)
		{
			return (await this._context.ReadFormSafeAsync()).GetValues(key) ?? new List<string>();
		}

		// Token: 0x04000176 RID: 374
		private readonly IOwinContext _context;
	}
}
