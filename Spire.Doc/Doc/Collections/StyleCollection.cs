using System;
using System.Collections;
using Spire.CompoundFile.Doc;
using Spire.Doc.Documents;
using Spire.Doc.Documents.XML;
using Spire.Doc.Interface;

namespace Spire.Doc.Collections
{
	// Token: 0x02000358 RID: 856
	public class StyleCollection : DocumentSerializableCollection, IStyleCollection
	{
		/// <summary>
		/// Gets the at the specified index.
		/// </summary>
		/// <value></value>
		/// <returns></returns>
		// Token: 0x17000287 RID: 647
		public IStyle this[int index]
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
				return (IStyle)base.InnerList[index];
			}
		}

		// Token: 0x17000288 RID: 648
		// (get) Token: 0x06002DFE RID: 11774 RVA: 0x002BDDA8 File Offset: 0x002BCDA8
		// (set) Token: 0x06002DFF RID: 11775 RVA: 0x002BDDEC File Offset: 0x002BCDEC
		internal bool FixedIndex13HasStyle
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

		// Token: 0x17000289 RID: 649
		// (get) Token: 0x06002E00 RID: 11776 RVA: 0x002BDE30 File Offset: 0x002BCE30
		// (set) Token: 0x06002E01 RID: 11777 RVA: 0x002BDE74 File Offset: 0x002BCE74
		internal bool FixedIndex14HasStyle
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

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x06002E02 RID: 11778 RVA: 0x002BDEB8 File Offset: 0x002BCEB8
		// (set) Token: 0x06002E03 RID: 11779 RVA: 0x002BDEFC File Offset: 0x002BCEFC
		internal string FixedIndex13StyleName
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

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06002E04 RID: 11780 RVA: 0x002BDF40 File Offset: 0x002BCF40
		// (set) Token: 0x06002E05 RID: 11781 RVA: 0x002BDF84 File Offset: 0x002BCF84
		internal string FixedIndex14StyleName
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜃ = value;
			}
		}

		// Token: 0x06002E06 RID: 11782 RVA: 0x002BDFC8 File Offset: 0x002BCFC8
		internal StyleCollection(Document A_0)
			: base(A_0, A_0)
		{
		}

		/// <summary>
		/// Adds Style to collection 
		/// </summary>
		/// <param name="style">The style.</param>
		/// <returns></returns>
		// Token: 0x06002E07 RID: 11783 RVA: 0x002BDFF4 File Offset: 0x002BCFF4
		public int Add(IStyle style)
		{
			int num = 9;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_005C;
				case 2:
				{
					IL_0073:
					if (style is spr\u173A)
					{
						num2 = 6;
						continue;
					}
					Style style2;
					(style as Style).ApplyBaseStyle(style2.Name);
					num2 = 11;
					continue;
				}
				case 3:
				{
					Style style2;
					(style as ParagraphStyle).ApplyBaseStyle(style2.Name);
					num2 = 7;
					continue;
				}
				case 4:
					goto IL_01D3;
				case 5:
					goto IL_0088;
				case 6:
				{
					Style style2;
					(style as spr\u173A).ApplyBaseStyle(style2.Name);
					num2 = 4;
					continue;
				}
				case 7:
					goto IL_01D3;
				case 8:
					if (style is ParagraphStyle)
					{
						num2 = 3;
						continue;
					}
					num2 = 2;
					continue;
				case 9:
				{
					Style style3;
					if (style3 == null)
					{
						num2 = 12;
						continue;
					}
					goto IL_0088;
				}
				case 10:
				{
					Style style2 = (style as Style).BaseStyle as Style;
					Style style3 = this.FindByName(style2.Name, style2.StyleType) as Style;
					if (true)
					{
					}
					num2 = 9;
					continue;
				}
				case 11:
					goto IL_01D3;
				case 12:
				{
					Style style2;
					this.Add(style2.Clone());
					num2 = 5;
					continue;
				}
				case 13:
					if ((style as Style).BaseStyle != null)
					{
						num2 = 10;
						continue;
					}
					goto IL_01D3;
				}
				if (style == null)
				{
					num2 = 0;
					continue;
				}
				DocumentSerializable documentSerializable = (DocumentSerializable)style;
				documentSerializable.CloneRelationsTo(base.Document, null);
				documentSerializable.ᜀ(base.Document);
				num2 = 13;
				continue;
				IL_01D3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0073;
				default:
					goto IL_01E9;
				}
				IL_0088:
				num2 = 8;
			}
			IL_005C:
			throw new ArgumentNullException(ClipboardData.b("ᱮհੲᥴቶ", num));
			IL_01E9:
			if (false)
			{
			}
			return base.InnerList.Add(style);
		}

		/// <summary>
		/// Finds Style by name
		/// </summary>
		/// <param name="name">The name.</param>
		/// <returns></returns>
		// Token: 0x06002E08 RID: 11784 RVA: 0x002BE1FC File Offset: 0x002BD1FC
		public Style FindByName(string name)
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
			return StyleCollection.ᜀ(base.InnerList, name) as Style;
		}

		/// <summary>
		/// Finds Style by name
		/// </summary>
		/// <param name="name">The name.</param>
		/// <param name="styleType">Type of the style.</param>
		/// <returns></returns>
		// Token: 0x06002E09 RID: 11785 RVA: 0x002BE248 File Offset: 0x002BD248
		public IStyle FindByName(string name, StyleType styleType)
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
			return StyleCollection.ᜀ(base.InnerList, name, styleType);
		}

		/// <summary>
		/// Finds Style by id
		/// </summary>
		/// <param name="styleId">The style id.</param>
		/// <returns></returns>
		// Token: 0x06002E0A RID: 11786 RVA: 0x002BE290 File Offset: 0x002BD290
		public IStyle FindById(int styleId)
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
			return StyleCollection.ᜀ(base.InnerList, styleId);
		}

		// Token: 0x06002E0B RID: 11787 RVA: 0x002BE2D8 File Offset: 0x002BD2D8
		internal override void CloneToImpl(CollectionEx coll)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0031:
					int num;
					StyleCollection styleCollection;
					int num2;
					int count;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00B2:
						num = 3;
						break;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						styleCollection = coll as StyleCollection;
						num2 = 0;
						count = base.InnerList.Count;
						num = 1;
						break;
					}
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (num2 >= count)
							{
								num = 2;
								continue;
							}
							goto IL_008F;
						case 1:
							goto IL_0077;
						case 2:
							return;
						case 3:
							goto IL_0077;
						}
						goto IL_0031;
						IL_0077:
						num = 0;
					}
					IL_008F:
					IStyle style = base.InnerList[num2] as IStyle;
					styleCollection.Add(style.Clone());
					num2++;
					goto IL_00B2;
				}
				return;
			}
		}

		// Token: 0x06002E0C RID: 11788 RVA: 0x002BE3A8 File Offset: 0x002BD3A8
		internal static IStyle ᜀ(IList A_0, string A_1)
		{
			IStyle style;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					style = null;
					int num = 0;
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 5;
							continue;
						case 1:
							goto IL_00A4;
						case 2:
						{
							if (num >= A_0.Count)
							{
								num2 = 3;
								continue;
							}
							IStyle style2 = A_0[num] as IStyle;
							num2 = 6;
							continue;
						}
						case 3:
							goto IL_00C3;
						case 4:
							goto IL_0060;
						case 5:
						{
							IStyle style2;
							if (style2.Name == A_1)
							{
								num2 = 8;
								continue;
							}
							goto IL_0060;
						}
						case 6:
						{
							IStyle style2;
							if (style2 != null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0060;
						}
						case 7:
							goto IL_00A4;
						case 8:
						{
							IStyle style2;
							style = style2;
							if (true)
							{
							}
							num2 = 4;
							continue;
						}
						}
						break;
						IL_0060:
						num++;
						num2 = 7;
						continue;
						IL_00A4:
						num2 = 2;
					}
				}
				IL_00C3:
				break;
			}
			return style;
		}

		// Token: 0x06002E0D RID: 11789 RVA: 0x002BE4A4 File Offset: 0x002BD4A4
		internal static IStyle ᜀ(IList A_0, string A_1, StyleType A_2)
		{
			int num;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_0070:
				num++;
				num2 = 10;
				break;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				goto IL_0062;
			}
			IStyle style;
			for (;;)
			{
				IL_0030:
				switch (num2)
				{
				case 0:
					return style;
				case 1:
				{
					if (num >= A_0.Count)
					{
						num2 = 0;
						continue;
					}
					Style style2 = A_0[num] as Style;
					num2 = 7;
					continue;
				}
				case 2:
					goto IL_0118;
				case 3:
				{
					Style style2;
					if (style2.StyleType == A_2)
					{
						num2 = 8;
						continue;
					}
					goto IL_0070;
				}
				case 4:
					num2 = 3;
					continue;
				case 5:
					goto IL_00BE;
				case 6:
					num2 = 9;
					continue;
				case 7:
				{
					Style style2;
					if (style2 != null)
					{
						num2 = 6;
						continue;
					}
					goto IL_0070;
				}
				case 8:
				{
					Style style2;
					style = style2;
					num2 = 2;
					continue;
				}
				case 9:
				{
					Style style2;
					if (style2.Name == A_1)
					{
						num2 = 4;
						continue;
					}
					goto IL_0070;
				}
				case 10:
					goto IL_00BE;
				}
				goto IL_0062;
				IL_00BE:
				num2 = 1;
			}
			return style;
			IL_0118:
			goto IL_0070;
			IL_0062:
			style = null;
			num = 0;
			num2 = 5;
			goto IL_0030;
		}

		// Token: 0x06002E0E RID: 11790 RVA: 0x002BE5D0 File Offset: 0x002BD5D0
		internal static IStyle ᜀ(IList A_0, int A_1)
		{
			IStyle style;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				for (;;)
				{
					style = null;
					int num = 0;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							Style style2;
							if (style2 != null)
							{
								num2 = 5;
								continue;
							}
							goto IL_0060;
						}
						case 1:
						{
							Style style2;
							if (style2.StyleId == A_1)
							{
								num2 = 3;
								continue;
							}
							goto IL_0060;
						}
						case 2:
							goto IL_009C;
						case 3:
						{
							Style style2;
							style = style2;
							num2 = 7;
							continue;
						}
						case 4:
							goto IL_00B8;
						case 5:
							num2 = 1;
							continue;
						case 6:
							goto IL_009C;
						case 7:
							goto IL_0060;
						case 8:
						{
							if (num >= A_0.Count)
							{
								num2 = 4;
								continue;
							}
							Style style2 = A_0[num] as Style;
							num2 = 0;
							continue;
						}
						}
						break;
						IL_0060:
						num++;
						num2 = 6;
						continue;
						IL_009C:
						num2 = 8;
					}
				}
				IL_00B8:
				if (true)
				{
				}
				break;
			}
			return style;
		}

		// Token: 0x06002E0F RID: 11791 RVA: 0x002BE6C4 File Offset: 0x002BD6C4
		protected override OwnerHolder CreateItem(IXDLSContentReader reader)
		{
			int num = 19;
			for (;;)
			{
				IL_0021:
				int num2;
				string attributeValue;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0067:
					num2 = 1;
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					attributeValue = reader.GetAttributeValue(ClipboardData.b("൸ɺർ\u1a7e", num));
					num2 = 2;
					break;
				}
				string text;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00B3;
					case 1:
						num2 = 3;
						continue;
					case 2:
						goto IL_0062;
					case 3:
						if (text == ClipboardData.b("㩸፺ᱼൾ\ue080\ue082\uf184\ue286ﮈ\ud88a歷\uf68e\ufd90\uf692", num))
						{
							num2 = 0;
							continue;
						}
						goto IL_00B5;
					}
					goto IL_0021;
				}
				IL_0062:
				if ((text = attributeValue) != null)
				{
					goto IL_0067;
				}
				goto IL_00B5;
			}
			IL_00B3:
			return new sprᯉ(base.Document);
			IL_00B5:
			return new ParagraphStyle(base.Document);
		}

		// Token: 0x06002E10 RID: 11792 RVA: 0x002BE794 File Offset: 0x002BD794
		protected override string GetTagItemName()
		{
			int num = 1;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return ClipboardData.b("ᑦᵨቪŬ੮", num);
		}

		// Token: 0x0400269D RID: 9885
		internal new bool ᜀ;

		// Token: 0x0400269E RID: 9886
		internal bool ᜁ;

		// Token: 0x0400269F RID: 9887
		internal string ᜂ = string.Empty;

		// Token: 0x040026A0 RID: 9888
		private byte[] \u2609\u00A9\u0080\u008E;

		// Token: 0x040026A1 RID: 9889
		private int \u25D8\u009E\u00A1\u0082;

		// Token: 0x040026A2 RID: 9890
		private string \u2460\u008B\u008D\u00AE;

		// Token: 0x040026A3 RID: 9891
		private string \u25D8\u0088\u0099\u0088;

		// Token: 0x040026A4 RID: 9892
		private bool[] \u2609\u00A7\u009C\u0085;

		// Token: 0x040026A5 RID: 9893
		private bool[] \u25D8\u0080\u009F\u0095;

		// Token: 0x040026A6 RID: 9894
		internal string ᜃ = string.Empty;
	}
}
