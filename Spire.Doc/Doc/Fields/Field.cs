using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;
using Spire.Doc.Rendering;
using Spire.Layouting;

namespace Spire.Doc.Fields
{
	// Token: 0x0200043A RID: 1082
	public class Field : TextRange, IField, spr\u2297
	{
		/// <summary>
		/// Gets/ sets regular text format.
		/// </summary>
		// Token: 0x1700028E RID: 654
		// (get) Token: 0x06003BD8 RID: 15320 RVA: 0x0037460C File Offset: 0x0037360C
		// (set) Token: 0x06003BD9 RID: 15321 RVA: 0x00374650 File Offset: 0x00373650
		public TextFormat TextFormat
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
				return this.m_textFormat;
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
				this.m_textFormat = value;
				this.ᜂ();
			}
		}

		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06003BDA RID: 15322 RVA: 0x00374698 File Offset: 0x00373698
		public override DocumentObjectType DocumentObjectType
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
				return DocumentObjectType.Field;
			}
		}

		/// <summary>
		/// Returns or setsfield pattern.
		/// </summary>
		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06003BDB RID: 15323 RVA: 0x003746D8 File Offset: 0x003736D8
		// (set) Token: 0x06003BDC RID: 15324 RVA: 0x0037471C File Offset: 0x0037371C
		public string Pattern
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
				return this.ᜉ;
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
				this.ᜉ = value;
				this.ᜂ();
			}
		}

		/// <summary>
		/// Gets the field value.
		/// </summary>
		/// <value>The field value.</value>
		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06003BDD RID: 15325 RVA: 0x00374764 File Offset: 0x00373764
		public string Value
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
				return this.m_fieldValue;
			}
		}

		/// <summary>
		/// Returns or setsfield type
		/// </summary>
		/// <value></value>
		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06003BDE RID: 15326 RVA: 0x003747A8 File Offset: 0x003737A8
		// (set) Token: 0x06003BDF RID: 15327 RVA: 0x003747EC File Offset: 0x003737EC
		public FieldType Type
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
				return this.m_fieldType;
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
				this.m_fieldType = value;
				this.ᜂ();
			}
		}

		// Token: 0x17000293 RID: 659
		// (set) Token: 0x06003BE0 RID: 15328 RVA: 0x00374834 File Offset: 0x00373834
		internal string FieldValue
		{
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
				this.m_fieldValue = value;
			}
		}

		// Token: 0x17000294 RID: 660
		// (get) Token: 0x06003BE1 RID: 15329 RVA: 0x00374878 File Offset: 0x00373878
		// (set) Token: 0x06003BE2 RID: 15330 RVA: 0x003748BC File Offset: 0x003738BC
		internal bool IsLocal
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
				return this.ᜏ;
			}
			set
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
				this.ᜏ = value;
				this.ᜂ();
			}
		}

		// Token: 0x17000295 RID: 661
		// (get) Token: 0x06003BE3 RID: 15331 RVA: 0x00374904 File Offset: 0x00373904
		// (set) Token: 0x06003BE4 RID: 15332 RVA: 0x00374948 File Offset: 0x00373948
		internal bool ConvertedToText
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
				return this.m_bConvertedToText;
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
				this.m_bConvertedToText = value;
				this.ᜂ();
			}
		}

		// Token: 0x17000296 RID: 662
		// (get) Token: 0x06003BE5 RID: 15333 RVA: 0x00374990 File Offset: 0x00373990
		// (set) Token: 0x06003BE6 RID: 15334 RVA: 0x003749D4 File Offset: 0x003739D4
		internal string FormattingString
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
				return this.m_formattingString;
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
				this.m_formattingString = value;
				this.ᜂ();
			}
		}

		// Token: 0x17000297 RID: 663
		// (get) Token: 0x06003BE7 RID: 15335 RVA: 0x00374A1C File Offset: 0x00373A1C
		// (set) Token: 0x06003BE8 RID: 15336 RVA: 0x00374A60 File Offset: 0x00373A60
		internal bool IsFieldRange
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
				return this.ᜈ;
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
				this.ᜈ = value;
			}
		}

		// Token: 0x17000298 RID: 664
		// (get) Token: 0x06003BE9 RID: 15337 RVA: 0x00374AA4 File Offset: 0x00373AA4
		// (set) Token: 0x06003BEA RID: 15338 RVA: 0x00374AE8 File Offset: 0x00373AE8
		internal string LocalReference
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
				return this.ᜐ;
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
				this.ᜐ = value;
				this.ᜂ();
			}
		}

		/// <summary>
		/// Gets or sets the field code.
		/// </summary>
		/// <value>The field code.</value>
		// Token: 0x17000299 RID: 665
		// (get) Token: 0x06003BEB RID: 15339 RVA: 0x00374B30 File Offset: 0x00373B30
		// (set) Token: 0x06003BEC RID: 15340 RVA: 0x00374B74 File Offset: 0x00373B74
		public string Code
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
				return this.ᜑ;
			}
			set
			{
				for (;;)
				{
					this.ᜑ = value;
					int num = 4;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0123;
						case 1:
						{
							char c = '«';
							char c2 = '»';
							this.Text = c + (this as MergeField).FieldName + c2;
							num = 0;
							continue;
						}
						case 2:
							num = 9;
							continue;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								if (!base.Document.ᜇ)
								{
									num = 2;
									continue;
								}
								return;
							}
							break;
						case 4:
							if (!base.Document.ᜇ)
							{
								num = 5;
								continue;
							}
							goto IL_012D;
						case 5:
							this.m_fieldType = spr\u1C8B.ᜀ(this.ᜑ);
							this.UpdateFieldCode(this.ᜑ);
							num = 11;
							continue;
						case 6:
							num = 10;
							continue;
						case 7:
							num = 8;
							continue;
						case 8:
							if (this.Type == FieldType.FieldMergeField)
							{
								num = 6;
								continue;
							}
							return;
						case 9:
							if (!base.Document.ᜈ)
							{
								num = 7;
								continue;
							}
							return;
						case 10:
							if (this.Text == string.Empty)
							{
								num = 1;
								continue;
							}
							return;
						case 11:
							goto IL_012D;
						}
						break;
						IL_012D:
						num = 3;
					}
				}
				IL_0123:
				if (true)
				{
				}
			}
		}

		// Token: 0x1700029A RID: 666
		// (get) Token: 0x06003BED RID: 15341 RVA: 0x00374D18 File Offset: 0x00373D18
		// (set) Token: 0x06003BEE RID: 15342 RVA: 0x00374D5C File Offset: 0x00373D5C
		internal int SourceFieldType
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
				return this.\u1712;
			}
			set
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
				this.\u1712 = value;
			}
		}

		// Token: 0x1700029B RID: 667
		// (get) Token: 0x06003BEF RID: 15343 RVA: 0x00374DA0 File Offset: 0x00373DA0
		// (set) Token: 0x06003BF0 RID: 15344 RVA: 0x00374DE4 File Offset: 0x00373DE4
		internal string FieldResult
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
				return this.\u1716;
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
				this.\u1716 = value;
			}
		}

		// Token: 0x1700029C RID: 668
		// (get) Token: 0x06003BF1 RID: 15345 RVA: 0x00374E28 File Offset: 0x00373E28
		internal string NestedFieldCode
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
				return this.ᜃ();
			}
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x06003BF2 RID: 15346 RVA: 0x00374E6C File Offset: 0x00373E6C
		internal spr\u24EF Range
		{
			get
			{
				int num = 11;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (!this.\u1715)
						{
							num = 15;
							continue;
						}
						goto IL_01C6;
					case 1:
						goto IL_016D;
					case 2:
						goto IL_0184;
					case 3:
						goto IL_0139;
					case 4:
						goto IL_0139;
					case 5:
						if (!base.Document.ᜇ)
						{
							num = 6;
							continue;
						}
						goto IL_01C6;
					case 6:
						num = 14;
						continue;
					case 7:
						this.\u1714 = new spr\u24EF(base.Document, this);
						num = 3;
						continue;
					case 8:
						this.ᜄ();
						num = 1;
						continue;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0184;
						default:
							if (false)
							{
							}
							if (!this.\u1715)
							{
								num = 12;
								continue;
							}
							goto IL_0139;
						}
						break;
					case 10:
						if (!base.Document.ᜇ)
						{
							num = 16;
							continue;
						}
						goto IL_0139;
					case 12:
						num = 10;
						continue;
					case 13:
						this.\u1714.ᜁ().Clear();
						if (true)
						{
						}
						num = 4;
						continue;
					case 14:
						if (!base.Document.ᜉ)
						{
							num = 8;
							continue;
						}
						goto IL_01C6;
					case 15:
						num = 5;
						continue;
					case 16:
						num = 2;
						continue;
					}
					if (this.\u1714 == null)
					{
						num = 7;
						continue;
					}
					num = 9;
					continue;
					IL_0139:
					num = 0;
					continue;
					IL_0184:
					if (base.Document.ᜉ)
					{
						goto IL_0139;
					}
					num = 13;
				}
				IL_016D:
				IL_01C6:
				return this.\u1714;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x06003BF3 RID: 15347 RVA: 0x00375048 File Offset: 0x00374048
		// (set) Token: 0x06003BF4 RID: 15348 RVA: 0x0037508C File Offset: 0x0037408C
		internal FieldMark Separator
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
				return this.\u171B;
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
				this.\u171B = value;
			}
		}

		// Token: 0x1700029F RID: 671
		// (get) Token: 0x06003BF5 RID: 15349 RVA: 0x003750D0 File Offset: 0x003740D0
		// (set) Token: 0x06003BF6 RID: 15350 RVA: 0x00375114 File Offset: 0x00374114
		internal FieldMark End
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
				return this.\u171C;
			}
			set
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
				this.\u171C = value;
			}
		}

		/// <summary>
		/// Gets or Sets Filed Displays text information.
		/// </summary>
		// Token: 0x170002A0 RID: 672
		// (get) Token: 0x06003BF7 RID: 15351 RVA: 0x00375158 File Offset: 0x00374158
		// (set) Token: 0x06003BF8 RID: 15352 RVA: 0x003752BC File Offset: 0x003742BC
		public string FieldText
		{
			get
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0034;
				}
				if (false)
				{
				}
				switch (0)
				{
				default:
				{
					IL_0034:
					string text = string.Empty;
					IEnumerator enumerator = this.Range.ᜁ().GetEnumerator();
					try
					{
						int num = 6;
						for (;;)
						{
							switch (num)
							{
							case 1:
							{
								object obj;
								text += (obj as TextRange).Text;
								num = 0;
								continue;
							}
							case 2:
								goto IL_00F9;
							case 3:
								num = 2;
								continue;
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num = 3;
									continue;
								}
								if (true)
								{
								}
								object obj = enumerator.Current;
								num = 5;
								continue;
							}
							case 5:
							{
								object obj;
								if ((obj as DocumentObject).DocumentObjectType == DocumentObjectType.TextRange)
								{
									num = 1;
									continue;
								}
								break;
							}
							}
							IL_00B1:
							num = 4;
							continue;
							goto IL_00B1;
						}
						IL_00F9:;
					}
					finally
					{
						for (;;)
						{
							IDisposable disposable = enumerator as IDisposable;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_0140;
								case 1:
									disposable.Dispose();
									num = 0;
									continue;
								case 2:
									if (disposable != null)
									{
										num = 1;
										continue;
									}
									goto IL_0142;
								}
								break;
							}
						}
						IL_0140:
						IL_0142:;
					}
					return text;
				}
				}
			}
			set
			{
				switch (0)
				{
				default:
				{
					int num = 1;
					for (;;)
					{
						TextRange textRange;
						switch (num)
						{
						case 0:
							if (base.Owner is Paragraph)
							{
								num = 5;
								continue;
							}
							return;
						case 2:
						{
							List<object> list;
							if (list.Count > 0)
							{
								num = 22;
								continue;
							}
							goto IL_019E;
						}
						case 3:
							num = 0;
							continue;
						case 4:
							num = 23;
							continue;
						case 5:
						{
							Paragraph paragraph = this.Owner as Paragraph;
							goto IL_03BB;
						}
						case 6:
							goto IL_019E;
						case 7:
						{
							if (true)
							{
							}
							List<object> list;
							if (list.Count > 1)
							{
								num = 20;
								continue;
							}
							return;
						}
						case 8:
							num = 2;
							continue;
						case 9:
							num = 17;
							continue;
						case 10:
							return;
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03BB;
							default:
							{
								if (false)
								{
								}
								List<object> list;
								try
								{
									num = 4;
									for (;;)
									{
										switch (num)
										{
										case 0:
											num = 6;
											continue;
										case 1:
										{
											IEnumerator enumerator;
											if (!enumerator.MoveNext())
											{
												num = 0;
												continue;
											}
											object obj = enumerator.Current;
											num = 5;
											continue;
										}
										case 3:
										{
											object obj;
											list.Add(obj);
											num = 2;
											continue;
										}
										case 5:
										{
											object obj;
											if ((obj as DocumentObject).DocumentObjectType == DocumentObjectType.TextRange)
											{
												num = 3;
												continue;
											}
											break;
										}
										case 6:
											goto IL_047B;
										}
										IL_0427:
										num = 1;
										continue;
										goto IL_0427;
									}
									IL_047B:;
								}
								finally
								{
									for (;;)
									{
										IEnumerator enumerator;
										IDisposable disposable = enumerator as IDisposable;
										num = 2;
										for (;;)
										{
											switch (num)
											{
											case 0:
												goto IL_04C3;
											case 1:
												disposable.Dispose();
												num = 0;
												continue;
											case 2:
												if (disposable != null)
												{
													num = 1;
													continue;
												}
												goto IL_04C5;
											}
											break;
										}
									}
									IL_04C3:
									IL_04C5:;
								}
								List<object>.Enumerator enumerator2 = list.GetEnumerator();
								num = 19;
								continue;
							}
							}
							break;
						case 12:
							if (this.Range.ᜁ().Count > 1)
							{
								num = 8;
								continue;
							}
							goto IL_019E;
						case 13:
							if (this.Type == FieldType.FieldHyperlink)
							{
								num = 16;
								continue;
							}
							return;
						case 14:
						{
							List<object> list = new List<object>();
							IEnumerator enumerator = this.Range.ᜁ().GetEnumerator();
							num = 11;
							continue;
						}
						case 15:
							if (this.Type != FieldType.FieldMergeField)
							{
								num = 18;
								continue;
							}
							return;
						case 16:
							num = 7;
							continue;
						case 17:
							if (base.NextSibling is FieldMark)
							{
								num = 3;
								continue;
							}
							return;
						case 18:
							goto IL_0174;
						case 19:
							try
							{
								num = 1;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_0161;
									case 2:
										num = 0;
										continue;
									case 4:
									{
										List<object>.Enumerator enumerator2;
										if (!enumerator2.MoveNext())
										{
											num = 2;
											continue;
										}
										object obj2 = enumerator2.Current;
										Paragraph paragraph;
										paragraph.Items.Remove(obj2 as DocumentObject);
										this.Range.ᜁ().Remove(obj2);
										num = 3;
										continue;
									}
									}
									IL_0103:
									num = 4;
									continue;
									goto IL_0103;
								}
								IL_0161:
								goto IL_009B;
							}
							finally
							{
								List<object>.Enumerator enumerator2;
								((IDisposable)enumerator2).Dispose();
							}
							goto IL_0174;
							IL_009B:
							textRange = new TextRange(base.Document);
							num = 12;
							continue;
						case 20:
						{
							List<object> list;
							textRange.CharacterFormat.TextColor = (list[0] as TextRange).CharacterFormat.TextColor;
							textRange.CharacterFormat.UnderlineStyle = (list[0] as TextRange).CharacterFormat.UnderlineStyle;
							num = 10;
							continue;
						}
						case 21:
							if (this.Type != FieldType.FieldNext)
							{
								num = 4;
								continue;
							}
							return;
						case 22:
						{
							Paragraph paragraph;
							paragraph.Items.Insert(paragraph.Items.IndexOf(this.Range.ᜁ()[0] as DocumentObject) + 1, textRange);
							this.Range.ᜁ().Insert(1, textRange);
							num = 6;
							continue;
						}
						case 23:
							if (this.Type != FieldType.FieldSequence)
							{
								num = 14;
								continue;
							}
							return;
						}
						if (this.DocumentObjectType == DocumentObjectType.Field)
						{
							num = 9;
							continue;
						}
						break;
						IL_0174:
						num = 21;
						continue;
						IL_019E:
						textRange.ApplyCharacterFormat(base.CharacterFormat);
						textRange.Text = value;
						textRange.TextLength = value.Length;
						num = 13;
						continue;
						IL_03BB:
						num = 15;
					}
					return;
				}
				}
			}
		}

		/// <summary>
		/// Creates Field object for specified document
		/// </summary>
		// Token: 0x06003BF9 RID: 15353 RVA: 0x003757D0 File Offset: 0x003747D0
		public Field(IDocument doc)
		{
			int num = 14;
			this.ᜉ = ClipboardData.b("\u0f73䙵շ", num);
			this.m_formattingString = string.Empty;
			this.m_fieldValue = string.Empty;
			this.ᜑ = string.Empty;
			this.\u1716 = string.Empty;
			this.\u1719 = new Stack<Field>();
			this.\u171A = new List<DocumentObject>();
			base..ctor(doc);
			this.m_paraItemType = ParagraphItemType.Field;
		}

		// Token: 0x06003BFA RID: 15354 RVA: 0x0037584C File Offset: 0x0037484C
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 4;
			for (;;)
			{
				base.ReadXmlAttributes(reader);
				this.m_fieldType = (FieldType)reader.ReadEnum(ClipboardData.b("㹩ᕫṭᕯ", num), typeof(FieldType));
				this.m_bConvertedToText = reader.ReadBoolean(ClipboardData.b("⥩\u036bmٯ\u1771ٳɵᵷṹ⡻ᅽ푿\ue781ﲃ\uf285", num));
				int num2 = 9;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (reader.HasAttribute(ClipboardData.b("Ⱪի୭ᱯᙱ㉳\u1975\u0a77\u1779ᵻ\u0a7d\uf47f\ueb81\uea83\ue185", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_01D9;
					case 1:
						goto IL_01D9;
					case 2:
						this.m_formattingString = reader.ReadString(ClipboardData.b("Ⱪի୭ᱯᙱ㉳\u1975\u0a77\u1779ᵻ\u0a7d\uf47f\ueb81\uea83\ue185", num));
						num2 = 1;
						continue;
					case 3:
						this.ᜏ = reader.ReadBoolean(ClipboardData.b("⍩Ὣ≭Ὧᅱᕳ\u1a75", num));
						num2 = 5;
						continue;
					case 4:
						goto IL_0121;
					case 5:
						goto IL_00F0;
					case 6:
						if (!reader.HasAttribute(ClipboardData.b("⍩Ὣ≭Ὧᅱᕳ\u1a75", num)))
						{
							goto IL_00F0;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0190;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 7:
						this.m_fieldValue = reader.ReadString(ClipboardData.b("㱩൫ɭկ\u1771", num));
						goto IL_0190;
					case 8:
						this.m_textFormat = (TextFormat)reader.ReadEnum(ClipboardData.b("㹩५᙭ѯ㑱\u1b73ѵᕷ᭹ࡻ", num), typeof(TextFormat));
						num2 = 4;
						continue;
					case 9:
						if (reader.HasAttribute(ClipboardData.b("㹩५᙭ѯ㑱\u1b73ѵᕷ᭹ࡻ", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_0121;
					case 10:
						return;
					case 11:
						if (reader.HasAttribute(ClipboardData.b("㱩൫ɭկ\u1771", num)))
						{
							num2 = 7;
							continue;
						}
						return;
					}
					break;
					IL_00F0:
					num2 = 0;
					continue;
					IL_0121:
					num2 = 6;
					continue;
					IL_0190:
					num2 = 10;
					continue;
					IL_01D9:
					num2 = 11;
				}
			}
		}

		// Token: 0x06003BFB RID: 15355 RVA: 0x00375A90 File Offset: 0x00374A90
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 16;
			for (;;)
			{
				base.WriteXmlAttributes(writer);
				writer.WriteValue(ClipboardData.b("ɵŷ\u0a79\u197b", num), this.m_paraItemType);
				writer.WriteValue(ClipboardData.b("≵ŷ\u0a79\u197b", num), this.Type);
				writer.WriteValue(ClipboardData.b("㕵\u1777ᑹ\u0a7b᭽\uf27f\uf681\ue183\ue285\udc87\ue589\ud88b\ueb8d\ue88f\ue691", num), this.ConvertedToText);
				writer.WriteValue(ClipboardData.b("≵ᵷɹࡻ㡽\uef7f\uf081\ue983\ue785ﲇ", num), this.m_textFormat);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0144;
					case 1:
						if (this.m_formattingString != string.Empty)
						{
							num2 = 6;
							continue;
						}
						goto IL_01BF;
					case 2:
						if (this.ᜏ)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						goto IL_0192;
					case 3:
						goto IL_0192;
					case 4:
						goto IL_01BF;
					case 5:
						if (this.m_fieldValue != null)
						{
							num2 = 10;
							continue;
						}
						goto IL_01E2;
					case 6:
						writer.WriteValue(ClipboardData.b("ふᅷόၻ\u1a7d왿\ued81\uf683\ueb85\ue987ﺉ\uf88b\ue78dﺏ\uf591", num), this.m_formattingString);
						num2 = 4;
						continue;
					case 7:
						writer.WriteValue(ClipboardData.b("⁵\u1977ᙹॻ᭽", num), this.m_fieldValue);
						num2 = 9;
						continue;
					case 8:
						if (this.m_fieldValue != "")
						{
							num2 = 7;
							continue;
						}
						goto IL_01E2;
					case 9:
						goto IL_01E2;
					case 10:
						num2 = 8;
						continue;
					}
					break;
					IL_0144:
					writer.WriteValue(ClipboardData.b("㽵୷㙹፻ᵽ\ue17f\uee81", num), this.ᜏ);
					num2 = 3;
					continue;
					IL_01E2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0144;
					default:
						goto IL_01F8;
					}
					IL_0192:
					num2 = 1;
					continue;
					IL_01BF:
					num2 = 5;
				}
			}
			IL_01F8:
			if (false)
			{
			}
		}

		// Token: 0x06003BFC RID: 15356 RVA: 0x00375C9C File Offset: 0x00374C9C
		protected override void CreateLayoutInfo()
		{
			switch (0)
			{
			default:
			{
				TextRange textRange2;
				for (;;)
				{
					this.ᜀ = new spr\u1DBA(ChildrenLayoutDirection.Horizontal);
					int num = 6;
					for (;;)
					{
						spr\u1DBA spr_u1DBA;
						switch (num)
						{
						case 0:
							spr_u1DBA.ᜀ(2);
							num = 31;
							continue;
						case 1:
						{
							if (base.Owner is spr\u1AD2)
							{
								num = 24;
								continue;
							}
							int num2 = base.OwnerParagraph.Items.IndexOf(this);
							num = 25;
							continue;
						}
						case 2:
							this.ᜀ.ᜋ().ᜀ((double)base.CharacterFormat.Position);
							num = 17;
							continue;
						case 3:
							goto IL_03E5;
						case 4:
							goto IL_02D5;
						case 5:
							goto IL_0156;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_02D5;
							default:
								if (false)
								{
								}
								if (base.NextSibling != null)
								{
									num = 27;
									continue;
								}
								goto IL_0156;
							}
							break;
						case 7:
							num = 1;
							continue;
						case 8:
							this.ᜀ.ᜋ().ᜁ((double)(-(double)base.CharacterFormat.Position));
							num = 18;
							continue;
						case 9:
						{
							int num2;
							TextRange textRange = base.OwnerParagraph[num2 + 1] as TextRange;
							num = 10;
							continue;
						}
						case 10:
						{
							TextRange textRange;
							if (textRange != null)
							{
								num = 28;
								continue;
							}
							return;
						}
						case 11:
							if (base.CharacterFormat.Position > 0f)
							{
								num = 2;
								continue;
							}
							goto IL_033A;
						case 12:
							if (this.Type == FieldType.FieldNumPages)
							{
								num = 0;
								continue;
							}
							spr_u1DBA.ᜀ(0);
							num = 3;
							continue;
						case 13:
							if (base.CharacterFormat.Position < 0f)
							{
								num = 8;
								continue;
							}
							goto IL_02DA;
						case 14:
							if (textRange2 != null)
							{
								num = 15;
								continue;
							}
							return;
						case 15:
							goto IL_03E0;
						case 16:
							if (base.NextSibling is Break)
							{
								num = 19;
								continue;
							}
							goto IL_0156;
						case 17:
							if (true)
							{
							}
							goto IL_033A;
						case 18:
							goto IL_02DA;
						case 19:
							num = 30;
							continue;
						case 20:
							if (spr_u1DBA.ᜀ() > 0)
							{
								num = 7;
								continue;
							}
							return;
						case 21:
							this.ᜀ.ᜃ(true);
							num = 5;
							continue;
						case 22:
							goto IL_03E5;
						case 23:
							spr_u1DBA.ᜀ(1);
							num = 22;
							continue;
						case 24:
						{
							spr\u1AD2 spr_u1AD = base.Owner as spr\u1AD2;
							int num3 = spr_u1AD.ᜂ().IndexOf(this);
							num = 29;
							continue;
						}
						case 25:
						{
							int num2;
							if (base.OwnerParagraph.Items.Count > num2 + 1)
							{
								num = 9;
								continue;
							}
							return;
						}
						case 26:
						{
							spr\u1AD2 spr_u1AD;
							int num3;
							textRange2 = spr_u1AD.ᜂ()[num3 + 1] as TextRange;
							num = 14;
							continue;
						}
						case 27:
							num = 16;
							continue;
						case 28:
						{
							TextRange textRange;
							textRange.Text = "";
							num = 4;
							continue;
						}
						case 29:
						{
							spr\u1AD2 spr_u1AD;
							int num3;
							if (spr_u1AD.ᜂ().Count > num3 + 1)
							{
								num = 26;
								continue;
							}
							return;
						}
						case 30:
							if ((base.NextSibling as Break).BreakType == BreakType.LineBreak)
							{
								num = 21;
								continue;
							}
							goto IL_0156;
						case 31:
							goto IL_03E5;
						case 32:
							if (this.Type == FieldType.FieldPage)
							{
								num = 23;
								continue;
							}
							num = 12;
							continue;
						}
						break;
						IL_0156:
						num = 11;
						continue;
						IL_02DA:
						spr_u1DBA = this.ᜀ as spr\u1DBA;
						num = 32;
						continue;
						IL_033A:
						num = 13;
						continue;
						IL_03E5:
						num = 20;
					}
				}
				IL_02D5:
				return;
				IL_03E0:
				textRange2.Text = "";
				return;
			}
			}
		}

		// Token: 0x06003BFD RID: 15357 RVA: 0x003760FC File Offset: 0x003750FC
		protected internal virtual void ParseFieldCode(string fieldCode)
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
			this.m_fieldType = spr\u1C8B.ᜀ(fieldCode);
			this.Code = fieldCode;
			this.UpdateFieldCode(fieldCode);
		}

		// Token: 0x06003BFE RID: 15358 RVA: 0x00376154 File Offset: 0x00375154
		protected internal virtual void UpdateFieldCode(string fieldCode)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				Match match;
				int num4;
				for (;;)
				{
					FieldType fieldType = this.m_fieldType;
					int num2 = 32;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							if (match.Groups[1].Length <= 0)
							{
								num2 = 28;
								continue;
							}
							goto IL_01D0;
						case 1:
							goto IL_044A;
						case 2:
							num2 = 3;
							continue;
						case 3:
							switch (fieldType)
							{
							case FieldType.FieldPageRef:
								goto IL_017F;
							case FieldType.FieldAsk:
								goto IL_0253;
							case FieldType.FieldFillIn:
							{
								fieldCode = fieldCode.Trim();
								Match match2 = Field.ᜋ.Match(fieldCode);
								num3 = 2;
								int count = match2.Groups.Count;
								num2 = 20;
								continue;
							}
							default:
								num2 = 12;
								continue;
							}
							break;
						case 4:
							fieldCode = fieldCode.Trim();
							match = Field.ᜌ.Match(fieldCode);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0212;
							default:
								if (false)
								{
								}
								num2 = 34;
								continue;
							}
							break;
						case 5:
						{
							Match match2;
							if (match2.Groups[num3].Length > 0)
							{
								num2 = 24;
								continue;
							}
							goto IL_022C;
						}
						case 6:
							num2 = 31;
							continue;
						case 7:
							num2 = 14;
							continue;
						case 8:
							if (fieldType != FieldType.FieldFormula)
							{
								num2 = 7;
								continue;
							}
							goto IL_00E1;
						case 9:
							goto IL_01D0;
						case 10:
							if (fieldType != FieldType.FieldIncludePicture)
							{
								num2 = 6;
								continue;
							}
							goto IL_058D;
						case 11:
						{
							int count;
							if (num3 >= count)
							{
								num2 = 17;
								continue;
							}
							num2 = 5;
							continue;
						}
						case 12:
							num2 = 8;
							continue;
						case 13:
							if (num4 != -1)
							{
								num2 = 9;
								continue;
							}
							return;
						case 14:
							goto IL_0253;
						case 15:
							goto IL_022C;
						case 16:
							goto IL_044A;
						case 17:
							return;
						case 18:
							if (fieldType != FieldType.FieldLink)
							{
								num2 = 25;
								continue;
							}
							goto IL_03D9;
						case 19:
							num2 = 21;
							continue;
						case 20:
							goto IL_01AB;
						case 21:
							if (fieldType != FieldType.FieldTOC)
							{
								num2 = 2;
								continue;
							}
							goto IL_0493;
						case 22:
							goto IL_044A;
						case 23:
							this.m_fieldValue = fieldCode.Replace(ClipboardData.b("ㅸ≺\u2d7c㩾펀쾂첄즆슈", num), string.Empty);
							num2 = 22;
							continue;
						case 24:
						{
							Match match2;
							this.m_fieldValue += match2.Groups[num3].Value;
							num2 = 15;
							continue;
						}
						case 25:
							num2 = 10;
							continue;
						case 26:
							goto IL_0266;
						case 27:
							goto IL_01AB;
						case 28:
							num2 = 13;
							continue;
						case 29:
							if (fieldCode.IndexOf(this.m_fieldValue) < num4)
							{
								num2 = 33;
								continue;
							}
							return;
						case 30:
							if (match.Groups[2].Value == ClipboardData.b("╸\u177a", num))
							{
								num2 = 35;
								continue;
							}
							this.m_fieldValue = ClipboardData.b("學", num) + match.Groups[2].Value + ClipboardData.b("學", num);
							num2 = 1;
							continue;
						case 31:
							goto IL_0212;
						case 32:
							if (fieldType <= FieldType.FieldFormula)
							{
								num2 = 19;
								continue;
							}
							num2 = 18;
							continue;
						case 33:
							goto IL_0201;
						case 34:
							if (match.Groups[2].Value == string.Empty)
							{
								num2 = 23;
								continue;
							}
							num2 = 30;
							continue;
						case 35:
							this.m_fieldValue = fieldCode.Replace(ClipboardData.b("ㅸ≺\u2d7c㩾펀쾂첄즆슈", num), string.Empty);
							this.m_fieldValue = this.m_fieldValue.Replace(ClipboardData.b("╸\u177a", num), string.Empty);
							num2 = 16;
							continue;
						}
						break;
						IL_01AB:
						num2 = 11;
						continue;
						IL_01D0:
						this.ᜏ = true;
						num2 = 29;
						continue;
						IL_0212:
						if (fieldType == FieldType.FieldHyperlink)
						{
							num2 = 4;
							continue;
						}
						goto IL_0253;
						IL_022C:
						if (true)
						{
						}
						num3++;
						num2 = 27;
						continue;
						IL_0253:
						this.ParseField(fieldCode);
						num2 = 26;
						continue;
						IL_044A:
						num4 = fieldCode.IndexOf(ClipboardData.b("╸\u177a", num));
						num2 = 0;
					}
				}
				IL_00E1:
				fieldCode = fieldCode.Trim();
				fieldCode = fieldCode.Replace(ClipboardData.b("䑸", num), string.Empty);
				this.m_fieldValue = fieldCode;
				return;
				IL_017F:
				fieldCode = fieldCode.Trim();
				match = Field.ᜊ.Match(fieldCode);
				this.m_fieldValue = match.Groups[2].Value;
				return;
				IL_0201:
				this.ᜁ(fieldCode, num4);
				return;
				IL_0266:
				return;
				IL_03D9:
				fieldCode = fieldCode.Trim();
				fieldCode = fieldCode.Replace(ClipboardData.b("㕸㉺㍼㑾ꆀ", num), string.Empty);
				this.m_fieldValue = fieldCode;
				return;
				IL_0493:
				fieldCode = fieldCode.Trim();
				match = Field.ᜍ.Match(fieldCode);
				this.m_formattingString = match.Groups[ClipboardData.b("㙸\u0b7aॼᙾ\uee80\ued82\uf684", num)].Value;
				return;
				IL_058D:
				fieldCode = fieldCode.Trim();
				match = Field.ᜎ.Match(fieldCode);
				this.m_fieldValue = ClipboardData.b("學", num) + match.Groups[1].Value + ClipboardData.b("學", num);
				this.m_formattingString = match.Groups[2].Value;
				return;
			}
			}
		}

		// Token: 0x06003BFF RID: 15359 RVA: 0x00376788 File Offset: 0x00375788
		protected internal virtual string ConvertSwitchesToString()
		{
			int num = 11;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0094:
				num2 = 3;
				break;
			default:
				if (false)
				{
				}
				goto IL_005F;
			}
			TextFormat textFormat;
			string text;
			for (;;)
			{
				IL_0031:
				switch (num2)
				{
				case 0:
					goto IL_01A3;
				case 1:
					goto IL_0094;
				case 2:
					if (this.IsLocal)
					{
						num2 = 9;
						continue;
					}
					goto IL_0211;
				case 3:
					goto IL_01A3;
				case 4:
					goto IL_01A3;
				case 5:
					goto IL_018E;
				case 6:
					goto IL_01A3;
				case 7:
					goto IL_01A3;
				case 8:
					switch (textFormat)
					{
					case TextFormat.Uppercase:
						this.m_formattingString = this.m_formattingString.Replace(ClipboardData.b("⵰奲⁴ݶॸṺ\u0f7c", num), string.Empty);
						text += ClipboardData.b("⵰奲啴≶ॸ\u0b7a\u187cൾꆀ", num);
						num2 = 0;
						continue;
					case TextFormat.Lowercase:
						if (true)
						{
						}
						this.m_formattingString = this.m_formattingString.Replace(ClipboardData.b("⵰奲㥴ᡶ\u0e78Ṻ\u0f7c", num), string.Empty);
						text += ClipboardData.b("⵰奲啴㭶ᙸ౺\u187cൾꆀ", num);
						num2 = 7;
						continue;
					case TextFormat.FirstCapital:
						this.m_formattingString = this.m_formattingString.Replace(ClipboardData.b("⵰奲㍴Ṷ\u0b78ࡺॼ㱾\ue080\uf382", num), string.Empty);
						text += ClipboardData.b("⵰奲啴ㅶၸॺ\u0e7c\u0b7e슀\ue282\uf584Ꞇ", num);
						num2 = 6;
						continue;
					case TextFormat.Titlecase:
						this.m_formattingString = this.m_formattingString.Replace(ClipboardData.b("⵰奲㙴ᙶॸࡺ", num), string.Empty);
						text += ClipboardData.b("⵰奲啴㑶ᡸ\u0b7a\u0e7c彾", num);
						num2 = 4;
						continue;
					default:
						num2 = 1;
						continue;
					}
					break;
				case 9:
					text += ClipboardData.b("兰⽲ᥴ", num);
					num2 = 5;
					continue;
				}
				goto IL_005F;
				IL_01A3:
				num2 = 2;
			}
			IL_018E:
			IL_0211:
			return text + this.m_formattingString;
			IL_005F:
			text = "";
			textFormat = this.m_textFormat;
			num2 = 8;
			goto IL_0031;
		}

		// Token: 0x06003C00 RID: 15360 RVA: 0x003769B4 File Offset: 0x003759B4
		internal override void Attach(Paragraph owner, int itemPos)
		{
			base.Attach(owner, itemPos);
			if (base.DeepDetached)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_001A;
				}
				if (false)
				{
				}
				this.\u1713 = true;
				return;
			}
			if (true)
			{
			}
			IL_001A:
			base.Document.Fields.ᜁ(this);
			this.\u1713 = false;
		}

		// Token: 0x06003C01 RID: 15361 RVA: 0x00376A24 File Offset: 0x00375A24
		internal override void Detach()
		{
			switch (0)
			{
			default:
			{
				int num = 8;
				for (;;)
				{
					int num3;
					switch (num)
					{
					case 0:
					{
						int num2;
						if (num2 >= base.OwnerParagraph.Items.Count)
						{
							num = 3;
							continue;
						}
						DocumentObject documentObject = base.OwnerParagraph.Items[num2];
						int count = base.OwnerParagraph.Items.Count;
						base.OwnerParagraph.Items.Remove(documentObject);
						num2--;
						num = 25;
						continue;
					}
					case 1:
						num = 9;
						continue;
					case 2:
						goto IL_0390;
					case 3:
						num = 23;
						continue;
					case 4:
						base.Document.Fields.ᜀ(this);
						num = 21;
						continue;
					case 5:
					{
						int num2;
						num2++;
						num = 13;
						continue;
					}
					case 6:
					{
						if (num3 >= base.OwnerParagraph.OwnerTextBody.Items.Count)
						{
							num = 18;
							continue;
						}
						DocumentObject documentObject2 = base.OwnerParagraph.OwnerTextBody.Items[num3];
						int count2 = base.OwnerParagraph.OwnerTextBody.Items.Count;
						base.OwnerParagraph.OwnerTextBody.Items.Remove(documentObject2);
						num3--;
						num = 12;
						continue;
					}
					case 7:
						goto IL_01C8;
					case 9:
						if (this.End.OwnerParagraph != null)
						{
							num = 11;
							continue;
						}
						goto IL_02CD;
					case 10:
						if (base.OwnerParagraph != this.End.OwnerParagraph)
						{
							if (true)
							{
							}
							int num4 = base.ឯ() + 1;
							num = 20;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0253;
						default:
							if (false)
							{
							}
							num = 24;
							continue;
						}
						break;
					case 11:
						num = 10;
						continue;
					case 12:
					{
						DocumentObject documentObject2;
						if (documentObject2 != this.End.OwnerParagraph)
						{
							num = 19;
							continue;
						}
						goto IL_02CD;
					}
					case 13:
						goto IL_0310;
					case 14:
						if (!base.DeepDetached)
						{
							num = 4;
							continue;
						}
						return;
					case 15:
						goto IL_0253;
					case 16:
						goto IL_01C8;
					case 17:
						goto IL_0310;
					case 18:
						goto IL_02CD;
					case 19:
						num3++;
						num = 16;
						continue;
					case 20:
						goto IL_0390;
					case 21:
						return;
					case 22:
					{
						int num4;
						if (num4 >= base.OwnerParagraph.Items.Count)
						{
							num = 15;
							continue;
						}
						int count3 = base.OwnerParagraph.Items.Count;
						base.OwnerParagraph.Items.Remove(base.OwnerParagraph.Items[num4]);
						num4--;
						num4++;
						num = 2;
						continue;
					}
					case 23:
						goto IL_02CD;
					case 24:
					{
						int num2 = base.ឯ() + 1;
						num = 17;
						continue;
					}
					case 25:
					{
						DocumentObject documentObject;
						if (documentObject != this.End)
						{
							num = 5;
							continue;
						}
						goto IL_02CD;
					}
					}
					if (this.End != null)
					{
						num = 1;
						continue;
					}
					goto IL_02CD;
					IL_01C8:
					num = 6;
					continue;
					IL_0253:
					num3 = base.OwnerParagraph.ឯ() + 1;
					num = 7;
					continue;
					IL_02CD:
					base.Detach();
					num = 14;
					continue;
					IL_0310:
					num = 0;
					continue;
					IL_0390:
					num = 22;
				}
				return;
			}
			}
		}

		// Token: 0x06003C02 RID: 15362 RVA: 0x00376DF4 File Offset: 0x00375DF4
		internal override void CloneCommit()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					for (;;)
					{
						base.Document.Fields.ᜁ(this);
						this.\u1713 = false;
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0064;
						}
					}
					IL_0064:
					if (false)
					{
					}
					num = 2;
					continue;
				case 2:
					return;
				}
				if (!this.\u1713)
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x06003C03 RID: 15363 RVA: 0x00376E80 File Offset: 0x00375E80
		protected override object CloneImpl()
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
			Field field = (Field)base.CloneImpl();
			field.\u1714 = new spr\u24EF(base.Document, field);
			field.\u1715 = false;
			field.\u1713 = true;
			return field;
		}

		// Token: 0x06003C04 RID: 15364 RVA: 0x00376EE8 File Offset: 0x00375EE8
		internal Symbol \u1714()
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				Symbol symbol;
				for (;;)
				{
					string[] array = this.Code.Split(new char[] { '\\' });
					string text = string.Empty;
					float num2 = 0f;
					symbol = new Symbol(base.Document);
					symbol.ᜀ(base.OwnerParagraph);
					string[] array2 = array;
					int num3 = 0;
					int num4 = 5;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							goto IL_010F;
						case 1:
						{
							string text2;
							symbol.CharacterCode = Convert.ToByte(text2.Replace(ClipboardData.b("╵ⅷ㝹㹻ㅽ챿", num), string.Empty).Trim());
							num4 = 0;
							continue;
						}
						case 2:
						{
							string text2;
							if (text2.StartsWith(ClipboardData.b("յ", num)))
							{
								num4 = 11;
								continue;
							}
							goto IL_010F;
						}
						case 3:
							goto IL_010F;
						case 4:
							goto IL_015D;
						case 5:
							goto IL_01C0;
						case 6:
							if (base.CharacterFormat.BaseFormat != null)
							{
								num4 = 15;
								continue;
							}
							goto IL_015D;
						case 7:
							if (num2 > 0f)
							{
								num4 = 16;
								continue;
							}
							return symbol;
						case 8:
						{
							if (num3 >= array2.Length)
							{
								num4 = 18;
								continue;
							}
							string text2 = array2[num3];
							num4 = 10;
							continue;
						}
						case 9:
						{
							string text2;
							if (text2.StartsWith(ClipboardData.b("ၵ", num)))
							{
								num4 = 13;
								continue;
							}
							num4 = 2;
							continue;
						}
						case 10:
						{
							string text2;
							if (text2.StartsWith(ClipboardData.b("╵ⅷ㝹㹻ㅽ챿", num)))
							{
								num4 = 1;
								continue;
							}
							num4 = 9;
							continue;
						}
						case 11:
						{
							IL_025B:
							string text2;
							num2 = (float)Convert.ToDouble(text2.Replace(ClipboardData.b("յ", num), string.Empty).Trim());
							num4 = 17;
							continue;
						}
						case 12:
							return symbol;
						case 13:
						{
							string text2;
							text = text2.Replace(ClipboardData.b("ၵ", num), string.Empty).Trim();
							symbol.FontName = text.Trim(new char[] { '"' });
							num4 = 3;
							continue;
						}
						case 14:
							goto IL_01C0;
						case 15:
							symbol.CharacterFormat.ApplyBase(base.CharacterFormat.BaseFormat);
							num4 = 4;
							continue;
						case 16:
							symbol.CharacterFormat.FontSize = num2;
							num4 = 12;
							continue;
						case 17:
							goto IL_010F;
						case 18:
							symbol.CharacterFormat.ImportContainer(base.CharacterFormat);
							symbol.CharacterFormat.ᜃ(base.CharacterFormat);
							num4 = 6;
							continue;
						}
						break;
						IL_010F:
						num3++;
						num4 = 14;
						continue;
						IL_015D:
						num4 = 7;
						continue;
						IL_01C0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_025B;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num4 = 8;
							break;
						}
					}
				}
				return symbol;
			}
			}
		}

		// Token: 0x06003C05 RID: 15365 RVA: 0x00377248 File Offset: 0x00376248
		internal void ᜎ()
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_000E:
					for (;;)
					{
						IL_00BE:
						this.\u1715 = false;
						FieldType type = this.Type;
						int num = 13;
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_000E;
							default:
								if (false)
								{
								}
								switch (num)
								{
								case 0:
									if (type <= FieldType.FieldSection)
									{
										num = 7;
										continue;
									}
									num = 29;
									continue;
								case 1:
									goto IL_01D8;
								case 2:
									goto IL_01D8;
								case 3:
									if (true)
									{
									}
									if (!base.Document.\u1757.Contains(this))
									{
										num = 32;
										continue;
									}
									return;
								case 4:
									goto IL_01D8;
								case 5:
									num = 22;
									continue;
								case 6:
									if (type != FieldType.FieldIf)
									{
										num = 26;
										continue;
									}
									this.ᜇ();
									num = 4;
									continue;
								case 7:
									num = 8;
									continue;
								case 8:
									if (type != FieldType.FieldFormula)
									{
										num = 10;
										continue;
									}
									goto IL_01C4;
								case 9:
									goto IL_01D8;
								case 10:
									num = 31;
									continue;
								case 11:
									num = 23;
									continue;
								case 12:
									num = 1;
									continue;
								case 13:
									if (type <= FieldType.FieldExpression)
									{
										num = 15;
										continue;
									}
									num = 0;
									continue;
								case 14:
									return;
								case 15:
									num = 6;
									continue;
								case 16:
								{
									string text;
									this.\u1715(text);
									num = 28;
									continue;
								}
								case 17:
									goto IL_01D8;
								case 18:
									goto IL_01D8;
								case 19:
									goto IL_01D8;
								case 20:
									goto IL_01D8;
								case 21:
									num = 25;
									continue;
								case 22:
									switch (type)
									{
									case FieldType.FieldDate:
									case FieldType.FieldTime:
										this.ᜊ();
										num = 17;
										continue;
									case FieldType.FieldPage:
										goto IL_01D8;
									case FieldType.FieldExpression:
										goto IL_01C4;
									default:
										num = 30;
										continue;
									}
									break;
								case 23:
									if (type != FieldType.FieldDocProperty)
									{
										num = 12;
										continue;
									}
									this.ᜈ();
									num = 2;
									continue;
								case 24:
									if (type != FieldType.FieldNumPages)
									{
										num = 5;
										continue;
									}
									this.\u1715(base.Document.\u175E.ToString());
									num = 33;
									continue;
								case 25:
									goto IL_01D8;
								case 26:
									num = 24;
									continue;
								case 27:
								{
									string text;
									if (text != null)
									{
										num = 16;
										continue;
									}
									goto IL_01D8;
								}
								case 28:
									goto IL_01D8;
								case 29:
									if (type != FieldType.FieldCompare)
									{
										num = 11;
										continue;
									}
									this.ᜆ();
									num = 20;
									continue;
								case 30:
									num = 9;
									continue;
								case 31:
									switch (type)
									{
									case FieldType.FieldDocVariable:
									{
										string text2 = '"'.ToString();
										string text = this.m_doc.Variables[this.Value.Replace(text2, string.Empty)];
										num = 27;
										continue;
									}
									case FieldType.FieldSection:
										this.ᜉ();
										num = 18;
										continue;
									default:
										num = 21;
										continue;
									}
									break;
								case 32:
									base.Document.\u1757.Add(this);
									num = 14;
									continue;
								case 33:
									goto IL_01D8;
								}
								goto IL_00BE;
								IL_01C4:
								this.ᜅ();
								num = 19;
								break;
								IL_01D8:
								num = 3;
								break;
							}
						}
					}
				}
				return;
			}
		}

		// Token: 0x06003C06 RID: 15366 RVA: 0x00377624 File Offset: 0x00376624
		private void ᜐ(string A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					Paragraph ownerParagraph = base.OwnerParagraph;
					int num = base.ឯ();
					int num2 = 0;
					ParagraphBase paragraphBase = null;
					int num3 = num;
					int num4 = 2;
					for (;;)
					{
						CharacterFormat characterFormat;
						int num7;
						switch (num4)
						{
						case 0:
							goto IL_025C;
						case 1:
							num4 = 45;
							continue;
						case 2:
							goto IL_0108;
						case 3:
							num4 = 38;
							continue;
						case 4:
							return;
						case 5:
							if (paragraphBase is TextRange)
							{
								num4 = 8;
								continue;
							}
							goto IL_0684;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_050A;
							default:
								if (false)
								{
								}
								goto IL_042F;
							}
							break;
						case 7:
						{
							Paragraph paragraph;
							int num5;
							if (paragraph.Items[num5] is TextRange)
							{
								num4 = 27;
								continue;
							}
							num5++;
							num4 = 32;
							continue;
						}
						case 8:
							num4 = 14;
							continue;
						case 9:
						{
							bool flag = false;
							int num6 = base.OwnerParagraph.ឯ();
							characterFormat = new CharacterFormat(this.m_doc);
							characterFormat.ImportContainer(base.CharacterFormat);
							Body ownerTextBody = base.OwnerParagraph.OwnerTextBody;
							num7 = num6;
							num4 = 35;
							continue;
						}
						case 10:
							goto IL_0276;
						case 11:
							goto IL_050A;
						case 12:
						{
							Paragraph paragraph;
							int num5;
							if (paragraph.Items.Count > num5)
							{
								num4 = 11;
								continue;
							}
							goto IL_030D;
						}
						case 13:
						{
							Paragraph paragraph;
							int num5;
							if ((paragraph.Items[num5] as FieldMark).Type != FieldMarkType.FieldEnd)
							{
								num4 = 41;
								continue;
							}
							goto IL_0153;
						}
						case 14:
							if (paragraphBase.NextSibling != null)
							{
								num4 = 22;
								continue;
							}
							goto IL_025C;
						case 15:
							if (ownerParagraph.Items[num3] is FieldMark)
							{
								num4 = 23;
								continue;
							}
							goto IL_0245;
						case 16:
							goto IL_042F;
						case 17:
							if (ownerParagraph.Items[num2].NextSibling == null)
							{
								num4 = 9;
								continue;
							}
							num4 = 18;
							continue;
						case 18:
							if (ownerParagraph.Items[num2].NextSibling is TextRange)
							{
								num4 = 33;
								continue;
							}
							ownerParagraph.Items.Insert(num2 + 1, new TextRange(this.m_doc));
							ownerParagraph.Items[num2 + 1].ParaItemCharFormat.ImportContainer(base.CharacterFormat);
							paragraphBase = ownerParagraph.Items[num2 + 1];
							num4 = 16;
							continue;
						case 19:
							goto IL_042F;
						case 20:
							if ((ownerParagraph.Items[num3] as FieldMark).Type == FieldMarkType.FieldSeparator)
							{
								num4 = 21;
								continue;
							}
							goto IL_0245;
						case 21:
							num2 = num3;
							num4 = 17;
							continue;
						case 22:
							num4 = 39;
							continue;
						case 23:
							num4 = 20;
							continue;
						case 24:
							goto IL_0153;
						case 25:
						{
							Body ownerTextBody;
							if (num7 >= ownerTextBody.Items.Count)
							{
								num4 = 24;
								continue;
							}
							Paragraph paragraph = ownerTextBody.Items[num7 + 1] as Paragraph;
							int num5 = 0;
							num4 = 34;
							continue;
						}
						case 26:
							if ((paragraphBase.NextSibling as FieldMark).Type != FieldMarkType.FieldEnd)
							{
								num4 = 0;
								continue;
							}
							goto IL_0684;
						case 27:
						{
							Paragraph paragraph;
							int num5;
							characterFormat.ImportContainer(paragraph.Items[num5].ParaItemCharFormat);
							bool flag = true;
							num4 = 40;
							continue;
						}
						case 28:
							if (num3 >= ownerParagraph.Items.Count)
							{
								num4 = 6;
								continue;
							}
							num4 = 15;
							continue;
						case 29:
							(paragraphBase as TextRange).Text = A_0;
							num4 = 4;
							continue;
						case 30:
							if (paragraphBase is TextRange)
							{
								num4 = 29;
								continue;
							}
							return;
						case 31:
							num4 = 26;
							continue;
						case 32:
							goto IL_04DF;
						case 33:
							paragraphBase = ownerParagraph.Items[num2 + 1];
							num4 = 36;
							continue;
						case 34:
							goto IL_04DF;
						case 35:
							goto IL_0276;
						case 36:
							goto IL_042F;
						case 37:
						{
							Paragraph paragraph;
							int num5;
							if (paragraph.Items[num5] is FieldMark)
							{
								num4 = 3;
								continue;
							}
							goto IL_036D;
						}
						case 38:
						{
							Paragraph paragraph;
							int num5;
							if ((paragraph.Items[num5] as FieldMark).Type == FieldMarkType.FieldEnd)
							{
								num4 = 44;
								continue;
							}
							goto IL_036D;
						}
						case 39:
							if (paragraphBase.NextSibling is FieldMark)
							{
								num4 = 31;
								continue;
							}
							goto IL_025C;
						case 40:
							goto IL_030D;
						case 41:
							goto IL_05A8;
						case 42:
							goto IL_0108;
						case 43:
							num4 = 5;
							continue;
						case 44:
							goto IL_030D;
						case 45:
						{
							Paragraph paragraph;
							int num5;
							if (paragraph.Items[num5] is FieldMark)
							{
								num4 = 47;
								continue;
							}
							goto IL_05A8;
						}
						case 46:
						{
							bool flag;
							if (!flag)
							{
								num4 = 1;
								continue;
							}
							goto IL_0153;
						}
						case 47:
							num4 = 13;
							continue;
						case 48:
							if (paragraphBase != null)
							{
								num4 = 43;
								continue;
							}
							goto IL_0684;
						case 49:
							goto IL_0684;
						}
						break;
						IL_0108:
						num4 = 28;
						continue;
						IL_0153:
						ownerParagraph.Items.Insert(num2 + 1, new TextRange(this.m_doc));
						ownerParagraph.Items[num2 + 1].ParaItemCharFormat.ImportContainer(characterFormat);
						paragraphBase = ownerParagraph.Items[num2 + 1];
						num4 = 19;
						continue;
						IL_0245:
						num3++;
						num4 = 42;
						continue;
						IL_025C:
						this.ᜁ(num2 + 1);
						num4 = 49;
						continue;
						IL_0276:
						num4 = 25;
						continue;
						IL_030D:
						if (true)
						{
						}
						num4 = 46;
						continue;
						IL_036D:
						num4 = 7;
						continue;
						IL_042F:
						num4 = 48;
						continue;
						IL_04DF:
						num4 = 12;
						continue;
						IL_050A:
						num4 = 37;
						continue;
						IL_05A8:
						num7++;
						num4 = 10;
						continue;
						IL_0684:
						num4 = 30;
					}
				}
				return;
			}
		}

		// Token: 0x06003C07 RID: 15367 RVA: 0x00377CE4 File Offset: 0x00376CE4
		private new void ᜁ(int A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					Paragraph ownerParagraph = base.OwnerParagraph;
					int num = A_0 + 1;
					int num2 = 21;
					for (;;)
					{
						Paragraph paragraph;
						switch (num2)
						{
						case 0:
							if (num >= ownerParagraph.Items.Count)
							{
								num2 = 14;
								continue;
							}
							num2 = 6;
							continue;
						case 1:
							num2 = 24;
							continue;
						case 2:
							if (paragraph.Items[0] is FieldMark)
							{
								num2 = 23;
								continue;
							}
							goto IL_022A;
						case 3:
							if ((paragraph.Items[0] as FieldMark).Type == FieldMarkType.FieldEnd)
							{
								num2 = 16;
								continue;
							}
							goto IL_022A;
						case 4:
							goto IL_022A;
						case 5:
							if (paragraph.Items.Count == 0)
							{
								num2 = 8;
								continue;
							}
							return;
						case 6:
							if (ownerParagraph.Items[num] is FieldMark)
							{
								num2 = 17;
								continue;
							}
							goto IL_011D;
						case 7:
							if (paragraph.Items.Count == 0)
							{
								num2 = 19;
								continue;
							}
							num2 = 2;
							continue;
						case 8:
							paragraph.RemoveSelf();
							num2 = 12;
							continue;
						case 9:
							goto IL_03A1;
						case 10:
							if ((paragraph.Items[0] as FieldMark).Type == FieldMarkType.FieldEnd)
							{
								num2 = 20;
								continue;
							}
							goto IL_031E;
						case 11:
							return;
						case 12:
							goto IL_0228;
						case 13:
							goto IL_03A1;
						case 14:
						{
							int num3 = base.OwnerParagraph.ឯ();
							Body ownerTextBody = base.OwnerParagraph.OwnerTextBody;
							int num4 = num3;
							num2 = 28;
							continue;
						}
						case 15:
							goto IL_01E7;
						case 16:
							ownerParagraph.Items.Add(paragraph.Items[0]);
							num2 = 5;
							continue;
						case 17:
							num2 = 22;
							continue;
						case 18:
							return;
						case 19:
							paragraph.RemoveSelf();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_03A1;
							default:
								if (false)
								{
								}
								num2 = 4;
								continue;
							}
							break;
						case 20:
							if (true)
							{
							}
							goto IL_0373;
						case 21:
							goto IL_01E7;
						case 22:
							if ((ownerParagraph.Items[num] as FieldMark).Type == FieldMarkType.FieldEnd)
							{
								num2 = 18;
								continue;
							}
							goto IL_011D;
						case 23:
							num2 = 3;
							continue;
						case 24:
							if (paragraph.Items[0] is FieldMark)
							{
								num2 = 25;
								continue;
							}
							goto IL_031E;
						case 25:
							num2 = 10;
							continue;
						case 26:
						{
							Body ownerTextBody;
							int num4;
							if (num4 >= ownerTextBody.Items.Count)
							{
								num2 = 11;
								continue;
							}
							int num3;
							paragraph = ownerTextBody.Items[num3 + 1] as Paragraph;
							num2 = 13;
							continue;
						}
						case 27:
							if (paragraph.Items.Count > 0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0373;
						case 28:
							goto IL_022A;
						}
						break;
						IL_011D:
						ownerParagraph.Items.RemoveAt(A_0 + 1);
						num2 = 15;
						continue;
						IL_01E7:
						num2 = 0;
						continue;
						IL_022A:
						num2 = 26;
						continue;
						IL_031E:
						paragraph.Items.RemoveAt(0);
						num2 = 9;
						continue;
						IL_0373:
						num2 = 7;
						continue;
						IL_03A1:
						num2 = 27;
					}
				}
				return;
				IL_0228:
				return;
			}
		}

		// Token: 0x06003C08 RID: 15368 RVA: 0x003780C0 File Offset: 0x003770C0
		private void ᜊ()
		{
			int num = 16;
			int num2 = 17;
			string text;
			for (;;)
			{
				DateTime now;
				bool flag;
				switch (num2)
				{
				case 0:
					goto IL_0202;
				case 1:
					if (text.Contains(ClipboardData.b("⩵剷婹ㅻ᭽\uf27f\ue581\ue183\ue085\ue787\uf889\ue18b\uef8d\ue48f", num)))
					{
						num2 = 6;
						continue;
					}
					goto IL_0253;
				case 2:
					if (true)
					{
					}
					text = this.ᜁ(text, now);
					num2 = 16;
					continue;
				case 3:
					text = text.Remove(text.IndexOf(ClipboardData.b("⩵剷婹ㅻ㭽퉿얁솃삅잇\ud889솋쾍쒏", num))).Trim();
					num2 = 5;
					continue;
				case 4:
					num2 = 9;
					continue;
				case 5:
					goto IL_0253;
				case 6:
					text = text.Remove(text.IndexOf(ClipboardData.b("⩵剷婹ㅻ᭽\uf27f\ue581\ue183\ue085\ue787\uf889\ue18b\uef8d\ue48f", num))).Trim();
					num2 = 8;
					continue;
				case 7:
					if (flag)
					{
						num2 = 2;
						continue;
					}
					goto IL_02B5;
				case 8:
					goto IL_0253;
				case 9:
					if (base.Document.ᜇ)
					{
						num2 = 18;
						continue;
					}
					goto IL_0202;
				case 10:
					if (text.Contains(ClipboardData.b("⩵剷婹ㅻ㭽퉿얁솃삅잇\ud889솋쾍쒏", num)))
					{
						num2 = 3;
						continue;
					}
					num2 = 1;
					continue;
				case 11:
					num2 = 14;
					continue;
				case 12:
					goto IL_01CC;
				case 13:
					if (this.FormattingString.Trim() != string.Empty)
					{
						num2 = 11;
						continue;
					}
					goto IL_01B9;
				case 14:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FA;
					default:
						if (false)
						{
						}
						if (text.Contains(ClipboardData.b("⩵㡷", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_01B9;
					}
					break;
				case 15:
					text = this.ᜀ(text, text.IndexOf(ClipboardData.b("⩵㡷", num)));
					text = this.ᜀ(text, out flag);
					text = this.ᜀ(text, now);
					num2 = 7;
					continue;
				case 16:
					goto IL_013C;
				case 18:
					goto IL_00FA;
				}
				if (!this.\u1715)
				{
					num2 = 4;
					continue;
				}
				goto IL_0202;
				IL_00FA:
				this.Range.ᜁ().Clear();
				this.ᜄ();
				num2 = 0;
				continue;
				IL_01B9:
				text = now.ToShortDateString();
				num2 = 12;
				continue;
				IL_0202:
				now = DateTime.Now;
				flag = false;
				text = this.FormattingString.Trim().ToString();
				num2 = 10;
				continue;
				IL_0253:
				num2 = 13;
			}
			IL_013C:
			IL_01CC:
			IL_02B5:
			this.\u1715(text);
		}

		// Token: 0x06003C09 RID: 15369 RVA: 0x0037838C File Offset: 0x0037738C
		internal bool ᜌ()
		{
			int num = 19;
			string text = this.ᜍ(this.NestedFieldCode);
			text = this.ᜂ(text, ClipboardData.b("\u1778Ṻռ\u0b7e\ue880\ue582", num));
			string text2 = string.Empty;
			text2 = this.ᜎ(text);
			if (!(text2 == ClipboardData.b("䡸", num)))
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
					break;
				}
				if (true)
				{
				}
				return false;
			}
			return true;
		}

		// Token: 0x06003C0A RID: 15370 RVA: 0x0037841C File Offset: 0x0037741C
		private void ᜉ()
		{
			int num;
			for (;;)
			{
				DocumentObject documentObject = base.OwnerBase as DocumentObject;
				num = 1;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (documentObject != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_011E;
					case 1:
						goto IL_0069;
					case 2:
						goto IL_0069;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0096;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 4:
						num += (documentObject as Section).ឯ();
						num2 = 5;
						continue;
					case 5:
						goto IL_00BC;
					case 6:
						documentObject = documentObject.Owner;
						num2 = 1;
						continue;
					case 7:
						goto IL_00DC;
					case 8:
						if (documentObject.Owner != null)
						{
							goto IL_0096;
						}
						goto IL_00DC;
					case 9:
						if (documentObject is Section)
						{
							num2 = 4;
							continue;
						}
						goto IL_011E;
					case 10:
						if (documentObject is Section)
						{
							num2 = 7;
							continue;
						}
						num2 = 8;
						continue;
					}
					break;
					IL_0069:
					num2 = 10;
					continue;
					IL_0096:
					num2 = 6;
					continue;
					IL_00DC:
					num2 = 0;
				}
			}
			IL_00BC:
			IL_011E:
			this.\u1715(num.ToString());
		}

		// Token: 0x06003C0B RID: 15371 RVA: 0x00378554 File Offset: 0x00377554
		private void ᜈ()
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				string text2;
				for (;;)
				{
					string text = this.ᜍ(this.NestedFieldCode);
					text = this.ᜂ(text, ClipboardData.b("ᑯᵱ\u1773ٵ\u0a77ᕹ౻᭽\uf27f\uf681ﶃ", num));
					text2 = string.Empty;
					string text3 = ClipboardData.b("㕯qٳ\u1975\u0a77孹屻⭽\uee7f\ue981\uea83\ue985ﾇ\ue489겋\uea8dﾏ\uf191\ue193ﮕﶗ\uf499\ue89b뺝킟킡쮣횥춧\ud8a9\ud8ab\ud7ad邯\udcb1햳\udbb5\uddb7钹", num);
					int num2 = 38;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							text2 = base.Document.BuiltinDocumentProperties.ApplicationName;
							num2 = 48;
							continue;
						case 1:
							goto IL_02B5;
						case 2:
							goto IL_023A;
						case 3:
							goto IL_028E;
						case 4:
							text2 = base.Document.BuiltinDocumentProperties.LastAuthor;
							num2 = 42;
							continue;
						case 5:
							goto IL_01CC;
						case 6:
							if (base.Document.BuiltinDocumentProperties.Title == null)
							{
								num2 = 55;
								continue;
							}
							text2 = base.Document.BuiltinDocumentProperties.Title;
							num2 = 62;
							continue;
						case 7:
							spr᧓.ᜭ = new Dictionary<string, int>(25)
							{
								{
									ClipboardData.b("ᅯݱsṵ\u1777ࡹ", num),
									0
								},
								{
									ClipboardData.b("ቯୱs፵୷", num),
									1
								},
								{
									ClipboardData.b("፯፱s፵ίᕹ\u0e7bݽ", num),
									2
								},
								{
									ClipboardData.b("፯\u1a71ᕳѵ\u1977\u1979ࡻ᭽\uf27f\uf181", num),
									3
								},
								{
									ClipboardData.b("፯\u1a71ᕳѵ\u1977\u1979ࡻ᭽\uf27f\uf181\uf383\uef85ﲇ\ue289ﾋﺍ\uf18f\uf191\uf193\ue595", num),
									4
								},
								{
									ClipboardData.b("፯ᵱᥳ᭵ᵷᑹࡻൽ", num),
									5
								},
								{
									ClipboardData.b("፯ᵱᥳٵ\u1977ᑹջ", num),
									6
								},
								{
									ClipboardData.b("፯qᅳ\u1775౷όࡻ\u177d\ued7f\ue781", num),
									7
								},
								{
									ClipboardData.b("\u1b6f\u1771൳ŵ\u1777ࡹ\u187bൽ", num),
									8
								},
								{
									ClipboardData.b("ᱯ፱ݳɵࡷࡹᕻၽ\uf47f\ue781\ue083", num),
									9
								},
								{
									ClipboardData.b("ᱯ፱ݳɵ୷᭹\u0a7b᭽\ue47f\ue081ﶃ", num),
									10
								},
								{
									ClipboardData.b("ᱯ፱ݳɵ୷᭹\u0a7b᭽\ue47f\uf681\ued83\ueb85\ued87", num),
									11
								},
								{
									ClipboardData.b("ᱯ\u1b71\u1a73፵୷", num),
									12
								},
								{
									ClipboardData.b("ᵯ፱\u1a73\u1775ίό\u0e7b", num),
									13
								},
								{
									ClipboardData.b("ṯ፱ᥳ፵\u1777ᱹᵻ\u0e7d\uf07f\uee81\ued83\ue585\ue987ﺉ\ue58b\ue18dﺏ", num),
									14
								},
								{
									ClipboardData.b("Ὧᙱᥳ\u1775ᱷᕹύ\u177d\ue47f", num),
									15
								},
								{
									ClipboardData.b("o፱፳፵୷", num),
									16
								},
								{
									ClipboardData.b("o፱ٳ\u1775ίࡹᵻ\u0e7d\ue87f\uf181", num),
									17
								},
								{
									ClipboardData.b("ɯ\u1771ɳή୷፹፻ၽ\uee7f\uf781\ue983\ue485\ued87\uf889", num),
									18
								},
								{
									ClipboardData.b("\u036f\u1771\u1773\u0375\u0a77፹ࡻݽ", num),
									19
								},
								{
									ClipboardData.b("\u036fݱᙳᱵᵷ\u1979ࡻ", num),
									20
								},
								{
									ClipboardData.b("ѯ\u1771ᥳٵᑷ᭹ࡻ᭽", num),
									21
								},
								{
									ClipboardData.b("ѯ\u1b71s\u1a75ᵷ", num),
									22
								},
								{
									ClipboardData.b("ѯᵱs\u1775ᑷό\u187b\u177d\uf47f\ueb81\uea83\ue185ﲇ\ue389\ue18b\ueb8d", num),
									23
								},
								{
									ClipboardData.b("ݯᵱٳት୷", num),
									24
								}
							};
							num2 = 67;
							continue;
						case 8:
							num2 = 20;
							continue;
						case 9:
							goto IL_04EA;
						case 10:
							text2 = base.Document.BuiltinDocumentProperties.Author;
							num2 = 3;
							continue;
						case 11:
							goto IL_055B;
						case 12:
							goto IL_0BF7;
						case 13:
							goto IL_0CC2;
						case 14:
						{
							string text4;
							int num3;
							if (spr᧓.ᜭ.TryGetValue(text4, out num3))
							{
								num2 = 8;
								continue;
							}
							goto IL_0A24;
						}
						case 15:
							goto IL_03D6;
						case 16:
							goto IL_068E;
						case 17:
							goto IL_0C3C;
						case 18:
							text2 = base.Document.BuiltinDocumentProperties.RevisionNumber.ToString();
							num2 = 1;
							continue;
						case 19:
							if (spr᧓.ᜭ == null)
							{
								num2 = 7;
								continue;
							}
							goto IL_09F3;
						case 20:
						{
							int num3;
							switch (num3)
							{
							case 0:
								num2 = 35;
								continue;
							case 1:
							{
								int bytesCount = base.Document.BuiltinDocumentProperties.BytesCount;
								text2 = base.Document.BuiltinDocumentProperties.BytesCount.ToString();
								num2 = 31;
								continue;
							}
							case 2:
								num2 = 50;
								continue;
							case 3:
							case 4:
							{
								int charCount = base.Document.BuiltinDocumentProperties.CharCount;
								text2 = base.Document.BuiltinDocumentProperties.CharCount.ToString();
								num2 = 2;
								continue;
							}
							case 5:
								num2 = 44;
								continue;
							case 6:
								num2 = 59;
								continue;
							case 7:
							{
								DateTime createDate = base.Document.BuiltinDocumentProperties.CreateDate;
								text2 = base.Document.BuiltinDocumentProperties.CreateDate.ToString(ClipboardData.b("ᝯ", num));
								num2 = 41;
								continue;
							}
							case 8:
								num2 = 37;
								continue;
							case 9:
							{
								DateTime lastPrinted = base.Document.BuiltinDocumentProperties.LastPrinted;
								text2 = base.Document.BuiltinDocumentProperties.LastPrinted.ToString(ClipboardData.b("ᝯ", num));
								num2 = 15;
								continue;
							}
							case 10:
								num2 = 24;
								continue;
							case 11:
							{
								DateTime lastSaveDate = base.Document.BuiltinDocumentProperties.LastSaveDate;
								text2 = base.Document.BuiltinDocumentProperties.LastSaveDate.ToString(ClipboardData.b("ᝯ", num));
								num2 = 13;
								continue;
							}
							case 12:
							{
								int linesCount = base.Document.BuiltinDocumentProperties.LinesCount;
								text2 = base.Document.BuiltinDocumentProperties.LinesCount.ToString();
								num2 = 30;
								continue;
							}
							case 13:
								num2 = 22;
								continue;
							case 14:
								num2 = 28;
								continue;
							case 15:
								text2 = ClipboardData.b("㕯qٳ\u1975\u0a77孹屻⩽\ue87f\ueb81\uf783ꚅ\uf887\uf889\ue38bﺍ\uf58f\ue091\ue093\uef95뢗\uf399\uef9b뺝쾟첡좣\udfa5袧\udca9춫슭\ud9af횱钳킵ힷ좹鲻\uf1bd蒿迁藃\ue6c5곇ꗉ꿋믍뷏럑뫓ꋕꯗ\uf4d9", num);
								num2 = 47;
								continue;
							case 16:
							{
								int pageCount = base.Document.BuiltinDocumentProperties.PageCount;
								text2 = base.Document.BuiltinDocumentProperties.PageCount.ToString();
								num2 = 11;
								continue;
							}
							case 17:
							{
								int paragraphCount = base.Document.BuiltinDocumentProperties.ParagraphCount;
								text2 = base.Document.BuiltinDocumentProperties.ParagraphCount.ToString();
								num2 = 32;
								continue;
							}
							case 18:
								num2 = 63;
								continue;
							case 19:
							{
								int docSecurity = base.Document.BuiltinDocumentProperties.DocSecurity;
								text2 = base.Document.BuiltinDocumentProperties.DocSecurity.ToString();
								num2 = 5;
								continue;
							}
							case 20:
								num2 = 58;
								continue;
							case 21:
								num2 = 34;
								continue;
							case 22:
								num2 = 6;
								continue;
							case 23:
							{
								TimeSpan totalEditingTime = base.Document.BuiltinDocumentProperties.TotalEditingTime;
								num2 = 40;
								continue;
							}
							case 24:
							{
								int wordCount = base.Document.BuiltinDocumentProperties.WordCount;
								text2 = base.Document.BuiltinDocumentProperties.WordCount.ToString();
								num2 = 33;
								continue;
							}
							default:
								num2 = 21;
								continue;
							}
							break;
						}
						case 21:
							num2 = 53;
							continue;
						case 22:
							if (base.Document.BuiltinDocumentProperties.Manager != null)
							{
								num2 = 49;
								continue;
							}
							goto IL_0CC7;
						case 23:
							text2 = base.Document.BuiltinDocumentProperties.Category.ToString();
							num2 = 61;
							continue;
						case 24:
							if (base.Document.BuiltinDocumentProperties.LastAuthor != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_0CC7;
						case 25:
							goto IL_0ACE;
						case 26:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0C2E;
							default:
								if (false)
								{
								}
								text2 = base.Document.BuiltinDocumentProperties.Company;
								num2 = 36;
								continue;
							}
							break;
						case 27:
							if (base.Document.CustomDocumentProperties.CustomHash.ContainsKey(text))
							{
								num2 = 43;
								continue;
							}
							text2 = text3;
							num2 = 12;
							continue;
						case 28:
							if (base.Document.BuiltinDocumentProperties.ApplicationName != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0CC7;
						case 29:
							goto IL_06B0;
						case 30:
							goto IL_0B92;
						case 31:
							goto IL_0462;
						case 32:
							goto IL_0C78;
						case 33:
							goto IL_09DD;
						case 34:
							if (base.Document.BuiltinDocumentProperties.Template != null)
							{
								num2 = 45;
								continue;
							}
							goto IL_0CC7;
						case 35:
							if (base.Document.BuiltinDocumentProperties.Author != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_0CC7;
						case 36:
							goto IL_057D;
						case 37:
							if (base.Document.BuiltinDocumentProperties.Keywords == null)
							{
								num2 = 54;
								continue;
							}
							text2 = base.Document.BuiltinDocumentProperties.Keywords;
							num2 = 60;
							continue;
						case 38:
						{
							string text4;
							if ((text4 = text.ToLower()) != null)
							{
								num2 = 56;
								continue;
							}
							goto IL_0A24;
						}
						case 39:
							text2 = text3;
							num2 = 16;
							continue;
						case 40:
						{
							TimeSpan totalEditingTime;
							if (totalEditingTime.TotalMinutes > 0.0)
							{
								num2 = 46;
								continue;
							}
							goto IL_0CC7;
						}
						case 41:
							goto IL_061B;
						case 42:
							goto IL_09A1;
						case 43:
							text2 = base.Document.CustomDocumentProperties.CustomHash[text].ToString();
							num2 = 57;
							continue;
						case 44:
							if (base.Document.BuiltinDocumentProperties.Comments == null)
							{
								num2 = 39;
								continue;
							}
							text2 = base.Document.BuiltinDocumentProperties.Comments;
							num2 = 64;
							continue;
						case 45:
							text2 = base.Document.BuiltinDocumentProperties.Template;
							num2 = 65;
							continue;
						case 46:
							text2 = base.Document.BuiltinDocumentProperties.TotalEditingTime.TotalMinutes.ToString();
							num2 = 51;
							continue;
						case 47:
							goto IL_0BE4;
						case 48:
							goto IL_030B;
						case 49:
							text2 = base.Document.BuiltinDocumentProperties.Manager;
							num2 = 29;
							continue;
						case 50:
							if (base.Document.BuiltinDocumentProperties.Category != null)
							{
								num2 = 23;
								continue;
							}
							goto IL_0CC7;
						case 51:
							goto IL_02E9;
						case 52:
							text2 = text3;
							num2 = 25;
							continue;
						case 53:
							goto IL_0A24;
						case 54:
							text2 = text3;
							num2 = 66;
							continue;
						case 55:
							goto IL_0C2E;
						case 56:
							num2 = 19;
							continue;
						case 57:
							goto IL_038C;
						case 58:
							if (base.Document.BuiltinDocumentProperties.Subject == null)
							{
								num2 = 52;
								continue;
							}
							text2 = base.Document.BuiltinDocumentProperties.Subject;
							num2 = 9;
							continue;
						case 59:
							if (base.Document.BuiltinDocumentProperties.Company != null)
							{
								num2 = 26;
								continue;
							}
							goto IL_0CC7;
						case 60:
							goto IL_050C;
						case 61:
							goto IL_0426;
						case 62:
							goto IL_035F;
						case 63:
							if (base.Document.BuiltinDocumentProperties.RevisionNumber != null)
							{
								num2 = 18;
								continue;
							}
							goto IL_0CC7;
						case 64:
							goto IL_0484;
						case 65:
							goto IL_05D1;
						case 66:
							goto IL_051F;
						case 67:
							goto IL_09F3;
						}
						break;
						IL_09F3:
						num2 = 14;
						continue;
						IL_0A24:
						num2 = 27;
						continue;
						IL_0C2E:
						text2 = text3;
						num2 = 17;
					}
				}
				IL_01CC:
				IL_023A:
				IL_028E:
				IL_02B5:
				IL_02E9:
				IL_030B:
				IL_035F:
				IL_038C:
				IL_03D6:
				IL_0426:
				IL_0462:
				IL_0484:
				IL_04EA:
				IL_050C:
				IL_051F:
				IL_055B:
				IL_057D:
				IL_05D1:
				goto IL_0CC7;
				IL_061B:
				if (true)
				{
				}
				IL_068E:
				IL_06B0:
				IL_09A1:
				IL_09DD:
				IL_0ACE:
				IL_0B92:
				IL_0BE4:
				IL_0BF7:
				IL_0C3C:
				IL_0C78:
				IL_0CC2:
				IL_0CC7:
				this.\u1715(text2);
				return;
			}
			}
		}

		// Token: 0x06003C0C RID: 15372 RVA: 0x00379230 File Offset: 0x00378230
		private void ᜇ()
		{
			int num = 3;
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				string text = this.ᜍ(this.NestedFieldCode);
				text = this.ᜂ(text, ClipboardData.b("h൪", num));
				List<string> list = this.ᜏ(text);
				string text2 = string.Empty;
				string text3 = string.Empty;
				try
				{
					for (;;)
					{
						text3 = this.ᜎ(list[0]);
						int num2 = 3;
						for (;;)
						{
							string text4;
							switch (num2)
							{
							case 0:
								goto IL_0107;
							case 1:
								text4 = list[2];
								goto IL_00FA;
							case 2:
								text4 = list[1];
								goto IL_00FA;
							case 3:
								if (text3 == ClipboardData.b("塨", num))
								{
									num2 = 2;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00FB;
								default:
									if (false)
									{
									}
									num2 = 4;
									continue;
								}
								break;
							case 4:
								num2 = 1;
								continue;
							}
							break;
							IL_00FB:
							num2 = 0;
							continue;
							IL_00FA:
							text2 = text4;
							goto IL_00FB;
						}
					}
					IL_0107:;
				}
				catch (Exception)
				{
					text2 = ClipboardData.b("ⱨᥪὬnͰ割啴≶\u1778ၺ፼ၾ\uf680\ued82ꖄ\ue886麗ꮊ\uee8c\ue08e\uf590\uf692떔\uf196\uf698\ue99a붜ﲞ캠춢솤캦\udda8슪슬솮킰\udfb2鮴", num);
				}
				this.ᜀ(text3, text2);
				return;
			}
			}
		}

		// Token: 0x06003C0D RID: 15373 RVA: 0x00379370 File Offset: 0x00378370
		private string ᜂ(string A_0, string A_1)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_007E;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					A_0 = A_0.Substring(A_1.Length, A_0.Length - A_1.Length).Trim();
					num = 0;
					continue;
				}
				if (!A_0.StartsWith(A_1, StringComparison.InvariantCultureIgnoreCase))
				{
					break;
				}
				num = 2;
			}
			IL_007E:
			if (true)
			{
			}
			return A_0;
		}

		// Token: 0x06003C0E RID: 15374 RVA: 0x00379408 File Offset: 0x00378408
		private List<string> ᜏ(string A_0)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				List<string> list = new List<string>();
				List<string> list2 = new List<string>(new string[]
				{
					ClipboardData.b("䑷䝹", num),
					ClipboardData.b("䙷䝹", num),
					ClipboardData.b("䑷䑹", num),
					ClipboardData.b("䕷", num),
					ClipboardData.b("䑷", num),
					ClipboardData.b("䙷", num)
				});
				string text = string.Empty;
				bool flag = false;
				List<int> list3 = this.ᜀ(list2, A_0);
				try
				{
					int num2 = 17;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							goto IL_0124;
						case 2:
							if (list.Count == 0)
							{
								num2 = 7;
								continue;
							}
							goto IL_0306;
						case 3:
						{
							if (!(A_0 != string.Empty))
							{
								num2 = 4;
								continue;
							}
							int num3 = A_0.IndexOf('\u0013');
							num2 = 22;
							continue;
						}
						case 4:
							num2 = 15;
							continue;
						case 5:
							flag = this.ᜀ(list2, ref A_0, ref text);
							num2 = 0;
							continue;
						case 6:
							if (flag)
							{
								num2 = 10;
								continue;
							}
							goto IL_0306;
						case 7:
							list.Insert(0, text);
							text = string.Empty;
							flag = false;
							num2 = 13;
							continue;
						case 8:
							goto IL_0144;
						case 9:
							if (A_0.TrimStart(new char[0]).StartsWith(ClipboardData.b("婷", num)))
							{
								num2 = 23;
								continue;
							}
							goto IL_024C;
						case 10:
							num2 = 2;
							continue;
						case 11:
							if (list.Count > 0)
							{
								num2 = 20;
								continue;
							}
							goto IL_0144;
						case 12:
							goto IL_0124;
						case 13:
							goto IL_0144;
						case 14:
						{
							int num3;
							this.ᜀ(num3, ref A_0, ref text);
							num2 = 12;
							continue;
						}
						case 15:
							goto IL_037C;
						case 16:
							if (!A_0.StartsWith(ClipboardData.b("婷", num)))
							{
								num2 = 18;
								continue;
							}
							goto IL_024C;
						case 18:
							num2 = 9;
							continue;
						case 19:
							goto IL_024C;
						case 20:
							list.Add(text);
							text = string.Empty;
							num2 = 16;
							continue;
						case 21:
							if (list.Count == 0)
							{
								num2 = 5;
								continue;
							}
							break;
						case 22:
							if (A_0.StartsWith(ClipboardData.b("婷", num)))
							{
								num2 = 14;
								continue;
							}
							this.ᜀ(list2, list, list3, flag, ref A_0, ref text);
							num2 = 1;
							continue;
						case 23:
							A_0 = A_0.TrimStart(new char[0]);
							num2 = 19;
							continue;
						}
						goto IL_011F;
						IL_0124:
						num2 = 6;
						continue;
						IL_0144:
						num2 = 21;
						continue;
						IL_01A2:
						num2 = 3;
						continue;
						IL_011F:
						goto IL_01A2;
						IL_024C:
						list.Add(A_0.Trim(new char[] { '"' }));
						A_0 = string.Empty;
						num2 = 8;
						continue;
						IL_0306:
						num2 = 11;
					}
					IL_037C:;
				}
				catch
				{
					while (list.Count < 3)
					{
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return list;
						default:
							if (false)
							{
							}
							list.Add(string.Empty);
							break;
						}
					}
				}
				return list;
			}
			}
		}

		// Token: 0x06003C0F RID: 15375 RVA: 0x003797FC File Offset: 0x003787FC
		private new void ᜀ(int A_0, ref string A_1, ref string A_2)
		{
			int num = 18;
			for (;;)
			{
				A_1 = A_1.Substring(A_1.IndexOf(ClipboardData.b("婷", num)) + 1);
				A_0 = A_1.IndexOf('\u0013');
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_0 >= 0)
						{
							num2 = 4;
							continue;
						}
						goto IL_00E1;
					case 1:
						A_2 += this.ᜀ(ref A_1);
						num2 = 2;
						continue;
					case 2:
						goto IL_00AF;
					case 3:
						if (A_0 < A_1.IndexOf(ClipboardData.b("婷", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_00E1;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00AF;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					break;
				}
			}
			IL_00AF:
			IL_00E1:
			A_2 += A_1.Substring(0, A_1.IndexOf(ClipboardData.b("婷", num))).Trim(new char[] { spr\u20E8.\u1719 });
			A_1 = A_1.Substring(A_1.IndexOf(ClipboardData.b("婷", num)) + 1).Trim(new char[] { spr\u20E8.\u1719 });
		}

		// Token: 0x06003C10 RID: 15376 RVA: 0x0037995C File Offset: 0x0037895C
		private new void ᜀ(List<string> A_0, List<string> A_1, List<int> A_2, bool A_3, ref string A_4, ref string A_5)
		{
			int num = 18;
			switch (0)
			{
			default:
				if (true)
				{
				}
				for (;;)
				{
					int num2 = 0;
					int num3 = 13;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (A_2[0] == A_4.IndexOf(A_0[num2]))
							{
								goto IL_00DD;
							}
							goto IL_021E;
						case 1:
							goto IL_0196;
						case 2:
							if (!A_3)
							{
								num3 = 3;
								continue;
							}
							goto IL_0196;
						case 3:
							num3 = 14;
							continue;
						case 4:
							return;
						case 5:
							goto IL_0078;
						case 6:
							if (A_4.Contains(A_0[num2]))
							{
								num3 = 11;
								continue;
							}
							goto IL_021E;
						case 7:
							goto IL_0078;
						case 8:
							A_5 += A_4.Substring(0, A_4.IndexOf(A_0[num2])).Trim(new char[] { spr\u20E8.\u1719 });
							A_4 = A_4.Substring(A_4.IndexOf(A_0[num2])).Trim(new char[] { spr\u20E8.\u1719 });
							num3 = 5;
							continue;
						case 9:
							if (A_1.Count != 0)
							{
								num3 = 7;
								continue;
							}
							num3 = 6;
							continue;
						case 10:
							goto IL_0093;
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00DD;
							default:
								if (false)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						case 12:
							num3 = 9;
							continue;
						case 13:
							goto IL_0093;
						case 14:
							if (A_1.Count > 0)
							{
								num3 = 1;
								continue;
							}
							return;
						case 15:
							if (num2 < A_0.Count)
							{
								num3 = 12;
								continue;
							}
							goto IL_0078;
						}
						break;
						IL_0078:
						num3 = 2;
						continue;
						IL_0093:
						num3 = 15;
						continue;
						IL_00DD:
						num3 = 8;
						continue;
						IL_0196:
						A_5 += A_4.Substring(0, A_4.IndexOf(ClipboardData.b("塷", num))).Trim(new char[] { spr\u20E8.\u1719 });
						A_4 = A_4.Substring(A_4.IndexOf(ClipboardData.b("塷", num))).Trim(new char[] { spr\u20E8.\u1719 });
						num3 = 4;
						continue;
						IL_021E:
						num2++;
						num3 = 10;
					}
				}
				return;
			}
		}

		// Token: 0x06003C11 RID: 15377 RVA: 0x00379C14 File Offset: 0x00378C14
		private new bool ᜀ(List<string> A_0, ref string A_1, ref string A_2)
		{
			int num;
			for (;;)
			{
				num = 0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00A7;
					case 1:
						if (A_1.StartsWith(A_0[num]))
						{
							num2 = 2;
							continue;
						}
						num++;
						num2 = 0;
						continue;
					case 2:
						goto IL_00A5;
					case 3:
						return false;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return false;
						default:
							if (false)
							{
							}
							if (num >= A_0.Count)
							{
								if (true)
								{
								}
								num2 = 3;
								continue;
							}
							num2 = 1;
							continue;
						}
						break;
					case 5:
						goto IL_00A7;
					}
					break;
					IL_00A7:
					num2 = 4;
				}
			}
			IL_00A5:
			A_2 += A_0[num];
			A_1 = A_1.Substring(A_1.IndexOf(A_0[num]) + A_0[num].Length).Trim();
			return true;
		}

		// Token: 0x06003C12 RID: 15378 RVA: 0x00379D10 File Offset: 0x00378D10
		private new List<int> ᜀ(List<string> A_0, string A_1)
		{
			List<int> list;
			for (;;)
			{
				list = new List<int>();
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AE;
					case 1:
						goto IL_0036;
					case 2:
						list.Add(A_1.IndexOf(A_0[num]));
						num2 = 1;
						continue;
					case 3:
						IL_00C1:
						if (num >= A_0.Count)
						{
							num2 = 6;
							continue;
						}
						num2 = 5;
						continue;
					case 4:
						goto IL_00AE;
					case 5:
						if (A_1.Contains(A_0[num]))
						{
							num2 = 2;
							continue;
						}
						goto IL_0036;
					case 6:
						goto IL_00D5;
					}
					break;
					IL_0036:
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C1;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					IL_00AE:
					if (true)
					{
					}
					num2 = 3;
				}
			}
			IL_00D5:
			list.Sort();
			return list;
		}

		// Token: 0x06003C13 RID: 15379 RVA: 0x00379DFC File Offset: 0x00378DFC
		private new string ᜀ(ref string A_0)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				string text;
				for (;;)
				{
					text = string.Empty;
					int num2 = A_0.IndexOf('\u0013');
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_01BA;
						case 1:
							goto IL_0078;
						case 2:
							goto IL_0096;
						case 3:
							return text;
						case 4:
						{
							int num4;
							if (num4 <= 0)
							{
								num3 = 9;
								continue;
							}
							text += A_0.Substring(0, A_0.IndexOf('\u0015') + 1);
							A_0 = A_0.Substring(A_0.IndexOf('\u0015') + 1);
							num3 = 6;
							continue;
						}
						case 5:
						{
							if (num2 >= A_0.IndexOf(ClipboardData.b("噳", num)))
							{
								num3 = 3;
								continue;
							}
							string text2 = A_0.Substring(0, A_0.IndexOf('\u0015') + 1);
							text += text2;
							A_0 = A_0.Substring(A_0.IndexOf('\u0015') + 1);
							string[] array = text2.Split(new char[] { '\u0013' });
							int num4 = array.Length - 2;
							num3 = 2;
							continue;
						}
						case 6:
							goto IL_0096;
						case 7:
							if (num2 >= 0)
							{
								num3 = 8;
								continue;
							}
							return text;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01BA;
							default:
								if (false)
								{
								}
								num3 = 5;
								continue;
							}
							break;
						case 9:
							num2 = A_0.IndexOf('\u0013');
							num3 = 0;
							continue;
						}
						break;
						IL_0078:
						num3 = 7;
						continue;
						IL_0096:
						num3 = 4;
						continue;
						IL_01BA:
						goto IL_0078;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06003C14 RID: 15380 RVA: 0x00379FCC File Offset: 0x00378FCC
		private string ᜎ(string A_0)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				string text3;
				for (;;)
				{
					List<string> list = new List<string>(new string[]
					{
						ClipboardData.b("坪偬", num),
						ClipboardData.b("啪偬", num),
						ClipboardData.b("坪卬", num),
						ClipboardData.b("噪", num),
						ClipboardData.b("坪", num),
						ClipboardData.b("啪", num)
					});
					string[] array = A_0.Split(list.ToArray(), StringSplitOptions.RemoveEmptyEntries);
					int num2 = 15;
					for (;;)
					{
						string text;
						string text2;
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
						{
							double num3;
							if (double.TryParse(array[1], out num3))
							{
								num2 = 24;
								continue;
							}
							goto IL_055F;
						}
						case 2:
							text = ClipboardData.b("婪", num);
							goto IL_0391;
						case 3:
						{
							double num4;
							if (!double.TryParse(array[0], out num4))
							{
								num2 = 9;
								continue;
							}
							goto IL_0475;
						}
						case 4:
							text2 = ClipboardData.b("婪", num);
							goto IL_049E;
						case 5:
							goto IL_03BF;
						case 6:
						{
							double num3;
							if (!double.TryParse(array[1], out num3))
							{
								num2 = 14;
								continue;
							}
							goto IL_04CC;
						}
						case 7:
							return text3;
						case 8:
							goto IL_023B;
						case 9:
							try
							{
								array[0] = this.ᜌ(array[0].Trim());
								goto IL_0475;
							}
							catch (Exception)
							{
								goto IL_0475;
							}
							goto IL_035D;
						case 10:
							if (!(array[0].Trim() != array[1].Trim()))
							{
								num2 = 12;
								continue;
							}
							num2 = 2;
							continue;
						case 11:
							text = ClipboardData.b("孪", num);
							goto IL_0391;
						case 12:
							num2 = 11;
							continue;
						case 13:
							if (A_0.Contains(ClipboardData.b("坪卬", num)))
							{
								num2 = 25;
								continue;
							}
							return text3;
						case 14:
							try
							{
								array[1] = this.ᜌ(array[1].Trim());
								goto IL_04CC;
							}
							catch (Exception)
							{
								goto IL_04CC;
							}
							goto IL_03BF;
						case 15:
							if (array.Length > 1)
							{
								num2 = 5;
								continue;
							}
							num2 = 23;
							continue;
						case 16:
							goto IL_0417;
						case 17:
							return text3;
						case 18:
							text2 = ClipboardData.b("孪", num);
							goto IL_049E;
						case 19:
						{
							double num4;
							if (double.TryParse(array[0], out num4))
							{
								num2 = 0;
								continue;
							}
							goto IL_055F;
						}
						case 20:
							goto IL_0417;
						case 21:
							try
							{
								num2 = 6;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										double num3;
										double num4;
										string text4;
										text3 = this.ᜀ(num4, num3, text4);
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0228;
										default:
											if (false)
											{
											}
											num2 = 4;
											continue;
										}
										break;
									}
									case 1:
										goto IL_0228;
									case 2:
									{
										List<string>.Enumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										string text4 = enumerator.Current;
										num2 = 5;
										continue;
									}
									case 3:
										goto IL_021C;
									case 4:
										goto IL_021C;
									case 5:
									{
										string text4;
										if (A_0.Contains(text4))
										{
											num2 = 0;
											continue;
										}
										break;
									}
									}
									IL_01C9:
									num2 = 2;
									continue;
									goto IL_01C9;
									IL_021C:
									num2 = 1;
								}
								IL_0228:
								return text3;
							}
							finally
							{
								List<string>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							goto IL_023B;
						case 22:
							if (A_0.Contains(ClipboardData.b("噪", num)))
							{
								num2 = 28;
								continue;
							}
							num2 = 13;
							continue;
						case 23:
							if (array.Length == 0)
							{
								num2 = 29;
								continue;
							}
							array = new string[]
							{
								array[0],
								string.Empty
							};
							num2 = 16;
							continue;
						case 24:
						{
							List<string>.Enumerator enumerator = list.GetEnumerator();
							num2 = 21;
							continue;
						}
						case 25:
							goto IL_035D;
						case 26:
							if (!(array[0].Trim() == array[1].Trim()))
							{
								num2 = 27;
								continue;
							}
							num2 = 4;
							continue;
						case 27:
							num2 = 18;
							continue;
						case 28:
							num2 = 26;
							continue;
						case 29:
							array = new string[]
							{
								string.Empty,
								string.Empty
							};
							num2 = 20;
							continue;
						case 30:
							if (true)
							{
							}
							goto IL_0417;
						case 31:
							if (array.Length > 1)
							{
								num2 = 8;
								continue;
							}
							return text3;
						}
						break;
						IL_023B:
						num2 = 3;
						continue;
						IL_035D:
						num2 = 10;
						continue;
						IL_0391:
						text3 = text;
						num2 = 17;
						continue;
						IL_03BF:
						array[0] = array[0].Trim(new char[] { '"', ' ' });
						array[1] = array[1].Trim(new char[] { '"', ' ' });
						num2 = 30;
						continue;
						IL_0417:
						text3 = ClipboardData.b("婪", num);
						num2 = 31;
						continue;
						IL_0475:
						num2 = 6;
						continue;
						IL_049E:
						text3 = text2;
						num2 = 7;
						continue;
						IL_04CC:
						num2 = 19;
						continue;
						IL_055F:
						num2 = 22;
					}
				}
				return text3;
			}
			}
		}

		// Token: 0x06003C15 RID: 15381 RVA: 0x0037A598 File Offset: 0x00379598
		private void ᜆ()
		{
			int num = 6;
			string text2;
			for (;;)
			{
				string text = this.ᜍ(this.NestedFieldCode);
				text = this.ᜂ(text, ClipboardData.b("ཫŭᵯɱᕳѵᵷ", num));
				text2 = string.Empty;
				try
				{
					text2 = this.ᜎ(text);
				}
				catch (Exception)
				{
					text2 = ClipboardData.b("⥫ᱭɯᵱٳ坵塷⽹ቻᕽ\uee7f\ued81\uf383\ue885ꢇ\ue589ﲋ꺍\uf38f\ufd91\uf093\uf395뢗ﲙ\uf39b\uec9d肟송쮣좥첧쎩\ud8ab잭\udfaf\udcb1햳\udab5隷", num);
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0066;
				}
			}
			IL_0066:
			if (true)
			{
			}
			if (false)
			{
			}
			this.\u1715(text2);
		}

		// Token: 0x06003C16 RID: 15382 RVA: 0x0037A63C File Offset: 0x0037963C
		private new string ᜀ(double A_0, double A_1, string A_2)
		{
			int num = 18;
			double num2;
			for (;;)
			{
				num2 = 0.0;
				int num3 = 34;
				for (;;)
				{
					double num4;
					double num5;
					double num6;
					double num7;
					double num8;
					double num9;
					switch (num3)
					{
					case 0:
						if (A_0 != A_1)
						{
							num3 = 13;
							continue;
						}
						goto IL_029E;
					case 1:
						goto IL_0441;
					case 2:
						if (!(A_2 == ClipboardData.b("䑷䝹", num)))
						{
							num3 = 15;
							continue;
						}
						num3 = 38;
						continue;
					case 3:
						if (!(A_2 == ClipboardData.b("䙷䝹", num)))
						{
							num3 = 29;
							continue;
						}
						num3 = 30;
						continue;
					case 4:
						if (A_0 <= A_1)
						{
							num3 = 43;
							continue;
						}
						num3 = 36;
						continue;
					case 5:
						num3 = 35;
						continue;
					case 6:
						num4 = (double)1;
						goto IL_02AF;
					case 7:
						num5 = (double)1;
						goto IL_01E5;
					case 8:
						num3 = 24;
						continue;
					case 9:
						num6 = (double)0;
						goto IL_0397;
					case 10:
						num3 = 27;
						continue;
					case 11:
						goto IL_01F2;
					case 12:
						num7 = (double)0;
						goto IL_0434;
					case 13:
						num3 = 18;
						continue;
					case 14:
						num3 = 3;
						continue;
					case 15:
						num3 = 17;
						continue;
					case 16:
						num3 = 44;
						continue;
					case 17:
						if (!(A_2 == ClipboardData.b("䙷", num)))
						{
							num3 = 14;
							continue;
						}
						num3 = 4;
						continue;
					case 18:
						num8 = (double)0;
						goto IL_0335;
					case 19:
						if (!(A_2 == ClipboardData.b("䑷䑹", num)))
						{
							num3 = 16;
							continue;
						}
						num3 = 25;
						continue;
					case 20:
						num6 = (double)1;
						goto IL_0397;
					case 21:
						goto IL_02BC;
					case 22:
						if (A_0 >= A_1)
						{
							num3 = 37;
							continue;
						}
						num3 = 20;
						continue;
					case 23:
						goto IL_03F4;
					case 24:
						if (!(A_2 == ClipboardData.b("䕷", num)))
						{
							num3 = 5;
							continue;
						}
						num3 = 0;
						continue;
					case 25:
						if (A_0 == A_1)
						{
							num3 = 31;
							continue;
						}
						num3 = 7;
						continue;
					case 26:
						num9 = (double)0;
						goto IL_03E7;
					case 27:
						num4 = (double)0;
						goto IL_02AF;
					case 28:
						goto IL_03C0;
					case 29:
						num3 = 19;
						continue;
					case 30:
						if (A_0 < A_1)
						{
							num3 = 10;
							continue;
						}
						num3 = 6;
						continue;
					case 31:
						num3 = 42;
						continue;
					case 32:
						num8 = (double)1;
						goto IL_0335;
					case 33:
						num3 = 2;
						continue;
					case 34:
						if (A_2 != null)
						{
							num3 = 8;
							continue;
						}
						goto IL_0454;
					case 35:
						if (!(A_2 == ClipboardData.b("䑷", num)))
						{
							num3 = 33;
							continue;
						}
						num3 = 22;
						continue;
					case 36:
						num9 = (double)1;
						goto IL_03E7;
					case 37:
						num3 = 9;
						continue;
					case 38:
						if (A_0 > A_1)
						{
							num3 = 41;
							continue;
						}
						if (true)
						{
						}
						num3 = 40;
						continue;
					case 39:
						goto IL_0342;
					case 40:
						num7 = (double)1;
						goto IL_0434;
					case 41:
						num3 = 12;
						continue;
					case 42:
						num5 = (double)0;
						goto IL_01E5;
					case 43:
						num3 = 26;
						continue;
					case 44:
						goto IL_012A;
					}
					break;
					IL_01E5:
					num2 = num5;
					num3 = 11;
					continue;
					IL_029E:
					num3 = 32;
					continue;
					IL_0397:
					num2 = num6;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_029E;
					default:
						if (false)
						{
						}
						num3 = 28;
						continue;
					}
					IL_02AF:
					num2 = num4;
					num3 = 21;
					continue;
					IL_0335:
					num2 = num8;
					num3 = 39;
					continue;
					IL_03E7:
					num2 = num9;
					num3 = 23;
					continue;
					IL_0434:
					num2 = num7;
					num3 = 1;
				}
			}
			IL_012A:
			IL_01F2:
			IL_02BC:
			IL_0342:
			IL_03C0:
			IL_03F4:
			IL_0441:
			IL_0454:
			return num2.ToString();
		}

		// Token: 0x06003C17 RID: 15383 RVA: 0x0037AAA4 File Offset: 0x00379AA4
		private void ᜅ()
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				string text2;
				string text3;
				for (;;)
				{
					string text = this.ᜍ(this.NestedFieldCode);
					text2 = string.Empty;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_019E;
						case 1:
							text2 = text.Substring(text.IndexOf(ClipboardData.b("⭶婸", num)));
							text2 = text2.Substring(text2.IndexOf(ClipboardData.b("啶", num)) + 1);
							text2 = text2.Remove(text2.LastIndexOf(ClipboardData.b("啶", num))).Trim();
							text = text.Remove(text.IndexOf(ClipboardData.b("⭶婸", num))).Trim();
							goto IL_0155;
						case 2:
							goto IL_0163;
						case 3:
							goto IL_00BF;
						case 4:
							if (true)
							{
							}
							if (text.StartsWith(ClipboardData.b("䩶", num)))
							{
								num2 = 3;
								continue;
							}
							goto IL_019E;
						case 5:
							if (!text.Contains(ClipboardData.b("⭶婸", num)))
							{
								goto IL_0163;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0155;
							default:
								if (false)
								{
								}
								num2 = 1;
								continue;
							}
							break;
						case 6:
							try
							{
								text3 = this.ᜌ(text);
								goto IL_01B5;
							}
							catch (Exception ex)
							{
								text3 = ex.Message;
								goto IL_01B5;
							}
							goto IL_00BF;
						}
						break;
						IL_00BF:
						text = text.Substring(1).Trim();
						num2 = 0;
						continue;
						IL_0155:
						num2 = 2;
						continue;
						IL_0163:
						num2 = 4;
						continue;
						IL_019E:
						text3 = string.Empty;
						num2 = 6;
					}
				}
				IL_01B5:
				text3 = this.ᜁ(text3, text2);
				this.\u1715(text3);
				return;
			}
			}
		}

		// Token: 0x06003C18 RID: 15384 RVA: 0x0037AC88 File Offset: 0x00379C88
		private new string ᜁ(string A_0, string A_1)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 18;
				for (;;)
				{
					int num3;
					int num5;
					double num6;
					switch (num2)
					{
					case 0:
					{
						if (A_0[num3] == '0')
						{
							num2 = 17;
							continue;
						}
						A_0 = A_0.Remove(num3, 1);
						A_1 = A_1.Remove(num3, 1);
						num3--;
						int num4;
						num4--;
						num2 = 11;
						continue;
					}
					case 1:
						if (A_0[num3] == '0')
						{
							num2 = 21;
							continue;
						}
						goto IL_01AF;
					case 2:
						num5++;
						num2 = 4;
						continue;
					case 3:
						goto IL_0136;
					case 4:
						goto IL_0219;
					case 5:
						return A_0;
					case 6:
						goto IL_0325;
					case 7:
						num2 = 1;
						continue;
					case 8:
					{
						string text = A_1.TrimEnd(new char[] { '%' });
						text = text.Replace(ClipboardData.b("乬", num), ClipboardData.b("嵬", num));
						A_0 = num6.ToString(text);
						int num4 = A_1.Length;
						num2 = 25;
						continue;
					}
					case 9:
						goto IL_01AF;
					case 10:
						if (A_1.Contains(ClipboardData.b("䡬", num)))
						{
							num2 = 13;
							continue;
						}
						return A_0;
					case 11:
						goto IL_01AA;
					case 12:
						if (A_1[num3] != '0')
						{
							num2 = 26;
							continue;
						}
						goto IL_023A;
					case 13:
						if (true)
						{
						}
						A_0 += ClipboardData.b("䡬", num);
						num2 = 5;
						continue;
					case 14:
						goto IL_036D;
					case 15:
						if (num5 < 0)
						{
							num2 = 20;
							continue;
						}
						goto IL_036D;
					case 16:
						goto IL_0136;
					case 17:
						A_0 = A_0.Remove(num3, 1);
						A_0 = A_0.Insert(num3, ClipboardData.b("䵬", num));
						num2 = 22;
						continue;
					case 19:
						if (A_0.StartsWith('('.ToString()))
						{
							num2 = 2;
							continue;
						}
						goto IL_0219;
					case 20:
						num5 = 0;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01AA;
						default:
							if (false)
							{
							}
							num2 = 14;
							continue;
						}
						break;
					case 21:
						goto IL_00EB;
					case 22:
						goto IL_023A;
					case 23:
						if (char.IsNumber(A_0[num3]))
						{
							num2 = 7;
							continue;
						}
						goto IL_00EB;
					case 24:
					{
						int num4 = A_1.IndexOf(ClipboardData.b("䍬", num));
						num2 = 6;
						continue;
					}
					case 25:
						if (A_1.Contains(ClipboardData.b("䍬", num)))
						{
							num2 = 24;
							continue;
						}
						goto IL_0325;
					case 26:
						num2 = 0;
						continue;
					case 27:
					{
						int num4;
						if (num3 >= num4)
						{
							num2 = 9;
							continue;
						}
						num2 = 23;
						continue;
					}
					}
					if (double.TryParse(A_0, out num6))
					{
						num2 = 8;
						continue;
					}
					break;
					IL_00EB:
					num2 = 12;
					continue;
					IL_0136:
					num2 = 27;
					continue;
					IL_01AF:
					num2 = 10;
					continue;
					IL_0219:
					num2 = 15;
					continue;
					IL_023A:
					num3++;
					num2 = 16;
					continue;
					IL_01AA:
					goto IL_023A;
					IL_0325:
					num5 = A_1.IndexOf(ClipboardData.b("乬", num));
					num2 = 19;
					continue;
					IL_036D:
					num3 = num5;
					num2 = 3;
				}
				return A_0;
			}
			}
		}

		// Token: 0x06003C19 RID: 15385 RVA: 0x0037B070 File Offset: 0x0037A070
		private string ᜍ(string A_0)
		{
			int num = 12;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0.Contains(ClipboardData.b("\u2e71平噵㕷ό\u0e7b\u197d\ue57f\ue481\ueb83\uf485\ue587\ueb89\uf88b", num)))
					{
						num2 = 5;
						continue;
					}
					goto IL_0109;
				case 1:
					goto IL_00AB;
				case 2:
					A_0 = A_0.Remove(A_0.IndexOf(ClipboardData.b("\u2e71平噵㕷㽹\u2e7b㥽앿쒁쮃풅얇쮉\ud88b", num))).Trim();
					num2 = 3;
					continue;
				case 3:
					goto IL_0107;
				case 4:
					if (true)
					{
					}
					break;
				case 5:
					goto IL_00D9;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00D9:
					A_0 = A_0.Remove(A_0.IndexOf(ClipboardData.b("\u2e71平噵㕷ό\u0e7b\u197d\ue57f\ue481\ueb83\uf485\ue587\ueb89\uf88b", num))).Trim();
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					if (A_0.Contains(ClipboardData.b("\u2e71平噵㕷㽹\u2e7b㥽앿쒁쮃풅얇쮉\ud88b", num)))
					{
						num2 = 2;
					}
					else
					{
						num2 = 0;
					}
					break;
				}
			}
			IL_00AB:
			IL_0107:
			IL_0109:
			return A_0.Trim();
		}

		// Token: 0x06003C1A RID: 15386 RVA: 0x0037B18C File Offset: 0x0037A18C
		private string ᜌ(string A_0)
		{
			int num = 10;
			int num2 = 11;
			double num3;
			for (;;)
			{
				string text;
				switch (num2)
				{
				case 0:
					num3 = this.ᜋ(A_0);
					num2 = 7;
					continue;
				case 1:
				{
					Bookmark bookmark;
					if (bookmark != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0125;
				}
				case 2:
					goto IL_0170;
				case 3:
					goto IL_015C;
				case 4:
				{
					if (this.ᜈ(A_0))
					{
						num2 = 6;
						continue;
					}
					if (true)
					{
					}
					Bookmark bookmark = base.Document.Bookmarks.FindByName(A_0);
					num2 = 1;
					continue;
				}
				case 5:
					text = string.Empty;
					num2 = 8;
					continue;
				case 6:
					num3 = this.ᜇ(A_0);
					num2 = 9;
					continue;
				case 7:
					goto IL_0157;
				case 8:
				{
					Bookmark bookmark;
					if (bookmark.BookmarkStart.OwnerParagraph == bookmark.BookmarkEnd.OwnerParagraph)
					{
						num2 = 10;
						continue;
					}
					goto IL_015C;
				}
				case 9:
					goto IL_01C7;
				case 10:
				{
					Bookmark bookmark;
					text = bookmark.BookmarkStart.OwnerParagraph.Text.Substring(bookmark.BookmarkStart.EndPos, bookmark.BookmarkEnd.EndPos - bookmark.BookmarkStart.EndPos);
					num2 = 3;
					continue;
				}
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01CC;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (this.ᜉ(A_0.ToLower()))
				{
					num2 = 0;
					continue;
				}
				num2 = 4;
				continue;
				IL_015C:
				double.TryParse(text, out num3);
				num2 = 2;
			}
			IL_0125:
			throw new Exception(ClipboardData.b("兯❱\u1a73ትᵷᱹᕻၽ\ue57f\ue681ꒃ쒅\ue787\ue589\ue78b\ue38d\uf18f\ue091ﾓ몕뢗", num) + A_0.ToUpper());
			IL_0157:
			IL_0170:
			IL_01C7:
			IL_01CC:
			return num3.ToString();
		}

		// Token: 0x06003C1B RID: 15387 RVA: 0x0037B36C File Offset: 0x0037A36C
		private double ᜋ(string A_0)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				string text;
				double num3;
				for (;;)
				{
					text = A_0.ToLower();
					int num2 = 9;
					for (;;)
					{
						List<double> list;
						double num4;
						switch (num2)
						{
						case 0:
							return num3;
						case 1:
							if (A_0.IndexOf('(') + 1 < A_0.LastIndexOf(')'))
							{
								num2 = 17;
								continue;
							}
							num2 = 39;
							continue;
						case 2:
							goto IL_05A0;
						case 3:
							goto IL_0546;
						case 4:
							return num3;
						case 5:
						{
							string text2;
							if ((text2 = text) != null)
							{
								num2 = 10;
								continue;
							}
							goto IL_03FA;
						}
						case 6:
							text = A_0.Remove(A_0.IndexOf('(')).ToLower().Trim();
							num2 = 36;
							continue;
						case 7:
							num2 = 37;
							continue;
						case 8:
							goto IL_055F;
						case 9:
							if (A_0.Contains('('.ToString()))
							{
								num2 = 6;
								continue;
							}
							goto IL_06E1;
						case 10:
							num2 = 11;
							continue;
						case 11:
							if (spr᧓.ᜮ == null)
							{
								num2 = 32;
								continue;
							}
							goto IL_0607;
						case 12:
							goto IL_01EA;
						case 13:
							num4 = list[1];
							goto IL_0757;
						case 14:
							if (!(text == ClipboardData.b("ᙯ፱ᡳյᵷ", num)))
							{
								num2 = 19;
								continue;
							}
							goto IL_0153;
						case 15:
							return num3;
						case 16:
							return num3;
						case 17:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0738;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								list = this.ᜆ(A_0.Substring(A_0.IndexOf('(') + 1, A_0.LastIndexOf(')') - A_0.IndexOf('(') - 1));
								num2 = 24;
								continue;
							}
							break;
						case 18:
							goto IL_0221;
						case 19:
							goto IL_01C2;
						case 20:
							return num3;
						case 21:
							goto IL_018F;
						case 22:
							goto IL_0127;
						case 23:
						{
							int num5;
							switch (num5)
							{
							case 0:
								num3 = this.ᜅ(list);
								num2 = 41;
								continue;
							case 1:
								num3 = this.ᜄ(list);
								num2 = 34;
								continue;
							case 2:
								num3 = this.ᜃ(list);
								num2 = 8;
								continue;
							case 3:
								num3 = this.ᜀ(list[0], list[1]);
								num2 = 0;
								continue;
							case 4:
								num3 = this.ᜂ(list[0]);
								num2 = 4;
								continue;
							case 5:
								goto IL_0738;
							case 6:
								num3 = this.ᜀ(list[0], (int)list[1]);
								num2 = 31;
								continue;
							case 7:
								num3 = this.ᜁ(list[0]);
								num2 = 18;
								continue;
							case 8:
								num3 = this.ᜂ(list);
								num2 = 20;
								continue;
							case 9:
								num3 = this.ᜊ(list[0].ToString());
								num2 = 2;
								continue;
							case 10:
								num3 = this.ᜁ((int)list[0], (int)list[1]);
								num2 = 12;
								continue;
							case 11:
								num3 = this.ᜀ((int)list[0], (int)list[1]);
								num2 = 22;
								continue;
							case 12:
								num3 = this.ᜀ((int)list[0]);
								num2 = 28;
								continue;
							case 13:
								num3 = this.ᜀ(list);
								num2 = 3;
								continue;
							case 14:
								num3 = this.ᜁ(list);
								num2 = 16;
								continue;
							case 15:
								num3 = 1.0;
								num2 = 29;
								continue;
							case 16:
								num3 = 0.0;
								num2 = 21;
								continue;
							case 17:
								num2 = 40;
								continue;
							default:
								num2 = 33;
								continue;
							}
							break;
						}
						case 24:
							goto IL_0153;
						case 25:
						{
							string text2;
							int num5;
							if (spr᧓.ᜮ.TryGetValue(text2, out num5))
							{
								num2 = 35;
								continue;
							}
							goto IL_03FA;
						}
						case 26:
							num2 = 14;
							continue;
						case 27:
							goto IL_0607;
						case 28:
							return num3;
						case 29:
							return num3;
						case 30:
							goto IL_05B1;
						case 31:
							goto IL_014E;
						case 32:
							spr᧓.ᜮ = new Dictionary<string, int>(18)
							{
								{
									ClipboardData.b("oq\u1b73ት൷\u1979ࡻ", num),
									0
								},
								{
									ClipboardData.b("\u036fݱᥳ", num),
									1
								},
								{
									ClipboardData.b("ᅯѱᅳѵ\u1977ᵹ\u197b", num),
									2
								},
								{
									ClipboardData.b("ᵯᵱ\u1073", num),
									3
								},
								{
									ClipboardData.b("ᅯ\u1071ݳ", num),
									4
								},
								{
									ClipboardData.b("\u196fᱱs", num),
									5
								},
								{
									ClipboardData.b("ɯᵱųᡵᱷ", num),
									6
								},
								{
									ClipboardData.b("\u036f\u1b71፳ᡵ", num),
									7
								},
								{
									ClipboardData.b("፯ᵱųᡵ౷", num),
									8
								},
								{
									ClipboardData.b("ᑯ\u1771ታήᙷό\u187b", num),
									9
								},
								{
									ClipboardData.b("Ὧq", num),
									10
								},
								{
									ClipboardData.b("ᅯᱱ\u1073", num),
									11
								},
								{
									ClipboardData.b("ṯᵱs", num),
									12
								},
								{
									ClipboardData.b("ᵯ፱\u0c73", num),
									13
								},
								{
									ClipboardData.b("ᵯ\u1b71\u1a73", num),
									14
								},
								{
									ClipboardData.b("ѯqų፵", num),
									15
								},
								{
									ClipboardData.b("ᙯ፱ᡳյᵷ", num),
									16
								},
								{
									ClipboardData.b("\u196fᑱ", num),
									17
								}
							};
							num2 = 27;
							continue;
						case 33:
							num2 = 30;
							continue;
						case 34:
							goto IL_0436;
						case 35:
							num2 = 23;
							continue;
						case 36:
							goto IL_06E1;
						case 37:
							num4 = list[2];
							goto IL_0757;
						case 38:
							return num3;
						case 39:
							if (!(text == ClipboardData.b("ѯqų፵", num)))
							{
								num2 = 26;
								continue;
							}
							goto IL_0153;
						case 40:
							if (list[0] != 1.0)
							{
								num2 = 7;
								continue;
							}
							num2 = 13;
							continue;
						case 41:
							goto IL_0578;
						}
						break;
						IL_0153:
						num2 = 5;
						continue;
						IL_0607:
						num2 = 25;
						continue;
						IL_06E1:
						list = new List<double>();
						num2 = 1;
						continue;
						IL_0738:
						num3 = this.ᜀ(list[0]);
						num2 = 15;
						continue;
						IL_0757:
						num3 = num4;
						num2 = 38;
					}
				}
				IL_0127:
				IL_014E:
				IL_018F:
				return num3;
				IL_01C2:
				throw new Exception(ClipboardData.b("兯ⅱ൳ᡵ౷᭹ѻ幽앿\uf081\uf683\ue985慎ꚉ겋", num) + ')');
				IL_01EA:
				IL_0221:
				return num3;
				IL_03FA:
				throw new NotSupportedException(ClipboardData.b("⑯\u1a71ᅳ噵\u1777\u0a79\u197b౽\ue17f\uf681\ued83\ue985\ue687", num) + text + ClipboardData.b("\u196fű味ᡵ\u1777\u0e79屻ൽ\uf57f\uf281\uf483\ue985慎ﺉ\ue98b\uea8d뺏", num));
				IL_0436:
				IL_0546:
				IL_055F:
				IL_0578:
				IL_05A0:
				return num3;
				IL_05B1:
				goto IL_03FA;
			}
			}
		}

		// Token: 0x06003C1C RID: 15388 RVA: 0x0037BB18 File Offset: 0x0037AB18
		private double ᜅ(List<double> A_0)
		{
			double num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					num = 1.0;
					int num2 = 0;
					int num3 = 1;
					for (;;)
					{
						if (true)
						{
						}
						switch (num3)
						{
						case 0:
							return num;
						case 1:
							goto IL_005C;
						case 2:
							if (num2 >= A_0.Count)
							{
								num3 = 0;
								continue;
							}
							num *= A_0[num2];
							num2++;
							num3 = 3;
							continue;
						case 3:
							goto IL_005C;
						}
						break;
						IL_005C:
						num3 = 2;
					}
				}
				break;
			}
			return num;
		}

		// Token: 0x06003C1D RID: 15389 RVA: 0x0037BBB8 File Offset: 0x0037ABB8
		private new double ᜄ(List<double> A_0)
		{
			double num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					num = 0.0;
					int num2 = 0;
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							return num;
						case 1:
							goto IL_004A;
						case 2:
							goto IL_004A;
						case 3:
							if (num2 >= A_0.Count)
							{
								num3 = 0;
								continue;
							}
							num += A_0[num2];
							num2++;
							num3 = 2;
							continue;
						}
						break;
						IL_004A:
						if (true)
						{
						}
						num3 = 3;
					}
				}
				break;
			}
			return num;
		}

		// Token: 0x06003C1E RID: 15390 RVA: 0x0037BC58 File Offset: 0x0037AC58
		private new double ᜃ(List<double> A_0)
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
			return this.ᜄ(A_0) / (double)A_0.Count;
		}

		// Token: 0x06003C1F RID: 15391 RVA: 0x0037BCA4 File Offset: 0x0037ACA4
		private new double ᜀ(double A_0, double A_1)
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
			return A_0 % A_1;
		}

		// Token: 0x06003C20 RID: 15392 RVA: 0x0037BCE4 File Offset: 0x0037ACE4
		private double ᜂ(double A_0)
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
			return Math.Abs(A_0);
		}

		// Token: 0x06003C21 RID: 15393 RVA: 0x0037BD28 File Offset: 0x0037AD28
		private new double ᜀ(double A_0, int A_1)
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
			return Math.Round(A_0, A_1);
		}

		// Token: 0x06003C22 RID: 15394 RVA: 0x0037BD6C File Offset: 0x0037AD6C
		private double ᜂ(List<double> A_0)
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
			return (double)(A_0.Count - 1);
		}

		// Token: 0x06003C23 RID: 15395 RVA: 0x0037BDB0 File Offset: 0x0037ADB0
		private new double ᜁ(double A_0)
		{
			if (A_0 >= 0.0)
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
					return 1.0;
				}
			}
			if (true)
			{
			}
			return 0.0;
		}

		// Token: 0x06003C24 RID: 15396 RVA: 0x0037BE0C File Offset: 0x0037AE0C
		private new double ᜁ(List<double> A_0)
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
			A_0.Sort();
			return A_0[0];
		}

		// Token: 0x06003C25 RID: 15397 RVA: 0x0037BE54 File Offset: 0x0037AE54
		private new double ᜀ(List<double> A_0)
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
			A_0.Sort();
			return A_0[A_0.Count - 1];
		}

		// Token: 0x06003C26 RID: 15398 RVA: 0x0037BEA4 File Offset: 0x0037AEA4
		private new double ᜀ(double A_0)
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
			return Math.Floor(A_0);
		}

		// Token: 0x06003C27 RID: 15399 RVA: 0x0037BEE8 File Offset: 0x0037AEE8
		private double ᜊ(string A_0)
		{
			double num;
			if (!double.TryParse(A_0, out num))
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
					return 0.0;
				}
			}
			return 1.0;
		}

		// Token: 0x06003C28 RID: 15400 RVA: 0x0037BF44 File Offset: 0x0037AF44
		private new double ᜁ(int A_0, int A_1)
		{
			if (true)
			{
			}
			if ((A_0 | A_1) != 0)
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
					return 1.0;
				}
			}
			return 0.0;
		}

		// Token: 0x06003C29 RID: 15401 RVA: 0x0037BF9C File Offset: 0x0037AF9C
		private new double ᜀ(int A_0, int A_1)
		{
			if ((A_0 & A_1) != 0)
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
					return 1.0;
				}
			}
			if (true)
			{
			}
			return 0.0;
		}

		// Token: 0x06003C2A RID: 15402 RVA: 0x0037BFF4 File Offset: 0x0037AFF4
		private new double ᜀ(int A_0)
		{
			if (true)
			{
			}
			if (A_0 != 0)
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
					return 0.0;
				}
			}
			return 1.0;
		}

		// Token: 0x06003C2B RID: 15403 RVA: 0x0037C048 File Offset: 0x0037B048
		private bool ᜉ(string A_0)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				List<string> list = new List<string>(new string[]
				{
					ClipboardData.b("ᱫᱭὯᙱųᕵ౷", num),
					ClipboardData.b("Ὣ\u1b6dᵯ", num),
					ClipboardData.b("൫ᡭᕯqᕳᅵᵷ", num),
					ClipboardData.b("ūŭᑯ", num),
					ClipboardData.b("൫౭\u036f", num),
					ClipboardData.b("իmѯ", num),
					ClipboardData.b("ṫŭկᱱ\u1073", num),
					ClipboardData.b("Ὣݭᝯᱱ", num),
					ClipboardData.b("ཫŭկᱱs", num),
					ClipboardData.b("\u086b୭ᙯ\u1b71\u1a73፵ᱷ", num),
					ClipboardData.b("\u036bᱭ", num),
					ClipboardData.b("൫mᑯ", num),
					ClipboardData.b("ɫŭѯ", num),
					ClipboardData.b("ū\u0f6d\u086f", num),
					ClipboardData.b("ūݭṯ", num),
					ClipboardData.b("ᡫᱭկ\u1771", num),
					ClipboardData.b("੫\u0f6dᱯűᅳ", num),
					ClipboardData.b("ի\u086d", num)
				});
				bool flag = false;
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0222;
						case 1:
							goto IL_0216;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 3;
								continue;
							}
							string text = enumerator.Current;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 6;
								continue;
							}
							break;
						}
						case 3:
							goto IL_0216;
						case 5:
							flag = true;
							num2 = 1;
							continue;
						case 6:
						{
							string text;
							if (A_0.StartsWith(text))
							{
								num2 = 5;
								continue;
							}
							break;
						}
						}
						IL_01E6:
						num2 = 2;
						continue;
						IL_01A3:
						goto IL_01E6;
						goto IL_01A3;
						IL_0216:
						num2 = 0;
					}
					IL_0222:;
				}
				return flag;
			}
			}
		}

		// Token: 0x06003C2C RID: 15404 RVA: 0x0037C2A4 File Offset: 0x0037B2A4
		private bool ᜈ(string A_0)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				List<string> list = new List<string>(new string[]
				{
					ClipboardData.b("䝫", num),
					ClipboardData.b("䅫", num),
					ClipboardData.b("䙫", num),
					ClipboardData.b("䍫", num),
					ClipboardData.b("䥫", num),
					ClipboardData.b("㉫", num),
					ClipboardData.b("八", num),
					ClipboardData.b("偫", num),
					ClipboardData.b("偫卭", num),
					ClipboardData.b("剫", num),
					ClipboardData.b("剫卭", num),
					ClipboardData.b("偫偭", num)
				});
				bool flag = false;
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_01AA;
						case 1:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							string text = enumerator.Current;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						}
						case 3:
						{
							if (true)
							{
							}
							string text;
							if (A_0.Contains(text))
							{
								num2 = 6;
								continue;
							}
							break;
						}
						case 4:
							goto IL_01AA;
						case 5:
							goto IL_01B6;
						case 6:
							flag = true;
							num2 = 4;
							continue;
						}
						IL_017A:
						num2 = 1;
						continue;
						IL_012F:
						goto IL_017A;
						goto IL_012F;
						IL_01AA:
						num2 = 5;
					}
					IL_01B6:;
				}
				return flag;
			}
			}
		}

		// Token: 0x06003C2D RID: 15405 RVA: 0x0037C494 File Offset: 0x0037B494
		private double ᜇ(string A_0)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				List<string> list = new List<string>(new string[]
				{
					ClipboardData.b("䕷", num),
					ClipboardData.b("䑷", num),
					ClipboardData.b("䑷䝹", num),
					ClipboardData.b("䙷", num),
					ClipboardData.b("䙷䝹", num),
					ClipboardData.b("䑷䑹", num),
					ClipboardData.b("♷", num),
					ClipboardData.b("嵷", num),
					ClipboardData.b("坷", num),
					ClipboardData.b("剷", num),
					ClipboardData.b("啷", num),
					ClipboardData.b("卷", num)
				});
				List<string> list2 = this.ᜀ(A_0, list);
				using (List<string>.Enumerator enumerator = list.GetEnumerator())
				{
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0191:
						if (!enumerator.MoveNext())
						{
							num2 = 0;
						}
						else
						{
							string text = enumerator.Current;
							this.ᜀ(ref list2, text);
							num2 = 2;
						}
						break;
					default:
						if (false)
						{
						}
						num2 = 1;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 3;
							continue;
						case 3:
							goto IL_01AE;
						case 4:
							goto IL_0191;
						}
						IL_0188:
						num2 = 4;
						continue;
						goto IL_0188;
					}
					IL_01AE:;
				}
				return double.Parse(list2[0]);
			}
			}
		}

		// Token: 0x06003C2E RID: 15406 RVA: 0x0037C688 File Offset: 0x0037B688
		private new void ᜀ(ref List<string> A_0, string A_1)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				int num2 = 30;
				for (;;)
				{
					double num3;
					double num4;
					int num5;
					double num6;
					double num7;
					double num8;
					double num9;
					double num10;
					switch (num2)
					{
					case 0:
						num2 = 46;
						continue;
					case 1:
						num2 = 8;
						continue;
					case 2:
						goto IL_071D;
					case 3:
						goto IL_041C;
					case 4:
						goto IL_041C;
					case 5:
						goto IL_041C;
					case 6:
						goto IL_041C;
					case 7:
						num3 = (double)0;
						goto IL_0606;
					case 8:
						num4 = (double)0;
						goto IL_0192;
					case 9:
						goto IL_041C;
					case 10:
						if (double.Parse(A_0[num5 - 1]) < double.Parse(A_0[num5 + 1]))
						{
							num2 = 18;
							continue;
						}
						num2 = 37;
						continue;
					case 11:
						return;
					case 13:
						if (double.Parse(A_0[num5 - 1]) >= double.Parse(A_0[num5 + 1]))
						{
							num2 = 21;
							continue;
						}
						num2 = 40;
						continue;
					case 14:
						num6 = (double)1;
						goto IL_0570;
					case 15:
						if (true)
						{
						}
						if (double.Parse(A_0[num5 - 1]) == double.Parse(A_0[num5 + 1]))
						{
							num2 = 1;
							continue;
						}
						num2 = 45;
						continue;
					case 16:
						num2 = 19;
						continue;
					case 17:
						goto IL_041C;
					case 18:
						num2 = 20;
						continue;
					case 19:
						num6 = (double)0;
						goto IL_0570;
					case 20:
						num7 = (double)0;
						goto IL_0541;
					case 21:
						num2 = 32;
						continue;
					case 22:
						goto IL_041C;
					case 23:
						if (double.Parse(A_0[num5 - 1]) != double.Parse(A_0[num5 + 1]))
						{
							num2 = 41;
							continue;
						}
						num2 = 24;
						continue;
					case 24:
						num3 = (double)1;
						goto IL_0606;
					case 25:
						if (double.Parse(A_0[num5 - 1]) <= double.Parse(A_0[num5 + 1]))
						{
							num2 = 16;
							continue;
						}
						num2 = 14;
						continue;
					case 26:
						goto IL_041C;
					case 27:
						if (A_1 != null)
						{
							num2 = 31;
							continue;
						}
						goto IL_041C;
					case 28:
						num2 = 38;
						continue;
					case 29:
						num8 = (double)1;
						goto IL_069E;
					case 31:
						num2 = 39;
						continue;
					case 32:
						num9 = (double)0;
						goto IL_0312;
					case 33:
						if (!A_0.Contains(A_1))
						{
							num2 = 11;
							continue;
						}
						num5 = A_0.LastIndexOf(A_1);
						num10 = 0.0;
						num2 = 27;
						continue;
					case 34:
					{
						int num11;
						if (spr᧓.ᜯ.TryGetValue(A_1, out num11))
						{
							num2 = 47;
							continue;
						}
						goto IL_041C;
					}
					case 35:
						goto IL_041C;
					case 36:
						goto IL_041C;
					case 37:
						num7 = (double)1;
						goto IL_0541;
					case 38:
						goto IL_041C;
					case 39:
						if (spr᧓.ᜯ == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_05C3;
					case 40:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_071D;
						default:
							if (false)
							{
							}
							num9 = (double)1;
							goto IL_0312;
						}
						break;
					case 41:
						num2 = 7;
						continue;
					case 42:
					{
						int num11;
						switch (num11)
						{
						case 0:
							num10 = double.Parse(A_0[num5 - 1]) + double.Parse(A_0[num5 + 1]);
							num2 = 3;
							continue;
						case 1:
							num10 = double.Parse(A_0[num5 - 1]) - double.Parse(A_0[num5 + 1]);
							num2 = 5;
							continue;
						case 2:
							num10 = double.Parse(A_0[num5 - 1]) * double.Parse(A_0[num5 + 1]);
							num2 = 17;
							continue;
						case 3:
							num10 = double.Parse(A_0[num5 - 1]) / double.Parse(A_0[num5 + 1]);
							num2 = 6;
							continue;
						case 4:
							num10 = double.Parse(A_0[num5 - 1]) % double.Parse(A_0[num5 + 1]);
							num2 = 26;
							continue;
						case 5:
							num10 = Math.Pow(double.Parse(A_0[num5 - 1]), double.Parse(A_0[num5 + 1]));
							num2 = 43;
							continue;
						case 6:
							num2 = 23;
							continue;
						case 7:
							num2 = 13;
							continue;
						case 8:
							num2 = 44;
							continue;
						case 9:
							num2 = 25;
							continue;
						case 10:
							num2 = 10;
							continue;
						case 11:
							num2 = 15;
							continue;
						default:
							num2 = 28;
							continue;
						}
						break;
					}
					case 43:
						goto IL_041C;
					case 44:
						if (double.Parse(A_0[num5 - 1]) > double.Parse(A_0[num5 + 1]))
						{
							num2 = 0;
							continue;
						}
						num2 = 29;
						continue;
					case 45:
						num4 = (double)1;
						goto IL_0192;
					case 46:
						num8 = (double)0;
						goto IL_069E;
					case 47:
						num2 = 42;
						continue;
					case 48:
						goto IL_05C3;
					case 49:
						goto IL_041C;
					}
					goto IL_00F4;
					IL_0192:
					num10 = num4;
					num2 = 35;
					continue;
					IL_0312:
					num10 = num9;
					num2 = 9;
					continue;
					IL_041C:
					A_0.RemoveAt(num5 + 1);
					A_0.RemoveAt(num5);
					A_0.RemoveAt(num5 - 1);
					A_0.Insert(num5 - 1, num10.ToString());
					num2 = 12;
					continue;
					IL_0497:
					num2 = 33;
					continue;
					IL_00F4:
					goto IL_0497;
					IL_0541:
					num10 = num7;
					num2 = 49;
					continue;
					IL_0570:
					num10 = num6;
					num2 = 22;
					continue;
					IL_05C3:
					num2 = 34;
					continue;
					IL_0606:
					num10 = num3;
					num2 = 36;
					continue;
					IL_069E:
					num10 = num8;
					num2 = 4;
					continue;
					IL_071D:
					spr᧓.ᜯ = new Dictionary<string, int>(12)
					{
						{
							ClipboardData.b("䁪", num),
							0
						},
						{
							ClipboardData.b("䙪", num),
							1
						},
						{
							ClipboardData.b("䅪", num),
							2
						},
						{
							ClipboardData.b("䑪", num),
							3
						},
						{
							ClipboardData.b("乪", num),
							4
						},
						{
							ClipboardData.b("㕪", num),
							5
						},
						{
							ClipboardData.b("噪", num),
							6
						},
						{
							ClipboardData.b("坪", num),
							7
						},
						{
							ClipboardData.b("坪偬", num),
							8
						},
						{
							ClipboardData.b("啪", num),
							9
						},
						{
							ClipboardData.b("啪偬", num),
							10
						},
						{
							ClipboardData.b("坪卬", num),
							11
						}
					};
					num2 = 48;
				}
				return;
			}
			}
		}

		// Token: 0x06003C2F RID: 15407 RVA: 0x0037CE20 File Offset: 0x0037BE20
		private new List<string> ᜀ(string A_0, List<string> A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				List<string> list;
				string text;
				for (;;)
				{
					list = new List<string>();
					int num2 = 0;
					text = string.Empty;
					string text2 = string.Empty;
					int num3 = 0;
					int num4 = 20;
					for (;;)
					{
						char c2;
						switch (num4)
						{
						case 0:
							if (num2 <= 1)
							{
								num4 = 38;
								continue;
							}
							goto IL_023B;
						case 1:
							if (A_0[num3] == ')')
							{
								num4 = 14;
								continue;
							}
							goto IL_031B;
						case 2:
							if (A_0[num3] == '(')
							{
								num4 = 47;
								continue;
							}
							goto IL_04FE;
						case 3:
							if (A_0[num3] != ')')
							{
								num4 = 11;
								continue;
							}
							goto IL_04D5;
						case 4:
							return list;
						case 5:
							if (num3 >= A_0.Length)
							{
								num4 = 4;
								continue;
							}
							text2 = string.Empty;
							num4 = 49;
							continue;
						case 6:
							if (num2 != 0)
							{
								num4 = 32;
								continue;
							}
							goto IL_0587;
						case 7:
							text2 = A_0[num3].ToString();
							num4 = 41;
							continue;
						case 8:
						{
							char c = A_0[num3 + 1];
							num4 = 22;
							continue;
						}
						case 9:
							goto IL_03B6;
						case 10:
							if (c2.ToString() == ClipboardData.b("塥", num))
							{
								num4 = 9;
								continue;
							}
							goto IL_038A;
						case 11:
							text += A_0[num3];
							num4 = 28;
							continue;
						case 12:
							num4 = 45;
							continue;
						case 13:
						{
							if (true)
							{
							}
							double num5;
							if (double.TryParse(text, out num5))
							{
								num4 = 52;
								continue;
							}
							goto IL_0492;
						}
						case 14:
							num2--;
							num4 = 51;
							continue;
						case 15:
							goto IL_02F1;
						case 16:
							num4 = 42;
							continue;
						case 17:
							if (A_0[num3] != ')')
							{
								num4 = 23;
								continue;
							}
							goto IL_0672;
						case 18:
							goto IL_038A;
						case 19:
							num4 = 6;
							continue;
						case 20:
							goto IL_02F1;
						case 21:
							num4 = 3;
							continue;
						case 22:
						{
							char c;
							if (!(c.ToString() == ClipboardData.b("孥", num)))
							{
								num4 = 25;
								continue;
							}
							goto IL_03B6;
						}
						case 23:
							goto IL_023B;
						case 24:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01CA;
							default:
								if (false)
								{
								}
								num4 = 17;
								continue;
							}
							break;
						case 25:
							goto IL_01CA;
						case 26:
						{
							double num5;
							list.Add(num5.ToString());
							text = string.Empty;
							num4 = 53;
							continue;
						}
						case 27:
							if (num3 == A_0.Length - 1)
							{
								num4 = 33;
								continue;
							}
							num4 = 2;
							continue;
						case 28:
							goto IL_04D5;
						case 29:
							if (num3 != A_0.Length - 1)
							{
								num4 = 12;
								continue;
							}
							goto IL_0672;
						case 30:
							goto IL_031B;
						case 31:
							if (num3 == A_0.Length - 1)
							{
								num4 = 21;
								continue;
							}
							goto IL_04D5;
						case 32:
							goto IL_0466;
						case 33:
							goto IL_0587;
						case 34:
							if (A_0[num3] == '(')
							{
								num4 = 48;
								continue;
							}
							num4 = 1;
							continue;
						case 35:
							goto IL_0672;
						case 36:
							if (A_0[num3] == ')')
							{
								num4 = 16;
								continue;
							}
							goto IL_03F6;
						case 37:
							if (A_0[num3] != '(')
							{
								num4 = 24;
								continue;
							}
							goto IL_0672;
						case 38:
							goto IL_04FE;
						case 39:
							goto IL_03F6;
						case 40:
							if (A_1.Contains(text2))
							{
								num4 = 19;
								continue;
							}
							goto IL_0466;
						case 41:
							if (num3 != A_0.Length - 1)
							{
								num4 = 8;
								continue;
							}
							goto IL_038A;
						case 42:
							if (num2 <= 0)
							{
								num4 = 39;
								continue;
							}
							goto IL_023B;
						case 43:
							goto IL_0672;
						case 44:
						{
							double num5;
							if (double.TryParse(text, out num5))
							{
								num4 = 26;
								continue;
							}
							text = this.ᜌ(text);
							num4 = 13;
							continue;
						}
						case 45:
							if (A_1.Contains(text2))
							{
								num4 = 46;
								continue;
							}
							goto IL_0672;
						case 46:
							list.Add(text2.Trim());
							num4 = 43;
							continue;
						case 47:
							num4 = 0;
							continue;
						case 48:
							num2++;
							num4 = 30;
							continue;
						case 49:
							if (A_1.Contains(A_0[num3].ToString()))
							{
								num4 = 7;
								continue;
							}
							goto IL_038A;
						case 50:
							goto IL_05B8;
						case 51:
							goto IL_031B;
						case 52:
						{
							double num5;
							list.Add(num5.ToString());
							text = string.Empty;
							num4 = 50;
							continue;
						}
						case 53:
							goto IL_05B8;
						}
						break;
						IL_01CA:
						c2 = A_0[num3 + 1];
						num4 = 10;
						continue;
						IL_023B:
						text += A_0[num3];
						num4 = 35;
						continue;
						IL_02F1:
						num4 = 5;
						continue;
						IL_031B:
						num4 = 40;
						continue;
						IL_038A:
						num4 = 31;
						continue;
						IL_03B6:
						text2 += A_0[num3++].ToString();
						num4 = 18;
						continue;
						IL_03F6:
						num4 = 37;
						continue;
						IL_0466:
						num4 = 27;
						continue;
						IL_04D5:
						num4 = 34;
						continue;
						IL_04FE:
						num4 = 36;
						continue;
						IL_0587:
						text = text.Trim();
						num4 = 44;
						continue;
						IL_05B8:
						num4 = 29;
						continue;
						IL_0672:
						num3++;
						num4 = 15;
					}
				}
				return list;
				IL_0492:
				throw new Exception(ClipboardData.b("䝥㭧፩ɫ\u1a6dᅯ\u0a71味㍵\u0a77ࡹ፻౽걿ꊁ", num) + text);
			}
			}
		}

		// Token: 0x06003C30 RID: 15408 RVA: 0x0037D4B8 File Offset: 0x0037C4B8
		private List<double> ᜆ(string A_0)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					List<double> list = new List<double>();
					int num2 = 0;
					text = string.Empty;
					int num3 = 0;
					int num4 = 24;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (true)
							{
							}
							goto IL_00DB;
						case 1:
							num2--;
							num4 = 7;
							continue;
						case 2:
						{
							double num5;
							if (double.TryParse(text, out num5))
							{
								num4 = 15;
								continue;
							}
							text = this.ᜌ(text);
							num4 = 13;
							continue;
						}
						case 3:
							goto IL_01A5;
						case 4:
							if (A_0[num3] == ',')
							{
								num4 = 25;
								continue;
							}
							goto IL_02D2;
						case 5:
							goto IL_01A5;
						case 6:
							goto IL_01A5;
						case 7:
							goto IL_02AA;
						case 8:
							if (A_0[num3] == ')')
							{
								num4 = 1;
								continue;
							}
							goto IL_02AA;
						case 9:
							if (num3 == A_0.Length - 1)
							{
								num4 = 0;
								continue;
							}
							text += A_0[num3];
							num4 = 6;
							continue;
						case 10:
							return list;
						case 11:
						{
							double num5;
							list.Add(num5);
							text = string.Empty;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_028B;
							default:
								if (false)
								{
								}
								num4 = 3;
								continue;
							}
							break;
						}
						case 12:
							if (num3 >= A_0.Length)
							{
								num4 = 10;
								continue;
							}
							num4 = 14;
							continue;
						case 13:
						{
							double num5;
							if (double.TryParse(text, out num5))
							{
								num4 = 11;
								continue;
							}
							goto IL_0202;
						}
						case 14:
							if (num3 == A_0.Length - 1)
							{
								num4 = 18;
								continue;
							}
							goto IL_027F;
						case 15:
						{
							double num5;
							list.Add(num5);
							text = string.Empty;
							num4 = 5;
							continue;
						}
						case 16:
							goto IL_02D2;
						case 17:
							goto IL_021C;
						case 18:
							text += A_0[num3];
							num4 = 23;
							continue;
						case 19:
							goto IL_02AA;
						case 20:
							num2++;
							num4 = 19;
							continue;
						case 21:
							if (num2 != 0)
							{
								num4 = 16;
								continue;
							}
							goto IL_00DB;
						case 22:
							goto IL_028B;
						case 23:
							goto IL_027F;
						case 24:
							goto IL_021C;
						case 25:
							num4 = 21;
							continue;
						}
						break;
						IL_00DB:
						text = text.Trim();
						num4 = 2;
						continue;
						IL_01A5:
						num3++;
						num4 = 17;
						continue;
						IL_028B:
						if (A_0[num3] == '(')
						{
							num4 = 20;
							continue;
						}
						num4 = 8;
						continue;
						IL_021C:
						num4 = 12;
						continue;
						IL_027F:
						num4 = 22;
						continue;
						IL_02AA:
						num4 = 4;
						continue;
						IL_02D2:
						num4 = 9;
					}
				}
				IL_0202:
				throw new Exception(ClipboardData.b("呴⑶xᕺॼṾ呂ꎂ삄\uf586ﮈ\ue48aﾌꎎ놐", num) + text);
			}
			}
		}

		// Token: 0x06003C31 RID: 15409 RVA: 0x0037D7EC File Offset: 0x0037C7EC
		private new void ᜄ()
		{
			try
			{
				int num = 10;
				for (;;)
				{
					int num4;
					switch (num)
					{
					case 0:
						goto IL_02BF;
					case 1:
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
							int num2 = base.ឯ() + 1;
							num = 4;
							continue;
						}
						}
						break;
					case 2:
						goto IL_0186;
					case 3:
						goto IL_027C;
					case 4:
						goto IL_027C;
					case 5:
						goto IL_02AD;
					case 6:
					{
						int num3;
						num3++;
						num = 7;
						continue;
					}
					case 7:
						goto IL_0186;
					case 8:
						goto IL_0155;
					case 9:
						goto IL_0155;
					case 11:
					{
						int num3;
						if (num3 >= base.OwnerParagraph.OwnerTextBody.Items.Count)
						{
							num = 5;
							continue;
						}
						this.\u1714.ᜁ().Add(base.OwnerParagraph.OwnerTextBody.Items[num3]);
						num = 19;
						continue;
					}
					case 12:
						num = 17;
						continue;
					case 13:
					{
						int num3 = base.OwnerParagraph.ឯ() + 1;
						num = 2;
						continue;
					}
					case 14:
					{
						int num2;
						if (num2 >= base.OwnerParagraph.Items.Count)
						{
							num = 12;
							continue;
						}
						this.\u1714.ᜁ().Add(base.OwnerParagraph.Items[num2]);
						num = 15;
						continue;
					}
					case 15:
					{
						int num2;
						if (base.OwnerParagraph.Items[num2] != this.End)
						{
							num = 16;
							continue;
						}
						goto IL_02AD;
					}
					case 16:
					{
						int num2;
						num2++;
						num = 3;
						continue;
					}
					case 17:
						goto IL_02AD;
					case 18:
						if (num4 >= base.OwnerParagraph.Items.Count)
						{
							num = 13;
							continue;
						}
						this.\u1714.ᜁ().Add(base.OwnerParagraph.Items[num4]);
						num4++;
						num = 8;
						continue;
					case 19:
					{
						int num3;
						if (base.OwnerParagraph.OwnerTextBody.Items[num3] != this.End.OwnerParagraph)
						{
							num = 6;
							continue;
						}
						goto IL_02AD;
					}
					}
					if (base.OwnerParagraph == this.End.OwnerParagraph)
					{
						num = 1;
						continue;
					}
					num4 = base.ឯ() + 1;
					num = 9;
					continue;
					IL_0155:
					num = 18;
					continue;
					IL_0186:
					num = 11;
					continue;
					IL_027C:
					num = 14;
					continue;
					IL_02AD:
					this.\u1715 = true;
					num = 0;
				}
				IL_02BF:;
			}
			catch
			{
				this.\u1714.ᜁ().Clear();
			}
			if (true)
			{
			}
		}

		// Token: 0x06003C32 RID: 15410 RVA: 0x0037DAFC File Offset: 0x0037CAFC
		private new string ᜃ()
		{
			string text;
			for (;;)
			{
				text = this.Code;
				this.\u1717 = false;
				this.\u1718 = false;
				this.\u1719.Clear();
				int num = 0;
				int num2 = 7;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						num++;
						num2 = 1;
						continue;
					case 1:
						goto IL_00E6;
					case 2:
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
							break;
						}
						DocumentObject documentObject;
						text += this.ᜁ(documentObject);
						num2 = 6;
						continue;
					}
					case 3:
						if (!this.\u1717)
						{
							num2 = 0;
							continue;
						}
						goto IL_0159;
					case 4:
					{
						DocumentObject documentObject;
						if (documentObject is ParagraphBase)
						{
							num2 = 2;
							continue;
						}
						text += this.ᜃ(documentObject);
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_0136;
					case 6:
						goto IL_0136;
					case 7:
						goto IL_00E6;
					case 8:
					{
						if (num >= this.Range.ᜁ().Count)
						{
							num2 = 9;
							continue;
						}
						DocumentObject documentObject = this.Range.ᜁ()[num] as DocumentObject;
						num2 = 4;
						continue;
					}
					case 9:
						goto IL_010F;
					}
					break;
					IL_00E6:
					num2 = 8;
					continue;
					IL_0136:
					num2 = 3;
				}
			}
			IL_010F:
			IL_0159:
			this.\u1717 = false;
			this.\u1718 = false;
			this.\u1719.Clear();
			return text;
		}

		// Token: 0x06003C33 RID: 15411 RVA: 0x0037DC7C File Offset: 0x0037CC7C
		private new string ᜃ(DocumentObject A_0)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (this.\u1717)
							{
								num2 = 15;
								continue;
							}
							int num3;
							num3++;
							num2 = 4;
							continue;
						}
						case 1:
						{
							int num3;
							if (num3 >= (A_0 as Paragraph).Items.Count)
							{
								num2 = 12;
								continue;
							}
							text += this.ᜁ((A_0 as Paragraph).Items[num3]);
							goto IL_00ED;
						}
						case 2:
							if (!this.\u1718)
							{
								num2 = 10;
								continue;
							}
							return text;
						case 3:
							text += ClipboardData.b("橦", num);
							num2 = 14;
							continue;
						case 4:
							goto IL_01D1;
						case 5:
							return text;
						case 6:
							if (A_0 is Paragraph)
							{
								num2 = 11;
								continue;
							}
							num2 = 7;
							continue;
						case 7:
							if (A_0 is Table)
							{
								num2 = 9;
								continue;
							}
							return text;
						case 8:
							goto IL_01D1;
						case 9:
							num2 = 2;
							continue;
						case 10:
						{
							object obj = text;
							text = string.Concat(new object[]
							{
								obj,
								'\u0013',
								this.ᜂ(A_0),
								'\u0015'
							});
							num2 = 5;
							continue;
						}
						case 11:
						{
							int num3 = 0;
							num2 = 8;
							continue;
						}
						case 12:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00ED;
							default:
								if (false)
								{
								}
								num2 = 13;
								continue;
							}
							break;
						case 13:
							if (!this.\u1718)
							{
								num2 = 3;
								continue;
							}
							return text;
						case 14:
							return text;
						case 15:
							return text;
						}
						break;
						IL_00ED:
						num2 = 0;
						continue;
						IL_01D1:
						if (true)
						{
						}
						num2 = 1;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06003C34 RID: 15412 RVA: 0x0037DEB4 File Offset: 0x0037CEB4
		private string ᜂ(DocumentObject A_0)
		{
			int num = 18;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int num2 = 0;
					int num3 = 11;
					for (;;)
					{
						int num4;
						switch (num3)
						{
						case 0:
							goto IL_026C;
						case 1:
							text += ClipboardData.b("畷絹", num);
							num3 = 10;
							continue;
						case 2:
						{
							if (num2 >= (A_0 as Table).Rows.Count)
							{
								num3 = 16;
								continue;
							}
							TableRow tableRow = (A_0 as Table).Rows[num2];
							num4 = 0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01F0;
							default:
								if (false)
								{
								}
								num3 = 6;
								continue;
							}
							break;
						}
						case 3:
						{
							TableRow tableRow;
							if (num4 >= tableRow.Cells.Count)
							{
								num3 = 7;
								continue;
							}
							TableCell tableCell = tableRow.Cells[num4];
							int num5 = 0;
							num3 = 0;
							continue;
						}
						case 4:
						{
							TableCell tableCell;
							int num5;
							if (num5 >= tableCell.Items.Count)
							{
								num3 = 18;
								continue;
							}
							text += this.ᜃ(tableCell.Items[num5]);
							num3 = 13;
							continue;
						}
						case 5:
							goto IL_026C;
						case 6:
							goto IL_0086;
						case 7:
							num3 = 14;
							continue;
						case 8:
							if (true)
							{
							}
							if (!this.\u1718)
							{
								num3 = 17;
								continue;
							}
							goto IL_0202;
						case 9:
							return text;
						case 10:
							goto IL_01F0;
						case 11:
							goto IL_018E;
						case 12:
							goto IL_018E;
						case 13:
						{
							if (this.\u1717)
							{
								num3 = 9;
								continue;
							}
							int num5;
							num5++;
							num3 = 5;
							continue;
						}
						case 14:
							if (!this.\u1718)
							{
								num3 = 1;
								continue;
							}
							goto IL_01F0;
						case 15:
							goto IL_0202;
						case 16:
							return text;
						case 17:
							text += ClipboardData.b("罷", num);
							num3 = 15;
							continue;
						case 18:
							num3 = 8;
							continue;
						case 19:
							goto IL_0086;
						}
						break;
						IL_0086:
						num3 = 3;
						continue;
						IL_018E:
						num3 = 2;
						continue;
						IL_01F0:
						num2++;
						num3 = 12;
						continue;
						IL_0202:
						num4++;
						num3 = 19;
						continue;
						IL_026C:
						num3 = 4;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06003C35 RID: 15413 RVA: 0x0037E160 File Offset: 0x0037D160
		private new string ᜁ(DocumentObject A_0)
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num = 18;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_019B;
						default:
							if (false)
							{
							}
							this.\u1717 = true;
							num = 10;
							continue;
						}
						break;
					case 2:
						if ((A_0 as Field).Type == FieldType.FieldMergeField)
						{
							num = 8;
							continue;
						}
						num = 23;
						continue;
					case 3:
						return text;
					case 4:
						num = 6;
						continue;
					case 5:
						this.\u1719.Push(A_0 as Field);
						this.\u1718 = true;
						num = 12;
						continue;
					case 6:
						goto IL_019B;
					case 7:
						goto IL_00CB;
					case 8:
						text = (A_0 as TextRange).Text;
						num = 3;
						continue;
					case 9:
						if (!this.\u1718)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						goto IL_0314;
					case 10:
						return text;
					case 11:
						if (A_0 is Field)
						{
							num = 19;
							continue;
						}
						goto IL_0314;
					case 12:
						goto IL_02AD;
					case 13:
						(A_0 as Field).ᜎ();
						num = 7;
						continue;
					case 14:
						if (this.\u1719.Peek().End == A_0)
						{
							num = 20;
							continue;
						}
						goto IL_0114;
					case 15:
						num = 14;
						continue;
					case 16:
						return text;
					case 17:
						if (this.\u1718)
						{
							num = 15;
							continue;
						}
						goto IL_0114;
					case 18:
						if (this.\u1717)
						{
							num = 26;
							continue;
						}
						num = 11;
						continue;
					case 19:
						num = 9;
						continue;
					case 20:
						this.\u1718 = false;
						this.\u1719.Pop();
						num = 21;
						continue;
					case 21:
						return text;
					case 22:
						if (!base.Document.\u1757.Contains(A_0 as Field))
						{
							num = 13;
							continue;
						}
						goto IL_00CB;
					case 23:
						if ((A_0 as Field).End != null)
						{
							num = 5;
							continue;
						}
						goto IL_02AD;
					case 24:
						if (A_0 is TextRange)
						{
							num = 4;
							continue;
						}
						return text;
					case 25:
						return text;
					case 26:
						return text;
					case 27:
						if (this.Separator == A_0)
						{
							num = 1;
							continue;
						}
						num = 17;
						continue;
					case 28:
						text = (A_0 as TextRange).Text;
						num = 25;
						continue;
					}
					break;
					IL_00CB:
					text = (A_0 as Field).FieldResult;
					num = 16;
					continue;
					IL_0114:
					num = 24;
					continue;
					IL_019B:
					if (!this.\u1718)
					{
						num = 28;
						continue;
					}
					return text;
					IL_02AD:
					num = 22;
					continue;
					IL_0314:
					num = 27;
				}
			}
			return text;
		}

		// Token: 0x06003C36 RID: 15414 RVA: 0x0037E4AC File Offset: 0x0037D4AC
		internal string ᜐ()
		{
			switch (0)
			{
			default:
			{
				string text;
				DocumentObject documentObject;
				int num;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_04A8:
					text = text + (documentObject as Paragraph).ᜀ(num + 1, (documentObject as Paragraph).Items.Count - 1) + spr\u20E8.ᜟ;
					base.Document.ᜅ = this.End.OwnerParagraph;
					num2 = 11;
					break;
				default:
					if (false)
					{
					}
					goto IL_00F2;
				}
				for (;;)
				{
					IL_002F:
					int num3;
					int num4;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_0527;
					case 1:
						num2 = 40;
						continue;
					case 2:
						if (documentObject is TextRange)
						{
							num2 = 6;
							continue;
						}
						num2 = 31;
						continue;
					case 3:
						num2 = 25;
						continue;
					case 4:
						goto IL_059A;
					case 5:
						if (this.Separator.OwnerParagraph == documentObject)
						{
							num2 = 43;
							continue;
						}
						goto IL_0527;
					case 6:
						text += (documentObject as TextRange).Text;
						num2 = 14;
						continue;
					case 7:
						if (true)
						{
						}
						if (this.Separator.OwnerParagraph != null)
						{
							num2 = 19;
							continue;
						}
						return text;
					case 8:
						if (num < (documentObject as Paragraph).Items.Count - 1)
						{
							num2 = 21;
							continue;
						}
						goto IL_059A;
					case 9:
						goto IL_0360;
					case 10:
						goto IL_059A;
					case 11:
						goto IL_059A;
					case 12:
						goto IL_03B8;
					case 13:
						if (this.Separator.OwnerParagraph == base.OwnerParagraph)
						{
							num2 = 27;
							continue;
						}
						num3 = this.Range.ᜁ().IndexOf(this.Separator.OwnerParagraph);
						num2 = 12;
						continue;
					case 14:
						goto IL_059A;
					case 15:
						goto IL_02B3;
					case 16:
						goto IL_021D;
					case 17:
						text += spr\u20E8.ᜟ;
						num2 = 4;
						continue;
					case 18:
						goto IL_02B3;
					case 19:
						num2 = 23;
						continue;
					case 20:
						this.ᜄ();
						num2 = 9;
						continue;
					case 21:
						goto IL_04A8;
					case 22:
						text += (documentObject as TextRange).Text;
						num2 = 10;
						continue;
					case 23:
						if (this.End != null)
						{
							num2 = 1;
							continue;
						}
						return text;
					case 24:
						goto IL_03B8;
					case 25:
						if (!this.\u1715)
						{
							num2 = 20;
							continue;
						}
						goto IL_0360;
					case 26:
						if (this.End.OwnerParagraph == documentObject)
						{
							num2 = 36;
							continue;
						}
						goto IL_021D;
					case 27:
						num3 = this.Range.ᜁ().IndexOf(this.Separator) + 1;
						num2 = 24;
						continue;
					case 28:
						num3 = 0;
						num2 = 38;
						continue;
					case 29:
						num2 = 7;
						continue;
					case 30:
						goto IL_0477;
					case 31:
						if (documentObject is Break)
						{
							num2 = 17;
							continue;
						}
						goto IL_059A;
					case 32:
						if (this.End.OwnerParagraph != documentObject)
						{
							num2 = 42;
							continue;
						}
						goto IL_0477;
					case 33:
						num4 = 0;
						num = (documentObject as Paragraph).Items.Count - 1;
						num2 = 5;
						continue;
					case 34:
						return text;
					case 35:
						if (documentObject is Paragraph)
						{
							num2 = 33;
							continue;
						}
						num2 = 37;
						continue;
					case 36:
						num = this.End.ឯ() - 1;
						num2 = 16;
						continue;
					case 37:
						if (documentObject is Table)
						{
							num2 = 44;
							continue;
						}
						num2 = 46;
						continue;
					case 38:
						if (this.Range.ᜁ().Count == 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0360;
					case 39:
						if (this.Separator != null)
						{
							num2 = 29;
							continue;
						}
						return text;
					case 40:
						if (this.End.OwnerParagraph != null)
						{
							num2 = 28;
							continue;
						}
						return text;
					case 41:
						goto IL_059A;
					case 42:
						text += spr\u20E8.ᜟ;
						num2 = 30;
						continue;
					case 43:
						num4 = this.Separator.ឯ() + 1;
						num2 = 0;
						continue;
					case 44:
						text += (documentObject as Table).ᜐ();
						num2 = 41;
						continue;
					case 45:
						if (num5 >= this.Range.ᜁ().Count)
						{
							num2 = 34;
							continue;
						}
						documentObject = this.Range.ᜁ()[num5] as DocumentObject;
						num2 = 35;
						continue;
					case 46:
						if (documentObject is MergeField)
						{
							num2 = 22;
							continue;
						}
						num2 = 2;
						continue;
					}
					goto IL_00F2;
					IL_021D:
					text += (documentObject as Paragraph).ᜀ(num4, num);
					num2 = 32;
					continue;
					IL_02B3:
					num2 = 45;
					continue;
					IL_0360:
					num2 = 13;
					continue;
					IL_03B8:
					num5 = num3;
					num2 = 18;
					continue;
					IL_0477:
					num2 = 8;
					continue;
					IL_0527:
					num2 = 26;
					continue;
					IL_059A:
					num5++;
					num2 = 15;
				}
				return text;
				IL_00F2:
				text = string.Empty;
				num2 = 39;
				goto IL_002F;
			}
			}
		}

		// Token: 0x06003C37 RID: 15415 RVA: 0x0037EABC File Offset: 0x0037DABC
		private void ᜅ(string A_0)
		{
			Match match = Field.ᜊ.Match(A_0.Trim());
			if (match.Groups[2].Length == 0)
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
					if (true)
					{
					}
					this.m_fieldValue = match.Groups[1].Value;
					return;
				}
			}
			this.m_fieldValue = match.Groups[2].Value;
		}

		// Token: 0x06003C38 RID: 15416 RVA: 0x0037EB4C File Offset: 0x0037DB4C
		private new static string ᜄ(string A_0)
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
			string text = A_0.Remove(0, 1);
			char[] array = new char[] { '"' };
			return text.Trim(array);
		}

		// Token: 0x06003C39 RID: 15417 RVA: 0x0037EBA8 File Offset: 0x0037DBA8
		protected void ParseField(string fieldCode)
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
			char[] array = new char[] { '\\' };
			string[] array2 = fieldCode.Split(array);
			this.ᜅ(array2[0]);
			this.ParseFieldFormat(array2);
		}

		// Token: 0x06003C3A RID: 15418 RVA: 0x0037EC0C File Offset: 0x0037DC0C
		protected void ParseFieldFormat(string[] fieldValues)
		{
			int num = 18;
			switch (0)
			{
			default:
				for (;;)
				{
					IL_00B5:
					int num2 = 1;
					int num3 = 20;
					for (;;)
					{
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
							string text2;
							switch (num3)
							{
							case 0:
							{
								string text;
								if (text == ClipboardData.b("㑷ᕹ\u0b7b᭽\uf27f", num))
								{
									num3 = 7;
									continue;
								}
								num3 = 26;
								continue;
							}
							case 1:
							{
								string text;
								if (text == ClipboardData.b("\u2d77\u0a79౻᭽\uf27f", num))
								{
									num3 = 5;
									continue;
								}
								num3 = 0;
								continue;
							}
							case 2:
								goto IL_01CF;
							case 3:
								this.m_textFormat = TextFormat.Titlecase;
								num3 = 23;
								continue;
							case 4:
								num3 = 6;
								continue;
							case 5:
								this.m_textFormat = TextFormat.Uppercase;
								num3 = 9;
								continue;
							case 6:
								goto IL_0154;
							case 7:
								this.m_textFormat = TextFormat.Lowercase;
								num3 = 12;
								continue;
							case 8:
								if (num2 >= fieldValues.Length)
								{
									num3 = 19;
									continue;
								}
								text2 = fieldValues[num2];
								num3 = 21;
								continue;
							case 9:
								goto IL_01CF;
							case 10:
								if (true)
								{
								}
								goto IL_01CF;
							case 11:
								goto IL_01CF;
							case 12:
								goto IL_033B;
							case 13:
							{
								char c;
								if (c != '@')
								{
									num3 = 18;
									continue;
								}
								goto IL_0154;
							}
							case 14:
							{
								string text;
								if (text == ClipboardData.b("㹷፹\u0e7bൽ\uf47f솁\ue583\uf685", num))
								{
									num3 = 22;
									continue;
								}
								this.m_formattingString = this.m_formattingString + ClipboardData.b("塷♹", num) + text2;
								num3 = 10;
								continue;
							}
							case 15:
								num3 = 13;
								continue;
							case 16:
							{
								char c;
								if (c != '*')
								{
									num3 = 15;
									continue;
								}
								num3 = 1;
								continue;
							}
							case 17:
							{
								string text = Field.ᜄ(text2);
								char c2 = text2[0];
								char c = c2;
								num3 = 16;
								continue;
							}
							case 18:
								num3 = 24;
								continue;
							case 19:
								return;
							case 20:
								goto IL_0264;
							case 21:
								if (text2.Length > 0)
								{
									num3 = 17;
									continue;
								}
								goto IL_01CF;
							case 22:
								this.m_textFormat = TextFormat.FirstCapital;
								num3 = 2;
								continue;
							case 23:
								goto IL_01CF;
							case 24:
							{
								char c;
								if (c != '\\')
								{
									num3 = 4;
									continue;
								}
								goto IL_0154;
							}
							case 25:
								goto IL_0264;
							case 26:
							{
								string text;
								if (text == ClipboardData.b("㭷᭹౻ൽ", num))
								{
									num3 = 3;
									continue;
								}
								num3 = 14;
								continue;
							}
							}
							goto IL_00B5;
							IL_0154:
							this.m_formattingString = this.m_formattingString + ClipboardData.b("塷♹", num) + text2;
							num3 = 11;
							continue;
							IL_0264:
							num3 = 8;
							continue;
						}
						}
						IL_01CF:
						num2++;
						num3 = 25;
						continue;
						IL_033B:
						goto IL_01CF;
					}
				}
				return;
			}
		}

		// Token: 0x06003C3B RID: 15419 RVA: 0x0037EF74 File Offset: 0x0037DF74
		private new void ᜁ(string A_0, int A_1)
		{
			int num = 4;
			for (;;)
			{
				A_1 += 2;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E2;
						default:
							if (false)
							{
							}
							if (A_0.Length > A_1)
							{
								num2 = 4;
								continue;
							}
							return;
						}
						break;
					case 1:
						goto IL_00A7;
					case 2:
					{
						int num3;
						if (num3 == -1)
						{
							goto IL_00E2;
						}
						string text;
						int num4 = text.IndexOf(ClipboardData.b("䡩", num), num3 + 1);
						num2 = 3;
						continue;
					}
					case 3:
					{
						int num4;
						if (num4 == -1)
						{
							num2 = 1;
							continue;
						}
						int num3;
						string text;
						this.ᜐ = text.Substring(num3, num4 + 1 - num3);
						num2 = 5;
						continue;
					}
					case 4:
					{
						string text = A_0.Substring(A_1, A_0.Length - A_1).Trim();
						int num3 = text.IndexOf(ClipboardData.b("䡩", num));
						num2 = 2;
						continue;
					}
					case 5:
						return;
					case 6:
						return;
					}
					break;
					IL_00E2:
					num2 = 6;
				}
			}
			IL_00A7:
			if (true)
			{
			}
		}

		// Token: 0x06003C3C RID: 15420 RVA: 0x0037F09C File Offset: 0x0037E09C
		private void ᜂ()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0024;
					}
					if (false)
					{
					}
					this.ᜑ = string.Empty;
					num = 2;
					continue;
				case 1:
					if (true)
					{
					}
					break;
				case 2:
					return;
				}
				IL_0024:
				if (base.Document.ᜇ)
				{
					break;
				}
				num = 0;
			}
		}

		// Token: 0x06003C3D RID: 15421 RVA: 0x0037F120 File Offset: 0x0037E120
		private new string ᜀ(string A_0, int A_1)
		{
			int num = 12;
			for (;;)
			{
				A_0 = A_0.Remove(0, A_1 + 2).Trim();
				if (true)
				{
				}
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return A_0;
					case 1:
						goto IL_00D8;
					case 2:
						A_0 = A_0.Remove(0, A_0.IndexOf(ClipboardData.b("偱", num)) + 1);
						A_0 = A_0.Remove(A_0.LastIndexOf(ClipboardData.b("偱", num)));
						num2 = 0;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D8;
						default:
							if (false)
							{
							}
							if (A_0.StartsWith(ClipboardData.b("偱", num)))
							{
								num2 = 4;
								continue;
							}
							return A_0;
						}
						break;
					case 4:
						num2 = 1;
						continue;
					}
					break;
					IL_00D8:
					if (!A_0.EndsWith(ClipboardData.b("偱", num)))
					{
						return A_0;
					}
					num2 = 2;
				}
			}
			return A_0;
		}

		// Token: 0x06003C3E RID: 15422 RVA: 0x0037F234 File Offset: 0x0037E234
		private new string ᜀ(string A_0, out bool A_1)
		{
			int num = 14;
			for (;;)
			{
				A_1 = false;
				int num2 = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						A_0 = A_0.Remove(A_0.IndexOf(ClipboardData.b("㕳㭵坷⩹ㅻ", num)), A_0.Length - A_0.IndexOf(ClipboardData.b("㕳㭵坷⩹ㅻ", num)));
						A_1 = true;
						num2 = 5;
						continue;
					case 1:
						goto IL_00C5;
					case 2:
						if (A_0.Contains(ClipboardData.b("ᕳ᭵坷\u0a79ᅻ", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_00C5;
					case 3:
						A_0 = A_0.Remove(A_0.IndexOf(ClipboardData.b("ᕳ᭵坷\u0a79ᅻ", num)), A_0.Length - A_0.IndexOf(ClipboardData.b("ᕳ᭵坷\u0a79ᅻ", num)));
						A_1 = true;
						num2 = 1;
						continue;
					case 4:
						if (A_0.Contains(ClipboardData.b("㕳㭵坷⩹ㅻ", num)))
						{
							num2 = 0;
							continue;
						}
						return A_0;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							goto IL_00BA;
						}
						break;
					}
					break;
					IL_00C5:
					num2 = 4;
				}
			}
			IL_00BA:
			if (false)
			{
			}
			return A_0;
		}

		// Token: 0x06003C3F RID: 15423 RVA: 0x0037F38C File Offset: 0x0037E38C
		private new string ᜁ(string A_0, DateTime A_1)
		{
			int num = 0;
			int num2 = 0;
			for (;;)
			{
				IL_001D:
				switch (num2)
				{
				case 1:
					A_0 += ClipboardData.b("❥╧", num);
					num2 = 3;
					continue;
				case 2:
					return A_0;
				case 3:
					return A_0;
				}
				while (!A_1.ToString().Contains(ClipboardData.b("❥╧", num)))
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
						A_0 += ClipboardData.b("㙥╧", num);
						num2 = 2;
						goto IL_001D;
					}
				}
				num2 = 1;
			}
			return A_0;
		}

		// Token: 0x06003C40 RID: 15424 RVA: 0x0037F464 File Offset: 0x0037E464
		private new string ᜀ(string A_0, DateTime A_1)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					int num = 0;
					text = string.Empty;
					int num2 = 0;
					int num3 = 60;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num3 = 67;
							continue;
						case 1:
							if (A_0[num2] != 'y')
							{
								num3 = 43;
								continue;
							}
							goto IL_019A;
						case 2:
							goto IL_06B4;
						case 3:
							goto IL_076F;
						case 4:
						{
							char c;
							if (c != 's')
							{
								num3 = 50;
								continue;
							}
							goto IL_038B;
						}
						case 5:
							goto IL_076F;
						case 6:
							goto IL_02C9;
						case 7:
							goto IL_02F1;
						case 8:
							num3 = 12;
							continue;
						case 9:
							if (num2 < A_0.Length)
							{
								num3 = 62;
								continue;
							}
							goto IL_05F2;
						case 10:
						{
							char c;
							if (c != 'y')
							{
								num3 = 66;
								continue;
							}
							goto IL_06F6;
						}
						case 11:
							if (num2 < A_0.Length)
							{
								num3 = 52;
								continue;
							}
							goto IL_03B4;
						case 12:
						{
							char c;
							if (c <= 'D')
							{
								goto IL_057A;
							}
							num3 = 54;
							continue;
						}
						case 13:
							num3 = 1;
							continue;
						case 14:
							if (num2 < A_0.Length)
							{
								num3 = 0;
								continue;
							}
							goto IL_060F;
						case 15:
							num3 = 20;
							continue;
						case 16:
						{
							char c;
							if (c != 'Y')
							{
								num3 = 36;
								continue;
							}
							goto IL_06F6;
						}
						case 17:
							num3 = 61;
							continue;
						case 18:
							num3 = 16;
							continue;
						case 19:
						{
							if (num2 >= A_0.Length)
							{
								num3 = 51;
								continue;
							}
							char c = A_0[num2];
							num3 = 44;
							continue;
						}
						case 20:
						{
							char c;
							if (c != 'h')
							{
								num3 = 33;
								continue;
							}
							goto IL_0171;
						}
						case 21:
							goto IL_07C0;
						case 22:
							goto IL_076F;
						case 23:
							goto IL_04A3;
						case 24:
						{
							char c;
							if (c != '\\')
							{
								num3 = 76;
								continue;
							}
							goto IL_0669;
						}
						case 25:
							goto IL_02C9;
						case 26:
							goto IL_0271;
						case 27:
						{
							char c;
							if (c != 'm')
							{
								num3 = 46;
								continue;
							}
							goto IL_04A3;
						}
						case 28:
						{
							char c;
							if (c <= 'h')
							{
								num3 = 49;
								continue;
							}
							num3 = 27;
							continue;
						}
						case 29:
							goto IL_076F;
						case 30:
							if (A_0[num2] != 'h')
							{
								num3 = 53;
								continue;
							}
							goto IL_0230;
						case 31:
							if (A_0[num2] != 'd')
							{
								num3 = 77;
								continue;
							}
							goto IL_03D1;
						case 32:
							if (A_0[num2] != 'm')
							{
								num3 = 2;
								continue;
							}
							num2++;
							num++;
							num3 = 23;
							continue;
						case 33:
							num3 = 58;
							continue;
						case 34:
						{
							char c;
							if (c != 'M')
							{
								num3 = 18;
								continue;
							}
							goto IL_058B;
						}
						case 35:
							if (true)
							{
							}
							num3 = 32;
							continue;
						case 36:
							num3 = 59;
							continue;
						case 37:
							if (num2 < A_0.Length)
							{
								num3 = 17;
								continue;
							}
							goto IL_0271;
						case 38:
							goto IL_058B;
						case 39:
							goto IL_03B4;
						case 40:
							num3 = 25;
							continue;
						case 41:
							num3 = 70;
							continue;
						case 42:
							goto IL_06F6;
						case 43:
							num3 = 65;
							continue;
						case 44:
						{
							char c;
							if (c <= 'Y')
							{
								num3 = 8;
								continue;
							}
							num3 = 28;
							continue;
						}
						case 45:
							goto IL_060F;
						case 46:
							num3 = 4;
							continue;
						case 47:
							goto IL_0171;
						case 48:
						{
							char c;
							if (c != 'd')
							{
								num3 = 15;
								continue;
							}
							goto IL_02F1;
						}
						case 49:
							num3 = 24;
							continue;
						case 50:
							num3 = 10;
							continue;
						case 51:
							return text;
						case 52:
							num3 = 30;
							continue;
						case 53:
							num3 = 78;
							continue;
						case 54:
						{
							char c;
							if (c != 'H')
							{
								num3 = 72;
								continue;
							}
							goto IL_0171;
						}
						case 55:
							goto IL_05F2;
						case 56:
							goto IL_076F;
						case 57:
							goto IL_076F;
						case 58:
							goto IL_02C9;
						case 59:
							goto IL_02C9;
						case 60:
							goto IL_076F;
						case 61:
							if (A_0[num2] != 'M')
							{
								num3 = 26;
								continue;
							}
							num2++;
							num++;
							num3 = 38;
							continue;
						case 62:
							num3 = 31;
							continue;
						case 63:
							goto IL_076F;
						case 64:
							if (A_0[num2] != 'D')
							{
								num3 = 55;
								continue;
							}
							goto IL_03D1;
						case 65:
							if (A_0[num2] != 'Y')
							{
								num3 = 21;
								continue;
							}
							goto IL_019A;
						case 66:
							num3 = 6;
							continue;
						case 67:
							if (A_0[num2] != 's')
							{
								num3 = 45;
								continue;
							}
							num2++;
							num++;
							num3 = 75;
							continue;
						case 68:
						{
							char c;
							if (c != 'D')
							{
								num3 = 40;
								continue;
							}
							goto IL_02F1;
						}
						case 69:
							if (num2 < A_0.Length)
							{
								num3 = 35;
								continue;
							}
							goto IL_06B4;
						case 70:
						{
							char c;
							if (c != '\'')
							{
								num3 = 73;
								continue;
							}
							goto IL_0669;
						}
						case 71:
							if (num2 < A_0.Length)
							{
								num3 = 13;
								continue;
							}
							goto IL_07C0;
						case 72:
							num3 = 34;
							continue;
						case 73:
							num3 = 68;
							continue;
						case 74:
							goto IL_076F;
						case 75:
							goto IL_038B;
						case 76:
							num3 = 48;
							continue;
						case 77:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_057A;
							default:
								if (false)
								{
								}
								num3 = 64;
								continue;
							}
							break;
						case 78:
							if (A_0[num2] != 'H')
							{
								num3 = 39;
								continue;
							}
							goto IL_0230;
						}
						break;
						IL_0171:
						num3 = 11;
						continue;
						IL_019A:
						num2++;
						num++;
						num3 = 42;
						continue;
						IL_0230:
						num2++;
						num++;
						num3 = 47;
						continue;
						IL_0271:
						text = this.ᜄ(text, A_1, num);
						num = 0;
						num3 = 5;
						continue;
						IL_02C9:
						text += A_0[num2];
						num2++;
						num3 = 57;
						continue;
						IL_02F1:
						num3 = 9;
						continue;
						IL_038B:
						num3 = 14;
						continue;
						IL_03B4:
						text = this.ᜂ(text, A_1, num);
						num = 0;
						num3 = 3;
						continue;
						IL_03D1:
						num2++;
						num++;
						num3 = 7;
						continue;
						IL_04A3:
						num3 = 69;
						continue;
						IL_057A:
						num3 = 41;
						continue;
						IL_058B:
						num3 = 37;
						continue;
						IL_05F2:
						text = this.ᜅ(text, A_1, num);
						num = 0;
						num3 = 63;
						continue;
						IL_060F:
						text = this.ᜀ(text, A_1, num);
						num = 0;
						num3 = 29;
						continue;
						IL_0669:
						num2++;
						num3 = 56;
						continue;
						IL_06B4:
						text = this.ᜁ(text, A_1, num);
						num = 0;
						num3 = 22;
						continue;
						IL_06F6:
						num3 = 71;
						continue;
						IL_076F:
						num3 = 19;
						continue;
						IL_07C0:
						text = this.ᜃ(text, A_1, num);
						num = 0;
						num3 = 74;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06003C41 RID: 15425 RVA: 0x0037FC68 File Offset: 0x0037EC68
		private string ᜅ(string A_0, DateTime A_1, int A_2)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 7;
							continue;
						case 1:
							text = ClipboardData.b("䥸", num) + A_1.Day.ToString();
							num2 = 2;
							continue;
						case 2:
							goto IL_01AE;
						case 3:
							switch (A_2)
							{
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									text = A_1.Day.ToString();
									num2 = 4;
									continue;
								}
								break;
							case 2:
							{
								int day = A_1.Day;
								num2 = 9;
								continue;
							}
							case 3:
								break;
							case 4:
								text = A_1.DayOfWeek.ToString();
								num2 = 5;
								continue;
							default:
								num2 = 0;
								continue;
							}
							text = A_1.DayOfWeek.ToString().Remove(3, A_1.Day.ToString().Length);
							num2 = 8;
							continue;
						case 4:
							goto IL_011B;
						case 5:
							goto IL_017C;
						case 6:
							goto IL_013E;
						case 7:
							text = A_1.DayOfWeek.ToString();
							num2 = 6;
							continue;
						case 8:
							goto IL_00BC;
						case 9:
						{
							int day;
							if (Convert.ToInt16(day.ToString()) < 10)
							{
								num2 = 1;
								continue;
							}
							text = A_1.Day.ToString();
							num2 = 10;
							continue;
						}
						case 10:
							goto IL_00DE;
						}
						break;
					}
				}
				IL_00BC:
				IL_00DE:
				IL_011B:
				IL_013E:
				IL_017C:
				IL_01AE:
				if (true)
				{
				}
				A_0 += text;
				return A_0;
			}
			}
		}

		// Token: 0x06003C42 RID: 15426 RVA: 0x0037FE6C File Offset: 0x0037EE6C
		private new string ᜄ(string A_0, DateTime A_1, int A_2)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IL_004C:
					text = string.Empty;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_01E1:
						num2 = 5;
						break;
					default:
						if (false)
						{
						}
						num2 = 7;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_01BB;
						case 1:
							goto IL_0225;
						case 2:
							goto IL_010B;
						case 3:
							goto IL_016F;
						case 4:
						{
							int month;
							if (Convert.ToInt16(month.ToString()) < 10)
							{
								num2 = 1;
								continue;
							}
							text = A_1.Month.ToString();
							num2 = 2;
							continue;
						}
						case 5:
							goto IL_01ED;
						case 6:
							goto IL_012C;
						case 7:
							switch (A_2)
							{
							case 1:
								text = A_1.Month.ToString();
								num2 = 6;
								continue;
							case 2:
							{
								int month = A_1.Month;
								num2 = 4;
								continue;
							}
							case 3:
								text = Enum.GetName(typeof(Field.Month), Convert.ToInt32(A_1.Month.ToString())).Substring(0, 3);
								num2 = 9;
								continue;
							case 4:
								text = Enum.GetName(typeof(Field.Month), Convert.ToInt32(A_1.Month.ToString()));
								num2 = 0;
								continue;
							default:
								num2 = 10;
								continue;
							}
							break;
						case 8:
							text = Enum.GetName(typeof(Field.Month), Convert.ToInt32(A_1.Month.ToString()));
							num2 = 3;
							continue;
						case 9:
							goto IL_00E9;
						case 10:
							num2 = 8;
							continue;
						}
						goto IL_004C;
					}
					IL_0225:
					text = ClipboardData.b("奨", num) + A_1.Month.ToString();
					goto IL_01E1;
				}
				IL_00E9:
				IL_010B:
				goto IL_0227;
				IL_012C:
				if (true)
				{
				}
				IL_016F:
				IL_01BB:
				IL_01ED:
				IL_0227:
				A_0 += text;
				return A_0;
			}
			}
		}

		// Token: 0x06003C43 RID: 15427 RVA: 0x003800AC File Offset: 0x0037F0AC
		private new string ᜃ(string A_0, DateTime A_1, int A_2)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00E7;
						case 1:
							switch (A_2)
							{
							case 1:
								text = A_1.Year.ToString().Remove(0, 2);
								num = 4;
								continue;
							case 2:
								text = A_1.Year.ToString().Remove(0, 2);
								num = 3;
								continue;
							case 3:
								goto IL_00E7;
							case 4:
								text = A_1.Year.ToString();
								goto IL_00A6;
							default:
								num = 5;
								continue;
							}
							break;
						case 2:
							goto IL_00B2;
						case 3:
							goto IL_00D7;
						case 4:
							goto IL_0129;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A6;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 6:
							goto IL_0104;
						}
						break;
						IL_00A6:
						num = 2;
						continue;
						IL_00E7:
						text = A_1.Year.ToString();
						num = 6;
					}
				}
				IL_00B2:
				IL_00D7:
				IL_0104:
				IL_0129:
				A_0 += text;
				return A_0;
			}
			}
		}

		// Token: 0x06003C44 RID: 15428 RVA: 0x003801F0 File Offset: 0x0037F1F0
		private string ᜂ(string A_0, DateTime A_1, int A_2)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int num2 = 7;
					for (;;)
					{
						int hour;
						switch (num2)
						{
						case 0:
							num2 = 8;
							continue;
						case 1:
							goto IL_008A;
						case 2:
							goto IL_016A;
						case 3:
							if (Convert.ToInt16(hour.ToString()) < 10)
							{
								num2 = 6;
								continue;
							}
							text = A_1.Hour.ToString();
							num2 = 1;
							continue;
						case 4:
							goto IL_0112;
						case 5:
							goto IL_0138;
						case 6:
							text = ClipboardData.b("幭", num) + A_1.Hour.ToString();
							num2 = 2;
							continue;
						case 7:
							switch (A_2)
							{
							case 1:
								if (true)
								{
								}
								text = A_1.Hour.ToString();
								num2 = 5;
								continue;
							case 2:
								goto IL_008F;
							default:
								num2 = 0;
								continue;
							}
							break;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008F;
							default:
								if (false)
								{
								}
								text = A_1.Hour.ToString();
								num2 = 4;
								continue;
							}
							break;
						}
						break;
						IL_008F:
						hour = A_1.Hour;
						num2 = 3;
					}
				}
				IL_008A:
				IL_0112:
				IL_0138:
				IL_016A:
				A_0 += text;
				return A_0;
			}
			}
		}

		// Token: 0x06003C45 RID: 15429 RVA: 0x00380374 File Offset: 0x0037F374
		private new string ᜁ(string A_0, DateTime A_1, int A_2)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int num2 = 1;
					for (;;)
					{
						int minute;
						switch (num2)
						{
						case 0:
							num2 = 4;
							continue;
						case 1:
							switch (A_2)
							{
							case 1:
								text = A_1.Minute.ToString();
								num2 = 2;
								continue;
							case 2:
								goto IL_008F;
							default:
								num2 = 0;
								continue;
							}
							break;
						case 2:
							goto IL_0138;
						case 3:
							if (Convert.ToInt16(minute.ToString()) < 10)
							{
								num2 = 5;
								continue;
							}
							text = A_1.Minute.ToString();
							num2 = 6;
							continue;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008F;
							default:
								if (false)
								{
								}
								text = A_1.Minute.ToString();
								num2 = 8;
								continue;
							}
							break;
						case 5:
							text = ClipboardData.b("䥸", num) + A_1.Minute.ToString();
							num2 = 7;
							continue;
						case 6:
							goto IL_008A;
						case 7:
							goto IL_016A;
						case 8:
							goto IL_0112;
						}
						break;
						IL_008F:
						minute = A_1.Minute;
						num2 = 3;
					}
				}
				IL_008A:
				goto IL_016C;
				IL_0112:
				if (true)
				{
				}
				IL_0138:
				IL_016A:
				IL_016C:
				A_0 += text;
				return A_0;
			}
			}
		}

		// Token: 0x06003C46 RID: 15430 RVA: 0x003804F8 File Offset: 0x0037F4F8
		private new string ᜀ(string A_0, DateTime A_1, int A_2)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					int num2 = 6;
					for (;;)
					{
						int second;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0097;
							default:
								if (false)
								{
								}
								text = A_1.Second.ToString();
								num2 = 5;
								continue;
							}
							break;
						case 1:
							goto IL_016A;
						case 2:
							goto IL_0092;
						case 3:
							num2 = 0;
							continue;
						case 4:
							if (Convert.ToInt16(second.ToString()) < 10)
							{
								num2 = 8;
								continue;
							}
							text = A_1.Second.ToString();
							if (true)
							{
							}
							num2 = 2;
							continue;
						case 5:
							goto IL_011A;
						case 6:
							switch (A_2)
							{
							case 1:
								text = A_1.Second.ToString();
								num2 = 7;
								continue;
							case 2:
								goto IL_0097;
							default:
								num2 = 3;
								continue;
							}
							break;
						case 7:
							goto IL_0138;
						case 8:
							text = ClipboardData.b("䝶", num) + A_1.Second.ToString();
							num2 = 1;
							continue;
						}
						break;
						IL_0097:
						second = A_1.Second;
						num2 = 4;
					}
				}
				IL_0092:
				IL_011A:
				IL_0138:
				IL_016A:
				A_0 += text;
				return A_0;
			}
			}
		}

		// Token: 0x06003C47 RID: 15431 RVA: 0x0038067C File Offset: 0x0037F67C
		private new void ᜃ(string A_0)
		{
			for (;;)
			{
				Paragraph ownerParagraph = base.OwnerParagraph;
				int num = base.ឯ();
				ParagraphBase paragraphBase = ownerParagraph.Items[++num];
				int num2 = 8;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if ((paragraphBase as FieldMark).Type == FieldMarkType.FieldSeparator)
						{
							num2 = 2;
							continue;
						}
						return;
					case 2:
						paragraphBase = ownerParagraph.Items[++num];
						num2 = 4;
						continue;
					case 3:
						goto IL_00F5;
					case 4:
						if (paragraphBase is TextRange)
						{
							num2 = 7;
							continue;
						}
						return;
					case 5:
						if (true)
						{
						}
						num2 = 1;
						continue;
					case 6:
						goto IL_00F5;
					case 7:
						(paragraphBase as TextRange).Text = A_0;
						num2 = 3;
						continue;
					case 8:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (!(paragraphBase is FieldMark))
							{
								return;
							}
							break;
						}
						num2 = 5;
						continue;
					case 9:
						if (!(ownerParagraph.Items[++num] is TextRange))
						{
							num2 = 0;
							continue;
						}
						ownerParagraph.Items.Remove(ownerParagraph.Items[num]);
						num2 = 6;
						continue;
					}
					break;
					IL_00F5:
					num2 = 9;
				}
			}
		}

		// Token: 0x06003C48 RID: 15432 RVA: 0x003807F0 File Offset: 0x0037F7F0
		private new void ᜀ(string A_0, string A_1)
		{
			for (;;)
			{
				this.FieldResult = A_1;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2 = 0;
						num = 1;
						continue;
					}
					case 1:
						IL_00B4:
						goto IL_0065;
					case 2:
						if (base.OwnerParagraph != null)
						{
							num = 12;
							continue;
						}
						return;
					case 3:
						goto IL_00C2;
					case 4:
						if (this.End == null)
						{
							num = 9;
							continue;
						}
						this.ᜁ();
						this.ᜀ();
						this.ᜁ(A_1);
						num = 5;
						continue;
					case 5:
						if (this.\u171A.Count == 0)
						{
							num = 7;
							continue;
						}
						num = 14;
						continue;
					case 6:
						num = 3;
						continue;
					case 7:
						this.End.OwnerParagraph.Items.Insert(this.End.ឯ(), this.ᜀ(A_1));
						num = 11;
						continue;
					case 8:
						goto IL_0141;
					case 9:
						goto IL_00E8;
					case 10:
					{
						int num2;
						if (num2 >= this.\u171A.Count)
						{
							num = 6;
							continue;
						}
						base.OwnerParagraph.Items.Insert(this.End.ឯ(), this.\u171A[num2]);
						num2++;
						num = 13;
						continue;
					}
					case 11:
						goto IL_0178;
					case 12:
						num = 4;
						continue;
					case 13:
						goto IL_0065;
					case 14:
						if (base.OwnerParagraph == this.End.OwnerParagraph)
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						this.ᜂ(A_1);
						num = 8;
						continue;
					}
					break;
					IL_0065:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B4;
					default:
						if (false)
						{
						}
						num = 10;
						break;
					}
				}
			}
			return;
			IL_00C2:
			goto IL_01EB;
			IL_00E8:
			return;
			IL_0141:
			IL_0178:
			IL_01EB:
			this.\u171A.Clear();
			this.\u1715 = false;
		}

		// Token: 0x06003C49 RID: 15433 RVA: 0x003809FC File Offset: 0x0037F9FC
		private void ᜂ(string A_0)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					int num4;
					DocumentObject documentObject;
					Paragraph paragraph;
					int num5;
					switch (num2)
					{
					case 0:
						goto IL_0284;
					case 1:
						num2 = 0;
						continue;
					case 2:
					{
						int num3 = 0;
						num2 = 26;
						continue;
					}
					case 3:
						num4 = this.Range.ᜁ().Count - 1;
						goto IL_0372;
					case 4:
					{
						int num3;
						if (num3 >= (documentObject as Paragraph).Items.Count)
						{
							num2 = 8;
							continue;
						}
						paragraph.Items.Insert(num3, (documentObject as Paragraph).Items[num3].Clone());
						num3++;
						num2 = 11;
						continue;
					}
					case 6:
						num2 = 21;
						continue;
					case 7:
						goto IL_0284;
					case 8:
						num2 = 27;
						continue;
					case 9:
						goto IL_0284;
					case 10:
						IL_01F1:
						num2 = 16;
						continue;
					case 11:
						goto IL_01F3;
					case 12:
						num2 = 23;
						continue;
					case 13:
						if (num5 == this.\u171A.Count - 1)
						{
							num2 = 30;
							continue;
						}
						goto IL_01CE;
					case 14:
						if (documentObject is Paragraph)
						{
							num2 = 10;
							continue;
						}
						goto IL_00E3;
					case 15:
						goto IL_03D0;
					case 16:
						if (num5 == 0)
						{
							num2 = 12;
							continue;
						}
						goto IL_00E3;
					case 17:
						if (!A_0.EndsWith(ClipboardData.b("慫", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_01CE;
					case 18:
						goto IL_0412;
					case 19:
						goto IL_03D0;
					case 20:
						if (true)
						{
						}
						num2 = 24;
						continue;
					case 21:
						num4 = 0;
						goto IL_0372;
					case 22:
						if (documentObject is Body)
						{
							num2 = 20;
							continue;
						}
						num2 = 34;
						continue;
					case 23:
						if (!A_0.StartsWith(ClipboardData.b("慫", num)))
						{
							num2 = 32;
							continue;
						}
						goto IL_00E3;
					case 24:
						if (documentObject is Paragraph)
						{
							num2 = 25;
							continue;
						}
						goto IL_01CE;
					case 25:
						num2 = 13;
						continue;
					case 26:
						goto IL_01F3;
					case 27:
						goto IL_0284;
					case 28:
						return;
					case 29:
						goto IL_0412;
					case 30:
						num2 = 17;
						continue;
					case 31:
						this.Separator.OwnerParagraph.Items.Add(documentObject);
						num2 = 7;
						continue;
					case 32:
					{
						int num6 = 0;
						num2 = 15;
						continue;
					}
					case 33:
					{
						int num6;
						if (num6 >= (documentObject as Paragraph).Items.Count)
						{
							num2 = 1;
							continue;
						}
						this.Separator.OwnerParagraph.Items.Add((documentObject as Paragraph).Items[num6].Clone());
						num6++;
						num2 = 19;
						continue;
					}
					case 34:
						if (documentObject is ParagraphBase)
						{
							num2 = 31;
							continue;
						}
						goto IL_0284;
					case 35:
						if (num5 >= this.\u171A.Count)
						{
							num2 = 28;
							continue;
						}
						documentObject = this.\u171A[num5];
						num2 = 22;
						continue;
					}
					if (this.Range.ᜁ().Count <= 0)
					{
						num2 = 6;
						continue;
					}
					num2 = 3;
					continue;
					IL_00E3:
					Body ownerTextBody = paragraph.OwnerTextBody;
					ownerTextBody.Items.Insert(paragraph.ឯ(), documentObject);
					num2 = 9;
					continue;
					IL_01CE:
					num2 = 14;
					continue;
					IL_0284:
					num5++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01F1;
					default:
						if (false)
						{
						}
						num2 = 18;
						continue;
					}
					IL_01F3:
					num2 = 4;
					continue;
					IL_0372:
					int num7 = num4;
					paragraph = this.Range.ᜁ()[num7] as Paragraph;
					num5 = 0;
					num2 = 29;
					continue;
					IL_03D0:
					num2 = 33;
					continue;
					IL_0412:
					num2 = 35;
				}
				return;
			}
			}
		}

		// Token: 0x06003C4A RID: 15434 RVA: 0x00380E8C File Offset: 0x0037FE8C
		private new void ᜁ()
		{
			switch (0)
			{
			default:
			{
				int num = 7;
				FieldMark fieldMark;
				for (;;)
				{
					Paragraph paragraph;
					switch (num)
					{
					case 0:
						if (this.Separator.NextSibling != null)
						{
							num = 5;
							continue;
						}
						return;
					case 1:
						goto IL_0166;
					case 2:
						goto IL_01B5;
					case 3:
					{
						if (base.OwnerParagraph == this.End.OwnerParagraph)
						{
							num = 12;
							continue;
						}
						paragraph = this.End.OwnerParagraph.Clone() as Paragraph;
						paragraph.ᜍ();
						int num2 = this.End.OwnerParagraph.ឯ();
						this.End.OwnerParagraph.OwnerTextBody.Items.Insert(num2, paragraph);
						int count = this.End.OwnerParagraph.Items.Count;
						int num3 = 0;
						num = 14;
						continue;
					}
					case 4:
					{
						paragraph.Items.Add(this.End.OwnerParagraph.Items[0]);
						int num3;
						num3++;
						num = 11;
						continue;
					}
					case 5:
						this.\u171D = (this.Separator.NextSibling as ParagraphBase).ParaItemCharFormat.ឱ() as CharacterFormat;
						num = 2;
						continue;
					case 6:
						fieldMark = new FieldMark(base.Document, FieldMarkType.FieldSeparator);
						num = 3;
						continue;
					case 8:
					{
						int count;
						int num3;
						if (num3 >= count)
						{
							num = 1;
							continue;
						}
						num = 10;
						continue;
					}
					case 9:
						goto IL_0075;
					case 10:
						if (this.End != this.End.OwnerParagraph.Items[0])
						{
							num = 4;
							continue;
						}
						goto IL_0166;
					case 11:
						IL_02A4:
						goto IL_00AA;
					case 12:
						base.OwnerParagraph.Items.Insert(this.End.ឯ(), fieldMark);
						num = 13;
						continue;
					case 13:
						goto IL_0075;
					case 14:
						goto IL_00AA;
					}
					if (this.Separator == null)
					{
						num = 6;
						continue;
					}
					num = 0;
					continue;
					IL_00AA:
					num = 8;
					continue;
					IL_0075:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_02A4;
					default:
						goto IL_0095;
					}
					IL_0166:
					paragraph.Items.Add(fieldMark);
					num = 9;
				}
				IL_0095:
				if (false)
				{
				}
				this.Separator = fieldMark;
				this.\u1715 = false;
				return;
				IL_01B5:
				if (true)
				{
				}
				return;
			}
			}
		}

		// Token: 0x06003C4B RID: 15435 RVA: 0x00381144 File Offset: 0x00380144
		private new void ᜁ(string A_0)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					this.\u171A.Clear();
					int num2 = 5;
					for (;;)
					{
						string text2;
						string text;
						int num4;
						string text3;
						DocumentObject documentObject2;
						DocumentObject documentObject3;
						DocumentObject documentObject;
						string text4;
						int num5;
						switch (num2)
						{
						case 0:
							text = text2;
							num2 = 12;
							continue;
						case 1:
							return;
						case 2:
							goto IL_02A0;
						case 3:
							goto IL_0400;
						case 4:
							goto IL_00DF;
						case 5:
						{
							if (A_0 == string.Empty)
							{
								num2 = 1;
								continue;
							}
							int num3 = this.NestedFieldCode.IndexOf(A_0);
							text = string.Empty;
							num4 = this.ᜀ(num3, ref text);
							text3 = string.Empty;
							text2 = A_0;
							num2 = 21;
							continue;
						}
						case 6:
							text3 += text2;
							documentObject = this.ᜂ(documentObject2, text2, ref documentObject3);
							num2 = 26;
							continue;
						case 7:
							goto IL_00EB;
						case 8:
							text4 = this.ᜁ(documentObject2);
							num2 = 25;
							continue;
						case 9:
							text3 += text;
							num2 = 17;
							continue;
						case 10:
							goto IL_00DF;
						case 11:
							goto IL_026F;
						case 12:
							goto IL_02D3;
						case 13:
							text = text.Replace(ClipboardData.b("恬", num), string.Empty);
							num2 = 3;
							continue;
						case 14:
							this.\u171A.Add(documentObject);
							num2 = 19;
							continue;
						case 15:
							if (documentObject3 != null)
							{
								num2 = 22;
								continue;
							}
							goto IL_0249;
						case 16:
							goto IL_026F;
						case 17:
							if (text.Contains(ClipboardData.b("恬", num)))
							{
								num2 = 13;
								continue;
							}
							goto IL_0400;
						case 18:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00EB;
							default:
								if (false)
								{
								}
								if (num5 == num4)
								{
									num2 = 29;
									continue;
								}
								goto IL_0103;
							}
							break;
						case 19:
							if (true)
							{
							}
							goto IL_0370;
						case 20:
							if (text != string.Empty)
							{
								num2 = 9;
								continue;
							}
							goto IL_0103;
						case 21:
							if (text2.Length < text.Length)
							{
								num2 = 0;
								continue;
							}
							goto IL_02D3;
						case 22:
							num5 = this.Range.ᜁ().IndexOf(documentObject3);
							this.\u1719.Clear();
							this.\u1718 = false;
							documentObject3 = null;
							num2 = 32;
							continue;
						case 23:
							if (documentObject2 is ParagraphBase)
							{
								num2 = 8;
								continue;
							}
							text4 = this.ᜃ(documentObject2);
							num2 = 24;
							continue;
						case 24:
							goto IL_0329;
						case 25:
							goto IL_0329;
						case 26:
							goto IL_00DF;
						case 27:
							if (A_0.Length < (text3 + text4).Length)
							{
								num2 = 6;
								continue;
							}
							text3 += text4;
							documentObject = this.ᜂ(documentObject2, null, ref documentObject3);
							num2 = 10;
							continue;
						case 28:
							if (!(text3 == A_0))
							{
								num2 = 31;
								continue;
							}
							goto IL_049B;
						case 29:
							num2 = 20;
							continue;
						case 30:
							if (num5 >= this.Range.ᜁ().Count - 1)
							{
								num2 = 2;
								continue;
							}
							documentObject2 = this.Range.ᜁ()[num5] as DocumentObject;
							num2 = 23;
							continue;
						case 31:
							num5++;
							num2 = 11;
							continue;
						case 32:
							goto IL_0249;
						}
						break;
						IL_00DF:
						num2 = 7;
						continue;
						IL_00EB:
						if (documentObject != null)
						{
							num2 = 14;
							continue;
						}
						goto IL_0370;
						IL_0103:
						num2 = 27;
						continue;
						IL_0249:
						num2 = 28;
						continue;
						IL_026F:
						num2 = 30;
						continue;
						IL_02D3:
						text4 = string.Empty;
						this.\u1717 = false;
						this.\u1718 = false;
						this.\u1719.Clear();
						num5 = num4;
						num2 = 16;
						continue;
						IL_0329:
						documentObject = null;
						documentObject3 = null;
						num2 = 18;
						continue;
						IL_0370:
						text2 = A_0.Substring(text3.Length);
						num2 = 15;
						continue;
						IL_0400:
						documentObject = this.ᜂ(documentObject2, text, ref documentObject3);
						num2 = 4;
					}
				}
				return;
				IL_02A0:
				IL_049B:
				this.\u1717 = false;
				this.\u1718 = false;
				this.\u1719.Clear();
				return;
			}
		}

		// Token: 0x06003C4C RID: 15436 RVA: 0x00381608 File Offset: 0x00380608
		private DocumentObject ᜂ(DocumentObject A_0, string A_1, ref DocumentObject A_2)
		{
			int num = 6;
			DocumentObject documentObject;
			for (;;)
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
					switch (num)
					{
					case 0:
						goto IL_007C;
					case 1:
						return documentObject;
					case 2:
					{
						List<DocumentObject> list = this.ᜀ(A_0, A_1, ref A_2);
						int num2 = 0;
						num = 0;
						continue;
					}
					case 3:
						return documentObject;
					case 4:
					{
						List<DocumentObject> list;
						documentObject = list[list.Count - 1];
						num = 10;
						continue;
					}
					case 5:
						goto IL_007C;
					case 7:
						if (A_0 is Paragraph)
						{
							num = 2;
							continue;
						}
						documentObject = this.ᜀ(A_0);
						num = 1;
						continue;
					case 8:
						documentObject = this.ᜁ(A_0, A_1, ref A_2);
						num = 3;
						continue;
					case 9:
					{
						List<DocumentObject> list;
						int num2;
						if (num2 >= list.Count - 1)
						{
							num = 4;
							continue;
						}
						this.\u171A.Add(list[num2]);
						num2++;
						num = 5;
						continue;
					}
					case 10:
						return documentObject;
					}
					break;
					IL_007C:
					num = 9;
					continue;
				}
				if (true)
				{
				}
				if (A_0 is ParagraphBase)
				{
					num = 8;
				}
				else
				{
					num = 7;
				}
			}
			return documentObject;
		}

		// Token: 0x06003C4D RID: 15437 RVA: 0x0038175C File Offset: 0x0038075C
		private new DocumentObject ᜀ(DocumentObject A_0)
		{
			switch (0)
			{
			default:
			{
				DocumentObject documentObject;
				for (;;)
				{
					IL_0037:
					documentObject = A_0.Clone();
					Table table = documentObject as Table;
					Table table2 = A_0 as Table;
					int num = 0;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0134:
						num2 = 6;
						break;
					default:
						if (false)
						{
						}
						num2 = 5;
						break;
					}
					int num3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0084;
						case 1:
							return documentObject;
						case 2:
							goto IL_00D0;
						case 3:
							if (num >= table2.Rows.Count)
							{
								num2 = 1;
								continue;
							}
							num3 = 0;
							num2 = 0;
							continue;
						case 4:
							if (num3 >= table2.Rows[num].Cells.Count)
							{
								num2 = 7;
								continue;
							}
							goto IL_00F8;
						case 5:
							goto IL_00D0;
						case 6:
							if (true)
							{
							}
							goto IL_0084;
						case 7:
							num++;
							num2 = 2;
							continue;
						}
						goto IL_0037;
						IL_0084:
						num2 = 4;
						continue;
						IL_00D0:
						num2 = 3;
					}
					IL_00F8:
					this.ᜀ(table2.Rows[num].Cells[num3], table.Rows[num].Cells[num3]);
					num3++;
					goto IL_0134;
				}
				return documentObject;
			}
			}
		}

		// Token: 0x06003C4E RID: 15438 RVA: 0x003818B8 File Offset: 0x003808B8
		private new void ᜀ(Body A_0, Body A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					A_1.Items.InnerList.Clear();
					int num = 0;
					int num2 = 10;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							DocumentObject documentObject;
							if (documentObject != null)
							{
								num2 = 4;
								continue;
							}
							goto IL_00E2;
						}
						case 1:
							return;
						case 2:
							goto IL_015D;
						case 3:
							goto IL_00E2;
						case 4:
						{
							DocumentObject documentObject;
							num = A_0.Items.IndexOf(documentObject);
							this.\u1719.Clear();
							this.\u1718 = false;
							documentObject = null;
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						case 5:
						{
							if (num >= A_0.Items.Count)
							{
								num2 = 1;
								continue;
							}
							DocumentObject documentObject = null;
							num2 = 9;
							continue;
						}
						case 6:
							try
							{
								num2 = 0;
								for (;;)
								{
									switch (num2)
									{
									case 1:
										goto IL_01BC;
									case 2:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_01BC;
										default:
											goto IL_020F;
										}
										break;
									case 4:
										num2 = 2;
										continue;
									}
									IL_01B3:
									num2 = 1;
									continue;
									goto IL_01B3;
									IL_01BC:
									List<DocumentObject>.Enumerator enumerator;
									if (!enumerator.MoveNext())
									{
										num2 = 4;
									}
									else
									{
										DocumentObject documentObject2 = enumerator.Current;
										A_1.Items.Add(documentObject2);
										num2 = 3;
									}
								}
								IL_020F:
								if (false)
								{
								}
								goto IL_0096;
							}
							finally
							{
								List<DocumentObject>.Enumerator enumerator;
								((IDisposable)enumerator).Dispose();
							}
							return;
							IL_0096:
							num2 = 0;
							continue;
						case 7:
							goto IL_00E2;
						case 8:
						{
							DocumentObject documentObject;
							List<DocumentObject> list = this.ᜀ(A_0.Items[num], null, ref documentObject);
							List<DocumentObject>.Enumerator enumerator = list.GetEnumerator();
							num2 = 6;
							continue;
						}
						case 9:
							if (A_0.Items[num] is Paragraph)
							{
								num2 = 8;
								continue;
							}
							A_1.Items.Add(this.ᜀ(A_0.Items[num]));
							num2 = 7;
							continue;
						case 10:
							goto IL_015D;
						}
						break;
						IL_00E2:
						num++;
						num2 = 2;
						continue;
						IL_015D:
						num2 = 5;
					}
				}
				return;
			}
		}

		// Token: 0x06003C4F RID: 15439 RVA: 0x00381B00 File Offset: 0x00380B00
		private new DocumentObject ᜁ(DocumentObject A_0, string A_1, ref DocumentObject A_2)
		{
			switch (0)
			{
			default:
			{
				DocumentObject documentObject;
				for (;;)
				{
					IL_00AE:
					documentObject = A_0.Clone();
					for (;;)
					{
						IL_00B5:
						int num = 29;
						for (;;)
						{
							int num2;
							int num3;
							switch (num)
							{
							case 0:
								if (num2 >= (A_0 as Field).Range.ᜁ().Count - 1)
								{
									num = 13;
									continue;
								}
								num = 22;
								continue;
							case 1:
							{
								DocumentObject documentObject2;
								if (documentObject2 == null)
								{
									num = 14;
									continue;
								}
								Paragraph paragraph;
								paragraph.Items.Add(documentObject2.Clone());
								documentObject2 = (A_0 as Field).Separator.NextSibling as DocumentObject;
								num = 16;
								continue;
							}
							case 2:
								if ((A_0 as Field).Range.ᜁ().Contains((A_0 as Field).Separator))
								{
									num = 35;
									continue;
								}
								num = 27;
								continue;
							case 3:
								if (num2 != (A_0 as Field).Range.ᜁ().Count - 2)
								{
									num = 28;
									continue;
								}
								goto IL_0152;
							case 4:
								if ((A_0 as Field).Type != FieldType.FieldHyperlink)
								{
									num = 23;
									continue;
								}
								goto IL_02A9;
							case 5:
								num = 31;
								continue;
							case 6:
								goto IL_03F7;
							case 7:
							{
								Paragraph paragraph = ((A_0 as Field).Range.ᜁ()[num2] as DocumentObject).Clone() as Paragraph;
								paragraph.ᜍ();
								DocumentObject documentObject2 = (A_0 as Field).Separator.NextSibling as DocumentObject;
								num = 9;
								continue;
							}
							case 8:
								num3 = (A_0 as Field).Range.ᜁ().IndexOf((A_0 as Field).Separator.OwnerParagraph);
								num = 6;
								continue;
							case 9:
								goto IL_00FA;
							case 10:
								goto IL_040A;
							case 11:
								num = 26;
								continue;
							case 12:
								return documentObject;
							case 13:
								goto IL_0152;
							case 14:
							{
								Paragraph paragraph;
								documentObject = paragraph;
								if (true)
								{
								}
								num = 33;
								continue;
							}
							case 15:
								if (((A_0 as Field).Range.ᜁ()[num2] as Paragraph).LastItem != (A_0 as Field).Separator)
								{
									num = 7;
									continue;
								}
								goto IL_055C;
							case 16:
								goto IL_00FA;
							case 17:
								goto IL_040A;
							case 18:
								goto IL_03F7;
							case 19:
								num = 30;
								continue;
							case 20:
								num = 15;
								continue;
							case 21:
								(documentObject as TextRange).Text = A_1;
								num = 25;
								continue;
							case 22:
								if ((A_0 as Field).Range.ᜁ()[num2] == (A_0 as Field).Separator.OwnerParagraph)
								{
									num = 20;
									continue;
								}
								documentObject = ((A_0 as Field).Range.ᜁ()[num2] as DocumentObject).Clone();
								num = 36;
								continue;
							case 23:
								num3 = 0;
								num = 2;
								continue;
							case 24:
								num = 4;
								continue;
							case 25:
								return documentObject;
							case 26:
								if (documentObject is TextRange)
								{
									num = 21;
									continue;
								}
								return documentObject;
							case 27:
								if ((A_0 as Field).Range.ᜁ().Contains((A_0 as Field).Separator.OwnerParagraph))
								{
									num = 8;
									continue;
								}
								goto IL_03F7;
							case 28:
								this.\u171A.Add(documentObject);
								num = 34;
								continue;
							case 29:
								if (A_0 is Field)
								{
									num = 5;
									continue;
								}
								goto IL_02A9;
							case 30:
								if ((A_0 as Field).End != null)
								{
									num = 24;
									continue;
								}
								goto IL_02A9;
							case 31:
								if ((A_0 as Field).Separator == null)
								{
									goto IL_02A9;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00B5;
								default:
									if (false)
									{
									}
									num = 19;
									continue;
								}
								break;
							case 32:
								if (!string.IsNullOrEmpty(A_1))
								{
									num = 11;
									continue;
								}
								return documentObject;
							case 33:
								goto IL_01C5;
							case 34:
								goto IL_055C;
							case 35:
								num3 = (A_0 as Field).Range.ᜁ().IndexOf((A_0 as Field).Separator) + 1;
								num = 18;
								continue;
							case 36:
								goto IL_01C5;
							}
							goto IL_00AE;
							IL_00FA:
							num = 1;
							continue;
							IL_0152:
							A_2 = (A_0 as Field).Range.ᜁ()[(A_0 as Field).Range.ᜁ().Count - 1] as DocumentObject;
							num = 12;
							continue;
							IL_01C5:
							num = 3;
							continue;
							IL_02A9:
							num = 32;
							continue;
							IL_03F7:
							num2 = num3;
							num = 10;
							continue;
							IL_040A:
							num = 0;
							continue;
							IL_055C:
							num2++;
							num = 17;
						}
					}
				}
				return documentObject;
			}
			}
		}

		// Token: 0x06003C50 RID: 15440 RVA: 0x0038208C File Offset: 0x0038108C
		private new List<DocumentObject> ᜀ(DocumentObject A_0, string A_1, ref DocumentObject A_2)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				List<DocumentObject> list;
				Paragraph paragraph;
				for (;;)
				{
					list = new List<DocumentObject>();
					paragraph = A_0.Clone() as Paragraph;
					paragraph.ᜍ();
					int num2 = 20;
					for (;;)
					{
						DocumentObject documentObject;
						int num3;
						string text;
						string text2;
						int num4;
						switch (num2)
						{
						case 0:
						{
							bool flag;
							if (!flag)
							{
								num2 = 37;
								continue;
							}
							goto IL_05DF;
						}
						case 1:
						{
							ParagraphBase paragraphBase;
							bool flag = this.ᜀ(paragraphBase, documentObject, paragraph, ref list);
							A_2 = (paragraphBase as Field).Range.ᜁ()[(paragraphBase as Field).Range.ᜁ().Count - 1] as DocumentObject;
							num2 = 30;
							continue;
						}
						case 2:
						{
							ParagraphBase paragraphBase;
							if ((paragraphBase as Field).End != null)
							{
								num2 = 9;
								continue;
							}
							goto IL_0434;
						}
						case 3:
							num2 = 14;
							continue;
						case 4:
							goto IL_0300;
						case 5:
							goto IL_0324;
						case 6:
							if (A_1 != null)
							{
								num2 = 24;
								continue;
							}
							goto IL_011A;
						case 7:
							num2 = 2;
							continue;
						case 8:
							num2 = 18;
							continue;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_04EF;
							default:
								if (false)
								{
								}
								num2 = 36;
								continue;
							}
							break;
						case 10:
						{
							ParagraphBase paragraphBase;
							if (paragraphBase is Field)
							{
								num2 = 3;
								continue;
							}
							goto IL_0434;
						}
						case 11:
							num3 = (A_0 as Paragraph).Items.IndexOf(A_2);
							this.\u1719.Clear();
							this.\u1718 = false;
							A_2 = null;
							num2 = 32;
							continue;
						case 12:
							if (A_1.EndsWith(ClipboardData.b("慫", num)))
							{
								num2 = 19;
								continue;
							}
							goto IL_0513;
						case 13:
							if (text != null)
							{
								num2 = 21;
								continue;
							}
							goto IL_0300;
						case 14:
						{
							ParagraphBase paragraphBase;
							if ((paragraphBase as Field).Separator != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_0434;
						}
						case 15:
							text2 = text;
							num2 = 29;
							continue;
						case 16:
							text = text.Substring(text2.Length);
							num2 = 28;
							continue;
						case 17:
							if (text2.Contains(A_1))
							{
								num2 = 44;
								continue;
							}
							goto IL_014C;
						case 18:
							if (!text.Contains(text2))
							{
								num2 = 15;
								continue;
							}
							goto IL_05C1;
						case 19:
							A_1 = A_1.Remove(A_1.Length - 1);
							num2 = 39;
							continue;
						case 20:
							if (A_1 != null)
							{
								num2 = 46;
								continue;
							}
							goto IL_0513;
						case 21:
							if (true)
							{
							}
							num2 = 35;
							continue;
						case 22:
						{
							if (num3 >= (A_0 as Paragraph).Items.Count)
							{
								num2 = 26;
								continue;
							}
							ParagraphBase paragraphBase = (A_0 as Paragraph).Items[num3];
							documentObject = paragraphBase.Clone();
							bool u = this.\u1717;
							this.\u1717 = false;
							text2 = this.ᜁ((A_0 as Paragraph).Items[num3]);
							this.\u1717 = u;
							bool flag = false;
							num2 = 10;
							continue;
						}
						case 23:
							if (documentObject is TextRange)
							{
								num2 = 43;
								continue;
							}
							goto IL_011A;
						case 24:
							num2 = 23;
							continue;
						case 25:
							if (!string.IsNullOrEmpty(text))
							{
								num2 = 16;
								continue;
							}
							goto IL_0490;
						case 26:
							goto IL_0353;
						case 27:
							if (num3 == num4)
							{
								num2 = 33;
								continue;
							}
							goto IL_014C;
						case 28:
							goto IL_0490;
						case 29:
							goto IL_05C1;
						case 30:
							goto IL_011A;
						case 31:
							goto IL_0324;
						case 32:
							goto IL_0563;
						case 33:
							num2 = 17;
							continue;
						case 34:
							if (A_2 != null)
							{
								num2 = 11;
								continue;
							}
							goto IL_0563;
						case 35:
							if (!(text == string.Empty))
							{
								num2 = 4;
								continue;
							}
							goto IL_05DF;
						case 36:
						{
							ParagraphBase paragraphBase;
							if ((paragraphBase as Field).Type != FieldType.FieldHyperlink)
							{
								num2 = 1;
								continue;
							}
							goto IL_0434;
						}
						case 37:
							paragraph.Items.Add(documentObject);
							num2 = 13;
							continue;
						case 38:
							goto IL_011A;
						case 39:
							goto IL_0513;
						case 40:
							text2 = A_1;
							num2 = 42;
							continue;
						case 41:
							if (text2.Contains(text))
							{
								num2 = 8;
								continue;
							}
							goto IL_05C1;
						case 42:
							goto IL_014C;
						case 43:
							num2 = 27;
							continue;
						case 44:
							num2 = 45;
							continue;
						case 45:
							if (!text2.StartsWith(A_1))
							{
								goto IL_04EF;
							}
							goto IL_014C;
						case 46:
							num2 = 12;
							continue;
						}
						break;
						IL_011A:
						num2 = 25;
						continue;
						IL_014C:
						num2 = 41;
						continue;
						IL_0300:
						num2 = 34;
						continue;
						IL_0324:
						num2 = 22;
						continue;
						IL_0434:
						num2 = 6;
						continue;
						IL_0490:
						num2 = 0;
						continue;
						IL_04EF:
						num2 = 40;
						continue;
						IL_0513:
						text2 = string.Empty;
						text = A_1;
						num4 = this.ᜀ(A_0, A_1);
						num3 = num4;
						num2 = 5;
						continue;
						IL_0563:
						num3++;
						num2 = 31;
						continue;
						IL_05C1:
						(documentObject as TextRange).Text = text2;
						num2 = 38;
					}
				}
				IL_0353:
				IL_05DF:
				list.Add(paragraph);
				return list;
			}
			}
		}

		// Token: 0x06003C51 RID: 15441 RVA: 0x00382680 File Offset: 0x00381680
		private new bool ᜀ(ParagraphBase A_0, DocumentObject A_1, Paragraph A_2, ref List<DocumentObject> A_3)
		{
			switch (0)
			{
			default:
			{
				bool flag;
				for (;;)
				{
					flag = false;
					int num = 0;
					int num2 = 18;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							A_3.Add(A_2);
							A_3.Add(A_1);
							num2 = 23;
							continue;
						case 1:
							if (A_1 is Body)
							{
								num2 = 7;
								continue;
							}
							goto IL_00D1;
						case 2:
							if ((A_0 as Field).Range.ᜁ()[num3] == (A_0 as Field).Separator.OwnerParagraph)
							{
								num2 = 14;
								continue;
							}
							A_1 = ((A_0 as Field).Range.ᜁ()[num3] as DocumentObject).Clone();
							num2 = 16;
							continue;
						case 3:
							if (true)
							{
							}
							goto IL_00D1;
						case 4:
							num = (A_0 as Field).Range.ᜁ().IndexOf((A_0 as Field).Separator) + 1;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0366;
							default:
								if (false)
								{
								}
								num2 = 22;
								continue;
							}
							break;
						case 5:
							if ((A_0 as Field).Range.ᜁ().Contains((A_0 as Field).Separator.OwnerParagraph))
							{
								num2 = 8;
								continue;
							}
							goto IL_013E;
						case 6:
							goto IL_0446;
						case 7:
							flag = true;
							num2 = 3;
							continue;
						case 8:
							num = (A_0 as Field).Range.ᜁ().IndexOf((A_0 as Field).Separator.OwnerParagraph);
							num2 = 26;
							continue;
						case 9:
							if (num3 != (A_0 as Field).Range.ᜁ().Count - 2)
							{
								num2 = 10;
								continue;
							}
							return flag;
						case 10:
							num2 = 27;
							continue;
						case 11:
							goto IL_01C0;
						case 12:
							if (((A_0 as Field).Range.ᜁ()[num3] as Paragraph).LastItem != (A_0 as Field).Separator)
							{
								goto IL_0366;
							}
							goto IL_01C0;
						case 13:
							goto IL_041E;
						case 14:
							num2 = 12;
							continue;
						case 15:
						{
							Paragraph paragraph = ((A_0 as Field).Range.ᜁ()[num3] as DocumentObject).Clone() as Paragraph;
							A_2.ᜍ();
							DocumentObject documentObject = (A_0 as Field).Separator.NextSibling as DocumentObject;
							num2 = 20;
							continue;
						}
						case 16:
							goto IL_041E;
						case 17:
							return flag;
						case 18:
							if ((A_0 as Field).Range.ᜁ().Contains((A_0 as Field).Separator))
							{
								num2 = 4;
								continue;
							}
							num2 = 5;
							continue;
						case 19:
							if (num3 >= (A_0 as Field).Range.ᜁ().Count - 1)
							{
								num2 = 17;
								continue;
							}
							num2 = 2;
							continue;
						case 20:
							goto IL_0446;
						case 21:
							goto IL_024C;
						case 22:
							goto IL_013E;
						case 23:
							goto IL_01C0;
						case 24:
						{
							Paragraph paragraph;
							A_1 = paragraph;
							num2 = 13;
							continue;
						}
						case 25:
						{
							DocumentObject documentObject;
							if (documentObject == null)
							{
								num2 = 24;
								continue;
							}
							Paragraph paragraph;
							paragraph.Items.Add(documentObject.Clone());
							documentObject = (A_0 as Field).Separator.NextSibling as DocumentObject;
							num2 = 6;
							continue;
						}
						case 26:
							goto IL_013E;
						case 27:
							if (A_1 is Body)
							{
								num2 = 0;
								continue;
							}
							A_2.Items.Add(A_1);
							num2 = 11;
							continue;
						case 28:
							goto IL_024C;
						}
						break;
						IL_00D1:
						num2 = 9;
						continue;
						IL_013E:
						num3 = num;
						num2 = 28;
						continue;
						IL_01C0:
						num3++;
						num2 = 21;
						continue;
						IL_024C:
						num2 = 19;
						continue;
						IL_0366:
						num2 = 15;
						continue;
						IL_041E:
						num2 = 1;
						continue;
						IL_0446:
						num2 = 25;
					}
				}
				return flag;
			}
			}
		}

		// Token: 0x06003C52 RID: 15442 RVA: 0x00382B04 File Offset: 0x00381B04
		private new int ᜀ(DocumentObject A_0, string A_1)
		{
			int num = 14;
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					num2 = 0;
					string text = string.Empty;
					if (true)
					{
					}
					int num3 = 2;
					for (;;)
					{
						int num4;
						string text2;
						int num5;
						switch (num3)
						{
						case 0:
							if (num4 >= (A_0 as Paragraph).Items.Count)
							{
								num3 = 13;
								continue;
							}
							text += this.ᜁ((A_0 as Paragraph).Items[num4]);
							num3 = 11;
							continue;
						case 1:
							num2 = num4 + 1;
							num3 = 16;
							continue;
						case 2:
							if (A_1 != null)
							{
								num3 = 10;
								continue;
							}
							return num2;
						case 3:
							goto IL_0196;
						case 4:
							goto IL_0196;
						case 5:
							goto IL_009B;
						case 6:
							goto IL_01D8;
						case 7:
							if (text2.EndsWith(ClipboardData.b("祳", num)))
							{
								num3 = 9;
								continue;
							}
							goto IL_01D8;
						case 8:
							return num2;
						case 9:
							text2 = text2.Remove(text2.Length - 1);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009B;
							default:
								if (false)
								{
								}
								num3 = 6;
								continue;
							}
							break;
						case 10:
						{
							bool u = this.\u1717;
							this.\u1717 = false;
							text2 = this.ᜃ(A_0);
							this.\u1717 = u;
							num3 = 7;
							continue;
						}
						case 11:
							if (num5 == text.Length)
							{
								num3 = 1;
								continue;
							}
							num3 = 12;
							continue;
						case 12:
							if (num5 < text.Length)
							{
								num3 = 5;
								continue;
							}
							num4++;
							num3 = 4;
							continue;
						case 13:
							return num2;
						case 14:
							num4 = 0;
							num3 = 3;
							continue;
						case 15:
							if (num5 > 0)
							{
								num3 = 14;
								continue;
							}
							return num2;
						case 16:
							return num2;
						}
						break;
						IL_009B:
						A_1 = text.Substring(num5);
						num2 = num4;
						num3 = 8;
						continue;
						IL_0196:
						num3 = 0;
						continue;
						IL_01D8:
						num5 = text2.IndexOf(A_1);
						num3 = 15;
					}
				}
				return num2;
			}
			}
		}

		// Token: 0x06003C53 RID: 15443 RVA: 0x00382D5C File Offset: 0x00381D5C
		private new int ᜀ(int A_0, ref string A_1)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					string text = this.Code;
					this.\u1717 = false;
					this.\u1719.Clear();
					this.\u1718 = false;
					string text2 = string.Empty;
					int num = 0;
					int num2 = 10;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0180;
						case 1:
							if (this.\u1718)
							{
								num2 = 2;
								continue;
							}
							A_1 = text.Substring(A_0);
							A_0 = num;
							num2 = 3;
							continue;
						case 2:
						{
							if (true)
							{
							}
							Field field = this.\u1719.Pop();
							num2 = 19;
							continue;
						}
						case 3:
							goto IL_012F;
						case 4:
							num2 = 1;
							continue;
						case 5:
							A_0 = num + 1;
							num2 = 20;
							continue;
						case 6:
							goto IL_01B3;
						case 7:
						{
							DocumentObject documentObject;
							if (documentObject is ParagraphBase)
							{
								num2 = 16;
								continue;
							}
							text2 = this.ᜃ(documentObject);
							num2 = 13;
							continue;
						}
						case 8:
						{
							if (num >= this.Range.ᜁ().Count)
							{
								num2 = 6;
								continue;
							}
							DocumentObject documentObject = this.Range.ᜁ()[num] as DocumentObject;
							num2 = 7;
							continue;
						}
						case 9:
						{
							Field field;
							A_0 = this.Range.ᜁ().IndexOf(field.Separator.OwnerParagraph) + 1;
							num2 = 17;
							continue;
						}
						case 10:
							goto IL_0185;
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0185;
							default:
								if (false)
								{
								}
								num2 = 15;
								continue;
							}
							break;
						case 12:
							if (!this.\u1717)
							{
								num2 = 11;
								continue;
							}
							goto IL_031F;
						case 13:
							goto IL_01E1;
						case 14:
							goto IL_0185;
						case 15:
							if (A_0 == text.Length)
							{
								num2 = 5;
								continue;
							}
							num2 = 21;
							continue;
						case 16:
						{
							DocumentObject documentObject;
							text2 = this.ᜁ(documentObject);
							num2 = 18;
							continue;
						}
						case 17:
							goto IL_00D4;
						case 18:
							goto IL_01E1;
						case 19:
						{
							Field field;
							if (field.Separator.ឯ() == field.Separator.OwnerParagraph.Items.Count - 1)
							{
								num2 = 9;
								continue;
							}
							A_1 = text.Substring(A_0);
							A_0 = this.Range.ᜁ().IndexOf(field.Separator.OwnerParagraph);
							num2 = 0;
							continue;
						}
						case 20:
							goto IL_031A;
						case 21:
							if (A_0 < text.Length)
							{
								num2 = 4;
								continue;
							}
							num++;
							num2 = 14;
							continue;
						}
						break;
						IL_0185:
						num2 = 8;
						continue;
						IL_01E1:
						text += text2;
						num2 = 12;
					}
				}
				IL_00D4:
				IL_012F:
				IL_0180:
				IL_01B3:
				IL_031A:
				IL_031F:
				this.\u1717 = false;
				this.\u1719.Clear();
				this.\u1718 = false;
				return A_0;
			}
		}

		// Token: 0x06003C54 RID: 15444 RVA: 0x003830A4 File Offset: 0x003820A4
		private new void ᜀ()
		{
			for (;;)
			{
				int num = this.Range.Count - 1;
				int num2 = 20;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (!this.\u1717)
						{
							num2 = 22;
							continue;
						}
						goto IL_02DD;
					case 1:
					{
						DocumentObject documentObject;
						this.Range.ᜁ().Remove(documentObject);
						Body body;
						body.Items.Remove(documentObject);
						num2 = 15;
						continue;
					}
					case 2:
					{
						DocumentObject documentObject;
						if (documentObject != this.Separator)
						{
							num2 = 14;
							continue;
						}
						goto IL_031C;
					}
					case 3:
						goto IL_02DD;
					case 4:
					{
						DocumentObject documentObject;
						Body body = (documentObject as Paragraph).OwnerTextBody;
						num2 = 0;
						continue;
					}
					case 5:
						goto IL_0192;
					case 6:
					{
						if (num < 0)
						{
							num2 = 18;
							continue;
						}
						DocumentObject documentObject = this.Range.ᜁ()[num] as DocumentObject;
						num2 = 11;
						continue;
					}
					case 7:
					{
						DocumentObject documentObject;
						if (documentObject is Paragraph)
						{
							num2 = 4;
							continue;
						}
						num2 = 19;
						continue;
					}
					case 8:
					{
						DocumentObject documentObject;
						if (documentObject is ParagraphBase)
						{
							num2 = 12;
							continue;
						}
						num2 = 7;
						continue;
					}
					case 9:
						IL_0304:
						if (!this.\u1717)
						{
							num2 = 10;
							continue;
						}
						goto IL_031C;
					case 10:
						num2 = 13;
						continue;
					case 11:
					{
						DocumentObject documentObject;
						if (documentObject != this.End)
						{
							num2 = 16;
							continue;
						}
						goto IL_020A;
					}
					case 12:
					{
						DocumentObject documentObject;
						this.Range.ᜁ().Remove(documentObject);
						base.OwnerParagraph.Items.Remove(documentObject);
						num2 = 24;
						continue;
					}
					case 13:
					{
						DocumentObject documentObject;
						if ((documentObject as Paragraph).Items.Count == 0)
						{
							num2 = 23;
							continue;
						}
						goto IL_020A;
					}
					case 14:
						num2 = 8;
						continue;
					case 15:
						goto IL_020A;
					case 16:
						num2 = 2;
						continue;
					case 17:
						if (!this.\u1717)
						{
							num2 = 1;
							continue;
						}
						goto IL_020A;
					case 18:
						goto IL_01AF;
					case 19:
					{
						DocumentObject documentObject;
						if (documentObject is Table)
						{
							num2 = 25;
							continue;
						}
						goto IL_020A;
					}
					case 20:
						goto IL_0192;
					case 21:
						goto IL_020A;
					case 22:
					{
						if (true)
						{
						}
						DocumentObject documentObject;
						this.ᜀ(documentObject as Paragraph);
						num2 = 3;
						continue;
					}
					case 23:
					{
						DocumentObject documentObject;
						this.Range.ᜁ().Remove(documentObject);
						Body body;
						body.Items.Remove(documentObject);
						num2 = 21;
						continue;
					}
					case 24:
						goto IL_020A;
					case 25:
					{
						DocumentObject documentObject;
						Body body = (documentObject as Table).OwnerTextBody;
						num2 = 17;
						continue;
					}
					}
					break;
					IL_0192:
					num2 = 6;
					continue;
					IL_020A:
					num--;
					num2 = 5;
					continue;
					IL_02DD:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0304;
					default:
						if (false)
						{
						}
						num2 = 9;
						break;
					}
				}
			}
			IL_01AF:
			IL_031C:
			this.\u1715 = false;
		}

		// Token: 0x06003C55 RID: 15445 RVA: 0x003833D4 File Offset: 0x003823D4
		private new void ᜀ(Paragraph A_0)
		{
			for (;;)
			{
				int num = A_0.Items.Count - 1;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (this.End.OwnerParagraph == A_0)
						{
							num2 = 15;
							continue;
						}
						goto IL_014E;
					case 1:
						goto IL_00BB;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_014E;
						default:
							goto IL_01CC;
						}
						break;
					case 3:
					{
						ParagraphBase paragraphBase;
						A_0.Items.Remove(paragraphBase);
						num2 = 10;
						continue;
					}
					case 4:
						goto IL_012F;
					case 5:
						num = A_0.Items.IndexOf(this.End);
						num2 = 1;
						continue;
					case 6:
					{
						if (num < 0)
						{
							num2 = 12;
							continue;
						}
						ParagraphBase paragraphBase = A_0.Items[num];
						num2 = 0;
						continue;
					}
					case 7:
						if (!this.\u1717)
						{
							num2 = 3;
							continue;
						}
						goto IL_00BB;
					case 8:
					{
						ParagraphBase paragraphBase;
						if (paragraphBase != this.End)
						{
							num2 = 9;
							continue;
						}
						goto IL_00BB;
					}
					case 9:
						num2 = 14;
						continue;
					case 10:
						goto IL_00BB;
					case 11:
						goto IL_012F;
					case 12:
						return;
					case 13:
						if (num > A_0.Items.IndexOf(this.End))
						{
							num2 = 5;
							continue;
						}
						goto IL_014E;
					case 14:
					{
						ParagraphBase paragraphBase;
						if (paragraphBase == this.Separator)
						{
							num2 = 2;
							continue;
						}
						num2 = 7;
						continue;
					}
					case 15:
						if (true)
						{
						}
						num2 = 13;
						continue;
					}
					break;
					IL_00BB:
					num--;
					num2 = 11;
					continue;
					IL_012F:
					num2 = 6;
					continue;
					IL_014E:
					num2 = 8;
				}
			}
			return;
			IL_01CC:
			if (false)
			{
			}
			this.\u1717 = true;
		}

		// Token: 0x06003C56 RID: 15446 RVA: 0x003835B8 File Offset: 0x003825B8
		private new void ᜀ(Paragraph A_0, bool A_1, ref string A_2)
		{
			for (;;)
			{
				IL_0014:
				bool u = this.\u1717;
				this.\u1717 = false;
				A_2 = this.ᜃ(A_0) + A_2;
				this.\u1717 = u;
				for (;;)
				{
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							A_2 = A_2.TrimEnd(new char[] { '\r' });
							num = 1;
							continue;
						case 1:
							goto IL_007E;
						case 2:
							if (A_1)
							{
								if (true)
								{
								}
								num = 0;
								continue;
							}
							return;
						}
						goto IL_0014;
					}
					IL_007E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0094;
					}
				}
			}
			IL_0094:
			if (false)
			{
			}
		}

		// Token: 0x06003C57 RID: 15447 RVA: 0x00383664 File Offset: 0x00382664
		private new string ᜀ(ParagraphBase A_0)
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num = 10;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0 is TextRange)
						{
							num = 7;
							continue;
						}
						return text;
					case 1:
						if (A_0 != this)
						{
							num = 9;
							continue;
						}
						goto IL_0063;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_018F;
						}
						if (false)
						{
						}
						num = 4;
						continue;
					case 3:
						return text;
					case 4:
						if ((A_0 as Field).Type == FieldType.FieldMergeField)
						{
							num = 13;
							continue;
						}
						num = 12;
						continue;
					case 5:
						num = 1;
						continue;
					case 6:
						if (true)
						{
						}
						goto IL_0063;
					case 7:
						text = (A_0 as TextRange).Text;
						num = 11;
						continue;
					case 8:
						return text;
					case 9:
						(A_0 as Field).ᜎ();
						num = 6;
						continue;
					case 10:
						if (A_0 is Field)
						{
							num = 2;
							continue;
						}
						num = 0;
						continue;
					case 11:
						return text;
					case 12:
						if (!base.Document.\u1757.Contains(A_0 as Field))
						{
							goto IL_018F;
						}
						goto IL_0063;
					case 13:
						text = (A_0 as TextRange).Text;
						num = 3;
						continue;
					}
					break;
					IL_0063:
					text = (A_0 as Field).FieldResult;
					num = 8;
					continue;
					IL_018F:
					num = 5;
				}
			}
			return text;
		}

		// Token: 0x06003C58 RID: 15448 RVA: 0x00383810 File Offset: 0x00382810
		internal void \u1715(string A_0)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					this.FieldResult = A_0;
					int num = 10;
					for (;;)
					{
						TextRange textRange;
						int num3;
						string[] array;
						switch (num)
						{
						case 0:
						{
							int num2;
							string text = A_0.Substring(num2);
							A_0 = A_0.Substring(0, num2);
							base.OwnerParagraph.Items.Insert(this.End.ឯ(), this.ᜀ(A_0));
							base.OwnerParagraph.Items.Insert(this.End.ឯ(), this.ᜀ(text));
							num = 11;
							continue;
						}
						case 1:
							if (textRange.CharacterFormat.Sprms.ᜄ(2133))
							{
								num = 16;
								continue;
							}
							goto IL_01D8;
						case 2:
							if (num3 >= array.Length)
							{
								num = 9;
								continue;
							}
							textRange = new TextRange(base.Document);
							num = 7;
							continue;
						case 3:
							goto IL_0462;
						case 4:
							goto IL_00EA;
						case 5:
							if (base.OwnerParagraph == this.End.OwnerParagraph)
							{
								num = 20;
								continue;
							}
							A_0 = A_0.Replace(spr\u20E8.ᜉ, spr\u20E8.ᜟ);
							A_0 = A_0.Replace(spr\u20E8.ᜏ, '\r');
							array = A_0.Split(new char[] { '\r' });
							num3 = 0;
							num = 24;
							continue;
						case 6:
							if (this.End == null)
							{
								num = 14;
								continue;
							}
							this.ᜁ();
							this.ᜀ();
							num = 5;
							continue;
						case 7:
							if (this.\u171D != null)
							{
								num = 13;
								continue;
							}
							textRange.CharacterFormat.ImportContainer(base.CharacterFormat);
							textRange.CharacterFormat.ᜃ(base.CharacterFormat);
							num = 19;
							continue;
						case 8:
							goto IL_03F3;
						case 9:
							goto IL_0361;
						case 10:
							if (base.OwnerParagraph != null)
							{
								num = 29;
								continue;
							}
							return;
						case 11:
							goto IL_02CD;
						case 12:
							goto IL_0340;
						case 13:
							textRange.CharacterFormat.ImportContainer(this.\u171D);
							textRange.CharacterFormat.ᜃ(this.\u171D);
							this.\u171D = null;
							num = 4;
							continue;
						case 14:
							goto IL_03BB;
						case 15:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0462;
							default:
								if (false)
								{
								}
								this.Separator.OwnerParagraph.Items.Add(textRange);
								num = 22;
								continue;
							}
							break;
						case 16:
							textRange.CharacterFormat.Sprms.ᜆ(2133);
							num = 23;
							continue;
						case 17:
							goto IL_0221;
						case 18:
							goto IL_0221;
						case 19:
							goto IL_00EA;
						case 20:
						{
							A_0 = A_0.Replace(spr\u20E8.ᜉ, spr\u20E8.ᜟ);
							A_0 = A_0.Replace(spr\u20E8.ᜏ, '\r');
							int num2 = A_0.IndexOf('\r');
							num = 21;
							continue;
						}
						case 21:
						{
							int num2;
							if (num2 != -1)
							{
								num = 0;
								continue;
							}
							base.OwnerParagraph.Items.Insert(this.End.ឯ(), this.ᜀ(A_0));
							if (true)
							{
							}
							num = 8;
							continue;
						}
						case 22:
							goto IL_0221;
						case 23:
							goto IL_01D8;
						case 24:
							goto IL_0340;
						case 25:
							if (textRange.CharacterFormat.Sprms != null)
							{
								num = 26;
								continue;
							}
							goto IL_01D8;
						case 26:
							num = 1;
							continue;
						case 27:
							if (num3 == 0)
							{
								num = 15;
								continue;
							}
							num = 28;
							continue;
						case 28:
						{
							if (num3 == array.Length - 1)
							{
								num = 3;
								continue;
							}
							Paragraph paragraph = this.End.OwnerParagraph.Clone() as Paragraph;
							paragraph.ᜍ();
							int num4 = this.End.OwnerParagraph.ឯ();
							this.End.OwnerParagraph.OwnerTextBody.Items.Insert(num4, paragraph);
							paragraph.Items.Add(textRange);
							num = 18;
							continue;
						}
						case 29:
							num = 6;
							continue;
						}
						break;
						IL_00EA:
						num = 25;
						continue;
						IL_01D8:
						textRange.Text = array[num3];
						num = 27;
						continue;
						IL_0221:
						num3++;
						num = 12;
						continue;
						IL_0340:
						num = 2;
						continue;
						IL_0462:
						this.End.OwnerParagraph.Items.Insert(this.End.ឯ(), textRange);
						num = 17;
					}
				}
				IL_02CD:
				IL_0361:
				goto IL_0511;
				IL_03BB:
				return;
				IL_03F3:
				IL_0511:
				this.\u1715 = false;
				return;
			}
		}

		// Token: 0x06003C59 RID: 15449 RVA: 0x00383D38 File Offset: 0x00382D38
		private new TextRange ᜀ(string A_0)
		{
			TextRange textRange;
			for (;;)
			{
				textRange = new TextRange(base.Document);
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0081;
					case 1:
						if (this.\u171D != null)
						{
							num = 3;
							continue;
						}
						goto IL_012F;
					case 2:
						goto IL_012D;
					case 3:
						textRange.CharacterFormat.ImportContainer(this.\u171D);
						textRange.CharacterFormat.ᜃ(this.\u171D);
						this.\u171D = null;
						num = 8;
						continue;
					case 4:
						if (textRange.CharacterFormat.Sprms != null)
						{
							num = 5;
							continue;
						}
						goto IL_0161;
					case 5:
						num = 7;
						continue;
					case 6:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_012F;
						}
						if (false)
						{
						}
						textRange.CharacterFormat.Sprms.ᜆ(2133);
						num = 2;
						continue;
					case 7:
						if (textRange.CharacterFormat.Sprms.ᜄ(2133))
						{
							num = 6;
							continue;
						}
						goto IL_0161;
					case 8:
						if (true)
						{
						}
						goto IL_0081;
					}
					break;
					IL_0081:
					num = 4;
					continue;
					IL_012F:
					textRange.CharacterFormat.ImportContainer(base.CharacterFormat);
					textRange.CharacterFormat.ᜃ(base.CharacterFormat);
					num = 0;
				}
			}
			IL_012D:
			IL_0161:
			textRange.Text = A_0;
			return textRange;
		}

		// Token: 0x06003C5A RID: 15450 RVA: 0x00383EB0 File Offset: 0x00382EB0
		SizeF spr\u2297.Measure(spr\u19E0 dc)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				SizeF sizeF;
				for (;;)
				{
					sizeF = SizeF.Empty;
					string text = "";
					CharacterFormat characterFormat = null;
					FieldType type = this.Type;
					int num2 = 132;
					for (;;)
					{
						CharacterFormat characterFormat2;
						DocumentObject documentObject2;
						DocumentObject documentObject3;
						string text3;
						int num6;
						int num7;
						int num8;
						IEnumerator enumerator2;
						DocumentObject documentObject5;
						int num9;
						int num10;
						int num11;
						switch (num2)
						{
						case 0:
							num2 = 156;
							continue;
						case 1:
							goto IL_04D0;
						case 2:
						{
							spr\u1AD2 spr_u1AD;
							int num3;
							TextRange textRange = spr_u1AD.ᜂ()[num3 + 2] as TextRange;
							num2 = 70;
							continue;
						}
						case 3:
						{
							IDocumentObject documentObject;
							if (!(documentObject is Section))
							{
								num2 = 45;
								continue;
							}
							num2 = 162;
							continue;
						}
						case 4:
						{
							Hyperlink hyperlink;
							if (hyperlink.Field.NextSibling is FieldMark)
							{
								num2 = 89;
								continue;
							}
							goto IL_0412;
						}
						case 5:
						{
							spr\u1AD2 spr_u1AD2;
							int num4;
							TextRange textRange2 = spr_u1AD2.ᜂ()[num4 + 2] as TextRange;
							num2 = 26;
							continue;
						}
						case 6:
						{
							Hyperlink hyperlink;
							if ((hyperlink.Field.NextSibling as FieldMark).Type == FieldMarkType.FieldSeparator)
							{
								num2 = 28;
								continue;
							}
							goto IL_0412;
						}
						case 7:
						{
							string text2;
							sizeF = dc.ᜀ(text2, characterFormat2.Font, null, true);
							num2 = 12;
							continue;
						}
						case 8:
						{
							Hyperlink hyperlink;
							if (hyperlink.Field.NextSibling is sprẛ)
							{
								num2 = 95;
								continue;
							}
							num2 = 163;
							continue;
						}
						case 9:
							goto IL_1176;
						case 10:
							if ((base.NextSibling as FieldMark).Type != FieldMarkType.FieldSeparator)
							{
								num2 = 15;
								continue;
							}
							this.ᜀ.ᜁ(true);
							num2 = 157;
							continue;
						case 11:
							goto IL_0EE8;
						case 12:
							return sizeF;
						case 13:
							num2 = 130;
							continue;
						case 14:
							num2 = 137;
							continue;
						case 15:
							goto IL_17AD;
						case 16:
						{
							TextRange textRange3 = documentObject2 as TextRange;
							textRange3.ᜀ = new spr\u22A8();
							textRange3.ᜀ.ᜁ(true);
							num2 = 40;
							continue;
						}
						case 17:
						{
							IDocumentObject documentObject;
							if (documentObject is Section)
							{
								num2 = 66;
								continue;
							}
							documentObject = documentObject.Owner;
							num2 = 114;
							continue;
						}
						case 18:
							goto IL_1465;
						case 19:
							num2 = 146;
							continue;
						case 20:
							num2 = 120;
							continue;
						case 21:
							num2 = 88;
							continue;
						case 22:
							if (documentObject2.NextSibling is FieldMark)
							{
								num2 = 138;
								continue;
							}
							goto IL_0E5A;
						case 23:
							num2 = 121;
							continue;
						case 24:
							num2 = 3;
							continue;
						case 25:
							num2 = 111;
							continue;
						case 26:
						{
							TextRange textRange2;
							if (textRange2 != null)
							{
								num2 = 113;
								continue;
							}
							goto IL_0A0A;
						}
						case 27:
						{
							if (characterFormat.IsSmallCaps)
							{
								num2 = 102;
								continue;
							}
							Hyperlink hyperlink;
							sizeF = dc.ᜁ(hyperlink.TextToDisplay, characterFormat.Font, null);
							num2 = 179;
							continue;
						}
						case 28:
							num2 = 58;
							continue;
						case 29:
							goto IL_0A0A;
						case 30:
							num2 = 149;
							continue;
						case 31:
							goto IL_1176;
						case 32:
							num2 = 64;
							continue;
						case 33:
							goto IL_06B2;
						case 34:
							if (base.NextSibling is FieldMark)
							{
								num2 = 183;
								continue;
							}
							goto IL_0EE8;
						case 35:
							if (documentObject3 is TextRange)
							{
								num2 = 118;
								continue;
							}
							goto IL_0E91;
						case 36:
						{
							int num5;
							if (num5 % 2 != 0)
							{
								num2 = 188;
								continue;
							}
							return sizeF;
						}
						case 37:
							num2 = 187;
							continue;
						case 38:
							text3 = this.ᜀ(this as MergeField);
							goto IL_073F;
						case 39:
							goto IL_0599;
						case 40:
							goto IL_0BD4;
						case 41:
							if (base.NextSibling.NextSibling is TextRange)
							{
								num2 = 81;
								continue;
							}
							goto IL_0A0A;
						case 42:
						{
							if (true)
							{
							}
							if (type != FieldType.FieldIf)
							{
								num2 = 94;
								continue;
							}
							num6 = -1;
							int num5 = 0;
							IEnumerator enumerator = this.Range.ᜁ().GetEnumerator();
							num2 = 142;
							continue;
						}
						case 43:
							goto IL_0C2F;
						case 44:
							if (!(this.Value == string.Empty))
							{
								num2 = 84;
								continue;
							}
							num2 = 38;
							continue;
						case 45:
							goto IL_0ED6;
						case 46:
						{
							TextRange textRange;
							base.CharacterFormat = textRange.CharacterFormat;
							num2 = 68;
							continue;
						}
						case 47:
							num7 = 1;
							goto IL_18DA;
						case 48:
						{
							Hyperlink hyperlink;
							characterFormat = (hyperlink.Field.NextSibling.NextSibling as TextRange).CharacterFormat;
							documentObject2 = hyperlink.Field.NextSibling as DocumentObject;
							num2 = 170;
							continue;
						}
						case 49:
							if (!(documentObject2.NextSibling is FieldMark))
							{
								num2 = 25;
								continue;
							}
							goto IL_1219;
						case 50:
						{
							Hyperlink hyperlink;
							if (hyperlink.PictureToDisplay.TextWrappingStyle != TextWrappingStyle.InFrontOfText)
							{
								num2 = 98;
								continue;
							}
							goto IL_0353;
						}
						case 51:
							return sizeF;
						case 52:
							return sizeF;
						case 53:
							if (base.Owner is Paragraph)
							{
								num2 = 184;
								continue;
							}
							return sizeF;
						case 54:
							return sizeF;
						case 55:
							try
							{
								num2 = 3;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										num2 = 5;
										continue;
									case 1:
									{
										IDocumentObject documentObject4;
										(documentObject4 as TextRange).Text = num8.ToString();
										num2 = 4;
										continue;
									}
									case 2:
									{
										if (!enumerator2.MoveNext())
										{
											num2 = 0;
											continue;
										}
										IDocumentObject documentObject4 = (IDocumentObject)enumerator2.Current;
										num2 = 6;
										continue;
									}
									case 5:
										goto IL_13C8;
									case 6:
									{
										IDocumentObject documentObject4;
										if (documentObject4.DocumentObjectType == DocumentObjectType.TextRange)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									}
									IL_136F:
									num2 = 2;
									continue;
									goto IL_136F;
								}
								IL_13C8:
								return sizeF;
							}
							finally
							{
								for (;;)
								{
									IDisposable disposable = enumerator2 as IDisposable;
									num2 = 0;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											if (disposable != null)
											{
												num2 = 2;
												continue;
											}
											goto IL_1431;
										case 1:
											goto IL_142F;
										case 2:
											switch ((1 == 1) ? 1 : 0)
											{
											case 0:
											case 2:
												goto IL_1431;
											default:
												if (false)
												{
												}
												disposable.Dispose();
												num2 = 1;
												continue;
											}
											break;
										}
										break;
									}
								}
								IL_142F:
								IL_1431:;
							}
							goto IL_1432;
						case 56:
							num2 = 77;
							continue;
						case 57:
							num2 = 92;
							continue;
						case 58:
						{
							Hyperlink hyperlink;
							if (hyperlink.Field.NextSibling.NextSibling != null)
							{
								num2 = 37;
								continue;
							}
							goto IL_0412;
						}
						case 59:
							text3 = this.Value;
							goto IL_073F;
						case 60:
							characterFormat = (base.NextSibling.NextSibling.NextSibling as TextRange).CharacterFormat;
							documentObject5 = base.NextSibling.NextSibling as DocumentObject;
							num2 = 154;
							continue;
						case 61:
							goto IL_0A0A;
						case 62:
							if (documentObject5 != null)
							{
								num2 = 185;
								continue;
							}
							return sizeF;
						case 63:
						{
							DocumentObject documentObject6;
							if (documentObject6.DocumentObjectType == DocumentObjectType.FieldMark)
							{
								num2 = 148;
								continue;
							}
							goto IL_03B9;
						}
						case 64:
						{
							Hyperlink hyperlink;
							if (hyperlink.Field.NextSibling is sprẛ)
							{
								num2 = 57;
								continue;
							}
							goto IL_06B2;
						}
						case 65:
						{
							IDocumentObject documentObject;
							if (documentObject != null)
							{
								num2 = 165;
								continue;
							}
							goto IL_0A82;
						}
						case 66:
							goto IL_0A82;
						case 67:
							num2 = 90;
							continue;
						case 68:
							goto IL_0A51;
						case 69:
						{
							Hyperlink hyperlink;
							if (!(hyperlink.Field.NextSibling.NextSibling.NextSibling is TextRange))
							{
								num2 = 33;
								continue;
							}
							goto IL_067D;
						}
						case 70:
						{
							TextRange textRange;
							if (textRange != null)
							{
								num2 = 46;
								continue;
							}
							goto IL_0A51;
						}
						case 71:
						{
							spr\u1AD2 spr_u1AD2 = base.Owner as spr\u1AD2;
							int num4 = spr_u1AD2.ᜂ().IndexOf(this);
							num2 = 123;
							continue;
						}
						case 72:
							num2 = 73;
							continue;
						case 73:
							switch (type)
							{
							case FieldType.FieldDocVariable:
								num2 = 186;
								continue;
							case FieldType.FieldSection:
								return sizeF;
							case FieldType.FieldSectionPages:
							{
								IDocumentObject documentObject = base.Owner;
								num2 = 128;
								continue;
							}
							default:
								num2 = 164;
								continue;
							}
							break;
						case 74:
							if (documentObject2 != null)
							{
								num2 = 83;
								continue;
							}
							goto IL_1219;
						case 75:
							num6 = num9;
							num2 = 119;
							continue;
						case 76:
							num2 = 115;
							continue;
						case 77:
							goto IL_0ACC;
						case 78:
							return sizeF;
						case 79:
						{
							int num5;
							if (num5 >= 0)
							{
								num2 = 21;
								continue;
							}
							goto IL_03B9;
						}
						case 80:
						{
							DocumentObject documentObject7;
							if (documentObject7 is TextRange)
							{
								num2 = 109;
								continue;
							}
							goto IL_0FE0;
						}
						case 81:
							(base.NextSibling.NextSibling as TextRange).Text = "";
							num2 = 29;
							continue;
						case 82:
						{
							Hyperlink hyperlink;
							if (hyperlink != null)
							{
								num2 = 30;
								continue;
							}
							return sizeF;
						}
						case 83:
							num2 = 22;
							continue;
						case 84:
							num2 = 59;
							continue;
						case 85:
						{
							if (characterFormat2.IsSmallCaps)
							{
								num2 = 7;
								continue;
							}
							string text2;
							sizeF = dc.ᜁ(text2, characterFormat2.Font, null);
							num2 = 112;
							continue;
						}
						case 86:
						{
							Hyperlink hyperlink;
							if (hyperlink.Field.NextSibling.NextSibling.NextSibling != null)
							{
								num2 = 117;
								continue;
							}
							goto IL_06B2;
						}
						case 87:
							if (base.NextSibling is sprẛ)
							{
								num2 = 60;
								continue;
							}
							num2 = 34;
							continue;
						case 88:
						{
							int num5;
							if (num5 % 2 == 0)
							{
								num2 = 140;
								continue;
							}
							goto IL_03B9;
						}
						case 89:
							num2 = 6;
							continue;
						case 90:
						{
							if (type != FieldType.FieldPage)
							{
								num2 = 93;
								continue;
							}
							string text2 = string.Empty;
							num2 = 104;
							continue;
						}
						case 91:
							num2 = 42;
							continue;
						case 92:
						{
							Hyperlink hyperlink;
							if ((hyperlink.Field.NextSibling.NextSibling as FieldMark).Type == FieldMarkType.FieldSeparator)
							{
								num2 = 136;
								continue;
							}
							goto IL_06B2;
						}
						case 93:
							num2 = 51;
							continue;
						case 94:
							num2 = 178;
							continue;
						case 95:
						{
							Hyperlink hyperlink;
							characterFormat = (hyperlink.Field.NextSibling.NextSibling.NextSibling as TextRange).CharacterFormat;
							documentObject2 = hyperlink.Field.NextSibling.NextSibling as DocumentObject;
							num2 = 96;
							continue;
						}
						case 96:
							goto IL_06EE;
						case 97:
							if (type == FieldType.FieldHyperlink)
							{
								num2 = 158;
								continue;
							}
							return sizeF;
						case 98:
						{
							Hyperlink hyperlink;
							sizeF = dc.ᜁ(hyperlink.PictureToDisplay);
							num2 = 181;
							continue;
						}
						case 99:
						{
							if (num10 >= num6)
							{
								num2 = 168;
								continue;
							}
							DocumentObject documentObject7 = this.Range.ᜁ()[num10] as DocumentObject;
							num2 = 80;
							continue;
						}
						case 100:
						{
							Hyperlink hyperlink;
							if (hyperlink.Field.NextSibling.NextSibling != null)
							{
								num2 = 32;
								continue;
							}
							goto IL_0412;
						}
						case 101:
						{
							TextRange textRange4 = documentObject5 as TextRange;
							textRange4.CharacterFormat = base.CharacterFormat;
							num2 = 129;
							continue;
						}
						case 102:
						{
							Hyperlink hyperlink;
							sizeF = dc.ᜀ(hyperlink.TextToDisplay, characterFormat.Font, null, true);
							num2 = 43;
							continue;
						}
						case 103:
						{
							spr\u1AD2 spr_u1AD;
							int num3;
							if (spr_u1AD.ᜂ().Count > num3 + 2)
							{
								num2 = 2;
								continue;
							}
							goto IL_0A51;
						}
						case 104:
						{
							if (spr\u1A69.ᜧ)
							{
								num2 = 108;
								continue;
							}
							string text2 = this.Text;
							num2 = 171;
							continue;
						}
						case 105:
							return sizeF;
						case 106:
							if ((documentObject5.NextSibling as FieldMark).Type == FieldMarkType.FieldEnd)
							{
								num2 = 0;
								continue;
							}
							goto IL_0BF8;
						case 107:
							goto IL_0FE0;
						case 108:
							this.Text = "";
							num2 = 144;
							continue;
						case 109:
						{
							DocumentObject documentObject7;
							TextRange textRange5 = documentObject7 as TextRange;
							textRange5.ᜀ = new spr\u22A8();
							textRange5.ᜀ.ᜁ(true);
							num2 = 107;
							continue;
						}
						case 110:
							num2 = 125;
							continue;
						case 111:
							goto IL_0BD4;
						case 112:
							return sizeF;
						case 113:
						{
							TextRange textRange2;
							textRange2.Text = "";
							num2 = 61;
							continue;
						}
						case 114:
							goto IL_09AD;
						case 115:
							if (documentObject5.NextSibling is FieldMark)
							{
								num2 = 126;
								continue;
							}
							goto IL_0BF8;
						case 116:
							goto IL_1219;
						case 117:
							num2 = 69;
							continue;
						case 118:
							goto IL_1432;
						case 119:
							goto IL_03B9;
						case 120:
							if (documentObject5.DocumentObjectType == DocumentObjectType.TextRange)
							{
								num2 = 101;
								continue;
							}
							goto IL_0ACC;
						case 121:
							if ((this.Range.ᜁ()[num9] as FieldMark).Type == FieldMarkType.FieldSeparator)
							{
								num2 = 75;
								continue;
							}
							goto IL_0CA5;
						case 122:
							goto IL_1465;
						case 123:
						{
							spr\u1AD2 spr_u1AD2;
							int num4;
							if (spr_u1AD2.ᜂ().Count > num4 + 2)
							{
								num2 = 5;
								continue;
							}
							goto IL_0A0A;
						}
						case 124:
							if (type != FieldType.FieldMergeField)
							{
								num2 = 72;
								continue;
							}
							num2 = 44;
							continue;
						case 125:
						{
							Hyperlink hyperlink;
							if (hyperlink.PictureToDisplay.TextWrappingStyle != TextWrappingStyle.Behind)
							{
								num2 = 166;
								continue;
							}
							goto IL_0353;
						}
						case 126:
							num2 = 106;
							continue;
						case 127:
							goto IL_0E91;
						case 128:
							goto IL_09AD;
						case 129:
							goto IL_0ACC;
						case 130:
						{
							Hyperlink hyperlink;
							if (!hyperlink.BookmarkName.StartsWith(ClipboardData.b("⽯♱\u1b73ᕵ", num)))
							{
								num2 = 1;
								continue;
							}
							return sizeF;
						}
						case 131:
							goto IL_03B9;
						case 132:
							if (type <= FieldType.FieldPage)
							{
								num2 = 91;
								continue;
							}
							num2 = 124;
							continue;
						case 133:
							if ((documentObject2.NextSibling as FieldMark).Type == FieldMarkType.FieldEnd)
							{
								num2 = 116;
								continue;
							}
							goto IL_0E5A;
						case 134:
						{
							spr\u1AD2 spr_u1AD = base.Owner as spr\u1AD2;
							int num3 = spr_u1AD.ᜂ().IndexOf(this);
							num2 = 103;
							continue;
						}
						case 135:
							num11 = this.Range.ᜁ().Count;
							goto IL_18FF;
						case 136:
							num2 = 86;
							continue;
						case 137:
							if (base.NextSibling is FieldMark)
							{
								num2 = 153;
								continue;
							}
							goto IL_17AD;
						case 138:
							num2 = 133;
							continue;
						case 139:
						{
							Hyperlink hyperlink;
							if (hyperlink.PictureToDisplay != null)
							{
								num2 = 110;
								continue;
							}
							text = hyperlink.TextToDisplay;
							num2 = 100;
							continue;
						}
						case 140:
							num2 = 63;
							continue;
						case 141:
							num2 = 151;
							continue;
						case 142:
						{
							try
							{
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										object obj;
										if ((obj as DocumentObject).DocumentObjectType == DocumentObjectType.FieldMark)
										{
											num2 = 4;
											continue;
										}
										break;
									}
									case 1:
										goto IL_092F;
									case 4:
									{
										int num5;
										num5++;
										num2 = 3;
										continue;
									}
									case 5:
										num2 = 1;
										continue;
									case 6:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 5;
											continue;
										}
										object obj = enumerator.Current;
										num2 = 0;
										continue;
									}
									}
									IL_0906:
									num2 = 6;
									continue;
									goto IL_0906;
								}
								IL_092F:
								goto IL_1891;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable2 = enumerator as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable2.Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_097A;
										case 2:
											if (disposable2 != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_097C;
										}
										break;
									}
								}
								IL_097A:
								IL_097C:;
							}
							goto IL_097D;
							IL_1891:
							DocumentObject documentObject6 = this.Range.ᜁ()[this.Range.Count - 1] as DocumentObject;
							num2 = 79;
							continue;
						}
						case 143:
							return sizeF;
						case 144:
							if (base.Owner is spr\u1AD2)
							{
								num2 = 71;
								continue;
							}
							num2 = 41;
							continue;
						case 145:
							if (base.Owner is spr\u1AD2)
							{
								num2 = 134;
								continue;
							}
							num2 = 174;
							continue;
						case 146:
							if (documentObject2.DocumentObjectType == DocumentObjectType.TextRange)
							{
								num2 = 16;
								continue;
							}
							goto IL_0BD4;
						case 147:
							goto IL_0599;
						case 148:
						{
							int count = this.Range.Count;
							num9 = count - 1;
							num2 = 39;
							continue;
						}
						case 149:
						{
							Hyperlink hyperlink;
							if (hyperlink.BookmarkName != null)
							{
								num2 = 13;
								continue;
							}
							goto IL_04D0;
						}
						case 150:
							goto IL_0A51;
						case 151:
							num11 = num6;
							goto IL_18FF;
						case 152:
							if (documentObject2 != null)
							{
								num2 = 169;
								continue;
							}
							goto IL_1219;
						case 153:
							num2 = 10;
							continue;
						case 154:
							goto IL_0EE8;
						case 155:
							base.CharacterFormat = (base.NextSibling.NextSibling as TextRange).CharacterFormat;
							num2 = 150;
							continue;
						case 156:
							return sizeF;
						case 157:
							return sizeF;
						case 158:
						{
							Hyperlink hyperlink = new Hyperlink(this);
							num2 = 82;
							continue;
						}
						case 159:
							if (documentObject5 is TextRange)
							{
								num2 = 20;
								continue;
							}
							goto IL_0ACC;
						case 160:
							if (documentObject5 != null)
							{
								num2 = 76;
								continue;
							}
							return sizeF;
						case 161:
							goto IL_067D;
						case 162:
						{
							IDocumentObject documentObject;
							num7 = (documentObject as Section).SectionCountPages;
							goto IL_18DA;
						}
						case 163:
						{
							Hyperlink hyperlink;
							if (hyperlink.Field.NextSibling is FieldMark)
							{
								num2 = 48;
								continue;
							}
							goto IL_06EE;
						}
						case 164:
							num2 = 97;
							continue;
						case 165:
							num2 = 17;
							continue;
						case 166:
							num2 = 50;
							continue;
						case 167:
						{
							IDocumentObject documentObject;
							if (documentObject != null)
							{
								num2 = 24;
								continue;
							}
							goto IL_0ED6;
						}
						case 168:
							num2 = 36;
							continue;
						case 169:
							num2 = 49;
							continue;
						case 170:
							goto IL_06EE;
						case 171:
							goto IL_0A0A;
						case 172:
							if (this.Range.ᜁ()[num9] is FieldMark)
							{
								num2 = 23;
								continue;
							}
							goto IL_0CA5;
						case 173:
							this.Text = ((text != null) ? text : string.Empty);
							num2 = 54;
							continue;
						case 174:
							if (base.NextSibling.NextSibling is TextRange)
							{
								num2 = 155;
								continue;
							}
							goto IL_0A51;
						case 175:
							this.Text = ((text != null) ? text : string.Empty);
							num2 = 78;
							continue;
						case 176:
							if (documentObject2 is TextRange)
							{
								num2 = 19;
								continue;
							}
							goto IL_0BD4;
						case 177:
							if (num6 != -1)
							{
								num2 = 141;
								continue;
							}
							num2 = 135;
							continue;
						case 178:
							if (type != FieldType.FieldNumPages)
							{
								num2 = 67;
								continue;
							}
							goto IL_097D;
						case 179:
							goto IL_0C2F;
						case 180:
							if (!(documentObject5.NextSibling is FieldMark))
							{
								num2 = 56;
								continue;
							}
							return sizeF;
						case 181:
							goto IL_0353;
						case 182:
							if (num9 < 0)
							{
								num2 = 131;
								continue;
							}
							num2 = 172;
							continue;
						case 183:
							characterFormat = (base.NextSibling.NextSibling as TextRange).CharacterFormat;
							documentObject5 = base.NextSibling as DocumentObject;
							num2 = 11;
							continue;
						case 184:
						{
							Paragraph paragraph = base.Owner as Paragraph;
							int num12 = paragraph.Items.IndexOf(this.Range.ᜁ()[this.Range.Count - 1] as DocumentObject);
							TextRange textRange6 = new TextRange(base.Document);
							paragraph.Items.Insert(num12 + 1, textRange6);
							textRange6.Text = string.Empty;
							textRange6.ApplyCharacterFormat(base.CharacterFormat);
							num2 = 143;
							continue;
						}
						case 185:
							num2 = 180;
							continue;
						case 186:
							if (base.NextSibling != null)
							{
								num2 = 14;
								continue;
							}
							goto IL_17AD;
						case 187:
						{
							Hyperlink hyperlink;
							if (hyperlink.Field.NextSibling.NextSibling is TextRange)
							{
								num2 = 161;
								continue;
							}
							goto IL_0412;
						}
						case 188:
							num2 = 53;
							continue;
						}
						break;
						IL_0353:
						num2 = 175;
						continue;
						IL_03B9:
						num2 = 177;
						continue;
						IL_0412:
						characterFormat = base.ឬ();
						num2 = 18;
						continue;
						IL_04D0:
						num2 = 139;
						continue;
						IL_0599:
						num2 = 182;
						continue;
						IL_067D:
						documentObject2 = null;
						num2 = 8;
						continue;
						IL_06B2:
						num2 = 4;
						continue;
						IL_06EE:
						num2 = 152;
						continue;
						IL_073F:
						text = text3;
						sizeF = dc.ᜁ(text, base.ឬ().Font, null);
						num2 = 105;
						continue;
						IL_097D:
						documentObject5 = null;
						num2 = 87;
						continue;
						IL_09AD:
						num2 = 65;
						continue;
						IL_0A0A:
						num2 = 145;
						continue;
						IL_0A51:
						characterFormat2 = base.ឬ();
						num2 = 85;
						continue;
						IL_0A82:
						num2 = 167;
						continue;
						IL_0ACC:
						num2 = 160;
						continue;
						IL_0BD4:
						num2 = 74;
						continue;
						IL_0BF8:
						documentObject5 = documentObject5.NextSibling as DocumentObject;
						num2 = 159;
						continue;
						IL_0C2F:
						num2 = 173;
						continue;
						IL_0CA5:
						documentObject3 = this.Range.ᜁ()[num9] as DocumentObject;
						num2 = 35;
						continue;
						IL_0E5A:
						documentObject2 = documentObject2.NextSibling as DocumentObject;
						num2 = 176;
						continue;
						IL_0E91:
						num9--;
						num2 = 147;
						continue;
						IL_0ED6:
						num2 = 47;
						continue;
						IL_0EE8:
						num2 = 62;
						continue;
						IL_0FE0:
						num10++;
						num2 = 31;
						continue;
						IL_1176:
						num2 = 99;
						continue;
						IL_1219:
						base.CharacterFormat.ApplyBase(characterFormat);
						num2 = 122;
						continue;
						IL_1432:
						TextRange textRange7 = documentObject3 as TextRange;
						textRange7.ᜀ = new spr\u22A8();
						textRange7.ᜀ.ᜁ(false);
						num2 = 127;
						continue;
						IL_1465:
						num2 = 27;
						continue;
						IL_17AD:
						text = base.Document.Variables[this.Value];
						sizeF = dc.ᜁ(text, base.ឬ().Font, null);
						num2 = 52;
						continue;
						IL_18DA:
						num8 = num7;
						enumerator2 = this.Range.ᜁ().GetEnumerator();
						num2 = 55;
						continue;
						IL_18FF:
						num6 = num11;
						num10 = 0;
						num2 = 9;
					}
				}
				return sizeF;
			}
			}
		}

		// Token: 0x06003C5B RID: 15451 RVA: 0x003857F0 File Offset: 0x003847F0
		internal new string ᜀ(MergeField A_0)
		{
			int num = 2;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = A_0.Text;
					int num2 = 8;
					for (;;)
					{
						double num3;
						switch (num2)
						{
						case 0:
							text = text.Replace(ClipboardData.b("䑧", num), ClipboardData.b("䙧", num)).Replace(ClipboardData.b("䡧", num), "");
							num3 = double.Parse(text, CultureInfo.InvariantCulture);
							num2 = 1;
							continue;
						case 1:
							if (A_0.NumberFormat.Contains(ClipboardData.b("䵧", num)))
							{
								num2 = 10;
								continue;
							}
							goto IL_0097;
						case 2:
							if (A_0.NumberFormat != string.Empty)
							{
								num2 = 0;
								continue;
							}
							num2 = 12;
							continue;
						case 3:
						{
							string text2 = DateTime.Parse(text).ToString(A_0.DateFormat, DateTimeFormatInfo.CurrentInfo);
							text = text2;
							num2 = 13;
							continue;
						}
						case 4:
							goto IL_0097;
						case 5:
							num2 = 9;
							continue;
						case 6:
							if (A_0.Text != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0247;
						case 7:
							goto IL_0247;
						case 8:
							if (A_0.ConvertedToText)
							{
								num2 = 14;
								continue;
							}
							goto IL_0247;
						case 9:
							if (A_0.Text.Trim().Length > 0)
							{
								num2 = 11;
								continue;
							}
							goto IL_0247;
						case 10:
							goto IL_00BD;
						case 11:
							num2 = 2;
							continue;
						case 12:
							if (A_0.DateFormat != string.Empty)
							{
								num2 = 3;
								continue;
							}
							goto IL_0247;
						case 13:
							goto IL_0247;
						case 14:
							if (true)
							{
							}
							num2 = 6;
							continue;
						}
						break;
						IL_0097:
						string text3 = num3.ToString(A_0.NumberFormat, CultureInfo.InvariantCulture);
						text = text3;
						num2 = 7;
						continue;
						IL_00BD:
						num3 /= 100.0;
						num2 = 4;
						continue;
						IL_0247:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BD;
						default:
							goto IL_025D;
						}
					}
				}
				IL_025D:
				if (false)
				{
				}
				return text;
			}
			}
		}

		// Token: 0x170002A1 RID: 673
		// (get) Token: 0x06003C5C RID: 15452 RVA: 0x00385A64 File Offset: 0x00384A64
		spr\u1D30 spr\u1AB8.LayoutInfo
		{
			get
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						goto IL_003E;
					case 2:
						goto IL_002E;
					}
					if (this.ᜀ == null)
					{
						num = 2;
						continue;
					}
					goto IL_003E;
					IL_002E:
					this.CreateLayoutInfo();
					num = 1;
					continue;
					IL_003E:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002E;
					}
					break;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x06003C5D RID: 15453 RVA: 0x00385AE4 File Offset: 0x00384AE4
		void spr\u1AB8.Draw(spr\u19E0 dc, sprᦰ ltWidget)
		{
			switch (0)
			{
			default:
			{
				for (;;)
				{
					FieldType type = this.Type;
					int num = 2;
					for (;;)
					{
						Paragraph paragraph;
						string text;
						switch (num)
						{
						case 0:
							return;
						case 1:
							if (!(this.Owner is spr\u1AD2))
							{
								num = 19;
								continue;
							}
							num = 11;
							continue;
						case 2:
							if (type <= FieldType.FieldPage)
							{
								num = 22;
								continue;
							}
							num = 7;
							continue;
						case 3:
							if (type != FieldType.FieldHyperlink)
							{
								num = 0;
								continue;
							}
							goto IL_02E1;
						case 4:
							if (!(this.Owner is spr\u1AD2))
							{
								num = 23;
								continue;
							}
							num = 18;
							continue;
						case 5:
							if (type != FieldType.FieldIf)
							{
								num = 13;
								continue;
							}
							return;
						case 6:
							goto IL_02D4;
						case 7:
							if (type != FieldType.FieldMergeField)
							{
								num = 26;
								continue;
							}
							goto IL_03C0;
						case 8:
							if (type != FieldType.FieldPage)
							{
								num = 25;
								continue;
							}
							num = 12;
							continue;
						case 9:
							num = 3;
							continue;
						case 10:
							paragraph = this.OwnerParagraph;
							goto IL_025A;
						case 11:
							paragraph = this.Owner.Owner.Owner as Paragraph;
							goto IL_025A;
						case 12:
							if (!(this.Owner is spr\u1AD2))
							{
								num = 21;
								continue;
							}
							num = 20;
							continue;
						case 13:
							num = 14;
							continue;
						case 14:
							if (type != FieldType.FieldNumPages)
							{
								num = 15;
								continue;
							}
							text = this.Text;
							num = 1;
							continue;
						case 15:
							num = 8;
							continue;
						case 16:
							goto IL_00BA;
						case 17:
							if (type != FieldType.FieldDocVariable)
							{
								num = 9;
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
								num = 4;
								continue;
							}
							break;
						case 18:
							goto IL_03A5;
						case 19:
							num = 10;
							continue;
						case 20:
							goto IL_00D2;
						case 21:
							num = 24;
							continue;
						case 22:
							num = 5;
							continue;
						case 23:
							num = 16;
							continue;
						case 24:
							goto IL_03DC;
						case 25:
							return;
						case 26:
							num = 17;
							continue;
						}
						break;
						IL_025A:
						Paragraph paragraph2 = paragraph;
						new RectangleF(ltWidget.ᜁ().Location, dc.ᜁ(text, this.CharacterFormat.Font, null));
						dc.ᜀ(this.Text, this.CharacterFormat, paragraph2.Format, ltWidget.ᜁ(), ltWidget.ᜁ().Width, new spr\u1AD7
						{
							ᜀ = DrawingTextDirection.Horizontal
						});
						num = 6;
					}
				}
				IL_00BA:
				Paragraph paragraph3 = this.OwnerParagraph;
				goto IL_0338;
				IL_00D2:
				Paragraph paragraph4 = this.Owner.Owner.Owner as Paragraph;
				goto IL_03E4;
				IL_02D4:
				if (true)
				{
				}
				return;
				IL_02E1:
				Hyperlink hyperlink = new Hyperlink(this);
				dc.ᜀ(hyperlink, ltWidget);
				return;
				IL_0338:
				Paragraph paragraph5 = paragraph3;
				ltWidget.ᜀ(base.Document.Variables[this.Value]);
				dc.ᜀ(ltWidget.ᜅ(), this.CharacterFormat, paragraph5.Format, ltWidget.ᜁ(), ltWidget.ᜁ().Width, new spr\u1AD7
				{
					ᜀ = DrawingTextDirection.Horizontal
				});
				return;
				IL_03A5:
				paragraph3 = this.Owner.Owner.Owner as Paragraph;
				goto IL_0338;
				IL_03C0:
				MergeField mergeField = this as MergeField;
				dc.ᜀ(mergeField, ltWidget);
				return;
				IL_03DC:
				paragraph4 = this.OwnerParagraph;
				IL_03E4:
				Paragraph paragraph6 = paragraph4;
				dc.ᜊ = null;
				dc.ᜀ(ltWidget.ᜅ(), this.CharacterFormat, paragraph6.Format, ltWidget.ᜁ(), ltWidget.ᜁ().Width, new spr\u1AD7
				{
					ᜀ = DrawingTextDirection.Horizontal
				});
				return;
			}
			}
		}

		// Token: 0x06003C5E RID: 15454 RVA: 0x00385F44 File Offset: 0x00384F44
		// Note: this type is marked as 'beforefieldinit'.
		static Field()
		{
			int num = 0;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			Field.ᜊ = new Regex(ClipboardData.b("乥㑧ᵩ䝫䝭Ɐű彳呵䝷剹❻⁽멿ꂁ\ud983궅ꆇ낉뎋ꚍ쮏첑뚓쮕늗뎙뺛ꆝ", num));
			Field.ᜋ = new Regex(ClipboardData.b("乥㑧ᵩ䝫䝭Ɐű彳呵䝷剹❻⁽멿ꂁ\ud983궅ꆇ떉ꒋ햍캏낑즓법놗뢙ꎛ", num));
			Field.ᜌ = new Regex(ClipboardData.b("\u2e65ㅧ㩩⥫㱭㱯㭱㩳㵵⑷ॹ坻噽\udc7f\ude81\ue883\uda85ﮇꆉꖋ농쮏낑즓ꦕ낗솙슛벝ﶟ覡趣躥誧횩貫螭", num));
			Field.ᜍ = new Regex(ClipboardData.b("乥㱧╩⽫㉭\u036f奱嵳幵䝷䙹㍻\u0e7d\uf47f\ueb81\ueb83\ue885ﮇ뒉ꊋ\ua48d릏", num));
			Field.ᜎ = new Regex(ClipboardData.b("⽥♧⥩\u206b㭭㑯㝱⑳㽵㭷\u2e79⥻ⱽ앿\ude81\uf783궅ꪇꊉ힋킍늏쾑뾓뾕몗늙ꎛꊝ\uef9f튡킣쾥잧쒩\udfab邭麯颱鶳", num));
		}

		// Token: 0x04002BBF RID: 11199
		private new const char ᜀ = ',';

		// Token: 0x04002BC0 RID: 11200
		private new const char ᜁ = '(';

		// Token: 0x04002BC1 RID: 11201
		private const char ᜂ = ')';

		// Token: 0x04002BC2 RID: 11202
		private new const string ᜃ = "\r";

		// Token: 0x04002BC3 RID: 11203
		private new const string ᜄ = "\a";

		// Token: 0x04002BC4 RID: 11204
		private const string ᜅ = "\r\a";

		// Token: 0x04002BC5 RID: 11205
		private const char ᜆ = '\u0013';

		// Token: 0x04002BC6 RID: 11206
		private const char ᜇ = '\u0015';

		// Token: 0x04002BC7 RID: 11207
		private bool ᜈ;

		// Token: 0x04002BC8 RID: 11208
		private string ᜉ;

		// Token: 0x04002BC9 RID: 11209
		protected FieldType m_fieldType;

		// Token: 0x04002BCA RID: 11210
		protected bool m_bConvertedToText;

		// Token: 0x04002BCB RID: 11211
		private static Regex ᜊ;

		// Token: 0x04002BCC RID: 11212
		private static Regex ᜋ;

		// Token: 0x04002BCD RID: 11213
		private static Regex ᜌ;

		// Token: 0x04002BCE RID: 11214
		private static Regex ᜍ;

		// Token: 0x04002BCF RID: 11215
		private static Regex ᜎ;

		// Token: 0x04002BD0 RID: 11216
		private bool ᜏ;

		// Token: 0x04002BD1 RID: 11217
		protected ParagraphItemType m_paraItemType;

		// Token: 0x04002BD2 RID: 11218
		protected internal string m_formattingString;

		// Token: 0x04002BD3 RID: 11219
		protected internal string m_fieldValue;

		// Token: 0x04002BD4 RID: 11220
		protected TextFormat m_textFormat;

		// Token: 0x04002BD5 RID: 11221
		private string ᜐ;

		// Token: 0x04002BD6 RID: 11222
		private string ᜑ;

		// Token: 0x04002BD7 RID: 11223
		private new int \u1712;

		// Token: 0x04002BD8 RID: 11224
		private new bool \u1713;

		// Token: 0x04002BD9 RID: 11225
		private spr\u24EF \u1714;

		// Token: 0x04002BDA RID: 11226
		private bool \u1715;

		// Token: 0x04002BDB RID: 11227
		private string \u1716;

		// Token: 0x04002BDC RID: 11228
		private bool \u1717;

		// Token: 0x04002BDD RID: 11229
		private bool \u1718;

		// Token: 0x04002BDE RID: 11230
		private Stack<Field> \u1719;

		// Token: 0x04002BDF RID: 11231
		private new List<DocumentObject> \u171A;

		// Token: 0x04002BE0 RID: 11232
		private FieldMark \u171B;

		// Token: 0x04002BE1 RID: 11233
		private FieldMark \u171C;

		// Token: 0x04002BE2 RID: 11234
		private CharacterFormat \u171D;

		// Token: 0x02000515 RID: 1301
		internal enum Month
		{
			// Token: 0x04003570 RID: 13680
			January = 1,
			// Token: 0x04003571 RID: 13681
			Febrauary,
			// Token: 0x04003572 RID: 13682
			March,
			// Token: 0x04003573 RID: 13683
			April,
			// Token: 0x04003574 RID: 13684
			May,
			// Token: 0x04003575 RID: 13685
			June,
			// Token: 0x04003576 RID: 13686
			July,
			// Token: 0x04003577 RID: 13687
			August,
			// Token: 0x04003578 RID: 13688
			September,
			// Token: 0x04003579 RID: 13689
			October,
			// Token: 0x0400357A RID: 13690
			November,
			// Token: 0x0400357B RID: 13691
			December
		}
	}
}
