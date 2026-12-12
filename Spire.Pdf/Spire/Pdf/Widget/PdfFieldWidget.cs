using System;
using System.Collections;
using System.IO;
using System.Text;
using System.Threading;
using System.Xml;
using Spire.Pdf.Actions;
using Spire.Pdf.Fields;

namespace Spire.Pdf.Widget
{
	/// <summary>
	/// Represents base class for loaded fields.
	/// </summary>
	// Token: 0x02000064 RID: 100
	public abstract class PdfFieldWidget : PdfField
	{
		// Token: 0x14000001 RID: 1
		// (add) Token: 0x06000243 RID: 579 RVA: 0x0006DE8C File Offset: 0x0006CE8C
		// (remove) Token: 0x06000244 RID: 580 RVA: 0x0006DF20 File Offset: 0x0006CF20
		internal event PdfFieldWidget.ᜀ BeforeNameChanges
		{
			add
			{
				for (;;)
				{
					PdfFieldWidget.ᜀ ᜀ = this.ᜆ;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						PdfFieldWidget.ᜀ ᜀ2;
						switch (num)
						{
						case 0:
							if (ᜀ == ᜀ2)
							{
								num = 1;
								continue;
							}
							goto IL_0037;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0037;
							default:
								goto IL_007E;
							}
							break;
						case 2:
							goto IL_0037;
						}
						break;
						IL_0037:
						ᜀ2 = ᜀ;
						PdfFieldWidget.ᜀ ᜀ3 = (PdfFieldWidget.ᜀ)Delegate.Combine(ᜀ2, value);
						ᜀ = Interlocked.CompareExchange<PdfFieldWidget.ᜀ>(ref this.ᜆ, ᜀ3, ᜀ2);
						num = 0;
					}
				}
				IL_007E:
				if (false)
				{
				}
			}
			remove
			{
				for (;;)
				{
					PdfFieldWidget.ᜀ ᜀ = this.ᜆ;
					if (true)
					{
					}
					int num = 2;
					for (;;)
					{
						PdfFieldWidget.ᜀ ᜀ2;
						switch (num)
						{
						case 0:
							if (ᜀ == ᜀ2)
							{
								num = 1;
								continue;
							}
							goto IL_0037;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0037;
							default:
								goto IL_007E;
							}
							break;
						case 2:
							goto IL_0037;
						}
						break;
						IL_0037:
						ᜀ2 = ᜀ;
						PdfFieldWidget.ᜀ ᜀ3 = (PdfFieldWidget.ᜀ)Delegate.Remove(ᜀ2, value);
						ᜀ = Interlocked.CompareExchange<PdfFieldWidget.ᜀ>(ref this.ᜆ, ᜀ3, ᜀ2);
						num = 0;
					}
				}
				IL_007E:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets the name of the field.
		/// </summary>
		/// <value>A string value specifying the name of the field.</value>
		// Token: 0x17000093 RID: 147
		// (get) Token: 0x06000245 RID: 581 RVA: 0x0006DFB4 File Offset: 0x0006CFB4
		public override string Name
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
				this.ᜃ = this.\u171B();
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Gets or sets the mapping name to be used when exporting interactive form
		/// field data from the document.
		/// </summary>
		/// <value>A string value specifying the mapping name of the field. </value>        
		// Token: 0x17000094 RID: 148
		// (get) Token: 0x06000246 RID: 582 RVA: 0x0006E004 File Offset: 0x0006D004
		// (set) Token: 0x06000247 RID: 583 RVA: 0x0006E104 File Offset: 0x0006D104
		public override string MappingName
		{
			get
			{
				int num = 12;
				string text;
				for (;;)
				{
					text = base.MappingName;
					int num2 = 5;
					for (;;)
					{
						sprᡧ sprᡧ;
						switch (num2)
						{
						case 0:
							goto IL_005D;
						case 1:
							return text;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0099;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 3:
							if (true)
							{
							}
							if (text == string.Empty)
							{
								num2 = 0;
								continue;
							}
							return text;
						case 4:
							goto IL_0099;
						case 5:
							if (text != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_005D;
						case 6:
							if (sprᡧ != null)
							{
								num2 = 4;
								continue;
							}
							return text;
						}
						break;
						IL_005D:
						sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, this.ᜀ, PdfNamedAction.b("\ude89솋", num), false) as sprᡧ;
						num2 = 6;
						continue;
						IL_0099:
						text = sprᡧ.ᜋ();
						num2 = 1;
					}
				}
				return text;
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
				base.MappingName = value;
				this.Changed = true;
			}
		}

