using System;
using System.Collections.Generic;
using System.Reflection;
using Hangfire.Dashboard;

namespace Hangfire.Batches.Dashboard
{
	// Token: 0x02000036 RID: 54
	internal static class HtmlHelperExtensions
	{
		// Token: 0x0600014E RID: 334 RVA: 0x00009468 File Offset: 0x00007668
		public static NonEscapedString BatchId(this HtmlHelper html, string batchId, bool shorten = true)
		{
			Guid guid;
			return new NonEscapedString(Guid.TryParse(batchId, out guid) ? (shorten ? (batchId.Substring(0, 8) + "…") : batchId) : ("#" + batchId));
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000094AC File Offset: 0x000076AC
		public static NonEscapedString BatchIdLink(this HtmlHelper helper, string batchId, bool shorten = true)
		{
			RazorPage razorPage = HtmlHelperExtensions.HtmlHelperPage.GetValue(helper) as RazorPage;
			if (razorPage != null)
			{
				return helper.Raw(string.Format("<a href=\"{0}\">{1}</a>", razorPage.Url.BatchDetails(batchId), helper.BatchId(batchId, shorten)));
			}
			return null;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x000094F3 File Offset: 0x000076F3
		public static NonEscapedString BatchSidebar(this HtmlHelper html)
		{
			return html.SidebarMenu(BatchesSidebarMenu.Items);
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00009500 File Offset: 0x00007700
		public static NonEscapedString BatchHeader(this HtmlHelper html, string batchId)
		{
			return html.RenderPartial(new _BatchHeader(batchId));
		}

		// Token: 0x06000152 RID: 338 RVA: 0x0000950E File Offset: 0x0000770E
		public static NonEscapedString BatchJobList(this HtmlHelper html, Pager pager, ICollection<string> jobIds, ICollection<string> batchIds)
		{
			return html.RenderPartial(new _BatchJobList(pager, jobIds, batchIds));
		}

		// Token: 0x06000153 RID: 339 RVA: 0x0000951E File Offset: 0x0000771E
		public static string BatchTitle(this HtmlHelper html, IDictionary<string, string> batchData)
		{
			if (batchData == null || !batchData.ContainsKey("Description") || string.IsNullOrWhiteSpace(batchData["Description"]))
			{
				return "Batch";
			}
			return batchData["Description"];
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00009553 File Offset: 0x00007753
		public static string BatchSubtitle(this HtmlHelper html, IDictionary<string, string> batchData)
		{
			if (batchData == null || !batchData.ContainsKey("Description") || string.IsNullOrWhiteSpace(batchData["Description"]))
			{
				return null;
			}
			return "Batch";
		}

		// Token: 0x0400007B RID: 123
		private static readonly Type HtmlHelperType = Type.GetType("Hangfire.Dashboard.HtmlHelper, Hangfire.Core", false);

		// Token: 0x0400007C RID: 124
		private static readonly FieldInfo HtmlHelperPage = HtmlHelperExtensions.HtmlHelperType.GetTypeInfo().GetDeclaredField("_page");
	}
}
