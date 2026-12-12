using System;
using System.Threading.Tasks;

namespace Microsoft.Owin.Security.Cookies
{
	/// <summary>
	/// This default implementation of the ICookieAuthenticationProvider may be used if the
	/// application only needs to override a few of the interface methods. This may be used as a base class
	/// or may be instantiated directly.
	/// </summary>
	// Token: 0x0200000A RID: 10
	public class CookieAuthenticationProvider : ICookieAuthenticationProvider
	{
		/// <summary>
		/// Create a new instance of the default provider.
		/// </summary>
		// Token: 0x06000034 RID: 52 RVA: 0x00003818 File Offset: 0x00001A18
		public CookieAuthenticationProvider()
		{
			this.OnValidateIdentity = (CookieValidateIdentityContext context) => Task.FromResult<object>(null);
			this.OnResponseSignIn = delegate(CookieResponseSignInContext context)
			{
			};
			this.OnResponseSignedIn = delegate(CookieResponseSignedInContext context)
			{
			};
			this.OnResponseSignOut = delegate(CookieResponseSignOutContext context)
			{
			};
			this.OnApplyRedirect = DefaultBehavior.ApplyRedirect;
			this.OnException = delegate(CookieExceptionContext context)
			{
			};
		}

		/// <summary>
		/// A delegate assigned to this property will be invoked when the related method is called
		/// </summary>
		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000035 RID: 53 RVA: 0x000038E5 File Offset: 0x00001AE5
		// (set) Token: 0x06000036 RID: 54 RVA: 0x000038ED File Offset: 0x00001AED
		public Func<CookieValidateIdentityContext, Task> OnValidateIdentity { get; set; }

		/// <summary>
		/// A delegate assigned to this property will be invoked when the related method is called
		/// </summary>
		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000037 RID: 55 RVA: 0x000038F6 File Offset: 0x00001AF6
		// (set) Token: 0x06000038 RID: 56 RVA: 0x000038FE File Offset: 0x00001AFE
		public Action<CookieResponseSignInContext> OnResponseSignIn { get; set; }

		/// <summary>
		/// A delegate assigned to this property will be invoked when the related method is called
		/// </summary>
		// Token: 0x17000013 RID: 19
		// (get) Token: 0x06000039 RID: 57 RVA: 0x00003907 File Offset: 0x00001B07
		// (set) Token: 0x0600003A RID: 58 RVA: 0x0000390F File Offset: 0x00001B0F
		public Action<CookieResponseSignedInContext> OnResponseSignedIn { get; set; }

		/// <summary>
		/// A delegate assigned to this property will be invoked when the related method is called
		/// </summary>
		// Token: 0x17000014 RID: 20
		// (get) Token: 0x0600003B RID: 59 RVA: 0x00003918 File Offset: 0x00001B18
		// (set) Token: 0x0600003C RID: 60 RVA: 0x00003920 File Offset: 0x00001B20
		public Action<CookieResponseSignOutContext> OnResponseSignOut { get; set; }

		/// <summary>
		/// A delegate assigned to this property will be invoked when the related method is called
		/// </summary>
		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003D RID: 61 RVA: 0x00003929 File Offset: 0x00001B29
		// (set) Token: 0x0600003E RID: 62 RVA: 0x00003931 File Offset: 0x00001B31
		public Action<CookieApplyRedirectContext> OnApplyRedirect { get; set; }

		/// <summary>
		/// A delegate assigned to this property will be invoked when the related method is called
		/// </summary>
		// Token: 0x17000016 RID: 22
		// (get) Token: 0x0600003F RID: 63 RVA: 0x0000393A File Offset: 0x00001B3A
		// (set) Token: 0x06000040 RID: 64 RVA: 0x00003942 File Offset: 0x00001B42
		public Action<CookieExceptionContext> OnException { get; set; }

		/// <summary>
		/// Implements the interface method by invoking the related delegate method
		/// </summary>
		/// <param name="context"></param>
		/// <returns></returns>
		// Token: 0x06000041 RID: 65 RVA: 0x0000394B File Offset: 0x00001B4B
		public virtual Task ValidateIdentity(CookieValidateIdentityContext context)
		{
			return this.OnValidateIdentity(context);
		}

		/// <summary>
		/// Implements the interface method by invoking the related delegate method
		/// </summary>
		/// <param name="context"></param>
		// Token: 0x06000042 RID: 66 RVA: 0x00003959 File Offset: 0x00001B59
		public virtual void ResponseSignIn(CookieResponseSignInContext context)
		{
			this.OnResponseSignIn(context);
		}

		/// <summary>
		/// Implements the interface method by invoking the related delegate method
		/// </summary>
		/// <param name="context"></param>
		// Token: 0x06000043 RID: 67 RVA: 0x00003967 File Offset: 0x00001B67
		public virtual void ResponseSignedIn(CookieResponseSignedInContext context)
		{
			this.OnResponseSignedIn(context);
		}

		/// <summary>
		/// Implements the interface method by invoking the related delegate method
		/// </summary>
		/// <param name="context"></param>
		// Token: 0x06000044 RID: 68 RVA: 0x00003975 File Offset: 0x00001B75
		public virtual void ResponseSignOut(CookieResponseSignOutContext context)
		{
			this.OnResponseSignOut(context);
		}

		/// <summary>
		/// Implements the interface method by invoking the related delegate method
		/// </summary>
		/// <param name="context">Contains information about the event</param>
		// Token: 0x06000045 RID: 69 RVA: 0x00003983 File Offset: 0x00001B83
		public virtual void ApplyRedirect(CookieApplyRedirectContext context)
		{
			this.OnApplyRedirect(context);
		}

		/// <summary>
		/// Implements the interface method by invoking the related delegate method
		/// </summary>
		/// <param name="context">Contains information about the event</param>
		// Token: 0x06000046 RID: 70 RVA: 0x00003991 File Offset: 0x00001B91
		public virtual void Exception(CookieExceptionContext context)
		{
			this.OnException(context);
		}
	}
}
