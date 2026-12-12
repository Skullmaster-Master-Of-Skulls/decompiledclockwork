using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Spire.CompoundFile.Doc;
using Spire.Doc.Collections;
using Spire.Doc.Documents;
using Spire.Doc.Interface;

namespace Spire.Doc.Fields
{
	// Token: 0x0200051F RID: 1311
	public class MergeField : Field, IMergeField
	{
		/// <summary>
		/// Gets the type of the document object.
		/// </summary>
		/// <value>The type of the document object.</value>
		// Token: 0x17000505 RID: 1285
		// (get) Token: 0x060044B7 RID: 17591 RVA: 0x00401B30 File Offset: 0x00400B30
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
				return DocumentObjectType.MergeField;
			}
		}

		/// <summary>
		/// Returns or setsfield name
		/// </summary>
		// Token: 0x17000506 RID: 1286
		// (get) Token: 0x060044B8 RID: 17592 RVA: 0x00401B70 File Offset: 0x00400B70
		// (set) Token: 0x060044B9 RID: 17593 RVA: 0x00401BB4 File Offset: 0x00400BB4
		public string FieldName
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
				return this.m_fieldName;
			}
			set
			{
				int num = 14;
				switch (0)
				{
				default:
				{
					int num2 = 2;
					for (;;)
					{
						string[] array;
						switch (num2)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D8;
							default:
								if (false)
								{
								}
								array = value.Split(new char[] { ':' }, StringSplitOptions.RemoveEmptyEntries);
								num2 = 6;
								continue;
							}
							break;
						case 1:
							if (true)
							{
							}
							if (this.Text == string.Empty)
							{
								num2 = 11;
								continue;
							}
							return;
						case 3:
							num2 = 1;
							continue;
						case 4:
							goto IL_00AE;
						case 5:
							goto IL_00D8;
						case 6:
							if (array.Length > 1)
							{
								num2 = 5;
								continue;
							}
							goto IL_00AE;
						case 7:
							num2 = 8;
							continue;
						case 8:
							if (!base.Document.ᜈ)
							{
								num2 = 3;
								continue;
							}
							return;
						case 9:
							if (!base.Document.ᜇ)
							{
								num2 = 7;
								continue;
							}
							return;
						case 10:
							return;
						case 11:
						{
							char c = '«';
							char c2 = '»';
							this.Text = c + value + c2;
							num2 = 10;
							continue;
						}
						case 12:
							goto IL_00AE;
						}
						if (value.Contains(ClipboardData.b("乳", num)))
						{
							num2 = 0;
							continue;
						}
						this.m_fieldName = value;
						num2 = 4;
						continue;
						IL_00AE:
						num2 = 9;
						continue;
						IL_00D8:
						this.ᜃ = array[0];
						this.m_fieldName = array[1];
						num2 = 12;
					}
					return;
				}
				}
			}
		}

		// Token: 0x17000507 RID: 1287
		// (get) Token: 0x060044BA RID: 17594 RVA: 0x00401DA0 File Offset: 0x00400DA0
		// (set) Token: 0x060044BB RID: 17595 RVA: 0x00401DE4 File Offset: 0x00400DE4
		public override string Text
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
				return base.Text;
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
				base.Text = value;
			}
		}

		/// <summary>
		/// Returns or setsthe text before merge field
		/// </summary>
		// Token: 0x17000508 RID: 1288
		// (get) Token: 0x060044BC RID: 17596 RVA: 0x00401E28 File Offset: 0x00400E28
		// (set) Token: 0x060044BD RID: 17597 RVA: 0x00401E6C File Offset: 0x00400E6C
		public string TextBefore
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
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		/// <summary>
		/// Returns or setsthe text after merge field
		/// </summary>
		// Token: 0x17000509 RID: 1289
		// (get) Token: 0x060044BE RID: 17598 RVA: 0x00401EB0 File Offset: 0x00400EB0
		// (set) Token: 0x060044BF RID: 17599 RVA: 0x00401EF4 File Offset: 0x00400EF4
		public string TextAfter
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
		/// Gets the prefix of merge field.
		/// </summary>
		// Token: 0x1700050A RID: 1290
		// (get) Token: 0x060044C0 RID: 17600 RVA: 0x00401F38 File Offset: 0x00400F38
		// (set) Token: 0x060044C1 RID: 17601 RVA: 0x00401F7C File Offset: 0x00400F7C
		public string Prefix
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
				return this.ᜃ;
			}
			internal set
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets the number format.
		/// </summary>
		// Token: 0x1700050B RID: 1291
		// (get) Token: 0x060044C2 RID: 17602 RVA: 0x00401FC0 File Offset: 0x00400FC0
		public string NumberFormat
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
				return this.ᜄ;
			}
		}

		/// <summary>
		/// Gets the date format.
		/// </summary>
		// Token: 0x1700050C RID: 1292
		// (get) Token: 0x060044C3 RID: 17603 RVA: 0x00402004 File Offset: 0x00401004
		public string DateFormat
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
		}

		/// <summary>
		/// Gets the text items.
		/// </summary>
		/// <value>The text items.</value>
		// Token: 0x1700050D RID: 1293
		// (get) Token: 0x060044C4 RID: 17604 RVA: 0x00402048 File Offset: 0x00401048
		public ParagraphItemCollection TextItems
		{
			get
			{
				for (;;)
				{
					IL_0000:
					int num = 2;
					for (;;)
					{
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
							switch (num)
							{
							case 0:
								this.ᜆ = new ParagraphItemCollection(base.Document);
								this.ᜆ.ᜀ(this);
								num = 1;
								continue;
							case 1:
								goto IL_0081;
							}
							if (this.ᜆ != null)
							{
								goto IL_0083;
							}
							num = 0;
							break;
						}
					}
				}
				IL_0081:
				IL_0083:
				return this.ᜆ;
			}
		}

		// Token: 0x1700050E RID: 1294
		// (get) Token: 0x060044C5 RID: 17605 RVA: 0x004020E0 File Offset: 0x004010E0
		// (set) Token: 0x060044C6 RID: 17606 RVA: 0x00402124 File Offset: 0x00401124
		internal string Domain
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
				if (true)
				{
				}
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				this.ᜇ = value;
			}
		}

		/// <summary>
		/// Initializes a new instance of the <see cref="T:Spire.Doc.Fields.MergeField" /> class.
		/// </summary>
		/// <param name="doc">The document</param>
		// Token: 0x060044C7 RID: 17607 RVA: 0x00402168 File Offset: 0x00401168
		public MergeField(IDocument doc)
			: base(doc)
		{
			this.m_paraItemType = ParagraphItemType.MergeField;
			this.ᜆ = new ParagraphItemCollection(doc as Document);
			this.ᜆ.ᜀ(this);
		}

		// Token: 0x060044C8 RID: 17608 RVA: 0x004021E4 File Offset: 0x004011E4
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 15;
			for (;;)
			{
				base.ReadXmlAttributes(reader);
				this.m_fieldName = reader.ReadString(ClipboardData.b("㍴Ṷᱸ\u177a\u197cㅾ\ue080\uee82\ue084", num));
				int num2 = 6;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.ᜄ = reader.ReadString(ClipboardData.b("㭴ɶᑸ\u197a\u187cൾ잀\uec82\uf784\uea86\ue888ﾊ", num));
						num2 = 9;
						continue;
					case 1:
						if (reader.HasAttribute(ClipboardData.b("㑴ᅶ൸Ṻ\u0f7c⭾\ue480ﮂ\uf184", num)))
						{
							num2 = 3;
							continue;
						}
						goto IL_01FA;
					case 2:
						goto IL_012B;
					case 3:
						this.ᜁ = reader.ReadString(ClipboardData.b("㑴ᅶ൸Ṻ\u0f7c⭾\ue480ﮂ\uf184", num));
						num2 = 13;
						continue;
					case 4:
						goto IL_0097;
					case 5:
						if (reader.HasAttribute(ClipboardData.b("㭴ɶᑸ\u197a\u187cൾ잀\uec82\uf784\uea86\ue888ﾊ", num)))
						{
							num2 = 0;
							continue;
						}
						goto IL_0186;
					case 6:
						if (reader.HasAttribute(ClipboardData.b("㝴ቶὸᑺ\u0f7c\u1a7e햀\ue682ﶄ\uf386", num)))
						{
							num2 = 4;
							continue;
						}
						goto IL_00F7;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0097;
						default:
							if (false)
							{
							}
							this.ᜅ = reader.ReadString(ClipboardData.b("ㅴᙶ൸Ṻ㭼ၾ\uf380\uee82\ue484\uf386", num));
							num2 = 2;
							continue;
						}
						break;
					case 8:
						if (reader.HasAttribute(ClipboardData.b("╴նᱸᵺᑼݾ", num)))
						{
							num2 = 14;
							continue;
						}
						return;
					case 9:
						goto IL_0186;
					case 10:
						return;
					case 11:
						if (reader.HasAttribute(ClipboardData.b("ㅴᙶ൸Ṻ㭼ၾ\uf380\uee82\ue484\uf386", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_012B;
					case 12:
						goto IL_00F7;
					case 13:
						goto IL_01FA;
					case 14:
						this.ᜃ = reader.ReadString(ClipboardData.b("╴նᱸᵺᑼݾ", num));
						num2 = 10;
						continue;
					}
					break;
					IL_0097:
					this.ᜀ = reader.ReadString(ClipboardData.b("㝴ቶὸᑺ\u0f7c\u1a7e햀\ue682ﶄ\uf386", num));
					num2 = 12;
					continue;
					IL_00F7:
					num2 = 1;
					continue;
					IL_012B:
					num2 = 8;
					continue;
					IL_0186:
					num2 = 11;
					continue;
					IL_01FA:
					if (true)
					{
					}
					num2 = 5;
				}
			}
		}

		// Token: 0x060044C9 RID: 17609 RVA: 0x00402450 File Offset: 0x00401450
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 5;
			for (;;)
			{
				base.WriteXmlAttributes(writer);
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return;
					case 1:
						if (this.FieldName != string.Empty)
						{
							num2 = 7;
							continue;
						}
						goto IL_00E1;
					case 2:
						goto IL_00B4;
					case 3:
						if (true)
						{
						}
						if (this.ᜀ != string.Empty)
						{
							num2 = 8;
							continue;
						}
						goto IL_023C;
					case 4:
						goto IL_0119;
					case 5:
						goto IL_023C;
					case 6:
						writer.WriteValue(ClipboardData.b("⽪౬\u1b6eᑰ㕲\u1a74նᑸ\u1a7aॼ", num), this.DateFormat);
						num2 = 4;
						continue;
					case 7:
						writer.WriteValue(ClipboardData.b("\u2d6aѬ੮ᵰ\u1772㭴ᙶᑸṺ", num), this.FieldName);
						num2 = 10;
						continue;
					case 8:
						writer.WriteValue(ClipboardData.b("⥪\u086c८ṰŲ\u1074⍶ᱸͺॼ", num), this.TextBefore);
						num2 = 5;
						continue;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01B1;
						default:
							if (false)
							{
							}
							writer.WriteValue(ClipboardData.b("⩪୬\u1b6eᑰŲⅴቶŸ\u0f7a", num), this.TextAfter);
							num2 = 2;
							continue;
						}
						break;
					case 10:
						goto IL_00E1;
					case 11:
						if (this.ᜅ != string.Empty)
						{
							num2 = 6;
							continue;
						}
						goto IL_0119;
					case 12:
						goto IL_0087;
					case 13:
						if (this.ᜄ != string.Empty)
						{
							num2 = 15;
							continue;
						}
						goto IL_0087;
					case 14:
						writer.WriteValue(ClipboardData.b("㭪Ὤ੮ᝰ\u1a72൴", num), this.ᜃ);
						goto IL_01B1;
					case 15:
						writer.WriteValue(ClipboardData.b("╪ᡬɮ፰ᙲݴㅶᙸॺၼṾ\uf580", num), this.NumberFormat);
						num2 = 12;
						continue;
					case 16:
						if (this.ᜃ != string.Empty)
						{
							num2 = 14;
							continue;
						}
						return;
					case 17:
						if (this.ᜁ != string.Empty)
						{
							num2 = 9;
							continue;
						}
						goto IL_00B4;
					}
					break;
					IL_0087:
					num2 = 11;
					continue;
					IL_00B4:
					num2 = 13;
					continue;
					IL_00E1:
					num2 = 3;
					continue;
					IL_0119:
					num2 = 16;
					continue;
					IL_01B1:
					num2 = 0;
					continue;
					IL_023C:
					num2 = 17;
				}
			}
		}

		// Token: 0x060044CA RID: 17610 RVA: 0x004026F0 File Offset: 0x004016F0
		protected internal override void ParseFieldCode(string fieldCode)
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
			base.Code = fieldCode;
			this.UpdateFieldCode(fieldCode);
		}

		// Token: 0x060044CB RID: 17611 RVA: 0x0040273C File Offset: 0x0040173C
		protected internal override void UpdateFieldCode(string fieldCode)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				string[] array2;
				for (;;)
				{
					bool flag = true;
					string text = this.ᜁ(fieldCode);
					char[] array = new char[] { '\\' };
					array2 = text.Split(array);
					int num2 = 1;
					int num3 = 12;
					for (;;)
					{
						string text2;
						switch (num3)
						{
						case 0:
							goto IL_019D;
						case 1:
							num3 = 4;
							continue;
						case 2:
						{
							char c;
							if (c != 'm')
							{
								num3 = 11;
								continue;
							}
							goto IL_0311;
						}
						case 3:
						{
							char c;
							if (c <= 'V')
							{
								num3 = 35;
								continue;
							}
							num3 = 22;
							continue;
						}
						case 4:
							goto IL_0149;
						case 5:
						{
							string text3;
							text2 = MergeField.ᜂ(text3);
							char c2 = text3[0];
							char c = c2;
							num3 = 3;
							continue;
						}
						case 6:
							goto IL_019D;
						case 7:
							num3 = 28;
							continue;
						case 8:
						{
							char c;
							if (c <= 'F')
							{
								num3 = 7;
								continue;
							}
							num3 = 10;
							continue;
						}
						case 9:
							num3 = 29;
							continue;
						case 10:
						{
							char c;
							if (c != 'M')
							{
								num3 = 21;
								continue;
							}
							goto IL_0311;
						}
						case 11:
							num3 = 34;
							continue;
						case 12:
							goto IL_0224;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_019B;
							default:
							{
								if (false)
								{
								}
								char c;
								if (c != 'V')
								{
									num3 = 30;
									continue;
								}
								goto IL_0311;
							}
							}
							break;
						case 14:
						{
							char c;
							if (c != 'f')
							{
								num3 = 24;
								continue;
							}
							goto IL_03F0;
						}
						case 15:
							goto IL_0149;
						case 16:
							num3 = 36;
							continue;
						case 17:
							num3 = 25;
							continue;
						case 18:
							goto IL_0224;
						case 19:
							goto IL_0149;
						case 20:
						{
							string[] array3;
							(array3 = array2)[0] = array3[0] + ClipboardData.b("乭Ɐ", num) + array2[num2];
							num3 = 6;
							continue;
						}
						case 21:
							num3 = 13;
							continue;
						case 22:
						{
							char c;
							if (c <= 'f')
							{
								num3 = 16;
								continue;
							}
							num3 = 2;
							continue;
						}
						case 23:
							goto IL_019D;
						case 24:
							num3 = 19;
							continue;
						case 25:
							goto IL_019B;
						case 26:
							goto IL_019D;
						case 27:
							goto IL_0246;
						case 28:
						{
							char c;
							if (c != 'B')
							{
								num3 = 9;
								continue;
							}
							goto IL_00F2;
						}
						case 29:
						{
							if (true)
							{
							}
							char c;
							if (c != 'F')
							{
								num3 = 1;
								continue;
							}
							goto IL_03F0;
						}
						case 30:
							num3 = 15;
							continue;
						case 31:
						{
							if (num2 >= array2.Length)
							{
								num3 = 27;
								continue;
							}
							string text3 = array2[num2];
							num3 = 37;
							continue;
						}
						case 32:
							num3 = 14;
							continue;
						case 33:
							if (flag)
							{
								num3 = 20;
								continue;
							}
							goto IL_019D;
						case 34:
						{
							char c;
							if (c != 'v')
							{
								num3 = 17;
								continue;
							}
							goto IL_0311;
						}
						case 35:
							num3 = 8;
							continue;
						case 36:
						{
							char c;
							if (c != 'b')
							{
								num3 = 32;
								continue;
							}
							goto IL_00F2;
						}
						case 37:
						{
							string text3;
							if (text3.Length > 0)
							{
								num3 = 5;
								continue;
							}
							goto IL_019D;
						}
						}
						break;
						IL_00F2:
						this.ᜀ = text2;
						flag = false;
						num3 = 0;
						continue;
						IL_0149:
						num3 = 33;
						continue;
						IL_019B:
						goto IL_0149;
						IL_019D:
						num2++;
						num3 = 18;
						continue;
						IL_0224:
						num3 = 31;
						continue;
						IL_0311:
						flag = false;
						num3 = 26;
						continue;
						IL_03F0:
						this.ᜁ = text2;
						flag = false;
						num3 = 23;
					}
				}
				IL_0246:
				this.ᜅ(array2[0]);
				return;
			}
			}
		}

		// Token: 0x060044CC RID: 17612 RVA: 0x00402B60 File Offset: 0x00401B60
		protected internal override string ConvertSwitchesToString()
		{
			int num = 8;
			string text;
			for (;;)
			{
				text = "";
				int num2 = 0;
				for (;;)
				{
					IL_000B:
					switch (num2)
					{
					case 0:
						if (this.TextBefore != "")
						{
							num2 = 2;
							continue;
						}
						goto IL_008C;
					case 1:
						goto IL_0087;
					case 2:
						text = ClipboardData.b("㉭ቯ剱噳", num) + this.TextBefore + ClipboardData.b("䱭", num);
						num2 = 3;
						continue;
					case 3:
						goto IL_008C;
					case 4:
						while (this.TextAfter != "")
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
								num2 = 5;
								goto IL_000B;
							}
						}
						goto IL_011F;
					case 5:
						text = text + ClipboardData.b("乭Ɐᑱ味呵", num) + this.TextAfter + ClipboardData.b("䱭", num);
						num2 = 1;
						continue;
					}
					break;
					IL_008C:
					num2 = 4;
				}
			}
			IL_0087:
			IL_011F:
			return text + base.ConvertSwitchesToString();
		}

		// Token: 0x060044CD RID: 17613 RVA: 0x00402C9C File Offset: 0x00401C9C
		internal new void ᜁ()
		{
			for (;;)
			{
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0024;
					case 1:
						goto IL_0024;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
						{
							if (false)
							{
							}
							if (num >= this.TextItems.Count)
							{
								num2 = 3;
								continue;
							}
							ParagraphBase paragraphBase = this.TextItems[num];
							paragraphBase.ParaItemCharFormat.ApplyBase(base.CharacterFormat.BaseFormat);
							num++;
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						}
						break;
					case 3:
						return;
					}
					break;
					IL_0024:
					num2 = 2;
				}
			}
		}

		// Token: 0x060044CE RID: 17614 RVA: 0x00402D54 File Offset: 0x00401D54
		private void ᜅ(string A_0)
		{
			int num = 5;
			switch (0)
			{
			default:
				for (;;)
				{
					string[] array = A_0.Trim().Split(new char[] { ' ' });
					array[0] = array[0].ToUpper();
					string text = "";
					int num2 = 0;
					int num3 = 4;
					for (;;)
					{
						if (true)
						{
						}
						switch (num3)
						{
						case 0:
							goto IL_019C;
						case 1:
							goto IL_00C5;
						case 2:
							A_0 = text;
							num3 = 5;
							continue;
						case 3:
							if (text.Contains(ClipboardData.b("兪", num)))
							{
								num3 = 1;
								continue;
							}
							goto IL_01A1;
						case 4:
							goto IL_014B;
						case 5:
							if (text.StartsWith(ClipboardData.b("♪⡬㵮㙰㙲㍴㹶㱸㝺㥼", num)))
							{
								num3 = 8;
								continue;
							}
							goto IL_01A1;
						case 6:
							if (!text.Contains(ClipboardData.b("㝪", num)))
							{
								num3 = 0;
								continue;
							}
							goto IL_0143;
						case 7:
							goto IL_014B;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_019C;
							default:
								if (false)
								{
								}
								num3 = 6;
								continue;
							}
							break;
						case 9:
							if (num2 >= array.Length)
							{
								num3 = 2;
								continue;
							}
							text = text + array[num2] + ClipboardData.b("䭪", num);
							num2++;
							num3 = 7;
							continue;
						}
						break;
						IL_014B:
						num3 = 9;
						continue;
						IL_019C:
						num3 = 3;
					}
				}
				IL_00C5:
				IL_0143:
				this.ᜃ(A_0);
				return;
				IL_01A1:
				this.ᜄ(A_0);
				return;
			}
		}

		// Token: 0x060044CF RID: 17615 RVA: 0x00402F0C File Offset: 0x00401F0C
		private new void ᜄ(string A_0)
		{
			Match match;
			for (;;)
			{
				match = MergeField.ᜂ.Match(A_0.Trim());
				if (match.Groups[2].Length == 0)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				}
				goto Block_1;
			}
			this.ᜃ = "";
			this.m_fieldName = match.Groups[1].Value;
			return;
			Block_1:
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜃ = match.Groups[1].Value;
			this.m_fieldName = match.Groups[2].Value;
		}

		// Token: 0x060044D0 RID: 17616 RVA: 0x00402FC0 File Offset: 0x00401FC0
		private new void ᜃ(string A_0)
		{
			int num = 5;
			string text;
			for (;;)
			{
				bool flag = false;
				text = A_0.Replace(ClipboardData.b("♪⡬㵮㙰㙲㍴㹶㱸㝺㥼彾", num), string.Empty).Trim();
				int num2 = 13;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0136;
					case 1:
						num2 = 9;
						continue;
					case 2:
						if (!A_0.Contains(ClipboardData.b("㝪", num)))
						{
							num2 = 10;
							continue;
						}
						goto IL_0136;
					case 3:
						num2 = 20;
						continue;
					case 4:
						if (!(this.ᜃ == ClipboardData.b("ⱪὬnѰͲ♴Ͷᡸॺॼ", num)))
						{
							num2 = 1;
							continue;
						}
						goto IL_0187;
					case 5:
						if (this.ᜃ == ClipboardData.b("≪l\u0e6eᙰᙲ", num))
						{
							num2 = 12;
							continue;
						}
						this.ᜃ = string.Empty;
						num2 = 0;
						continue;
					case 6:
						goto IL_0141;
					case 7:
						num2 = 5;
						continue;
					case 8:
						text = text.Remove(0, 1);
						text = text.Remove(text.Length - 1, 1);
						num2 = 18;
						continue;
					case 9:
						if (!(this.ᜃ == ClipboardData.b("ⱪὬnѰͲぴ\u1976ᵸ", num)))
						{
							num2 = 14;
							continue;
						}
						goto IL_0187;
					case 10:
						goto IL_01B5;
					case 11:
						if (!(this.ᜃ == ClipboardData.b("㽪౬൮ᵰᙲぴ\u1976ᵸ", num)))
						{
							num2 = 7;
							continue;
						}
						goto IL_0187;
					case 12:
						goto IL_0187;
					case 13:
						if (text.IndexOf(ClipboardData.b("䥪", num)) == 0)
						{
							num2 = 3;
							continue;
						}
						goto IL_0102;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0141;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							num2 = 19;
							continue;
						}
						break;
					case 15:
						this.ᜃ = text.Substring(0, text.IndexOf(ClipboardData.b("兪", num)));
						num2 = 4;
						continue;
					case 16:
						goto IL_01E6;
					case 17:
						if (text.Contains(ClipboardData.b("兪", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_0136;
					case 18:
						goto IL_0102;
					case 19:
						if (!(this.ᜃ == ClipboardData.b("㽪౬൮ᵰᙲ♴Ͷᡸॺॼ", num)))
						{
							num2 = 22;
							continue;
						}
						goto IL_0187;
					case 20:
						if (text.LastIndexOf(ClipboardData.b("䥪", num)) == text.Length - 1)
						{
							num2 = 8;
							continue;
						}
						goto IL_0102;
					case 21:
						text = text.Substring(text.IndexOf(ClipboardData.b("兪", num)), text.Length);
						num2 = 16;
						continue;
					case 22:
						num2 = 11;
						continue;
					}
					break;
					IL_0102:
					num2 = 17;
					continue;
					IL_0136:
					num2 = 6;
					continue;
					IL_0141:
					if (flag)
					{
						num2 = 21;
						continue;
					}
					goto IL_0368;
					IL_0187:
					flag = true;
					num2 = 2;
				}
			}
			IL_01B5:
			this.ᜄ(A_0);
			return;
			IL_01E6:
			IL_0368:
			this.m_fieldName = text;
		}

		// Token: 0x060044D1 RID: 17617 RVA: 0x0040333C File Offset: 0x0040233C
		private static string ᜂ(string A_0)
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
			string text = A_0.Remove(0, 1);
			text = text.Trim();
			char[] array = new char[] { '"' };
			return text.Trim(array);
		}

		// Token: 0x060044D2 RID: 17618 RVA: 0x0040339C File Offset: 0x0040239C
		private new string ᜁ(string A_0)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					IL_00CF:
					text = A_0;
					string text2 = string.Empty;
					this.m_formattingString = string.Empty;
					List<int> list = new List<int>();
					int num2 = 34;
					for (;;)
					{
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
							int num3;
							int num4;
							switch (num2)
							{
							case 0:
								goto IL_04B3;
							case 1:
								goto IL_032E;
							case 2:
								num2 = 22;
								continue;
							case 3:
								goto IL_032E;
							case 4:
								if (text2.Contains(ClipboardData.b("㭦", num)))
								{
									num2 = 33;
									continue;
								}
								goto IL_0312;
							case 5:
								goto IL_04FB;
							case 6:
								goto IL_032E;
							case 7:
								if (!text.Contains(ClipboardData.b("㭦䍨", num)))
								{
									num2 = 28;
									continue;
								}
								text = this.ᜀ(text, ref list, ClipboardData.b("㭦䍨", num));
								num2 = 35;
								continue;
							case 8:
								goto IL_04FB;
							case 9:
								text = this.ᜀ(text, ref list, ClipboardData.b("㭦", num));
								num2 = 8;
								continue;
							case 10:
								if (text.Contains(ClipboardData.b("㭦൨", num)))
								{
									num2 = 16;
									continue;
								}
								if (true)
								{
								}
								num2 = 23;
								continue;
							case 11:
								if (text.Contains(ClipboardData.b("㭦䩨", num)))
								{
									num2 = 13;
									continue;
								}
								num2 = 31;
								continue;
							case 12:
								if (num3 != list.Count - 1)
								{
									num2 = 2;
									continue;
								}
								goto IL_0237;
							case 13:
								text = this.ᜀ(text, ref list, ClipboardData.b("㭦䩨", num));
								num2 = 6;
								continue;
							case 14:
								goto IL_04B3;
							case 15:
								goto IL_04FB;
							case 16:
								text = this.ᜀ(text, ref list, ClipboardData.b("㭦൨", num));
								num2 = 15;
								continue;
							case 17:
								return text;
							case 18:
								text = this.ᜀ(text, ref list, ClipboardData.b("㭦ݨ", num));
								num2 = 1;
								continue;
							case 19:
								if (text.Contains(ClipboardData.b("㭦❨", num)))
								{
									num2 = 30;
									continue;
								}
								goto IL_032E;
							case 20:
								if (text.Contains(ClipboardData.b("㭦", num)))
								{
									num2 = 9;
									continue;
								}
								goto IL_04FB;
							case 21:
								if (text.Contains(ClipboardData.b("㭦⥨", num)))
								{
									num2 = 26;
									continue;
								}
								num2 = 10;
								continue;
							case 22:
								num4 = list[num3 + 1] - list[num3];
								goto IL_039A;
							case 23:
								if (text.Contains(ClipboardData.b("㭦\u2d68", num)))
								{
									num2 = 25;
									continue;
								}
								num2 = 20;
								continue;
							case 24:
								if (num3 >= list.Count)
								{
									num2 = 17;
									continue;
								}
								num2 = 12;
								continue;
							case 25:
								text = this.ᜀ(text, ref list, ClipboardData.b("㭦\u2d68", num));
								num2 = 5;
								continue;
							case 26:
								text = this.ᜀ(text, ref list, ClipboardData.b("㭦⥨", num));
								num2 = 32;
								continue;
							case 27:
								num4 = A_0.Length - list[num3];
								goto IL_039A;
							case 28:
								num2 = 11;
								continue;
							case 29:
								goto IL_0312;
							case 30:
								text = this.ᜀ(text, ref list, ClipboardData.b("㭦❨", num));
								num2 = 3;
								continue;
							case 31:
								if (text.Contains(ClipboardData.b("㭦ݨ", num)))
								{
									num2 = 18;
									continue;
								}
								num2 = 19;
								continue;
							case 32:
								goto IL_04FB;
							case 33:
								text2 = text2.Substring(0, text2.IndexOf(ClipboardData.b("㭦", num)));
								num2 = 29;
								continue;
							case 34:
								goto IL_02DC;
							case 35:
								goto IL_02DC;
							}
							goto IL_00CF;
							IL_02DC:
							num2 = 7;
							continue;
							IL_0312:
							this.ᜀ(text2);
							num3++;
							num2 = 14;
							continue;
							IL_032E:
							num2 = 21;
							continue;
							IL_039A:
							int num5 = num4;
							text2 = A_0.Substring(list[num3], num5);
							text2 = text2.Substring(1, text2.Length - 1);
							num2 = 4;
							continue;
							IL_04B3:
							num2 = 24;
							continue;
							IL_04FB:
							list.Sort();
							num3 = 0;
							num2 = 0;
							continue;
						}
						}
						IL_0237:
						num2 = 27;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x060044D3 RID: 17619 RVA: 0x004038E4 File Offset: 0x004028E4
		private new void ᜀ(string A_0)
		{
			int num = 8;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					for (;;)
					{
						text = string.Empty;
						int num2 = 21;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 27;
								continue;
							case 1:
							{
								char c;
								if (c <= '@')
								{
									num2 = 2;
									continue;
								}
								num2 = 6;
								continue;
							}
							case 2:
								num2 = 10;
								continue;
							case 3:
								num2 = 7;
								continue;
							case 4:
								num2 = 13;
								continue;
							case 5:
								num2 = 23;
								continue;
							case 6:
							{
								char c;
								if (c <= 'N')
								{
									num2 = 3;
									continue;
								}
								num2 = 25;
								continue;
							}
							case 7:
							{
								char c;
								if (c != 'D')
								{
									num2 = 26;
									continue;
								}
								goto IL_0124;
							}
							case 8:
								return;
							case 9:
								num2 = 16;
								continue;
							case 10:
							{
								char c;
								if (c != '#')
								{
									num2 = 18;
									continue;
								}
								goto IL_0195;
							}
							case 11:
							{
								char c;
								if (c != '*')
								{
									num2 = 4;
									continue;
								}
								num2 = 12;
								continue;
							}
							case 12:
							{
								string text2;
								if ((text2 = text) != null)
								{
									num2 = 31;
									continue;
								}
								goto IL_01CA;
							}
							case 13:
							{
								char c;
								if (c != '@')
								{
									num2 = 15;
									continue;
								}
								goto IL_0124;
							}
							case 14:
							{
								char c;
								if (c != 'N')
								{
									num2 = 20;
									continue;
								}
								goto IL_0195;
							}
							case 15:
								return;
							case 16:
							{
								if (true)
								{
								}
								char c;
								if (c != 'n')
								{
									num2 = 8;
									continue;
								}
								goto IL_0195;
							}
							case 17:
								goto IL_01CA;
							case 18:
								num2 = 11;
								continue;
							case 19:
							{
								text = MergeField.ᜂ(A_0);
								char c2 = A_0[0];
								char c = c2;
								num2 = 1;
								continue;
							}
							case 20:
								return;
							case 21:
								if (A_0.Length > 0)
								{
									num2 = 19;
									continue;
								}
								return;
							case 22:
							{
								string text2;
								if (!(text2 == ClipboardData.b("\u2d6dᅯɱݳ", num)))
								{
									num2 = 5;
									continue;
								}
								goto IL_02A5;
							}
							case 23:
							{
								string text2;
								if (!(text2 == ClipboardData.b("⡭\u196fqݳɵ㭷᭹౻", num)))
								{
									num2 = 30;
									continue;
								}
								goto IL_018D;
							}
							case 24:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									num2 = 22;
									continue;
								}
								break;
							case 25:
							{
								char c;
								if (c != 'd')
								{
									num2 = 9;
									continue;
								}
								goto IL_0124;
							}
							case 26:
								num2 = 14;
								continue;
							case 27:
							{
								string text2;
								if (!(text2 == ClipboardData.b("≭Ὧձᅳѵ", num)))
								{
									num2 = 24;
									continue;
								}
								goto IL_01C2;
							}
							case 28:
								goto IL_01F6;
							case 29:
							{
								string text2;
								if (!(text2 == ClipboardData.b("㭭oɱᅳѵ", num)))
								{
									num2 = 0;
									continue;
								}
								goto IL_012D;
							}
							case 30:
								num2 = 17;
								continue;
							case 31:
								num2 = 29;
								continue;
							}
							break;
							IL_01CA:
							this.m_formattingString = this.m_formattingString + ClipboardData.b("乭Ɐ", num) + A_0;
							num2 = 28;
						}
					}
				}
				IL_0124:
				this.ᜅ = text;
				return;
				IL_012D:
				this.m_textFormat = TextFormat.Uppercase;
				return;
				IL_018D:
				this.m_textFormat = TextFormat.FirstCapital;
				return;
				IL_0195:
				this.ᜄ = text;
				return;
				IL_01C2:
				this.m_textFormat = TextFormat.Lowercase;
				return;
				IL_01F6:
				return;
				IL_02A5:
				this.m_textFormat = TextFormat.Titlecase;
				return;
			}
			}
		}

		// Token: 0x060044D4 RID: 17620 RVA: 0x00403CB8 File Offset: 0x00402CB8
		private new string ᜀ(string A_0, List<int> A_1)
		{
			int num = 7;
			for (;;)
			{
				int num2 = A_0.Substring(A_1[A_1.Count - 1] + 1).IndexOf(ClipboardData.b("ㅬ", num));
				int num3 = 3;
				for (;;)
				{
					IL_000B:
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						A_0 = A_0.Substring(0, A_1[A_1.Count - 1]);
						num3 = 1;
						continue;
					case 1:
						return A_0;
					case 2:
						return A_0;
					case 3:
						while (num2 != -1)
						{
							A_0 = A_0.Remove(A_1[A_1.Count - 1], num2);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num3 = 2;
								goto IL_000B;
							}
						}
						num3 = 0;
						continue;
					}
					break;
				}
			}
			return A_0;
		}

		// Token: 0x060044D5 RID: 17621 RVA: 0x00403DA0 File Offset: 0x00402DA0
		private new string ᜀ(string A_0, ref List<int> A_1, string A_2)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					int num2 = A_0.LastIndexOf(A_2);
					int num3 = 0;
					char[] array = new char[] { 'b', 'B', 'f', 'F', 'm', 'M', 'v', 'V' };
					int num4 = 11;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							num4 = 14;
							continue;
						case 1:
							goto IL_009C;
						case 2:
						{
							if (true)
							{
							}
							int num5;
							char[] array2;
							if (num5 >= array2.Length)
							{
								num4 = 7;
								continue;
							}
							char c = array2[num5];
							num4 = 12;
							continue;
						}
						case 3:
							if (A_0[num2] == '\\')
							{
								num4 = 0;
								continue;
							}
							goto IL_0222;
						case 4:
							if (num3 % 2 != 0)
							{
								num4 = 10;
								continue;
							}
							return A_0;
						case 5:
						{
							char[] array2 = array;
							int num5 = 0;
							num4 = 1;
							continue;
						}
						case 6:
							goto IL_009C;
						case 7:
							goto IL_01BB;
						case 8:
							if (A_2 == ClipboardData.b("㕨", num))
							{
								num4 = 5;
								continue;
							}
							goto IL_01BB;
						case 9:
							goto IL_012B;
						case 10:
							A_1.Add(A_0.LastIndexOf(A_2));
							A_0 = this.ᜀ(A_0, A_1);
							num4 = 13;
							continue;
						case 11:
							goto IL_012B;
						case 12:
						{
							char c;
							if (A_0[A_0.LastIndexOf(ClipboardData.b("㕨", num)) + 1] == c)
							{
								num4 = 16;
								continue;
							}
							int num5;
							num5++;
							num4 = 6;
							continue;
						}
						case 13:
							return A_0;
						case 14:
							if (num2 < 0)
							{
								num4 = 17;
								continue;
							}
							num2--;
							num3++;
							num4 = 9;
							continue;
						case 15:
							return text;
						case 16:
							text = A_0;
							num4 = 15;
							continue;
						case 17:
							goto IL_0222;
						}
						break;
						IL_009C:
						num4 = 2;
						continue;
						IL_012B:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return A_0;
						default:
							if (false)
							{
							}
							num4 = 3;
							continue;
						}
						IL_01BB:
						num4 = 4;
						continue;
						IL_0222:
						num4 = 8;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x060044D6 RID: 17622 RVA: 0x00404008 File Offset: 0x00403008
		// Note: this type is marked as 'beforefieldinit'.
		static MergeField()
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
			MergeField.ᜂ = new Regex(ClipboardData.b("㭵㵷⡹㭻㭽왿쮁솃쪅첇횉ﾋꖍ늏궑벓축욗ꂙ뺛쎝讟计麣馥肧\uf1a9\uf2ab貭\uedaf颱鶳钵螷", num));
		}

		// Token: 0x04003609 RID: 13833
		private float \u2609\u0080\u008E\u0096;

		// Token: 0x0400360A RID: 13834
		protected string m_fieldName = "";

		// Token: 0x0400360B RID: 13835
		private int[] \u25D9\u008B\u00A0\u00A7;

		// Token: 0x0400360C RID: 13836
		private new string ᜀ = "";

		// Token: 0x0400360D RID: 13837
		private bool \u2609\u008F\u00A6\u008F;

		// Token: 0x0400360E RID: 13838
		private new string ᜁ = "";

		// Token: 0x0400360F RID: 13839
		private static Regex ᜂ;

		// Token: 0x04003610 RID: 13840
		private new string ᜃ = "";

		// Token: 0x04003611 RID: 13841
		private new string ᜄ = "";

		// Token: 0x04003612 RID: 13842
		private string ᜅ = "";

		// Token: 0x04003613 RID: 13843
		private ParagraphItemCollection ᜆ;

		// Token: 0x04003614 RID: 13844
		private long[] \u2593\u008F\u0080\u007F;

		// Token: 0x04003615 RID: 13845
		private string ᜇ;
	}
}
