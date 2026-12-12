using System;
using System.Collections.Generic;
using Spire.Xls.Core.Parser.Biff_Records;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x02000021 RID: 33
	public class XlsAutoFiltersCollection : CollectionExtended<object>, IAutoFilters
	{
		// Token: 0x06000265 RID: 613 RVA: 0x00015070 File Offset: 0x00014070
		internal XlsAutoFiltersCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜁ();
			base.Cleared += this.ᜀ;
		}

		// Token: 0x06000266 RID: 614 RVA: 0x000150A0 File Offset: 0x000140A0
		private new void ᜁ()
		{
			int num = 14;
			this.ᜃ = base.FindParent(typeof(XlsWorksheet)) as XlsWorksheet;
			if (this.ᜃ != null)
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
					return;
				}
			}
			if (true)
			{
			}
			throw new ArgumentException(RecordTableEnumerator.b("ᑃ❅㩇⽉≋㩍灏㵑㙓㱕㵗㥙⡛繝\u035f\u0361\u0a63ࡥݧṩ䱫౭ᕯ剱ታ\u1975൷ᑹ\u187b偽깿", num), RecordTableEnumerator.b("㑃❅㩇⽉≋㩍", num));
		}

		// Token: 0x170000FA RID: 250
		// (get) Token: 0x06000267 RID: 615 RVA: 0x0001512C File Offset: 0x0001412C
		// (set) Token: 0x06000268 RID: 616 RVA: 0x00015170 File Offset: 0x00014170
		public IXLSRange Range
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
				int num = 19;
				switch (0)
				{
				default:
				{
					int num2 = 20;
					for (;;)
					{
						int num3;
						int count;
						int row;
						int num4;
						int num5;
						switch (num2)
						{
						case 0:
							if (num3 >= count)
							{
								num2 = 6;
								continue;
							}
							((XlsAutoFilter)this[num3]).Clear();
							num3++;
							num2 = 2;
							continue;
						case 1:
							goto IL_0374;
						case 2:
							goto IL_022D;
						case 3:
						{
							INameRanges names;
							names.Remove(this.DefaultNamedRangeName);
							num2 = 9;
							continue;
						}
						case 4:
						{
							INameRanges names;
							INamedRange namedRange = names[this.DefaultNamedRangeName];
							namedRange.RefersToRange = this.ᜂ;
							num2 = 1;
							continue;
						}
						case 5:
							goto IL_0302;
						case 6:
						{
							base.Clear();
							this.ᜂ = value;
							INameRanges names = this.Worksheet.Names;
							num2 = 8;
							continue;
						}
						case 7:
							goto IL_029E;
						case 8:
							if (value == null)
							{
								num2 = 3;
								continue;
							}
							num2 = 10;
							continue;
						case 9:
							goto IL_0374;
						case 10:
						{
							INameRanges names;
							if (names.Contains(this.DefaultNamedRangeName))
							{
								num2 = 4;
								continue;
							}
							INamedRange namedRange2 = names.Add(this.DefaultNamedRangeName, this.ᜂ);
							namedRange2.Visible = false;
							((XlsName)namedRange2).IsBuiltIn = true;
							num2 = 12;
							continue;
						}
						case 11:
						{
							row = this.ᜂ.Row;
							num4 = value.Column;
							int lastColumn = value.LastColumn;
							num2 = 18;
							continue;
						}
						case 12:
							goto IL_0374;
						case 13:
							goto IL_027D;
						case 14:
							num2 = 22;
							continue;
						case 15:
						{
							int lastColumn;
							if (num4 > lastColumn)
							{
								num2 = 7;
								continue;
							}
							IXLSRange mergeArea = this.ᜃ[row, num4].MergeArea;
							num2 = 19;
							continue;
						}
						case 16:
							num2 = 24;
							continue;
						case 17:
							if (value != null)
							{
								num2 = 11;
								continue;
							}
							return;
						case 18:
							goto IL_027D;
						case 19:
						{
							IXLSRange mergeArea;
							if (mergeArea == null)
							{
								num2 = 14;
								continue;
							}
							num2 = 21;
							continue;
						}
						case 21:
						{
							IXLSRange mergeArea;
							num5 = mergeArea.LastColumn;
							goto IL_018F;
						}
						case 22:
							num5 = num4;
							goto IL_018F;
						case 23:
							if (true)
							{
							}
							goto IL_022D;
						case 24:
							if (value.Worksheet != this.Worksheet)
							{
								num2 = 5;
								continue;
							}
							goto IL_0307;
						}
						if (value != null)
						{
							num2 = 16;
							continue;
						}
						goto IL_0307;
						IL_018F:
						int num6 = num5;
						base.InnerList.Add(new AutoFilter(this, num4, num6, row));
						XlsAutoFilter xlsAutoFilter = (XlsAutoFilter)base.InnerList[base.InnerList.Count - 1];
						xlsAutoFilter.Index = base.InnerList.Count - 1;
						xlsAutoFilter.ᜅ = num4;
						num4 = num6;
						num4++;
						num2 = 13;
						continue;
						IL_022D:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0374:
							base.InnerList.Clear();
							num2 = 17;
							continue;
						default:
							if (false)
							{
							}
							num2 = 0;
							continue;
						}
						IL_027D:
						num2 = 15;
						continue;
						IL_0307:
						num3 = 0;
						count = base.Count;
						num2 = 23;
					}
					IL_029E:
					return;
					IL_0302:
					throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("\u0f48≊⅌㭎㑐⅒畔╖㡘㕚㩜㩞በ䍢ࡤቦ\u1a68Ὢ䵬൮ᑰ卲ٴᙶᑸṺ嵼ࡾ\uee80\uf182\uee84\uf486\ue188\uee8a\ue88cﮎ", num));
				}
				}
			}
		}

		// Token: 0x170000FB RID: 251
		public IAutoFilter this[int columnIndex]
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
				return (IAutoFilter)base.InnerList[columnIndex];
			}
		}

		/// <summary>
		/// Gets addres of filtered range in R1C1 style. Read only.
		/// </summary>
		// Token: 0x170000FC RID: 252
		// (get) Token: 0x0600026A RID: 618 RVA: 0x0001556C File Offset: 0x0001456C
		public string AddressR1C1
		{
			get
			{
				int num = 12;
				INameRanges names = this.Worksheet.Names;
				if (!names.Contains(RecordTableEnumerator.b("ᵁɃ⽅⑇㹉⥋㱍ᑏ㍑⁓㝕㩗㭙⽛㭝", num)))
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_002D;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					throw new ApplicationException(RecordTableEnumerator.b("сⵃ⩅㱇⽉㹋⭍㑏牑♓㝕㙗㵙㥛繝\u035f\u0361\u0a63ࡥݧṩ䱫౭ᕯ剱ታ\u1975൷ᑹ\u187b偽", num));
				}
				IL_002D:
				INamedRange namedRange = names[RecordTableEnumerator.b("ᵁɃ⽅⑇㹉⥋㱍ᑏ㍑⁓㝕㩗㭙⽛㭝", num)];
				return namedRange.ValueR1C1;
			}
		}

		// Token: 0x170000FD RID: 253
		// (get) Token: 0x0600026B RID: 619 RVA: 0x00015604 File Offset: 0x00014604
		public Worksheet Worksheet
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
				return (Worksheet)this.ᜃ;
			}
		}

		// Token: 0x170000FE RID: 254
		// (get) Token: 0x0600026C RID: 620 RVA: 0x0001564C File Offset: 0x0001464C
		public bool HasFiltered
		{
			get
			{
				int num = 1;
				for (;;)
				{
					int num2;
					switch (num)
					{
					case 0:
						return false;
					case 2:
						return true;
					case 3:
						if (this[num2].IsFiltered)
						{
							num = 2;
							continue;
						}
						num2++;
						if (true)
						{
						}
						num = 7;
						continue;
					case 4:
						goto IL_007A;
					case 5:
						if (num2 < base.Count)
						{
							num = 3;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0038;
						default:
							if (false)
							{
							}
							num = 6;
							continue;
						}
						break;
					case 6:
						return false;
					case 7:
						goto IL_007A;
					}
					goto IL_0030;
					IL_0038:
					num = 0;
					continue;
					IL_0030:
					if (base.Count == 0)
					{
						goto IL_0038;
					}
					num2 = 0;
					num = 4;
					continue;
					IL_007A:
					num = 5;
				}
				return false;
			}
		}

		/// <summary>
		/// Gets default autofilter named range name.
		/// </summary>
		// Token: 0x170000FF RID: 255
		// (get) Token: 0x0600026D RID: 621 RVA: 0x0001572C File Offset: 0x0001472C
		public string DefaultNamedRangeName
		{
			get
			{
				int num = 4;
				for (;;)
				{
					ExcelVersion version = this.Worksheet.Version;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							goto IL_007B;
						case 2:
							switch (version)
							{
							case ExcelVersion.Version97to2003:
								goto IL_005C;
							case ExcelVersion.Version2007:
							case ExcelVersion.Version2010:
								goto IL_004D;
							default:
								num2 = 0;
								continue;
							}
							break;
						}
						break;
					}
				}
				IL_004D:
				return RecordTableEnumerator.b("改䐻刽⸿⽁橃᥅\u0e47⍉⁋㩍㕏⁑ၓ㝕ⱗ㭙㹛㽝\u135fݡ", num);
				IL_005C:
				if (true)
				{
				}
				return RecordTableEnumerator.b("改稻圽ⰿ㙁⅃㑅\u0c47⭉㡋⽍㉏㍑❓㍕", num);
				IL_007B:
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
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("漹刻嬽㠿㉁⅃╅㱇⽉⡋湍㕏⩑㝓㍕㑗穙⩛㭝\u125fᅡ\u0d63॥٧", num));
			}
		}

		// Token: 0x0600026E RID: 622 RVA: 0x000157F0 File Offset: 0x000147F0
		internal new void ᜀ(List<BiffRecordRaw> A_0)
		{
			int num = 0;
			sprᱠ sprᱠ;
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
			{
				IL_0168:
				BiffRecordRaw biffRecordRaw;
				sprᱠ = (sprᱠ)biffRecordRaw;
				num2 = 3;
				break;
			}
			default:
				if (false)
				{
				}
				switch (0)
				{
				default:
					num2 = 14;
					break;
				}
				break;
			}
			for (;;)
			{
				int num3;
				int num4;
				int num5;
				int num6;
				int count;
				switch (num2)
				{
				case 0:
				{
					if (!this.ᜃ.Names.Contains(RecordTableEnumerator.b("椵縷匹倻䨽┿ぁC❅㱇⭉⹋⽍⍏㝑", num)))
					{
						num2 = 12;
						continue;
					}
					INamedRange namedRange = this.ᜃ.Names[RecordTableEnumerator.b("椵縷匹倻䨽┿ぁC❅㱇⭉⹋⽍⍏㝑", num)];
					this.ᜂ = namedRange.RefersToRange;
					num2 = 6;
					continue;
				}
				case 1:
					return;
				case 2:
				{
					TBIFFRecord typeCode;
					switch (typeCode)
					{
					case TBIFFRecord.FilterMode:
						goto IL_019F;
					case TBIFFRecord.FnGroupCount:
						goto IL_022F;
					case TBIFFRecord.AutoFilterInfo:
						num3 = 0;
						num2 = 16;
						continue;
					case TBIFFRecord.AutoFilter:
						goto IL_0168;
					default:
						num2 = 20;
						continue;
					}
					break;
				}
				case 3:
					if (base.InnerList.Count <= num3)
					{
						num2 = 17;
						continue;
					}
					goto IL_0303;
				case 4:
					return;
				case 5:
					goto IL_0303;
				case 6:
					if (this.ᜂ == null)
					{
						num2 = 18;
						continue;
					}
					num4 = 0;
					num5 = 0;
					num2 = 15;
					continue;
				case 7:
					goto IL_0243;
				case 8:
					goto IL_01B6;
				case 9:
					goto IL_00E7;
				case 10:
					goto IL_0339;
				case 11:
					goto IL_0243;
				case 12:
					return;
				case 13:
					num2 = 19;
					continue;
				case 15:
					if (this.ᜂ != null)
					{
						num2 = 25;
						continue;
					}
					goto IL_00E7;
				case 16:
					if (true)
					{
					}
					goto IL_019F;
				case 17:
				{
					XlsAutoFilter xlsAutoFilter = new AutoFilter(this);
					base.InnerList.Add(xlsAutoFilter);
					num2 = 5;
					continue;
				}
				case 18:
					return;
				case 19:
					if (A_0.Count == 0)
					{
						num2 = 4;
						continue;
					}
					num3 = 0;
					num2 = 0;
					continue;
				case 20:
					num2 = 10;
					continue;
				case 21:
				{
					if (num6 >= count)
					{
						num2 = 1;
						continue;
					}
					BiffRecordRaw biffRecordRaw = A_0[num6];
					TBIFFRecord typeCode = biffRecordRaw.TypeCode;
					num2 = 2;
					continue;
				}
				case 22:
				{
					int num7;
					int num8;
					if (num7 >= num8)
					{
						num2 = 9;
						continue;
					}
					XlsAutoFilter xlsAutoFilter2 = new AutoFilter(this);
					base.InnerList.Add(xlsAutoFilter2);
					num7++;
					num2 = 24;
					continue;
				}
				case 23:
					goto IL_019F;
				case 24:
					goto IL_01B6;
				case 25:
				{
					num4 = this.ᜂ.Row;
					num5 = this.ᜂ.Column;
					int num7 = 0;
					int num8 = this.ᜂ.LastColumn - this.ᜂ.Column + 1;
					num2 = 8;
					continue;
				}
				}
				if (A_0 != null)
				{
					num2 = 13;
					continue;
				}
				return;
				IL_00E7:
				num6 = 0;
				count = A_0.Count;
				num2 = 7;
				continue;
				IL_019F:
				num6++;
				num2 = 11;
				continue;
				IL_01B6:
				num2 = 22;
				continue;
				IL_0243:
				num2 = 21;
				continue;
				IL_0303:
				((XlsAutoFilter)this[num3]).ᜀ(sprᱠ, num5, num4);
				num3++;
				num2 = 23;
			}
			return;
			IL_022F:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("挵嘷儹刻儽㜿ⱁ摃㑅ⵇ⥉⍋㱍㑏", num));
			IL_0339:
			goto IL_022F;
		}

		// Token: 0x0600026F RID: 623 RVA: 0x00015BB4 File Offset: 0x00014BB4
		public void SerializeDataToList(RecordArrayList records)
		{
			int num = 12;
			switch (0)
			{
			default:
				for (;;)
				{
					int count = base.Count;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00CA;
						case 1:
						{
							bool hasFiltered;
							if (hasFiltered)
							{
								num2 = 12;
								continue;
							}
							return;
						}
						case 2:
						{
							if (records == null)
							{
								num2 = 0;
								continue;
							}
							bool hasFiltered = this.HasFiltered;
							num2 = 7;
							continue;
						}
						case 3:
							return;
						case 4:
							goto IL_00FB;
						case 5:
							if (count == 0)
							{
								num2 = 8;
								continue;
							}
							num2 = 2;
							continue;
						case 6:
							goto IL_0081;
						case 7:
						{
							if (true)
							{
							}
							bool hasFiltered;
							if (hasFiltered)
							{
								num2 = 9;
								continue;
							}
							goto IL_00FB;
						}
						case 8:
							return;
						case 9:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0081;
							default:
							{
								if (false)
								{
								}
								sprᾠ sprᾠ = (sprᾠ)spr\u175E.ᜀ(TBIFFRecord.FilterMode);
								records.ᜀ(sprᾠ);
								num2 = 4;
								continue;
							}
							}
							break;
						case 10:
						{
							int num3;
							if (num3 >= count)
							{
								num2 = 3;
								continue;
							}
							XlsAutoFilter xlsAutoFilter = (XlsAutoFilter)this[num3];
							xlsAutoFilter.SerializeDataToList(records);
							num3++;
							num2 = 11;
							continue;
						}
						case 11:
							goto IL_0148;
						case 12:
						{
							int num3 = 0;
							num2 = 6;
							continue;
						}
						}
						break;
						IL_00FB:
						spr\u23C9 spr_u23C = (spr\u23C9)spr\u175E.ᜀ(TBIFFRecord.AutoFilterInfo);
						spr_u23C.ᜀ((ushort)count);
						records.ᜀ(spr_u23C);
						num2 = 1;
						continue;
						IL_0148:
						num2 = 10;
						continue;
						IL_0081:
						goto IL_0148;
					}
				}
				return;
				IL_00CA:
				throw new ArgumentNullException(RecordTableEnumerator.b("ぁ⅃╅❇㡉⡋㵍", num));
			}
		}

		// Token: 0x06000270 RID: 624 RVA: 0x00015D90 File Offset: 0x00014D90
		private new void ᜀ()
		{
			int num = 5;
			for (;;)
			{
				INameRanges names = this.Worksheet.Names;
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch (num2)
					{
					case 0:
						if (names.Contains(RecordTableEnumerator.b("携笼嘾ⵀ㝂⁄㕆\u0d48⩊㥌⹎㍐㉒♔㉖", num)))
						{
							num2 = 2;
							continue;
						}
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0057;
						default:
							goto IL_0095;
						}
						break;
					case 2:
						goto IL_0057;
					}
					break;
					IL_0057:
					names.Remove(RecordTableEnumerator.b("携笼嘾ⵀ㝂⁄㕆\u0d48⩊㥌⹎㍐㉒♔㉖", num));
					num2 = 1;
				}
			}
			IL_0095:
			if (false)
			{
			}
		}

		// Token: 0x06000271 RID: 625 RVA: 0x00015E3C File Offset: 0x00014E3C
		public XlsAutoFiltersCollection Clone(XlsWorksheet parent)
		{
			int num = 14;
			int num2 = 2;
			XlsAutoFiltersCollection xlsAutoFiltersCollection;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (this.ᜂ != null)
					{
						num2 = 4;
						continue;
					}
					goto IL_009E;
				case 1:
					goto IL_009E;
				case 3:
					goto IL_0038;
				case 4:
					xlsAutoFiltersCollection.ᜂ = parent[this.ᜂ.RangeAddressLocal];
					num2 = 1;
					continue;
				}
				if (parent == null)
				{
					num2 = 3;
					continue;
				}
				IL_0063:
				xlsAutoFiltersCollection = (XlsAutoFiltersCollection)base.Clone(parent);
				num2 = 0;
				continue;
				IL_009E:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0063;
				default:
					goto IL_00B4;
				}
			}
			IL_0038:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("㑃❅㩇⽉≋㩍", num));
			IL_00B4:
			if (false)
			{
			}
			return xlsAutoFiltersCollection;
		}

		// Token: 0x06000272 RID: 626 RVA: 0x00015F10 File Offset: 0x00014F10
		internal new void ᜀ(int A_0, int A_1, ExcelVersion A_2)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 5;
				int num3;
				int num4;
				for (;;)
				{
					int num5;
					int count;
					switch (num2)
					{
					case 0:
						goto IL_01A7;
					case 1:
						goto IL_015D;
					case 2:
						goto IL_01A2;
					case 3:
						if (num3 > A_1)
						{
							num2 = 16;
							continue;
						}
						goto IL_0122;
					case 4:
						if (A_2 == ExcelVersion.Version2010)
						{
							num2 = 17;
							continue;
						}
						num3 = this.Range.LastColumn;
						num4 = this.Range.LastRow;
						num2 = 6;
						continue;
					case 6:
						if (this.Range.Column <= A_1)
						{
							num2 = 8;
							continue;
						}
						goto IL_01A7;
					case 7:
						num2 = 4;
						continue;
					case 8:
						num2 = 15;
						continue;
					case 9:
						goto IL_0122;
					case 10:
						goto IL_00A4;
					case 11:
						if (num5 >= count)
						{
							if (true)
							{
							}
							num2 = 12;
							continue;
						}
						((XlsAutoFilter)this[num5]).Clear();
						num5++;
						num2 = 13;
						continue;
					case 12:
						goto IL_00CD;
					case 13:
						goto IL_00A4;
					case 14:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_015D;
						default:
							if (false)
							{
							}
							if (num4 > A_0)
							{
								num2 = 1;
								continue;
							}
							goto IL_0251;
						}
						break;
					case 15:
						if (this.Range.Row > A_0)
						{
							num2 = 0;
							continue;
						}
						num2 = 3;
						continue;
					case 16:
						num3 = A_1;
						num2 = 9;
						continue;
					case 17:
						goto IL_01E2;
					}
					if (A_2 != ExcelVersion.Version2007)
					{
						num2 = 7;
						continue;
					}
					goto IL_015F;
					IL_00A4:
					num2 = 11;
					continue;
					IL_0122:
					num2 = 14;
					continue;
					IL_015D:
					num4 = A_0;
					num2 = 2;
					continue;
					IL_01A7:
					num5 = 0;
					count = base.Count;
					num2 = 10;
				}
				IL_00CD:
				base.Clear();
				return;
				IL_015F:
				INameRanges names = this.ᜃ.Names;
				INamedRange namedRange = names[RecordTableEnumerator.b("Ἷсⵃ⩅㱇⽉㹋\u0a4dㅏ♑㕓㑕㥗⥙㥛", num)];
				namedRange.Name = this.DefaultNamedRangeName;
				return;
				IL_01A2:
				goto IL_0251;
				IL_01E2:
				goto IL_015F;
				IL_0251:
				INameRanges names2 = this.ᜃ.Names;
				INamedRange namedRange2 = names2[RecordTableEnumerator.b("Ἷ㩁⡃⡅╇摉ፋࡍ㥏㹑⁓㍕⩗ṙ㵛⩝şaգᕥ൧", num)];
				namedRange2.Name = this.DefaultNamedRangeName;
				this.Range = this.Worksheet[this.Range.Row, this.Range.Column, num4, num3];
				return;
			}
			}
		}

		// Token: 0x06000273 RID: 627 RVA: 0x000161C8 File Offset: 0x000151C8
		internal new void ᜂ()
		{
			INameRanges names = this.ᜃ.Names;
			INamedRange namedRange = names[this.DefaultNamedRangeName];
			if (namedRange == null)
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
					this.ᜂ = null;
					return;
				}
			}
			if (true)
			{
			}
			this.ᜂ = namedRange.RefersToRange;
		}

		// Token: 0x04000071 RID: 113
		internal new const string ᜀ = "_FilterDatabase";

		// Token: 0x04000072 RID: 114
		private string[] \u25D8\u008F\u0089\u0092;

		// Token: 0x04000073 RID: 115
		internal new const string ᜁ = "_xlnm._FilterDatabase";

		// Token: 0x04000074 RID: 116
		private new IXLSRange ᜂ;

		// Token: 0x04000075 RID: 117
		private long \u2609\u0086\u007F\u00A7;

		// Token: 0x04000076 RID: 118
		private float[] \u25D9\u0088\u00A8\u008A;

		// Token: 0x04000077 RID: 119
		private float[] \u25D8\u0091\u0084\u007F;

		// Token: 0x04000078 RID: 120
		private XlsWorksheet ᜃ;
	}
}
