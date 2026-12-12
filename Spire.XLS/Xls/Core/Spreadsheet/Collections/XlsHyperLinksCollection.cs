using System;
using System.Collections;
using System.Collections.Generic;
using Spire.Xls.Collections;
using Spire.Xls.Core.Parser.Biff_Records;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x0200001B RID: 27
	public class XlsHyperLinksCollection : CollectionExtended<HyperLink>, IHyperLinks, ICloneParent
	{
		// Token: 0x0600021F RID: 543 RVA: 0x00012B5C File Offset: 0x00011B5C
		internal XlsHyperLinksCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
			this.CreateHyperlinkStyles();
			base.Removed += this.ᜀ;
		}

		// Token: 0x06000220 RID: 544 RVA: 0x00012BA8 File Offset: 0x00011BA8
		internal XlsHyperLinksCollection(spr\u1DF5 A_0, object A_1, bool A_2)
			: this(A_0, A_1)
		{
			this.ᜁ = A_2;
			if (!this.ᜁ)
			{
				this.ᜃ = new List<IHyperLink>();
			}
			this.ᜀ();
			this.CreateHyperlinkStyles();
		}

		// Token: 0x06000221 RID: 545 RVA: 0x00012BE8 File Offset: 0x00011BE8
		private new void ᜀ()
		{
			int num = 19;
			this.ᜀ = base.FindParent(typeof(XlsWorkbook)) as XlsWorkbook;
			if (this.ᜀ == null)
			{
				for (;;)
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
						goto IL_0056;
					}
				}
				IL_0056:
				if (false)
				{
				}
				throw new ArgumentNullException(RecordTableEnumerator.b("㩈㽊㽌♎㽐㑒畔㑖㡘㕚㍜ぞᕠ䍢ݤɦ䥨\u0e6alὮհੲ孴", num));
			}
		}

		// Token: 0x170000E5 RID: 229
		public IHyperLink this[int index]
		{
			get
			{
				int num = 17;
				int num2 = 2;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0086;
					case 1:
						if (index > base.Count - 1)
						{
							num2 = 0;
							continue;
						}
						goto IL_00A4;
					case 3:
						num2 = 1;
						continue;
					}
					if (index < 0)
					{
						break;
					}
					if (true)
					{
					}
					num2 = 3;
				}
				IL_003F:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⹆❈⽊⡌㝎", num), RecordTableEnumerator.b("ᅆ⡈❊㡌⩎煐げ㑔㥖㝘㑚⥜罞\u0360٢䕤୦౨ᡪṬ佮հ\u1b72ᑴ\u1976奸䭺嵼Ṿ\uef80\ue782ꖄ\ue086ﮈ\uee8a\uec8cﮎ\uf490\ue192떔\ue396\uf198漢\uf39c뾞슠첢키즦\udda8薪", num));
				IL_0086:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003F;
				default:
					if (false)
					{
					}
					goto IL_003F;
				}
				IL_00A4:
				return base.List[index];
			}
		}

		// Token: 0x170000E6 RID: 230
		// (get) Token: 0x06000223 RID: 547 RVA: 0x00012D28 File Offset: 0x00011D28
		public new bool IsReadOnly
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
		}

		// Token: 0x06000224 RID: 548 RVA: 0x00012D6C File Offset: 0x00011D6C
		public IHyperLink Add(IXLSRange range)
		{
			int num = 1;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_007A;
				case 2:
					goto IL_005A;
				case 3:
					if (this.ᜁ)
					{
						num2 = 0;
						continue;
					}
					goto IL_0098;
				}
				IL_0033:
				if (range != null)
				{
					num2 = 3;
					continue;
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
					num2 = 2;
					continue;
				}
				goto IL_0033;
			}
			IL_005A:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶堸唺娼娾", num));
			IL_007A:
			if (true)
			{
			}
			throw new spr\u23DE();
			IL_0098:
			HyperLink hyperLink = base.AppImplementation.ᜀ(this, range) as HyperLink;
			this.Add(hyperLink);
			this.ᜀ(hyperLink);
			return hyperLink;
		}

		// Token: 0x06000225 RID: 549 RVA: 0x00012E34 File Offset: 0x00011E34
		public new void RemoveAt(int index)
		{
			int num = 9;
			int num2 = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				case 1:
					goto IL_0033;
				default:
					goto IL_0033;
				}
				IL_006D:
				if (this.ᜁ)
				{
					num2 = 5;
					continue;
				}
				goto IL_00D2;
				IL_0033:
				if (false)
				{
				}
				switch (num2)
				{
				case 0:
					num2 = 3;
					continue;
				case 2:
					goto IL_00CA;
				case 3:
					if (index > base.Count - 1)
					{
						num2 = 2;
						continue;
					}
					num2 = 4;
					continue;
				case 4:
					goto IL_006D;
				case 5:
					goto IL_007D;
				}
				if (index < 0)
				{
					goto IL_007F;
				}
				num2 = 0;
			}
			IL_007D:
			throw new spr\u23DE();
			IL_007F:
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嘾⽀❂⁄㽆", num), RecordTableEnumerator.b("椾\u2040⽂い≆楈⡊ⱌⅎ㽐㱒⅔睖㭘㹚絜㍞Ѡ\u1062ᙤ䝦ᵨ\u036a౬Ů兰䍲啴ᙶ\u1778ὺ嵼\u187e\uf380\ue682\ue484\uf386\uec88力권ﮎ戀\uf292ﮔ랖滛\uf49a\ue89c\uf19e햠趢", num));
			IL_00CA:
			goto IL_007F;
			IL_00D2:
			base.RemoveAt(index);
		}

		// Token: 0x06000226 RID: 550 RVA: 0x00012F1C File Offset: 0x00011F1C
		protected internal int Add(IHyperLink link)
		{
			int num = 13;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00B3;
				case 2:
					goto IL_0040;
				case 3:
					if (this.ᜁ)
					{
						num2 = 6;
						continue;
					}
					goto IL_00D8;
				case 4:
					goto IL_006A;
				case 5:
					if (this.ᜃ.Contains(link))
					{
						num2 = 4;
						continue;
					}
					this.ᜃ.Add(link);
					num2 = 0;
					continue;
				case 6:
					num2 = 5;
					continue;
				}
				if (link == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0040:
			throw new ArgumentNullException(RecordTableEnumerator.b("⽂ⱄ⥆≈", num));
			IL_006A:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00B3:
				break;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				return -1;
			}
			IL_00D8:
			base.Add(link as HyperLink);
			return base.Count - 1;
		}

		// Token: 0x06000227 RID: 551 RVA: 0x00013020 File Offset: 0x00012020
		protected internal int Parse(IList data, int iPos)
		{
			int num = 9;
			int num2 = 5;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (iPos >= 0)
					{
						num2 = 9;
						continue;
					}
					goto IL_0070;
				case 1:
					goto IL_004C;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return iPos;
					default:
						if (false)
						{
						}
						goto IL_00B1;
					}
					break;
				case 3:
					if (true)
					{
					}
					goto IL_00B1;
				case 4:
				{
					if (iPos > data.Count - 1)
					{
						num2 = 8;
						continue;
					}
					BiffRecordRaw biffRecordRaw = (BiffRecordRaw)data[iPos];
					num2 = 3;
					continue;
				}
				case 6:
				{
					BiffRecordRaw biffRecordRaw;
					if (biffRecordRaw.TypeCode != TBIFFRecord.HLink)
					{
						num2 = 7;
						continue;
					}
					HyperLink hyperLink = new HyperLink((spr\u2158)base.ReservedHandle, this, data, ref iPos);
					this.Add(hyperLink);
					this.ᜀ(hyperLink);
					biffRecordRaw = (BiffRecordRaw)data[iPos];
					num2 = 2;
					continue;
				}
				case 7:
					return iPos;
				case 8:
					goto IL_0178;
				case 9:
					num2 = 4;
					continue;
				}
				if (data == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 0;
				continue;
				IL_00B1:
				num2 = 6;
			}
			IL_004C:
			throw new ArgumentNullException(RecordTableEnumerator.b("嬾\u2040㝂⑄", num));
			IL_0070:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("伾⹀あ", num), RecordTableEnumerator.b("椾\u2040⽂い≆楈⡊ⱌⅎ㽐㱒⅔睖㭘㹚絜㍞Ѡ\u1062ᙤ䝦ᵨ\u036a౬Ů兰䍲啴ᙶ\u1778ὺ嵼\u187e\uf380\ue682\ue484\uf386\uec88力권ﮎ戀\uf292ﮔ랖ﶘ漢\ue99cﺞ膠삢쪤튦잨\udfaa", num));
			IL_0178:
			goto IL_0070;
		}

		// Token: 0x06000228 RID: 552 RVA: 0x000131AC File Offset: 0x000121AC
		internal new void ᜀ(RecordArrayList A_0)
		{
			int num = 1;
			int num2 = 4;
			for (;;)
			{
				int num3;
				int count;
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
						goto IL_00B8;
					}
					break;
				case 1:
					goto IL_00B8;
				case 2:
				{
					if (num3 >= count)
					{
						num2 = 3;
						continue;
					}
					XlsHyperLink xlsHyperLink = base.List[num3];
					xlsHyperLink.ᜀ(A_0);
					num3++;
					num2 = 0;
					continue;
				}
				case 3:
					return;
				case 5:
					goto IL_003C;
				}
				if (A_0 == null)
				{
					num2 = 5;
					continue;
				}
				if (true)
				{
				}
				num3 = 0;
				count = base.Count;
				num2 = 1;
				continue;
				IL_00B8:
				num2 = 2;
			}
			IL_003C:
			throw new ArgumentNullException(RecordTableEnumerator.b("䔶尸堺刼䴾╀あ", num));
		}

		/// <summary>
		/// Creates hyperlink styles.
		/// </summary>
		// Token: 0x06000229 RID: 553 RVA: 0x00013290 File Offset: 0x00012290
		public void CreateHyperlinkStyles()
		{
			int num = 4;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					return;
				case 2:
				{
					XlsStyle xlsStyle = this.ᜀ.InnerStyles.CreateBuiltInStyle(RecordTableEnumerator.b("爹䔻丽┿ぁ⡃⽅♇ⅉ", num));
					IFont font = xlsStyle.Font;
					font.Underline = FontUnderlineType.Single;
					font.KnownColor = ExcelColors.BlueCustom;
					num2 = 1;
					continue;
				}
				}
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
					if (this.ᜀ.InnerStyles.ᜁ(RecordTableEnumerator.b("爹䔻丽┿ぁ⡃⽅♇ⅉ", num)))
					{
						return;
					}
					break;
				}
				num2 = 2;
			}
		}

		// Token: 0x0600022A RID: 554 RVA: 0x0001335C File Offset: 0x0001235C
		public XlsHyperLinksCollection GetRangeHyperlinks(IXLSRange range)
		{
			int num = 4;
			switch (0)
			{
			default:
			{
				int num2 = 6;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						goto IL_0189;
					case 1:
						num2 = 12;
						continue;
					case 2:
					{
						XlsHyperLinksCollection xlsHyperLinksCollection;
						return xlsHyperLinksCollection;
					}
					case 3:
						goto IL_007C;
					case 4:
						goto IL_0189;
					case 5:
						goto IL_0142;
					case 7:
					{
						if (this.ᜁ)
						{
							num2 = 16;
							continue;
						}
						XlsHyperLinksCollection xlsHyperLinksCollection = new HyperLinksCollection((spr\u2158)base.ReservedHandle, range, true);
						int row = range.Row;
						int column = range.Column;
						int lastRow = range.LastRow;
						int lastColumn = range.LastColumn;
						int num3 = row;
						num2 = 5;
						continue;
					}
					case 8:
					{
						bool flag;
						if (flag)
						{
							num2 = 1;
							continue;
						}
						goto IL_0081;
					}
					case 9:
					{
						int lastRow;
						int num3;
						if (num3 > lastRow)
						{
							num2 = 2;
							continue;
						}
						int column;
						num4 = column;
						num2 = 4;
						continue;
					}
					case 10:
					{
						XlsHyperLinksCollection xlsHyperLinksCollection;
						List<HyperLink> list;
						xlsHyperLinksCollection.AddRange(list);
						num2 = 14;
						continue;
					}
					case 11:
					{
						int lastColumn;
						if (num4 > lastColumn)
						{
							num2 = 13;
							continue;
						}
						int num3;
						long num5 = sprṔ.ᜀ(num4, num3);
						List<HyperLink> list;
						bool flag = this.ᜂ.TryGetValue(num5, out list);
						num2 = 8;
						continue;
					}
					case 12:
					{
						List<HyperLink> list;
						if (list.Count > 0)
						{
							num2 = 10;
							continue;
						}
						goto IL_0081;
					}
					case 13:
					{
						if (true)
						{
						}
						int num3;
						num3++;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0104;
						default:
							if (false)
							{
							}
							num2 = 15;
							continue;
						}
						break;
					}
					case 14:
						goto IL_0081;
					case 15:
						goto IL_0142;
					case 16:
						goto IL_0127;
					}
					if (range == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_0104;
					IL_0081:
					num4++;
					num2 = 0;
					continue;
					IL_0104:
					num2 = 7;
					continue;
					IL_0142:
					num2 = 9;
					continue;
					IL_0189:
					num2 = 11;
				}
				IL_007C:
				throw new ArgumentNullException(RecordTableEnumerator.b("䠹崻倽✿❁", num));
				IL_0127:
				throw new NotSupportedException(RecordTableEnumerator.b("根夻弽\u243f潁⭃⡅⑇㍉汋\u064d⥏≑ㅓ\u2455㑗㍙㉛㕝\u135f䉡ݣ॥ѧ٩५൭ѯ\u1b71\u1b73ᡵ୷婹ύώ\uee7f\uec81\ueb83\uf285ꢇ黎曆ﺍ\ue08f\ufd91\ue693\ue295뢗\uee99\uf49bﮝ肟춡풣쎥\udaa7쮩\ud8ab잭\udfaf\udcb1骳", num));
			}
			}
		}

		// Token: 0x0600022B RID: 555 RVA: 0x000135A4 File Offset: 0x000125A4
		internal new void ᜀ(HyperLink A_0)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				int num2 = 7;
				for (;;)
				{
					int num3;
					int num4;
					int num6;
					int num5;
					List<HyperLink> list;
					int num8;
					switch (num2)
					{
					case 0:
						goto IL_0076;
					case 1:
						goto IL_0071;
					case 2:
						return;
					case 3:
						goto IL_0076;
					case 4:
						goto IL_00E9;
					case 5:
						num3++;
						num2 = 6;
						continue;
					case 6:
						goto IL_0132;
					case 7:
						if (true)
						{
						}
						break;
					case 8:
						if (num3 <= num4)
						{
							num5 = num6;
							num2 = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00E9;
						default:
							if (false)
							{
							}
							num2 = 2;
							continue;
						}
						break;
					case 9:
					{
						list = new List<HyperLink>();
						long num7;
						this.ᜂ[num7] = list;
						num2 = 12;
						continue;
					}
					case 10:
					{
						if (num5 > num8)
						{
							num2 = 5;
							continue;
						}
						long num7 = sprṔ.ᜀ(num5, num3);
						num2 = 11;
						continue;
					}
					case 11:
					{
						long num7;
						if (!this.ᜂ.TryGetValue(num7, out list))
						{
							num2 = 9;
							continue;
						}
						goto IL_0113;
					}
					case 12:
						goto IL_0113;
					}
					if (A_0 == null)
					{
						num2 = 1;
						continue;
					}
					int num9 = A_0.FirstRow + 1;
					num6 = A_0.FirstColumn + 1;
					num4 = A_0.LastRow + 1;
					num8 = A_0.LastColumn + 1;
					num3 = num9;
					num2 = 4;
					continue;
					IL_0076:
					num2 = 10;
					continue;
					IL_0113:
					list.Add(A_0);
					num5++;
					num2 = 0;
					continue;
					IL_0132:
					num2 = 8;
					continue;
					IL_00E9:
					goto IL_0132;
				}
				IL_0071:
				throw new ArgumentNullException(RecordTableEnumerator.b("⥄⹆❈⁊", num));
			}
			}
		}

		// Token: 0x0600022C RID: 556 RVA: 0x00013778 File Offset: 0x00012778
		protected internal void AddRange(IList<HyperLink> collection)
		{
			int num = 1;
			int num2 = 0;
			for (;;)
			{
				IEnumerator<HyperLink> enumerator;
				switch (num2)
				{
				case 1:
					goto IL_003B;
				case 2:
					try
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								num2 = 3;
								continue;
							case 2:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 0;
									continue;
								}
								XlsHyperLink xlsHyperLink = enumerator.Current;
								this.Add(xlsHyperLink);
								num2 = 4;
								continue;
							}
							case 3:
								goto IL_00A1;
							}
							IL_007F:
							num2 = 2;
							continue;
							goto IL_007F;
						}
						IL_00A1:
						return;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_00F9;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00FB;
								default:
									if (false)
									{
									}
									enumerator.Dispose();
									num2 = 0;
									continue;
								}
								break;
							}
							if (enumerator == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_00F9:
						IL_00FB:;
					}
					goto IL_00FC;
				}
				if (true)
				{
				}
				if (collection == null)
				{
					num2 = 1;
					continue;
				}
				IL_00FC:
				enumerator = collection.GetEnumerator();
				num2 = 2;
			}
			IL_003B:
			throw new ArgumentNullException(RecordTableEnumerator.b("吶嘸场儼娾≀㝂ⱄ⡆❈", num));
		}

		// Token: 0x0600022D RID: 557 RVA: 0x000138C8 File Offset: 0x000128C8
		protected internal IHyperLink GetHyperlinkByCellIndex(long lCellIndex)
		{
			List<HyperLink> list;
			for (;;)
			{
				bool flag = this.ᜂ.TryGetValue(lCellIndex, out list);
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0095;
				default:
				{
					if (false)
					{
					}
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (list.Count > 0)
							{
								num = 1;
								continue;
							}
							goto IL_0097;
						case 1:
							goto IL_0095;
						case 2:
							if (flag)
							{
								num = 3;
								continue;
							}
							goto IL_0097;
						case 3:
							num = 0;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
			IL_0095:
			return list[list.Count - 1];
			IL_0097:
			return null;
		}

		/// <summary>
		/// Creates a new object that is a copy of the current instance.
		/// </summary>
		/// <param name="parent">Parent object for a copy of this instance.</param>
		/// <returns>A new object that is a copy of this instance.</returns>
		// Token: 0x0600022E RID: 558 RVA: 0x00013970 File Offset: 0x00012970
		public override object Clone(object parent)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 0;
				for (;;)
				{
					Dictionary<long, List<HyperLink>>.Enumerator enumerator;
					XlsHyperLinksCollection xlsHyperLinksCollection;
					switch (num2)
					{
					case 1:
						try
						{
							num2 = 2;
							for (;;)
							{
								switch (num2)
								{
								case 0:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 3;
										continue;
									}
									KeyValuePair<long, List<HyperLink>> keyValuePair = enumerator.Current;
									List<HyperLink> list = keyValuePair.Value;
									list = spr\u1CD3.ᜀ<HyperLink>(list, xlsHyperLinksCollection);
									xlsHyperLinksCollection.ᜂ.Add(keyValuePair.Key, list);
									num2 = 1;
									continue;
								}
								case 1:
									goto IL_00D5;
								case 3:
									goto IL_00F5;
								case 4:
									goto IL_0101;
								}
								goto IL_0081;
								IL_00D5:
								num2 = 0;
								continue;
								IL_0081:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									IL_00F5:
									num2 = 4;
									break;
								default:
									if (false)
									{
									}
									goto IL_00D5;
								}
							}
							IL_0101:
							return xlsHyperLinksCollection;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0111;
					case 2:
						goto IL_0056;
					}
					if (true)
					{
					}
					if (parent == null)
					{
						num2 = 2;
						continue;
					}
					IL_0111:
					xlsHyperLinksCollection = (XlsHyperLinksCollection)base.Clone(parent);
					xlsHyperLinksCollection.ᜁ = this.ᜁ;
					enumerator = this.ᜂ.GetEnumerator();
					num2 = 1;
				}
				IL_0056:
				throw new ArgumentNullException(RecordTableEnumerator.b("〿⍁㙃⍅♇㹉", num));
			}
			}
		}

		// Token: 0x0600022F RID: 559 RVA: 0x00013AEC File Offset: 0x00012AEC
		internal new void ᜁ()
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
			this.ᜂ.Clear();
			this.ᜃ.Clear();
		}

		// Token: 0x06000230 RID: 560 RVA: 0x00013B40 File Offset: 0x00012B40
		private new void ᜀ(object A_0, CollectionChangeEventArgs<HyperLink> A_1)
		{
			int num = 0;
			switch (0)
			{
			default:
				for (;;)
				{
					HyperLink value = A_1.Value;
					int num2 = 2;
					for (;;)
					{
						if (true)
						{
						}
						int num4;
						switch (num2)
						{
						case 0:
						{
							int num3;
							int lastRow;
							if (num3 > lastRow)
							{
								num2 = 11;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_01B4;
							default:
							{
								if (false)
								{
								}
								int column;
								num4 = column;
								num2 = 3;
								continue;
							}
							}
							break;
						}
						case 1:
						{
							long num5;
							List<HyperLink> list;
							if (this.ᜂ.TryGetValue(num5, out list))
							{
								num2 = 7;
								continue;
							}
							goto IL_0119;
						}
						case 2:
						{
							if (value == null)
							{
								num2 = 10;
								continue;
							}
							IXLSRange range = value.Range;
							int row = range.Row;
							int column = range.Column;
							int lastRow = range.LastRow;
							int lastColumn = range.LastColumn;
							int num3 = row;
							num2 = 4;
							continue;
						}
						case 3:
							goto IL_01B4;
						case 4:
							goto IL_0130;
						case 5:
							goto IL_0087;
						case 6:
						{
							int lastColumn;
							if (num4 > lastColumn)
							{
								num2 = 12;
								continue;
							}
							int num3;
							long num5 = sprṔ.ᜀ(num4, num3);
							num2 = 1;
							continue;
						}
						case 7:
						{
							List<HyperLink> list;
							list.Remove(value);
							num2 = 8;
							continue;
						}
						case 8:
							goto IL_0119;
						case 9:
							goto IL_0130;
						case 10:
							goto IL_0082;
						case 11:
							return;
						case 12:
						{
							int num3;
							num3++;
							num2 = 9;
							continue;
						}
						}
						break;
						IL_0087:
						num2 = 6;
						continue;
						IL_01B4:
						goto IL_0087;
						IL_0119:
						num4++;
						num2 = 5;
						continue;
						IL_0130:
						num2 = 0;
					}
				}
				IL_0082:
				throw new ArgumentNullException(RecordTableEnumerator.b("娵儷吹圻", num));
			}
		}

		// Token: 0x0400005D RID: 93
		private new XlsWorkbook ᜀ;

		// Token: 0x0400005E RID: 94
		private new bool ᜁ;

		// Token: 0x0400005F RID: 95
		private long \u25D9\u00A2\u00A7\u0091;

		// Token: 0x04000060 RID: 96
		private new Dictionary<long, List<HyperLink>> ᜂ = new Dictionary<long, List<HyperLink>>();

		// Token: 0x04000061 RID: 97
		private string[] \u2460\u00A5\u0094\u00AB;

		// Token: 0x04000062 RID: 98
		private List<IHyperLink> ᜃ = new List<IHyperLink>();
	}
}
