using System;

namespace System.Web.Security
{
	// Token: 0x020005D5 RID: 1493
	internal sealed class CookielessHelperClass
	{
		// Token: 0x06004B93 RID: 19347 RVA: 0x00100DD6 File Offset: 0x000FEFD6
		internal CookielessHelperClass(HttpContext context)
		{
			this._Context = context;
		}

		// Token: 0x06004B94 RID: 19348 RVA: 0x00100DE8 File Offset: 0x000FEFE8
		private void Init()
		{
			if (this._Headers != null)
			{
				return;
			}
			if (this._Headers == null)
			{
				this.GetCookielessValuesFromHeader();
			}
			if (this._Headers == null)
			{
				this.RemoveCookielessValuesFromPath();
			}
			if (this._Headers == null)
			{
				this._Headers = string.Empty;
			}
			this._OriginalHeaders = this._Headers;
		}

		// Token: 0x06004B95 RID: 19349 RVA: 0x00100E3C File Offset: 0x000FF03C
		private void GetCookielessValuesFromHeader()
		{
			this._Headers = this._Context.Request.Headers["AspFilterSessionId"];
			this._OriginalHeaders = this._Headers;
			if (!string.IsNullOrEmpty(this._Headers))
			{
				if (this._Headers.Length == 24 && !this._Headers.Contains("("))
				{
					this._Headers = null;
					return;
				}
				this._Context.Response.SetAppPathModifier("(" + this._Headers + ")");
			}
		}

		// Token: 0x06004B96 RID: 19350 RVA: 0x00100ED0 File Offset: 0x000FF0D0
		internal void RemoveCookielessValuesFromPath()
		{
			string text = this._Context.Request.ClientFilePath.VirtualPathString;
			if (text.IndexOf('(') == -1)
			{
				return;
			}
			int num = text.LastIndexOf(")/", StringComparison.Ordinal);
			int num2 = ((num > 2) ? text.LastIndexOf("/(", num - 1, num, StringComparison.Ordinal) : (-1));
			if (num2 < 0)
			{
				return;
			}
			if (this._Headers == null)
			{
				this.GetCookielessValuesFromHeader();
			}
			if (CookielessHelperClass.IsValidHeader(text, num2 + 2, num))
			{
				if (this._Headers == null)
				{
					this._Headers = text.Substring(num2 + 2, num - num2 - 2);
				}
				text = text.Substring(0, num2) + text.Substring(num + 1);
				this._Context.Request.ClientFilePath = VirtualPath.CreateAbsolute(text);
				string rawUrl = this._Context.Request.RawUrl;
				int num3 = rawUrl.IndexOf('?');
				if (num3 > -1)
				{
					text += rawUrl.Substring(num3);
				}
				this._Context.Request.RawUrl = text;
				if (!string.IsNullOrEmpty(this._Headers))
				{
					this._Context.Request.ValidateCookielessHeaderIfRequiredByConfig(this._Headers);
					this._Context.Response.SetAppPathModifier("(" + this._Headers + ")");
					string filePath = this._Context.Request.FilePath;
					string text2 = this._Context.Response.RemoveAppPathModifier(filePath);
					if (filePath != text2)
					{
						this._Context.RewritePath(VirtualPath.CreateAbsolute(text2), this._Context.Request.PathInfoObject, null, false);
					}
				}
			}
		}

		// Token: 0x06004B97 RID: 19351 RVA: 0x0010106C File Offset: 0x000FF26C
		internal string GetCookieValue(char identifier)
		{
			int num = 0;
			int num2 = 0;
			this.Init();
			if (!CookielessHelperClass.GetValueStartAndEnd(this._Headers, identifier, out num, out num2))
			{
				return null;
			}
			return this._Headers.Substring(num, num2 - num);
		}

		// Token: 0x06004B98 RID: 19352 RVA: 0x001010A8 File Offset: 0x000FF2A8
		internal bool DoesCookieValueExistInOriginal(char identifier)
		{
			int num = 0;
			int num2 = 0;
			this.Init();
			return CookielessHelperClass.GetValueStartAndEnd(this._OriginalHeaders, identifier, out num, out num2);
		}

		// Token: 0x06004B99 RID: 19353 RVA: 0x001010D0 File Offset: 0x000FF2D0
		internal void SetCookieValue(char identifier, string cookieValue)
		{
			int num = 0;
			int num2 = 0;
			this.Init();
			while (CookielessHelperClass.GetValueStartAndEnd(this._Headers, identifier, out num, out num2))
			{
				this._Headers = this._Headers.Substring(0, num - 2) + this._Headers.Substring(num2 + 1);
			}
			if (!string.IsNullOrEmpty(cookieValue))
			{
				this._Headers = this._Headers + new string(new char[] { identifier, '(' }) + cookieValue + ")";
			}
			if (this._Headers.Length > 0)
			{
				this._Context.Response.SetAppPathModifier("(" + this._Headers + ")");
				return;
			}
			this._Context.Response.SetAppPathModifier(null);
		}

