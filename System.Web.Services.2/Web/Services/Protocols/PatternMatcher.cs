using System;
using System.Security.Permissions;

namespace System.Web.Services.Protocols
{
	/// <summary>Searches HTTP response text for return values for Web service clients.</summary>
	// Token: 0x020000EB RID: 235
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class PatternMatcher
	{
		/// <summary>Creates a <see cref="T:System.Web.Services.Protocols.PatternMatcher" /> instance based on the input type.</summary>
		/// <param name="type">A <see cref="T:System.Type" /> that specifies the return type for a Web method.</param>
		// Token: 0x060007DF RID: 2015 RVA: 0x0003A688 File Offset: 0x00038888
		public PatternMatcher(Type type)
		{
			this.matchType = MatchType.Reflect(type);
		}

		/// <summary>Searches a text input to deserialize an object representing a Web method return value.</summary>
		/// <param name="text">The text to search, which is the body of the HTTP response.</param>
		/// <returns>An object representing a Web method return value.</returns>
		// Token: 0x060007E0 RID: 2016 RVA: 0x0003A69C File Offset: 0x0003889C
		public object Match(string text)
		{
			return this.matchType.Match(text);
		}

		// Token: 0x04000518 RID: 1304
		private MatchType matchType;
	}
}
