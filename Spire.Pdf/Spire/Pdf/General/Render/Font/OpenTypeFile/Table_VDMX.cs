using System;
using System.Collections;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000279 RID: 633
	public class Table_VDMX : OpenTypeTable
	{
		// Token: 0x0600107F RID: 4223 RVA: 0x000E8814 File Offset: 0x000E7814
		public Table_VDMX(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001080 RID: 4224 RVA: 0x000E882C File Offset: 0x000E782C
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0070;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0068;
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
					this.m_cache = new Table_VDMX.VDMX_cache(this);
					goto IL_0068;
				}
				if (this.m_cache == null)
				{
					num = 2;
					continue;
				}
				break;
				IL_0068:
				num = 0;
			}
			IL_0070:
			return this.m_cache;
		}

		// Token: 0x06001081 RID: 4225 RVA: 0x000E88B4 File Offset: 0x000E78B4
		public Table_VDMX.Ratios GetRatioRange(uint i)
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
				if (i < (uint)this.numRatios)
				{
					uint num = 6U + i * 4U;
					return new Table_VDMX.Ratios((ushort)num, this.m_bufTable);
				}
				break;
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x000E8914 File Offset: 0x000E7914
		public Table_VDMX.Vdmx GetVdmxGroup(uint i)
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
				if (i < (uint)this.numRatios)
				{
					return new Table_VDMX.Vdmx(this.GetVdmxGroupOffset(i), this.m_bufTable);
				}
				break;
			}
			if (true)
			{
			}
			throw new ArgumentOutOfRangeException();
		}

		// Token: 0x06001083 RID: 4227 RVA: 0x000E8974 File Offset: 0x000E7974
		public ushort GetVdmxGroupOffset(uint i)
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
			ushort num = 6 + this.numRatios * 4;
			return this.m_bufTable.GetUshort((uint)num + i * 2U);
		}

		// Token: 0x17000559 RID: 1369
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x000E89CC File Offset: 0x000E79CC
		public ushort numRatios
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
				return this.m_bufTable.GetUshort(4U);
			}
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06001085 RID: 4229 RVA: 0x000E8A14 File Offset: 0x000E7A14
		public ushort numRecs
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

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06001086 RID: 4230 RVA: 0x000E8A5C File Offset: 0x000E7A5C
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

		// Token: 0x0200027A RID: 634
		public enum FieldOffsets
		{
			// Token: 0x040010D4 RID: 4308
			numRatios = 4,
			// Token: 0x040010D5 RID: 4309
			numRecs = 2,
			// Token: 0x040010D6 RID: 4310
			ratRange = 6,
			// Token: 0x040010D7 RID: 4311
			version = 0
		}

		// Token: 0x0200027B RID: 635
		public class Ratios
		{
			// Token: 0x06001087 RID: 4231 RVA: 0x000E8AA4 File Offset: 0x000E7AA4
			public Ratios(ushort offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x1700055C RID: 1372
			// (get) Token: 0x06001088 RID: 4232 RVA: 0x000E8AC8 File Offset: 0x000E7AC8
			public byte bCharSet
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
					return this.ᜀ.GetByte((uint)this.ᜁ);
				}
			}

			// Token: 0x1700055D RID: 1373
			// (get) Token: 0x06001089 RID: 4233 RVA: 0x000E8B14 File Offset: 0x000E7B14
			public byte xRatio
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
					return this.ᜀ.GetByte((uint)(this.ᜁ + 1));
				}
			}

			// Token: 0x1700055E RID: 1374
			// (get) Token: 0x0600108A RID: 4234 RVA: 0x000E8B64 File Offset: 0x000E7B64
			public byte yEndRatio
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
					return this.ᜀ.GetByte((uint)(this.ᜁ + 3));
				}
			}

			// Token: 0x1700055F RID: 1375
			// (get) Token: 0x0600108B RID: 4235 RVA: 0x000E8BB4 File Offset: 0x000E7BB4
			public byte yStartRatio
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
					return this.ᜀ.GetByte((uint)(this.ᜁ + 2));
				}
			}

			// Token: 0x040010D8 RID: 4312
			private MBOBuffer ᜀ;

			// Token: 0x040010D9 RID: 4313
			private ushort ᜁ;

			// Token: 0x0200027C RID: 636
			public enum FieldOffsets
			{
				// Token: 0x040010DB RID: 4315
				bCharSet,
				// Token: 0x040010DC RID: 4316
				xRatio,
				// Token: 0x040010DD RID: 4317
				yStartRatio,
				// Token: 0x040010DE RID: 4318
				yEndRatio
			}
		}

		// Token: 0x0200027D RID: 637
		public class Vdmx
		{
			// Token: 0x0600108C RID: 4236 RVA: 0x000E8C04 File Offset: 0x000E7C04
			public Vdmx(ushort offset, MBOBuffer bufTable)
			{
				this.ᜁ = offset;
				this.ᜀ = bufTable;
			}

			// Token: 0x0600108D RID: 4237 RVA: 0x000E8C28 File Offset: 0x000E7C28
			public Table_VDMX.Vdmx.vTable GetEntry(uint i)
			{
				if (i < (uint)this.recs)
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
						uint num = (uint)(this.ᜁ + 4) + i * 6U;
						return new Table_VDMX.Vdmx.vTable((ushort)num, this.ᜀ);
					}
					}
				}
				if (true)
				{
				}
				throw new ArgumentOutOfRangeException();
			}

			// Token: 0x17000560 RID: 1376
			// (get) Token: 0x0600108E RID: 4238 RVA: 0x000E8C90 File Offset: 0x000E7C90
			public byte endsz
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
					return this.ᜀ.GetByte((uint)(this.ᜁ + 3));
				}
			}

			// Token: 0x17000561 RID: 1377
			// (get) Token: 0x0600108F RID: 4239 RVA: 0x000E8CE0 File Offset: 0x000E7CE0
			public ushort recs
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
					return this.ᜀ.GetUshort((uint)this.ᜁ);
				}
			}

			// Token: 0x17000562 RID: 1378
			// (get) Token: 0x06001090 RID: 4240 RVA: 0x000E8D2C File Offset: 0x000E7D2C
			public byte startsz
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
					return this.ᜀ.GetByte((uint)(this.ᜁ + 2));
				}
			}

			// Token: 0x040010DF RID: 4319
			private MBOBuffer ᜀ;

			// Token: 0x040010E0 RID: 4320
			private ushort ᜁ;

			// Token: 0x0200027E RID: 638
			public enum FieldOffsets
			{
				// Token: 0x040010E2 RID: 4322
				endsz = 3,
				// Token: 0x040010E3 RID: 4323
				recs = 0,
				// Token: 0x040010E4 RID: 4324
				startsz = 2,
				// Token: 0x040010E5 RID: 4325
				vTable = 4
			}

			// Token: 0x0200027F RID: 639
			public class vTable
			{
				// Token: 0x06001091 RID: 4241 RVA: 0x000E8D7C File Offset: 0x000E7D7C
				public vTable(ushort offset, MBOBuffer bufTable)
				{
					this.ᜁ = offset;
					this.ᜀ = bufTable;
				}

				// Token: 0x17000563 RID: 1379
				// (get) Token: 0x06001092 RID: 4242 RVA: 0x000E8DA0 File Offset: 0x000E7DA0
				public short yMax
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
						return this.ᜀ.GetShort((uint)(this.ᜁ + 2));
					}
				}

				// Token: 0x17000564 RID: 1380
				// (get) Token: 0x06001093 RID: 4243 RVA: 0x000E8DF0 File Offset: 0x000E7DF0
				public short yMin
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
						return this.ᜀ.GetShort((uint)(this.ᜁ + 4));
					}
				}

				// Token: 0x17000565 RID: 1381
				// (get) Token: 0x06001094 RID: 4244 RVA: 0x000E8E40 File Offset: 0x000E7E40
				public ushort yPelHeight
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
						return this.ᜀ.GetUshort((uint)this.ᜁ);
					}
				}

				// Token: 0x040010E6 RID: 4326
				private MBOBuffer ᜀ;

				// Token: 0x040010E7 RID: 4327
				private ushort ᜁ;

				// Token: 0x02000280 RID: 640
				public enum FieldOffsets
				{
					// Token: 0x040010E9 RID: 4329
					yMax = 2,
					// Token: 0x040010EA RID: 4330
					yMin = 4,
					// Token: 0x040010EB RID: 4331
					yPelHeight = 0
				}
			}
		}

		// Token: 0x02000281 RID: 641
		public class VDMX_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06001095 RID: 4245 RVA: 0x000E8E8C File Offset: 0x000E7E8C
			public VDMX_cache(Table_VDMX OwnerTable)
			{
				this.m_version = OwnerTable.version;
				this.m_numRecs = OwnerTable.numRecs;
				this.m_numRatios = OwnerTable.numRatios;
				this.m_ratRange = new ArrayList((int)this.m_numRatios);
				this.m_groups = new ArrayList((int)this.m_numRecs);
				ushort[] array = new ushort[(int)this.m_numRecs];
				array[0] = 6 + this.m_numRatios * 4 + this.m_numRatios * 2;
				for (ushort num = 0; num < this.m_numRecs; num += 1)
				{
					Table_VDMX.VDMX_cache.VDMXGroupCache vdmxgroupCache = new Table_VDMX.VDMX_cache.VDMXGroupCache
					{
						recs = OwnerTable.GetVdmxGroup((uint)num).recs,
						startsz = OwnerTable.GetVdmxGroup((uint)num).startsz,
						endsz = OwnerTable.GetVdmxGroup((uint)num).endsz
					};
					for (ushort num2 = 0; num2 < vdmxgroupCache.recs; num2 += 1)
					{
						Table_VDMX.Vdmx.vTable entry = OwnerTable.GetVdmxGroup((uint)num).GetEntry((uint)num2);
						vdmxgroupCache.addVTableRecordCache(num2, entry.yPelHeight, entry.yMax, entry.yMin);
					}
					this.m_groups.Add(vdmxgroupCache);
					if (num < this.m_numRecs - 1)
					{
						array[(int)(num + 1)] = array[(int)num] + 4 + vdmxgroupCache.recs * 6;
					}
				}
				ushort num3 = 0;
				IL_0144:
				while (num3 < this.m_numRatios)
				{
					Table_VDMX.VDMX_cache.RatioCache ratioCache = new Table_VDMX.VDMX_cache.RatioCache
					{
						bCharSet = OwnerTable.GetRatioRange((uint)num3).bCharSet,
						xRatio = OwnerTable.GetRatioRange((uint)num3).xRatio,
						yStartRatio = OwnerTable.GetRatioRange((uint)num3).yStartRatio,
						yEndRatio = OwnerTable.GetRatioRange((uint)num3).yEndRatio
					};
					for (ushort num4 = 0; num4 < this.m_numRatios; num4 += 1)
					{
						if (array[(int)num4] == OwnerTable.GetVdmxGroupOffset((uint)num3))
						{
							ratioCache.VDMXGroupThisRatio = num4;
							IL_0184:
							this.m_ratRange.Add(ratioCache);
							num3 += 1;
							goto IL_0144;
						}
					}
					goto IL_0184;
				}
			}

			// Token: 0x06001096 RID: 4246 RVA: 0x000E90B4 File Offset: 0x000E80B4
			public bool addRatioRecord(ushort nIndex, byte bCharSet, byte xRatio, byte yStartRatio, byte yEndRatio, ushort VDMXGroupThisRatio)
			{
				int num = 9;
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
							goto IL_0044;
						case 1:
							goto IL_009F;
						case 2:
							if (true)
							{
							}
							if (nIndex > this.m_numRatios)
							{
								num2 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008A;
							default:
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 3:
							goto IL_008A;
						}
						break;
						IL_008A:
						if (VDMXGroupThisRatio < this.m_numRecs)
						{
							goto IL_00B7;
						}
						num2 = 1;
					}
				}
				IL_0044:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue986삈\ue58a\ue98c\uea8e\ue990뎒ﲔ\ue496릘ﲚ\uef9c爵삠힢삤햦覨\udfaa얬캮\udfb0鎲솴\udfb6\udcb8鮺펼쪾곀ꇂꃄ뗆\ue9c8\ua4caꯌ\uefce菐닒ꇔ뻖뛘ﯚ远뫞苠賢韤菦髨쯪웬쿮샰\uddf2", num));
				IL_009F:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("톆춈욊햌좎\ue390ﲒ\ue094\ue796춘\uf39a\uf49c\uec9e\uf3a0슢톤캦욨讪쒬\udcae醰풲잴튶\ud8b8쾺\ud8bc춾\ue1c0럂귄ꛆꟈ\uebca만\ua7ce듐\uf3d2믔ꋖ듘맚룜귞쇠賢菤쟦뿨꿪ꃬ럮퇰듲蟴飶賸诺軼퇾", num));
				IL_00B7:
				Table_VDMX.VDMX_cache.RatioCache ratioCache = new Table_VDMX.VDMX_cache.RatioCache(bCharSet, xRatio, yStartRatio, yEndRatio, VDMXGroupThisRatio);
				this.m_ratRange.Insert((int)nIndex, ratioCache);
				this.m_numRatios += 1;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x06001097 RID: 4247 RVA: 0x000E91AC File Offset: 0x000E81AC
			public bool addVDMXGroup(ushort nIndex, Table_VDMX.VDMX_cache.VDMXGroupCache vgc)
			{
				int num = 18;
				for (;;)
				{
					bool flag = true;
					int num2 = 0;
					for (;;)
					{
						int num3;
						switch (num2)
						{
						case 0:
							if (nIndex > this.m_numRecs)
							{
								num2 = 5;
								continue;
							}
							this.m_groups.Insert((int)nIndex, vgc.Clone());
							this.m_numRecs += 1;
							this.m_bDirty = true;
							num3 = 0;
							num2 = 6;
							continue;
						case 1:
							goto IL_00D6;
						case 2:
							if (((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[num3]).VDMXGroupThisRatio < nIndex)
							{
								goto IL_0055;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00D6;
							default:
								if (false)
								{
								}
								num2 = 8;
								continue;
							}
							break;
						case 3:
							return flag;
						case 4:
							goto IL_00CB;
						case 5:
							goto IL_0053;
						case 6:
							goto IL_00CB;
						case 7:
							goto IL_0055;
						case 8:
						{
							Table_VDMX.VDMX_cache.RatioCache ratioCache = (Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[num3];
							ratioCache.VDMXGroupThisRatio += 1;
							num2 = 7;
							continue;
						}
						}
						break;
						IL_0055:
						num3++;
						if (true)
						{
						}
						num2 = 4;
						continue;
						IL_00D6:
						if (num3 >= (int)this.m_numRatios)
						{
							num2 = 3;
							continue;
						}
						num2 = 2;
						continue;
						IL_00CB:
						num2 = 1;
					}
				}
				IL_0053:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﺏ\udb91望\uf295ﶗ\ue299벛\uf79d펟芡쎣풥춧쮩\ud8ab쮭슯銱삳\udeb5\ud9b7풹鲻쪽\ua8bfꟁ\ue4c3\ua8c5뷇Ꟊ껋ꯍꋏ\uf2d1믓냕\uf8d7賙飛鏝룟싡ꏣ铥蟧鿩鳫鷭탯\ud9f1퓳쟵훷", num));
			}

			// Token: 0x06001098 RID: 4248 RVA: 0x000E9318 File Offset: 0x000E8318
			public override OpenTypeTable GenerateTable()
			{
				int num = 17;
				switch (0)
				{
				default:
				{
					MBOBuffer mbobuffer;
					for (;;)
					{
						ushort num2 = 0;
						ushort[] array = new ushort[(int)this.m_numRecs];
						ushort num3 = 0;
						int num4 = 15;
						for (;;)
						{
							ushort num9;
							switch (num4)
							{
							case 0:
							{
								ushort num5;
								if (num5 >= this.m_numRatios)
								{
									num4 = 4;
									continue;
								}
								mbobuffer.SetByte(((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num5]).bCharSet, (uint)(6 + num5 * 4));
								mbobuffer.SetByte(((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num5]).xRatio, (uint)(6 + num5 * 4 + 1));
								mbobuffer.SetByte(((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num5]).yStartRatio, (uint)(6 + num5 * 4 + 2));
								mbobuffer.SetByte(((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num5]).yEndRatio, (uint)(6 + num5 * 4 + 3));
								num5 += 1;
								num4 = 7;
								continue;
							}
							case 1:
							{
								ushort num6;
								num6 += 1;
								num4 = 19;
								continue;
							}
							case 2:
								goto IL_01F4;
							case 3:
								goto IL_0225;
							case 4:
							{
								ushort num7 = 6 + this.m_numRatios * 4 + this.m_numRatios * 2;
								ushort num6 = 0;
								num4 = 2;
								continue;
							}
							case 5:
								goto IL_0498;
							case 6:
							{
								ushort num6;
								if (num6 >= this.m_numRecs)
								{
									num4 = 8;
									continue;
								}
								ushort num7;
								array[(int)num6] = num7;
								mbobuffer.SetUshort(((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)num6]).recs, (uint)num7);
								num7 += 2;
								mbobuffer.SetByte(((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)num6]).startsz, (uint)num7);
								num7 += 1;
								mbobuffer.SetByte(((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)num6]).endsz, (uint)num7);
								num7 += 1;
								ushort num8 = 0;
								num4 = 10;
								continue;
							}
							case 7:
								goto IL_0498;
							case 8:
								num9 = 0;
								num4 = 14;
								continue;
							case 9:
								goto IL_024A;
							case 10:
								goto IL_045D;
							case 11:
							{
								mbobuffer = new MBOBuffer((uint)(6 + this.m_numRatios * 4 + 2 * this.m_numRatios + num2));
								mbobuffer.SetUshort(this.m_version, 0U);
								mbobuffer.SetUshort(this.m_numRecs, 2U);
								mbobuffer.SetUshort(this.m_numRatios, 4U);
								ushort num5 = 0;
								num4 = 5;
								continue;
							}
							case 12:
								goto IL_045D;
							case 13:
								goto IL_01CB;
							case 14:
								goto IL_0225;
							case 15:
								goto IL_01CB;
							case 16:
								goto IL_0231;
							case 17:
								if (num3 >= this.m_numRecs)
								{
									num4 = 11;
									continue;
								}
								num2 += 4 + ((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)num3]).recs * 6;
								num3 += 1;
								num4 = 13;
								continue;
							case 18:
							{
								ushort num6;
								ushort num8;
								if (num8 >= ((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)num6]).recs)
								{
									num4 = 1;
									continue;
								}
								ushort num7;
								mbobuffer.SetUshort(((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)num6]).getVTableRecordCache(num8).yPelHeight, (uint)num7);
								num7 += 2;
								mbobuffer.SetShort(((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)num6]).getVTableRecordCache(num8).yMax, (uint)num7);
								num7 += 2;
								mbobuffer.SetShort(((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)num6]).getVTableRecordCache(num8).yMin, (uint)num7);
								num7 += 2;
								num8 += 1;
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0231;
								default:
									if (false)
									{
									}
									num4 = 12;
									continue;
								}
								break;
							}
							case 19:
								goto IL_01F4;
							}
							break;
							IL_01CB:
							num4 = 17;
							continue;
							IL_01F4:
							num4 = 6;
							continue;
							IL_0225:
							num4 = 16;
							continue;
							IL_0231:
							if (num9 >= this.m_numRatios)
							{
								num4 = 9;
								continue;
							}
							mbobuffer.SetByte(((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num9]).bCharSet, (uint)(6 + num9 * 4));
							mbobuffer.SetByte(((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num9]).xRatio, (uint)(6 + num9 * 4 + 1));
							mbobuffer.SetByte(((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num9]).yStartRatio, (uint)(6 + num9 * 4 + 2));
							mbobuffer.SetByte(((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num9]).yEndRatio, (uint)(6 + num9 * 4 + 3));
							mbobuffer.SetUshort(array[(int)((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)num9]).VDMXGroupThisRatio], (uint)(6 + this.m_numRatios * 4 + num9 * 2));
							num9 += 1;
							num4 = 3;
							continue;
							IL_045D:
							num4 = 18;
							continue;
							IL_0498:
							if (true)
							{
							}
							num4 = 0;
						}
					}
					IL_024A:
					return new Table_VDMX(PdfNamedAction.b("\ud98e햐\ude92추", num), mbobuffer);
				}
				}
			}

			// Token: 0x06001099 RID: 4249 RVA: 0x000E9864 File Offset: 0x000E8864
			public Table_VDMX.VDMX_cache.RatioCache getRatioRecord(ushort nIndex)
			{
				int num = 3;
				while (nIndex >= this.m_numRatios)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					if (false)
					{
					}
					if (true)
					{
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uef80쪂\ueb84\ue386\uec88\uf38a권\ue68e\ue290뎒\uf294\ue596ﲘ漢\ue99c爵펠莢톤쾦좨얪趬\udbae\ud9b0횲閴\ud9b6첸횺\udfbc\udabe돀\ue3c2\uaac4ꇆ\ue9c8駊곌믎룐볒\uf5d4藖볘룚닜귞藠郢쯤", num));
				}
				return (Table_VDMX.VDMX_cache.RatioCache)((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)nIndex]).Clone();
			}

			// Token: 0x0600109A RID: 4250 RVA: 0x000E98E4 File Offset: 0x000E88E4
			public Table_VDMX.VDMX_cache.VDMXGroupCache getVDMXGroup(ushort nIndex)
			{
				int num = 13;
				while (nIndex >= this.m_numRecs)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue58a쒌\ue18e\uf590\uf692\ued94랖\uf098\ue89a붜\uf89e펠욢쒤펦첨\ud9aa趬\udbae\ud9b0튲\udbb4鞶춸펺\ud8bc龾꿀뛂\ua8c4ꗆ곈맊\uedccꃎ럐\uf3d2菔鏖铘菚\ufddc飞鏠賢郤韦髨엪", num));
				}
				return (Table_VDMX.VDMX_cache.VDMXGroupCache)((Table_VDMX.VDMX_cache.VDMXGroupCache)this.m_groups[(int)nIndex]).Clone();
			}

			// Token: 0x0600109B RID: 4251 RVA: 0x000E9964 File Offset: 0x000E8964
			public bool removeRatioRecord(ushort nIndex)
			{
				int num = 11;
				bool flag;
				for (;;)
				{
					flag = true;
					if (nIndex < this.m_numRatios)
					{
						goto IL_005A;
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
						goto IL_003E;
					}
				}
				IL_003E:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue788슊\ue38c\ueb8e\uf490\ueb92떔ﺖ\uea98뮚煮\ued9e쒠슢톤슦\udba8讪\ud9ac잮킰\uddb2閴쎶톸\udeba鶼톾듀껂Ꞔꋆ믈\uebcaꋌ\ua9ce\uf1d0臒듔ꏖ냘듚\ufddc跞蓠胢諤闦跨飪쏬", num));
				IL_005A:
				this.m_ratRange.RemoveAt((int)nIndex);
				this.m_numRatios -= 1;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x0600109C RID: 4252 RVA: 0x000E99F0 File Offset: 0x000E89F0
			public bool removeVDMXGroup(ushort nIndex, Table_VDMX.VDMX_cache.VDMXGroupCache vgc)
			{
				int num = 1;
				switch (0)
				{
				default:
					for (;;)
					{
						bool flag = true;
						int num2 = 7;
						for (;;)
						{
							int num4;
							switch (num2)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_017F;
								default:
									if (false)
									{
									}
									goto IL_0146;
								}
								break;
							case 1:
							{
								int num3;
								if (num3 >= (int)this.m_numRatios)
								{
									num2 = 3;
									continue;
								}
								num2 = 13;
								continue;
							}
							case 2:
								goto IL_00EF;
							case 3:
								this.m_groups.RemoveAt((int)nIndex);
								this.m_numRecs -= 1;
								this.m_bDirty = true;
								num4 = 0;
								num2 = 0;
								continue;
							case 4:
								goto IL_01B5;
							case 5:
								goto IL_017F;
							case 6:
							{
								Table_VDMX.VDMX_cache.RatioCache ratioCache = (Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[num4];
								ratioCache.VDMXGroupThisRatio -= 1;
								num2 = 2;
								continue;
							}
							case 7:
							{
								if (nIndex >= this.m_numRecs)
								{
									num2 = 14;
									continue;
								}
								int num3 = 0;
								num2 = 8;
								continue;
							}
							case 8:
								goto IL_00AE;
							case 9:
								if (num4 >= (int)this.m_numRatios)
								{
									num2 = 11;
									continue;
								}
								num2 = 10;
								continue;
							case 10:
								if (((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[num4]).VDMXGroupThisRatio > nIndex)
								{
									num2 = 6;
									continue;
								}
								goto IL_00EF;
							case 11:
								return flag;
							case 12:
								goto IL_0146;
							case 13:
							{
								int num3;
								if (((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[num3]).VDMXGroupThisRatio == nIndex)
								{
									num2 = 4;
									continue;
								}
								num3++;
								num2 = 5;
								continue;
							}
							case 14:
								goto IL_0079;
							}
							break;
							IL_00AE:
							if (true)
							{
							}
							num2 = 1;
							continue;
							IL_017F:
							goto IL_00AE;
							IL_00EF:
							num4++;
							num2 = 12;
							continue;
							IL_0146:
							num2 = 9;
						}
					}
					IL_0079:
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("ᅾ좀\ued82\ue184\ue286\uf188ꮊ\ue48cﲎ놐\uf492\ue794\uf296\uf898\uef9a\uf89c\ued9e膠힢춤욦잨讪\ud9ac잮풰鎲\udbb4슶풸\ud9ba\ud8bc춾\ue1c0곂ꏄ\ue7c6鿈迊背韎\uf1d0铒\ua7d4룖곘ꯚ껜\uf1de", num));
					IL_01B5:
					throw new ArgumentException(PdfNamedAction.b("⥾얀캂\udd84Ꞇ캈力\ue28c搜\ue190뎒\uf694\uf696\uf798뮚\uf39c\uf09e햠莢잤슦覨\ud9aa좬슮\udeb0얲킴펶馸\ud9ba\ud8bc\udcbeꃀ뛂뛄ꋆ\ue9c8\uaaca\uedcc鷎냐\ua7d2볔룖律觚룜볞軠釢臤쟦胨飪췬髮苰髲鯴郶\ud9f8鋺觼", num));
				}
			}

			// Token: 0x0600109D RID: 4253 RVA: 0x000E9C28 File Offset: 0x000E8C28
			public bool setRatioRecord(ushort nIndex, byte bCharSet, byte xRatio, byte yStartRatio, byte yEndRatio, ushort VDMXGroupThisRatio)
			{
				int num = 7;
				bool flag;
				for (;;)
				{
					flag = true;
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (nIndex >= this.m_numRatios)
							{
								num2 = 2;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_008A;
							default:
								if (true)
								{
								}
								if (false)
								{
								}
								num2 = 3;
								continue;
							}
							break;
						case 1:
							goto IL_009F;
						case 2:
							goto IL_003C;
						case 3:
							goto IL_008A;
						}
						break;
						IL_008A:
						if (VDMXGroupThisRatio < this.m_numRecs)
						{
							goto IL_00B7;
						}
						num2 = 1;
					}
				}
				IL_003C:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ueb84캆\ue788\uef8a\ue88c\uf78e놐朗\ue694랖ﺘ\ue99a\uf89cﺞ햠욢\ud7a4螦\udda8쎪첬솮醰잲\uddb4튶馸햺좼튾ꏀꛂ럄\ue7c6ꛈ귊\uedcc鷎냐\ua7d2볔룖律觚룜볞軠釢臤铦쟨", num));
				IL_009F:
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("펄쎆쒈펊쪌ﶎﺐ\ue692\ue594쎖\uf198\uf29a\uee9c춞삠힢첤좦覨슪\udeac辮횰솲킴횶춸\udeba쾼龾뗀ꯂ꓄꧆\ue9c8뿊ꗌ\uaace\uf1d0뷒ꃔ뫖믘뻚꿜\uffde軠藢엤뇦귨ꛪ뗬쿮뛰臲髴苶觸裺폼", num));
				IL_00B7:
				((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)nIndex]).bCharSet = bCharSet;
				((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)nIndex]).xRatio = xRatio;
				((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)nIndex]).yStartRatio = yStartRatio;
				((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)nIndex]).yEndRatio = yEndRatio;
				((Table_VDMX.VDMX_cache.RatioCache)this.m_ratRange[(int)nIndex]).VDMXGroupThisRatio = VDMXGroupThisRatio;
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x0600109E RID: 4254 RVA: 0x000E9D6C File Offset: 0x000E8D6C
			public bool setVDMXGroup(ushort nIndex, Table_VDMX.VDMX_cache.VDMXGroupCache vgc)
			{
				int num = 5;
				bool flag;
				for (;;)
				{
					flag = true;
					if (nIndex < this.m_numRecs)
					{
						goto IL_005A;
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
						goto IL_003E;
					}
				}
				IL_003E:
				if (false)
				{
				}
				throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ued82첄\ue986\ued88\uee8a\uf58c꾎\uf890\ue092떔\uf096\ueb98ﺚﲜ\ueb9e쒠톢薤펦솨쪪쎬辮얰\udbb2킴鞶ힸ캺킼\uddbe꓀뇂\ue5c4\ua8c6꿈\uebca鯌诎鳐诒\uf5d4郖ꯘ듚\ua8dc꿞鋠췢", num));
				IL_005A:
				this.m_groups[(int)nIndex] = vgc.Clone();
				this.m_bDirty = true;
				return flag;
			}

			// Token: 0x17000566 RID: 1382
			// (get) Token: 0x0600109F RID: 4255 RVA: 0x000E9DF0 File Offset: 0x000E8DF0
			public ushort numRatios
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
					return this.m_numRatios;
				}
			}

			// Token: 0x17000567 RID: 1383
			// (get) Token: 0x060010A0 RID: 4256 RVA: 0x000E9E34 File Offset: 0x000E8E34
			public ushort numRecs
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
					return this.m_numRecs;
				}
			}

			// Token: 0x17000568 RID: 1384
			// (get) Token: 0x060010A1 RID: 4257 RVA: 0x000E9E78 File Offset: 0x000E8E78
			// (set) Token: 0x060010A2 RID: 4258 RVA: 0x000E9EBC File Offset: 0x000E8EBC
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

			// Token: 0x040010EC RID: 4332
			protected ArrayList m_groups;

			// Token: 0x040010ED RID: 4333
			protected ushort m_numRatios;

			// Token: 0x040010EE RID: 4334
			protected ushort m_numRecs;

			// Token: 0x040010EF RID: 4335
			protected ArrayList m_ratRange;

			// Token: 0x040010F0 RID: 4336
			protected ushort m_version;

			// Token: 0x02000282 RID: 642
			public class RatioCache : ICloneable
			{
				// Token: 0x060010A3 RID: 4259 RVA: 0x000E9F08 File Offset: 0x000E8F08
				public RatioCache()
				{
				}

				// Token: 0x060010A4 RID: 4260 RVA: 0x000E9F1C File Offset: 0x000E8F1C
				public RatioCache(byte bCharSet, byte xRatio, byte yStartRatio, byte yEndRatio, ushort VDMXGroupThisRatio)
				{
					this.ᜀ = bCharSet;
					this.ᜂ = xRatio;
					this.ᜄ = yStartRatio;
					this.ᜃ = yEndRatio;
					this.ᜁ = VDMXGroupThisRatio;
				}

				// Token: 0x060010A5 RID: 4261 RVA: 0x000E9F54 File Offset: 0x000E8F54
				public object Clone()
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
					return new Table_VDMX.VDMX_cache.RatioCache(this.bCharSet, this.xRatio, this.yStartRatio, this.yEndRatio, this.VDMXGroupThisRatio);
				}

				// Token: 0x17000569 RID: 1385
				// (get) Token: 0x060010A6 RID: 4262 RVA: 0x000E9FB4 File Offset: 0x000E8FB4
				// (set) Token: 0x060010A7 RID: 4263 RVA: 0x000E9FF8 File Offset: 0x000E8FF8
				public byte bCharSet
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

				// Token: 0x1700056A RID: 1386
				// (get) Token: 0x060010A8 RID: 4264 RVA: 0x000EA03C File Offset: 0x000E903C
				// (set) Token: 0x060010A9 RID: 4265 RVA: 0x000EA080 File Offset: 0x000E9080
				public ushort VDMXGroupThisRatio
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

				// Token: 0x1700056B RID: 1387
				// (get) Token: 0x060010AA RID: 4266 RVA: 0x000EA0C4 File Offset: 0x000E90C4
				// (set) Token: 0x060010AB RID: 4267 RVA: 0x000EA108 File Offset: 0x000E9108
				public byte xRatio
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

				// Token: 0x1700056C RID: 1388
				// (get) Token: 0x060010AC RID: 4268 RVA: 0x000EA14C File Offset: 0x000E914C
				// (set) Token: 0x060010AD RID: 4269 RVA: 0x000EA190 File Offset: 0x000E9190
				public byte yEndRatio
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

				// Token: 0x1700056D RID: 1389
				// (get) Token: 0x060010AE RID: 4270 RVA: 0x000EA1D4 File Offset: 0x000E91D4
				// (set) Token: 0x060010AF RID: 4271 RVA: 0x000EA218 File Offset: 0x000E9218
				public byte yStartRatio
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
						return this.ᜄ;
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
						this.ᜄ = value;
					}
				}

				// Token: 0x040010F1 RID: 4337
				private byte ᜀ;

				// Token: 0x040010F2 RID: 4338
				private float[] \u25D8\u009C\u007F\u0094;

				// Token: 0x040010F3 RID: 4339
				private ushort ᜁ;

				// Token: 0x040010F4 RID: 4340
				private byte ᜂ;

				// Token: 0x040010F5 RID: 4341
				private byte ᜃ;

				// Token: 0x040010F6 RID: 4342
				private byte ᜄ;
			}

			// Token: 0x02000283 RID: 643
			public class VDMXGroupCache : ICloneable
			{
				// Token: 0x060010B0 RID: 4272 RVA: 0x000EA25C File Offset: 0x000E925C
				public bool addVTableRecordCache(ushort nIndex, Table_VDMX.VDMX_cache.vTableRecordCache vtrc)
				{
					int num = 10;
					bool flag;
					for (;;)
					{
						flag = true;
						if (nIndex <= this.ᜂ)
						{
							goto IL_005A;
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
							goto IL_0034;
						}
					}
					IL_0034:
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue687쎉\ue28b\uea8d\uf58f\uea91뒓ﾕ\ueb97몙ﮛ\uec9d얟쎡킣쎥\udaa7誩\ud8ab욭톯\udcb1钳습킷\udfb9鲻킽떿꿁ꛃꏅ뫇\ueac9ꏋ\ua8cd\uf0cfꃑ뇓뗕럗꣙룛귝샟짡쓣ퟥ웧", num));
					IL_005A:
					this.ᜁ.Insert((int)nIndex, vtrc);
					return flag;
				}

				// Token: 0x060010B1 RID: 4273 RVA: 0x000EA2D4 File Offset: 0x000E92D4
				public bool addVTableRecordCache(ushort nIndex, ushort yPelHeight, short yMax, short yMin)
				{
					int num = 11;
					while (nIndex > this.ᜂ)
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
							if (false)
							{
							}
							throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue788슊\ue38c\ueb8e\uf490\ueb92떔ﺖ\uea98뮚煮\ued9e쒠슢톤슦\udba8讪\ud9ac잮킰\uddb2閴쎶톸\udeba鶼톾듀껂Ꞔꋆ믈\uebcaꋌ\ua9ce\uf1d0ꇒ냔듖뛘\ua9da맜곞쇠죢엤훦쟨", num));
						}
					}
					Table_VDMX.VDMX_cache.vTableRecordCache vTableRecordCache = new Table_VDMX.VDMX_cache.vTableRecordCache(yPelHeight, yMax, yMin);
					return this.addVTableRecordCache(nIndex, vTableRecordCache);
				}

				// Token: 0x060010B2 RID: 4274 RVA: 0x000EA34C File Offset: 0x000E934C
				public object Clone()
				{
					Table_VDMX.VDMX_cache.VDMXGroupCache vdmxgroupCache;
					for (;;)
					{
						int num;
						int num2;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_009E:
							num = 0;
							break;
						default:
							if (false)
							{
							}
							vdmxgroupCache = new Table_VDMX.VDMX_cache.VDMXGroupCache
							{
								recs = this.recs,
								startsz = this.startsz,
								endsz = this.endsz,
								ᜁ = new ArrayList((int)this.recs)
							};
							num2 = 0;
							num = 2;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								return vdmxgroupCache;
							case 1:
								if (num2 >= (int)this.recs)
								{
									goto IL_009E;
								}
								if (true)
								{
								}
								vdmxgroupCache.ᜁ.Add(((Table_VDMX.VDMX_cache.vTableRecordCache)this.ᜁ[num2]).Clone());
								num2++;
								num = 3;
								continue;
							case 2:
								goto IL_008A;
							case 3:
								goto IL_008A;
							}
							break;
							IL_008A:
							num = 1;
						}
					}
					return vdmxgroupCache;
				}

				// Token: 0x060010B3 RID: 4275 RVA: 0x000EA440 File Offset: 0x000E9440
				public Table_VDMX.VDMX_cache.vTableRecordCache getVTableRecordCache(ushort nIndex)
				{
					int num = 12;
					while (nIndex >= this.ᜂ)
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
							if (true)
							{
							}
							throw new ArgumentOutOfRangeException(PdfNamedAction.b("\ue489얋\ue08d\uf48f\uf791\uec93뚕\uf197\ue999벛劣튟잡얣튥춧\ud8a9貫\udaad\ud8af펱\udab3隵첷특\ud9bb麽꺿럁꧃꓅귇룉\ueccbꇍ뛏\uf2d1ꛓ돕믗뗙껛뫝鏟쳡", num));
						}
					}
					return (Table_VDMX.VDMX_cache.vTableRecordCache)this.ᜁ[(int)nIndex];
				}

				// Token: 0x060010B4 RID: 4276 RVA: 0x000EA4B4 File Offset: 0x000E94B4
				public bool removeVTableRecordCache(ushort nIndex)
				{
					int num = 19;
					bool flag;
					for (;;)
					{
						flag = true;
						if (nIndex < this.ᜂ)
						{
							goto IL_005A;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_002C;
						}
					}
					IL_002C:
					if (true)
					{
					}
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﾐ\uda92ﮔ\uf396ﲘ\ue39a붜\uf69e튠莢스햦첨쪪\ud9ac쪮쎰鎲솴\udfb6\ud8b8햺鶼쮾\ua9c0ꛂ\ue5c4꧆볈ꛊ꿌\uaaceꏐ\uf3d2뫔뇖律\ua9da룜볞軠釢臤铦쟨", num));
					IL_005A:
					this.ᜁ.RemoveAt((int)nIndex);
					return flag;
				}

				// Token: 0x060010B5 RID: 4277 RVA: 0x000EA528 File Offset: 0x000E9528
				public bool setVTableRecordCache(ushort nIndex, Table_VDMX.VDMX_cache.vTableRecordCache vtrc)
				{
					int num = 4;
					bool flag;
					for (;;)
					{
						flag = true;
						if (nIndex < this.ᜂ)
						{
							goto IL_005A;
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
							goto IL_0034;
						}
					}
					IL_0034:
					if (false)
					{
					}
					throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uec81춃\ue885\uec87\uef89\uf48b꺍憐\ue191뒓\uf195\uea97ﾙﶛ\uea9d얟킡蒣튥삧쮩슫躭쒯\udab1톳隵횷쾹톻\udcbdꖿ냁\ue4c3꧅껇\ueac9뻋ꯍ돏뷑ꛓ닕ꯗ\uf4d9", num));
					IL_005A:
					this.ᜁ[(int)nIndex] = vtrc;
					return flag;
				}

				// Token: 0x1700056E RID: 1390
				// (get) Token: 0x060010B6 RID: 4278 RVA: 0x000EA5A0 File Offset: 0x000E95A0
				// (set) Token: 0x060010B7 RID: 4279 RVA: 0x000EA5E4 File Offset: 0x000E95E4
				public byte endsz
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
						if (true)
						{
						}
						if (false)
						{
						}
						this.ᜀ = value;
					}
				}

				// Token: 0x1700056F RID: 1391
				// (get) Token: 0x060010B8 RID: 4280 RVA: 0x000EA628 File Offset: 0x000E9628
				// (set) Token: 0x060010B9 RID: 4281 RVA: 0x000EA66C File Offset: 0x000E966C
				public ushort recs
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
						if (false)
						{
						}
						if (true)
						{
						}
						this.ᜂ = value;
					}
				}

				// Token: 0x17000570 RID: 1392
				// (get) Token: 0x060010BA RID: 4282 RVA: 0x000EA6B0 File Offset: 0x000E96B0
				// (set) Token: 0x060010BB RID: 4283 RVA: 0x000EA6F4 File Offset: 0x000E96F4
				public byte startsz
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

				// Token: 0x040010F7 RID: 4343
				private byte ᜀ;

				// Token: 0x040010F8 RID: 4344
				private int[] \u25D8\u008F\u008F\u008D;

				// Token: 0x040010F9 RID: 4345
				private byte[] \u25D9\u0093\u008E\u0097;

				// Token: 0x040010FA RID: 4346
				private ArrayList ᜁ = new ArrayList();

				// Token: 0x040010FB RID: 4347
				private ushort ᜂ;

				// Token: 0x040010FC RID: 4348
				private byte[] \u2460\u0093\u00AF\u009F;

				// Token: 0x040010FD RID: 4349
				private byte ᜃ;
			}

			// Token: 0x02000284 RID: 644
			public class vTableRecordCache : ICloneable
			{
				// Token: 0x060010BD RID: 4285 RVA: 0x000EA758 File Offset: 0x000E9758
				public vTableRecordCache(ushort yPelHeight, short yMax, short yMin)
				{
					this.ᜂ = yPelHeight;
					this.ᜀ = yMax;
					this.ᜁ = yMin;
				}

				// Token: 0x060010BE RID: 4286 RVA: 0x000EA780 File Offset: 0x000E9780
				public object Clone()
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
					return new Table_VDMX.VDMX_cache.vTableRecordCache(this.yPelHeight, this.yMax, this.yMin);
				}

				// Token: 0x17000571 RID: 1393
				// (get) Token: 0x060010BF RID: 4287 RVA: 0x000EA7D4 File Offset: 0x000E97D4
				// (set) Token: 0x060010C0 RID: 4288 RVA: 0x000EA818 File Offset: 0x000E9818
				public short yMax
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

				// Token: 0x17000572 RID: 1394
				// (get) Token: 0x060010C1 RID: 4289 RVA: 0x000EA85C File Offset: 0x000E985C
				// (set) Token: 0x060010C2 RID: 4290 RVA: 0x000EA8A0 File Offset: 0x000E98A0
				public short yMin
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

				// Token: 0x17000573 RID: 1395
				// (get) Token: 0x060010C3 RID: 4291 RVA: 0x000EA8E4 File Offset: 0x000E98E4
				// (set) Token: 0x060010C4 RID: 4292 RVA: 0x000EA928 File Offset: 0x000E9928
				public ushort yPelHeight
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

				// Token: 0x040010FE RID: 4350
				private byte \u25D9\u0093\u0082\u0099;

				// Token: 0x040010FF RID: 4351
				private long[] \u2593\u00A0\u008A\u0092;

				// Token: 0x04001100 RID: 4352
				private short ᜀ;

				// Token: 0x04001101 RID: 4353
				private short ᜁ;

				// Token: 0x04001102 RID: 4354
				private ushort ᜂ;
			}
		}
	}
}
