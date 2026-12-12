using System;
using System.IO;

namespace System.Web.Razor.Text
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
	// Token: 0x0200005D RID: 93
	public abstract class LookaheadTextReader : TextReader
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x06000460 RID: 1120
		public abstract SourceLocation CurrentLocation { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x06000461 RID: 1121
		public abstract IDisposable BeginLookahead();

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.</summary>
		// Token: 0x06000462 RID: 1122
		public abstract void CancelBacktrack();
	}
}
