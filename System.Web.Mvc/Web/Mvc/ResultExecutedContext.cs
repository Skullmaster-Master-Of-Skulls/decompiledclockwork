using System;

namespace System.Web.Mvc
{
	/// <summary>Provides the context for the <see cref="M:System.Web.Mvc.ActionFilterAttribute.OnResultExecuted(System.Web.Mvc.ResultExecutedContext)" /> method of the <see cref="T:System.Web.Mvc.ActionFilterAttribute" /> class.</summary>
	// Token: 0x0200016B RID: 363
	public class ResultExecutedContext : ControllerContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ResultExecutedContext" /> class.</summary>
		// Token: 0x06000978 RID: 2424 RVA: 0x0001A919 File Offset: 0x00018B19
		public ResultExecutedContext()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ResultExecutedContext" /> class.</summary>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="result">The result object.</param>
		/// <param name="canceled">true to cancel execution; otherwise, false.</param>
		/// <param name="exception">The exception object.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="result" /> parameter is null.</exception>
		// Token: 0x06000979 RID: 2425 RVA: 0x0001A921 File Offset: 0x00018B21
		public ResultExecutedContext(ControllerContext controllerContext, ActionResult result, bool canceled, Exception exception)
			: base(controllerContext)
		{
			if (result == null)
			{
				throw new ArgumentNullException("result");
			}
			this.Result = result;
			this.Canceled = canceled;
			this.Exception = exception;
		}

		/// <summary>Gets or sets a value that indicates whether this <see cref="T:System.Web.Mvc.ResultExecutedContext" /> instance is canceled.</summary>
		/// <returns>true if the instance is canceled; otherwise, false.</returns>
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x0600097A RID: 2426 RVA: 0x0001A94E File Offset: 0x00018B4E
		// (set) Token: 0x0600097B RID: 2427 RVA: 0x0001A956 File Offset: 0x00018B56
		public virtual bool Canceled { get; set; }

		/// <summary>Gets or sets the exception object.</summary>
		/// <returns>The exception object.</returns>
		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600097C RID: 2428 RVA: 0x0001A95F File Offset: 0x00018B5F
		// (set) Token: 0x0600097D RID: 2429 RVA: 0x0001A967 File Offset: 0x00018B67
		public virtual Exception Exception { get; set; }

		/// <summary>Gets or sets a value that indicates whether the exception has been handled.</summary>
		/// <returns>true if the exception has been handled; otherwise, false.</returns>
		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600097E RID: 2430 RVA: 0x0001A970 File Offset: 0x00018B70
		// (set) Token: 0x0600097F RID: 2431 RVA: 0x0001A978 File Offset: 0x00018B78
		public bool ExceptionHandled { get; set; }

		/// <summary>Gets or sets the action result.</summary>
		/// <returns>The action result.</returns>
		// Token: 0x17000231 RID: 561
		// (get) Token: 0x06000980 RID: 2432 RVA: 0x0001A981 File Offset: 0x00018B81
		// (set) Token: 0x06000981 RID: 2433 RVA: 0x0001A989 File Offset: 0x00018B89
		public virtual ActionResult Result { get; set; }
	}
}
