using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using Hangfire.Common;
using Hangfire.States;
using Newtonsoft.Json;

namespace Hangfire.Dashboard
{
	// Token: 0x020000C1 RID: 193
	public static class JobHistoryRenderer
	{
		// Token: 0x0600050D RID: 1293 RVA: 0x0000D624 File Offset: 0x0000B824
		static JobHistoryRenderer()
		{
			JobHistoryRenderer.Register(SucceededState.StateName, new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(JobHistoryRenderer.SucceededRenderer));
			JobHistoryRenderer.Register(FailedState.StateName, new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(JobHistoryRenderer.FailedRenderer));
			JobHistoryRenderer.Register(ProcessingState.StateName, new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(JobHistoryRenderer.ProcessingRenderer));
			JobHistoryRenderer.Register(EnqueuedState.StateName, new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(JobHistoryRenderer.EnqueuedRenderer));
			JobHistoryRenderer.Register(ScheduledState.StateName, new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(JobHistoryRenderer.ScheduledRenderer));
			JobHistoryRenderer.Register(DeletedState.StateName, new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(JobHistoryRenderer.NullRenderer));
			JobHistoryRenderer.Register(AwaitingState.StateName, new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(JobHistoryRenderer.AwaitingRenderer));
			JobHistoryRenderer.BackgroundStateColors.Add(EnqueuedState.StateName, "#F5F5F5");
			JobHistoryRenderer.BackgroundStateColors.Add(SucceededState.StateName, "#EDF7ED");
			JobHistoryRenderer.BackgroundStateColors.Add(FailedState.StateName, "#FAEBEA");
			JobHistoryRenderer.BackgroundStateColors.Add(ProcessingState.StateName, "#FCEFDC");
			JobHistoryRenderer.BackgroundStateColors.Add(ScheduledState.StateName, "#E0F3F8");
			JobHistoryRenderer.BackgroundStateColors.Add(DeletedState.StateName, "#ddd");
			JobHistoryRenderer.BackgroundStateColors.Add(AwaitingState.StateName, "#F5F5F5");
			JobHistoryRenderer.ForegroundStateColors.Add(EnqueuedState.StateName, "#999");
			JobHistoryRenderer.ForegroundStateColors.Add(SucceededState.StateName, "#5cb85c");
			JobHistoryRenderer.ForegroundStateColors.Add(FailedState.StateName, "#d9534f");
			JobHistoryRenderer.ForegroundStateColors.Add(ProcessingState.StateName, "#f0ad4e");
			JobHistoryRenderer.ForegroundStateColors.Add(ScheduledState.StateName, "#5bc0de");
			JobHistoryRenderer.ForegroundStateColors.Add(DeletedState.StateName, "#777");
			JobHistoryRenderer.ForegroundStateColors.Add(AwaitingState.StateName, "#999");
		}

