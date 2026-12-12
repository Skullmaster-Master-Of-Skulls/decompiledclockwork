using System;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls.Collections;
using Spire.Xls.Core.Parser.Biff_Records;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x0200020B RID: 523
	public class XlsDataValidationTable : CollectionExtended<XlsDataValidationCollection>
	{
		// Token: 0x06001EA6 RID: 7846 RVA: 0x00103310 File Offset: 0x00102310
		internal XlsDataValidationTable(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜀ();
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x00103338 File Offset: 0x00102338
		internal XlsDataValidationTable(spr\u1DF5 A_0, object A_1, List<BiffRecordRaw> A_2, ref int A_3)
			: this(A_0, A_1)
		{
			this.ᜀ(A_2, ref A_3);
		}

		// Token: 0x06001EA8 RID: 7848 RVA: 0x00103358 File Offset: 0x00102358
		private new void ᜀ()
		{
			int num = 17;
			for (;;)
			{
				this.ᜀ = base.FindParent(typeof(XlsWorksheet)) as XlsWorksheet;
				if (this.ᜀ == null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				return;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("\u0346Ὀ⩊⅌潎⍐㙒㙔㡖⭘㽚絜㱞`\u0d62\u0b64ࡦᵨ䭪ཬ੮兰ᕲ\u1a74ɶ\u1778ὺ卼", num));
		}

		// Token: 0x06001EA9 RID: 7849 RVA: 0x001033D8 File Offset: 0x001023D8
		internal new void ᜀ(List<BiffRecordRaw> A_0, ref int A_1)
		{
			int num = 19;
			int num2 = 7;
			for (;;)
			{
				int count;
				spr\u22CB spr_u22CB;
				switch (num2)
				{
				case 0:
					goto IL_004C;
				case 1:
					if (A_1 >= count)
					{
						num2 = 9;
						continue;
					}
					goto IL_0051;
				case 2:
					num2 = 6;
					continue;
				case 3:
					return;
				case 4:
				{
					if (spr_u22CB == null)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					XlsDataValidationCollection xlsDataValidationCollection = new DataValidationCollection((spr\u2158)base.ReservedHandle, this, A_0, ref A_1);
					base.Add(xlsDataValidationCollection);
					this.ᜁ[spr_u22CB] = xlsDataValidationCollection;
					num2 = 1;
					continue;
				}
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0166;
					default:
						if (false)
						{
						}
						if (A_1 >= 0)
						{
							num2 = 2;
							continue;
						}
						goto IL_007F;
					}
					break;
				case 6:
					if (A_1 > count)
					{
						num2 = 8;
						continue;
					}
					goto IL_0051;
				case 8:
					goto IL_0166;
				case 9:
					return;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				count = A_0.Count;
				num2 = 5;
				continue;
				IL_0051:
				spr_u22CB = A_0[A_1] as spr\u22CB;
				num2 = 4;
			}
			IL_004C:
			throw new ArgumentNullException(RecordTableEnumerator.b("㭈⹊⹌⁎⍐㝒♔", num));
			IL_007F:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("♈ⵊ⭌㱎㑐❒", num), RecordTableEnumerator.b("Ὀ⩊⅌㩎㑐獒㙔㙖㝘㕚㉜⭞䅠Ţd䝦ը\u0e6aṬᱮ兰ݲᵴᙶ\u1778孺䵼彾\uee80\uf182ꖄ\ue086ﮈ\uee8a\uec8cﮎ\uf490\ue192떔\ue396\uf198漢\uf39c뾞펠욢욤좦\udba8쾪\udeac膮\uf2b0\udcb2살\ud9b6춸閺", num));
			IL_0166:
			goto IL_007F;
		}

		// Token: 0x06001EAA RID: 7850 RVA: 0x00103550 File Offset: 0x00102550
		public new XlsDataValidationCollection Add(XlsDataValidationCollection dval)
		{
			spr\u22CB spr_u22CB;
			for (;;)
			{
				spr_u22CB = dval.Record;
				if (this.ᜁ.ContainsKey(spr_u22CB))
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					break;
				}
				goto IL_0052;
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return this.ᜁ[spr_u22CB];
			IL_0052:
			this.ᜁ.Add(spr_u22CB, dval);
			base.Add(dval);
			return dval;
		}

		// Token: 0x06001EAB RID: 7851 RVA: 0x001035C4 File Offset: 0x001025C4
		internal new XlsDataValidationCollection ᜀ(spr\u22CB A_0)
		{
			int num = 7;
			int num2;
			for (;;)
			{
				int count;
				switch (num)
				{
				case 0:
					if (num2 >= count)
					{
						num = 1;
						continue;
					}
					num = 2;
					continue;
				case 1:
					goto IL_00AD;
				case 2:
					if (base[num2].Worksheet.Index == this.Worksheet.Index)
					{
						num = 6;
						continue;
					}
					num2++;
					num = 4;
					continue;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0046;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_0093;
					}
					break;
				case 4:
					goto IL_0093;
				case 5:
					goto IL_0046;
				case 6:
					goto IL_0084;
				}
				if (this.ᜁ.ContainsKey(A_0))
				{
					num = 5;
					continue;
				}
				num2 = 0;
				count = base.Count;
				num = 3;
				continue;
				IL_0093:
				num = 0;
			}
			IL_0046:
			return this.ᜁ[A_0];
			IL_0084:
			XlsDataValidationCollection xlsDataValidationCollection = base[num2];
			this.ᜁ.Add(A_0, xlsDataValidationCollection);
			return xlsDataValidationCollection;
			IL_00AD:
			xlsDataValidationCollection = new DataValidationCollection((spr\u2158)base.ReservedHandle, this, A_0);
			this.ᜁ.Add(A_0, xlsDataValidationCollection);
			base.Add(xlsDataValidationCollection);
			return xlsDataValidationCollection;
		}

		// Token: 0x06001EAC RID: 7852 RVA: 0x00103704 File Offset: 0x00102704
		public override object Clone(object parent)
		{
			switch (0)
			{
			default:
			{
				XlsDataValidationTable xlsDataValidationTable;
				for (;;)
				{
					xlsDataValidationTable = (XlsDataValidationTable)base.Clone(parent);
					List<XlsDataValidationCollection> innerList = xlsDataValidationTable.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_004D;
						case 1:
							goto IL_004F;
						case 2:
							return xlsDataValidationTable;
						case 3:
							if (num >= count)
							{
								num2 = 2;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_004D;
							default:
							{
								if (true)
								{
								}
								if (false)
								{
								}
								XlsDataValidationCollection xlsDataValidationCollection = innerList[num];
								xlsDataValidationTable.ᜁ.Add(xlsDataValidationCollection.Record, xlsDataValidationCollection);
								num++;
								num2 = 1;
								continue;
							}
							}
							break;
						}
						break;
						IL_004F:
						num2 = 3;
						continue;
						IL_004D:
						goto IL_004F;
					}
				}
				return xlsDataValidationTable;
			}
			}
		}

		// Token: 0x06001EAD RID: 7853 RVA: 0x001037D8 File Offset: 0x001027D8
		public XlsValidation FindDataValidation(long iCellIndex)
		{
			switch (0)
			{
			default:
			{
				XlsValidation xlsValidation;
				for (;;)
				{
					IL_002F:
					int num = 0;
					int count = base.Count;
					for (;;)
					{
						IL_0038:
						int num2 = 3;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								return xlsValidation;
							case 1:
								if (xlsValidation != null)
								{
									num2 = 0;
									continue;
								}
								if (true)
								{
								}
								num++;
								num2 = 4;
								continue;
							case 2:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0038;
								default:
								{
									if (false)
									{
									}
									if (num >= count)
									{
										num2 = 5;
										continue;
									}
									XlsDataValidationCollection xlsDataValidationCollection = this[num];
									xlsValidation = xlsDataValidationCollection.FindByCellIndex(iCellIndex);
									num2 = 1;
									continue;
								}
								}
								break;
							case 3:
								goto IL_008D;
							case 4:
								goto IL_008D;
							case 5:
								goto IL_00C5;
							}
							goto IL_002F;
							IL_008D:
							num2 = 2;
						}
					}
				}
				return xlsValidation;
				IL_00C5:
				return null;
			}
			}
		}

		// Token: 0x06001EAE RID: 7854 RVA: 0x001038B0 File Offset: 0x001028B0
		internal new XlsValidation ᜀ(int A_0, int A_1)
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
			long num = sprṔ.ᜀ(A_1, A_0);
			return this.FindDataValidation(num);
		}

		// Token: 0x06001EAF RID: 7855 RVA: 0x001038FC File Offset: 0x001028FC
		public void UpdateNamedRangeIndexes(int[] arrNewIndex)
		{
			int num = 14;
			int num2 = 2;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					return;
				case 1:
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
						if (num3 >= count)
						{
							num2 = 0;
							continue;
						}
						XlsDataValidationCollection xlsDataValidationCollection = base.InnerList[num3];
						xlsDataValidationCollection.UpdateNamedRangeIndexes(arrNewIndex);
						num3++;
						num2 = 3;
						continue;
					}
					}
					break;
				case 3:
					goto IL_0099;
				case 4:
					goto IL_0099;
				case 5:
					goto IL_003C;
				}
				if (arrNewIndex == null)
				{
					num2 = 5;
					continue;
				}
				num3 = 0;
				count = base.Count;
				num2 = 4;
				continue;
				IL_0099:
				num2 = 1;
			}
			IL_003C:
			if (true)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("╃㑅㩇щ⥋㥍᥏㱑こ㍕⁗", num));
		}

		// Token: 0x06001EB0 RID: 7856 RVA: 0x001039E0 File Offset: 0x001029E0
		public void UpdateNamedRangeIndexes(IDictionary<int, int> dicNewIndex)
		{
			int num = 8;
			int num2 = 3;
			for (;;)
			{
				int num3;
				int count;
				switch (num2)
				{
				case 0:
					goto IL_0099;
				case 1:
					return;
				case 2:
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
						if (num3 >= count)
						{
							num2 = 1;
							continue;
						}
						XlsDataValidationCollection xlsDataValidationCollection = base.InnerList[num3];
						xlsDataValidationCollection.UpdateNamedRangeIndexes(dicNewIndex);
						num3++;
						num2 = 5;
						continue;
					}
					}
					break;
				case 4:
					goto IL_0044;
				case 5:
					goto IL_0099;
				}
				if (dicNewIndex == null)
				{
					if (true)
					{
					}
					num2 = 4;
					continue;
				}
				num3 = 0;
				count = base.Count;
				num2 = 0;
				continue;
				IL_0099:
				num2 = 2;
			}
			IL_0044:
			throw new ArgumentNullException(RecordTableEnumerator.b("娽⤿⅁\u0a43⍅㽇\u0349≋⩍㕏⩑", num));
		}

		// Token: 0x06001EB1 RID: 7857 RVA: 0x00103AC0 File Offset: 0x00102AC0
		public void Remove(Rectangle[] rectangles)
		{
			for (;;)
			{
				int num = 0;
				int count = base.Count;
				int num2 = 3;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_002B;
					case 1:
						return;
					case 2:
						if (num >= count)
						{
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002B;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							this[num].Remove(rectangles);
							num++;
							num2 = 0;
							continue;
						}
						break;
					case 3:
						goto IL_002B;
					}
					break;
					IL_002B:
					num2 = 2;
				}
			}
		}

		// Token: 0x06001EB2 RID: 7858 RVA: 0x00103B5C File Offset: 0x00102B5C
		public void MarkUsedReferences(bool[] usedItems)
		{
			switch (0)
			{
			default:
				if (true)
				{
				}
				for (;;)
				{
					List<XlsDataValidationCollection> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0048;
							default:
							{
								if (false)
								{
								}
								XlsDataValidationCollection xlsDataValidationCollection = innerList[num];
								xlsDataValidationCollection.MarkUsedReferences(usedItems);
								num++;
								num2 = 3;
								continue;
							}
							}
							break;
						case 1:
							return;
						case 2:
							goto IL_0048;
						case 3:
							goto IL_004A;
						}
						break;
						IL_004A:
						num2 = 0;
						continue;
						IL_0048:
						goto IL_004A;
					}
				}
				return;
			}
		}

		// Token: 0x06001EB3 RID: 7859 RVA: 0x00103C14 File Offset: 0x00102C14
		public void UpdateReferenceIndexes(int[] arrUpdatedIndexes)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					List<XlsDataValidationCollection> innerList = base.InnerList;
					int num = 0;
					int count = innerList.Count;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (num >= count)
							{
								num2 = 1;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0040;
							default:
							{
								if (false)
								{
								}
								XlsDataValidationCollection xlsDataValidationCollection = innerList[num];
								xlsDataValidationCollection.UpdateReferenceIndexes(arrUpdatedIndexes);
								num++;
								num2 = 2;
								continue;
							}
							}
							break;
						case 1:
							return;
						case 2:
							goto IL_004A;
						case 3:
							goto IL_0040;
						}
						break;
						IL_004A:
						num2 = 0;
						continue;
						IL_0040:
						if (true)
						{
						}
						goto IL_004A;
					}
				}
				return;
			}
		}

		// Token: 0x06001EB4 RID: 7860 RVA: 0x00103CCC File Offset: 0x00102CCC
		internal new void ᜀ(XlsDataValidationTable A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6, bool A_7)
		{
			int num = 17;
			switch (0)
			{
			default:
			{
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						if (A_0 == this)
						{
							num2 = 2;
							continue;
						}
						Rectangle rectangle = new Rectangle(A_2 - 1, A_1 - 1, A_6 - 1, A_5 - 1);
						Rectangle[] array = new Rectangle[] { rectangle };
						Rectangle rectangle2 = new Rectangle(A_4 - 1, A_3 - 1, A_6 - 1, A_5 - 1);
						Rectangle[] array2 = new Rectangle[] { rectangle2 };
						A_0.Remove(array2);
						Dictionary<spr\u22CB, XlsDataValidationCollection>.ValueCollection.Enumerator enumerator = this.ᜁ.Values.GetEnumerator();
						num2 = 3;
						continue;
					}
					case 1:
						goto IL_005E;
					case 2:
						goto IL_01A2;
					case 3:
						goto IL_0229;
					}
					if (true)
					{
					}
					if (A_0 == null)
					{
						num2 = 1;
					}
					else
					{
						num2 = 0;
					}
				}
				IL_005E:
				throw new ArgumentNullException(RecordTableEnumerator.b("⍆ⱈ㡊㥌\u0b4eぐ❒㑔Ŗ㡘㝚㑜㭞`ᝢ\u0c64ࡦݨ", num));
				IL_0137:
				XlsDataValidationTable xlsDataValidationTable = new XlsDataValidationTable(base.AppImplementation, base.Parent);
				this.ᜀ(xlsDataValidationTable, A_1, A_2, A_3, A_4, A_5, A_6, A_7);
				xlsDataValidationTable.ᜀ(this, A_3, A_4, A_3, A_4, A_5, A_6, A_7);
				return;
				IL_01A2:
				goto IL_0137;
				IL_0229:
				try
				{
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (A_7)
							{
								num2 = 2;
								continue;
							}
							break;
						case 2:
						{
							Rectangle[] array;
							XlsDataValidationCollection xlsDataValidationCollection;
							xlsDataValidationCollection.Remove(array);
							num2 = 4;
							continue;
						}
						case 3:
							goto IL_0124;
						case 5:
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
								Dictionary<spr\u22CB, XlsDataValidationCollection>.ValueCollection.Enumerator enumerator;
								if (!enumerator.MoveNext())
								{
									num2 = 6;
									continue;
								}
								XlsDataValidationCollection xlsDataValidationCollection = enumerator.Current;
								A_0.ᜀ(xlsDataValidationCollection, A_1, A_2, A_3, A_4, A_5, A_6);
								num2 = 0;
								continue;
							}
							}
							break;
						case 6:
							num2 = 3;
							continue;
						}
						IL_0093:
						num2 = 5;
						continue;
						goto IL_0093;
					}
					IL_0124:
					return;
				}
				finally
				{
					Dictionary<spr\u22CB, XlsDataValidationCollection>.ValueCollection.Enumerator enumerator;
					((IDisposable)enumerator).Dispose();
				}
				goto IL_0137;
			}
			}
		}

		// Token: 0x06001EB5 RID: 7861 RVA: 0x00103F18 File Offset: 0x00102F18
		private new void ᜀ(XlsDataValidationCollection A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6)
		{
			for (;;)
			{
				spr\u22CB spr_u22CB = (spr\u22CB)A_0.Record.Clone();
				bool flag = false;
				int num = 5;
				for (;;)
				{
					XlsDataValidationCollection xlsDataValidationCollection;
					switch (num)
					{
					case 0:
						if (xlsDataValidationCollection.Count > 0)
						{
							goto IL_00A2;
						}
						return;
					case 1:
						return;
					case 2:
						num = 0;
						continue;
					case 3:
						goto IL_00AF;
					case 4:
						xlsDataValidationCollection = new XlsDataValidationCollection(base.AppImplementation, this, spr_u22CB);
						flag = true;
						num = 3;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A2;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							if (!this.ᜁ.TryGetValue(spr_u22CB, out xlsDataValidationCollection))
							{
								num = 4;
								continue;
							}
							goto IL_00AF;
						}
						break;
					case 6:
						if (flag)
						{
							num = 2;
							continue;
						}
						return;
					case 7:
						this.Add(xlsDataValidationCollection);
						num = 1;
						continue;
					}
					break;
					IL_00A2:
					num = 7;
					continue;
					IL_00AF:
					xlsDataValidationCollection.ᜀ(A_0, A_1, A_2, A_3, A_4, A_5, A_6);
					num = 6;
				}
			}
		}

		// Token: 0x06001EB6 RID: 7862 RVA: 0x00104034 File Offset: 0x00103034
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

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06001EB7 RID: 7863 RVA: 0x0010407C File Offset: 0x0010307C
		public XlsWorksheet Worksheet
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
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06001EB8 RID: 7864 RVA: 0x001040C0 File Offset: 0x001030C0
		public XlsWorkbook Workbook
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
				return this.ᜀ.ParentWorkbook;
			}
		}

		// Token: 0x17000B52 RID: 2898
		public XlsDataValidationCollection this[int index]
		{
			get
			{
				int num = 13;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0084;
					case 2:
						if (index > base.Count)
						{
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_009C;
						}
						break;
					case 3:
						num2 = 2;
						continue;
					}
					IL_0033:
					if (index >= 0)
					{
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					break;
					goto IL_0033;
				}
				IL_0049:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⩂⭄⍆ⱈ㍊", num), RecordTableEnumerator.b("ᕂ⑄⭆㱈⹊浌ⱎぐ㵒㭔㡖ⵘ筚㽜㩞䅠རdᑦ\u1a68䭪ᥬݮၰᵲ啴䝶奸ᑺ\u0f7c彾\ue680\uf182\ue084\ue686ﶈ\uee8aﾌ꾎\ue590ﮒ\uf494練릘\uf89a\uf29c\uea9e쾠힢认", num));
				IL_0084:
				goto IL_0049;
				IL_009C:
				if (false)
				{
				}
				return base.List[index];
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06001EBA RID: 7866 RVA: 0x001041C4 File Offset: 0x001031C4
		public int ShapesCount
		{
			get
			{
				int num;
				for (;;)
				{
					num = 0;
					int num2 = 0;
					int count = base.Count;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0089;
					default:
					{
						if (false)
						{
						}
						int num3 = 0;
						for (;;)
						{
							switch (num3)
							{
							case 0:
								goto IL_0053;
							case 1:
								goto IL_0067;
							case 2:
								goto IL_0053;
							case 3:
								if (num2 >= count)
								{
									num3 = 1;
									continue;
								}
								num += this[num2].ShapesCount;
								num2++;
								num3 = 2;
								continue;
							}
							break;
							IL_0053:
							num3 = 3;
						}
						break;
					}
					}
				}
				IL_0067:
				IL_0089:
				if (true)
				{
				}
				return num;
			}
		}

		// Token: 0x040010C2 RID: 4290
		private bool \u2460\u00A9\u0087\u0099;

		// Token: 0x040010C3 RID: 4291
		private new XlsWorksheet ᜀ;

		// Token: 0x040010C4 RID: 4292
		private new Dictionary<spr\u22CB, XlsDataValidationCollection> ᜁ = new Dictionary<spr\u22CB, XlsDataValidationCollection>();
	}
}
