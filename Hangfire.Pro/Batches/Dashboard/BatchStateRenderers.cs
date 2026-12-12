using System;
using System.Collections.Generic;
using System.Text;
using Hangfire.Batches.States;
using Hangfire.Dashboard;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x02000031 RID: 49
	internal class BatchStateRenderers
	{
		// Token: 0x0600013C RID: 316 RVA: 0x000083E0 File Offset: 0x000065E0
		static BatchStateRenderers()
		{
			BatchStateRenderers.BackgroundStateColors.Add(BatchAwaitingState.StateName, "#E0F3F8");
			BatchStateRenderers.BackgroundStateColors.Add(BatchAwaitingJobState.StateName, "#E0F3F8");
			BatchStateRenderers.BackgroundStateColors.Add(BatchSucceededState.StateName, "#EDF7ED");
			BatchStateRenderers.BackgroundStateColors.Add(BatchCompletedState.StateName, "#ccc");
			BatchStateRenderers.BackgroundStateColors.Add(BatchStartedState.StateName, "#FCEFDC");
			BatchStateRenderers.BackgroundStateColors.Add(BatchDeletedState.StateName, "#ccc");
			BatchStateRenderers.ForegroundStateColors.Add(BatchAwaitingState.StateName, "#5bc0de");
			BatchStateRenderers.ForegroundStateColors.Add(BatchAwaitingJobState.StateName, "#5bc0de");
			BatchStateRenderers.ForegroundStateColors.Add(BatchSucceededState.StateName, "#5cb85c");
			BatchStateRenderers.ForegroundStateColors.Add(BatchCompletedState.StateName, "#999");
			BatchStateRenderers.ForegroundStateColors.Add(BatchStartedState.StateName, "#f0ad4e");
			BatchStateRenderers.ForegroundStateColors.Add(BatchDeletedState.StateName, "#999");
		}

		// Token: 0x0600013D RID: 317 RVA: 0x000084F1 File Offset: 0x000066F1
		public static bool Exists(string stateName)
		{
			return stateName == BatchAwaitingState.StateName;
		}

		// Token: 0x0600013E RID: 318 RVA: 0x000084FE File Offset: 0x000066FE
		public static string GetForegroundStateColor(string stateName)
		{
			if (stateName == null || !BatchStateRenderers.ForegroundStateColors.ContainsKey(stateName))
			{
				return "inherit";
			}
			return BatchStateRenderers.ForegroundStateColors[stateName];
		}

		// Token: 0x0600013F RID: 319 RVA: 0x00008521 File Offset: 0x00006721
		public static string GetBackgroundStateColor(string stateName)
		{
			if (stateName == null || !BatchStateRenderers.BackgroundStateColors.ContainsKey(stateName))
			{
				return "inherit";
			}
			return BatchStateRenderers.BackgroundStateColors[stateName];
		}

		// Token: 0x06000140 RID: 320 RVA: 0x00008544 File Offset: 0x00006744
		public static NonEscapedString Render(RazorPage page, IBatchState state)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			BatchAwaitingState batchAwaitingState = state as BatchAwaitingState;
			if (batchAwaitingState != null)
			{
				dictionary.Add("Antecedent&nbsp;Batch", string.Format("<a href=\"{0}\">{1}</a>", page.Url.BatchDetails(batchAwaitingState.ParentBatchId), batchAwaitingState.ParentBatchId));
				dictionary.Add("Options", string.Format("<code>{0}</code>", batchAwaitingState.Options.ToString("G")));
			}
			BatchAwaitingJobState batchAwaitingJobState = state as BatchAwaitingJobState;
			if (batchAwaitingJobState != null)
			{
				dictionary.Add("Antecedent&nbsp;Job", page.Html.JobIdLink(batchAwaitingJobState.AntecedentId).ToString());
				dictionary.Add("Options", string.Format("<code>{0}</code>", batchAwaitingJobState.Options.ToString("G")));
			}
			if (dictionary.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				stringBuilder.Append("<table class=\"table table-vertical table-condensed\" style=\"margin-bottom:0;\">");
				stringBuilder.Append("<colgroup><col style=\"width: 1%;\"><col></colgroup>");
				foreach (KeyValuePair<string, string> keyValuePair in dictionary)
				{
					stringBuilder.Append("<tr>");
					stringBuilder.Append(string.Format("<th>{0}</th>", keyValuePair.Key));
					stringBuilder.Append(string.Format("<td>{0}</td>", keyValuePair.Value));
					stringBuilder.Append("</tr>");
				}
				stringBuilder.Append("</table>");
				return new NonEscapedString(stringBuilder.ToString());
			}
			return null;
		}

		// Token: 0x04000077 RID: 119
		public static readonly IDictionary<string, string> BackgroundStateColors = new Dictionary<string, string>();

		// Token: 0x04000078 RID: 120
		public static readonly IDictionary<string, string> ForegroundStateColors = new Dictionary<string, string>();
	}
}
