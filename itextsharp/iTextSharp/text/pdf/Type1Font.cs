using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.util;
using iTextSharp.text.error_messages;

namespace iTextSharp.text.pdf
{
	/// Reads a Type1 font
	///
	///  @author Paulo Soares (psoares@consiste.pt)
	// Token: 0x02000320 RID: 800
	internal class Type1Font : BaseFont
	{
		/// Creates a new Type1 font.
		/// @param ttfAfm the AFM file if the input is made with a <CODE>byte</CODE> array
		/// @param pfb the PFB file if the input is made with a <CODE>byte</CODE> array
		/// @param afmFile the name of one of the 14 built-in fonts or the location of an AFM file. The file must end in '.afm'
		/// @param enc the encoding to be applied to this font
		/// @param emb true if the font is to be embedded in the PDF
		/// @throws DocumentException the AFM file is invalid
		/// @throws IOException the AFM file could not be read
		// Token: 0x06001D09 RID: 7433 RVA: 0x000AC64C File Offset: 0x000AB64C
		internal Type1Font(string afmFile, string enc, bool emb, byte[] ttfAfm, byte[] pfb, bool forceRead)
		{
			if (emb && ttfAfm != null && pfb == null)
			{
				throw new DocumentException(MessageLocalization.GetComposedMessage("two.byte.arrays.are.needed.if.the.type1.font.is.embedded"));
			}
			if (emb && ttfAfm != null)
			{
				this.pfb = pfb;
			}
			this.encoding = enc;
			this.embedded = emb;
			this.fileName = afmFile;
			base.FontType = 0;
			RandomAccessFileOrArray randomAccessFileOrArray = null;
			Stream stream = null;
			if (BaseFont.BuiltinFonts14.ContainsKey(afmFile))
			{
				this.embedded = false;
				this.builtinFont = true;
				byte[] array = new byte[1024];
				try
				{
					stream = BaseFont.GetResourceStream("iTextSharp.text.pdf.fonts." + afmFile + ".afm");
					if (stream == null)
					{
						string composedMessage = MessageLocalization.GetComposedMessage("1.not.found.as.resource", afmFile);
						Console.Error.WriteLine(composedMessage);
						throw new DocumentException(composedMessage);
					}
					MemoryStream memoryStream = new MemoryStream();
					for (;;)
					{
						int num = stream.Read(array, 0, array.Length);
						if (num == 0)
						{
							break;
						}
						memoryStream.Write(array, 0, num);
					}
					array = memoryStream.ToArray();
				}
				finally
				{
					if (stream != null)
					{
						try
						{
							stream.Close();
						}
						catch
						{
						}
					}
				}
				try
				{
					randomAccessFileOrArray = new RandomAccessFileOrArray(array);
					this.Process(randomAccessFileOrArray);
					goto IL_026B;
				}
				finally
				{
					if (randomAccessFileOrArray != null)
					{
						try
						{
							randomAccessFileOrArray.Close();
						}
						catch
						{
						}
					}
				}
			}
			if (afmFile.ToLower(CultureInfo.InvariantCulture).EndsWith(".afm"))
			{
				try
				{
					if (ttfAfm == null)
					{
						randomAccessFileOrArray = new RandomAccessFileOrArray(afmFile, forceRead);
					}
					else
					{
						randomAccessFileOrArray = new RandomAccessFileOrArray(ttfAfm);
					}
					this.Process(randomAccessFileOrArray);
					goto IL_026B;
				}
				finally
				{
					if (randomAccessFileOrArray != null)
					{
						try
						{
							randomAccessFileOrArray.Close();
						}
						catch
						{
						}
					}
				}
			}
			if (afmFile.ToLower(CultureInfo.InvariantCulture).EndsWith(".pfm"))
			{
				try
				{
					MemoryStream memoryStream2 = new MemoryStream();
					if (ttfAfm == null)
					{
						randomAccessFileOrArray = new RandomAccessFileOrArray(afmFile, forceRead);
					}
					else
					{
						randomAccessFileOrArray = new RandomAccessFileOrArray(ttfAfm);
					}
					Pfm2afm.Convert(randomAccessFileOrArray, memoryStream2);
					randomAccessFileOrArray.Close();
					randomAccessFileOrArray = new RandomAccessFileOrArray(memoryStream2.ToArray());
					this.Process(randomAccessFileOrArray);
					goto IL_026B;
				}
				finally
				{
					if (randomAccessFileOrArray != null)
					{
						try
						{
							randomAccessFileOrArray.Close();
						}
						catch
						{
						}
					}
				}
			}
			throw new DocumentException(MessageLocalization.GetComposedMessage("1.is.not.an.afm.or.pfm.font.file", afmFile));
			IL_026B:
			this.EncodingScheme = this.EncodingScheme.Trim();
			if (this.EncodingScheme.Equals("AdobeStandardEncoding") || this.EncodingScheme.Equals("StandardEncoding"))
			{
				this.fontSpecific = false;
			}
			if (!this.encoding.StartsWith("#"))
			{
				PdfEncodings.ConvertToBytes(" ", enc);
			}
			base.CreateEncoding();
		}

