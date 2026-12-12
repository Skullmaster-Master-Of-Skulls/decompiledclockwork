using System;
using System.IO;
using System.Text;

namespace HtmlAgilityPack
{
	/// <summary>
	/// Represents a document with mixed code and text. ASP, ASPX, JSP, are good example of such documents.
	/// </summary>
	// Token: 0x0200001A RID: 26
	public class MixedCodeDocument
	{
		/// <summary>
		/// Creates a mixed code document instance.
		/// </summary>
		// Token: 0x060001D3 RID: 467 RVA: 0x0000F8EC File Offset: 0x0000DAEC
		public MixedCodeDocument()
		{
			this._codefragments = new MixedCodeDocumentFragmentList(this);
			this._textfragments = new MixedCodeDocumentFragmentList(this);
			this._fragments = new MixedCodeDocumentFragmentList(this);
		}

		/// <summary>
		/// Gets the code represented by the mixed code document seen as a template.
		/// </summary>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060001D4 RID: 468 RVA: 0x0000F95C File Offset: 0x0000DB5C
		public string Code
		{
			get
			{
				string text = "";
				int num = 0;
				foreach (MixedCodeDocumentFragment mixedCodeDocumentFragment in this._fragments)
				{
					MixedCodeDocumentFragmentType type = mixedCodeDocumentFragment._type;
					if (type != MixedCodeDocumentFragmentType.Code)
					{
						if (type == MixedCodeDocumentFragmentType.Text)
						{
							text = text + this.TokenResponseWrite + string.Format(this.TokenTextBlock, num) + "\n";
							num++;
						}
					}
					else
					{
						text = text + ((MixedCodeDocumentCodeFragment)mixedCodeDocumentFragment).Code + "\n";
					}
				}
				return text;
			}
		}

		/// <summary>
		/// Gets the list of code fragments in the document.
		/// </summary>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060001D5 RID: 469 RVA: 0x0000FA08 File Offset: 0x0000DC08
		public MixedCodeDocumentFragmentList CodeFragments
		{
			get
			{
				return this._codefragments;
			}
		}

		/// <summary>
		/// Gets the list of all fragments in the document.
		/// </summary>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060001D6 RID: 470 RVA: 0x0000FA10 File Offset: 0x0000DC10
		public MixedCodeDocumentFragmentList Fragments
		{
			get
			{
				return this._fragments;
			}
		}

		/// <summary>
		/// Gets the encoding of the stream used to read the document.
		/// </summary>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060001D7 RID: 471 RVA: 0x0000FA18 File Offset: 0x0000DC18
		public Encoding StreamEncoding
		{
			get
			{
				return this._streamencoding;
			}
		}

		/// <summary>
		/// Gets the list of text fragments in the document.
		/// </summary>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060001D8 RID: 472 RVA: 0x0000FA20 File Offset: 0x0000DC20
		public MixedCodeDocumentFragmentList TextFragments
		{
			get
			{
				return this._textfragments;
			}
		}

		/// <summary>
		/// Create a code fragment instances.
		/// </summary>
		/// <returns>The newly created code fragment instance.</returns>
		// Token: 0x060001D9 RID: 473 RVA: 0x0000FA28 File Offset: 0x0000DC28
		public MixedCodeDocumentCodeFragment CreateCodeFragment()
		{
			return (MixedCodeDocumentCodeFragment)this.CreateFragment(MixedCodeDocumentFragmentType.Code);
		}

		/// <summary>
		/// Create a text fragment instances.
		/// </summary>
		/// <returns>The newly created text fragment instance.</returns>
		// Token: 0x060001DA RID: 474 RVA: 0x0000FA36 File Offset: 0x0000DC36
		public MixedCodeDocumentTextFragment CreateTextFragment()
		{
			return (MixedCodeDocumentTextFragment)this.CreateFragment(MixedCodeDocumentFragmentType.Text);
		}

