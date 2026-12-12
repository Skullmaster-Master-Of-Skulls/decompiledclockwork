using System;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.ExceptionHandling
{
	/// <summary>Represents an unhandled exception handler.</summary>
	// Token: 0x02000040 RID: 64
	public abstract class ExceptionHandler : IExceptionHandler
	{
		/// <returns>Returns <see cref="T:System.Threading.Tasks.Task" />.</returns>
		// Token: 0x06000175 RID: 373 RVA: 0x00007738 File Offset: 0x00005938
		Task IExceptionHandler.HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			ExceptionContext exceptionContext = context.ExceptionContext;
			if (!this.ShouldHandle(context))
			{
				return TaskHelpers.Completed();
			}
			return this.HandleAsync(context, cancellationToken);
		}

		/// <summary>When overridden in a derived class, handles the exception asynchronously.</summary>
		/// <returns>A task representing the asynchronous exception handling operation.</returns>
		/// <param name="context">The exception handler context.</param>
		/// <param name="cancellationToken">The token to monitor for cancellation requests.</param>
		// Token: 0x06000176 RID: 374 RVA: 0x00007766 File Offset: 0x00005966
		public virtual Task HandleAsync(ExceptionHandlerContext context, CancellationToken cancellationToken)
		{
			this.Handle(context);
			return TaskHelpers.Completed();
		}

		/// <summary>When overridden in a derived class, handles the exception synchronously.</summary>
		/// <param name="context">The exception handler context.</param>
		// Token: 0x06000177 RID: 375 RVA: 0x00007774 File Offset: 0x00005974
		public virtual void Handle(ExceptionHandlerContext context)
		{
		}

		/// <summary>Determines whether the exception should be handled.</summary>
		/// <returns>true if the exception should be handled; otherwise, false.</returns>
		/// <param name="context">The exception handler context.</param>
		// Token: 0x06000178 RID: 376 RVA: 0x00007778 File Offset: 0x00005978
		public virtual bool ShouldHandle(ExceptionHandlerContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			ExceptionContext exceptionContext = context.ExceptionContext;
			ExceptionContextCatchBlock catchBlock = exceptionContext.CatchBlock;
			return catchBlock.IsTopLevel;
		}
	}
}
