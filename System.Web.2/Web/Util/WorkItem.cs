using System;
using System.Security.Permissions;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x0200079F RID: 1951
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class WorkItem
	{
		// Token: 0x06005D78 RID: 23928 RVA: 0x00176547 File Offset: 0x00175547
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static void Post(WorkItemCallback callback)
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(SR.GetString("RequiresNT"));
			}
			WorkItem.PostInternal(callback);
		}

		// Token: 0x06005D79 RID: 23929 RVA: 0x0017656C File Offset: 0x0017556C
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static void CallCallbackWithAssert(WorkItemCallback callback)
		{
			callback();
		}

		// Token: 0x06005D7A RID: 23930 RVA: 0x00176574 File Offset: 0x00175574
		private static void OnQueueUserWorkItemCompletion(object state)
		{
			WorkItemCallback workItemCallback = state as WorkItemCallback;
			if (workItemCallback != null)
			{
				WorkItem.CallCallbackWithAssert(workItemCallback);
			}
		}

		// Token: 0x06005D7B RID: 23931 RVA: 0x00176594 File Offset: 0x00175594
		internal static void PostInternal(WorkItemCallback callback)
		{
			if (WorkItem._useQueueUserWorkItem)
			{
				ThreadPool.QueueUserWorkItem(WorkItem._onQueueUserWorkItemCompletion, callback);
				return;
			}
			WrappedWorkItemCallback wrappedWorkItemCallback = new WrappedWorkItemCallback(callback);
			wrappedWorkItemCallback.Post();
		}

		// Token: 0x040031DB RID: 12763
		private static bool _useQueueUserWorkItem = true;

		// Token: 0x040031DC RID: 12764
		private static WaitCallback _onQueueUserWorkItemCompletion = new WaitCallback(WorkItem.OnQueueUserWorkItemCompletion);
	}
}