		/// Gets the width from the font according to the <CODE>name</CODE> or,
		/// if the <CODE>name</CODE> is null, meaning it is a symbolic font,
		/// the char <CODE>c</CODE>.
		/// @param c the char if the font is symbolic
		/// @param name the glyph name
		/// @return the width of the char
		// Token: 0x06001D0A RID: 7434 RVA: 0x000AC988 File Offset: 0x000AB988
		internal override int GetRawWidth(int c, string name)
		{
			object[] array;
			if (name == null)
			{
				this.CharMetrics.TryGetValue(c, out array);
			}
			else
			{
				if (name.Equals(".notdef"))
				{
					return 0;
				}
				this.CharMetrics.TryGetValue(name, out array);
			}
			if (array != null)
			{
				return (int)array[1];
			}
			return 0;
		}

		/// Gets the kerning between two Unicode characters. The characters
		/// are converted to names and this names are used to find the kerning
		/// pairs in the <CODE>Hashtable</CODE> <CODE>KernPairs</CODE>.
		/// @param char1 the first char
		/// @param char2 the second char
		/// @return the kerning to be applied
		// Token: 0x06001D0B RID: 7435 RVA: 0x000AC9DC File Offset: 0x000AB9DC
		public override int GetKerning(int char1, int char2)
		{
			string text = GlyphList.UnicodeToName(char1);
			if (text == null)
			{
				return 0;
			}
			string text2 = GlyphList.UnicodeToName(char2);
			if (text2 == null)
			{
				return 0;
			}
			object[] array;
			this.KernPairs.TryGetValue(text, out array);
			if (array == null)
			{
				return 0;
			}
			for (int i = 0; i < array.Length; i += 2)
			{
				if (text2.Equals(array[i]))
				{
					return (int)array[i + 1];
				}
			}
			return 0;
		}

