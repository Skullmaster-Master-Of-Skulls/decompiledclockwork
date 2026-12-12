using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Spire.Pdf.Actions;
using Spire.Pdf.Annotations;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents the loaded annotation colllection.
	/// </summary>
	// Token: 0x02000089 RID: 137
	public class PdfAnnotationWidgetCollection : PdfAnnotationCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x1700014B RID: 331
		public override PdfAnnotation this[int index]
		{
			get
			{
				int num = 15;
				for (;;)
				{
					IL_0021:
					int count = base.List.Count;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_005D:
						num2 = 2;
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 0;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0059;
						case 1:
							goto IL_009F;
						case 2:
							num2 = 3;
							continue;
						case 3:
							if (index >= count)
							{
								num2 = 1;
								continue;
							}
							goto IL_00A1;
						}
						goto IL_0021;
					}
					IL_0059:
					if (count >= 0)
					{
						goto IL_005D;
					}
					break;
				}
				IL_0071:
				throw new IndexOutOfRangeException(PdfNamedAction.b("\ue48c\ue18e\uf590\uf692\ued94", num));
				IL_009F:
				goto IL_0071;
				IL_00A1:
				PdfAnnotation pdfAnnotation = base.List[index] as PdfAnnotation;
				PdfAnnotationWidget pdfAnnotationWidget = pdfAnnotation as PdfAnnotationWidget;
				pdfAnnotationWidget.PageWidget = this.PageWidget;
				return pdfAnnotation;
			}
		}

		/// <summary>
		/// Represents the annotation with specified name.
		/// </summary>
		/// <param name="name">The specified annotation name.</param>
		// Token: 0x1700014C RID: 332
		public PdfAnnotation this[string text]
		{
			get
			{
				int num = 15;
				int num2 = 1;
				int num3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (num3 == -1)
						{
							num2 = 3;
							continue;
						}
						goto IL_00F4;
					case 2:
						goto IL_00EF;
					case 3:
						goto IL_0065;
					case 4:
						goto IL_003C;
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
							if (text == string.Empty)
							{
								num2 = 2;
								continue;
							}
							if (true)
							{
							}
							num3 = this.ᜀ(text);
							num2 = 0;
							continue;
						}
						break;
					}
					if (text == null)
					{
						num2 = 4;
					}
					else
					{
						num2 = 5;
					}
				}
				IL_003C:
				throw new ArgumentNullException(PdfNamedAction.b("歷\uea8e\ue990\ue792", num));
				IL_0065:
				throw new ArgumentException(PdfNamedAction.b("쒌\ue18e\uf290ﲒ\ue794\ue596ﲘ\uf89a\ue99c뾞잠쪢삤쮦춨讪쎬캮\udcb0횲", num));
				IL_00EF:
				throw new ArgumentException(PdfNamedAction.b("첌\ue18eﾐﲒ\ue194\uf696\ued98\uf29a\uf29c\uf19e膠힢삤\udfa6\udda8讪캬캮\udfb0鎲\udbb4\ud8b6춸鮺\udfbc\udabe\ue1c0ꛂ\ua8c4럆뷈닊", num));
				IL_00F4:
				return this[num3];
			}
		}

		/// <summary>
		/// Gets or sets the page.
		/// </summary>
		// Token: 0x1700014D RID: 333
		// (get) Token: 0x06000485 RID: 1157 RVA: 0x0008C5F8 File Offset: 0x0008B5F8
		// (set) Token: 0x06000486 RID: 1158 RVA: 0x0008C63C File Offset: 0x0008B63C
		public PdfPageBase PageWidget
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
				return this.ᜀ;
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
				this.ᜀ = value;
			}
		}

		// Token: 0x06000487 RID: 1159 RVA: 0x0008C680 File Offset: 0x0008B680
		internal PdfAnnotationWidgetCollection(PdfPageBase A_0)
		{
			int num = 17;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentException(PdfNamedAction.b("ﾎ\uf090\uf492\uf094", num));
			}
			this.ᜀ = A_0;
			int i = 0;
			int count = this.ᜀ.TerminalAnnotation.Count;
			while (i < count)
			{
				PdfAnnotation pdfAnnotation = this.ᜀ(i);
				if (pdfAnnotation != null)
				{
					this.DoAdd(pdfAnnotation);
				}
				i++;
			}
			this.PageWidget = this.ᜀ;
		}

		// Token: 0x06000488 RID: 1160 RVA: 0x0008C700 File Offset: 0x0008B700
		private void ᜁ(string A_0)
		{
			int num = 13;
			while (this.ᜃ(A_0))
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
					return;
				}
			}
			throw new ArgumentException(PdfNamedAction.b("쾊\uf88cﾎ\ufd90朗\uf694\uf696\ued98ﺚ붜ﺞ쾠춢쪤펦좨\udfaa쒬삮\udfb0鎲펴\ud8b6첸햺\ud9bc醾", num));
		}

		/// <summary>
		/// Adds annotation to collection.
		/// </summary>
		/// <param name="annotation">Annotation to be added to collection.</param>
		/// <returns>Position of the annotation in collection.</returns>
		// Token: 0x06000489 RID: 1161 RVA: 0x0008C764 File Offset: 0x0008B764
		public override int Add(PdfAnnotation annotation)
		{
			int num = 18;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0042;
				case 2:
					goto IL_0062;
				case 3:
					if (!(annotation is PdfTextMarkupAnnotation))
					{
						goto IL_00BB;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0042;
					default:
						if (false)
						{
						}
						num2 = 0;
						continue;
					}
					break;
				case 4:
					goto IL_0038;
				}
				if (annotation == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 3;
				continue;
				IL_0042:
				PdfTextMarkupAnnotation pdfTextMarkupAnnotation = annotation as PdfTextMarkupAnnotation;
				pdfTextMarkupAnnotation.ᜀ(this.ᜀ.Size);
				num2 = 2;
			}
			IL_0038:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf18fﲑ望秊\uec97ﮙ\ue89b\uf79d쾟첡", num));
			IL_0062:
			IL_00BB:
			return this.DoAdd(annotation);
		}

		// Token: 0x0600048A RID: 1162 RVA: 0x0008C834 File Offset: 0x0008B834
		protected override int DoAdd(PdfAnnotation annot)
		{
			int num = 18;
			for (;;)
			{
				int num2 = 8;
				for (;;)
				{
					spr\u1736 spr_u2;
					switch (num2)
					{
					case 0:
					{
						spr\u2077 spr_u;
						spr_u.ᜃ(new spr\u1736(annot));
						this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("톏ﲑ望秊\uec97\ue999", num), spr_u);
						goto IL_011B;
					}
					case 1:
					{
						spr\u2077 spr_u = this.ᜀ.CrossTable.ᜄ(this.ᜀ.Dictionary.ᜈ(PdfNamedAction.b("톏ﲑ望秊\uec97\ue999", num))) as spr\u2077;
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_0073;
					case 3:
						goto IL_0073;
					case 4:
						goto IL_0126;
					case 5:
						goto IL_0071;
					case 6:
					{
						if (this.ᜀ.Dictionary.ᜆ(PdfNamedAction.b("톏ﲑ望秊\uec97\ue999", num)))
						{
							num2 = 1;
							continue;
						}
						spr\u2077 spr_u = new spr\u2077();
						num2 = 3;
						continue;
					}
					case 7:
					{
						spr\u2077 spr_u;
						if (!spr_u.ᜀ(spr_u2))
						{
							num2 = 0;
							continue;
						}
						goto IL_0191;
					}
					case 8:
						if (annot != null)
						{
							annot.ᜀ(this.ᜀ);
							spr\u2077 spr_u = null;
							num2 = 6;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011B;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 5;
							continue;
						}
						break;
					}
					break;
					IL_0073:
					spr_u2 = new spr\u1736(annot);
					num2 = 7;
					continue;
					IL_011B:
					num2 = 4;
				}
			}
			IL_0071:
			throw new ArgumentNullException(PdfNamedAction.b("\uf18fﲑ望秊\uec97ﮙ\ue89b\uf79d쾟첡", num));
			IL_0126:
			IL_0191:
			return base.DoAdd(annot);
		}

		// Token: 0x0600048B RID: 1163 RVA: 0x0008C9DC File Offset: 0x0008B9DC
		internal string ᜂ(string A_0)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					List<string> list = new List<string>();
					IEnumerator enumerator = base.List.GetEnumerator();
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_015E;
						case 1:
							return text;
						case 2:
						{
							try
							{
								num = 2;
								for (;;)
								{
									switch (num)
									{
									case 0:
										goto IL_00F4;
									case 3:
										num = 0;
										continue;
									case 4:
									{
										if (!enumerator.MoveNext())
										{
											num = 3;
											continue;
										}
										PdfAnnotation pdfAnnotation = (PdfAnnotation)enumerator.Current;
										list.Add(pdfAnnotation.Text);
										num = 1;
										continue;
									}
									}
									IL_00AA:
									num = 4;
									continue;
									goto IL_00AA;
								}
								IL_00F4:
								goto IL_0068;
							}
							finally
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
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num = 2;
									for (;;)
									{
										switch (num)
										{
										case 0:
											goto IL_015B;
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
											goto IL_015D;
										}
										break;
									}
								}
								IL_015B:
								IL_015D:;
							}
							goto IL_015E;
							IL_0068:
							text = A_0;
							int num2 = 0;
							num = 4;
							continue;
						}
						case 3:
						{
							if (list.IndexOf(text) == -1)
							{
								num = 1;
								continue;
							}
							int num2;
							text = A_0 + num2;
							num2++;
							num = 0;
							continue;
						}
						case 4:
							if (true)
							{
							}
							goto IL_015E;
						}
						break;
						IL_015E:
						num = 3;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x0600048C RID: 1164 RVA: 0x0008CB8C File Offset: 0x0008BB8C
		internal bool ᜃ(string A_0)
		{
			switch (0)
			{
			default:
			{
				if (true)
				{
				}
				IEnumerator enumerator = base.List.GetEnumerator();
				bool flag;
				try
				{
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_00C3;
						case 1:
							goto IL_00B5;
						case 2:
						{
							PdfAnnotation pdfAnnotation;
							if (pdfAnnotation.Text == A_0)
							{
								num = 4;
								continue;
							}
							break;
						}
						case 3:
							num = 0;
							continue;
						case 4:
							flag = false;
							num = 1;
							continue;
						case 6:
						{
							if (!enumerator.MoveNext())
							{
								num = 3;
								continue;
							}
							PdfAnnotation pdfAnnotation = (PdfAnnotation)enumerator.Current;
							num = 2;
							continue;
						}
						}
						IL_0060:
						num = 6;
						continue;
						goto IL_0060;
					}
					IL_00B5:
					return flag;
					IL_00C3:
					return true;
				}
				finally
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
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (disposable != null)
								{
									num = 2;
									continue;
								}
								goto IL_0128;
							case 1:
								goto IL_0126;
							case 2:
								disposable.Dispose();
								num = 1;
								continue;
							}
							break;
						}
					}
					IL_0126:
					IL_0128:;
				}
				return flag;
			}
			}
		}

		// Token: 0x0600048D RID: 1165 RVA: 0x0008CCD4 File Offset: 0x0008BCD4
		private int ᜀ(string A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					num = -1;
					IEnumerator enumerator = base.List.GetEnumerator();
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if ((base.List[base.List.Count - 1] as PdfAnnotationWidget).Text != A_0)
							{
								num2 = 1;
								continue;
							}
							return num;
						case 1:
							num = -1;
							num2 = 3;
							continue;
						case 2:
							if (true)
							{
							}
							num2 = 0;
							continue;
						case 3:
							return num;
						case 4:
							if (num == base.List.Count - 1)
							{
								num2 = 2;
								continue;
							}
							return num;
						case 5:
							try
							{
								num2 = 1;
								int num3;
								for (;;)
								{
									PdfAnnotation pdfAnnotation;
									string[] array;
									switch (num2)
									{
									case 0:
										if (pdfAnnotation.Text != string.Empty)
										{
											num2 = 9;
											continue;
										}
										break;
									case 2:
										if (!enumerator.MoveNext())
										{
											num2 = 5;
											continue;
										}
										pdfAnnotation = (PdfAnnotation)enumerator.Current;
										num++;
										num2 = 3;
										continue;
									case 3:
										if (!(pdfAnnotation.Text == A_0))
										{
											num2 = 8;
											continue;
										}
										goto IL_01CC;
									case 4:
										if (array[0] == A_0)
										{
											num2 = 11;
											continue;
										}
										break;
									case 5:
										goto IL_01CC;
									case 6:
										goto IL_015E;
									case 7:
										num2 = 0;
										continue;
									case 8:
										num2 = 10;
										continue;
									case 9:
										goto IL_0163;
									case 10:
										if (pdfAnnotation.Text == null)
										{
											num2 = 7;
											continue;
										}
										goto IL_0163;
									case 11:
										num3 = num;
										num2 = 6;
										continue;
									case 12:
										goto IL_01D8;
									}
									IL_00CB:
									num2 = 2;
									continue;
									goto IL_00CB;
									IL_0163:
									array = pdfAnnotation.Text.Split(new char[] { '(' });
									num2 = 4;
									continue;
									IL_01CC:
									num2 = 12;
								}
								IL_015E:
								return num3;
								IL_01D8:
								goto IL_0059;
							}
							finally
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
								for (;;)
								{
									IDisposable disposable = enumerator as IDisposable;
									num2 = 2;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable.Dispose();
											num2 = 1;
											continue;
										case 1:
											goto IL_023F;
										case 2:
											if (disposable != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_0241;
										}
										break;
									}
								}
								IL_023F:
								IL_0241:;
							}
							return num;
							IL_0059:
							num2 = 4;
							continue;
						}
						break;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x0600048E RID: 1166 RVA: 0x0008CF9C File Offset: 0x0008BF9C
		private PdfAnnotation ᜀ(int A_0)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				PdfAnnotation pdfAnnotation;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = this.ᜀ.TerminalAnnotation[A_0];
					spr\u202B spr_u202B = this.ᜀ.CrossTable;
					pdfAnnotation = null;
					spr\u2017 spr_u = PdfAnnotationWidget.ᜀ(spr_u1C3E, spr_u202B, PdfNamedAction.b("\uda88ﺊ\uef8cﮎ\ue890\ue392\uf094", num), true) as spr\u2017;
					PdfAnnotationWidgetTypes pdfAnnotationWidgetTypes = this.ᜀ(spr_u, spr_u1C3E, spr_u202B);
					spr\u2077 spr_u2 = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("\udb88\uee8a\uee8cﮎ", num))) as spr\u2077;
					int num2 = 53;
					for (;;)
					{
						spr\u1C3E spr_u1C3E2;
						PdfAnnotationWidget pdfAnnotationWidget;
						sprᡧ sprᡧ;
						sprᡧ sprᡧ2;
						PdfAnnotationWidgetTypes pdfAnnotationWidgetTypes2;
						RectangleF rectangleF;
						switch (num2)
						{
						case 0:
							goto IL_08B0;
						case 1:
							num2 = 60;
							continue;
						case 2:
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("\udc88춊", num)))
							{
								num2 = 66;
								continue;
							}
							goto IL_08B0;
						case 3:
							num2 = 62;
							continue;
						case 4:
							goto IL_09B6;
						case 5:
						{
							spr\u1736 spr_u3;
							spr_u1C3E2 = spr_u3.ᜅ() as spr\u1C3E;
							num2 = 40;
							continue;
						}
						case 6:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("좈", num)))
							{
								num2 = 35;
								continue;
							}
							goto IL_08B0;
						case 7:
							if (pdfAnnotationWidget != null)
							{
								num2 = 18;
								continue;
							}
							return pdfAnnotation;
						case 8:
							spr_u1C3E2 = (spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num)) as spr\u1736).ᜅ() as spr\u1C3E;
							num2 = 41;
							continue;
						case 9:
							goto IL_08DC;
						case 10:
							goto IL_08B0;
						case 11:
							goto IL_08B0;
						case 12:
							goto IL_068D;
						case 13:
							goto IL_08B0;
						case 14:
							spr_u1C3E2 = spr\u202B.ᜂ(spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num))) as spr\u1C3E;
							num2 = 33;
							continue;
						case 15:
							goto IL_08B0;
						case 16:
							goto IL_08B0;
						case 17:
						{
							spr\u1C3E spr_u1C3E3 = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("좈", num))) as spr\u1C3E;
							spr\u1C3E spr_u1C3E4 = spr\u202B.ᜂ(spr_u1C3E3.ᜈ(PdfNamedAction.b("쾈", num))) as spr\u1C3E;
							sprᡧ = spr_u1C3E4.ᜈ(PdfNamedAction.b("쾈", num)) as sprᡧ;
							num2 = 4;
							continue;
						}
						case 18:
							pdfAnnotationWidget.BeforeNameChanges += this.ᜁ;
							num2 = 52;
							continue;
						case 19:
							goto IL_08B0;
						case 20:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_05D0;
							default:
								if (false)
								{
								}
								goto IL_08B0;
							}
							break;
						case 21:
							goto IL_08B0;
						case 22:
						{
							spr\u1736 spr_u3;
							spr_u1C3E2 = spr_u3.ᜅ() as spr\u1C3E;
							spr_u1C3E2 = spr\u202B.ᜂ(spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num))) as spr\u1C3E;
							num2 = 58;
							continue;
						}
						case 23:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("좈", num)))
							{
								goto IL_05D0;
							}
							goto IL_09B6;
						case 24:
							goto IL_08B0;
						case 25:
							goto IL_08B0;
						case 26:
							goto IL_08B0;
						case 27:
							goto IL_08B0;
						case 28:
							goto IL_08B0;
						case 29:
							sprᡧ2 = spr_u1C3E2.ᜈ(PdfNamedAction.b("\udc88춊", num)) as sprᡧ;
							num2 = 9;
							continue;
						case 30:
							goto IL_08B0;
						case 31:
							goto IL_08B0;
						case 32:
							goto IL_08B0;
						case 33:
							goto IL_09DF;
						case 34:
						{
							spr\u1736 spr_u3;
							if (spr\u1736.ᜀ(spr_u3, null))
							{
								num2 = 22;
								continue;
							}
							num2 = 6;
							continue;
						}
						case 35:
							spr_u1C3E2 = spr_u1C3E.ᜈ(PdfNamedAction.b("좈", num)) as spr\u1C3E;
							num2 = 36;
							continue;
						case 36:
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쾈", num)))
							{
								num2 = 3;
								continue;
							}
							goto IL_08B0;
						case 37:
							goto IL_08DC;
						case 38:
							switch (pdfAnnotationWidgetTypes2)
							{
							case PdfAnnotationWidgetTypes.Highlight:
							case PdfAnnotationWidgetTypes.Underline:
							case PdfAnnotationWidgetTypes.StrikeOut:
							case PdfAnnotationWidgetTypes.Squiggly:
								pdfAnnotation = this.ᜀ(spr_u1C3E, spr_u202B, rectangleF);
								num2 = 20;
								continue;
							case PdfAnnotationWidgetTypes.AnnotationStates:
								pdfAnnotation = this.ᜀ(spr_u1C3E, spr_u202B);
								num2 = 43;
								continue;
							case PdfAnnotationWidgetTypes.TextAnnotation:
								pdfAnnotation = this.ᜇ(spr_u1C3E, spr_u202B);
								num2 = 21;
								continue;
							case PdfAnnotationWidgetTypes.LinkAnnotation:
							{
								string text;
								pdfAnnotation = this.ᜂ(spr_u1C3E, spr_u202B, rectangleF, text);
								num2 = 51;
								continue;
							}
							case PdfAnnotationWidgetTypes.DocumentLinkAnnotation:
								pdfAnnotation = this.ᜃ(spr_u1C3E, spr_u202B, rectangleF);
								num2 = 27;
								continue;
							case PdfAnnotationWidgetTypes.FileLinkAnnotation:
							{
								spr\u1736 spr_u3 = spr_u1C3E.ᜈ(PdfNamedAction.b("좈", num)) as spr\u1736;
								num2 = 34;
								continue;
							}
							case PdfAnnotationWidgetTypes.FreeTextAnnotation:
								if (true)
								{
								}
								pdfAnnotation = this.ᜂ(spr_u1C3E, spr_u202B);
								num2 = 50;
								continue;
							case PdfAnnotationWidgetTypes.LineAnnotation:
							{
								string text;
								pdfAnnotation = this.ᜁ(spr_u1C3E, spr_u202B, rectangleF, text);
								num2 = 30;
								continue;
							}
							case PdfAnnotationWidgetTypes.SquareandCircleAnnotation:
								pdfAnnotation = this.ᜆ(spr_u1C3E, spr_u202B);
								num2 = 44;
								continue;
							case PdfAnnotationWidgetTypes.PolygonandPolylineAnnotation:
								pdfAnnotation = this.ᜄ(spr_u1C3E, spr_u202B);
								num2 = 39;
								continue;
							case PdfAnnotationWidgetTypes.TextMarkupAnnotation:
								pdfAnnotation = this.ᜈ(spr_u1C3E, spr_u202B);
								num2 = 28;
								continue;
							case PdfAnnotationWidgetTypes.CaretAnnotation:
								pdfAnnotation = this.ᜁ(spr_u1C3E, spr_u202B);
								num2 = 26;
								continue;
							case PdfAnnotationWidgetTypes.RubberStampAnnotation:
							{
								string text;
								pdfAnnotation = this.ᜅ(spr_u1C3E, spr_u202B, rectangleF, text);
								num2 = 25;
								continue;
							}
							case PdfAnnotationWidgetTypes.LnkAnnotation:
								sprᡧ = null;
								num2 = 23;
								continue;
							case PdfAnnotationWidgetTypes.PopupAnnotation:
							{
								string text;
								pdfAnnotation = this.ᜄ(spr_u1C3E, spr_u202B, rectangleF, text);
								num2 = 31;
								continue;
							}
							case PdfAnnotationWidgetTypes.FileAttachmentAnnotation:
							{
								spr\u1C3E spr_u1C3E4 = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("쾈\ud88a", num))) as spr\u1C3E;
								sprᡧ = spr\u202B.ᜂ(spr_u1C3E4.ᜈ(PdfNamedAction.b("쾈", num))) as sprᡧ;
								pdfAnnotation = this.ᜀ(spr_u1C3E, spr_u202B, rectangleF, sprᡧ.ᜋ().ToString());
								num2 = 19;
								continue;
							}
							case PdfAnnotationWidgetTypes.SoundAnnotation:
							{
								spr\u1C3E spr_u1C3E4 = spr\u202B.ᜂ(spr_u1C3E.ᜈ(PdfNamedAction.b("\uda88\ue48a\uf88c\ue18e\uf590", num))) as spr\u1C3E;
								pdfAnnotation = this.ᜂ(spr_u1C3E, spr_u202B, rectangleF);
								num2 = 0;
								continue;
							}
							case PdfAnnotationWidgetTypes.MovieAnnotation:
								pdfAnnotation = this.ᜃ(spr_u1C3E, spr_u202B);
								num2 = 13;
								continue;
							case PdfAnnotationWidgetTypes.ScreenAnnotation:
								pdfAnnotation = this.ᜁ(spr_u1C3E, spr_u202B, rectangleF);
								num2 = 24;
								continue;
							case PdfAnnotationWidgetTypes.WidgetAnnotation:
								pdfAnnotation = this.ᜋ(spr_u1C3E, spr_u202B);
								num2 = 61;
								continue;
							case PdfAnnotationWidgetTypes.PrinterMarkAnnotation:
								pdfAnnotation = this.ᜅ(spr_u1C3E, spr_u202B);
								num2 = 15;
								continue;
							case PdfAnnotationWidgetTypes.TrapNetworkAnnotation:
								pdfAnnotation = this.ᜉ(spr_u1C3E, spr_u202B);
								num2 = 10;
								continue;
							case PdfAnnotationWidgetTypes.WatermarkAnnotation:
								pdfAnnotation = this.ᜊ(spr_u1C3E, spr_u202B);
								num2 = 11;
								continue;
							case PdfAnnotationWidgetTypes.TextWebLinkAnnotation:
							{
								string text;
								pdfAnnotation = this.ᜀ(spr_u1C3E, spr_u202B, text);
								num2 = 42;
								continue;
							}
							default:
								num2 = 1;
								continue;
							}
							break;
						case 39:
							goto IL_08B0;
						case 40:
							goto IL_0465;
						case 41:
							goto IL_09DF;
						case 42:
							goto IL_08B0;
						case 43:
							goto IL_08B0;
						case 44:
							goto IL_08B0;
						case 45:
						{
							sprᡧ sprᡧ3 = spr_u1C3E.ᜈ(PdfNamedAction.b("쪈\ue48a\ue38cﮎ\uf490ﶒ\ue194\ue496", num)) as sprᡧ;
							string text = sprᡧ3.ᜋ().ToString();
							num2 = 54;
							continue;
						}
						case 46:
							num2 = 47;
							continue;
						case 47:
							if (spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num)) is sprᡧ)
							{
								num2 = 57;
								continue;
							}
							sprᡧ2 = (spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num)) as spr\u1736).ᜅ() as sprᡧ;
							num2 = 56;
							continue;
						case 48:
							if (spr_u1C3E2.ᜈ(PdfNamedAction.b("\udc88춊", num)) is sprᡧ)
							{
								num2 = 29;
								continue;
							}
							sprᡧ2 = (spr_u1C3E2.ᜈ(PdfNamedAction.b("\udc88춊", num)) as spr\u1736).ᜅ() as sprᡧ;
							num2 = 37;
							continue;
						case 49:
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("쾈", num)))
							{
								num2 = 46;
								continue;
							}
							num2 = 2;
							continue;
						case 50:
							goto IL_08B0;
						case 51:
							goto IL_08B0;
						case 52:
							return pdfAnnotation;
						case 53:
							if (spr_u2 != null)
							{
								num2 = 64;
								continue;
							}
							return pdfAnnotation;
						case 54:
							goto IL_081C;
						case 55:
							goto IL_08B0;
						case 56:
							goto IL_068D;
						case 57:
							sprᡧ2 = spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num)) as sprᡧ;
							num2 = 12;
							continue;
						case 58:
							if (spr_u1C3E2 == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0465;
						case 59:
							if (spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num)) is spr\u1736)
							{
								num2 = 8;
								continue;
							}
							goto IL_09DF;
						case 60:
							goto IL_08B0;
						case 61:
							goto IL_08B0;
						case 62:
							if (spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num)) is spr\u1C3E)
							{
								num2 = 14;
								continue;
							}
							num2 = 59;
							continue;
						case 63:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쪈\ue48a\ue38cﮎ\uf490ﶒ\ue194\ue496", num)))
							{
								num2 = 45;
								continue;
							}
							goto IL_081C;
						case 64:
						{
							rectangleF = spr_u2.ᜃ();
							string text = string.Empty;
							num2 = 63;
							continue;
						}
						case 65:
							goto IL_08B0;
						case 66:
							num2 = 48;
							continue;
						}
						break;
						IL_0465:
						num2 = 49;
						continue;
						IL_05D0:
						num2 = 17;
						continue;
						IL_068D:
						pdfAnnotation = this.ᜆ(spr_u1C3E, spr_u202B, rectangleF, sprᡧ2.ᜋ().ToString());
						num2 = 55;
						continue;
						IL_081C:
						pdfAnnotationWidgetTypes2 = pdfAnnotationWidgetTypes;
						num2 = 38;
						continue;
						IL_08B0:
						pdfAnnotationWidget = pdfAnnotation as PdfAnnotationWidget;
						num2 = 7;
						continue;
						IL_08DC:
						pdfAnnotation = this.ᜆ(spr_u1C3E, spr_u202B, rectangleF, sprᡧ2.ᜋ().ToString());
						num2 = 65;
						continue;
						IL_09B6:
						pdfAnnotation = this.ᜃ(spr_u1C3E, spr_u202B, rectangleF, sprᡧ.ᜋ().Substring(1));
						num2 = 16;
						continue;
						IL_09DF:
						sprᡧ sprᡧ4 = spr_u1C3E2.ᜈ(PdfNamedAction.b("쾈", num)) as sprᡧ;
						pdfAnnotation = this.ᜆ(spr_u1C3E, spr_u202B, rectangleF, sprᡧ4.ᜋ().ToString());
						num2 = 32;
					}
				}
				return pdfAnnotation;
			}
			}
		}

		// Token: 0x0600048F RID: 1167 RVA: 0x0008DAF4 File Offset: 0x0008CAF4
		private PdfAnnotationWidgetTypes ᜀ(spr\u2017 A_0, spr\u1C3E A_1, spr\u202B A_2)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				PdfAnnotationWidgetTypes pdfAnnotationWidgetTypes;
				for (;;)
				{
					string text = A_0.ᜅ();
					pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.Null;
					spr\u22BC spr_u22BC = PdfAnnotationWidget.ᜀ(A_1, A_2, PdfNamedAction.b("톁\uf183\ue485ﲇ\uf389ﲋ\ueb8d", num), true) as spr\u22BC;
					int num2 = 12;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							if (A_1.ᜆ(PdfNamedAction.b("쎁", num)))
							{
								num2 = 25;
								continue;
							}
							spr\u2017 spr_u = A_1.ᜈ(PdfNamedAction.b("톁\uf183\ue485ﲇ\uf389ﲋ\ueb8d", num)) as spr\u2017;
							num2 = 30;
							continue;
						}
						case 1:
							goto IL_0414;
						case 2:
							return pdfAnnotationWidgetTypes;
						case 3:
							return pdfAnnotationWidgetTypes;
						case 4:
							return pdfAnnotationWidgetTypes;
						case 5:
							return pdfAnnotationWidgetTypes;
						case 6:
							goto IL_0585;
						case 7:
						{
							string text2;
							if ((text2 = text.ToLower()) != null)
							{
								num2 = 16;
								continue;
							}
							return pdfAnnotationWidgetTypes;
						}
						case 8:
							num2 = 23;
							continue;
						case 9:
							return pdfAnnotationWidgetTypes;
						case 10:
							pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.LinkAnnotation;
							num2 = 37;
							continue;
						case 11:
							if (A_0.ᜅ().ToString() == PdfNamedAction.b("캁\ue583\uf385\ue687\ue989\ue48b", num))
							{
								num2 = 35;
								continue;
							}
							return pdfAnnotationWidgetTypes;
						case 12:
							if (spr_u22BC != null)
							{
								num2 = 24;
								continue;
							}
							goto IL_0585;
						case 13:
						{
							int num3;
							switch (num3)
							{
							case 0:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.SoundAnnotation;
								num2 = 21;
								continue;
							case 1:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.PopupAnnotation;
								num2 = 2;
								continue;
							case 2:
								num2 = 0;
								continue;
							case 3:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.FileAttachmentAnnotation;
								num2 = 14;
								continue;
							case 4:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.LineAnnotation;
								num2 = 15;
								continue;
							case 5:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.WidgetAnnotation;
								num2 = 31;
								continue;
							case 6:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.Highlight;
								num2 = 36;
								continue;
							case 7:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.Underline;
								num2 = 32;
								continue;
							case 8:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.StrikeOut;
								num2 = 9;
								continue;
							case 9:
								pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.Squiggly;
								num2 = 5;
								continue;
							case 10:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0585;
								default:
									if (false)
									{
									}
									pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.RubberStampAnnotation;
									num2 = 4;
									continue;
								}
								break;
							default:
								num2 = 20;
								continue;
							}
							break;
						}
						case 14:
							return pdfAnnotationWidgetTypes;
						case 15:
							return pdfAnnotationWidgetTypes;
						case 16:
							num2 = 19;
							continue;
						case 17:
							return pdfAnnotationWidgetTypes;
						case 18:
						{
							string text3;
							if (text3 == PdfNamedAction.b("캁\ued83\ue885\ue387", num))
							{
								num2 = 28;
								continue;
							}
							return pdfAnnotationWidgetTypes;
						}
						case 19:
							if (spr᱅.ᮅ == null)
							{
								num2 = 22;
								continue;
							}
							goto IL_0414;
						case 20:
							if (true)
							{
							}
							num2 = 33;
							continue;
						case 21:
							return pdfAnnotationWidgetTypes;
						case 22:
							spr᱅.ᮅ = new Dictionary<string, int>(11)
							{
								{
									PdfNamedAction.b("\uf181\ueb83\uf385\ue687\uee89", num),
									0
								},
								{
									PdfNamedAction.b("\uf681\ue183ﺅﲇ", num),
									1
								},
								{
									PdfNamedAction.b("\uee81\ued83\ue885\ue387", num),
									2
								},
								{
									PdfNamedAction.b("\ue481\ued83\uea85\ued87\ueb89\uf88b揄\uf18f\uf191ﲓﮕﶗ\uf499\ue89b", num),
									3
								},
								{
									PdfNamedAction.b("\uee81\ued83\ue885\ued87", num),
									4
								},
								{
									PdfNamedAction.b("\uf581\ued83\ue285\uef87\uef89\uf88b", num),
									5
								},
								{
									PdfNamedAction.b("\uea81\ued83\ue185\ue087\ue689\ue58b\ue98d\uf88f\ue691", num),
									6
								},
								{
									PdfNamedAction.b("\uf781\uea83\ue285\ued87\uf889\ue08b\ue78dﺏ\uf791", num),
									7
								},
								{
									PdfNamedAction.b("\uf181\uf083\uf485\ue187\ue189\ue98b\ue18d\ue58f\ue691", num),
									8
								},
								{
									PdfNamedAction.b("\uf181\uf583\uf385\ue187\ued89\ueb8b\ue28d\ue98f", num),
									9
								},
								{
									PdfNamedAction.b("\uf181\uf083\ue785\ue587憎", num),
									10
								}
							};
							num2 = 1;
							continue;
						case 23:
						{
							bool flag;
							if (!flag)
							{
								num2 = 10;
								continue;
							}
							pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.TextWebLinkAnnotation;
							num2 = 17;
							continue;
						}
						case 24:
							spr_u22BC.ᜀ();
							num2 = 6;
							continue;
						case 25:
						{
							spr\u1C3E spr_u1C3E = spr\u202B.ᜂ(A_1.ᜈ(PdfNamedAction.b("쎁", num))) as spr\u1C3E;
							A_0 = spr_u1C3E.ᜈ(PdfNamedAction.b("톁", num)) as spr\u2017;
							spr\u2077 spr_u2 = A_1.ᜈ(PdfNamedAction.b("삁\ueb83\uf485\uec87\uef89ﺋ", num)) as spr\u2077;
							bool flag = this.ᜀ(spr_u2);
							num2 = 38;
							continue;
						}
						case 26:
							num2 = 13;
							continue;
						case 27:
						{
							string text2;
							int num3;
							if (spr᱅.ᮅ.TryGetValue(text2, out num3))
							{
								num2 = 26;
								continue;
							}
							return pdfAnnotationWidgetTypes;
						}
						case 28:
							pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.DocumentLinkAnnotation;
							num2 = 3;
							continue;
						case 29:
							return pdfAnnotationWidgetTypes;
						case 30:
						{
							spr\u2017 spr_u;
							string text3;
							if ((text3 = spr_u.ᜅ().ToString()) != null)
							{
								num2 = 34;
								continue;
							}
							return pdfAnnotationWidgetTypes;
						}
						case 31:
							return pdfAnnotationWidgetTypes;
						case 32:
							return pdfAnnotationWidgetTypes;
						case 33:
							return pdfAnnotationWidgetTypes;
						case 34:
							num2 = 18;
							continue;
						case 35:
							pdfAnnotationWidgetTypes = PdfAnnotationWidgetTypes.FileLinkAnnotation;
							num2 = 29;
							continue;
						case 36:
							return pdfAnnotationWidgetTypes;
						case 37:
							return pdfAnnotationWidgetTypes;
						case 38:
							if (A_0.ᜅ().ToString() == PdfNamedAction.b("힁횃쾅", num))
							{
								num2 = 8;
								continue;
							}
							num2 = 11;
							continue;
						}
						break;
						IL_0414:
						num2 = 27;
						continue;
						IL_0585:
						num2 = 7;
					}
				}
				return pdfAnnotationWidgetTypes;
			}
			}
		}

		// Token: 0x06000490 RID: 1168 RVA: 0x0008E100 File Offset: 0x0008D100
		private PdfAnnotation ᜀ(spr\u1C3E A_0, spr\u202B A_1, string A_2)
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
			PdfAnnotation pdfAnnotation = new PdfTextWebLinkAnnotationWidget(A_0, A_1, A_2);
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000491 RID: 1169 RVA: 0x0008E154 File Offset: 0x0008D154
		private PdfAnnotation ᜃ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2)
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
			PdfAnnotation pdfAnnotation = new PdfDocumentLinkAnnotationWidget(A_0, A_1, A_2);
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000492 RID: 1170 RVA: 0x0008E1A8 File Offset: 0x0008D1A8
		private PdfAnnotation ᜆ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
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
			PdfAnnotation pdfAnnotation = new PdfFileLinkAnnotationWidget(A_0, A_1, A_2, A_3);
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000493 RID: 1171 RVA: 0x0008E1FC File Offset: 0x0008D1FC
		private PdfAnnotation ᜋ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new spr\u2414();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000494 RID: 1172 RVA: 0x0008E24C File Offset: 0x0008D24C
		private PdfAnnotation ᜊ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000495 RID: 1173 RVA: 0x0008E29C File Offset: 0x0008D29C
		private PdfAnnotation ᜉ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000496 RID: 1174 RVA: 0x0008E2EC File Offset: 0x0008D2EC
		private PdfAnnotation ᜈ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000497 RID: 1175 RVA: 0x0008E33C File Offset: 0x0008D33C
		private PdfAnnotation ᜇ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000498 RID: 1176 RVA: 0x0008E38C File Offset: 0x0008D38C
		private PdfAnnotation ᜆ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x06000499 RID: 1177 RVA: 0x0008E3DC File Offset: 0x0008D3DC
		private PdfAnnotation ᜂ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2)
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
			PdfAnnotationWidget pdfAnnotationWidget = new PdfSoundAnnotationWidget(A_0, A_1, A_2);
			pdfAnnotationWidget.ᜀ(this.ᜀ);
			return pdfAnnotationWidget;
		}

		// Token: 0x0600049A RID: 1178 RVA: 0x0008E430 File Offset: 0x0008D430
		private PdfAnnotation ᜁ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotationWidget(A_0, A_1, A_2);
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x0600049B RID: 1179 RVA: 0x0008E484 File Offset: 0x0008D484
		private PdfAnnotation ᜅ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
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
			PdfAnnotation pdfAnnotation = new PdfRubberStampAnnotationWidget(A_0, A_1, A_2, A_3);
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x0600049C RID: 1180 RVA: 0x0008E4D8 File Offset: 0x0008D4D8
		private PdfAnnotation ᜅ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x0600049D RID: 1181 RVA: 0x0008E528 File Offset: 0x0008D528
		private PdfAnnotation ᜄ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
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
			PdfAnnotationWidget pdfAnnotationWidget = new PdfPopupAnnotationWidget(A_0, A_1, A_2, A_3);
			pdfAnnotationWidget.ᜀ(this.ᜀ);
			return pdfAnnotationWidget;
		}

		// Token: 0x0600049E RID: 1182 RVA: 0x0008E57C File Offset: 0x0008D57C
		private PdfAnnotation ᜄ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x0600049F RID: 1183 RVA: 0x0008E5CC File Offset: 0x0008D5CC
		private PdfAnnotation ᜃ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x060004A0 RID: 1184 RVA: 0x0008E61C File Offset: 0x0008D61C
		private PdfAnnotation ᜀ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2)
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
			PdfAnnotationWidget pdfAnnotationWidget = new PdfTextMarkupAnnotationWidget(A_0, A_1, A_2);
			pdfAnnotationWidget.ᜀ(this.ᜀ);
			return pdfAnnotationWidget;
		}

		// Token: 0x060004A1 RID: 1185 RVA: 0x0008E670 File Offset: 0x0008D670
		private PdfAnnotation ᜃ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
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
			PdfAnnotationWidget pdfAnnotationWidget = new PdfFileLinkAnnotationWidget(A_0, A_1, A_2, A_3);
			pdfAnnotationWidget.ᜀ(this.ᜀ);
			return pdfAnnotationWidget;
		}

		// Token: 0x060004A2 RID: 1186 RVA: 0x0008E6C4 File Offset: 0x0008D6C4
		private PdfAnnotation ᜂ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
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
			PdfAnnotationWidget pdfAnnotationWidget = new PdfUriAnnotationWidget(A_0, A_1, A_2, A_3);
			pdfAnnotationWidget.ᜀ(this.ᜀ);
			return pdfAnnotationWidget;
		}

		// Token: 0x060004A3 RID: 1187 RVA: 0x0008E718 File Offset: 0x0008D718
		private PdfAnnotation ᜁ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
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
			PdfAnnotationWidget pdfAnnotationWidget = new PdfLineAnnotationWidget(A_0, A_1, A_2, A_3);
			pdfAnnotationWidget.ᜀ(this.ᜀ);
			return pdfAnnotationWidget;
		}

		// Token: 0x060004A4 RID: 1188 RVA: 0x0008E76C File Offset: 0x0008D76C
		private PdfAnnotation ᜂ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x060004A5 RID: 1189 RVA: 0x0008E7BC File Offset: 0x0008D7BC
		private PdfAnnotation ᜀ(spr\u1C3E A_0, spr\u202B A_1, RectangleF A_2, string A_3)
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
			PdfAnnotationWidget pdfAnnotationWidget = new PdfAttachmentAnnotationWidget(A_0, A_1, A_2, A_3);
			pdfAnnotationWidget.ᜀ(this.ᜀ);
			return pdfAnnotationWidget;
		}

		// Token: 0x060004A6 RID: 1190 RVA: 0x0008E810 File Offset: 0x0008D810
		private PdfAnnotation ᜁ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x060004A7 RID: 1191 RVA: 0x0008E860 File Offset: 0x0008D860
		private PdfAnnotation ᜀ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfAnnotation pdfAnnotation = new PdfTextMarkupAnnotation();
			pdfAnnotation.ᜀ(this.ᜀ);
			return pdfAnnotation;
		}

		// Token: 0x060004A8 RID: 1192 RVA: 0x0008E8B0 File Offset: 0x0008D8B0
		protected override void DoInsert(int index, PdfAnnotation annot)
		{
			int num = 3;
			int num2 = 0;
			for (;;)
			{
				spr\u2077 spr_u;
				switch (num2)
				{
				case 1:
					if (annot == null)
					{
						num2 = 10;
						continue;
					}
					annot.ᜀ(this.ᜀ);
					num2 = 3;
					continue;
				case 2:
					spr_u = null;
					num2 = 12;
					continue;
				case 3:
					if (!(annot is PdfAnnotationWidget))
					{
						num2 = 2;
						continue;
					}
					goto IL_01D0;
				case 4:
					if (index > base.List.Count)
					{
						num2 = 8;
						continue;
					}
					num2 = 1;
					continue;
				case 5:
					goto IL_01D0;
				case 6:
					spr_u = this.ᜀ.CrossTable.ᜄ(this.ᜀ.Dictionary.ᜈ(PdfNamedAction.b("삀\ued82\ueb84\ue886ﶈ\uf88a", num))) as spr\u2077;
					num2 = 11;
					continue;
				case 7:
					goto IL_0165;
				case 8:
					goto IL_011C;
				case 9:
					if (true)
					{
					}
					num2 = 4;
					continue;
				case 10:
					goto IL_01CE;
				case 11:
					goto IL_0165;
				case 12:
					IL_012B:
					if (this.ᜀ.Dictionary.ᜆ(PdfNamedAction.b("삀\ued82\ueb84\ue886ﶈ\uf88a", num)))
					{
						num2 = 6;
						continue;
					}
					spr_u = new spr\u2077();
					num2 = 7;
					continue;
				}
				if (index >= 0)
				{
					num2 = 9;
					continue;
				}
				break;
				IL_01D0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_012B;
				default:
					goto IL_01E6;
				}
				IL_0165:
				spr_u.ᜀ(index, new spr\u1736(annot));
				this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("삀\ued82\ueb84\ue886ﶈ\uf88a", num), spr_u);
				num2 = 5;
			}
			IL_00D4:
			throw new IndexOutOfRangeException();
			IL_011C:
			goto IL_00D4;
			IL_01CE:
			throw new ArgumentNullException(PdfNamedAction.b("\ue080\ued82\ueb84\ue886ﶈ\uea8a歷\ue68eﺐﶒ", num));
			IL_01E6:
			if (false)
			{
			}
			base.DoInsert(index, annot);
		}

		// Token: 0x060004A9 RID: 1193 RVA: 0x0008EAB4 File Offset: 0x0008DAB4
		protected override void DoClear()
		{
			if (true)
			{
			}
			for (;;)
			{
				int num = 0;
				int count = base.List.Count;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (num >= count)
						{
							num2 = 6;
							continue;
						}
						PdfAnnotationWidget pdfAnnotationWidget = base.List[num] as PdfAnnotationWidget;
						num2 = 3;
						continue;
					}
					case 1:
						goto IL_00BE;
					case 2:
					{
						PdfAnnotationWidget pdfAnnotationWidget;
						this.ᜀ.ᜀ(pdfAnnotationWidget);
						num2 = 4;
						continue;
					}
					case 3:
					{
						PdfAnnotationWidget pdfAnnotationWidget;
						if (pdfAnnotationWidget != null)
						{
							num2 = 2;
							continue;
						}
						goto IL_004E;
					}
					case 4:
						goto IL_004E;
					case 5:
						goto IL_00BE;
					case 6:
						return;
					}
					break;
					IL_004E:
					num++;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					IL_00BE:
					num2 = 0;
				}
			}
		}

		// Token: 0x060004AA RID: 1194 RVA: 0x0008EB9C File Offset: 0x0008DB9C
		protected override void DoRemoveAt(int index)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					PdfAnnotation pdfAnnotation;
					this.ᜀ.ᜀ(pdfAnnotation);
					num = 3;
					continue;
				}
				case 1:
					num = 6;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_00B5;
					}
					break;
				case 3:
					goto IL_00D4;
				case 4:
				{
					PdfAnnotation pdfAnnotation;
					if (pdfAnnotation is PdfAnnotationWidget)
					{
						num = 0;
						continue;
					}
					goto IL_00D6;
				}
				case 6:
				{
					if (index > base.List.Count)
					{
						num = 2;
						continue;
					}
					PdfAnnotation pdfAnnotation = base.List[index] as PdfAnnotation;
					if (true)
					{
					}
					num = 4;
					continue;
				}
				}
				if (index < 0)
				{
					break;
				}
				num = 1;
			}
			IL_0078:
			throw new IndexOutOfRangeException();
			IL_00B5:
			if (false)
			{
			}
			goto IL_0078;
			IL_00D4:
			IL_00D6:
			base.DoRemoveAt(index);
		}

		// Token: 0x060004AB RID: 1195 RVA: 0x0008EC88 File Offset: 0x0008DC88
		protected override void DoRemove(PdfAnnotation annot)
		{
			int num = 17;
			if (annot != null)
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
					this.ᜀ.ᜀ(annot);
					base.DoRemove(annot);
					return;
				}
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uee8eﾐﶒ杖\ue396\uf898\uef9a\uf49c\uf09e쾠", num));
		}

		// Token: 0x060004AC RID: 1196 RVA: 0x0008ECF8 File Offset: 0x0008DCF8
		internal bool ᜀ(spr\u2077 A_0)
		{
			switch (0)
			{
			default:
			{
				int num = 6;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						goto IL_012C;
					case 1:
					{
						if (A_0.ᜂ(num2) is spr\u2077)
						{
							num = 3;
							continue;
						}
						int num3 = (A_0.ᜂ(num2) as spr\u22BC).ᜀ();
						num = 13;
						continue;
					}
					case 2:
					{
						int num4;
						if (num4 > 0)
						{
							num = 15;
							continue;
						}
						int num5;
						num5++;
						num = 12;
						continue;
					}
					case 3:
					{
						spr\u2077 spr_u = A_0.ᜂ(num2) as spr\u2077;
						int num5 = 0;
						num = 7;
						continue;
					}
					case 4:
						return false;
					case 5:
						goto IL_00FC;
					case 7:
						goto IL_0173;
					case 8:
					{
						int num5;
						spr\u2077 spr_u;
						if (num5 >= spr_u.ᜈ())
						{
							num = 10;
							continue;
						}
						int num4 = (spr_u.ᜂ(num5) as spr\u22BC).ᜀ();
						num = 2;
						continue;
					}
					case 9:
						goto IL_012C;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							num = 5;
							continue;
						}
						break;
					case 11:
						return true;
					case 12:
						goto IL_0173;
					case 13:
					{
						int num3;
						if (num3 > 0)
						{
							num = 4;
							continue;
						}
						goto IL_00FC;
					}
					case 14:
						goto IL_0073;
					case 15:
						return false;
					case 16:
						if (num2 >= A_0.ᜈ())
						{
							num = 11;
							continue;
						}
						num = 1;
						continue;
					}
					if (A_0 == null)
					{
						num = 14;
						continue;
					}
					num2 = 0;
					num = 9;
					continue;
					IL_00FC:
					num2++;
					num = 0;
					continue;
					IL_012C:
					num = 16;
					continue;
					IL_0173:
					num = 8;
				}
				IL_0073:
				if (true)
				{
				}
				return false;
			}
			}
		}

		// Token: 0x0400052A RID: 1322
		private long \u2609\u008F\u008B\u00A3;

		// Token: 0x0400052B RID: 1323
		private bool \u25D8\u0098\u00AB\u008F;

		// Token: 0x0400052C RID: 1324
		private bool \u2460\u0083\u00B0\u0090;

		// Token: 0x0400052D RID: 1325
		private byte[] \u2609\u0080\u0099\u0085;

		// Token: 0x0400052E RID: 1326
		private byte \u2460\u00A2\u0082\u00A8;

		// Token: 0x0400052F RID: 1327
		private long \u2593\u0094\u00A7\u00A2;

		// Token: 0x04000530 RID: 1328
		private new PdfPageBase ᜀ;
	}
}
