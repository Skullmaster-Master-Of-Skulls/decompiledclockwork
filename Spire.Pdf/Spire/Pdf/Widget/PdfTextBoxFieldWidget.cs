using System;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;
using Spire.Pdf.Graphics;
using Spire.Pdf.Native;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents the text box field of an existing PDF document`s form.
	/// </summary>
	// Token: 0x02000087 RID: 135
	public class PdfTextBoxFieldWidget : PdfStyledFieldWidget, IPdfTextBoxField
	{
		/// <summary>
		/// Get or Set the back color of the field
		/// </summary>
		/// <value>A  object specifying the background color of field. </value>
		// Token: 0x1700013C RID: 316
		// (get) Token: 0x06000454 RID: 1108 RVA: 0x000894FC File Offset: 0x000884FC
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00089540 File Offset: 0x00088540
		public PdfRGBColor BackColor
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
				return base.\u1716();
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
				this.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets or Set the fore color of the field.
		/// </summary>
		/// <value>A  object specifying the background color of field.</value>
		// Token: 0x1700013D RID: 317
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x00089584 File Offset: 0x00088584
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x00089688 File Offset: 0x00088688
		public PdfRGBColor ForeColor
		{
			get
			{
				int num = 1;
				spr\u1C3E spr_u1C3E;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
				{
					IL_0076:
					sprᡧ sprᡧ = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("㭾삀", num))) as sprᡧ;
					this.ᜂ = base.ᜄ(sprᡧ.ᜋ());
					num2 = 4;
					break;
				}
				default:
					if (false)
					{
					}
					goto IL_004B;
				}
				for (;;)
				{
					IL_0031:
					switch (num2)
					{
					case 0:
						goto IL_00EE;
					case 1:
						if (spr_u1C3E != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_00F0;
					case 2:
						num2 = 3;
						continue;
					case 3:
						if (true)
						{
						}
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("㭾삀", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_00F0;
					case 4:
						goto IL_00B8;
					}
					goto IL_004B;
				}
				IL_00B8:
				goto IL_00F0;
				IL_00EE:
				goto IL_0076;
				IL_00F0:
				return this.ᜂ;
				IL_004B:
				spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
				num2 = 1;
				goto IL_0031;
			}
			set
			{
				int num = 16;
				switch (0)
				{
				default:
					for (;;)
					{
						spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
						float num2 = 0f;
						string text = null;
						int num3 = 14;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									continue;
								default:
								{
									if (false)
									{
									}
									spr\u1736 spr_u;
									if (spr\u1736.ᜀ(spr_u, null))
									{
										num3 = 6;
										continue;
									}
									goto IL_00A5;
								}
								}
								break;
							case 1:
								goto IL_00A5;
							case 2:
								num3 = 10;
								continue;
							case 3:
							{
								spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(base.FormWidget.Resources.ᜈ(PdfNamedAction.b("좍ﾏﲑ\ue093", num))) as spr\u1C3E;
								sprᡧ sprᡧ = spr_u1C3E.ᜈ(PdfNamedAction.b("쪍톏", num)) as sprᡧ;
								text = base.ᜀ(sprᡧ.ᜋ(), out num2);
								spr\u1736 spr_u = spr_u1C3E2.ᜈ(text) as spr\u1736;
								num3 = 0;
								continue;
							}
							case 4:
								if (base.Dictionary.ᜆ(PdfNamedAction.b("쪍톏", num)))
								{
									num3 = 11;
									continue;
								}
								goto IL_00A5;
							case 5:
							{
								sprⅈ sprⅈ = new sprⅈ();
								sprⅈ.ᜀ(text);
								sprⅈ.ᜀ(num2);
								sprⅈ.ᜀ(value);
								spr_u1C3E.ᜀ(PdfNamedAction.b("쪍톏", num), new sprᡧ(sprⅈ.ToString()));
								num3 = 9;
								continue;
							}
							case 6:
							{
								spr\u1736 spr_u;
								spr_u.ᜅ();
								num3 = 15;
								continue;
							}
							case 7:
								if (spr_u1C3E != null)
								{
									num3 = 13;
									continue;
								}
								goto IL_00A5;
							case 8:
								goto IL_031B;
							case 9:
								goto IL_01F9;
							case 10:
								if (spr_u1C3E.ᜆ(PdfNamedAction.b("쪍톏", num)))
								{
									num3 = 3;
									continue;
								}
								goto IL_031D;
							case 11:
							{
								spr\u1C3E spr_u1C3E3 = base.CrossTable.ᜄ(base.FormWidget.Resources.ᜈ(PdfNamedAction.b("좍ﾏﲑ\ue093", num))) as spr\u1C3E;
								sprᡧ sprᡧ2 = base.Dictionary.ᜈ(PdfNamedAction.b("쪍톏", num)) as sprᡧ;
								text = base.ᜀ(sprᡧ2.ᜋ(), out num2);
								spr\u1736 spr_u2 = spr_u1C3E3.ᜈ(text) as spr\u1736;
								spr_u2.ᜅ();
								num3 = 1;
								continue;
							}
							case 12:
							{
								if (text != null)
								{
									num3 = 5;
									continue;
								}
								sprⅈ sprⅈ2 = new sprⅈ();
								sprⅈ2.ᜀ(base.Font.Name);
								sprⅈ2.ᜀ(base.Font.Size);
								sprⅈ2.ᜀ(value);
								spr_u1C3E.ᜀ(PdfNamedAction.b("쪍톏", num), new sprᡧ(sprⅈ2.ToString()));
								num3 = 8;
								continue;
							}
							case 13:
								num3 = 4;
								continue;
							case 14:
								if (spr_u1C3E != null)
								{
									num3 = 2;
									continue;
								}
								goto IL_031D;
							case 15:
								goto IL_00A5;
							}
							break;
							IL_00A5:
							num3 = 12;
							continue;
							IL_031D:
							if (true)
							{
							}
							num3 = 7;
						}
					}
					IL_01F9:
					IL_031B:
					this.Form.SetAppearanceDictionary = true;
					return;
				}
			}
		}

		/// <summary>
		/// Get or Set the text alignment in a text box.
		/// </summary>
		/// <value>A  enumeration member specifying the text alignment in a text box.</value>
		// Token: 0x1700013E RID: 318
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x00089A04 File Offset: 0x00088A04
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x00089ADC File Offset: 0x00088ADC
		public PdfTextAlignment TextAlignment
		{
			get
			{
				int num = 3;
				PdfTextAlignment pdfTextAlignment;
				for (;;)
				{
					IL_0043:
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					pdfTextAlignment = PdfTextAlignment.Left;
					for (;;)
					{
						IL_0058:
						int num2 = 1;
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0058;
							default:
								if (false)
								{
								}
								switch (num2)
								{
								case 0:
								{
									if (true)
									{
									}
									spr\u22BC spr_u22BC = spr_u1C3E.ᜈ(PdfNamedAction.b("킀", num)) as spr\u22BC;
									pdfTextAlignment = (PdfTextAlignment)Enum.ToObject(typeof(PdfTextAlignment), spr_u22BC.ᜀ());
									num2 = 2;
									continue;
								}
								case 1:
									if (spr_u1C3E.ᜆ(PdfNamedAction.b("킀", num)))
									{
										num2 = 0;
										continue;
									}
									return pdfTextAlignment;
								case 2:
									return pdfTextAlignment;
								}
								goto IL_0043;
							}
						}
					}
				}
				return pdfTextAlignment;
			}
			set
			{
				int num = 4;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
				spr_u1C3E.ᜁ(PdfNamedAction.b("펁", num), new spr\u22BC((int)value));
				this.Form.SetAppearanceDictionary = true;
			}
		}

		/// <summary>
		/// Get or Set the HighLightMode of the Field.
		/// </summary>
		/// <value>A  enumeration member specifying the highlight mode in a text box.</value>
		// Token: 0x1700013F RID: 319
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x00089B5C File Offset: 0x00088B5C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00089C2C File Offset: 0x00088C2C
		public PdfHighlightMode HighlightMode
		{
			get
			{
				int num = 15;
				PdfHighlightMode pdfHighlightMode;
				for (;;)
				{
					IL_004B:
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					pdfHighlightMode = PdfHighlightMode.NoHighlighting;
					for (;;)
					{
						IL_0060:
						int num2 = 1;
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0060;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								switch (num2)
								{
								case 0:
									return pdfHighlightMode;
								case 1:
									if (spr_u1C3E.ᜆ(PdfNamedAction.b("얌", num)))
									{
										num2 = 2;
										continue;
									}
									return pdfHighlightMode;
								case 2:
								{
									spr\u2017 spr_u = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("얌", num))) as spr\u2017;
									pdfHighlightMode = this.ᜀ(spr_u);
									num2 = 0;
									continue;
								}
								}
								goto IL_004B;
							}
						}
					}
				}
				return pdfHighlightMode;
			}
			set
			{
				int num = 9;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
				spr_u1C3E.ᜀ(PdfNamedAction.b("쾆", num), new spr\u2017(this.ᜀ(value)));
			}
		}

		/// <summary>
		/// Gets or Set value of the text box field.
		/// </summary>
		/// <value>A string value representing the value of the item. </value>
		// Token: 0x17000140 RID: 320
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00089CA4 File Offset: 0x00088CA4
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00089D64 File Offset: 0x00088D64
		public string Text
		{
			get
			{
				int num = 14;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_008C:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_0045;
				}
				sprᡧ sprᡧ;
				string text;
				for (;;)
				{
					IL_0027:
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (sprᡧ != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_0086;
					case 1:
						return text;
					case 2:
						return text;
					case 3:
						text = sprᡧ.ᜋ();
						num2 = 1;
						continue;
					}
					goto IL_0045;
				}
				IL_0086:
				text = string.Empty;
				goto IL_008C;
				IL_0045:
				text = string.Empty;
				sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, base.CrossTable, PdfNamedAction.b("\uda8b", num), true) as sprᡧ;
				num2 = 0;
				goto IL_0027;
			}
			set
			{
				int num = 14;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
				{
					if (false)
					{
					}
					for (;;)
					{
						bool flag = (FieldFlags.ReadOnly & this.Flags) != FieldFlags.Default;
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_0102;
							case 1:
								num2 = 3;
								continue;
							case 2:
								if (!flag)
								{
									num2 = 1;
									continue;
								}
								goto IL_010E;
							case 3:
								if (true)
								{
								}
								if (value == null)
								{
									num2 = 0;
									continue;
								}
								goto IL_0064;
							}
							break;
						}
					}
					IL_0064:
					base.Dictionary.ᜁ(PdfNamedAction.b("\uda8b", num), new sprᡧ(value));
					spr\u1C3E spr_u1C3E = base.ᜁ(base.Dictionary, base.CrossTable);
					base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("솋얍", num)));
					base.Changed = true;
					this.Form.SetAppearanceDictionary = true;
					return;
					IL_0102:
					break;
					IL_010E:
					base.Changed = false;
					return;
				}
				}
				throw new ArgumentNullException(PdfNamedAction.b("\uf88b\ueb8d\ue88f\ue691", num));
			}
		}

		/// <summary>
		/// Gets or set the default value of the field.
		/// </summary>
		/// <value>A string value representing the default value of the item. </value>
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00089E88 File Offset: 0x00088E88
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x00089F34 File Offset: 0x00088F34
		public string DefaultValue
		{
			get
			{
				int num = 8;
				string text;
				for (;;)
				{
					IL_004B:
					text = null;
					sprᡧ sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, base.CrossTable, PdfNamedAction.b("슅\ude87", num), true) as sprᡧ;
					for (;;)
					{
						IL_0073:
						int num2 = 2;
						for (;;)
						{
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0073;
							default:
								if (false)
								{
								}
								switch (num2)
								{
								case 0:
									return text;
								case 1:
									text = sprᡧ.ᜋ();
									num2 = 0;
									continue;
								case 2:
									if (sprᡧ != null)
									{
										num2 = 1;
										continue;
									}
									return text;
								}
								goto IL_004B;
							}
						}
					}
				}
				return text;
			}
			set
			{
				int num = 0;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (value != null)
					{
						base.Dictionary.ᜂ(PdfNamedAction.b("㩽홿", num), value);
						base.Changed = true;
						return;
					}
					break;
				}
				throw new ArgumentNullException(PdfNamedAction.b("㩽\ue57f\ue481\ue583\uf385\ue487ﺉ\uda8b\uef8dﲏ\ue791\uf193", num));
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether to check spelling.
		/// </summary>
		/// <value>True if the field content should be checked for spelling erorrs, false otherwise. Default is true.</value>
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00089FB4 File Offset: 0x00088FB4
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x0008A000 File Offset: 0x00089000
		public bool SpellCheck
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
				return (FieldFlags.DoNotSpellCheck & this.Flags) == FieldFlags.Default;
			}
			set
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (!value)
					{
						this.Flags |= FieldFlags.DoNotSpellCheck;
						return;
					}
					break;
				}
				this.Flags &= ~FieldFlags.DoNotSpellCheck;
			}
		}

		/// <summary>
		/// Meaningful only if the MaxLength property is set and the Multiline, Password properties are false.
		/// If set, the field is automatically divided into as many equally spaced positions, or combs, 
		/// as the value of MaxLength, and the text is laid out into those combs.
		/// </summary>
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x0008A068 File Offset: 0x00089068
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x0008A0B8 File Offset: 0x000890B8
		public bool InsertSpaces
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
				return (FieldFlags.Comb & this.Flags) != FieldFlags.Default;
			}
			set
			{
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
					if (!value)
					{
						this.Flags &= ~FieldFlags.Comb;
						return;
					}
					break;
				}
				this.Flags |= FieldFlags.Comb;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is multiline.
		/// </summary>       
		/// <value>True if the field is multiline, false otherwise. Default is false.</value>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x0008A120 File Offset: 0x00089120
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x0008A170 File Offset: 0x00089170
		public bool Multiline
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
				return (FieldFlags.Multiline & this.Flags) != FieldFlags.Default;
			}
			set
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (!value)
					{
						this.Flags &= ~FieldFlags.Multiline;
						return;
					}
					break;
				}
				this.Flags |= FieldFlags.Multiline;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is password field.
		/// </summary>
		/// <value>True if the field is a password field, false otherwise. Default is false.</value>
		// Token: 0x17000145 RID: 325
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x0008A1D8 File Offset: 0x000891D8
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x0008A228 File Offset: 0x00089228
		public bool Password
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
				return (FieldFlags.Password & this.Flags) != FieldFlags.Default;
			}
			set
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (!value)
					{
						this.Flags &= ~FieldFlags.Password;
						return;
					}
					break;
				}
				this.Flags |= FieldFlags.Password;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is scrollable.
		/// </summary>
		/// <value>True if the field content can be scrolled, false otherwise. Default is true.</value>
		// Token: 0x17000146 RID: 326
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x0008A290 File Offset: 0x00089290
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x0008A2DC File Offset: 0x000892DC
		public bool Scrollable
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
				return (FieldFlags.DoNotScroll & this.Flags) == FieldFlags.Default;
			}
			set
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (!value)
					{
						this.Flags |= FieldFlags.DoNotScroll;
						return;
					}
					break;
				}
				if (true)
				{
				}
				this.Flags &= ~FieldFlags.DoNotScroll;
			}
		}

		/// <summary>
		/// Gets or sets the maximum length of the field, in characters.
		/// </summary>
		/// <value>A positive integer value specifying the maximum number of characters that can be entered in the text edit field.</value>
		// Token: 0x17000147 RID: 327
		// (get) Token: 0x0600046A RID: 1130 RVA: 0x0008A344 File Offset: 0x00089344
		// (set) Token: 0x0600046B RID: 1131 RVA: 0x0008A3F0 File Offset: 0x000893F0
		public int MaxLength
		{
			get
			{
				int num = 9;
				int num2;
				for (;;)
				{
					IL_004B:
					num2 = 0;
					spr\u22BC spr_u22BC = PdfFieldWidget.ᜀ(base.Dictionary, base.CrossTable, PdfNamedAction.b("쪆\ue888\uf38a소\uea8eﾐ", num), true) as spr\u22BC;
					for (;;)
					{
						IL_0073:
						int num3 = 1;
						for (;;)
						{
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0073;
							default:
								if (false)
								{
								}
								switch (num3)
								{
								case 0:
									return num2;
								case 1:
									if (spr_u22BC != null)
									{
										num3 = 2;
										continue;
									}
									return num2;
								case 2:
									num2 = spr_u22BC.ᜀ();
									num3 = 0;
									continue;
								}
								goto IL_004B;
							}
						}
					}
				}
				return num2;
			}
			set
			{
				int num = 8;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				base.Dictionary.ᜀ(PdfNamedAction.b("쮅\ue987\uf289삋\ueb8dﺏ", num), value);
				base.Changed = true;
			}
		}

		/// <summary>
		/// Gets the collection of text box field items. 
		/// </summary>
		// Token: 0x17000148 RID: 328
		// (get) Token: 0x0600046C RID: 1132 RVA: 0x0008A458 File Offset: 0x00089458
		public PdfTextBoxWidgetItemCollection WidgetItems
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

		// Token: 0x0600046D RID: 1133 RVA: 0x0008A49C File Offset: 0x0008949C
		internal PdfTextBoxFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
			spr\u2077 spr_u = base.Kids;
			this.ᜁ = new PdfTextBoxWidgetItemCollection();
			if (spr_u != null)
			{
				for (int i = 0; i < spr_u.ᜈ(); i++)
				{
					spr\u1C3E spr_u1C3E = A_1.ᜄ(spr_u.ᜂ(i)) as spr\u1C3E;
					PdfTexBoxWidgetItem pdfTexBoxWidgetItem = new PdfTexBoxWidgetItem(this, i, spr_u1C3E);
					this.ᜁ.ᜀ(pdfTexBoxWidgetItem);
				}
			}
		}

		// Token: 0x0600046E RID: 1134 RVA: 0x0008A514 File Offset: 0x00089514
		private new void ᜀ(PdfRGBColor A_0)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0177:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					goto IL_0058;
				}
				spr\u1C3E spr_u1C3E2;
				for (;;)
				{
					IL_0035:
					switch (num2)
					{
					case 0:
					{
						spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(spr_u1C3E2.ᜈ(PdfNamedAction.b("㉾쪀", num))) as spr\u1C3E;
						spr\u2077 spr_u = A_0.ᜁ();
						spr_u1C3E.ᜀ(PdfNamedAction.b("㵾욀", num), spr_u);
						num2 = 6;
						continue;
					}
					case 1:
						return;
					case 2:
						num2 = 3;
						continue;
					case 3:
					{
						if (spr_u1C3E2.ᜆ(PdfNamedAction.b("㉾쪀", num)))
						{
							num2 = 0;
							continue;
						}
						spr\u1C3E spr_u1C3E3 = new spr\u1C3E();
						spr\u2077 spr_u2 = A_0.ᜁ();
						spr_u1C3E3.ᜀ(PdfNamedAction.b("㵾욀", num), spr_u2);
						spr_u1C3E2.ᜀ(PdfNamedAction.b("㉾쪀", num), spr_u1C3E3);
						num2 = 5;
						continue;
					}
					case 4:
						if (spr_u1C3E2 != null)
						{
							num2 = 2;
							continue;
						}
						return;
					case 5:
						goto IL_00D8;
					case 6:
						goto IL_012B;
					}
					goto IL_0058;
				}
				IL_00D8:
				IL_012B:
				if (true)
				{
				}
				this.Form.SetAppearanceDictionary = true;
				goto IL_0177;
				IL_0058:
				spr_u1C3E2 = base.ᜁ(base.Dictionary, base.CrossTable);
				num2 = 4;
				goto IL_0035;
			}
			}
		}

		// Token: 0x0600046F RID: 1135 RVA: 0x0008A6A8 File Offset: 0x000896A8
		private new string ᜀ(PdfHighlightMode A_0)
		{
			int num = 5;
			for (;;)
			{
				switch (A_0)
				{
				case PdfHighlightMode.NoHighlighting:
					goto IL_0060;
				case PdfHighlightMode.Invert:
					goto IL_006F;
				case PdfHighlightMode.Outline:
					goto IL_0051;
				case PdfHighlightMode.Push:
					goto IL_007E;
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0037;
					}
					break;
				}
			}
			IL_0037:
			if (true)
			{
			}
			if (false)
			{
			}
			goto IL_006F;
			IL_0051:
			return PdfNamedAction.b("첂", num);
			IL_0060:
			return PdfNamedAction.b("춂", num);
			IL_006F:
			return PdfNamedAction.b("쪂", num);
			IL_007E:
			return PdfNamedAction.b("펂", num);
		}

		// Token: 0x06000470 RID: 1136 RVA: 0x0008A744 File Offset: 0x00089744
		private new PdfHighlightMode ᜀ(spr\u2017 A_0)
		{
			int num = 2;
			int num2 = 2;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 1:
					if (!(text == PdfNamedAction.b("칿", num)))
					{
						num2 = 4;
						continue;
					}
					return PdfHighlightMode.NoHighlighting;
				case 3:
					if (!(text == PdfNamedAction.b("쥿", num)))
					{
						num2 = 7;
						continue;
					}
					return PdfHighlightMode.Invert;
				case 4:
					num2 = 9;
					continue;
				case 5:
					goto IL_0066;
				case 6:
					num2 = 10;
					continue;
				case 7:
					if (true)
					{
					}
					num2 = 5;
					continue;
				case 8:
					num2 = 1;
					continue;
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (!(text == PdfNamedAction.b("콿", num)))
						{
							num2 = 0;
							continue;
						}
						return PdfHighlightMode.Outline;
					}
					break;
				case 10:
					if (!(text == PdfNamedAction.b("큿", num)))
					{
						num2 = 8;
						continue;
					}
					return PdfHighlightMode.Push;
				}
				if ((text = A_0.ᜅ()) == null)
				{
					return PdfHighlightMode.Invert;
				}
				num2 = 6;
			}
			return PdfHighlightMode.Push;
			IL_0066:
			return PdfHighlightMode.Invert;
		}

		// Token: 0x06000471 RID: 1137 RVA: 0x0008A8B0 File Offset: 0x000898B0
		internal override void BeginSave()
		{
			switch (0)
			{
			default:
			{
				for (;;)
				{
					base.BeginSave();
					spr\u2077 spr_u = base.Kids;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0059;
						case 1:
							if (spr_u != null)
							{
								num = 4;
								continue;
							}
							goto IL_00FB;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
							{
								if (false)
								{
								}
								int num2;
								if (num2 < spr_u.ᜈ())
								{
									spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(spr_u.ᜂ(num2)) as spr\u1C3E;
									this.ᜀ(spr_u1C3E, this.WidgetItems[num2]);
									num2++;
									num = 5;
									continue;
								}
								break;
							}
							}
							num = 3;
							continue;
						case 3:
							return;
						case 4:
						{
							if (true)
							{
							}
							int num2 = 0;
							num = 0;
							continue;
						}
						case 5:
							goto IL_0059;
						}
						break;
						IL_0059:
						num = 2;
					}
				}
				return;
				IL_00FB:
				spr\u1C3E spr_u1C3E2 = base.ᜁ(base.Dictionary, base.CrossTable);
				this.ᜀ(spr_u1C3E2, null);
				return;
			}
			}
		}

		// Token: 0x06000472 RID: 1138 RVA: 0x0008A9D4 File Offset: 0x000899D4
		private new void ᜀ(spr\u1C3E A_0, PdfFieldWidgetItem A_1)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				spr\u1C3E spr_u1C3E;
				for (;;)
				{
					int num2;
					bool needAppearances;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_01FA:
						num2 = 0;
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						needAppearances = this.Form.NeedAppearances;
						num2 = 7;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 9;
							continue;
						case 1:
							if (A_0 != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_00FB;
						case 2:
							num2 = 5;
							continue;
						case 3:
							num2 = 1;
							continue;
						case 4:
							spr_u1C3E = base.CrossTable.ᜄ(A_0.ᜈ(PdfNamedAction.b("입\ud887", num))) as spr\u1C3E;
							spr_u1C3E = new spr\u1C3E();
							num2 = 8;
							continue;
						case 5:
							if (!needAppearances)
							{
								num2 = 4;
								continue;
							}
							goto IL_00FB;
						case 6:
							goto IL_0113;
						case 7:
							if (this.Form.SetAppearanceDictionary)
							{
								num2 = 3;
								continue;
							}
							return;
						case 8:
							if (A_1 != null)
							{
								goto IL_01FA;
							}
							num2 = 10;
							continue;
						case 9:
							goto IL_00C6;
						case 10:
							goto IL_00AF;
						}
						break;
						IL_00FB:
						this.Form.NeedAppearances = true;
						num2 = 6;
					}
				}
				IL_00AF:
				RectangleF rectangleF = base.Bounds;
				goto IL_0138;
				IL_00C6:
				rectangleF = A_1.Bounds;
				goto IL_0138;
				IL_0113:
				return;
				IL_0138:
				RectangleF rectangleF2 = rectangleF;
				PdfTemplate pdfTemplate = new PdfTemplate(rectangleF2.Size, false);
				pdfTemplate.Graphics.StreamWriter.ᜆ(PdfNamedAction.b("튅\uf087", num));
				pdfTemplate.Graphics.ᜆ();
				this.ᜀ(pdfTemplate.Graphics, A_1);
				pdfTemplate.Graphics.StreamWriter.ᜆ();
				spr_u1C3E.ᜁ(PdfNamedAction.b("종", num), new spr\u1736(pdfTemplate));
				A_0.ᜁ(PdfNamedAction.b("입\ud887", num), spr_u1C3E);
				return;
			}
			}
		}

		// Token: 0x06000473 RID: 1139 RVA: 0x0008ABEC File Offset: 0x00089BEC
		internal override void Draw()
		{
			int num = 11;
			switch (0)
			{
			default:
				for (;;)
				{
					if (true)
					{
					}
					base.Draw();
					spr\u2077 spr_u = base.Kids;
					int num2 = 9;
					for (;;)
					{
						int num3;
						spr\u2077 spr_u2;
						int num4;
						int num5;
						PdfPageBase pdfPageBase;
						switch (num2)
						{
						case 0:
							goto IL_01A1;
						case 1:
						{
							PdfFieldWidgetItem pdfFieldWidgetItem;
							this.ᜀ(pdfFieldWidgetItem.Page.Canvas, pdfFieldWidgetItem);
							num2 = 0;
							continue;
						}
						case 2:
						{
							PdfFieldWidgetItem pdfFieldWidgetItem;
							this.ᜀ(this.Page.Canvas, pdfFieldWidgetItem);
							num2 = 20;
							continue;
						}
						case 3:
							goto IL_0215;
						case 4:
						{
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 24;
								continue;
							}
							PdfFieldWidgetItem pdfFieldWidgetItem = this.WidgetItems[num3];
							num2 = 14;
							continue;
						}
						case 5:
						{
							spr\u1C3E spr_u1C3E = (spr_u2.ᜂ(num4) as spr\u1736).ᜅ() as spr\u1C3E;
							num2 = 23;
							continue;
						}
						case 6:
							goto IL_0215;
						case 7:
							goto IL_01ED;
						case 8:
							if (num4 >= num5 - 1)
							{
								num2 = 11;
								continue;
							}
							num2 = 22;
							continue;
						case 9:
							if (spr_u != null)
							{
								num2 = 21;
								continue;
							}
							goto IL_0439;
						case 10:
							goto IL_00C0;
						case 11:
						{
							PdfFieldWidgetItem pdfFieldWidgetItem;
							this.ᜀ(pdfPageBase.Canvas, pdfFieldWidgetItem);
							num2 = 16;
							continue;
						}
						case 12:
						{
							spr\u1C3E spr_u1C3E;
							if ((spr_u1C3E.ᜈ(PdfNamedAction.b("\udd88", num)) as sprᡧ).ᜋ() == this.Name)
							{
								num2 = 13;
								continue;
							}
							goto IL_00C0;
						}
						case 13:
							spr_u2.ᜁ(num4);
							num2 = 10;
							continue;
						case 14:
							if (this.Page is PdfPageWidget)
							{
								num2 = 1;
								continue;
							}
							num2 = 17;
							continue;
						case 15:
							num2 = 19;
							continue;
						case 16:
							goto IL_01A1;
						case 17:
							if (spr\u1A7C.ᜁ((((spr_u.ᜂ(num3) as spr\u1736).ᜅ() as spr\u1C3E).ᜈ(PdfNamedAction.b("\ud988", num)) as spr\u1736).ᜁ(), null))
							{
								num2 = 2;
								continue;
							}
							goto IL_02ED;
						case 18:
						{
							spr\u1C3E spr_u1C3E = (spr_u1C3E.ᜈ(PdfNamedAction.b("\ud988\uea8aﾌ\uea8eﾐ\ue792", num)) as spr\u1736).ᜅ() as spr\u1C3E;
							num2 = 12;
							continue;
						}
						case 19:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜈ(PdfNamedAction.b("\ud988\uea8aﾌ\uea8eﾐ\ue792", num)) is spr\u1736)
							{
								num2 = 18;
								continue;
							}
							goto IL_00C0;
						}
						case 20:
							goto IL_01A1;
						case 21:
							num3 = 0;
							num2 = 3;
							continue;
						case 22:
							if (spr_u2.ᜂ(num4) is spr\u1736)
							{
								num2 = 5;
								continue;
							}
							goto IL_00C0;
						case 23:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("\ud988\uea8aﾌ\uea8eﾐ\ue792", num)))
							{
								num2 = 15;
								continue;
							}
							goto IL_00C0;
						}
						case 24:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02ED;
							default:
								goto IL_02E6;
							}
							break;
						case 25:
							goto IL_01ED;
						}
						break;
						IL_00C0:
						num4++;
						num2 = 7;
						continue;
						IL_01A1:
						num3++;
						num2 = 6;
						continue;
						IL_01ED:
						num2 = 8;
						continue;
						IL_0215:
						num2 = 4;
						continue;
						IL_02ED:
						pdfPageBase = this.Form.ᜌ[(((spr_u.ᜂ(num3) as spr\u1736).ᜅ() as spr\u1C3E).ᜈ(PdfNamedAction.b("\ud988", num)) as spr\u1736).ᜅ() as spr\u1C3E];
						spr_u2 = pdfPageBase.Dictionary.ᜈ(PdfNamedAction.b("좈\ue58a\ue38c\ue08e\ue590\ue092", num)) as spr\u2077;
						num5 = spr_u2.ᜈ();
						num4 = 0;
						num2 = 25;
					}
				}
				IL_02E6:
				if (false)
				{
				}
				return;
				IL_0439:
				this.ᜀ(this.Page.Canvas, null);
				return;
			}
		}

		// Token: 0x06000474 RID: 1140 RVA: 0x0008B044 File Offset: 0x0008A044
		private new void ᜀ(PdfCanvas A_0, PdfFieldWidgetItem A_1)
		{
			int num = 10;
			switch (0)
			{
			default:
				for (;;)
				{
					PdfStyledFieldWidget.GraphicsProperties graphicsProperties;
					base.GetGraphicsProperties(out graphicsProperties, A_1);
					int num2 = 9;
					for (;;)
					{
						string text;
						switch (num2)
						{
						case 0:
							goto IL_01A6;
						case 1:
							if (base.Font.Height < graphicsProperties.Rect.Height)
							{
								num2 = 13;
								continue;
							}
							goto IL_012F;
						case 2:
							if (this.Password)
							{
								num2 = 23;
								continue;
							}
							goto IL_0361;
						case 3:
							goto IL_012F;
						case 4:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("쎇\ue389\ue88bﶍ", num)))
							{
								num2 = 8;
								continue;
							}
							return;
						case 5:
							graphicsProperties.Rect.Location = new PointF(0f, 0f);
							num2 = 0;
							continue;
						case 6:
							goto IL_02EE;
						case 7:
							if (!this.Multiline)
							{
								num2 = 14;
								continue;
							}
							goto IL_012F;
						case 8:
							goto IL_01F3;
						case 9:
							if (!base.Flatten)
							{
								num2 = 5;
								continue;
							}
							goto IL_01A6;
						case 10:
						{
							int num3;
							if (num3 < this.Text.Length)
							{
								text += PdfNamedAction.b("ꊇ", num);
								num3++;
								num2 = 6;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03B5;
							default:
								if (false)
								{
								}
								num2 = 22;
								continue;
							}
							break;
						}
						case 11:
							goto IL_03B5;
						case 12:
							if (!base.Dictionary.ᜆ(PdfNamedAction.b("\uda87\uef89\uef8b揄", num)))
							{
								num2 = 20;
								continue;
							}
							goto IL_01F3;
						case 13:
							graphicsProperties.StringFormat.LineLimit = true;
							num2 = 3;
							continue;
						case 14:
							num2 = 19;
							continue;
						case 15:
							graphicsProperties.StringFormat.WordWrap = PdfWordWrapType.Character;
							num2 = 1;
							continue;
						case 16:
							goto IL_00F1;
						case 17:
							graphicsProperties.StringFormat.LineAlignment = PdfVerticalAlignment.Middle;
							graphicsProperties.StringFormat.WordWrap = PdfWordWrapType.None;
							num2 = 16;
							continue;
						case 18:
							return;
						case 19:
							if (base.Flatten)
							{
								num2 = 15;
								continue;
							}
							goto IL_012F;
						case 20:
							if (true)
							{
							}
							num2 = 4;
							continue;
						case 21:
							goto IL_02EE;
						case 22:
							goto IL_0361;
						case 23:
						{
							text = string.Empty;
							int num3 = 0;
							num2 = 21;
							continue;
						}
						}
						break;
						IL_00F1:
						num2 = 7;
						continue;
						IL_03B5:
						if (!this.Multiline)
						{
							num2 = 17;
							continue;
						}
						goto IL_00F1;
						IL_012F:
						sprἥ sprἥ = new sprἥ(graphicsProperties.Rect, graphicsProperties.BackBrush, graphicsProperties.ForeBrush, graphicsProperties.Pen, graphicsProperties.Style, graphicsProperties.BorderWidth, graphicsProperties.ShadowBrush, graphicsProperties.RotationAngle);
						num2 = 12;
						continue;
						IL_01A6:
						text = this.Text;
						num2 = 2;
						continue;
						IL_01F3:
						spr\u19CF.ᜀ(A_0, sprἥ, text, graphicsProperties.Font, graphicsProperties.StringFormat, this.Multiline, this.Scrollable);
						num2 = 18;
						continue;
						IL_02EE:
						num2 = 10;
						continue;
						IL_0361:
						PdfBrush backBrush = graphicsProperties.BackBrush;
						ushort[] array = new ushort[text.Length];
						spr\u222E.GetStringTypeExW(2048U, StringInfoType.CT_TYPE2, text, text.Length, array);
						graphicsProperties.StringFormat.RightToLeft = this.ᜀ(array);
						graphicsProperties.StringFormat.LineLimit = false;
						num2 = 11;
					}
				}
				return;
			}
		}

		// Token: 0x06000475 RID: 1141 RVA: 0x0008B424 File Offset: 0x0008A424
		private new bool ᜀ(ushort[] A_0)
		{
			bool flag;
			for (;;)
			{
				flag = false;
				int num = 0;
				int num2 = A_0.Length;
				int num3 = 4;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return flag;
					case 1:
						if (num >= num2)
						{
							num3 = 0;
							continue;
						}
						num3 = 2;
						continue;
					case 2:
						if (A_0[num] == 2)
						{
							goto IL_0054;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return flag;
						default:
							if (false)
							{
							}
							num3 = 6;
							continue;
						}
						break;
					case 3:
						goto IL_009A;
					case 4:
						goto IL_009A;
					case 5:
						return flag;
					case 6:
						num3 = 7;
						continue;
					case 7:
						if (A_0[num] == 6)
						{
							num3 = 8;
							continue;
						}
						num++;
						if (true)
						{
						}
						num3 = 3;
						continue;
					case 8:
						goto IL_0054;
					}
					break;
					IL_0054:
					flag = true;
					num3 = 5;
					continue;
					IL_009A:
					num3 = 1;
				}
			}
			return flag;
		}

		// Token: 0x06000476 RID: 1142 RVA: 0x0008B518 File Offset: 0x0008A518
		internal override float GetFontHeight(PdfFontFamily family)
		{
			switch (0)
			{
			default:
			{
				float num;
				for (;;)
				{
					num = 12f;
					PdfFont pdfFont = new PdfFont(family, 12f);
					int num2 = 2;
					for (;;)
					{
						float num3;
						switch (num2)
						{
						case 0:
						{
							if (true)
							{
							}
							float width = pdfFont.MeasureString(this.Text).Width;
							num = 12f * (base.Bounds.Size.Width - 4f * base.BorderWidth) / width;
							num2 = 7;
							continue;
						}
						case 1:
							return num;
						case 2:
							if (!this.Multiline)
							{
								num2 = 0;
								continue;
							}
							num = 12.5f;
							num2 = 1;
							continue;
						case 3:
							num3 = 12f;
							goto IL_0131;
						case 4:
							num3 = num;
							goto IL_0131;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								break;
							}
							num2 = 4;
							continue;
						case 6:
							return num;
						case 7:
							if (num <= 12f)
							{
								num2 = 5;
								continue;
							}
							num2 = 3;
							continue;
						}
						break;
						IL_0131:
						num = num3;
						num2 = 6;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x0400051D RID: 1309
		private new const string ᜀ = "*";

		// Token: 0x0400051E RID: 1310
		private new PdfTextBoxWidgetItemCollection ᜁ;

		// Token: 0x0400051F RID: 1311
		private bool \u2609\u008C\u0099\u009E;

		// Token: 0x04000520 RID: 1312
		private float[] \u25D8\u00AC\u008Bª;

		// Token: 0x04000521 RID: 1313
		private float[] \u25D8\u007F\u0081\u00A3;

		// Token: 0x04000522 RID: 1314
		private new PdfRGBColor ᜂ = new PdfRGBColor(0, 0, 0);
	}
}