		/// Reads the font metrics
		/// @param rf the AFM file
		/// @throws DocumentException the AFM file is invalid
		/// @throws IOException the AFM file could not be read
		// Token: 0x06001D0C RID: 7436 RVA: 0x000ACA3C File Offset: 0x000ABA3C
		public void Process(RandomAccessFileOrArray rf)
		{
			bool flag = false;
			string text;
			while ((text = rf.ReadLine()) != null)
			{
				StringTokenizer stringTokenizer = new StringTokenizer(text, " ,\n\r\t\f");
				if (stringTokenizer.HasMoreTokens())
				{
					string text2 = stringTokenizer.NextToken();
					if (text2.Equals("FontName"))
					{
						this.FontName = stringTokenizer.NextToken("ÿ").Substring(1);
					}
					else if (text2.Equals("FullName"))
					{
						this.FullName = stringTokenizer.NextToken("ÿ").Substring(1);
					}
					else if (text2.Equals("FamilyName"))
					{
						this.FamilyName = stringTokenizer.NextToken("ÿ").Substring(1);
					}
					else if (text2.Equals("Weight"))
					{
						this.Weight = stringTokenizer.NextToken("ÿ").Substring(1);
					}
					else if (text2.Equals("ItalicAngle"))
					{
						this.ItalicAngle = float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("IsFixedPitch"))
					{
						this.IsFixedPitch = stringTokenizer.NextToken().Equals("true");
					}
					else if (text2.Equals("CharacterSet"))
					{
						this.CharacterSet = stringTokenizer.NextToken("ÿ").Substring(1);
					}
					else if (text2.Equals("FontBBox"))
					{
						this.llx = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
						this.lly = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
						this.urx = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
						this.ury = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("UnderlinePosition"))
					{
						this.UnderlinePosition = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("UnderlineThickness"))
					{
						this.UnderlineThickness = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("EncodingScheme"))
					{
						this.EncodingScheme = stringTokenizer.NextToken("ÿ").Substring(1);
					}
					else if (text2.Equals("CapHeight"))
					{
						this.CapHeight = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("XHeight"))
					{
						this.XHeight = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("Ascender"))
					{
						this.Ascender = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("Descender"))
					{
						this.Descender = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("StdHW"))
					{
						this.StdHW = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("StdVW"))
					{
						this.StdVW = (int)float.Parse(stringTokenizer.NextToken(), NumberFormatInfo.InvariantInfo);
					}
					else if (text2.Equals("StartCharMetrics"))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				throw new DocumentException(MessageLocalization.GetComposedMessage("missing.startcharmetrics.in.1", this.fileName));
			}
			while ((text = rf.ReadLine()) != null)
			{
				StringTokenizer stringTokenizer2 = new StringTokenizer(text);
				if (stringTokenizer2.HasMoreTokens())
				{
					string text3 = stringTokenizer2.NextToken();
					if (text3.Equals("EndCharMetrics"))
					{
						flag = false;
						break;
					}
					int num = -1;
					int num2 = 250;
					string text4 = "";
					int[] array = null;
					stringTokenizer2 = new StringTokenizer(text, ";");
					while (stringTokenizer2.HasMoreTokens())
					{
						StringTokenizer stringTokenizer3 = new StringTokenizer(stringTokenizer2.NextToken());
						if (stringTokenizer3.HasMoreTokens())
						{
							text3 = stringTokenizer3.NextToken();
							if (text3.Equals("C"))
							{
								num = int.Parse(stringTokenizer3.NextToken());
							}
							else if (text3.Equals("WX"))
							{
								num2 = (int)float.Parse(stringTokenizer3.NextToken(), NumberFormatInfo.InvariantInfo);
							}
							else if (text3.Equals("N"))
							{
								text4 = stringTokenizer3.NextToken();
							}
							else if (text3.Equals("B"))
							{
								array = new int[]
								{
									int.Parse(stringTokenizer3.NextToken()),
									int.Parse(stringTokenizer3.NextToken()),
									int.Parse(stringTokenizer3.NextToken()),
									int.Parse(stringTokenizer3.NextToken())
								};
							}
						}
					}
					object[] array2 = new object[] { num, num2, text4, array };
					if (num >= 0)
					{
						this.CharMetrics[num] = array2;
					}
					this.CharMetrics[text4] = array2;
				}
			}
			if (flag)
			{
				throw new DocumentException(MessageLocalization.GetComposedMessage("missing.endcharmetrics.in.1", this.fileName));
			}
			if (!this.CharMetrics.ContainsKey("nonbreakingspace"))
			{
				object[] array3;
				this.CharMetrics.TryGetValue("space", out array3);
				if (array3 != null)
				{
					this.CharMetrics["nonbreakingspace"] = array3;
				}
			}
			while ((text = rf.ReadLine()) != null)
			{
				StringTokenizer stringTokenizer4 = new StringTokenizer(text);
				if (stringTokenizer4.HasMoreTokens())
				{
					string text5 = stringTokenizer4.NextToken();
					if (text5.Equals("EndFontMetrics"))
					{
						return;
					}
					if (text5.Equals("StartKernPairs"))
					{
						flag = true;
						break;
					}
				}
			}
			if (!flag)
			{
				throw new DocumentException(MessageLocalization.GetComposedMessage("missing.endfontmetrics.in.1", this.fileName));
			}
			while ((text = rf.ReadLine()) != null)
			{
				StringTokenizer stringTokenizer5 = new StringTokenizer(text);
				if (stringTokenizer5.HasMoreTokens())
				{
					string text6 = stringTokenizer5.NextToken();
					if (text6.Equals("KPX"))
					{
						string text7 = stringTokenizer5.NextToken();
						string text8 = stringTokenizer5.NextToken();
						int num3 = (int)float.Parse(stringTokenizer5.NextToken(), NumberFormatInfo.InvariantInfo);
						object[] array4;
						this.KernPairs.TryGetValue(text7, out array4);
						if (array4 == null)
						{
							this.KernPairs[text7] = new object[] { text8, num3 };
						}
						else
						{
							int num4 = array4.Length;
							object[] array5 = new object[num4 + 2];
							Array.Copy(array4, 0, array5, 0, num4);
							array5[num4] = text8;
							array5[num4 + 1] = num3;
							this.KernPairs[text7] = array5;
						}
					}
					else if (text6.Equals("EndKernPairs"))
					{
						flag = false;
						break;
					}
				}
			}
			if (flag)
			{
				throw new DocumentException(MessageLocalization.GetComposedMessage("missing.endkernpairs.in.1", this.fileName));
			}
			rf.Close();
		}

		/// If the embedded flag is <CODE>false</CODE> or if the font is
		///  one of the 14 built in types, it returns <CODE>null</CODE>,
		/// otherwise the font is read and output in a PdfStream object.
		/// @return the PdfStream containing the font or <CODE>null</CODE>
		/// @throws DocumentException if there is an error reading the font
		// Token: 0x06001D0D RID: 7437 RVA: 0x000AD108 File Offset: 0x000AC108
		public override PdfStream GetFullFontStream()
		{
			if (this.builtinFont || !this.embedded)
			{
				return null;
			}
			RandomAccessFileOrArray randomAccessFileOrArray = null;
			PdfStream pdfStream;
			try
			{
				string text = this.fileName.Substring(0, this.fileName.Length - 3) + "pfb";
				if (this.pfb == null)
				{
					randomAccessFileOrArray = new RandomAccessFileOrArray(text, true);
				}
				else
				{
					randomAccessFileOrArray = new RandomAccessFileOrArray(this.pfb);
				}
				int length = randomAccessFileOrArray.Length;
				byte[] array = new byte[length - 18];
				int[] array2 = new int[3];
				int num = 0;
				for (int i = 0; i < 3; i++)
				{
					if (randomAccessFileOrArray.Read() != 128)
					{
						throw new DocumentException(MessageLocalization.GetComposedMessage("start.marker.missing.in.1", text));
					}
					if (randomAccessFileOrArray.Read() != Type1Font.PFB_TYPES[i])
					{
						throw new DocumentException(MessageLocalization.GetComposedMessage("incorrect.segment.type.in.1", text));
					}
					int num2 = randomAccessFileOrArray.Read();
					num2 += randomAccessFileOrArray.Read() << 8;
					num2 += randomAccessFileOrArray.Read() << 16;
					num2 += randomAccessFileOrArray.Read() << 24;
					array2[i] = num2;
					while (num2 != 0)
					{
						int num3 = randomAccessFileOrArray.Read(array, num, num2);
						if (num3 < 0)
						{
							throw new DocumentException(MessageLocalization.GetComposedMessage("premature.end.in.1", text));
						}
						num += num3;
						num2 -= num3;
					}
				}
				pdfStream = new BaseFont.StreamFont(array, array2, this.compressionLevel);
			}
			finally
			{
				if (randomAccessFileOrArray != null)
				{
					try
					{
						randomAccessFileOrArray.Close();
					}
					catch
					{
					}
				}
			}
			return pdfStream;
		}

		/// Generates the font descriptor for this font or <CODE>null</CODE> if it is
		/// one of the 14 built in fonts.
		/// @param fontStream the indirect reference to a PdfStream containing the font or <CODE>null</CODE>
		/// @return the PdfDictionary containing the font descriptor or <CODE>null</CODE>
		// Token: 0x06001D0E RID: 7438 RVA: 0x000AD2A4 File Offset: 0x000AC2A4
		public PdfDictionary GetFontDescriptor(PdfIndirectReference fontStream)
		{
			if (this.builtinFont)
			{
				return null;
			}
			PdfDictionary pdfDictionary = new PdfDictionary(PdfName.FONTDESCRIPTOR);
			pdfDictionary.Put(PdfName.ASCENT, new PdfNumber(this.Ascender));
			pdfDictionary.Put(PdfName.CAPHEIGHT, new PdfNumber(this.CapHeight));
			pdfDictionary.Put(PdfName.DESCENT, new PdfNumber(this.Descender));
			pdfDictionary.Put(PdfName.FONTBBOX, new PdfRectangle((float)this.llx, (float)this.lly, (float)this.urx, (float)this.ury));
			pdfDictionary.Put(PdfName.FONTNAME, new PdfName(this.FontName));
			pdfDictionary.Put(PdfName.ITALICANGLE, new PdfNumber(this.ItalicAngle));
			pdfDictionary.Put(PdfName.STEMV, new PdfNumber(this.StdVW));
			if (fontStream != null)
			{
				pdfDictionary.Put(PdfName.FONTFILE, fontStream);
			}
			int num = 0;
			if (this.IsFixedPitch)
			{
				num |= 1;
			}
			num |= (this.fontSpecific ? 4 : 32);
			if (this.ItalicAngle < 0f)
			{
				num |= 64;
			}
			if (this.FontName.IndexOf("Caps") >= 0 || this.FontName.EndsWith("SC"))
			{
				num |= 131072;
			}
			if (this.Weight.Equals("Bold"))
			{
				num |= 262144;
			}
			pdfDictionary.Put(PdfName.FLAGS, new PdfNumber(num));
			return pdfDictionary;
		}

		/// Generates the font dictionary for this font.
		/// @return the PdfDictionary containing the font dictionary
		/// @param firstChar the first valid character
		/// @param lastChar the last valid character
		/// @param shortTag a 256 bytes long <CODE>byte</CODE> array where each unused byte is represented by 0
		/// @param fontDescriptor the indirect reference to a PdfDictionary containing the font descriptor or <CODE>null</CODE>
		// Token: 0x06001D0F RID: 7439 RVA: 0x000AD410 File Offset: 0x000AC410
		private PdfDictionary GetFontBaseType(PdfIndirectReference fontDescriptor, int firstChar, int lastChar, byte[] shortTag)
		{
			PdfDictionary pdfDictionary = new PdfDictionary(PdfName.FONT);
			pdfDictionary.Put(PdfName.SUBTYPE, PdfName.TYPE1);
			pdfDictionary.Put(PdfName.BASEFONT, new PdfName(this.FontName));
			bool flag = this.encoding.Equals("Cp1252") || this.encoding.Equals("MacRoman");
			if (!this.fontSpecific || this.specialMap != null)
			{
				for (int i = firstChar; i <= lastChar; i++)
				{
					if (!this.differences[i].Equals(".notdef"))
					{
						firstChar = i;
						break;
					}
				}
				if (flag)
				{
					pdfDictionary.Put(PdfName.ENCODING, this.encoding.Equals("Cp1252") ? PdfName.WIN_ANSI_ENCODING : PdfName.MAC_ROMAN_ENCODING);
				}
				else
				{
					PdfDictionary pdfDictionary2 = new PdfDictionary(PdfName.ENCODING);
					PdfArray pdfArray = new PdfArray();
					bool flag2 = true;
					for (int j = firstChar; j <= lastChar; j++)
					{
						if (shortTag[j] != 0)
						{
							if (flag2)
							{
								pdfArray.Add(new PdfNumber(j));
								flag2 = false;
							}
							pdfArray.Add(new PdfName(this.differences[j]));
						}
						else
						{
							flag2 = true;
						}
					}
					pdfDictionary2.Put(PdfName.DIFFERENCES, pdfArray);
					pdfDictionary.Put(PdfName.ENCODING, pdfDictionary2);
				}
			}
			if (this.specialMap != null || this.forceWidthsOutput || !this.builtinFont || (!this.fontSpecific && !flag))
			{
				pdfDictionary.Put(PdfName.FIRSTCHAR, new PdfNumber(firstChar));
				pdfDictionary.Put(PdfName.LASTCHAR, new PdfNumber(lastChar));
				PdfArray pdfArray2 = new PdfArray();
				for (int k = firstChar; k <= lastChar; k++)
				{
					if (shortTag[k] == 0)
					{
						pdfArray2.Add(new PdfNumber(0));
					}
					else
					{
						pdfArray2.Add(new PdfNumber(this.widths[k]));
					}
				}
				pdfDictionary.Put(PdfName.WIDTHS, pdfArray2);
			}
			if (!this.builtinFont && fontDescriptor != null)
			{
				pdfDictionary.Put(PdfName.FONTDESCRIPTOR, fontDescriptor);
			}
			return pdfDictionary;
		}

		/// Outputs to the writer the font dictionaries and streams.
		/// @param writer the writer for this document
		/// @param ref the font indirect reference
		/// @param parms several parameters that depend on the font type
		/// @throws IOException on error
		/// @throws DocumentException error in generating the object
		// Token: 0x06001D10 RID: 7440 RVA: 0x000AD600 File Offset: 0x000AC600
		internal override void WriteFont(PdfWriter writer, PdfIndirectReference piref, object[] parms)
		{
			int num = (int)parms[0];
			int num2 = (int)parms[1];
			byte[] array = (byte[])parms[2];
			if (!(bool)parms[3] || !this.subset)
			{
				num = 0;
				num2 = array.Length - 1;
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = 1;
				}
			}
			PdfIndirectReference pdfIndirectReference = null;
			PdfObject pdfObject = this.GetFullFontStream();
			if (pdfObject != null)
			{
				PdfIndirectObject pdfIndirectObject = writer.AddToBody(pdfObject);
				pdfIndirectReference = pdfIndirectObject.IndirectReference;
			}
			pdfObject = this.GetFontDescriptor(pdfIndirectReference);
			if (pdfObject != null)
			{
				PdfIndirectObject pdfIndirectObject = writer.AddToBody(pdfObject);
				pdfIndirectReference = pdfIndirectObject.IndirectReference;
			}
			pdfObject = this.GetFontBaseType(pdfIndirectReference, num, num2, array);
			writer.AddToBody(pdfObject, piref);
		}

