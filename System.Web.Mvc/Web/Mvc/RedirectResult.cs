using System;
using System.Web.Mvc.Properties;

namespace System.Web.Mvc
{
	/// <summary>Controls the processing of application actions by redirecting to a specified URI.</summary>
	// Token: 0x020001E0 RID: 480
	public class RedirectResult : ActionResult
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class.</summary>
		/// <param name="url">The target URL.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="url" /> parameter is null.</exception>
		// Token: 0x06000E6B RID: 3691 RVA: 0x0002613F File Offset: 0x0002433F
		public RedirectResult(string url)
			: this(url, false)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.RedirectResult" /> class using the specified URL and permanent-redirection flag.</summary>
		/// <param name="url">The URL.</param>
		/// <param name="permanent">A value that indicates whether the redirection should be permanent.</param>
		// Token: 0x06000E6C RID: 3692 RVA: 0x00026149 File Offset: 0x00024349
		public RedirectResult(string url, bool permanent)
		{
			if (string.IsNullOrEmpty(url))
			{
				throw new ArgumentException(MvcResources.Common_NullOrEmpty, "url");
			}
			this.Permanent = permanent;
			this.Url = url;
		}

		/// <summary>Gets a value that indicates whether the redirection should be permanent.</summary>
		/// <returns>true if the redirection should be permanent; otherwise, false.</returns>
		// Token: 0x1700032E RID: 814
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x00026177 File Offset: 0x00024377
		// (set) Token: 0x06000E6E RID: 3694 RVA: 0x0002617F File Offset: 0x0002437F
		public bool Permanent { get; private set; }

		/// <summary>Gets or sets the target URL.</summary>
		/// <returns>The target URL.</returns>
		// Token: 0x1700032F RID: 815
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x00026188 File Offset: 0x00024388
		// (set) Token: 0x06000E70 RID: 3696 RVA: 0x00026190 File Offset: 0x00024390
		public string Url { get; private set; }

		/// <summary>Enables processing of the result of an action method by a custom type that inherits from the <see cref="T:System.Web.Mvc.ActionResult" /> class.</summary>
		/// <param name="context">The context within which the result is executed.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="context" /> parameter is null.</exception>
		// Token: 0x06000E71 RID: 3697 RVA: 0x0002619C File Offset: 0x0002439C
		public override void ExecuteResult(ControllerContext context)
		{
			if (context == null)
			{
				throw new ArgumentNullException("context");
			}
			if (context.IsChildAction)
			{
				throw new InvalidOperationException(MvcResources.RedirectAction_CannotRedirectInChildAction);
			}
			string text = UrlHelper.GenerateContentUrl(this.Url, context.HttpContext);
			context.Controller.TempData.Keep();
			if (this.Permanent)
			{
				context.HttpContext.Response.RedirectPermanent(text, false);
				return;
			}
			context.HttpContext.Response.Redirect(text, false);
		}
	}
}
