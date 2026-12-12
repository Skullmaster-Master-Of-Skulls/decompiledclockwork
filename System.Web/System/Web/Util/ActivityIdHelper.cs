using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x020001CB RID: 459
	internal sealed class ActivityIdHelper
	{
		// Token: 0x0600175E RID: 5982 RVA: 0x0004949D File Offset: 0x0004769D
		private ActivityIdHelper(ActivityIdHelper.GetCurrentDelegate getCurrentDel, ActivityIdHelper.SetAndDestroyDelegate setAndDestroyDel, ActivityIdHelper.SetAndPreserveDelegate setAndPreserveDel)
		{
			this._getCurrentDel = getCurrentDel;
			this._setAndDestroyDel = setAndDestroyDel;
			this._setAndPreserveDel = setAndPreserveDel;
		}

		// Token: 0x17000704 RID: 1796
		// (get) Token: 0x0600175F RID: 5983 RVA: 0x000494BA File Offset: 0x000476BA
		public Guid CurrentThreadActivityId
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				return this._getCurrentDel();
			}
		}

		// Token: 0x06001760 RID: 5984 RVA: 0x000494C8 File Offset: 0x000476C8
		private static ActivityIdHelper GetSingleton()
		{
			try
			{
				ActivityIdHelper.GetCurrentDelegate getCurrentDelegate = (ActivityIdHelper.GetCurrentDelegate)Delegate.CreateDelegate(typeof(ActivityIdHelper.GetCurrentDelegate), typeof(EventSource), "get_CurrentThreadActivityId", false, false);
				ActivityIdHelper.SetAndDestroyDelegate setAndDestroyDelegate = (ActivityIdHelper.SetAndDestroyDelegate)Delegate.CreateDelegate(typeof(ActivityIdHelper.SetAndDestroyDelegate), typeof(EventSource), "SetCurrentThreadActivityId", false, false);
				ActivityIdHelper.SetAndPreserveDelegate setAndPreserveDelegate = (ActivityIdHelper.SetAndPreserveDelegate)Delegate.CreateDelegate(typeof(ActivityIdHelper.SetAndPreserveDelegate), typeof(EventSource), "SetCurrentThreadActivityId", false, false);
				if (getCurrentDelegate != null && setAndDestroyDelegate != null && setAndPreserveDelegate != null)
				{
					return new ActivityIdHelper(getCurrentDelegate, setAndDestroyDelegate, setAndPreserveDelegate);
				}
			}
			catch
			{
			}
			return null;
		}

		// Token: 0x06001761 RID: 5985 RVA: 0x00049574 File Offset: 0x00047774
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetCurrentThreadActivityId(Guid activityId)
		{
			this._setAndDestroyDel(activityId);
		}

		// Token: 0x06001762 RID: 5986 RVA: 0x00049582 File Offset: 0x00047782
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public void SetCurrentThreadActivityId(Guid activityId, out Guid oldActivityThatWillContinue)
		{
			this._setAndPreserveDel(activityId, out oldActivityThatWillContinue);
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x00049594 File Offset: 0x00047794
		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public unsafe static Guid UnsafeCreateNewActivityId()
		{
			Guid baseGuid = ActivityIdHelper._baseGuid;
			*(long*)(&baseGuid) ^= Interlocked.Increment(ref ActivityIdHelper._counter);
			return baseGuid;
		}

		// Token: 0x04001707 RID: 5895
		internal static readonly ActivityIdHelper Instance = ActivityIdHelper.GetSingleton();

		// Token: 0x04001708 RID: 5896
		private static readonly Guid _baseGuid = Guid.NewGuid();

		// Token: 0x04001709 RID: 5897
		private static long _counter;

		// Token: 0x0400170A RID: 5898
		private readonly ActivityIdHelper.GetCurrentDelegate _getCurrentDel;

		// Token: 0x0400170B RID: 5899
		private readonly ActivityIdHelper.SetAndDestroyDelegate _setAndDestroyDel;

		// Token: 0x0400170C RID: 5900
		private readonly ActivityIdHelper.SetAndPreserveDelegate _setAndPreserveDel;

		// Token: 0x02000933 RID: 2355
		// (Invoke) Token: 0x06006944 RID: 26948
		private delegate Guid GetCurrentDelegate();

		// Token: 0x02000934 RID: 2356
		// (Invoke) Token: 0x06006948 RID: 26952
		private delegate void SetAndDestroyDelegate(Guid activityId);

		// Token: 0x02000935 RID: 2357
		// (Invoke) Token: 0x0600694C RID: 26956
		private delegate void SetAndPreserveDelegate(Guid activityId, out Guid oldActivityThatWillContinue);
	}
}
