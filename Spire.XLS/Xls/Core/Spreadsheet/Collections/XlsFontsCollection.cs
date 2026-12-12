using System;
using System.Collections.Generic;
using Spire.Xls.Core.Parser.Biff_Records;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x0200003B RID: 59
	public class XlsFontsCollection : CollectionExtended<XlsFont>
	{
		// Token: 0x06000401 RID: 1025 RVA: 0x00024850 File Offset: 0x00023850
		internal XlsFontsCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
		}

		// Token: 0x17000154 RID: 340
		public IFont this[int index]
		{
			get
			{
				int num = 16;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_008F;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_008F;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							break;
						}
						break;
					case 2:
						goto IL_00A5;
					case 3:
						num2 = 0;
						continue;
					}
					if (index >= 0)
					{
						num2 = 3;
						continue;
					}
					break;
					IL_008F:
					if (index < base.InnerList.Count)
					{
						goto IL_00A7;
					}
					num2 = 2;
				}
				IL_0065:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⽅♇⹉⥋㙍", num), RecordTableEnumerator.b("ཅ♇⹉⥋㙍灏㭑❓癕㝗⽙⡛繝ཟѡ䑣ᑥ१ѩ୫୭幯", num));
				IL_00A5:
				goto IL_0065;
				IL_00A7:
				return base.InnerList[index];
			}
		}

		// Token: 0x06000403 RID: 1027 RVA: 0x00024938 File Offset: 0x00023938
		internal new XlsFont ᜀ(spr\u2267 A_0)
		{
			int num = 16;
			if (A_0 != null)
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
					XlsFont xlsFont = base.AppImplementation.ᜀ(this, A_0);
					return (XlsFont)this.Add(xlsFont);
				}
				}
			}
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㑅ⵇ⥉⍋㱍㑏", num));
		}

		// Token: 0x06000404 RID: 1028 RVA: 0x000249B0 File Offset: 0x000239B0
		protected internal IFont Add(IFont font)
		{
			int num = 15;
			XlsFont xlsFont;
			for (;;)
			{
				xlsFont = font as XlsFont;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0099;
					case 1:
						if (xlsFont == null)
						{
							num2 = 2;
							continue;
						}
						num2 = 3;
						continue;
					case 2:
						goto IL_003B;
					case 3:
						if (!this.ᜁ.ContainsKey(xlsFont))
						{
							goto IL_00AF;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003D;
						default:
							if (false)
							{
							}
							if (true)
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
			IL_003B:
			throw new ArgumentException(RecordTableEnumerator.b("ф⍆ⵈ歊⭌⁎㽐❒畔ㅖ㡘㉚ㅜ㩞ՠ佢䕤\u2e66ݨᵪ౬\u036eᡰ\u1772啴Ͷx\u0b7a\u187c彾\ue280\ue282\uf684\uf386ꞈ", num));
			IL_003D:
			return this.ᜁ[xlsFont];
			IL_0099:
			goto IL_003D;
			IL_00AF:
			this.ForceAdd(xlsFont);
			return xlsFont;
		}

		/// <summary>
		/// Inserts default fonts into collection.
		/// </summary>
		// Token: 0x06000405 RID: 1029 RVA: 0x00024A74 File Offset: 0x00023A74
		public void InsertDefaultFonts()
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
			spr\u2267 spr_u = (spr\u2267)spr\u175E.ᜀ(TBIFFRecord.Font);
			spr_u.ᜀ(base.AppImplementation.\u1715());
			spr_u.ᜀ((ushort)XlsFont.SizeInTwips(base.AppImplementation.\u171A()));
			this.ForceAdd(base.AppImplementation.ᜀ(this, spr_u));
			spr_u = (spr\u2267)spr_u.Clone();
			this.ForceAdd(base.AppImplementation.ᜀ(this, spr_u));
			spr_u = (spr\u2267)spr_u.Clone();
			this.ForceAdd(base.AppImplementation.ᜀ(this, spr_u));
			spr_u = (spr\u2267)spr_u.Clone();
			this.ForceAdd(base.AppImplementation.ᜀ(this, spr_u));
			base.InnerList.Add(base.InnerList[0]);
		}

		// Token: 0x06000406 RID: 1030 RVA: 0x00024B6C File Offset: 0x00023B6C
		private new void ᜀ()
		{
			int num = 6;
			this.ᜀ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
			if (this.ᜀ != null)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002E;
				}
				if (true)
				{
				}
				if (false)
				{
				}
				return;
			}
			IL_002E:
			throw new ArgumentNullException(RecordTableEnumerator.b("砻栽ℿ⹁摃㑅ⵇ⥉⍋㱍㑏牑㝓㝕㙗㑙㍛⩝䁟aţ䙥\u0e67թᥫmᑯ山", num));
		}

		// Token: 0x06000407 RID: 1031 RVA: 0x00024BEC File Offset: 0x00023BEC
		protected internal void ForceAdd(XlsFont font)
		{
			int num = 5;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					goto IL_008A;
				case 2:
					goto IL_0065;
				case 3:
					base.InnerList.Add(base.InnerList[0]);
					num = 2;
					continue;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008A;
					}
					if (false)
					{
					}
					if (true)
					{
					}
					this.ᜁ.Add(font, font);
					num = 0;
					continue;
				}
				if (base.InnerList.Count == 4)
				{
					num = 3;
					continue;
				}
				IL_0065:
				font.Index = base.InnerList.Count;
				base.InnerList.Add(font);
				num = 1;
				continue;
				IL_008A:
				if (this.ᜁ.ContainsKey(font))
				{
					break;
				}
				num = 4;
			}
		}

		// Token: 0x06000408 RID: 1032 RVA: 0x00024CF0 File Offset: 0x00023CF0
		public void SerializeDataToList(RecordArrayList records)
		{
			for (;;)
			{
				int num = 0;
				int count = base.InnerList.Count;
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						XlsFont xlsFont = base.InnerList[num];
						xlsFont.SerializeDataToList(records);
						num2 = 6;
						continue;
					}
					case 1:
						goto IL_00AF;
					case 2:
						return;
					case 3:
						if (num == 4)
						{
							goto IL_003C;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00BA;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						break;
					case 4:
						goto IL_00BA;
					case 5:
						goto IL_00AF;
					case 6:
						goto IL_003C;
					}
					break;
					IL_003C:
					num++;
					if (true)
					{
					}
					num2 = 1;
					continue;
					IL_00BA:
					if (num >= count)
					{
						num2 = 2;
						continue;
					}
					num2 = 3;
					continue;
					IL_00AF:
					num2 = 4;
				}
			}
		}

		// Token: 0x06000409 RID: 1033 RVA: 0x00024DC8 File Offset: 0x00023DC8
		public new bool Contains(XlsFont font)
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
			return this.ᜁ.ContainsKey(font);
		}

		// Token: 0x0600040A RID: 1034 RVA: 0x00024E10 File Offset: 0x00023E10
		protected internal Dictionary<int, int> AddRange(XlsFontsCollection fonts)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_00D6;
					case 1:
					{
						if (num3 == 4)
						{
							num2 = 6;
							continue;
						}
						XlsFont xlsFont = fonts[num3] as XlsFont;
						int num4 = this.ᜀ(xlsFont);
						Dictionary<int, int> dictionary;
						dictionary.Add(num3, num4);
						num2 = 11;
						continue;
					}
					case 2:
					{
						if (fonts == this)
						{
							num2 = 0;
							continue;
						}
						Dictionary<int, int> dictionary = new Dictionary<int, int>();
						num3 = 0;
						int count = fonts.Count;
						num2 = 7;
						continue;
					}
					case 3:
						goto IL_00DB;
					case 4:
						goto IL_0065;
					case 6:
					{
						Dictionary<int, int> dictionary;
						dictionary.Add(num3, num3);
						num2 = 3;
						continue;
					}
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
						{
							Dictionary<int, int> dictionary;
							return dictionary;
						}
						default:
							if (false)
							{
							}
							goto IL_0121;
						}
						break;
					case 8:
					{
						Dictionary<int, int> dictionary;
						return dictionary;
					}
					case 9:
						goto IL_0121;
					case 10:
					{
						int count;
						if (num3 >= count)
						{
							num2 = 8;
							continue;
						}
						num2 = 1;
						continue;
					}
					case 11:
						if (true)
						{
						}
						goto IL_00DB;
					}
					if (fonts == null)
					{
						num2 = 4;
						continue;
					}
					num2 = 2;
					continue;
					IL_00DB:
					num3++;
					num2 = 9;
					continue;
					IL_0121:
					num2 = 10;
				}
				IL_0065:
				throw new ArgumentNullException(RecordTableEnumerator.b("☿ⵁ⩃㉅㭇", num));
				IL_00D6:
				return null;
			}
			}
		}

		// Token: 0x0600040B RID: 1035 RVA: 0x00024F9C File Offset: 0x00023F9C
		protected internal Dictionary<int, int> AddRange(ICollection<int> colFonts, XlsFontsCollection sourceFonts)
		{
			int num = 1;
			switch (0)
			{
			default:
			{
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (sourceFonts == null)
						{
							num2 = 4;
							continue;
						}
						if (true)
						{
						}
						Dictionary<int, int> dictionary = new Dictionary<int, int>();
						IEnumerator<int> enumerator = colFonts.GetEnumerator();
						num2 = 2;
						continue;
					}
					case 1:
						goto IL_004C;
					case 2:
						goto IL_01AA;
					case 4:
						goto IL_017C;
					}
					if (colFonts == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_004C:
				throw new ArgumentNullException(RecordTableEnumerator.b("吶嘸场笼倾⽀㝂㙄", num));
				IL_0139:
				throw new ArgumentNullException(RecordTableEnumerator.b("䐶嘸为似尾⑀Ղ⩄⥆㵈㡊", num));
				IL_017C:
				goto IL_0139;
				IL_01AA:
				try
				{
					num2 = 4;
					Dictionary<int, int> dictionary;
					for (;;)
					{
						switch (num2)
						{
						case 0:
						{
							IEnumerator<int> enumerator;
							if (!enumerator.MoveNext())
							{
								num2 = 1;
								continue;
							}
							int num3 = enumerator.Current;
							XlsFont xlsFont = (XlsFont)sourceFonts[num3];
							int num4 = xlsFont.Index;
							int num5 = this.ᜀ(xlsFont);
							dictionary.Add(num4, num5);
							num2 = 2;
							continue;
						}
						case 1:
							num2 = 3;
							continue;
						case 3:
							goto IL_00D8;
						}
						IL_0079:
						num2 = 0;
						continue;
						goto IL_0079;
					}
					IL_00D8:
					return dictionary;
				}
				finally
				{
					num2 = 0;
					for (;;)
					{
						IEnumerator<int> enumerator;
						switch (num2)
						{
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								enumerator.Dispose();
								break;
							}
							num2 = 2;
							continue;
						case 2:
							goto IL_0136;
						}
						if (enumerator == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_0136:;
				}
				goto IL_0139;
			}
			}
		}

		// Token: 0x0600040C RID: 1036 RVA: 0x0002516C File Offset: 0x0002416C
		private new int ᜀ(XlsFont A_0)
		{
			int num = 13;
			if (true)
			{
			}
			if (A_0 != null)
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
					A_0 = this.ᜀ(A_0.Record);
					return A_0.Index;
				}
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("╂⩄⥆㵈", num));
		}

		// Token: 0x0600040D RID: 1037 RVA: 0x000251E0 File Offset: 0x000241E0
		protected override void OnClearComplete()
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
			this.ᜁ.Clear();
		}

		// Token: 0x0600040E RID: 1038 RVA: 0x00025228 File Offset: 0x00024228
		public XlsFontsCollection Clone(XlsWorkbook parent)
		{
			int num = 6;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				for (;;)
				{
					int num3;
					int count;
					List<XlsFont> innerList;
					XlsFontsCollection xlsFontsCollection;
					switch (num2)
					{
					case 0:
					{
						if (num3 >= count)
						{
							num2 = 1;
							continue;
						}
						XlsFont xlsFont = innerList[num3];
						xlsFont = xlsFont.Clone(xlsFontsCollection);
						num2 = 6;
						continue;
					}
					case 1:
						return xlsFontsCollection;
					case 2:
						goto IL_00C1;
					case 3:
						for (;;)
						{
							XlsFont xlsFont;
							xlsFontsCollection.ForceAdd(xlsFont);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								goto IL_0128;
							}
						}
						IL_0128:
						if (false)
						{
						}
						num2 = 7;
						continue;
					case 4:
						goto IL_005C;
					case 6:
						if (num3 != 4)
						{
							num2 = 3;
							continue;
						}
						goto IL_005E;
					case 7:
						goto IL_005E;
					case 8:
						goto IL_00C1;
					}
					if (parent == null)
					{
						num2 = 4;
						continue;
					}
					xlsFontsCollection = new XlsFontsCollection(base.ReservedHandle, parent);
					innerList = base.InnerList;
					num3 = 0;
					count = innerList.Count;
					num2 = 2;
					continue;
					IL_005E:
					if (true)
					{
					}
					num3++;
					num2 = 8;
					continue;
					IL_00C1:
					num2 = 0;
				}
				IL_005C:
				throw new ArgumentNullException(RecordTableEnumerator.b("䰻弽㈿❁⩃㉅", num));
			}
			}
		}

		// Token: 0x040000AA RID: 170
		private new XlsWorkbook ᜀ;

		// Token: 0x040000AB RID: 171
		private bool[] \u2460\u0087\u0092\u00A7;

		// Token: 0x040000AC RID: 172
		private bool \u25D9\u008A\u0097\u008F;

		// Token: 0x040000AD RID: 173
		private new Dictionary<XlsFont, XlsFont> ᜁ = new Dictionary<XlsFont, XlsFont>();
	}
}
