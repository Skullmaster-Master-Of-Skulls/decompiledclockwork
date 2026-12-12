using System;
using Spire.Pdf.General.Render.Font.OpenTypeLookup;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000237 RID: 567
	public class Table_BASE : OpenTypeTable
	{
		// Token: 0x06000F42 RID: 3906 RVA: 0x000DDB30 File Offset: 0x000DCB30
		public Table_BASE(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000F43 RID: 3907 RVA: 0x000DDB48 File Offset: 0x000DCB48
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_006F;
				case 2:
					this.m_cache = new Table_BASE.BASE_cache();
					num = 1;
					continue;
				}
				if (true)
				{
				}
				if (this.m_cache != null)
				{
					break;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0071;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
			}
			IL_006F:
			IL_0071:
			return this.m_cache;
		}

		// Token: 0x06000F44 RID: 3908 RVA: 0x000DDBCC File Offset: 0x000DCBCC
		public Table_BASE.AxisTable GetHorizAxisTable()
		{
			Table_BASE.AxisTable axisTable;
			for (;;)
			{
				axisTable = null;
				if (true)
				{
				}
				int num = 2;
				for (;;)
				{
					IL_0002:
					switch (num)
					{
					case 0:
						axisTable = new Table_BASE.AxisTable(this.HorizAxisOffset, this.m_bufTable);
						num = 1;
						continue;
					case 1:
						return axisTable;
					case 2:
						while (this.HorizAxisOffset != 0)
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
							num = 0;
							goto IL_0002;
						}
						return axisTable;
					}
					break;
				}
			}
			return axisTable;
		}

		// Token: 0x06000F45 RID: 3909 RVA: 0x000DDC54 File Offset: 0x000DCC54
		public Table_BASE.AxisTable GetVertAxisTable()
		{
			Table_BASE.AxisTable axisTable;
			for (;;)
			{
				axisTable = null;
				int num = 2;
				for (;;)
				{
					IL_0002:
					switch (num)
					{
					case 0:
						axisTable = new Table_BASE.AxisTable(this.VertAxisOffset, this.m_bufTable);
						if (true)
						{
						}
						num = 1;
						continue;
					case 1:
						return axisTable;
					case 2:
						while (this.VertAxisOffset != 0)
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
								num = 0;
								goto IL_0002;
							}
						}
						return axisTable;
					}
					break;
				}
			}
			return axisTable;
		}

		// Token: 0x170004F5 RID: 1269
		// (get) Token: 0x06000F46 RID: 3910 RVA: 0x000DDCDC File Offset: 0x000DCCDC
		public ushort HorizAxisOffset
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
				return this.m_bufTable.GetUshort(4U);
			}
		}

		// Token: 0x170004F6 RID: 1270
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x000DDD24 File Offset: 0x000DCD24
		public OTFixed Version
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
				return this.m_bufTable.GetFixed(0U);
			}
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000F48 RID: 3912 RVA: 0x000DDD6C File Offset: 0x000DCD6C
		public ushort VertAxisOffset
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
				return this.m_bufTable.GetUshort(6U);
			}
		}

		// Token: 0x02000238 RID: 568
		public class AxisTable
		{
			// Token: 0x06000F49 RID: 3913 RVA: 0x000DDDB4 File Offset: 0x000DCDB4
			public AxisTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetAxisTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06000F4A RID: 3914 RVA: 0x000DDDD8 File Offset: 0x000DCDD8
			public uint CalcLength()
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
				return 4U;
			}

			// Token: 0x06000F4B RID: 3915 RVA: 0x000DDE14 File Offset: 0x000DCE14
			public Table_BASE.BaseScriptListTable GetBaseScriptListTable()
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0070:
					num = 2;
					break;
				default:
					if (false)
					{
					}
					goto IL_0038;
				}
				Table_BASE.BaseScriptListTable baseScriptListTable;
				for (;;)
				{
					IL_001E:
					if (true)
					{
					}
					switch (num)
					{
					case 0:
						if (this.BaseScriptListOffset != 0)
						{
							num = 1;
							continue;
						}
						return baseScriptListTable;
					case 1:
						goto IL_0052;
					case 2:
						return baseScriptListTable;
					}
					goto IL_0038;
				}
				IL_0052:
				ushort num2 = this.m_offsetAxisTable + this.BaseScriptListOffset;
				baseScriptListTable = new Table_BASE.BaseScriptListTable(num2, this.m_bufTable);
				goto IL_0070;
				IL_0038:
				baseScriptListTable = null;
				num = 0;
				goto IL_001E;
			}

			// Token: 0x06000F4C RID: 3916 RVA: 0x000DDEA8 File Offset: 0x000DCEA8
			public Table_BASE.BaseTagListTable GetBaseTagListTable()
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0068:
					if (true)
					{
					}
					num = 1;
					break;
				default:
					if (false)
					{
					}
					goto IL_0030;
				}
				Table_BASE.BaseTagListTable baseTagListTable;
				for (;;)
				{
					IL_001E:
					switch (num)
					{
					case 0:
						if (this.BaseTagListOffset != 0)
						{
							num = 2;
							continue;
						}
						return baseTagListTable;
					case 1:
						return baseTagListTable;
					case 2:
						goto IL_004A;
					}
					goto IL_0030;
				}
				IL_004A:
				ushort num2 = this.m_offsetAxisTable + this.BaseTagListOffset;
				baseTagListTable = new Table_BASE.BaseTagListTable(num2, this.m_bufTable);
				goto IL_0068;
				IL_0030:
				baseTagListTable = null;
				num = 0;
				goto IL_001E;
			}

			// Token: 0x170004F8 RID: 1272
			// (get) Token: 0x06000F4D RID: 3917 RVA: 0x000DDF3C File Offset: 0x000DCF3C
			public ushort BaseScriptListOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetAxisTable + 2));
				}
			}

			// Token: 0x170004F9 RID: 1273
			// (get) Token: 0x06000F4E RID: 3918 RVA: 0x000DDF8C File Offset: 0x000DCF8C
			public ushort BaseTagListOffset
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetAxisTable);
				}
			}

			// Token: 0x04000FC3 RID: 4035
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FC4 RID: 4036
			protected ushort m_offsetAxisTable;

			// Token: 0x02000239 RID: 569
			public enum FieldOffsets
			{
				// Token: 0x04000FC6 RID: 4038
				BaseScriptListOffset = 2,
				// Token: 0x04000FC7 RID: 4039
				BaseTagListOffset = 0
			}
		}

		// Token: 0x0200023A RID: 570
		public class BASE_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000F4F RID: 3919 RVA: 0x000DDFD8 File Offset: 0x000DCFD8
			public override OpenTypeTable GenerateTable()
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
				return null;
			}
		}

		// Token: 0x0200023B RID: 571
		public class BaseCoordTable
		{
			// Token: 0x06000F51 RID: 3921 RVA: 0x000DE028 File Offset: 0x000DD028
			public BaseCoordTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetBaseCoordTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06000F52 RID: 3922 RVA: 0x000DE04C File Offset: 0x000DD04C
			public uint CalcLength()
			{
				uint num;
				for (;;)
				{
					num = uint.MaxValue;
					int num2 = 0;
					for (;;)
					{
						IL_0002:
						switch (num2)
						{
						case 0:
							if (this.BaseCoordFormat == 1)
							{
								num2 = 3;
								continue;
							}
							num2 = 1;
							continue;
						case 1:
							while (this.BaseCoordFormat == 2)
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
									num2 = 2;
									goto IL_0002;
								}
							}
							num2 = 5;
							continue;
						case 2:
							return 8U;
						case 3:
							goto IL_003F;
						case 4:
							num = 6U;
							num2 = 6;
							continue;
						case 5:
							if (this.BaseCoordFormat == 3)
							{
								num2 = 4;
								continue;
							}
							return num;
						case 6:
							goto IL_007C;
						}
						break;
					}
				}
				IL_003F:
				if (true)
				{
				}
				return 4U;
				IL_007C:
				return num;
			}

			// Token: 0x06000F53 RID: 3923 RVA: 0x000DE118 File Offset: 0x000DD118
			public DeviceTable GetDeviceTable()
			{
				if (this.BaseCoordFormat != 3)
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
						break;
					}
					throw new InvalidOperationException();
				}
				return new DeviceTable((uint)this.DeviceTableOffset, this.m_bufTable);
			}

			// Token: 0x170004FA RID: 1274
			// (get) Token: 0x06000F54 RID: 3924 RVA: 0x000DE178 File Offset: 0x000DD178
			public ushort BaseCoordFormat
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetBaseCoordTable);
				}
			}

			// Token: 0x170004FB RID: 1275
			// (get) Token: 0x06000F55 RID: 3925 RVA: 0x000DE1C4 File Offset: 0x000DD1C4
			public ushort BaseCoordPoint
			{
				get
				{
					if (this.BaseCoordFormat != 2)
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
							break;
						}
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseCoordTable + 6));
				}
			}

			// Token: 0x170004FC RID: 1276
			// (get) Token: 0x06000F56 RID: 3926 RVA: 0x000DE224 File Offset: 0x000DD224
			public ushort Coordinate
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseCoordTable + 2));
				}
			}

			// Token: 0x170004FD RID: 1277
			// (get) Token: 0x06000F57 RID: 3927 RVA: 0x000DE274 File Offset: 0x000DD274
			public ushort DeviceTableOffset
			{
				get
				{
					if (this.BaseCoordFormat != 3)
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
							break;
						}
						throw new InvalidOperationException();
					}
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseCoordTable + 4));
				}
			}

			// Token: 0x170004FE RID: 1278
			// (get) Token: 0x06000F58 RID: 3928 RVA: 0x000DE2D4 File Offset: 0x000DD2D4
			public ushort ReferenceGlyph
			{
				get
				{
					if (this.BaseCoordFormat != 2)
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
							break;
						}
						throw new InvalidOperationException();
					}
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseCoordTable + 4));
				}
			}

			// Token: 0x04000FC8 RID: 4040
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FC9 RID: 4041
			protected ushort m_offsetBaseCoordTable;

			// Token: 0x0200023C RID: 572
			public enum FieldOffsets
			{
				// Token: 0x04000FCB RID: 4043
				BaseCoordFormat,
				// Token: 0x04000FCC RID: 4044
				Coordinate = 2
			}

			// Token: 0x0200023D RID: 573
			public enum FieldOffsets2
			{
				// Token: 0x04000FCE RID: 4046
				BaseCoordPoint = 6,
				// Token: 0x04000FCF RID: 4047
				ReferenceGlyph = 4
			}

			// Token: 0x0200023E RID: 574
			public enum FieldOffsets3
			{
				// Token: 0x04000FD1 RID: 4049
				DeviceTableOffset = 4
			}
		}

		// Token: 0x0200023F RID: 575
		public class BaseLangSysRecord
		{
			// Token: 0x06000F59 RID: 3929 RVA: 0x000DE334 File Offset: 0x000DD334
			public BaseLangSysRecord(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetBaseLangSysRecord = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06000F5A RID: 3930 RVA: 0x000DE358 File Offset: 0x000DD358
			public Table_BASE.MinMaxTable GetMinMaxTable()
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
				return new Table_BASE.MinMaxTable(this.MinMaxOffset, this.m_bufTable);
			}

			// Token: 0x170004FF RID: 1279
			// (get) Token: 0x06000F5B RID: 3931 RVA: 0x000DE3A4 File Offset: 0x000DD3A4
			public OTTag BaseLangSysTag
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
					return this.m_bufTable.GetTag((uint)this.m_offsetBaseLangSysRecord);
				}
			}

			// Token: 0x17000500 RID: 1280
			// (get) Token: 0x06000F5C RID: 3932 RVA: 0x000DE3F0 File Offset: 0x000DD3F0
			public ushort MinMaxOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseLangSysRecord + 4));
				}
			}

			// Token: 0x04000FD2 RID: 4050
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FD3 RID: 4051
			protected ushort m_offsetBaseLangSysRecord;

			// Token: 0x02000240 RID: 576
			public enum FieldOffsets
			{
				// Token: 0x04000FD5 RID: 4053
				BaseLangSysTag,
				// Token: 0x04000FD6 RID: 4054
				MinMaxOffset = 4
			}
		}

		// Token: 0x02000241 RID: 577
		public class BaseScriptListTable
		{
			// Token: 0x06000F5D RID: 3933 RVA: 0x000DE440 File Offset: 0x000DD440
			public BaseScriptListTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetBaseScriptListTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06000F5E RID: 3934 RVA: 0x000DE464 File Offset: 0x000DD464
			public uint CalcLength()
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
				return (uint)(2 + this.BaseScriptCount * 6);
			}

			// Token: 0x06000F5F RID: 3935 RVA: 0x000DE4AC File Offset: 0x000DD4AC
			public Table_BASE.BaseScriptRecord GetBaseScriptRecord(uint i)
			{
				Table_BASE.BaseScriptRecord baseScriptRecord;
				for (;;)
				{
					baseScriptRecord = null;
					if (true)
					{
					}
					int num = 0;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (i < (uint)this.BaseScriptCount)
							{
								num = 2;
								continue;
							}
							return baseScriptRecord;
						case 1:
							return baseScriptRecord;
						case 2:
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return baseScriptRecord;
							}
							if (false)
							{
							}
							uint num2 = 6U;
							uint num3 = (uint)(this.m_offsetBaseScriptListTable + 2) + i * num2;
							baseScriptRecord = new Table_BASE.BaseScriptRecord((ushort)num3, this.m_bufTable);
							num = 1;
							continue;
						}
						}
						break;
					}
				}
				return baseScriptRecord;
			}

			// Token: 0x06000F60 RID: 3936 RVA: 0x000DE544 File Offset: 0x000DD544
			public Table_BASE.BaseScriptTable GetBaseScriptTable(Table_BASE.BaseScriptRecord bsr)
			{
				Table_BASE.BaseScriptTable baseScriptTable;
				for (;;)
				{
					baseScriptTable = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							return baseScriptTable;
						case 1:
							if (bsr != null)
							{
								num = 2;
								continue;
							}
							return baseScriptTable;
						case 2:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return baseScriptTable;
							default:
							{
								if (false)
								{
								}
								ushort num2 = this.m_offsetBaseScriptListTable + bsr.BaseScriptOffset;
								baseScriptTable = new Table_BASE.BaseScriptTable(num2, this.m_bufTable);
								if (true)
								{
								}
								num = 0;
								continue;
							}
							}
							break;
						}
						break;
					}
				}
				return baseScriptTable;
			}

			// Token: 0x17000501 RID: 1281
			// (get) Token: 0x06000F61 RID: 3937 RVA: 0x000DE5D4 File Offset: 0x000DD5D4
			public ushort BaseScriptCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetBaseScriptListTable);
				}
			}

			// Token: 0x04000FD7 RID: 4055
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FD8 RID: 4056
			protected ushort m_offsetBaseScriptListTable;

			// Token: 0x02000242 RID: 578
			public enum FieldOffsets
			{
				// Token: 0x04000FDA RID: 4058
				BaseScriptCount,
				// Token: 0x04000FDB RID: 4059
				BaseScriptRecordArray = 2
			}
		}

		// Token: 0x02000243 RID: 579
		public class BaseScriptRecord
		{
			// Token: 0x06000F62 RID: 3938 RVA: 0x000DE620 File Offset: 0x000DD620
			public BaseScriptRecord(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetBaseScriptRecord = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x17000502 RID: 1282
			// (get) Token: 0x06000F63 RID: 3939 RVA: 0x000DE644 File Offset: 0x000DD644
			public ushort BaseScriptOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseScriptRecord + 4));
				}
			}

			// Token: 0x17000503 RID: 1283
			// (get) Token: 0x06000F64 RID: 3940 RVA: 0x000DE694 File Offset: 0x000DD694
			public OTTag BaseScriptTag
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
					return this.m_bufTable.GetTag((uint)this.m_offsetBaseScriptRecord);
				}
			}

			// Token: 0x04000FDC RID: 4060
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FDD RID: 4061
			protected ushort m_offsetBaseScriptRecord;

			// Token: 0x02000244 RID: 580
			public enum FieldOffsets
			{
				// Token: 0x04000FDF RID: 4063
				BaseScriptOffset = 4,
				// Token: 0x04000FE0 RID: 4064
				BaseScriptTag = 0
			}
		}

		// Token: 0x02000245 RID: 581
		public class BaseScriptTable
		{
			// Token: 0x06000F65 RID: 3941 RVA: 0x000DE6E0 File Offset: 0x000DD6E0
			public BaseScriptTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetBaseScriptTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06000F66 RID: 3942 RVA: 0x000DE704 File Offset: 0x000DD704
			public uint CalcLength()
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
				return (uint)(6 + this.BaseLangSysCount * 6);
			}

			// Token: 0x06000F67 RID: 3943 RVA: 0x000DE74C File Offset: 0x000DD74C
			public Table_BASE.BaseLangSysRecord GetBaseLangSysRecord(uint i)
			{
				Table_BASE.BaseLangSysRecord baseLangSysRecord;
				for (;;)
				{
					baseLangSysRecord = null;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							ushort num2 = 6;
							ushort num3 = (ushort)((long)(this.m_offsetBaseScriptTable + 6) + (long)((ulong)((uint)num2 * i)));
							baseLangSysRecord = new Table_BASE.BaseLangSysRecord(num3, this.m_bufTable);
							num = 2;
							continue;
						}
						case 1:
							IL_0026:
							if (i < (uint)this.BaseLangSysCount)
							{
								num = 0;
								continue;
							}
							goto IL_006C;
						case 2:
							goto IL_006C;
						}
						break;
						IL_006C:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0026;
						default:
							goto IL_0082;
						}
					}
				}
				IL_0082:
				if (false)
				{
				}
				return baseLangSysRecord;
			}

			// Token: 0x06000F68 RID: 3944 RVA: 0x000DE7E4 File Offset: 0x000DD7E4
			public Table_BASE.BaseValuesTable GetBaseValuesTable()
			{
				Table_BASE.BaseValuesTable baseValuesTable;
				for (;;)
				{
					baseValuesTable = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_005E;
						case 1:
							IL_001E:
							if (this.BaseValuesOffset != 0)
							{
								num = 2;
								continue;
							}
							goto IL_005E;
						case 2:
							baseValuesTable = new Table_BASE.BaseValuesTable(this.m_offsetBaseScriptTable + this.BaseValuesOffset, this.m_bufTable);
							num = 0;
							continue;
						}
						break;
						IL_005E:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001E;
						default:
							goto IL_0074;
						}
					}
				}
				IL_0074:
				if (true)
				{
				}
				if (false)
				{
				}
				return baseValuesTable;
			}

			// Token: 0x06000F69 RID: 3945 RVA: 0x000DE874 File Offset: 0x000DD874
			public Table_BASE.MinMaxTable GetDefaultMinMaxTable()
			{
				Table_BASE.MinMaxTable minMaxTable;
				for (;;)
				{
					minMaxTable = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							minMaxTable = new Table_BASE.MinMaxTable(this.m_offsetBaseScriptTable + this.DefaultMinMaxOffset, this.m_bufTable);
							num = 2;
							continue;
						case 1:
							IL_001E:
							if (this.DefaultMinMaxOffset != 0)
							{
								num = 0;
								continue;
							}
							goto IL_005E;
						case 2:
							goto IL_005E;
						}
						break;
						IL_005E:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001E;
						default:
							goto IL_0074;
						}
					}
				}
				IL_0074:
				if (true)
				{
				}
				if (false)
				{
				}
				return minMaxTable;
			}

			// Token: 0x06000F6A RID: 3946 RVA: 0x000DE904 File Offset: 0x000DD904
			public Table_BASE.MinMaxTable GetMinMaxTable(Table_BASE.BaseLangSysRecord blsr)
			{
				Table_BASE.MinMaxTable minMaxTable;
				for (;;)
				{
					minMaxTable = null;
					int num = 2;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							ushort num2 = this.m_offsetBaseScriptTable + blsr.MinMaxOffset;
							minMaxTable = new Table_BASE.MinMaxTable(num2, this.m_bufTable);
							num = 1;
							continue;
						}
						case 1:
							if (true)
							{
							}
							goto IL_0063;
						case 2:
							IL_001E:
							if (blsr != null)
							{
								num = 0;
								continue;
							}
							goto IL_0063;
						}
						break;
						IL_0063:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_001E;
						default:
							goto IL_0079;
						}
					}
				}
				IL_0079:
				if (false)
				{
				}
				return minMaxTable;
			}

			// Token: 0x17000504 RID: 1284
			// (get) Token: 0x06000F6B RID: 3947 RVA: 0x000DE994 File Offset: 0x000DD994
			public ushort BaseLangSysCount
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseScriptTable + 4));
				}
			}

			// Token: 0x17000505 RID: 1285
			// (get) Token: 0x06000F6C RID: 3948 RVA: 0x000DE9E4 File Offset: 0x000DD9E4
			public ushort BaseValuesOffset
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetBaseScriptTable);
				}
			}

			// Token: 0x17000506 RID: 1286
			// (get) Token: 0x06000F6D RID: 3949 RVA: 0x000DEA30 File Offset: 0x000DDA30
			public ushort DefaultMinMaxOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseScriptTable + 2));
				}
			}

			// Token: 0x04000FE1 RID: 4065
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FE2 RID: 4066
			protected ushort m_offsetBaseScriptTable;

			// Token: 0x02000246 RID: 582
			public enum FieldOffsets
			{
				// Token: 0x04000FE4 RID: 4068
				BaseLangSysCount = 4,
				// Token: 0x04000FE5 RID: 4069
				BaseLangSysRecords = 6,
				// Token: 0x04000FE6 RID: 4070
				BaseValuesOffset = 0,
				// Token: 0x04000FE7 RID: 4071
				DefaultMinMaxOffset = 2
			}
		}

		// Token: 0x02000247 RID: 583
		public class BaseTagListTable
		{
			// Token: 0x06000F6E RID: 3950 RVA: 0x000DEA80 File Offset: 0x000DDA80
			public BaseTagListTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetBaseTagListTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06000F6F RID: 3951 RVA: 0x000DEAA4 File Offset: 0x000DDAA4
			public uint CalcLength()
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
				return (uint)(2 + this.BaseTagCount * 4);
			}

			// Token: 0x06000F70 RID: 3952 RVA: 0x000DEAEC File Offset: 0x000DDAEC
			public OTTag GetBaselineTag(uint i)
			{
				OTTag ottag;
				for (;;)
				{
					for (;;)
					{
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
							ottag = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (i < (uint)this.BaseTagCount)
									{
										num = 1;
										continue;
									}
									return ottag;
								case 1:
									ottag = this.m_bufTable.GetTag((uint)(this.m_offsetBaseTagListTable + 2) + i * 4U);
									num = 2;
									continue;
								case 2:
									return ottag;
								}
								break;
							}
							break;
						}
						}
					}
				}
				return ottag;
			}

			// Token: 0x17000507 RID: 1287
			// (get) Token: 0x06000F71 RID: 3953 RVA: 0x000DEB7C File Offset: 0x000DDB7C
			public ushort BaseTagCount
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetBaseTagListTable);
				}
			}

			// Token: 0x04000FE8 RID: 4072
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FE9 RID: 4073
			protected ushort m_offsetBaseTagListTable;

			// Token: 0x02000248 RID: 584
			public enum FieldOffsets
			{
				// Token: 0x04000FEB RID: 4075
				BaselineTagArray = 2,
				// Token: 0x04000FEC RID: 4076
				BaseTagCount = 0
			}
		}

		// Token: 0x02000249 RID: 585
		public class BaseValuesTable
		{
			// Token: 0x06000F72 RID: 3954 RVA: 0x000DEBC8 File Offset: 0x000DDBC8
			public BaseValuesTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetBaseValuesTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06000F73 RID: 3955 RVA: 0x000DEBEC File Offset: 0x000DDBEC
			public uint CalcLength()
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
				return (uint)(4 + this.BaseCoordCount * 2);
			}

			// Token: 0x06000F74 RID: 3956 RVA: 0x000DEC34 File Offset: 0x000DDC34
			public ushort GetBaseCoordOffset(uint i)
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
				uint num = (uint)(this.m_offsetBaseValuesTable + 4) + i * 2U;
				return this.m_bufTable.GetUshort(num);
			}

			// Token: 0x06000F75 RID: 3957 RVA: 0x000DEC88 File Offset: 0x000DDC88
			public Table_BASE.BaseCoordTable GetBaseCoordTable(uint i)
			{
				Table_BASE.BaseCoordTable baseCoordTable;
				for (;;)
				{
					baseCoordTable = null;
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
						{
							ushort num2 = this.m_offsetBaseValuesTable + this.GetBaseCoordOffset(i);
							baseCoordTable = new Table_BASE.BaseCoordTable(num2, this.m_bufTable);
							goto IL_0074;
						}
						case 1:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0074;
							default:
								if (false)
								{
								}
								if (i < (uint)this.BaseCoordCount)
								{
									num = 0;
									continue;
								}
								return baseCoordTable;
							}
							break;
						case 2:
							return baseCoordTable;
						}
						break;
						IL_0074:
						if (true)
						{
						}
						num = 2;
					}
				}
				return baseCoordTable;
			}

			// Token: 0x17000508 RID: 1288
			// (get) Token: 0x06000F76 RID: 3958 RVA: 0x000DED20 File Offset: 0x000DDD20
			public ushort BaseCoordCount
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetBaseValuesTable + 2));
				}
			}

			// Token: 0x17000509 RID: 1289
			// (get) Token: 0x06000F77 RID: 3959 RVA: 0x000DED70 File Offset: 0x000DDD70
			public ushort DefaultIndex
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetBaseValuesTable);
				}
			}

			// Token: 0x04000FED RID: 4077
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FEE RID: 4078
			protected ushort m_offsetBaseValuesTable;

			// Token: 0x0200024A RID: 586
			public enum FieldOffsets
			{
				// Token: 0x04000FF0 RID: 4080
				BaseCoordCount = 2,
				// Token: 0x04000FF1 RID: 4081
				BaseCoordOffsets = 4,
				// Token: 0x04000FF2 RID: 4082
				DefaultIndex = 0
			}
		}

		// Token: 0x0200024B RID: 587
		public class FeatMinMaxRecord
		{
			// Token: 0x06000F78 RID: 3960 RVA: 0x000DEDBC File Offset: 0x000DDDBC
			public FeatMinMaxRecord(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetFeatMinMaxRecord = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x1700050A RID: 1290
			// (get) Token: 0x06000F79 RID: 3961 RVA: 0x000DEDE0 File Offset: 0x000DDDE0
			public OTTag FeatureTableTag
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
					return this.m_bufTable.GetTag((uint)this.m_offsetFeatMinMaxRecord);
				}
			}

			// Token: 0x1700050B RID: 1291
			// (get) Token: 0x06000F7A RID: 3962 RVA: 0x000DEE2C File Offset: 0x000DDE2C
			public ushort MaxCoordOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetFeatMinMaxRecord + 6));
				}
			}

			// Token: 0x1700050C RID: 1292
			// (get) Token: 0x06000F7B RID: 3963 RVA: 0x000DEE7C File Offset: 0x000DDE7C
			public ushort MinCoordOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetFeatMinMaxRecord + 4));
				}
			}

			// Token: 0x04000FF3 RID: 4083
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FF4 RID: 4084
			protected ushort m_offsetFeatMinMaxRecord;

			// Token: 0x0200024C RID: 588
			public enum FieldOffsets
			{
				// Token: 0x04000FF6 RID: 4086
				FeatureTableTag,
				// Token: 0x04000FF7 RID: 4087
				MaxCoordOffset = 6,
				// Token: 0x04000FF8 RID: 4088
				MinCoordOffset = 4
			}
		}

		// Token: 0x0200024D RID: 589
		public enum FieldOffsets
		{
			// Token: 0x04000FFA RID: 4090
			HorizAxisOffset = 4,
			// Token: 0x04000FFB RID: 4091
			Version = 0,
			// Token: 0x04000FFC RID: 4092
			VertAxisOffset = 6
		}

		// Token: 0x0200024E RID: 590
		public class MinMaxTable
		{
			// Token: 0x06000F7C RID: 3964 RVA: 0x000DEECC File Offset: 0x000DDECC
			public MinMaxTable(ushort offset, MBOBuffer bufTable)
			{
				this.m_offsetMinMaxTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x06000F7D RID: 3965 RVA: 0x000DEEF0 File Offset: 0x000DDEF0
			public uint CalcLength()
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
				return (uint)(6 + this.FeatMinMaxCount * 8);
			}

			// Token: 0x06000F7E RID: 3966 RVA: 0x000DEF38 File Offset: 0x000DDF38
			public Table_BASE.BaseCoordTable GetFeatMaxCoordTable(Table_BASE.FeatMinMaxRecord fmmr)
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_004D:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					goto IL_0038;
				}
				Table_BASE.BaseCoordTable baseCoordTable;
				for (;;)
				{
					IL_001E:
					switch (num)
					{
					case 0:
						return baseCoordTable;
					case 1:
						num = 3;
						continue;
					case 2:
						goto IL_004A;
					case 3:
						if (fmmr.MaxCoordOffset != 0)
						{
							num = 4;
							continue;
						}
						return baseCoordTable;
					case 4:
					{
						ushort num2 = this.m_offsetMinMaxTable + fmmr.MaxCoordOffset;
						baseCoordTable = new Table_BASE.BaseCoordTable(num2, this.m_bufTable);
						num = 0;
						continue;
					}
					}
					goto IL_0038;
				}
				IL_004A:
				if (fmmr != null)
				{
					goto IL_004D;
				}
				return baseCoordTable;
				IL_0038:
				if (true)
				{
				}
				baseCoordTable = null;
				num = 2;
				goto IL_001E;
			}

			// Token: 0x06000F7F RID: 3967 RVA: 0x000DEFEC File Offset: 0x000DDFEC
			public Table_BASE.BaseCoordTable GetFeatMinCoordTable(Table_BASE.FeatMinMaxRecord fmmr)
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_0045:
					num = 1;
					break;
				default:
					if (false)
					{
					}
					goto IL_0038;
				}
				Table_BASE.BaseCoordTable baseCoordTable;
				for (;;)
				{
					IL_001E:
					switch (num)
					{
					case 0:
						return baseCoordTable;
					case 1:
						num = 3;
						continue;
					case 2:
					{
						ushort num2 = this.m_offsetMinMaxTable + fmmr.MinCoordOffset;
						baseCoordTable = new Table_BASE.BaseCoordTable(num2, this.m_bufTable);
						num = 0;
						continue;
					}
					case 3:
						if (true)
						{
						}
						if (fmmr.MinCoordOffset != 0)
						{
							num = 2;
							continue;
						}
						return baseCoordTable;
					case 4:
						goto IL_0042;
					}
					goto IL_0038;
				}
				IL_0042:
				if (fmmr != null)
				{
					goto IL_0045;
				}
				return baseCoordTable;
				IL_0038:
				baseCoordTable = null;
				num = 4;
				goto IL_001E;
			}

			// Token: 0x06000F80 RID: 3968 RVA: 0x000DF0A0 File Offset: 0x000DE0A0
			public Table_BASE.FeatMinMaxRecord GetFeatMinMaxRecord(uint i)
			{
				Table_BASE.FeatMinMaxRecord featMinMaxRecord;
				for (;;)
				{
					IL_001E:
					int num3;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_0057:
						uint num = 8U;
						ushort num2 = (ushort)((uint)this.m_offsetMinMaxTable + i * num);
						featMinMaxRecord = new Table_BASE.FeatMinMaxRecord(num2, this.m_bufTable);
						if (true)
						{
						}
						num3 = 2;
						break;
					}
					default:
						if (false)
						{
						}
						featMinMaxRecord = null;
						num3 = 1;
						break;
					}
					for (;;)
					{
						switch (num3)
						{
						case 0:
							goto IL_0055;
						case 1:
							if (i < (uint)this.FeatMinMaxCount)
							{
								num3 = 0;
								continue;
							}
							return featMinMaxRecord;
						case 2:
							return featMinMaxRecord;
						}
						goto IL_001E;
					}
					IL_0055:
					goto IL_0057;
				}
				return featMinMaxRecord;
			}

			// Token: 0x06000F81 RID: 3969 RVA: 0x000DF134 File Offset: 0x000DE134
			public Table_BASE.BaseCoordTable GetMaxCoordTable()
			{
				Table_BASE.BaseCoordTable baseCoordTable;
				for (;;)
				{
					IL_001E:
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_005E:
						ushort num = this.m_offsetMinMaxTable + this.MaxCoordOffset;
						baseCoordTable = new Table_BASE.BaseCoordTable(num, this.m_bufTable);
						num2 = 1;
						break;
					}
					default:
						if (false)
						{
						}
						baseCoordTable = null;
						num2 = 0;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							if (this.MaxCoordOffset != 0)
							{
								num2 = 2;
								continue;
							}
							return baseCoordTable;
						case 1:
							return baseCoordTable;
						case 2:
							goto IL_0054;
						}
						goto IL_001E;
					}
					IL_0054:
					if (true)
					{
					}
					goto IL_005E;
				}
				return baseCoordTable;
			}

			// Token: 0x06000F82 RID: 3970 RVA: 0x000DF1C8 File Offset: 0x000DE1C8
			public Table_BASE.BaseCoordTable GetMinCoordTable()
			{
				Table_BASE.BaseCoordTable baseCoordTable;
				for (;;)
				{
					IL_001E:
					int num2;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
					{
						IL_005E:
						ushort num = this.m_offsetMinMaxTable + this.MinCoordOffset;
						baseCoordTable = new Table_BASE.BaseCoordTable(num, this.m_bufTable);
						num2 = 0;
						break;
					}
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						baseCoordTable = null;
						num2 = 1;
						break;
					}
					for (;;)
					{
						switch (num2)
						{
						case 0:
							return baseCoordTable;
						case 1:
							if (this.MinCoordOffset != 0)
							{
								num2 = 2;
								continue;
							}
							return baseCoordTable;
						case 2:
							goto IL_005C;
						}
						goto IL_001E;
					}
					IL_005C:
					goto IL_005E;
				}
				return baseCoordTable;
			}

			// Token: 0x1700050D RID: 1293
			// (get) Token: 0x06000F83 RID: 3971 RVA: 0x000DF25C File Offset: 0x000DE25C
			public ushort FeatMinMaxCount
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetMinMaxTable + 4));
				}
			}

			// Token: 0x1700050E RID: 1294
			// (get) Token: 0x06000F84 RID: 3972 RVA: 0x000DF2AC File Offset: 0x000DE2AC
			public ushort MaxCoordOffset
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
					return this.m_bufTable.GetUshort((uint)(this.m_offsetMinMaxTable + 2));
				}
			}

			// Token: 0x1700050F RID: 1295
			// (get) Token: 0x06000F85 RID: 3973 RVA: 0x000DF2FC File Offset: 0x000DE2FC
			public ushort MinCoordOffset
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
					return this.m_bufTable.GetUshort((uint)this.m_offsetMinMaxTable);
				}
			}

			// Token: 0x04000FFD RID: 4093
			protected MBOBuffer m_bufTable;

			// Token: 0x04000FFE RID: 4094
			protected ushort m_offsetMinMaxTable;

			// Token: 0x0200024F RID: 591
			public enum FieldOffsets
			{
				// Token: 0x04001000 RID: 4096
				FeatMinMaxCount = 4,
				// Token: 0x04001001 RID: 4097
				FeatMinMaxRecords = 6,
				// Token: 0x04001002 RID: 4098
				MaxCoordOffset = 2,
				// Token: 0x04001003 RID: 4099
				MinCoordOffset = 0
			}
		}
	}
}
