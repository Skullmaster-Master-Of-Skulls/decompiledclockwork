using System;
using System.Runtime.CompilerServices;

namespace System.Web.Mvc
{
	/// <summary>Enumerates the modes that are available for rendering HTML tags.</summary>
	// Token: 0x02000069 RID: 105
	[TypeForwardedFrom("System.Web.Mvc, Version=2.0.0.0, Culture=neutral, PublicKeyToken=31bf3856ad364e35")]
	public enum TagRenderMode
	{
		/// <summary>Represents the mode for rendering normal text.</summary>
		// Token: 0x040000D5 RID: 213
		Normal,
		/// <summary>Represents the mode for rendering an opening tag (for example, &lt;tag&gt;).</summary>
		// Token: 0x040000D6 RID: 214
		StartTag,
		/// <summary>Represents the mode for rendering a closing tag (for example, &lt;/tag&gt;).</summary>
		// Token: 0x040000D7 RID: 215
		EndTag,
		/// <summary>Represents the mode for rendering a self-closing tag (for example, &lt;tag /&gt;).</summary>
		// Token: 0x040000D8 RID: 216
		SelfClosing
	}
}
