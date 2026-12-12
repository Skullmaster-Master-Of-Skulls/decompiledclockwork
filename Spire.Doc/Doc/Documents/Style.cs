using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Xml;
using Spire.CompoundFile.Doc;
using Spire.Doc.Core.Biff_Records;
using Spire.Doc.Documents.XML;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;

namespace Spire.Doc.Documents
{
	// Token: 0x0200025A RID: 602
	public abstract class Style : DocumentSerializable, IStyle
	{
		// Token: 0x17000276 RID: 630
		// (get) Token: 0x06001E1B RID: 7707 RVA: 0x001DB7F0 File Offset: 0x001DA7F0
		// (set) Token: 0x06001E1C RID: 7708 RVA: 0x001DB834 File Offset: 0x001DA834
		internal byte[] TableStyleData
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
				return this.m_tapx;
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
				this.m_tapx = value;
			}
		}

		// Token: 0x17000277 RID: 631
		// (get) Token: 0x06001E1D RID: 7709 RVA: 0x001DB878 File Offset: 0x001DA878
		// (set) Token: 0x06001E1E RID: 7710 RVA: 0x001DB8BC File Offset: 0x001DA8BC
		internal WordStyleType TypeCode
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
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (value != WordStyleType.ParagraphStyle)
						{
							if (true)
							{
							}
							num = 1;
							continue;
						}
						goto IL_008A;
					case 1:
						this.ᜍ();
						num = 2;
						continue;
					case 2:
						goto IL_006A;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							break;
						}
						break;
					case 4:
						num = 0;
						continue;
					}
					if (this.StyleType != StyleType.ParagraphStyle)
					{
						break;
					}
					num = 4;
				}
				IL_006A:
				IL_008A:
				this.ᜂ = value;
			}
		}

		// Token: 0x17000278 RID: 632
		// (get) Token: 0x06001E1F RID: 7711 RVA: 0x001DB95C File Offset: 0x001DA95C
		public CharacterFormat CharacterFormat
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
				return this.m_chFormat;
			}
		}

		// Token: 0x17000279 RID: 633
		// (get) Token: 0x06001E20 RID: 7712 RVA: 0x001DB9A0 File Offset: 0x001DA9A0
		// (set) Token: 0x06001E21 RID: 7713 RVA: 0x001DB9E4 File Offset: 0x001DA9E4
		public string Name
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
				int num = 15;
				int num2 = 17;
				for (;;)
				{
					string text;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02AB;
						default:
							if (false)
							{
							}
							base.Document.Styles.InnerList.Remove(this.m_baseStyle);
							this.ᜍ();
							base.Document.ᜄ = true;
							num2 = 13;
							continue;
						}
						break;
					case 1:
						num2 = 20;
						continue;
					case 2:
						this.StyleId = this.BuiltinStyleIds[text];
						num2 = 14;
						continue;
					case 3:
						if (!base.Document.ᜄ)
						{
							num2 = 0;
							continue;
						}
						goto IL_01D3;
					case 4:
						goto IL_01CE;
					case 5:
						num2 = 9;
						continue;
					case 6:
						goto IL_02AB;
					case 7:
						num2 = 12;
						continue;
					case 8:
						num2 = 3;
						continue;
					case 9:
						if (value.Length == 0)
						{
							num2 = 7;
							continue;
						}
						goto IL_00F4;
					case 10:
						if (this.BuiltinStyleIds.ContainsKey(text))
						{
							num2 = 2;
							continue;
						}
						this.StyleId = 4094;
						num2 = 4;
						continue;
					case 11:
						if (!base.Document.ᜈ)
						{
							num2 = 15;
							continue;
						}
						goto IL_011A;
					case 12:
						if (!base.Document.ᜇ)
						{
							num2 = 18;
							continue;
						}
						goto IL_00F4;
					case 13:
						goto IL_01D3;
					case 14:
						goto IL_0239;
					case 15:
						num2 = 21;
						continue;
					case 16:
						num2 = 6;
						continue;
					case 18:
						goto IL_0190;
					case 19:
						num2 = 11;
						continue;
					case 20:
						if (base.Document.Styles.FindByName(value, this.StyleType) != null)
						{
							num2 = 26;
							continue;
						}
						goto IL_011A;
					case 21:
						if (!base.Document.ᜉ)
						{
							num2 = 25;
							continue;
						}
						goto IL_011A;
					case 22:
						if (base.Document != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_011A;
					case 23:
						if (this.StyleType == StyleType.ParagraphStyle)
						{
							num2 = 16;
							continue;
						}
						goto IL_01D3;
					case 24:
						if (!base.Document.ᜇ)
						{
							num2 = 19;
							continue;
						}
						goto IL_011A;
					case 25:
						num2 = 22;
						continue;
					case 26:
						goto IL_00C7;
					}
					if (value != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_0208;
					IL_00F4:
					num2 = 23;
					continue;
					IL_011A:
					if (true)
					{
					}
					text = value.Replace(ClipboardData.b("啴", num), string.Empty).ToLower();
					num2 = 10;
					continue;
					IL_01D3:
					num2 = 24;
					continue;
					IL_02AB:
					if (!(value == ClipboardData.b("㭴ᡶ\u0b78ᙺᱼ\u137e", num)))
					{
						goto IL_01D3;
					}
					num2 = 8;
				}
				IL_00C7:
				throw new ArgumentException(ClipboardData.b("㭴ᙶᑸṺ嵼ၾ\ue780ꎂ\uf684\uf386\uf088\ue78a\ue88c꾎\uf590\ue692\ue594ﮖ\uf098\uf89aﲜ\ueb9e쒠趢", num));
				IL_0190:
				goto IL_0208;
				IL_01CE:
				goto IL_0355;
				IL_0208:
				throw new ArgumentNullException(ClipboardData.b("㭴ᙶᑸṺ", num));
				IL_0239:
				IL_0355:
				this.ᜁ = value;
			}
		}

		// Token: 0x1700027A RID: 634
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x001DBD50 File Offset: 0x001DAD50
		internal IStyle BaseStyle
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
				return this.m_baseStyle;
			}
		}

		// Token: 0x1700027B RID: 635
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x001DBD94 File Offset: 0x001DAD94
		// (set) Token: 0x06001E24 RID: 7716 RVA: 0x001DBDD8 File Offset: 0x001DADD8
		internal int StyleId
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

		// Token: 0x1700027C RID: 636
		// (get) Token: 0x06001E25 RID: 7717
		public abstract StyleType StyleType { get; }

		// Token: 0x1700027D RID: 637
		// (get) Token: 0x06001E26 RID: 7718 RVA: 0x001DBE1C File Offset: 0x001DAE1C
		public BuiltinStyle DefaultStyleType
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
				return Style.NameToBuiltIn(this.Name);
			}
		}

		// Token: 0x1700027E RID: 638
		// (get) Token: 0x06001E27 RID: 7719 RVA: 0x001DBE64 File Offset: 0x001DAE64
		// (set) Token: 0x06001E28 RID: 7720 RVA: 0x001DBF9C File Offset: 0x001DAF9C
		internal string NextStyle
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (base.Document.Styles.FindByName(this.m_nextStyle) != null)
						{
							num = 2;
							continue;
						}
						goto IL_0099;
					case 2:
						goto IL_00CE;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E2;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							if (base.Document.StyleNameIds.ContainsKey(this.m_nextStyle))
							{
								num = 5;
								continue;
							}
							goto IL_00D0;
						}
						break;
					case 4:
						goto IL_00E2;
					case 5:
						goto IL_0097;
					case 6:
						num = 0;
						continue;
					case 7:
						num = 4;
						continue;
					}
					if (this.m_nextStyle != null)
					{
						num = 7;
						continue;
					}
					goto IL_0127;
					IL_00E2:
					if (base.Document.DetectedFormatType == FileFormat.Doc)
					{
						num = 6;
					}
					else
					{
						num = 3;
					}
				}
				IL_0097:
				return base.Document.StyleNameIds[this.m_nextStyle];
				IL_0099:
				return this.Name;
				IL_00CE:
				return this.m_nextStyle;
				IL_00D0:
				return this.Name;
				IL_0127:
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
				this.m_nextStyle = value;
			}
		}

		// Token: 0x1700027F RID: 639
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x001DBFE0 File Offset: 0x001DAFE0
		// (set) Token: 0x06001E2A RID: 7722 RVA: 0x001DC024 File Offset: 0x001DB024
		internal string LinkStyle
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
				return this.m_linkStyle;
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
				this.m_linkStyle = value;
			}
		}

		// Token: 0x17000280 RID: 640
		// (get) Token: 0x06001E2B RID: 7723 RVA: 0x001DC068 File Offset: 0x001DB068
		// (set) Token: 0x06001E2C RID: 7724 RVA: 0x001DC0AC File Offset: 0x001DB0AC
		internal bool IsPrimaryStyle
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
				return this.m_isPrimaryStyle;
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
				this.m_isPrimaryStyle = value;
			}
		}

		// Token: 0x17000281 RID: 641
		// (get) Token: 0x06001E2D RID: 7725 RVA: 0x001DC0F0 File Offset: 0x001DB0F0
		// (set) Token: 0x06001E2E RID: 7726 RVA: 0x001DC134 File Offset: 0x001DB134
		internal bool IsSemiHidden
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
				return this.m_isSemiHidden;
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
				this.m_isSemiHidden = value;
			}
		}

		// Token: 0x17000282 RID: 642
		// (get) Token: 0x06001E2F RID: 7727 RVA: 0x001DC178 File Offset: 0x001DB178
		// (set) Token: 0x06001E30 RID: 7728 RVA: 0x001DC1BC File Offset: 0x001DB1BC
		internal bool UnhideWhenUsed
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
				return this.m_unhideWhenUsed;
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
				this.m_unhideWhenUsed = value;
			}
		}

		// Token: 0x17000283 RID: 643
		// (get) Token: 0x06001E31 RID: 7729 RVA: 0x001DC200 File Offset: 0x001DB200
		// (set) Token: 0x06001E32 RID: 7730 RVA: 0x001DC244 File Offset: 0x001DB244
		internal bool IsCustom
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
				return this.m_isCustom;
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
				this.m_isCustom = value;
			}
		}

		// Token: 0x17000284 RID: 644
		// (get) Token: 0x06001E33 RID: 7731 RVA: 0x001DC288 File Offset: 0x001DB288
		internal Dictionary<string, string> BuiltinStyles
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_006A;
					case 1:
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_004E;
							}
						}
						IL_004E:
						if (false)
						{
						}
						if (true)
						{
						}
						this.\u1712();
						num = 0;
						continue;
					}
					if (this.ᜃ != null)
					{
						break;
					}
					num = 1;
				}
				IL_006A:
				return this.ᜃ;
			}
		}

		// Token: 0x17000285 RID: 645
		// (get) Token: 0x06001E34 RID: 7732 RVA: 0x001DC308 File Offset: 0x001DB308
		internal Dictionary<string, int> BuiltinStyleIds
		{
			get
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0062;
					case 2:
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_004E;
							}
						}
						IL_004E:
						if (false)
						{
						}
						this.ᜀ();
						num = 0;
						continue;
					}
					if (this.ᜄ != null)
					{
						break;
					}
					num = 2;
				}
				IL_0062:
				if (true)
				{
				}
				return this.ᜄ;
			}
		}

		// Token: 0x06001E35 RID: 7733 RVA: 0x001DC388 File Offset: 0x001DB388
		protected Style(Document doc)
		{
			int num = 18;
			this.ᜀ = 4094;
			base..ctor(doc, doc);
			this.m_chFormat = new CharacterFormat(base.Document);
			this.m_chFormat.ᜀ(this);
			this.ᜁ = ClipboardData.b("⭷\u0e79ջች\ue57f", num) + doc.Styles.Count;
		}

		// Token: 0x06001E36 RID: 7734 RVA: 0x001DC3F8 File Offset: 0x001DB3F8
		public virtual void ApplyBaseStyle(string styleName)
		{
			int num = 16;
			for (;;)
			{
				this.m_baseStyle = this.m_doc.Styles.FindByName(styleName, this.StyleType);
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						this.m_baseStyle = this.m_doc.Styles.FindByName(styleName);
						num2 = 1;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_004A;
						default:
							if (true)
							{
							}
							if (false)
							{
							}
							goto IL_0084;
						}
						break;
					case 2:
						goto IL_00A2;
					case 3:
						goto IL_004A;
					case 4:
						if (this.m_baseStyle == null)
						{
							num2 = 2;
							continue;
						}
						goto IL_00F6;
					}
					break;
					IL_004A:
					if (this.m_baseStyle == null)
					{
						num2 = 0;
						continue;
					}
					IL_0084:
					num2 = 4;
				}
			}
			IL_00A2:
			throw new ArgumentException(ClipboardData.b("㡵\u1777婹\u0f7b\u0b7d\ue37f\uea81ꒃ\ue485\ue987黎\ue98b꺍\ue38f\ue691\ued93歹ﶗ몙뒛뺝芟", num) + styleName + ClipboardData.b("呵塷卹屻\u177d\uee7fꊁ\ue083\ue985\ueb87ﾉ\ue18b\ueb8dﺏ\ue691", num));
			IL_00F6:
			this.CharacterFormat.ApplyBase(((Style)this.BaseStyle).CharacterFormat);
		}

		// Token: 0x06001E37 RID: 7735 RVA: 0x001DC518 File Offset: 0x001DB518
		public void ApplyBaseStyle(BuiltinStyle bStyle)
		{
			for (;;)
			{
				IStyle style = this.m_doc.AddStyle(bStyle);
				if (true)
				{
				}
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (style != null)
						{
							num = 2;
							continue;
						}
						return;
					case 1:
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return;
						}
						if (false)
						{
						}
						this.ApplyBaseStyle(style.Name);
						num = 1;
						continue;
					}
					break;
				}
			}
		}

		// Token: 0x06001E38 RID: 7736
		public abstract IStyle Clone();

		// Token: 0x06001E39 RID: 7737 RVA: 0x001DC5A0 File Offset: 0x001DB5A0
		internal void ᜍ()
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
			ParagraphStyle paragraphStyle = this as ParagraphStyle;
			paragraphStyle.CharacterFormat.CharacterProps.ᜀ(null);
			paragraphStyle.CharacterFormat.BaseFormat = null;
			paragraphStyle.ParagraphFormat.ParaProps.ᜀ(null);
			paragraphStyle.ParagraphFormat.BaseFormat = null;
			paragraphStyle.m_baseStyle = null;
		}

		// Token: 0x06001E3A RID: 7738 RVA: 0x001DC624 File Offset: 0x001DB624
		internal void ᜁ(string A_0)
		{
			int num = 3;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0086;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0086;
					default:
						if (false)
						{
						}
						if (A_0.Length == 0)
						{
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						goto IL_0092;
					}
					break;
				case 2:
					num2 = 1;
					continue;
				}
				if (A_0 == null)
				{
					break;
				}
				num2 = 2;
			}
			IL_0036:
			throw new ArgumentNullException(ClipboardData.b("㩨Ὢᑬ\u036eᑰ卲㭴ᙶᑸṺ嵼౾\ue980\uec82\uf084\ueb86\ued88ꮊ\ue38c\ue08e\ue590뎒\uf794\uf296릘\uf59a\ue89c\uf39e춠莢쪤햦覨캪사\udfae얰쪲", num));
			IL_0086:
			goto IL_0036;
			IL_0092:
			this.ᜁ = A_0;
		}

		// Token: 0x06001E3B RID: 7739 RVA: 0x001DC6CC File Offset: 0x001DB6CC
		protected override object CloneImpl()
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
			Style style = (Style)base.CloneImpl();
			style.m_chFormat = new CharacterFormat(base.Document);
			style.m_chFormat.ImportContainer(this.CharacterFormat);
			return style;
		}

		// Token: 0x06001E3C RID: 7740 RVA: 0x001DC738 File Offset: 0x001DB738
		internal override void CloneRelationsTo(Document doc, OwnerHolder nextOwner)
		{
			int num = 11;
			for (;;)
			{
				Dictionary<string, string> dictionary;
				Dictionary<string, string> dictionary2;
				switch (num)
				{
				case 0:
					(this.m_baseStyle as Style).ᜁ(dictionary[this.m_baseStyle.Name]);
					num = 25;
					continue;
				case 1:
					if (doc.ImportStyles)
					{
						num = 18;
						continue;
					}
					this.m_baseStyle = doc.Styles.FindByName(this.m_baseStyle.Name, this.StyleType);
					num = 8;
					continue;
				case 2:
					goto IL_01D1;
				case 3:
					if (doc.Styles.FindByName(this.m_baseStyle.Name, this.StyleType) != null)
					{
						num = 9;
						continue;
					}
					goto IL_011F;
				case 4:
					if (base.Document.StyleNameIds.ContainsValue(this.m_baseStyle.Name))
					{
						num = 6;
						continue;
					}
					goto IL_01D1;
				case 5:
					goto IL_01D1;
				case 6:
					num = 26;
					continue;
				case 7:
					dictionary2 = doc.CurClonedSection.OldParaStylesHolder;
					goto IL_037A;
				case 8:
					goto IL_01D1;
				case 9:
					num = 1;
					continue;
				case 10:
					if (doc.Styles.FindByName(this.m_baseStyle.Name, this.StyleType) == null)
					{
						num = 22;
						continue;
					}
					num = 17;
					continue;
				case 12:
					return;
				case 13:
				{
					string text;
					doc.StyleNameIds.Add(text, this.m_baseStyle.Name);
					goto IL_0322;
				}
				case 14:
					num = 20;
					continue;
				case 15:
					num = 10;
					continue;
				case 16:
				{
					string text;
					if (!doc.StyleNameIds.ContainsKey(text))
					{
						num = 13;
						continue;
					}
					goto IL_01D1;
				}
				case 17:
					if (doc.CurClonedSection != null)
					{
						num = 14;
						continue;
					}
					goto IL_01D1;
				case 18:
					goto IL_011F;
				case 19:
					num = 16;
					continue;
				case 20:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0322;
					default:
						if (false)
						{
						}
						if (this.m_baseStyle.StyleType != StyleType.CharacterStyle)
						{
							num = 21;
							continue;
						}
						num = 23;
						continue;
					}
					break;
				case 21:
					num = 7;
					continue;
				case 22:
				{
					doc.Styles.Add(this.m_baseStyle.Clone());
					string text = this.ᜀ(this.m_baseStyle.Name);
					num = 4;
					continue;
				}
				case 23:
					dictionary2 = doc.CurClonedSection.OldCharStylesHolder;
					goto IL_037A;
				case 24:
					if (dictionary.ContainsKey(this.m_baseStyle.Name))
					{
						num = 0;
						continue;
					}
					num = 3;
					continue;
				case 25:
					goto IL_01D1;
				case 26:
					if (!doc.StyleNameIds.ContainsValue(this.m_baseStyle.Name))
					{
						num = 19;
						continue;
					}
					goto IL_01D1;
				}
				if (true)
				{
				}
				if (this.m_baseStyle != null)
				{
					num = 15;
					continue;
				}
				break;
				IL_011F:
				this.m_baseStyle = this.ᜀ(this.m_baseStyle, doc);
				num = 5;
				continue;
				IL_01D1:
				this.CharacterFormat.ApplyBase(((Style)this.BaseStyle).CharacterFormat);
				num = 12;
				continue;
				IL_0322:
				num = 2;
				continue;
				IL_037A:
				dictionary = dictionary2;
				num = 24;
			}
		}

		// Token: 0x06001E3D RID: 7741 RVA: 0x001DCAF4 File Offset: 0x001DBAF4
		private IStyle ᜀ(IStyle A_0, Document A_1)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				IStyle style;
				for (;;)
				{
					style = null;
					int num2 = 17;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return style;
						case 1:
							(style as Style).ᜁ(style.Name.Substring(0, 63));
							num2 = 14;
							continue;
						case 2:
							goto IL_02E7;
						case 3:
							A_1.CurClonedSection.OldParaStylesHolder.Add(A_0.Name, style.Name);
							num2 = 16;
							continue;
						case 4:
							goto IL_02E7;
						case 5:
							if (!A_1.CurClonedSection.OldParaStylesHolder.ContainsKey(A_0.Name))
							{
								num2 = 3;
								continue;
							}
							goto IL_0270;
						case 6:
							if (!A_1.CurClonedSection.OldCharStylesHolder.ContainsKey(A_0.Name))
							{
								num2 = 7;
								continue;
							}
							return style;
						case 7:
							A_1.CurClonedSection.OldCharStylesHolder.Add(A_0.Name, style.Name);
							num2 = 0;
							continue;
						case 8:
							if (A_0.StyleType == StyleType.CharacterStyle)
							{
								num2 = 13;
								continue;
							}
							return style;
						case 9:
							style = A_0.Clone();
							num2 = 12;
							continue;
						case 10:
						{
							string text;
							(style as Style).ᜁ(style.Name.Replace(text, Guid.NewGuid().ToString()));
							num2 = 4;
							continue;
						}
						case 11:
							if (style.Name.Length > 63)
							{
								num2 = 1;
								continue;
							}
							goto IL_0299;
						case 12:
						{
							if (true)
							{
							}
							string text;
							if (this.ᜀ(style, out text))
							{
								num2 = 10;
								continue;
							}
							(style as Style).ᜁ(style.Name + ClipboardData.b("⩴", num) + Guid.NewGuid().ToString());
							num2 = 2;
							continue;
						}
						case 13:
							num2 = 6;
							continue;
						case 14:
							goto IL_0299;
						case 15:
							if (A_0.StyleType == StyleType.ParagraphStyle)
							{
								num2 = 19;
								continue;
							}
							goto IL_0270;
						case 16:
							return style;
						case 17:
							if (A_0 != null)
							{
								num2 = 9;
								continue;
							}
							return style;
						case 18:
							num2 = 15;
							continue;
						case 19:
							num2 = 5;
							continue;
						case 20:
							if (A_1.CurClonedSection != null)
							{
								num2 = 18;
								continue;
							}
							return style;
						}
						break;
						IL_0270:
						num2 = 8;
						continue;
						IL_0299:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return style;
						default:
							if (false)
							{
							}
							A_1.Styles.Add(style);
							num2 = 20;
							continue;
						}
						IL_02E7:
						(style as Style).StyleId = 4094;
						num2 = 11;
					}
				}
				return style;
			}
			}
		}

		// Token: 0x06001E3E RID: 7742 RVA: 0x001DCE28 File Offset: 0x001DBE28
		private bool ᜀ(IStyle A_0, out string A_1)
		{
			int num = 16;
			switch (0)
			{
			default:
				for (;;)
				{
					A_1 = string.Empty;
					char[] array = new char[] { '-' };
					int num2 = 12;
					for (;;)
					{
						string[] array2;
						switch (num2)
						{
						case 0:
							if (array2.Length == 5)
							{
								num2 = 18;
								continue;
							}
							return false;
						case 1:
							if (A_0.Name.Contains(ClipboardData.b("孵", num)))
							{
								num2 = 5;
								continue;
							}
							return false;
						case 2:
							if (array2[2].Length == 4)
							{
								num2 = 10;
								continue;
							}
							return false;
						case 3:
							if (array2[0].Length == 8)
							{
								if (true)
								{
								}
								num2 = 9;
								continue;
							}
							return false;
						case 4:
							num2 = 1;
							continue;
						case 5:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0206;
							default:
							{
								if (false)
								{
								}
								int num3 = A_0.Name.LastIndexOf(ClipboardData.b("⥵", num)) + 1;
								num2 = 16;
								continue;
							}
							}
							break;
						case 6:
							if (array2[3].Length == 4)
							{
								goto IL_0206;
							}
							return false;
						case 7:
							if (array2[4].Length == 12)
							{
								num2 = 14;
								continue;
							}
							return false;
						case 8:
							num2 = 2;
							continue;
						case 9:
							num2 = 13;
							continue;
						case 10:
							num2 = 6;
							continue;
						case 11:
							if (A_1.Length - 4 == 32)
							{
								num2 = 15;
								continue;
							}
							return false;
						case 12:
							if (A_0.Name.Contains(ClipboardData.b("⥵", num)))
							{
								num2 = 4;
								continue;
							}
							return false;
						case 13:
							if (array2[1].Length == 4)
							{
								num2 = 8;
								continue;
							}
							return false;
						case 14:
							return true;
						case 15:
							num2 = 3;
							continue;
						case 16:
						{
							int num3;
							if (A_0.Name.Length > num3)
							{
								num2 = 20;
								continue;
							}
							goto IL_0294;
						}
						case 17:
							goto IL_0294;
						case 18:
							num2 = 11;
							continue;
						case 19:
							num2 = 7;
							continue;
						case 20:
						{
							int num3;
							A_1 = A_0.Name.Substring(num3);
							num2 = 17;
							continue;
						}
						}
						break;
						IL_0206:
						num2 = 19;
						continue;
						IL_0294:
						array2 = A_1.Split(array);
						num2 = 0;
					}
				}
				return true;
			}
		}

		// Token: 0x06001E3F RID: 7743 RVA: 0x001DD0F8 File Offset: 0x001DC0F8
		internal void ᜁ(Document A_0)
		{
			for (;;)
			{
				IStyle style = this.Clone();
				int num = 16;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						string text;
						if (!A_0.StyleNameIds.ContainsKey(text))
						{
							num = 4;
							continue;
						}
						goto IL_020B;
					}
					case 1:
						num = 0;
						continue;
					case 2:
						A_0.CurClonedSection.OldParaStylesHolder.Add(this.Name, this.Name);
						num = 12;
						continue;
					case 3:
						goto IL_0288;
					case 4:
					{
						string text;
						A_0.StyleNameIds.Add(text, style.Name);
						num = 9;
						continue;
					}
					case 5:
						num = 18;
						continue;
					case 6:
					{
						A_0.Styles.Add(style);
						string text = this.ᜀ(style.Name);
						num = 7;
						continue;
					}
					case 7:
						if (true)
						{
						}
						if (base.Document.StyleNameIds.ContainsValue(style.Name))
						{
							num = 14;
							continue;
						}
						goto IL_020B;
					case 8:
						num = 13;
						continue;
					case 9:
						goto IL_02AA;
					case 10:
						if (this.StyleType == StyleType.CharacterStyle)
						{
							num = 8;
							continue;
						}
						goto IL_01B9;
					case 11:
						if (this.StyleType == StyleType.ParagraphStyle)
						{
							num = 5;
							continue;
						}
						return;
					case 12:
						goto IL_0206;
					case 13:
						if (!A_0.CurClonedSection.OldCharStylesHolder.ContainsKey(this.Name))
						{
							num = 3;
							continue;
						}
						goto IL_01B9;
					case 14:
						num = 19;
						continue;
					case 15:
						if (A_0.CurClonedSection != null)
						{
							num = 17;
							continue;
						}
						return;
					case 16:
						if (A_0.Styles.FindByName(style.Name, style.StyleType) == null)
						{
							num = 6;
							continue;
						}
						goto IL_020B;
					case 17:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_02AA;
						default:
							if (false)
							{
							}
							num = 10;
							continue;
						}
						break;
					case 18:
						if (!A_0.CurClonedSection.OldParaStylesHolder.ContainsKey(this.Name))
						{
							num = 2;
							continue;
						}
						return;
					case 19:
						if (!A_0.StyleNameIds.ContainsValue(style.Name))
						{
							num = 1;
							continue;
						}
						goto IL_020B;
					}
					break;
					IL_01B9:
					num = 11;
					continue;
					IL_020B:
					num = 15;
					continue;
					IL_02AA:
					goto IL_020B;
				}
			}
			IL_0206:
			return;
			IL_0288:
			A_0.CurClonedSection.OldCharStylesHolder.Add(this.Name, this.Name);
		}

		// Token: 0x06001E40 RID: 7744 RVA: 0x001DD3B4 File Offset: 0x001DC3B4
		private string ᜀ(string A_0)
		{
			string text = "";
			Dictionary<string, string>.Enumerator enumerator = base.Document.StyleNameIds.GetEnumerator();
			try
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00BF;
					case 1:
					{
						if (!enumerator.MoveNext())
						{
							num = 0;
							continue;
						}
						KeyValuePair<string, string> keyValuePair = enumerator.Current;
						num = 5;
						continue;
					}
					case 2:
						goto IL_00BF;
					case 3:
						goto IL_00CA;
					case 5:
					{
						KeyValuePair<string, string> keyValuePair;
						if (keyValuePair.Value == A_0)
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
								num = 6;
								continue;
							}
						}
						break;
					}
					case 6:
					{
						KeyValuePair<string, string> keyValuePair;
						text = keyValuePair.Key;
						num = 2;
						continue;
					}
					}
					IL_008C:
					num = 1;
					continue;
					goto IL_008C;
					IL_00BF:
					num = 3;
				}
				IL_00CA:;
			}
			finally
			{
				if (true)
				{
				}
				((IDisposable)enumerator).Dispose();
			}
			return text;
		}

		// Token: 0x06001E41 RID: 7745 RVA: 0x001DD4C0 File Offset: 0x001DC4C0
		internal IStyle ᜀ(Document A_0, IStyle A_1)
		{
			int num = 7;
			IStyle style;
			for (;;)
			{
				switch (num)
				{
				case 0:
					num = 3;
					continue;
				case 1:
					goto IL_00C2;
				case 2:
					if (A_1.StyleType == StyleType.CharacterStyle)
					{
						num = 6;
						continue;
					}
					goto IL_0171;
				case 3:
				{
					string text;
					if (text.Length > 0)
					{
						num = 9;
						continue;
					}
					goto IL_0168;
				}
				case 4:
				{
					if (true)
					{
					}
					string text = A_0.CurClonedSection.OldCharStylesHolder[A_1.Name];
					num = 8;
					continue;
				}
				case 5:
				{
					string text = string.Empty;
					num = 2;
					continue;
				}
				case 6:
					num = 13;
					continue;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return this;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 8:
					goto IL_00C2;
				case 9:
				{
					string text;
					style = A_0.Styles.FindByName(text, A_1.StyleType);
					num = 10;
					continue;
				}
				case 10:
					if (style != null)
					{
						num = 11;
						continue;
					}
					return this;
				case 11:
					return style;
				case 12:
					if (A_0.CurClonedSection.OldParaStylesHolder.ContainsKey(A_1.Name))
					{
						num = 15;
						continue;
					}
					goto IL_00C2;
				case 13:
					if (A_0.CurClonedSection.OldCharStylesHolder.ContainsKey(A_1.Name))
					{
						num = 4;
						continue;
					}
					goto IL_0171;
				case 14:
				{
					string text;
					if (text != null)
					{
						num = 0;
						continue;
					}
					goto IL_0168;
				}
				case 15:
				{
					string text = A_0.CurClonedSection.OldParaStylesHolder[A_1.Name];
					num = 1;
					continue;
				}
				}
				if (this.StyleType == A_1.StyleType)
				{
					num = 5;
					continue;
				}
				return this;
				IL_00C2:
				num = 14;
				continue;
				IL_0171:
				num = 12;
			}
			return style;
			IL_0168:
			return this.ᜀ(this, A_0);
		}

		// Token: 0x06001E42 RID: 7746 RVA: 0x001DD6C0 File Offset: 0x001DC6C0
		public static Style CreateBuiltinStyle(BuiltinStyle bStyle, Document doc)
		{
			int num = 9;
			if (true)
			{
			}
			Style style;
			for (;;)
			{
				style = new ParagraphStyle(doc);
				Style.BuiltinStyleLoader.ᜀ(style, bStyle);
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						return style;
					case 1:
						(style as ParagraphStyle).CharacterFormat.LocaleIdASCII = 1033;
						num2 = 0;
						continue;
					case 2:
						if (style.Name == ClipboardData.b("ⅮṰŲᡴᙶᕸ", num))
						{
							num2 = 4;
							continue;
						}
						return style;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0066;
						default:
							if (false)
							{
							}
							if (style.StyleType == StyleType.ParagraphStyle)
							{
								num2 = 1;
								continue;
							}
							return style;
						}
						break;
					case 4:
						goto IL_0066;
					}
					break;
					IL_0066:
					num2 = 3;
				}
			}
			return style;
		}

		// Token: 0x06001E43 RID: 7747 RVA: 0x001DD79C File Offset: 0x001DC79C
		internal static IStyle ᜀ(DefaultTableStyle A_0, Document A_1)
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
			IStyle style = new spr\u173A(A_1);
			Style.BuiltinStyleLoader.ᜀ(style, A_0);
			return style;
		}

		// Token: 0x06001E44 RID: 7748 RVA: 0x001DD7E8 File Offset: 0x001DC7E8
		public static IStyle CreateBuiltinStyle(BuiltinStyle bStyle, StyleType type, Document doc)
		{
			IStyle style;
			for (;;)
			{
				style = null;
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A4;
						default:
							goto IL_007B;
						}
						break;
					case 1:
						goto IL_00A2;
					case 2:
						num = 1;
						continue;
					case 3:
						goto IL_00BE;
					case 4:
						switch (type)
						{
						case StyleType.ParagraphStyle:
							style = new ParagraphStyle(doc);
							num = 0;
							continue;
						case StyleType.TableStyle:
							goto IL_00C0;
						case StyleType.CharacterStyle:
							style = new sprᯉ(doc);
							num = 5;
							continue;
						case StyleType.OtherStyle:
							goto IL_00A4;
						default:
							num = 2;
							continue;
						}
						break;
					case 5:
						goto IL_0095;
					}
					break;
					IL_00A4:
					style = new ListStyle(doc);
					if (true)
					{
					}
					num = 3;
				}
			}
			IL_007B:
			if (false)
			{
			}
			IL_0095:
			IL_00A2:
			IL_00BE:
			IL_00C0:
			Style.BuiltinStyleLoader.ᜀ(style, bStyle);
			return style;
		}

		// Token: 0x06001E45 RID: 7749 RVA: 0x001DD8C0 File Offset: 0x001DC8C0
		internal static string ᜁ(BuiltinStyle A_0)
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
			return Style.BuiltinStyleLoader.ᜃ[(int)A_0];
		}

		// Token: 0x06001E46 RID: 7750 RVA: 0x001DD904 File Offset: 0x001DC904
		internal static string ᜀ(DefaultTableStyle A_0)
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
			return Style.BuiltinStyleLoader.ᜄ[(int)A_0];
		}

		// Token: 0x06001E47 RID: 7751 RVA: 0x001DD948 File Offset: 0x001DC948
		public static BuiltinStyle NameToBuiltIn(string styleName)
		{
			switch (0)
			{
			default:
			{
				BuiltinStyle builtinStyle;
				for (;;)
				{
					IL_003D:
					string text;
					int num;
					int num2;
					int num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0085:
						goto IL_00C5;
					default:
						if (false)
						{
						}
						text = styleName.Trim();
						builtinStyle = BuiltinStyle.User;
						num = Style.BuiltinStyleLoader.ᜃ.Length;
						num2 = 0;
						num3 = 1;
						break;
					}
					for (;;)
					{
						IL_001A:
						switch (num3)
						{
						case 0:
							builtinStyle = (BuiltinStyle)num2;
							if (true)
							{
							}
							num3 = 6;
							continue;
						case 1:
							goto IL_0076;
						case 2:
							if (Style.BuiltinStyleLoader.ᜃ[num2] == text)
							{
								num3 = 0;
								continue;
							}
							num2++;
							num3 = 4;
							continue;
						case 3:
							return builtinStyle;
						case 4:
							goto IL_0085;
						case 5:
							if (num2 >= num)
							{
								num3 = 3;
								continue;
							}
							num3 = 2;
							continue;
						case 6:
							return builtinStyle;
						}
						goto IL_003D;
					}
					IL_0076:
					IL_00C5:
					num3 = 5;
					goto IL_001A;
				}
				return builtinStyle;
			}
			}
		}

		// Token: 0x06001E48 RID: 7752 RVA: 0x001DDA3C File Offset: 0x001DCA3C
		internal static bool ᜀ(BuiltinStyle A_0)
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
			return Style.BuiltinStyleLoader.ᜀ(A_0);
		}

		// Token: 0x06001E49 RID: 7753 RVA: 0x001DDA80 File Offset: 0x001DCA80
		internal virtual void Close()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_005C;
				case 2:
					IL_002C:
					if (true)
					{
					}
					this.m_chFormat.Close();
					this.m_chFormat = null;
					num = 0;
					continue;
				}
				if (this.m_chFormat != null)
				{
					num = 2;
					continue;
				}
				IL_005C:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_0072;
				}
			}
			IL_0072:
			if (false)
			{
			}
		}

		// Token: 0x06001E4A RID: 7754 RVA: 0x001DDB08 File Offset: 0x001DCB08
		internal void \u1712()
		{
			int num = 10;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜃ = new Dictionary<string, string>();
			this.ᜃ.Add(ClipboardData.b("ṯᵱٳ᭵\u1977ᙹ", num), ClipboardData.b("㹯ᵱٳ᭵\u1977ᙹ", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽녿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽녿", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽뉿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽뉿", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽덿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽덿", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽둿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽둿", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽땿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽땿", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽뙿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽뙿", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽띿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽띿", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽롿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽롿", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᅷᑹ᭻幽륿", num), ClipboardData.b("㡯\u1771ᕳትᅷᑹ᭻幽륿", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹䵻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹䵻", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹乻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹乻", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹佻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹佻", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹䡻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹䡻", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹䥻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹䥻", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹䩻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹䩻", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹䭻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹䭻", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹䑻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹䑻", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹䕻", num), ClipboardData.b("㥯ᱱ\u1073፵w婹䕻", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵䥷", num), ClipboardData.b("⑯㵱㝳噵䥷", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵䩷", num), ClipboardData.b("⑯㵱㝳噵䩷", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵䭷", num), ClipboardData.b("⑯㵱㝳噵䭷", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵䱷", num), ClipboardData.b("⑯㵱㝳噵䱷", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵䵷", num), ClipboardData.b("⑯㵱㝳噵䵷", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵乷", num), ClipboardData.b("⑯㵱㝳噵乷", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵佷", num), ClipboardData.b("⑯㵱㝳噵佷", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵䁷", num), ClipboardData.b("⑯㵱㝳噵䁷", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱ\u1773噵䅷", num), ClipboardData.b("⑯㵱㝳噵䅷", num));
			this.ᜃ.Add(ClipboardData.b("ṯᵱٳ᭵\u1977ᙹ屻\u177d\uee7f\ue681\ue183\ue885ﲇ", num), ClipboardData.b("㹯ᵱٳ᭵\u1977ᙹ屻㝽\uee7f\ue681\ue183\ue885ﲇ", num));
			this.ᜃ.Add(ClipboardData.b("ᙯᵱ\u1b73ɵᙷᕹࡻ᭽ꁿ\uf681\ue183ﺅﲇ", num), ClipboardData.b("㙯ᵱ\u1b73ɵᙷᕹࡻ᭽ꁿ횁\ue183ﺅﲇ", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᥳ᭵ᵷᑹࡻ幽\uf47f\ue781ﲃ\uf285", num), ClipboardData.b("㍯ᵱᥳ᭵ᵷᑹࡻ幽푿\ue781ﲃ\uf285", num));
			this.ᜃ.Add(ClipboardData.b("ᡯ\u1771ᕳትᵷࡹ", num), ClipboardData.b("㡯\u1771ᕳትᵷࡹ", num));
			this.ᜃ.Add(ClipboardData.b("ᙯᵱ\u1b73ɵᵷࡹ", num), ClipboardData.b("㙯ᵱ\u1b73ɵᵷࡹ", num));
			this.ᜃ.Add(ClipboardData.b("\u196fᱱ\u1073፵w婹ᑻ᭽\ue17f\ue681\ued83\ue885\uef87", num), ClipboardData.b("㥯ᱱ\u1073፵w婹㑻᭽\ue17f\ue681\ued83\ue885\uef87", num));
			this.ᜃ.Add(ClipboardData.b("፯፱ѳɵᅷᕹቻ", num), ClipboardData.b("㍯፱ѳɵᅷᕹቻ", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹፻\u187dꁿ\ue481\ued83\ue185ﶇ\uf889\ue98bﶍ", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹፻\u187dꁿ쒁\ued83\ue185ﶇ\uf889\ue98bﶍ", num));
			this.ᜃ.Add(ClipboardData.b("ᙯᵱ\u1b73ɵᙷᕹࡻ᭽ꁿ\uf081\ue183\ue085\ued87\uf889\ue98b\ue08d\uf38f\uf791", num), ClipboardData.b("㙯ᵱ\u1b73ɵᙷᕹࡻ᭽ꁿ킁\ue183\ue085\ued87\uf889\ue98b\ue08d\uf38f\uf791", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᥳ᭵ᵷᑹࡻ幽\uf27f\ue781\ue283\ue385慎\uef89\ue28b\ued8d\uf58f", num), ClipboardData.b("㍯ᵱᥳ᭵ᵷᑹࡻ幽퉿\ue781\ue283\ue385慎\uef89\ue28b\ued8d\uf58f", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71\u1a73፵塷ᑹॻ\u137d\ue27f\ue781\uf683", num), ClipboardData.b("㱯\u1b71\u1a73፵塷㑹ॻ\u137d\ue27f\ue781\uf683", num));
			this.ᜃ.Add(ClipboardData.b("o፱፳፵塷ᑹॻ\u137d\ue27f\ue781\uf683", num), ClipboardData.b("\u206f፱፳፵塷㑹ॻ\u137d\ue27f\ue781\uf683", num));
			this.ᜃ.Add(ClipboardData.b("ᕯᱱ\u1073ᡵ\u1777\u0e79\u197b幽\uf27f\ue781\ue283\ue385慎\uef89\ue28b\ued8d\uf58f", num), ClipboardData.b("㕯ᱱ\u1073ᡵ\u1777\u0e79\u197b幽퉿\ue781\ue283\ue385慎\uef89\ue28b\ued8d\uf58f", num));
			this.ᜃ.Add(ClipboardData.b("ᕯᱱ\u1073ᡵ\u1777\u0e79\u197b幽\uf47f\ue781ﲃ\uf285", num), ClipboardData.b("㕯ᱱ\u1073ᡵ\u1777\u0e79\u197b幽푿\ue781ﲃ\uf285", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹፻\u187dꁿ\ue381\uf183\uf285\ue087\ue589ﺋ\ue78d\ue48fﮑ\uf193\ue595", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹፻\u187dꁿ쎁\uf183\uf285\ue087\ue589ﺋ\ue78d\ue48fﮑ\uf193\ue595", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ፱\u1773ѵ\u1777", num), ClipboardData.b("㵯፱\u1773ѵ\u1777婹⡻᭽\uf87f\uf681", num));
			this.ᜃ.Add(ClipboardData.b("ѯᵱᕳ噵ၷόᵻ\u1a7d\ue97f\uec81\ue383", num), ClipboardData.b("⑯㵱㕳噵ぷόᵻ\u1a7d\ue97f\uec81\ue383", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ", num), ClipboardData.b("㱯\u1b71ݳɵ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1879ॻች\uec7f\ue781\uf083", num), ClipboardData.b("㱯\u1b71ݳɵ塷㡹ॻች\uec7f\ue781\uf083", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷ᑹॻ\u137d\ue27f\ue781\uf683", num), ClipboardData.b("㱯\u1b71ݳɵ塷㑹ॻ\u137d\ue27f\ue781\uf683", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷䡹", num), ClipboardData.b("㱯\u1b71ݳɵ塷䡹", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷䥹", num), ClipboardData.b("㱯\u1b71ݳɵ塷䥹", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷乹", num), ClipboardData.b("㱯\u1b71ݳɵ塷乹", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷佹", num), ClipboardData.b("㱯\u1b71ݳɵ塷佹", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1879ॻች\uec7f\ue781\uf083ꚅ몇", num), ClipboardData.b("㱯\u1b71ݳɵ塷㡹ॻች\uec7f\ue781\uf083ꚅ몇", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1879ॻች\uec7f\ue781\uf083ꚅ뮇", num), ClipboardData.b("㱯\u1b71ݳɵ塷㡹ॻች\uec7f\ue781\uf083ꚅ뮇", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1879ॻች\uec7f\ue781\uf083ꚅ벇", num), ClipboardData.b("㱯\u1b71ݳɵ塷㡹ॻች\uec7f\ue781\uf083ꚅ벇", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1879ॻች\uec7f\ue781\uf083ꚅ붇", num), ClipboardData.b("㱯\u1b71ݳɵ塷㡹ॻች\uec7f\ue781\uf083ꚅ붇", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷ᑹॻ\u137d\ue27f\ue781\uf683ꚅ몇", num), ClipboardData.b("㱯\u1b71ݳɵ塷㑹ॻ\u137d\ue27f\ue781\uf683ꚅ몇", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷ᑹॻ\u137d\ue27f\ue781\uf683ꚅ뮇", num), ClipboardData.b("㱯\u1b71ݳɵ塷㑹ॻ\u137d\ue27f\ue781\uf683ꚅ뮇", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷ᑹॻ\u137d\ue27f\ue781\uf683ꚅ벇", num), ClipboardData.b("㱯\u1b71ݳɵ塷㑹ॻ\u137d\ue27f\ue781\uf683ꚅ벇", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷ᑹॻ\u137d\ue27f\ue781\uf683ꚅ붇", num), ClipboardData.b("㱯\u1b71ݳɵ塷㑹ॻ\u137d\ue27f\ue781\uf683ꚅ붇", num));
			this.ᜃ.Add(ClipboardData.b("ѯ\u1b71s\u1a75ᵷ", num), ClipboardData.b("⑯\u1b71s\u1a75ᵷ", num));
			this.ᜃ.Add(ClipboardData.b("፯ṱ\u1b73յᅷᑹ᭻", num), ClipboardData.b("㍯ṱ\u1b73յᅷᑹ᭻", num));
			this.ᜃ.Add(ClipboardData.b("\u036f\u1b71፳ᡵ\u1977\u0e79ॻ౽\ue57f", num), ClipboardData.b("⍯\u1b71፳ᡵ\u1977\u0e79ॻ౽\ue57f", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ\u1771ታ\u1775൷ᙹࡻ幽\uf07f\ue381\uf683\ue785\uef87\uf889\ued8bﺍ\uf88f늑\uf293秊\uf697\uee99", num), ClipboardData.b("㑯\u1771ታ\u1775൷ᙹࡻ幽큿\ue381\uf683\ue785\uef87\uf889\ued8bﺍ\uf88f늑튓秊\uf697\uee99", num));
			this.ᜃ.Add(ClipboardData.b("ቯᵱ\u1073\u0f75塷\u0e79\u197bٽ\uf47f", num), ClipboardData.b("㉯ᵱ\u1073\u0f75塷\u2e79\u197bٽ\uf47f", num));
			this.ᜃ.Add(ClipboardData.b("ቯᵱ\u1073\u0f75塷\u0e79\u197bٽ\uf47fꊁ\ued83\ue885\uec87\uef89\ue28b揄", num), ClipboardData.b("㉯ᵱ\u1073\u0f75塷\u2e79\u197bٽ\uf47fꊁ춃\ue885\uec87\uef89\ue28b揄", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1979፻ၽ\uf47f\ueb81\uea83\uf385\ued87", num), ClipboardData.b("㱯\u1b71ݳɵ塷㥹፻ၽ\uf47f\ueb81\uea83\uf385\ued87", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1979፻ၽ\uf47f\ueb81\uea83\uf385\ued87ꪉ뺋", num), ClipboardData.b("㱯\u1b71ݳɵ塷㥹፻ၽ\uf47f\ueb81\uea83\uf385\ued87ꪉ뺋", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1979፻ၽ\uf47f\ueb81\uea83\uf385\ued87ꪉ뾋", num), ClipboardData.b("㱯\u1b71ݳɵ塷㥹፻ၽ\uf47f\ueb81\uea83\uf385\ued87ꪉ뾋", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1979፻ၽ\uf47f\ueb81\uea83\uf385\ued87ꪉ뢋", num), ClipboardData.b("㱯\u1b71ݳɵ塷㥹፻ၽ\uf47f\ueb81\uea83\uf385\ued87ꪉ뢋", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71ݳɵ塷\u1979፻ၽ\uf47f\ueb81\uea83\uf385\ued87ꪉ릋", num), ClipboardData.b("㱯\u1b71ݳɵ塷㥹፻ၽ\uf47f\ueb81\uea83\uf385\ued87ꪉ릋", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771ݳյ\u1977ᵹ\u197b幽\ue87f\ue781\ue583\ue285\ued87\uf889", num), ClipboardData.b("㵯\u1771ݳյ\u1977ᵹ\u197b幽졿\ue781\ue583\ue285\ued87\uf889", num));
			this.ᜃ.Add(ClipboardData.b("\u036fݱᙳɵᅷ\u0e79ၻ᭽", num), ClipboardData.b("⍯ݱᙳɵᅷ\u0e79ၻ᭽", num));
			this.ᜃ.Add(ClipboardData.b("\u036f፱ᡳ\u0375౷᭹ࡻ\u177d\uef7f\uec81", num), ClipboardData.b("⍯፱ᡳ\u0375౷᭹ࡻ\u177d\uef7f\uec81", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ፱s፵", num), ClipboardData.b("㑯፱s፵", num));
			this.ᜃ.Add(ClipboardData.b("ቯᵱ\u1073\u0f75塷\u0e79\u197bٽ\uf47fꊁ\ue283\uef85慎黎\uf88b꺍憐ﲑ\uf093\uf395\uf697\uee99", num), ClipboardData.b("㉯ᵱ\u1073\u0f75塷\u2e79\u197bٽ\uf47fꊁ슃\uef85慎黎\uf88b꺍\ud98fﲑ\uf093\uf395\uf697\uee99", num));
			this.ᜃ.Add(ClipboardData.b("ቯᵱ\u1073\u0f75塷\u0e79\u197bٽ\uf47fꊁ\ue283\uef85慎黎\uf88b꺍憐ﲑ\uf093\uf395\uf697\uee99벛겝", num), ClipboardData.b("㉯ᵱ\u1073\u0f75塷\u2e79\u197bٽ\uf47fꊁ슃\uef85慎黎\uf88b꺍\ud98fﲑ\uf093\uf395\uf697\uee99벛겝", num));
			this.ᜃ.Add(ClipboardData.b("ṯᵱs፵塷ቹ\u197bώ\ue47f\ueb81\uea83\ue185", num), ClipboardData.b("㹯ᵱs፵塷㉹\u197bώ\ue47f\ueb81\uea83\ue185", num));
			this.ᜃ.Add(ClipboardData.b("ቯᵱ\u1073\u0f75塷\u0e79\u197bٽ\uf47fꊁ뚃", num), ClipboardData.b("㉯ᵱ\u1073\u0f75塷\u2e79\u197bٽ\uf47fꊁ뚃", num));
			this.ᜃ.Add(ClipboardData.b("ቯᵱ\u1073\u0f75塷\u0e79\u197bٽ\uf47fꊁ랃", num), ClipboardData.b("㉯ᵱ\u1073\u0f75塷\u2e79\u197bٽ\uf47fꊁ랃", num));
			this.ᜃ.Add(ClipboardData.b("ቯᵱ\u1073\u0f75塷\u0e79\u197bٽ\uf47fꊁ\ued83\ue885\uec87\uef89\ue28b揄낏ꂑ", num), ClipboardData.b("㉯ᵱ\u1073\u0f75塷\u2e79\u197bٽ\uf47fꊁ춃\ue885\uec87\uef89\ue28b揄낏ꂑ", num));
			this.ᜃ.Add(ClipboardData.b("ቯᵱ\u1073\u0f75塷\u0e79\u197bٽ\uf47fꊁ\ued83\ue885\uec87\uef89\ue28b揄낏ꆑ", num), ClipboardData.b("㉯ᵱ\u1073\u0f75塷\u2e79\u197bٽ\uf47fꊁ춃\ue885\uec87\uef89\ue28b揄낏ꆑ", num));
			this.ᜃ.Add(ClipboardData.b("ቯṱ\u1b73ᕵ፷婹ࡻ᭽\uf87f\uf681", num), ClipboardData.b("㉯ṱ\u1b73ᕵ፷婹⡻᭽\uf87f\uf681", num));
			this.ᜃ.Add(ClipboardData.b("ᡯୱѳ፵\u0a77ᙹᕻၽ\ueb7f", num), ClipboardData.b("㡯ୱѳ፵\u0a77ᙹᕻၽ\ueb7f", num));
			this.ᜃ.Add(ClipboardData.b("ᙯᵱᡳ\u1a75\u1777൹\u197b\u1a7d\ue87fﮁ\uf483\ue385慎\ue689\ue58b\ue08dﮏ", num), ClipboardData.b("㙯ᵱᡳ\u1a75\u1777൹\u197b\u1a7d졿ﮁ\uf483\ue385慎\ue689\ue58b\ue08dﮏ", num));
			this.ᜃ.Add(ClipboardData.b("\u036fٱٳ\u1975ᙷᵹ", num), ClipboardData.b("⍯ٱٳ\u1975ᙷᵹ", num));
			this.ᜃ.Add(ClipboardData.b("ᕯάѳṵ\u1977ॹᕻൽ", num), ClipboardData.b("㕯άѳṵ\u1977ॹᕻൽ", num));
			this.ᜃ.Add(ClipboardData.b("ᑯᵱ\u1773\u0375ᕷόቻ\u0a7dꁿ\uef81\ue583\uf685", num), ClipboardData.b("㑯ᵱ\u1773\u0375ᕷόቻ\u0a7dꁿ쾁\ue583\uf685", num));
			this.ᜃ.Add(ClipboardData.b("oṱᕳήᙷ婹ࡻ᭽\uf87f\uf681", num), ClipboardData.b("\u206fṱᕳήᙷ婹⡻᭽\uf87f\uf681", num));
			this.ᜃ.Add(ClipboardData.b("ᕯ影ᥳ\u1775ᅷᙹ屻ൽ\ue97f\ue581\uea83\ue785ﲇﾉﺋ\ueb8d", num), ClipboardData.b("㕯影ᥳ\u1775ᅷᙹ屻\u2d7d\ue97f\ue581\uea83\ue785ﲇﾉﺋ\ueb8d", num));
			this.ᜃ.Add(ClipboardData.b("ṯᵱٳ᭵\u1977ᙹ屻噽\uf77f\ue781\ue683꾅", num), ClipboardData.b("㹯ᵱٳ᭵\u1977ᙹ屻噽흿\ue781\ue683꾅", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷᭹ύ౽\uef7f\uec81ﶃ\ueb85", num), ClipboardData.b("㡯♱㥳㩵塷㭹ύ౽\uef7f\uec81ﶃ\ueb85", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷᭹\u187b\u1a7d\uf27f\ue781\uf783\uf585", num), ClipboardData.b("㡯♱㥳㩵塷㭹\u187b\u1a7d\uf27f\ue781\uf783\uf585", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷\u1979ᕻ\u0a7d\ue57f", num), ClipboardData.b("㡯♱㥳㩵塷㥹ᕻ\u0a7d\ue57f", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷\u1979፻\u1a7d\ue57f", num), ClipboardData.b("㡯♱㥳㩵塷㥹፻\u1a7d\ue57f", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷ṹ\u197b\u187d\ue97f\uec81\ued83\uf285\ue187\ue589\ue28b", num), ClipboardData.b("㡯♱㥳㩵塷㹹\u197b\u187d\ue97f\uec81\ued83\uf285\ue187\ue589\ue28b", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷ᅹ\u197bݽ\ue27f\ued81\ue583\uf485\uec87", num), ClipboardData.b("㡯♱㥳㩵塷ㅹ\u197bݽ\ue27f\ued81\ue583\uf485\uec87", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷\u0a79\u0e7b᭽\ue67f\ued81\uf683\ueb85\ue987ﺉ\uf88b\ueb8d\uf48f", num), ClipboardData.b("㡯♱㥳㩵塷⩹\u0e7b᭽\ue67f\ued81\uf683\ueb85\ue987ﺉ\uf88b\ueb8d\uf48f", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷ॹᵻ\u137d\uf07f\uee81\ue183", num), ClipboardData.b("㡯♱㥳㩵塷⥹ᵻ\u137d\uf07f\uee81\ue183", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷\u0e79ջ\u0e7d\ue57f\uf581\uf683\uef85ﲇ\uef89ﺋ", num), ClipboardData.b("㡯♱㥳㩵塷\u2e79ջ\u0e7d\ue57f\uf581\uf683\uef85ﲇ\uef89ﺋ", num));
			this.ᜃ.Add(ClipboardData.b("ᡯٱᥳ\u1a75塷౹ᵻ౽\ue97f\ue381\ue683\uea85\ued87", num), ClipboardData.b("㡯♱㥳㩵塷ⱹᵻ౽\ue97f\ue381\ue683\uea85\ued87", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᥳ᭵ᵷᑹࡻ幽\uf37f\uf781\ue683\uec85\ued87\ue989\uf88b", num), ClipboardData.b("㍯ᵱᥳ᭵ᵷᑹࡻ幽퍿\uf781\ue683\uec85\ued87\ue989\uf88b", num));
			this.ᜃ.Add(ClipboardData.b("ṯᵱ味\u1a75ᅷॹࡻ", num), ClipboardData.b("㹯ᵱ味㩵ᅷॹࡻ", num));
			this.ᜃ.Add(ClipboardData.b("ቯ፱ᡳ\u1a75\u1777ᕹቻ幽\uf47f\ue781ﲃ\uf285", num), ClipboardData.b("㉯፱ᡳ\u1a75\u1777ᕹቻ幽푿\ue781ﲃ\uf285", num));
			this.ᜃ.Add(ClipboardData.b("կűᅳѵ", num), ClipboardData.b("╯űᅳѵ", num));
			this.ᜃ.Add(ClipboardData.b("ṯᵱݳɵŷᙹ\u197b", num), ClipboardData.b("㹯ᵱ❳ɵŷᙹ\u197b", num));
			this.ᜃ.Add(ClipboardData.b("ṯᵱٳ᭵\u1977ᙹ屻\u0a7d\ue17f\ue081\ue883\ue385", num), ClipboardData.b("㹯ᵱٳ᭵\u1977ᙹ屻⩽\ue17f\ue081\ue883\ue385", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹\u0f7bᙽ\ue17f\ue681\ued83\ue885\uef87", num), ClipboardData.b("偯㹱ᵳᅵၷ\u0e79屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹\u0f7bᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꮙ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹⽻ᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꮙ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹\u0f7bᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꢙ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹⽻ᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꢙ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹\u0f7bᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꦙ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹⽻ᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꦙ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹\u0f7bᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꺙", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹⽻ᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꺙", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹\u0f7bᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꾙", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹⽻ᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꾙", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹\u0f7bᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗겙", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹⽻ᙽ\ue17f\ue681\ued83\ue885\uef87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗겙", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹ၻ\u177d\uf37f\uf681", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹ほ\u177d\uf37f\uf681", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹ၻ\u177d\uf37f\uf681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꖓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹ほ\u177d\uf37f\uf681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꖓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹ၻ\u177d\uf37f\uf681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꚓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹ほ\u177d\uf37f\uf681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꚓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹ၻ\u177d\uf37f\uf681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꞓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹ほ\u177d\uf37f\uf681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꞓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹ၻ\u177d\uf37f\uf681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꂓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹ほ\u177d\uf37f\uf681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꂓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹ၻ\u177d\uf37f\uf681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꆓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹ほ\u177d\uf37f\uf681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꆓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹ၻ\u177d\uf37f\uf681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꊓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹ほ\u177d\uf37f\uf681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꊓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹᭻౽\ue97f\ue681", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹㭻౽\ue97f\ue681", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹᭻౽\ue97f\ue681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꖓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹㭻౽\ue97f\ue681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꖓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹᭻౽\ue97f\ue681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꚓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹㭻౽\ue97f\ue681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꚓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹᭻౽\ue97f\ue681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꞓ", num), ClipboardData.b("偯㹱ᵳᅵၷ\u0e79屻㥽\uf27f\ueb81\ue083ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꖕ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹᭻౽\ue97f\ue681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꂓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹㭻౽\ue97f\ue681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꂓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹᭻౽\ue97f\ue681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꆓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹㭻౽\ue97f\ue681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꆓ", num));
			this.ᜃ.Add(ClipboardData.b("ᱯ\u1b71፳ṵ౷婹᭻౽\ue97f\ue681ꒃ\ue785\ueb87\ue989\ue98b\ue08d\ue48f늑ꊓ", num), ClipboardData.b("㱯\u1b71፳ṵ౷婹㭻౽\ue97f\ue681ꒃ입\ueb87\ue989\ue98b\ue08d\ue48f늑ꊓ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝醟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝醟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝銟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝銟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝鎟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝鎟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝钟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝钟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝閟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝閟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝隟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋뾍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝隟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋벍", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋벍", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝醟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝醟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝銟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝銟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝鎟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝鎟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝钟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝钟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝閟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝閟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ൽ\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝隟", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻\u2d7d\ue87f\ue381\ue083\uef85\ue687\ued89겋벍낏펑\uf793\uf595ﶗ\uf499\ue89b뺝隟", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ릇", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ릇", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꮙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꮙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꢙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꢙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꦙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꦙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꺙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꺙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꾙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꾙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗겙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗겙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ몇", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ몇", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꮙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꮙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꢙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꢙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꦙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꦙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꺙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꺙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꾙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꾙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻ች\ue97f\uf181\uf083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗겙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㉽\ue97f\uf181\uf083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗겙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ릇", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ릇", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꮙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꮙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꢙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꢙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꦙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꦙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꺙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꺙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꾙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꾙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ릇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗겙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ릇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗겙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ몇", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ몇", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꮙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꮙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꢙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꢙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꦙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꦙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꺙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꺙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꾙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꾙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ몇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗겙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ몇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗겙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ뮇", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ뮇", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ뮇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꮙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ뮇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꮙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ뮇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꢙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ뮇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꢙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ뮇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꦙ", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ뮇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꦙ", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ뮇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꺙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ뮇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꺙", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ뮇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꾙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ뮇ꪉ춋\ued8d\uf38f\uf791望\ue295궗", num));
			this.ᜃ.Add(ClipboardData.b("ᵯ\u1771\u1073ή൷\u1779屻\u197d\uf27f\ueb81\ue083ꚅ뮇ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗겙", num), ClipboardData.b("㵯\u1771\u1073ή൷\u1779屻㥽\uf27f\ueb81\ue083ꚅ뮇ꪉ춋\ued8d\uf38f\uf791望\ue295뢗겙", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ፱ٳᵵ塷ᙹᕻൽ\uf47f", num), ClipboardData.b("㑯፱ٳᵵ塷㙹ᕻൽ\uf47f", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ፱ٳᵵ塷ᙹᕻൽ\uf47fꊁ\ue583\ue585\ueb87\uef89\ue28b揄낏ꎑ", num), ClipboardData.b("㑯፱ٳᵵ塷㙹ᕻൽ\uf47fꊁ얃\ue585\ueb87\uef89\ue28b揄낏ꎑ", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ፱ٳᵵ塷ᙹᕻൽ\uf47fꊁ\ue583\ue585\ueb87\uef89\ue28b揄낏ꂑ", num), ClipboardData.b("㑯፱ٳᵵ塷㙹ᕻൽ\uf47fꊁ얃\ue585\ueb87\uef89\ue28b揄낏ꂑ", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ፱ٳᵵ塷ᙹᕻൽ\uf47fꊁ\ue583\ue585\ueb87\uef89\ue28b揄낏ꆑ", num), ClipboardData.b("㑯፱ٳᵵ塷㙹ᕻൽ\uf47fꊁ얃\ue585\ueb87\uef89\ue28b揄낏ꆑ", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ፱ٳᵵ塷ᙹᕻൽ\uf47fꊁ\ue583\ue585\ueb87\uef89\ue28b揄낏ꚑ", num), ClipboardData.b("㑯፱ٳᵵ塷㙹ᕻൽ\uf47fꊁ얃\ue585\ueb87\uef89\ue28b揄낏ꚑ", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ፱ٳᵵ塷ᙹᕻൽ\uf47fꊁ\ue583\ue585\ueb87\uef89\ue28b揄낏ꞑ", num), ClipboardData.b("㑯፱ٳᵵ塷㙹ᕻൽ\uf47fꊁ얃\ue585\ueb87\uef89\ue28b揄낏ꞑ", num));
			this.ᜃ.Add(ClipboardData.b("ᑯ፱ٳᵵ塷ᙹᕻൽ\uf47fꊁ\ue583\ue585\ueb87\uef89\ue28b揄낏꒑", num), ClipboardData.b("㑯፱ٳᵵ塷㙹ᕻൽ\uf47fꊁ얃\ue585\ueb87\uef89\ue28b揄낏꒑", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uf181\uec83\ue785\uec87\ue389\ue28b\ue98d", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ톁\uec83\ue785\uec87\ue389\ue28b\ue98d", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uf181\uec83\ue785\uec87\ue389\ue28b\ue98d낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝醟", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ톁\uec83\ue785\uec87\ue389\ue28b\ue98d낏펑\uf793\uf595ﶗ\uf499\ue89b뺝醟", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uf181\uec83\ue785\uec87\ue389\ue28b\ue98d낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝銟", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ톁\uec83\ue785\uec87\ue389\ue28b\ue98d낏펑\uf793\uf595ﶗ\uf499\ue89b뺝銟", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uf181\uec83\ue785\uec87\ue389\ue28b\ue98d낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝鎟", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ톁\uec83\ue785\uec87\ue389\ue28b\ue98d낏펑\uf793\uf595ﶗ\uf499\ue89b뺝鎟", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uf181\uec83\ue785\uec87\ue389\ue28b\ue98d낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝钟", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ톁\uec83\ue785\uec87\ue389\ue28b\ue98d낏펑\uf793\uf595ﶗ\uf499\ue89b뺝钟", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uf181\uec83\ue785\uec87\ue389\ue28b\ue98d낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝閟", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ톁\uec83\ue785\uec87\ue389\ue28b\ue98d낏펑\uf793\uf595ﶗ\uf499\ue89b뺝閟", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uf181\uec83\ue785\uec87\ue389\ue28b\ue98d낏\uf391\uf793\uf595ﶗ\uf499\ue89b뺝隟", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ톁\uec83\ue785\uec87\ue389\ue28b\ue98d낏펑\uf793\uf595ﶗ\uf499\ue89b뺝隟", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uee81\ued83\uf585ﲇ", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ캁\ued83\uf585ﲇ", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uee81\ued83\uf585ﲇꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꮙ", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ캁\ued83\uf585ﲇꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꮙ", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uee81\ued83\uf585ﲇꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꢙ", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ캁\ued83\uf585ﲇꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꢙ", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uee81\ued83\uf585ﲇꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꦙ", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ캁\ued83\uf585ﲇꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꦙ", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uee81\ued83\uf585ﲇꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꺙", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ캁\ued83\uf585ﲇꪉ춋\ued8d\uf38f\uf791望\ue295뢗꺙", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uee81\ued83\uf585ﲇꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꾙", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ캁\ued83\uf585ﲇꪉ춋\ued8d\uf38f\uf791望\ue295뢗꾙", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\uee81\ued83\uf585ﲇꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗겙", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ캁\ued83\uf585ﲇꪉ춋\ued8d\uf38f\uf791望\ue295뢗겙", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\ue581\uf683\uef85\uec87", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ얁\uf683\uef85\uec87", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\ue581\uf683\uef85\uec87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꮙ", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ얁\uf683\uef85\uec87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꮙ", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\ue581\uf683\uef85\uec87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꢙ", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ얁\uf683\uef85\uec87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꢙ", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\ue581\uf683\uef85\uec87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗ꦙ", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ얁\uf683\uef85\uec87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗ꦙ", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\ue581\uf683\uef85\uec87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꺙", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ얁\uf683\uef85\uec87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꺙", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\ue581\uf683\uef85\uec87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗꾙", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ얁\uf683\uef85\uec87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗꾙", num));
			this.ᜃ.Add(ClipboardData.b("፯ᵱᡳ\u1975\u0a77ᱹॻችꁿ\ue581\uf683\uef85\uec87ꪉ\ued8b\ued8d\uf38f\uf791望\ue295뢗겙", num), ClipboardData.b("㍯ᵱᡳ\u1975\u0a77ᱹॻችꁿ얁\uf683\uef85\uec87ꪉ춋\ued8d\uf38f\uf791望\ue295뢗겙", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹佻\u1a7dꁿ\ue781\ue283\ue085\ued87\ue989\uf88bﶍ낏ꎑ", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹佻㩽ꁿ\ue781\ue283\ue085\ued87\ue989\uf88bﶍ낏ꎑ", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹佻\u1a7dꁿ\ue781\ue283\ue085\ued87\ue989\uf88bﶍ낏ꂑ", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹佻㩽ꁿ\ue781\ue283\ue085\ued87\ue989\uf88bﶍ낏ꂑ", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹佻\u1a7dꁿ\ue781\ue283\ue085\ued87\ue989\uf88bﶍ낏ꆑ", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹佻㩽ꁿ\ue781\ue283\ue085\ued87\ue989\uf88bﶍ낏ꆑ", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύች\ue17f\uf181\uf783\uef85\ueb87ꪉ붋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ች\ue17f\uf181\uf783\uef85\ueb87ꪉ붋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύች\ue17f\uf181\uf783\uef85\ueb87ꪉ뺋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ች\ue17f\uf181\uf783\uef85\ueb87ꪉ뺋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύች\ue17f\uf181\uf783\uef85\ueb87ꪉ뾋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ች\ue17f\uf181\uf783\uef85\ueb87ꪉ뾋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύች\ue17f\uf181\uf783\uef85\ueb87ꪉ뢋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ች\ue17f\uf181\uf783\uef85\ueb87ꪉ뢋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uec7f\ued81\uf683\ue085ﶇ\ue689겋뾍", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uec7f\ued81\uf683\ue085ﶇ\ue689겋뾍", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uec7f\ued81\uf683\ue085ﶇ\ue689겋벍", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uec7f\ued81\uf683\ue085ﶇ\ue689겋벍", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uec7f\ued81\uf683\ue085ﶇ\ue689겋붍", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uec7f\ued81\uf683\ue085ﶇ\ue689겋붍", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uec7f\uf781\ue983\ue885ﮇꪉ붋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uec7f\uf781\ue983\ue885ﮇꪉ붋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uec7f\uf781\ue983\ue885ﮇꪉ뺋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uec7f\uf781\ue983\ue885ﮇꪉ뺋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uec7f\uf781\ue983\ue885ﮇꪉ뾋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uec7f\uf781\ue983\ue885ﮇꪉ뾋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uec7f\uf781\ue983\ue885ﮇꪉ뢋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uec7f\uf781\ue983\ue885ﮇꪉ뢋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uec7f\uf781\ue983\ue885ﮇꪉ릋", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uec7f\uf781\ue983\ue885ﮇꪉ릋", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ύᅽ\uee7f\uf681\ue183\ueb85\uf887\ue589ﺋ\uef8d\ue28f\ueb91", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㽻ᅽ\uee7f\uf681\ue183\ueb85\uf887\ue589ﺋ\uef8d\ue28f\ueb91", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u197bች\ue57f\ue581\ue583\ue885ﲇ", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㥻ች\ue57f\ue581\ue583\ue885ﲇ", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681ꒃ랅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681ꒃ랅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681ꒃ뒅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681ꒃ뒅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681ꒃ떅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681ꒃ떅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681ꒃ늅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681ꒃ늅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681ꒃ뎅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681ꒃ뎅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681ꒃ낅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681ꒃ낅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681ꒃ놅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681ꒃ놅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹᭻౽\ue97f\ue681ꒃ뺅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹㭻౽\ue97f\ue681ꒃ뺅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ၻ\u177d\uf37f\uf681ꒃ랅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ほ\u177d\uf37f\uf681ꒃ랅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ၻ\u177d\uf37f\uf681ꒃ뒅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ほ\u177d\uf37f\uf681ꒃ뒅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ၻ\u177d\uf37f\uf681ꒃ떅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ほ\u177d\uf37f\uf681ꒃ떅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ၻ\u177d\uf37f\uf681ꒃ늅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ほ\u177d\uf37f\uf681ꒃ늅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ၻ\u177d\uf37f\uf681ꒃ뎅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ほ\u177d\uf37f\uf681ꒃ뎅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ၻ\u177d\uf37f\uf681ꒃ낅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ほ\u177d\uf37f\uf681ꒃ낅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ၻ\u177d\uf37f\uf681ꒃ놅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ほ\u177d\uf37f\uf681ꒃ놅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ၻ\u177d\uf37f\uf681ꒃ뺅", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ほ\u177d\uf37f\uf681ꒃ뺅", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹౻౽\uef7f\ue481\ue183\uf585ﮇ\ue389\ue38b\ue08d\uf18fﺑ", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹ⱻ౽\uef7f\ue481\ue183\uf585ﮇ\ue389\ue38b\ue08d\uf18fﺑ", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u0f7b\u177d\ued7f\uf281\ue883\ue385ꢇ뮉", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⽻\u177d\ued7f\uf281\ue883\ue385ꢇ뮉", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u0f7b\u177d\ued7f\uf281\ue883\ue385ꢇ뢉", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⽻\u177d\ued7f\uf281\ue883\ue385ꢇ뢉", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u0f7b\u177d\ued7f\uf281\ue883\ue385ꢇ릉", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⽻\u177d\ued7f\uf281\ue883\ue385ꢇ릉", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u0f7b\u0b7d\ue27f\uf681\ue883\ue385ꢇ뮉", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⽻\u0b7d\ue27f\uf681\ue883\ue385ꢇ뮉", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u0f7b\u0b7d\ue27f\uf681\ue883\ue385ꢇ뢉", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⽻\u0b7d\ue27f\uf681\ue883\ue385ꢇ뢉", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹ࡻᙽ\ue57f\uef81\ue183", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⡻ᙽ\ue57f\uef81\ue183", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u0b7b᭽\ue27fꊁ떃", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⭻᭽\ue27fꊁ떃", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u0b7b᭽\ue27fꊁ뚃", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⭻᭽\ue27fꊁ뚃", num));
			this.ᜃ.Add(ClipboardData.b("ѯ፱ᙳ\u1a75ᵷ婹\u0b7b᭽\ue27fꊁ랃", num), ClipboardData.b("⑯፱ᙳ\u1a75ᵷ婹⭻᭽\ue27fꊁ랃", num));
		}

		// Token: 0x06001E4B RID: 7755 RVA: 0x001E0148 File Offset: 0x001DF148
		private void ᜀ()
		{
			int num = 15;
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜄ = new Dictionary<string, int>();
			this.ᜄ.Add(ClipboardData.b("᭴ᡶ\u0b78ᙺᱼ\u137e", num), 0);
			this.ᜄ.Add(ClipboardData.b("ᅴቶὸ\u1a7aࡼ\u137e\uf580\uf382\ue484\uf586\ue888\uec8aﾌ\uee8e\ue190ﮒ\uf394\uf896\uf798\uef9a", num), 65);
			this.ᜄ.Add(ClipboardData.b("᭴ᡶ\u0a78\u0b7aᱼ᱾\ue880\ued82\ue284", num), 157);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680늂", num), 1);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680놂", num), 2);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680낂", num), 3);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680랂", num), 4);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680뚂", num), 5);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680떂", num), 6);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680뒂", num), 7);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680뮂", num), 8);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺᑼᅾ\ue680몂", num), 9);
			this.ᜄ.Add(ClipboardData.b("ŴṶ൸\u177a\u187c", num), 62);
			this.ᜄ.Add(ClipboardData.b("ٴɶ᭸\u0f7aᑼ\u0b7e\ued80\ue682", num), 74);
			this.ᜄ.Add(ClipboardData.b("ٴɶ᭸\u0f7aᅼ\u1a7e\ue480\uee82\uf584\uef86\ue888\uf88a\ue48cﲎ", num), 260);
			this.ᜄ.Add(ClipboardData.b("\u1074\u1a76ॸ፺ᱼ౾\ue880\uf082", num), 88);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976൸Ṻ፼౾\ue480\ue682\ue884\uf786\ue188\uea8aﺌ\ue68e\ue290", num), 261);
			this.ᜄ.Add(ClipboardData.b("ٴͶ\u0b78ᑺ፼\u187e", num), 87);
			this.ᜄ.Add(ClipboardData.b("Ѵɶᙸ\u0f7a\u187c", num), 180);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976൸Ṻ፼౾\ue480\uf282\uf084\ue886ﶈ\uee8a", num), 181);
			this.ᜄ.Add(ClipboardData.b("ٴɶ᭸\u0f7aᅼ\u1a7e\uf380\ue682\ue384\ue286ﮈ\uee8a\ue38c\uec8e\uf490", num), 262);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976൸Ṻ፼౾\ue480\uf182\ue084\ue186\uec88力\ue88c\ue18e\uf290\uf692", num), 263);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᙸၺॼᙾ\uf580\uef82\ue084", num), 264);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aർṾ\uf380\ue282\ue284\uf586\ue888ﮊ\ue58c", num), 179);
			this.ᜄ.Add(ClipboardData.b("ᙴᙶॸ\u0f7aᑼၾ\uef80", num), 34);
			this.ᜄ.Add(ClipboardData.b("\u1774Ṷ᭸\u177aᑼၾ\ue680\uf182\ue484\uf786\ue188\uf28a", num), 265);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78䩺", num), 19);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78䥺", num), 20);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78䡺", num), 21);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78佺", num), 22);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78乺", num), 23);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78䵺", num), 24);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78䱺", num), 25);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78䍺", num), 26);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78䉺", num), 27);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶ\u1a78፺\u187cṾ\ue580\uea82\ueb84\ue086", num), 266);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184", num), 154);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ౾\ue980\ue282\ue184\uee86\ue788\uec8a", num), 158);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ౾\ue980\ue282\ue184\uee86\ue788\uec8a\uec8c\uec8e\uf290\uf692ﮔ\ue396ꢘ", num), 172);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ౾\ue980\ue282\ue184\uee86\ue788\uec8a\uec8c\uec8e\uf290\uf692ﮔ\ue396ꮘ", num), 190);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ౾\ue980\ue282\ue184\uee86\ue788\uec8a\uec8c\uec8e\uf290\uf692ﮔ\ue396ꪘ", num), 204);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ౾\ue980\ue282\ue184\uee86\ue788\uec8a\uec8c\uec8e\uf290\uf692ﮔ\ue396궘", num), 218);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ౾\ue980\ue282\ue184\uee86\ue788\uec8a\uec8c\uec8e\uf290\uf692ﮔ\ue396겘", num), 232);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ౾\ue980\ue282\ue184\uee86\ue788\uec8a\uec8c\uec8e\uf290\uf692ﮔ\ue396꾘", num), 246);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u137e\ue880\uf082\uf184", num), 159);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u137e\ue880\uf082\uf184\ue686\uea88\ue88a\ue88c\ue18e\ue590ꊒ", num), 173);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u137e\ue880\uf082\uf184\ue686\uea88\ue88a\ue88c\ue18e\ue590ꆒ", num), 191);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u137e\ue880\uf082\uf184\ue686\uea88\ue88a\ue88c\ue18e\ue590ꂒ", num), 205);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u137e\ue880\uf082\uf184\ue686\uea88\ue88a\ue88c\ue18e\ue590Ꞓ", num), 219);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u137e\ue880\uf082\uf184\ue686\uea88\ue88a\ue88c\ue18e\ue590Ꚓ", num), 233);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u137e\ue880\uf082\uf184\ue686\uea88\ue88a\ue88c\ue18e\ue590ꖒ", num), 247);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u187e\uf380\uea82\ue184", num), 160);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u187e\uf380\uea82\ue184\ue686\uea88\ue88a\ue88c\ue18e\ue590ꊒ", num), 174);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u187e\uf380\uea82\ue184\ue686\uea88\ue88a\ue88c\ue18e\ue590ꆒ", num), 192);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u187e\uf380\uea82\ue184\ue686\uea88\ue88a\ue88c\ue18e\ue590ꂒ", num), 206);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u187e\uf380\uea82\ue184\ue686\uea88\ue88a\ue88c\ue18e\ue590Ꞓ", num), 220);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u187e\uf380\uea82\ue184\ue686\uea88\ue88a\ue88c\ue18e\ue590Ꚓ", num), 234);
			this.ᜄ.Add(ClipboardData.b("ᥴṶṸ፺ॼ\u187e\uf380\uea82\ue184\ue686\uea88\ue88a\ue88c\ue18e\ue590ꖒ", num), 248);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c뺎", num), 161);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c뺎\uf090\uf092\uf694\uf296\uf798\uef9a겜", num), 175);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c뺎\uf090\uf092\uf694\uf296\uf798\uef9a꾜", num), 193);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c뺎\uf090\uf092\uf694\uf296\uf798\uef9a꺜", num), 207);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c뺎\uf090\uf092\uf694\uf296\uf798\uef9aꦜ", num), 221);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c뺎\uf090\uf092\uf694\uf296\uf798\uef9aꢜ", num), 235);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c뺎\uf090\uf092\uf694\uf296\uf798\uef9aꮜ", num), 249);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c붎", num), 162);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c붎\uf090\uf092\uf694\uf296\uf798\uef9a겜", num), 176);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c붎\uf090\uf092\uf694\uf296\uf798\uef9a꾜", num), 194);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c붎\uf090\uf092\uf694\uf296\uf798\uef9a꺜", num), 208);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c붎\uf090\uf092\uf694\uf296\uf798\uef9aꦜ", num), 222);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c붎\uf090\uf092\uf694\uf296\uf798\uef9aꢜ", num), 236);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\uf280\ueb82\ue484\ue386\ue088\ue58a\uea8c붎\uf090\uf092\uf694\uf296\uf798\uef9aꮜ", num), 250);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뢈", num), 163);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194Ꚗ", num), 177);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꖖ", num), 195);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194꒖", num), 209);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꎖ", num), 223);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꊖ", num), 237);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꆖ", num), 251);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뮈", num), 164);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194Ꚗ", num), 182);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꖖ", num), 196);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194꒖", num), 210);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꎖ", num), 224);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꊖ", num), 238);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ued80\uea82\uf684\uf386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꆖ", num), 252);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뢈", num), 165);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194Ꚗ", num), 183);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꖖ", num), 197);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194꒖", num), 211);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꎖ", num), 225);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꊖ", num), 239);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뢈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꆖ", num), 253);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뮈", num), 166);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194Ꚗ", num), 184);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꖖ", num), 198);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194꒖", num), 212);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꎖ", num), 226);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꊖ", num), 240);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386뮈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꆖ", num), 254);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386몈", num), 167);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386몈\uea8a\uee8c\uec8e\uf490ﶒ\ue194Ꚗ", num), 185);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386몈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꖖ", num), 199);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386몈\uea8a\uee8c\uec8e\uf490ﶒ\ue194꒖", num), 213);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386몈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꎖ", num), 227);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386몈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꊖ", num), 241);
			this.ᜄ.Add(ClipboardData.b("ᡴቶᵸቺࡼቾ\ue680\uf182\uec84\ue386몈\uea8a\uee8c\uec8e\uf490ﶒ\ue194ꆖ", num), 255);
			this.ᜄ.Add(ClipboardData.b("ᅴᙶ\u0b78ၺᅼᙾ\uf280\uf782", num), 168);
			this.ᜄ.Add(ClipboardData.b("ᅴᙶ\u0b78ၺᅼᙾ\uf280\uf782\ue484\ue486\uea88\uee8a\ue38cﮎꂐ", num), 186);
			this.ᜄ.Add(ClipboardData.b("ᅴᙶ\u0b78ၺᅼᙾ\uf280\uf782\ue484\ue486\uea88\uee8a\ue38cﮎꎐ", num), 200);
			this.ᜄ.Add(ClipboardData.b("ᅴᙶ\u0b78ၺᅼᙾ\uf280\uf782\ue484\ue486\uea88\uee8a\ue38cﮎꊐ", num), 214);
			this.ᜄ.Add(ClipboardData.b("ᅴᙶ\u0b78ၺᅼᙾ\uf280\uf782\ue484\ue486\uea88\uee8a\ue38cﮎꖐ", num), 228);
			this.ᜄ.Add(ClipboardData.b("ᅴᙶ\u0b78ၺᅼᙾ\uf280\uf782\ue484\ue486\uea88\uee8a\ue38cﮎ꒐", num), 242);
			this.ᜄ.Add(ClipboardData.b("ᅴᙶ\u0b78ၺᅼᙾ\uf280\uf782\ue484\ue486\uea88\uee8a\ue38cﮎꞐ", num), 256);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\uf684\uef86\ue888\uef8a\ue48c\ue18e\uf690", num), 169);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\uf684\uef86\ue888\uef8a\ue48c\ue18e\uf690\uf292\uf694\uf496ﲘ\uf59a\ue99c꺞膠", num), 187);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\uf684\uef86\ue888\uef8a\ue48c\ue18e\uf690\uf292\uf694\uf496ﲘ\uf59a\ue99c궞", num), 201);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\uf684\uef86\ue888\uef8a\ue48c\ue18e\uf690\uf292\uf694\uf496ﲘ\uf59a\ue99c겞膠", num), 215);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\uf684\uef86\ue888\uef8a\ue48c\ue18e\uf690\uf292\uf694\uf496ﲘ\uf59a\ue99cꮞ", num), 229);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\uf684\uef86\ue888\uef8a\ue48c\ue18e\uf690\uf292\uf694\uf496ﲘ\uf59a\ue99cꪞ", num), 243);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\uf684\uef86\ue888\uef8a\ue48c\ue18e\uf690\uf292\uf694\uf496ﲘ\uf59a\ue99cꦞ", num), 257);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue984\uee86愈ﾊ", num), 170);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue984\uee86愈ﾊ\uec8c\uec8e\uf290\uf692ﮔ\ue396ꢘ", num), 188);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue984\uee86愈ﾊ\uec8c\uec8e\uf290\uf692ﮔ\ue396ꮘ", num), 202);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue984\uee86愈ﾊ\uec8c\uec8e\uf290\uf692ﮔ\ue396ꪘ", num), 216);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue984\uee86愈ﾊ\uec8c\uec8e\uf290\uf692ﮔ\ue396궘", num), 230);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue984\uee86愈ﾊ\uec8c\uec8e\uf290\uf692ﮔ\ue396겘", num), 244);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue984\uee86愈ﾊ\uec8c\uec8e\uf290\uf692ﮔ\ue396꾘", num), 258);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue284\uf586\ue088\uef8a", num), 171);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue284\uf586\ue088\uef8a\uec8c\uec8e\uf290\uf692ﮔ\ue396ꢘ", num), 189);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue284\uf586\ue088\uef8a\uec8c\uec8e\uf290\uf692ﮔ\ue396ꮘ", num), 203);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue284\uf586\ue088\uef8a\uec8c\uec8e\uf290\uf692ﮔ\ue396ꪘ", num), 217);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue284\uf586\ue088\uef8a\uec8c\uec8e\uf290\uf692ﮔ\ue396궘", num), 231);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue284\uf586\ue088\uef8a\uec8c\uec8e\uf290\uf692ﮔ\ue396겘", num), 245);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᕸᑺ\u0f7c\u197e\uf480\uef82\ue284\uf586\ue088\uef8a\uec8c\uec8e\uf290\uf692ﮔ\ue396꾘", num), 259);
			this.ᜄ.Add(ClipboardData.b("\u1774ᙶᕸ\u177aቼၾ\uef80\uf782\ue084ﾆﶈ", num), 153);
			this.ᜄ.Add(ClipboardData.b("\u1774᭶ᙸ\u187aᙼ\u0b7e\ue480ﮂ\uf184", num), 84);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᵸɺॼ\u1a7e呂\uf782", num), 66);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᵸɺॼ\u1a7e呂\uf782랄", num), 80);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᵸɺॼ\u1a7e呂\uf782뚄", num), 81);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᵸɺॼ\u1a7e呂\uf782\ue384\uee86ﮈ\uf88a歷\ue68eﾐ\uf792\uf094練\ued98", num), 77);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᵸɺॼ\u1a7e呂\uf782\ue384\uee86ﮈ\uf88a歷\ue68eﾐ\uf792\uf094練\ued98ꦚ", num), 78);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᵸɺॼ\u1a7e呂\uf782\uec84\ue986\ued88\uee8a\ue38cﮎ", num), 67);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᵸɺॼ\u1a7e呂\uf782\uec84\ue986\ued88\uee8a\ue38cﮎꎐ", num), 82);
			this.ᜄ.Add(ClipboardData.b("\u1774ᡶᵸɺॼ\u1a7e呂\uf782\uec84\ue986\ued88\uee8a\ue38cﮎꊐ", num), 83);
			this.ᜄ.Add(ClipboardData.b("ᙴ᭶ᙸࡺᑼᅾ\ue680", num), 63);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᑸᙺ\u187cᅾ\uf580\uf182\ue084\ue186\uec88力\ue88c\ue18e\uf290\uf692", num), 39);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᑸᙺ\u187cᅾ\uf580\uf082\uf084\ue586\ue388\uee8a\uee8cﮎ", num), 106);
			this.ᜄ.Add(ClipboardData.b("ᙴᡶᑸᙺ\u187cᅾ\uf580\uf782\ue084ﾆﶈ", num), 30);
			this.ᜄ.Add(ClipboardData.b("ᅴᙶ൸Ṻ", num), 76);
			this.ᜄ.Add(ClipboardData.b("ᅴᡶ\u1a78\u0e7aၼ\u1a7e\uef80\uf782\ue884\ue686麗", num), 89);
			this.ᜄ.Add(ClipboardData.b("\u1074婶ᑸ\u1a7aᑼ\u137e\uf280\uea82\ue284\ue986\ue888ﾊ\uf88cﶎ\uf490", num), 91);
			this.ᜄ.Add(ClipboardData.b("\u1074\u1976ᵸᕺቼ\u0b7e\ue480\uf182\ue084\ue186\uec88力\ue88c\ue18e\uf290\uf692", num), 42);
			this.ᜄ.Add(ClipboardData.b("\u1074\u1976ᵸᕺቼ\u0b7e\ue480\uf782\ue084ﾆﶈ", num), 43);
			this.ᜄ.Add(ClipboardData.b("\u1074\u1976\u0f78Ṻᅼၾ\uf180\ue682\ue484\ue386\ued88力\ue88cﲎ\ue290", num), 36);
			this.ᜄ.Add(ClipboardData.b("\u1074\u1976\u0f78Ṻᅼၾ\uf180\ue682\uf784\ue286ﶈﺊﾌ\ue18e", num), 37);
			this.ᜄ.Add(ClipboardData.b("፴ᡶᕸ\u177aቼࡾ\ue480\ue782\ued84ﺆ麗\uee8aﾌ\ue38e\uf890ﶒﺔ", num), 86);
			this.ᜄ.Add(ClipboardData.b("፴ᡶᙸ\u0f7a\u187cൾ", num), 32);
			this.ᜄ.Add(ClipboardData.b("፴ᡶᙸ\u0f7a፼ၾ\uf580\ue682\uf784\ue286\uef88\uee8aﾌ\uea8eﾐ\uf092\uf094", num), 38);
			this.ᜄ.Add(ClipboardData.b("፴ᡶᙸ\u0f7a፼ၾ\uf580\ue682\uf184\ue286\uf188ﾊ", num), 29);
			this.ᜄ.Add(ClipboardData.b("ᵴቶᡸὺ\u187cൾ", num), 31);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aᱼ᱾\uf380\uec82\ueb84ﺆ\ue488", num), 95);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aᱼ᭾\ue580\uf182\ue084\uf486愈", num), 96);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aṼᙾ\uf580\ue682", num), 97);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aṼၾ\ue580\ue682", num), 98);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177a\u197c\u1a7e\ue780\uea82\ueb84\uee86ﶈ\ue28a\ue28c\ue18e", num), 99);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aᙼ\u1a7e\uf880\ue182\uea84\ue686ﮈ\uef8a", num), 100);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aർൾ\ue480\ue582\uea84\uf586\ue488\uea8a歷ﮎ\uf490\uf792", num), 101);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177a\u0e7cṾ\uec80\uf382\ue984\ue286", num), 102);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aॼپ\uf180\ue682\uf284\uf586\ue088ﾊ\ue88cﶎ", num), 103);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177a\u0b7cṾ\uf380\uea82\ue484\ue586\ue588\uee8a", num), 104);
			this.ᜄ.Add(ClipboardData.b("ᵴ\u0e76ॸṺ\u0f7c\u137e\ue880\ued82\uee84", num), 85);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ乾", num), 10);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ䵾", num), 11);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ䱾", num), 12);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ䭾", num), 13);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ䩾", num), 14);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ䥾", num), 15);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ䡾", num), 16);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ䝾", num), 17);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ䙾", num), 18);
			this.ᜄ.Add(ClipboardData.b("ᱴ\u1976ᵸṺռ\u177e\ue480\ue282\ue184\uee86\ue788\uec8a", num), 33);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u1778Ṻ፼\u0a7e\uec80\ue182\ue084\uf586", num), 40);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a", num), 47);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a佼", num), 50);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a乼", num), 51);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a䥼", num), 52);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a䡼", num), 53);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aὼ\u0a7e\ued80\uef82\ue084\uf386", num), 48);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aὼ\u0a7e\ued80\uef82\ue084\uf386뮈", num), 54);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aὼ\u0a7e\ued80\uef82\ue084\uf386몈", num), 55);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aὼ\u0a7e\ued80\uef82\ue084\uf386불", num), 56);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aὼ\u0a7e\ued80\uef82\ue084\uf386번", num), 57);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aṼၾ\uef80\uf782\uec84\ue986ﲈ\uee8a", num), 68);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aṼၾ\uef80\uf782\uec84\ue986ﲈ\uee8a뾌", num), 69);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aṼၾ\uef80\uf782\uec84\ue986ﲈ\uee8a뺌", num), 70);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aṼၾ\uef80\uf782\uec84\ue986ﲈ\uee8a릌", num), 71);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7aṼၾ\uef80\uf782\uec84\ue986ﲈ\uee8a뢌", num), 72);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a፼\u0a7e\uec80\ue182\ue084\uf586", num), 49);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a፼\u0a7e\uec80\ue182\ue084\uf586뮈", num), 58);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a፼\u0a7e\uec80\ue182\ue084\uf586몈", num), 59);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a፼\u0a7e\uec80\ue182\ue084\uf586불", num), 60);
			this.ᜄ.Add(ClipboardData.b("ᥴṶ\u0a78\u0f7a፼\u0a7e\uec80\ue182\ue084\uf586번", num), 61);
			this.ᜄ.Add(ClipboardData.b("ᡴᙶ\u1a78ॺቼ\u0b7e\ue480ﮂ\uf184", num), 45);
			this.ᜄ.Add(ClipboardData.b("ᡴቶ\u0a78ࡺᱼ\u187e\ue480\ueb82\ue084\ue686\ued88\uee8aﾌ", num), 73);
			this.ᜄ.Add(ClipboardData.b("᭴ᡶᕸቺ\u0e7c\u0b7e", num), 107);
			this.ᜄ.Add(ClipboardData.b("᭴ᡶ\u0b78ᙺᱼ\u137e\ua980\uf482\ue084\ue586ꂈ", num), 94);
			this.ᜄ.Add(ClipboardData.b("᭴ᡶ\u0b78ᙺᱼ\u137e\ue880\ued82\ue184\ue286\ue788ﾊ", num), 28);
			this.ᜄ.Add(ClipboardData.b("᭴ᡶ൸Ṻᕼ\u1a7e\ue080\ue782\uec84\ue986\uee88", num), 79);
			this.ᜄ.Add(ClipboardData.b("մᙶṸṺ፼\u0a7e\uec80\ue182\ue084\uf586", num), 41);
			this.ᜄ.Add(ClipboardData.b("մ᭶ᡸ\u187a\u187c\u177e\uee80\uef82\ue184\ue286ﮈﾊ\ue88c\uf78e\ue590", num), 156);
			this.ᜄ.Add(ClipboardData.b("մ᭶ᡸቺ፼\u0b7e\ue480ﮂ\uf184", num), 90);
			this.ᜄ.Add(ClipboardData.b("ٴᙶᕸ\u0e7aॼṾ\uf580\uea82\uea84\ue986", num), 75);
			this.ᜄ.Add(ClipboardData.b("ٴṶṸᕺᱼ\u0b7e\uf480\uf182\ue084", num), 64);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c䱾\ue580\ue682\ue384\ue186\uec88\ue88a歷ﲎꂐ", num), 142);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c䱾\ue580\ue682\ue384\ue186\uec88\ue88a歷ﲎꎐ", num), 143);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c䱾\ue580\ue682\ue384\ue186\uec88\ue88a歷ﲎꊐ", num), 144);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\ued80\ue282\uf684\uf486\ue088\ue88a벌", num), 114);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\ued80\ue282\uf684\uf486\ue088\ue88a뾌", num), 115);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\ued80\ue282\uf684\uf486\ue088\ue88a뺌", num), 116);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\ued80\ue282\uf684\uf486\ue088\ue88a릌", num), 117);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\uef82\uea84\uf586\uef88ﺊ\ue18c뺎", num), 118);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\uef82\uea84\uf586\uef88ﺊ\ue18c붎", num), 119);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\uef82\uea84\uf586\uef88ﺊ\ue18c벎", num), 120);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\uef82\uf084\uea86\ue788\uf88a벌", num), 121);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\uef82\uf084\uea86\ue788\uf88a뾌", num), 122);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\uef82\uf084\uea86\ue788\uf88a뺌", num), 123);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\uef82\uf084\uea86\ue788\uf88a릌", num), 124);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\uef82\uf084\uea86\ue788\uf88a뢌", num), 125);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c᱾\uee80\ued82\uf184\ue286\ue488ﮊ\ue28cﶎ\uf090\ue192\uec94", num), 145);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u1a7e\ued80\ue682\ue284\ue686\ue788ﾊ", num), 146);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184뚆", num), 126);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184떆", num), 127);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184뒆", num), 128);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184뎆", num), 129);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184늆", num), 130);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184놆", num), 131);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184낆", num), 132);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u187e\uf380\uea82\ue184뾆", num), 133);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u137e\ue880\uf082\uf184뚆", num), 134);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u137e\ue880\uf082\uf184떆", num), 135);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u137e\ue880\uf082\uf184뒆", num), 136);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u137e\ue880\uf082\uf184뎆", num), 137);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u137e\ue880\uf082\uf184늆", num), 138);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u137e\ue880\uf082\uf184놆", num), 139);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u137e\ue880\uf082\uf184낆", num), 140);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u137e\ue880\uf082\uf184뾆", num), 141);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187cᅾ\uee80\uf182\ue884\ue686\ue588", num), 105);
			this.ᜄ.Add(ClipboardData.b("᭴ᡶ\u0b78ᙺᱼ\u137e\uf580\ue282\ue784\ueb86\uec88", num), 105);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187cၾ\ue780\ue282\uf084\uf386\ue188\ue48aﾌ\ue68e\ue590朗\uf094\ue496", num), 44);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187cၾ\ue780\ue582\uec84\ue086ﲈ力\ue88cﲎ", num), 35);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u0f7e\uf380\uec82\ue384\ue286愈\uf88a\ue48c\ue08eﾐ\uf292璉", num), 147);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c౾\ue880\uee82\uf584\ueb86\uec88몊", num), 111);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c౾\ue880\uee82\uf584\ueb86\uec88릊", num), 112);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c౾\ue880\uee82\uf584\ueb86\uec88뢊", num), 113);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c౾\uf480\ue182\uf184\ueb86\uec88몊", num), 148);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c౾\uf480\ue182\uf184\ueb86\uec88릊", num), 149);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187c\u0b7e\ue980\ue682\ue884\ue286", num), 155);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187cࡾ\ue480\ue182뒄", num), 150);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187cࡾ\ue480\ue182랄", num), 151);
			this.ᜄ.Add(ClipboardData.b("Ŵᙶ᭸\u177a\u187cࡾ\ue480\ue182뚄", num), 152);
			this.ᜄ.Add(ClipboardData.b("Ŵᡶᡸ፺\u187cṾ\ue580\uea82\ueb84\ue086", num), 46);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aॼၾ\uf180\uec82\ue384\ue186\ue688力\ue08c", num), 92);
			this.ᜄ.Add(ClipboardData.b("ᵴͶᑸ\u177aὼၾ\uf580\uf782\uea84\uea86\ue688\ued8a\ueb8c\ue08e\ue390ﺒ", num), 93);
			this.ᜄ.Add(ClipboardData.b("ݴቶ\u0f78ቺ\u0e7cᙾ\uee80\ued82", num), 178);
			this.ᜄ.Add(ClipboardData.b("\u1a74ɶ൸\u177aᑼᅾ\ue480\uef82\uec84\uf486ﶈ몊", num), 108);
			this.ᜄ.Add(ClipboardData.b("\u1a74ɶ൸\u177aᑼᅾ\ue480\uef82\uec84\uf486ﶈ릊", num), 109);
			this.ᜄ.Add(ClipboardData.b("\u1a74ɶ൸\u177aᑼᅾ\ue480\uef82\uec84\uf486ﶈ뢊", num), 110);
		}

		// Token: 0x06001E4C RID: 7756 RVA: 0x001E1F74 File Offset: 0x001E0F74
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 14;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			writer.WriteValue(ClipboardData.b("㩳\u1775ᕷό", num), this.Name);
			writer.WriteValue(ClipboardData.b("❳ɵŷᙹ\u197b㝽\ue47f", num), this.ᜀ);
			writer.WriteValue(ClipboardData.b("s\u0f75ࡷό", num), this.StyleType);
		}

		// Token: 0x06001E4D RID: 7757 RVA: 0x001E200C File Offset: 0x001E100C
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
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
			this.ᜁ = reader.ReadString(ClipboardData.b("㩳\u1775ᕷό", num));
			this.ᜀ = reader.ReadInt(ClipboardData.b("❳ɵŷᙹ\u197b㝽\ue47f", num));
		}

		// Token: 0x06001E4E RID: 7758 RVA: 0x001E2084 File Offset: 0x001E1084
		protected override void InitXDLSHolder()
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			base.XDLSHolder.EnableID = true;
			base.XDLSHolder.AddRefElement(ClipboardData.b("ᕶᡸࡺ\u187c", num), this.m_baseStyle);
			base.XDLSHolder.AddElement(ClipboardData.b("ᑶᅸ\u1a7a\u0f7cṾ\ue280\uf782\ue084\uf586ꒈ\ued8a\ue28cﶎﲐ\uf292\ue194", num), this.m_chFormat);
		}

		// Token: 0x06001E4F RID: 7759 RVA: 0x001E2114 File Offset: 0x001E1114
		protected override void RestoreReference(string name, int index)
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_006F;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0042;
					}
					if (false)
					{
					}
					break;
				case 2:
					this.m_baseStyle = base.Document.Styles[index];
					num = 0;
					continue;
				}
				IL_0042:
				if (index <= -1)
				{
					return;
				}
				num = 2;
			}
			IL_006F:
			if (true)
			{
			}
		}

		// Token: 0x04001FA0 RID: 8096
		protected const int DEF_USER_STYLE_ID = 4094;

		// Token: 0x04001FA1 RID: 8097
		private new int ᜀ;

		// Token: 0x04001FA2 RID: 8098
		private string ᜁ;

		// Token: 0x04001FA3 RID: 8099
		protected IStyle m_baseStyle;

		// Token: 0x04001FA4 RID: 8100
		protected CharacterFormat m_chFormat;

		// Token: 0x04001FA5 RID: 8101
		protected string m_nextStyle;

		// Token: 0x04001FA6 RID: 8102
		protected string m_linkStyle;

		// Token: 0x04001FA7 RID: 8103
		protected bool m_isPrimaryStyle;

		// Token: 0x04001FA8 RID: 8104
		protected bool m_isSemiHidden;

		// Token: 0x04001FA9 RID: 8105
		protected bool m_unhideWhenUsed;

		// Token: 0x04001FAA RID: 8106
		protected bool m_isCustom;

		// Token: 0x04001FAB RID: 8107
		internal WordStyleType ᜂ;

		// Token: 0x04001FAC RID: 8108
		protected byte[] m_tapx;

		// Token: 0x04001FAD RID: 8109
		private Dictionary<string, string> ᜃ;

		// Token: 0x04001FAE RID: 8110
		private Dictionary<string, int> ᜄ;

		// Token: 0x02000495 RID: 1173
		public class BuiltinStyleLoader
		{
			// Token: 0x0600401A RID: 16410 RVA: 0x003B108C File Offset: 0x003B008C
			internal static void ᜀ(IStyle A_0, BuiltinStyle A_1)
			{
				int num = 1;
				switch (0)
				{
				default:
				{
					XmlReader xmlReader;
					for (;;)
					{
						Style.BuiltinStyleLoader.ᜀ();
						Style.BuiltinStyleLoader.ᜅ.Position = 0L;
						xmlReader = new XmlTextReader(Style.BuiltinStyleLoader.ᜅ);
						int num2 = 10;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_014B;
							case 1:
								if (!(xmlReader.Name != ClipboardData.b("զᱨɪŬ\u1b6eᡰᵲ塴Ѷ൸ɺᅼ\u1a7e\uf280", num)))
								{
									num2 = 4;
									continue;
								}
								xmlReader.Read();
								num2 = 3;
								continue;
							case 2:
								goto IL_00D7;
							case 3:
								goto IL_00D9;
							case 4:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_008A;
								default:
								{
									if (false)
									{
									}
									xmlReader.Read();
									string text = Style.ᜁ(A_1);
									string text2 = string.Empty;
									num2 = 0;
									continue;
								}
								}
								break;
							case 5:
								if (xmlReader.NodeType == XmlNodeType.Element)
								{
									num2 = 11;
									continue;
								}
								xmlReader.Read();
								num2 = 6;
								continue;
							case 6:
								goto IL_014B;
							case 7:
							{
								if (true)
								{
								}
								string text;
								string text2;
								if (text2 == text)
								{
									num2 = 2;
									continue;
								}
								xmlReader.Skip();
								num2 = 12;
								continue;
							}
							case 8:
								return;
							case 9:
								if (xmlReader.EOF)
								{
									num2 = 8;
									continue;
								}
								num2 = 5;
								continue;
							case 10:
								goto IL_00D9;
							case 11:
							{
								string text2 = xmlReader.GetAttribute(ClipboardData.b("⥦ࡨ٪\u086c", num));
								num2 = 7;
								continue;
							}
							case 12:
								goto IL_008A;
							}
							break;
							IL_00D9:
							num2 = 1;
							continue;
							IL_014B:
							num2 = 9;
							continue;
							IL_008A:
							goto IL_014B;
						}
					}
					IL_00D7:
					XDLSReader xdlsreader = new XDLSReader(xmlReader);
					xdlsreader.ReadChildElement(A_0);
					return;
				}
				}
			}

			// Token: 0x0600401B RID: 16411 RVA: 0x003B1270 File Offset: 0x003B0270
			private static void ᜀ()
			{
				int num = 17;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (Style.BuiltinStyleLoader.ᜅ == null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0049;
					case 1:
					{
						Assembly executingAssembly = Assembly.GetExecutingAssembly();
						executingAssembly.GetManifestResourceNames();
						Style.BuiltinStyleLoader.ᜅ = executingAssembly.GetManifestResourceStream(ClipboardData.b("⑶ॸቺ\u0f7c\u1a7e꾀잂\uea84\ue486ꞈ\ud98a\ue88cﲎﺐ\ue692\ue794\uf496ﲘ\ue89a뎜ﶞ풠쪢즤펦삨얪肬\udcae얰쪲\ud9b4튶쪸閺얼튾귀", num));
						num2 = 2;
						continue;
					}
					case 2:
						goto IL_0049;
					case 3:
						goto IL_008E;
					case 4:
						if (Style.BuiltinStyleLoader.ᜅ == null)
						{
							num2 = 3;
							continue;
						}
						return;
					case 6:
						return;
					}
					if (Style.BuiltinStyleLoader.ᜅ != null)
					{
						num2 = 6;
						continue;
					}
					num2 = 0;
					continue;
					IL_0049:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
				return;
				IL_008E:
				throw new Exception(ClipboardData.b("╶ᱸࡺቼ\u0a7e\uf380\ue082\ue084Ꞇ\uef88\ue28a\ue18c\uea8e놐\uf192\ue094ﺖ\uf598\uef9a\uf49c\uf19e負킢톤\udea6얨캪\udeac膮즰\udeb2\ud9b4鞶ힸ풺즼龾Ꟁ곂냄꧆귈\ue5ca", num));
			}

			// Token: 0x0600401C RID: 16412 RVA: 0x003B1378 File Offset: 0x003B0378
			internal static bool ᜀ(BuiltinStyle A_0)
			{
				bool flag;
				for (;;)
				{
					flag = false;
					int num = 0;
					int num2 = 6;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00A4;
						case 1:
							return flag;
						case 2:
							if (num >= 10)
							{
								num2 = 3;
								continue;
							}
							num2 = 4;
							continue;
						case 3:
							return flag;
						case 4:
							if (A_0.ToString() == ((DefaultListStyle)num).ToString())
							{
								num2 = 5;
								continue;
							}
							num++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0068;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							break;
						case 5:
							flag = true;
							goto IL_0068;
						case 6:
							goto IL_00A4;
						}
						break;
						IL_0068:
						num2 = 1;
						continue;
						IL_00A4:
						if (true)
						{
						}
						num2 = 2;
					}
				}
				return flag;
			}

			// Token: 0x0600401D RID: 16413 RVA: 0x003B1450 File Offset: 0x003B0450
			internal static void ᜀ(IStyle A_0, DefaultTableStyle A_1)
			{
				A_0.Name = Style.ᜀ(A_1);
				switch (A_1)
				{
				case DefaultTableStyle.TableNormal:
					Style.BuiltinStyleLoader.ᜬ(A_0);
					return;
				case DefaultTableStyle.TableGrid:
					Style.BuiltinStyleLoader.ᜫ(A_0);
					return;
				case DefaultTableStyle.LightShading:
					Style.BuiltinStyleLoader.ᜄ(A_0, Color.Black, Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 192, 192, 192));
					return;
				case DefaultTableStyle.LightShadingAccent1:
					Style.BuiltinStyleLoader.ᜄ(A_0, Color.FromArgb(255, 54, 95, 145), Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 211, 223, 238));
					return;
				case DefaultTableStyle.LightShadingAccent2:
					Style.BuiltinStyleLoader.ᜄ(A_0, Color.FromArgb(255, 148, 54, 52), Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 239, 211, 210));
					return;
				case DefaultTableStyle.LightShadingAccent3:
					Style.BuiltinStyleLoader.ᜄ(A_0, Color.FromArgb(255, 118, 146, 60), Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 230, 238, 213));
					return;
				case DefaultTableStyle.LightShadingAccent4:
					Style.BuiltinStyleLoader.ᜄ(A_0, Color.FromArgb(255, 95, 73, 122), Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 223, 216, 232));
					return;
				case DefaultTableStyle.LightShadingAccent5:
					Style.BuiltinStyleLoader.ᜄ(A_0, Color.FromArgb(255, 49, 132, 155), Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 210, 234, 241));
					return;
				case DefaultTableStyle.LightShadingAccent6:
					Style.BuiltinStyleLoader.ᜄ(A_0, Color.FromArgb(255, 227, 108, 10), Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 253, 228, 208));
					return;
				case DefaultTableStyle.LightList:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 0, 0, 0), Color.Black);
					return;
				case DefaultTableStyle.LightListAccent1:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 79, 129, 189));
					return;
				case DefaultTableStyle.LightListAccent2:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 192, 80, 77));
					return;
				case DefaultTableStyle.LightListAccent3:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 155, 187, 89));
					return;
				case DefaultTableStyle.LightListAccent4:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 128, 100, 162));
					return;
				case DefaultTableStyle.LightListAccent5:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 75, 172, 198));
					return;
				case DefaultTableStyle.LightListAccent6:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 247, 150, 70));
					return;
				case DefaultTableStyle.LightGrid:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 192, 192, 192));
					return;
				case DefaultTableStyle.LightGridAccent1:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 211, 223, 238));
					return;
				case DefaultTableStyle.LightGridAccent2:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 239, 211, 210));
					return;
				case DefaultTableStyle.LightGridAccent3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 230, 238, 213));
						return;
					}
					break;
				case DefaultTableStyle.LightGridAccent4:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 223, 216, 232));
					return;
				case DefaultTableStyle.LightGridAccent5:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 210, 234, 241));
					return;
				case DefaultTableStyle.LightGridAccent6:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 253, 228, 208));
					return;
				case DefaultTableStyle.MediumShading1:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 64, 64, 64), Color.Black, Color.FromArgb(255, 192, 192, 192));
					return;
				case DefaultTableStyle.MediumShading1Accent1:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 123, 160, 205), Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 211, 223, 238));
					return;
				case DefaultTableStyle.MediumShading1Accent2:
					break;
				case DefaultTableStyle.MediumShading1Accent3:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 179, 204, 130), Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 230, 238, 213));
					return;
				case DefaultTableStyle.MediumShading1Accent4:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 159, 138, 185), Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 223, 216, 232));
					return;
				case DefaultTableStyle.MediumShading1Accent5:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 120, 192, 212), Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 210, 234, 241));
					return;
				case DefaultTableStyle.MediumShading1Accent6:
					Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 249, 176, 116), Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 253, 228, 208));
					return;
				case DefaultTableStyle.MediumShading2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.Black);
					return;
				case DefaultTableStyle.MediumShading2Accent1:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 79, 129, 189));
					return;
				case DefaultTableStyle.MediumShading2Accent2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 192, 80, 77));
					return;
				case DefaultTableStyle.MediumShading2Accent3:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 155, 187, 89));
					return;
				case DefaultTableStyle.MediumShading2Accent4:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 128, 100, 162));
					return;
				case DefaultTableStyle.MediumShading2Accent5:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 75, 172, 198));
					return;
				case DefaultTableStyle.MediumShading2Accent6:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 247, 150, 70));
					return;
				case DefaultTableStyle.MediumList1:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 192, 192, 192));
					return;
				case DefaultTableStyle.MediumList1Accent1:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 211, 223, 238));
					return;
				case DefaultTableStyle.MediumList1Accent2:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 239, 211, 210));
					return;
				case DefaultTableStyle.MediumList1Accent3:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 230, 238, 213));
					return;
				case DefaultTableStyle.MediumList1Accent4:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 223, 216, 232));
					return;
				case DefaultTableStyle.MediumList1Accent5:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 210, 234, 241));
					return;
				case DefaultTableStyle.MediumList1Accent6:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 253, 228, 208));
					return;
				case DefaultTableStyle.MediumList2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 192, 192, 192));
					return;
				case DefaultTableStyle.MediumList2Accent1:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 211, 223, 238));
					return;
				case DefaultTableStyle.MediumList2Accent2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 239, 211, 210));
					return;
				case DefaultTableStyle.MediumList2Accent3:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 230, 238, 213));
					return;
				case DefaultTableStyle.MediumList2Accent4:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 223, 216, 232));
					return;
				case DefaultTableStyle.MediumList2Accent5:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 210, 234, 241));
					return;
				case DefaultTableStyle.MediumList2Accent6:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 253, 228, 208));
					return;
				case DefaultTableStyle.MediumGrid1:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 64, 64, 64), Color.FromArgb(255, 192, 192, 192), Color.FromArgb(255, 128, 128, 128));
					return;
				case DefaultTableStyle.MediumGrid1Accent1:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 123, 160, 205), Color.FromArgb(255, 211, 223, 238), Color.FromArgb(255, 167, 191, 222));
					return;
				case DefaultTableStyle.MediumGrid1Accent2:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 207, 123, 121), Color.FromArgb(255, 239, 211, 210), Color.FromArgb(255, 223, 167, 166));
					return;
				case DefaultTableStyle.MediumGrid1Accent3:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 179, 204, 130), Color.FromArgb(255, 230, 238, 213), Color.FromArgb(255, 205, 221, 172));
					return;
				case DefaultTableStyle.MediumGrid1Accent4:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 159, 138, 185), Color.FromArgb(255, 223, 216, 232), Color.FromArgb(255, 191, 177, 208));
					return;
				case DefaultTableStyle.MediumGrid1Accent5:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 120, 192, 212), Color.FromArgb(255, 210, 234, 241), Color.FromArgb(255, 165, 213, 226));
					return;
				case DefaultTableStyle.MediumGrid1Accent6:
					Style.BuiltinStyleLoader.ᜂ(A_0, Color.FromArgb(255, 249, 176, 116), Color.FromArgb(255, 253, 228, 208), Color.FromArgb(255, 251, 202, 162));
					return;
				case DefaultTableStyle.MediumGrid2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 192, 192, 192), Color.FromArgb(255, 230, 230, 230), Color.FromArgb(255, 204, 204, 204), Color.FromArgb(255, 128, 128, 128));
					return;
				case DefaultTableStyle.MediumGrid2Accent1:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 211, 223, 238), Color.FromArgb(255, 237, 242, 248), Color.FromArgb(255, 219, 229, 241), Color.FromArgb(255, 167, 191, 222));
					return;
				case DefaultTableStyle.MediumGrid2Accent2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 239, 211, 210), Color.FromArgb(255, 248, 237, 237), Color.FromArgb(255, 242, 219, 219), Color.FromArgb(255, 223, 167, 166));
					return;
				case DefaultTableStyle.MediumGrid2Accent3:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 230, 238, 213), Color.FromArgb(255, 245, 248, 238), Color.FromArgb(255, 234, 241, 221), Color.FromArgb(255, 205, 221, 172));
					return;
				case DefaultTableStyle.MediumGrid2Accent4:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 223, 216, 232), Color.FromArgb(255, 242, 239, 246), Color.FromArgb(255, 229, 223, 236), Color.FromArgb(255, 191, 177, 208));
					return;
				case DefaultTableStyle.MediumGrid2Accent5:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 210, 234, 241), Color.FromArgb(255, 237, 246, 249), Color.FromArgb(255, 218, 238, 243), Color.FromArgb(255, 165, 213, 226));
					return;
				case DefaultTableStyle.MediumGrid2Accent6:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 253, 228, 208), Color.FromArgb(255, 254, 244, 236), Color.FromArgb(255, 253, 233, 217), Color.FromArgb(255, 251, 202, 162));
					return;
				case DefaultTableStyle.MediumGrid3:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 192, 192, 192), Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 128, 128, 128));
					return;
				case DefaultTableStyle.MediumGrid3Accent1:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 211, 223, 238), Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 167, 191, 222));
					return;
				case DefaultTableStyle.MediumGrid3Accent2:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 239, 211, 210), Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 223, 167, 166));
					return;
				case DefaultTableStyle.MediumGrid3Accent3:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 230, 238, 213), Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 205, 221, 172));
					return;
				case DefaultTableStyle.MediumGrid3Accent4:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 223, 216, 232), Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 191, 177, 208));
					return;
				case DefaultTableStyle.MediumGrid3Accent5:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 210, 234, 241), Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 165, 213, 226));
					return;
				case DefaultTableStyle.MediumGrid3Accent6:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 253, 228, 208), Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 251, 202, 162));
					return;
				case DefaultTableStyle.DarkList:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 0, 0, 0));
					return;
				case DefaultTableStyle.DarkListAccent1:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 36, 63, 96), Color.FromArgb(255, 54, 95, 145));
					return;
				case DefaultTableStyle.DarkListAccent2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 98, 36, 35), Color.FromArgb(255, 148, 54, 52));
					return;
				case DefaultTableStyle.DarkListAccent3:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 78, 97, 40), Color.FromArgb(255, 118, 146, 60));
					return;
				case DefaultTableStyle.DarkListAccent4:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 63, 49, 81), Color.FromArgb(255, 95, 73, 122));
					return;
				case DefaultTableStyle.DarkListAccent5:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 32, 88, 103), Color.FromArgb(255, 49, 132, 155));
					return;
				case DefaultTableStyle.DarkListAccent6:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 151, 71, 6), Color.FromArgb(255, 227, 108, 10));
					return;
				case DefaultTableStyle.ColorfulShading:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 230, 230, 230), Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 153, 153, 153), Color.FromArgb(255, 128, 128, 128));
					return;
				case DefaultTableStyle.ColorfulShadingAccent1:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 79, 129, 189), Color.FromArgb(255, 237, 242, 248), Color.FromArgb(255, 44, 76, 116), Color.FromArgb(255, 184, 204, 228), Color.FromArgb(255, 167, 191, 222));
					return;
				case DefaultTableStyle.ColorfulShadingAccent2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 248, 237, 237), Color.FromArgb(255, 119, 44, 42), Color.FromArgb(255, 229, 184, 183), Color.FromArgb(255, 223, 167, 166));
					return;
				case DefaultTableStyle.ColorfulShadingAccent3:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 245, 248, 238), Color.FromArgb(255, 94, 117, 48), Color.FromArgb(255, 214, 227, 188), Color.FromArgb(255, 205, 221, 172));
					return;
				case DefaultTableStyle.ColorfulShadingAccent4:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 155, 187, 89), Color.FromArgb(255, 128, 100, 162), Color.FromArgb(255, 242, 239, 246), Color.FromArgb(255, 76, 59, 98), Color.FromArgb(255, 204, 192, 217), Color.FromArgb(255, 191, 177, 208));
					return;
				case DefaultTableStyle.ColorfulShadingAccent5:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 237, 246, 249), Color.FromArgb(255, 39, 106, 124), Color.FromArgb(255, 182, 221, 232), Color.FromArgb(255, 165, 213, 226));
					return;
				case DefaultTableStyle.ColorfulShadingAccent6:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 75, 172, 198), Color.FromArgb(255, 247, 150, 70), Color.FromArgb(255, 254, 244, 236), Color.FromArgb(255, 182, 86, 8), Color.FromArgb(255, 251, 212, 180), Color.FromArgb(255, 251, 202, 162));
					return;
				case DefaultTableStyle.ColorfulList:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 230, 230, 230), Color.FromArgb(255, 158, 58, 56), Color.FromArgb(255, 192, 192, 192), Color.FromArgb(255, 204, 204, 204));
					return;
				case DefaultTableStyle.ColorfulListAccent1:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 237, 242, 248), Color.FromArgb(255, 158, 58, 56), Color.FromArgb(255, 211, 223, 238), Color.FromArgb(255, 219, 229, 241));
					return;
				case DefaultTableStyle.ColorfulListAccent2:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 248, 237, 237), Color.FromArgb(255, 158, 58, 56), Color.FromArgb(255, 239, 211, 210), Color.FromArgb(255, 242, 219, 219));
					return;
				case DefaultTableStyle.ColorfulListAccent3:
					if (true)
					{
					}
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 245, 248, 238), Color.FromArgb(255, 102, 78, 130), Color.FromArgb(255, 230, 238, 213), Color.FromArgb(255, 234, 241, 221));
					return;
				case DefaultTableStyle.ColorfulListAccent4:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 242, 239, 246), Color.FromArgb(255, 126, 156, 64), Color.FromArgb(255, 223, 216, 232), Color.FromArgb(255, 229, 223, 236));
					return;
				case DefaultTableStyle.ColorfulListAccent5:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 237, 246, 249), Color.FromArgb(255, 242, 115, 10), Color.FromArgb(255, 210, 234, 241), Color.FromArgb(255, 218, 238, 243));
					return;
				case DefaultTableStyle.ColorfulListAccent6:
					Style.BuiltinStyleLoader.ᜁ(A_0, Color.FromArgb(255, 254, 244, 236), Color.FromArgb(255, 52, 141, 165), Color.FromArgb(255, 253, 228, 208), Color.FromArgb(255, 253, 233, 217));
					return;
				case DefaultTableStyle.ColorfulGrid:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 204, 204, 204), Color.FromArgb(255, 153, 153, 153), Color.FromArgb(255, 0, 0, 0), Color.FromArgb(255, 128, 128, 128));
					return;
				case DefaultTableStyle.ColorfulGridAccent1:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 219, 229, 241), Color.FromArgb(255, 184, 204, 228), Color.FromArgb(255, 54, 95, 145), Color.FromArgb(255, 167, 191, 222));
					return;
				case DefaultTableStyle.ColorfulGridAccent2:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 242, 219, 219), Color.FromArgb(255, 229, 184, 183), Color.FromArgb(255, 148, 54, 52), Color.FromArgb(255, 223, 167, 166));
					return;
				case DefaultTableStyle.ColorfulGridAccent3:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 234, 241, 221), Color.FromArgb(255, 214, 227, 188), Color.FromArgb(255, 118, 146, 60), Color.FromArgb(255, 205, 221, 172));
					return;
				case DefaultTableStyle.ColorfulGridAccent4:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 229, 223, 236), Color.FromArgb(255, 204, 192, 217), Color.FromArgb(255, 95, 73, 122), Color.FromArgb(255, 191, 177, 208));
					return;
				case DefaultTableStyle.ColorfulGridAccent5:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 218, 238, 243), Color.FromArgb(255, 182, 221, 232), Color.FromArgb(255, 49, 132, 155), Color.FromArgb(255, 165, 213, 226));
					return;
				case DefaultTableStyle.ColorfulGridAccent6:
					Style.BuiltinStyleLoader.ᜀ(A_0, Color.FromArgb(255, 253, 233, 217), Color.FromArgb(255, 251, 212, 180), Color.FromArgb(255, 227, 108, 10), Color.FromArgb(255, 251, 202, 162));
					return;
				case DefaultTableStyle.Table3Deffects1:
					Style.BuiltinStyleLoader.ᜪ(A_0);
					return;
				case DefaultTableStyle.Table3Deffects2:
					Style.BuiltinStyleLoader.ᜩ(A_0);
					return;
				case DefaultTableStyle.Table3Deffects3:
					Style.BuiltinStyleLoader.ᜨ(A_0);
					return;
				case DefaultTableStyle.TableClassic1:
					Style.BuiltinStyleLoader.ᜧ(A_0);
					return;
				case DefaultTableStyle.TableClassic2:
					Style.BuiltinStyleLoader.ᜦ(A_0);
					return;
				case DefaultTableStyle.TableClassic3:
					Style.BuiltinStyleLoader.ᜥ(A_0);
					return;
				case DefaultTableStyle.TableClassic4:
					Style.BuiltinStyleLoader.ᜤ(A_0);
					return;
				case DefaultTableStyle.TableColorful1:
					Style.BuiltinStyleLoader.ᜣ(A_0);
					return;
				case DefaultTableStyle.TableColorful2:
					Style.BuiltinStyleLoader.ᜢ(A_0);
					return;
				case DefaultTableStyle.TableColorful3:
					Style.BuiltinStyleLoader.ᜡ(A_0);
					return;
				case DefaultTableStyle.TableColumns1:
					Style.BuiltinStyleLoader.ᜠ(A_0);
					return;
				case DefaultTableStyle.TableColumns2:
					Style.BuiltinStyleLoader.ᜟ(A_0);
					return;
				case DefaultTableStyle.TableColumns3:
					Style.BuiltinStyleLoader.\u171E(A_0);
					return;
				case DefaultTableStyle.TableColumns4:
					Style.BuiltinStyleLoader.\u171D(A_0);
					return;
				case DefaultTableStyle.TableColumns5:
					Style.BuiltinStyleLoader.\u171C(A_0);
					return;
				case DefaultTableStyle.TableContemporary:
					Style.BuiltinStyleLoader.\u171B(A_0);
					return;
				case DefaultTableStyle.TableElegant:
					Style.BuiltinStyleLoader.\u171A(A_0);
					return;
				case DefaultTableStyle.TableGrid1:
					Style.BuiltinStyleLoader.\u1719(A_0);
					return;
				case DefaultTableStyle.TableGrid2:
					Style.BuiltinStyleLoader.\u1718(A_0);
					return;
				case DefaultTableStyle.TableGrid3:
					Style.BuiltinStyleLoader.\u1717(A_0);
					return;
				case DefaultTableStyle.TableGrid4:
					Style.BuiltinStyleLoader.\u1716(A_0);
					return;
				case DefaultTableStyle.TableGrid5:
					Style.BuiltinStyleLoader.\u1715(A_0);
					return;
				case DefaultTableStyle.TableGrid6:
					Style.BuiltinStyleLoader.\u1714(A_0);
					return;
				case DefaultTableStyle.TableGrid7:
					Style.BuiltinStyleLoader.\u1713(A_0);
					return;
				case DefaultTableStyle.TableGrid8:
					Style.BuiltinStyleLoader.\u1712(A_0);
					return;
				case DefaultTableStyle.TableList1:
					Style.BuiltinStyleLoader.ᜑ(A_0);
					return;
				case DefaultTableStyle.TableList2:
					Style.BuiltinStyleLoader.ᜐ(A_0);
					return;
				case DefaultTableStyle.TableList3:
					Style.BuiltinStyleLoader.ᜏ(A_0);
					return;
				case DefaultTableStyle.TableList4:
					Style.BuiltinStyleLoader.ᜎ(A_0);
					return;
				case DefaultTableStyle.TableList5:
					Style.BuiltinStyleLoader.ᜍ(A_0);
					return;
				case DefaultTableStyle.TableList6:
					Style.BuiltinStyleLoader.ᜌ(A_0);
					return;
				case DefaultTableStyle.TableList7:
					Style.BuiltinStyleLoader.ᜋ(A_0);
					return;
				case DefaultTableStyle.TableList8:
					Style.BuiltinStyleLoader.ᜊ(A_0);
					return;
				case DefaultTableStyle.TableProfessional:
					Style.BuiltinStyleLoader.ᜉ(A_0);
					return;
				case DefaultTableStyle.TableSimple1:
					Style.BuiltinStyleLoader.ᜈ(A_0);
					return;
				case DefaultTableStyle.TableSimple2:
					Style.BuiltinStyleLoader.ᜇ(A_0);
					return;
				case DefaultTableStyle.TableSimple3:
					Style.BuiltinStyleLoader.ᜆ(A_0);
					return;
				case DefaultTableStyle.TableSubtle1:
					Style.BuiltinStyleLoader.ᜅ(A_0);
					return;
				case DefaultTableStyle.TableSubtle2:
					Style.BuiltinStyleLoader.ᜄ(A_0);
					return;
				case DefaultTableStyle.TableTheme:
					Style.BuiltinStyleLoader.ᜃ(A_0);
					return;
				case DefaultTableStyle.TableWeb1:
					Style.BuiltinStyleLoader.ᜂ(A_0);
					return;
				case DefaultTableStyle.TableWeb2:
					Style.BuiltinStyleLoader.ᜁ(A_0);
					return;
				case DefaultTableStyle.TableWeb3:
					Style.BuiltinStyleLoader.ᜀ(A_0);
					return;
				default:
					return;
				}
				Style.BuiltinStyleLoader.ᜃ(A_0, Color.FromArgb(255, 207, 123, 121), Color.FromArgb(255, 192, 80, 77), Color.FromArgb(255, 239, 211, 210));
			}

			// Token: 0x0600401E RID: 16414 RVA: 0x003B3500 File Offset: 0x003B2500
			private static void ᜬ(IStyle A_0)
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
				(A_0 as Style).IsSemiHidden = true;
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
			}

			// Token: 0x0600401F RID: 16415 RVA: 0x003B35D0 File Offset: 0x003B25D0
			private static void ᜫ(IStyle A_0)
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
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
			}

			// Token: 0x06004020 RID: 16416 RVA: 0x003B3994 File Offset: 0x003B2994
			private static void ᜄ(IStyle A_0, Color A_1, Color A_2, Color A_3)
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
				(A_0 as spr\u173A).CharacterFormat.TextColor = A_1;
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_2;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_2;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜀ().BeforeSpacing = 0f;
				sprῊ.ᜀ().AfterSpacing = 0f;
				sprῊ.ᜀ().LineSpacing = 12f;
				sprῊ.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Top.Color = A_2;
				sprῊ.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = A_2;
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜀ().BeforeSpacing = 0f;
				sprῊ2.ᜀ().AfterSpacing = 0f;
				sprῊ2.ᜀ().LineSpacing = 12f;
				sprῊ2.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Top.Color = A_2;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = A_2;
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ(A_3);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ(A_3);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
			}

			// Token: 0x06004021 RID: 16417 RVA: 0x003B4128 File Offset: 0x003B3128
			private static void ᜃ(IStyle A_0, Color A_1, Color A_2)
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
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜀ().BeforeSpacing = 0f;
				sprῊ.ᜀ().AfterSpacing = 0f;
				sprῊ.ᜀ().LineSpacing = 12f;
				sprῊ.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ(A_2);
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜀ().BeforeSpacing = 0f;
				sprῊ2.ᜀ().AfterSpacing = 0f;
				sprῊ2.ᜀ().LineSpacing = 12f;
				sprῊ2.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Double;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ5.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ5.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ5.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ5.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Right.Space = 0f;
			}

			// Token: 0x06004022 RID: 16418 RVA: 0x003B4AF0 File Offset: 0x003B3AF0
			private static void ᜂ(IStyle A_0, Color A_1, Color A_2)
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
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜀ().BeforeSpacing = 0f;
				sprῊ.ᜀ().AfterSpacing = 0f;
				sprῊ.ᜀ().LineSpacing = 12f;
				sprῊ.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 2.25f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Vertical.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Vertical.Color = A_1;
				sprῊ.ᜈ().ᜁ().Vertical.Space = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜀ().BeforeSpacing = 0f;
				sprῊ2.ᜀ().AfterSpacing = 0f;
				sprῊ2.ᜀ().LineSpacing = 12f;
				sprῊ2.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Double;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Vertical.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Vertical.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Vertical.Space = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ4.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ4.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ4.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ4.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ4.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ4.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ4.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ4.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ5.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ5.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ5.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ5.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ5.ᜈ().ᜁ(A_2);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Vertical.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Vertical.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Vertical.Space = 0f;
				sprῊ6.ᜈ().ᜁ(A_2);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenRowBanding);
				sprῊ7.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ7.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ7.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ7.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ7.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ7.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ7.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ7.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ7.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ7.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ7.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ7.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ7.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ7.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ7.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ7.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ7.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				sprῊ7.ᜈ().ᜁ().Vertical.LineWidth = 1f;
				sprῊ7.ᜈ().ᜁ().Vertical.Color = A_1;
				sprῊ7.ᜈ().ᜁ().Vertical.Space = 0f;
			}

			// Token: 0x06004023 RID: 16419 RVA: 0x003B5C14 File Offset: 0x003B4C14
			private static void ᜃ(IStyle A_0, Color A_1, Color A_2, Color A_3)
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
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜀ().BeforeSpacing = 0f;
				sprῊ.ᜀ().AfterSpacing = 0f;
				sprῊ.ᜀ().LineSpacing = 12f;
				sprῊ.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ(A_2);
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜀ().BeforeSpacing = 0f;
				sprῊ2.ᜀ().AfterSpacing = 0f;
				sprῊ2.ᜀ().LineSpacing = 12f;
				sprῊ2.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Double;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ(A_3);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ(A_3);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenRowBanding);
				sprῊ7.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ7.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
			}

			// Token: 0x06004024 RID: 16420 RVA: 0x003B6608 File Offset: 0x003B5608
			private static void ᜀ(IStyle A_0, Color A_1)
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
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 2.25f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 2.25f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜀ().BeforeSpacing = 0f;
				sprῊ.ᜀ().AfterSpacing = 0f;
				sprῊ.ᜀ().LineSpacing = 12f;
				sprῊ.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Top.LineWidth = 2.25f;
				sprῊ.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 2.25f;
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ(A_1);
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜀ().BeforeSpacing = 0f;
				sprῊ2.ᜀ().AfterSpacing = 0f;
				sprῊ2.ᜀ().LineSpacing = 12f;
				sprῊ2.ᜀ().LineSpacingRule = LineSpacingRule.Multiple;
				sprῊ2.CharacterFormat.TextColor = Color.Empty;
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Double;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 2.25f;
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Bottom.LineWidth = 2.25f;
				sprῊ3.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ(A_1);
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ(A_1);
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 216, 216, 216));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ(Color.FromArgb(255, 216, 216, 216));
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ7.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ7.ᜈ().ᜁ().Top.LineWidth = 2.25f;
				sprῊ7.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ7.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ7.ᜈ().ᜁ().Bottom.LineWidth = 2.25f;
				sprῊ7.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ7.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ7.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ7.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ7.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ sprῊ8 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ8.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ8.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ8.ᜈ().ᜁ().Top.LineWidth = 2.25f;
				sprῊ8.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ8.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ8.ᜈ().ᜁ().Bottom.LineWidth = 2.25f;
				sprῊ8.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ8.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ8.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ8.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ8.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
			}

			// Token: 0x06004025 RID: 16421 RVA: 0x003B7170 File Offset: 0x003B6170
			private static void ᜁ(IStyle A_0, Color A_1, Color A_2)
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
				(A_0 as spr\u173A).CharacterFormat.TextColor = Color.Black;
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.TextColor = Color.FromArgb(255, 31, 73, 125);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ4.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ4.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ4.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ4.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ(A_2);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ(A_2);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
			}

			// Token: 0x06004026 RID: 16422 RVA: 0x003B7734 File Offset: 0x003B6734
			private static void ᜀ(IStyle A_0, Color A_1, Color A_2)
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
				(A_0 as spr\u173A).CharacterFormat.TextColor = Color.Black;
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.FontSize = 12f;
				sprῊ.CharacterFormat.FontSizeBidi = 12f;
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 3f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = A_1;
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ3.ᜈ().ᜁ().Right.Color = A_1;
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ4.ᜈ().ᜁ().Left.Color = A_1;
				sprῊ4.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ(A_2);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ(A_2);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ7.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ7.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ7.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ8 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ8.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
			}

			// Token: 0x06004027 RID: 16423 RVA: 0x003B8144 File Offset: 0x003B7144
			private static void ᜂ(IStyle A_0, Color A_1, Color A_2, Color A_3)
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
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(A_2);
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 2.25f;
				sprῊ2.ᜈ().ᜁ().Top.Color = A_1;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ(A_3);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ(A_3);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
			}

			// Token: 0x06004028 RID: 16424 RVA: 0x003B879C File Offset: 0x003B779C
			private static void ᜀ(IStyle A_0, Color A_1, Color A_2, Color A_3, Color A_4, Color A_5)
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
				(A_0 as spr\u173A).CharacterFormat.TextColor = Color.Black;
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = A_1;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(A_2);
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.Black;
				sprῊ.ᜈ().ᜁ(A_3);
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.TextColor = Color.Black;
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1.5f;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.CharacterFormat.TextColor = Color.Black;
				sprῊ3.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.CharacterFormat.TextColor = Color.Black;
				sprῊ4.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ(A_4);
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ(A_5);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Horizontal.LineWidth = 0.75f;
				sprῊ6.ᜈ().ᜁ().Horizontal.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Horizontal.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Vertical.LineWidth = 0.75f;
				sprῊ6.ᜈ().ᜁ().Vertical.Color = A_1;
				sprῊ6.ᜈ().ᜁ().Vertical.Space = 0f;
				sprῊ6.ᜈ().ᜁ(A_5);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ7.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ7.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ7.ᜈ().ᜀ(TextureStyle.TextureNone);
			}

			// Token: 0x06004029 RID: 16425 RVA: 0x003B924C File Offset: 0x003B824C
			private static void ᜁ(IStyle A_0, Color A_1, Color A_2, Color A_3)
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
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(A_1);
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.Italic = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 3f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Vertical.LineWidth = 1f;
				sprῊ.ᜈ().ᜁ().Vertical.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Vertical.Space = 0f;
				sprῊ.ᜈ().ᜁ(A_2);
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.Italic = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 5, sprῊ2.CharacterFormat.Italic);
				sprῊ2.CharacterFormat.ItalicBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 60, sprῊ2.CharacterFormat.ItalicBidi);
				sprῊ2.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 3f;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ2.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ2.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Vertical.LineWidth = 1f;
				sprῊ2.ᜈ().ᜁ().Vertical.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ2.ᜈ().ᜁ().Vertical.Space = 0f;
				sprῊ2.ᜈ().ᜁ(A_2);
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.CharacterFormat.Italic = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 5, sprῊ3.CharacterFormat.Italic);
				sprῊ3.CharacterFormat.ItalicBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 60, sprῊ3.CharacterFormat.ItalicBidi);
				sprῊ3.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ3.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 3f;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ(A_2);
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.CharacterFormat.Italic = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 5, sprῊ4.CharacterFormat.Italic);
				sprῊ4.CharacterFormat.ItalicBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 60, sprῊ4.CharacterFormat.ItalicBidi);
				sprῊ4.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ4.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Left.LineWidth = 3f;
				sprῊ4.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ4.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ(A_2);
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ5.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ5.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ5.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ5.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ5.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ(A_3);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Top.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ6.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Bottom.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ6.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Left.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ6.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Right.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ6.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Horizontal.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Horizontal.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ6.ᜈ().ᜁ().Horizontal.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Vertical.LineWidth = 1f;
				sprῊ6.ᜈ().ᜁ().Vertical.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ6.ᜈ().ᜁ().Vertical.Space = 0f;
				sprῊ6.ᜈ().ᜁ(A_3);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
			}

			// Token: 0x0600402A RID: 16426 RVA: 0x003BA770 File Offset: 0x003B9770
			private static void ᜀ(IStyle A_0, Color A_1, Color A_2, Color A_3)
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
				(A_0 as spr\u173A).CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜊ().ᜁ(A_1);
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 2.25f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 0, 0, 0));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 2.25f;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ2.ᜈ().ᜁ(A_2);
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 2.25f;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ3.ᜈ().ᜁ(A_3);
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Left.LineWidth = 2.25f;
				sprῊ4.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ4.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ4.ᜈ().ᜁ(A_3);
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ(A_3);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ6.ᜈ().ᜁ(A_3);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
			}

			// Token: 0x0600402B RID: 16427 RVA: 0x003BB01C File Offset: 0x003BA01C
			private static void ᜀ(IStyle A_0, Color A_1, Color A_2, Color A_3, Color A_4, Color A_5, Color A_6)
			{
				int num = 0;
				switch (0)
				{
				default:
					for (;;)
					{
						(A_0 as spr\u173A).CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 0);
						(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
						(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
						(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
						(A_0 as spr\u173A).ᜃ().ᜁ(1L);
						(A_0 as spr\u173A).ᜃ().ᜀ(1L);
						(A_0 as spr\u173A).ᜃ().ᜀ(0f);
						(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
						(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
						(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
						(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
						(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 3f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = A_1;
						(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
						(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.5f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = A_2;
						(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
						(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.5f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = A_2;
						(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
						(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.5f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = A_2;
						(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
						(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.5f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 255, 255, 255);
						(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
						(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.5f;
						(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 255, 255, 255);
						(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
						(A_0 as spr\u173A).ᜊ().ᜁ(A_3);
						(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
						(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
						sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
						sprῊ.CharacterFormat.Bold = true;
						Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
						sprῊ.CharacterFormat.BoldBidi = true;
						Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
						sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
						sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
						sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 3f;
						sprῊ.ᜈ().ᜁ().Bottom.Color = A_1;
						sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
						sprῊ.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
						sprῊ.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
						sprῊ.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
						sprῊ.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
						sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
						sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
						sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
						sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
						sprῊ2.CharacterFormat.Bold = true;
						Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
						sprῊ2.CharacterFormat.BoldBidi = true;
						Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
						sprῊ2.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
						sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
						sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
						sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 255, 255, 255);
						sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
						sprῊ2.ᜈ().ᜁ(A_4);
						sprῊ2.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
						sprῊ2.ᜈ().ᜀ(TextureStyle.TextureNone);
						sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
						sprῊ3.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
						sprῊ3.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
						sprῊ3.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
						sprῊ3.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
						sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
						sprῊ3.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
						sprῊ3.ᜈ().ᜁ().Horizontal.LineWidth = 0.5f;
						sprῊ3.ᜈ().ᜁ().Horizontal.Color = A_4;
						sprῊ3.ᜈ().ᜁ().Horizontal.Space = 0f;
						sprῊ3.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
						sprῊ3.ᜈ().ᜁ(A_4);
						sprῊ3.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
						sprῊ3.ᜈ().ᜀ(TextureStyle.TextureNone);
						sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
						sprῊ4.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
						sprῊ4.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
						sprῊ4.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
						sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
						sprῊ4.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
						sprῊ4.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
						sprῊ4.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
						sprῊ4.ᜈ().ᜁ(A_4);
						sprῊ4.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
						sprῊ4.ᜈ().ᜀ(TextureStyle.TextureNone);
						sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
						sprῊ5.ᜈ().ᜁ(A_5);
						sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
						sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
						sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
						sprῊ6.ᜈ().ᜁ(A_6);
						sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
						sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
						if (true)
						{
						}
						int num2 = 2;
						for (;;)
						{
							switch (num2)
							{
							case 0:
							{
								sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
								sprῊ7.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 0);
								sprῊ sprῊ8 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
								sprῊ8.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 0);
								goto IL_0A79;
							}
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0A79;
								default:
									goto IL_0A9B;
								}
								break;
							case 2:
								if (A_0.Name != ClipboardData.b("╥ݧ٩\u036bᱭᙯݱᡳ噵⭷ቹᵻ\u1a7d\ue97f\uec81\ue383ꚅ즇\ue989\uef8b\ueb8dﺏ\ue691뒓ꖕ", num))
								{
									num2 = 0;
									continue;
								}
								return;
							}
							break;
							IL_0A79:
							num2 = 1;
						}
					}
					IL_0A9B:
					if (false)
					{
					}
					return;
				}
			}

			// Token: 0x0600402C RID: 16428 RVA: 0x003BBAD8 File Offset: 0x003BAAD8
			private static void ᜁ(IStyle A_0, Color A_1, Color A_2, Color A_3, Color A_4)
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
				(A_0 as spr\u173A).CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜊ().ᜁ(A_1);
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ(A_2);
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.TextColor = A_2;
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1.5f;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ().Top.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Right.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Horizontal.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ().Vertical.BorderType = BorderStyle.Cleared;
				sprῊ5.ᜈ().ᜁ(A_3);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ(A_4);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
			}

			// Token: 0x0600402D RID: 16429 RVA: 0x003BC074 File Offset: 0x003BB074
			private static void ᜀ(IStyle A_0, Color A_1, Color A_2, Color A_3, Color A_4)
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
				(A_0 as spr\u173A).CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜅ().AfterSpacing = 0f;
				(A_0 as spr\u173A).ᜅ().LineSpacing = 12f;
				(A_0 as spr\u173A).ᜅ().LineSpacingRule = LineSpacingRule.Multiple;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(A_1);
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ(A_2);
				sprῊ.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ(A_2);
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ(A_3);
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ4.ᜈ().ᜁ(A_3);
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.ᜈ().ᜁ(A_4);
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ(A_4);
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(TextureStyle.TextureNone);
			}

			// Token: 0x0600402E RID: 16430 RVA: 0x003BC514 File Offset: 0x003BB514
			private static void ᜪ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 128, 0, 128);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 128, 128, 128);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 128, 128, 128);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 0.75f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ4.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Left.LineWidth = 0.75f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ5.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().Bottom.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Bottom.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().Left.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Left.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ6.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().Bottom.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Bottom.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().Right.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().Right.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Right.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowLastCell);
				sprῊ7.ᜈ().ᜁ().Top.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().Top.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ7.ᜈ().ᜁ().Top.LineWidth = 0f;
				sprῊ7.ᜈ().ᜁ().Left.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().Left.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ7.ᜈ().ᜁ().Left.LineWidth = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ8 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ8.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 128);
				sprῊ8.ᜈ().ᜁ().Top.BorderType = BorderStyle.None;
				sprῊ8.ᜈ().ᜁ().Top.Color = Color.Black;
				sprῊ8.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ8.ᜈ().ᜁ().Top.LineWidth = 0f;
				sprῊ8.ᜈ().ᜁ().Right.BorderType = BorderStyle.None;
				sprῊ8.ᜈ().ᜁ().Right.Color = Color.Black;
				sprῊ8.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ8.ᜈ().ᜁ().Right.LineWidth = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x0600402F RID: 16431 RVA: 0x003BD2F8 File Offset: 0x003BC2F8
			private static void ᜩ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 128, 128, 128);
				sprῊ2.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Right.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 0.75f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ4.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 128, 128, 128);
				sprῊ4.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ4.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ4.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ5.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 4, sprῊ5.CharacterFormat.Bold);
				sprῊ5.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 59, sprῊ5.CharacterFormat.BoldBidi);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004030 RID: 16432 RVA: 0x003BDBA0 File Offset: 0x003BCBA0
			private static void ᜨ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 128, 128, 128);
				sprῊ2.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Right.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 0.75f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ4.CharacterFormat.TextColor = Color.Empty;
				sprῊ4.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ4.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenColumnBanding);
				sprῊ5.CharacterFormat.TextColor = Color.Empty;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ5.ᜈ().ᜀ(TextureStyle.Texture50Percent);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ6.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 128, 128, 128);
				sprῊ6.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ6.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ6.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 255, 255, 255);
				sprῊ6.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ7.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 4, sprῊ7.CharacterFormat.Bold);
				sprῊ7.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 59, sprῊ7.CharacterFormat.BoldBidi);
				sprῊ7.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004031 RID: 16433 RVA: 0x003BE4F0 File Offset: 0x003BD4F0
			private static void ᜧ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.TextColor = Color.Empty;
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 0.75f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.CharacterFormat.Italic = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 5, sprῊ4.CharacterFormat.Italic);
				sprῊ4.CharacterFormat.ItalicBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 60, sprῊ4.CharacterFormat.ItalicBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ5.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 4, sprῊ5.CharacterFormat.Bold);
				sprῊ5.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 59, sprῊ5.CharacterFormat.BoldBidi);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004032 RID: 16434 RVA: 0x003BEDB8 File Offset: 0x003BDDB8
			private static void ᜦ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 128, 0, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 128, 0, 128));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ6.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 128);
				sprῊ6.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004033 RID: 16435 RVA: 0x003BF788 File Offset: 0x003BE788
			private static void ᜥ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 128);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1.5f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 0);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004034 RID: 16436 RVA: 0x003BFFF4 File Offset: 0x003BEFF4
			private static void ᜤ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.Texture50Percent);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 128);
				sprῊ2.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ2.ᜈ().ᜀ(TextureStyle.Texture50Percent);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ5.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 128);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004035 RID: 16437 RVA: 0x003C0A2C File Offset: 0x003BFA2C
			private static void ᜣ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(255, 0, 128, 128));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 5, sprῊ2.CharacterFormat.Italic);
				sprῊ2.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 60, sprῊ2.CharacterFormat.ItalicBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 128));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.CharacterFormat.Italic = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 5, sprῊ4.CharacterFormat.Italic);
				sprῊ4.CharacterFormat.ItalicBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 60, sprῊ4.CharacterFormat.ItalicBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004036 RID: 16438 RVA: 0x003C13FC File Offset: 0x003C03FC
			private static void ᜢ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(255, 255, 255, 0));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.Texture20Percent);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 128, 0, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 5, sprῊ2.CharacterFormat.Italic);
				sprῊ2.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 60, sprῊ2.CharacterFormat.ItalicBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.CharacterFormat.Italic = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 5, sprῊ4.CharacterFormat.Italic);
				sprῊ4.CharacterFormat.ItalicBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 60, sprῊ4.CharacterFormat.ItalicBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004037 RID: 16439 RVA: 0x003C1BD0 File Offset: 0x003C0BD0
			private static void ᜡ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 2.25f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 2.25f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 2.25f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 2.25f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 192, 192, 192);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(255, 0, 128, 128));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 128, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ2.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Left.LineWidth = 4.5f;
				sprῊ2.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Right.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(255, 0, 128, 128));
				sprῊ2.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureSolid);
			}

			// Token: 0x06004038 RID: 16440 RVA: 0x003C2498 File Offset: 0x003C1498
			private static void ᜠ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ((A_0 as spr\u173A).CharacterFormat, 4, (A_0 as spr\u173A).CharacterFormat.Bold);
				(A_0 as spr\u173A).CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ((A_0 as spr\u173A).CharacterFormat, 59, (A_0 as spr\u173A).CharacterFormat.BoldBidi);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Double;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.CharacterFormat.TextColor = Color.Empty;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ5.ᜈ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenColumnBanding);
				sprῊ6.CharacterFormat.TextColor = Color.Empty;
				sprῊ6.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(255, 255, 255, 0));
				sprῊ6.ᜈ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ7.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 4, sprῊ7.CharacterFormat.Bold);
				sprῊ7.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 59, sprῊ7.CharacterFormat.BoldBidi);
				sprῊ7.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ8 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ8.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ8.CharacterFormat, 4, sprῊ8.CharacterFormat.Bold);
				sprῊ8.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ8.CharacterFormat, 59, sprῊ8.CharacterFormat.BoldBidi);
				sprῊ8.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004039 RID: 16441 RVA: 0x003C2FE4 File Offset: 0x003C1FE4
			private static void ᜟ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ((A_0 as spr\u173A).CharacterFormat, 4, (A_0 as spr\u173A).CharacterFormat.Bold);
				(A_0 as spr\u173A).CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ((A_0 as spr\u173A).CharacterFormat, 59, (A_0 as spr\u173A).CharacterFormat.BoldBidi);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 0);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.CharacterFormat.TextColor = Color.Empty;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ5.ᜈ().ᜀ(TextureStyle.Texture30Percent);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenColumnBanding);
				sprῊ6.CharacterFormat.TextColor = Color.Empty;
				sprῊ6.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(255, 0, 255, 0));
				sprῊ6.ᜈ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ7.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 4, sprῊ7.CharacterFormat.Bold);
				sprῊ7.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 59, sprῊ7.CharacterFormat.BoldBidi);
				sprῊ7.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ8 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ8.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ8.CharacterFormat, 4, sprῊ8.CharacterFormat.Bold);
				sprῊ8.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ8.CharacterFormat, 59, sprῊ8.CharacterFormat.BoldBidi);
				sprῊ8.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ8.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x0600403A RID: 16442 RVA: 0x003C3900 File Offset: 0x003C2900
			private static void \u171E(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ((A_0 as spr\u173A).CharacterFormat, 4, (A_0 as spr\u173A).CharacterFormat.Bold);
				(A_0 as spr\u173A).CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ((A_0 as spr\u173A).CharacterFormat, 59, (A_0 as spr\u173A).CharacterFormat.BoldBidi);
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 128);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.CharacterFormat.TextColor = Color.Empty;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenColumnBanding);
				sprῊ6.CharacterFormat.TextColor = Color.Empty;
				sprῊ6.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ6.ᜈ().ᜀ(TextureStyle.Texture10Percent);
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ7.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 4, sprῊ7.CharacterFormat.Bold);
				sprῊ7.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 59, sprῊ7.CharacterFormat.BoldBidi);
				sprῊ7.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x0600403B RID: 16443 RVA: 0x003C43E4 File Offset: 0x003C33E4
			private static void \u171D(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ4.CharacterFormat.TextColor = Color.Empty;
				sprῊ4.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(255, 0, 128, 128));
				sprῊ4.ᜈ().ᜀ(TextureStyle.Texture50Percent);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenColumnBanding);
				sprῊ5.CharacterFormat.TextColor = Color.Empty;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ5.ᜈ().ᜀ(TextureStyle.Texture10Percent);
			}

			// Token: 0x0600403C RID: 16444 RVA: 0x003C490C File Offset: 0x003C390C
			private static void \u171C(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 128, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 128, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 128, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 128, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 192, 192, 192);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 128, 128, 128);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 128, 128, 128);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddColumnBanding);
				sprῊ5.CharacterFormat.TextColor = Color.Empty;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ5.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenColumnBanding);
				sprῊ6.CharacterFormat.TextColor = Color.Empty;
			}

			// Token: 0x0600403D RID: 16445 RVA: 0x003C52DC File Offset: 0x003C42DC
			private static void \u171B(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 2.25f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 2.25f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 255, 255, 255);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.Empty;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.Texture20Percent);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ2.CharacterFormat.TextColor = Color.Empty;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ2.ᜈ().ᜀ(TextureStyle.Texture5Percent);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenRowBanding);
				sprῊ3.CharacterFormat.TextColor = Color.Empty;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ3.ᜈ().ᜀ(TextureStyle.Texture20Percent);
			}

			// Token: 0x0600403E RID: 16446 RVA: 0x003C5898 File Offset: 0x003C4898
			private static void \u171A(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Double;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Double;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Double;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Double;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.AllCaps = true;
				sprῊ.CharacterFormat.TextColor = Color.Empty;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x0600403F RID: 16447 RVA: 0x003C5DA8 File Offset: 0x003C4DA8
			private static void \u1719(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ2.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 5, sprῊ2.CharacterFormat.Italic);
				sprῊ2.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 60, sprῊ2.CharacterFormat.ItalicBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004040 RID: 16448 RVA: 0x003C6400 File Offset: 0x003C5400
			private static void \u1718(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004041 RID: 16449 RVA: 0x003C6AFC File Offset: 0x003C5AFC
			private static void \u1717(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 255, 255, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.Texture30Percent);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004042 RID: 16450 RVA: 0x003C7264 File Offset: 0x003C6264
			private static void \u1716(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.TextColor = Color.Empty;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 255, 255, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.Texture30Percent);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.TextColor = Color.Empty;
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(255, 255, 255, 0));
				sprῊ2.ᜈ().ᜀ(TextureStyle.Texture30Percent);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.CharacterFormat.TextColor = Color.Empty;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004043 RID: 16451 RVA: 0x003C7A38 File Offset: 0x003C6A38
			private static void \u1715(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0.75f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004044 RID: 16452 RVA: 0x003C82B0 File Offset: 0x003C72B0
			private static void \u1714(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.TextColor = Color.Empty;
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0.75f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004045 RID: 16453 RVA: 0x003C8B24 File Offset: 0x003C7B24
			private static void \u1713(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ((A_0 as spr\u173A).CharacterFormat, 4, (A_0 as spr\u173A).CharacterFormat.Bold);
				(A_0 as spr\u173A).CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ((A_0 as spr\u173A).CharacterFormat, 59, (A_0 as spr\u173A).CharacterFormat.BoldBidi);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = false;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowFirstCell);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0.75f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004046 RID: 16454 RVA: 0x003C95D8 File Offset: 0x003C85D8
			private static void \u1712(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.TextColor = Color.Empty;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.CharacterFormat.TextColor = Color.Empty;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004047 RID: 16455 RVA: 0x003C9DF4 File Offset: 0x003C8DF4
			private static void ᜑ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 128, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ3.CharacterFormat.TextColor = Color.Empty;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ3.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenRowBanding);
				sprῊ4.CharacterFormat.TextColor = Color.Empty;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ5.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 4, sprῊ5.CharacterFormat.Bold);
				sprῊ5.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 59, sprῊ5.CharacterFormat.BoldBidi);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004048 RID: 16456 RVA: 0x003CA7B4 File Offset: 0x003C97B4
			private static void ᜐ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(2L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 128, 128, 128);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 0, 128, 0));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 128, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.Texture75Percent);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ3.CharacterFormat.TextColor = Color.Empty;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 0, 255, 0));
				sprῊ3.ᜈ().ᜀ(TextureStyle.Texture20Percent);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenRowBanding);
				sprῊ4.CharacterFormat.TextColor = Color.Empty;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ5.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 4, sprῊ5.CharacterFormat.Bold);
				sprῊ5.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 59, sprῊ5.CharacterFormat.BoldBidi);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004049 RID: 16457 RVA: 0x003CAF90 File Offset: 0x003C9F90
			private static void ᜏ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 128);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1.5f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ3.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 5, sprῊ3.CharacterFormat.Italic);
				sprῊ3.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 60, sprῊ3.CharacterFormat.ItalicBidi);
				sprῊ3.CharacterFormat.TextColor = Color.FromArgb(255, 0, 0, 128);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x0600404A RID: 16458 RVA: 0x003CB650 File Offset: 0x003CA650
			private static void ᜎ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 128, 128, 128));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
			}

			// Token: 0x0600404B RID: 16459 RVA: 0x003CBBF0 File Offset: 0x003CABF0
			private static void ᜍ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x0600404C RID: 16460 RVA: 0x003CC234 File Offset: 0x003CB234
			private static void ᜌ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.Texture50Percent);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Right.LineWidth = 1.5f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ3.ᜈ().ᜀ(TextureStyle.Texture25Percent);
			}

			// Token: 0x0600404D RID: 16461 RVA: 0x003CC990 File Offset: 0x003CB990
			private static void ᜋ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 128, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 128, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 128, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 128, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 128, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 192, 192, 192));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 128, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1.5f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ5.CharacterFormat.TextColor = Color.Empty;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ5.ᜈ().ᜀ(TextureStyle.Texture20Percent);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenRowBanding);
				sprῊ6.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(255, 255, 255, 0));
				sprῊ6.ᜈ().ᜀ(TextureStyle.Texture25Percent);
			}

			// Token: 0x0600404E RID: 16462 RVA: 0x003CD508 File Offset: 0x003CC508
			private static void ᜊ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.Italic = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 5, sprῊ.CharacterFormat.Italic);
				sprῊ.CharacterFormat.ItalicBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 60, sprῊ.CharacterFormat.ItalicBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 255, 255, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ5.CharacterFormat.TextColor = Color.Empty;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 255, 255, 0));
				sprῊ5.ᜈ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.EvenRowBanding);
				sprῊ6.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ6.ᜈ().ᜀ(Color.FromArgb(255, 255, 0, 0));
				sprῊ6.ᜈ().ᜀ(TextureStyle.Texture50Percent);
			}

			// Token: 0x0600404F RID: 16463 RVA: 0x003CE0AC File Offset: 0x003CD0AC
			private static void ᜉ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.Empty;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
			}

			// Token: 0x06004050 RID: 16464 RVA: 0x003CE640 File Offset: 0x003CD640
			private static void ᜈ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 128, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 128, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 128, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 128, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004051 RID: 16465 RVA: 0x003CEAF4 File Offset: 0x003CDAF4
			private static void ᜇ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 4, sprῊ2.CharacterFormat.Bold);
				sprῊ2.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ2.CharacterFormat, 59, sprῊ2.CharacterFormat.BoldBidi);
				sprῊ2.CharacterFormat.TextColor = Color.Empty;
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 4, sprῊ3.CharacterFormat.Bold);
				sprῊ3.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ3.CharacterFormat, 59, sprῊ3.CharacterFormat.BoldBidi);
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 1.5f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 4, sprῊ4.CharacterFormat.Bold);
				sprῊ4.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ4.CharacterFormat, 59, sprῊ4.CharacterFormat.BoldBidi);
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ4.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Left.LineWidth = 0.75f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ5.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 4, sprῊ5.CharacterFormat.Bold);
				sprῊ5.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 59, sprῊ5.CharacterFormat.BoldBidi);
				sprῊ5.ᜈ().ᜁ().Left.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().Left.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Left.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ6.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ6.CharacterFormat, 4, sprῊ6.CharacterFormat.Bold);
				sprῊ6.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ6.CharacterFormat, 59, sprῊ6.CharacterFormat.BoldBidi);
				sprῊ6.ᜈ().ᜁ().Top.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().Top.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ6.ᜈ().ᜁ().Top.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004052 RID: 16466 RVA: 0x003CF510 File Offset: 0x003CE510
			private static void ᜆ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 1.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 4, sprῊ.CharacterFormat.Bold);
				sprῊ.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ.CharacterFormat, 59, sprῊ.CharacterFormat.BoldBidi);
				sprῊ.CharacterFormat.TextColor = Color.FromArgb(255, 255, 255, 255);
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ.ᜈ().ᜀ(Color.FromArgb(255, 0, 0, 0));
				sprῊ.ᜈ().ᜀ(TextureStyle.TextureSolid);
			}

			// Token: 0x06004053 RID: 16467 RVA: 0x003CF9B8 File Offset: 0x003CE9B8
			private static void ᜅ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1L);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ.ᜈ().ᜁ().Top.LineWidth = 0.75f;
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1.5f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ2.ᜈ().ᜀ(Color.FromArgb(255, 128, 0, 128));
				sprῊ2.ᜈ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 1.5f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ4.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Left.LineWidth = 1.5f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.OddRowBanding);
				sprῊ5.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ5.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ5.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ5.ᜈ().ᜁ().Bottom.LineWidth = 0.75f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ5.ᜈ().ᜀ(Color.FromArgb(255, 128, 128, 0));
				sprῊ5.ᜈ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ6.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ6.CharacterFormat, 4, sprῊ6.CharacterFormat.Bold);
				sprῊ6.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ6.CharacterFormat, 59, sprῊ6.CharacterFormat.BoldBidi);
				sprῊ6.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ7 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ7.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 4, sprῊ7.CharacterFormat.Bold);
				sprῊ7.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ7.CharacterFormat, 59, sprῊ7.CharacterFormat.BoldBidi);
				sprῊ7.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ7.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004054 RID: 16468 RVA: 0x003D0448 File Offset: 0x003CF448
			private static void ᜄ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.ᜈ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				sprῊ.ᜈ().ᜁ().Bottom.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ.ᜈ().ᜁ().Bottom.Space = 0f;
				sprῊ.ᜈ().ᜁ().Bottom.LineWidth = 1.5f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ2 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRow);
				sprῊ2.ᜈ().ᜁ().Top.BorderType = BorderStyle.Single;
				sprῊ2.ᜈ().ᜁ().Top.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ2.ᜈ().ᜁ().Top.Space = 0f;
				sprῊ2.ᜈ().ᜁ().Top.LineWidth = 1.5f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ2.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ3 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstColumn);
				sprῊ3.ᜈ().ᜁ().Right.BorderType = BorderStyle.Single;
				sprῊ3.ᜈ().ᜁ().Right.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ3.ᜈ().ᜁ().Right.Space = 0f;
				sprῊ3.ᜈ().ᜁ().Right.LineWidth = 1.5f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ3.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ3.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ3.ᜈ().ᜀ(Color.FromArgb(255, 0, 128, 0));
				sprῊ3.ᜈ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ4 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastColumn);
				sprῊ4.ᜈ().ᜁ().Left.BorderType = BorderStyle.Single;
				sprῊ4.ᜈ().ᜁ().Left.Color = Color.FromArgb(255, 0, 0, 0);
				sprῊ4.ᜈ().ᜁ().Left.Space = 0f;
				sprῊ4.ᜈ().ᜁ().Left.LineWidth = 1.5f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ4.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ4.ᜈ().ᜁ(Color.FromArgb(255, 255, 255, 255));
				sprῊ4.ᜈ().ᜀ(Color.FromArgb(255, 128, 128, 0));
				sprῊ4.ᜈ().ᜀ(TextureStyle.Texture25Percent);
				sprῊ sprῊ5 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRowLastCell);
				sprῊ5.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 4, sprῊ5.CharacterFormat.Bold);
				sprῊ5.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ5.CharacterFormat, 59, sprῊ5.CharacterFormat.BoldBidi);
				sprῊ5.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ5.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
				sprῊ sprῊ6 = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.LastRowFirstCell);
				sprῊ6.CharacterFormat.Bold = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ6.CharacterFormat, 4, sprῊ6.CharacterFormat.Bold);
				sprῊ6.CharacterFormat.BoldBidi = true;
				Style.BuiltinStyleLoader.ᜀ(sprῊ6.CharacterFormat, 59, sprῊ6.CharacterFormat.BoldBidi);
				sprῊ6.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ6.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004055 RID: 16469 RVA: 0x003D0E04 File Offset: 0x003CFE04
			private static void ᜃ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Single;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.5f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
			}

			// Token: 0x06004056 RID: 16470 RVA: 0x003D1198 File Offset: 0x003D0198
			private static void ᜂ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1f);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				(A_0 as spr\u173A).ᜈ().ᜀ(1f);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.TextColor = Color.Empty;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004057 RID: 16471 RVA: 0x003D169C File Offset: 0x003D069C
			private static void ᜁ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1f);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Inset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Inset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Inset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Inset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Inset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Inset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				(A_0 as spr\u173A).ᜈ().ᜀ(1f);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.TextColor = Color.Empty;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004058 RID: 16472 RVA: 0x003D1BA0 File Offset: 0x003D0BA0
			private static void ᜀ(IStyle A_0)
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
				(A_0 as Style).UnhideWhenUsed = true;
				(A_0 as spr\u173A).ᜃ().ᜁ(1f);
				(A_0 as spr\u173A).ᜃ().ᜀ(0f);
				(A_0 as spr\u173A).ᜃ().ᜈ().Top = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Bottom = 0f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Left = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜈ().Right = 5.4f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.LineWidth = 3f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Top.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.LineWidth = 3f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Bottom.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.LineWidth = 3f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Left.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.LineWidth = 3f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Right.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Horizontal.Space = 0f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.BorderType = BorderStyle.Outset;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.LineWidth = 0.75f;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Color = Color.Black;
				(A_0 as spr\u173A).ᜃ().ᜁ().Vertical.Space = 0f;
				(A_0 as spr\u173A).ᜊ().ᜁ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(Color.FromArgb(0, 255, 255, 255));
				(A_0 as spr\u173A).ᜊ().ᜀ(TextureStyle.TextureNone);
				(A_0 as spr\u173A).ᜈ().ᜀ(1f);
				sprῊ sprῊ = (A_0 as spr\u173A).ᜀ(ConditionalFormattingCode.FirstRow);
				sprῊ.CharacterFormat.TextColor = Color.Empty;
				sprῊ.ᜈ().ᜁ().DiagonalDown.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalDown.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalDown.LineWidth = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.BorderType = BorderStyle.None;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Color = Color.Black;
				sprῊ.ᜈ().ᜁ().DiagonalUp.Space = 0f;
				sprῊ.ᜈ().ᜁ().DiagonalUp.LineWidth = 0f;
			}

			// Token: 0x06004059 RID: 16473 RVA: 0x003D20A4 File Offset: 0x003D10A4
			private static void ᜀ(FormatBase A_0, short A_1, bool A_2)
			{
				int num = 1;
				for (;;)
				{
					if (true)
					{
					}
					byte b;
					byte b2;
					switch (num)
					{
					case 0:
						if (b != 0)
						{
							num = 3;
							continue;
						}
						goto IL_0091;
					case 2:
						b2 = 128;
						goto IL_006C;
					case 3:
						A_0.ᜀ(A_1, b);
						num = 5;
						continue;
					case 4:
						b2 = 129;
						goto IL_006C;
					case 5:
						goto IL_0091;
					case 6:
						num = 2;
						continue;
					}
					if (!A_2)
					{
						num = 6;
						continue;
					}
					goto IL_0082;
					IL_006C:
					b = b2;
					num = 0;
					continue;
					IL_0082:
					num = 4;
					continue;
					IL_0091:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0082;
					default:
						goto IL_00A7;
					}
				}
				IL_00A7:
				if (false)
				{
				}
			}

			// Token: 0x0600405B RID: 16475 RVA: 0x003D2174 File Offset: 0x003D1174
			// Note: this type is marked as 'beforefieldinit'.
			static BuiltinStyleLoader()
			{
				int num = 15;
				switch (1 == 1)
				{
				}
				if (false)
				{
				}
				if (true)
				{
				}
				Style.BuiltinStyleLoader.ᜃ = new string[]
				{
					ClipboardData.b("㭴ᡶ\u0b78ᙺᱼ\u137e", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ뒄", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ랄", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ뚄", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ놄", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ낄", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ뎄", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ늄", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ분", num),
					ClipboardData.b("㵴ቶᡸὺᑼᅾ\ue680ꎂ버", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾낀", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾뎀", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾늀", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾떀", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾뒀", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾란", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾뚀", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾릀", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾뢀", num),
					ClipboardData.b("ⅴ㡶㩸孺䱼", num),
					ClipboardData.b("ⅴ㡶㩸孺佼", num),
					ClipboardData.b("ⅴ㡶㩸孺乼", num),
					ClipboardData.b("ⅴ㡶㩸孺䥼", num),
					ClipboardData.b("ⅴ㡶㩸孺䡼", num),
					ClipboardData.b("ⅴ㡶㩸孺䭼", num),
					ClipboardData.b("ⅴ㡶㩸孺䩼", num),
					ClipboardData.b("ⅴ㡶㩸孺䕼", num),
					ClipboardData.b("ⅴ㡶㩸孺䑼", num),
					ClipboardData.b("㭴ᡶ\u0b78ᙺᱼ\u137eꆀ쪂\ueb84\ue386\uec88\ue58a歷", num),
					ClipboardData.b("㍴ᡶᙸ\u0f7a፼ၾ\uf580\ue682ꖄ펆\uec88\uf38a歷", num),
					ClipboardData.b("㙴ᡶᑸᙺ\u187cᅾ\uf580ꎂ톄\ue286\uf188ﾊ", num),
					ClipboardData.b("㵴ቶᡸὺ\u187cൾ", num),
					ClipboardData.b("㍴ᡶᙸ\u0f7a\u187cൾ", num),
					ClipboardData.b("㱴\u1976ᵸṺռ彾즀\ue682\ue484\ue386\ue088\ue58a\uea8c", num),
					ClipboardData.b("㙴ᙶॸ\u0f7aᑼၾ\uef80", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾\uee80\ue582ꖄ솆\ue088\uec8a\uf88cﶎ\uf490\ue092", num),
					ClipboardData.b("㍴ᡶᙸ\u0f7a፼ၾ\uf580\ue682ꖄ햆\uec88\ued8a\ue88cﶎ\uf490ﶒ\uf694\uf296", num),
					ClipboardData.b("㙴ᡶᑸᙺ\u187cᅾ\uf580ꎂ힄\ue286\uef88\uee8aﾌ\uea8eﾐ\uf092\uf094", num),
					ClipboardData.b("㥴Ṷ\u1778Ṻ嵼ㅾ\uf480\uee82\ue784\ue286ﮈ", num),
					ClipboardData.b("╴ᙶṸṺ嵼ㅾ\uf480\uee82\ue784\ue286ﮈ", num),
					ClipboardData.b("ぴ\u1976ᵸᕺቼ\u0b7e\ue480ꎂ힄\ue286\uef88\uee8aﾌ\uea8eﾐ\uf092\uf094", num),
					ClipboardData.b("ぴ\u1976ᵸᕺቼ\u0b7e\ue480ꎂ톄\ue286\uf188ﾊ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾\uee80\ue582ꖄ욆ﲈﾊ\ue58c\ue08e\ue390朗\ue194ﺖﲘ\ue89a", num),
					ClipboardData.b("㡴ᙶ\u1a78ॺቼ彾햀\ue682ﶄ\uf386", num),
					ClipboardData.b("ⅴ㡶㡸孺㕼\u1a7e\ue080\ue782\uec84\ue986\uee88", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㵾\uf480\uef82\ue984\ue286ﶈ", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼ㅾ\uf480\uee82\ue784\ue286ﮈ", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼䵾", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼䱾", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼䭾", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼䩾", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㵾\uf480\uef82\ue984\ue286ﶈꮊ뾌", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㵾\uf480\uef82\ue984\ue286ﶈꮊ뺌", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㵾\uf480\uef82\ue984\ue286ﶈꮊ릌", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㵾\uf480\uef82\ue984\ue286ﶈꮊ뢌", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼ㅾ\uf480\uee82\ue784\ue286ﮈꮊ뾌", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼ㅾ\uf480\uee82\ue784\ue286ﮈꮊ뺌", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼ㅾ\uf480\uee82\ue784\ue286ﮈꮊ릌", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼ㅾ\uf480\uee82\ue784\ue286ﮈꮊ뢌", num),
					ClipboardData.b("ⅴṶ൸\u177a\u187c", num),
					ClipboardData.b("㙴᭶ᙸࡺᑼᅾ\ue680", num),
					ClipboardData.b("♴ṶṸᕺᱼ\u0b7e\uf480\uf182\ue084", num),
					ClipboardData.b("ㅴቶὸ\u1a7aࡼ\u137e\uf580ꎂ햄\ue686ﮈ\uea8a\uea8cﶎ\uf090\ue392ﶔ랖\udf98\uf49a\uf39c\ueb9e", num),
					ClipboardData.b("㝴ᡶᵸɺ嵼⭾\ue480ﮂ\uf184", num),
					ClipboardData.b("㝴ᡶᵸɺ嵼⭾\ue480ﮂ\uf184Ꞇ삈\ue58a\ue98c\uea8eﾐ\ue792", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㱾\uee80\ued82\uf184\uee86\ue788ﺊ\ue88c", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㱾\uee80\ued82\uf184\uee86\ue788ﺊ\ue88c꾎ꎐ", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㱾\uee80\ued82\uf184\uee86\ue788ﺊ\ue88c꾎ꊐ", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㱾\uee80\ued82\uf184\uee86\ue788ﺊ\ue88c꾎ꖐ", num),
					ClipboardData.b("㥴Ṷ\u0a78\u0f7a嵼㱾\uee80\ued82\uf184\uee86\ue788ﺊ\ue88c꾎꒐", num),
					ClipboardData.b("㡴ቶ\u0a78ࡺᱼ\u187e\ue480ꎂ춄\ue286\ue888\uef8a\ue88cﶎ", num),
					ClipboardData.b("♴ɶ᭸\u0f7aᑼ\u0b7e\ued80\ue682", num),
					ClipboardData.b("♴ᙶᕸ\u0e7aॼṾ\uf580\uea82\uea84\ue986", num),
					ClipboardData.b("ㅴᙶ൸Ṻ", num),
					ClipboardData.b("㝴ᡶᵸɺ嵼⭾\ue480ﮂ\uf184Ꞇ쾈\ue28aﾌﲎ\ue590뎒\udc94練ﶘﺚ\uf39c\ueb9e", num),
					ClipboardData.b("㝴ᡶᵸɺ嵼⭾\ue480ﮂ\uf184Ꞇ쾈\ue28aﾌﲎ\ue590뎒\udc94練ﶘﺚ\uf39c\ueb9e膠醢", num),
					ClipboardData.b("㭴ᡶ൸Ṻ嵼㝾\ue480\ue282\ue184\uee86\ue788\uec8a", num),
					ClipboardData.b("㝴ᡶᵸɺ嵼⭾\ue480ﮂ\uf184Ꞇ뮈", num),
					ClipboardData.b("㝴ᡶᵸɺ嵼⭾\ue480ﮂ\uf184Ꞇ몈", num),
					ClipboardData.b("㝴ᡶᵸɺ嵼⭾\ue480ﮂ\uf184Ꞇ삈\ue58a\ue98c\uea8eﾐ\ue792떔ꖖ", num),
					ClipboardData.b("㝴ᡶᵸɺ嵼⭾\ue480ﮂ\uf184Ꞇ삈\ue58a\ue98c\uea8eﾐ\ue792떔꒖", num),
					ClipboardData.b("㝴᭶ᙸ\u187aᙼ彾햀\ue682ﶄ\uf386", num),
					ClipboardData.b("㵴\u0e76ॸṺ\u0f7c\u137e\ue880\ued82\uee84", num),
					ClipboardData.b("㍴ᡶᕸ\u177aቼࡾ\ue480\ue782춄ﺆ麗\uee8aﾌ\ue38e\uf890ﶒﺔ", num),
					ClipboardData.b("♴Ͷ\u0b78ᑺ፼\u187e", num),
					ClipboardData.b("ぴ\u1a76ॸ፺ᱼ౾\ue880\uf082", num),
					ClipboardData.b("ㅴᡶ\u1a78\u0e7aၼ\u1a7e\uef80\uf782ꖄ쪆\ue888ﮊ", num),
					ClipboardData.b("╴᭶ᡸቺ፼彾햀\ue682ﶄ\uf386", num),
					ClipboardData.b("ぴ婶ᑸ\u1a7aᑼ\u137eꆀ킂\uec84\ue086\ue788\uea8a歷搜\ue390\uf692", num),
					ClipboardData.b("㭴ᡶ\u0b78ᙺᱼ\u137eꆀꮂ튄\ue286\ueb88ꊊ", num),
					ClipboardData.b("㵴⍶㑸㝺嵼㹾\ue280\uf182\uea84\ue986\uf088\ue68a", num),
					ClipboardData.b("㵴⍶㑸㝺嵼㹾\ue580\ue782\uf784\ue286愈\uf88a", num),
					ClipboardData.b("㵴⍶㑸㝺嵼㱾\ue880\uf782\ue084", num),
					ClipboardData.b("㵴⍶㑸㝺嵼㱾\uee80\ue782\ue084", num),
					ClipboardData.b("㵴⍶㑸㝺嵼㭾\ue480\ue582\uec84\ue986\ue088ﾊ\ue48c\ue08eﾐ", num),
					ClipboardData.b("㵴⍶㑸㝺嵼㑾\ue480廒\ue784\ue886\ue888力\ue98c", num),
					ClipboardData.b("㵴⍶㑸㝺嵼⽾\uf380\ue682\ue384\ue886ﮈ\ue68a\uec8cﮎ\ue590\uf692\uf194", num),
					ClipboardData.b("㵴⍶㑸㝺嵼Ȿ\ue080\uee82\uf584\ueb86\uec88", num),
					ClipboardData.b("㵴⍶㑸㝺嵼⭾\uf880\uf382\ue084\uf086ﮈ\ue28a歷\uea8e\ue390", num),
					ClipboardData.b("㵴⍶㑸㝺嵼⥾\ue080\uf182\uec84\ue686\ueb88\ue78a\ue88c", num),
					ClipboardData.b("㙴ᡶᑸᙺ\u187cᅾ\uf580ꎂ횄\uf286\ueb88\ue18a\ue88c\uec8e\ue590", num),
					ClipboardData.b("㭴ᡶ奸㝺ᑼ౾\uf580", num),
					ClipboardData.b("㝴ᙶᕸ\u177aቼၾ\uef80ꎂ톄\ue286\uf188ﾊ", num),
					ClipboardData.b("⁴Ѷᱸॺ", num),
					ClipboardData.b("㭴ᡶ⩸\u0f7aѼ\u137e\ue480", num)
				};
				Style.BuiltinStyleLoader.ᜄ = new string[]
				{
					ClipboardData.b("㭴ᡶ\u0b78ᙺᱼ\u137eꆀ힂\ue484\ue586\ue588\uee8a", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾튀\ueb82\ue484\ue386\ue088\ue58a\uea8c", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾튀\ueb82\ue484\ue386\ue088\ue58a\uea8c꾎킐\uf092\uf694\uf296\uf798\uef9a붜꺞", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾튀\ueb82\ue484\ue386\ue088\ue58a\uea8c꾎킐\uf092\uf694\uf296\uf798\uef9a붜궞", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾튀\ueb82\ue484\ue386\ue088\ue58a\uea8c꾎킐\uf092\uf694\uf296\uf798\uef9a붜겞", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾튀\ueb82\ue484\ue386\ue088\ue58a\uea8c꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꮞ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾튀\ueb82\ue484\ue386\ue088\ue58a\uea8c꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꪞ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾튀\ueb82\ue484\ue386\ue088\ue58a\uea8c꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꦞ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾춀\uea82\uf684\uf386", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾춀\uea82\uf684\uf386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖ꢘ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾춀\uea82\uf684\uf386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖ꮘ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾춀\uea82\uf684\uf386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖ꪘ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾춀\uea82\uf684\uf386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖궘", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾춀\uea82\uf684\uf386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖겘", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾춀\uea82\uf684\uf386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖꾘", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾욀\uf182\uec84\ue386", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾욀\uf182\uec84\ue386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖ꢘ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾욀\uf182\uec84\ue386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖ꮘ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾욀\uf182\uec84\ue386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖ꪘ", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾욀\uf182\uec84\ue386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖궘", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾욀\uf182\uec84\ue386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖겘", num),
					ClipboardData.b("㥴ṶṸ፺ॼ彾욀\uf182\uec84\ue386ꦈ쪊\uee8c\uec8e\uf490ﶒ\ue194랖꾘", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꊒ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꊒ떔횖滛\uf89a\uf89c\uf19e햠莢钤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꊒ떔횖滛\uf89a\uf89c\uf19e햠莢鞤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꊒ떔횖滛\uf89a\uf89c\uf19e햠莢隤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꊒ떔횖滛\uf89a\uf89c\uf19e햠莢醤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꊒ떔횖滛\uf89a\uf89c\uf19e햠莢邤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꊒ떔횖滛\uf89a\uf89c\uf19e햠莢鎤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꆒ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꆒ떔횖滛\uf89a\uf89c\uf19e햠莢钤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꆒ떔횖滛\uf89a\uf89c\uf19e햠莢鞤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꆒ떔횖滛\uf89a\uf89c\uf19e햠莢隤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꆒ떔횖滛\uf89a\uf89c\uf19e햠莢醤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꆒ떔횖滛\uf89a\uf89c\uf19e햠莢邤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ킂\ued84\ue686\ued88\ue28a\ue38c\ue88e놐ꆒ떔횖滛\uf89a\uf89c\uf19e햠莢鎤", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ벌", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜꺞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜궞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜겞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꮞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꪞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꦞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ뾌", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜꺞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜궞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜겞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꮞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꪞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쾂\uec84\uf486ﶈꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꦞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ벌", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜꺞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜궞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜겞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꮞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꪞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ벌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꦞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뾌", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜꺞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜궞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜겞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꮞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꪞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뾌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꦞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뺌", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뺌꾎킐\uf092\uf694\uf296\uf798\uef9a붜꺞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뺌꾎킐\uf092\uf694\uf296\uf798\uef9a붜궞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뺌꾎킐\uf092\uf694\uf296\uf798\uef9a붜겞", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뺌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꮞ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뺌꾎킐\uf092\uf694\uf296\uf798\uef9aꢜ", num),
					ClipboardData.b("㡴ቶᵸቺࡼቾꆀ쒂\uf784\uee86\ued88ꮊ뺌꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꦞ", num),
					ClipboardData.b("ㅴᙶ\u0b78ၺ嵼㍾\ue880\uf082\uf184", num),
					ClipboardData.b("ㅴᙶ\u0b78ၺ嵼㍾\ue880\uf082\uf184Ꞇ좈\ue88a\uee8c\uea8eﾐ\ue792떔Ꚗ", num),
					ClipboardData.b("ㅴᙶ\u0b78ၺ嵼㍾\ue880\uf082\uf184Ꞇ좈\ue88a\uee8c\uea8eﾐ\ue792떔ꖖ", num),
					ClipboardData.b("ㅴᙶ\u0b78ၺ嵼㍾\ue880\uf082\uf184Ꞇ좈\ue88a\uee8c\uea8eﾐ\ue792떔꒖", num),
					ClipboardData.b("ㅴᙶ\u0b78ၺ嵼㍾\ue880\uf082\uf184Ꞇ좈\ue88a\uee8c\uea8eﾐ\ue792떔ꎖ", num),
					ClipboardData.b("ㅴᙶ\u0b78ၺ嵼㍾\ue880\uf082\uf184Ꞇ좈\ue88a\uee8c\uea8eﾐ\ue792떔ꊖ", num),
					ClipboardData.b("ㅴᙶ\u0b78ၺ嵼㍾\ue880\uf082\uf184Ꞇ좈\ue88a\uee8c\uea8eﾐ\ue792떔ꆖ", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ풆\ue188\uea8a\ue98c\ue68eﾐ\uf492", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ풆\ue188\uea8a\ue98c\ue68eﾐ\uf492떔횖滛\uf89a\uf89c\uf19e햠莢钤", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ풆\ue188\uea8a\ue98c\ue68eﾐ\uf492떔횖滛\uf89a\uf89c\uf19e햠莢鞤", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ풆\ue188\uea8a\ue98c\ue68eﾐ\uf492떔횖滛\uf89a\uf89c\uf19e햠莢隤", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ풆\ue188\uea8a\ue98c\ue68eﾐ\uf492떔횖滛\uf89a\uf89c\uf19e햠莢醤", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ풆\ue188\uea8a\ue98c\ue68eﾐ\uf492떔횖滛\uf89a\uf89c\uf19e햠莢邤", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ풆\ue188\uea8a\ue98c\ue68eﾐ\uf492떔횖滛\uf89a\uf89c\uf19e햠莢鎤", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ쮆\ue088\uf88a歷", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ쮆\ue088\uf88a歷꾎킐\uf092\uf694\uf296\uf798\uef9a붜꺞", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ쮆\ue088\uf88a歷꾎킐\uf092\uf694\uf296\uf798\uef9a붜궞", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ쮆\ue088\uf88a歷꾎킐\uf092\uf694\uf296\uf798\uef9a붜겞", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ쮆\ue088\uf88a歷꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꮞ", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ쮆\ue088\uf88a歷꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꪞ", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ쮆\ue088\uf88a歷꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꦞ", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ삆ﮈ\ue28a\ue98c", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ삆ﮈ\ue28a\ue98c꾎킐\uf092\uf694\uf296\uf798\uef9a붜꺞", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ삆ﮈ\ue28a\ue98c꾎킐\uf092\uf694\uf296\uf798\uef9a붜궞", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ삆ﮈ\ue28a\ue98c꾎킐\uf092\uf694\uf296\uf798\uef9a붜겞", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ삆ﮈ\ue28a\ue98c꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꮞ", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ삆ﮈ\ue28a\ue98c꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꪞ", num),
					ClipboardData.b("㙴ᡶᕸᑺ\u0f7c\u197e\uf480\uef82ꖄ삆ﮈ\ue28a\ue98c꾎킐\uf092\uf694\uf296\uf798\uef9a붜ꦞ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾늀잂ꖄ\ue286\uef88\ued8a\ue88c\uec8e\ue590\ue092떔Ꚗ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾늀잂ꖄ\ue286\uef88\ued8a\ue88c\uec8e\ue590\ue092떔ꖖ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾늀잂ꖄ\ue286\uef88\ued8a\ue88c\uec8e\ue590\ue092떔꒖", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uef82\ue484\uf486愈\ue28a\uee8c꾎ꂐ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uef82\ue484\uf486愈\ue28a\uee8c꾎ꎐ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uef82\ue484\uf486愈\ue28a\uee8c꾎ꊐ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uef82\ue484\uf486愈\ue28a\uee8c꾎ꖐ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ue984\ue886ﮈ\ued8a\uf88c\ue38e놐ꊒ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ue984\ue886ﮈ\ued8a\uf88c\ue38e놐ꆒ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ue984\ue886ﮈ\ued8a\uf88c\ue38e놐ꂒ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ue984\uf286\ue488\ue58aﺌ꾎ꂐ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ue984\uf286\ue488\ue58aﺌ꾎ꎐ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ue984\uf286\ue488\ue58aﺌ꾎ꊐ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ue984\uf286\ue488\ue58aﺌ꾎ꖐ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ue984\uf286\ue488\ue58aﺌ꾎꒐", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾슀\uec82\ueb84\uf386\uec88\ue68aﶌ\ue08e\ue390\uf292\ue794\uee96", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾쒀\uef82\ue084\ue086\ue888\ue58a歷", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386ꦈ몊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386ꦈ릊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386ꦈ뢊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386ꦈ뾊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386ꦈ뺊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386ꦈ붊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386ꦈ벊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾욀\uf182\uec84\ue386ꦈ뎊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾춀\uea82\uf684\uf386ꦈ몊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾춀\uea82\uf684\uf386ꦈ릊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾춀\uea82\uf684\uf386ꦈ뢊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾춀\uea82\uf684\uf386ꦈ뾊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾춀\uea82\uf684\uf386ꦈ뺊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾춀\uea82\uf684\uf386ꦈ붊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾춀\uea82\uf684\uf386ꦈ벊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾춀\uea82\uf684\uf386ꦈ뎊", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾톀\uf182\uea84\ue186\uec88\uf88aﺌ\ue68eﺐﶒ\uf494ﮖ", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾튀\uea82\ue884\uf786\ue588\uee8a권뺎", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾튀\uea82\ue884\uf786\ue588\uee8a권붎", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾튀\uea82\ue884\uf786\ue588\uee8a권벎", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾튀\uf682\ue784\uf386\ue588\uee8a권뺎", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾튀\uf682\ue784\uf386\ue588\uee8a권붎", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾햀\ueb82\ue084\uea86\uec88", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾횀\ue682\ue784Ꞇ뢈", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾횀\ue682\ue784Ꞇ뮈", num),
					ClipboardData.b("ⅴᙶ᭸\u177a\u187c彾횀\ue682\ue784Ꞇ몈", num)
				};
				Style.BuiltinStyleLoader.ᜅ = null;
			}

			// Token: 0x04002FAE RID: 12206
			private float \u2593\u009Eª\u0092;

			// Token: 0x04002FAF RID: 12207
			private const string ᜀ = "Spire.Doc.Resources";

			// Token: 0x04002FB0 RID: 12208
			private const string ᜁ = "builtin-styles";

			// Token: 0x04002FB1 RID: 12209
			private const int ᜂ = 10;

			// Token: 0x04002FB2 RID: 12210
			internal static readonly string[] ᜃ;

			// Token: 0x04002FB3 RID: 12211
			private bool \u2460\u0080\u00A5\u0081;

			// Token: 0x04002FB4 RID: 12212
			private long \u2460\u0095\u0086\u00A7;

			// Token: 0x04002FB5 RID: 12213
			internal static readonly string[] ᜄ;

			// Token: 0x04002FB6 RID: 12214
			[ThreadStatic]
			private static Stream ᜅ;
		}
	}
}
