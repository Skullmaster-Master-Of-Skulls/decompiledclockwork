using System;
using System.Runtime.InteropServices;

namespace System.Web.Util
{
	// Token: 0x02000231 RID: 561
	internal class WrappedWorkItemCallback
	{
		// Token: 0x06001A8E RID: 6798 RVA: 0x000535DB File Offset: 0x000517DB
		internal WrappedWorkItemCallback(WorkItemCallback callback)
		{
			this._originalCallback = callback;
			this._wrapperCallback = new WorkItemCallback(this.OnCallback);
		}

		// Token: 0x06001A8F RID: 6799 RVA: 0x000535FC File Offset: 0x000517FC
		internal void Post()
		{
			this._rootedThis = GCHandle.Alloc(this);
			if (UnsafeNativeMethods.PostThreadPoolWorkItem(this._wrapperCallback) != 1)
			{
				this._rootedThis.Free();
				throw new HttpException(SR.GetString("Cannot_post_workitem"));
			}
		}

		// Token: 0x06001A90 RID: 6800 RVA: 0x00053633 File Offset: 0x00051833
		private void OnCallback()
		{
			this._rootedThis.Free();
			this._originalCallback();
		}

		// Token: 0x04001843 RID: 6211
		private GCHandle _rootedThis;

		// Token: 0x04001844 RID: 6212
		private WorkItemCallback _originalCallback;

		// Token: 0x04001845 RID: 6213
		private WorkItemCallback _wrapperCallback;
	}
}
