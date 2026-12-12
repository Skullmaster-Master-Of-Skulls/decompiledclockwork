using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls.Core.Interfaces;
using Spire.Xls.Core.Spreadsheet.Collections;

namespace Spire.Xls.Core.Spreadsheet
{
	// Token: 0x02000442 RID: 1090
	public class RichTextString : CommonWrapper, IRichTextString
	{
		// Token: 0x0600417F RID: 16767 RVA: 0x0024C6C8 File Offset: 0x0024B6C8
		internal RichTextString(spr\u1DF5 A_0, object A_1)
		{
			int num = 8;
			base..ctor();
			if (A_1 == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("丽ℿぁ⅃⡅㱇", num));
			}
			this.ᜅ = A_1;
			this.SetParents();
		}

		// Token: 0x06004180 RID: 16768 RVA: 0x0024C70C File Offset: 0x0024B70C
		internal RichTextString(spr\u1DF5 A_0, object A_1, bool A_2)
			: this(A_0, A_1, A_2, false)
		{
		}

		// Token: 0x06004181 RID: 16769 RVA: 0x0024C724 File Offset: 0x0024B724
		internal RichTextString(spr\u1DF5 A_0, object A_1, bool A_2, bool A_3)
			: this(A_0, A_1)
		{
			this.ᜃ = A_2;
			if (A_3)
			{
				this.ᜁ = new spr\u223A();
			}
		}

		// Token: 0x06004182 RID: 16770 RVA: 0x0024C754 File Offset: 0x0024B754
		internal RichTextString(spr\u1DF5 A_0, object A_1, spr\u223A A_2)
			: this(A_0, A_1)
		{
			this.ᜁ = A_2;
		}

		// Token: 0x06004183 RID: 16771 RVA: 0x0024C770 File Offset: 0x0024B770
		protected virtual void SetParents()
		{
			int num = 15;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005F;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜂ = XlsObject.FindParent(this.ᜅ, typeof(XlsWorkbook)) as XlsWorkbook;
			if (this.ᜂ != null)
			{
				return;
			}
			IL_005F:
			throw new ArgumentNullException(RecordTableEnumerator.b("ᕄ♆㭈⹊⍌㭎煐㱒㝔㵖㱘㡚⥜罞ɠɢ\u0b64०٨Ὢ䵬൮ᑰ卲፴ᡶ౸ᕺ\u197c兾", num));
		}