		/// Gets the font parameter identified by <CODE>key</CODE>. Valid values
		/// for <CODE>key</CODE> are <CODE>ASCENT</CODE>, <CODE>CAPHEIGHT</CODE>, <CODE>DESCENT</CODE>,
		/// <CODE>ITALICANGLE</CODE>, <CODE>BBOXLLX</CODE>, <CODE>BBOXLLY</CODE>, <CODE>BBOXURX</CODE>
		/// and <CODE>BBOXURY</CODE>.
		/// @param key the parameter to be extracted
		/// @param fontSize the font size in points
		/// @return the parameter in points
		// Token: 0x06001D11 RID: 7441 RVA: 0x000AD6C0 File Offset: 0x000AC6C0
		public override float GetFontDescriptor(int key, float fontSize)
		{
			switch (key)
			{
			case 1:
			case 9:
				return (float)this.Ascender * fontSize / 1000f;
			case 2:
				return (float)this.CapHeight * fontSize / 1000f;
			case 3:
			case 10:
				return (float)this.Descender * fontSize / 1000f;
			case 4:
				return this.ItalicAngle;
			case 5:
				return (float)this.llx * fontSize / 1000f;
			case 6:
				return (float)this.lly * fontSize / 1000f;
			case 7:
				return (float)this.urx * fontSize / 1000f;
			case 8:
				return (float)this.ury * fontSize / 1000f;
			case 11:
				return 0f;
			case 12:
				return (float)(this.urx - this.llx) * fontSize / 1000f;
			case 13:
				return (float)this.UnderlinePosition * fontSize / 1000f;
			case 14:
				return (float)this.UnderlineThickness * fontSize / 1000f;
			default:
				return 0f;
			}
		}

