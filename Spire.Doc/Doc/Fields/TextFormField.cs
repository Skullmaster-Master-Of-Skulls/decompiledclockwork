using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Interface;
using Spire.Layouting;

namespace Spire.Doc.Fields
{
	// Token: 0x02000522 RID: 1314
	public class TextFormField : FormField, spr\u2297
	{
		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x17000519 RID: 1305
		// (get) Token: 0x060044F1 RID: 17649 RVA: 0x00404A64 File Offset: 0x00403A64
		public override DocumentObjectType DocumentObjectType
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
				return DocumentObjectType.TextFormField;
			}
		}

		/// <summary>
		/// Get/sets text form field type.
		/// </summary>
		// Token: 0x1700051A RID: 1306
		// (get) Token: 0x060044F2 RID: 17650 RVA: 0x00404AA4 File Offset: 0x00403AA4
		// (set) Token: 0x060044F3 RID: 17651 RVA: 0x00404AE8 File Offset: 0x00403AE8
		public TextFormFieldType TextFieldType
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

		/// <summary>
		/// Gets or sets string text format (text, date/time, number) directly.
		/// </summary>
		// Token: 0x1700051B RID: 1307
		// (get) Token: 0x060044F4 RID: 17652 RVA: 0x00404B2C File Offset: 0x00403B2C
		// (set) Token: 0x060044F5 RID: 17653 RVA: 0x00404B70 File Offset: 0x00403B70
		public string StringFormat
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Gets or sets default text for text form field.
		/// </summary>
		// Token: 0x1700051C RID: 1308
		// (get) Token: 0x060044F6 RID: 17654 RVA: 0x00404BB4 File Offset: 0x00403BB4
		// (set) Token: 0x060044F7 RID: 17655 RVA: 0x00404BF8 File Offset: 0x00403BF8
		public string DefaultText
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
		/// Gets or sets maximum text length.
		/// </summary>
		// Token: 0x1700051D RID: 1309
		// (get) Token: 0x060044F8 RID: 17656 RVA: 0x00404C3C File Offset: 0x00403C3C
		// (set) Token: 0x060044F9 RID: 17657 RVA: 0x00404C80 File Offset: 0x00403C80
		public int MaximumLength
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
				int num = 5;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						if (value != 0)
						{
							goto IL_008E;
						}
						goto IL_009B;
					case 2:
						goto IL_0099;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008E;
						default:
							if (false)
							{
							}
							num2 = 1;
							continue;
						}
						break;
					}
					if (true)
					{
					}
					if (value < this.ᜂ.Length)
					{
						num2 = 3;
						continue;
					}
					goto IL_009B;
					IL_008E:
					num2 = 2;
				}
				IL_0099:
				throw new ArgumentOutOfRangeException(ClipboardData.b("♪౬ᝮᡰṲt\u1a76㕸Ṻ፼\u187e\uf580\ueb82ꖄ\uee86愈ꮊ\ue18c\ue08e\ue690\uf692\ue794랖\ued98\uf39aﲜ\uf19e膠삢키햦\udba8캪쎬\udbae醰잲킴쾶춸鮺톼\udabe꿀꓂뇄꿆", num));
				IL_009B:
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets or sets form field text range;
		/// </summary>
		// Token: 0x1700051E RID: 1310
		// (get) Token: 0x060044FA RID: 17658 RVA: 0x00404D30 File Offset: 0x00403D30
		// (set) Token: 0x060044FB RID: 17659 RVA: 0x00404D74 File Offset: 0x00403D74
		public TextRange TextRange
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
				return this.ᜅ;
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
				this.ᜅ = value;
			}
		}

		// Token: 0x1700051F RID: 1311
		// (get) Token: 0x060044FC RID: 17660 RVA: 0x00404DB8 File Offset: 0x00403DB8
		// (set) Token: 0x060044FD RID: 17661 RVA: 0x00404E00 File Offset: 0x00403E00
		public override string Text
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
				return this.ᜅ.Text;
			}
			set
			{
				int num = 1;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00AE;
					case 2:
						num2 = 3;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_005D;
						default:
							if (false)
							{
							}
							if (string.IsNullOrEmpty(value))
							{
								num2 = 0;
								continue;
							}
							goto IL_00D0;
						}
						break;
					case 4:
						if (base.FormFieldType == FormFieldType.TextInput)
						{
							num2 = 2;
							continue;
						}
						goto IL_00D0;
					case 5:
						num2 = 4;
						continue;
					}
					if (base.Document.ᜇ)
					{
						goto IL_00D0;
					}
					if (true)
					{
					}
					num2 = 5;
				}
				IL_005D:
				this.ᜅ.Text = ClipboardData.b("敆歈楊潌济", num);
				return;
				IL_00AE:
				goto IL_005D;
				IL_00D0:
				this.ᜅ.Text = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.Fields.TextFormField" /> class.
		/// </summary>
		/// <param name="doc"></param>
		// Token: 0x060044FE RID: 17662 RVA: 0x00404EEC File Offset: 0x00403EEC
		public TextFormField(IDocument doc)
			: base(doc)
		{
			this.m_curFormFieldType = FormFieldType.TextInput;
			this.m_paraItemType = ParagraphItemType.TextFormField;
			base.Type = FieldType.FieldFormTextInput;
			base.Params = 128;
			this.ᜂ = string.Empty;
			this.ᜅ = new TextRange(doc);
			this.ᜄ = string.Empty;
		}

		// Token: 0x060044FF RID: 17663 RVA: 0x00404F44 File Offset: 0x00403F44
		protected override object CloneImpl()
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
			return (TextFormField)base.CloneImpl();
		}

		// Token: 0x06004500 RID: 17664 RVA: 0x00404F8C File Offset: 0x00403F8C
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 5;
			for (;;)
			{
				IL_0067:
				base.ReadXmlAttributes(reader);
				int num2 = 8;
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
						switch (num2)
						{
						case 0:
							return;
						case 1:
							goto IL_00C6;
						case 2:
							if (reader.HasAttribute(ClipboardData.b("㽪\u086cᝮհ❲\u0c74ݶᱸ", num)))
							{
								num2 = 9;
								continue;
							}
							return;
						case 3:
							this.ᜃ = reader.ReadInt(ClipboardData.b("♪౬ᝮ㵰ᙲ᭴ၶ൸፺", num));
							num2 = 6;
							continue;
						case 4:
							this.ᜂ = reader.ReadString(ClipboardData.b("⽪\u086c८ၰٲᥴͶ\u2d78Ṻռ\u0b7e", num));
							num2 = 1;
							continue;
						case 5:
							if (reader.HasAttribute(ClipboardData.b("㡪ᥬᵮᡰᵲቴ⍶ᱸͺॼ㥾\uee80\uf182\ue884\ue686ﶈ", num)))
							{
								if (true)
								{
								}
								num2 = 10;
								continue;
							}
							goto IL_0193;
						case 6:
							goto IL_00FF;
						case 7:
							goto IL_00C1;
						case 8:
							if (reader.HasAttribute(ClipboardData.b("♪౬ᝮ㵰ᙲ᭴ၶ൸፺", num)))
							{
								num2 = 3;
								continue;
							}
							goto IL_00FF;
						case 9:
							this.ᜁ = (TextFormFieldType)reader.ReadEnum(ClipboardData.b("㽪\u086cᝮհ❲\u0c74ݶᱸ", num), typeof(TextFormFieldType));
							num2 = 0;
							continue;
						case 10:
							this.ᜄ = reader.ReadString(ClipboardData.b("㡪ᥬᵮᡰᵲቴ⍶ᱸͺॼ㥾\uee80\uf182\ue884\ue686ﶈ", num));
							num2 = 7;
							continue;
						case 11:
							if (reader.HasAttribute(ClipboardData.b("⽪\u086c८ၰٲᥴͶ\u2d78Ṻռ\u0b7e", num)))
							{
								num2 = 4;
								continue;
							}
							goto IL_00C6;
						}
						goto IL_0067;
						IL_00C6:
						num2 = 5;
						continue;
						IL_00FF:
						num2 = 11;
						continue;
					}
					IL_0193:
					num2 = 2;
					continue;
					IL_00C1:
					goto IL_0193;
				}
			}
		}

		// Token: 0x06004501 RID: 17665 RVA: 0x00405188 File Offset: 0x00404188
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 11;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			base.WriteXmlAttributes(writer);
			writer.WriteValue(ClipboardData.b("㱰ቲ൴㭶ᱸᕺ\u1a7c\u0b7e\ue980", num), this.ᜃ);
			writer.WriteValue(ClipboardData.b("㕰ᙲ፴ᙶ౸\u177aॼ⭾\ue480ﮂ\uf184", num), this.ᜂ);
			writer.WriteValue(ClipboardData.b("≰ݲݴṶ\u1778ᱺ⥼\u1a7e呂\uf782쎄\ue886ﮈ\ue68a\uec8cﮎ", num), this.ᜄ);
			writer.WriteValue(ClipboardData.b("╰ᙲ൴Ͷ\u2d78ɺർ\u1a7e", num), (int)this.ᜁ);
		}

		// Token: 0x06004502 RID: 17666 RVA: 0x0040523C File Offset: 0x0040423C
		protected override void InitXDLSHolder()
		{
			int num = 8;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.XDLSHolder.AddElement(ClipboardData.b("\u1a6dᕯ\u0a71s孵\u0a77᭹ቻ\u197d\ue57f", num), this.ᜅ);
		}

		// Token: 0x06004503 RID: 17667 RVA: 0x004052A0 File Offset: 0x004042A0
		SizeF spr\u2297.Measure(spr\u19E0 dc)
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
			return dc.ᜀ(this.TextRange, this.TextRange.Text);
		}

		// Token: 0x06004504 RID: 17668 RVA: 0x004052F4 File Offset: 0x004042F4
		protected override void CreateLayoutInfo()
		{
			int num = 16;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			this.ᜀ = ((this.Text == ClipboardData.b("罵", num)) ? new TextRange.ᜀ(this) : new spr\u22A8(ChildrenLayoutDirection.Horizontal));
		}

		// Token: 0x17000520 RID: 1312
		// (get) Token: 0x06004505 RID: 17669 RVA: 0x0040536C File Offset: 0x0040436C
		spr\u1D30 spr\u1AB8.LayoutInfo
		{
			get
			{
				int num = 2;
				for (;;)
				{
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						this.CreateLayoutInfo();
						num = 1;
						continue;
					case 1:
						goto IL_0050;
					}
					goto IL_0024;
					IL_002C:
					num = 0;
					continue;
					IL_0024:
					if (this.ᜀ == null)
					{
						goto IL_002C;
					}
					IL_0050:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002C;
					default:
						goto IL_0066;
					}
				}
				IL_0066:
				if (false)
				{
				}
				return this.ᜀ;
			}
		}

		// Token: 0x06004506 RID: 17670 RVA: 0x004053EC File Offset: 0x004043EC
		void spr\u1AB8.Draw(spr\u19E0 dc, sprᦰ ltWidget)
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
			dc.ᜀ(this.TextRange, ltWidget, this.TextRange.Text);
		}

		// Token: 0x04003622 RID: 13858
		private bool \u2609\u009C\u0095\u00AB;

		// Token: 0x04003623 RID: 13859
		internal new const string ᜀ = "\u2002\u2002\u2002\u2002\u2002";

		// Token: 0x04003624 RID: 13860
		private bool \u2593\u0091\u0084\u00AC;

		// Token: 0x04003625 RID: 13861
		private new TextFormFieldType ᜁ;

		// Token: 0x04003626 RID: 13862
		private bool \u25D8\u0090\u008B\u00AD;

		// Token: 0x04003627 RID: 13863
		private string ᜂ;

		// Token: 0x04003628 RID: 13864
		private new int ᜃ;

		// Token: 0x04003629 RID: 13865
		private long[] \u2593\u008D\u0095\u008C;

		// Token: 0x0400362A RID: 13866
		private new string ᜄ;

		// Token: 0x0400362B RID: 13867
		private TextRange ᜅ;
	}
}
