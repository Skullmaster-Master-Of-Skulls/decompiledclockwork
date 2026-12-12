using System;
using System.Collections.Generic;
using Spire.Pdf.Actions;
using Spire.Pdf.Security;
using Spire.Pdf.Widget;

namespace Spire.Pdf.Fields
{
	/// <summary>
	/// Represents interactive form of the Pdf document.
	/// </summary>
	// Token: 0x02000076 RID: 118
	public class PdfForm : sprℓ
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600036B RID: 875 RVA: 0x0008028C File Offset: 0x0007F28C
		public PdfForm()
		{
			int num = 19;
			this.ᜀ = new PdfFormFieldCollection();
			this.ᜄ = new spr\u1C3E();
			this.ᜅ = true;
			this.ᜇ = true;
			this.ᜈ = new List<string>();
			this.ᜉ = new List<string>();
			this.ᜌ = new Dictionary<spr\u1C3E, PdfPageBase>();
			base..ctor();
			this.ᜀ.Form = this;
			this.ᜄ.ᜀ(PdfNamedAction.b("힐朗\uf094ﮖﶘ\ue89a", num), this.ᜀ);
			this.ᜄ.ᜁ(new sprỨ(this.Dictionary_BeginSave));
			this.ᜍ = true;
		}

		// Token: 0x170000F9 RID: 249
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00080338 File Offset: 0x0007F338
		internal List<string> FieldNames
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
				return this.ᜈ;
			}
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x0600036D RID: 877 RVA: 0x0008037C File Offset: 0x0007F37C
		// (set) Token: 0x0600036E RID: 878 RVA: 0x000803C0 File Offset: 0x0007F3C0
		internal bool IsXFA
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
				return this.ᜊ;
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
				this.ᜊ = true;
			}
		}

		/// <summary>
		/// Gets the fields.
		/// </summary>
		/// <value>The Form fields.</value>
		// Token: 0x170000FB RID: 251
		// (get) Token: 0x0600036F RID: 879 RVA: 0x00080404 File Offset: 0x0007F404
		public PdfFormFieldCollection Fields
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
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is flatten.
		/// </summary>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00080448 File Offset: 0x0007F448
		// (set) Token: 0x06000371 RID: 881 RVA: 0x0008048C File Offset: 0x0007F48C
		public bool IsFlatten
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
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜆ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether the form is read only.
		/// </summary>
		/// <value><c>true</c> if the form is read only; otherwise, <c>false</c>.</value>
		// Token: 0x170000FD RID: 253
		// (get) Token: 0x06000372 RID: 882 RVA: 0x000804D0 File Offset: 0x0007F4D0
		// (set) Token: 0x06000373 RID: 883 RVA: 0x00080514 File Offset: 0x0007F514
		public virtual bool ReadOnly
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
				return this.ᜂ;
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
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [field auto naming].
		/// </summary>
		// Token: 0x170000FE RID: 254
		// (get) Token: 0x06000374 RID: 884 RVA: 0x00080558 File Offset: 0x0007F558
		// (set) Token: 0x06000375 RID: 885 RVA: 0x0008059C File Offset: 0x0007F59C
		public bool AutoNaming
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

		/// <summary>
		/// Gets or sets a value indicating whether the viewer must generate appearances for fields.
		/// </summary>
		/// <value><c>true</c> if viewer must generate appearance; otherwise, <c>false</c>.</value>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x06000376 RID: 886 RVA: 0x000805E0 File Offset: 0x0007F5E0
		// (set) Token: 0x06000377 RID: 887 RVA: 0x00080624 File Offset: 0x0007F624
		public virtual bool NeedAppearances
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
				return this.ᜅ;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 2:
						this.ᜅ = value;
						num = 0;
						continue;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						if (this.ᜅ == value)
						{
							return;
						}
						num = 2;
						break;
					}
				}
			}
		}

		// Token: 0x17000100 RID: 256
		// (get) Token: 0x06000378 RID: 888 RVA: 0x000806A0 File Offset: 0x0007F6A0
		// (set) Token: 0x06000379 RID: 889 RVA: 0x000806E4 File Offset: 0x0007F6E4
		internal virtual SignatureFlags SignatureFlags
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
				return this.ᜃ;
			}
			set
			{
				int num = 2;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						this.ᜃ = value;
						this.ᜄ.ᜀ(PdfNamedAction.b("퍿\ueb81\ue383삅\ue487\ueb89\ueb8bﶍ", num), (int)this.ᜃ);
						num2 = 2;
						continue;
					case 2:
						return;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (false)
						{
						}
						if (this.ᜃ == value)
						{
							return;
						}
						num2 = 1;
						break;
					}
				}
			}
		}

		// Token: 0x17000101 RID: 257
		// (get) Token: 0x0600037A RID: 890 RVA: 0x0008078C File Offset: 0x0007F78C
		// (set) Token: 0x0600037B RID: 891 RVA: 0x0008083C File Offset: 0x0007F83C
		internal virtual spr\u25C9 Resources
		{
			get
			{
				int num = 14;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009A;
					case 1:
						this.ᜁ = new spr\u25C9();
						this.ᜄ.ᜁ(PdfNamedAction.b("좋\udc8d", num), this.ᜁ);
						num2 = 0;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009C;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					if (this.ᜁ != null)
					{
						break;
					}
					num2 = 1;
				}
				IL_009A:
				IL_009C:
				return this.ᜁ;
			}
			set
			{
				int num = 13;
				if (true)
				{
				}
				if (value != null)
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
						this.ᜁ = value;
						return;
					}
				}
				throw new ArgumentNullException(PdfNamedAction.b("力\ue88cﲎﺐ\ue692\ue794\uf496ﲘ\ue89a", num));
			}
		}

		// Token: 0x17000102 RID: 258
		// (get) Token: 0x0600037C RID: 892 RVA: 0x000808A0 File Offset: 0x0007F8A0
		// (set) Token: 0x0600037D RID: 893 RVA: 0x000808E4 File Offset: 0x0007F8E4
		internal virtual spr\u1C3E Dictionary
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
				return this.ᜄ;
			}
			set
			{
				int num = 11;
				if (value != null)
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
						this.ᜄ = value;
						return;
					}
				}
				if (true)
				{
				}
				throw new ArgumentNullException(PdfNamedAction.b("춈\ue28a\uee8cﮎ\uf890ﲒﮔ\uf696\ueb98\ue29a", num));
			}
		}

		// Token: 0x17000103 RID: 259
		// (get) Token: 0x0600037E RID: 894 RVA: 0x00080948 File Offset: 0x0007F948
		// (set) Token: 0x0600037F RID: 895 RVA: 0x0008098C File Offset: 0x0007F98C
		internal bool DisableAutoFormat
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
				return this.ᜋ;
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
				this.ᜋ = value;
			}
		}

		// Token: 0x17000104 RID: 260
		// (get) Token: 0x06000380 RID: 896 RVA: 0x000809D0 File Offset: 0x0007F9D0
		// (set) Token: 0x06000381 RID: 897 RVA: 0x00080A14 File Offset: 0x0007FA14
		internal bool SetAppearanceDictionary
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
				return this.ᜍ;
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
				this.ᜍ = value;
			}
		}

		/// <summary>
		/// Gets the element.
		/// </summary>
		/// <value></value>
		// Token: 0x17000105 RID: 261
		// (get) Token: 0x06000382 RID: 898 RVA: 0x00080A58 File Offset: 0x0007FA58
		spr\u23E2 sprℓ.Element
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
				return this.ᜄ;
			}
		}

		// Token: 0x06000383 RID: 899 RVA: 0x00080A9C File Offset: 0x0007FA9C
		internal virtual void Dictionary_BeginSave(object sender, spr\u2353 ars)
		{
			int num = 16;
			for (;;)
			{
				this.NeedAppearances = false;
				this.ᜀ();
				int num2 = 1;
				for (;;)
				{
					switch (num2)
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
							this.ᜄ.ᜀ(PdfNamedAction.b("삍\uf58f\uf791\uf093힕\ue897\uea99鍊ﾝ튟쎡쪣얥춧\ud9a9", num), this.ᜅ);
							num2 = 2;
							continue;
						}
						break;
					case 1:
						if (this.ᜀ.Count > 0)
						{
							num2 = 3;
							continue;
						}
						return;
					case 2:
						return;
					case 3:
						if (true)
						{
						}
						num2 = 4;
						continue;
					case 4:
						if (this.SetAppearanceDictionary)
						{
							num2 = 0;
							continue;
						}
						return;
					}
					break;
				}
			}
		}

		// Token: 0x06000384 RID: 900 RVA: 0x00080B78 File Offset: 0x0007FB78
		private void ᜀ()
		{
			int num = 4;
			for (;;)
			{
				int num2 = 0;
				int num3 = 6;
				for (;;)
				{
					PdfField pdfField;
					switch (num3)
					{
					case 0:
						goto IL_0230;
					case 1:
						num3 = 31;
						continue;
					case 2:
						if (this.IsXFA)
						{
							num3 = 33;
							continue;
						}
						goto IL_0182;
					case 3:
						if (pdfField is PdfTextBoxFieldWidget)
						{
							num3 = 29;
							continue;
						}
						goto IL_0352;
					case 4:
						num3 = 3;
						continue;
					case 5:
					{
						spr\u1C3E spr_u1C3E;
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("삁쎃", num)))
						{
							if (true)
							{
							}
							num3 = 7;
							continue;
						}
						goto IL_0182;
					}
					case 6:
						goto IL_0230;
					case 7:
					{
						spr\u1C3E spr_u1C3E;
						spr_u1C3E.ᜇ(PdfNamedAction.b("삁쎃", num));
						num3 = 19;
						continue;
					}
					case 8:
						if (!pdfField.Flatten)
						{
							num3 = 32;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0373;
						default:
							if (false)
							{
							}
							num3 = 22;
							continue;
						}
						break;
					case 9:
						if ((pdfField as PdfTextBoxFieldWidget).WidgetItems.Count > 0)
						{
							num3 = 27;
							continue;
						}
						goto IL_0352;
					case 10:
						return;
					case 11:
						if (pdfField.DisableAutoFormat)
						{
							num3 = 1;
							continue;
						}
						goto IL_0102;
					case 12:
						if (!this.IsXFA)
						{
							num3 = 15;
							continue;
						}
						goto IL_0352;
					case 13:
						pdfField.Dictionary.ᜇ(PdfNamedAction.b("쎁얃", num));
						num3 = 25;
						continue;
					case 14:
						goto IL_01A8;
					case 15:
						(pdfField as PdfFieldWidget).BeginSave();
						num3 = 17;
						continue;
					case 16:
						if (pdfField.Dictionary.ᜆ(PdfNamedAction.b("쾁쾃", num)))
						{
							num3 = 24;
							continue;
						}
						goto IL_0182;
					case 17:
						goto IL_0352;
					case 18:
						goto IL_01A8;
					case 19:
						goto IL_0182;
					case 20:
						if (num2 >= this.ᜀ.Count)
						{
							num3 = 10;
							continue;
						}
						pdfField = this.ᜀ[num2];
						num3 = 11;
						continue;
					case 21:
						num3 = 9;
						continue;
					case 22:
						pdfField.Draw();
						this.ᜀ.Remove(pdfField);
						this.ᜀ(pdfField);
						this.ᜃ(pdfField);
						num2--;
						num3 = 18;
						continue;
					case 23:
						goto IL_01A8;
					case 24:
					{
						spr\u1C3E spr_u1C3E = pdfField.Dictionary.ᜈ(PdfNamedAction.b("쾁쾃", num)) as spr\u1C3E;
						num3 = 5;
						continue;
					}
					case 25:
						goto IL_0102;
					case 26:
						if (pdfField is PdfFieldWidget)
						{
							num3 = 28;
							continue;
						}
						pdfField.Save();
						num3 = 23;
						continue;
					case 27:
						goto IL_01B9;
					case 28:
						goto IL_0373;
					case 29:
						num3 = 30;
						continue;
					case 30:
						if (!pdfField.Dictionary.ᜆ(PdfNamedAction.b("쎁풃", num)))
						{
							num3 = 21;
							continue;
						}
						goto IL_01B9;
					case 31:
						if (pdfField.Dictionary.ᜆ(PdfNamedAction.b("쎁얃", num)))
						{
							num3 = 13;
							continue;
						}
						goto IL_0102;
					case 32:
						if (pdfField is PdfFieldWidget)
						{
							num3 = 4;
							continue;
						}
						goto IL_01A8;
					case 33:
						num3 = 16;
						continue;
					}
					break;
					IL_0102:
					num3 = 8;
					continue;
					IL_0182:
					num3 = 12;
					continue;
					IL_01A8:
					num2++;
					num3 = 0;
					continue;
					IL_01B9:
					num3 = 2;
					continue;
					IL_0230:
					num3 = 20;
					continue;
					IL_0352:
					num3 = 26;
					continue;
					IL_0373:
					(pdfField as PdfFieldWidget).BeginSave();
					num3 = 14;
				}
			}
		}

		// Token: 0x06000385 RID: 901 RVA: 0x00080FA4 File Offset: 0x0007FFA4
		internal void ᜀ(PdfField A_0)
		{
			int num = 17;
			switch (0)
			{
			default:
				for (;;)
				{
					spr\u1C3E spr_u1C3E = A_0.Dictionary;
					int num2 = 0;
					for (;;)
					{
						spr\u1736 spr_u;
						spr\u1C3E spr_u1C3E3;
						int num3;
						switch (num2)
						{
						case 0:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쒎\uf890\uf792\ue694", num)))
							{
								num2 = 7;
								continue;
							}
							spr_u = null;
							num2 = 2;
							continue;
						case 1:
						{
							spr\u1C3E spr_u1C3E2;
							if (spr_u1C3E2.ᜆ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num)))
							{
								num2 = 6;
								continue;
							}
							goto IL_030E;
						}
						case 2:
							if (true)
							{
							}
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("\udf8e", num)))
							{
								num2 = 10;
								continue;
							}
							spr_u = new spr\u1736(A_0.Page.Dictionary);
							num2 = 3;
							continue;
						case 3:
							goto IL_01F1;
						case 4:
						{
							spr\u2077 spr_u2 = spr_u1C3E3.ᜈ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num)) as spr\u2077;
							spr_u2.ᜂ(new spr\u1736(spr_u1C3E));
							spr_u2.ᜇ();
							spr_u1C3E3.ᜁ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num), spr_u2);
							num2 = 14;
							continue;
						}
						case 5:
							goto IL_0141;
						case 6:
						{
							spr\u1C3E spr_u1C3E2;
							spr\u2077 spr_u3 = spr_u1C3E2.ᜈ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num)) as spr\u2077;
							spr\u1736 spr_u4;
							spr_u3.ᜂ(spr_u4);
							spr_u3.ᜇ();
							spr_u1C3E2.ᜁ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num), spr_u3);
							num2 = 13;
							continue;
						}
						case 7:
						{
							spr\u2077 spr_u5 = spr_u1C3E.ᜈ(PdfNamedAction.b("쒎\uf890\uf792\ue694", num)) as spr\u2077;
							num3 = 0;
							int num4 = spr_u5.ᜈ();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01F1;
							default:
								if (false)
								{
								}
								num2 = 8;
								continue;
							}
							break;
						}
						case 8:
							goto IL_024E;
						case 9:
							goto IL_024E;
						case 10:
							spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("\udf8e", num)) as spr\u1736;
							num2 = 5;
							continue;
						case 11:
							return;
						case 12:
							if (spr_u1C3E3.ᜆ(PdfNamedAction.b("캎ﾐﶒ杖\ue396\uea98", num)))
							{
								num2 = 4;
								continue;
							}
							return;
						case 13:
							goto IL_030E;
						case 14:
							goto IL_0249;
						case 15:
						{
							int num4;
							if (num3 >= num4)
							{
								num2 = 11;
								continue;
							}
							spr\u2077 spr_u5;
							spr\u1736 spr_u4 = spr_u5.ᜂ(num3) as spr\u1736;
							spr\u1C3E spr_u1C3E4 = spr_u4.ᜅ() as spr\u1C3E;
							spr\u1736 spr_u6 = spr_u1C3E4.ᜈ(PdfNamedAction.b("\udf8e", num)) as spr\u1736;
							spr\u1C3E spr_u1C3E2 = spr_u6.ᜅ() as spr\u1C3E;
							num2 = 1;
							continue;
						}
						}
						break;
						IL_0141:
						spr_u1C3E3 = spr_u.ᜅ() as spr\u1C3E;
						num2 = 12;
						continue;
						IL_01F1:
						goto IL_0141;
						IL_024E:
						num2 = 15;
						continue;
						IL_030E:
						num3++;
						num2 = 9;
					}
				}
				IL_0249:
				return;
			}
		}

		// Token: 0x06000386 RID: 902 RVA: 0x000812D4 File Offset: 0x000802D4
		internal void ᜃ(PdfField A_0)
		{
			int num = 17;
			for (;;)
			{
				spr\u1C3E spr_u1C3E = A_0.Dictionary;
				if (true)
				{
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
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							spr\u2077 spr_u = spr_u1C3E.ᜈ(PdfNamedAction.b("쒎\uf890\uf792\ue694", num)) as spr\u2077;
							spr_u.ᜆ();
							spr_u1C3E.ᜁ(PdfNamedAction.b("쒎\uf890\uf792\ue694", num), spr_u);
							num2 = 2;
							continue;
						}
						case 1:
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쒎\uf890\uf792\ue694", num)))
							{
								num2 = 0;
								continue;
							}
							return;
						case 2:
							return;
						}
						break;
					}
					break;
				}
				}
			}
		}

		// Token: 0x06000387 RID: 903 RVA: 0x000813A0 File Offset: 0x000803A0
		internal virtual string GetCorrectName(string name)
		{
			int num = 11;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IL_0034:
					int num2;
					int num3;
					int num4;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00F5:
						if (true)
						{
						}
						num2 = this.ᜈ.IndexOf(name);
						num3 = this.ᜈ.LastIndexOf(name);
						num4 = 3;
						break;
					default:
						if (false)
						{
						}
						text = name;
						this.ᜉ.Add(text);
						num4 = 0;
						break;
					}
					for (;;)
					{
						switch (num4)
						{
						case 0:
							if (this.ᜈ.Contains(name))
							{
								num4 = 2;
								continue;
							}
							return text;
						case 1:
						{
							string[] array = Guid.NewGuid().ToString().Split(new char[] { '-' });
							text = name + PdfNamedAction.b("횈", num) + array[4];
							this.ᜈ.RemoveAt(num3);
							this.ᜈ.Add(text);
							num4 = 4;
							continue;
						}
						case 2:
							goto IL_008B;
						case 3:
							if (num2 != num3)
							{
								num4 = 1;
								continue;
							}
							return text;
						case 4:
							return text;
						}
						goto IL_0034;
					}
					IL_008B:
					goto IL_00F5;
				}
				return text;
			}
			}
		}

		// Token: 0x06000388 RID: 904 RVA: 0x000814E8 File Offset: 0x000804E8
		internal void ᜄ(bool A_0)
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
			this.NeedAppearances = A_0;
			this.SetAppearanceDictionary = true;
		}

		// Token: 0x040004D9 RID: 1241
		private PdfFormFieldCollection ᜀ;

		// Token: 0x040004DA RID: 1242
		private spr\u25C9 ᜁ;

		// Token: 0x040004DB RID: 1243
		private bool ᜂ;

		// Token: 0x040004DC RID: 1244
		private SignatureFlags ᜃ;

		// Token: 0x040004DD RID: 1245
		private spr\u1C3E ᜄ;

		// Token: 0x040004DE RID: 1246
		private bool ᜅ;

		// Token: 0x040004DF RID: 1247
		private bool ᜆ;

		// Token: 0x040004E0 RID: 1248
		private bool ᜇ;

		// Token: 0x040004E1 RID: 1249
		private byte \u2609\u009F\u0083\u0092;

		// Token: 0x040004E2 RID: 1250
		private List<string> ᜈ;

		// Token: 0x040004E3 RID: 1251
		private List<string> ᜉ;

		// Token: 0x040004E4 RID: 1252
		private bool ᜊ;

		// Token: 0x040004E5 RID: 1253
		private bool ᜋ;

		// Token: 0x040004E6 RID: 1254
		internal Dictionary<spr\u1C3E, PdfPageBase> ᜌ;

		// Token: 0x040004E7 RID: 1255
		private bool ᜍ;
	}
}
