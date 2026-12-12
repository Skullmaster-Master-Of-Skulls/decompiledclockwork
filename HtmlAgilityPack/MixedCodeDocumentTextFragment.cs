using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a fragment of text in a mixed code document.
	/// </summary>
	// Token: 0x0200001F RID: 31
	public class MixedCodeDocumentTextFragment : MixedCodeDocumentFragment
	{
		// Token: 0x0600020A RID: 522 RVA: 0x00010137 File Offset: 0x0000E337
		internal MixedCodeDocumentTextFragment(MixedCodeDocument doc)
			: base(doc, MixedCodeDocumentFragmentType.Text)
		{
		}

		/// <summary>
		/// Gets the fragment text.
		/// </summary>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600020B RID: 523 RVA: 0x00010141 File Offset: 0x0000E341
		// (set) Token: 0x0600020C RID: 524 RVA: 0x00010149 File Offset: 0x0000E349
		public string Text
		{
			get
			{
				return base.FragmentText;
			}
			set
			{
				base.FragmentText = value;
			}
		}
	}
}
