using System;

namespace System.Web.Mvc
{
	/// <summary>Provides the context for using the <see cref="T:System.Web.Mvc.HandleErrorAttribute" /> class.</summary>
	// Token: 0x0200016A RID: 362
	public class ExceptionContext : ControllerContext
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ExceptionContext" /> class.</summary>
		// Token: 0x06000970 RID: 2416 RVA: 0x0001A8B7 File Offset: 0x00018AB7
		public ExceptionContext()
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ExceptionContext" /> class for the specified exception by using the specified controller context.</summary>
		/// <param name="controllerContext">The controller context.</param>
		/// <param name="exception">The exception.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="exception" /> parameter is null.</exception>
		// Token: 0x06000971 RID: 2417 RVA: 0x0001A8BF File Offset: 0x00018ABF
		public ExceptionContext(ControllerContext controllerContext, Exception exception)
			: base(controllerContext)
		{
			if (exception == null)
			{
				throw new ArgumentNullException("exception");
			}
			this.Exception = exception;
		}

		/// <summary>Gets or sets the exception object.</summary>
		/// <returns>The exception object.</returns>
		// Token: 0x1700022B RID: 555
		// (get) Token: 0x06000972 RID: 2418 RVA: 0x0001A8DD File Offset: 0x00018ADD
		// (set) Token: 0x06000973 RID: 2419 RVA: 0x0001A8E5 File Offset: 0x00018AE5
		public virtual Exception Exception { get; set; }

		/// <summary>Gets or sets a value that indicates whether the exception has been handled.</summary>
		/// <returns>true if the exception has been handled; otherwise, false.</returns>
		// Token: 0x1700022C RID: 556
		// (get) Token: 0x06000974 RID: 2420 RVA: 0x0001A8EE File Offset: 0x00018AEE
		// (set) Token: 0x06000975 RID: 2421 RVA: 0x0001A8F6 File Offset: 0x00018AF6
		public bool ExceptionHandled { get; set; }

		/// <summary>Gets or sets the action result.</summary>
		/// <returns>The action result.</returns>
		// Token: 0x1700022D RID: 557
		// (get) Token: 0x06000976 RID: 2422 RVA: 0x0001A8FF File Offset: 0x00018AFF
		// (set) Token: 0x06000977 RID: 2423 RVA: 0x0001A910 File Offset: 0x00018B10
		public ActionResult Result
		{
			get
			{
				return this._result ?? EmptyResult.Instance;
			}
			set
			{
				this._result = value;
			}
		}

		// Token: 0x04000288 RID: 648
		private ActionResult _result;
	}
}
