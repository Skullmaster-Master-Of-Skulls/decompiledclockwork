using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents radio button field of an existing PDF document`s form.
	/// </summary>
	// Token: 0x02000071 RID: 113
	public class PdfRadioButtonWidgetItem : PdfStateWidgetItem
	{
		/// <summary>
		/// Gets or sets the value.
		/// </summary>
		/// <value>The value of the radio button item.</value>
		// Token: 0x170000E9 RID: 233
		// (get) Token: 0x0600032B RID: 811 RVA: 0x0007B7EC File Offset: 0x0007A7EC
		// (set) Token: 0x0600032C RID: 812 RVA: 0x0007B830 File Offset: 0x0007A830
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
				return this.ᜁ();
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
		/// Gets or sets a value indicating whether this  is selected.
		/// </summary>
		// Token: 0x170000EA RID: 234
		// (get) Token: 0x0600032D RID: 813 RVA: 0x0007B874 File Offset: 0x0007A874
		// (set) Token: 0x0600032E RID: 814 RVA: 0x0007B8D0 File Offset: 0x0007A8D0
		public bool Selected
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
				int num = this.Parent.WidgetWidgetItems.ᜀ(this);
				return num == this.Parent.SelectedIndex;
			}
			set
			{
				int num = 0;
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
						case 1:
							return;
						case 2:
						{
							int num2 = this.Parent.WidgetWidgetItems.ᜀ(this);
							this.Parent.SelectedIndex = num2;
							goto IL_006D;
						}
						}
						if (value)
						{
							num = 2;
							continue;
						}
						return;
					}
					IL_006D:
					if (true)
					{
					}
					num = 1;
				}
			}
		}

		// Token: 0x170000EB RID: 235
		// (get) Token: 0x0600032F RID: 815 RVA: 0x0007B95C File Offset: 0x0007A95C
		internal new PdfRadioButtonListFieldWidget Parent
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
				return base.Parent as PdfRadioButtonListFieldWidget;
			}
		}

		// Token: 0x06000330 RID: 816 RVA: 0x0007B9A4 File Offset: 0x0007A9A4
		internal PdfRadioButtonWidgetItem(PdfStyledFieldWidget A_0, int A_1, spr\u1C3E A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x06000331 RID: 817 RVA: 0x0007B9BC File Offset: 0x0007A9BC
		private string ᜁ()
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					text = string.Empty;
					spr\u2017 spr_u = null;
					int num2 = 4;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							spr_u = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("첌\udc8e", num))) as spr\u2017;
							num2 = 9;
							continue;
						case 1:
							text = spr_u.ᜅ();
							num2 = 14;
							continue;
						case 2:
							num2 = 11;
							continue;
						case 3:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쎌", num)))
							{
								num2 = 19;
								continue;
							}
							return text;
						}
						case 4:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("첌\udc8e", num)))
							{
								num2 = 0;
								continue;
							}
							goto IL_02E4;
						case 5:
							goto IL_0268;
						case 6:
							num2 = 7;
							continue;
						case 7:
							if (spr_u.ᜅ() != PdfNamedAction.b("슌\ue98e\uf790", num))
							{
								num2 = 18;
								continue;
							}
							goto IL_02E4;
						case 8:
						{
							int num3;
							int count;
							if (num3 >= count)
							{
								num2 = 20;
								continue;
							}
							List<object> list;
							spr_u = list[num3] as spr\u2017;
							num2 = 17;
							continue;
						}
						case 9:
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 6;
								continue;
							}
							goto IL_02E4;
						case 10:
						{
							List<object> list;
							try
							{
								num2 = 1;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0160;
									case 3:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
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
											spr\u2017 spr_u2 = (spr\u2017)enumerator.Current;
											list.Add(spr_u2);
											num2 = 2;
											continue;
										}
										}
										break;
									}
									case 4:
										num2 = 0;
										continue;
									}
									IL_0137:
									num2 = 3;
									continue;
									IL_00F7:
									goto IL_0137;
									goto IL_00F7;
								}
								IL_0160:
								goto IL_00B4;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
									num2 = 1;
									for (;;)
									{
										switch (num2)
										{
										case 0:
											disposable.Dispose();
											num2 = 2;
											continue;
										case 1:
											if (disposable != null)
											{
												num2 = 0;
												continue;
											}
											goto IL_01AD;
										case 2:
											goto IL_01AB;
										}
										break;
									}
								}
								IL_01AB:
								IL_01AD:;
							}
							goto IL_01AE;
							IL_00B4:
							int num3 = 0;
							int count = list.Count;
							num2 = 16;
							continue;
						}
						case 11:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("첌\udf8e", num)))
							{
								num2 = 12;
								continue;
							}
							return text;
						case 12:
						{
							spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("첌\udf8e", num))) as spr\u1C3E;
							num2 = 3;
							continue;
						}
						case 13:
							goto IL_02E4;
						case 14:
							goto IL_01D9;
						case 15:
							if (text == string.Empty)
							{
								num2 = 2;
								continue;
							}
							return text;
						case 16:
							goto IL_0268;
						case 17:
						{
							if (spr_u.ᜅ() != PdfNamedAction.b("슌\ue98e\uf790", num))
							{
								num2 = 1;
								continue;
							}
							int num3;
							num3++;
							num2 = 5;
							continue;
						}
						case 18:
							goto IL_01AE;
						case 19:
						{
							spr\u1C3E spr_u1C3E;
							spr\u1A7C spr_u1A7C = base.CrossTable.ᜃ(spr_u1C3E.ᜈ(PdfNamedAction.b("쎌", num)));
							spr\u1C3E spr_u1C3E2 = base.CrossTable.ᜄ(spr_u1A7C) as spr\u1C3E;
							List<object> list = new List<object>();
							IEnumerator enumerator = spr_u1C3E2.\u1715().GetEnumerator();
							num2 = 10;
							continue;
						}
						case 20:
							return text;
						}
						break;
						IL_01AE:
						text = spr_u.ᜅ();
						num2 = 13;
						continue;
						IL_0268:
						num2 = 8;
						continue;
						IL_02E4:
						num2 = 15;
					}
				}
				IL_01D9:
				if (true)
				{
				}
				return text;
			}
			}
		}

		// Token: 0x06000332 RID: 818 RVA: 0x0007BDF4 File Offset: 0x0007ADF4
		private void ᜀ(string A_0)
		{
			int num = 14;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0078;
						case 1:
							goto IL_00AB;
						case 2:
							if (A_0 == this.Parent.SelectedValue)
							{
								goto IL_009F;
							}
							goto IL_01F2;
						case 3:
						{
							spr\u1C3E spr_u1C3E;
							string text;
							spr\u1A7C spr_u1A7C = base.CrossTable.ᜃ(spr_u1C3E.ᜈ(text));
							spr_u1C3E.ᜇ(this.Value);
							spr_u1C3E.ᜁ(A_0, new spr\u1736(spr_u1A7C, base.CrossTable));
							num2 = 0;
							continue;
						}
						case 4:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("슋", num)))
							{
								num2 = 7;
								continue;
							}
							goto IL_0078;
						}
						case 5:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("춋\ude8d", num)))
							{
								num2 = 6;
								continue;
							}
							goto IL_0078;
						case 6:
						{
							spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("춋\ude8d", num))) as spr\u1C3E;
							num2 = 4;
							continue;
						}
						case 7:
						{
							spr\u1C3E spr_u1C3E;
							spr\u1A7C spr_u1A7C2 = base.CrossTable.ᜃ(spr_u1C3E.ᜈ(PdfNamedAction.b("슋", num)));
							spr_u1C3E = base.CrossTable.ᜄ(spr_u1A7C2) as spr\u1C3E;
							string text = this.ᜁ();
							num2 = 8;
							continue;
						}
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_009F;
							default:
							{
								if (false)
								{
								}
								spr\u1C3E spr_u1C3E;
								string text;
								if (spr_u1C3E.ᜆ(text))
								{
									num2 = 3;
									continue;
								}
								goto IL_0078;
							}
							}
							break;
						}
						break;
						IL_0078:
						if (true)
						{
						}
						num2 = 2;
						continue;
						IL_009F:
						num2 = 1;
					}
				}
				IL_00AB:
				base.Dictionary.ᜀ(PdfNamedAction.b("춋\udd8d", num), A_0);
				return;
				IL_01F2:
				base.Dictionary.ᜀ(PdfNamedAction.b("춋\udd8d", num), PdfNamedAction.b("쎋\ue88d\uf68f", num));
				return;
			}
		}
	}
}
