using System;
using System.Diagnostics;
using System.Net;
using System.Text;
using Hangfire.Storage.Monitoring;

namespace Hangfire.Dashboard
{
	// Token: 0x020000C9 RID: 201
	public abstract class RazorPage
	{
		// Token: 0x0600053D RID: 1341 RVA: 0x0000E944 File Offset: 0x0000CB44
		protected RazorPage()
		{
			this.GenerationTime = Stopwatch.StartNew();
			this.Html = new HtmlHelper(this);
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x0600053E RID: 1342 RVA: 0x0000E970 File Offset: 0x0000CB70
		// (set) Token: 0x0600053F RID: 1343 RVA: 0x0000E978 File Offset: 0x0000CB78
		public RazorPage Layout { get; protected set; }

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x06000540 RID: 1344 RVA: 0x0000E984 File Offset: 0x0000CB84
		// (set) Token: 0x06000541 RID: 1345 RVA: 0x0000E98C File Offset: 0x0000CB8C
		public HtmlHelper Html { get; private set; }

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x06000542 RID: 1346 RVA: 0x0000E998 File Offset: 0x0000CB98
		// (set) Token: 0x06000543 RID: 1347 RVA: 0x0000E9A0 File Offset: 0x0000CBA0
		public UrlHelper Url { get; private set; }

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x06000544 RID: 1348 RVA: 0x0000E9AC File Offset: 0x0000CBAC
		// (set) Token: 0x06000545 RID: 1349 RVA: 0x0000E9B4 File Offset: 0x0000CBB4
		public JobStorage Storage { get; internal set; }

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x0000E9C0 File Offset: 0x0000CBC0
		// (set) Token: 0x06000547 RID: 1351 RVA: 0x0000E9C8 File Offset: 0x0000CBC8
		public string AppPath { get; internal set; }

		// Token: 0x17000163 RID: 355
		// (get) Token: 0x06000548 RID: 1352 RVA: 0x0000E9D4 File Offset: 0x0000CBD4
		// (set) Token: 0x06000549 RID: 1353 RVA: 0x0000E9DC File Offset: 0x0000CBDC
		public DashboardOptions DashboardOptions { get; private set; }

		// Token: 0x17000164 RID: 356
		// (get) Token: 0x0600054A RID: 1354 RVA: 0x0000E9E8 File Offset: 0x0000CBE8
		// (set) Token: 0x0600054B RID: 1355 RVA: 0x0000E9F0 File Offset: 0x0000CBF0
		public Stopwatch GenerationTime { get; private set; }

		// Token: 0x17000165 RID: 357
		// (get) Token: 0x0600054C RID: 1356 RVA: 0x0000E9FC File Offset: 0x0000CBFC
		public StatisticsDto Statistics
		{
			get
			{
				if (this._statisticsLazy == null)
				{
					throw new InvalidOperationException("Page is not initialized.");
				}
				return this._statisticsLazy.Value;
			}
		}

		// Token: 0x17000166 RID: 358
		// (get) Token: 0x0600054D RID: 1357 RVA: 0x0000EA20 File Offset: 0x0000CC20
		// (set) Token: 0x0600054E RID: 1358 RVA: 0x0000EA28 File Offset: 0x0000CC28
		internal DashboardRequest Request { private get; set; }

		// Token: 0x17000167 RID: 359
		// (get) Token: 0x0600054F RID: 1359 RVA: 0x0000EA34 File Offset: 0x0000CC34
		// (set) Token: 0x06000550 RID: 1360 RVA: 0x0000EA3C File Offset: 0x0000CC3C
		internal DashboardResponse Response { private get; set; }

		// Token: 0x17000168 RID: 360
		// (get) Token: 0x06000551 RID: 1361 RVA: 0x0000EA48 File Offset: 0x0000CC48
		public string RequestPath
		{
			get
			{
				return this.Request.Path;
			}
		}

		/// <exclude />
		// Token: 0x06000552 RID: 1362
		public abstract void Execute();

		// Token: 0x06000553 RID: 1363 RVA: 0x0000EA58 File Offset: 0x0000CC58
		public string Query(string key)
		{
			return this.Request.GetQuery(key);
		}

		// Token: 0x06000554 RID: 1364 RVA: 0x0000EA68 File Offset: 0x0000CC68
		public override string ToString()
		{
			return this.TransformText(null);
		}

		/// <exclude />
		// Token: 0x06000555 RID: 1365 RVA: 0x0000EA74 File Offset: 0x0000CC74
		public void Assign(RazorPage parentPage)
		{
			this.Request = parentPage.Request;
			this.Response = parentPage.Response;
			this.Storage = parentPage.Storage;
			this.AppPath = parentPage.AppPath;
			this.DashboardOptions = parentPage.DashboardOptions;
			this.Url = parentPage.Url;
			this.GenerationTime = parentPage.GenerationTime;
			this._statisticsLazy = parentPage._statisticsLazy;
		}

		// Token: 0x06000556 RID: 1366 RVA: 0x0000EAE8 File Offset: 0x0000CCE8
		internal void Assign(DashboardContext context)
		{
			this.Request = context.Request;
			this.Response = context.Response;
			this.Storage = context.Storage;
			this.AppPath = context.Options.AppPath;
			this.DashboardOptions = context.Options;
			this.Url = new UrlHelper(context);
			this._statisticsLazy = new Lazy<StatisticsDto>(() => this.Storage.GetMonitoringApi().GetStatistics());
		}

		/// <exclude />
		// Token: 0x06000557 RID: 1367 RVA: 0x0000EB60 File Offset: 0x0000CD60
		protected void WriteLiteral(string textToAppend)
		{
			if (string.IsNullOrEmpty(textToAppend))
			{
				return;
			}
			this._content.Append(textToAppend);
		}

		/// <exclude />
		// Token: 0x06000558 RID: 1368 RVA: 0x0000EB7C File Offset: 0x0000CD7C
		protected virtual void Write(object value)
		{
			if (value == null)
			{
				return;
			}
			NonEscapedString nonEscapedString = value as NonEscapedString;
			this.WriteLiteral(((nonEscapedString != null) ? nonEscapedString.ToString() : null) ?? RazorPage.Encode(value.ToString()));
		}

		// Token: 0x06000559 RID: 1369 RVA: 0x0000EBC8 File Offset: 0x0000CDC8
		protected virtual object RenderBody()
		{
			return new NonEscapedString(this._body);
		}

		// Token: 0x0600055A RID: 1370 RVA: 0x0000EBD8 File Offset: 0x0000CDD8
		private string TransformText(string body)
		{
			this._body = body;
			this.Execute();
			if (this.Layout != null)
			{
				this.Layout.Assign(this);
				return this.Layout.TransformText(this._content.ToString());
			}
			return this._content.ToString();
		}

		// Token: 0x0600055B RID: 1371 RVA: 0x0000EC30 File Offset: 0x0000CE30
		private static string Encode(string text)
		{
			if (!string.IsNullOrEmpty(text))
			{
				return WebUtility.HtmlEncode(text);
			}
			return string.Empty;
		}

		// Token: 0x040001D1 RID: 465
		private Lazy<StatisticsDto> _statisticsLazy;

		// Token: 0x040001D2 RID: 466
		private readonly StringBuilder _content = new StringBuilder();

		// Token: 0x040001D3 RID: 467
		private string _body;
	}
}
