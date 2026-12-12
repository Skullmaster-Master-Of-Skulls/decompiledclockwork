using System;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents the loaded state item.
	/// </summary>
	// Token: 0x02000070 RID: 112
	public class PdfStateWidgetItem : PdfFieldWidgetItem
	{
		/// <summary>
		/// Gets or sets a value indicating whether this  is checked.
		/// </summary>           
		// Token: 0x170000E8 RID: 232
		// (get) Token: 0x06000327 RID: 807 RVA: 0x0007B33C File Offset: 0x0007A33C
		// (set) Token: 0x06000328 RID: 808 RVA: 0x0007B48C File Offset: 0x0007A48C
		public bool Checked
		{
			get
			{
				int num = 12;
				bool flag;
				for (;;)
				{
					flag = false;
					spr\u2017 spr_u = spr\u202B.ᜂ(base.Dictionary.ᜈ(PdfNamedAction.b("쮉\udf8b", num))) as spr\u2017;
					int num2 = 2;
					for (;;)
					{
						spr\u2017 spr_u2;
						switch (num2)
						{
						case 0:
							spr_u2 = PdfFieldWidget.ᜀ(base.Parent.Dictionary, base.Parent.CrossTable, PdfNamedAction.b("\udc89", num), false) as spr\u2017;
							num2 = 5;
							continue;
						case 1:
							return flag;
						case 2:
							if (spr\u2017.ᜁ(spr_u, null))
							{
								if (true)
								{
								}
								num2 = 0;
								continue;
							}
							flag = spr_u.ᜅ() != PdfNamedAction.b("얉\uea8b\ue88d", num);
							num2 = 1;
							continue;
						case 3:
							return flag;
						case 4:
							flag = spr_u2.ᜅ() == PdfStateFieldWidget.ᜀ(base.Dictionary, base.CrossTable);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0127;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 5:
							goto IL_0127;
						}
						break;
						IL_0127:
						if (!spr\u2017.ᜀ(spr_u2, null))
						{
							return flag;
						}
						num2 = 4;
					}
				}
				return flag;
			}
			set
			{
				for (;;)
				{
					bool flag = (FieldFlags.ReadOnly & base.FieldWidget.Flags) != FieldFlags.Default;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (!flag)
							{
								if (true)
								{
								}
								num = 3;
								continue;
							}
							return;
						case 1:
							return;
						case 2:
							if (value == this.Checked)
							{
								return;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num = 4;
								continue;
							}
							break;
						case 3:
							num = 2;
							continue;
						case 4:
							this.ᜀ(value);
							base.FieldWidget.Form.SetAppearanceDictionary = true;
							num = 1;
							continue;
						}
						break;
					}
				}
			}
		}

		// Token: 0x06000329 RID: 809 RVA: 0x0007B54C File Offset: 0x0007A54C
		internal PdfStateWidgetItem(PdfStyledFieldWidget A_0, int A_1, spr\u1C3E A_2)
			: base(A_0, A_1, A_2)
		{
		}

		// Token: 0x0600032A RID: 810 RVA: 0x0007B564 File Offset: 0x0007A564
		private void ᜀ(bool A_0)
		{
			int num = 0;
			for (;;)
			{
				string text = PdfStateFieldWidget.ᜀ(base.Dictionary, base.CrossTable);
				(base.Parent as PdfStateFieldWidget).ᜀ(this, text, A_0);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_01E5;
					case 1:
						if (A_0)
						{
							num2 = 11;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_024D;
						default:
						{
							if (false)
							{
							}
							spr\u2017 spr_u = spr\u202B.ᜂ(base.Parent.Dictionary.ᜈ(PdfNamedAction.b("⡽", num))) as spr\u2017;
							num2 = 8;
							continue;
						}
						}
						break;
					case 2:
						num2 = 7;
						continue;
					case 3:
						goto IL_024F;
					case 4:
						base.Parent.Dictionary.ᜇ(PdfNamedAction.b("⡽", num));
						num2 = 6;
						continue;
					case 5:
						if (text != null)
						{
							num2 = 13;
							continue;
						}
						goto IL_024F;
					case 6:
						if (true)
						{
						}
						goto IL_0148;
					case 7:
					{
						spr\u2017 spr_u;
						if (text == spr_u.ᜅ())
						{
							num2 = 4;
							continue;
						}
						goto IL_0148;
					}
					case 8:
					{
						spr\u2017 spr_u;
						if (spr\u2017.ᜀ(spr_u, null))
						{
							num2 = 2;
							continue;
						}
						goto IL_0148;
					}
					case 9:
						goto IL_024D;
					case 10:
						if (text == string.Empty)
						{
							num2 = 3;
							continue;
						}
						goto IL_01E5;
					case 11:
						num2 = 5;
						continue;
					case 12:
						goto IL_017F;
					case 13:
						num2 = 10;
						continue;
					}
					break;
					IL_0148:
					base.Dictionary.ᜁ(PdfNamedAction.b("㽽퍿", num), new spr\u2017(PdfNamedAction.b("ㅽ\ue67f\ue481", num)));
					num2 = 12;
					continue;
					IL_01E5:
					base.Parent.Dictionary.ᜀ(PdfNamedAction.b("⡽", num), text);
					base.Dictionary.ᜁ(PdfNamedAction.b("㽽퍿", num), new spr\u2017(text));
					base.Dictionary.ᜁ(PdfNamedAction.b("⡽", num), new spr\u2017(text));
					num2 = 9;
					continue;
					IL_024F:
					text = PdfNamedAction.b("❽\ue57f\uf181", num);
					num2 = 0;
				}
			}
			IL_017F:
			IL_024D:
			base.Parent.Changed = true;
		}
	}
}
