using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents.XML;
using Spire.Doc.Fields;
using Spire.Doc.Formatting;
using Spire.Doc.Interface;

namespace Spire.Doc.Documents
{
	// Token: 0x0200049F RID: 1183
	public class ListLevel : DocumentSerializable
	{
		// Token: 0x170003BC RID: 956
		// (get) Token: 0x06004093 RID: 16531 RVA: 0x003D4940 File Offset: 0x003D3940
		// (set) Token: 0x06004094 RID: 16532 RVA: 0x003D4984 File Offset: 0x003D3984
		public ListNumberAlignment NumberAlignment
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
				return this.\u1716;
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
				this.\u1716 = value;
			}
		}

		// Token: 0x170003BD RID: 957
		// (get) Token: 0x06004095 RID: 16533 RVA: 0x003D49C8 File Offset: 0x003D39C8
		// (set) Token: 0x06004096 RID: 16534 RVA: 0x003D4A0C File Offset: 0x003D3A0C
		public int StartAt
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
				return this.\u1715;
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
				this.\u1715 = value;
			}
		}

		// Token: 0x170003BE RID: 958
		// (get) Token: 0x06004097 RID: 16535 RVA: 0x003D4A50 File Offset: 0x003D3A50
		// (set) Token: 0x06004098 RID: 16536 RVA: 0x003D4ABC File Offset: 0x003D3ABC
		public float TabSpaceAfter
		{
			get
			{
				if (this.ᜎ.Tabs.Count > 0)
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
						return this.ᜎ.Tabs[0].Position;
					}
				}
				return 0f;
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
				this.ᜎ.Tabs.AddTab(value);
			}
		}

		// Token: 0x170003BF RID: 959
		// (get) Token: 0x06004099 RID: 16537 RVA: 0x003D4B0C File Offset: 0x003D3B0C
		// (set) Token: 0x0600409A RID: 16538 RVA: 0x003D4B54 File Offset: 0x003D3B54
		public float TextPosition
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
				return this.ᜎ.LeftIndent;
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
				this.ᜎ.LeftIndent = value;
			}
		}

		// Token: 0x170003C0 RID: 960
		// (get) Token: 0x0600409B RID: 16539 RVA: 0x003D4B9C File Offset: 0x003D3B9C
		// (set) Token: 0x0600409C RID: 16540 RVA: 0x003D4BE0 File Offset: 0x003D3BE0
		public string NumberPrefix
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
				return this.ᜏ;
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
				this.ᜏ = value;
			}
		}

		// Token: 0x170003C1 RID: 961
		// (get) Token: 0x0600409D RID: 16541 RVA: 0x003D4C24 File Offset: 0x003D3C24
		// (set) Token: 0x0600409E RID: 16542 RVA: 0x003D4C68 File Offset: 0x003D3C68
		public string NumberSufix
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
				return this.ᜐ;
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
				this.ᜐ = value;
			}
		}

		// Token: 0x170003C2 RID: 962
		// (get) Token: 0x0600409F RID: 16543 RVA: 0x003D4CAC File Offset: 0x003D3CAC
		// (set) Token: 0x060040A0 RID: 16544 RVA: 0x003D4CF0 File Offset: 0x003D3CF0
		public string BulletCharacter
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
				return this.\u1713;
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
				this.\u1713 = value;
			}
		}

		// Token: 0x170003C3 RID: 963
		// (get) Token: 0x060040A1 RID: 16545 RVA: 0x003D4D34 File Offset: 0x003D3D34
		// (set) Token: 0x060040A2 RID: 16546 RVA: 0x003D4D78 File Offset: 0x003D3D78
		public ListPatternType PatternType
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
				return this.\u1717;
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
				this.\u1717 = value;
			}
		}

		// Token: 0x170003C4 RID: 964
		// (get) Token: 0x060040A3 RID: 16547 RVA: 0x003D4DBC File Offset: 0x003D3DBC
		// (set) Token: 0x060040A4 RID: 16548 RVA: 0x003D4E00 File Offset: 0x003D3E00
		public bool NoRestartByHigher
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
				return this.\u1714;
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
				this.\u1714 = value;
			}
		}

		// Token: 0x170003C5 RID: 965
		// (get) Token: 0x060040A5 RID: 16549 RVA: 0x003D4E44 File Offset: 0x003D3E44
		public CharacterFormat CharacterFormat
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
				return this.ᜍ;
			}
		}

		// Token: 0x170003C6 RID: 966
		// (get) Token: 0x060040A6 RID: 16550 RVA: 0x003D4E88 File Offset: 0x003D3E88
		public ParagraphFormat ParagraphFormat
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
				return this.ᜎ;
			}
		}

		// Token: 0x170003C7 RID: 967
		// (get) Token: 0x060040A7 RID: 16551 RVA: 0x003D4ECC File Offset: 0x003D3ECC
		protected ListStyle OwnerListStyle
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
				return base.OwnerBase as ListStyle;
			}
		}

		// Token: 0x170003C8 RID: 968
		// (get) Token: 0x060040A8 RID: 16552 RVA: 0x003D4F14 File Offset: 0x003D3F14
		protected ListLevel PreviousLevel
		{
			get
			{
				ListStyle ownerListStyle;
				int num2;
				for (;;)
				{
					ownerListStyle = this.OwnerListStyle;
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0095;
						case 1:
							if (num2 <= 0)
							{
								goto IL_0097;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0027;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case 2:
							num2 = ownerListStyle.Levels.ᜀ(this);
							num = 1;
							continue;
						case 3:
							goto IL_0027;
						}
						break;
						IL_0027:
						if (ownerListStyle == null)
						{
							goto IL_0097;
						}
						num = 2;
					}
				}
				IL_0095:
				return ownerListStyle.Levels[num2 - 1];
				IL_0097:
				return null;
			}
		}

		// Token: 0x170003C9 RID: 969
		// (get) Token: 0x060040A9 RID: 16553 RVA: 0x003D4FBC File Offset: 0x003D3FBC
		// (set) Token: 0x060040AA RID: 16554 RVA: 0x003D5000 File Offset: 0x003D4000
		public FollowCharacterType FollowCharacter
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
				return this.\u1719;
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
				this.\u1719 = value;
			}
		}

		// Token: 0x170003CA RID: 970
		// (get) Token: 0x060040AB RID: 16555 RVA: 0x003D5044 File Offset: 0x003D4044
		// (set) Token: 0x060040AC RID: 16556 RVA: 0x003D5088 File Offset: 0x003D4088
		public bool IsLegalStyleNumbering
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
				return this.\u1718;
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
				this.\u1718 = value;
			}
		}

		// Token: 0x170003CB RID: 971
		// (get) Token: 0x060040AD RID: 16557 RVA: 0x003D50CC File Offset: 0x003D40CC
		// (set) Token: 0x060040AE RID: 16558 RVA: 0x003D5114 File Offset: 0x003D4114
		public float NumberPosition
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
				return this.ᜎ.FirstLineIndent;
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
				this.ᜎ.FirstLineIndent = value;
			}
		}

		// Token: 0x170003CC RID: 972
		// (get) Token: 0x060040AF RID: 16559 RVA: 0x003D515C File Offset: 0x003D415C
		// (set) Token: 0x060040B0 RID: 16560 RVA: 0x003D51A0 File Offset: 0x003D41A0
		public bool UsePrevLevelPattern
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
				return this.\u171A;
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
				this.\u171A = value;
			}
		}

		// Token: 0x170003CD RID: 973
		// (get) Token: 0x060040B1 RID: 16561 RVA: 0x003D51E4 File Offset: 0x003D41E4
		// (set) Token: 0x060040B2 RID: 16562 RVA: 0x003D5228 File Offset: 0x003D4228
		internal bool Word6Legacy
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
				return this.\u171C;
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
				this.\u171C = value;
			}
		}

		// Token: 0x170003CE RID: 974
		// (get) Token: 0x060040B3 RID: 16563 RVA: 0x003D526C File Offset: 0x003D426C
		// (set) Token: 0x060040B4 RID: 16564 RVA: 0x003D52B0 File Offset: 0x003D42B0
		internal int LegacySpace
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
				return this.\u171D;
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
				this.\u171D = value;
			}
		}

		// Token: 0x170003CF RID: 975
		// (get) Token: 0x060040B5 RID: 16565 RVA: 0x003D52F4 File Offset: 0x003D42F4
		// (set) Token: 0x060040B6 RID: 16566 RVA: 0x003D5338 File Offset: 0x003D4338
		internal int LegacyIndent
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
				return this.\u171E;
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
				this.\u171E = value;
			}
		}

		// Token: 0x170003D0 RID: 976
		// (get) Token: 0x060040B7 RID: 16567 RVA: 0x003D537C File Offset: 0x003D437C
		// (set) Token: 0x060040B8 RID: 16568 RVA: 0x003D53C0 File Offset: 0x003D43C0
		internal string ParaStyleName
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
				return this.ᜟ;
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
				this.ᜟ = value;
			}
		}

		// Token: 0x170003D1 RID: 977
		// (get) Token: 0x060040B9 RID: 16569 RVA: 0x003D5404 File Offset: 0x003D4404
		// (set) Token: 0x060040BA RID: 16570 RVA: 0x003D5448 File Offset: 0x003D4448
		internal bool NoLevelText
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
				return this.ᜠ;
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
				this.ᜠ = value;
			}
		}

		/// <summary>
		/// [MS-DOC] 2.9.149 LVL
		/// </summary>
		// Token: 0x170003D2 RID: 978
		// (get) Token: 0x060040BB RID: 16571 RVA: 0x003D548C File Offset: 0x003D448C
		// (set) Token: 0x060040BC RID: 16572 RVA: 0x003D54D0 File Offset: 0x003D44D0
		internal bool NoPlaceholder
		{
			[CompilerGenerated]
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
				return this.ᜤ;
			}
			[CompilerGenerated]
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
				this.ᜤ = value;
			}
		}

		// Token: 0x170003D3 RID: 979
		// (get) Token: 0x060040BD RID: 16573 RVA: 0x003D5514 File Offset: 0x003D4514
		internal int LevelNumber
		{
			get
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_00A8;
					case 1:
						goto IL_0090;
					case 3:
						if (true)
						{
						}
						num = 1;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_0090:
						if (base.OwnerBase is OverrideLevelFormat)
						{
							num = 0;
							continue;
						}
						return -1;
					}
					if (false)
					{
					}
					if (this.OwnerListStyle != null)
					{
						goto IL_00AA;
					}
					num = 3;
				}
				return -1;
				IL_00A8:
				OverrideLevelFormat overrideLevelFormat = base.OwnerBase as OverrideLevelFormat;
				return (overrideLevelFormat.OwnerBase as spr\u177D).ᜃ().ᜀ(overrideLevelFormat);
				IL_00AA:
				return this.OwnerListStyle.Levels.ᜀ(this);
			}
		}

		// Token: 0x170003D4 RID: 980
		// (get) Token: 0x060040BE RID: 16574 RVA: 0x003D55DC File Offset: 0x003D45DC
		// (set) Token: 0x060040BF RID: 16575 RVA: 0x003D5620 File Offset: 0x003D4620
		internal DocPicture PicBullet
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
				return this.ᜡ;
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
				this.ᜡ = value;
				this.ᜡ.ᜀ(this);
			}
		}

		// Token: 0x170003D5 RID: 981
		// (get) Token: 0x060040C0 RID: 16576 RVA: 0x003D5670 File Offset: 0x003D4670
		// (set) Token: 0x060040C1 RID: 16577 RVA: 0x003D56B4 File Offset: 0x003D46B4
		internal short PicBulletId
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
				return this.ᜢ;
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
				this.ᜢ = value;
			}
		}

		// Token: 0x170003D6 RID: 982
		// (get) Token: 0x060040C2 RID: 16578 RVA: 0x003D56F8 File Offset: 0x003D46F8
		internal int PicIndex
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
				return this.CharacterFormat.ListPictureIndex;
			}
		}

		// Token: 0x170003D7 RID: 983
		// (get) Token: 0x060040C3 RID: 16579 RVA: 0x003D5740 File Offset: 0x003D4740
		// (set) Token: 0x060040C4 RID: 16580 RVA: 0x003D5784 File Offset: 0x003D4784
		internal bool IsEmptyPicture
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
				return this.ᜣ;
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
				this.ᜣ = value;
			}
		}

		// Token: 0x060040C5 RID: 16581 RVA: 0x003D57C8 File Offset: 0x003D47C8
		public ListLevel(ListStyle listStyle)
			: this(listStyle.Document)
		{
			base.ᜀ(listStyle);
		}

		// Token: 0x060040C6 RID: 16582 RVA: 0x003D57E8 File Offset: 0x003D47E8
		internal ListLevel(Document A_0)
		{
			int num = 0;
			this.ᜋ = new string[]
			{
				ClipboardData.b("॥٧ཀྵ", num),
				ClipboardData.b("ብὧթ", num),
				ClipboardData.b("ብgᡩ५୭", num),
				ClipboardData.b("eݧὩṫ", num),
				ClipboardData.b("eŧᱩ५", num),
				ClipboardData.b("ᕥŧቩ", num),
				ClipboardData.b("ᕥ൧ᱩ५m", num),
				ClipboardData.b("\u0365ŧ൩ѫ\u1a6d", num),
				ClipboardData.b("ࡥŧѩ५", num),
				ClipboardData.b("ብ൧ѩ", num),
				ClipboardData.b("\u0365ѧཀྵ\u1a6b୭ṯ", num),
				ClipboardData.b("ብὧཀྵkᡭᕯ", num),
				ClipboardData.b("ብg\u0369ṫ\u1a6dᕯ\u1771\u1a73", num),
				ClipboardData.b("eݧὩṫ\u1a6dᕯ\u1771\u1a73", num),
				ClipboardData.b("eŧ౩ᡫ୭ᕯᱱ", num),
				ClipboardData.b("ᕥŧቩᡫ୭ᕯᱱ", num),
				ClipboardData.b("ᕥ൧ᱩ५mѯ\u1771ᅳᡵ", num),
				ClipboardData.b("\u0365ŧ൩ѫ\u1a6dᕯ\u1771\u1a73", num),
				ClipboardData.b("ࡥŧѩ५\u1a6dᕯ\u1771\u1a73", num)
			};
			this.ᜌ = new string[]
			{
				ClipboardData.b("ብ൧ѩ", num),
				ClipboardData.b("ብὧཀྵɫ\u1a6d९", num),
				ClipboardData.b("ብg\u0369ṫ\u1a6d९", num),
				ClipboardData.b("eݧᡩᡫ\u176d", num),
				ClipboardData.b("eŧ౩ᡫ\u176d", num),
				ClipboardData.b("ᕥŧቩᡫ\u176d", num),
				ClipboardData.b("ᕥ൧ᱩ५mѯୱ", num),
				ClipboardData.b("\u0365ŧ൩ѫ\u1a6d९", num),
				ClipboardData.b("ࡥŧѩ५\u1a6d९", num)
			};
			this.ᜑ = ClipboardData.b("䡥", num);
			this.\u1712 = string.Empty;
			this.\u171B = new byte[9];
			base..ctor(A_0, null);
			this.ᜍ = this.m_doc.CreateCharacterFormatImpl();
			this.ᜍ.ᜀ(this);
			this.ᜎ = this.m_doc.CreateParagraphFormatImpl();
			this.ᜎ.ᜀ(this);
		}

		// Token: 0x060040C7 RID: 16583 RVA: 0x003D5A70 File Offset: 0x003D4A70
		public void CreateLayoutData(string numStr, byte[] characterOffsets, int levelNumber)
		{
			switch (0)
			{
			default:
			{
				string[] array2;
				int num;
				int num2;
				int num4;
				int num5;
				for (;;)
				{
					char[] array = new char[]
					{
						'\\',
						Convert.ToChar(levelNumber)
					};
					array2 = numStr.Split(array);
					num = array2[0].Length + 1;
					num2 = 0;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							this.\u1712 = numStr.Substring(0, num - 1);
							num3 = 10;
							continue;
						case 1:
							goto IL_00D3;
						case 2:
							if (characterOffsets[num2 + 1] == 0)
							{
								goto IL_00C7;
							}
							goto IL_0093;
						case 3:
							goto IL_0155;
						case 4:
							num3 = 2;
							continue;
						case 5:
							return;
						case 6:
							goto IL_01D1;
						case 7:
							if ((int)characterOffsets[num2] == num)
							{
								num3 = 12;
								continue;
							}
							num2++;
							num3 = 13;
							continue;
						case 8:
							if (num2 == 0)
							{
								num3 = 0;
								continue;
							}
							num4 = (int)characterOffsets[num2 - 1];
							num5 = num - 1 - (int)characterOffsets[num2 - 1];
							this.\u1712 = numStr.Substring(num4, num5);
							num3 = 6;
							continue;
						case 9:
							if (num2 != 8)
							{
								num3 = 4;
								continue;
							}
							goto IL_014B;
						case 10:
							if (true)
							{
							}
							goto IL_01D1;
						case 11:
							if (num2 >= 9)
							{
								num3 = 5;
								continue;
							}
							num3 = 7;
							continue;
						case 12:
							num3 = 8;
							continue;
						case 13:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00C7;
							default:
								if (false)
								{
								}
								goto IL_0155;
							}
							break;
						}
						break;
						IL_00C7:
						num3 = 1;
						continue;
						IL_0155:
						num3 = 11;
						continue;
						IL_01D1:
						num3 = 9;
					}
				}
				IL_0093:
				num5 = (int)characterOffsets[num2 + 1] - (num + 1);
				num4 = num + 1;
				this.ᜑ = numStr.Substring(num4, num5);
				return;
				IL_00D3:
				IL_014B:
				this.ᜑ = array2[1];
				return;
			}
			}
		}

		// Token: 0x060040C8 RID: 16584 RVA: 0x003D5C80 File Offset: 0x003D4C80
		public string GetListItemText(int listItemIndex, ListType listType)
		{
			string text;
			for (;;)
			{
				text = string.Empty;
				int num = 2;
				for (;;)
				{
					ListType listType2;
					switch (num)
					{
					case 0:
						num = 9;
						continue;
					case 1:
						return text;
					case 2:
						if (listType == ListType.Bulleted)
						{
							num = 7;
							continue;
						}
						goto IL_00F9;
					case 3:
						if (this.PatternType != ListPatternType.Bullet)
						{
							goto IL_00D8;
						}
						goto IL_00F9;
					case 4:
						return text;
					case 5:
						goto IL_00F9;
					case 6:
						return text;
					case 7:
						num = 3;
						continue;
					case 8:
						switch (listType2)
						{
						case ListType.Numbered:
							text = this.ᜂ(listItemIndex);
							num = 4;
							continue;
						case ListType.Bulleted:
							text = this.\u1713;
							num = 1;
							continue;
						case ListType.NoList:
							goto IL_00B0;
						default:
							num = 0;
							continue;
						}
						break;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D8;
						}
						if (false)
						{
						}
						goto IL_00B0;
					case 10:
						listType = ListType.Numbered;
						if (true)
						{
						}
						num = 5;
						continue;
					}
					break;
					IL_00B0:
					text = "";
					num = 6;
					continue;
					IL_00D8:
					num = 10;
					continue;
					IL_00F9:
					listType2 = listType;
					num = 8;
				}
			}
			return text;
		}

		// Token: 0x060040C9 RID: 16585 RVA: 0x003D5DB8 File Offset: 0x003D4DB8
		public ListLevel Clone()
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
			return (ListLevel)this.CloneImpl();
		}

		// Token: 0x060040CA RID: 16586 RVA: 0x003D5E00 File Offset: 0x003D4E00
		internal static ListLevel ᜀ(float A_0, string A_1, ListStyle A_2)
		{
			int num = 14;
			ListLevel listLevel;
			string text;
			for (;;)
			{
				listLevel = A_2.Document.CreateListLevelImpl(A_2);
				listLevel.\u1715 = 1;
				listLevel.\u1717 = ListPatternType.Bullet;
				text = ClipboardData.b("\u2073ήᕷό\u0f7b幽칿\ue781\uf383ꚅ\uda87\ue589\ue18b\uef8dﺏ", num);
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0136;
						}
						goto Block_2;
					case 1:
						num2 = 9;
						continue;
					case 2:
						goto IL_0126;
					case 3:
						if (A_1 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_01AC;
					case 4:
						num2 = 10;
						continue;
					case 5:
						if (!(A_1 == ClipboardData.b("\u1b73", num)))
						{
							num2 = 4;
							continue;
						}
						text = ClipboardData.b("㝳\u1975൷ࡹᕻ᭽\uf27fꊁ쪃\ue385ﾇ", num);
						num2 = 8;
						continue;
					case 6:
						num2 = 0;
						continue;
					case 7:
						goto IL_00A3;
					case 8:
						goto IL_0176;
					case 9:
						goto IL_0136;
					case 10:
						if (!(A_1 == ClipboardData.b("펃", num)))
						{
							num2 = 6;
							continue;
						}
						text = ClipboardData.b("⍳ήᙷᵹ\u187b\u177d\uee7f\ue581\uf783", num);
						num2 = 2;
						continue;
					case 11:
						num2 = 5;
						continue;
					}
					break;
					IL_0136:
					if (!(A_1 == ClipboardData.b("쎃", num)))
					{
						num2 = 11;
					}
					else
					{
						text = ClipboardData.b("❳\u0f75ᕷ\u1879፻ች", num);
						num2 = 7;
					}
				}
			}
			IL_00A3:
			goto IL_01AC;
			Block_2:
			if (false)
			{
			}
			IL_0126:
			IL_0176:
			IL_01AC:
			if (true)
			{
			}
			listLevel.ᜍ.FontName = text;
			listLevel.ᜎ.LeftIndent = A_0;
			listLevel.\u1713 = A_1;
			return listLevel;
		}

		// Token: 0x060040CB RID: 16587 RVA: 0x003D5FE4 File Offset: 0x003D4FE4
		internal static ListLevel ᜀ(int A_0, int A_1, ListPatternType A_2, ListNumberAlignment A_3, ListStyle A_4)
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
			ListLevel listLevel = A_4.Document.CreateListLevelImpl(A_4);
			listLevel.\u1715 = 1;
			listLevel.\u1717 = A_2;
			listLevel.\u1716 = A_3;
			listLevel.NumberPrefix = string.Empty;
			listLevel.NumberSufix = ClipboardData.b("孴", num);
			listLevel.ᜎ.LeftIndent = (float)A_0;
			listLevel.ᜍ.FontName = ClipboardData.b("ⅴṶᑸṺ\u0e7c彾쾀\ue682\uf284Ꞇ\udb88\ue48a\ue08c\uee8eﾐ", num);
			return listLevel;
		}

		// Token: 0x060040CC RID: 16588 RVA: 0x003D6094 File Offset: 0x003D5094
		protected override object CloneImpl()
		{
			ListLevel listLevel;
			for (;;)
			{
				for (;;)
				{
					listLevel = (ListLevel)base.CloneImpl();
					listLevel.ᜍ = new CharacterFormat(base.Document);
					listLevel.ᜎ = new ParagraphFormat(base.Document);
					listLevel.ᜎ.ImportContainer(this.ParagraphFormat);
					listLevel.ᜍ.ImportContainer(this.CharacterFormat);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								listLevel.PicBullet = this.ᜡ.Clone() as DocPicture;
								num = 1;
								continue;
							case 1:
								goto IL_00D3;
							case 2:
								if (this.PicBullet != null)
								{
									num = 0;
									continue;
								}
								goto IL_00D5;
							}
							break;
						}
						break;
					}
					}
				}
			}
			IL_00D3:
			IL_00D5:
			listLevel.\u171B = new byte[this.\u171B.Length];
			this.\u171B.CopyTo(listLevel.\u171B, 0);
			return listLevel;
		}

		// Token: 0x060040CD RID: 16589 RVA: 0x003D619C File Offset: 0x003D519C
		private string ᜂ(int A_0)
		{
			int num = 7;
			switch (0)
			{
			default:
				for (;;)
				{
					ListPatternType u = this.\u1717;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (u != ListPatternType.None)
							{
								goto IL_0261;
							}
							num2 = 1;
							continue;
						case 1:
							if (this.ᜏ != null)
							{
								num2 = 3;
								continue;
							}
							goto IL_01DD;
						case 2:
							goto IL_0206;
						case 3:
							goto IL_01DB;
						case 4:
							if (!this.NoPlaceholder)
							{
								num2 = 2;
								continue;
							}
							goto IL_02DA;
						case 5:
							switch (u)
							{
							case ListPatternType.Arabic:
								num2 = 13;
								continue;
							case ListPatternType.UpRoman:
								goto IL_010D;
							case ListPatternType.LowRoman:
								goto IL_019B;
							case ListPatternType.UpLetter:
								goto IL_022A;
							case ListPatternType.LowLetter:
								num2 = 4;
								continue;
							case ListPatternType.Ordinal:
								goto IL_017F;
							default:
								num2 = 8;
								continue;
							}
							break;
						case 6:
							if (A_0 < 9)
							{
								num2 = 11;
								continue;
							}
							goto IL_012D;
						case 7:
							goto IL_0156;
						case 8:
							num2 = 14;
							continue;
						case 9:
							num2 = 7;
							continue;
						case 10:
							goto IL_0108;
						case 11:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0261;
							default:
								goto IL_00DD;
							}
							break;
						case 12:
							num2 = 0;
							continue;
						case 13:
							if (!this.NoPlaceholder)
							{
								num2 = 10;
								continue;
							}
							goto IL_015B;
						case 14:
							if (u != ListPatternType.LeadingZero)
							{
								num2 = 12;
								continue;
							}
							num2 = 6;
							continue;
						}
						break;
						IL_0261:
						num2 = 9;
					}
				}
				IL_00DD:
				if (false)
				{
				}
				return this.ᜏ + ClipboardData.b("嵬", num) + (A_0 + 1).ToString() + this.ᜐ;
				IL_0108:
				return this.ᜏ + (A_0 + 1).ToString() + this.ᜐ;
				IL_010D:
				return this.ᜏ + this.ᜁ(A_0 + 1).ToUpper() + this.ᜐ;
				IL_012D:
				return this.ᜏ + (A_0 + 1).ToString() + this.ᜐ;
				IL_0156:
				return this.\u1712 + (A_0 + 1).ToString() + this.ᜑ;
				IL_015B:
				return this.ᜏ + this.ᜐ;
				IL_017F:
				return this.\u1712 + this.ᜀ(A_0 + 1, true) + this.ᜑ;
				IL_019B:
				return this.\u1712 + this.ᜁ(A_0 + 1).ToLower() + this.ᜑ;
				IL_01DB:
				return this.ᜏ + this.ᜐ;
				IL_01DD:
				return "";
				IL_0206:
				return this.ᜏ + this.ᜀ(A_0 + 1).ToLower() + this.ᜐ;
				IL_022A:
				return this.\u1712 + this.ᜀ(A_0 + 1).ToUpper() + this.ᜑ;
				IL_02DA:
				return this.ᜏ + this.ᜐ;
			}
		}

		// Token: 0x060040CE RID: 16590 RVA: 0x003D64B4 File Offset: 0x003D54B4
		private string ᜁ(int A_0)
		{
			int num = 1;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.ᜀ(ref A_0, 1000, ClipboardData.b("⩦", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 900, ClipboardData.b("⑦⑨", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 500, ClipboardData.b("⍦", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 400, ClipboardData.b("⑦\u2d68", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 100, ClipboardData.b("⑦", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 90, ClipboardData.b("㽦⩨", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 50, ClipboardData.b("⭦", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 40, ClipboardData.b("㽦╨", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 10, ClipboardData.b("㽦", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 9, ClipboardData.b("\u2e66ㅨ", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 5, ClipboardData.b("ㅦ", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 4, ClipboardData.b("\u2e66㽨", num)));
			stringBuilder.Append(this.ᜀ(ref A_0, 1, ClipboardData.b("\u2e66", num)));
			return stringBuilder.ToString();
		}

		// Token: 0x060040CF RID: 16591 RVA: 0x003D66A0 File Offset: 0x003D56A0
		private string ᜀ(int A_0)
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				Stack<int> stack = ListLevel.ᜀ((float)A_0);
				stringBuilder = new StringBuilder();
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0030;
					case 1:
						goto IL_0030;
					case 2:
						if (stack.Count > 0)
						{
							int num2 = stack.Pop();
							ListLevel.ᜀ(stringBuilder, num2);
							if (true)
							{
							}
							num = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0030;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case 3:
						goto IL_006F;
					}
					break;
					IL_0030:
					num = 2;
				}
			}
			IL_006F:
			return stringBuilder.ToString();
		}

		// Token: 0x060040D0 RID: 16592 RVA: 0x003D6748 File Offset: 0x003D5748
		private string ᜀ(int A_0, bool A_1)
		{
			int num = 3;
			string text;
			for (;;)
			{
				text = "";
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00DE;
					case 1:
						text = this.ᜋ[A_0];
						num2 = 6;
						continue;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D3;
						default:
							goto IL_0111;
						}
						break;
					case 3:
						goto IL_004D;
					case 4:
					{
						if (A_0 < 20)
						{
							num2 = 1;
							continue;
						}
						int num3 = (int)Math.Floor((double)A_0 / 10.0);
						text = this.ᜌ[num3] + ClipboardData.b("䑨", num) + this.ᜋ[A_0 - num3 * 10];
						goto IL_00D3;
					}
					case 5:
						if (A_1)
						{
							num2 = 3;
							continue;
						}
						num2 = 7;
						continue;
					case 6:
						goto IL_0060;
					case 7:
						if (A_0 > 99)
						{
							num2 = 2;
							continue;
						}
						num2 = 4;
						continue;
					}
					break;
					IL_00D3:
					num2 = 0;
				}
			}
			IL_004D:
			throw new NotImplementedException(ClipboardData.b("\u1a68Ὢᑬ\u036eᑰ卲ᥴṶ\u0a78\u0f7a嵼ᅾ\uee80\uf782ꖄ\uee86\ue488ﮊ\ue18c\uea8eﲐ\uf692ﮔ\ue396ﲘﾚ붜\uf19e캠풢", num));
			IL_0060:
			IL_00DE:
			return text;
			IL_0111:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(ClipboardData.b("⩨੪\u036cŮṰݲ啴Ѷ౸\u0b7aർၾ\uf380\uf782ꖄ\ue986ﲈ\ue68a\uef8c\uea8e\ue390뎒\uf294\ue596ﲘ漢\ue99c爵펠莢톤쾦좨얪趬隮袰", num));
		}

		// Token: 0x060040D1 RID: 16593 RVA: 0x003D68A0 File Offset: 0x003D58A0
		private string ᜀ(ref int A_0, int A_1, string A_2)
		{
			if (true)
			{
			}
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (A_0 >= A_1)
						{
							A_0 -= A_1;
							stringBuilder.Append(A_2);
							num = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003A;
						default:
							if (false)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_006B;
					case 2:
						goto IL_003A;
					case 3:
						goto IL_003A;
					}
					break;
					IL_003A:
					num = 0;
				}
			}
			IL_006B:
			return stringBuilder.ToString();
		}

		// Token: 0x060040D2 RID: 16594 RVA: 0x003D6938 File Offset: 0x003D5938
		private static Stack<int> ᜀ(float A_0)
		{
			int num = 2;
			int num2 = 3;
			for (;;)
			{
				Stack<int> stack;
				float num3;
				switch (num2)
				{
				case 0:
					goto IL_0126;
				case 1:
					if (A_0 > 0f)
					{
						num2 = 10;
						continue;
					}
					return stack;
				case 2:
					goto IL_0067;
				case 4:
					if (num3 == 0f)
					{
						num2 = 7;
						continue;
					}
					A_0 /= 26f;
					num2 = 0;
					continue;
				case 5:
					num2 = 1;
					continue;
				case 6:
					if ((float)((int)A_0) <= 26f)
					{
						num2 = 5;
						continue;
					}
					num3 = A_0 % 26f;
					num2 = 4;
					continue;
				case 7:
					A_0 = A_0 / 26f - 1f;
					num3 = 26f;
					num2 = 8;
					continue;
				case 8:
					goto IL_0126;
				case 9:
					goto IL_006C;
				case 10:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A4;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						stack.Push((int)A_0);
						num2 = 11;
						continue;
					}
					break;
				case 11:
					return stack;
				case 12:
					goto IL_006C;
				}
				if (A_0 < 0f)
				{
					num2 = 2;
					continue;
				}
				goto IL_00A4;
				IL_006C:
				num2 = 6;
				continue;
				IL_00A4:
				stack = new Stack<int>();
				num2 = 9;
				continue;
				IL_0126:
				stack.Push((int)num3);
				num2 = 12;
			}
			IL_0067:
			throw new ArgumentOutOfRangeException(ClipboardData.b("१ᡩ൫౭\u196fᅱ", num), A_0, ClipboardData.b("㹧୩k\u1b6dᕯ剱\u1773\u1775ᙷ婹ቻᅽ\uf47fꊁ\ue683\ue385ꢇ\ue689\ue98bﶍ\ue38f늑꒓", num));
		}

		// Token: 0x060040D3 RID: 16595 RVA: 0x003D6AE8 File Offset: 0x003D5AE8
		private static void ᜀ(StringBuilder A_0, int A_1)
		{
			int num = 3;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 > 0)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					goto IL_00B0;
				case 1:
					if (A_1 > 26)
					{
						num2 = 2;
						continue;
					}
					goto IL_00D2;
				case 2:
					goto IL_0079;
				case 3:
					num2 = 1;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0052;
					}
					break;
				}
				IL_0031:
				if (A_0 == null)
				{
					num2 = 4;
					continue;
				}
				num2 = 0;
				continue;
				goto IL_0031;
			}
			IL_0052:
			if (false)
			{
			}
			throw new ArgumentNullException(ClipboardData.b("୨ṪѬ\u036eᕰᙲݴ", num));
			IL_0079:
			IL_00B0:
			throw new ArgumentOutOfRangeException(ClipboardData.b("ݨṪl൮ᑰŲ", num), ClipboardData.b("㽨੪Ŭ\u1a6eᑰ卲ᙴᙶ\u1778孺፼ၾ\uf580ꎂ\ue784\ue286ꦈ\ue78a\ue88cﲎ\ue290뎒ꖔ랖\uf898\uf59a列뾞욠톢삤욦\udda8캪\udfac辮莰薲", num));
			IL_00D2:
			char c = (char)(64 + A_1);
			A_0.Append(c);
		}

		// Token: 0x060040D4 RID: 16596 RVA: 0x003D6BD8 File Offset: 0x003D5BD8
		internal void ᜁ()
		{
			for (;;)
			{
				if (true)
				{
				}
				this.\u171B = null;
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜍ != null)
						{
							num = 5;
							continue;
						}
						goto IL_006F;
					case 1:
						if (this.ᜎ != null)
						{
							num = 2;
							continue;
						}
						return;
					case 2:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						default:
							if (false)
							{
							}
							this.ᜎ.Close();
							this.ᜍ = null;
							num = 4;
							continue;
						}
						break;
					case 3:
						goto IL_006F;
					case 4:
						return;
					case 5:
						goto IL_0051;
					}
					break;
					IL_0051:
					this.ᜍ.Close();
					this.ᜍ = null;
					num = 3;
					continue;
					IL_006F:
					num = 1;
				}
			}
		}

		// Token: 0x060040D5 RID: 16597 RVA: 0x003D6CAC File Offset: 0x003D5CAC
		protected override void ReadXmlAttributes(IXDLSAttributeReader reader)
		{
			int num = 13;
			for (;;)
			{
				base.ReadXmlAttributes(reader);
				int num2 = 30;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (reader.HasAttribute(ClipboardData.b("\u2072Ŵᙶ\u0b78\u0f7a㱼\u0b7e", num)))
						{
							num2 = 29;
							continue;
						}
						goto IL_0235;
					case 1:
						if (reader.HasAttribute(ClipboardData.b("㽲\u1074ၶᡸ\u187aѼⱾ\uf180\ue282\ue684\ue286", num)))
						{
							num2 = 37;
							continue;
						}
						return;
					case 2:
						this.PatternType = (ListPatternType)reader.ReadEnum(ClipboardData.b("⍲ᑴͶ൸Ṻ\u0f7cᅾ햀廒\uf584\ue286", num), typeof(ListPatternType));
						num2 = 24;
						continue;
					case 3:
						goto IL_03A1;
					case 4:
						if (reader.HasAttribute(ClipboardData.b("⍲ݴቶ\u0f78⭺ᱼ\u0b7e\uf580\ue682\uf784\ue986", num)))
						{
							num2 = 8;
							continue;
						}
						goto IL_0573;
					case 5:
						if (!reader.HasAttribute(ClipboardData.b("㵲\u1a74╶ᱸࡺॼṾ\uf380\uf782", num)))
						{
							goto IL_03D5;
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
							num2 = 28;
							continue;
						}
						break;
					case 6:
						if (reader.HasAttribute(ClipboardData.b("㕲\u1a74᭶ᕸᑺ\u0a7c㱾\ue980\ue282\uf784\ue686\uea88ﾊ\ue88cﶎ", num)))
						{
							num2 = 27;
							continue;
						}
						goto IL_01D7;
					case 7:
						goto IL_0573;
					case 8:
						this.UsePrevLevelPattern = reader.ReadBoolean(ClipboardData.b("⍲ݴቶ\u0f78⭺ᱼ\u0b7e\uf580\ue682\uf784\ue986", num));
						num2 = 7;
						continue;
					case 9:
						if (reader.HasAttribute(ClipboardData.b("㽲\u1074ၶᡸ\u187aѼ", num)))
						{
							num2 = 39;
							continue;
						}
						goto IL_029D;
					case 10:
						goto IL_0235;
					case 11:
						goto IL_0269;
					case 12:
						if (reader.HasAttribute(ClipboardData.b("ㅲt᭶ᕸṺॼ⽾\ue080\uf782\uf184\ue286ﮈ\ue58a", num)))
						{
							num2 = 22;
							continue;
						}
						goto IL_03A1;
					case 13:
						goto IL_0602;
					case 14:
						if (reader.HasAttribute(ClipboardData.b("㽲\u1074ၶᡸ\u187aѼ㙾\uef80\ue782\ue084\ue986ﶈ", num)))
						{
							num2 = 15;
							continue;
						}
						goto IL_0602;
					case 15:
						this.\u171E = reader.ReadInt(ClipboardData.b("㽲\u1074ၶᡸ\u187aѼ㙾\uef80\ue782\ue084\ue986ﶈ", num));
						num2 = 13;
						continue;
					case 16:
						if (reader.HasAttribute(ClipboardData.b("⍲ݴቶὸ⭺ᱼ\u0b7e\uf580\ue682\uf784\ue986", num)))
						{
							num2 = 25;
							continue;
						}
						this.NumberPrefix = null;
						num2 = 38;
						continue;
					case 17:
						if (reader.HasAttribute(ClipboardData.b("㩲ٴ㭶ᱸᱺᱼ\u137e", num)))
						{
							num2 = 31;
							continue;
						}
						goto IL_0409;
					case 18:
						return;
					case 19:
						this.TextPosition = reader.ReadFloat(ClipboardData.b("㩲᭴፶ᱸᕺॼ", num));
						num2 = 34;
						continue;
					case 20:
						if (reader.HasAttribute(ClipboardData.b("⍲ᑴͶ൸Ṻ\u0f7cᅾ햀廒\uf584\ue286", num)))
						{
							num2 = 2;
							continue;
						}
						goto IL_02FB;
					case 21:
						this.NumberAlignment = (ListNumberAlignment)reader.ReadEnum(ClipboardData.b("㵲t\u1a76᭸Ṻ\u0f7c㹾\ued80\uea82\ue284\ue986", num), typeof(ListNumberAlignment));
						num2 = 40;
						continue;
					case 22:
						if (true)
						{
						}
						this.BulletCharacter = reader.ReadString(ClipboardData.b("ㅲt᭶ᕸṺॼ⽾\ue080\uf782\uf184\ue286ﮈ\ue58a", num));
						num2 = 3;
						continue;
					case 23:
						if (reader.HasAttribute(ClipboardData.b("㵲t\u1a76᭸Ṻ\u0f7c㹾\ued80\uea82\ue284\ue986", num)))
						{
							num2 = 21;
							continue;
						}
						goto IL_04B9;
					case 24:
						goto IL_02FB;
					case 25:
						this.NumberPrefix = reader.ReadString(ClipboardData.b("⍲ݴቶὸ⭺ᱼ\u0b7e\uf580\ue682\uf784\ue986", num));
						num2 = 43;
						continue;
					case 26:
						if (reader.HasAttribute(ClipboardData.b("\u2072tᅶ⥸\u1a7aॼ\u0b7e\ue480\uf182\ueb84", num)))
						{
							num2 = 36;
							continue;
						}
						this.NumberSufix = null;
						num2 = 33;
						continue;
					case 27:
						this.FollowCharacter = (FollowCharacterType)reader.ReadEnum(ClipboardData.b("㕲\u1a74᭶ᕸᑺ\u0a7c㱾\ue980\ue282\uf784\ue686\uea88ﾊ\ue88cﶎ", num), typeof(FollowCharacterType));
						num2 = 41;
						continue;
					case 28:
						this.NoRestartByHigher = reader.ReadBoolean(ClipboardData.b("㵲\u1a74╶ᱸࡺॼṾ\uf380\uf782", num));
						num2 = 32;
						continue;
					case 29:
						this.StartAt = reader.ReadInt(ClipboardData.b("\u2072Ŵᙶ\u0b78\u0f7a㱼\u0b7e", num));
						num2 = 10;
						continue;
					case 30:
						if (reader.HasAttribute(ClipboardData.b("㩲᭴፶ᱸᕺॼ", num)))
						{
							num2 = 19;
							continue;
						}
						goto IL_05CE;
					case 31:
						this.IsLegalStyleNumbering = reader.ReadBoolean(ClipboardData.b("㩲ٴ㭶ᱸᱺᱼ\u137e", num));
						num2 = 35;
						continue;
					case 32:
						goto IL_03D5;
					case 33:
						goto IL_0269;
					case 34:
						goto IL_05CE;
					case 35:
						goto IL_0409;
					case 36:
						this.NumberSufix = reader.ReadString(ClipboardData.b("\u2072tᅶ⥸\u1a7aॼ\u0b7e\ue480\uf182\ueb84", num));
						num2 = 11;
						continue;
					case 37:
						this.\u171D = reader.ReadInt(ClipboardData.b("㽲\u1074ၶᡸ\u187aѼⱾ\uf180\ue282\ue684\ue286", num));
						num2 = 18;
						continue;
					case 38:
						goto IL_0370;
					case 39:
						this.\u171C = reader.ReadBoolean(ClipboardData.b("㽲\u1074ၶᡸ\u187aѼ", num));
						num2 = 42;
						continue;
					case 40:
						goto IL_04B9;
					case 41:
						goto IL_01D7;
					case 42:
						goto IL_029D;
					case 43:
						goto IL_0370;
					}
					break;
					IL_01D7:
					num2 = 17;
					continue;
					IL_0235:
					num2 = 23;
					continue;
					IL_0269:
					num2 = 12;
					continue;
					IL_029D:
					num2 = 14;
					continue;
					IL_02FB:
					num2 = 4;
					continue;
					IL_0370:
					num2 = 26;
					continue;
					IL_03A1:
					num2 = 20;
					continue;
					IL_03D5:
					num2 = 9;
					continue;
					IL_0409:
					num2 = 5;
					continue;
					IL_04B9:
					num2 = 6;
					continue;
					IL_0573:
					num2 = 0;
					continue;
					IL_05CE:
					num2 = 16;
					continue;
					IL_0602:
					num2 = 1;
				}
			}
		}

		// Token: 0x060040D6 RID: 16598 RVA: 0x003D7328 File Offset: 0x003D6328
		protected override void WriteXmlAttributes(IXDLSAttributeWriter writer)
		{
			int num = 17;
			for (;;)
			{
				base.WriteXmlAttributes(writer);
				writer.WriteValue(ClipboardData.b("㹶\u1778ὺ\u187cᅾ\uf580", num), this.TextPosition);
				writer.WriteValue(ClipboardData.b("❶\u0b78Ṻ᭼⽾\ue080\uf782\uf184\ue286ﮈ\ue58a", num), this.NumberPrefix);
				writer.WriteValue(ClipboardData.b("⑶౸ᵺ\u2d7cṾ\uf580\uf782\ue084\uf586\ue788", num), this.NumberSufix);
				writer.WriteValue(ClipboardData.b("㕶౸\u177aᅼ\u1a7e\uf580펂\ue484\uf386ﶈ\uee8aﾌ\ue18e", num), this.BulletCharacter);
				writer.WriteValue(ClipboardData.b("❶ᡸ\u0f7aॼ\u1a7e\uf380\ued82톄ﺆ麗\uee8a", num), this.PatternType);
				writer.WriteValue(ClipboardData.b("❶\u0b78Ṻ\u0b7c⽾\ue080\uf782\uf184\ue286ﮈ\ue58a", num), this.UsePrevLevelPattern);
				writer.WriteValue(ClipboardData.b("⑶൸\u1a7a\u0f7c\u0b7e삀\uf782", num), this.StartAt);
				ListStyle ownerListStyle = this.OwnerListStyle;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							writer.WriteValue(ClipboardData.b("㥶౸ᙺὼ\u1a7e\uf380슂\ue984\uee86\uee88\ue58a", num), this.NumberAlignment);
							num2 = 3;
							continue;
						}
						break;
					case 1:
						num2 = 6;
						continue;
					case 2:
						writer.WriteValue(ClipboardData.b("㭶ᱸᱺᱼ᱾\uf880", num), this.\u171C);
						writer.WriteValue(ClipboardData.b("㭶ᱸᱺᱼ᱾\uf880쪂\ueb84\ue386\uec88\ue58a歷", num), this.\u171E);
						writer.WriteValue(ClipboardData.b("㭶ᱸᱺᱼ᱾\uf880킂\uf584\ue686\uea88\uee8a", num), this.\u171D);
						num2 = 4;
						continue;
					case 3:
						goto IL_0118;
					case 4:
						return;
					case 5:
						if (ownerListStyle != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_0118;
					case 6:
						if (ownerListStyle.ListType == ListType.Numbered)
						{
							num2 = 0;
							continue;
						}
						goto IL_0118;
					case 7:
						if (this.\u171C)
						{
							if (true)
							{
							}
							num2 = 2;
							continue;
						}
						return;
					}
					break;
					IL_0118:
					writer.WriteValue(ClipboardData.b("㹶\u0a78㝺\u187c\u187e\ue080\uef82", num), this.IsLegalStyleNumbering);
					writer.WriteValue(ClipboardData.b("ㅶᙸ\u177aᅼၾ\uf680삂\ued84\ue686ﮈ\uea8a\uee8cﮎ\uf490\ue192", num), this.FollowCharacter);
					writer.WriteValue(ClipboardData.b("㥶ᙸ⥺\u187c౾\uf580\ue282\uf784\uf386", num), this.NoRestartByHigher);
					num2 = 7;
				}
			}
		}

		// Token: 0x060040D7 RID: 16599 RVA: 0x003D75A0 File Offset: 0x003D65A0
		protected override void InitXDLSHolder()
		{
			int num = 12;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			base.InitXDLSHolder();
			base.XDLSHolder.AddElement(ClipboardData.b("ɱᕳѵ\u1977ᵹ\u0e7bώ\uf07f\uea81\ua983\ue085\ue787\uf889\ue18b\uef8d\ue48f", num), this.ᜎ);
			base.XDLSHolder.AddElement(ClipboardData.b("ᅱᱳ\u1775\u0a77᭹ύ\u0a7d\ue57f\uf081\ua983\ue085\ue787\uf889\ue18b\uef8d\ue48f", num), this.ᜍ);
		}

		// Token: 0x04003002 RID: 12290
		private new const float ᜀ = 26f;

		// Token: 0x04003003 RID: 12291
		private const int ᜁ = 64;

		// Token: 0x04003004 RID: 12292
		internal const string ᜂ = "\0";

		// Token: 0x04003005 RID: 12293
		internal const string ᜃ = "\u0001";

		// Token: 0x04003006 RID: 12294
		internal const string ᜄ = "\u0002";

		// Token: 0x04003007 RID: 12295
		internal const string ᜅ = "\u0003";

		// Token: 0x04003008 RID: 12296
		internal const string ᜆ = "\u0004";

		// Token: 0x04003009 RID: 12297
		internal const string ᜇ = "\u0005";

		// Token: 0x0400300A RID: 12298
		internal const string ᜈ = "\u0006";

		// Token: 0x0400300B RID: 12299
		internal const string ᜉ = "\a";

		// Token: 0x0400300C RID: 12300
		internal const string ᜊ = "\b";

		// Token: 0x0400300D RID: 12301
		private readonly string[] ᜋ;

		// Token: 0x0400300E RID: 12302
		private readonly string[] ᜌ;

		// Token: 0x0400300F RID: 12303
		private CharacterFormat ᜍ;

		// Token: 0x04003010 RID: 12304
		private ParagraphFormat ᜎ;

		// Token: 0x04003011 RID: 12305
		private string ᜏ;

		// Token: 0x04003012 RID: 12306
		private string ᜐ;

		// Token: 0x04003013 RID: 12307
		private string ᜑ;

		// Token: 0x04003014 RID: 12308
		private string \u1712;

		// Token: 0x04003015 RID: 12309
		private string \u1713;

		// Token: 0x04003016 RID: 12310
		private long \u2609\u0095\u00A5\u00A8;

		// Token: 0x04003017 RID: 12311
		private bool \u1714;

		// Token: 0x04003018 RID: 12312
		private int \u1715;

		// Token: 0x04003019 RID: 12313
		private ListNumberAlignment \u1716;

		// Token: 0x0400301A RID: 12314
		private ListPatternType \u1717;

		// Token: 0x0400301B RID: 12315
		private bool \u1718;

		// Token: 0x0400301C RID: 12316
		private FollowCharacterType \u1719;

		// Token: 0x0400301D RID: 12317
		private bool \u171A;

		// Token: 0x0400301E RID: 12318
		private byte[] \u171B;

		// Token: 0x0400301F RID: 12319
		private bool \u171C;

		// Token: 0x04003020 RID: 12320
		private float \u25D9\u0083\u0094\u0094;

		// Token: 0x04003021 RID: 12321
		private int \u171D;

		// Token: 0x04003022 RID: 12322
		private int \u171E;

		// Token: 0x04003023 RID: 12323
		private string ᜟ;

		// Token: 0x04003024 RID: 12324
		private bool ᜠ;

		// Token: 0x04003025 RID: 12325
		private DocPicture ᜡ;

		// Token: 0x04003026 RID: 12326
		private bool \u25D9\u009A\u00AB\u0091;

		// Token: 0x04003027 RID: 12327
		private short ᜢ;

		// Token: 0x04003028 RID: 12328
		private bool ᜣ;

		// Token: 0x04003029 RID: 12329
		[CompilerGenerated]
		private bool ᜤ;
	}
}
