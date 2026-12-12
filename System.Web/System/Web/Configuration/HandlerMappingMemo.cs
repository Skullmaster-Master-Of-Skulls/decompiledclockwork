using System;

namespace System.Web.Configuration
{
	// Token: 0x020006EB RID: 1771
	internal class HandlerMappingMemo
	{
		// Token: 0x06005519 RID: 21785 RVA: 0x00129640 File Offset: 0x00127840
		internal HandlerMappingMemo(HttpHandlerAction mapping, string verb, VirtualPath path)
		{
			this._mapping = mapping;
			this._verb = verb;
			this._path = path;
		}

		// Token: 0x0600551A RID: 21786 RVA: 0x0012965D File Offset: 0x0012785D
		internal bool IsMatch(string verb, VirtualPath path)
		{
			return this._verb.Equals(verb) && this._path.Equals(path);
		}

		// Token: 0x17001842 RID: 6210
		// (get) Token: 0x0600551B RID: 21787 RVA: 0x0012967B File Offset: 0x0012787B
		internal HttpHandlerAction Mapping
		{
			get
			{
				return this._mapping;
			}
		}

		// Token: 0x04002C93 RID: 11411
		private HttpHandlerAction _mapping;

		// Token: 0x04002C94 RID: 11412
		private string _verb;

		// Token: 0x04002C95 RID: 11413
		private VirtualPath _path;
	}
}
