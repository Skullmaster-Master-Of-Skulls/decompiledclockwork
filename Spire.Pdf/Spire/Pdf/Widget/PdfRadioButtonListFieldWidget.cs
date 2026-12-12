using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents radio button field of an existing PDF document`s form.
	/// </summary>
	// Token: 0x0200007C RID: 124
	public class PdfRadioButtonListFieldWidget : PdfStateFieldWidget
	{
		/// <summary>
		/// Gets the collection of radio button items.
		/// </summary>
		/// <value>A  that represents the items within the list.</value>
		// Token: 0x17000126 RID: 294
		// (get) Token: 0x060003CB RID: 971 RVA: 0x00081860 File Offset: 0x00080860
		public PdfRadioButtonWidgetWidgetItemCollection WidgetWidgetItems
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
				return base.WidgetItems as PdfRadioButtonWidgetWidgetItemCollection;
			}
		}

		/// <summary>
		/// Gets or sets the index of the selected item in the list.
		/// </summary>
		/// <value>The lowest ordinal index of the selected items in the list. The default is -1, which indicates that nothing is selected. </value>
		// Token: 0x17000127 RID: 295
		// (get) Token: 0x060003CC RID: 972 RVA: 0x000818A8 File Offset: 0x000808A8
		// (set) Token: 0x060003CD RID: 973 RVA: 0x000818EC File Offset: 0x000808EC
		public int SelectedIndex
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
				return this.ᜀ();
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
				this.ᜀ(value);
			}
		}

		/// <summary>
		/// Gets or sets the value of the first selected item in the list. 
		/// </summary>
		/// <value>A string value specifying the value of the first selected item, null (Nothing in VB.NET) if there is no selected item.</value>
		// Token: 0x17000128 RID: 296
		// (get) Token: 0x060003CE RID: 974 RVA: 0x00081930 File Offset: 0x00080930
		// (set) Token: 0x060003CF RID: 975 RVA: 0x000819CC File Offset: 0x000809CC
		public string SelectedValue
		{
			get
			{
				int selectedIndex;
				for (;;)
				{
					IL_0018:
					selectedIndex = this.SelectedIndex;
					for (;;)
					{
						IL_001F:
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0063;
							case 1:
								if (true)
								{
								}
								num = 2;
								continue;
							case 2:
								goto IL_0089;
							case 3:
								if (selectedIndex > -1)
								{
									num = 0;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_001F;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							}
							goto IL_0018;
						}
					}
				}
				IL_0063:
				return this.WidgetWidgetItems[selectedIndex].Value;
				IL_0089:
				return null;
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
		/// Gets the selected item.
		/// </summary>
		/// <value>Return the item as PdfLoadedRadioButtonItem class</value>
		// Token: 0x17000129 RID: 297
		// (get) Token: 0x060003D0 RID: 976 RVA: 0x00081A10 File Offset: 0x00080A10
		public PdfRadioButtonWidgetItem SelectedItem
		{
			get
			{
				PdfRadioButtonWidgetItem pdfRadioButtonWidgetItem;
				for (;;)
				{
					IL_0014:
					int selectedIndex = this.SelectedIndex;
					pdfRadioButtonWidgetItem = null;
					for (;;)
					{
						IL_001D:
						if (true)
						{
						}
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								pdfRadioButtonWidgetItem = this.WidgetWidgetItems[selectedIndex];
								num = 2;
								continue;
							case 1:
								if (selectedIndex <= -1)
								{
									return pdfRadioButtonWidgetItem;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_001D;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							case 2:
								return pdfRadioButtonWidgetItem;
							}
							goto IL_0014;
						}
					}
				}
				return pdfRadioButtonWidgetItem;
			}
		}

		/// <summary>
		/// Gets or sets the value of specified item.
		/// </summary>
		/// <value>A string value representing the value of the item.</value>
		// Token: 0x1700012A RID: 298
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00081A98 File Offset: 0x00080A98
		// (set) Token: 0x060003D2 RID: 978 RVA: 0x00081AEC File Offset: 0x00080AEC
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
				return this.WidgetWidgetItems[base.DefaultIndex].Value;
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
				this.WidgetWidgetItems[base.DefaultIndex].Value = value;
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00081B40 File Offset: 0x00080B40
		internal PdfRadioButtonListFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1, new PdfRadioButtonWidgetWidgetItemCollection())
		{
		}

		// Token: 0x060003D4 RID: 980 RVA: 0x00081B5C File Offset: 0x00080B5C
		internal override PdfStateWidgetItem GetItem(int index, spr\u1C3E itemDictionary)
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
			return new PdfRadioButtonWidgetItem(this, index, itemDictionary);
		}

		// Token: 0x060003D5 RID: 981 RVA: 0x00081BA4 File Offset: 0x00080BA4
		private new int ᜀ()
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				int num2;
				for (;;)
				{
					num2 = -1;
					PdfRadioButtonWidgetWidgetItemCollection widgetWidgetItems = this.WidgetWidgetItems;
					int num3 = 0;
					int count = widgetWidgetItems.Count;
					int num4 = 7;
					for (;;)
					{
						switch (num4)
						{
						case 0:
						{
							spr\u2017 spr_u;
							spr\u2017 spr_u2;
							if (!(spr_u.ᜅ() == spr_u2.ᜅ()))
							{
								goto IL_006C;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0165;
							default:
								if (false)
								{
								}
								num4 = 8;
								continue;
							}
							break;
						}
						case 1:
							num4 = 10;
							continue;
						case 2:
							goto IL_0165;
						case 3:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쮉\udf8b", num)))
							{
								num4 = 1;
								continue;
							}
							goto IL_006C;
						}
						case 4:
						{
							spr\u1C3E spr_u1C3E;
							spr\u2017 spr_u = base.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쮉\udf8b", num))) as spr\u2017;
							num4 = 0;
							continue;
						}
						case 5:
							return num2;
						case 6:
							return num2;
						case 7:
							goto IL_0165;
						case 8:
							num2 = num3;
							num4 = 6;
							continue;
						case 9:
						{
							if (num3 >= count)
							{
								num4 = 5;
								continue;
							}
							PdfRadioButtonWidgetItem pdfRadioButtonWidgetItem = widgetWidgetItems[num3];
							spr\u1C3E spr_u1C3E = pdfRadioButtonWidgetItem.Dictionary;
							spr\u2017 spr_u2 = PdfFieldWidget.ᜀ(spr_u1C3E, base.CrossTable, PdfNamedAction.b("\udc89", num)) as spr\u2017;
							num4 = 3;
							continue;
						}
						case 10:
						{
							if (true)
							{
							}
							spr\u2017 spr_u2;
							if (spr\u2017.ᜀ(spr_u2, null))
							{
								num4 = 4;
								continue;
							}
							goto IL_006C;
						}
						}
						break;
						IL_006C:
						num3++;
						num4 = 2;
						continue;
						IL_0165:
						num4 = 9;
					}
				}
				return num2;
			}
			}
		}

		// Token: 0x060003D6 RID: 982 RVA: 0x00081D7C File Offset: 0x00080D7C
		private new void ᜀ(int A_0)
		{
			int num = 6;
			for (;;)
			{
				IL_0025:
				int selectedIndex = this.SelectedIndex;
				for (;;)
				{
					IL_002C:
					int num2 = 0;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							if (selectedIndex == A_0)
							{
								return;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_002C;
							default:
								if (false)
								{
								}
								num2 = 2;
								continue;
							}
							break;
						case 1:
							return;
						case 2:
						{
							PdfRadioButtonWidgetWidgetItemCollection widgetWidgetItems = this.WidgetWidgetItems;
							PdfRadioButtonWidgetItem pdfRadioButtonWidgetItem = widgetWidgetItems[A_0];
							base.ᜀ(pdfRadioButtonWidgetItem, PdfStateFieldWidget.ᜀ(pdfRadioButtonWidgetItem.Dictionary, base.CrossTable), true);
							pdfRadioButtonWidgetItem.Checked = true;
							base.Dictionary.ᜀ(PdfNamedAction.b("튃", num), pdfRadioButtonWidgetItem.Value);
							base.Dictionary.ᜀ(PdfNamedAction.b("삃킅", num), pdfRadioButtonWidgetItem.Value);
							num2 = 1;
							continue;
						}
						}
						goto IL_0025;
					}
				}
			}
		}

		// Token: 0x060003D7 RID: 983 RVA: 0x00081E70 File Offset: 0x00080E70
		private new void ᜀ(string A_0)
		{
			int num = 9;
			if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("풆\uec88\ue78a\ue88c\uec8e\ue590\uf692\uf194솖\uf898\uf79a\ue89c爵", num));
			}
			base.ᜀ(null, A_0, true);
			base.Dictionary.ᜀ(PdfNamedAction.b("톆", num), A_0);
			base.Dictionary.ᜀ(PdfNamedAction.b("쎆\udf88", num), A_0);
		}

		// Token: 0x060003D8 RID: 984 RVA: 0x00081F0C File Offset: 0x00080F0C
		internal override void Draw()
		{
			switch (0)
			{
			default:
			{
				for (;;)
				{
					base.Draw();
					spr\u2077 spr_u = base.Kids;
					int num = 1;
					for (;;)
					{
						PdfCheckFieldState pdfCheckFieldState;
						PdfRadioButtonWidgetItem pdfRadioButtonWidgetItem;
						int num2;
						switch (num)
						{
						case 0:
							pdfCheckFieldState = PdfCheckFieldState.Checked;
							goto IL_016E;
						case 1:
							if (spr_u != null)
							{
								num = 7;
								continue;
							}
							num = 13;
							continue;
						case 2:
							pdfCheckFieldState = PdfCheckFieldState.Unchecked;
							goto IL_016E;
						case 3:
							num = 2;
							continue;
						case 4:
							if (!pdfRadioButtonWidgetItem.Selected)
							{
								num = 3;
								continue;
							}
							num = 0;
							continue;
						case 5:
							goto IL_00A6;
						case 6:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0123;
							default:
								if (false)
								{
								}
								num = 11;
								continue;
							}
							break;
						case 7:
							goto IL_0123;
						case 8:
							if (num2 >= spr_u.ᜈ())
							{
								num = 9;
								continue;
							}
							pdfRadioButtonWidgetItem = this.WidgetWidgetItems[num2];
							num = 4;
							continue;
						case 9:
							return;
						case 10:
							goto IL_00A6;
						case 11:
							goto IL_0120;
						case 12:
							goto IL_014D;
						case 13:
							if (this.SelectedIndex != base.DefaultIndex)
							{
								if (true)
								{
								}
								num = 6;
								continue;
							}
							num = 12;
							continue;
						}
						break;
						IL_00A6:
						num = 8;
						continue;
						IL_0123:
						num2 = 0;
						num = 5;
						continue;
						IL_016E:
						PdfCheckFieldState pdfCheckFieldState2 = pdfCheckFieldState;
						base.ᜀ(pdfRadioButtonWidgetItem.Page.Canvas, pdfCheckFieldState2, pdfRadioButtonWidgetItem);
						num2++;
						num = 10;
					}
				}
				return;
				IL_0120:
				PdfCheckFieldState pdfCheckFieldState3 = PdfCheckFieldState.Unchecked;
				goto IL_0197;
				IL_014D:
				pdfCheckFieldState3 = PdfCheckFieldState.Checked;
				IL_0197:
				PdfCheckFieldState pdfCheckFieldState4 = pdfCheckFieldState3;
				base.ᜀ(this.Page.Canvas, pdfCheckFieldState4, null);
				return;
			}
			}
		}

		// Token: 0x040004F1 RID: 1265
		private float \u2593\u0092\u008B\u0086;

		// Token: 0x040004F2 RID: 1266
		private bool \u2593\u009B\u009D\u008E;

		// Token: 0x040004F3 RID: 1267
		private byte \u25D9\u00A0\u0080\u0093;

		// Token: 0x040004F4 RID: 1268
		private new const string ᜀ = "l";
	}
}
