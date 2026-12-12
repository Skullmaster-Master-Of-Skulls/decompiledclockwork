using System;
using System.Drawing;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Interface;
using Spire.Layouting;

namespace Spire.Doc.Fields
{
	// Token: 0x0200051D RID: 1309
	public class CheckBoxFormField : FormField, spr\u2297
	{
		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06004443 RID: 17475 RVA: 0x003FBAB4 File Offset: 0x003FAAB4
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
				return DocumentObjectType.CheckBox;
			}
		}

		/// <summary>
		/// Gets or sets size of checkbox.
		/// </summary>
		// Token: 0x170004E4 RID: 1252
		// (get) Token: 0x06004444 RID: 17476 RVA: 0x003FBAF4 File Offset: 0x003FAAF4
		// (set) Token: 0x06004445 RID: 17477 RVA: 0x003FBB38 File Offset: 0x003FAB38
		public int CheckBoxSize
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

		/// <summary>
		/// Gets or sets default checkbox value.
		/// </summary>
		// Token: 0x170004E5 RID: 1253
		// (get) Token: 0x06004446 RID: 17478 RVA: 0x003FBB7C File Offset: 0x003FAB7C
		// (set) Token: 0x06004447 RID: 17479 RVA: 0x003FBBC0 File Offset: 0x003FABC0
		public bool DefaultCheckBoxValue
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
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets Checked property.
		/// </summary>
		// Token: 0x170004E6 RID: 1254
		// (get) Token: 0x06004448 RID: 17480 RVA: 0x003FBC04 File Offset: 0x003FAC04
		// (set) Token: 0x06004449 RID: 17481 RVA: 0x003FBCD0 File Offset: 0x003FACD0
		public bool Checked
		{
			get
			{
				int num = 17;
				for (;;)
				{
					int num2 = base.InnerValue;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							num3 = 1;
							continue;
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00AA;
							default:
								if (false)
								{
								}
								if (num2 != 25)
								{
									num3 = 4;
									continue;
								}
								goto IL_0098;
							}
							break;
						case 2:
							goto IL_00AA;
						case 3:
							switch (num2)
							{
							case 0:
								return false;
							case 1:
								return true;
							default:
								if (true)
								{
								}
								num3 = 0;
								continue;
							}
							break;
						case 4:
							num3 = 2;
							continue;
						}
						break;
					}
				}
				return true;
				IL_0098:
				return this.ᜁ;
				IL_00AA:
				throw new ArgumentException(ClipboardData.b("≶\u1778ࡺࡼ\u0f7e\uf180\uec82\uf784\uf386\uec88\uef8a권\uec8e戀\uf692\uf694ﲖﮘ\uf49a\ue59c뾞잠쪢삤쮦춨讪\udbac캮\uddb0욲킴鞶\udfb8풺좼톾ꗀ\uedc2", num));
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
				base.InnerValue = (value ? 1 : 0);
			}
		}

		/// <summary>
		/// Gets or sets check box size type.
		/// </summary>
		// Token: 0x170004E7 RID: 1255
		// (get) Token: 0x0600444A RID: 17482 RVA: 0x003FBD1C File Offset: 0x003FAD1C
		// (set) Token: 0x0600444B RID: 17483 RVA: 0x003FBD70 File Offset: 0x003FAD70
		public CheckBoxSizeType SizeType
		{
			get
			{
				if ((base.Params & 1024) != 1024)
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
						break;
					}
					return CheckBoxSizeType.Auto;
				}
				return CheckBoxSizeType.Exactly;
			}
			set
			{
				this.ᜂ = value;
				if (value == CheckBoxSizeType.Exactly)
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
						base.Params = (int)((short)spr\u23F8.ᜀ(base.Params, 1024, 10, 1));
						return;
					}
				}
				base.Params = (int)((short)spr\u23F8.ᜀ(base.Params, 1024, 10, 0));
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.Fields.CheckBoxFormField" /> class.
		/// </summary>
		/// <param name="doc"></param>
		// Token: 0x0600444C RID: 17484 RVA: 0x003FBDF0 File Offset: 0x003FADF0
		public CheckBoxFormField(IDocument doc)
			: base(doc)
		{
			this.m_curFormFieldType = FormFieldType.CheckBox;
			this.m_paraItemType = ParagraphItemType.CheckBox;
			base.Type = FieldType.FieldFormCheckBox;
			base.Params = 229;
			this.ᜀ = 20;
		}

		// Token: 0x0600444D RID: 17485 RVA: 0x003FBE30 File Offset: 0x003FAE30
		protected override object CloneImpl()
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
			return (CheckBoxFormField)base.CloneImpl();
		}

		// Token: 0x0600444E RID: 17486 RVA: 0x003FBE78 File Offset: 0x003FAE78
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 13;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00AC:
				num2 = 5;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				goto IL_0059;
			}
			for (;;)
			{
				IL_002F:
				switch (num2)
				{
				case 0:
					return;
				case 1:
					this.ᜀ = (int)reader.ReadShort(ClipboardData.b("ひᵴቶ\u1a78ၺ㽼ၾ呂킂\uec84ﶆ\uec88", num));
					num2 = 7;
					continue;
				case 2:
					if (reader.HasAttribute(ClipboardData.b("ひᵴቶ\u1a78ၺ㽼ၾ呂킂\uec84ﶆ\uec88", num)))
					{
						num2 = 1;
						continue;
					}
					goto IL_013D;
				case 3:
					this.ᜁ = reader.ReadBoolean(ClipboardData.b("㝲\u1074ᅶᡸ\u0e7aᅼ\u0b7e슀\ueb82\ue084\ue486\ue288즊\ue28c\uf78e자\uf292璉\ue296ﲘ", num));
					num2 = 4;
					continue;
				case 4:
					goto IL_008B;
				case 5:
					this.SizeType = (CheckBoxSizeType)reader.ReadEnum(ClipboardData.b("ひᵴቶ\u1a78ၺ㽼ၾ呂킂\uec84ﶆ\uec88\udf8a\uf48cﾎ\uf490", num), typeof(CheckBoxSizeType));
					num2 = 0;
					continue;
				case 6:
					goto IL_0093;
				case 7:
					goto IL_013D;
				case 8:
					if (reader.HasAttribute(ClipboardData.b("㝲\u1074ᅶᡸ\u0e7aᅼ\u0b7e슀\ueb82\ue084\ue486\ue288즊\ue28c\uf78e자\uf292璉\ue296ﲘ", num)))
					{
						num2 = 3;
						continue;
					}
					goto IL_008B;
				}
				goto IL_0059;
				IL_008B:
				num2 = 6;
				continue;
				IL_013D:
				num2 = 8;
			}
			IL_0093:
			if (reader.HasAttribute(ClipboardData.b("ひᵴቶ\u1a78ၺ㽼ၾ呂킂\uec84ﶆ\uec88\udf8a\uf48cﾎ\uf490", num)))
			{
				goto IL_00AC;
			}
			return;
			IL_0059:
			base.ReadXmlAttributes(reader);
			num2 = 2;
			goto IL_002F;
		}

		// Token: 0x0600444F RID: 17487 RVA: 0x003FC000 File Offset: 0x003FB000
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 14;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			base.WriteXmlAttributes(writer);
			writer.WriteValue(ClipboardData.b("㝳ṵᵷ\u1979\u177b㱽\uef7f嬨힃\uef85\uf287\uef89", num), this.ᜀ);
			writer.WriteValue(ClipboardData.b("㝳ṵᵷ\u1979\u177b㱽\uef7f嬨힃\uef85\uf287\uef89\ud88b\uf78d\ue08f\uf791", num), this.SizeType);
			writer.WriteValue(ClipboardData.b("び፵ṷ᭹ॻች\uf47f솁\uec83\ue385\ueb87\ue189캋\ue18d\ue88f쒑\uf593歹\ued97ﾙ", num), this.ᜁ);
		}

		// Token: 0x06004450 RID: 17488 RVA: 0x003FC0A0 File Offset: 0x003FB0A0
		protected override void CreateLayoutInfo()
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
			this.ᜀ = new spr\u22A8(ChildrenLayoutDirection.Horizontal);
		}

		// Token: 0x06004451 RID: 17489 RVA: 0x003FC0E8 File Offset: 0x003FB0E8
		SizeF spr\u2297.Measure(spr\u19E0 dc)
		{
			if (this.ᜂ != CheckBoxSizeType.Auto)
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
					return new SizeF((float)this.ᜀ, (float)this.ᜀ);
				}
			}
			float fontSize = this.CharacterFormat.FontSize;
			return new SizeF(fontSize, fontSize);
		}

		// Token: 0x170004E8 RID: 1256
		// (get) Token: 0x06004452 RID: 17490 RVA: 0x003FC158 File Offset: 0x003FB158
		spr\u1D30 spr\u1AB8.LayoutInfo
		{
			get
			{
				for (;;)
				{
					IL_0000:
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 1:
							goto IL_0060;
						case 2:
							this.CreateLayoutInfo();
							num = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (this.ᜀ != null)
							{
								goto IL_0062;
							}
							num = 2;
							break;
						}
					}
				}
				IL_0060:
				IL_0062:
				return this.ᜀ;
			}
		}

		// Token: 0x06004453 RID: 17491 RVA: 0x003FC1D8 File Offset: 0x003FB1D8
		void spr\u1AB8.Draw(spr\u19E0 dc, sprᦰ ltWidget)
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
			dc.ᜀ(this, ltWidget);
		}

		// Token: 0x040035E1 RID: 13793
		private long \u2609\u0096\u0086\u0083;

		// Token: 0x040035E2 RID: 13794
		private new int ᜀ;

		// Token: 0x040035E3 RID: 13795
		private string[] \u2609\u0088\u008B\u009D;

		// Token: 0x040035E4 RID: 13796
		private bool \u2593\u00A1\u00AF\u0085;

		// Token: 0x040035E5 RID: 13797
		private new bool ᜁ;

		// Token: 0x040035E6 RID: 13798
		private CheckBoxSizeType ᜂ;
	}
}
