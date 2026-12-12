using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents field collection of loaded form.
	/// </summary>
	// Token: 0x02000081 RID: 129
	public class PdfFormFieldWidgetCollection : PdfFieldCollection
	{
		/// <summary>
		/// Gets the  at the specified index.
		/// </summary>
		// Token: 0x1700012E RID: 302
		public override PdfField this[int index]
		{
			get
			{
				int num = 9;
				for (;;)
				{
					int count = base.List.Count;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							if (index >= count)
							{
								num2 = 2;
								continue;
							}
							goto IL_00A1;
						case 2:
							goto IL_009F;
						case 3:
							if (true)
							{
							}
							if (count < 0)
							{
								goto IL_0067;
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
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_0067:
				throw new IndexOutOfRangeException(PdfNamedAction.b("\uee86\ue788\uef8a\ue88c\uf78e", num));
				IL_009F:
				goto IL_0067;
				IL_00A1:
				return base.List[index] as PdfField;
			}
		}

		/// <summary>
		/// Returns field with specified name.
		/// </summary>
		/// <param name="name">The specified field name.</param>
		// Token: 0x1700012F RID: 303
		public new PdfField this[string name]
		{
			get
			{
				int num = 16;
				int num2 = 2;
				int num3;
				for (;;)
				{
					IL_0013:
					switch (num2)
					{
					case 0:
						goto IL_0049;
					case 1:
						goto IL_00EF;
					case 3:
						goto IL_008B;
					case 4:
						while (!(name == string.Empty))
						{
							if (true)
							{
							}
							num3 = this.ᜁ(name);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num2 = 5;
								goto IL_0013;
							}
						}
						num2 = 1;
						continue;
					case 5:
						if (num3 == -1)
						{
							num2 = 3;
							continue;
						}
						goto IL_00F1;
					}
					if (name == null)
					{
						num2 = 0;
					}
					else
					{
						num2 = 4;
					}
				}
				IL_0049:
				throw new ArgumentNullException(PdfNamedAction.b("\ue08d\uf18fﾑ\uf193", num));
				IL_008B:
				throw new ArgumentException(PdfNamedAction.b("잍ﺏ\uf191ﮓ\ue495\uea97ﾙﾛ\uea9d肟쒡춣쎥쒧캩貫삭톯\udfb1톳", num));
				IL_00EF:
				throw new ArgumentException(PdfNamedAction.b("좍憐\uf791\uf893\uf295뢗\uf499ﶛ\uf39d얟芡잣장욧誩슫솭쒯銱횳펵颷\udfb9톻캽뒿믁", num));
				IL_00F1:
				return this[num3];
			}
		}

		/// <summary>
		/// Gets or sets the form.
		/// </summary>      
		// Token: 0x17000130 RID: 304
		// (get) Token: 0x060003F1 RID: 1009 RVA: 0x0008351C File Offset: 0x0008251C
		// (set) Token: 0x060003F2 RID: 1010 RVA: 0x00083560 File Offset: 0x00082560
		public PdfFormWidget FormWidget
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

		// Token: 0x060003F3 RID: 1011 RVA: 0x000835A4 File Offset: 0x000825A4
		internal PdfFormFieldWidgetCollection(PdfFormWidget A_0)
		{
			int num = 14;
			this.ᜅ = new List<string>();
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentException(PdfNamedAction.b("\uea8b\ue18d\ue28fﾑ", num));
			}
			this.ᜀ = A_0;
			int i = 0;
			int count = this.ᜀ.TerminalFields.Count;
			while (i < count)
			{
				PdfField pdfField = this.ᜀ(i);
				this.DoAdd(pdfField);
				i++;
			}
		}

		// Token: 0x060003F4 RID: 1012 RVA: 0x0008361C File Offset: 0x0008261C
		public PdfFormFieldWidgetCollection()
		{
			this.ᜅ = new List<string>();
			base..ctor();
		}

		// Token: 0x060003F5 RID: 1013 RVA: 0x0008363C File Offset: 0x0008263C
		private new PdfField ᜀ(int A_0)
		{
			int num = 5;
			switch (0)
			{
			default:
			{
				PdfField pdfField;
				for (;;)
				{
					spr\u1C3E spr_u1C3E = this.ᜀ.TerminalFields[A_0];
					spr\u202B spr_u202B = this.ᜀ.CrossTable;
					pdfField = null;
					spr\u2017 spr_u = PdfFieldWidget.ᜀ(spr_u1C3E, spr_u202B, PdfNamedAction.b("얂톄", num), true) as spr\u2017;
					PdfFieldWidgetTypes pdfFieldWidgetTypes = this.ᜀ(spr_u, spr_u1C3E, spr_u202B);
					PdfFieldWidgetTypes pdfFieldWidgetTypes2 = pdfFieldWidgetTypes;
					int num2 = 1;
					for (;;)
					{
						PdfFieldWidget pdfFieldWidget;
						switch (num2)
						{
						case 0:
							if (pdfFieldWidget != null)
							{
								num2 = 10;
								continue;
							}
							return pdfField;
						case 1:
							switch (pdfFieldWidgetTypes2)
							{
							case PdfFieldWidgetTypes.PushButton:
								pdfField = this.ᜀ(spr_u1C3E, spr_u202B);
								num2 = 3;
								continue;
							case PdfFieldWidgetTypes.CheckBox:
								pdfField = this.ᜁ(spr_u1C3E, spr_u202B);
								num2 = 11;
								continue;
							case PdfFieldWidgetTypes.RadioButton:
								pdfField = this.ᜂ(spr_u1C3E, spr_u202B);
								num2 = 2;
								continue;
							case PdfFieldWidgetTypes.TextField:
								pdfField = this.ᜃ(spr_u1C3E, spr_u202B);
								num2 = 7;
								continue;
							case PdfFieldWidgetTypes.ListBox:
								pdfField = this.ᜅ(spr_u1C3E, spr_u202B);
								num2 = 5;
								continue;
							case PdfFieldWidgetTypes.ComboBox:
								pdfField = this.ᜄ(spr_u1C3E, spr_u202B);
								goto IL_00FF;
							case PdfFieldWidgetTypes.SignatureField:
								pdfField = this.ᜆ(spr_u1C3E, spr_u202B);
								num2 = 6;
								continue;
							default:
								num2 = 9;
								continue;
							}
							break;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00FF;
							default:
								if (false)
								{
								}
								goto IL_0124;
							}
							break;
						case 3:
							goto IL_0124;
						case 4:
							goto IL_0124;
						case 5:
							goto IL_0124;
						case 6:
							goto IL_0124;
						case 7:
							goto IL_0124;
						case 8:
							goto IL_01A8;
						case 9:
							num2 = 12;
							continue;
						case 10:
							pdfFieldWidget.BeforeNameChanges += this.ᜂ;
							num2 = 8;
							continue;
						case 11:
							goto IL_0124;
						case 12:
							goto IL_0124;
						}
						break;
						IL_00FF:
						num2 = 4;
						continue;
						IL_0124:
						pdfFieldWidget = pdfField as PdfFieldWidget;
						pdfFieldWidget.FormWidget = this.FormWidget;
						num2 = 0;
					}
				}
				IL_01A8:
				if (true)
				{
				}
				return pdfField;
			}
			}
		}

		// Token: 0x060003F6 RID: 1014 RVA: 0x00083868 File Offset: 0x00082868
		private PdfField ᜆ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfFieldWidget pdfFieldWidget = new PdfSignatureFieldWidget(A_0, A_1);
			pdfFieldWidget.ᜀ(this.FormWidget);
			return pdfFieldWidget;
		}

		// Token: 0x060003F7 RID: 1015 RVA: 0x000838B8 File Offset: 0x000828B8
		private PdfField ᜅ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfFieldWidget pdfFieldWidget = new PdfListBoxWidgetFieldWidget(A_0, A_1);
			pdfFieldWidget.ᜀ(this.FormWidget);
			return pdfFieldWidget;
		}

		// Token: 0x060003F8 RID: 1016 RVA: 0x00083908 File Offset: 0x00082908
		private PdfField ᜄ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfFieldWidget pdfFieldWidget = new PdfComboBoxWidgetFieldWidget(A_0, A_1);
			pdfFieldWidget.ᜀ(this.FormWidget);
			return pdfFieldWidget;
		}

		// Token: 0x060003F9 RID: 1017 RVA: 0x00083958 File Offset: 0x00082958
		private PdfField ᜃ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfFieldWidget pdfFieldWidget = new PdfTextBoxFieldWidget(A_0, A_1);
			pdfFieldWidget.ᜀ(this.FormWidget);
			return pdfFieldWidget;
		}

		// Token: 0x060003FA RID: 1018 RVA: 0x000839A8 File Offset: 0x000829A8
		private PdfField ᜂ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfFieldWidget pdfFieldWidget = new PdfRadioButtonListFieldWidget(A_0, A_1);
			pdfFieldWidget.ᜀ(this.FormWidget);
			return pdfFieldWidget;
		}

		// Token: 0x060003FB RID: 1019 RVA: 0x000839F8 File Offset: 0x000829F8
		private PdfField ᜁ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfFieldWidget pdfFieldWidget = new PdfCheckBoxWidgetFieldWidget(A_0, A_1);
			pdfFieldWidget.ᜀ(this.FormWidget);
			return pdfFieldWidget;
		}

		// Token: 0x060003FC RID: 1020 RVA: 0x00083A48 File Offset: 0x00082A48
		private new PdfField ᜀ(spr\u1C3E A_0, spr\u202B A_1)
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
			PdfFieldWidget pdfFieldWidget = new PdfButtonWidgetFieldWidget(A_0, A_1);
			pdfFieldWidget.ᜀ(this.FormWidget);
			return pdfFieldWidget;
		}

		// Token: 0x060003FD RID: 1021 RVA: 0x00083A98 File Offset: 0x00082A98
		private new PdfFieldWidgetTypes ᜀ(spr\u2017 A_0, spr\u1C3E A_1, spr\u202B A_2)
		{
			int num = 19;
			switch (0)
			{
			default:
			{
				PdfFieldWidgetTypes pdfFieldWidgetTypes;
				for (;;)
				{
					string text = A_0.ᜅ();
					pdfFieldWidgetTypes = PdfFieldWidgetTypes.Null;
					spr\u22BC spr_u22BC = PdfFieldWidget.ᜀ(A_1, A_2, PdfNamedAction.b("힐\uf592", num), true) as spr\u22BC;
					int num2 = 0;
					int num3 = 0;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (spr_u22BC != null)
							{
								num3 = 24;
								continue;
							}
							goto IL_015E;
						case 1:
							if ((num2 & 32768) != 0)
							{
								num3 = 26;
								continue;
							}
							pdfFieldWidgetTypes = PdfFieldWidgetTypes.CheckBox;
							num3 = 17;
							continue;
						case 2:
							return pdfFieldWidgetTypes;
						case 3:
							num3 = 23;
							continue;
						case 4:
							return pdfFieldWidgetTypes;
						case 5:
							return pdfFieldWidgetTypes;
						case 6:
						{
							string text2;
							if (!(text2 == PdfNamedAction.b("\uf390\ue792ﮔ", num)))
							{
								num3 = 20;
								continue;
							}
							num3 = 21;
							continue;
						}
						case 7:
							pdfFieldWidgetTypes = PdfFieldWidgetTypes.ComboBox;
							num3 = 18;
							continue;
						case 8:
							return pdfFieldWidgetTypes;
						case 9:
							num3 = 6;
							continue;
						case 10:
						{
							string text2;
							if (!(text2 == PdfNamedAction.b("\ue290朗\uf294", num)))
							{
								num3 = 3;
								continue;
							}
							pdfFieldWidgetTypes = PdfFieldWidgetTypes.SignatureField;
							num3 = 4;
							continue;
						}
						case 11:
							if (true)
							{
							}
							num3 = 13;
							continue;
						case 12:
						{
							string text2;
							if (!(text2 == PdfNamedAction.b("\ue590\ueb92", num)))
							{
								num3 = 11;
								continue;
							}
							pdfFieldWidgetTypes = PdfFieldWidgetTypes.TextField;
							num3 = 8;
							continue;
						}
						case 13:
						{
							string text2;
							if (!(text2 == PdfNamedAction.b("\uf290ﮒ", num)))
							{
								num3 = 16;
								continue;
							}
							num3 = 15;
							continue;
						}
						case 14:
							pdfFieldWidgetTypes = PdfFieldWidgetTypes.PushButton;
							num3 = 2;
							continue;
						case 15:
							if ((num2 & 131072) != 0)
							{
								num3 = 7;
								continue;
							}
							pdfFieldWidgetTypes = PdfFieldWidgetTypes.ListBox;
							goto IL_019E;
						case 16:
							num3 = 10;
							continue;
						case 17:
							return pdfFieldWidgetTypes;
						case 18:
							return pdfFieldWidgetTypes;
						case 19:
							goto IL_015E;
						case 20:
							num3 = 12;
							continue;
						case 21:
							if ((num2 & 65536) == 0)
							{
								num3 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_019E;
							default:
								if (false)
								{
								}
								num3 = 14;
								continue;
							}
							break;
						case 22:
							return pdfFieldWidgetTypes;
						case 23:
							return pdfFieldWidgetTypes;
						case 24:
							num2 = spr_u22BC.ᜀ();
							num3 = 19;
							continue;
						case 25:
						{
							string text2;
							if ((text2 = text.ToLower()) != null)
							{
								num3 = 9;
								continue;
							}
							return pdfFieldWidgetTypes;
						}
						case 26:
							pdfFieldWidgetTypes = PdfFieldWidgetTypes.RadioButton;
							num3 = 5;
							continue;
						}
						break;
						IL_015E:
						num3 = 25;
						continue;
						IL_019E:
						num3 = 22;
					}
				}
				return pdfFieldWidgetTypes;
			}
			}
		}

		// Token: 0x060003FE RID: 1022 RVA: 0x00083DC0 File Offset: 0x00082DC0
		protected override int DoAdd(PdfField field)
		{
			int num = 13;
			switch (0)
			{
			default:
				for (;;)
				{
					int num2 = 9;
					for (;;)
					{
						spr\u2077 spr_u;
						spr\u1736 spr_u2;
						switch (num2)
						{
						case 0:
							spr_u.ᜃ(new spr\u1736(field));
							this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("춊\ue48c\uea8e\ufd90\uf792\ue694", num), spr_u);
							num2 = 2;
							continue;
						case 1:
							goto IL_0136;
						case 2:
							goto IL_01D6;
						case 3:
						{
							string text = this.ᜄ(field.Name);
							field.ApplyName(text);
							spr_u.ᜃ(new spr\u1736(field));
							this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("춊\ue48c\uea8e\ufd90\uf792\ue694", num), spr_u);
							num2 = 13;
							continue;
						}
						case 4:
							if (!spr_u.ᜀ(spr_u2))
							{
								num2 = 6;
								continue;
							}
							goto IL_0282;
						case 5:
							goto IL_0252;
						case 6:
							num2 = 10;
							continue;
						case 7:
							if (this.ᜀ.Dictionary.ᜆ(PdfNamedAction.b("춊\ue48c\uea8e\ufd90\uf792\ue694", num)))
							{
								num2 = 1;
								continue;
							}
							spr_u = new spr\u2077();
							num2 = 12;
							continue;
						case 8:
							goto IL_0072;
						case 9:
							if (field == null)
							{
								num2 = 8;
								continue;
							}
							field.ᜀ(this.ᜀ);
							spr_u = null;
							num2 = 7;
							continue;
						case 10:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0136;
							default:
								if (false)
								{
								}
								if (this.ᜃ(field.Name))
								{
									num2 = 0;
									continue;
								}
								num2 = 11;
								continue;
							}
							break;
						case 11:
							if (this.ᜀ.AutoNaming)
							{
								num2 = 3;
								continue;
							}
							goto IL_01DB;
						case 12:
							goto IL_0252;
						case 13:
							goto IL_0186;
						}
						break;
						IL_0136:
						spr_u = this.ᜀ.CrossTable.ᜄ(this.ᜀ.Dictionary.ᜈ(PdfNamedAction.b("춊\ue48c\uea8e\ufd90\uf792\ue694", num))) as spr\u2077;
						num2 = 5;
						continue;
						IL_0252:
						spr_u2 = new spr\u1736(field);
						num2 = 4;
					}
				}
				IL_0072:
				throw new ArgumentNullException(PdfNamedAction.b("\ued8a\ue48c\uea8e\ufd90\uf792", num));
				IL_0186:
				IL_01D6:
				goto IL_0282;
				IL_01DB:
				throw new PdfDocumentException(string.Format(this.ᜀ, field.Name));
				IL_0282:
				this.ᜅ.Add(field.Name);
				return base.DoAdd(field);
			}
		}

		// Token: 0x060003FF RID: 1023 RVA: 0x0008406C File Offset: 0x0008306C
		protected override void DoInsert(int index, PdfField field)
		{
			int num = 1;
			int num2 = 5;
			for (;;)
			{
				spr\u2077 spr_u;
				switch (num2)
				{
				case 0:
					num2 = 7;
					continue;
				case 1:
					goto IL_01EA;
				case 2:
					spr_u = this.ᜀ.CrossTable.ᜄ(this.ᜀ.Dictionary.ᜈ(PdfNamedAction.b("㥾\ue880\ue682\ue984\ue386愈", num))) as spr\u2077;
					num2 = 11;
					continue;
				case 3:
					spr_u = null;
					num2 = 9;
					continue;
				case 4:
					if (!(field is PdfFieldWidget))
					{
						num2 = 3;
						continue;
					}
					goto IL_01EC;
				case 6:
					if (field == null)
					{
						num2 = 1;
						continue;
					}
					field.ᜀ(this.ᜀ);
					num2 = 4;
					continue;
				case 7:
					if (index > base.List.Count)
					{
						num2 = 8;
						continue;
					}
					num2 = 6;
					continue;
				case 8:
					goto IL_0126;
				case 9:
					if (this.ᜀ.Dictionary.ᜆ(PdfNamedAction.b("㥾\ue880\ue682\ue984\ue386愈", num)))
					{
						goto IL_0155;
					}
					spr_u = new spr\u2077();
					num2 = 10;
					continue;
				case 10:
					if (true)
					{
					}
					goto IL_0165;
				case 11:
					goto IL_0165;
				case 12:
					goto IL_01B8;
				}
				if (index >= 0)
				{
					num2 = 0;
					continue;
				}
				break;
				IL_0155:
				num2 = 2;
				continue;
				IL_0165:
				spr_u.ᜀ(index, new spr\u1736(field));
				this.ᜀ.Dictionary.ᜁ(PdfNamedAction.b("㥾\ue880\ue682\ue984\ue386愈", num), spr_u);
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0155;
				default:
					if (false)
					{
					}
					num2 = 12;
					break;
				}
			}
			IL_00D4:
			throw new IndexOutOfRangeException();
			IL_0126:
			goto IL_00D4;
			IL_01B8:
			goto IL_01EC;
			IL_01EA:
			throw new ArgumentNullException(PdfNamedAction.b("\u197e\ue880\ue682\ue984\ue386", num));
			IL_01EC:
			base.DoInsert(index, field);
		}

		// Token: 0x06000400 RID: 1024 RVA: 0x00084270 File Offset: 0x00083270
		protected override void DoRemove(PdfField field)
		{
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				if (field != null)
				{
					goto IL_0050;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u197e\ue880\ue682\ue984\ue386", num));
			IL_0050:
			this.ᜀ.ᜁ(field);
			base.DoRemove(field);
		}

		// Token: 0x06000401 RID: 1025 RVA: 0x000842E0 File Offset: 0x000832E0
		protected override void DoRemoveAt(int index)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_00D7;
				case 2:
					goto IL_00B6;
				case 3:
				{
					PdfField pdfField;
					this.ᜀ.ᜁ(pdfField);
					num = 0;
					continue;
				}
				case 4:
					num = 5;
					continue;
				case 5:
					if (index > base.List.Count)
					{
						num = 2;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B6;
					default:
					{
						if (false)
						{
						}
						PdfField pdfField = base.List[index] as PdfField;
						num = 6;
						continue;
					}
					}
					break;
				case 6:
				{
					PdfField pdfField;
					if (pdfField is PdfFieldWidget)
					{
						num = 3;
						continue;
					}
					goto IL_00D9;
				}
				}
				if (index < 0)
				{
					break;
				}
				num = 4;
			}
			IL_008C:
			throw new IndexOutOfRangeException();
			IL_00B6:
			if (true)
			{
			}
			goto IL_008C;
			IL_00D7:
			IL_00D9:
			base.DoRemoveAt(index);
		}

		// Token: 0x06000402 RID: 1026 RVA: 0x000843D0 File Offset: 0x000833D0
		protected override void DoClear()
		{
			for (;;)
			{
				int num = 0;
				int count = base.List.Count;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_009F;
					case 1:
						goto IL_003C;
					case 2:
						IL_0048:
						if (true)
						{
						}
						goto IL_009F;
					case 3:
					{
						PdfFieldWidget pdfFieldWidget;
						this.ᜀ.ᜁ(pdfFieldWidget);
						num2 = 1;
						continue;
					}
					case 4:
					{
						PdfFieldWidget pdfFieldWidget;
						if (pdfFieldWidget != null)
						{
							num2 = 3;
							continue;
						}
						goto IL_003C;
					}
					case 5:
					{
						if (num >= count)
						{
							num2 = 6;
							continue;
						}
						PdfFieldWidget pdfFieldWidget = base.List[num] as PdfFieldWidget;
						num2 = 4;
						continue;
					}
					case 6:
						goto IL_00D5;
					}
					break;
					IL_003C:
					num++;
					num2 = 2;
					continue;
					IL_009F:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0048;
					default:
						if (false)
						{
						}
						num2 = 5;
						break;
					}
				}
			}
			IL_00D5:
			base.DoClear();
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x000844BC File Offset: 0x000834BC
		internal bool ᜃ(string A_0)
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
			return !this.ᜅ.Contains(A_0);
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x00084508 File Offset: 0x00083508
		internal string ᜄ(string A_0)
		{
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IL_002B:
					if (true)
					{
					}
					List<string> list = new List<string>();
					IEnumerator enumerator = base.List.GetEnumerator();
					for (;;)
					{
						IL_0046:
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								return text;
							case 1:
								goto IL_0161;
							case 2:
							{
								try
								{
									num = 1;
									for (;;)
									{
										switch (num)
										{
										case 0:
										{
											if (!enumerator.MoveNext())
											{
												num = 4;
												continue;
											}
											PdfField pdfField = (PdfField)enumerator.Current;
											list.Add(pdfField.Name);
											num = 2;
											continue;
										}
										case 3:
											goto IL_0113;
										case 4:
											num = 3;
											continue;
										}
										IL_00C9:
										num = 0;
										continue;
										goto IL_00C9;
									}
									IL_0113:
									goto IL_008C;
								}
								finally
								{
									for (;;)
									{
										IDisposable disposable = enumerator as IDisposable;
										num = 0;
										for (;;)
										{
											switch (num)
											{
											case 0:
												if (disposable != null)
												{
													num = 1;
													continue;
												}
												goto IL_0160;
											case 1:
												disposable.Dispose();
												num = 2;
												continue;
											case 2:
												goto IL_015E;
											}
											break;
										}
									}
									IL_015E:
									IL_0160:;
								}
								goto IL_0161;
								IL_008C:
								text = A_0;
								int num2 = 0;
								num = 1;
								continue;
							}
							case 3:
								goto IL_0161;
							case 4:
							{
								if (list.IndexOf(text) == -1)
								{
									num = 0;
									continue;
								}
								int num2;
								text = A_0 + num2;
								num2++;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0046;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							}
							}
							goto IL_002B;
							IL_0161:
							num = 4;
						}
					}
				}
				return text;
			}
			}
		}

		// Token: 0x06000405 RID: 1029 RVA: 0x000846B8 File Offset: 0x000836B8
		internal new void ᜀ(spr\u1C3E A_0)
		{
			int num = 8;
			while (A_0 == null)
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
					throw new ArgumentNullException(PdfNamedAction.b("\ue085\ue187\uef89\ue08b\uea8d", num));
				}
			}
			base.List.Add(A_0);
			base.Items.ᜃ(new spr\u1736(A_0));
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00084734 File Offset: 0x00083734
		private void ᜂ(string A_0)
		{
			int num = 6;
			while (!this.ᜃ(A_0))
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
					throw new ArgumentException(PdfNamedAction.b("슃\uef85\ued87\ue689\ue88b꺍\ue78fﮑ\ue093ﺕ뢗\uee99\uf49bﮝ肟톡얣쮥춧誩슫쾭\uddafힱ钳ힵ풷좹\ud9bb\udfbd꒿믁\ue4c3ꏅ냇ꏉ뿋뫍", num));
				}
			}
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00084798 File Offset: 0x00083798
		private int ᜁ(string A_0)
		{
			switch (0)
			{
			default:
			{
				int num;
				for (;;)
				{
					if (true)
					{
					}
					num = -1;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0324;
						case 1:
						{
							this.ᜁ = new List<string>();
							this.ᜂ = new List<string>();
							IEnumerator enumerator = base.List.GetEnumerator();
							num2 = 8;
							continue;
						}
						case 2:
							if (this.ᜁ == null)
							{
								num2 = 1;
								continue;
							}
							goto IL_00BB;
						case 3:
							num2 = 12;
							continue;
						case 4:
							if (this.ᜄ.Contains(A_0))
							{
								num2 = 6;
								continue;
							}
							return num;
						case 5:
							goto IL_0324;
						case 6:
							goto IL_0306;
						case 7:
							goto IL_0213;
						case 8:
							try
							{
								num2 = 1;
								for (;;)
								{
									IEnumerator enumerator;
									switch (num2)
									{
									case 0:
										goto IL_01C6;
									case 2:
										goto IL_014B;
									case 3:
										if (!enumerator.MoveNext())
										{
											num2 = 4;
											continue;
										}
										goto IL_0167;
									case 4:
										num2 = 0;
										continue;
									}
									goto IL_012D;
									IL_014B:
									num2 = 3;
									continue;
									IL_012D:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
									{
										IL_0167:
										PdfField pdfField = (PdfField)enumerator.Current;
										this.ᜁ.Add(pdfField.Name);
										this.ᜂ.Add(pdfField.Name.Split(new char[] { '[' })[0]);
										num2 = 2;
										break;
									}
									default:
										if (false)
										{
										}
										goto IL_014B;
									}
								}
								IL_01C6:
								goto IL_00BB;
							}
							finally
							{
								for (;;)
								{
									IEnumerator enumerator;
									IDisposable disposable = enumerator as IDisposable;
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
											goto IL_0212;
										case 1:
											goto IL_0210;
										case 2:
											disposable.Dispose();
											num2 = 1;
											continue;
										}
										break;
									}
								}
								IL_0210:
								IL_0212:;
							}
							goto Block_5;
						case 9:
							num = this.ᜁ.IndexOf(A_0);
							num2 = 0;
							continue;
						case 10:
							num = this.ᜂ.IndexOf(A_0);
							num2 = 5;
							continue;
						case 11:
							num = this.ᜃ.IndexOf(A_0);
							num2 = 17;
							continue;
						case 12:
							if (this.ᜃ == null)
							{
								num2 = 19;
								continue;
							}
							goto IL_0373;
						case 13:
							if (this.ᜁ.Contains(A_0))
							{
								num2 = 9;
								continue;
							}
							num2 = 14;
							continue;
						case 14:
							if (this.ᜂ.Contains(A_0))
							{
								num2 = 10;
								continue;
							}
							goto IL_0324;
						case 15:
							if (this.ᜃ.Contains(A_0))
							{
								num2 = 11;
								continue;
							}
							num2 = 4;
							continue;
						case 16:
							if (num < 0)
							{
								num2 = 3;
								continue;
							}
							return num;
						case 17:
							return num;
						case 18:
							return num;
						case 19:
						{
							this.ᜃ = new List<string>();
							this.ᜄ = new List<string>();
							IEnumerator enumerator2 = base.List.GetEnumerator();
							num2 = 7;
							continue;
						}
						}
						break;
						IL_00BB:
						num2 = 13;
						continue;
						IL_0306:
						num = this.ᜄ.IndexOf(A_0);
						num2 = 18;
						continue;
						Block_5:
						try
						{
							IL_0213:
							num2 = 0;
							for (;;)
							{
								switch (num2)
								{
								case 1:
									goto IL_02B8;
								case 3:
								{
									IEnumerator enumerator2;
									if (!enumerator2.MoveNext())
									{
										num2 = 4;
										continue;
									}
									PdfFieldWidget pdfFieldWidget = (PdfFieldWidget)enumerator2.Current;
									this.ᜃ.Add(pdfFieldWidget.ActualFieldName);
									this.ᜄ.Add(pdfFieldWidget.ActualFieldName.Split(new char[] { '[' })[0]);
									num2 = 2;
									continue;
								}
								case 4:
									num2 = 1;
									continue;
								}
								IL_028C:
								num2 = 3;
								continue;
								goto IL_028C;
							}
							IL_02B8:
							goto IL_0373;
						}
						finally
						{
							for (;;)
							{
								IEnumerator enumerator2;
								IDisposable disposable2 = enumerator2 as IDisposable;
								num2 = 2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										goto IL_0303;
									case 1:
										disposable2.Dispose();
										num2 = 0;
										continue;
									case 2:
										if (disposable2 != null)
										{
											num2 = 1;
											continue;
										}
										goto IL_0305;
									}
									break;
								}
							}
							IL_0303:
							IL_0305:;
						}
						goto IL_0306;
						IL_0324:
						num2 = 16;
						continue;
						IL_0373:
						num2 = 15;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00084C38 File Offset: 0x00083C38
		private new PdfField ᜀ(string A_0)
		{
			switch (0)
			{
			default:
			{
				PdfField pdfField = null;
				IEnumerator enumerator = base.List.GetEnumerator();
				try
				{
					int num = 6;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 1:
						{
							PdfField pdfField2;
							if (pdfField2.Name == A_0)
							{
								num = 4;
								continue;
							}
							break;
						}
						case 3:
							goto IL_00B1;
						case 4:
						{
							PdfField pdfField2;
							pdfField = pdfField2;
							num = 2;
							continue;
						}
						case 5:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							PdfField pdfField2 = (PdfField)enumerator.Current;
							num = 1;
							continue;
						}
						}
						IL_007C:
						num = 5;
						continue;
						goto IL_007C;
					}
					IL_00B1:;
				}
				finally
				{
					for (;;)
					{
						IL_00C8:
						IDisposable disposable = enumerator as IDisposable;
						for (;;)
						{
							IL_00CF:
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_00CF;
									default:
										if (false)
										{
										}
										disposable.Dispose();
										num = 1;
										continue;
									}
									break;
								case 1:
									goto IL_0111;
								case 2:
									if (disposable != null)
									{
										num = 0;
										continue;
									}
									goto IL_0113;
								}
								goto IL_00C8;
							}
						}
					}
					IL_0111:
					IL_0113:
					if (true)
					{
					}
				}
				return pdfField;
			}
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00084D7C File Offset: 0x00083D7C
		internal new bool ᜀ(string A_0, out PdfFieldWidget A_1)
		{
			A_1 = null;
			int num = this.ᜁ(A_0);
			if (num > -1)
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
					A_1 = base.List[num] as PdfFieldWidget;
					return true;
				}
			}
			if (true)
			{
			}
			return false;
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00084DE0 File Offset: 0x00083DE0
		internal new bool ᜀ(string A_0, out string A_1)
		{
			A_1 = string.Empty;
			int num = this.ᜁ(A_0);
			if (num > -1)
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
					A_1 = (base.List[num] as PdfTextBoxFieldWidget).Text;
					return true;
				}
			}
			return false;
		}

		// Token: 0x040004FD RID: 1277
		private new PdfFormWidget ᜀ;

		// Token: 0x040004FE RID: 1278
		private List<string> ᜁ;

		// Token: 0x040004FF RID: 1279
		private List<string> ᜂ;

		// Token: 0x04000500 RID: 1280
		private int[] \u25D9\u009F\u00AC\u0092;

		// Token: 0x04000501 RID: 1281
		private List<string> ᜃ;

		// Token: 0x04000502 RID: 1282
		private bool[] \u2460\u0083\u009C\u0099;

		// Token: 0x04000503 RID: 1283
		private List<string> ᜄ;

		// Token: 0x04000504 RID: 1284
		private List<string> ᜅ;
	}
}
