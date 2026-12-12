using System;
using System.Collections;
using System.Security.Permissions;
using System.Text.RegularExpressions;

namespace System.Web.Configuration
{
	// Token: 0x020006B4 RID: 1716
	internal class CapabilitiesState
	{
		// Token: 0x06005311 RID: 21265 RVA: 0x00124320 File Offset: 0x00122520
		internal CapabilitiesState(HttpRequest request, IDictionary values)
		{
			this._request = request;
			this._values = values;
			this._matchlist = new ArrayList();
			this._regexlist = new ArrayList();
		}

		// Token: 0x170017A5 RID: 6053
		// (get) Token: 0x06005312 RID: 21266 RVA: 0x0012434C File Offset: 0x0012254C
		// (set) Token: 0x06005313 RID: 21267 RVA: 0x00124354 File Offset: 0x00122554
		internal bool EvaluateOnlyUserAgent
		{
			get
			{
				return this._evaluateOnlyUserAgent;
			}
			set
			{
				this._evaluateOnlyUserAgent = value;
			}
		}

		// Token: 0x06005314 RID: 21268 RVA: 0x0012435D File Offset: 0x0012255D
		internal virtual void ClearMatch()
		{
			if (this._matchlist == null)
			{
				this._regexlist = new ArrayList();
				this._matchlist = new ArrayList();
				return;
			}
			this._regexlist.Clear();
			this._matchlist.Clear();
		}

		// Token: 0x06005315 RID: 21269 RVA: 0x00124394 File Offset: 0x00122594
		internal virtual void AddMatch(DelayedRegex regex, Match match)
		{
			this._regexlist.Add(regex);
			this._matchlist.Add(match);
		}

		// Token: 0x06005316 RID: 21270 RVA: 0x001243B0 File Offset: 0x001225B0
		internal virtual void PopMatch()
		{
			this._regexlist.RemoveAt(this._regexlist.Count - 1);
			this._matchlist.RemoveAt(this._matchlist.Count - 1);
		}

		// Token: 0x06005317 RID: 21271 RVA: 0x001243E4 File Offset: 0x001225E4
		internal virtual string ResolveReference(string refname)
		{
			if (this._matchlist == null)
			{
				return string.Empty;
			}
			int i = this._matchlist.Count;
			while (i > 0)
			{
				i--;
				int num = ((DelayedRegex)this._regexlist[i]).GroupNumberFromName(refname);
				if (num >= 0)
				{
					Group group = ((Match)this._matchlist[i]).Groups[num];
					if (group.Success)
					{
						return group.ToString();
					}
				}
			}
			return string.Empty;
		}

		// Token: 0x06005318 RID: 21272 RVA: 0x00124464 File Offset: 0x00122664
		[AspNetHostingPermission(SecurityAction.Assert, Level = AspNetHostingPermissionLevel.Low)]
		private string ResolveServerVariableWithAssert(string varname)
		{
			string text = this._request.ServerVariables[varname];
			if (text == null)
			{
				return string.Empty;
			}
			return text;
		}

		// Token: 0x06005319 RID: 21273 RVA: 0x0012448D File Offset: 0x0012268D
		internal virtual string ResolveServerVariable(string varname)
		{
			if (varname.Length == 0 || varname == "HTTP_USER_AGENT")
			{
				return HttpCapabilitiesDefaultProvider.GetUserAgent(this._request);
			}
			if (this.EvaluateOnlyUserAgent)
			{
				return string.Empty;
			}
			return this.ResolveServerVariableWithAssert(varname);
		}

		// Token: 0x0600531A RID: 21274 RVA: 0x001244C8 File Offset: 0x001226C8
		internal virtual string ResolveVariable(string varname)
		{
			string text = (string)this._values[varname];
			if (text == null)
			{
				return string.Empty;
			}
			return text;
		}

		// Token: 0x0600531B RID: 21275 RVA: 0x001244F1 File Offset: 0x001226F1
		internal virtual void SetVariable(string varname, string value)
		{
			this._values[varname] = value;
		}

		// Token: 0x170017A6 RID: 6054
		// (get) Token: 0x0600531C RID: 21276 RVA: 0x00124500 File Offset: 0x00122700
		// (set) Token: 0x0600531D RID: 21277 RVA: 0x00124508 File Offset: 0x00122708
		internal virtual bool Exit
		{
			get
			{
				return this._exit;
			}
			set
			{
				this._exit = value;
			}
		}

		// Token: 0x04002B97 RID: 11159
		internal HttpRequest _request;

		// Token: 0x04002B98 RID: 11160
		internal IDictionary _values;

		// Token: 0x04002B99 RID: 11161
		internal ArrayList _matchlist;

		// Token: 0x04002B9A RID: 11162
		internal ArrayList _regexlist;

		// Token: 0x04002B9B RID: 11163
		internal bool _exit;

		// Token: 0x04002B9C RID: 11164
		internal bool _evaluateOnlyUserAgent;
	}
}
