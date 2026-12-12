using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000365 RID: 869
	public class Table_gasp : OpenTypeTable
	{
		// Token: 0x06001471 RID: 5233 RVA: 0x001042C4 File Offset: 0x001032C4
		public Table_gasp(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001472 RID: 5234 RVA: 0x001042DC File Offset: 0x001032DC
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
						goto IL_0070;
					case 1:
						goto IL_005A;
					}
					if (this.m_cache == null)
					{
						num = 1;
						continue;
					}
					goto IL_0072;
				}
				IL_005A:
				this.m_cache = new Table_gasp.gasp_cache(this);
				num = 0;
			}
			IL_0070:
			IL_0072:
			return this.m_cache;
		}

		// Token: 0x06001473 RID: 5235 RVA: 0x00104364 File Offset: 0x00103364
		private ushort ᜀ(ushort A_0)
		{
			Table_gasp.GaspRange gaspRange;
			for (;;)
			{
				uint num = 0U;
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0095;
					case 1:
						goto IL_0093;
					case 2:
						goto IL_00B4;
					case 3:
						goto IL_0095;
					case 4:
						if (num >= (uint)this.numRanges)
						{
							num2 = 2;
							continue;
						}
						gaspRange = this.GetGaspRange(num);
						num2 = 5;
						continue;
					case 5:
						if (A_0 <= gaspRange.rangeMaxPPEM)
						{
							num2 = 1;
							continue;
						}
						num += 1U;
						if (true)
						{
						}
						num2 = 3;
						continue;
					}
					break;
					IL_0095:
					num2 = 4;
				}
			}
			IL_0093:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				return 0;
			default:
				if (false)
				{
				}
				return gaspRange.rangeGaspBehavior;
			}
			IL_00B4:
			return 0;
		}

		// Token: 0x06001474 RID: 5236 RVA: 0x00104428 File Offset: 0x00103428
		public Table_gasp.GaspRange GetGaspRange(uint i)
		{
			Table_gasp.GaspRange gaspRange;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return gaspRange;
				default:
				{
					if (false)
					{
					}
					gaspRange = null;
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (i < (uint)this.numRanges)
							{
								num = 1;
								continue;
							}
							return gaspRange;
						case 1:
							gaspRange = new Table_gasp.GaspRange
							{
								rangeMaxPPEM = this.m_bufTable.GetUshort(4U + i * 4U),
								rangeGaspBehavior = this.m_bufTable.GetUshort(4U + i * 4U + 2U)
							};
							if (true)
							{
							}
							num = 2;
							continue;
						case 2:
							return gaspRange;
						}
						break;
					}
					break;
				}
				}
			}
			return gaspRange;
		}

		// Token: 0x170006C3 RID: 1731
		// (get) Token: 0x06001475 RID: 5237 RVA: 0x001044D8 File Offset: 0x001034D8
		public ushort numRanges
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
				return this.m_bufTable.GetUshort(2U);
			}
		}

		// Token: 0x170006C4 RID: 1732
		// (get) Token: 0x06001476 RID: 5238 RVA: 0x00104520 File Offset: 0x00103520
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

		// Token: 0x02000366 RID: 870
		public enum FieldOffsets
		{
			// Token: 0x0400141C RID: 5148
			gaspRange = 4,
			// Token: 0x0400141D RID: 5149
			numRanges = 2,
			// Token: 0x0400141E RID: 5150
			version = 0
		}

		// Token: 0x02000367 RID: 871
		public class gasp_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001477 RID: 5239 RVA: 0x00104568 File Offset: 0x00103568
			public gasp_cache(Table_gasp OwnerTable)
			{
				this.m_version = OwnerTable.version;
				this.m_numRanges = OwnerTable.numRanges;
				this.m_GaspRange = new ArrayList((int)this.m_numRanges);
				for (ushort num = 0; num < this.m_numRanges; num += 1)
				{
					this.m_GaspRange.Add(OwnerTable.GetGaspRange((uint)num));
				}
			}

			// Token: 0x06001478 RID: 5240 RVA: 0x001045D0 File Offset: 0x001035D0
			public bool addGaspRange(Table_gasp.GaspRange gaspRange)
			{
				bool flag;
				ushort num;
				for (;;)
				{
					flag = true;
					num = 0;
					int num2 = 5;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return false;
						case 1:
							num2 = 3;
							continue;
						case 2:
							if (num >= this.m_numRanges)
							{
								num2 = 6;
								continue;
							}
							num2 = 9;
							continue;
						case 3:
							if (gaspRange.rangeMaxPPEM < ((Table_gasp.GaspRange)this.m_GaspRange[(int)(num + 1)]).rangeMaxPPEM)
							{
								num2 = 7;
								continue;
							}
							return false;
						case 4:
							if (gaspRange.rangeMaxPPEM > ((Table_gasp.GaspRange)this.m_GaspRange[(int)num]).rangeMaxPPEM)
							{
								num2 = 10;
								continue;
							}
							num += 1;
							num2 = 11;
							continue;
						case 5:
							goto IL_0103;
						case 6:
							return flag;
						case 7:
							goto IL_007B;
						case 8:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_007B;
							default:
								if (false)
								{
								}
								if (num != this.m_numRanges - 1)
								{
									num2 = 1;
									continue;
								}
								goto IL_00DC;
							}
							break;
						case 9:
							if (gaspRange.rangeMaxPPEM == ((Table_gasp.GaspRange)this.m_GaspRange[(int)num]).rangeMaxPPEM)
							{
								num2 = 0;
								continue;
							}
							num2 = 4;
							continue;
						case 10:
							num2 = 8;
							continue;
						case 11:
							goto IL_0103;
						}
						break;
						IL_0103:
						num2 = 2;
					}
				}
				return false;
				IL_007B:
				if (true)
				{
				}
				IL_00DC:
				this.m_GaspRange.Insert((int)(num + 1), gaspRange);
				this.m_numRanges += 1;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x06001479 RID: 5241 RVA: 0x00104780 File Offset: 0x00103780
			public bool addGaspRange(ushort nRangeMaxPPEM, ushort nRangeGaspBehavior)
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
				Table_gasp.GaspRange gaspRange = new Table_gasp.GaspRange
				{
					rangeMaxPPEM = nRangeMaxPPEM,
					rangeGaspBehavior = nRangeGaspBehavior
				};
				return this.addGaspRange(gaspRange);
			}

			// Token: 0x0600147A RID: 5242 RVA: 0x001047D8 File Offset: 0x001037D8
			public override OpenTypeTable GenerateTable()
			{
				int num = 1;
				MBOBuffer mbobuffer;
				for (;;)
				{
					mbobuffer = new MBOBuffer((uint)(4 + this.m_numRanges * 4));
					mbobuffer.SetUshort(this.m_version, 0U);
					mbobuffer.SetUshort(this.m_numRanges, 2U);
					ushort num2 = 0;
					int num3 = 3;
					for (;;)
					{
						switch (num3)
						{
						case 0:
							if (num2 >= this.m_numRanges)
							{
								num3 = 1;
								continue;
							}
							if (true)
							{
							}
							mbobuffer.SetUshort(((Table_gasp.GaspRange)this.m_GaspRange[(int)num2]).rangeMaxPPEM, (uint)(4 + num2 * 4));
							mbobuffer.SetUshort(((Table_gasp.GaspRange)this.m_GaspRange[(int)num2]).rangeGaspBehavior, (uint)(4 + num2 * 4 + 2));
							num2 += 1;
							num3 = 2;
							continue;
						case 1:
							goto IL_008F;
						case 2:
							goto IL_0073;
						case 3:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008F;
							default:
								if (false)
								{
								}
								goto IL_0073;
							}
							break;
						}
						break;
						IL_0073:
						num3 = 0;
					}
				}
				IL_008F:
				return new Table_gasp(PdfNamedAction.b("\u187e\ue080\uf082\uf584", num), mbobuffer);
			}

			// Token: 0x0600147B RID: 5243 RVA: 0x001048F8 File Offset: 0x001038F8
			public Table_gasp.GaspRange GetGaspRange(ushort nIndex)
			{
				Table_gasp.GaspRange gaspRange;
				for (;;)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return gaspRange;
					default:
					{
						if (false)
						{
						}
						gaspRange = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (nIndex < this.m_numRanges)
								{
									num = 1;
									continue;
								}
								return gaspRange;
							case 1:
								gaspRange = new Table_gasp.GaspRange
								{
									rangeMaxPPEM = ((Table_gasp.GaspRange)this.m_GaspRange[(int)nIndex]).rangeMaxPPEM,
									rangeGaspBehavior = ((Table_gasp.GaspRange)this.m_GaspRange[(int)nIndex]).rangeGaspBehavior
								};
								if (true)
								{
								}
								num = 2;
								continue;
							case 2:
								return gaspRange;
							}
							break;
						}
						break;
					}
					}
				}
				return gaspRange;
			}

			// Token: 0x0600147C RID: 5244 RVA: 0x001049B4 File Offset: 0x001039B4
			public bool removeGaspRange(ushort nIndex)
			{
				int num = 13;
				bool flag;
				for (;;)
				{
					flag = true;
					if (nIndex > this.m_numRanges)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_004C;
					}
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\udf8aﾌ\ue68e\uf490\uf792떔\ue396\uf698뮚\uee9c爵햠莢쒤螦캨쪪\udeac\udfae\ue3b0튲\udbb4킶\udcb8鮺즼ힾꃀ럂\ue5c4ꏆꛈ껊뻌ꇎ\uf6d0\ua7d2\uf5d4닖ꇘ닚껜ꯞ쿠", num));
				IL_004C:
				if (true)
				{
				}
				if (false)
				{
				}
				this.m_GaspRange.RemoveAt((int)nIndex);
				this.m_numRanges -= 1;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x0600147D RID: 5245 RVA: 0x00104A40 File Offset: 0x00103A40
			public bool setGaspRange(ushort nIndex, ushort nRangeMaxPPEM, ushort nRangeGaspBehavior)
			{
				int num = 8;
				bool flag;
				for (;;)
				{
					flag = true;
					if (nIndex > this.m_numRanges)
					{
						break;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0054;
					}
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("튅慎\ue389\ue98b\uea8d낏\ue691ﮓ뚕\ueb97ﾙ\ue89b뺝솟芡쎣장\udba7\udaa9ﺫ쾭\udeaf햱톳隵첷특\uddbb쪽\ue0bfꛁꯃꏅ믇\ua4c9\uebcb뫍\uf0cf럑곓뿕ꯗ껙\uf2db", num));
				IL_0054:
				if (false)
				{
				}
				((Table_gasp.GaspRange)this.m_GaspRange[(int)nIndex]).rangeMaxPPEM = nRangeMaxPPEM;
				((Table_gasp.GaspRange)this.m_GaspRange[(int)nIndex]).rangeGaspBehavior = nRangeGaspBehavior;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x170006C5 RID: 1733
			// (get) Token: 0x0600147E RID: 5246 RVA: 0x00104AE0 File Offset: 0x00103AE0
			public ushort numRanges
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
					return this.m_numRanges;
				}
			}

			// Token: 0x170006C6 RID: 1734
			// (get) Token: 0x0600147F RID: 5247 RVA: 0x00104B24 File Offset: 0x00103B24
			// (set) Token: 0x06001480 RID: 5248 RVA: 0x00104B68 File Offset: 0x00103B68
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

			// Token: 0x0400141F RID: 5151
			private float \u2593\u009C\u00A0\u0093;

			// Token: 0x04001420 RID: 5152
			protected ArrayList m_GaspRange;

			// Token: 0x04001421 RID: 5153
			protected ushort m_numRanges;

			// Token: 0x04001422 RID: 5154
			private long[] \u2460\u00AB\u00A7\u0090;

			// Token: 0x04001423 RID: 5155
			private long[] \u25D9\u0095\u008C\u00AB;

			// Token: 0x04001424 RID: 5156
			protected ushort m_version;
		}

		// Token: 0x02000368 RID: 872
		public class GaspRange
		{
			// Token: 0x04001425 RID: 5157
			public ushort rangeGaspBehavior;

			// Token: 0x04001426 RID: 5158
			public ushort rangeMaxPPEM;

			// Token: 0x02000369 RID: 873
			public enum flags
			{
				// Token: 0x04001428 RID: 5160
				GASP_DOGRAY = 2,
				// Token: 0x04001429 RID: 5161
				GASP_GRIDFIT = 1
			}
		}
	}
}
