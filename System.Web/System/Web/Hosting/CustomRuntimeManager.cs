using System;
using System.Collections.Concurrent;
using System.Collections.Generic;

namespace System.Web.Hosting
{
	// Token: 0x02000792 RID: 1938
	internal sealed class CustomRuntimeManager : ICustomRuntimeManager
	{
		// Token: 0x06005C86 RID: 23686 RVA: 0x00140148 File Offset: 0x0013E348
		private List<IProcessSuspendListener> GetAllSuspendListeners()
		{
			List<IProcessSuspendListener> list = new List<IProcessSuspendListener>();
			foreach (CustomRuntimeManager.CustomRuntimeRegistration customRuntimeRegistration in this._activeRegistrations.Keys)
			{
				IProcessSuspendListener processSuspendListener = customRuntimeRegistration.CustomRuntime as IProcessSuspendListener;
				if (processSuspendListener != null)
				{
					list.Add(processSuspendListener);
				}
			}
			return list;
		}

		// Token: 0x06005C87 RID: 23687 RVA: 0x001401B0 File Offset: 0x0013E3B0
		public ICustomRuntimeRegistrationToken Register(ICustomRuntime customRuntime)
		{
			CustomRuntimeManager.CustomRuntimeRegistration customRuntimeRegistration = new CustomRuntimeManager.CustomRuntimeRegistration(this, customRuntime);
			this._activeRegistrations[customRuntimeRegistration] = null;
			return customRuntimeRegistration;
		}

		// Token: 0x06005C88 RID: 23688 RVA: 0x001401D4 File Offset: 0x0013E3D4
		public Action SuspendAllCustomRuntimes()
		{
			List<IProcessSuspendListener> allSuspendListeners = this.GetAllSuspendListeners();
			if (allSuspendListeners == null || allSuspendListeners.Count == 0)
			{
				return null;
			}
			List<IProcessResumeCallback> callbacks = new List<IProcessResumeCallback>(allSuspendListeners.Count);
			foreach (IProcessSuspendListener processSuspendListener in allSuspendListeners)
			{
				IProcessResumeCallback processResumeCallback = null;
				try
				{
					processResumeCallback = processSuspendListener.Suspend();
				}
				catch (AppDomainUnloadedException)
				{
				}
				if (processResumeCallback != null)
				{
					callbacks.Add(processResumeCallback);
				}
			}
			return delegate
			{
				foreach (IProcessResumeCallback processResumeCallback2 in callbacks)
				{
					try
					{
						processResumeCallback2.Resume();
					}
					catch (AppDomainUnloadedException)
					{
					}
				}
			};
		}

		// Token: 0x040030C2 RID: 12482
		private readonly ConcurrentDictionary<CustomRuntimeManager.CustomRuntimeRegistration, object> _activeRegistrations = new ConcurrentDictionary<CustomRuntimeManager.CustomRuntimeRegistration, object>();

		// Token: 0x02000A4E RID: 2638
		private sealed class CustomRuntimeRegistration : ICustomRuntimeRegistrationToken
		{
			// Token: 0x06006EB1 RID: 28337 RVA: 0x0018A81A File Offset: 0x00188A1A
			public CustomRuntimeRegistration(CustomRuntimeManager customRuntimeManager, ICustomRuntime customRuntime)
			{
				this._customRuntimeManager = customRuntimeManager;
				this.CustomRuntime = customRuntime;
			}

			// Token: 0x17001E3C RID: 7740
			// (get) Token: 0x06006EB2 RID: 28338 RVA: 0x0018A830 File Offset: 0x00188A30
			// (set) Token: 0x06006EB3 RID: 28339 RVA: 0x0018A838 File Offset: 0x00188A38
			public ICustomRuntime CustomRuntime { get; private set; }

			// Token: 0x06006EB4 RID: 28340 RVA: 0x0018A844 File Offset: 0x00188A44
			public void Unregister()
			{
				object obj;
				bool flag = this._customRuntimeManager._activeRegistrations.TryRemove(this, out obj);
			}

			// Token: 0x04003B5C RID: 15196
			private readonly CustomRuntimeManager _customRuntimeManager;
		}
	}
}