		// Token: 0x0600050E RID: 1294 RVA: 0x0000D808 File Offset: 0x0000BA08
		public static void AddBackgroundStateColor(string stateName, string color)
		{
			JobHistoryRenderer.BackgroundStateColors.Add(stateName, color);
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x0000D818 File Offset: 0x0000BA18
		public static string GetBackgroundStateColor(string stateName)
		{
			if (stateName == null || !JobHistoryRenderer.BackgroundStateColors.ContainsKey(stateName))
			{
				return "inherit";
			}
			return JobHistoryRenderer.BackgroundStateColors[stateName];
		}

		// Token: 0x06000510 RID: 1296 RVA: 0x0000D844 File Offset: 0x0000BA44
		public static void AddForegroundStateColor(string stateName, string color)
		{
			JobHistoryRenderer.ForegroundStateColors.Add(stateName, color);
		}

		// Token: 0x06000511 RID: 1297 RVA: 0x0000D854 File Offset: 0x0000BA54
		public static string GetForegroundStateColor(string stateName)
		{
			if (stateName == null || !JobHistoryRenderer.ForegroundStateColors.ContainsKey(stateName))
			{
				return "inherit";
			}
			return JobHistoryRenderer.ForegroundStateColors[stateName];
		}

		// Token: 0x06000512 RID: 1298 RVA: 0x0000D880 File Offset: 0x0000BA80
		public static void Register(string state, Func<HtmlHelper, IDictionary<string, string>, NonEscapedString> renderer)
		{
			if (!JobHistoryRenderer.Renderers.ContainsKey(state))
			{
				JobHistoryRenderer.Renderers.Add(state, renderer);
				return;
			}
			JobHistoryRenderer.Renderers[state] = renderer;
		}

		// Token: 0x06000513 RID: 1299 RVA: 0x0000D8AC File Offset: 0x0000BAAC
		public static bool Exists(string state)
		{
			return JobHistoryRenderer.Renderers.ContainsKey(state);
		}

		// Token: 0x06000514 RID: 1300 RVA: 0x0000D8BC File Offset: 0x0000BABC
		public static NonEscapedString RenderHistory(this HtmlHelper helper, string state, IDictionary<string, string> properties)
		{
			Func<HtmlHelper, IDictionary<string, string>, NonEscapedString> func = (JobHistoryRenderer.Renderers.ContainsKey(state) ? JobHistoryRenderer.Renderers[state] : new Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>(JobHistoryRenderer.DefaultRenderer));
			if (func == null)
			{
				return null;
			}
			return func(helper, properties);
		}

		// Token: 0x06000515 RID: 1301 RVA: 0x0000D8FC File Offset: 0x0000BAFC
		public static NonEscapedString NullRenderer(HtmlHelper helper, IDictionary<string, string> properties)
		{
			return null;
		}

		// Token: 0x06000516 RID: 1302 RVA: 0x0000D900 File Offset: 0x0000BB00
		public static NonEscapedString DefaultRenderer(HtmlHelper helper, IDictionary<string, string> stateData)
		{
			if (stateData == null || stateData.Count == 0)
			{
				return null;
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<dl class=\"dl-horizontal\">");
			foreach (KeyValuePair<string, string> keyValuePair in stateData)
			{
				stringBuilder.Append(string.Format("<dt>{0}</dt>", keyValuePair.Key));
				stringBuilder.Append(string.Format("<dd>{0}</dd>", keyValuePair.Value));
			}
			stringBuilder.Append("</dl>");
			return new NonEscapedString(stringBuilder.ToString());
		}

		// Token: 0x06000517 RID: 1303 RVA: 0x0000D9B8 File Offset: 0x0000BBB8
		public static NonEscapedString SucceededRenderer(HtmlHelper html, IDictionary<string, string> stateData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<dl class=\"dl-horizontal\">");
			bool flag = false;
			if (stateData.ContainsKey("Latency"))
			{
				TimeSpan timeSpan = TimeSpan.FromMilliseconds((double)long.Parse(stateData["Latency"]));
				stringBuilder.Append(string.Format("<dt>Latency:</dt><dd>{0}</dd>", html.ToHumanDuration(new TimeSpan?(timeSpan), false)));
				flag = true;
			}
			if (stateData.ContainsKey("PerformanceDuration"))
			{
				TimeSpan timeSpan2 = TimeSpan.FromMilliseconds((double)long.Parse(stateData["PerformanceDuration"]));
				stringBuilder.Append(string.Format("<dt>Duration:</dt><dd>{0}</dd>", html.ToHumanDuration(new TimeSpan?(timeSpan2), false)));
				flag = true;
			}
			if (stateData.ContainsKey("Result") && !string.IsNullOrWhiteSpace(stateData["Result"]))
			{
				string text = stateData["Result"];
				stringBuilder.Append(string.Format("<dt>Result:</dt><dd>{0}</dd>", WebUtility.HtmlEncode(text)));
				flag = true;
			}
			stringBuilder.Append("</dl>");
			if (!flag)
			{
				return null;
			}
			return new NonEscapedString(stringBuilder.ToString());
		}

		// Token: 0x06000518 RID: 1304 RVA: 0x0000DAD8 File Offset: 0x0000BCD8
		private static NonEscapedString FailedRenderer(HtmlHelper html, IDictionary<string, string> stateData)
		{
			string text = html.StackTrace(stateData["ExceptionDetails"]).ToString();
			return new NonEscapedString(string.Format("<h4 class=\"exception-type\">{0}</h4><p class=\"text-muted\">{1}</p>{2}", stateData["ExceptionType"], stateData["ExceptionMessage"], "<pre class=\"stack-trace\">" + text + "</pre>"));
		}

