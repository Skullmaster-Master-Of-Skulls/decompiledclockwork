using System;

namespace System.Web.UI
{
	// Token: 0x02000314 RID: 788
	internal class BuilderStackEntry : SourceLineInfo
	{
		// Token: 0x060024ED RID: 9453 RVA: 0x0007A1AA File Offset: 0x000783AA
		internal BuilderStackEntry(ControlBuilder builder, string tagName, string virtualPath, int line, string inputText, int textPos)
		{
			this._builder = builder;
			this._tagName = tagName;
			base.VirtualPath = virtualPath;
			base.Line = line;
			this._inputText = inputText;
			this._textPos = textPos;
		}

		// Token: 0x04001D53 RID: 7507
		internal ControlBuilder _builder;

		// Token: 0x04001D54 RID: 7508
		internal string _tagName;

		// Token: 0x04001D55 RID: 7509
		internal string _inputText;

		// Token: 0x04001D56 RID: 7510
		internal int _textPos;

		// Token: 0x04001D57 RID: 7511
		internal int _repeatCount;
	}
}
