using System;
using System.Net.Http;
using System.Runtime.ExceptionServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.Properties;

namespace System.Web.Http.Filters
{
	/// <summary>Represents the base class for all action-filter attributes.</summary>
	// Token: 0x020000F1 RID: 241
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = true)]
	public abstract class ActionFilterAttribute : FilterAttribute, IActionFilter, IFilter
	{
		/// <summary>Occurs before the action method is invoked.</summary>
		/// <param name="actionContext">The action context.</param>
		// Token: 0x060005FF RID: 1535 RVA: 0x00013B49 File Offset: 0x00011D49
		public virtual void OnActionExecuting(HttpActionContext actionContext)
		{
		}

		/// <summary>Occurs after the action method is invoked.</summary>
		/// <param name="actionExecutedContext">The action executed context.</param>
		// Token: 0x06000600 RID: 1536 RVA: 0x00013B4B File Offset: 0x00011D4B
		public virtual void OnActionExecuted(HttpActionExecutedContext actionExecutedContext)
		{
		}

		// Token: 0x06000601 RID: 1537 RVA: 0x00013B50 File Offset: 0x00011D50
		public virtual Task OnActionExecutingAsync(HttpActionContext actionContext, CancellationToken cancellationToken)
		{
			try
			{
				this.OnActionExecuting(actionContext);
			}
			catch (Exception ex)
			{
				return TaskHelpers.FromError(ex);
			}
			return TaskHelpers.Completed();
		}

		// Token: 0x06000602 RID: 1538 RVA: 0x00013B88 File Offset: 0x00011D88
		public virtual Task OnActionExecutedAsync(HttpActionExecutedContext actionExecutedContext, CancellationToken cancellationToken)
		{
			try
			{
				this.OnActionExecuted(actionExecutedContext);
			}
			catch (Exception ex)
			{
				return TaskHelpers.FromError(ex);
			}
			return TaskHelpers.Completed();
		}

		/// <summary>Executes the filter action asynchronously.</summary>
		/// <returns>The newly created task for this operation.</returns>
		/// <param name="actionContext">The action context.</param>
		/// <param name="cancellationToken">The cancellation token assigned for this task.</param>
		/// <param name="continuation">The delegate function to continue after the action method is invoked.</param>
		// Token: 0x06000603 RID: 1539 RVA: 0x00013BC0 File Offset: 0x00011DC0
		Task<HttpResponseMessage> IActionFilter.ExecuteActionFilterAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
		{
			if (actionContext == null)
			{
				throw Error.ArgumentNull("actionContext");
			}
			if (continuation == null)
			{
				throw Error.ArgumentNull("continuation");
			}
			return this.ExecuteActionFilterAsyncCore(actionContext, cancellationToken, continuation);
		}

		// Token: 0x06000604 RID: 1540 RVA: 0x00013D7C File Offset: 0x00011F7C
		private async Task<HttpResponseMessage> ExecuteActionFilterAsyncCore(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
		{
			await this.OnActionExecutingAsync(actionContext, cancellationToken);
			HttpResponseMessage httpResponseMessage;
			if (actionContext.Response != null)
			{
				httpResponseMessage = actionContext.Response;
			}
			else
			{
				httpResponseMessage = await this.CallOnActionExecutedAsync(actionContext, cancellationToken, continuation);
			}
			return httpResponseMessage;
		}

		// Token: 0x06000605 RID: 1541 RVA: 0x000140A4 File Offset: 0x000122A4
		private async Task<HttpResponseMessage> CallOnActionExecutedAsync(HttpActionContext actionContext, CancellationToken cancellationToken, Func<Task<HttpResponseMessage>> continuation)
		{
			cancellationToken.ThrowIfCancellationRequested();
			HttpResponseMessage response = null;
			ExceptionDispatchInfo exceptionInfo = null;
			try
			{
				response = await continuation();
			}
			catch (Exception ex)
			{
				exceptionInfo = ExceptionDispatchInfo.Capture(ex);
			}
			Exception exception;
			if (exceptionInfo == null)
			{
				exception = null;
			}
			else
			{
				exception = exceptionInfo.SourceException;
			}
			HttpActionExecutedContext executedContext = new HttpActionExecutedContext(actionContext, exception)
			{
				Response = response
			};
			try
			{
				await this.OnActionExecutedAsync(executedContext, cancellationToken);
			}
			catch
			{
				actionContext.Response = null;
				throw;
			}
			if (executedContext.Response != null)
			{
				return executedContext.Response;
			}
			Exception newException = executedContext.Exception;
			if (newException != null)
			{
				if (newException != exception)
				{
					throw newException;
				}
				exceptionInfo.Throw();
			}
			throw Error.InvalidOperation(SRResources.ActionFilterAttribute_MustSupplyResponseOrException, new object[] { base.GetType().Name });
		}
	}
}