		// Token: 0x06000519 RID: 1305 RVA: 0x0000DB38 File Offset: 0x0000BD38
		private static NonEscapedString ProcessingRenderer(HtmlHelper helper, IDictionary<string, string> stateData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<dl class=\"dl-horizontal\">");
			string text = null;
			if (stateData.ContainsKey("ServerId"))
			{
				text = stateData["ServerId"];
			}
			else if (stateData.ContainsKey("ServerName"))
			{
				text = stateData["ServerName"];
			}
			if (text != null)
			{
				stringBuilder.Append("<dt>Server:</dt>");
				stringBuilder.Append(string.Format("<dd>{0}</dd>", helper.ServerId(text)));
			}
			if (stateData.ContainsKey("WorkerId"))
			{
				stringBuilder.Append("<dt>Worker:</dt>");
				stringBuilder.Append(string.Format("<dd>{0}</dd>", stateData["WorkerId"].Substring(0, 8)));
			}
			else if (stateData.ContainsKey("WorkerNumber"))
			{
				stringBuilder.Append("<dt>Worker:</dt>");
				stringBuilder.Append(string.Format("<dd>#{0}</dd>", stateData["WorkerNumber"]));
			}
			stringBuilder.Append("</dl>");
			return new NonEscapedString(stringBuilder.ToString());
		}

		// Token: 0x0600051A RID: 1306 RVA: 0x0000DC58 File Offset: 0x0000BE58
		private static NonEscapedString EnqueuedRenderer(HtmlHelper helper, IDictionary<string, string> stateData)
		{
			return new NonEscapedString(string.Format("<dl class=\"dl-horizontal\"><dt>Queue:</dt><dd>{0}</dd></dl>", helper.QueueLabel(stateData["Queue"])));
		}

		// Token: 0x0600051B RID: 1307 RVA: 0x0000DC7C File Offset: 0x0000BE7C
		private static NonEscapedString ScheduledRenderer(HtmlHelper helper, IDictionary<string, string> stateData)
		{
			DateTime dateTime = JobHelper.DeserializeDateTime(stateData["EnqueueAt"]);
			return new NonEscapedString(string.Format("<dl class=\"dl-horizontal\"><dt>Enqueue at:</dt><dd data-moment=\"{0}\">{1}</dd></dl>", JobHelper.ToTimestamp(dateTime), dateTime));
		}

		// Token: 0x0600051C RID: 1308 RVA: 0x0000DCC0 File Offset: 0x0000BEC0
		private static NonEscapedString AwaitingRenderer(HtmlHelper helper, IDictionary<string, string> stateData)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("<dl class=\"dl-horizontal\">");
			if (stateData.ContainsKey("ParentId"))
			{
				stringBuilder.Append(string.Format("<dt>Parent</dt><dd>{0}</dd>", helper.JobIdLink(stateData["ParentId"])));
			}
			if (stateData.ContainsKey("NextState"))
			{
				IState state = JsonConvert.DeserializeObject<IState>(stateData["NextState"], new JsonSerializerSettings
				{
					TypeNameHandling = TypeNameHandling.All
				});
				stringBuilder.Append(string.Format("<dt>Next State</dt><dd>{0}</dd>", helper.StateLabel(state.Name)));
			}
			if (stateData.ContainsKey("Options"))
			{
				stringBuilder.Append(string.Format("<dt>Options</dt><dd><code>{0}</code></dd>", helper.HtmlEncode(stateData["Options"])));
			}
			stringBuilder.Append("</dl>");
			return new NonEscapedString(stringBuilder.ToString());
		}

		// Token: 0x040001AE RID: 430
		private static readonly IDictionary<string, Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>> Renderers = new Dictionary<string, Func<HtmlHelper, IDictionary<string, string>, NonEscapedString>>();

		// Token: 0x040001AF RID: 431
		private static readonly IDictionary<string, string> BackgroundStateColors = new Dictionary<string, string>();

		// Token: 0x040001B0 RID: 432
		private static readonly IDictionary<string, string> ForegroundStateColors = new Dictionary<string, string>();
	}
}