		/// Gets the postscript font name.
		/// @return the postscript font name
		// Token: 0x17000524 RID: 1316
		// (get) Token: 0x06001D12 RID: 7442 RVA: 0x000AD7CD File Offset: 0x000AC7CD
		// (set) Token: 0x06001D13 RID: 7443 RVA: 0x000AD7D5 File Offset: 0x000AC7D5
		public override string PostscriptFontName
		{
			get
			{
				return this.FontName;
			}
			set
			{
				this.FontName = value;
			}
		}

		// Token: 0x17000525 RID: 1317
		// (get) Token: 0x06001D14 RID: 7444 RVA: 0x000AD7E0 File Offset: 0x000AC7E0
		public override string[][] FullFontName
		{
			get
			{
				return new string[][] { new string[] { "", "", "", this.FullName } };
			}
		}

		// Token: 0x17000526 RID: 1318
		// (get) Token: 0x06001D15 RID: 7445 RVA: 0x000AD824 File Offset: 0x000AC824
		public override string[][] AllNameEntries
		{
			get
			{
				return new string[][] { new string[] { "4", "", "", "", this.FullName } };
			}
		}

		// Token: 0x17000527 RID: 1319
		// (get) Token: 0x06001D16 RID: 7446 RVA: 0x000AD870 File Offset: 0x000AC870
		public override string[][] FamilyFontName
		{
			get
			{
				return new string[][] { new string[] { "", "", "", this.FamilyName } };
			}
		}

