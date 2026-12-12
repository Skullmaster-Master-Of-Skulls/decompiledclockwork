using System;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents check box of an existing PDF document`s form. 
	/// </summary>
	// Token: 0x0200006C RID: 108
	public class PdfCheckBoxWidgetFieldWidget : PdfStateFieldWidget
	{
		/// <summary>
		/// Gets or sets a value indicating whether this  is checked.
		/// </summary>
		/// <value>True if the check box is checked, false otherwise. </value>
		// Token: 0x170000D3 RID: 211
		// (get) Token: 0x06000304 RID: 772 RVA: 0x0007A35C File Offset: 0x0007935C
		// (set) Token: 0x06000305 RID: 773 RVA: 0x0007A3F0 File Offset: 0x000793F0
		public bool Checked
		{
			get
			{
				bool flag;
				for (;;)
				{
					for (;;)
					{
						flag = false;
						if (true)
						{
						}
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_005D;
							case 1:
								flag = this.WidgetWidgetItems[base.DefaultIndex].Checked;
								num = 0;
								continue;
							case 2:
								if (this.WidgetWidgetItems.Count > 0)
								{
									num = 1;
									continue;
								}
								return flag;
							}
							break;
						}
					}
					IL_005D:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0073;
					}
				}
				IL_0073:
				if (false)
				{
				}
				return flag;
			}
			set
			{
				for (;;)
				{
					IL_0024:
					bool flag = (FieldFlags.ReadOnly & this.Flags) != FieldFlags.Default;
					for (;;)
					{
						IL_0033:
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (this.WidgetWidgetItems.Count > 0)
								{
									num = 6;
									continue;
								}
								if (true)
								{
								}
								base.SetCheckedStatus(value);
								num = 3;
								continue;
							case 1:
								goto IL_00B8;
							case 2:
								return;
							case 3:
								goto IL_00B8;
							case 4:
								if (!flag)
								{
									num = 5;
									continue;
								}
								return;
							case 5:
								num = 0;
								continue;
							case 6:
								this.WidgetWidgetItems[base.DefaultIndex].Checked = value;
								num = 1;
								continue;
							}
							goto IL_0024;
							IL_00B8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0033;
							default:
								if (false)
								{
								}
								this.Form.SetAppearanceDictionary = true;
								num = 2;
								break;
							}
						}
					}
				}
			}
		}

		/// <summary>
		/// Gets the collection check box items.
		/// </summary>
		// Token: 0x170000D4 RID: 212
		// (get) Token: 0x06000306 RID: 774 RVA: 0x0007A4EC File Offset: 0x000794EC
		public PdfCheckBoxWidgetWidgetItemCollection WidgetWidgetItems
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
				return base.WidgetItems as PdfCheckBoxWidgetWidgetItemCollection;
			}
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0007A534 File Offset: 0x00079534
		internal PdfCheckBoxWidgetFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
			: base(A_0, A_1, new PdfCheckBoxWidgetWidgetItemCollection())
		{
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0007A550 File Offset: 0x00079550
		internal override PdfStateWidgetItem GetItem(int index, spr\u1C3E itemDictionary)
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
			return new PdfCheckBoxWidgetWidgetItem(this, index, itemDictionary);
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0007A598 File Offset: 0x00079598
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
					int num = 10;
					for (;;)
					{
						PdfCheckFieldState pdfCheckFieldState;
						int num2;
						PdfCheckBoxWidgetWidgetItem pdfCheckBoxWidgetWidgetItem;
						switch (num)
						{
						case 0:
							goto IL_011C;
						case 1:
							return;
						case 2:
							if (!this.Checked)
							{
								num = 11;
								continue;
							}
							num = 4;
							continue;
						case 3:
							goto IL_00BE;
						case 4:
							goto IL_0144;
						case 5:
							goto IL_00FA;
						case 6:
							pdfCheckFieldState = PdfCheckFieldState.Unchecked;
							goto IL_0165;
						case 7:
							if (num2 >= spr_u.ᜈ())
							{
								num = 1;
								continue;
							}
							pdfCheckBoxWidgetWidgetItem = this.WidgetWidgetItems[num2];
							num = 5;
							continue;
						case 8:
							goto IL_00BE;
						case 9:
							num2 = 0;
							if (true)
							{
							}
							num = 8;
							continue;
						case 10:
							if (spr_u != null)
							{
								num = 9;
								continue;
							}
							num = 2;
							continue;
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00FA;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 12:
							pdfCheckFieldState = PdfCheckFieldState.Checked;
							goto IL_0165;
						case 13:
							num = 6;
							continue;
						}
						break;
						IL_00BE:
						num = 7;
						continue;
						IL_00FA:
						if (!pdfCheckBoxWidgetWidgetItem.Checked)
						{
							num = 13;
							continue;
						}
						num = 12;
						continue;
						IL_0165:
						PdfCheckFieldState pdfCheckFieldState2 = pdfCheckFieldState;
						base.ᜀ(pdfCheckBoxWidgetWidgetItem.Page.Canvas, pdfCheckFieldState2, pdfCheckBoxWidgetWidgetItem);
						num2++;
						num = 3;
					}
				}
				return;
				IL_011C:
				PdfCheckFieldState pdfCheckFieldState3 = PdfCheckFieldState.Unchecked;
				goto IL_018E;
				IL_0144:
				pdfCheckFieldState3 = PdfCheckFieldState.Checked;
				IL_018E:
				PdfCheckFieldState pdfCheckFieldState4 = pdfCheckFieldState3;
				base.ᜀ(this.Page.Canvas, pdfCheckFieldState4, null);
				return;
			}
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0007A74C File Offset: 0x0007974C
		internal override void BeginSave()
		{
			for (;;)
			{
				IL_0000:
				switch (0)
				{
				default:
					for (;;)
					{
						base.BeginSave();
						spr\u2077 spr_u = base.Kids;
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								int num2 = 0;
								num = 5;
								continue;
							}
							case 1:
								goto IL_0061;
							case 2:
							{
								int num2;
								if (num2 >= spr_u.ᜈ())
								{
									num = 3;
									continue;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0000;
								default:
								{
									if (false)
									{
									}
									spr\u1C3E spr_u1C3E = base.CrossTable.ᜄ(spr_u.ᜂ(num2)) as spr\u1C3E;
									base.ᜀ(spr_u1C3E, this.WidgetWidgetItems[num2]);
									num2++;
									num = 1;
									continue;
								}
								}
								break;
							}
							case 3:
								return;
							case 4:
								if (spr_u != null)
								{
									if (true)
									{
									}
									num = 0;
									continue;
								}
								goto IL_00F5;
							case 5:
								goto IL_0061;
							}
							break;
							IL_0061:
							num = 2;
						}
					}
					break;
				}
			}
			return;
			IL_00F5:
			spr\u1C3E spr_u1C3E2 = base.ᜁ(base.Dictionary, base.CrossTable);
			base.ᜀ(spr_u1C3E2, null);
		}

		// Token: 0x040004C0 RID: 1216
		private byte \u25D9\u0091\u0095\u009F;

		// Token: 0x040004C1 RID: 1217
		private new const string ᜀ = "4";
	}
}
