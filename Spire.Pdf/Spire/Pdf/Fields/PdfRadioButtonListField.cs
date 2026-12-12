using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents radio button field in the PDF form.
	/// </summary>
	// Token: 0x020000A9 RID: 169
	public class PdfRadioButtonListField : PdfField
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="page">Page which the field to be placed on.</param>
		/// <param name="name">The name of the field.</param>
		// Token: 0x060005E8 RID: 1512 RVA: 0x00096E6C File Offset: 0x00095E6C
		public PdfRadioButtonListField(PdfPageBase page, string name)
		{
			int num = 11;
			this.ᜁ = -1;
			base..ctor(page, name);
			this.Flags |= FieldFlags.Radio;
			base.Dictionary.ᜁ(PdfNamedAction.b("쾈\udf8a", num), new spr\u2017(PdfNamedAction.b("쮈ﾊ\ue38c", num)));
		}

		/// <summary>
		/// Gets or sets the first selected item in the list. 
		/// </summary>
		/// <value>The index of the selected item.</value>
		// Token: 0x170001B5 RID: 437
		// (get) Token: 0x060005E9 RID: 1513 RVA: 0x00096ED0 File Offset: 0x00095ED0
		// (set) Token: 0x060005EA RID: 1514 RVA: 0x00096F14 File Offset: 0x00095F14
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
				return this.ᜁ;
			}
			set
			{
				int num = 13;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (value >= this.Items.Count)
						{
							num2 = 4;
							continue;
						}
						goto IL_0043;
					case 1:
						return;
					case 2:
						if (this.ᜁ == value)
						{
							return;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0043;
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					case 3:
					{
						this.ᜁ = value;
						PdfRadioButtonListItem pdfRadioButtonListItem = this.ᜀ[this.ᜁ];
						base.Dictionary.ᜀ(PdfNamedAction.b("\udd8a", num), pdfRadioButtonListItem.Value);
						base.Dictionary.ᜀ(PdfNamedAction.b("쾊\udb8c", num), pdfRadioButtonListItem.Value);
						num2 = 1;
						continue;
					}
					case 4:
						goto IL_00C7;
					case 6:
						num2 = 0;
						continue;
					}
					if (value >= 0)
					{
						num2 = 6;
						continue;
					}
					break;
					IL_0043:
					if (true)
					{
					}
					num2 = 2;
				}
				IL_008F:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ud88a\ue88c\ue38e\uf490\uf092\ue194\uf296ﶘ튚\uf39cﮞ쒠\udba2", num));
				IL_00C7:
				goto IL_008F;
			}
		}

		/// <summary>
		/// Gets or sets the value of the first selected item in the list.
		/// </summary>
		/// <value>The selected value of the list field.</value>
		// Token: 0x170001B6 RID: 438
		// (get) Token: 0x060005EB RID: 1515 RVA: 0x00097050 File Offset: 0x00096050
		// (set) Token: 0x060005EC RID: 1516 RVA: 0x000970A4 File Offset: 0x000960A4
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
				PdfRadioButtonListItem pdfRadioButtonListItem = this.ᜀ[this.ᜁ];
				return pdfRadioButtonListItem.Value;
			}
			set
			{
				int num = 16;
				int num2 = 2;
				for (;;)
				{
					PdfRadioButtonListItem pdfRadioButtonListItem;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0099;
						default:
							goto IL_004E;
						}
						break;
					case 3:
						pdfRadioButtonListItem.Value = value;
						num2 = 0;
						continue;
					case 4:
						if (pdfRadioButtonListItem.Value != value)
						{
							goto IL_0099;
						}
						return;
					}
					if (value == null)
					{
						num2 = 1;
						continue;
					}
					pdfRadioButtonListItem = this.ᜀ[this.ᜁ];
					num2 = 4;
					continue;
					IL_0099:
					if (true)
					{
					}
					num2 = 3;
				}
				IL_004E:
				if (false)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("\udd8d\uf58fﺑ\uf193\uf595\uec97ﾙ\uf89b좝솟캡톣쎥", num));
			}
		}

		/// <summary>
		/// Gets the first selected item in the list.
		/// </summary>
		/// <value>The selected item of the field.</value>
		// Token: 0x170001B7 RID: 439
		// (get) Token: 0x060005ED RID: 1517 RVA: 0x00097174 File Offset: 0x00096174
		public PdfRadioButtonListItem SelectedItem
		{
			get
			{
				PdfRadioButtonListItem pdfRadioButtonListItem;
				for (;;)
				{
					for (;;)
					{
						pdfRadioButtonListItem = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								return pdfRadioButtonListItem;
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
									if (this.ᜁ != -1)
									{
										num = 2;
										continue;
									}
									return pdfRadioButtonListItem;
								}
								break;
							case 2:
								if (true)
								{
								}
								pdfRadioButtonListItem = this.ᜀ[this.ᜁ];
								num = 0;
								continue;
							}
							break;
						}
					}
				}
				return pdfRadioButtonListItem;
			}
		}

		/// <summary>
		/// Gets the items of the radio button field.
		/// </summary>
		/// <value>The radio button field item collection.</value>
		// Token: 0x170001B8 RID: 440
		// (get) Token: 0x060005EE RID: 1518 RVA: 0x00097200 File Offset: 0x00096200
		public PdfRadioButtonItemCollection Items
		{
			get
			{
				int num = 17;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0053:
					if (this.ᜀ != null)
					{
						goto IL_009A;
					}
					num2 = 1;
					break;
				case 1:
					goto IL_0029;
				default:
					goto IL_0029;
				}
				for (;;)
				{
					IL_0041:
					switch (num2)
					{
					case 0:
						goto IL_0098;
					case 1:
						this.ᜀ = new PdfRadioButtonItemCollection(this);
						base.Dictionary.ᜀ(PdfNamedAction.b("쒎\uf890\uf792\ue694", num), this.ᜀ);
						num2 = 0;
						continue;
					case 2:
						goto IL_0037;
					}
					goto IL_0053;
				}
				IL_0037:
				if (true)
				{
				}
				goto IL_0053;
				IL_0098:
				goto IL_009A;
				IL_0029:
				if (false)
				{
				}
				num2 = 2;
				goto IL_0041;
				IL_009A:
				return this.ᜀ;
			}
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x000972B0 File Offset: 0x000962B0
		internal override void Draw()
		{
			int num;
			int count;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_005C:
				if (num >= count)
				{
					num2 = 0;
				}
				else
				{
					this.Items[num].Draw();
					num++;
					num2 = 1;
				}
				break;
			default:
				if (false)
				{
				}
				goto IL_0034;
			}
			for (;;)
			{
				IL_001E:
				switch (num2)
				{
				case 0:
					return;
				case 1:
					goto IL_0054;
				case 2:
					goto IL_0054;
				case 3:
					goto IL_005C;
				}
				goto IL_0034;
				IL_0054:
				num2 = 3;
			}
			return;
			IL_0034:
			if (true)
			{
			}
			num = 0;
			count = this.Items.Count;
			num2 = 2;
			goto IL_001E;
		}

		// Token: 0x040005D7 RID: 1495
		private bool \u2460\u00A5\u009F\u00A5;

		// Token: 0x040005D8 RID: 1496
		private new PdfRadioButtonItemCollection ᜀ;

		// Token: 0x040005D9 RID: 1497
		private long \u2609\u00A4\u008C\u0093;

		// Token: 0x040005DA RID: 1498
		private string[] \u25D8\u00AB\u0083\u009C;

		// Token: 0x040005DB RID: 1499
		private string \u2609\u008E\u00AB\u0080;

		// Token: 0x040005DC RID: 1500
		private string[] \u2460\u0098\u00A4\u00A0;

		// Token: 0x040005DD RID: 1501
		private int ᜁ;
	}
}
