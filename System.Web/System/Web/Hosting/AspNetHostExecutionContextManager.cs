using System;
using System.Security.Permissions;
using System.Threading;

namespace System.Web.Hosting
{
	// Token: 0x0200079B RID: 1947
	[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
	internal sealed class AspNetHostExecutionContextManager : HostExecutionContextManager
	{
		// Token: 0x06005CA1 RID: 23713 RVA: 0x00140434 File Offset: 0x0013E634
		public override HostExecutionContext Capture()
		{
			ThreadContext threadContext = ThreadContext.Current;
			if (threadContext != null)
			{
				return new AspNetHostExecutionContextManager.AspNetHostExecutionContext(base.Capture(), threadContext.HttpContext.ThreadContextId);
			}
			return base.Capture();
		}

		// Token: 0x06005CA2 RID: 23714 RVA: 0x00140468 File Offset: 0x0013E668
		public override void Revert(object previousState)
		{
			AspNetHostExecutionContextManager.RevertAction revertAction = previousState as AspNetHostExecutionContextManager.RevertAction;
			if (revertAction != null)
			{
				revertAction();
				return;
			}
			base.Revert(previousState);
		}

		// Token: 0x06005CA3 RID: 23715 RVA: 0x00140490 File Offset: 0x0013E690
		public override object SetHostExecutionContext(HostExecutionContext hostExecutionContext)
		{
			AspNetHostExecutionContextManager.AspNetHostExecutionContext aspNetHostExecutionContext = hostExecutionContext as AspNetHostExecutionContextManager.AspNetHostExecutionContext;
			if (aspNetHostExecutionContext == null)
			{
				return base.SetHostExecutionContext(hostExecutionContext);
			}
			object baseRevertParameter = null;
			if (aspNetHostExecutionContext.BaseContext != null)
			{
				baseRevertParameter = base.SetHostExecutionContext(aspNetHostExecutionContext.BaseContext);
			}
			ThreadContext threadContext = ThreadContext.Current;
			if (threadContext != null && threadContext.HttpContext.ThreadContextId == aspNetHostExecutionContext.HttpContextThreadContextId)
			{
				Action threadContextCleanupAction = threadContext.EnterExecutionContext();
				return new AspNetHostExecutionContextManager.RevertAction(delegate
				{
					threadContextCleanupAction();
					if (baseRevertParameter != null)
					{
						this.<>n__0(baseRevertParameter);
					}
				});
			}
			return baseRevertParameter;
		}

		// Token: 0x02000A52 RID: 2642
		// (Invoke) Token: 0x06006EC0 RID: 28352
		private delegate void RevertAction();

		// Token: 0x02000A53 RID: 2643
		private sealed class AspNetHostExecutionContext : HostExecutionContext
		{
			// Token: 0x06006EC3 RID: 28355 RVA: 0x0018AA9B File Offset: 0x00188C9B
			internal AspNetHostExecutionContext(HostExecutionContext baseContext, object httpContextThreadContextId)
			{
				this.BaseContext = baseContext;
				this.HttpContextThreadContextId = httpContextThreadContextId;
			}

			// Token: 0x06006EC4 RID: 28356 RVA: 0x0018AAB1 File Offset: 0x00188CB1
			private AspNetHostExecutionContext(AspNetHostExecutionContextManager.AspNetHostExecutionContext original)
				: this(AspNetHostExecutionContextManager.AspNetHostExecutionContext.CreateCopyHelper(original.BaseContext), original.HttpContextThreadContextId)
			{
			}

			// Token: 0x06006EC5 RID: 28357 RVA: 0x0018AACA File Offset: 0x00188CCA
			public override HostExecutionContext CreateCopy()
			{
				return new AspNetHostExecutionContextManager.AspNetHostExecutionContext(this);
			}

			// Token: 0x06006EC6 RID: 28358 RVA: 0x0018AAD2 File Offset: 0x00188CD2
			private static HostExecutionContext CreateCopyHelper(HostExecutionContext hostExecutionContext)
			{
				if (hostExecutionContext == null)
				{
					return null;
				}
				return hostExecutionContext.CreateCopy();
			}

			// Token: 0x06006EC7 RID: 28359 RVA: 0x0018AADF File Offset: 0x00188CDF
			public override void Dispose(bool disposing)
			{
				if (disposing && this.BaseContext != null)
				{
					this.BaseContext.Dispose();
				}
			}

			// Token: 0x04003B65 RID: 15205
			public readonly HostExecutionContext BaseContext;

			// Token: 0x04003B66 RID: 15206
			public readonly object HttpContextThreadContextId;
		}
	}
}
