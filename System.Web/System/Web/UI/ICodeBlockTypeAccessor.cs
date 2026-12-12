using System;

namespace System.Web.UI
{
	/// <summary>Provides access to the <see cref="T:System.Web.UI.CodeBlockType" /> of a code block builder.</summary>
	// Token: 0x02000235 RID: 565
	public interface ICodeBlockTypeAccessor
	{
		/// <summary>Gets the type of code block.</summary>
		/// <returns>The type of code block.</returns>
		// Token: 0x17000779 RID: 1913
		// (get) Token: 0x06001A9F RID: 6815
		CodeBlockType BlockType { get; }
	}
}
