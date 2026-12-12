using System;
using System.Collections;
using System.Text;
using System.Text.RegularExpressions;
using System.Web.RegularExpressions;
using System.Web.Util;

namespace System.Web.Configuration
{
	/// <summary>Used internally at run time by <see cref="T:System.Web.Configuration.BrowserCapabilitiesFactory" /> and <see cref="T:System.Web.Configuration.BrowserCapabilitiesCodeGenerator" /> to parse request data and identify the browser.</summary>
	// Token: 0x0200073F RID: 1855
	public class RegexWorker
	{
		/// <summary>Creates a new instance of <see cref="T:System.Web.Configuration.RegexWorker" />.</summary>
		/// <param name="browserCaps">The <see cref="T:System.Web.Configuration.HttpCapabilitiesBase" /> object to be configured.</param>
		// Token: 0x0600595A RID: 22874 RVA: 0x0013789C File Offset: 0x00135A9C
		public RegexWorker(HttpBrowserCapabilities browserCaps)
		{
			this._browserCaps = browserCaps;
		}

		// Token: 0x0600595B RID: 22875 RVA: 0x001378AC File Offset: 0x00135AAC
		private string Lookup(string from)
		{
			MatchCollection matchCollection = RegexWorker.RefPat.Matches(from);
			if (matchCollection.Count == 0)
			{
				return from;
			}
			StringBuilder stringBuilder = new StringBuilder();
			int num = 0;
			foreach (object obj in matchCollection)
			{
				Match match = (Match)obj;
				int num2 = match.Index - num;
				stringBuilder.Append(from.Substring(num, num2));
				num = match.Index + match.Length;
				string value = match.Groups["name"].Value;
				string text = null;
				if (this._groups != null)
				{
					text = (string)this._groups[value];
				}
				if (text == null)
				{
					text = this._browserCaps[value];
				}
				stringBuilder.Append(text);
			}
			stringBuilder.Append(from, num, from.Length - num);
			string text2 = stringBuilder.ToString();
			if (text2.Length == 0)
			{
				return null;
			}
			return text2;
		}

		/// <summary>Accessor to this class.</summary>
		/// <param name="key">The specified key.</param>
		/// <returns>The internal value associated with the specified<paramref name="key" />.</returns>
		// Token: 0x170019E3 RID: 6627
		public string this[string key]
		{
			get
			{
				return this.Lookup(key);
			}
		}

		/// <summary>Used internally at run time to determine whether the specified request-header value matches any of the capabilities of an internal collection of browsers.</summary>
		/// <param name="target">The capabilities value from an internal collection of browsers.</param>
		/// <param name="regexExpression">The specified request-header value.</param>
		/// <returns>
		///     <see langword="true" /> if the specified request-header value matches any of the capabilities of an internal collection of browsers; otherwise, <see langword="false" />. The default is <see langword="false" />.</returns>
		// Token: 0x0600595D RID: 22877 RVA: 0x001379D4 File Offset: 0x00135BD4
		public bool ProcessRegex(string target, string regexExpression)
		{
			if (target == null)
			{
				target = string.Empty;
			}
			Regex regex = RegexUtil.CreateRegex(regexExpression, RegexOptions.ExplicitCapture);
			Match match = regex.Match(target);
			if (!match.Success)
			{
				return false;
			}
			string[] groupNames = regex.GetGroupNames();
			if (groupNames.Length != 0)
			{
				if (this._groups == null)
				{
					this._groups = new Hashtable();
				}
				for (int i = 0; i < groupNames.Length; i++)
				{
					this._groups[groupNames[i]] = match.Groups[i].Value;
				}
			}
			return true;
		}

		// Token: 0x04002F5D RID: 12125
		internal static readonly Regex RefPat = new BrowserCapsRefRegex();

		// Token: 0x04002F5E RID: 12126
		private Hashtable _groups;

		// Token: 0x04002F5F RID: 12127
		private HttpBrowserCapabilities _browserCaps;
	}
}
