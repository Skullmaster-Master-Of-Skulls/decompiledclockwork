using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using Spire.Xls.Collections;
using Spire.Xls.Core.Parser.Biff_Records;

namespace Spire.Xls.Core.Spreadsheet.Collections
{
	// Token: 0x02000035 RID: 53
	public class XlsDataValidationCollection : CollectionExtended<XlsValidation>
	{
		// Token: 0x060003B1 RID: 945 RVA: 0x00021294 File Offset: 0x00020294
		internal XlsDataValidationCollection(spr\u1DF5 A_0, object A_1)
			: base(A_0, A_1)
		{
			this.ᜁ();
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000212BC File Offset: 0x000202BC
		internal XlsDataValidationCollection(spr\u1DF5 A_0, object A_1, spr\u22CB A_2)
			: this(A_0, A_1)
		{
			this.ᜀ = (spr\u22CB)A_2.Clone();
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x000212E4 File Offset: 0x000202E4
		internal XlsDataValidationCollection(spr\u1DF5 A_0, object A_1, List<BiffRecordRaw> A_2, ref int A_3)
			: this(A_0, A_1)
		{
			this.ᜀ(A_2, ref A_3, false);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00021304 File Offset: 0x00020304
		private new void ᜁ()
		{
			int num = 4;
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
				this.ᜁ = base.FindParent(typeof(XlsDataValidationTable)) as XlsDataValidationTable;
				if (this.ᜁ != null)
				{
					return;
				}
				break;
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("樹崻䰽┿ⱁぃ晅❇⡉♋⭍㍏♑瑓㕕㥗㑙㉛ㅝᑟ䉡٣\u0365䡧౩\u036b\u1b6dṯᙱ婳", num));
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00021384 File Offset: 0x00020384
		protected internal new XlsValidation Add(XlsValidation dv)
		{
			int num = 6;
			XlsValidation xlsValidation;
			sprᡣ sprᡣ;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2 = 0;
					this.ᜀ(this.ᜃ, ref num2, this.ᜃ.Count);
					goto IL_009C;
				}
				case 1:
					xlsValidation.AddRange(dv);
					num = 2;
					continue;
				case 2:
					goto IL_0054;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009C;
					default:
						if (false)
						{
						}
						goto IL_00D1;
					}
					break;
				case 4:
					if (xlsValidation != dv)
					{
						num = 1;
						continue;
					}
					return xlsValidation;
				case 5:
					xlsValidation = this.ᜂ[sprᡣ];
					num = 4;
					continue;
				case 7:
					if (this.ᜂ.ContainsKey(sprᡣ))
					{
						num = 5;
						continue;
					}
					goto IL_0101;
				}
				if (this.ᜄ)
				{
					num = 0;
					continue;
				}
				goto IL_00D1;
				IL_009C:
				num = 3;
				continue;
				IL_00D1:
				sprᡣ = dv.DVRecord;
				num = 7;
			}
			IL_0054:
			if (true)
			{
			}
			return xlsValidation;
			IL_0101:
			this.ᜂ.Add(sprᡣ, dv);
			base.Add(dv);
			return dv;
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x000214A8 File Offset: 0x000204A8
		public void SerializeDataToList(RecordArrayList records)
		{
			int num = 0;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_010C;
				case 1:
					num2 = 2;
					continue;
				case 2:
					if ((long)this.ᜃ.Count != (long)((ulong)this.ᜀ.ᜁ()))
					{
						num2 = 11;
						continue;
					}
					goto IL_0197;
				case 4:
				{
					int num3;
					int count;
					if (num3 >= count)
					{
						num2 = 6;
						continue;
					}
					XlsValidation xlsValidation = base.List[num3];
					xlsValidation.ᜀ(records);
					num3++;
					num2 = 0;
					continue;
				}
				case 5:
					return;
				case 6:
					return;
				case 7:
					if (this.ᜄ)
					{
						num2 = 1;
						continue;
					}
					num2 = 8;
					continue;
				case 8:
				{
					if (base.Count == 0)
					{
						num2 = 5;
						continue;
					}
					this.ᜀ.ᜁ((uint)base.Count);
					records.ᜀ(this.ᜀ);
					int num3 = 0;
					int count = base.Count;
					num2 = 9;
					continue;
				}
				case 9:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_010C;
					default:
						if (false)
						{
						}
						goto IL_012D;
					}
					break;
				case 10:
					goto IL_0054;
				case 11:
					goto IL_0195;
				}
				if (records == null)
				{
					num2 = 10;
					continue;
				}
				num2 = 7;
				continue;
				IL_012D:
				num2 = 4;
				continue;
				IL_010C:
				goto IL_012D;
			}
			IL_0054:
			throw new ArgumentNullException(RecordTableEnumerator.b("䐵崷夹医䰽\u243fㅁ", num));
			IL_0195:
			if (true)
			{
			}
			throw new ApplicationException(RecordTableEnumerator.b("电夷吹刻儽㐿扁≃⽅♇⹉汋⩍ㅏ♑㕓癕⹗㭙せ㝝џ\u0361\u1063ཥݧѩ䱫୭ṯٱٳήᵷॹ剻", num));
			IL_0197:
			records.ᜀ(this.ᜀ);
			records.AddList(this.ᜃ);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00021668 File Offset: 0x00020668
		private new void ᜀ(List<BiffRecordRaw> A_0, ref int A_1, bool A_2)
		{
			int num = 4;
			int num2 = 5;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0098;
					default:
						goto IL_00E5;
					}
					break;
				case 1:
					goto IL_0173;
				case 2:
					if (A_1 > A_0.Count)
					{
						num2 = 1;
						continue;
					}
					this.ᜀ = A_0[A_1] as spr\u22CB;
					A_1++;
					num2 = 9;
					continue;
				case 3:
					goto IL_00A3;
				case 4:
					goto IL_0124;
				case 6:
					num2 = 2;
					continue;
				case 7:
					if (A_2)
					{
						num2 = 4;
						continue;
					}
					goto IL_0175;
				case 8:
					if (A_1 >= 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_0126;
				case 9:
					if (this.ᜀ == null)
					{
						goto IL_0098;
					}
					num3 = (int)this.ᜀ.ᜁ();
					num2 = 7;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 8;
				continue;
				IL_0098:
				num2 = 3;
			}
			IL_00A3:
			throw new ArgumentNullException(RecordTableEnumerator.b("縹樻弽ⰿ扁㙃⍅⭇╉㹋⩍灏ㅑ㕓㡕㙗㕙⡛繝ɟݡ䑣eݧὩɫ੭幯", num));
			IL_00E5:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("䠹夻崽⼿ぁ⁃㕅", num));
			IL_0124:
			this.ᜀ(A_0, ref A_1, num3);
			return;
			IL_0126:
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("唹娻堽㌿❁ぃ", num), RecordTableEnumerator.b("氹崻刽㔿❁摃╅⥇⑉≋⅍\u244f牑㙓㍕硗㙙㥛ⵝ\u135f䉡\u1063\u0e65१ѩ䱫幭偯ᵱٳ噵ίࡹ\u197bώ\uf47f\ue781\uf683ꚅﲇ\ue289\ued8b\ue08d낏늑\ue693\uf395ﮗ\uf599\uee9b瞧펟芡잣즥\udda7쒩\ud8ab肭", num));
			IL_0173:
			goto IL_0126;
			IL_0175:
			this.ᜃ = new List<BiffRecordRaw>(num3);
			this.ᜃ.AddRange(A_0.GetRange(A_1, num3));
			this.ᜄ = true;
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00021814 File Offset: 0x00020814
		protected internal new void Remove(XlsValidation dv)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
				{
					int num2 = 0;
					this.ᜀ(this.ᜃ, ref num2, this.ᜃ.Count);
					num = 3;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009C;
					default:
						goto IL_0072;
					}
					break;
				case 3:
					goto IL_007A;
				case 4:
					goto IL_009C;
				case 5:
					base.Remove(dv);
					this.ᜂ.Remove(dv.DVRecord);
					num = 1;
					continue;
				}
				if (this.ᜄ)
				{
					num = 0;
					continue;
				}
				IL_007A:
				int num3 = base.List.IndexOf(dv);
				num = 4;
				continue;
				IL_009C:
				if (true)
				{
				}
				if (num3 < 0)
				{
					return;
				}
				num = 5;
			}
			IL_0072:
			if (false)
			{
			}
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00021900 File Offset: 0x00020900
		public void Remove(Rectangle[] rectangles)
		{
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B4;
					default:
						goto IL_0070;
					}
					break;
				case 1:
					goto IL_0046;
				case 3:
				{
					if (true)
					{
					}
					int num2 = base.Count - 1;
					num = 5;
					continue;
				}
				case 4:
				{
					int num2;
					if (num2 < 0)
					{
						num = 0;
						continue;
					}
					this[num2].RemoveRange(rectangles);
					num2--;
					num = 1;
					continue;
				}
				case 5:
					goto IL_00B4;
				}
				if (base.Count > 0)
				{
					num = 3;
					continue;
				}
				return;
				IL_0046:
				num = 4;
				continue;
				IL_00B4:
				goto IL_0046;
			}
			IL_0070:
			if (false)
			{
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x000219C4 File Offset: 0x000209C4
		public override object Clone(object parent)
		{
			switch (0)
			{
			default:
			{
				XlsDataValidationCollection xlsDataValidationCollection;
				for (;;)
				{
					xlsDataValidationCollection = (DataValidationCollection)base.Clone(parent);
					xlsDataValidationCollection.ᜀ = (spr\u22CB)spr\u1CD3.ᜀ(this.ᜀ);
					int num = 5;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0071;
							default:
								if (false)
								{
								}
								goto IL_0118;
							}
							break;
						case 1:
							return xlsDataValidationCollection;
						case 2:
						{
							int num2;
							int count;
							if (num2 >= count)
							{
								num = 6;
								continue;
							}
							List<XlsValidation> innerList;
							XlsValidation xlsValidation = innerList[num2];
							xlsDataValidationCollection.ᜂ.Add(xlsValidation.DVRecord, xlsValidation);
							num2++;
							num = 4;
							continue;
						}
						case 3:
							xlsDataValidationCollection.ᜄ = this.ᜄ;
							xlsDataValidationCollection.ᜃ = spr\u1CD3.ᜀ(this.ᜃ);
							num = 1;
							continue;
						case 4:
							goto IL_0118;
						case 5:
						{
							if (this.ᜄ)
							{
								goto IL_0071;
							}
							List<XlsValidation> innerList = xlsDataValidationCollection.InnerList;
							int num2 = 0;
							int count = innerList.Count;
							num = 0;
							continue;
						}
						case 6:
							return xlsDataValidationCollection;
						}
						break;
						IL_0071:
						if (true)
						{
						}
						num = 3;
						continue;
						IL_0118:
						num = 2;
					}
				}
				return xlsDataValidationCollection;
			}
			}
		}

		// Token: 0x060003BB RID: 955 RVA: 0x00021B0C File Offset: 0x00020B0C
		protected internal XlsValidation FindByCellIndex(long iCellIndex)
		{
			switch (0)
			{
			default:
			{
				XlsValidation xlsValidation;
				for (;;)
				{
					IL_000E:
					for (;;)
					{
						List<XlsValidation> innerList = base.InnerList;
						int num = 7;
						for (;;)
						{
							int num2;
							int count;
							switch (num)
							{
							case 0:
								if (xlsValidation.ContainsCell(iCellIndex))
								{
									num = 1;
									continue;
								}
								num2++;
								num = 3;
								continue;
							case 1:
								return xlsValidation;
							case 2:
								goto IL_00CE;
							case 3:
								goto IL_00CE;
							case 4:
								goto IL_0113;
							case 5:
								if (true)
								{
								}
								goto IL_0115;
							case 6:
							{
								int num3 = 0;
								this.ᜀ(this.ᜃ, ref num3, this.ᜃ.Count);
								num = 5;
								continue;
							}
							case 7:
								if (this.ᜄ)
								{
									num = 6;
									continue;
								}
								goto IL_0115;
							case 8:
								if (num2 >= count)
								{
									num = 4;
									continue;
								}
								xlsValidation = innerList[num2];
								num = 0;
								continue;
							}
							break;
							IL_00CE:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_000E;
							}
							if (false)
							{
							}
							num = 8;
							continue;
							IL_0115:
							num2 = 0;
							count = base.Count;
							num = 2;
						}
					}
				}
				return xlsValidation;
				IL_0113:
				return null;
			}
			}
		}

		/// <summary>
		/// Updates indexes to named ranges.
		/// </summary>
		/// <param name="arrNewIndex">New indexes.</param>
		// Token: 0x060003BC RID: 956 RVA: 0x00021C4C File Offset: 0x00020C4C
		public void UpdateNamedRangeIndexes(int[] arrNewIndex)
		{
			int num = 3;
			switch (0)
			{
			default:
			{
				int num2 = 1;
				for (;;)
				{
					int num4;
					int count2;
					switch (num2)
					{
					case 0:
						goto IL_0065;
					case 2:
						goto IL_00B2;
					case 3:
					{
						int num3;
						int count;
						if (num3 >= count)
						{
							num2 = 6;
							continue;
						}
						sprᡣ sprᡣ = (sprᡣ)this.ᜃ[num3];
						FormulaUtil formulaUtil;
						formulaUtil.ᜁ(sprᡣ.\u1713(), arrNewIndex);
						formulaUtil.ᜁ(sprᡣ.\u1714(), arrNewIndex);
						num3++;
						num2 = 9;
						continue;
					}
					case 4:
					{
						FormulaUtil formulaUtil = this.Workbook.FormulaUtil;
						int num3 = 0;
						int count = this.ᜃ.Count;
						num2 = 2;
						continue;
					}
					case 5:
						goto IL_00F8;
					case 6:
						goto IL_006A;
					case 7:
						if (this.ᜄ)
						{
							num2 = 4;
							continue;
						}
						goto IL_006A;
					case 8:
					{
						IL_0104:
						if (num4 >= count2)
						{
							num2 = 10;
							continue;
						}
						XlsValidation xlsValidation = base.InnerList[num4];
						xlsValidation.UpdateNamedRangeIndexes(arrNewIndex);
						this.ᜂ.Add(xlsValidation.DVRecord, xlsValidation);
						num4++;
						num2 = 11;
						continue;
					}
					case 9:
						goto IL_00B2;
					case 10:
						return;
					case 11:
						goto IL_00F8;
					}
					if (arrNewIndex == null)
					{
						num2 = 0;
						continue;
					}
					num2 = 7;
					continue;
					IL_006A:
					this.ᜂ.Clear();
					num4 = 0;
					count2 = base.Count;
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0104;
					default:
						if (false)
						{
						}
						num2 = 5;
						continue;
					}
					IL_00B2:
					num2 = 3;
					continue;
					IL_00F8:
					num2 = 8;
				}
				IL_0065:
				throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似焾⑀㑂\u0c44⥆ⵈ⹊㕌", num));
			}
			}
		}

		/// <summary>
		/// Updates indexes to named ranges.
		/// </summary>
		/// <param name="dicNewIndex">New indexes.</param>
		// Token: 0x060003BD RID: 957 RVA: 0x00021E40 File Offset: 0x00020E40
		public void UpdateNamedRangeIndexes(IDictionary<int, int> dicNewIndex)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				int num2 = 10;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						goto IL_008E;
					case 1:
						return;
					case 2:
						goto IL_008E;
					case 3:
					{
						int count;
						if (num3 >= count)
						{
							num2 = 9;
							continue;
						}
						goto IL_00D1;
					}
					case 4:
					{
						if (this.ᜄ)
						{
							num2 = 7;
							continue;
						}
						this.ᜂ.Clear();
						num3 = 0;
						int count = base.Count;
						num2 = 5;
						continue;
					}
					case 5:
						goto IL_0125;
					case 6:
					{
						int num4;
						int count2;
						if (num4 >= count2)
						{
							num2 = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D1;
						default:
						{
							if (true)
							{
							}
							if (false)
							{
							}
							sprᡣ sprᡣ = (sprᡣ)this.ᜃ[num4];
							FormulaUtil formulaUtil;
							formulaUtil.ᜀ(sprᡣ.\u1713(), dicNewIndex);
							formulaUtil.ᜀ(sprᡣ.\u1714(), dicNewIndex);
							num4++;
							num2 = 2;
							continue;
						}
						}
						break;
					}
					case 7:
					{
						FormulaUtil formulaUtil = this.Workbook.FormulaUtil;
						int num4 = 0;
						int count2 = this.ᜃ.Count;
						num2 = 0;
						continue;
					}
					case 8:
						goto IL_0125;
					case 9:
						return;
					case 11:
						goto IL_0065;
					}
					if (dicNewIndex == null)
					{
						num2 = 11;
						continue;
					}
					num2 = 4;
					continue;
					IL_008E:
					num2 = 6;
					continue;
					IL_00D1:
					XlsValidation xlsValidation = base.InnerList[num3];
					xlsValidation.UpdateNamedRangeIndexes(dicNewIndex);
					this.ᜂ.Add(xlsValidation.DVRecord, xlsValidation);
					num3++;
					num2 = 8;
					continue;
					IL_0125:
					num2 = 3;
				}
				IL_0065:
				throw new ArgumentNullException(RecordTableEnumerator.b("\u243f⭁❃ࡅⵇ㵉Ջ⁍㑏㝑ⱓ", num));
			}
			}
		}

		// Token: 0x060003BE RID: 958 RVA: 0x00022034 File Offset: 0x00021034
		internal new XlsValidation ᜁ(sprᡣ A_0)
		{
			int num = 16;
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					int num3 = 0;
					this.ᜀ(this.ᜃ, ref num3, this.ᜃ.Count);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AA;
					default:
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				}
				case 1:
					goto IL_004A;
				case 2:
					if (this.ᜄ)
					{
						num2 = 0;
						continue;
					}
					goto IL_00BE;
				case 3:
					goto IL_008B;
				case 4:
					if (true)
					{
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_004A:
			goto IL_00AA;
			IL_008B:
			goto IL_00BE;
			IL_00AA:
			throw new ArgumentNullException(RecordTableEnumerator.b("≅㹇", num));
			IL_00BE:
			return this.ᜀ(A_0);
		}

		/// <param name="usedItems">Array to mark used references in.</param>
		// Token: 0x060003BF RID: 959 RVA: 0x00022108 File Offset: 0x00021108
		public void MarkUsedReferences(bool[] usedItems)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0027:
					List<XlsValidation> innerList;
					int num;
					int count;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00A7:
						goto IL_0070;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						innerList = base.InnerList;
						num = 0;
						count = innerList.Count;
						num2 = 1;
						break;
					}
					for (;;)
					{
						IL_0010:
						switch (num2)
						{
						case 0:
						{
							if (num >= count)
							{
								num2 = 2;
								continue;
							}
							XlsValidation xlsValidation = innerList[num];
							xlsValidation.MarkUsedReferences(usedItems);
							num++;
							num2 = 3;
							continue;
						}
						case 1:
							goto IL_006E;
						case 2:
							return;
						case 3:
							goto IL_00A7;
						}
						goto IL_0027;
					}
					IL_006E:
					IL_0070:
					num2 = 0;
					goto IL_0010;
				}
				return;
			}
		}

		/// <param name="arrUpdatedIndexes">Array with updated indexes.</param>
		// Token: 0x060003C0 RID: 960 RVA: 0x000221C0 File Offset: 0x000211C0
		public void UpdateReferenceIndexes(int[] arrUpdatedIndexes)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					IL_0027:
					List<XlsValidation> innerList;
					int num;
					int count;
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_00A7:
						goto IL_0070;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						innerList = base.InnerList;
						num = 0;
						count = innerList.Count;
						num2 = 0;
						break;
					}
					for (;;)
					{
						IL_0010:
						switch (num2)
						{
						case 0:
							goto IL_006E;
						case 1:
							goto IL_00A7;
						case 2:
							return;
						case 3:
						{
							if (num >= count)
							{
								num2 = 2;
								continue;
							}
							XlsValidation xlsValidation = innerList[num];
							xlsValidation.UpdateReferenceIndexes(arrUpdatedIndexes);
							num++;
							num2 = 1;
							continue;
						}
						}
						goto IL_0027;
					}
					IL_006E:
					IL_0070:
					num2 = 3;
					goto IL_0010;
				}
				return;
			}
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00022278 File Offset: 0x00021278
		private new void ᜀ(IList A_0, ref int A_1, int A_2)
		{
			int num = 9;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00FF;
				case 1:
				{
					uint num3;
					if ((ulong)num3 >= (ulong)((long)A_2))
					{
						num2 = 0;
						continue;
					}
					sprᡣ sprᡣ = A_0[A_1] as sprᡣ;
					num2 = 3;
					continue;
				}
				case 3:
				{
					if (true)
					{
					}
					sprᡣ sprᡣ;
					if (sprᡣ == null)
					{
						num2 = 4;
						continue;
					}
					this.ᜀ(sprᡣ);
					uint num3;
					num3 += 1U;
					A_1++;
					num2 = 6;
					continue;
				}
				case 4:
					goto IL_009E;
				case 5:
					if (A_0.Count <= A_2 + A_1)
					{
						uint num3 = 0U;
						num2 = 9;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0143;
					default:
						if (false)
						{
						}
						num2 = 8;
						continue;
					}
					break;
				case 6:
					goto IL_00E0;
				case 7:
					goto IL_0056;
				case 8:
					goto IL_00DE;
				case 9:
					goto IL_00E0;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 5;
				continue;
				IL_00E0:
				num2 = 1;
			}
			IL_0056:
			throw new ArgumentNullException(RecordTableEnumerator.b("帾㍀ㅂᝄ≆⩈⑊㽌⭎≐", num));
			IL_009E:
			throw new ArgumentNullException(RecordTableEnumerator.b("焾⹀㝂敄≆❈⑊㡌⡎㥐獒ᅔŖ\u0b58㹚㹜ぞ፠ݢᙤ", num));
			IL_00DE:
			goto IL_0143;
			IL_00FF:
			this.ᜃ = null;
			this.ᜄ = false;
			return;
			IL_0143:
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("嘾ɀⱂい⥆㵈", num));
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x000223EC File Offset: 0x000213EC
		private new XlsValidation ᜀ(sprᡣ A_0)
		{
			int num = 4;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0058;
				case 2:
					if (!this.ᜂ.ContainsKey(A_0))
					{
						num2 = 3;
						continue;
					}
					goto IL_00B5;
				case 3:
					goto IL_009F;
				}
				if (A_0 == null)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009F;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 0;
						break;
					}
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0058:
			throw new ArgumentNullException(RecordTableEnumerator.b("帹䨻", num));
			IL_009F:
			XlsValidation xlsValidation = base.AppImplementation.ᜀ(this, A_0);
			this.ᜂ.Add(A_0, xlsValidation);
			base.Add(xlsValidation);
			return xlsValidation;
			IL_00B5:
			return this.ᜂ[A_0];
		}

		// Token: 0x17000140 RID: 320
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000224C8 File Offset: 0x000214C8
		internal List<BiffRecordRaw> DataValidations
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
				return this.ᜃ;
			}
		}

		/// <summary>
		/// Vertical position of the prompt box.
		/// </summary>
		// Token: 0x17000141 RID: 321
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x0002250C File Offset: 0x0002150C
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00022554 File Offset: 0x00021554
		public int PromptBoxHPosition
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
				return this.ᜀ.ᜈ();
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
				this.ᜀ.ᜀ(value);
			}
		}

		/// <summary>
		/// Vertical position of the prompt box.
		/// </summary>
		// Token: 0x17000142 RID: 322
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0002259C File Offset: 0x0002159C
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x000225E4 File Offset: 0x000215E4
		public int PromptBoxVPosition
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
				return this.ᜀ.ᜇ();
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
				this.ᜀ.ᜁ(value);
			}
		}

		/// <summary>
		/// Indicates whehter prompt box is visible..
		/// </summary>
		// Token: 0x17000143 RID: 323
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0002262C File Offset: 0x0002162C
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00022674 File Offset: 0x00021674
		public bool IsPromptBoxVisible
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
				return this.ᜀ.ᜄ();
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
				this.ᜀ.ᜀ(value);
			}
		}

		/// <summary>
		/// Indicates whehter prompt box has fixed position..
		/// </summary>
		// Token: 0x17000144 RID: 324
		// (get) Token: 0x060003CA RID: 970 RVA: 0x000226BC File Offset: 0x000216BC
		// (set) Token: 0x060003CB RID: 971 RVA: 0x00022704 File Offset: 0x00021704
		public bool IsPromptBoxPositionFixed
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
				return this.ᜀ.ᜆ();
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
				this.ᜀ.ᜂ(value);
			}
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0002274C File Offset: 0x0002174C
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
				return this.ᜁ.Workbook;
			}
		}

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060003CD RID: 973 RVA: 0x00022794 File Offset: 0x00021794
		public XlsWorksheet Worksheet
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
				return this.ᜁ.Worksheet;
			}
		}

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060003CE RID: 974 RVA: 0x000227DC File Offset: 0x000217DC
		public XlsDataValidationTable ParentTable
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
		}

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060003CF RID: 975 RVA: 0x00022820 File Offset: 0x00021820
		internal spr\u22CB Record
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
		}

		// Token: 0x17000149 RID: 329
		public XlsValidation this[int index]
		{
			get
			{
				int num = 15;
				int num2 = 0;
				for (;;)
				{
					IL_0013:
					switch (num2)
					{
					case 1:
						goto IL_00A3;
					case 2:
						if (index > base.Count)
						{
							if (true)
							{
							}
							num2 = 1;
							continue;
						}
						goto IL_00A5;
					case 3:
						num2 = 2;
						continue;
					}
					while (index >= 0)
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
							num2 = 3;
							goto IL_0013;
						}
					}
					break;
				}
				IL_005D:
				throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("ⱄ⥆ⵈ⹊㕌", num), RecordTableEnumerator.b("ፄ♆╈㹊⡌潎㉐㉒㭔㥖㙘⽚絜㵞Ѡ䍢।ɦ\u1a68ᡪ䵬\u1b6eᥰቲ᭴坶䥸孺ቼൾꆀ\ue482\uf784\ue286\ue888ﾊ\ue88cﶎ놐\ue792ﶔ\uf696\uf798뮚\ude9c\uf09e풠춢톤覦", num));
				IL_00A3:
				goto IL_005D;
				IL_00A5:
				return base.List[index];
			}
		}

		// Token: 0x1700014A RID: 330
		// (get) Token: 0x060003D1 RID: 977 RVA: 0x00022924 File Offset: 0x00021924
		public int ShapesCount
		{
			get
			{
				switch (0)
				{
				default:
				{
					int num;
					for (;;)
					{
						num = 0;
						int num2 = 2;
						for (;;)
						{
							int num3;
							switch (num2)
							{
							case 0:
							{
								int count;
								if (num3 >= count)
								{
									num2 = 4;
									continue;
								}
								sprᡣ sprᡣ = this.ᜃ[num3] as sprᡣ;
								num2 = 8;
								continue;
							}
							case 1:
								return num;
							case 2:
							{
								if (!this.ᜄ)
								{
									if (true)
									{
									}
									num2 = 13;
									continue;
								}
								num3 = 0;
								int count = this.ᜃ.Count;
								num2 = 7;
								continue;
							}
							case 3:
								goto IL_0181;
							case 4:
								return num;
							case 5:
								goto IL_012E;
							case 6:
								goto IL_00CE;
							case 7:
								goto IL_012E;
							case 8:
							{
								sprᡣ sprᡣ;
								if (sprᡣ != null)
								{
									num2 = 9;
									continue;
								}
								goto IL_00CE;
							}
							case 9:
							{
								sprᡣ sprᡣ;
								num += (int)sprᡣ.ᜌ();
								num2 = 6;
								continue;
							}
							case 10:
							{
								int num4;
								int count2;
								if (num4 >= count2)
								{
									num2 = 11;
									continue;
								}
								num += this[num4].ShapesCount;
								num4++;
								num2 = 3;
								continue;
							}
							case 11:
								goto IL_0173;
							case 12:
								goto IL_0181;
							case 13:
							{
								int num4 = 0;
								int count2 = base.Count;
								num2 = 12;
								continue;
							}
							}
							break;
							IL_00CE:
							num3++;
							num2 = 5;
							continue;
							IL_012E:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								IL_0173:
								num2 = 1;
								continue;
							default:
								if (false)
								{
								}
								num2 = 0;
								continue;
							}
							IL_0181:
							num2 = 10;
						}
					}
					return num;
				}
				}
			}
		}

		// Token: 0x060003D2 RID: 978 RVA: 0x00022AD4 File Offset: 0x00021AD4
		internal new void ᜀ(XlsDataValidationCollection A_0, int A_1, int A_2, int A_3, int A_4, int A_5, int A_6)
		{
			if (true)
			{
			}
			switch (0)
			{
			default:
			{
				int num = A_3 - A_1;
				int num2 = A_4 - A_2;
				this.ᜀ();
				A_0.ᜀ();
				using (Dictionary<sprᡣ, XlsValidation>.Enumerator enumerator = A_0.ᜂ.GetEnumerator())
				{
					int num3 = 1;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_00EA;
						case 2:
							if (!enumerator.MoveNext())
							{
								num3 = 4;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00DC;
							default:
							{
								if (false)
								{
								}
								KeyValuePair<sprᡣ, XlsValidation> keyValuePair = enumerator.Current;
								XlsValidation value = keyValuePair.Value;
								XlsValidation xlsValidation = value.ᜀ(this, A_1, A_2, num, num2, A_5, A_6);
								this.Add(xlsValidation);
								num3 = 3;
								continue;
							}
							}
							break;
						case 4:
							goto IL_00DC;
						}
						IL_00BE:
						num3 = 2;
						continue;
						goto IL_00BE;
						IL_00DC:
						num3 = 0;
					}
					IL_00EA:;
				}
				return;
			}
			}
		}

		// Token: 0x060003D3 RID: 979 RVA: 0x00022BEC File Offset: 0x00021BEC
		private new void ᜀ()
		{
			int num = 2;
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
					switch (num)
					{
					case 0:
						return;
					case 1:
					{
						if (true)
						{
						}
						int num2 = 0;
						this.ᜀ(this.ᜃ, ref num2, this.ᜃ.Count);
						num = 0;
						continue;
					}
					}
					break;
				}
				if (!this.ᜄ)
				{
					break;
				}
				num = 1;
			}
		}

		// Token: 0x040000A0 RID: 160
		private new spr\u22CB ᜀ;

		// Token: 0x040000A1 RID: 161
		private new XlsDataValidationTable ᜁ;

		// Token: 0x040000A2 RID: 162
		private new Dictionary<sprᡣ, XlsValidation> ᜂ = new Dictionary<sprᡣ, XlsValidation>();

		// Token: 0x040000A3 RID: 163
		private List<BiffRecordRaw> ᜃ;

		// Token: 0x040000A4 RID: 164
		private byte \u25D8\u00A5\u009B\u0086;

		// Token: 0x040000A5 RID: 165
		private bool ᜄ;
	}
}