		/// Checks if the font has any kerning pairs.
		/// @return <CODE>true</CODE> if the font has any kerning pairs
		// Token: 0x06001D17 RID: 7447 RVA: 0x000AD8B1 File Offset: 0x000AC8B1
		public override bool HasKernPairs()
		{
			return this.KernPairs.Count > 0;
		}

		/// Sets the kerning between two Unicode chars.
		/// @param char1 the first char
		/// @param char2 the second char
		/// @param kern the kerning to apply in normalized 1000 units
		/// @return <code>true</code> if the kerning was applied, <code>false</code> otherwise
		// Token: 0x06001D18 RID: 7448 RVA: 0x000AD8C4 File Offset: 0x000AC8C4
		public override bool SetKerning(int char1, int char2, int kern)
		{
			string text = GlyphList.UnicodeToName(char1);
			if (text == null)
			{
				return false;
			}
			string text2 = GlyphList.UnicodeToName(char2);
			if (text2 == null)
			{
				return false;
			}
			object[] array;
			this.KernPairs.TryGetValue(text, out array);
			if (array == null)
			{
				array = new object[] { text2, kern };
				this.KernPairs[text] = array;
				return true;
			}
			for (int i = 0; i < array.Length; i += 2)
			{
				if (text2.Equals(array[i]))
				{
					array[i + 1] = kern;
					return true;
				}
			}
			int num = array.Length;
			object[] array2 = new object[num + 2];
			Array.Copy(array, 0, array2, 0, num);
			array2[num] = text2;
			array2[num + 1] = kern;
			this.KernPairs[text] = array2;
			return true;
		}

