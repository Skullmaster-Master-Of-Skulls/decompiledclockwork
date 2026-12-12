using System;
using System.Security.Permissions;
using System.Threading;

namespace System.Web.Util
{
	/// <summary>Provides the ability to move work items to another thread for execution.</summary>
	// Token: 0x02000230 RID: 560
	public class WorkItem
	{
		/// <summary>Moves a work item to a separate thread for execution.</summary>
		/// <param name="callback">A <see cref="T:System.Web.Util.WorkItemCallback" /> that represents the method that is to be called on a separate thread.</param>
		/// <exception cref="T:System.PlatformNotSupportedException">The operating system is not Windows NT or later.</exception>
		// Token: 0x06001A88 RID: 6792 RVA: 0x00053547 File Offset: 0x00051747
		[SecurityPermission(SecurityAction.Demand, Unrestricted = true)]
		public static void Post(WorkItemCallback callback)
		{
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(SR.GetString("RequiresNT"));
			}
			WorkItem.PostInternal(callback);
		}

		// Token: 0x06001A89 RID: 6793 RVA: 0x0005356C File Offset: 0x0005176C
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private static void CallCallbackWithAssert(WorkItemCallback callback)
		{
			callback();
		}

		// Token: 0x06001A8A RID: 6794 RVA: 0x00053574 File Offset: 0x00051774
		private static void OnQueueUserWorkItemCompletion(object state)
		{
			WorkItemCallback workItemCallback = state as WorkItemCallback;
			if (workItemCallback != null)
			{
				WorkItem.CallCallbackWithAssert(workItemCallback);
			}
		}

		// Token: 0x06001A8B RID: 6795 RVA: 0x00053594 File Offset: 0x00051794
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

		// Token: 0x04001841 RID: 6209
		private static bool _useQueueUserWorkItem = true;

		// Token: 0x04001842 RID: 6210
		private static WaitCallback _onQueueUserWorkItemCompletion = new WaitCallback(WorkItem.OnQueueUserWorkItemCompletion);
	}
}