		/// <summary>
		/// Loads a mixed code document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		// Token: 0x060001DB RID: 475 RVA: 0x0000FA44 File Offset: 0x0000DC44
		public void Load(Stream stream)
		{
			this.Load(new StreamReader(stream));
		}

		/// <summary>
		/// Loads a mixed code document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		// Token: 0x060001DC RID: 476 RVA: 0x0000FA52 File Offset: 0x0000DC52
		public void Load(Stream stream, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(stream, detectEncodingFromByteOrderMarks));
		}

		/// <summary>
		/// Loads a mixed code document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		// Token: 0x060001DD RID: 477 RVA: 0x0000FA61 File Offset: 0x0000DC61
		public void Load(Stream stream, Encoding encoding)
		{
			this.Load(new StreamReader(stream, encoding));
		}

		/// <summary>
		/// Loads a mixed code document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		// Token: 0x060001DE RID: 478 RVA: 0x0000FA70 File Offset: 0x0000DC70
		public void Load(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks));
		}

		/// <summary>
		/// Loads a mixed code document from a stream.
		/// </summary>
		/// <param name="stream">The input stream.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		/// <param name="buffersize">The minimum buffer size.</param>
		// Token: 0x060001DF RID: 479 RVA: 0x0000FA80 File Offset: 0x0000DC80
		public void Load(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this.Load(new StreamReader(stream, encoding, detectEncodingFromByteOrderMarks, buffersize));
		}

		/// <summary>
		/// Loads a mixed code document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		// Token: 0x060001E0 RID: 480 RVA: 0x0000FA92 File Offset: 0x0000DC92
		public void Load(string path)
		{
			this.Load(new StreamReader(path));
		}

		/// <summary>
		/// Loads a mixed code document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		// Token: 0x060001E1 RID: 481 RVA: 0x0000FAA0 File Offset: 0x0000DCA0
		public void Load(string path, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(path, detectEncodingFromByteOrderMarks));
		}

		/// <summary>
		/// Loads a mixed code document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		// Token: 0x060001E2 RID: 482 RVA: 0x0000FAAF File Offset: 0x0000DCAF
		public void Load(string path, Encoding encoding)
		{
			this.Load(new StreamReader(path, encoding));
		}

		/// <summary>
		/// Loads a mixed code document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		// Token: 0x060001E3 RID: 483 RVA: 0x0000FABE File Offset: 0x0000DCBE
		public void Load(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this.Load(new StreamReader(path, encoding, detectEncodingFromByteOrderMarks));
		}

		/// <summary>
		/// Loads a mixed code document from a file.
		/// </summary>
		/// <param name="path">The complete file path to be read.</param>
		/// <param name="encoding">The character encoding to use.</param>
		/// <param name="detectEncodingFromByteOrderMarks">Indicates whether to look for byte order marks at the beginning of the file.</param>
		/// <param name="buffersize">The minimum buffer size.</param>
		// Token: 0x060001E4 RID: 484 RVA: 0x0000FACE File Offset: 0x0000DCCE
		public void Load(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this.Load(new StreamReader(path, encoding, detectEncodingFromByteOrderMarks, buffersize));
		}

		/// <summary>
		/// Loads the mixed code document from the specified TextReader.
		/// </summary>
		/// <param name="reader">The TextReader used to feed the HTML data into the document.</param>
		// Token: 0x060001E5 RID: 485 RVA: 0x0000FAE0 File Offset: 0x0000DCE0
		public void Load(TextReader reader)
		{
			this._codefragments.Clear();
			this._textfragments.Clear();
			using (StreamReader streamReader = reader as StreamReader)
			{
				if (streamReader != null)
				{
					this._streamencoding = streamReader.CurrentEncoding;
				}
				this._text = reader.ReadToEnd();
			}
			this.Parse();
		}

		/// <summary>
		/// Loads a mixed document from a text
		/// </summary>
		/// <param name="html">The text to load.</param>
		// Token: 0x060001E6 RID: 486 RVA: 0x0000FB48 File Offset: 0x0000DD48
		public void LoadHtml(string html)
		{
			this.Load(new StringReader(html));
		}

		/// <summary>
		/// Saves the mixed document to the specified stream.
		/// </summary>
		/// <param name="outStream">The stream to which you want to save.</param>
		// Token: 0x060001E7 RID: 487 RVA: 0x0000FB58 File Offset: 0x0000DD58
		public void Save(Stream outStream)
		{
			StreamWriter streamWriter = new StreamWriter(outStream, this.GetOutEncoding());
			this.Save(streamWriter);
		}

		/// <summary>
		/// Saves the mixed document to the specified stream.
		/// </summary>
		/// <param name="outStream">The stream to which you want to save.</param>
		/// <param name="encoding">The character encoding to use.</param>
		// Token: 0x060001E8 RID: 488 RVA: 0x0000FB7C File Offset: 0x0000DD7C
		public void Save(Stream outStream, Encoding encoding)
		{
			StreamWriter streamWriter = new StreamWriter(outStream, encoding);
			this.Save(streamWriter);
		}

		/// <summary>
		/// Saves the mixed document to the specified file.
		/// </summary>
		/// <param name="filename">The location of the file where you want to save the document.</param>
		// Token: 0x060001E9 RID: 489 RVA: 0x0000FB98 File Offset: 0x0000DD98
		public void Save(string filename)
		{
			StreamWriter streamWriter = new StreamWriter(filename, false, this.GetOutEncoding());
			this.Save(streamWriter);
		}

		/// <summary>
		/// Saves the mixed document to the specified file.
		/// </summary>
		/// <param name="filename">The location of the file where you want to save the document.</param>
		/// <param name="encoding">The character encoding to use.</param>
		// Token: 0x060001EA RID: 490 RVA: 0x0000FBBC File Offset: 0x0000DDBC
		public void Save(string filename, Encoding encoding)
		{
			StreamWriter streamWriter = new StreamWriter(filename, false, encoding);
			this.Save(streamWriter);
		}

		/// <summary>
		/// Saves the mixed document to the specified StreamWriter.
		/// </summary>
		/// <param name="writer">The StreamWriter to which you want to save.</param>
		// Token: 0x060001EB RID: 491 RVA: 0x0000FBD9 File Offset: 0x0000DDD9
		public void Save(StreamWriter writer)
		{
			this.Save(writer);
		}

		/// <summary>
		/// Saves the mixed document to the specified TextWriter.
		/// </summary>
		/// <param name="writer">The TextWriter to which you want to save.</param>
		// Token: 0x060001EC RID: 492 RVA: 0x0000FBE2 File Offset: 0x0000DDE2
		public void Save(TextWriter writer)
		{
			writer.Flush();
		}

		// Token: 0x060001ED RID: 493 RVA: 0x0000FBEA File Offset: 0x0000DDEA
		internal MixedCodeDocumentFragment CreateFragment(MixedCodeDocumentFragmentType type)
		{
			if (type == MixedCodeDocumentFragmentType.Code)
			{
				return new MixedCodeDocumentCodeFragment(this);
			}
			if (type == MixedCodeDocumentFragmentType.Text)
			{
				return new MixedCodeDocumentTextFragment(this);
			}
			throw new NotSupportedException();
		}

		// Token: 0x060001EE RID: 494 RVA: 0x0000FC06 File Offset: 0x0000DE06
		internal Encoding GetOutEncoding()
		{
			if (this._streamencoding != null)
			{
				return this._streamencoding;
			}
			return Encoding.UTF8;
		}

		// Token: 0x060001EF RID: 495 RVA: 0x0000FC1C File Offset: 0x0000DE1C
		private void IncrementPosition()
		{
			this._index++;
			if (this._c == 10)
			{
				this._lineposition = 1;
				this._line++;
				return;
			}
			this._lineposition++;
		}

		// Token: 0x060001F0 RID: 496 RVA: 0x0000FC5C File Offset: 0x0000DE5C
		private void Parse()
		{
			this._state = MixedCodeDocument.ParseState.Text;
			this._index = 0;
			this._currentfragment = this.CreateFragment(MixedCodeDocumentFragmentType.Text);
			while (this._index < this._text.Length)
			{
				this._c = (int)this._text[this._index];
				this.IncrementPosition();
				MixedCodeDocument.ParseState state = this._state;
				if (state != MixedCodeDocument.ParseState.Text)
				{
					if (state == MixedCodeDocument.ParseState.Code)
					{
						if (this._index + this.TokenCodeEnd.Length < this._text.Length && this._text.Substring(this._index - 1, this.TokenCodeEnd.Length) == this.TokenCodeEnd)
						{
							this._state = MixedCodeDocument.ParseState.Text;
							this._currentfragment.Length = this._index + this.TokenCodeEnd.Length - this._currentfragment.Index;
							this._index += this.TokenCodeEnd.Length;
							this._lineposition += this.TokenCodeEnd.Length;
							this._currentfragment = this.CreateFragment(MixedCodeDocumentFragmentType.Text);
							this.SetPosition();
						}
					}
				}
				else if (this._index + this.TokenCodeStart.Length < this._text.Length && this._text.Substring(this._index - 1, this.TokenCodeStart.Length) == this.TokenCodeStart)
				{
					this._state = MixedCodeDocument.ParseState.Code;
					this._currentfragment.Length = this._index - 1 - this._currentfragment.Index;
					this._currentfragment = this.CreateFragment(MixedCodeDocumentFragmentType.Code);
					this.SetPosition();
				}
			}
			this._currentfragment.Length = this._index - this._currentfragment.Index;
		}

		// Token: 0x060001F1 RID: 497 RVA: 0x0000FE40 File Offset: 0x0000E040
		private void SetPosition()
		{
			this._currentfragment.Line = this._line;
			this._currentfragment._lineposition = this._lineposition;
			this._currentfragment.Index = this._index - 1;
			this._currentfragment.Length = 0;
		}

		// Token: 0x0400009C RID: 156
		private int _c;

		// Token: 0x0400009D RID: 157
		internal MixedCodeDocumentFragmentList _codefragments;

		// Token: 0x0400009E RID: 158
		private MixedCodeDocumentFragment _currentfragment;

		// Token: 0x0400009F RID: 159
		internal MixedCodeDocumentFragmentList _fragments;

		// Token: 0x040000A0 RID: 160
		private int _index;

		// Token: 0x040000A1 RID: 161
		private int _line;

		// Token: 0x040000A2 RID: 162
		private int _lineposition;

		// Token: 0x040000A3 RID: 163
		private MixedCodeDocument.ParseState _state;

		// Token: 0x040000A4 RID: 164
		private Encoding _streamencoding;

		// Token: 0x040000A5 RID: 165
		internal string _text;

		// Token: 0x040000A6 RID: 166
		internal MixedCodeDocumentFragmentList _textfragments;

		/// <summary>
		/// Gets or sets the token representing code end.
		/// </summary>
		// Token: 0x040000A7 RID: 167
		public string TokenCodeEnd = "%>";

		/// <summary>
		/// Gets or sets the token representing code start.
		/// </summary>
		// Token: 0x040000A8 RID: 168
		public string TokenCodeStart = "<%";

		/// <summary>
		/// Gets or sets the token representing code directive.
		/// </summary>
		// Token: 0x040000A9 RID: 169
		public string TokenDirective = "@";

		/// <summary>
		/// Gets or sets the token representing response write directive.
		/// </summary>
		// Token: 0x040000AA RID: 170
		public string TokenResponseWrite = "Response.Write ";

		// Token: 0x040000AB RID: 171
		private string TokenTextBlock = "TextBlock({0})";

		// Token: 0x0200003C RID: 60
		private enum ParseState
		{
			// Token: 0x0400014C RID: 332
			Text,
			// Token: 0x0400014D RID: 333
			Code
		}
	}
}