		// Token: 0x06004B9A RID: 19354 RVA: 0x0010119C File Offset: 0x000FF39C
		private static bool GetValueStartAndEnd(string headers, char identifier, out int startPos, out int endPos)
		{
			if (string.IsNullOrEmpty(headers))
			{
				startPos = (endPos = -1);
				return false;
			}
			string text = new string(new char[] { identifier, '(' });
			startPos = headers.IndexOf(text, StringComparison.Ordinal);
			if (startPos < 0)
			{
				startPos = (endPos = -1);
				return false;
			}
			startPos += 2;
			endPos = headers.IndexOf(')', startPos);
			if (endPos < 0)
			{
				startPos = (endPos = -1);
				return false;
			}
			return true;
		}

		// Token: 0x06004B9B RID: 19355 RVA: 0x0010120C File Offset: 0x000FF40C
		internal static bool UseCookieless(HttpContext context, bool doRedirect, HttpCookieMode cookieMode)
		{
			switch (cookieMode)
			{
			case HttpCookieMode.UseUri:
				return true;
			case HttpCookieMode.UseCookies:
				return false;
			case HttpCookieMode.AutoDetect:
			{
				if (context == null)
				{
					context = HttpContext.Current;
				}
				if (context == null)
				{
					return false;
				}
				if (!context.Request.Browser.Cookies || !context.Request.Browser.SupportsRedirectWithCookie)
				{
					return true;
				}
				string cookieValue = context.CookielessHelper.GetCookieValue('X');
				if (cookieValue != null && cookieValue == "1")
				{
					return true;
				}
				string text = context.Request.Headers["Cookie"];
				if (!string.IsNullOrEmpty(text))
				{
					return false;
				}
				string text2 = context.Request.QueryString["AspxAutoDetectCookieSupport"];
				if (text2 != null && text2 == "1")
				{
					context.CookielessHelper.SetCookieValue('X', "1");
					return true;
				}
				if (doRedirect)
				{
					context.CookielessHelper.RedirectWithDetection(null);
				}
				return false;
			}
			case HttpCookieMode.UseDeviceProfile:
				if (context == null)
				{
					context = HttpContext.Current;
				}
				return context != null && (!context.Request.Browser.Cookies || !context.Request.Browser.SupportsRedirectWithCookie);
			default:
				return false;
			}
		}

		// Token: 0x06004B9C RID: 19356 RVA: 0x00101334 File Offset: 0x000FF534
		internal void RedirectWithDetection(string redirectPath)
		{
			this.Init();
			if (string.IsNullOrEmpty(redirectPath))
			{
				redirectPath = this._Context.Request.RawUrl;
			}
			if (redirectPath.IndexOf("?", StringComparison.Ordinal) > 0)
			{
				redirectPath += "&AspxAutoDetectCookieSupport=1";
			}
			else
			{
				redirectPath += "?AspxAutoDetectCookieSupport=1";
			}
			this._Context.Response.Cookies.Add(new HttpCookie("AspxAutoDetectCookieSupport", "1"));
			this._Context.Response.Redirect(redirectPath, true);
		}

		// Token: 0x06004B9D RID: 19357 RVA: 0x001013C4 File Offset: 0x000FF5C4
		internal void RedirectWithDetectionIfRequired(string redirectPath, HttpCookieMode cookieMode)
		{
			this.Init();
			if (cookieMode != HttpCookieMode.AutoDetect)
			{
				return;
			}
			if (!this._Context.Request.Browser.Cookies || !this._Context.Request.Browser.SupportsRedirectWithCookie)
			{
				return;
			}
			string cookieValue = this.GetCookieValue('X');
			if (cookieValue != null && cookieValue == "1")
			{
				return;
			}
			string text = this._Context.Request.Headers["Cookie"];
			if (!string.IsNullOrEmpty(text))
			{
				return;
			}
			string text2 = this._Context.Request.QueryString["AspxAutoDetectCookieSupport"];
			if (text2 != null && text2 == "1")
			{
				this.SetCookieValue('X', "1");
				return;
			}
			this.RedirectWithDetection(redirectPath);
		}

		// Token: 0x06004B9E RID: 19358 RVA: 0x0010148C File Offset: 0x000FF68C
		private static bool IsValidHeader(string path, int startPos, int endPos)
		{
			if (endPos - startPos < 3)
			{
				return false;
			}
			while (startPos <= endPos - 3)
			{
				if (path[startPos] < 'A' || path[startPos] > 'Z')
				{
					return false;
				}
				if (path[startPos + 1] != '(')
				{
					return false;
				}
				startPos += 2;
				bool flag = false;
				while (startPos < endPos)
				{
					if (path[startPos] == ')')
					{
						startPos++;
						flag = true;
						break;
					}
					if (path[startPos] == '/')
					{
						return false;
					}
					startPos++;
				}
				if (!flag)
				{
					return false;
				}
			}
			return startPos >= endPos;
		}

		// Token: 0x040028B3 RID: 10419
		internal const string COOKIELESS_SESSION_FILTER_HEADER = "AspFilterSessionId";

		// Token: 0x040028B4 RID: 10420
		private const string s_AutoDetectName = "AspxAutoDetectCookieSupport";

		// Token: 0x040028B5 RID: 10421
		private const string s_AutoDetectValue = "1";

		// Token: 0x040028B6 RID: 10422
		private HttpContext _Context;

		// Token: 0x040028B7 RID: 10423
		private string _Headers;

		// Token: 0x040028B8 RID: 10424
		private string _OriginalHeaders;
	}
}
