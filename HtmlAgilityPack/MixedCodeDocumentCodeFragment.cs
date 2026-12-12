using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a fragment of code in a mixed code document.
	/// </summary>
	// Token: 0x0200001B RID: 27
	public class MixedCodeDocumentCodeFragment : MixedCodeDocumentFragment
	{
		// Token: 0x060001F2 RID: 498 RVA: 0x0000FE8E File Offset: 0x0000E08E
		internal MixedCodeDocumentCodeFragment(MixedCodeDocument doc)
			: base(doc, MixedCodeDocumentFragmentType.Code)
		{
		}

		/// <summary>
		/// Gets the fragment code text.
		/// </summary>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060001F3 RID: 499 RVA: 0x0000FE98 File Offset: 0x0000E098
		// (set) Token: 0x060001F4 RID: 500 RVA: 0x0000FF4C File Offset: 0x0000E14C
		public string Code
		{
			get
			{
				if (this._code == null)
				{
					this._code = base.FragmentText.Substring(this.Doc.TokenCodeStart.Length, base.FragmentText.Length - this.Doc.TokenCodeEnd.Length - this.Doc.TokenCodeStart.Length - 1).Trim();
					if (this._code.StartsWith("="))
					{
						this._code = this.Doc.TokenResponseWrite + this._code.Substring(1, this._code.Length - 1);
					}
				}
				return this._code;
			}
			set
			{
				this._code = value;
			}
		}

		// Token: 0x040000AC RID: 172
		private string _code;
	}
}