		// Token: 0x06004184 RID: 16772 RVA: 0x0024C7F4 File Offset: 0x0024B7F4
		public IFont GetFont(int index)
		{
			int num = 11;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num2 = 1;
					continue;
				case 1:
					if (index >= this.ᜁ.ᜏ().Length)
					{
						num2 = 3;
						continue;
					}
					goto IL_00A1;
				case 3:
					goto IL_003F;
				}
				goto IL_0029;
				IL_002D:
				if (true)
				{
				}
				num2 = 0;
				continue;
				IL_0029:
				if (index >= 0)
				{
					goto IL_002D;
				}
				IL_003F:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002D;
				default:
					goto IL_005F;
				}
			}
			IL_005F:
			if (false)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⡀ⵂ⅄≆ㅈ", num));
			IL_00A1:
			int num3 = this.ᜁ.ᜆ(index);
			XlsFont fontByIndex = this.GetFontByIndex(num3);
			return new FontWrapper(fontByIndex, true, false);
		}

		// Token: 0x06004185 RID: 16773 RVA: 0x0024C8C0 File Offset: 0x0024B8C0
		public virtual ExcelFont GetFontByPosition(int index)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return new ExcelFont(this.GetFont(index));
		}

		// Token: 0x06004186 RID: 16774 RVA: 0x0024C908 File Offset: 0x0024B908
		protected internal void SetRichTextFont(int iStartPos, int iEndPos, IFont font)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.BeginUpdate();
					int num = this.AddFont(font);
					int num2 = 22;
					for (;;)
					{
						XlsFont xlsFont;
						int length;
						int num3;
						int num4;
						switch (num2)
						{
						case 0:
							goto IL_0253;
						case 1:
							xlsFont = font as XlsFont;
							goto IL_015C;
						case 2:
							xlsFont = (font as FontWrapper).Wrapped;
							goto IL_015C;
						case 3:
							if (length >= iEndPos + 1)
							{
								num2 = 8;
								continue;
							}
							num2 = 23;
							continue;
						case 4:
							goto IL_00C8;
						case 5:
							goto IL_00C8;
						case 6:
							num = 0;
							num2 = 19;
							continue;
						case 7:
							num2 = 20;
							continue;
						case 8:
							if (true)
							{
							}
							num2 = 14;
							continue;
						case 9:
							goto IL_02A3;
						case 10:
							this.ᜁ.ᜇ()[iEndPos + 1] = num3;
							num2 = 13;
							continue;
						case 11:
							goto IL_01A1;
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02A3;
							default:
								if (false)
								{
								}
								if (iEndPos < this.ᜁ.ᜏ().Length - 1)
								{
									num2 = 15;
									continue;
								}
								goto IL_00C8;
							}
							break;
						case 13:
							goto IL_02C2;
						case 14:
							num4 = -1;
							goto IL_01F7;
						case 15:
							this.SetFont(iEndPos + 1, this.ᜁ.ᜏ().Length - 1, this.DefaultFont);
							num2 = 4;
							continue;
						case 16:
							if (num < 0)
							{
								num2 = 6;
								continue;
							}
							this.DefaultFontIndex = num;
							num2 = 24;
							continue;
						case 17:
							num2 = 1;
							continue;
						case 18:
							if (!(font is FontWrapper))
							{
								num2 = 17;
								continue;
							}
							num2 = 2;
							continue;
						case 19:
							goto IL_0187;
						case 20:
							if (this.ᜁ.ᜆ() > 0)
							{
								num2 = 9;
								continue;
							}
							num2 = 12;
							continue;
						case 21:
							if (num3 >= 0)
							{
								num2 = 10;
								continue;
							}
							goto IL_02C2;
						case 22:
							if (iStartPos == 0)
							{
								num2 = 7;
								continue;
							}
							this.ᜁ.ᜀ(iStartPos, iEndPos, num);
							num2 = 0;
							continue;
						case 23:
							num4 = this.ᜁ.ᜆ(iEndPos + 1);
							goto IL_01F7;
						case 24:
							goto IL_0187;
						}
						break;
						IL_00C8:
						num2 = 18;
						continue;
						IL_015C:
						XlsFont xlsFont2 = xlsFont;
						this.DefaultFont = xlsFont2;
						num2 = 16;
						continue;
						IL_0187:
						this.ᜁ.ᜀ(iStartPos, iEndPos, num);
						num2 = 11;
						continue;
						IL_01F7:
						num3 = num4;
						int num5;
						this.ᜁ.ᜁ(0, num5);
						num2 = 21;
						continue;
						IL_02A3:
						length = this.ᜁ.ᜏ().Length;
						num5 = this.DefaultFontIndex;
						num2 = 3;
						continue;
						IL_02C2:
						this.ᜁ.ᜀ(iStartPos, iEndPos, num);
						num2 = 5;
					}
				}
				IL_01A1:
				IL_0253:
				this.EndUpdate();
				return;
			}
		}

		// Token: 0x06004187 RID: 16775 RVA: 0x0024CC50 File Offset: 0x0024BC50
		public virtual void SetFont(int startIndex, int endIndex, IFont font)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.SetRichTextFont(startIndex, endIndex, font);
		}

		// Token: 0x06004188 RID: 16776 RVA: 0x0024CC94 File Offset: 0x0024BC94
		public void ClearFormatting()
		{
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					this.BeginUpdate();
					this.ᜁ.ᜉ();
					this.EndUpdate();
					num = 1;
					continue;
				case 1:
					return;
				case 2:
					if (this.IsFormatted)
					{
						num = 0;
						continue;
					}
					return;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				}
				if (this.ᜁ == null)
				{
					break;
				}
				if (true)
				{
				}
				num = 3;
			}
		}

		// Token: 0x17000D1F RID: 3359
		// (get) Token: 0x06004189 RID: 16777 RVA: 0x0024CD48 File Offset: 0x0024BD48
		// (set) Token: 0x0600418A RID: 16778 RVA: 0x0024CDD4 File Offset: 0x0024BDD4
		public string Text
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							this.ᜁ = new spr\u223A();
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_006F;
					}
					if (true)
					{
					}
					if (this.ᜁ != null)
					{
						break;
					}
					num = 0;
				}
				IL_006F:
				return this.ᜁ.ᜏ();
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.BeginUpdate();
				this.ᜁ.ᜁ(value);
				this.ᜁ.ᜉ();
				this.EndUpdate();
			}
		}

		// Token: 0x17000D20 RID: 3360
		// (get) Token: 0x0600418B RID: 16779 RVA: 0x0024CE34 File Offset: 0x0024BE34
		public string RtfText
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜉ();
			}
		}

		// Token: 0x17000D21 RID: 3361
		// (get) Token: 0x0600418C RID: 16780 RVA: 0x0024CE78 File Offset: 0x0024BE78
		public bool IsFormatted
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002E;
				}
				if (false)
				{
				}
				if (this.ᜁ == null)
				{
					return false;
				}
				IL_002E:
				if (true)
				{
				}
				return this.ᜁ.ᜆ() > 0;
			}
		}

		/// <summary>
		/// Appends rich text string with specified text and font.
		/// </summary>
		/// <param name="text">Text to append.</param>
		/// <param name="font">Font to use.</param>
		// Token: 0x0600418D RID: 16781 RVA: 0x0024CED0 File Offset: 0x0024BED0
		public void Append(string text, IFont font)
		{
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.BeginUpdate();
			int length = this.ᜁ.ᜏ().Length;
			spr\u223A spr_u223A = this.ᜁ;
			spr_u223A.ᜁ(spr_u223A.ᜏ() + text);
			this.SetFont(length, length + text.Length - 1, font);
			this.EndUpdate();
		}

		// Token: 0x0600418E RID: 16782 RVA: 0x0024CF54 File Offset: 0x0024BF54
		internal void ᜁ(int A_0, int A_1)
		{
			for (;;)
			{
				string text = this.ᜁ.ᜏ();
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0 >= text.Length)
						{
							num = 3;
							continue;
						}
						this.ᜁ.ᜅ(A_0);
						num = 1;
						continue;
					case 1:
						goto IL_006B;
					case 2:
						goto IL_00AA;
					case 3:
						this.ᜁ.ᜁ(string.Empty);
						this.ClearFormatting();
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 2;
							continue;
						}
						break;
					case 4:
						if (A_0 > 0)
						{
							num = 5;
							continue;
						}
						goto IL_00CD;
					case 5:
						if (true)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
			}
			IL_006B:
			IL_00AA:
			IL_00CD:
			this.ᜁ.ᜂ(this.ᜁ.ᜏ().Length - A_1);
		}

		// Token: 0x0600418F RID: 16783 RVA: 0x0024D04C File Offset: 0x0024C04C
		internal void ᜁ(string A_0)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.BeginUpdate();
			this.ᜁ.ᜏ();
			this.ᜁ.ᜁ(A_0);
			this.EndUpdate();
		}

		/// <summary>
		/// Returns parent object. Read-only.
		/// </summary>
		// Token: 0x17000D22 RID: 3362
		// (get) Token: 0x06004190 RID: 16784 RVA: 0x0024D0AC File Offset: 0x0024C0AC
		public object Parent
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜅ;
			}
		}

		/// <summary>
		/// Returns parent application object. Read-only.
		/// </summary>
		// Token: 0x17000D23 RID: 3363
		// (get) Token: 0x06004191 RID: 16785 RVA: 0x0024D0F0 File Offset: 0x0024C0F0
		internal spr\u1DF5 Application
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜂ.ReservedHandle;
			}
		}

		// Token: 0x17000D24 RID: 3364
		// (get) Token: 0x06004192 RID: 16786 RVA: 0x0024D138 File Offset: 0x0024C138
		public SizeF StringSize
		{
			get
			{
				switch (0)
				{
				default:
				{
					if (true)
					{
					}
					SizeF sizeF;
					int num;
					SizeF sizeF2;
					for (;;)
					{
						sizeF = new SizeF(0f, 0f);
						num = 0;
						int num2 = 0;
						int num3 = this.ᜁ.ᜆ();
						int num4 = 0;
						for (;;)
						{
							switch (num4)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0092;
								default:
									if (false)
									{
									}
									goto IL_0079;
								}
								break;
							case 1:
								goto IL_0079;
							case 2:
							{
								if (num2 >= num3)
								{
									goto IL_0092;
								}
								int num5 = this.ᜁ.ᜄ(num2);
								sizeF2 = this.ᜀ(num, num5);
								sizeF.Width += sizeF2.Width;
								sizeF.Height = Math.Max(sizeF2.Height, sizeF.Height);
								num = num5;
								num2++;
								num4 = 1;
								continue;
							}
							case 3:
								goto IL_009E;
							}
							break;
							IL_0079:
							num4 = 2;
							continue;
							IL_0092:
							num4 = 3;
						}
					}
					IL_009E:
					sizeF2 = this.ᜀ(num, this.Text.Length);
					sizeF.Width += sizeF2.Width;
					sizeF.Height = Math.Max(sizeF2.Height, sizeF.Height);
					return sizeF;
				}
				}
			}
		}

		// Token: 0x17000D25 RID: 3365
		// (get) Token: 0x06004193 RID: 16787 RVA: 0x0024D288 File Offset: 0x0024C288
		// (set) Token: 0x06004194 RID: 16788 RVA: 0x0024D2E0 File Offset: 0x0024C2E0
		public virtual XlsFont DefaultFont
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return (XlsFont)this.ᜂ.InnerFonts[this.ᜆ];
			}
			internal set
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜆ = value.Index;
			}
		}

		// Token: 0x17000D26 RID: 3366
		// (get) Token: 0x06004195 RID: 16789 RVA: 0x0024D328 File Offset: 0x0024C328
		internal spr\u223A TextObject
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				return this.ᜁ;
			}
		}

		// Token: 0x17000D27 RID: 3367
		// (get) Token: 0x06004196 RID: 16790 RVA: 0x0024D36C File Offset: 0x0024C36C
		internal XlsWorkbook Workbook
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜂ;
			}
		}

		// Token: 0x17000D28 RID: 3368
		// (get) Token: 0x06004197 RID: 16791 RVA: 0x0024D3B0 File Offset: 0x0024C3B0
		// (set) Token: 0x06004198 RID: 16792 RVA: 0x0024D3F4 File Offset: 0x0024C3F4
		internal int DefaultFontIndex
		{
			get
			{
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜆ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜆ = value;
			}
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x06004199 RID: 16793 RVA: 0x0024D438 File Offset: 0x0024C438
		// (set) Token: 0x0600419A RID: 16794 RVA: 0x0024D47C File Offset: 0x0024C47C
		internal string ImageRTF
		{
			get
			{
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				return this.ᜇ;
			}
			set
			{
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				this.ᜇ = value;
			}
		}

		// Token: 0x0600419B RID: 16795 RVA: 0x0024D4C0 File Offset: 0x0024C4C0
		protected virtual int GetFontIndex(int iPosition)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜁ.ᜃ(iPosition);
		}

		// Token: 0x0600419C RID: 16796 RVA: 0x0024D508 File Offset: 0x0024C508
		protected virtual XlsFont GetFontByIndex(int iFontIndex)
		{
			XlsFont xlsFont;
			for (;;)
			{
				xlsFont = null;
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_005D:
					xlsFont = (XlsFont)this.ᜂ.InnerFonts[iFontIndex];
					num = 3;
					break;
				default:
					if (false)
					{
					}
					num = 5;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.DefaultFontIndex >= 0)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						goto IL_005D;
					case 1:
						xlsFont = this.DefaultFont;
						num = 2;
						continue;
					case 2:
						return xlsFont;
					case 3:
						return xlsFont;
					case 4:
						num = 0;
						continue;
					case 5:
						if (iFontIndex == 0)
						{
							num = 4;
							continue;
						}
						goto IL_005D;
					}
					break;
				}
			}
			return xlsFont;
		}

		// Token: 0x0600419D RID: 16797 RVA: 0x0024D5D4 File Offset: 0x0024C5D4
		public override void BeginUpdate()
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003E;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			if (this.ᜃ)
			{
				throw new spr\u23DE();
			}
			IL_003E:
			base.BeginUpdate();
		}

		// Token: 0x0600419E RID: 16798 RVA: 0x0024D628 File Offset: 0x0024C628
		public override void EndUpdate()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.EndUpdate();
		}

		// Token: 0x0600419F RID: 16799 RVA: 0x0024D66C File Offset: 0x0024C66C
		public virtual void CopyFrom(RichTextString source, Dictionary<int, int> dicFontIndexes)
		{
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			this.BeginUpdate();
			this.ᜁ = source.ᜁ.ᜁ(dicFontIndexes);
			this.EndUpdate();
		}

		// Token: 0x060041A0 RID: 16800 RVA: 0x0024D6C8 File Offset: 0x0024C6C8
		internal virtual void Parse(spr\u223A text, Dictionary<int, int> dicFontIndexes, ExcelParseOptions options)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					int num3;
					XlsFontsCollection innerFonts;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						goto IL_014F;
					case 2:
						num3 = 0;
						num2 = 1;
						continue;
					case 3:
						goto IL_00FE;
					case 4:
						if (num3 > innerFonts.Count)
						{
							num2 = 2;
							continue;
						}
						goto IL_014F;
					case 5:
						goto IL_00FE;
					case 7:
						num4 = 0;
						num2 = 3;
						continue;
					case 8:
						goto IL_0069;
					case 9:
						if (num5 > 0)
						{
							num2 = 7;
							continue;
						}
						return;
					case 10:
						if (num4 >= num5)
						{
							num2 = 0;
							continue;
						}
						num3 = text.ᜃ(num4);
						num3 = XlsFont.ᜀ(num3, dicFontIndexes, options);
						num2 = 4;
						continue;
					}
					if (text == null)
					{
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					this.ᜁ = text.ᜍ();
					num3 = 0;
					innerFonts = this.ᜂ.InnerFonts;
					num5 = text.ᜆ();
					num2 = 9;
					continue;
					IL_00FE:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						num2 = 10;
						continue;
					}
					IL_014F:
					this.ᜁ.ᜂ(num4, num3);
					num4++;
					num2 = 5;
				}
				IL_0069:
				throw new ArgumentNullException(RecordTableEnumerator.b("䈵崷䈹䠻", num));
			}
			}
		}

		/// <summary>
		/// Creates a copy of the current object.
		/// </summary>
		/// <param name="parent">Parent object for the new object.</param>
		/// <returns>A copy of the current object.</returns>
		// Token: 0x060041A1 RID: 16801 RVA: 0x0024D854 File Offset: 0x0024C854
		public override object Clone(object parent)
		{
			int num = 11;
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				if (parent == null)
				{
					throw new ArgumentNullException(RecordTableEnumerator.b("ㅀ≂㝄≆❈㽊", num));
				}
				break;
			}
			RichTextString richTextString = (RichTextString)base.Clone(parent);
			richTextString.ᜅ = parent;
			richTextString.ᜁ = this.ᜁ.ᜍ();
			this.SetParents();
			return richTextString;
		}

		// Token: 0x060041A2 RID: 16802 RVA: 0x0024D8E0 File Offset: 0x0024C8E0
		public virtual void Clear()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜁ = this.ᜁ.ᜍ();
			this.ᜁ.ᜉ();
			this.ᜁ.ᜁ(string.Empty);
		}

		// Token: 0x060041A3 RID: 16803 RVA: 0x0024D948 File Offset: 0x0024C948
		protected virtual int AddFont(IFont font)
		{
			XlsFont xlsFont;
			for (;;)
			{
				IInternalFont internalFont = (IInternalFont)font;
				xlsFont = null;
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						xlsFont = (internalFont as FontWrapper).Font;
						num = 1;
						continue;
					case 1:
						goto IL_0091;
					case 2:
						if (internalFont is FontWrapper)
						{
							num = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0093;
						default:
							if (false)
							{
							}
							xlsFont = font as XlsFont;
							num = 3;
							continue;
						}
						break;
					case 3:
						goto IL_0078;
					}
					break;
				}
			}
			IL_0078:
			IL_0091:
			IL_0093:
			xlsFont = this.ᜂ.InnerFonts.Add(xlsFont) as XlsFont;
			return xlsFont.Index;
		}

		// Token: 0x060041A4 RID: 16804 RVA: 0x0024DA08 File Offset: 0x0024CA08
		private void ᜀ(RtfTextWriter A_0, string A_1)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00CF;
					case 1:
					{
						int num3;
						XlsFont fontByIndex = this.GetFontByIndex(num3);
						this.ᜀ(fontByIndex, A_0);
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_007A;
					case 3:
						goto IL_0078;
					case 4:
						goto IL_00CF;
					case 5:
						goto IL_00EB;
					case 6:
						goto IL_00DB;
					case 8:
					{
						int num3;
						if (num3 != 0)
						{
							num2 = 1;
							continue;
						}
						goto IL_007A;
					}
					}
					int num4;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_00DB:
						int num5;
						if (num4 >= num5)
						{
							num2 = 5;
							continue;
						}
						int num3 = this.ᜁ.ᜃ(num4);
						if (true)
						{
						}
						num2 = 8;
						continue;
					}
					default:
					{
						if (false)
						{
						}
						if (A_0 == null)
						{
							num2 = 3;
							continue;
						}
						num4 = 0;
						int num5 = this.ᜁ.ᜆ();
						num2 = 4;
						continue;
					}
					}
					IL_007A:
					num4++;
					num2 = 0;
					continue;
					IL_00CF:
					num2 = 6;
				}
				IL_0078:
				throw new ArgumentNullException(RecordTableEnumerator.b("㑂㝄⹆㵈⹊㽌", num));
				IL_00EB:
				this.ᜀ(this.DefaultFont, A_0);
				A_0.WriteTag(RtfTags.RtfBegin);
				A_0.WriteFontTable();
				A_0.WriteColorTable();
				A_0.ᜃ(A_1);
				return;
			}
			}
		}

		// Token: 0x060041A5 RID: 16805 RVA: 0x0024DB70 File Offset: 0x0024CB70
		internal void ᜀ(spr\u223A A_0)
		{
			int num = 9;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			if (A_0 == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("尾⹀⹂⡄≆❈㽊᥌⩎⥐❒", num));
			}
			IL_0050:
			this.ᜁ = A_0;
		}

		// Token: 0x060041A6 RID: 16806 RVA: 0x0024DBD4 File Offset: 0x0024CBD4
		private SizeF ᜀ(int A_0, int A_1)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0064;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			if (A_0 < A_1)
			{
				XlsFont xlsFont = this.ᜃ(A_0);
				int num = A_1 - A_0;
				string text = this.Text.Substring(A_0, num);
				text.IndexOfAny(RichTextString.ᜄ);
				return xlsFont.MeasureStringSpecial(text);
			}
			IL_0064:
			return new SizeF(0f, 0f);
		}

		// Token: 0x060041A7 RID: 16807 RVA: 0x0024DC54 File Offset: 0x0024CC54
		internal string ᜉ()
		{
			switch (0)
			{
			default:
			{
				RtfTextWriter rtfTextWriter;
				for (;;)
				{
					this.ᜁ.ᜈ();
					rtfTextWriter = new RtfTextWriter();
					this.ᜀ(rtfTextWriter);
					string text = this.ᜁ.ᜏ();
					int num = this.ᜁ.ᜆ();
					int num2 = 0;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_012F;
						case 1:
							if (text.Length > 0)
							{
								num3 = 6;
								continue;
							}
							goto IL_0167;
						case 2:
							goto IL_009D;
						case 3:
						{
							int num4 = 0;
							num3 = 7;
							continue;
						}
						case 4:
							goto IL_0142;
						case 5:
						{
							int num4;
							if (num4 > num)
							{
								num3 = 8;
								continue;
							}
							num2 = this.ᜀ(rtfTextWriter, num4, num2);
							num4++;
							num3 = 4;
							continue;
						}
						case 6:
							num3 = 9;
							continue;
						case 7:
							goto IL_0142;
						case 8:
							num3 = 2;
							continue;
						case 9:
							if (true)
							{
							}
							if (num > 0)
							{
								num3 = 3;
								continue;
							}
							this.ᜀ(rtfTextWriter, this.DefaultFont.Index, text);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_012F;
							}
							if (false)
							{
							}
							num3 = 0;
							continue;
						}
						break;
						IL_0142:
						num3 = 5;
					}
				}
				IL_009D:
				IL_012F:
				IL_0167:
				rtfTextWriter.WriteTag(RtfTags.RtfEnd);
				return rtfTextWriter.ToString();
			}
			}
		}

		// Token: 0x060041A8 RID: 16808 RVA: 0x0024DDD8 File Offset: 0x0024CDD8
		internal string ᜃ(string A_0)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				RtfTextWriter rtfTextWriter;
				for (;;)
				{
					this.ᜁ.ᜈ();
					rtfTextWriter = new RtfTextWriter();
					this.ᜀ(rtfTextWriter, A_0);
					string text = this.ᜁ.ᜏ();
					int num = this.ᜁ.ᜆ();
					int num2 = 0;
					int num3 = 5;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0142;
						case 1:
							num3 = 9;
							continue;
						case 2:
						{
							int num4;
							if (num4 > num)
							{
								num3 = 1;
								continue;
							}
							num2 = this.ᜀ(rtfTextWriter, num4, num2, A_0);
							num4++;
							num3 = 4;
							continue;
						}
						case 3:
							goto IL_012F;
						case 4:
							goto IL_0142;
						case 5:
							if (text.Length > 0)
							{
								num3 = 7;
								continue;
							}
							goto IL_0167;
						case 6:
							if (num > 0)
							{
								num3 = 8;
								continue;
							}
							this.ᜀ(rtfTextWriter, this.DefaultFont.Index, text, A_0);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_012F;
							}
							if (false)
							{
							}
							num3 = 3;
							continue;
						case 7:
							num3 = 6;
							continue;
						case 8:
						{
							int num4 = 0;
							num3 = 0;
							continue;
						}
						case 9:
							goto IL_00A6;
						}
						break;
						IL_0142:
						num3 = 2;
					}
				}
				IL_00A6:
				IL_012F:
				IL_0167:
				rtfTextWriter.WriteTag(RtfTags.RtfEnd);
				return rtfTextWriter.ToString();
			}
			}
		}

		// Token: 0x060041A9 RID: 16809 RVA: 0x0024DF5C File Offset: 0x0024CF5C
		internal XlsFont ᜃ(int A_0)
		{
			int num = 10;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_009F;
				case 2:
					if (A_0 >= this.ᜁ.ᜏ().Length)
					{
						num2 = 0;
						continue;
					}
					goto IL_00A1;
				case 3:
					num2 = 2;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00A1;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_0 < 0)
					{
						goto IL_0065;
					}
					num2 = 3;
					break;
				}
			}
			IL_0065:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⤿ቁ⭃㕅ⅇ㹉╋⅍㹏", num));
			IL_009F:
			goto IL_0065;
			IL_00A1:
			int num3 = this.ᜁ.ᜆ(A_0);
			return this.GetFontByIndex(num3);
		}

		// Token: 0x060041AA RID: 16810 RVA: 0x0024E020 File Offset: 0x0024D020
		private int ᜀ(RtfTextWriter A_0, int A_1, int A_2)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				int num2 = 9;
				int num3;
				string text;
				int num4;
				for (;;)
				{
					string text2;
					int num5;
					int num6;
					int num7;
					switch (num2)
					{
					case 0:
						num2 = 12;
						continue;
					case 1:
						if (num3 == A_2)
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						text = text2.Substring(A_2, num3 - A_2);
						num2 = 15;
						continue;
					case 2:
						if (num4 == 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_024E;
					case 3:
						return A_2;
					case 4:
						num5 = this.ᜁ.ᜄ(A_1);
						goto IL_01B9;
					case 5:
						if (A_1 > num6)
						{
							num2 = 17;
							continue;
						}
						text2 = this.ᜁ.ᜏ();
						num2 = 13;
						continue;
					case 6:
						goto IL_0084;
					case 7:
						goto IL_00A6;
					case 8:
						num7 = 0;
						goto IL_012D;
					case 10:
						if (A_1 >= 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_01D8;
					case 11:
						goto IL_01B4;
					case 12:
						num7 = this.ᜁ.ᜃ(A_1 - 1);
						goto IL_012D;
					case 13:
						if (A_1 != num6)
						{
							num2 = 16;
							continue;
						}
						num2 = 7;
						continue;
					case 14:
						num4 = this.DefaultFont.Index;
						num2 = 11;
						continue;
					case 15:
						if (A_1 != 0)
						{
							num2 = 0;
							continue;
						}
						num2 = 8;
						continue;
					case 16:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A6;
						default:
							if (false)
							{
							}
							num2 = 4;
							continue;
						}
						break;
					case 17:
						goto IL_016F;
					case 18:
						num2 = 5;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 6;
						continue;
					}
					num6 = this.ᜁ.ᜆ();
					num2 = 10;
					continue;
					IL_012D:
					num4 = num7;
					num2 = 2;
					continue;
					IL_01B9:
					num3 = num5;
					num2 = 1;
					continue;
					IL_00A6:
					num5 = text2.Length;
					goto IL_01B9;
				}
				IL_0084:
				throw new ArgumentNullException(RecordTableEnumerator.b("㽇㡉╋㩍㕏⁑", num));
				IL_016F:
				goto IL_01D8;
				IL_01B4:
				goto IL_024E;
				IL_01D8:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("㩇㽉≋ݍ㹏㙑ㅓ⹕", num), RecordTableEnumerator.b("㩇㽉≋ݍ㹏㙑ㅓ⹕硗⥙㑛ㅝᕟ\u0e61c䙥੧ཀྵ䱫\u036dὯqᅳ噵౷ቹᵻၽꁿ\uf881\ue183\uf485\ue787ꪉ\ued8b\ue08d\uf48f늑\uf893\uf395\ueb97\ue999벛\uea9d좟쎡쪣蚥쮧얩\ud9ab삭쒯鲱", num));
				IL_024E:
				this.ᜀ(A_0, num4, text);
				return num3;
			}
			}
		}

		// Token: 0x060041AB RID: 16811 RVA: 0x0024E288 File Offset: 0x0024D288
		private int ᜀ(RtfTextWriter A_0, int A_1, int A_2, string A_3)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				int num3;
				string text;
				int num6;
				for (;;)
				{
					string text2;
					int num4;
					int num5;
					int num7;
					switch (num2)
					{
					case 0:
						if (num3 == A_2)
						{
							num2 = 12;
							continue;
						}
						text = text2.Substring(A_2, num3 - A_2);
						num2 = 17;
						continue;
					case 2:
						num4 = 0;
						goto IL_0135;
					case 3:
						if (A_1 > num5)
						{
							num2 = 16;
							continue;
						}
						text2 = this.ᜁ.ᜏ();
						num2 = 5;
						continue;
					case 4:
						if (num6 == 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_024E;
					case 5:
						if (A_1 != num5)
						{
							num2 = 6;
							continue;
						}
						num2 = 11;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AE;
						}
						if (false)
						{
						}
						num2 = 7;
						continue;
					case 7:
						num7 = this.ᜁ.ᜄ(A_1);
						goto IL_01C1;
					case 8:
						if (A_1 >= 0)
						{
							num2 = 18;
							continue;
						}
						goto IL_01E0;
					case 9:
						goto IL_01BC;
					case 10:
						num4 = this.ᜁ.ᜃ(A_1 - 1);
						goto IL_0135;
					case 11:
						goto IL_00AE;
					case 12:
						return A_2;
					case 13:
						goto IL_0084;
					case 14:
						num6 = this.DefaultFont.Index;
						num2 = 9;
						continue;
					case 15:
						num2 = 10;
						continue;
					case 16:
						goto IL_0177;
					case 17:
						if (A_1 != 0)
						{
							num2 = 15;
							continue;
						}
						num2 = 2;
						continue;
					case 18:
						num2 = 3;
						continue;
					}
					if (A_0 == null)
					{
						num2 = 13;
						continue;
					}
					num5 = this.ᜁ.ᜆ();
					num2 = 8;
					continue;
					IL_0135:
					num6 = num4;
					num2 = 4;
					continue;
					IL_01C1:
					num3 = num7;
					num2 = 0;
					continue;
					IL_00AE:
					num7 = text2.Length;
					goto IL_01C1;
				}
				IL_0084:
				if (true)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
				IL_0177:
				goto IL_01E0;
				IL_01BC:
				goto IL_024E;
				IL_01E0:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("䬸为匼瘾⽀❂⁄㽆", num), RecordTableEnumerator.b("漸娺儼䨾⑀捂♄♆❈╊≌㭎煐ㅒご睖㕘㹚⹜ⱞ䅠ᝢ\u0d64٦ݨ䭪嵬佮ၰᵲᅴ坶Ṹॺ\u187cṾ\uf580\ue682\uf784Ꞇﶈ\ue38a\uec8c\ue18e놐朗횔\uf896\uec98\uf59a\ue99c뾞負莢钤", num));
				IL_024E:
				this.ᜀ(A_0, num6, text, A_3);
				return num3;
			}
			}
		}

		// Token: 0x060041AC RID: 16812 RVA: 0x0024E4F0 File Offset: 0x0024D4F0
		private void ᜀ(RtfTextWriter A_0)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E5;
					case 1:
					{
						if (true)
						{
						}
						int num3;
						if (num3 != 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_0077;
					}
					case 2:
					{
						int num3;
						XlsFont fontByIndex = this.GetFontByIndex(num3);
						this.ᜀ(fontByIndex, A_0);
						num2 = 5;
						continue;
					}
					case 3:
						goto IL_0075;
					case 4:
						goto IL_00C9;
					case 5:
						goto IL_0077;
					case 6:
						goto IL_00D5;
					case 7:
						goto IL_00C9;
					}
					int num4;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_00D5:
						int num5;
						if (num4 >= num5)
						{
							num2 = 0;
							continue;
						}
						int num3 = this.ᜁ.ᜃ(num4);
						num2 = 1;
						continue;
					}
					default:
					{
						if (false)
						{
						}
						if (A_0 == null)
						{
							num2 = 3;
							continue;
						}
						num4 = 0;
						int num5 = this.ᜁ.ᜆ();
						num2 = 4;
						continue;
					}
					}
					IL_0077:
					num4++;
					num2 = 7;
					continue;
					IL_00C9:
					num2 = 6;
				}
				IL_0075:
				throw new ArgumentNullException(RecordTableEnumerator.b("丸䤺吼䬾⑀ㅂ", num));
				IL_00E5:
				this.ᜀ(this.DefaultFont, A_0);
				A_0.WriteTag(RtfTags.RtfBegin);
				A_0.WriteFontTable();
				A_0.WriteColorTable();
				return;
			}
			}
		}

		// Token: 0x060041AD RID: 16813 RVA: 0x0024E64C File Offset: 0x0024D64C
		private void ᜀ(XlsFont A_0, RtfTextWriter A_1)
		{
			int num = 17;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0034;
				case 1:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A1;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_0056;
					}
					break;
				}
				goto IL_0029;
				IL_002C:
				num2 = 0;
				continue;
				IL_0029:
				if (A_0 == null)
				{
					goto IL_002C;
				}
				num2 = 1;
			}
			IL_0034:
			throw new ArgumentNullException(RecordTableEnumerator.b("ⅆ♈╊㥌᭎㹐ቒㅔ㍖", num));
			IL_0056:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("う㭈≊㥌⩎⍐", num));
			IL_00A1:
			Font font = A_0.GenerateNativeFont();
			A_1.AddFont(font);
			A_1.AddColor(A_0.Color);
		}

		// Token: 0x060041AE RID: 16814 RVA: 0x0024E718 File Offset: 0x0024D718
		private void ᜀ(RtfTextWriter A_0, int A_1, string A_2)
		{
			int num = 4;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_003C;
				case 1:
					goto IL_00D7;
				case 3:
					goto IL_0059;
				case 4:
					if (A_2.Length == 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_00E6;
				case 5:
					if (A_2 == null)
					{
						num2 = 1;
						continue;
					}
					num2 = 4;
					continue;
				}
				IL_0031:
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 5;
					continue;
				}
				goto IL_0031;
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䴹主圽㐿❁㙃", num));
			IL_0059:
			if (true)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("渹夻䘽㐿扁❃❅♇⑉⍋㩍灏けㅓ癕㵗㝙ⱛ⩝ᥟ", num));
			IL_00D7:
			throw new ArgumentNullException(RecordTableEnumerator.b("丹夻䘽㐿", num));
			IL_00E6:
			IFont fontByIndex = this.GetFontByIndex(A_1);
			A_0.WriteText(fontByIndex, A_2);
		}

		// Token: 0x060041AF RID: 16815 RVA: 0x0024E81C File Offset: 0x0024D81C
		private void ᜀ(RtfTextWriter A_0, int A_1, string A_2, string A_3)
		{
			int num = 19;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0059;
				case 2:
					if (A_2 == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 3;
					continue;
				case 3:
					if (A_2.Length == 0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00E3;
				case 4:
					goto IL_00D7;
				case 5:
					goto IL_003C;
				}
				IL_0031:
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				goto IL_0031;
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㹈㥊\u244c㭎㑐⅒", num));
			IL_0059:
			if (true)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("㩈㽊㽌᭎㑐⭒⅔睖瑘筚⹜⭞፠\u0a62\u0b64f䥨ࡪ౬ŮὰᱲŴ坶᭸Ṻ嵼\u1a7e\uec80\uf382\uf184ﺆ", num));
			IL_00D7:
			throw new ArgumentNullException(RecordTableEnumerator.b("㩈㽊㽌᭎㑐⭒⅔", num));
			IL_00E3:
			IFont fontByIndex = this.GetFontByIndex(A_1);
			A_0.ᜀ(fontByIndex, A_2, this.ImageRTF, A_3);
		}

		// Token: 0x060041B0 RID: 16816 RVA: 0x0024E924 File Offset: 0x0024D924
		internal void ᜁ(string A_0, IFont A_1)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			string text = this.ᜁ.ᜏ();
			int length = text.Length;
			spr\u223A spr_u223A = this.ᜁ;
			spr_u223A.ᜁ(spr_u223A.ᜏ() + A_0);
			this.SetFont(length, this.ᜁ.ᜏ().Length - 1, A_1);
		}

		// Token: 0x060041B1 RID: 16817 RVA: 0x0024E9A4 File Offset: 0x0024D9A4
		// Note: this type is marked as 'beforefieldinit'.
		static RichTextString()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			RichTextString.ᜄ = new char[] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' };
		}

		// Token: 0x04001D1D RID: 7453
		private const char ᜀ = 'X';

		// Token: 0x04001D1E RID: 7454
		internal spr\u223A ᜁ;

		// Token: 0x04001D1F RID: 7455
		private float \u2593\u0094\u00B0ª;

		// Token: 0x04001D20 RID: 7456
		private int[] \u25D9\u008A\u00A9\u0098;

		// Token: 0x04001D21 RID: 7457
		internal XlsWorkbook ᜂ;

		// Token: 0x04001D22 RID: 7458
		private bool ᜃ;

		// Token: 0x04001D23 RID: 7459
		private static readonly char[] ᜄ;

		// Token: 0x04001D24 RID: 7460
		private object ᜅ;

		// Token: 0x04001D25 RID: 7461
		private int ᜆ;

		// Token: 0x04001D26 RID: 7462
		private string ᜇ;
	}
}
