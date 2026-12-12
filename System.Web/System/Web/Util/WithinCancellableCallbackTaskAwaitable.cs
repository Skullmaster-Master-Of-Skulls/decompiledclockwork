using System;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Util
{
	// Token: 0x020001CE RID: 462
	internal struct WithinCancellableCallbackTaskAwaitable
	{
		// Token: 0x0600176C RID: 5996 RVA: 0x0004972B File Offset: 0x0004792B
		public WithinCancellableCallbackTaskAwaitable(HttpContext context, TaskAwaiter innerAwaiter)
		{
			this._awaiter = new WithinCancellableCallbackTaskAwaitable.WithinCancellableCallbackTaskAwaiter(context, innerAwaiter);
		}

		// Token: 0x0600176D RID: 5997 RVA: 0x0004973A File Offset: 0x0004793A
		public WithinCancellableCallbackTaskAwaitable.WithinCancellableCallbackTaskAwaiter GetAwaiter()
		{
			return this._awaiter;
		}

		// Token: 0x04001710 RID: 5904
		internal static readonly WithinCancellableCallbackTaskAwaitable Completed = new WithinCancellableCallbackTaskAwaitable(null, Task.FromResult<object>(null).GetAwaiter());

		// Token: 0x04001711 RID: 5905
		private readonly WithinCancellableCallbackTaskAwaitable.WithinCancellableCallbackTaskAwaiter _awaiter;

		// Token: 0x02000936 RID: 2358
		internal struct WithinCancellableCallbackTaskAwaiter : ICriticalNotifyCompletion, INotifyCompletion
		{
			// Token: 0x0600694F RID: 26959 RVA: 0x00176D53 File Offset: 0x00174F53
			internal WithinCancellableCallbackTaskAwaiter(HttpContext context, TaskAwaiter innerAwaiter)
			{
				this._context = context;
				this._innerAwaiter = innerAwaiter;
			}

			// Token: 0x17001D1F RID: 7455
			// (get) Token: 0x06006950 RID: 26960 RVA: 0x00176D64 File Offset: 0x00174F64
			public bool IsCompleted
			{
				get
				{
					return this._innerAwaiter.IsCompleted;
				}
			}

			// Token: 0x06006951 RID: 26961 RVA: 0x00176D80 File Offset: 0x00174F80
			public void GetResult()
			{
				this._innerAwaiter.GetResult();
				HttpContext context = this._context;
				if (context != null)
				{
					context.Response.ObserveResponseEndCalled();
				}
			}

			// Token: 0x06006952 RID: 26962 RVA: 0x00176DB0 File Offset: 0x00174FB0
			public void OnCompleted(Action continuation)
			{
				Action action = this.WrapContinuation(continuation);
				this._innerAwaiter.OnCompleted(action);
			}

			// Token: 0x06006953 RID: 26963 RVA: 0x00176DD4 File Offset: 0x00174FD4
			[SecurityPermission(SecurityAction.LinkDemand, Unrestricted = true)]
			public void UnsafeOnCompleted(Action continuation)
			{
				Action action = this.WrapContinuation(continuation);
				this._innerAwaiter.UnsafeOnCompleted(action);
			}

			// Token: 0x06006954 RID: 26964 RVA: 0x00176DF8 File Offset: 0x00174FF8
			private Action WrapContinuation(Action continuation)
			{
				HttpContext context = this._context;
				if (context == null)
				{
					return continuation;
				}
				return delegate
				{
					context.InvokeCancellableCallback(WithinCancellableCallbackTaskAwaitable.WithinCancellableCallbackTaskAwaiter._shunt, continuation);
				};
			}

			// Token: 0x04003792 RID: 14226
			private static readonly WaitCallback _shunt = delegate(object state)
			{
				((Action)state)();
			};

			// Token: 0x04003793 RID: 14227
			private readonly HttpContext _context;

			// Token: 0x04003794 RID: 14228
			private readonly TaskAwaiter _innerAwaiter;
		}
	}
}
