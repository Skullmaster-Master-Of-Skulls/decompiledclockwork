using System;
using System.Globalization;
using System.Threading;
using Hangfire.Client;
using Hangfire.Common;
using Hangfire.Server;

namespace Hangfire
{
	// Token: 0x02000035 RID: 53
	public sealed class CaptureCultureAttribute : JobFilterAttribute, IClientFilter, IServerFilter
	{
		// Token: 0x0600019D RID: 413 RVA: 0x00006498 File Offset: 0x00004698
		public void OnCreating(CreatingContext filterContext)
		{
			if (filterContext == null)
			{
				throw new ArgumentNullException("filterContext");
			}
			filterContext.SetJobParameter("CurrentCulture", CultureInfo.CurrentCulture.Name);
			filterContext.SetJobParameter("CurrentUICulture", CultureInfo.CurrentUICulture.Name);
		}

		// Token: 0x0600019E RID: 414 RVA: 0x000064E4 File Offset: 0x000046E4
		public void OnCreated(CreatedContext filterContext)
		{
		}

		// Token: 0x0600019F RID: 415 RVA: 0x000064E8 File Offset: 0x000046E8
		public void OnPerforming(PerformingContext filterContext)
		{
			string jobParameter = filterContext.GetJobParameter<string>("CurrentCulture");
			string jobParameter2 = filterContext.GetJobParameter<string>("CurrentUICulture");
			if (!string.IsNullOrEmpty(jobParameter))
			{
				filterContext.Items["PreviousCulture"] = CultureInfo.CurrentCulture;
				CaptureCultureAttribute.SetCurrentCulture(new CultureInfo(jobParameter));
			}
			if (!string.IsNullOrEmpty(jobParameter2))
			{
				filterContext.Items["PreviousUICulture"] = CultureInfo.CurrentUICulture;
				CaptureCultureAttribute.SetCurrentUICulture(new CultureInfo(jobParameter2));
			}
		}

		// Token: 0x060001A0 RID: 416 RVA: 0x00006568 File Offset: 0x00004768
		public void OnPerformed(PerformedContext filterContext)
		{
			if (filterContext == null)
			{
				throw new ArgumentNullException("filterContext");
			}
			if (filterContext.Items.ContainsKey("PreviousCulture"))
			{
				CaptureCultureAttribute.SetCurrentCulture((CultureInfo)filterContext.Items["PreviousCulture"]);
			}
			if (filterContext.Items.ContainsKey("PreviousUICulture"))
			{
				CaptureCultureAttribute.SetCurrentUICulture((CultureInfo)filterContext.Items["PreviousUICulture"]);
			}
		}

		// Token: 0x060001A1 RID: 417 RVA: 0x000065E8 File Offset: 0x000047E8
		private static void SetCurrentCulture(CultureInfo value)
		{
			Thread.CurrentThread.CurrentCulture = value;
		}

		// Token: 0x060001A2 RID: 418 RVA: 0x000065F8 File Offset: 0x000047F8
		private static void SetCurrentUICulture(CultureInfo value)
		{
			Thread.CurrentThread.CurrentUICulture = value;
		}
	}
}