		/// <summary>
		/// Gets or sets the tool tip.
		/// </summary>
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x06000248 RID: 584 RVA: 0x0006E150 File Offset: 0x0006D150
		// (set) Token: 0x06000249 RID: 585 RVA: 0x0006E1F8 File Offset: 0x0006D1F8
		public override string ToolTip
		{
			get
			{
				int num = 13;
				string text;
				for (;;)
				{
					sprᡧ sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, this.ᜀ, PdfNamedAction.b("\udf8a\ud88c", num), false) as sprᡧ;
					text = null;
					if (true)
					{
					}
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							text = sprᡧ.ᜋ();
							num2 = 1;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0062;
							default:
								goto IL_0091;
							}
							break;
						case 2:
							if (sprᡧ != null)
							{
								goto IL_0062;
							}
							return text;
						}
						break;
						IL_0062:
						num2 = 0;
					}
				}
				IL_0091:
				if (false)
				{
				}
				return text;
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
				base.ToolTip = value;
				this.Changed = true;
			}
		}

		/// <summary>
		/// Gets the page.
		/// </summary>
		// Token: 0x17000096 RID: 150
		// (get) Token: 0x0600024A RID: 586 RVA: 0x0006E244 File Offset: 0x0006D244
		public override PdfPageBase Page
		{
			get
			{
				int num = 8;
				for (;;)
				{
					switch (num)
					{
					case 0:
						num = 2;
						continue;
					case 1:
						num = 5;
						continue;
					case 2:
						if (base.Flatten)
						{
							num = 9;
							continue;
						}
						goto IL_0167;
					case 3:
						goto IL_011D;
					case 4:
						goto IL_00FA;
					case 5:
						if (this.ᜄ is PdfPageWidget)
						{
							goto IL_0157;
						}
						goto IL_0167;
					case 6:
						num = 7;
						continue;
					case 7:
						if (!this.Changed)
						{
							num = 12;
							continue;
						}
						goto IL_00DB;
					case 9:
						goto IL_00DB;
					case 10:
						if (this.ᜄ != null)
						{
							num = 1;
							continue;
						}
						goto IL_0167;
					case 11:
						this.ᜄ = this.ᜀ();
						num = 3;
						continue;
					case 12:
						num = 13;
						continue;
					case 13:
						if (!this.FormWidget.IsFlatten)
						{
							num = 0;
							continue;
						}
						goto IL_00DB;
					}
					if (this.ᜄ == null)
					{
						num = 11;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0157;
					default:
						if (false)
						{
						}
						num = 10;
						continue;
					}
					IL_00DB:
					if (true)
					{
					}
					this.ᜄ = this.ᜀ();
					num = 4;
					continue;
					IL_0157:
					num = 6;
				}
				IL_00FA:
				IL_011D:
				IL_0167:
				return this.ᜄ;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether [read only].
		/// </summary>
		/// <value>True if the field is read-only, false otherwise. Default is false.</value>
		// Token: 0x17000097 RID: 151
		// (get) Token: 0x0600024B RID: 587 RVA: 0x0006E3C0 File Offset: 0x0006D3C0
		// (set) Token: 0x0600024C RID: 588 RVA: 0x0006E41C File Offset: 0x0006D41C
		public override bool ReadOnly
		{
			get
			{
				if ((FieldFlags.ReadOnly & this.Flags) == FieldFlags.Default)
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
						return this.FormWidget.ReadOnly;
					}
				}
				return true;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0051:
					num = 4;
					break;
				default:
					if (false)
					{
					}
					num = 3;
					break;
				}
				for (;;)
				{
					bool flag;
					bool flag2;
					switch (num)
					{
					case 0:
						goto IL_0089;
					case 1:
						goto IL_004F;
					case 2:
						if (flag)
						{
							num = 0;
							continue;
						}
						goto IL_00A8;
					case 4:
						flag2 = this.FormWidget.ReadOnly;
						goto IL_0075;
					case 5:
						flag2 = true;
						goto IL_0075;
					}
					if (!value)
					{
						num = 1;
						continue;
					}
					num = 5;
					continue;
					IL_0075:
					flag = flag2;
					num = 2;
				}
				IL_004F:
				goto IL_0051;
				IL_0089:
				if (true)
				{
				}
				this.Flags |= FieldFlags.ReadOnly;
				return;
				IL_00A8:
				this.Flags = FieldFlags.Edit;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is required.
		/// </summary>
		/// <value>True if the field is required, false otherwise. Default is false.</value>
		// Token: 0x17000098 RID: 152
		// (get) Token: 0x0600024D RID: 589 RVA: 0x0006E4DC File Offset: 0x0006D4DC
		// (set) Token: 0x0600024E RID: 590 RVA: 0x0006E528 File Offset: 0x0006D528
		public override bool Required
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
				return (FieldFlags.Required & this.Flags) != FieldFlags.Default;
			}
			set
			{
				if (value)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0044;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					this.Flags |= FieldFlags.Required;
					return;
				}
				IL_0044:
				this.Flags &= ~FieldFlags.Required;
			}
		}

		/// <summary>
		/// Gets or sets a value indicating whether this  is export.
		/// </summary>
		/// <value><c>true</c> if export; otherwise, <c>false</c>.</value>
		// Token: 0x17000099 RID: 153
		// (get) Token: 0x0600024F RID: 591 RVA: 0x0006E588 File Offset: 0x0006D588
		// (set) Token: 0x06000250 RID: 592 RVA: 0x0006E5D0 File Offset: 0x0006D5D0
		public override bool Export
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
				return (FieldFlags.NoExport & this.Flags) == FieldFlags.Default;
			}
			set
			{
				if (value)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0045;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					this.Flags &= ~FieldFlags.NoExport;
					return;
				}
				IL_0045:
				this.Flags |= FieldFlags.NoExport;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x06000251 RID: 593 RVA: 0x0006E630 File Offset: 0x0006D630
		// (set) Token: 0x06000252 RID: 594 RVA: 0x0006E700 File Offset: 0x0006D700
		internal override FieldFlags Flags
		{
			get
			{
				int num = 18;
				spr\u22BC spr_u22BC;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0063:
					spr_u22BC = PdfFieldWidget.ᜀ(base.Dictionary, this.ᜀ, PdfNamedAction.b("횏\uf491", num), true) as spr\u22BC;
					num2 = 4;
					break;
				default:
					if (false)
					{
					}
					goto IL_0041;
				}
				FieldFlags fieldFlags;
				for (;;)
				{
					IL_0027:
					switch (num2)
					{
					case 0:
						fieldFlags = (FieldFlags)spr_u22BC.ᜀ();
						num2 = 1;
						continue;
					case 1:
						return fieldFlags;
					case 2:
						if (fieldFlags == FieldFlags.Default)
						{
							if (true)
							{
							}
							num2 = 3;
							continue;
						}
						return fieldFlags;
					case 3:
						goto IL_0063;
					case 4:
						if (spr_u22BC != null)
						{
							num2 = 0;
							continue;
						}
						return fieldFlags;
					}
					goto IL_0041;
				}
				return fieldFlags;
				IL_0041:
				fieldFlags = base.Flags;
				num2 = 2;
				goto IL_0027;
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
				base.Flags = value;
				this.Changed = true;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x06000253 RID: 595 RVA: 0x0006E74C File Offset: 0x0006D74C
		internal string ActualFieldName
		{
			get
			{
				int num = 12;
				string text;
				for (;;)
				{
					IL_0027:
					text = null;
					sprᡧ sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, this.ᜀ, PdfNamedAction.b("\ude89", num), false) as sprᡧ;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0087:
						if (true)
						{
						}
						num2 = 0;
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
							return text;
						case 1:
							if (sprᡧ != null)
							{
								num2 = 2;
								continue;
							}
							return text;
						case 2:
							goto IL_007E;
						}
						goto IL_0027;
					}
					IL_007E:
					text = sprᡧ.ᜋ();
					goto IL_0087;
				}
				return text;
			}
		}

		/// <summary>
		/// Gets the form.
		/// </summary>
		/// <value>The form.</value>
		// Token: 0x1700009C RID: 156
		// (get) Token: 0x06000254 RID: 596 RVA: 0x0006E7F8 File Offset: 0x0006D7F8
		// (set) Token: 0x06000255 RID: 597 RVA: 0x0006E83C File Offset: 0x0006D83C
		public PdfFormWidget FormWidget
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
				return this.ᜅ;
			}
			internal set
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
				this.ᜅ = value;
			}
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x06000256 RID: 598 RVA: 0x0006E880 File Offset: 0x0006D880
		// (set) Token: 0x06000257 RID: 599 RVA: 0x0006E8C4 File Offset: 0x0006D8C4
		internal spr\u202B CrossTable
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
				return this.ᜀ;
			}
			set
			{
				int num = 0;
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
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							this.ᜀ = value;
							num2 = 2;
							continue;
						case 2:
							goto IL_0065;
						case 3:
							goto IL_0054;
						case 4:
							if (this.ᜀ != value)
							{
								num2 = 1;
								continue;
							}
							return;
						}
						if (value == null)
						{
							num2 = 3;
						}
						else
						{
							num2 = 4;
						}
					}
					IL_0054:
					throw new ArgumentNullException(PdfNamedAction.b("㵽\uf27f\ued81\uf783\uf585\udc87\ueb89\uee8b\ue28d\uf58f", num));
					IL_0065:
					if (true)
					{
					}
					break;
				}
				}
			}
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x06000258 RID: 600 RVA: 0x0006E97C File Offset: 0x0006D97C
		internal spr\u1C3E Parent
		{
			get
			{
				int num = 6;
				spr\u1C3E spr_u1C3E;
				for (;;)
				{
					IL_0027:
					spr_u1C3E = null;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_009C:
						if (true)
						{
						}
						num2 = 0;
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
							return spr_u1C3E;
						case 1:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("풃\ue785慎\uef89\ue28b揄", num)))
							{
								num2 = 2;
								continue;
							}
							return spr_u1C3E;
						case 2:
							goto IL_0070;
						}
						goto IL_0027;
					}
					IL_0070:
					spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("풃\ue785慎\uef89\ue28b揄", num))) as spr\u1C3E;
					goto IL_009C;
				}
				return spr_u1C3E;
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x06000259 RID: 601 RVA: 0x0006EA3C File Offset: 0x0006DA3C
		// (set) Token: 0x0600025A RID: 602 RVA: 0x0006EA80 File Offset: 0x0006DA80
		internal bool Changed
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
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x0600025B RID: 603 RVA: 0x0006EAC4 File Offset: 0x0006DAC4
		// (set) Token: 0x0600025C RID: 604 RVA: 0x0006EB08 File Offset: 0x0006DB08
		internal int DefaultIndex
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
				return this.ᜂ;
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
				this.ᜂ = value;
			}
		}

		// Token: 0x0600025D RID: 605 RVA: 0x0006EB4C File Offset: 0x0006DB4C
		internal PdfFieldWidget(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 14;
			base..ctor();
			if (A_0 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\ue88b\ue78d\uf38f\ue691ﶓ秊\uf697ﮙ\uee9b\ue79d", num));
			}
			if (A_1 == null)
			{
				throw new ArgumentNullException(PdfNamedAction.b("\uef8bﲍﾏ\ue191\ue793슕聯\uf899\uf09bﮝ", num));
			}
			base.Dictionary = A_0;
			this.ᜀ = A_1;
		}

		/// <summary>
		/// Sets the name of the field.
		/// </summary>
		/// <param name="name">New name of the field.</param>
		// Token: 0x0600025E RID: 606 RVA: 0x0006EBA8 File Offset: 0x0006DBA8
		public void SetName(string name)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					string[] array;
					int num3;
					switch (num2)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0069;
						default:
							if (false)
							{
							}
							num2 = 9;
							continue;
						}
						break;
					case 2:
						if (this.Name != null)
						{
							num2 = 1;
							continue;
						}
						return;
					case 3:
						return;
					case 4:
					{
						if (array[num3 - 1] == name)
						{
							num2 = 0;
							continue;
						}
						sprᡧ sprᡧ = new sprᡧ(name);
						this.ᜆ(name);
						base.Dictionary.ᜁ(PdfNamedAction.b("톄", num), sprᡧ);
						this.Changed = true;
						num2 = 3;
						continue;
					}
					case 6:
						if (name == string.Empty)
						{
							num2 = 8;
							continue;
						}
						num2 = 2;
						continue;
					case 7:
						goto IL_0069;
					case 8:
						goto IL_0112;
					case 9:
						if (this.Name != name)
						{
							num2 = 7;
							continue;
						}
						return;
					case 10:
						goto IL_0064;
					}
					if (name == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 6;
					continue;
					IL_0069:
					array = this.Name.Split(new char[] { '.' });
					num3 = array.Length;
					if (true)
					{
					}
					num2 = 4;
				}
				IL_0064:
				throw new ArgumentNullException(PdfNamedAction.b("\ueb84\ue686\ue488\uee8a", num));
				IL_0112:
				throw new ArgumentException(PdfNamedAction.b("톄\uef86\uec88ꮊ\ue38c\uee8eﲐ\uf692떔\uf496\uf898\uf59a붜\uf19e캠힢薤얦첨讪좬슮솰잲체", num));
			}
			}
		}

		// Token: 0x0600025F RID: 607 RVA: 0x0006ED78 File Offset: 0x0006DD78
		internal static spr\u23E2 ᜀ(spr\u1C3E A_0, spr\u202B A_1, string A_2)
		{
			int num = 10;
			spr\u23E2 spr_u23E;
			for (;;)
			{
				spr_u23E = null;
				spr\u1C3E spr_u1C3E = A_0;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (spr_u23E == null)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						return spr_u23E;
					case 1:
						spr_u1C3E = A_1.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("\ud887\ueb89ﺋ\ueb8dﺏ\ue691", num))) as spr\u1C3E;
						num2 = 11;
						continue;
					case 2:
						num2 = 8;
						continue;
					case 3:
						if (spr_u1C3E.ᜆ(A_2))
						{
							num2 = 6;
							continue;
						}
						num2 = 7;
						continue;
					case 4:
						goto IL_005C;
					case 5:
						goto IL_00EF;
					case 6:
						spr_u23E = A_1.ᜄ(spr_u1C3E.ᜈ(A_2));
						num2 = 10;
						continue;
					case 7:
						if (!spr_u1C3E.ᜆ(PdfNamedAction.b("\ud887\ueb89ﺋ\ueb8dﺏ\ue691", num)))
						{
							spr_u1C3E = null;
							num2 = 4;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005C;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					case 8:
						if (spr_u1C3E == null)
						{
							num2 = 9;
							continue;
						}
						num2 = 3;
						continue;
					case 9:
						return spr_u23E;
					case 10:
						goto IL_00EF;
					case 11:
						goto IL_00EF;
					}
					break;
					IL_00EF:
					num2 = 0;
					continue;
					IL_005C:
					goto IL_00EF;
				}
			}
			return spr_u23E;
		}

		// Token: 0x06000260 RID: 608 RVA: 0x0006EEE8 File Offset: 0x0006DEE8
		internal static spr\u23E2 ᜀ(spr\u1C3E A_0, spr\u202B A_1, string A_2, bool A_3)
		{
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0097:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				goto IL_003C;
			}
			spr\u23E2 spr_u23E;
			for (;;)
			{
				IL_001E:
				switch (num)
				{
				case 0:
					goto IL_0057;
				case 1:
					return spr_u23E;
				case 2:
					if (A_0.ᜆ(A_2))
					{
						num = 0;
						continue;
					}
					num = 3;
					continue;
				case 3:
					if (A_3)
					{
						num = 4;
						continue;
					}
					return spr_u23E;
				case 4:
					spr_u23E = PdfFieldWidget.ᜀ(A_0, A_1, A_2);
					num = 5;
					continue;
				case 5:
					return spr_u23E;
				}
				goto IL_003C;
			}
			IL_0057:
			if (true)
			{
			}
			spr_u23E = A_1.ᜄ(A_0.ᜈ(A_2));
			goto IL_0097;
			IL_003C:
			spr_u23E = null;
			num = 2;
			goto IL_001E;
		}

		// Token: 0x06000261 RID: 609 RVA: 0x0006EFA4 File Offset: 0x0006DFA4
		internal spr\u1C3E ᜁ(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 12;
			switch (0)
			{
			default:
			{
				spr\u1C3E spr_u1C3E;
				for (;;)
				{
					spr_u1C3E = null;
					if (true)
					{
					}
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_0.ᜆ(PdfNamedAction.b("솉\ue58b\uea8d\ue38f", num)))
							{
								num2 = 6;
								continue;
							}
							goto IL_016B;
						case 1:
							if (spr_u1C3E == null)
							{
								num2 = 4;
								continue;
							}
							return spr_u1C3E;
						case 2:
							return spr_u1C3E;
						case 3:
							goto IL_0086;
						case 4:
							spr_u1C3E = A_0;
							num2 = 2;
							continue;
						case 5:
						{
							spr\u2017 spr_u;
							if (spr_u.ᜅ() == PdfNamedAction.b("\udd89\ue58b\uea8d\uf78f\uf791\ue093", num))
							{
								num2 = 9;
								continue;
							}
							goto IL_0086;
						}
						case 6:
							goto IL_0081;
						case 7:
						{
							spr\u2017 spr_u = this.CrossTable.ᜄ(A_0.ᜈ(PdfNamedAction.b("\ud989曆\uec8d\ue48f\ueb91\ue493\uf395", num))) as spr\u2017;
							num2 = 5;
							continue;
						}
						case 8:
							if (A_0.ᜆ(PdfNamedAction.b("\ud989曆\uec8d\ue48f\ueb91\ue493\uf395", num)))
							{
								num2 = 7;
								continue;
							}
							goto IL_0086;
						case 9:
							spr_u1C3E = A_0;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0081;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 10:
							goto IL_016B;
						}
						break;
						IL_0081:
						spr\u2077 spr_u2 = A_1.ᜄ(A_0.ᜈ(PdfNamedAction.b("솉\ue58b\uea8d\ue38f", num))) as spr\u2077;
						spr\u1A7C spr_u1A7C = A_1.ᜃ(spr_u2.ᜂ(this.ᜂ));
						spr_u1C3E = A_1.ᜄ(spr_u1A7C) as spr\u1C3E;
						num2 = 10;
						continue;
						IL_0086:
						num2 = 1;
						continue;
						IL_016B:
						num2 = 8;
					}
				}
				return spr_u1C3E;
			}
			}
		}

		// Token: 0x06000262 RID: 610 RVA: 0x0006F184 File Offset: 0x0006E184
		internal PdfHighlightMode ᜂ(spr\u1C3E A_0, spr\u202B A_1)
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				PdfHighlightMode pdfHighlightMode;
				for (;;)
				{
					if (true)
					{
					}
					spr\u2017 spr_u = null;
					int num2 = 21;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							string text;
							if (!(text == PdfNamedAction.b("슊", num)))
							{
								num2 = 18;
								continue;
							}
							pdfHighlightMode = PdfHighlightMode.Invert;
							num2 = 7;
							continue;
						}
						case 1:
							spr_u = A_1.ᜄ(A_0.ᜈ(PdfNamedAction.b("쎊", num))) as spr\u2017;
							num2 = 11;
							continue;
						case 2:
							return pdfHighlightMode;
						case 3:
						{
							string text;
							if (!(text == PdfNamedAction.b("쒊", num)))
							{
								num2 = 10;
								continue;
							}
							pdfHighlightMode = PdfHighlightMode.Outline;
							num2 = 2;
							continue;
						}
						case 4:
							num2 = 14;
							continue;
						case 5:
						{
							spr\u1C3E spr_u1C3E;
							spr_u = A_1.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("쎊", num))) as spr\u2017;
							num2 = 8;
							continue;
						}
						case 6:
							if (spr\u2017.ᜀ(spr_u, null))
							{
								num2 = 20;
								continue;
							}
							return pdfHighlightMode;
						case 7:
							return pdfHighlightMode;
						case 8:
							goto IL_02BF;
						case 9:
						{
							string text;
							if (!(text == PdfNamedAction.b("\udb8a", num)))
							{
								num2 = 4;
								continue;
							}
							pdfHighlightMode = PdfHighlightMode.Push;
							num2 = 13;
							continue;
						}
						case 10:
							num2 = 9;
							continue;
						case 11:
							goto IL_02BF;
						case 12:
						{
							string text;
							if ((text = spr_u.ᜅ()) != null)
							{
								num2 = 19;
								continue;
							}
							return pdfHighlightMode;
						}
						case 13:
							return pdfHighlightMode;
						case 14:
							return pdfHighlightMode;
						case 15:
						{
							spr\u1C3E spr_u1C3E = this.ᜁ(A_0, A_1);
							num2 = 17;
							continue;
						}
						case 16:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A1;
							default:
								if (false)
								{
								}
								if (A_0.ᜆ(PdfNamedAction.b("쎊", num)))
								{
									num2 = 1;
									continue;
								}
								goto IL_02BF;
							}
							break;
						case 17:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("쎊", num)))
							{
								num2 = 5;
								continue;
							}
							goto IL_02BF;
						}
						case 18:
							num2 = 3;
							continue;
						case 19:
							num2 = 0;
							continue;
						case 20:
							num2 = 12;
							continue;
						case 21:
							if (A_0.ᜆ(PdfNamedAction.b("삊\ue48c\ueb8e\ue290", num)))
							{
								goto IL_00A1;
							}
							num2 = 16;
							continue;
						}
						break;
						IL_00A1:
						num2 = 15;
						continue;
						IL_02BF:
						pdfHighlightMode = PdfHighlightMode.NoHighlighting;
						num2 = 6;
					}
				}
				return pdfHighlightMode;
			}
			}
		}

		// Token: 0x06000263 RID: 611
		internal abstract override void Draw();

		// Token: 0x06000264 RID: 612 RVA: 0x0006F47C File Offset: 0x0006E47C
		internal override void ApplyName(string name)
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
			this.SetName(name);
		}

		// Token: 0x06000265 RID: 613 RVA: 0x0006F4C0 File Offset: 0x0006E4C0
		internal virtual void BeginSave()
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
		}

		// Token: 0x06000266 RID: 614 RVA: 0x0006F4FC File Offset: 0x0006E4FC
		private PdfPageBase ᜀ()
		{
			int num = 16;
			switch (0)
			{
			default:
			{
				PdfPageBase pdfPageBase;
				for (;;)
				{
					pdfPageBase = base.Page;
					int num2 = 9;
					for (;;)
					{
						spr\u1C3E spr_u1C3E2;
						spr\u2586 spr_u3;
						switch (num2)
						{
						case 0:
							return pdfPageBase;
						case 1:
						{
							spr\u1C3E spr_u1C3E;
							spr\u23E2 spr_u23E = this.CrossTable.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("\ude8d", num)));
							spr_u1C3E2 = spr_u23E as spr\u1C3E;
							num2 = 4;
							continue;
						}
						case 2:
							goto IL_0205;
						case 3:
							goto IL_0328;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0062;
							default:
								if (false)
								{
								}
								if (spr_u1C3E2 != null)
								{
									num2 = 2;
									continue;
								}
								return pdfPageBase;
							}
							break;
						case 5:
						{
							spr\u1C3E spr_u1C3E = base.Dictionary;
							num2 = 3;
							continue;
						}
						case 6:
							try
							{
								num2 = 10;
								PdfPageBase pdfPageBase2;
								for (;;)
								{
									switch (num2)
									{
									case 0:
									{
										int num3;
										spr\u2077 spr_u;
										if (num3 >= spr_u.ᜈ())
										{
											num2 = 7;
											continue;
										}
										spr\u1736 spr_u2 = spr_u.ᜂ(num3) as spr\u1736;
										num2 = 9;
										continue;
									}
									case 1:
									{
										int num3 = 0;
										num2 = 12;
										continue;
									}
									case 2:
									{
										spr\u2077 spr_u;
										if (spr_u != null)
										{
											num2 = 1;
											continue;
										}
										break;
									}
									case 3:
										num2 = 8;
										continue;
									case 4:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 3;
											continue;
										}
										PdfPageWidget pdfPageWidget = (PdfPageWidget)enumerator.Current;
										spr\u2077 spr_u = pdfPageWidget.ᜃ();
										num2 = 2;
										continue;
									}
									case 5:
										goto IL_018F;
									case 6:
										goto IL_00D8;
									case 8:
										goto IL_01B7;
									case 9:
									{
										spr\u1736 spr_u2;
										spr\u1A7C spr_u1A7C;
										if (spr\u1A7C.ᜁ(spr_u2.ᜁ(), spr_u1A7C))
										{
											num2 = 11;
											continue;
										}
										int num3;
										num3++;
										num2 = 6;
										continue;
									}
									case 11:
									{
										PdfPageWidget pdfPageWidget;
										pdfPageBase = pdfPageWidget;
										pdfPageBase2 = pdfPageBase;
										num2 = 5;
										continue;
									}
									case 12:
										goto IL_00D8;
									}
									IL_00B8:
									num2 = 4;
									continue;
									goto IL_00B8;
									IL_00D8:
									num2 = 0;
								}
								IL_018F:
								return pdfPageBase2;
								IL_01B7:
								return pdfPageBase;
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
											goto IL_0204;
										case 2:
											goto IL_0202;
										}
										break;
									}
								}
								IL_0202:
								IL_0204:;
							}
							goto IL_0205;
						case 7:
						{
							if (true)
							{
							}
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E == null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0328;
						}
						case 8:
						{
							spr_u3 = this.CrossTable.ᜍ() as spr\u2586;
							spr\u1C3E spr_u1C3E = this.ᜁ(base.Dictionary, this.CrossTable);
							num2 = 7;
							continue;
						}
						case 9:
							if (pdfPageBase == null)
							{
								goto IL_0062;
							}
							return pdfPageBase;
						case 10:
						{
							spr\u1C3E spr_u1C3E;
							if (spr_u1C3E.ᜆ(PdfNamedAction.b("\ude8d", num)))
							{
								num2 = 1;
								continue;
							}
							spr\u1A7C spr_u1A7C = this.CrossTable.ᜃ(spr_u1C3E);
							IEnumerator enumerator = spr_u3.Pages.GetEnumerator();
							num2 = 6;
							continue;
						}
						}
						break;
						IL_0062:
						num2 = 8;
						continue;
						IL_0205:
						pdfPageBase = spr_u3.Pages.ᜄ(spr_u1C3E2);
						num2 = 0;
						continue;
						IL_0328:
						num2 = 10;
					}
				}
				return pdfPageBase;
			}
			}
		}

		// Token: 0x06000267 RID: 615 RVA: 0x0006F888 File Offset: 0x0006E888
		internal void ᜀ(XmlTextWriter A_0)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				spr\u2017 spr_u2;
				sprᡧ sprᡧ;
				spr\u2017 spr_u3;
				for (;;)
				{
					spr\u2017 spr_u = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("슃튅", num), true) as spr\u2017;
					int num2 = 14;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_014B;
						case 1:
							goto IL_028F;
						case 2:
						{
							A_0.WriteStartElement(this.Name, "");
							spr\u1C3E spr_u1C3E;
							A_0.WriteString((spr_u1C3E.ᜈ(PdfNamedAction.b("얃햅", num)) as spr\u2017).ᜅ());
							A_0.WriteEndElement();
							num2 = 1;
							continue;
						}
						case 3:
						{
							string text;
							if (!(text == PdfNamedAction.b("욃\uf285\ue687", num)))
							{
								num2 = 7;
								continue;
							}
							spr_u2 = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("튃", num), true) as spr\u2017;
							num2 = 8;
							continue;
						}
						case 4:
							if (true)
							{
							}
							num2 = 15;
							continue;
						case 5:
							goto IL_02F4;
						case 6:
						{
							string text;
							if (!(text == PdfNamedAction.b("킃ﺅ", num)))
							{
								num2 = 4;
								continue;
							}
							sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("튃", num), true) as sprᡧ;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_013F;
							default:
								if (false)
								{
								}
								num2 = 9;
								continue;
							}
							break;
						}
						case 7:
							return;
						case 8:
						{
							if (spr\u2017.ᜀ(spr_u2, null))
							{
								num2 = 12;
								continue;
							}
							spr\u1C3E spr_u1C3E = this.ᜁ(base.Dictionary, this.CrossTable);
							num2 = 16;
							continue;
						}
						case 9:
							if (sprᡧ != null)
							{
								num2 = 5;
								continue;
							}
							return;
						case 10:
							num2 = 6;
							continue;
						case 11:
							if (spr\u2017.ᜀ(spr_u3, null))
							{
								goto IL_013F;
							}
							return;
						case 12:
							goto IL_00FC;
						case 13:
							num2 = 3;
							continue;
						case 14:
						{
							string text;
							if ((text = spr_u.ᜅ()) != null)
							{
								num2 = 10;
								continue;
							}
							return;
						}
						case 15:
						{
							string text;
							if (!(text == PdfNamedAction.b("잃\uee85", num)))
							{
								num2 = 13;
								continue;
							}
							spr_u3 = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("튃", num), true) as spr\u2017;
							num2 = 11;
							continue;
						}
						case 16:
						{
							spr\u1C3E spr_u1C3E;
							if (spr\u2017.ᜀ(spr_u1C3E.ᜈ(PdfNamedAction.b("얃햅", num)) as spr\u2017, null))
							{
								num2 = 2;
								continue;
							}
							return;
						}
						}
						break;
						IL_013F:
						num2 = 0;
					}
				}
				IL_00FC:
				A_0.WriteStartElement(this.Name, "");
				A_0.WriteString(spr_u2.ᜅ());
				A_0.WriteEndElement();
				return;
				IL_014B:
				A_0.WriteStartElement(this.Name, "");
				A_0.WriteString(spr_u3.ᜅ());
				A_0.WriteEndElement();
				return;
				IL_028F:
				return;
				IL_02F4:
				A_0.WriteStartElement(this.Name, "");
				A_0.WriteString(sprᡧ.ᜋ());
				A_0.WriteEndElement();
				return;
			}
			}
		}

		// Token: 0x06000268 RID: 616 RVA: 0x0006FC0C File Offset: 0x0006EC0C
		internal void ᜀ(Stream A_0, ref int A_1)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				for (;;)
				{
					bool flag = false;
					spr\u2077 spr_u = null;
					int num2 = 12;
					for (;;)
					{
						bool flag2;
						int num3;
						spr\u2017 spr_u3;
						int num4;
						int num5;
						string text2;
						switch (num2)
						{
						case 0:
							goto IL_0774;
						case 1:
							if (flag)
							{
								num2 = 16;
								continue;
							}
							this.ObjectID = A_1;
							A_1++;
							num2 = 18;
							continue;
						case 2:
							flag2 = true;
							goto IL_0560;
						case 3:
							goto IL_0491;
						case 4:
						{
							PdfFieldWidget pdfFieldWidget;
							if (pdfFieldWidget.Export)
							{
								num2 = 10;
								continue;
							}
							goto IL_0774;
						}
						case 5:
							goto IL_0320;
						case 6:
							num2 = 59;
							continue;
						case 7:
							num3 = 0;
							num2 = 23;
							continue;
						case 8:
						{
							PdfFieldWidget pdfFieldWidget;
							if (pdfFieldWidget != null)
							{
								num2 = 51;
								continue;
							}
							goto IL_0774;
						}
						case 9:
						{
							string text;
							if (!(text == PdfNamedAction.b("삁\uf083\ue885", num)))
							{
								goto IL_095F;
							}
							spr\u2017 spr_u2 = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("풁", num), true) as spr\u2017;
							num2 = 45;
							continue;
						}
						case 10:
						{
							PdfFieldWidget pdfFieldWidget;
							pdfFieldWidget.ᜀ(A_0, ref A_1);
							num2 = 0;
							continue;
						}
						case 11:
						{
							string text;
							if ((text = spr_u3.ᜅ()) != null)
							{
								num2 = 57;
								continue;
							}
							goto IL_0320;
						}
						case 12:
							if (base.Dictionary.ᜆ(PdfNamedAction.b("즁\ued83\ue285ﮇ", num)))
							{
								num2 = 47;
								continue;
							}
							goto IL_07DB;
						case 13:
							goto IL_01D4;
						case 14:
							if (flag)
							{
								num2 = 42;
								continue;
							}
							return;
						case 15:
							goto IL_0970;
						case 16:
							num4 = 0;
							num2 = 25;
							continue;
						case 17:
							goto IL_0290;
						case 18:
							if (!(base.GetType().Name == PdfNamedAction.b("튁\ue083\ue085쒇\ue589\ued8b\uea8d\uf58f\uf691힓ﺕﶗ蓮\uf79b\udc9d쾟\udaa1\ue2a3쾥춧용좫", num)))
							{
								num2 = 6;
								continue;
							}
							goto IL_0491;
						case 19:
						{
							if (num5 >= spr_u.ᜈ())
							{
								num2 = 56;
								continue;
							}
							PdfFieldWidget pdfFieldWidget2 = spr_u.ᜂ(num5) as PdfFieldWidget;
							num2 = 53;
							continue;
						}
						case 20:
							goto IL_0970;
						case 21:
							goto IL_0320;
						case 22:
							num2 = 28;
							continue;
						case 23:
							goto IL_0290;
						case 24:
							num2 = 9;
							continue;
						case 25:
							goto IL_0739;
						case 26:
							goto IL_07DB;
						case 27:
							num2 = 14;
							continue;
						case 28:
						{
							PdfFieldWidget pdfFieldWidget2;
							if (pdfFieldWidget2.ObjectID != 0)
							{
								num2 = 30;
								continue;
							}
							goto IL_01D4;
						}
						case 29:
							goto IL_020E;
						case 30:
						{
							PdfFieldWidget pdfFieldWidget2;
							stringBuilder.AppendFormat(PdfNamedAction.b("女뒃ﮅꢇ몉겋\udc8d낏", num), pdfFieldWidget2.ObjectID);
							num2 = 13;
							continue;
						}
						case 31:
							goto IL_0320;
						case 32:
							return;
						case 33:
						{
							sprᡧ sprᡧ;
							if (sprᡧ != null)
							{
								num2 = 37;
								continue;
							}
							goto IL_0320;
						}
						case 34:
							num2 = 54;
							continue;
						case 35:
							if (!flag)
							{
								num2 = 63;
								continue;
							}
							num2 = 2;
							continue;
						case 36:
						{
							spr\u2017 spr_u4;
							if (spr\u2017.ᜀ(spr_u4, null))
							{
								num2 = 41;
								continue;
							}
							goto IL_0320;
						}
						case 37:
						{
							sprᡧ sprᡧ;
							text2 = sprᡧ.ᜋ();
							num2 = 21;
							continue;
						}
						case 38:
							num2 = 64;
							continue;
						case 39:
						{
							spr\u1C3E spr_u1C3E;
							if (spr\u2017.ᜀ(spr_u1C3E.ᜈ(PdfNamedAction.b("쎁힃", num)) as spr\u2017, null))
							{
								num2 = 44;
								continue;
							}
							goto IL_0320;
						}
						case 40:
							flag2 = spr_u.ᜂ(num3) is PdfFieldWidget;
							goto IL_0560;
						case 41:
						{
							spr\u2017 spr_u4;
							text2 = spr_u4.ᜅ();
							num2 = 50;
							continue;
						}
						case 42:
							goto IL_0395;
						case 43:
							num2 = 48;
							continue;
						case 44:
						{
							spr\u1C3E spr_u1C3E;
							text2 = (spr_u1C3E.ᜈ(PdfNamedAction.b("쎁힃", num)) as spr\u2017).ᜅ();
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_095F;
							default:
								if (false)
								{
								}
								num2 = 5;
								continue;
							}
							break;
						}
						case 45:
						{
							spr\u2017 spr_u2;
							if (spr\u2017.ᜀ(spr_u2, null))
							{
								num2 = 49;
								continue;
							}
							spr\u1C3E spr_u1C3E = this.ᜁ(base.Dictionary, this.CrossTable);
							num2 = 39;
							continue;
						}
						case 46:
							if (spr_u != null)
							{
								num2 = 7;
								continue;
							}
							goto IL_07DB;
						case 47:
							spr_u = this.CrossTable.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("즁\ued83\ue285ﮇ", num))) as spr\u2077;
							num2 = 46;
							continue;
						case 48:
							goto IL_0320;
						case 49:
						{
							spr\u2017 spr_u2;
							text2 = spr_u2.ᜅ();
							num2 = 31;
							continue;
						}
						case 50:
							goto IL_0320;
						case 51:
							num2 = 4;
							continue;
						case 52:
							goto IL_020E;
						case 53:
						{
							PdfFieldWidget pdfFieldWidget2;
							if (pdfFieldWidget2 != null)
							{
								num2 = 34;
								continue;
							}
							goto IL_01D4;
						}
						case 54:
						{
							PdfFieldWidget pdfFieldWidget2;
							if (pdfFieldWidget2.Export)
							{
								num2 = 22;
								continue;
							}
							goto IL_01D4;
						}
						case 55:
						{
							this.ObjectID = A_1;
							A_1++;
							stringBuilder = new StringBuilder();
							sprᡧ sprᡧ2 = new sprᡧ(text2);
							sprᡧ2.ᜀ(sprᡧ.ForceEncoding.ASCII);
							byte[] bytes = Encoding.GetEncoding(PdfNamedAction.b("\uf581\ued83\ue885\uec87\ue589ﮋﶍ붏ꎑꚓꎕꪗ", num)).GetBytes(sprᡧ2.ᜋ());
							stringBuilder.AppendFormat(PdfNamedAction.b("女뒃ﮅꢇ몉겋\ue18d\uf28f\uf891ꢓꪕ랗캙벛ꊝ\udb9f鎡\ud9a3颥袧薩\ue7ab잭풯솱钳\uedb5", num), this.ObjectID, sprᡧ.ᜁ(bytes));
							num5 = 0;
							num2 = 29;
							continue;
						}
						case 56:
							goto IL_0233;
						case 57:
							num2 = 65;
							continue;
						case 58:
						{
							if (num4 >= spr_u.ᜈ())
							{
								num2 = 55;
								continue;
							}
							PdfFieldWidget pdfFieldWidget = spr_u.ᜂ(num4) as PdfFieldWidget;
							num2 = 8;
							continue;
						}
						case 59:
						{
							if (base.GetType().Name == PdfNamedAction.b("튁\ue083\ue085쒇\ue589\ued8b\uea8d\uf58f\uf691욓\uf795ﲗ\uf399\uf39b\udc9d햟횡킣즥욧\ue6a9얫\uddad쒯\uf4b1\uddb3펵풷\udeb9", num))
							{
								num2 = 3;
								continue;
							}
							sprᡧ sprᡧ3 = new sprᡧ(text2);
							sprᡧ3.ᜀ(sprᡧ.ForceEncoding.ASCII);
							byte[] bytes2 = Encoding.GetEncoding(PdfNamedAction.b("\uf581\ued83\ue885\uec87\ue589ﮋﶍ붏ꎑꚓꎕꪗ", num)).GetBytes(sprᡧ3.ᜋ());
							text2 = PdfNamedAction.b("뺁", num) + sprᡧ.ᜁ(bytes2) + PdfNamedAction.b("벁", num);
							num2 = 15;
							continue;
						}
						case 60:
							if (true)
							{
							}
							if (num3 >= spr_u.ᜈ())
							{
								num2 = 26;
								continue;
							}
							num2 = 35;
							continue;
						case 61:
							if (PdfFieldWidget.ᜀ(text2))
							{
								num2 = 27;
								continue;
							}
							goto IL_0395;
						case 62:
							goto IL_0739;
						case 63:
							num2 = 40;
							continue;
						case 64:
						{
							string text;
							if (!(text == PdfNamedAction.b("솁\uec83", num)))
							{
								num2 = 24;
								continue;
							}
							spr\u2017 spr_u4 = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("풁", num), true) as spr\u2017;
							num2 = 36;
							continue;
						}
						case 65:
						{
							string text;
							if (!(text == PdfNamedAction.b("횁ﲃ", num)))
							{
								num2 = 38;
								continue;
							}
							sprᡧ sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("풁", num), true) as sprᡧ;
							num2 = 33;
							continue;
						}
						}
						break;
						IL_01D4:
						num5++;
						num2 = 52;
						continue;
						IL_020E:
						num2 = 19;
						continue;
						IL_0290:
						num2 = 60;
						continue;
						IL_0320:
						num2 = 61;
						continue;
						IL_0395:
						num2 = 1;
						continue;
						IL_0491:
						text2 = PdfNamedAction.b("궁", num) + text2;
						num2 = 20;
						continue;
						IL_0560:
						flag = flag2;
						num3++;
						num2 = 17;
						continue;
						IL_0739:
						num2 = 58;
						continue;
						IL_0774:
						num4++;
						num2 = 62;
						continue;
						IL_07DB:
						spr_u3 = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("쒁킃", num), true) as spr\u2017;
						text2 = "";
						num2 = 11;
						continue;
						IL_095F:
						num2 = 43;
						continue;
						IL_0970:
						StringBuilder stringBuilder2 = new StringBuilder();
						sprᡧ sprᡧ4 = new sprᡧ(this.Name);
						sprᡧ4.ᜀ(sprᡧ.ForceEncoding.ASCII);
						byte[] bytes3 = Encoding.GetEncoding(PdfNamedAction.b("\uf581\ued83\ue885\uec87\ue589ﮋﶍ붏ꎑꚓꎕꪗ", num)).GetBytes(sprᡧ4.ᜋ());
						stringBuilder2.AppendFormat(PdfNamedAction.b("女뒃ﮅꢇ몉겋\ue18d\uf28f\uf891ꢓꪕ랗캙벛ꊝ\udb9f鎡\ud9a3颥袧薩磌躭쮯肱즳隵蚷蒹\ud9bb킽꒿귁ꛃ곅싇", num), this.ObjectID, sprᡧ.ᜁ(bytes3), text2);
						sprᡧ sprᡧ5 = new sprᡧ(stringBuilder2.ToString());
						sprᡧ5.ᜀ(sprᡧ.ForceEncoding.ASCII);
						byte[] bytes4 = Encoding.GetEncoding(PdfNamedAction.b("\uf581\ued83\ue885\uec87\ue589ﮋﶍ붏ꎑꚓꎕꪗ", num)).GetBytes(sprᡧ5.ᜋ());
						A_0.Write(bytes4, 0, bytes4.Length);
						num2 = 32;
					}
				}
				IL_0233:
				stringBuilder.Append(PdfNamedAction.b("\udf81몃뢅\ued87\ue489\ue88b\ue18d\uf28f\uf891麓", num));
				sprᡧ sprᡧ6 = new sprᡧ(stringBuilder.ToString());
				sprᡧ6.ᜀ(sprᡧ.ForceEncoding.ASCII);
				byte[] bytes5 = Encoding.GetEncoding(PdfNamedAction.b("\uf581\ued83\ue885\uec87\ue589ﮋﶍ붏ꎑꚓꎕꪗ", num)).GetBytes(sprᡧ6.ᜋ());
				A_0.Write(bytes5, 0, bytes5.Length);
				return;
			}
			}
		}

		// Token: 0x06000269 RID: 617 RVA: 0x00070644 File Offset: 0x0006F644
		internal void ᜅ(string A_0)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				PdfCheckBoxWidgetFieldWidget pdfCheckBoxWidgetFieldWidget;
				for (;;)
				{
					spr\u2017 spr_u = PdfFieldWidget.ᜀ(base.Dictionary, this.CrossTable, PdfNamedAction.b("솆\udd88", num), true) as spr\u2017;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							string text;
							if ((text = spr_u.ᜅ()) != null)
							{
								num2 = 3;
								continue;
							}
							return;
						}
						case 1:
							num2 = 15;
							continue;
						case 2:
						{
							PdfRadioButtonListFieldWidget pdfRadioButtonListFieldWidget = this as PdfRadioButtonListFieldWidget;
							pdfRadioButtonListFieldWidget.SelectedValue = A_0;
							num2 = 14;
							continue;
						}
						case 3:
							num2 = 13;
							continue;
						case 4:
							if (base.GetType().Name == PdfNamedAction.b("힆\ued88\ued8a캌\ue08eﲐ\uf192杖햖\uf698\ue39a쪜\uf69e얠쒢삤펦\uefa8슪좬쎮햰\ue4b2\udcb4펶\udeb8\udeba즼", num))
							{
								num2 = 12;
								continue;
							}
							return;
						case 5:
							if (pdfCheckBoxWidgetFieldWidget != null)
							{
								num2 = 19;
								continue;
							}
							num2 = 22;
							continue;
						case 6:
							goto IL_022E;
						case 7:
							if (base.GetType().Name == PdfNamedAction.b("힆\ued88\ued8a소\ue68e\ue290\ue792힔\uf896\ue198첚\uf49cﮞ욠욢톤\ue1a6삨캪솬쮮\ue6b0\udab2톴킶\udcb8쾺", num))
							{
								num2 = 11;
								continue;
							}
							num2 = 4;
							continue;
						case 8:
							if (A_0 != null)
							{
								num2 = 6;
								continue;
							}
							return;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01EB;
							default:
								if (false)
								{
								}
								if (!(A_0.ToUpper() == PdfNamedAction.b("\ue886\uef88\ued8a", num).ToUpper()))
								{
									num2 = 18;
									continue;
								}
								goto IL_0230;
							}
							break;
						case 10:
							if (A_0.ToUpper() == PdfNamedAction.b("\ue986\ue688", num).ToUpper())
							{
								num2 = 21;
								continue;
							}
							goto IL_0136;
						case 11:
							goto IL_0309;
						case 12:
							goto IL_0346;
						case 13:
						{
							string text;
							if (!(text == PdfNamedAction.b("펆\uf188", num)))
							{
								num2 = 16;
								continue;
							}
							num2 = 8;
							continue;
						}
						case 14:
							goto IL_0254;
						case 15:
						{
							string text;
							if (!(text == PdfNamedAction.b("얆ﶈ\ue58a", num)))
							{
								num2 = 20;
								continue;
							}
							pdfCheckBoxWidgetFieldWidget = this as PdfCheckBoxWidgetFieldWidget;
							num2 = 5;
							continue;
						}
						case 16:
							num2 = 17;
							continue;
						case 17:
						{
							string text;
							if (!(text == PdfNamedAction.b("쒆\ue188", num)))
							{
								num2 = 1;
								continue;
							}
							num2 = 7;
							continue;
						}
						case 18:
							num2 = 10;
							continue;
						case 19:
							num2 = 9;
							continue;
						case 20:
							return;
						case 21:
							goto IL_01AD;
						case 22:
							if (base.GetType().Name == PdfNamedAction.b("힆\ued88\ued8a소\ue08e\uf090\uf792\uf094\uf396쮘漢列\uf69e캠\ue1a2키펦\udda8쒪쎬\ue3ae\ud8b0삲솴\uf1b6킸\udeba톼\udbbe", num))
							{
								goto IL_01EB;
							}
							return;
						}
						break;
						IL_01EB:
						num2 = 2;
					}
				}
				IL_0136:
				pdfCheckBoxWidgetFieldWidget.Checked = true;
				return;
				IL_01AD:
				goto IL_0230;
				IL_022E:
				(this as PdfTextBoxFieldWidget).Text = A_0;
				return;
				IL_0230:
				pdfCheckBoxWidgetFieldWidget.Checked = false;
				return;
				IL_0254:
				return;
				IL_0309:
				if (true)
				{
				}
				PdfListBoxWidgetFieldWidget pdfListBoxWidgetFieldWidget = this as PdfListBoxWidgetFieldWidget;
				pdfListBoxWidgetFieldWidget.SelectedValue = A_0;
				return;
				IL_0346:
				PdfComboBoxWidgetFieldWidget pdfComboBoxWidgetFieldWidget = this as PdfComboBoxWidgetFieldWidget;
				pdfComboBoxWidgetFieldWidget.SelectedValue = A_0;
				return;
			}
			}
		}

		// Token: 0x0600026A RID: 618 RVA: 0x000709C8 File Offset: 0x0006F9C8
		internal static bool ᜀ(string A_0)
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
				if (A_0 == null)
				{
					return true;
				}
				break;
			}
			return A_0.Length == 0;
		}

		// Token: 0x0600026B RID: 619 RVA: 0x00070A14 File Offset: 0x0006FA14
		internal string \u171B()
		{
			int num = 18;
			string text;
			for (;;)
			{
				text = null;
				sprᡧ sprᡧ = null;
				int num2 = 10;
				for (;;)
				{
					spr\u1C3E spr_u1C3E;
					string text2;
					string text3;
					switch (num2)
					{
					case 0:
						goto IL_010D;
					case 1:
						goto IL_0297;
					case 2:
						if (sprᡧ != null)
						{
							num2 = 19;
							continue;
						}
						return text;
					case 3:
						if (text != null)
						{
							num2 = 6;
							continue;
						}
						num2 = 4;
						continue;
					case 4:
						text2 = (PdfFieldWidget.ᜀ(spr_u1C3E, this.ᜀ, PdfNamedAction.b("쒏", num), false) as sprᡧ).ᜋ();
						goto IL_039B;
					case 5:
						return text;
					case 6:
						num2 = 17;
						continue;
					case 7:
						goto IL_0231;
					case 8:
						goto IL_010D;
					case 9:
						goto IL_00C7;
					case 10:
						if (!base.Dictionary.ᜆ(PdfNamedAction.b("삏\uf391\ue693\uf395\uf697\uee99", num)))
						{
							num2 = 15;
							continue;
						}
						spr_u1C3E = this.ᜀ.ᜄ(base.Dictionary.ᜈ(PdfNamedAction.b("삏\uf391\ue693\uf395\uf697\uee99", num))) as spr\u1C3E;
						num2 = 0;
						continue;
					case 11:
						num2 = 14;
						continue;
					case 12:
						text3 = string.Format(PdfNamedAction.b("\ueb8fꊑ\ue993뢕\ue397ꮙ\ue19b", num), (PdfFieldWidget.ᜀ(spr_u1C3E, this.ᜀ, PdfNamedAction.b("쒏", num), false) as sprᡧ).ᜋ(), text);
						goto IL_0162;
					case 13:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("쒏", num)))
						{
							num2 = 11;
							continue;
						}
						goto IL_0297;
					case 14:
						if (text != null)
						{
							num2 = 9;
							continue;
						}
						num2 = 23;
						continue;
					case 15:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00C7;
						default:
							if (false)
							{
							}
							sprᡧ = PdfFieldWidget.ᜀ(base.Dictionary, this.ᜀ, PdfNamedAction.b("쒏", num), false) as sprᡧ;
							num2 = 1;
							continue;
						}
						break;
					case 16:
						goto IL_0297;
					case 17:
						text2 = string.Format(PdfNamedAction.b("\ueb8fꊑ\ue993뢕\ue397ꮙ\ue19b", num), (PdfFieldWidget.ᜀ(spr_u1C3E, this.ᜀ, PdfNamedAction.b("쒏", num), false) as sprᡧ).ᜋ(), text);
						goto IL_039B;
					case 18:
						num2 = 13;
						continue;
					case 19:
						text = sprᡧ.ᜋ();
						num2 = 5;
						continue;
					case 20:
						if (!spr_u1C3E.ᜆ(PdfNamedAction.b("삏\uf391\ue693\uf395\uf697\uee99", num)))
						{
							num2 = 18;
							continue;
						}
						num2 = 22;
						continue;
					case 21:
						num2 = 3;
						continue;
					case 22:
						if (spr_u1C3E.ᜆ(PdfNamedAction.b("쒏", num)))
						{
							num2 = 21;
							continue;
						}
						goto IL_0231;
					case 23:
						text3 = (PdfFieldWidget.ᜀ(spr_u1C3E, this.ᜀ, PdfNamedAction.b("쒏", num), false) as sprᡧ).ᜋ();
						goto IL_0162;
					}
					break;
					IL_00C7:
					num2 = 12;
					continue;
					IL_010D:
					num2 = 20;
					continue;
					IL_0162:
					text = text3;
					text += string.Format(PdfNamedAction.b("뺏\ue991꒓\ueb95", num), (PdfFieldWidget.ᜀ(base.Dictionary, this.ᜀ, PdfNamedAction.b("쒏", num), false) as sprᡧ).ᜋ());
					if (true)
					{
					}
					num2 = 16;
					continue;
					IL_0231:
					spr_u1C3E = this.ᜀ.ᜄ(spr_u1C3E.ᜈ(PdfNamedAction.b("삏\uf391\ue693\uf395\uf697\uee99", num))) as spr\u1C3E;
					num2 = 8;
					continue;
					IL_0297:
					num2 = 2;
					continue;
					IL_039B:
					text = text2;
					num2 = 7;
				}
			}
			return text;
		}

		/// <summary>
		/// Form field identifier
		/// </summary>
		// Token: 0x04000488 RID: 1160
		public int ObjectID;

		// Token: 0x04000489 RID: 1161
		private new spr\u202B ᜀ;

		// Token: 0x0400048A RID: 1162
		private bool ᜁ;

		// Token: 0x0400048B RID: 1163
		private int ᜂ;

		// Token: 0x0400048C RID: 1164
		private string ᜃ;

		// Token: 0x0400048D RID: 1165
		private PdfPageBase ᜄ;

		// Token: 0x0400048E RID: 1166
		private PdfFormWidget ᜅ;

		// Token: 0x0400048F RID: 1167
		private PdfFieldWidget.ᜀ ᜆ;

		// Token: 0x02000066 RID: 102
		// (Invoke) Token: 0x0600028F RID: 655
		internal new delegate void ᜀ(string A_0);
	}
}
