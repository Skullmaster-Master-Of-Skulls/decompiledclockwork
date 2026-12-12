using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x0200035B RID: 859
	public class Table_kern : OpenTypeTable
	{
		// Token: 0x0600144A RID: 5194 RVA: 0x00103164 File Offset: 0x00102164
		public Table_kern(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x0600144B RID: 5195 RVA: 0x0010317C File Offset: 0x0010217C
		public override OpenTypeTable.DataCache GetCache()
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
					if (true)
					{
					}
					if (false)
					{
					}
					switch (num)
					{
					case 0:
						this.m_cache = new Table_kern.kern_cache(this);
						goto IL_0068;
					case 1:
						goto IL_0070;
					}
					if (this.m_cache == null)
					{
						num = 0;
						continue;
					}
					goto IL_0072;
				}
				IL_0068:
				num = 1;
			}
			IL_0070:
			IL_0072:
			return this.m_cache;
		}

		// Token: 0x0600144C RID: 5196 RVA: 0x00103204 File Offset: 0x00102204
		public Table_kern.SubTable GetSubTable(uint i)
		{
			for (;;)
			{
				Table_kern.SubTableHeader subTableHeader = this.GetSubTableHeader(i);
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0076;
					case 1:
						goto IL_00A9;
					case 2:
						num = 3;
						continue;
					case 3:
						if (subTableHeader.GetFormat() == 0)
						{
							num = 1;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002C;
						default:
							if (false)
							{
							}
							subTableHeader.GetFormat();
							num = 0;
							continue;
						}
						break;
					case 4:
						goto IL_002C;
					}
					break;
					IL_002C:
					if (subTableHeader == null)
					{
						goto IL_00AB;
					}
					if (true)
					{
					}
					num = 2;
				}
			}
			IL_0076:
			goto IL_00AB;
			IL_00A9:
			return new Table_kern.SubTableFormat0(this.ᜀ(i), this.m_bufTable);
			IL_00AB:
			return null;
		}

		// Token: 0x0600144D RID: 5197 RVA: 0x001032C0 File Offset: 0x001022C0
		public Table_kern.SubTableHeader GetSubTableHeader(uint i)
		{
			Table_kern.SubTableHeader subTableHeader;
			for (;;)
			{
				subTableHeader = null;
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return subTableHeader;
					case 1:
					{
						if (true)
						{
						}
						uint num2;
						if (num2 + 6U <= this.m_bufTable.GetLength())
						{
							num = 4;
							continue;
						}
						return subTableHeader;
					}
					case 2:
						goto IL_0026;
					case 3:
					{
						uint num2 = this.ᜀ(i);
						num = 1;
						continue;
					}
					case 4:
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0026;
						}
						if (false)
						{
						}
						uint num2;
						subTableHeader = new Table_kern.SubTableHeader(num2, this.m_bufTable);
						num = 0;
						continue;
					}
					}
					break;
					IL_0026:
					if (i >= (uint)this.nTables)
					{
						return subTableHeader;
					}
					num = 3;
				}
			}
			return subTableHeader;
		}

		// Token: 0x0600144E RID: 5198 RVA: 0x00103380 File Offset: 0x00102380
		private uint ᜀ(uint A_0)
		{
			uint num;
			for (;;)
			{
				num = 4U;
				uint num2 = 0U;
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (num2 >= A_0)
						{
							num3 = 2;
							continue;
						}
						num += (uint)this.m_bufTable.GetUshort(num + 2U);
						num2 += 1U;
						goto IL_006D;
					case 1:
						goto IL_0026;
					case 2:
						return num;
					case 3:
						goto IL_0026;
					}
					break;
					IL_0026:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						IL_006D:
						if (true)
						{
						}
						num3 = 1;
						break;
					default:
						if (false)
						{
						}
						num3 = 0;
						break;
					}
				}
			}
			return num;
		}

		// Token: 0x170006B5 RID: 1717
		// (get) Token: 0x0600144F RID: 5199 RVA: 0x00103418 File Offset: 0x00102418
		public ushort nTables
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
				return this.m_bufTable.GetUshort(2U);
			}
		}

		// Token: 0x170006B6 RID: 1718
		// (get) Token: 0x06001450 RID: 5200 RVA: 0x00103460 File Offset: 0x00102460
		public ushort version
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
				return this.m_bufTable.GetUshort(0U);
			}
		}

		// Token: 0x0200035C RID: 860
		public enum FieldOffsets
		{
			// Token: 0x04001402 RID: 5122
			FirstSubTableHeader = 4,
			// Token: 0x04001403 RID: 5123
			nTables = 2,
			// Token: 0x04001404 RID: 5124
			version = 0
		}

		// Token: 0x0200035D RID: 861
		public class kern_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001451 RID: 5201 RVA: 0x001034A8 File Offset: 0x001024A8
			public kern_cache(Table_kern OwnerTable)
			{
				this.m_version = OwnerTable.version;
				this.m_nTables = 0;
				ushort nTables = OwnerTable.nTables;
				this.ᜀ = new ArrayList((int)this.m_nTables);
				for (ushort num = 0; num < nTables; num += 1)
				{
					Table_kern.SubTable subTable = OwnerTable.GetSubTable((uint)num);
					if (subTable != null && subTable.GetFormat() == 0)
					{
						this.ᜀ.Add(subTable);
						this.m_nTables += 1;
					}
				}
			}

			// Token: 0x06001452 RID: 5202 RVA: 0x0010352C File Offset: 0x0010252C
			public bool addSubTable(ushort nIndex, Table_kern.SubTable st)
			{
				int num = 4;
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006A:
					num2 = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_004F;
				}
				for (;;)
				{
					IL_0031:
					switch (num2)
					{
					case 0:
						goto IL_008C;
					case 1:
						if (st == null)
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 2:
						goto IL_0072;
					case 3:
						goto IL_00DB;
					case 4:
						if (nIndex > this.m_nTables)
						{
							goto IL_006A;
						}
						num2 = 1;
						continue;
					case 5:
						if (!(st is Table_kern.SubTableFormat0))
						{
							num2 = 0;
							continue;
						}
						goto IL_00DD;
					}
					goto IL_004F;
				}
				IL_0072:
				bool flag = false;
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쮁\uea83\ue285\ued87\uf289겋\ue78d\ue38f늑\uf393\ue495ﶗﮙ\ue89bﮝ튟芡킣캥즧쒩貫삭얯\udfb1횳펵쪷骹펻\ud8bd\ue0bf뛁ꗃ꓅\ua4c7꿉뿋\ue0cd", num));
				IL_008C:
				flag = false;
				throw new ArgumentException(PdfNamedAction.b("횁\uec83\ue385ꢇ\ud989曆\uec8d쒏\uf391\uf693歹ﶗ몙\uea9bﾝ튟쮡얣쒥쒧쾩貫삭햯ힱ킳억颷캹펻麽鎿럁ꛃ鋅꧇\ua8c9ꃋꯍ雏뷑ꛓ믕맗껙\uecdb\uf0dd", num));
				IL_00DB:
				flag = false;
				throw new ArgumentNullException();
				IL_00DD:
				this.ᜀ.Insert((int)nIndex, st);
				this.m_nTables += 1;
				this.m_bDirty = true;
				return flag;
				IL_004F:
				if (true)
				{
				}
				flag = true;
				num2 = 4;
				goto IL_0031;
			}

			// Token: 0x06001453 RID: 5203 RVA: 0x0010363C File Offset: 0x0010263C
			public override OpenTypeTable GenerateTable()
			{
				int num = 7;
				switch (0)
				{
				default:
				{
					MBOBuffer mbobuffer;
					for (;;)
					{
						uint num2 = 0U;
						ushort num3 = 0;
						ushort num4 = 0;
						short num5 = 0;
						ushort num6 = 0;
						int num7 = 6;
						for (;;)
						{
							int num9;
							switch (num7)
							{
							case 0:
								goto IL_0069;
							case 1:
								goto IL_0155;
							case 2:
							{
								mbobuffer = new MBOBuffer(4U + num2);
								mbobuffer.SetUshort(this.m_version, 0U);
								mbobuffer.SetUshort(this.m_nTables, 2U);
								uint num8 = 4U;
								num9 = 0;
								num7 = 7;
								continue;
							}
							case 3:
								goto IL_0069;
							case 4:
							{
								int num10;
								if (num10 >= (int)((Table_kern.SubTableFormat0)this.ᜀ[num9]).nPairs)
								{
									num7 = 9;
									continue;
								}
								((Table_kern.SubTableFormat0)this.ᜀ[num9]).GetKerningPairAndValue(num10, ref num3, ref num4, ref num5);
								uint num8;
								mbobuffer.SetUshort(num3, num8);
								num8 += 2U;
								mbobuffer.SetUshort(num4, num8);
								num8 += 2U;
								mbobuffer.SetShort(num5, num8);
								num8 += 2U;
								num10++;
								if (true)
								{
								}
								num7 = 3;
								continue;
							}
							case 5:
								goto IL_0130;
							case 6:
								goto IL_0109;
							case 7:
								goto IL_0130;
							case 8:
								goto IL_013C;
							case 9:
								num9++;
								num7 = 5;
								continue;
							case 10:
								if (num6 >= this.m_nTables)
								{
									num7 = 2;
									continue;
								}
								num2 += (uint)((Table_kern.SubTableFormat0)this.ᜀ[(int)num6]).CalculatedLength();
								num6 += 1;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_013C;
								default:
									if (false)
									{
									}
									num7 = 11;
									continue;
								}
								break;
							case 11:
								goto IL_0109;
							}
							break;
							IL_0069:
							num7 = 4;
							continue;
							IL_0109:
							num7 = 10;
							continue;
							IL_0130:
							num7 = 8;
							continue;
							IL_013C:
							if (num9 >= (int)this.m_nTables)
							{
								num7 = 1;
							}
							else
							{
								uint num8;
								mbobuffer.SetUshort(((Table_kern.SubTableFormat0)this.ᜀ[num9]).version, num8);
								num8 += 2U;
								mbobuffer.SetUshort(((Table_kern.SubTableFormat0)this.ᜀ[num9]).length, num8);
								num8 += 2U;
								mbobuffer.SetUshort(((Table_kern.SubTableFormat0)this.ᜀ[num9]).coverage, num8);
								num8 += 2U;
								mbobuffer.SetUshort(((Table_kern.SubTableFormat0)this.ᜀ[num9]).nPairs, num8);
								num8 += 2U;
								mbobuffer.SetUshort(((Table_kern.SubTableFormat0)this.ᜀ[num9]).searchRange, num8);
								num8 += 2U;
								mbobuffer.SetUshort(((Table_kern.SubTableFormat0)this.ᜀ[num9]).entrySelector, num8);
								num8 += 2U;
								mbobuffer.SetUshort(((Table_kern.SubTableFormat0)this.ᜀ[num9]).rangeShift, num8);
								num8 += 2U;
								int num10 = 0;
								num7 = 0;
							}
						}
					}
					IL_0155:
					return new Table_kern(PdfNamedAction.b("\uee84\ue286ﮈ\ue58a", num), mbobuffer);
				}
				}
			}

			// Token: 0x06001454 RID: 5204 RVA: 0x00103988 File Offset: 0x00102988
			public Table_kern.SubTable getSubTable(ushort nIndex)
			{
				int num = 3;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (nIndex < this.m_nTables)
					{
						return (Table_kern.SubTable)this.ᜀ[(int)nIndex];
					}
					break;
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("좀\ued82\ue184\ue286\uf188ꮊ\ue48cﲎ놐\uf492\ue794\uf296\uf898\uef9a\uf89c\ued9e膠힢춤욦잨讪쎬\udaae\udcb0톲킴얶馸풺\udbbc龾뗀ꋂꟄꯆ곈룊\ue3cc", num));
			}

			// Token: 0x06001455 RID: 5205 RVA: 0x001039FC File Offset: 0x001029FC
			public bool removeSubTable(ushort nIndex)
			{
				int num = 19;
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
					bool flag = true;
					if (nIndex < this.m_nTables)
					{
						this.ᜀ.RemoveAt((int)nIndex);
						this.m_nTables -= 1;
						this.m_bDirty = true;
						return flag;
					}
					break;
				}
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ud890ﶒ\uf194\uf296\ue198뮚\uf49c\uec9e膠쒢\ud7a4슦좨\udfaa좬\uddae醰잲\uddb4횶ힸ鮺펼쪾곀ꇂꃄ뗆\ue9c8\ua4caꯌ\uefceꗐ닒럔믖볘\ua8da\uf3dc", num));
			}

			// Token: 0x06001456 RID: 5206 RVA: 0x00103A88 File Offset: 0x00102A88
			public bool setSubTable(ushort nIndex, Table_kern.SubTable st)
			{
				int num = 12;
				bool flag;
				for (;;)
				{
					flag = true;
					int num2 = 2;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_00DE;
						case 1:
							if (st == null)
							{
								num2 = 0;
								continue;
							}
							goto IL_0053;
						case 2:
							if (nIndex >= this.m_nTables)
							{
								num2 = 3;
								continue;
							}
							num2 = 1;
							continue;
						case 3:
							goto IL_0051;
						case 4:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0053;
							default:
								goto IL_0081;
							}
							break;
						case 5:
							if (!(st is Table_kern.SubTableFormat0))
							{
								num2 = 4;
								continue;
							}
							goto IL_00E0;
						}
						break;
						IL_0053:
						num2 = 5;
					}
				}
				IL_0051:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("쎉\ue28b\uea8d\uf58f\uea91뒓ﾕ\ueb97몙ﮛ\uec9d얟쎡킣쎥\udaa7誩\ud8ab욭톯\udcb1钳\ud8b5춷ힹ\udebb\udbbd늿\ue2c1ꯃꃅ\ue8c7뻉귋곍볏럑ꟓ\uf8d5", num));
				IL_0081:
				if (false)
				{
				}
				throw new ArgumentException(PdfNamedAction.b("\ude89\ue48b\ueb8d낏솑\ue193\uf495첗ﮙﺛ\uf29d얟芡튣장\udaa7쎩춫청\udcafힱ钳\ud8b5\uddb7\udfb9\ud8bb춽\ue0bf뛁ꯃ\ue6c5鯇뿉껋髍뇏냑룓돕黗뗙껛돝臟雡퓣죥", num));
				IL_00DE:
				if (true)
				{
				}
				throw new ArgumentNullException();
				IL_00E0:
				this.ᜀ[(int)nIndex] = st;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x170006B7 RID: 1719
			// (get) Token: 0x06001457 RID: 5207 RVA: 0x00103B8C File Offset: 0x00102B8C
			public ushort nTables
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
					return this.m_nTables;
				}
			}

			// Token: 0x170006B8 RID: 1720
			// (get) Token: 0x06001458 RID: 5208 RVA: 0x00103BD0 File Offset: 0x00102BD0
			// (set) Token: 0x06001459 RID: 5209 RVA: 0x00103C14 File Offset: 0x00102C14
			public ushort version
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
					return this.m_version;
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
					this.m_version = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04001405 RID: 5125
			protected ushort m_nTables;

			// Token: 0x04001406 RID: 5126
			private float[] \u2593\u00A4\u009E\u00AB;

			// Token: 0x04001407 RID: 5127
			private ArrayList ᜀ;

			// Token: 0x04001408 RID: 5128
			protected ushort m_version;
		}

		// Token: 0x0200035E RID: 862
		public class SubTable
		{
			// Token: 0x0600145A RID: 5210 RVA: 0x00103C60 File Offset: 0x00102C60
			public SubTable(uint offset, MBOBuffer bufTable)
			{
				this.m_offsetSubTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600145B RID: 5211 RVA: 0x00103C84 File Offset: 0x00102C84
			public virtual ushort CalculatedLength()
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
				return this.length;
			}

			// Token: 0x0600145C RID: 5212 RVA: 0x00103CC8 File Offset: 0x00102CC8
			public ushort GetFormat()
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
				return (ushort)(this.coverage >> 8);
			}

			// Token: 0x170006B9 RID: 1721
			// (get) Token: 0x0600145D RID: 5213 RVA: 0x00103D0C File Offset: 0x00102D0C
			public ushort coverage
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
					return this.m_bufTable.GetUshort(this.m_offsetSubTable + 4U);
				}
			}

			// Token: 0x170006BA RID: 1722
			// (get) Token: 0x0600145E RID: 5214 RVA: 0x00103D5C File Offset: 0x00102D5C
			public ushort length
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
					return this.m_bufTable.GetUshort(this.m_offsetSubTable + 2U);
				}
			}

			// Token: 0x170006BB RID: 1723
			// (get) Token: 0x0600145F RID: 5215 RVA: 0x00103DAC File Offset: 0x00102DAC
			public ushort version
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
					return this.m_bufTable.GetUshort(this.m_offsetSubTable);
				}
			}

			// Token: 0x04001409 RID: 5129
			protected MBOBuffer m_bufTable;

			// Token: 0x0400140A RID: 5130
			protected uint m_offsetSubTable;

			// Token: 0x0200035F RID: 863
			public enum HeaderFieldOffsets
			{
				// Token: 0x0400140C RID: 5132
				coverage = 4,
				// Token: 0x0400140D RID: 5133
				length = 2,
				// Token: 0x0400140E RID: 5134
				version = 0
			}
		}

		// Token: 0x02000360 RID: 864
		public class SubTableFormat0 : Table_kern.SubTable
		{
			// Token: 0x06001460 RID: 5216 RVA: 0x00103DF8 File Offset: 0x00102DF8
			public SubTableFormat0(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
			}

			// Token: 0x06001461 RID: 5217 RVA: 0x00103E10 File Offset: 0x00102E10
			public override ushort CalculatedLength()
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
				return 14 + this.nPairs * 6;
			}

			// Token: 0x06001462 RID: 5218 RVA: 0x00103E58 File Offset: 0x00102E58
			public void GetKerningPairAndValue(int iPair, ref ushort left, ref ushort right, ref short kernvalue)
			{
				int num = 2;
				while (iPair < (int)this.nPairs)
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
						uint num2 = this.m_offsetSubTable + 14U + (uint)(iPair * 6);
						left = this.m_bufTable.GetUshort(num2);
						right = this.m_bufTable.GetUshort(num2 + 2U);
						kernvalue = this.m_bufTable.GetShort(num2 + 4U);
						return;
					}
					}
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue97f튁\ue583\uef85慎", num));
			}

			// Token: 0x170006BC RID: 1724
			// (get) Token: 0x06001463 RID: 5219 RVA: 0x00103EF8 File Offset: 0x00102EF8
			public ushort entrySelector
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
					return this.m_bufTable.GetUshort(this.m_offsetSubTable + 10U);
				}
			}

			// Token: 0x170006BD RID: 1725
			// (get) Token: 0x06001464 RID: 5220 RVA: 0x00103F48 File Offset: 0x00102F48
			public ushort nPairs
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
					return this.m_bufTable.GetUshort(this.m_offsetSubTable + 6U);
				}
			}

			// Token: 0x170006BE RID: 1726
			// (get) Token: 0x06001465 RID: 5221 RVA: 0x00103F98 File Offset: 0x00102F98
			public ushort rangeShift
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
					return this.m_bufTable.GetUshort(this.m_offsetSubTable + 12U);
				}
			}

			// Token: 0x170006BF RID: 1727
			// (get) Token: 0x06001466 RID: 5222 RVA: 0x00103FE8 File Offset: 0x00102FE8
			public ushort searchRange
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
					return this.m_bufTable.GetUshort(this.m_offsetSubTable + 8U);
				}
			}

			// Token: 0x02000361 RID: 865
			public enum FieldOffsets
			{
				// Token: 0x04001410 RID: 5136
				entrySelector = 10,
				// Token: 0x04001411 RID: 5137
				FirstKernPair = 14,
				// Token: 0x04001412 RID: 5138
				nPairs = 6,
				// Token: 0x04001413 RID: 5139
				rangeShift = 12,
				// Token: 0x04001414 RID: 5140
				searchRange = 8
			}
		}

		// Token: 0x02000362 RID: 866
		public class SubTableFormat2 : Table_kern.SubTable
		{
			// Token: 0x06001467 RID: 5223 RVA: 0x00104038 File Offset: 0x00103038
			public SubTableFormat2(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
			}
		}

		// Token: 0x02000363 RID: 867
		public class SubTableHeader
		{
			// Token: 0x06001468 RID: 5224 RVA: 0x00104050 File Offset: 0x00103050
			public SubTableHeader(uint offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x06001469 RID: 5225 RVA: 0x00104074 File Offset: 0x00103074
			public bool GetCrossStreamBit()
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
				return (this.coverage & 4) == 4;
			}

			// Token: 0x0600146A RID: 5226 RVA: 0x001040BC File Offset: 0x001030BC
			public ushort GetFormat()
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
				return (ushort)(this.coverage >> 8);
			}

			// Token: 0x0600146B RID: 5227 RVA: 0x00104100 File Offset: 0x00103100
			public bool GetHorizontalBit()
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
				return (this.coverage & 1) == 1;
			}

			// Token: 0x0600146C RID: 5228 RVA: 0x00104148 File Offset: 0x00103148
			public bool GetMinimumBit()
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
				return (this.coverage & 2) == 2;
			}

			// Token: 0x0600146D RID: 5229 RVA: 0x00104190 File Offset: 0x00103190
			public bool GetOverrideBit()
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
				return (this.coverage & 8) == 8;
			}

			// Token: 0x170006C0 RID: 1728
			// (get) Token: 0x0600146E RID: 5230 RVA: 0x001041D8 File Offset: 0x001031D8
			public ushort coverage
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
					return this.ᜀ.GetUshort(this.ᜁ + 4U);
				}
			}

			// Token: 0x170006C1 RID: 1729
			// (get) Token: 0x0600146F RID: 5231 RVA: 0x00104228 File Offset: 0x00103228
			public ushort length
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
					return this.ᜀ.GetUshort(this.ᜁ + 2U);
				}
			}

			// Token: 0x170006C2 RID: 1730
			// (get) Token: 0x06001470 RID: 5232 RVA: 0x00104278 File Offset: 0x00103278
			public ushort version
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
					return this.ᜀ.GetUshort(this.ᜁ);
				}
			}

			// Token: 0x04001415 RID: 5141
			private MBOBuffer ᜀ;

			// Token: 0x04001416 RID: 5142
			private uint ᜁ;

			// Token: 0x02000364 RID: 868
			public enum FieldOffsets
			{
				// Token: 0x04001418 RID: 5144
				coverage = 4,
				// Token: 0x04001419 RID: 5145
				length = 2,
				// Token: 0x0400141A RID: 5146
				version = 0
			}
		}
	}
}
