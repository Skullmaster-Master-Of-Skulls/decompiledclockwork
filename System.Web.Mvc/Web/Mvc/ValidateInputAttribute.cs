using System;

namespace System.Web.Mvc
{
	/// <summary>Represents an attribute that is used to mark action methods whose input must be validated.</summary>
	// Token: 0x0200019D RID: 413
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, Inherited = true, AllowMultiple = false)]
	public class ValidateInputAttribute : FilterAttribute, IAuthorizationFilter
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Web.Mvc.ValidateInputAttribute" /> class.</summary>
		/// <param name="enableValidation">true to enable validation.</param>
		// Token: 0x06000B9B RID: 2971 RVA: 0x0001E77B File Offset: 0x0001C97B
		public ValidateInputAttribute(bool enableValidation)
		{
			this.EnableValidation = enableValidation;
		}

		/// <summary>Gets or sets a value that indicates whether to enable validation.</summary>
		/// <returns>true if validation is enabled; otherwise, false.</returns>
		// Token: 0x170002AF RID: 687
		// (get) Token: 0x06000B9C RID: 2972 RVA: 0x0001E78A File Offset: 0x0001C98A
		// (set) Token: 0x06000B9D RID: 2973 RVA: 0x0001E792 File Offset: 0x0001C992
		public bool EnableValidation { get; private set; }

		/// <summary>Called when authorization is required.</summary>
		/// <param name="filterContext">The filter context.</param>
		/// <exception cref="T:System.ArgumentNullException">The <paramref name="filterContext" /> parameter is null.</exception>
		// Token: 0x06000B9E RID: 2974 RVA: 0x0001E79B File Offset: 0x0001C99B
		public virtual void OnAuthorization(AuthorizationContext filterContext)
		{
			if (filterContext == null)
			{
				throw new ArgumentNullException("filterContext");
			}
			filterContext.Controller.ValidateRequest = this.EnableValidation;
		}
	}
}
