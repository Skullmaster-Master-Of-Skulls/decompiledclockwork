using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents a choice field of an existing PDF document`s form.
	/// </summary>
	// Token: 0x02000069 RID: 105
	public class PdfChoiceWidgetFieldWidget : PdfStyledFieldWidget
	{
		/// <summary>
		/// Gets the collection of choice items.
		/// </summary>
		// Token: 0x170000C9 RID: 201
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x00077754 File Offset: 0x00076754
		public PdfListWidgetItemCollection Values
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
				return this.ᜁ();
			}
		}

		/// <summary>
		/// Gets or sets the first selected item in the list.
		/// </summary>
		// Token: 0x170000CA RID: 202
		// (get) Token: 0x060002E2 RID: 738 RVA: 0x00077798 File Offset: 0x00076798
		// (set) Token: 0x060002E3 RID: 739 RVA: 0x000777DC File Offset: 0x000767DC
		public int[] SelectedIndex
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
				return this.GetSelectedIndex();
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
				this.SetSelectedIndex(value);
			}
		}

		/// <summary>
		/// Gets or sets the value of the first selected item in the list.
		/// </summary>
		// Token: 0x170000CB RID: 203
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x00077820 File Offset: 0x00076820
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x00077864 File Offset: 0x00076864
		public string SelectedValue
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
				return this.GetSelectedValue()[0];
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
				this.SetSelectedValue(new string[] { value });
			}
		}

		/// <summary>
		/// Gets the first selected item in the list.
		/// </summary>
		// Token: 0x170000CC RID: 204
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x000778B4 File Offset: 0x000768B4
		[Obsolete("This property will be removed in next release.")]
		public PdfListWidgetItemCollection SelectedWidgetItem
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
				return this.SelectedItem;
			}
		}

		/// <summary>
		/// Gets the first selected item in the list.
		/// </summary>
		// Token: 0x170000CD RID: 205
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x000778F8 File Offset: 0x000768F8
		public PdfListWidgetItemCollection SelectedItem
		{
			get
			{
				switch (0)
				{
				default:
				{
					PdfListWidgetItemCollection pdfListWidgetItemCollection;
					for (;;)
					{
						pdfListWidgetItemCollection = null;
						int[] selectedIndex = this.SelectedIndex;
						int num = 0;
						int num2 = 4;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								int num3;
								if (num3 > -1)
								{
									num2 = 1;
									continue;
								}
								goto IL_0049;
							}
							case 1:
							{
								int num3;
								pdfListWidgetItemCollection.Add(this.Values[num3]);
								num2 = 3;
								continue;
							}
							case 2:
								return pdfListWidgetItemCollection;
							case 3:
								goto IL_0049;
							case 4:
								goto IL_00C6;
							case 5:
								if (num >= selectedIndex.Length)
								{
									num2 = 2;
									continue;
								}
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
									int num3 = selectedIndex[num];
									num2 = 0;
									continue;
								}
								}
								break;
							case 6:
								goto IL_00C6;
							}
							break;
							IL_0049:
							if (true)
							{
							}
							num++;
							num2 = 6;
							continue;
							IL_00C6:
							num2 = 5;
						}
					}
					return pdfListWidgetItemCollection;
				}
				}
			}
		}

		// Token: 0x060002E8 RID: 744 RVA: 0x000779EC File Offset: 0x000769EC
		internal PdfChoiceWidgetFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1)
		{
		}

		// Token: 0x060002E9 RID: 745 RVA: 0x00077A04 File Offset: 0x00076A04
		protected int[] GetSelectedIndex()
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				List<int> list;
				for (;;)
				{
					list = new List<int>();
					int num2 = 8;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							int num3 = 0;
							num2 = 4;
							continue;
						}
						case 1:
						{
							spr\u2077 spr_u;
							if (spr_u.ᜈ() <= 0)
							{
								goto IL_0081;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0081;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						}
						case 2:
							goto IL_0081;
						case 3:
						{
							int num3;
							spr\u2077 spr_u;
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 2;
								continue;
							}
							spr\u22BC spr_u22BC = base.CrossTable.ᜄ(spr_u.ᜂ(num3)) as spr\u22BC;
							list.Add(spr_u22BC.ᜀ());
							num3++;
							num2 = 7;
							continue;
						}
						case 4:
							goto IL_0178;
						case 5:
							if (list.Count == 0)
							{
								num2 = 6;
								continue;
							}
							goto IL_01AB;
						case 6:
							list.Add(-1);
							num2 = 10;
							continue;
						case 7:
							goto IL_0178;
						case 8:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("잍", num)))
							{
								num2 = 9;
								continue;
							}
							goto IL_0081;
						case 9:
						{
							spr\u2077 spr_u = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("잍", num))) as spr\u2077;
							num2 = 1;
							continue;
						}
						case 10:
							goto IL_0166;
						}
						break;
						IL_0081:
						num2 = 5;
						continue;
						IL_0178:
						num2 = 3;
					}
				}
				IL_0166:
				IL_01AB:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060002EA RID: 746 RVA: 0x00077BC4 File Offset: 0x00076BC4
		protected void SetSelectedIndex(int[] value)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00F9;
					case 1:
						goto IL_00F9;
					case 2:
					{
						int num3;
						if (num3 >= value.Length)
						{
							num2 = 17;
							continue;
						}
						int num4 = value[num3];
						List<string> list;
						list.Add(this.Values[num4].Value);
						num3++;
						num2 = 1;
						continue;
					}
					case 3:
						goto IL_0261;
					case 4:
						goto IL_0179;
					case 5:
						if (!this.ReadOnly)
						{
							num2 = 8;
							continue;
						}
						return;
					case 7:
					{
						if (value.Length > this.Values.Count)
						{
							num2 = 3;
							continue;
						}
						if (true)
						{
						}
						int num5 = 0;
						num2 = 13;
						continue;
					}
					case 8:
					{
						base.Dictionary.ᜁ(PdfNamedAction.b("삈", num), new spr\u2077(value));
						List<string> list = new List<string>();
						int num3 = 0;
						num2 = 0;
						continue;
					}
					case 9:
					{
						int num5;
						if (num5 >= value.Length)
						{
							num2 = 12;
							continue;
						}
						int num6 = value[num5];
						num2 = 18;
						continue;
					}
					case 10:
					{
						int num6;
						if (num6 >= this.Values.Count)
						{
							num2 = 16;
							continue;
						}
						int num5;
						num5++;
						num2 = 15;
						continue;
					}
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01A7;
						default:
							if (false)
							{
							}
							num2 = 7;
							continue;
						}
						break;
					case 12:
						num2 = 5;
						continue;
					case 13:
						goto IL_01F6;
					case 14:
						num2 = 10;
						continue;
					case 15:
						goto IL_01F6;
					case 16:
						goto IL_028F;
					case 17:
					{
						List<string> list;
						this.SetSelectedValue(list.ToArray());
						base.Changed = true;
						num2 = 4;
						continue;
					}
					case 18:
					{
						int num6;
						if (num6 >= 0)
						{
							goto IL_01A7;
						}
						goto IL_017E;
					}
					}
					if (value.Length != 0)
					{
						num2 = 11;
						continue;
					}
					break;
					IL_00F9:
					num2 = 2;
					continue;
					IL_01A7:
					num2 = 14;
					continue;
					IL_01F6:
					num2 = 9;
				}
				IL_011E:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uda88\uee8a\ue18c\uea8e\uf290\ue792\uf094\uf396킘\uf59a列爵\ud9a0", num));
				IL_0179:
				return;
				IL_017E:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uda88\uee8a\ue18c\uea8e\uf290\ue792\uf094\uf396킘\uf59a列爵\ud9a0", num));
				IL_0261:
				goto IL_011E;
				IL_028F:
				goto IL_017E;
			}
			}
		}

		// Token: 0x060002EB RID: 747 RVA: 0x00077E68 File Offset: 0x00076E68
		protected string[] GetSelectedValue()
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				List<string> list;
				for (;;)
				{
					list = new List<string>();
					int num2 = 1;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							goto IL_01AE;
						case 1:
						{
							if (base.Dictionary.ᜆ(PdfNamedAction.b("\udd8a", num)))
							{
								num2 = 16;
								continue;
							}
							int[] selectedIndex = this.SelectedIndex;
							num3 = 0;
							num2 = 11;
							continue;
						}
						case 2:
						{
							int num4;
							if (num4 > -1)
							{
								num2 = 3;
								continue;
							}
							goto IL_00FB;
						}
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01F7;
							default:
							{
								if (false)
								{
								}
								int num4;
								list.Add(this.Values[num4].Value);
								num2 = 6;
								continue;
							}
							}
							break;
						case 4:
						{
							spr\u23E2 spr_u23E;
							list.Add((spr_u23E as sprᡧ).ᜋ());
							num2 = 10;
							continue;
						}
						case 5:
						{
							int[] selectedIndex;
							if (num3 >= selectedIndex.Length)
							{
								num2 = 9;
								continue;
							}
							int num4 = selectedIndex[num3];
							num2 = 2;
							continue;
						}
						case 6:
							goto IL_00FB;
						case 7:
							goto IL_00D4;
						case 8:
						{
							spr\u23E2 spr_u23E;
							if (spr_u23E is sprᡧ)
							{
								num2 = 4;
								continue;
							}
							if (true)
							{
							}
							spr\u2077 spr_u = spr_u23E as spr\u2077;
							int num5 = 0;
							num2 = 13;
							continue;
						}
						case 9:
							goto IL_01D1;
						case 10:
							goto IL_00F6;
						case 11:
							goto IL_01AE;
						case 12:
							goto IL_01D6;
						case 13:
							goto IL_01D6;
						case 14:
						{
							spr\u2077 spr_u;
							int num5;
							if (num5 >= spr_u.ᜈ())
							{
								num2 = 15;
								continue;
							}
							sprᡧ sprᡧ = spr_u.ᜂ(num5) as sprᡧ;
							list.Add(sprᡧ.ᜋ());
							num5++;
							num2 = 12;
							continue;
						}
						case 15:
							goto IL_01F7;
						case 16:
						{
							spr\u23E2 spr_u23E = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("\udd8a", num)));
							num2 = 8;
							continue;
						}
						}
						break;
						IL_00FB:
						num3++;
						num2 = 0;
						continue;
						IL_01AE:
						num2 = 5;
						continue;
						IL_01D6:
						num2 = 14;
						continue;
						IL_01F7:
						num2 = 7;
					}
				}
				IL_00D4:
				IL_00F6:
				IL_01D1:
				return list.ToArray();
			}
			}
		}

		// Token: 0x060002EC RID: 748 RVA: 0x000780E4 File Offset: 0x000770E4
		protected void SetSelectedValue(string[] values)
		{
			int num = 3;
			switch (0)
			{
			default:
				for (;;)
				{
					List<int> list = new List<int>();
					List<string> list2 = new List<string>();
					PdfListWidgetItemCollection values2 = this.Values;
					int num2 = 0;
					int num3 = 34;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0319;
						case 1:
							goto IL_043C;
						case 2:
						{
							int num4;
							if (num4 >= values.Length)
							{
								num3 = 28;
								continue;
							}
							string text = values[num4];
							spr\u2077 spr_u;
							spr_u.ᜃ(new sprᡧ(text));
							num4++;
							num3 = 30;
							continue;
						}
						case 3:
						{
							spr\u23E2 spr_u23E;
							if (spr_u23E is sprᡧ)
							{
								num3 = 5;
								continue;
							}
							spr\u2077 spr_u = spr_u23E as spr\u2077;
							spr_u.ᜆ();
							int num4 = 0;
							num3 = 0;
							continue;
						}
						case 4:
						{
							int num5 = 0;
							num3 = 15;
							continue;
						}
						case 5:
							goto IL_00E9;
						case 6:
						{
							if (base.Dictionary.ᜆ(PdfNamedAction.b("힀", num)))
							{
								num3 = 11;
								continue;
							}
							spr\u2077 spr_u2 = new spr\u2077();
							int num6 = 0;
							num3 = 7;
							continue;
						}
						case 7:
							goto IL_040A;
						case 8:
						{
							spr\u2077 spr_u2;
							base.Dictionary.ᜁ(PdfNamedAction.b("힀", num), spr_u2);
							num3 = 20;
							continue;
						}
						case 9:
						{
							string text2;
							if (!list2.Contains(text2))
							{
								num3 = 21;
								continue;
							}
							num2++;
							num3 = 12;
							continue;
						}
						case 10:
						{
							bool flag = true;
							num3 = 24;
							continue;
						}
						case 11:
						{
							spr\u23E2 spr_u23E = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("힀", num)));
							num3 = 31;
							continue;
						}
						case 12:
							goto IL_0215;
						case 13:
						{
							int num6;
							if (num6 >= values.Length)
							{
								num3 = 8;
								continue;
							}
							string text3 = values[num6];
							spr\u2077 spr_u2;
							spr_u2.ᜃ(new sprᡧ(text3));
							num6++;
							num3 = 25;
							continue;
						}
						case 14:
						{
							int num5;
							int[] selectedIndex;
							if (selectedIndex[num5] == list.ToArray()[num5])
							{
								num3 = 10;
								continue;
							}
							bool flag = false;
							num3 = 32;
							continue;
						}
						case 15:
							goto IL_043C;
						case 16:
						{
							if (num2 >= values.Length)
							{
								num3 = 26;
								continue;
							}
							string text2 = values[num2];
							int num7 = 0;
							IEnumerator enumerator = values2.GetEnumerator();
							num3 = 29;
							continue;
						}
						case 17:
						{
							int num5;
							int[] selectedIndex;
							if (num5 >= selectedIndex.Length)
							{
								num3 = 22;
								continue;
							}
							num3 = 14;
							continue;
						}
						case 18:
							num3 = 3;
							continue;
						case 19:
							goto IL_0171;
						case 20:
							goto IL_0282;
						case 21:
							goto IL_0197;
						case 22:
							goto IL_01F1;
						case 23:
							goto IL_0599;
						case 24:
						{
							int num5;
							num5++;
							num3 = 1;
							continue;
						}
						case 25:
							goto IL_040A;
						case 26:
						{
							int[] selectedIndex = this.GetSelectedIndex();
							bool flag = false;
							num3 = 35;
							continue;
						}
						case 27:
							this.SetSelectedIndex(list.ToArray());
							num3 = 23;
							continue;
						case 28:
						{
							spr\u2077 spr_u;
							base.Dictionary.ᜁ(PdfNamedAction.b("힀", num), spr_u);
							num3 = 19;
							continue;
						}
						case 29:
							try
							{
								num3 = 2;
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
										switch (num3)
										{
										case 1:
										{
											string text2;
											PdfListWidgetItem pdfListWidgetItem;
											if (pdfListWidgetItem.Value == text2)
											{
												num3 = 5;
												continue;
											}
											int num7;
											num7++;
											num3 = 0;
											continue;
										}
										case 3:
											goto IL_053F;
										case 4:
											goto IL_053F;
										case 5:
										{
											int num7;
											list.Add(num7);
											num3 = 3;
											continue;
										}
										case 6:
										{
											IEnumerator enumerator;
											if (!enumerator.MoveNext())
											{
												num3 = 4;
												continue;
											}
											PdfListWidgetItem pdfListWidgetItem = (PdfListWidgetItem)enumerator.Current;
											list2.Add(pdfListWidgetItem.Value);
											num3 = 1;
											continue;
										}
										case 7:
											goto IL_054B;
										}
										break;
										IL_053F:
										num3 = 7;
										continue;
									}
									IL_051C:
									num3 = 6;
									continue;
									goto IL_051C;
								}
								IL_054B:
								goto IL_0176;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num3 = 2;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											goto IL_0596;
										case 1:
											disposable.Dispose();
											num3 = 0;
											continue;
										case 2:
											if (disposable != null)
											{
												num3 = 1;
												continue;
											}
											goto IL_0598;
										}
										break;
									}
								}
								IL_0596:
								IL_0598:;
							}
							goto IL_0599;
							IL_0176:
							num3 = 9;
							continue;
						case 30:
							goto IL_0319;
						case 31:
						{
							spr\u23E2 spr_u23E;
							if (spr_u23E != null)
							{
								num3 = 18;
								continue;
							}
							goto IL_00E9;
						}
						case 32:
							goto IL_01F1;
						case 33:
							goto IL_0111;
						case 34:
							if (true)
							{
							}
							goto IL_0215;
						case 35:
						{
							int[] selectedIndex;
							if (selectedIndex.Length == list.Count)
							{
								num3 = 4;
								continue;
							}
							goto IL_0599;
						}
						case 36:
						{
							bool flag;
							if (!flag)
							{
								num3 = 27;
								continue;
							}
							goto IL_0599;
						}
						}
						break;
						IL_00E9:
						base.Dictionary.ᜂ(PdfNamedAction.b("힀", num), values[0]);
						num3 = 33;
						continue;
						IL_01F1:
						num3 = 36;
						continue;
						IL_0215:
						num3 = 16;
						continue;
						IL_0319:
						num3 = 2;
						continue;
						IL_040A:
						num3 = 13;
						continue;
						IL_043C:
						num3 = 17;
						continue;
						IL_0599:
						num3 = 6;
					}
				}
				IL_0111:
				IL_0171:
				goto IL_0600;
				IL_0197:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue880\ued82\ue184\ue286\uf188", num));
				IL_0282:
				IL_0600:
				base.Changed = true;
				return;
			}
		}

		// Token: 0x060002ED RID: 749 RVA: 0x00078708 File Offset: 0x00077708
		internal PdfListWidgetItemCollection ᜁ()
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				PdfListWidgetItemCollection pdfListWidgetItemCollection;
				for (;;)
				{
					pdfListWidgetItemCollection = new PdfListWidgetItemCollection(this);
					spr\u2077 spr_u = PdfFieldWidget.ᜀ(base.Dictionary, base.CrossTable, PdfNamedAction.b("ㅽ\uf07f\uf681", num), true) as spr\u2077;
					int num2 = 0;
					int num3 = spr_u.ᜈ();
					int num4 = 1;
					for (;;)
					{
						PdfListWidgetItem pdfListWidgetItem;
						switch (num4)
						{
						case 0:
							goto IL_0084;
						case 1:
							goto IL_016D;
						case 2:
							goto IL_0084;
						case 3:
						{
							if (num2 >= num3)
							{
								num4 = 5;
								continue;
							}
							spr\u23E2 spr_u23E = base.CrossTable.ᜄ(spr_u.ᜂ(num2));
							pdfListWidgetItem = null;
							num4 = 4;
							continue;
						}
						case 4:
						{
							spr\u23E2 spr_u23E;
							if (spr_u23E is sprᡧ)
							{
								num4 = 6;
								continue;
							}
							spr\u2077 spr_u2 = spr_u23E as spr\u2077;
							sprᡧ sprᡧ = base.CrossTable.ᜄ(spr_u2.ᜂ(0)) as sprᡧ;
							sprᡧ sprᡧ2 = base.CrossTable.ᜄ(spr_u2.ᜂ(1)) as sprᡧ;
							pdfListWidgetItem = new PdfListWidgetItem(sprᡧ2.ᜋ(), sprᡧ.ᜋ(), this, base.CrossTable);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_016D;
							default:
								if (false)
								{
								}
								num4 = 2;
								continue;
							}
							break;
						}
						case 5:
							return pdfListWidgetItemCollection;
						case 6:
						{
							spr\u23E2 spr_u23E;
							sprᡧ sprᡧ3 = spr_u23E as sprᡧ;
							pdfListWidgetItem = new PdfListWidgetItem(sprᡧ3.ᜋ(), null, this, base.CrossTable);
							num4 = 0;
							continue;
						}
						case 7:
							if (true)
							{
							}
							goto IL_016D;
						}
						break;
						IL_0084:
						pdfListWidgetItemCollection.ᜁ(pdfListWidgetItem);
						num2++;
						num4 = 7;
						continue;
						IL_016D:
						num4 = 3;
					}
				}
				return pdfListWidgetItemCollection;
			}
			}
		}
	}
}
