using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Linq.Expressions;
using System.Net;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using Hangfire.Annotations;
using Hangfire.Common;
using Hangfire.Dashboard.Pages;
using Hangfire.Dashboard.Resources;

namespace Hangfire.Dashboard
{
	// Token: 0x020000C0 RID: 192
	public class HtmlHelper
	{
		// Token: 0x060004F4 RID: 1268 RVA: 0x0000CE60 File Offset: 0x0000B060
		static HtmlHelper()
		{
			try
			{
				HtmlHelper.DisplayNameType = typeof(DisplayNameAttribute);
				if (!(HtmlHelper.DisplayNameType == null))
				{
					ParameterExpression parameterExpression = Expression.Parameter(typeof(object));
					HtmlHelper.GetDisplayName = Expression.Lambda<Func<object, string>>(Expression.Call(Expression.Convert(parameterExpression, HtmlHelper.DisplayNameType), "get_DisplayName", null, new Expression[0]), new ParameterExpression[] { parameterExpression }).Compile();
				}
			}
			catch
			{
			}
		}

		// Token: 0x060004F5 RID: 1269 RVA: 0x0000CFAC File Offset: 0x0000B1AC
		public HtmlHelper([NotNull] RazorPage page)
		{
			if (page == null)
			{
				throw new ArgumentNullException("page");
			}
			this._page = page;
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x0000CFCC File Offset: 0x0000B1CC
		public NonEscapedString Breadcrumbs(string title, [NotNull] IDictionary<string, string> items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			return this.RenderPartial(new Breadcrumbs(title, items));
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x0000CFEC File Offset: 0x0000B1EC
		public NonEscapedString JobsSidebar()
		{
			return this.RenderPartial(new SidebarMenu(JobsSidebarMenu.Items));
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0000D000 File Offset: 0x0000B200
		public NonEscapedString SidebarMenu([NotNull] IEnumerable<Func<RazorPage, MenuItem>> items)
		{
			if (items == null)
			{
				throw new ArgumentNullException("items");
			}
			return this.RenderPartial(new SidebarMenu(items));
		}

		// Token: 0x060004F9 RID: 1273 RVA: 0x0000D020 File Offset: 0x0000B220
		public NonEscapedString BlockMetric([NotNull] DashboardMetric metric)
		{
			if (metric == null)
			{
				throw new ArgumentNullException("metric");
			}
			return this.RenderPartial(new BlockMetric(metric));
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x0000D040 File Offset: 0x0000B240
		public NonEscapedString InlineMetric([NotNull] DashboardMetric metric)
		{
			if (metric == null)
			{
				throw new ArgumentNullException("metric");
			}
			return this.RenderPartial(new InlineMetric(metric));
		}

		// Token: 0x060004FB RID: 1275 RVA: 0x0000D060 File Offset: 0x0000B260
		public NonEscapedString Paginator([NotNull] Pager pager)
		{
			if (pager == null)
			{
				throw new ArgumentNullException("pager");
			}
			return this.RenderPartial(new Paginator(pager));
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x0000D080 File Offset: 0x0000B280
		public NonEscapedString PerPageSelector([NotNull] Pager pager)
		{
			if (pager == null)
			{
				throw new ArgumentNullException("pager");
			}
			return this.RenderPartial(new PerPageSelector(pager));
		}

		// Token: 0x060004FD RID: 1277 RVA: 0x0000D0A0 File Offset: 0x0000B2A0
		public NonEscapedString RenderPartial(RazorPage partialPage)
		{
			partialPage.Assign(this._page);
			return new NonEscapedString(partialPage.ToString());
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x0000D0BC File Offset: 0x0000B2BC
		public NonEscapedString Raw(string value)
		{
			return new NonEscapedString(value);
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0000D0C4 File Offset: 0x0000B2C4
		public NonEscapedString JobId(string jobId, bool shorten = true)
		{
			Guid guid;
			return new NonEscapedString(Guid.TryParse(jobId, out guid) ? (shorten ? (jobId.Substring(0, 8) + "…") : jobId) : string.Format("#{0}", jobId));
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x0000D118 File Offset: 0x0000B318
		public string JobName(Job job)
		{
			if (job == null)
			{
				return Strings.Common_CannotFindTargetMethod;
			}
			if (HtmlHelper.DisplayNameType != null && HtmlHelper.GetDisplayName != null)
			{
				Attribute customAttribute = job.Method.GetCustomAttribute(HtmlHelper.DisplayNameType);
				if (customAttribute != null)
				{
					try
					{
						return string.Format(HtmlHelper.GetDisplayName(customAttribute), job.Args.ToArray<object>());
					}
					catch (FormatException)
					{
						return HtmlHelper.GetDisplayName(customAttribute);
					}
				}
			}
			return job.ToString();
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x0000D1B0 File Offset: 0x0000B3B0
		public NonEscapedString StateLabel(string stateName)
		{
			if (string.IsNullOrWhiteSpace(stateName))
			{
				return this.Raw(string.Format("<em>{0}</em>", Strings.Common_NoState));
			}
			return this.Raw(string.Format("<span class=\"label label-default\" style=\"background-color: {0};\">{1}</span>", JobHistoryRenderer.GetForegroundStateColor(stateName), stateName));
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0000D1EC File Offset: 0x0000B3EC
		public NonEscapedString JobIdLink(string jobId)
		{
			return this.Raw(string.Format("<a href=\"{0}\">{1}</a>", this._page.Url.JobDetails(jobId), this.JobId(jobId, true)));
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x0000D228 File Offset: 0x0000B428
		public NonEscapedString JobNameLink(string jobId, Job job)
		{
			return this.Raw(string.Format("<a class=\"job-method\" href=\"{0}\">{1}</a>", this._page.Url.JobDetails(jobId), this.HtmlEncode(this.JobName(job))));
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x0000D268 File Offset: 0x0000B468
		public NonEscapedString RelativeTime(DateTime value)
		{
			return this.Raw(string.Format("<span data-moment=\"{0}\">{1}</span>", JobHelper.ToTimestamp(value), value));
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x0000D28C File Offset: 0x0000B48C
		public NonEscapedString MomentTitle(DateTime time, string value)
		{
			return this.Raw(string.Format("<span data-moment-title=\"{0}\">{1}</span>", JobHelper.ToTimestamp(time), value));
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x0000D2AC File Offset: 0x0000B4AC
		public NonEscapedString LocalTime(DateTime value)
		{
			return this.Raw(string.Format("<span data-moment-local=\"{0}\">{1}</span>", JobHelper.ToTimestamp(value), value));
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x0000D2D0 File Offset: 0x0000B4D0
		public string ToHumanDuration(TimeSpan? duration, bool displaySign = true)
		{
			if (duration == null)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			if (displaySign)
			{
				stringBuilder.Append((duration.Value.TotalMilliseconds < 0.0) ? "-" : "+");
			}
			duration = new TimeSpan?(duration.Value.Duration());
			if (duration.Value.Days > 0)
			{
				stringBuilder.Append(string.Format("{0}d ", duration.Value.Days));
			}
			if (duration.Value.Hours > 0)
			{
				stringBuilder.Append(string.Format("{0}h ", duration.Value.Hours));
			}
			if (duration.Value.Minutes > 0)
			{
				stringBuilder.Append(string.Format("{0}m ", duration.Value.Minutes));
			}
			if (duration.Value.TotalHours < 1.0)
			{
				if (duration.Value.Seconds > 0)
				{
					stringBuilder.Append(duration.Value.Seconds);
					if (duration.Value.Milliseconds > 0)
					{
						stringBuilder.Append(string.Format(".{0}", duration.Value.Milliseconds.ToString().PadLeft(3, '0')));
					}
					stringBuilder.Append("s ");
				}
				else if (duration.Value.Milliseconds > 0)
				{
					stringBuilder.Append(string.Format("{0}ms ", duration.Value.Milliseconds));
				}
			}
			if (stringBuilder.Length <= 1)
			{
				stringBuilder.Append(" <1ms ");
			}
			stringBuilder.Remove(stringBuilder.Length - 1, 1);
			return stringBuilder.ToString();
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x0000D4F8 File Offset: 0x0000B6F8
		public string FormatProperties(IDictionary<string, string> properties)
		{
			return string.Join(", ", properties.Select<KeyValuePair<string, string>, string>((KeyValuePair<string, string> x) => string.Format("{0}: \"{1}\"", x.Key, x.Value)));
		}

		// Token: 0x06000509 RID: 1289 RVA: 0x0000D52C File Offset: 0x0000B72C
		public NonEscapedString QueueLabel(string queue)
		{
			return new NonEscapedString((queue != null) ? string.Format("<a class=\"text-uppercase\" href=\"{0}\">{1}</a>", this._page.Url.Queue(queue), queue) : string.Format("<span class=\"label label-danger\"><i>{0}</i></span>", Strings.Common_Unknown));
		}

		// Token: 0x0600050A RID: 1290 RVA: 0x0000D578 File Offset: 0x0000B778
		public NonEscapedString ServerId(string serverId)
		{
			string[] array = serverId.Split(new char[] { ':' });
			string text = ((array.Length > 1) ? string.Join(":", array.Take<string>(array.Length - 1)) : serverId);
			return new NonEscapedString(string.Format("<span class=\"labe label-defult text-uppercase\" title=\"{0}\">{1}</span>", serverId, text));
		}

		// Token: 0x0600050B RID: 1291 RVA: 0x0000D5D4 File Offset: 0x0000B7D4
		public NonEscapedString StackTrace(string stackTrace)
		{
			NonEscapedString nonEscapedString;
			try
			{
				nonEscapedString = new NonEscapedString(StackTraceFormatter.FormatHtml(stackTrace, HtmlHelper.StackTraceHtmlFragments));
			}
			catch (RegexMatchTimeoutException)
			{
				nonEscapedString = new NonEscapedString(this.HtmlEncode(stackTrace));
			}
			return nonEscapedString;
		}

		// Token: 0x0600050C RID: 1292 RVA: 0x0000D61C File Offset: 0x0000B81C
		public string HtmlEncode(string text)
		{
			return WebUtility.HtmlEncode(text);
		}

		// Token: 0x040001AA RID: 426
		private static readonly Type DisplayNameType;

		// Token: 0x040001AB RID: 427
		private static readonly Func<object, string> GetDisplayName;

		// Token: 0x040001AC RID: 428
		private readonly RazorPage _page;

		// Token: 0x040001AD RID: 429
		private static readonly StackTraceHtmlFragments StackTraceHtmlFragments = new StackTraceHtmlFragments
		{
			BeforeFrame = "<span class='st-frame'>",
			AfterFrame = "</span>",
			BeforeType = "<span class='st-type'>",
			AfterType = "</span>",
			BeforeMethod = "<span class='st-method'>",
			AfterMethod = "</span>",
			BeforeParameters = "<span class='st-params'>",
			AfterParameters = "</span>",
			BeforeParameterType = "<span class='st-param'><span class='st-param-type'>",
			AfterParameterType = "</span>",
			BeforeParameterName = "<span class='st-param-name'>",
			AfterParameterName = "</span></span>",
			BeforeFile = "<span class='st-file'>",
			AfterFile = "</span>",
			BeforeLine = "<span class='st-line'>",
			AfterLine = "</span>"
		};
	}
}
