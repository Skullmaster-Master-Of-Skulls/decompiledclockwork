using System;
using System.Web.Util;

namespace System.Web.SessionState
{
	// Token: 0x02000374 RID: 884
	internal class SessionOnEndTarget
	{
		// Token: 0x06002AD8 RID: 10968 RVA: 0x000BD52B File Offset: 0x000BC52B
		internal SessionOnEndTarget()
		{
		}

		// Token: 0x17000930 RID: 2352
		// (get) Token: 0x06002AD9 RID: 10969 RVA: 0x000BD533 File Offset: 0x000BC533
		// (set) Token: 0x06002ADA RID: 10970 RVA: 0x000BD53B File Offset: 0x000BC53B
		internal int SessionEndEventHandlerCount
		{
			get
			{
				return this._sessionEndEventHandlerCount;
			}
			set
			{
				this._sessionEndEventHandlerCount = value;
			}
		}

		// Token: 0x06002ADB RID: 10971 RVA: 0x000BD544 File Offset: 0x000BC544
		internal void RaiseOnEnd(HttpSessionState sessionState)
		{
			if (this._sessionEndEventHandlerCount > 0)
			{
				HttpApplicationFactory.EndSession(sessionState, this, EventArgs.Empty);
			}
		}

		// Token: 0x06002ADC RID: 10972 RVA: 0x000BD55C File Offset: 0x000BC55C
		internal void RaiseSessionOnEnd(string id, SessionStateStoreData item)
		{
			HttpSessionStateContainer httpSessionStateContainer = new HttpSessionStateContainer(id, item.Items, item.StaticObjects, item.Timeout, false, SessionStateModule.s_configCookieless, SessionStateModule.s_configMode, true);
			HttpSessionState httpSessionState = new HttpSessionState(httpSessionStateContainer);
			if (HttpRuntime.ShutdownInProgress)
			{
				this.RaiseOnEnd(httpSessionState);
				return;
			}
			SessionOnEndTargetWorkItem sessionOnEndTargetWorkItem = new SessionOnEndTargetWorkItem(this, httpSessionState);
			WorkItem.PostInternal(new WorkItemCallback(sessionOnEndTargetWorkItem.RaiseOnEndCallback));
		}

		// Token: 0x04001F80 RID: 8064
		internal int _sessionEndEventHandlerCount;
	}
}
