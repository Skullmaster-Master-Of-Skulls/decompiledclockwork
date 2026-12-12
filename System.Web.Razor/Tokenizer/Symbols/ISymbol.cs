using System;
using System.Web.Razor.Text;

namespace System.Web.Razor.Tokenizer.Symbols
{
	/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Represents an interface for the web razor symbol.</summary>
	// Token: 0x0200006D RID: 109
	public interface ISymbol
	{
		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the location of the symbol.</summary>
		/// <returns>The location of the symbol.</returns>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060004D0 RID: 1232
		SourceLocation Start { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Gets the content of the symbol.</summary>
		/// <returns>The content of the symbol.</returns>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060004D1 RID: 1233
		string Content { get; }

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Indicates the starting offset of the symbol.</summary>
		/// <param name="documentStart">The location where to start the document.</param>
		// Token: 0x060004D2 RID: 1234
		void OffsetStart(SourceLocation documentStart);

		/// <summary>This type/member supports the .NET Framework infrastructure and is not intended to be used directly from your code.Changes the location of the symbol.</summary>
		/// <param name="newStart">The new location of the symbol.</param>
		// Token: 0x060004D3 RID: 1235
		void ChangeStart(SourceLocation newStart);
	}
}