		// Token: 0x06001D19 RID: 7449 RVA: 0x000AD988 File Offset: 0x000AC988
		protected override int[] GetRawCharBBox(int c, string name)
		{
			object[] array;
			if (name == null)
			{
				this.CharMetrics.TryGetValue(c, out array);
			}
			else
			{
				if (name.Equals(".notdef"))
				{
					return null;
				}
				this.CharMetrics.TryGetValue(name, out array);
			}
			if (array != null)
			{
				return (int[])array[3];
			}
			return null;
		}

		/// The PFB file if the input was made with a <CODE>byte</CODE> array.
		// Token: 0x040013F7 RID: 5111
		protected byte[] pfb;

		/// The Postscript font name.
		// Token: 0x040013F8 RID: 5112
		private string FontName;

		/// The full name of the font.
		// Token: 0x040013F9 RID: 5113
		private string FullName;

		/// The family name of the font.
		// Token: 0x040013FA RID: 5114
		private string FamilyName;

		/// The weight of the font: normal, bold, etc.
		// Token: 0x040013FB RID: 5115
		private string Weight = "";

		/// The italic angle of the font, usually 0.0 or negative.
		// Token: 0x040013FC RID: 5116
		private float ItalicAngle;

		/// <CODE>true</CODE> if all the characters have the same
		/// width.
		// Token: 0x040013FD RID: 5117
		private bool IsFixedPitch;

