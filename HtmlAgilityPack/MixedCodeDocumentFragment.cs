using System;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a base class for fragments in a mixed code document.
	/// </summary>
	// Token: 0x0200001C RID: 28
	public abstract class MixedCodeDocumentFragment
	{
		// Token: 0x060001F5 RID: 501 RVA: 0x0000FF58 File Offset: 0x0000E158
		internal MixedCodeDocumentFragment(MixedCodeDocument doc, MixedCodeDocumentFragmentType type)
		{
			this.Doc = doc;
			this._type = type;
			if (type != MixedCodeDocumentFragmentType.Code)
			{
				if (type == MixedCodeDocumentFragmentType.Text)
				{
					this.Doc._textfragments.Append(this);
				}
			}
			else
			{
				this.Doc._codefragments.Append(this);
			}
			this.Doc._fragments.Append(this);
		}

		/// <summary>
		/// Gets the fragement text.
		/// </summary>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060001F6 RID: 502 RVA: 0x0000FFB5 File Offset: 0x0000E1B5
		// (set) Token: 0x060001F7 RID: 503 RVA: 0x0000FFE7 File Offset: 0x0000E1E7
		public string FragmentText
		{
			get
			{
				if (this._fragmentText == null)
				{
					this._fragmentText = this.Doc._text.Substring(this.Index, this.Length);
				}
				return this.FragmentText;
			}
			internal set
			{
				this._fragmentText = value;
			}
		}

		/// <summary>
		/// Gets the type of fragment.
		/// </summary>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060001F8 RID: 504 RVA: 0x0000FFF0 File Offset: 0x0000E1F0
		public MixedCodeDocumentFragmentType FragmentType
		{
			get
			{
				return this._type;
			}
		}

		/// <summary>
		/// Gets the line number of the fragment.
		/// </summary>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060001F9 RID: 505 RVA: 0x0000FFF8 File Offset: 0x0000E1F8
		// (set) Token: 0x060001FA RID: 506 RVA: 0x00010000 File Offset: 0x0000E200
		public int Line
		{
			get
			{
				return this._line;
			}
			internal set
			{
				this._line = value;
			}
		}

		/// <summary>
		/// Gets the line position (column) of the fragment.
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060001FB RID: 507 RVA: 0x00010009 File Offset: 0x0000E209
		public int LinePosition
		{
			get
			{
				return this._lineposition;
			}
		}

		/// <summary>
		/// Gets the fragment position in the document's stream.
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060001FC RID: 508 RVA: 0x00010011 File Offset: 0x0000E211
		public int StreamPosition
		{
			get
			{
				return this.Index;
			}
		}

		// Token: 0x040000AD RID: 173
		internal MixedCodeDocument Doc;

		// Token: 0x040000AE RID: 174
		private string _fragmentText;

		// Token: 0x040000AF RID: 175
		internal int Index;

		// Token: 0x040000B0 RID: 176
		internal int Length;

		// Token: 0x040000B1 RID: 177
		private int _line;

		// Token: 0x040000B2 RID: 178
		internal int _lineposition;

		// Token: 0x040000B3 RID: 179
		internal MixedCodeDocumentFragmentType _type;
	}
}
