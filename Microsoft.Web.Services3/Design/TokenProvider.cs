using System;
using System.Collections.Generic;
using System.Xml;
using Microsoft.Web.Services3.Security.Tokens;

namespace Microsoft.Web.Services3.Design
{
	// Token: 0x02000124 RID: 292
	public abstract class TokenProvider<TToken> where TToken : SecurityToken
	{
		// Token: 0x06000974 RID: 2420
		public abstract TToken GetToken();

		// Token: 0x06000975 RID: 2421
		public abstract void WriteXml(XmlWriter writer);

		// Token: 0x06000976 RID: 2422
		public abstract void ReadXml(XmlReader reader, IDictionary<string, Type> extensions);

		// Token: 0x06000977 RID: 2423
		public abstract IEnumerable<KeyValuePair<string, Type>> GetExtensions();
	}
}