		/// The character set of the font.
		// Token: 0x040013FE RID: 5118
		private string CharacterSet;

		/// The llx of the FontBox.
		// Token: 0x040013FF RID: 5119
		private int llx = -50;

		/// The lly of the FontBox.
		// Token: 0x04001400 RID: 5120
		private int lly = -200;

		/// The lurx of the FontBox.
		// Token: 0x04001401 RID: 5121
		private int urx = 1000;

		/// The ury of the FontBox.
		// Token: 0x04001402 RID: 5122
		private int ury = 900;

		/// The underline position.
		// Token: 0x04001403 RID: 5123
		private int UnderlinePosition = -100;

		/// The underline thickness.
		// Token: 0x04001404 RID: 5124
		private int UnderlineThickness = 50;

		/// The font's encoding name. This encoding is 'StandardEncoding' or
		/// 'AdobeStandardEncoding' for a font that can be totally encoded
		/// according to the characters names. For all other names the
		/// font is treated as symbolic.
		// Token: 0x04001405 RID: 5125
		private string EncodingScheme = "FontSpecific";

		/// A variable.
		// Token: 0x04001406 RID: 5126
		private int CapHeight = 700;

		/// A variable.
		// Token: 0x04001407 RID: 5127
		private int XHeight = 480;

		/// A variable.
		// Token: 0x04001408 RID: 5128
		private int Ascender = 800;

		/// A variable.
		// Token: 0x04001409 RID: 5129
		private int Descender = -200;

		/// A variable.
		// Token: 0x0400140A RID: 5130
		private int StdHW;

		/// A variable.
		// Token: 0x0400140B RID: 5131
		private int StdVW = 80;

		/// Represents the section CharMetrics in the AFM file. Each
		/// value of this array contains a <CODE>Object[4]</CODE> with an
		/// Integer, Integer, String and int[]. This is the code, width, name and char bbox.
		/// The key is the name of the char and also an Integer with the char number.
		// Token: 0x0400140C RID: 5132
		private Dictionary<object, object[]> CharMetrics = new Dictionary<object, object[]>();

		/// Represents the section KernPairs in the AFM file. The key is
		/// the name of the first character and the value is a <CODE>Object[]</CODE>
		/// with 2 elements for each kern pair. Position 0 is the name of
		/// the second character and position 1 is the kerning distance. This is
		/// repeated for all the pairs.
		// Token: 0x0400140D RID: 5133
		private Dictionary<string, object[]> KernPairs = new Dictionary<string, object[]>();

		/// The file in use.
		// Token: 0x0400140E RID: 5134
		private string fileName;

		/// <CODE>true</CODE> if this font is one of the 14 built in fonts.
		// Token: 0x0400140F RID: 5135
		private bool builtinFont;

		/// Types of records in a PFB file. ASCII is 1 and BINARY is 2.
		/// They have to appear in the PFB file in this sequence.
		// Token: 0x04001410 RID: 5136
		private static readonly int[] PFB_TYPES = new int[] { 1, 2, 1 };
	}
}
