using System;
using System.Web.Util;

namespace System.Web.Configuration
{
	// Token: 0x0200069C RID: 1692
	internal static class AuthenticationConfig
	{
		// Token: 0x17001757 RID: 5975
		// (get) Token: 0x0600515A RID: 20826 RVA: 0x00117AC4 File Offset: 0x00115CC4
		// (set) Token: 0x0600515B RID: 20827 RVA: 0x00117AFF File Offset: 0x00115CFF
		internal static AuthenticationMode Mode
		{
			get
			{
				if (AuthenticationConfig.s_explicitMode != null)
				{
					return AuthenticationConfig.s_explicitMode.Value;
				}
				AuthenticationSection authentication = RuntimeConfig.GetAppConfig().Authentication;
				authentication.ValidateAuthenticationMode();
				return authentication.Mode;
			}
			set
			{
				AuthenticationConfig.s_explicitMode = new AuthenticationMode?(value);
			}
		}

		// Token: 0x0600515C RID: 20828 RVA: 0x00117B0C File Offset: 0x00115D0C
		internal static string GetCompleteLoginUrl(HttpContext context, string loginUrl)
		{
			if (string.IsNullOrEmpty(loginUrl))
			{
				return string.Empty;
			}
			if (UrlPath.IsRelativeUrl(loginUrl))
			{
				loginUrl = UrlPath.Combine(HttpRuntime.AppDomainAppVirtualPathString, loginUrl);
			}
			return loginUrl;
		}

		// Token: 0x0600515D RID: 20829 RVA: 0x00117B34 File Offset: 0x00115D34
		internal static bool AccessingLoginPage(HttpContext context, string loginUrl)
		{
			if (string.IsNullOrEmpty(loginUrl))
			{
				return false;
			}
			loginUrl = AuthenticationConfig.GetCompleteLoginUrl(context, loginUrl);
			if (string.IsNullOrEmpty(loginUrl))
			{
				return false;
			}
			int num = loginUrl.IndexOf('?');
			if (num >= 0)
			{
				loginUrl = loginUrl.Substring(0, num);
			}
			string path = context.Request.Path;
			if (StringUtil.EqualsIgnoreCase(path, loginUrl))
			{
				return true;
			}
			if (loginUrl.IndexOf('%') >= 0)
			{
				string text = HttpUtility.UrlDecode(loginUrl);
				if (StringUtil.EqualsIgnoreCase(path, text))
				{
					return true;
				}
				text = HttpUtility.UrlDecode(loginUrl, context.Request.ContentEncoding);
				if (StringUtil.EqualsIgnoreCase(path, text))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04002B01 RID: 11009
		private static AuthenticationMode? s_explicitMode;
	}
}
