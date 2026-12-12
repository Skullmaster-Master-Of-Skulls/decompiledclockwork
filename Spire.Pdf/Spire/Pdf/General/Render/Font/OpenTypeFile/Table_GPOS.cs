using System;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Font.OpenTypeLookup;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x020002A7 RID: 679
	public class Table_GPOS : OpenTypeTable
	{
		// Token: 0x060011AF RID: 4527 RVA: 0x000F09D4 File Offset: 0x000EF9D4
		public Table_GPOS(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x060011B0 RID: 4528 RVA: 0x000F09EC File Offset: 0x000EF9EC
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
					this.m_cache = new Table_GPOS.GPOS_cache();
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
					break;
				default:
					if (false)
					{
					}
					num = 2;
					break;
				}
			}
			IL_006F:
			return this.m_cache;
		}

		// Token: 0x060011B1 RID: 4529 RVA: 0x000F0A70 File Offset: 0x000EFA70
		public FeatureListTable GetFeatureListTable()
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
			return new FeatureListTable(this.FeatureListOffset, this.m_bufTable);
		}

		// Token: 0x060011B2 RID: 4530 RVA: 0x000F0ABC File Offset: 0x000EFABC
		public LookupListTable GetLookupListTable()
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
			return new LookupListTable(this.LookupListOffset, this.m_bufTable, this.m_tag);
		}

		// Token: 0x060011B3 RID: 4531 RVA: 0x000F0B10 File Offset: 0x000EFB10
		public ushort GetMaxContext()
		{
			switch (0)
			{
			default:
			{
				ushort num;
				for (;;)
				{
					num = 0;
					FeatureListTable featureListTable = this.GetFeatureListTable();
					int num2 = 12;
					for (;;)
					{
						uint num4;
						switch (num2)
						{
						case 0:
						{
							uint num3;
							num3 += 1U;
							num2 = 11;
							continue;
						}
						case 1:
							goto IL_0071;
						case 2:
						{
							FeatureTable featureTable;
							if (num4 >= (uint)featureTable.LookupCount)
							{
								num2 = 0;
								continue;
							}
							ushort lookupListIndex = featureTable.GetLookupListIndex(num4);
							ushort maxContextFromLookup = this.GetMaxContextFromLookup((uint)lookupListIndex);
							num2 = 5;
							continue;
						}
						case 3:
						{
							uint num3 = 0U;
							num2 = 4;
							continue;
						}
						case 4:
							goto IL_00D6;
						case 5:
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return num;
							default:
							{
								if (false)
								{
								}
								ushort maxContextFromLookup;
								if (maxContextFromLookup > num)
								{
									num2 = 10;
									continue;
								}
								goto IL_00A0;
							}
							}
							break;
						case 6:
							goto IL_0071;
						case 7:
							goto IL_00A0;
						case 8:
						{
							uint num3;
							if (num3 >= (uint)featureListTable.FeatureCount)
							{
								num2 = 9;
								continue;
							}
							FeatureListTable.FeatureRecord featureRecord = featureListTable.GetFeatureRecord(num3);
							FeatureTable featureTable = featureListTable.GetFeatureTable(featureRecord);
							num4 = 0U;
							num2 = 1;
							continue;
						}
						case 9:
							return num;
						case 10:
						{
							ushort maxContextFromLookup;
							num = maxContextFromLookup;
							num2 = 7;
							continue;
						}
						case 11:
							goto IL_00D6;
						case 12:
							if (featureListTable != null)
							{
								num2 = 3;
								continue;
							}
							return num;
						}
						break;
						IL_0071:
						num2 = 2;
						continue;
						IL_00A0:
						num4 += 1U;
						num2 = 6;
						continue;
						IL_00D6:
						num2 = 8;
					}
				}
				return num;
			}
			}
		}

		// Token: 0x060011B4 RID: 4532 RVA: 0x000F0CAC File Offset: 0x000EFCAC
		protected ushort GetMaxContextFromLookup(uint iLookup)
		{
			switch (0)
			{
			default:
			{
				ushort num;
				for (;;)
				{
					num = 0;
					LookupListTable lookupListTable = this.GetLookupListTable();
					int num2 = 2;
					for (;;)
					{
						uint num3;
						ushort num4;
						switch (num2)
						{
						case 0:
							goto IL_0090;
						case 1:
							goto IL_005E;
						case 2:
							if (lookupListTable != null)
							{
								num2 = 3;
								continue;
							}
							return num;
						case 3:
						{
							LookupTable lookupTable = lookupListTable.GetLookupTable(iLookup);
							num3 = 0U;
							num2 = 5;
							continue;
						}
						case 4:
							if (num >= num4)
							{
								goto IL_005E;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_010D;
							default:
								if (false)
								{
								}
								num2 = 7;
								continue;
							}
							break;
						case 5:
							goto IL_0090;
						case 6:
						{
							LookupTable lookupTable;
							if (num3 >= (uint)lookupTable.SubTableCount)
							{
								num2 = 8;
								continue;
							}
							num4 = (ushort)lookupTable.GetSubTable(num3).GetMaxContextLength();
							num2 = 4;
							continue;
						}
						case 7:
							goto IL_010D;
						case 8:
							goto IL_00B1;
						}
						break;
						IL_005E:
						num3 += 1U;
						num2 = 0;
						continue;
						IL_0090:
						num2 = 6;
						continue;
						IL_010D:
						num = num4;
						num2 = 1;
					}
				}
				IL_00B1:
				if (true)
				{
				}
				return num;
			}
			}
		}

		// Token: 0x060011B5 RID: 4533 RVA: 0x000F0DCC File Offset: 0x000EFDCC
		public ScriptListTable GetScriptListTable()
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
			return new ScriptListTable(this.ScriptListOffset, this.m_bufTable);
		}

		// Token: 0x170005D0 RID: 1488
		// (get) Token: 0x060011B6 RID: 4534 RVA: 0x000F0E18 File Offset: 0x000EFE18
		public ushort FeatureListOffset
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

		// Token: 0x170005D1 RID: 1489
		// (get) Token: 0x060011B7 RID: 4535 RVA: 0x000F0E60 File Offset: 0x000EFE60
		public ushort LookupListOffset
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
				return this.m_bufTable.GetUshort(8U);
			}
		}

		// Token: 0x170005D2 RID: 1490
		// (get) Token: 0x060011B8 RID: 4536 RVA: 0x000F0EA8 File Offset: 0x000EFEA8
		public ushort ScriptListOffset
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

		// Token: 0x170005D3 RID: 1491
		// (get) Token: 0x060011B9 RID: 4537 RVA: 0x000F0EF0 File Offset: 0x000EFEF0
		public OTFixed Version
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
				return this.m_bufTable.GetFixed(0U);
			}
		}

		// Token: 0x020002A8 RID: 680
		public class AnchorTable
		{
			// Token: 0x060011BA RID: 4538 RVA: 0x000F0F38 File Offset: 0x000EFF38
			public AnchorTable(uint offset, MBOBuffer bufTable)
			{
				this.m_offsetAnchorTable = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x060011BB RID: 4539 RVA: 0x000F0F5C File Offset: 0x000EFF5C
			public Table_GPOS.AnchorTable.AnchorFormat1 GetAnchorFormat1()
			{
				int num = 0;
				if (this.AnchorFormat == 1)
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
						return new Table_GPOS.AnchorTable.AnchorFormat1(this.m_offsetAnchorTable, this.m_bufTable);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException(PdfNamedAction.b("\u187d\uef7f\uf081\ue983\ue785ﲇꪉ\ue28b\ue18d\ue48f늑ꖓ", num));
			}

			// Token: 0x060011BC RID: 4540 RVA: 0x000F0FD0 File Offset: 0x000EFFD0
			public Table_GPOS.AnchorTable.AnchorFormat2 GetAnchorFormat2()
			{
				int num = 2;
				if (this.AnchorFormat == 2)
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
						return new Table_GPOS.AnchorTable.AnchorFormat2(this.m_offsetAnchorTable, this.m_bufTable);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException(PdfNamedAction.b("\ue67f\ued81\uf683\ueb85\ue987ﺉ겋\ue08dﾏ\ue691뒓꒕", num));
			}

			// Token: 0x060011BD RID: 4541 RVA: 0x000F1044 File Offset: 0x000F0044
			public Table_GPOS.AnchorTable.AnchorFormat3 GetAnchorFormat3()
			{
				int num = 7;
				if (this.AnchorFormat == 3)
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
						return new Table_GPOS.AnchorTable.AnchorFormat3(this.m_offsetAnchorTable, this.m_bufTable);
					}
				}
				throw new InvalidOperationException(PdfNamedAction.b("\ue384\ue886ﮈ\ue68a\uec8cﮎ놐ﶒ杖\ue396릘ꢚ", num));
			}

			// Token: 0x170005D4 RID: 1492
			// (get) Token: 0x060011BE RID: 4542 RVA: 0x000F10B8 File Offset: 0x000F00B8
			public ushort AnchorFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetAnchorTable);
				}
			}

			// Token: 0x040011A7 RID: 4519
			protected MBOBuffer m_bufTable;

			// Token: 0x040011A8 RID: 4520
			protected uint m_offsetAnchorTable;

			// Token: 0x020002A9 RID: 681
			public class AnchorFormat1
			{
				// Token: 0x060011BF RID: 4543 RVA: 0x000F1104 File Offset: 0x000F0104
				public AnchorFormat1(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetAnchorTable = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060011C0 RID: 4544 RVA: 0x000F1128 File Offset: 0x000F0128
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
					return 6U;
				}

				// Token: 0x170005D5 RID: 1493
				// (get) Token: 0x060011C1 RID: 4545 RVA: 0x000F1164 File Offset: 0x000F0164
				public ushort AnchorFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable);
					}
				}

				// Token: 0x170005D6 RID: 1494
				// (get) Token: 0x060011C2 RID: 4546 RVA: 0x000F11B0 File Offset: 0x000F01B0
				public ushort XCoordinate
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 2U);
					}
				}

				// Token: 0x170005D7 RID: 1495
				// (get) Token: 0x060011C3 RID: 4547 RVA: 0x000F1200 File Offset: 0x000F0200
				public ushort YCoordinate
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 4U);
					}
				}

				// Token: 0x040011A9 RID: 4521
				protected MBOBuffer m_bufTable;

				// Token: 0x040011AA RID: 4522
				protected uint m_offsetAnchorTable;

				// Token: 0x020002AA RID: 682
				public enum FieldOffsets
				{
					// Token: 0x040011AC RID: 4524
					AnchorFormat,
					// Token: 0x040011AD RID: 4525
					XCoordinate = 2,
					// Token: 0x040011AE RID: 4526
					YCoordinate = 4
				}
			}

			// Token: 0x020002AB RID: 683
			public class AnchorFormat2
			{
				// Token: 0x060011C4 RID: 4548 RVA: 0x000F1250 File Offset: 0x000F0250
				public AnchorFormat2(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetAnchorTable = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060011C5 RID: 4549 RVA: 0x000F1274 File Offset: 0x000F0274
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
					return 8U;
				}

				// Token: 0x170005D8 RID: 1496
				// (get) Token: 0x060011C6 RID: 4550 RVA: 0x000F12B0 File Offset: 0x000F02B0
				public ushort AnchorFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable);
					}
				}

				// Token: 0x170005D9 RID: 1497
				// (get) Token: 0x060011C7 RID: 4551 RVA: 0x000F12FC File Offset: 0x000F02FC
				public ushort AnchorPoint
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 6U);
					}
				}

				// Token: 0x170005DA RID: 1498
				// (get) Token: 0x060011C8 RID: 4552 RVA: 0x000F134C File Offset: 0x000F034C
				public ushort XCoordinate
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 2U);
					}
				}

				// Token: 0x170005DB RID: 1499
				// (get) Token: 0x060011C9 RID: 4553 RVA: 0x000F139C File Offset: 0x000F039C
				public ushort YCoordinate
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 4U);
					}
				}

				// Token: 0x040011AF RID: 4527
				protected MBOBuffer m_bufTable;

				// Token: 0x040011B0 RID: 4528
				protected uint m_offsetAnchorTable;

				// Token: 0x020002AC RID: 684
				public enum FieldOffsets
				{
					// Token: 0x040011B2 RID: 4530
					AnchorFormat,
					// Token: 0x040011B3 RID: 4531
					AnchorPoint = 6,
					// Token: 0x040011B4 RID: 4532
					XCoordinate = 2,
					// Token: 0x040011B5 RID: 4533
					YCoordinate = 4
				}
			}

			// Token: 0x020002AD RID: 685
			public class AnchorFormat3
			{
				// Token: 0x060011CA RID: 4554 RVA: 0x000F13EC File Offset: 0x000F03EC
				public AnchorFormat3(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetAnchorTable = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060011CB RID: 4555 RVA: 0x000F1410 File Offset: 0x000F0410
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
					return 10U;
				}

				// Token: 0x060011CC RID: 4556 RVA: 0x000F1450 File Offset: 0x000F0450
				public DeviceTable GetXDeviceTable()
				{
					DeviceTable deviceTable;
					for (;;)
					{
						IL_0014:
						deviceTable = null;
						if (true)
						{
						}
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_0054:
							deviceTable = new DeviceTable(this.m_offsetAnchorTable + (uint)this.XDeviceTableOffset, this.m_bufTable);
							num = 0;
							break;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								return deviceTable;
							case 1:
								goto IL_0052;
							case 2:
								if (this.XDeviceTableOffset != 0)
								{
									num = 1;
									continue;
								}
								return deviceTable;
							}
							goto IL_0014;
						}
						IL_0052:
						goto IL_0054;
					}
					return deviceTable;
				}

				// Token: 0x060011CD RID: 4557 RVA: 0x000F14E0 File Offset: 0x000F04E0
				public DeviceTable GetYDeviceTable()
				{
					DeviceTable deviceTable;
					for (;;)
					{
						IL_0014:
						deviceTable = null;
						int num;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							IL_004C:
							deviceTable = new DeviceTable(this.m_offsetAnchorTable + (uint)this.YDeviceTableOffset, this.m_bufTable);
							if (true)
							{
							}
							num = 0;
							break;
						default:
							if (false)
							{
							}
							num = 2;
							break;
						}
						for (;;)
						{
							switch (num)
							{
							case 0:
								return deviceTable;
							case 1:
								goto IL_004A;
							case 2:
								if (this.YDeviceTableOffset != 0)
								{
									num = 1;
									continue;
								}
								return deviceTable;
							}
							goto IL_0014;
						}
						IL_004A:
						goto IL_004C;
					}
					return deviceTable;
				}

				// Token: 0x170005DC RID: 1500
				// (get) Token: 0x060011CE RID: 4558 RVA: 0x000F1570 File Offset: 0x000F0570
				public ushort AnchorFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable);
					}
				}

				// Token: 0x170005DD RID: 1501
				// (get) Token: 0x060011CF RID: 4559 RVA: 0x000F15BC File Offset: 0x000F05BC
				public ushort XCoordinate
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 2U);
					}
				}

				// Token: 0x170005DE RID: 1502
				// (get) Token: 0x060011D0 RID: 4560 RVA: 0x000F160C File Offset: 0x000F060C
				public ushort XDeviceTableOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 6U);
					}
				}

				// Token: 0x170005DF RID: 1503
				// (get) Token: 0x060011D1 RID: 4561 RVA: 0x000F165C File Offset: 0x000F065C
				public ushort YCoordinate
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 4U);
					}
				}

				// Token: 0x170005E0 RID: 1504
				// (get) Token: 0x060011D2 RID: 4562 RVA: 0x000F16AC File Offset: 0x000F06AC
				public ushort YDeviceTableOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetAnchorTable + 8U);
					}
				}

				// Token: 0x040011B6 RID: 4534
				protected MBOBuffer m_bufTable;

				// Token: 0x040011B7 RID: 4535
				protected uint m_offsetAnchorTable;

				// Token: 0x020002AE RID: 686
				public enum FieldOffsets
				{
					// Token: 0x040011B9 RID: 4537
					AnchorFormat,
					// Token: 0x040011BA RID: 4538
					XCoordinate = 2,
					// Token: 0x040011BB RID: 4539
					XDeviceTableOffset = 6,
					// Token: 0x040011BC RID: 4540
					YCoordinate = 4,
					// Token: 0x040011BD RID: 4541
					YDeviceTableOffset = 8
				}
			}

			// Token: 0x020002AF RID: 687
			public enum FieldOffsets
			{
				// Token: 0x040011BF RID: 4543
				AnchorFormat
			}
		}

		// Token: 0x020002B0 RID: 688
		public class ChainContextPos : SubTable
		{
			// Token: 0x060011D3 RID: 4563 RVA: 0x000F16FC File Offset: 0x000F06FC
			public ChainContextPos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetChainContextPos = offset;
			}

			// Token: 0x060011D4 RID: 4564 RVA: 0x000F1718 File Offset: 0x000F0718
			public Table_GPOS.ChainContextPos.ChainContextPosFormat1 GetChainContextPosFormat1()
			{
				int num = 5;
				while (this.PosFormat == 1)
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
						return new Table_GPOS.ChainContextPos.ChainContextPosFormat1(this.m_offsetChainContextPos, this.m_bufTable);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException(PdfNamedAction.b("\ue582\uea84\uf586\ue488\uea8a歷꾎ﾐﲒ\ue194랖ꢘ", num));
			}

			// Token: 0x060011D5 RID: 4565 RVA: 0x000F178C File Offset: 0x000F078C
			public Table_GPOS.ChainContextPos.ChainContextPosFormat2 GetChainContextPosFormat2()
			{
				int num = 12;
				while (this.PosFormat == 2)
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
						return new Table_GPOS.ChainContextPos.ChainContextPosFormat2(this.m_offsetChainContextPos, this.m_bufTable);
					}
				}
				if (true)
				{
				}
				throw new InvalidOperationException(PdfNamedAction.b("\uec89\ue38bﲍﶏ\uf391\ue093뚕\uf697\uf599\ue89b뺝銟", num));
			}

			// Token: 0x060011D6 RID: 4566 RVA: 0x000F1800 File Offset: 0x000F0800
			public Table_GPOS.ChainContextPos.ChainContextPosFormat3 GetChainContextPosFormat3()
			{
				int num = 14;
				while (this.PosFormat == 3)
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
						return new Table_GPOS.ChainContextPos.ChainContextPosFormat3(this.m_offsetChainContextPos, this.m_bufTable);
					}
				}
				throw new InvalidOperationException(PdfNamedAction.b("\uea8b\ue18d\ue28fﾑ\uf593\ue295뢗\uf499\uf39b\uea9d肟醡", num));
			}

			// Token: 0x060011D7 RID: 4567 RVA: 0x000F1874 File Offset: 0x000F0874
			public override uint GetMaxContextLength()
			{
				switch (0)
				{
				default:
				{
					uint num;
					for (;;)
					{
						num = 0U;
						int num2 = 6;
						for (;;)
						{
							uint num4;
							uint num6;
							uint num7;
							switch (num2)
							{
							case 0:
							{
								uint num3;
								Table_GPOS.ChainContextPos.ChainContextPosFormat2 chainContextPosFormat;
								if (num3 >= (uint)chainContextPosFormat.ChainPosClassSetCount)
								{
									num2 = 9;
									continue;
								}
								Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassSet chainPosClassSetTable = chainContextPosFormat.GetChainPosClassSetTable(num3);
								num4 = 0U;
								num2 = 27;
								continue;
							}
							case 1:
								goto IL_0254;
							case 2:
								goto IL_00C1;
							case 3:
							{
								uint num5;
								if (num5 > num)
								{
									num2 = 24;
									continue;
								}
								return num;
							}
							case 4:
							{
								Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRuleSet chainPosRuleSetTable;
								if (num6 >= (uint)chainPosRuleSetTable.ChainPosRuleCount)
								{
									num2 = 18;
									continue;
								}
								Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRule chainPosRuleTable = chainPosRuleSetTable.GetChainPosRuleTable(num6);
								num7 = (uint)(chainPosRuleTable.InputGlyphCount + chainPosRuleTable.LookaheadGlyphCount);
								num2 = 11;
								continue;
							}
							case 5:
							{
								Table_GPOS.ChainContextPos.ChainContextPosFormat2 chainContextPosFormat = this.GetChainContextPosFormat2();
								uint num3 = 0U;
								num2 = 28;
								continue;
							}
							case 6:
								if (this.PosFormat == 1)
								{
									num2 = 7;
									continue;
								}
								if (true)
								{
								}
								num2 = 25;
								continue;
							case 7:
							{
								Table_GPOS.ChainContextPos.ChainContextPosFormat1 chainContextPosFormat2 = this.GetChainContextPosFormat1();
								uint num8 = 0U;
								num2 = 26;
								continue;
							}
							case 8:
								goto IL_02BE;
							case 9:
								return num;
							case 10:
								if (this.PosFormat == 3)
								{
									num2 = 13;
									continue;
								}
								return num;
							case 11:
								goto IL_0171;
							case 12:
								goto IL_0187;
							case 13:
							{
								Table_GPOS.ChainContextPos.ChainContextPosFormat3 chainContextPosFormat3 = this.GetChainContextPosFormat3();
								uint num5 = (uint)(chainContextPosFormat3.InputGlyphCount + chainContextPosFormat3.LookaheadGlyphCount);
								num2 = 3;
								continue;
							}
							case 14:
								goto IL_0298;
							case 15:
							{
								uint num9;
								if (num9 > num)
								{
									num2 = 23;
									continue;
								}
								goto IL_0187;
							}
							case 16:
							{
								Table_GPOS.ChainContextPos.ChainContextPosFormat1 chainContextPosFormat2;
								uint num8;
								if (num8 >= (uint)chainContextPosFormat2.ChainPosRuleSetCount)
								{
									num2 = 20;
									continue;
								}
								Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRuleSet chainPosRuleSetTable = chainContextPosFormat2.GetChainPosRuleSetTable(num8);
								num6 = 0U;
								num2 = 29;
								continue;
							}
							case 17:
							{
								Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassSet chainPosClassSetTable;
								if (num4 >= (uint)chainPosClassSetTable.ChainPosClassRuleCount)
								{
									num2 = 22;
									continue;
								}
								Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassRule chainPosClassRuleTable = chainPosClassSetTable.GetChainPosClassRuleTable(num4);
								uint num9 = (uint)(chainPosClassRuleTable.InputGlyphCount + chainPosClassRuleTable.LookaheadGlyphCount);
								num2 = 15;
								continue;
							}
							case 18:
							{
								uint num8;
								num8 += 1U;
								num2 = 14;
								continue;
							}
							case 19:
								goto IL_01F5;
							case 20:
								return num;
							case 21:
								num = num7;
								num2 = 30;
								continue;
							case 22:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0171;
								default:
								{
									if (false)
									{
									}
									uint num3;
									num3 += 1U;
									num2 = 8;
									continue;
								}
								}
								break;
							case 23:
							{
								uint num9;
								num = num9;
								num2 = 12;
								continue;
							}
							case 24:
							{
								uint num5;
								num = num5;
								num2 = 1;
								continue;
							}
							case 25:
								if (this.PosFormat == 2)
								{
									num2 = 5;
									continue;
								}
								num2 = 10;
								continue;
							case 26:
								goto IL_0298;
							case 27:
								goto IL_00C1;
							case 28:
								goto IL_02BE;
							case 29:
								goto IL_01F5;
							case 30:
								goto IL_0127;
							}
							break;
							IL_00C1:
							num2 = 17;
							continue;
							IL_0127:
							num6 += 1U;
							num2 = 19;
							continue;
							IL_0171:
							if (num7 > num)
							{
								num2 = 21;
								continue;
							}
							goto IL_0127;
							IL_0187:
							num4 += 1U;
							num2 = 2;
							continue;
							IL_01F5:
							num2 = 4;
							continue;
							IL_0298:
							num2 = 16;
							continue;
							IL_02BE:
							num2 = 0;
						}
					}
					IL_0254:
					return num;
				}
				}
			}

			// Token: 0x170005E1 RID: 1505
			// (get) Token: 0x060011D8 RID: 4568 RVA: 0x000F1C18 File Offset: 0x000F0C18
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetChainContextPos);
				}
			}

			// Token: 0x040011C0 RID: 4544
			protected uint m_offsetChainContextPos;

			// Token: 0x020002B2 RID: 690
			public class ChainContextPosFormat1
			{
				// Token: 0x060011DB RID: 4571 RVA: 0x000F1C88 File Offset: 0x000F0C88
				public ChainContextPosFormat1(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetChainContextPos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060011DC RID: 4572 RVA: 0x000F1CAC File Offset: 0x000F0CAC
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
					return (uint)(6 + this.ChainPosRuleSetCount * 2);
				}

				// Token: 0x060011DD RID: 4573 RVA: 0x000F1CF4 File Offset: 0x000F0CF4
				public ushort GetChainPosRuleSetOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 6U + i * 2U);
				}

				// Token: 0x060011DE RID: 4574 RVA: 0x000F1D48 File Offset: 0x000F0D48
				public Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRuleSet GetChainPosRuleSetTable(uint i)
				{
					Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRuleSet chainPosRuleSet;
					for (;;)
					{
						for (;;)
						{
							chainPosRuleSet = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									return chainPosRuleSet;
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
										chainPosRuleSet = new Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRuleSet(this.m_offsetChainContextPos + (uint)this.GetChainPosRuleSetOffset(i), this.m_bufTable);
										if (true)
										{
										}
										num = 0;
										continue;
									}
									break;
								case 2:
									if (i < (uint)this.ChainPosRuleSetCount)
									{
										num = 1;
										continue;
									}
									return chainPosRuleSet;
								}
								break;
							}
						}
					}
					return chainPosRuleSet;
				}

				// Token: 0x060011DF RID: 4575 RVA: 0x000F1DDC File Offset: 0x000F0DDC
				public CoverageTable GetCoverageTable()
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
					return new CoverageTable(this.m_offsetChainContextPos + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x170005E2 RID: 1506
				// (get) Token: 0x060011E0 RID: 4576 RVA: 0x000F1E30 File Offset: 0x000F0E30
				public ushort ChainPosRuleSetCount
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 4U);
					}
				}

				// Token: 0x170005E3 RID: 1507
				// (get) Token: 0x060011E1 RID: 4577 RVA: 0x000F1E80 File Offset: 0x000F0E80
				public ushort CoverageOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 2U);
					}
				}

				// Token: 0x170005E4 RID: 1508
				// (get) Token: 0x060011E2 RID: 4578 RVA: 0x000F1ED0 File Offset: 0x000F0ED0
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos);
					}
				}

				// Token: 0x040011C6 RID: 4550
				protected MBOBuffer m_bufTable;

				// Token: 0x040011C7 RID: 4551
				protected uint m_offsetChainContextPos;

				// Token: 0x020002B3 RID: 691
				public class ChainPosRule
				{
					// Token: 0x060011E3 RID: 4579 RVA: 0x000F1F1C File Offset: 0x000F0F1C
					public ChainPosRule(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetChainPosRule = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x060011E4 RID: 4580 RVA: 0x000F1F40 File Offset: 0x000F0F40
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
						return (uint)(2 + this.BacktrackGlyphCount * 2 + 2 + (this.InputGlyphCount - 1) * 2 + 2 + this.LookaheadGlyphCount * 2 + 2 + this.PosCount * 4);
					}

					// Token: 0x060011E5 RID: 4581 RVA: 0x000F1FA8 File Offset: 0x000F0FA8
					public ushort GetBacktrackGlyphID(uint i)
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
						uint num = this.m_offsetChainPosRule + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x060011E6 RID: 4582 RVA: 0x000F1FFC File Offset: 0x000F0FFC
					public ushort GetInputGlyphID(uint i)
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
						uint num = (uint)((ulong)(this.m_offsetChainPosRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL) + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x060011E7 RID: 4583 RVA: 0x000F2060 File Offset: 0x000F1060
					public ushort GetLookaheadGlyphID(uint i)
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
						uint num = (uint)((ulong)(this.m_offsetChainPosRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL) + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x060011E8 RID: 4584 RVA: 0x000F20D4 File Offset: 0x000F10D4
					public Table_GPOS.ChainContextPos.PosLookupRecord GetPosLookupRecord(uint i)
					{
						Table_GPOS.ChainContextPos.PosLookupRecord posLookupRecord;
						for (;;)
						{
							for (;;)
							{
								posLookupRecord = null;
								int num = 0;
								for (;;)
								{
									switch (num)
									{
									case 0:
										if (i < (uint)this.PosCount)
										{
											num = 2;
											continue;
										}
										goto IL_0095;
									case 1:
										goto IL_008B;
									case 2:
									{
										uint num2 = (uint)((ulong)(this.m_offsetChainPosRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)) + 2UL) + i * 4U;
										posLookupRecord = new Table_GPOS.ChainContextPos.PosLookupRecord(num2, this.m_bufTable);
										num = 1;
										continue;
									}
									}
									break;
								}
							}
							IL_0095:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_00AB;
							}
							IL_008B:
							if (true)
							{
							}
							goto IL_0095;
						}
						IL_00AB:
						if (false)
						{
						}
						return posLookupRecord;
					}

					// Token: 0x170005E5 RID: 1509
					// (get) Token: 0x060011E9 RID: 4585 RVA: 0x000F2194 File Offset: 0x000F1194
					public ushort BacktrackGlyphCount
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
							return this.m_bufTable.GetUshort(this.m_offsetChainPosRule);
						}
					}

					// Token: 0x170005E6 RID: 1510
					// (get) Token: 0x060011EA RID: 4586 RVA: 0x000F21E0 File Offset: 0x000F11E0
					public ushort InputGlyphCount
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
							uint num = this.m_offsetChainPosRule + 2U + (uint)(this.BacktrackGlyphCount * 2);
							return this.m_bufTable.GetUshort(num);
						}
					}

					// Token: 0x170005E7 RID: 1511
					// (get) Token: 0x060011EB RID: 4587 RVA: 0x000F223C File Offset: 0x000F123C
					public ushort LookaheadGlyphCount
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
							uint num = (uint)((ulong)(this.m_offsetChainPosRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)));
							return this.m_bufTable.GetUshort(num);
						}
					}

					// Token: 0x170005E8 RID: 1512
					// (get) Token: 0x060011EC RID: 4588 RVA: 0x000F22A8 File Offset: 0x000F12A8
					public ushort PosCount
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
							uint num = (uint)((ulong)(this.m_offsetChainPosRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)));
							return this.m_bufTable.GetUshort(num);
						}
					}

					// Token: 0x040011C8 RID: 4552
					protected MBOBuffer m_bufTable;

					// Token: 0x040011C9 RID: 4553
					protected uint m_offsetChainPosRule;

					// Token: 0x020002B4 RID: 692
					public enum FieldOffsets
					{
						// Token: 0x040011CB RID: 4555
						BacktrackGlyphCount,
						// Token: 0x040011CC RID: 4556
						BacktrackGlyphIDs = 2
					}
				}

				// Token: 0x020002B5 RID: 693
				public class ChainPosRuleSet
				{
					// Token: 0x060011ED RID: 4589 RVA: 0x000F2320 File Offset: 0x000F1320
					public ChainPosRuleSet(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetChainPosRuleSet = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x060011EE RID: 4590 RVA: 0x000F2344 File Offset: 0x000F1344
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
						return (uint)(2 + this.ChainPosRuleCount * 2);
					}

					// Token: 0x060011EF RID: 4591 RVA: 0x000F238C File Offset: 0x000F138C
					public ushort GetChainPosRuleOffset(uint i)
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
						uint num = this.m_offsetChainPosRuleSet + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x060011F0 RID: 4592 RVA: 0x000F23E0 File Offset: 0x000F13E0
					public Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRule GetChainPosRuleTable(uint i)
					{
						Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRule chainPosRule;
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
								chainPosRule = null;
								break;
							}
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									return chainPosRule;
								case 1:
								{
									uint num2 = this.m_offsetChainPosRuleSet + (uint)this.GetChainPosRuleOffset(i);
									chainPosRule = new Table_GPOS.ChainContextPos.ChainContextPosFormat1.ChainPosRule(num2, this.m_bufTable);
									if (true)
									{
									}
									num = 0;
									continue;
								}
								case 2:
									if (i < (uint)this.ChainPosRuleCount)
									{
										num = 1;
										continue;
									}
									return chainPosRule;
								}
								break;
							}
						}
						return chainPosRule;
					}

					// Token: 0x170005E9 RID: 1513
					// (get) Token: 0x060011F1 RID: 4593 RVA: 0x000F2478 File Offset: 0x000F1478
					public ushort ChainPosRuleCount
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
							return this.m_bufTable.GetUshort(this.m_offsetChainPosRuleSet);
						}
					}

					// Token: 0x040011CD RID: 4557
					protected MBOBuffer m_bufTable;

					// Token: 0x040011CE RID: 4558
					protected uint m_offsetChainPosRuleSet;

					// Token: 0x020002B6 RID: 694
					public enum FieldOffsets
					{
						// Token: 0x040011D0 RID: 4560
						ChainPosRuleCount,
						// Token: 0x040011D1 RID: 4561
						ChainPosRuleOffsets = 2
					}
				}

				// Token: 0x020002B7 RID: 695
				public enum FieldOffsets
				{
					// Token: 0x040011D3 RID: 4563
					ChainPosRuleSetCount = 4,
					// Token: 0x040011D4 RID: 4564
					ChainPosRuleSetOffsets = 6,
					// Token: 0x040011D5 RID: 4565
					CoverageOffset = 2,
					// Token: 0x040011D6 RID: 4566
					PosFormat = 0
				}
			}

			// Token: 0x020002B8 RID: 696
			public class ChainContextPosFormat2
			{
				// Token: 0x060011F2 RID: 4594 RVA: 0x000F24C4 File Offset: 0x000F14C4
				public ChainContextPosFormat2(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetChainContextPos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060011F3 RID: 4595 RVA: 0x000F24E8 File Offset: 0x000F14E8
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
					return (uint)(12 + this.ChainPosClassSetCount * 2);
				}

				// Token: 0x060011F4 RID: 4596 RVA: 0x000F2530 File Offset: 0x000F1530
				public ClassDefTable GetBacktrackClassDefTable()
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
					return new ClassDefTable(this.m_offsetChainContextPos + (uint)this.BacktrackClassDefOffset, this.m_bufTable);
				}

				// Token: 0x060011F5 RID: 4597 RVA: 0x000F2584 File Offset: 0x000F1584
				public ushort GetChainPosClassSetOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 12U + i * 2U);
				}

				// Token: 0x060011F6 RID: 4598 RVA: 0x000F25D8 File Offset: 0x000F15D8
				public Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassSet GetChainPosClassSetTable(uint i)
				{
					Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassSet chainPosClassSet;
					for (;;)
					{
						chainPosClassSet = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (i < (uint)this.ChainPosClassSetCount)
								{
									num = 1;
									continue;
								}
								return chainPosClassSet;
							case 1:
							{
								uint num2 = (uint)this.GetChainPosClassSetOffset(i);
								num = 2;
								continue;
							}
							case 2:
							{
								if (true)
								{
								}
								uint num2;
								if (num2 != 0U)
								{
									num = 4;
									continue;
								}
								return chainPosClassSet;
							}
							case 3:
								return chainPosClassSet;
							case 4:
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
									uint num2;
									num2 += this.m_offsetChainContextPos;
									chainPosClassSet = new Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassSet(num2, this.m_bufTable);
									num = 3;
									continue;
								}
								}
								break;
							}
							break;
						}
					}
					return chainPosClassSet;
				}

				// Token: 0x060011F7 RID: 4599 RVA: 0x000F2690 File Offset: 0x000F1690
				public CoverageTable GetCoverageTable()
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
					return new CoverageTable(this.m_offsetChainContextPos + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x060011F8 RID: 4600 RVA: 0x000F26E4 File Offset: 0x000F16E4
				public ClassDefTable GetInputClassDefTable()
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
					return new ClassDefTable(this.m_offsetChainContextPos + (uint)this.InputClassDefOffset, this.m_bufTable);
				}

				// Token: 0x060011F9 RID: 4601 RVA: 0x000F2738 File Offset: 0x000F1738
				public ClassDefTable GetLookaheadClassDefTable()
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
					return new ClassDefTable(this.m_offsetChainContextPos + (uint)this.LookaheadClassDefOffset, this.m_bufTable);
				}

				// Token: 0x170005EA RID: 1514
				// (get) Token: 0x060011FA RID: 4602 RVA: 0x000F278C File Offset: 0x000F178C
				public ushort BacktrackClassDefOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 4U);
					}
				}

				// Token: 0x170005EB RID: 1515
				// (get) Token: 0x060011FB RID: 4603 RVA: 0x000F27DC File Offset: 0x000F17DC
				public ushort ChainPosClassSetCount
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 10U);
					}
				}

				// Token: 0x170005EC RID: 1516
				// (get) Token: 0x060011FC RID: 4604 RVA: 0x000F282C File Offset: 0x000F182C
				public ushort CoverageOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 2U);
					}
				}

				// Token: 0x170005ED RID: 1517
				// (get) Token: 0x060011FD RID: 4605 RVA: 0x000F287C File Offset: 0x000F187C
				public ushort InputClassDefOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 6U);
					}
				}

				// Token: 0x170005EE RID: 1518
				// (get) Token: 0x060011FE RID: 4606 RVA: 0x000F28CC File Offset: 0x000F18CC
				public ushort LookaheadClassDefOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 8U);
					}
				}

				// Token: 0x170005EF RID: 1519
				// (get) Token: 0x060011FF RID: 4607 RVA: 0x000F291C File Offset: 0x000F191C
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos);
					}
				}

				// Token: 0x040011D7 RID: 4567
				protected MBOBuffer m_bufTable;

				// Token: 0x040011D8 RID: 4568
				protected uint m_offsetChainContextPos;

				// Token: 0x020002B9 RID: 697
				public class ChainPosClassRule
				{
					// Token: 0x06001200 RID: 4608 RVA: 0x000F2968 File Offset: 0x000F1968
					public ChainPosClassRule(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetChainPosClassRule = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x06001201 RID: 4609 RVA: 0x000F298C File Offset: 0x000F198C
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
						return (uint)(2 + this.BacktrackGlyphCount * 2 + 2 + (this.InputGlyphCount - 1) * 2 + 2 + this.LookaheadGlyphCount * 2 + 2 + this.PosCount * 4);
					}

					// Token: 0x06001202 RID: 4610 RVA: 0x000F29F4 File Offset: 0x000F19F4
					public ushort GetBacktrackClass(uint i)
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
						uint num = this.m_offsetChainPosClassRule + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x06001203 RID: 4611 RVA: 0x000F2A48 File Offset: 0x000F1A48
					public ushort GetInputClass(uint i)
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
						uint num = (uint)((ulong)(this.m_offsetChainPosClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL) + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x06001204 RID: 4612 RVA: 0x000F2AAC File Offset: 0x000F1AAC
					public ushort GetLookaheadClass(uint i)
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
						uint num = (uint)((ulong)(this.m_offsetChainPosClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL) + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x06001205 RID: 4613 RVA: 0x000F2B20 File Offset: 0x000F1B20
					public Table_GPOS.ChainContextPos.PosLookupRecord GetPosLookupRecord(uint i)
					{
						Table_GPOS.ChainContextPos.PosLookupRecord posLookupRecord;
						for (;;)
						{
							posLookupRecord = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									if (true)
									{
									}
									goto IL_0088;
								case 1:
									if (i < (uint)this.PosCount)
									{
										goto IL_0027;
									}
									goto IL_0088;
								case 2:
								{
									uint num2 = (uint)((ulong)(this.m_offsetChainPosClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)) + 2UL) + i * 4U;
									posLookupRecord = new Table_GPOS.ChainContextPos.PosLookupRecord(num2, this.m_bufTable);
									num = 0;
									continue;
								}
								}
								break;
								IL_0027:
								num = 2;
								continue;
								IL_0088:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0027;
								default:
									goto IL_009E;
								}
							}
						}
						IL_009E:
						if (false)
						{
						}
						return posLookupRecord;
					}

					// Token: 0x170005F0 RID: 1520
					// (get) Token: 0x06001206 RID: 4614 RVA: 0x000F2BDC File Offset: 0x000F1BDC
					public ushort BacktrackGlyphCount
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
							return this.m_bufTable.GetUshort(this.m_offsetChainPosClassRule);
						}
					}

					// Token: 0x170005F1 RID: 1521
					// (get) Token: 0x06001207 RID: 4615 RVA: 0x000F2C28 File Offset: 0x000F1C28
					public ushort InputGlyphCount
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
							uint num = this.m_offsetChainPosClassRule + 2U + (uint)(this.BacktrackGlyphCount * 2);
							return this.m_bufTable.GetUshort(num);
						}
					}

					// Token: 0x170005F2 RID: 1522
					// (get) Token: 0x06001208 RID: 4616 RVA: 0x000F2C84 File Offset: 0x000F1C84
					public ushort LookaheadGlyphCount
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
							uint num = (uint)((ulong)(this.m_offsetChainPosClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)));
							return this.m_bufTable.GetUshort(num);
						}
					}

					// Token: 0x170005F3 RID: 1523
					// (get) Token: 0x06001209 RID: 4617 RVA: 0x000F2CF0 File Offset: 0x000F1CF0
					public ushort PosCount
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
							uint num = (uint)((ulong)(this.m_offsetChainPosClassRule + 2U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)((this.InputGlyphCount - 1) * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)));
							return this.m_bufTable.GetUshort(num);
						}
					}

					// Token: 0x040011D9 RID: 4569
					protected MBOBuffer m_bufTable;

					// Token: 0x040011DA RID: 4570
					protected uint m_offsetChainPosClassRule;

					// Token: 0x020002BA RID: 698
					public enum FieldOffsets
					{
						// Token: 0x040011DC RID: 4572
						BacktrackClasses = 2,
						// Token: 0x040011DD RID: 4573
						BacktrackGlyphCount = 0
					}
				}

				// Token: 0x020002BB RID: 699
				public class ChainPosClassSet
				{
					// Token: 0x0600120A RID: 4618 RVA: 0x000F2D68 File Offset: 0x000F1D68
					public ChainPosClassSet(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetChainPosClassSet = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x0600120B RID: 4619 RVA: 0x000F2D8C File Offset: 0x000F1D8C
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
						return (uint)(2 + this.ChainPosClassRuleCount * 2);
					}

					// Token: 0x0600120C RID: 4620 RVA: 0x000F2DD4 File Offset: 0x000F1DD4
					public ushort GetChainPosClassRuleOffset(uint i)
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
						uint num = this.m_offsetChainPosClassSet + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x0600120D RID: 4621 RVA: 0x000F2E28 File Offset: 0x000F1E28
					public Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassRule GetChainPosClassRuleTable(uint i)
					{
						Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassRule chainPosClassRule;
						for (;;)
						{
							chainPosClassRule = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									uint num2 = this.m_offsetChainPosClassSet + (uint)this.GetChainPosClassRuleOffset(i);
									chainPosClassRule = new Table_GPOS.ChainContextPos.ChainContextPosFormat2.ChainPosClassRule(num2, this.m_bufTable);
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										continue;
									default:
										if (false)
										{
										}
										if (true)
										{
										}
										num = 2;
										continue;
									}
									break;
								}
								case 1:
									if (i < (uint)this.ChainPosClassRuleCount)
									{
										num = 0;
										continue;
									}
									return chainPosClassRule;
								case 2:
									return chainPosClassRule;
								}
								break;
							}
						}
						return chainPosClassRule;
					}

					// Token: 0x170005F4 RID: 1524
					// (get) Token: 0x0600120E RID: 4622 RVA: 0x000F2EC0 File Offset: 0x000F1EC0
					public ushort ChainPosClassRuleCount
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
							return this.m_bufTable.GetUshort(this.m_offsetChainPosClassSet);
						}
					}

					// Token: 0x040011DE RID: 4574
					protected MBOBuffer m_bufTable;

					// Token: 0x040011DF RID: 4575
					protected uint m_offsetChainPosClassSet;

					// Token: 0x020002BC RID: 700
					public enum FieldOffsets
					{
						// Token: 0x040011E1 RID: 4577
						ChainPosClassRuleCount,
						// Token: 0x040011E2 RID: 4578
						ChainPosClassRuleOffsets = 2
					}
				}

				// Token: 0x020002BD RID: 701
				public enum FieldOffsets
				{
					// Token: 0x040011E4 RID: 4580
					BacktrackClassDefOffset = 4,
					// Token: 0x040011E5 RID: 4581
					ChainPosClassSetCount = 10,
					// Token: 0x040011E6 RID: 4582
					ChainPosClassSetOffsets = 12,
					// Token: 0x040011E7 RID: 4583
					CoverageOffset = 2,
					// Token: 0x040011E8 RID: 4584
					InputClassDefOffset = 6,
					// Token: 0x040011E9 RID: 4585
					LookaheadClassDefOffset = 8,
					// Token: 0x040011EA RID: 4586
					PosFormat = 0
				}
			}

			// Token: 0x020002BE RID: 702
			public class ChainContextPosFormat3
			{
				// Token: 0x0600120F RID: 4623 RVA: 0x000F2F0C File Offset: 0x000F1F0C
				public ChainContextPosFormat3(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetChainContextPos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x06001210 RID: 4624 RVA: 0x000F2F30 File Offset: 0x000F1F30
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
					return (uint)(4 + this.BacktrackGlyphCount * 2 + 2 + this.InputGlyphCount * 2 + 2 + this.LookaheadGlyphCount * 2 + 2 + this.PosCount * 4);
				}

				// Token: 0x06001211 RID: 4625 RVA: 0x000F2F98 File Offset: 0x000F1F98
				public ushort GetBacktrackCoverageOffset(uint i)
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
					uint num = this.m_offsetChainContextPos + 4U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x06001212 RID: 4626 RVA: 0x000F2FEC File Offset: 0x000F1FEC
				public CoverageTable GetBacktrackCoverageTable(uint i)
				{
					CoverageTable coverageTable;
					for (;;)
					{
						for (;;)
						{
							coverageTable = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										if (i < (uint)this.BacktrackGlyphCount)
										{
											num = 1;
											continue;
										}
										return coverageTable;
									}
									break;
								case 1:
								{
									uint num2 = this.m_offsetChainContextPos + (uint)this.GetBacktrackCoverageOffset(i);
									coverageTable = new CoverageTable(num2, this.m_bufTable);
									if (true)
									{
									}
									num = 2;
									continue;
								}
								case 2:
									return coverageTable;
								}
								break;
							}
						}
					}
					return coverageTable;
				}

				// Token: 0x06001213 RID: 4627 RVA: 0x000F3084 File Offset: 0x000F2084
				public ushort GetInputCoverageOffset(uint i)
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
					uint num = (uint)((ulong)(this.m_offsetChainContextPos + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL) + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x06001214 RID: 4628 RVA: 0x000F30E8 File Offset: 0x000F20E8
				public CoverageTable GetInputCoverageTable(uint i)
				{
					CoverageTable coverageTable;
					for (;;)
					{
						for (;;)
						{
							coverageTable = null;
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										if (i < (uint)this.InputGlyphCount)
										{
											num = 2;
											continue;
										}
										return coverageTable;
									}
									break;
								case 1:
									return coverageTable;
								case 2:
								{
									if (true)
									{
									}
									uint num2 = this.m_offsetChainContextPos + (uint)this.GetInputCoverageOffset(i);
									coverageTable = new CoverageTable(num2, this.m_bufTable);
									num = 1;
									continue;
								}
								}
								break;
							}
						}
					}
					return coverageTable;
				}

				// Token: 0x06001215 RID: 4629 RVA: 0x000F3180 File Offset: 0x000F2180
				public ushort GetLookaheadCoverageOffset(uint i)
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
					uint num = (uint)((ulong)(this.m_offsetChainContextPos + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.InputGlyphCount * 2)) + 2UL) + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x06001216 RID: 4630 RVA: 0x000F31F0 File Offset: 0x000F21F0
				public CoverageTable GetLookaheadCoverageTable(uint i)
				{
					CoverageTable coverageTable;
					for (;;)
					{
						for (;;)
						{
							coverageTable = null;
							if (true)
							{
							}
							int num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										if (i < (uint)this.LookaheadGlyphCount)
										{
											num = 2;
											continue;
										}
										return coverageTable;
									}
									break;
								case 1:
									return coverageTable;
								case 2:
								{
									uint num2 = this.m_offsetChainContextPos + (uint)this.GetLookaheadCoverageOffset(i);
									coverageTable = new CoverageTable(num2, this.m_bufTable);
									num = 1;
									continue;
								}
								}
								break;
							}
						}
					}
					return coverageTable;
				}

				// Token: 0x06001217 RID: 4631 RVA: 0x000F3288 File Offset: 0x000F2288
				public Table_GPOS.ChainContextPos.PosLookupRecord GetPosLookupRecord(uint i)
				{
					Table_GPOS.ChainContextPos.PosLookupRecord posLookupRecord;
					for (;;)
					{
						for (;;)
						{
							posLookupRecord = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									return posLookupRecord;
								case 1:
								{
									uint num2 = (uint)((ulong)(this.m_offsetChainContextPos + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.InputGlyphCount * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)) + 2UL) + i * 4U;
									posLookupRecord = new Table_GPOS.ChainContextPos.PosLookupRecord(num2, this.m_bufTable);
									num = 0;
									continue;
								}
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										if (i < (uint)this.PosCount)
										{
											if (true)
											{
											}
											num = 1;
											continue;
										}
										return posLookupRecord;
									}
									break;
								}
								break;
							}
						}
					}
					return posLookupRecord;
				}

				// Token: 0x170005F5 RID: 1525
				// (get) Token: 0x06001218 RID: 4632 RVA: 0x000F3348 File Offset: 0x000F2348
				public ushort BacktrackGlyphCount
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos + 2U);
					}
				}

				// Token: 0x170005F6 RID: 1526
				// (get) Token: 0x06001219 RID: 4633 RVA: 0x000F3398 File Offset: 0x000F2398
				public ushort InputGlyphCount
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
						uint num = this.m_offsetChainContextPos + 4U + (uint)(this.BacktrackGlyphCount * 2);
						return this.m_bufTable.GetUshort(num);
					}
				}

				// Token: 0x170005F7 RID: 1527
				// (get) Token: 0x0600121A RID: 4634 RVA: 0x000F33F4 File Offset: 0x000F23F4
				public ushort LookaheadGlyphCount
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
						uint num = (uint)((ulong)(this.m_offsetChainContextPos + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.InputGlyphCount * 2)));
						return this.m_bufTable.GetUshort(num);
					}
				}

				// Token: 0x170005F8 RID: 1528
				// (get) Token: 0x0600121B RID: 4635 RVA: 0x000F3460 File Offset: 0x000F2460
				public ushort PosCount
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
						uint num = (uint)((ulong)(this.m_offsetChainContextPos + 4U) + (ulong)((long)(this.BacktrackGlyphCount * 2)) + 2UL + (ulong)((long)(this.InputGlyphCount * 2)) + 2UL + (ulong)((long)(this.LookaheadGlyphCount * 2)));
						return this.m_bufTable.GetUshort(num);
					}
				}

				// Token: 0x170005F9 RID: 1529
				// (get) Token: 0x0600121C RID: 4636 RVA: 0x000F34D8 File Offset: 0x000F24D8
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetChainContextPos);
					}
				}

				// Token: 0x040011EB RID: 4587
				protected MBOBuffer m_bufTable;

				// Token: 0x040011EC RID: 4588
				protected uint m_offsetChainContextPos;

				// Token: 0x020002BF RID: 703
				public enum FieldOffsets
				{
					// Token: 0x040011EE RID: 4590
					BacktrackCoverageOffsets = 4,
					// Token: 0x040011EF RID: 4591
					BacktrackGlyphCount = 2,
					// Token: 0x040011F0 RID: 4592
					PosFormat = 0
				}
			}

			// Token: 0x020002C0 RID: 704
			public enum FieldOffsets
			{
				// Token: 0x040011F2 RID: 4594
				PosFormat
			}

			// Token: 0x020002C1 RID: 705
			public class PosLookupRecord
			{
				// Token: 0x0600121D RID: 4637 RVA: 0x000F3524 File Offset: 0x000F2524
				public PosLookupRecord(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetPosLookupRecord = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x170005FA RID: 1530
				// (get) Token: 0x0600121E RID: 4638 RVA: 0x000F3548 File Offset: 0x000F2548
				public ushort LookupListIndex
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
						return this.m_bufTable.GetUshort(this.m_offsetPosLookupRecord + 2U);
					}
				}

				// Token: 0x170005FB RID: 1531
				// (get) Token: 0x0600121F RID: 4639 RVA: 0x000F3598 File Offset: 0x000F2598
				public ushort SequenceIndex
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
						return this.m_bufTable.GetUshort(this.m_offsetPosLookupRecord);
					}
				}

				// Token: 0x040011F3 RID: 4595
				protected MBOBuffer m_bufTable;

				// Token: 0x040011F4 RID: 4596
				protected uint m_offsetPosLookupRecord;

				// Token: 0x020002C2 RID: 706
				public enum FieldOffsets
				{
					// Token: 0x040011F6 RID: 4598
					LookupListIndex = 2,
					// Token: 0x040011F7 RID: 4599
					SequenceIndex = 0
				}
			}
		}

		// Token: 0x020002C3 RID: 707
		public class ContextPos : SubTable
		{
			// Token: 0x06001220 RID: 4640 RVA: 0x000F35E4 File Offset: 0x000F25E4
			public ContextPos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetContextPos = offset;
			}

			// Token: 0x06001221 RID: 4641 RVA: 0x000F3600 File Offset: 0x000F2600
			public Table_GPOS.ContextPos.ContextPosFormat1 GetContextPosFormat1()
			{
				int num = 18;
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
					if (this.PosFormat == 1)
					{
						return new Table_GPOS.ContextPos.ContextPosFormat1(this.m_offsetContextPos, this.m_bufTable);
					}
					break;
				}
				throw new InvalidOperationException(PdfNamedAction.b("\uf68f\ufd91\ue693ﮕ聯\uee99벛\uf09d쾟횡蒣鞥", num));
			}

			// Token: 0x06001222 RID: 4642 RVA: 0x000F3674 File Offset: 0x000F2674
			public Table_GPOS.ContextPos.ContextPosFormat2 GetContextPosFormat2()
			{
				int num = 10;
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
					if (this.PosFormat == 2)
					{
						return new Table_GPOS.ContextPos.ContextPosFormat2(this.m_offsetContextPos, this.m_bufTable);
					}
					break;
				}
				throw new InvalidOperationException(PdfNamedAction.b("\uee87\ue589ﺋ\ue38d\uf18f\ue691뒓\uf895\uf797\uee99벛겝", num));
			}

			// Token: 0x06001223 RID: 4643 RVA: 0x000F36E8 File Offset: 0x000F26E8
			public Table_GPOS.ContextPos.ContextPosFormat3 GetContextPosFormat3()
			{
				int num = 18;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (this.PosFormat == 3)
					{
						return new Table_GPOS.ContextPos.ContextPosFormat3(this.m_offsetContextPos, this.m_bufTable);
					}
					break;
				}
				if (true)
				{
				}
				throw new InvalidOperationException(PdfNamedAction.b("\uf68f\ufd91\ue693ﮕ聯\uee99벛\uf09d쾟횡蒣閥", num));
			}

			// Token: 0x06001224 RID: 4644 RVA: 0x000F375C File Offset: 0x000F275C
			public override uint GetMaxContextLength()
			{
				switch (0)
				{
				default:
				{
					uint num;
					for (;;)
					{
						num = 0U;
						int num2 = 24;
						for (;;)
						{
							uint num5;
							uint num6;
							switch (num2)
							{
							case 0:
							{
								Table_GPOS.ContextPos.ContextPosFormat2 contextPosFormat = this.GetContextPosFormat2();
								uint num3 = 0U;
								num2 = 19;
								continue;
							}
							case 1:
								goto IL_02C3;
							case 2:
							{
								Table_GPOS.ContextPos.ContextPosFormat1.PosRule posRuleTable;
								num = (uint)posRuleTable.GlyphCount;
								num2 = 27;
								continue;
							}
							case 3:
							{
								Table_GPOS.ContextPos.ContextPosFormat1.PosRule posRuleTable;
								if ((uint)posRuleTable.GlyphCount > num)
								{
									num2 = 2;
									continue;
								}
								goto IL_011B;
							}
							case 4:
								if (this.PosFormat == 2)
								{
									num2 = 0;
									continue;
								}
								num2 = 5;
								continue;
							case 5:
								if (this.PosFormat == 3)
								{
									num2 = 9;
									continue;
								}
								return num;
							case 6:
							{
								Table_GPOS.ContextPos.ContextPosFormat2.PosClassRule posClassRuleTable;
								num = (uint)posClassRuleTable.GlyphCount;
								num2 = 20;
								continue;
							}
							case 7:
								return num;
							case 8:
							{
								uint num4;
								Table_GPOS.ContextPos.ContextPosFormat1 contextPosFormat2;
								if (num4 >= (uint)contextPosFormat2.PosRuleSetCount)
								{
									num2 = 13;
									continue;
								}
								Table_GPOS.ContextPos.ContextPosFormat1.PosRuleSet posRuleSet = contextPosFormat2.GetPosRuleSet(num4);
								num5 = 0U;
								num2 = 18;
								continue;
							}
							case 9:
							{
								Table_GPOS.ContextPos.ContextPosFormat3 contextPosFormat3 = this.GetContextPosFormat3();
								num2 = 22;
								continue;
							}
							case 10:
								goto IL_00C1;
							case 11:
							{
								Table_GPOS.ContextPos.ContextPosFormat2.PosClassRule posClassRuleTable;
								if ((uint)posClassRuleTable.GlyphCount > num)
								{
									num2 = 6;
									continue;
								}
								goto IL_0165;
							}
							case 12:
								goto IL_01E3;
							case 13:
								return num;
							case 14:
							{
								Table_GPOS.ContextPos.ContextPosFormat3 contextPosFormat3;
								num = (uint)contextPosFormat3.GlyphCount;
								num2 = 29;
								continue;
							}
							case 15:
								goto IL_029D;
							case 16:
							{
								Table_GPOS.ContextPos.ContextPosFormat2.PosClassSet posClassSetTable;
								if (num6 >= (uint)posClassSetTable.PosClassRuleCount)
								{
									num2 = 25;
									continue;
								}
								Table_GPOS.ContextPos.ContextPosFormat2.PosClassRule posClassRuleTable = posClassSetTable.GetPosClassRuleTable(num6);
								num2 = 11;
								continue;
							}
							case 17:
								goto IL_029D;
							case 18:
								goto IL_01E3;
							case 19:
								goto IL_02C3;
							case 20:
								goto IL_0165;
							case 21:
							{
								Table_GPOS.ContextPos.ContextPosFormat1.PosRuleSet posRuleSet;
								if (num5 >= (uint)posRuleSet.PosRuleCount)
								{
									num2 = 26;
									continue;
								}
								Table_GPOS.ContextPos.ContextPosFormat1.PosRule posRuleTable = posRuleSet.GetPosRuleTable(num5);
								num2 = 3;
								continue;
							}
							case 22:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_034A;
								default:
								{
									if (false)
									{
									}
									Table_GPOS.ContextPos.ContextPosFormat3 contextPosFormat3;
									if ((uint)contextPosFormat3.GlyphCount > num)
									{
										num2 = 14;
										continue;
									}
									return num;
								}
								}
								break;
							case 23:
								goto IL_034A;
							case 24:
								if (this.PosFormat == 1)
								{
									num2 = 28;
									continue;
								}
								if (true)
								{
								}
								num2 = 4;
								continue;
							case 25:
							{
								uint num3;
								num3 += 1U;
								num2 = 1;
								continue;
							}
							case 26:
							{
								uint num4;
								num4 += 1U;
								num2 = 15;
								continue;
							}
							case 27:
								goto IL_011B;
							case 28:
							{
								Table_GPOS.ContextPos.ContextPosFormat1 contextPosFormat2 = this.GetContextPosFormat1();
								uint num4 = 0U;
								num2 = 17;
								continue;
							}
							case 29:
								goto IL_024A;
							case 30:
							{
								Table_GPOS.ContextPos.ContextPosFormat2 contextPosFormat;
								uint num3;
								if (num3 >= (uint)contextPosFormat.PosClassSetCount)
								{
									num2 = 7;
									continue;
								}
								Table_GPOS.ContextPos.ContextPosFormat2.PosClassSet posClassSetTable = contextPosFormat.GetPosClassSetTable(num3);
								num6 = 0U;
								num2 = 23;
								continue;
							}
							}
							break;
							IL_00C1:
							num2 = 16;
							continue;
							IL_034A:
							goto IL_00C1;
							IL_011B:
							num5 += 1U;
							num2 = 12;
							continue;
							IL_0165:
							num6 += 1U;
							num2 = 10;
							continue;
							IL_01E3:
							num2 = 21;
							continue;
							IL_029D:
							num2 = 8;
							continue;
							IL_02C3:
							num2 = 30;
						}
					}
					IL_024A:
					return num;
				}
				}
			}

			// Token: 0x170005FC RID: 1532
			// (get) Token: 0x06001225 RID: 4645 RVA: 0x000F3AF0 File Offset: 0x000F2AF0
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetContextPos);
				}
			}

			// Token: 0x040011F8 RID: 4600
			protected uint m_offsetContextPos;

			// Token: 0x020002C4 RID: 708
			public class ContextPosFormat1
			{
				// Token: 0x06001226 RID: 4646 RVA: 0x000F3B3C File Offset: 0x000F2B3C
				public ContextPosFormat1(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetContextPos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x06001227 RID: 4647 RVA: 0x000F3B60 File Offset: 0x000F2B60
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
					return (uint)(6 + this.PosRuleSetCount * 2);
				}

				// Token: 0x06001228 RID: 4648 RVA: 0x000F3BA8 File Offset: 0x000F2BA8
				public CoverageTable GetCoverageTable()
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
					return new CoverageTable(this.m_offsetContextPos + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x06001229 RID: 4649 RVA: 0x000F3BFC File Offset: 0x000F2BFC
				public Table_GPOS.ContextPos.ContextPosFormat1.PosRuleSet GetPosRuleSet(uint i)
				{
					Table_GPOS.ContextPos.ContextPosFormat1.PosRuleSet posRuleSet;
					for (;;)
					{
						posRuleSet = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_003B;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003B;
								default:
									goto IL_0075;
								}
								break;
							case 2:
								if (i < (uint)this.PosRuleSetCount)
								{
									num = 0;
									continue;
								}
								return posRuleSet;
							}
							break;
							IL_003B:
							uint num2 = this.m_offsetContextPos + (uint)this.GetPosRuleSetOffset(i);
							posRuleSet = new Table_GPOS.ContextPos.ContextPosFormat1.PosRuleSet(num2, this.m_bufTable);
							num = 1;
						}
					}
					IL_0075:
					if (true)
					{
					}
					if (false)
					{
					}
					return posRuleSet;
				}

				// Token: 0x0600122A RID: 4650 RVA: 0x000F3C90 File Offset: 0x000F2C90
				public ushort GetPosRuleSetOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetContextPos + 6U + i * 2U);
				}

				// Token: 0x170005FD RID: 1533
				// (get) Token: 0x0600122B RID: 4651 RVA: 0x000F3CE4 File Offset: 0x000F2CE4
				public ushort CoverageOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos + 2U);
					}
				}

				// Token: 0x170005FE RID: 1534
				// (get) Token: 0x0600122C RID: 4652 RVA: 0x000F3D34 File Offset: 0x000F2D34
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos);
					}
				}

				// Token: 0x170005FF RID: 1535
				// (get) Token: 0x0600122D RID: 4653 RVA: 0x000F3D80 File Offset: 0x000F2D80
				public ushort PosRuleSetCount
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos + 4U);
					}
				}

				// Token: 0x040011F9 RID: 4601
				protected MBOBuffer m_bufTable;

				// Token: 0x040011FA RID: 4602
				protected uint m_offsetContextPos;

				// Token: 0x020002C5 RID: 709
				public enum FieldOffsets
				{
					// Token: 0x040011FC RID: 4604
					CoverageOffset = 2,
					// Token: 0x040011FD RID: 4605
					PosFormat = 0,
					// Token: 0x040011FE RID: 4606
					PosRuleSetCount = 4,
					// Token: 0x040011FF RID: 4607
					PosRuleSetOffsets = 6
				}

				// Token: 0x020002C6 RID: 710
				public class PosRule
				{
					// Token: 0x0600122E RID: 4654 RVA: 0x000F3DD0 File Offset: 0x000F2DD0
					public PosRule(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetPosRule = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x0600122F RID: 4655 RVA: 0x000F3DF4 File Offset: 0x000F2DF4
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
						return (uint)(4 + (this.GlyphCount - 1) * 2 + this.PosCount * 4);
					}

					// Token: 0x06001230 RID: 4656 RVA: 0x000F3E44 File Offset: 0x000F2E44
					public ushort GetInputGlyphID(uint i)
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
						uint num = this.m_offsetPosRule + 4U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x06001231 RID: 4657 RVA: 0x000F3E98 File Offset: 0x000F2E98
					public Table_GPOS.ContextPos.PosLookupRecord GetPosLookupRecord(uint i)
					{
						Table_GPOS.ContextPos.PosLookupRecord posLookupRecord;
						for (;;)
						{
							IL_001E:
							posLookupRecord = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
								{
									uint num2 = this.m_offsetPosRule + 4U + (uint)((this.GlyphCount - 1) * 2) + i * 4U;
									posLookupRecord = new Table_GPOS.ContextPos.PosLookupRecord(num2, this.m_bufTable);
									num = 2;
									continue;
								}
								case 1:
									if (i < (uint)this.PosCount)
									{
										num = 0;
										continue;
									}
									goto IL_006A;
								case 2:
									goto IL_0068;
								}
								goto IL_001E;
							}
							IL_006A:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								goto IL_0080;
							}
							IL_0068:
							goto IL_006A;
						}
						IL_0080:
						if (true)
						{
						}
						if (false)
						{
						}
						return posLookupRecord;
					}

					// Token: 0x17000600 RID: 1536
					// (get) Token: 0x06001232 RID: 4658 RVA: 0x000F3F34 File Offset: 0x000F2F34
					public ushort GlyphCount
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
							return this.m_bufTable.GetUshort(this.m_offsetPosRule);
						}
					}

					// Token: 0x17000601 RID: 1537
					// (get) Token: 0x06001233 RID: 4659 RVA: 0x000F3F80 File Offset: 0x000F2F80
					public ushort PosCount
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
							return this.m_bufTable.GetUshort(this.m_offsetPosRule + 2U);
						}
					}

					// Token: 0x04001200 RID: 4608
					protected MBOBuffer m_bufTable;

					// Token: 0x04001201 RID: 4609
					protected uint m_offsetPosRule;

					// Token: 0x020002C7 RID: 711
					public enum FieldOffsets
					{
						// Token: 0x04001203 RID: 4611
						GlyphCount,
						// Token: 0x04001204 RID: 4612
						InputGlyphIDs = 4,
						// Token: 0x04001205 RID: 4613
						PosCount = 2
					}
				}

				// Token: 0x020002C8 RID: 712
				public class PosRuleSet
				{
					// Token: 0x06001234 RID: 4660 RVA: 0x000F3FD0 File Offset: 0x000F2FD0
					public PosRuleSet(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetPosRuleSet = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x06001235 RID: 4661 RVA: 0x000F3FF4 File Offset: 0x000F2FF4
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
						return (uint)(2 + this.PosRuleCount * 2);
					}

					// Token: 0x06001236 RID: 4662 RVA: 0x000F403C File Offset: 0x000F303C
					public ushort GetPosRuleOffset(uint i)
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
						uint num = this.m_offsetPosRuleSet + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x06001237 RID: 4663 RVA: 0x000F4090 File Offset: 0x000F3090
					public Table_GPOS.ContextPos.ContextPosFormat1.PosRule GetPosRuleTable(uint i)
					{
						Table_GPOS.ContextPos.ContextPosFormat1.PosRule posRule;
						for (;;)
						{
							posRule = null;
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									return posRule;
								case 1:
									goto IL_004B;
								case 2:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_004B;
									default:
										if (false)
										{
										}
										if (i < (uint)this.PosRuleCount)
										{
											num = 1;
											continue;
										}
										return posRule;
									}
									break;
								}
								break;
								IL_004B:
								uint num2 = this.m_offsetPosRuleSet + (uint)this.GetPosRuleOffset(i);
								posRule = new Table_GPOS.ContextPos.ContextPosFormat1.PosRule(num2, this.m_bufTable);
								if (true)
								{
								}
								num = 0;
							}
						}
						return posRule;
					}

					// Token: 0x17000602 RID: 1538
					// (get) Token: 0x06001238 RID: 4664 RVA: 0x000F4124 File Offset: 0x000F3124
					public ushort PosRuleCount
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
							return this.m_bufTable.GetUshort(this.m_offsetPosRuleSet);
						}
					}

					// Token: 0x04001206 RID: 4614
					protected MBOBuffer m_bufTable;

					// Token: 0x04001207 RID: 4615
					protected uint m_offsetPosRuleSet;

					// Token: 0x020002C9 RID: 713
					public enum FieldOffsets
					{
						// Token: 0x04001209 RID: 4617
						PosRuleCount,
						// Token: 0x0400120A RID: 4618
						PosRuleOffsets = 2
					}
				}
			}

			// Token: 0x020002CA RID: 714
			public class ContextPosFormat2
			{
				// Token: 0x06001239 RID: 4665 RVA: 0x000F4170 File Offset: 0x000F3170
				public ContextPosFormat2(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetContextPos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x0600123A RID: 4666 RVA: 0x000F4194 File Offset: 0x000F3194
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
					return (uint)(8 + this.PosClassSetCount * 2);
				}

				// Token: 0x0600123B RID: 4667 RVA: 0x000F41DC File Offset: 0x000F31DC
				public ClassDefTable GetClassDefTable()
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
					return new ClassDefTable(this.m_offsetContextPos + (uint)this.ClassDefOffset, this.m_bufTable);
				}

				// Token: 0x0600123C RID: 4668 RVA: 0x000F4230 File Offset: 0x000F3230
				public CoverageTable GetCoverageTable()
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
					return new CoverageTable(this.m_offsetContextPos + (uint)this.CoverageOffset, this.m_bufTable);
				}

				// Token: 0x0600123D RID: 4669 RVA: 0x000F4284 File Offset: 0x000F3284
				public ushort GetPosClassSetOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetContextPos + 8U + i * 2U);
				}

				// Token: 0x0600123E RID: 4670 RVA: 0x000F42D8 File Offset: 0x000F32D8
				public Table_GPOS.ContextPos.ContextPosFormat2.PosClassSet GetPosClassSetTable(uint i)
				{
					Table_GPOS.ContextPos.ContextPosFormat2.PosClassSet posClassSet;
					for (;;)
					{
						posClassSet = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_003B;
							case 1:
								if (i < (uint)this.PosClassSetCount)
								{
									num = 0;
									continue;
								}
								return posClassSet;
							case 2:
								if (true)
								{
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003B;
								default:
									goto IL_007B;
								}
								break;
							}
							break;
							IL_003B:
							posClassSet = new Table_GPOS.ContextPos.ContextPosFormat2.PosClassSet(this.m_offsetContextPos + (uint)this.GetPosClassSetOffset(i), this.m_bufTable);
							num = 2;
						}
					}
					IL_007B:
					if (false)
					{
					}
					return posClassSet;
				}

				// Token: 0x17000603 RID: 1539
				// (get) Token: 0x0600123F RID: 4671 RVA: 0x000F436C File Offset: 0x000F336C
				public ushort ClassDefOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos + 4U);
					}
				}

				// Token: 0x17000604 RID: 1540
				// (get) Token: 0x06001240 RID: 4672 RVA: 0x000F43BC File Offset: 0x000F33BC
				public ushort CoverageOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos + 2U);
					}
				}

				// Token: 0x17000605 RID: 1541
				// (get) Token: 0x06001241 RID: 4673 RVA: 0x000F440C File Offset: 0x000F340C
				public ushort PosClassSetCount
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos + 6U);
					}
				}

				// Token: 0x17000606 RID: 1542
				// (get) Token: 0x06001242 RID: 4674 RVA: 0x000F445C File Offset: 0x000F345C
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos);
					}
				}

				// Token: 0x0400120B RID: 4619
				protected MBOBuffer m_bufTable;

				// Token: 0x0400120C RID: 4620
				protected uint m_offsetContextPos;

				// Token: 0x020002CB RID: 715
				public enum FieldOffsets
				{
					// Token: 0x0400120E RID: 4622
					ClassDefOffset = 4,
					// Token: 0x0400120F RID: 4623
					CoverageOffset = 2,
					// Token: 0x04001210 RID: 4624
					PosClassSetCount = 6,
					// Token: 0x04001211 RID: 4625
					PosClassSetOffsets = 8,
					// Token: 0x04001212 RID: 4626
					PosFormat = 0
				}

				// Token: 0x020002CC RID: 716
				public class PosClassRule
				{
					// Token: 0x06001243 RID: 4675 RVA: 0x000F44A8 File Offset: 0x000F34A8
					public PosClassRule(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetPosClassRule = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x06001244 RID: 4676 RVA: 0x000F44CC File Offset: 0x000F34CC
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
						return (uint)(4 + (this.GlyphCount - 1) * 2 + this.PosCount * 4);
					}

					// Token: 0x06001245 RID: 4677 RVA: 0x000F451C File Offset: 0x000F351C
					public ushort GetClass(uint i)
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
						return this.m_bufTable.GetUshort(this.m_offsetPosClassRule + 4U + i * 2U);
					}

					// Token: 0x06001246 RID: 4678 RVA: 0x000F4570 File Offset: 0x000F3570
					public Table_GPOS.ContextPos.PosLookupRecord GetPosLookupRecord(uint i)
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
						return new Table_GPOS.ContextPos.PosLookupRecord(this.m_offsetPosClassRule + 4U + (uint)((this.GlyphCount - 1) * 2) + i * 4U, this.m_bufTable);
					}

					// Token: 0x17000607 RID: 1543
					// (get) Token: 0x06001247 RID: 4679 RVA: 0x000F45D0 File Offset: 0x000F35D0
					public ushort GlyphCount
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
							return this.m_bufTable.GetUshort(this.m_offsetPosClassRule);
						}
					}

					// Token: 0x17000608 RID: 1544
					// (get) Token: 0x06001248 RID: 4680 RVA: 0x000F461C File Offset: 0x000F361C
					public ushort PosCount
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
							return this.m_bufTable.GetUshort(this.m_offsetPosClassRule + 2U);
						}
					}

					// Token: 0x04001213 RID: 4627
					protected MBOBuffer m_bufTable;

					// Token: 0x04001214 RID: 4628
					protected uint m_offsetPosClassRule;

					// Token: 0x020002CD RID: 717
					public enum FieldOffsets
					{
						// Token: 0x04001216 RID: 4630
						Classes = 4,
						// Token: 0x04001217 RID: 4631
						GlyphCount = 0,
						// Token: 0x04001218 RID: 4632
						PosCount = 2
					}
				}

				// Token: 0x020002CE RID: 718
				public class PosClassSet
				{
					// Token: 0x06001249 RID: 4681 RVA: 0x000F466C File Offset: 0x000F366C
					public PosClassSet(uint offset, MBOBuffer bufTable)
					{
						this.m_offsetPosClassSet = offset;
						this.m_bufTable = bufTable;
					}

					// Token: 0x0600124A RID: 4682 RVA: 0x000F4690 File Offset: 0x000F3690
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
						return (uint)(2 + this.PosClassRuleCount * 2);
					}

					// Token: 0x0600124B RID: 4683 RVA: 0x000F46D8 File Offset: 0x000F36D8
					public ushort GetPosClassRuleOffset(uint i)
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
						uint num = this.m_offsetPosClassSet + 2U + i * 2U;
						return this.m_bufTable.GetUshort(num);
					}

					// Token: 0x0600124C RID: 4684 RVA: 0x000F472C File Offset: 0x000F372C
					public Table_GPOS.ContextPos.ContextPosFormat2.PosClassRule GetPosClassRuleTable(uint i)
					{
						Table_GPOS.ContextPos.ContextPosFormat2.PosClassRule posClassRule;
						for (;;)
						{
							posClassRule = null;
							int num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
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
										uint num2 = this.m_offsetPosClassSet + (uint)this.GetPosClassRuleOffset(i);
										posClassRule = new Table_GPOS.ContextPos.ContextPosFormat2.PosClassRule(num2, this.m_bufTable);
										if (true)
										{
										}
										num = 2;
										continue;
									}
									}
									break;
								case 1:
									if (i < (uint)this.PosClassRuleCount)
									{
										num = 0;
										continue;
									}
									return posClassRule;
								case 2:
									return posClassRule;
								}
								break;
							}
						}
						return posClassRule;
					}

					// Token: 0x17000609 RID: 1545
					// (get) Token: 0x0600124D RID: 4685 RVA: 0x000F47C4 File Offset: 0x000F37C4
					public ushort PosClassRuleCount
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
							return this.m_bufTable.GetUshort(this.m_offsetPosClassSet);
						}
					}

					// Token: 0x04001219 RID: 4633
					protected MBOBuffer m_bufTable;

					// Token: 0x0400121A RID: 4634
					protected uint m_offsetPosClassSet;

					// Token: 0x020002CF RID: 719
					public enum FieldOffsets
					{
						// Token: 0x0400121C RID: 4636
						PosClassRuleCount,
						// Token: 0x0400121D RID: 4637
						PosClassRuleOffsets = 2
					}
				}
			}

			// Token: 0x020002D0 RID: 720
			public class ContextPosFormat3
			{
				// Token: 0x0600124E RID: 4686 RVA: 0x000F4810 File Offset: 0x000F3810
				public ContextPosFormat3(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetContextPos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x0600124F RID: 4687 RVA: 0x000F4834 File Offset: 0x000F3834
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
					return (uint)(6 + this.GlyphCount * 2 + this.PosCount * 4);
				}

				// Token: 0x06001250 RID: 4688 RVA: 0x000F4884 File Offset: 0x000F3884
				public ushort GetCoverageOffset(uint i)
				{
					if (i < (uint)this.GlyphCount)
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
							return this.m_bufTable.GetUshort(this.m_offsetContextPos + 6U + i * 2U);
						}
					}
					if (true)
					{
					}
					throw new ArgumentOutOfRangeException();
				}

				// Token: 0x06001251 RID: 4689 RVA: 0x000F48E8 File Offset: 0x000F38E8
				public CoverageTable GetCoverageTable(uint i)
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
					return new CoverageTable(this.m_offsetContextPos + (uint)this.GetCoverageOffset(i), this.m_bufTable);
				}

				// Token: 0x06001252 RID: 4690 RVA: 0x000F493C File Offset: 0x000F393C
				public Table_GPOS.ContextPos.PosLookupRecord GetPosLookupRecord(uint i)
				{
					Table_GPOS.ContextPos.PosLookupRecord posLookupRecord;
					for (;;)
					{
						posLookupRecord = null;
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_003B;
							case 1:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_003B;
								default:
									goto IL_007C;
								}
								break;
							case 2:
								if (i < (uint)this.PosCount)
								{
									num = 0;
									continue;
								}
								return posLookupRecord;
							}
							break;
							IL_003B:
							uint num2 = this.m_offsetContextPos + 6U + (uint)(this.GlyphCount * 2) + i * 4U;
							posLookupRecord = new Table_GPOS.ContextPos.PosLookupRecord(num2, this.m_bufTable);
							num = 1;
						}
					}
					IL_007C:
					if (true)
					{
					}
					if (false)
					{
					}
					return posLookupRecord;
				}

				// Token: 0x1700060A RID: 1546
				// (get) Token: 0x06001253 RID: 4691 RVA: 0x000F49D8 File Offset: 0x000F39D8
				public ushort GlyphCount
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos + 2U);
					}
				}

				// Token: 0x1700060B RID: 1547
				// (get) Token: 0x06001254 RID: 4692 RVA: 0x000F4A28 File Offset: 0x000F3A28
				public ushort PosCount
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos + 4U);
					}
				}

				// Token: 0x1700060C RID: 1548
				// (get) Token: 0x06001255 RID: 4693 RVA: 0x000F4A78 File Offset: 0x000F3A78
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetContextPos);
					}
				}

				// Token: 0x0400121E RID: 4638
				protected MBOBuffer m_bufTable;

				// Token: 0x0400121F RID: 4639
				protected uint m_offsetContextPos;

				// Token: 0x020002D1 RID: 721
				public enum FieldOffsets
				{
					// Token: 0x04001221 RID: 4641
					CoverageOffsets = 6,
					// Token: 0x04001222 RID: 4642
					GlyphCount = 2,
					// Token: 0x04001223 RID: 4643
					PosCount = 4,
					// Token: 0x04001224 RID: 4644
					PosFormat = 0
				}
			}

			// Token: 0x020002D2 RID: 722
			public enum FieldOffsets
			{
				// Token: 0x04001226 RID: 4646
				PosFormat
			}

			// Token: 0x020002D3 RID: 723
			public class PosLookupRecord
			{
				// Token: 0x06001256 RID: 4694 RVA: 0x000F4AC4 File Offset: 0x000F3AC4
				public PosLookupRecord(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetPosLookupRecord = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x1700060D RID: 1549
				// (get) Token: 0x06001257 RID: 4695 RVA: 0x000F4AE8 File Offset: 0x000F3AE8
				public ushort LookupListIndex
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
						return this.m_bufTable.GetUshort(this.m_offsetPosLookupRecord + 2U);
					}
				}

				// Token: 0x1700060E RID: 1550
				// (get) Token: 0x06001258 RID: 4696 RVA: 0x000F4B38 File Offset: 0x000F3B38
				public ushort SequenceIndex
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
						return this.m_bufTable.GetUshort(this.m_offsetPosLookupRecord);
					}
				}

				// Token: 0x04001227 RID: 4647
				protected MBOBuffer m_bufTable;

				// Token: 0x04001228 RID: 4648
				protected uint m_offsetPosLookupRecord;

				// Token: 0x020002D4 RID: 724
				public enum FieldOffsets
				{
					// Token: 0x0400122A RID: 4650
					LookupListIndex = 2,
					// Token: 0x0400122B RID: 4651
					SequenceIndex = 0
				}
			}
		}

		// Token: 0x020002D5 RID: 725
		public class CursivePos : SubTable
		{
			// Token: 0x06001259 RID: 4697 RVA: 0x000F4B84 File Offset: 0x000F3B84
			public CursivePos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetCursivePos = offset;
			}

			// Token: 0x0600125A RID: 4698 RVA: 0x000F4BA0 File Offset: 0x000F3BA0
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
				return (uint)(6 + this.EntryExitCount * 4);
			}

			// Token: 0x0600125B RID: 4699 RVA: 0x000F4BE8 File Offset: 0x000F3BE8
			public CoverageTable GetCoverageTable()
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
				return new CoverageTable(this.m_offsetCursivePos + (uint)this.Coverage, this.m_bufTable);
			}

			// Token: 0x0600125C RID: 4700 RVA: 0x000F4C3C File Offset: 0x000F3C3C
			public Table_GPOS.CursivePos.EntryExitRecord GetEntryExitRecord(uint i)
			{
				Table_GPOS.CursivePos.EntryExitRecord entryExitRecord;
				for (;;)
				{
					entryExitRecord = null;
					int num = 0;
					for (;;)
					{
						IL_0002:
						switch (num)
						{
						case 0:
							while (i < (uint)this.EntryExitCount)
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
									num = 1;
									goto IL_0002;
								}
							}
							return entryExitRecord;
						case 1:
						{
							ushort num2 = 4;
							uint num3 = this.m_offsetCursivePos + 6U + i * (uint)num2;
							entryExitRecord = new Table_GPOS.CursivePos.EntryExitRecord(num3, this.m_bufTable, this.m_offsetCursivePos);
							if (true)
							{
							}
							num = 2;
							continue;
						}
						case 2:
							return entryExitRecord;
						}
						break;
					}
				}
				return entryExitRecord;
			}

			// Token: 0x0600125D RID: 4701 RVA: 0x000F4CD8 File Offset: 0x000F3CD8
			public override uint GetMaxContextLength()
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
				return 2U;
			}

			// Token: 0x1700060F RID: 1551
			// (get) Token: 0x0600125E RID: 4702 RVA: 0x000F4D14 File Offset: 0x000F3D14
			public ushort Coverage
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
					return this.m_bufTable.GetUshort(this.m_offsetCursivePos + 2U);
				}
			}

			// Token: 0x17000610 RID: 1552
			// (get) Token: 0x0600125F RID: 4703 RVA: 0x000F4D64 File Offset: 0x000F3D64
			public ushort EntryExitCount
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
					return this.m_bufTable.GetUshort(this.m_offsetCursivePos + 4U);
				}
			}

			// Token: 0x17000611 RID: 1553
			// (get) Token: 0x06001260 RID: 4704 RVA: 0x000F4DB4 File Offset: 0x000F3DB4
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetCursivePos);
				}
			}

			// Token: 0x0400122C RID: 4652
			protected uint m_offsetCursivePos;

			// Token: 0x020002D6 RID: 726
			public class EntryExitRecord
			{
				// Token: 0x06001261 RID: 4705 RVA: 0x000F4E00 File Offset: 0x000F3E00
				public EntryExitRecord(uint offset, MBOBuffer bufTable, uint offsetCursivePos)
				{
					this.m_offsetEntryExitRecord = offset;
					this.m_bufTable = bufTable;
					this.m_offsetCursivePos = offsetCursivePos;
				}

				// Token: 0x06001262 RID: 4706 RVA: 0x000F4E28 File Offset: 0x000F3E28
				public Table_GPOS.AnchorTable GetEntryAnchorTable()
				{
					Table_GPOS.AnchorTable anchorTable;
					for (;;)
					{
						anchorTable = null;
						if (true)
						{
						}
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_0067;
							case 1:
								if (this.EntryAnchorOffset != 0)
								{
									goto IL_0038;
								}
								goto IL_0067;
							case 2:
							{
								uint num2 = this.m_offsetCursivePos + (uint)this.EntryAnchorOffset;
								anchorTable = new Table_GPOS.AnchorTable(num2, this.m_bufTable);
								num = 0;
								continue;
							}
							}
							break;
							IL_0038:
							num = 2;
							continue;
							IL_0067:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0038;
							default:
								goto IL_007D;
							}
						}
					}
					IL_007D:
					if (false)
					{
					}
					return anchorTable;
				}

				// Token: 0x06001263 RID: 4707 RVA: 0x000F4EBC File Offset: 0x000F3EBC
				public Table_GPOS.AnchorTable GetExitAnchorTable()
				{
					Table_GPOS.AnchorTable anchorTable;
					for (;;)
					{
						anchorTable = null;
						if (true)
						{
						}
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
							{
								uint num2 = this.m_offsetCursivePos + (uint)this.ExitAnchorOffset;
								anchorTable = new Table_GPOS.AnchorTable(num2, this.m_bufTable);
								num = 1;
								continue;
							}
							case 1:
								goto IL_0067;
							case 2:
								if (this.ExitAnchorOffset != 0)
								{
									goto IL_0038;
								}
								goto IL_0067;
							}
							break;
							IL_0038:
							num = 0;
							continue;
							IL_0067:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0038;
							default:
								goto IL_007D;
							}
						}
					}
					IL_007D:
					if (false)
					{
					}
					return anchorTable;
				}

				// Token: 0x17000612 RID: 1554
				// (get) Token: 0x06001264 RID: 4708 RVA: 0x000F4F50 File Offset: 0x000F3F50
				public ushort EntryAnchorOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetEntryExitRecord);
					}
				}

				// Token: 0x17000613 RID: 1555
				// (get) Token: 0x06001265 RID: 4709 RVA: 0x000F4F9C File Offset: 0x000F3F9C
				public ushort ExitAnchorOffset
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
						return this.m_bufTable.GetUshort(this.m_offsetEntryExitRecord + 2U);
					}
				}

				// Token: 0x0400122D RID: 4653
				protected MBOBuffer m_bufTable;

				// Token: 0x0400122E RID: 4654
				protected uint m_offsetCursivePos;

				// Token: 0x0400122F RID: 4655
				protected uint m_offsetEntryExitRecord;

				// Token: 0x020002D7 RID: 727
				public enum FieldOffsets
				{
					// Token: 0x04001231 RID: 4657
					EntryAnchorOffset,
					// Token: 0x04001232 RID: 4658
					ExitAnchorOffset = 2
				}
			}

			// Token: 0x020002D8 RID: 728
			public enum FieldOffsets
			{
				// Token: 0x04001234 RID: 4660
				Coverage = 2,
				// Token: 0x04001235 RID: 4661
				EntryExitCount = 4,
				// Token: 0x04001236 RID: 4662
				EntryExitRecordArray = 6,
				// Token: 0x04001237 RID: 4663
				PosFormat = 0
			}
		}

		// Token: 0x020002D9 RID: 729
		public class ExtensionPos : SubTable
		{
			// Token: 0x06001266 RID: 4710 RVA: 0x000F4FEC File Offset: 0x000F3FEC
			public ExtensionPos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetExtensionPos = offset;
			}

			// Token: 0x06001267 RID: 4711 RVA: 0x000F5008 File Offset: 0x000F4008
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
				return 8U;
			}

			// Token: 0x06001268 RID: 4712 RVA: 0x000F5044 File Offset: 0x000F4044
			public override uint GetMaxContextLength()
			{
				uint num;
				for (;;)
				{
					num = 0U;
					SubTable subTable = null;
					ushort extensionLookupType = this.ExtensionLookupType;
					int num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_0112;
						case 1:
							goto IL_0112;
						case 2:
							return num;
						case 3:
							switch (extensionLookupType)
							{
							case 1:
								if (true)
								{
								}
								subTable = new Table_GPOS.SinglePos(this.m_offsetExtensionPos + this.ExtensionOffset, this.m_bufTable);
								num2 = 11;
								continue;
							case 2:
								subTable = new Table_GPOS.PairPos(this.m_offsetExtensionPos + this.ExtensionOffset, this.m_bufTable);
								num2 = 6;
								continue;
							case 3:
								subTable = new Table_GPOS.CursivePos(this.m_offsetExtensionPos + this.ExtensionOffset, this.m_bufTable);
								num2 = 9;
								continue;
							case 4:
								subTable = new Table_GPOS.MarkBasePos(this.m_offsetExtensionPos + this.ExtensionOffset, this.m_bufTable);
								num2 = 10;
								continue;
							case 5:
								subTable = new Table_GPOS.MarkLigPos(this.m_offsetExtensionPos + this.ExtensionOffset, this.m_bufTable);
								num2 = 7;
								continue;
							case 6:
								subTable = new Table_GPOS.MarkMarkPos(this.m_offsetExtensionPos + this.ExtensionOffset, this.m_bufTable);
								num2 = 4;
								continue;
							case 7:
								subTable = new Table_GPOS.ContextPos(this.m_offsetExtensionPos + this.ExtensionOffset, this.m_bufTable);
								num2 = 12;
								continue;
							case 8:
								subTable = new Table_GPOS.ChainContextPos(this.m_offsetExtensionPos + this.ExtensionOffset, this.m_bufTable);
								num2 = 0;
								continue;
							default:
								num2 = 8;
								continue;
							}
							break;
						case 4:
							goto IL_0112;
						case 5:
							if (subTable != null)
							{
								num2 = 13;
								continue;
							}
							return num;
						case 6:
							goto IL_0112;
						case 7:
							goto IL_0112;
						case 8:
							num2 = 1;
							continue;
						case 9:
							goto IL_0112;
						case 10:
							goto IL_0112;
						case 11:
							goto IL_0112;
						case 12:
							goto IL_0112;
						case 13:
							num = subTable.GetMaxContextLength();
							num2 = 2;
							continue;
						}
						break;
						IL_0112:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num;
						default:
							if (false)
							{
							}
							num2 = 5;
							break;
						}
					}
				}
				return num;
			}

			// Token: 0x17000614 RID: 1556
			// (get) Token: 0x06001269 RID: 4713 RVA: 0x000F5290 File Offset: 0x000F4290
			public ushort ExtensionLookupType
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
					return this.m_bufTable.GetUshort(this.m_offsetExtensionPos + 2U);
				}
			}

			// Token: 0x17000615 RID: 1557
			// (get) Token: 0x0600126A RID: 4714 RVA: 0x000F52E0 File Offset: 0x000F42E0
			public uint ExtensionOffset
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
					return this.m_bufTable.GetUint(this.m_offsetExtensionPos + 4U);
				}
			}

			// Token: 0x17000616 RID: 1558
			// (get) Token: 0x0600126B RID: 4715 RVA: 0x000F5330 File Offset: 0x000F4330
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetExtensionPos);
				}
			}

			// Token: 0x04001238 RID: 4664
			protected uint m_offsetExtensionPos;

			// Token: 0x020002DA RID: 730
			public enum FieldOffsets
			{
				// Token: 0x0400123A RID: 4666
				ExtensionLookupType = 2,
				// Token: 0x0400123B RID: 4667
				ExtensionOffset = 4,
				// Token: 0x0400123C RID: 4668
				PosFormat = 0
			}
		}

		// Token: 0x020002DB RID: 731
		public enum FieldOffsets
		{
			// Token: 0x0400123E RID: 4670
			FeatureListOffset = 6,
			// Token: 0x0400123F RID: 4671
			LookupListOffset = 8,
			// Token: 0x04001240 RID: 4672
			ScriptListOffset = 4,
			// Token: 0x04001241 RID: 4673
			Version = 0
		}

		// Token: 0x020002DC RID: 732
		public class GPOS_cache : OpenTypeTable.DataCache
		{
			// Token: 0x0600126C RID: 4716 RVA: 0x000F537C File Offset: 0x000F437C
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

		// Token: 0x020002DD RID: 733
		public class MarkArray
		{
			// Token: 0x0600126E RID: 4718 RVA: 0x000F53CC File Offset: 0x000F43CC
			public MarkArray(uint offset, MBOBuffer bufTable)
			{
				this.m_offsetMarkArray = offset;
				this.m_bufTable = bufTable;
			}

			// Token: 0x0600126F RID: 4719 RVA: 0x000F53F0 File Offset: 0x000F43F0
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
				return (uint)(2 + this.MarkCount * 4);
			}

			// Token: 0x06001270 RID: 4720 RVA: 0x000F5438 File Offset: 0x000F4438
			public Table_GPOS.MarkArray.MarkRecord GetMarkRecord(uint i)
			{
				Table_GPOS.MarkArray.MarkRecord markRecord;
				for (;;)
				{
					markRecord = null;
					if (true)
					{
					}
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_0089;
						case 1:
							if (i < (uint)this.MarkCount)
							{
								num = 2;
								continue;
							}
							goto IL_0089;
						case 2:
							goto IL_0043;
						}
						break;
						IL_0043:
						markRecord = new Table_GPOS.MarkArray.MarkRecord();
						uint num2 = this.m_offsetMarkArray + 2U + i * 4U;
						markRecord.Class = this.m_bufTable.GetUshort(num2);
						markRecord.MarkAnchorOffset = this.m_bufTable.GetUshort(num2 + 2U);
						num = 0;
						continue;
						IL_0089:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0043;
						default:
							goto IL_009F;
						}
					}
				}
				IL_009F:
				if (false)
				{
				}
				return markRecord;
			}

			// Token: 0x17000617 RID: 1559
			// (get) Token: 0x06001271 RID: 4721 RVA: 0x000F54EC File Offset: 0x000F44EC
			public ushort MarkCount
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkArray);
				}
			}

			// Token: 0x04001242 RID: 4674
			protected MBOBuffer m_bufTable;

			// Token: 0x04001243 RID: 4675
			protected uint m_offsetMarkArray;

			// Token: 0x020002DE RID: 734
			public enum FieldOffsets
			{
				// Token: 0x04001245 RID: 4677
				MarkCount,
				// Token: 0x04001246 RID: 4678
				MarkRecordArray = 2
			}

			// Token: 0x020002DF RID: 735
			public class MarkRecord
			{
				// Token: 0x04001247 RID: 4679
				private long \u25D8\u0085\u009A\u008E;

				// Token: 0x04001248 RID: 4680
				public ushort Class;

				// Token: 0x04001249 RID: 4681
				private long \u2460ª\u0082\u0097;

				// Token: 0x0400124A RID: 4682
				public ushort MarkAnchorOffset;
			}
		}

		// Token: 0x020002E0 RID: 736
		public class MarkBasePos : SubTable
		{
			// Token: 0x06001273 RID: 4723 RVA: 0x000F554C File Offset: 0x000F454C
			public MarkBasePos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetMarkBasePos = offset;
			}

			// Token: 0x06001274 RID: 4724 RVA: 0x000F5568 File Offset: 0x000F4568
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
				return 12U;
			}

			// Token: 0x06001275 RID: 4725 RVA: 0x000F55A8 File Offset: 0x000F45A8
			public Table_GPOS.MarkBasePos.BaseArrayTable GetBaseArrayTable()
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
				return new Table_GPOS.MarkBasePos.BaseArrayTable(this.m_offsetMarkBasePos + (uint)this.BaseArrayOffset, this.m_bufTable, this.ClassCount);
			}

			// Token: 0x06001276 RID: 4726 RVA: 0x000F5604 File Offset: 0x000F4604
			public CoverageTable GetBaseCoverageTable()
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
				return new CoverageTable(this.m_offsetMarkBasePos + (uint)this.BaseCoverageOffset, this.m_bufTable);
			}

			// Token: 0x06001277 RID: 4727 RVA: 0x000F5658 File Offset: 0x000F4658
			public Table_GPOS.MarkArray GetMarkArrayTable()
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
				return new Table_GPOS.MarkArray(this.m_offsetMarkBasePos + (uint)this.MarkArrayOffset, this.m_bufTable);
			}

			// Token: 0x06001278 RID: 4728 RVA: 0x000F56AC File Offset: 0x000F46AC
			public CoverageTable GetMarkCoverageTable()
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
				return new CoverageTable(this.m_offsetMarkBasePos + (uint)this.MarkCoverageOffset, this.m_bufTable);
			}

			// Token: 0x06001279 RID: 4729 RVA: 0x000F5700 File Offset: 0x000F4700
			public override uint GetMaxContextLength()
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
				return 1U;
			}

			// Token: 0x17000618 RID: 1560
			// (get) Token: 0x0600127A RID: 4730 RVA: 0x000F573C File Offset: 0x000F473C
			public ushort BaseArrayOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkBasePos + 10U);
				}
			}

			// Token: 0x17000619 RID: 1561
			// (get) Token: 0x0600127B RID: 4731 RVA: 0x000F578C File Offset: 0x000F478C
			public ushort BaseCoverageOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkBasePos + 4U);
				}
			}

			// Token: 0x1700061A RID: 1562
			// (get) Token: 0x0600127C RID: 4732 RVA: 0x000F57DC File Offset: 0x000F47DC
			public ushort ClassCount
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkBasePos + 6U);
				}
			}

			// Token: 0x1700061B RID: 1563
			// (get) Token: 0x0600127D RID: 4733 RVA: 0x000F582C File Offset: 0x000F482C
			public ushort MarkArrayOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkBasePos + 8U);
				}
			}

			// Token: 0x1700061C RID: 1564
			// (get) Token: 0x0600127E RID: 4734 RVA: 0x000F587C File Offset: 0x000F487C
			public ushort MarkCoverageOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkBasePos + 2U);
				}
			}

			// Token: 0x1700061D RID: 1565
			// (get) Token: 0x0600127F RID: 4735 RVA: 0x000F58CC File Offset: 0x000F48CC
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkBasePos);
				}
			}

			// Token: 0x0400124B RID: 4683
			protected uint m_offsetMarkBasePos;

			// Token: 0x020002E1 RID: 737
			public class BaseArrayTable
			{
				// Token: 0x06001280 RID: 4736 RVA: 0x000F5918 File Offset: 0x000F4918
				public BaseArrayTable(uint offset, MBOBuffer bufTable, ushort ClassCount)
				{
					this.m_offsetBaseArrayTable = offset;
					this.m_bufTable = bufTable;
					this.m_ClassCount = ClassCount;
				}

				// Token: 0x06001281 RID: 4737 RVA: 0x000F5940 File Offset: 0x000F4940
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
					ushort num = 2 * this.m_ClassCount;
					return (uint)(2 + this.BaseCount * num);
				}

				// Token: 0x06001282 RID: 4738 RVA: 0x000F5990 File Offset: 0x000F4990
				public Table_GPOS.MarkBasePos.BaseRecord GetBaseRecord(uint i)
				{
					Table_GPOS.MarkBasePos.BaseRecord baseRecord;
					for (;;)
					{
						baseRecord = null;
						if (true)
						{
						}
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									break;
								default:
									if (false)
									{
									}
									if (i >= (uint)this.BaseCount)
									{
										return baseRecord;
									}
									break;
								}
								num = 2;
								continue;
							case 1:
								return baseRecord;
							case 2:
							{
								ushort num2 = 2 * this.m_ClassCount;
								uint num3 = this.m_offsetBaseArrayTable + 2U + i * (uint)num2;
								baseRecord = new Table_GPOS.MarkBasePos.BaseRecord(num3, this.m_bufTable, this.m_offsetBaseArrayTable, this.m_ClassCount);
								num = 1;
								continue;
							}
							}
							break;
						}
					}
					return baseRecord;
				}

				// Token: 0x1700061E RID: 1566
				// (get) Token: 0x06001283 RID: 4739 RVA: 0x000F5A3C File Offset: 0x000F4A3C
				public ushort BaseCount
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
						return this.m_bufTable.GetUshort(this.m_offsetBaseArrayTable);
					}
				}

				// Token: 0x0400124C RID: 4684
				protected MBOBuffer m_bufTable;

				// Token: 0x0400124D RID: 4685
				protected ushort m_ClassCount;

				// Token: 0x0400124E RID: 4686
				protected uint m_offsetBaseArrayTable;

				// Token: 0x020002E2 RID: 738
				public enum FieldOffsets
				{
					// Token: 0x04001250 RID: 4688
					BaseCount,
					// Token: 0x04001251 RID: 4689
					BaseRecordArray = 2
				}
			}

			// Token: 0x020002E3 RID: 739
			public class BaseRecord
			{
				// Token: 0x06001284 RID: 4740 RVA: 0x000F5A88 File Offset: 0x000F4A88
				public BaseRecord(uint offset, MBOBuffer bufTable, uint offsetBaseArrayTable, ushort ClassCount)
				{
					this.m_offsetBaseRecord = offset;
					this.m_bufTable = bufTable;
					this.m_offsetBaseArrayTable = offsetBaseArrayTable;
					this.m_ClassCount = ClassCount;
				}

				// Token: 0x06001285 RID: 4741 RVA: 0x000F5AB8 File Offset: 0x000F4AB8
				public ushort GetBaseAnchorOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetBaseRecord + i * 2U);
				}

				// Token: 0x06001286 RID: 4742 RVA: 0x000F5B08 File Offset: 0x000F4B08
				public Table_GPOS.AnchorTable GetBaseAnchorTable(uint i)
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
					return new Table_GPOS.AnchorTable(this.m_offsetBaseArrayTable + (uint)this.GetBaseAnchorOffset(i), this.m_bufTable);
				}

				// Token: 0x04001252 RID: 4690
				private float \u2593\u00A7\u0084\u009D;

				// Token: 0x04001253 RID: 4691
				private int[] \u2593\u0090\u007F\u009B;

				// Token: 0x04001254 RID: 4692
				protected MBOBuffer m_bufTable;

				// Token: 0x04001255 RID: 4693
				private string[] \u2460\u00A7\u008E\u0095;

				// Token: 0x04001256 RID: 4694
				protected ushort m_ClassCount;

				// Token: 0x04001257 RID: 4695
				private string[] \u2609\u00A0\u0087\u00A9;

				// Token: 0x04001258 RID: 4696
				private bool[] \u2593\u009A\u00A4\u0090;

				// Token: 0x04001259 RID: 4697
				private float[] \u25D9\u00A9\u008E\u00A8;

				// Token: 0x0400125A RID: 4698
				protected uint m_offsetBaseArrayTable;

				// Token: 0x0400125B RID: 4699
				protected uint m_offsetBaseRecord;
			}

			// Token: 0x020002E4 RID: 740
			public enum FieldOffsets
			{
				// Token: 0x0400125D RID: 4701
				BaseArrayOffset = 10,
				// Token: 0x0400125E RID: 4702
				BaseCoverageOffset = 4,
				// Token: 0x0400125F RID: 4703
				ClassCount = 6,
				// Token: 0x04001260 RID: 4704
				MarkArrayOffset = 8,
				// Token: 0x04001261 RID: 4705
				MarkCoverageOffset = 2,
				// Token: 0x04001262 RID: 4706
				PosFormat = 0
			}
		}

		// Token: 0x020002E5 RID: 741
		public class MarkLigPos : SubTable
		{
			// Token: 0x06001287 RID: 4743 RVA: 0x000F5B5C File Offset: 0x000F4B5C
			public MarkLigPos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetMarkLigPos = offset;
			}

			// Token: 0x06001288 RID: 4744 RVA: 0x000F5B78 File Offset: 0x000F4B78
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
				return 12U;
			}

			// Token: 0x06001289 RID: 4745 RVA: 0x000F5BB8 File Offset: 0x000F4BB8
			public Table_GPOS.MarkLigPos.LigatureArray GetLigatureArrayTable()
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
				return new Table_GPOS.MarkLigPos.LigatureArray(this.m_offsetMarkLigPos + (uint)this.LigatureArrayOffset, this.m_bufTable, this.ClassCount);
			}

			// Token: 0x0600128A RID: 4746 RVA: 0x000F5C14 File Offset: 0x000F4C14
			public CoverageTable GetLigatureCoverageTable()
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
				return new CoverageTable(this.m_offsetMarkLigPos + (uint)this.LigatureCoverageOffset, this.m_bufTable);
			}

			// Token: 0x0600128B RID: 4747 RVA: 0x000F5C68 File Offset: 0x000F4C68
			public Table_GPOS.MarkArray GetMarkArrayTable()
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
				return new Table_GPOS.MarkArray(this.m_offsetMarkLigPos + (uint)this.MarkArrayOffset, this.m_bufTable);
			}

			// Token: 0x0600128C RID: 4748 RVA: 0x000F5CBC File Offset: 0x000F4CBC
			public CoverageTable GetMarkCoverageTable()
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
				return new CoverageTable(this.m_offsetMarkLigPos + (uint)this.MarkCoverageOffset, this.m_bufTable);
			}

			// Token: 0x0600128D RID: 4749 RVA: 0x000F5D10 File Offset: 0x000F4D10
			public override uint GetMaxContextLength()
			{
				switch (0)
				{
				default:
				{
					uint num;
					for (;;)
					{
						num = 0U;
						Table_GPOS.MarkLigPos.LigatureArray ligatureArrayTable = this.GetLigatureArrayTable();
						uint num2 = 0U;
						int num3 = 6;
						for (;;)
						{
							switch (num3)
							{
							case 0:
							{
								Table_GPOS.MarkLigPos.LigatureAttach ligatureAttachTable;
								num = (uint)ligatureAttachTable.ComponentCount;
								num3 = 5;
								continue;
							}
							case 1:
								return num;
							case 2:
							{
								if (num2 >= (uint)ligatureArrayTable.LigatureCount)
								{
									num3 = 1;
									continue;
								}
								Table_GPOS.MarkLigPos.LigatureAttach ligatureAttachTable = ligatureArrayTable.GetLigatureAttachTable(num2);
								num3 = 4;
								continue;
							}
							case 3:
								goto IL_00C3;
							case 4:
							{
								Table_GPOS.MarkLigPos.LigatureAttach ligatureAttachTable;
								if ((uint)ligatureAttachTable.ComponentCount > num)
								{
									num3 = 0;
									continue;
								}
								goto IL_0049;
							}
							case 5:
								goto IL_0049;
							case 6:
								goto IL_00C3;
							}
							break;
							IL_0049:
							num2 += 1U;
							if (true)
							{
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							default:
								if (false)
								{
								}
								num3 = 3;
								continue;
							}
							IL_00C3:
							num3 = 2;
						}
					}
					return num;
				}
				}
			}

			// Token: 0x1700061F RID: 1567
			// (get) Token: 0x0600128E RID: 4750 RVA: 0x000F5E04 File Offset: 0x000F4E04
			public ushort ClassCount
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkLigPos + 6U);
				}
			}

			// Token: 0x17000620 RID: 1568
			// (get) Token: 0x0600128F RID: 4751 RVA: 0x000F5E54 File Offset: 0x000F4E54
			public ushort LigatureArrayOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkLigPos + 10U);
				}
			}

			// Token: 0x17000621 RID: 1569
			// (get) Token: 0x06001290 RID: 4752 RVA: 0x000F5EA4 File Offset: 0x000F4EA4
			public ushort LigatureCoverageOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkLigPos + 4U);
				}
			}

			// Token: 0x17000622 RID: 1570
			// (get) Token: 0x06001291 RID: 4753 RVA: 0x000F5EF4 File Offset: 0x000F4EF4
			public ushort MarkArrayOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkLigPos + 8U);
				}
			}

			// Token: 0x17000623 RID: 1571
			// (get) Token: 0x06001292 RID: 4754 RVA: 0x000F5F44 File Offset: 0x000F4F44
			public ushort MarkCoverageOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkLigPos + 2U);
				}
			}

			// Token: 0x17000624 RID: 1572
			// (get) Token: 0x06001293 RID: 4755 RVA: 0x000F5F94 File Offset: 0x000F4F94
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkLigPos);
				}
			}

			// Token: 0x04001263 RID: 4707
			protected uint m_offsetMarkLigPos;

			// Token: 0x020002E6 RID: 742
			public class ComponentRecord
			{
				// Token: 0x06001294 RID: 4756 RVA: 0x000F5FE0 File Offset: 0x000F4FE0
				public ComponentRecord(uint offset, MBOBuffer bufTable, uint offsetLigatureAttach, ushort ClassCount)
				{
					this.m_offsetComponentRecord = offset;
					this.m_bufTable = bufTable;
					this.m_offsetLigatureAttach = offsetLigatureAttach;
					this.m_ClassCount = ClassCount;
				}

				// Token: 0x06001295 RID: 4757 RVA: 0x000F6010 File Offset: 0x000F5010
				public ushort GetLigatureAnchorOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetComponentRecord + i * 2U);
				}

				// Token: 0x06001296 RID: 4758 RVA: 0x000F6060 File Offset: 0x000F5060
				public Table_GPOS.AnchorTable GetLigatureAnchorTable(uint i)
				{
					Table_GPOS.AnchorTable anchorTable;
					for (;;)
					{
						IL_0038:
						anchorTable = null;
						uint ligatureAnchorOffset = (uint)this.GetLigatureAnchorOffset(i);
						int num = 2;
						for (;;)
						{
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								return anchorTable;
							default:
								if (false)
								{
								}
								if (true)
								{
								}
								switch (num)
								{
								case 0:
									anchorTable = new Table_GPOS.AnchorTable(this.m_offsetLigatureAttach + ligatureAnchorOffset, this.m_bufTable);
									num = 1;
									continue;
								case 1:
									return anchorTable;
								case 2:
									if (ligatureAnchorOffset != 0U)
									{
										num = 0;
										continue;
									}
									return anchorTable;
								}
								goto IL_0038;
							}
						}
					}
					return anchorTable;
				}

				// Token: 0x04001264 RID: 4708
				private bool \u2593\u009E\u00A1\u00AF;

				// Token: 0x04001265 RID: 4709
				protected MBOBuffer m_bufTable;

				// Token: 0x04001266 RID: 4710
				protected ushort m_ClassCount;

				// Token: 0x04001267 RID: 4711
				private long \u2609\u0087\u00AF\u008A;

				// Token: 0x04001268 RID: 4712
				protected uint m_offsetComponentRecord;

				// Token: 0x04001269 RID: 4713
				private int \u25D8\u0096\u00A1\u0093;

				// Token: 0x0400126A RID: 4714
				protected uint m_offsetLigatureAttach;
			}

			// Token: 0x020002E7 RID: 743
			public enum FieldOffsets
			{
				// Token: 0x0400126C RID: 4716
				ClassCount = 6,
				// Token: 0x0400126D RID: 4717
				LigatureArrayOffset = 10,
				// Token: 0x0400126E RID: 4718
				LigatureCoverageOffset = 4,
				// Token: 0x0400126F RID: 4719
				MarkArrayOffset = 8,
				// Token: 0x04001270 RID: 4720
				MarkCoverageOffset = 2,
				// Token: 0x04001271 RID: 4721
				PosFormat = 0
			}

			// Token: 0x020002E8 RID: 744
			public class LigatureArray
			{
				// Token: 0x06001297 RID: 4759 RVA: 0x000F60F0 File Offset: 0x000F50F0
				public LigatureArray(uint offset, MBOBuffer bufTable, ushort ClassCount)
				{
					this.m_offsetLigatureArray = offset;
					this.m_bufTable = bufTable;
					this.m_ClassCount = ClassCount;
				}

				// Token: 0x06001298 RID: 4760 RVA: 0x000F6118 File Offset: 0x000F5118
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
					return (uint)(2 + this.LigatureCount * 2);
				}

				// Token: 0x06001299 RID: 4761 RVA: 0x000F6160 File Offset: 0x000F5160
				public ushort GetLigatureAttachOffset(uint i)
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
					uint num = this.m_offsetLigatureArray + 2U + i * 2U;
					return this.m_bufTable.GetUshort(num);
				}

				// Token: 0x0600129A RID: 4762 RVA: 0x000F61B4 File Offset: 0x000F51B4
				public Table_GPOS.MarkLigPos.LigatureAttach GetLigatureAttachTable(uint i)
				{
					Table_GPOS.MarkLigPos.LigatureAttach ligatureAttach;
					for (;;)
					{
						ligatureAttach = null;
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_0039;
								default:
									goto IL_007B;
								}
								break;
							case 1:
								if (i < (uint)this.LigatureCount)
								{
									num = 2;
									continue;
								}
								return ligatureAttach;
							case 2:
								goto IL_0039;
							}
							break;
							IL_0039:
							uint num2 = this.m_offsetLigatureArray + (uint)this.GetLigatureAttachOffset(i);
							ligatureAttach = new Table_GPOS.MarkLigPos.LigatureAttach(num2, this.m_bufTable, this.m_ClassCount);
							num = 0;
						}
					}
					IL_007B:
					if (true)
					{
					}
					if (false)
					{
					}
					return ligatureAttach;
				}

				// Token: 0x17000625 RID: 1573
				// (get) Token: 0x0600129B RID: 4763 RVA: 0x000F6250 File Offset: 0x000F5250
				public ushort LigatureCount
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
						return this.m_bufTable.GetUshort(this.m_offsetLigatureArray);
					}
				}

				// Token: 0x04001272 RID: 4722
				protected MBOBuffer m_bufTable;

				// Token: 0x04001273 RID: 4723
				protected ushort m_ClassCount;

				// Token: 0x04001274 RID: 4724
				protected uint m_offsetLigatureArray;

				// Token: 0x020002E9 RID: 745
				public enum FieldOffsets
				{
					// Token: 0x04001276 RID: 4726
					LigatureAttachOffsets = 2,
					// Token: 0x04001277 RID: 4727
					LigatureCount = 0
				}
			}

			// Token: 0x020002EA RID: 746
			public class LigatureAttach
			{
				// Token: 0x0600129C RID: 4764 RVA: 0x000F629C File Offset: 0x000F529C
				public LigatureAttach(uint offset, MBOBuffer bufTable, ushort ClassCount)
				{
					this.m_offsetLigatureAttach = offset;
					this.m_bufTable = bufTable;
					this.m_ClassCount = ClassCount;
				}

				// Token: 0x0600129D RID: 4765 RVA: 0x000F62C4 File Offset: 0x000F52C4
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
					ushort num = 2 * this.m_ClassCount;
					return (uint)(2 + this.ComponentCount * num);
				}

				// Token: 0x0600129E RID: 4766 RVA: 0x000F6314 File Offset: 0x000F5314
				public Table_GPOS.MarkLigPos.ComponentRecord GetComponentRecord(uint i)
				{
					Table_GPOS.MarkLigPos.ComponentRecord componentRecord;
					for (;;)
					{
						componentRecord = null;
						if (true)
						{
						}
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (i < (uint)this.ComponentCount)
								{
									num = 1;
									continue;
								}
								return componentRecord;
							case 1:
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
									ushort num2 = 2 * this.m_ClassCount;
									uint num3 = this.m_offsetLigatureAttach + 2U + i * (uint)num2;
									componentRecord = new Table_GPOS.MarkLigPos.ComponentRecord(num3, this.m_bufTable, this.m_offsetLigatureAttach, this.m_ClassCount);
									num = 2;
									continue;
								}
								}
								break;
							case 2:
								return componentRecord;
							}
							break;
						}
					}
					return componentRecord;
				}

				// Token: 0x17000626 RID: 1574
				// (get) Token: 0x0600129F RID: 4767 RVA: 0x000F63C0 File Offset: 0x000F53C0
				public ushort ComponentCount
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
						return this.m_bufTable.GetUshort(this.m_offsetLigatureAttach);
					}
				}

				// Token: 0x04001278 RID: 4728
				protected MBOBuffer m_bufTable;

				// Token: 0x04001279 RID: 4729
				protected ushort m_ClassCount;

				// Token: 0x0400127A RID: 4730
				protected uint m_offsetLigatureAttach;

				// Token: 0x020002EB RID: 747
				public enum FieldOffsets
				{
					// Token: 0x0400127C RID: 4732
					ComponentCount,
					// Token: 0x0400127D RID: 4733
					ComponentRecordArray = 2
				}
			}
		}

		// Token: 0x020002EC RID: 748
		public class MarkMarkPos : SubTable
		{
			// Token: 0x060012A0 RID: 4768 RVA: 0x000F640C File Offset: 0x000F540C
			public MarkMarkPos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetMarkMarkPos = offset;
			}

			// Token: 0x060012A1 RID: 4769 RVA: 0x000F6428 File Offset: 0x000F5428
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
				return 12U;
			}

			// Token: 0x060012A2 RID: 4770 RVA: 0x000F6468 File Offset: 0x000F5468
			public Table_GPOS.MarkArray GetMark1ArrayTable()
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
				return new Table_GPOS.MarkArray(this.m_offsetMarkMarkPos + (uint)this.Mark1ArrayOffset, this.m_bufTable);
			}

			// Token: 0x060012A3 RID: 4771 RVA: 0x000F64BC File Offset: 0x000F54BC
			public CoverageTable GetMark1CoverageTable()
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
				return new CoverageTable(this.m_offsetMarkMarkPos + (uint)this.Mark1CoverageOffset, this.m_bufTable);
			}

			// Token: 0x060012A4 RID: 4772 RVA: 0x000F6510 File Offset: 0x000F5510
			public Table_GPOS.MarkMarkPos.Mark2Array GetMark2ArrayTable()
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
				return new Table_GPOS.MarkMarkPos.Mark2Array(this.m_offsetMarkMarkPos + (uint)this.Mark2ArrayOffset, this.m_bufTable, this.ClassCount);
			}

			// Token: 0x060012A5 RID: 4773 RVA: 0x000F656C File Offset: 0x000F556C
			public CoverageTable GetMark2CoverageTable()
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
				return new CoverageTable(this.m_offsetMarkMarkPos + (uint)this.Mark2CoverageOffset, this.m_bufTable);
			}

			// Token: 0x060012A6 RID: 4774 RVA: 0x000F65C0 File Offset: 0x000F55C0
			public override uint GetMaxContextLength()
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
				return 2U;
			}

			// Token: 0x17000627 RID: 1575
			// (get) Token: 0x060012A7 RID: 4775 RVA: 0x000F65FC File Offset: 0x000F55FC
			public ushort ClassCount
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkMarkPos + 6U);
				}
			}

			// Token: 0x17000628 RID: 1576
			// (get) Token: 0x060012A8 RID: 4776 RVA: 0x000F664C File Offset: 0x000F564C
			public ushort Mark1ArrayOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkMarkPos + 8U);
				}
			}

			// Token: 0x17000629 RID: 1577
			// (get) Token: 0x060012A9 RID: 4777 RVA: 0x000F669C File Offset: 0x000F569C
			public ushort Mark1CoverageOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkMarkPos + 2U);
				}
			}

			// Token: 0x1700062A RID: 1578
			// (get) Token: 0x060012AA RID: 4778 RVA: 0x000F66EC File Offset: 0x000F56EC
			public ushort Mark2ArrayOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkMarkPos + 10U);
				}
			}

			// Token: 0x1700062B RID: 1579
			// (get) Token: 0x060012AB RID: 4779 RVA: 0x000F673C File Offset: 0x000F573C
			public ushort Mark2CoverageOffset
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkMarkPos + 4U);
				}
			}

			// Token: 0x1700062C RID: 1580
			// (get) Token: 0x060012AC RID: 4780 RVA: 0x000F678C File Offset: 0x000F578C
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetMarkMarkPos);
				}
			}

			// Token: 0x0400127E RID: 4734
			protected uint m_offsetMarkMarkPos;

			// Token: 0x020002ED RID: 749
			public enum FieldOffsets
			{
				// Token: 0x04001280 RID: 4736
				ClassCount = 6,
				// Token: 0x04001281 RID: 4737
				Mark1ArrayOffset = 8,
				// Token: 0x04001282 RID: 4738
				Mark1CoverageOffset = 2,
				// Token: 0x04001283 RID: 4739
				Mark2ArrayOffset = 10,
				// Token: 0x04001284 RID: 4740
				Mark2CoverageOffset = 4,
				// Token: 0x04001285 RID: 4741
				PosFormat = 0
			}

			// Token: 0x020002EE RID: 750
			public class Mark2Array
			{
				// Token: 0x060012AD RID: 4781 RVA: 0x000F67D8 File Offset: 0x000F57D8
				public Mark2Array(uint offset, MBOBuffer bufTable, ushort ClassCount)
				{
					this.m_offsetMark2Array = offset;
					this.m_bufTable = bufTable;
					this.m_ClassCount = ClassCount;
				}

				// Token: 0x060012AE RID: 4782 RVA: 0x000F6800 File Offset: 0x000F5800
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
					ushort num = 2 * this.m_ClassCount;
					return (uint)(2 + this.Mark2Count * num);
				}

				// Token: 0x060012AF RID: 4783 RVA: 0x000F6850 File Offset: 0x000F5850
				public Table_GPOS.MarkMarkPos.Mark2Record GetMark2Record(uint i)
				{
					Table_GPOS.MarkMarkPos.Mark2Record mark2Record;
					for (;;)
					{
						for (;;)
						{
							mark2Record = null;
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
									ushort num2 = 2 * this.m_ClassCount;
									uint num3 = this.m_offsetMark2Array + 2U + i * (uint)num2;
									mark2Record = new Table_GPOS.MarkMarkPos.Mark2Record(num3, this.m_bufTable, this.m_offsetMark2Array, this.m_ClassCount);
									num = 2;
									continue;
								}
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
										if (i < (uint)this.Mark2Count)
										{
											num = 0;
											continue;
										}
										return mark2Record;
									}
									break;
								case 2:
									return mark2Record;
								}
								break;
							}
						}
					}
					return mark2Record;
				}

				// Token: 0x1700062D RID: 1581
				// (get) Token: 0x060012B0 RID: 4784 RVA: 0x000F68FC File Offset: 0x000F58FC
				public ushort Mark2Count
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
						return this.m_bufTable.GetUshort(this.m_offsetMark2Array);
					}
				}

				// Token: 0x04001286 RID: 4742
				protected MBOBuffer m_bufTable;

				// Token: 0x04001287 RID: 4743
				protected ushort m_ClassCount;

				// Token: 0x04001288 RID: 4744
				protected uint m_offsetMark2Array;

				// Token: 0x020002EF RID: 751
				public enum FieldOffsets
				{
					// Token: 0x0400128A RID: 4746
					Mark2Count,
					// Token: 0x0400128B RID: 4747
					Mark2RecordArray = 2
				}
			}

			// Token: 0x020002F0 RID: 752
			public class Mark2Record
			{
				// Token: 0x060012B1 RID: 4785 RVA: 0x000F6948 File Offset: 0x000F5948
				public Mark2Record(uint offset, MBOBuffer bufTable, uint offsetMark2Array, ushort ClassCount)
				{
					this.m_offsetMark2Record = offset;
					this.m_bufTable = bufTable;
					this.m_offsetMark2Array = offsetMark2Array;
					this.m_ClassCount = ClassCount;
				}

				// Token: 0x060012B2 RID: 4786 RVA: 0x000F6978 File Offset: 0x000F5978
				public ushort GetMark2AnchorOffset(uint i)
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
					return this.m_bufTable.GetUshort(this.m_offsetMark2Record + i * 2U);
				}

				// Token: 0x060012B3 RID: 4787 RVA: 0x000F69C8 File Offset: 0x000F59C8
				public Table_GPOS.AnchorTable GetMark2AnchorTable(uint i)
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
					return new Table_GPOS.AnchorTable(this.m_offsetMark2Array + (uint)this.GetMark2AnchorOffset(i), this.m_bufTable);
				}

				// Token: 0x0400128C RID: 4748
				protected MBOBuffer m_bufTable;

				// Token: 0x0400128D RID: 4749
				private float[] \u2460\u008B\u0094\u00A1;

				// Token: 0x0400128E RID: 4750
				protected ushort m_ClassCount;

				// Token: 0x0400128F RID: 4751
				protected uint m_offsetMark2Array;

				// Token: 0x04001290 RID: 4752
				protected uint m_offsetMark2Record;
			}
		}

		// Token: 0x020002F1 RID: 753
		public class PairPos : SubTable
		{
			// Token: 0x060012B4 RID: 4788 RVA: 0x000F6A1C File Offset: 0x000F5A1C
			public PairPos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetPairPos = offset;
			}

			// Token: 0x060012B5 RID: 4789 RVA: 0x000F6A38 File Offset: 0x000F5A38
			public override uint GetMaxContextLength()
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
				return 2U;
			}

			// Token: 0x060012B6 RID: 4790 RVA: 0x000F6A74 File Offset: 0x000F5A74
			public Table_GPOS.PairPos.PairPosFormat1 GetPairPosFormat1()
			{
				int num = 12;
				while (this.PosFormat != 1)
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
						throw new InvalidOperationException(PdfNamedAction.b("ﺉ\ue48b\ue78d\ue38f늑ﮓ\uf495\uf297ﾙﾛ\uea9d肟쮡힣蚥욧얩\ud8ab躭횯\uddb1욳\udbb5\ud9b7캹鲻辽", num));
					}
				}
				return new Table_GPOS.PairPos.PairPosFormat1(this.m_offsetPairPos, this.m_bufTable);
			}

			// Token: 0x060012B7 RID: 4791 RVA: 0x000F6AE8 File Offset: 0x000F5AE8
			public Table_GPOS.PairPos.PairPosFormat2 GetPairPosFormat2()
			{
				int num = 14;
				while (this.PosFormat != 2)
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
						throw new InvalidOperationException(PdfNamedAction.b("\uf88b\ue68d憐\ue191뒓秊流\uf099鍊ﶝ풟芡춣향袧쒩쎫\udaad邯풱\udbb3쒵햷\udbb9좻麽\uf2bf", num));
					}
				}
				return new Table_GPOS.PairPos.PairPosFormat2(this.m_offsetPairPos, this.m_bufTable);
			}

			// Token: 0x1700062E RID: 1582
			// (get) Token: 0x060012B8 RID: 4792 RVA: 0x000F6B5C File Offset: 0x000F5B5C
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetPairPos);
				}
			}

			// Token: 0x04001291 RID: 4753
			protected uint m_offsetPairPos;

			// Token: 0x020002F2 RID: 754
			public enum FieldOffsets
			{
				// Token: 0x04001293 RID: 4755
				Coverage = 2,
				// Token: 0x04001294 RID: 4756
				PosFormat = 0,
				// Token: 0x04001295 RID: 4757
				ValueFormat1 = 4,
				// Token: 0x04001296 RID: 4758
				ValueFormat2 = 6
			}

			// Token: 0x020002F3 RID: 755
			public class PairPosFormat1
			{
				// Token: 0x060012B9 RID: 4793 RVA: 0x000F6BA8 File Offset: 0x000F5BA8
				public PairPosFormat1(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetPairPos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060012BA RID: 4794 RVA: 0x000F6BCC File Offset: 0x000F5BCC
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
					return (uint)(10 + this.PairSetCount * 2);
				}

				// Token: 0x060012BB RID: 4795 RVA: 0x000F6C14 File Offset: 0x000F5C14
				public CoverageTable GetCoverageTable()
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
					return new CoverageTable(this.m_offsetPairPos + (uint)this.Coverage, this.m_bufTable);
				}

				// Token: 0x060012BC RID: 4796 RVA: 0x000F6C68 File Offset: 0x000F5C68
				public ushort GetPairSetOffset(uint i)
				{
					while (this.PosFormat == 1)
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
							uint num = this.m_offsetPairPos + 10U + i * 2U;
							return this.m_bufTable.GetUshort(num);
						}
						}
					}
					throw new InvalidOperationException();
				}

				// Token: 0x060012BD RID: 4797 RVA: 0x000F6CD0 File Offset: 0x000F5CD0
				public Table_GPOS.PairPos.PairPosFormat1.PairSetTable GetPairSetTable(uint i)
				{
					int num = 3;
					for (;;)
					{
						switch (num)
						{
						case 0:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_0029;
							default:
								if (false)
								{
								}
								if (i < (uint)this.PairSetCount)
								{
									num = 2;
									continue;
								}
								goto IL_00B1;
							}
							break;
						case 1:
							goto IL_0031;
						case 2:
							goto IL_0097;
						}
						goto IL_0020;
						IL_0029:
						num = 1;
						continue;
						IL_0020:
						if (this.PosFormat != 1)
						{
							goto IL_0029;
						}
						num = 0;
					}
					IL_0031:
					throw new InvalidOperationException();
					IL_0097:
					if (true)
					{
					}
					return new Table_GPOS.PairPos.PairPosFormat1.PairSetTable(this.m_offsetPairPos + (uint)this.GetPairSetOffset(i), this.m_bufTable, this.m_offsetPairPos, this.ValueFormat1, this.ValueFormat2);
					IL_00B1:
					return null;
				}

				// Token: 0x1700062F RID: 1583
				// (get) Token: 0x060012BE RID: 4798 RVA: 0x000F6D90 File Offset: 0x000F5D90
				public ushort Coverage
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
						return this.m_bufTable.GetUshort(this.m_offsetPairPos + 2U);
					}
				}

				// Token: 0x17000630 RID: 1584
				// (get) Token: 0x060012BF RID: 4799 RVA: 0x000F6DE0 File Offset: 0x000F5DE0
				public ushort PairSetCount
				{
					get
					{
						while (this.PosFormat == 1)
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
								return this.m_bufTable.GetUshort(this.m_offsetPairPos + 8U);
							}
						}
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
				}

				// Token: 0x17000631 RID: 1585
				// (get) Token: 0x060012C0 RID: 4800 RVA: 0x000F6E40 File Offset: 0x000F5E40
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetPairPos);
					}
				}

				// Token: 0x17000632 RID: 1586
				// (get) Token: 0x060012C1 RID: 4801 RVA: 0x000F6E8C File Offset: 0x000F5E8C
				public ushort ValueFormat1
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
						return this.m_bufTable.GetUshort(this.m_offsetPairPos + 4U);
					}
				}

				// Token: 0x17000633 RID: 1587
				// (get) Token: 0x060012C2 RID: 4802 RVA: 0x000F6EDC File Offset: 0x000F5EDC
				public ushort ValueFormat2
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
						return this.m_bufTable.GetUshort(this.m_offsetPairPos + 6U);
					}
				}

				// Token: 0x04001297 RID: 4759
				protected MBOBuffer m_bufTable;

				// Token: 0x04001298 RID: 4760
				protected uint m_offsetPairPos;

				// Token: 0x020002F4 RID: 756
				public enum FieldOffsets
				{
					// Token: 0x0400129A RID: 4762
					Coverage = 2,
					// Token: 0x0400129B RID: 4763
					PairSetCount = 8,
					// Token: 0x0400129C RID: 4764
					PairSetOffsets = 10,
					// Token: 0x0400129D RID: 4765
					PosFormat = 0,
					// Token: 0x0400129E RID: 4766
					ValueFormat1 = 4,
					// Token: 0x0400129F RID: 4767
					ValueFormat2 = 6
				}

				// Token: 0x020002F5 RID: 757
				public class PairSetTable
				{
					// Token: 0x060012C3 RID: 4803 RVA: 0x000F6F2C File Offset: 0x000F5F2C
					public PairSetTable(uint offset, MBOBuffer bufTable, uint offsetPosTable, ushort ValueFormat1, ushort ValueFormat2)
					{
						this.m_offsetPairSetTable = offset;
						this.m_bufTable = bufTable;
						this.m_offsetPosTable = offsetPosTable;
						this.m_ValueFormat1 = ValueFormat1;
						this.m_ValueFormat2 = ValueFormat2;
					}

					// Token: 0x060012C4 RID: 4804 RVA: 0x000F6F64 File Offset: 0x000F5F64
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
						uint num = 2U + Table_GPOS.ValueRecord.SizeOfValueRecord(this.m_ValueFormat1) + Table_GPOS.ValueRecord.SizeOfValueRecord(this.m_ValueFormat2);
						return 2U + (uint)this.PairValueCount * num;
					}

					// Token: 0x060012C5 RID: 4805 RVA: 0x000F6FC4 File Offset: 0x000F5FC4
					public Table_GPOS.PairPos.PairPosFormat1.PairValueRecord GetPairValueRecord(uint i)
					{
						Table_GPOS.PairPos.PairPosFormat1.PairValueRecord pairValueRecord;
						for (;;)
						{
							IL_0000:
							for (;;)
							{
								IL_0042:
								pairValueRecord = null;
								int num = 1;
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0000;
									default:
										if (false)
										{
										}
										if (true)
										{
										}
										switch (num)
										{
										case 0:
											return pairValueRecord;
										case 1:
											if (i < (uint)this.PairValueCount)
											{
												num = 2;
												continue;
											}
											return pairValueRecord;
										case 2:
										{
											uint num2 = 2U + Table_GPOS.ValueRecord.SizeOfValueRecord(this.m_ValueFormat1) + Table_GPOS.ValueRecord.SizeOfValueRecord(this.m_ValueFormat2);
											uint num3 = this.m_offsetPairSetTable + 2U + i * num2;
											pairValueRecord = new Table_GPOS.PairPos.PairPosFormat1.PairValueRecord(num3, this.m_bufTable, this.m_offsetPosTable, this.m_ValueFormat1, this.m_ValueFormat2);
											num = 0;
											continue;
										}
										}
										goto IL_0042;
									}
								}
							}
						}
						return pairValueRecord;
					}

					// Token: 0x17000634 RID: 1588
					// (get) Token: 0x060012C6 RID: 4806 RVA: 0x000F7084 File Offset: 0x000F6084
					public ushort PairValueCount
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
							return this.m_bufTable.GetUshort(this.m_offsetPairSetTable);
						}
					}

					// Token: 0x040012A0 RID: 4768
					protected MBOBuffer m_bufTable;

					// Token: 0x040012A1 RID: 4769
					protected uint m_offsetPairSetTable;

					// Token: 0x040012A2 RID: 4770
					protected uint m_offsetPosTable;

					// Token: 0x040012A3 RID: 4771
					protected ushort m_ValueFormat1;

					// Token: 0x040012A4 RID: 4772
					protected ushort m_ValueFormat2;

					// Token: 0x020002F6 RID: 758
					public enum FieldOffsets
					{
						// Token: 0x040012A6 RID: 4774
						PairValueCount,
						// Token: 0x040012A7 RID: 4775
						PairValueRecordArray = 2
					}
				}

				// Token: 0x020002F7 RID: 759
				public class PairValueRecord
				{
					// Token: 0x060012C7 RID: 4807 RVA: 0x000F70D0 File Offset: 0x000F60D0
					public PairValueRecord(uint offset, MBOBuffer bufTable, uint offsetPosTable, ushort ValueFormat1, ushort ValueFormat2)
					{
						this.m_offsetPairValueRecord = offset;
						this.m_bufTable = bufTable;
						this.m_offsetPosTable = offsetPosTable;
						this.m_ValueFormat1 = ValueFormat1;
						this.m_ValueFormat2 = ValueFormat2;
					}

					// Token: 0x17000635 RID: 1589
					// (get) Token: 0x060012C8 RID: 4808 RVA: 0x000F7108 File Offset: 0x000F6108
					public ushort SecondGlyph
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
							return this.m_bufTable.GetUshort(this.m_offsetPairValueRecord);
						}
					}

					// Token: 0x17000636 RID: 1590
					// (get) Token: 0x060012C9 RID: 4809 RVA: 0x000F7154 File Offset: 0x000F6154
					public Table_GPOS.ValueRecord Value1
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
							return new Table_GPOS.ValueRecord(this.m_offsetPairValueRecord + 2U, this.m_bufTable, this.m_offsetPosTable, this.m_ValueFormat1);
						}
					}

					// Token: 0x17000637 RID: 1591
					// (get) Token: 0x060012CA RID: 4810 RVA: 0x000F71B0 File Offset: 0x000F61B0
					public Table_GPOS.ValueRecord Value2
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
							return new Table_GPOS.ValueRecord(this.m_offsetPairValueRecord + 2U + Table_GPOS.ValueRecord.SizeOfValueRecord(this.m_ValueFormat1), this.m_bufTable, this.m_offsetPosTable, this.m_ValueFormat2);
						}
					}

					// Token: 0x040012A8 RID: 4776
					protected MBOBuffer m_bufTable;

					// Token: 0x040012A9 RID: 4777
					protected uint m_offsetPairValueRecord;

					// Token: 0x040012AA RID: 4778
					protected uint m_offsetPosTable;

					// Token: 0x040012AB RID: 4779
					protected ushort m_ValueFormat1;

					// Token: 0x040012AC RID: 4780
					protected ushort m_ValueFormat2;

					// Token: 0x020002F8 RID: 760
					public enum FieldOffsets
					{
						// Token: 0x040012AE RID: 4782
						SecondGlyph,
						// Token: 0x040012AF RID: 4783
						Value1 = 2
					}
				}
			}

			// Token: 0x020002F9 RID: 761
			public class PairPosFormat2
			{
				// Token: 0x060012CB RID: 4811 RVA: 0x000F7218 File Offset: 0x000F6218
				public PairPosFormat2(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetPairPos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060012CC RID: 4812 RVA: 0x000F723C File Offset: 0x000F623C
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
					uint num = Table_GPOS.ValueRecord.SizeOfValueRecord(this.ValueFormat1) + Table_GPOS.ValueRecord.SizeOfValueRecord(this.ValueFormat2);
					return (uint)(16L + (long)(this.Class1Count * this.Class2Count) * (long)((ulong)num));
				}

				// Token: 0x060012CD RID: 4813 RVA: 0x000F72A8 File Offset: 0x000F62A8
				public Table_GPOS.PairPos.PairPosFormat2.Class1Record GetClass1Record(uint i)
				{
					int num = 4;
					Table_GPOS.PairPos.PairPosFormat2.Class1Record class1Record;
					for (;;)
					{
						switch (num)
						{
						case 0:
							if (i < (uint)this.Class1Count)
							{
								num = 1;
								continue;
							}
							goto IL_00CC;
						case 1:
						{
							ushort num2 = (ushort)((uint)this.Class2Count * Table_GPOS.ValueRecord.SizeOfValueRecord(this.ValueFormat2));
							uint num3 = this.m_offsetPairPos + 16U + i * (uint)num2;
							class1Record = new Table_GPOS.PairPos.PairPosFormat2.Class1Record(num3, this.m_bufTable, this.Class2Count, this.m_offsetPairPos, this.ValueFormat1, this.ValueFormat2);
							num = 2;
							continue;
						}
						case 2:
							goto IL_00CC;
						case 3:
							goto IL_0035;
						}
						goto IL_0024;
						IL_002D:
						num = 3;
						continue;
						IL_0024:
						if (this.PosFormat != 2)
						{
							goto IL_002D;
						}
						class1Record = null;
						num = 0;
						continue;
						IL_00CC:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_002D;
						default:
							goto IL_00E2;
						}
					}
					IL_0035:
					if (true)
					{
					}
					throw new InvalidOperationException();
					IL_00E2:
					if (false)
					{
					}
					return class1Record;
				}

				// Token: 0x060012CE RID: 4814 RVA: 0x000F73A0 File Offset: 0x000F63A0
				public ClassDefTable GetClassDef1Table()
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
					return new ClassDefTable(this.m_offsetPairPos + (uint)this.ClassDef1Offset, this.m_bufTable);
				}

				// Token: 0x060012CF RID: 4815 RVA: 0x000F73F4 File Offset: 0x000F63F4
				public ClassDefTable GetClassDef2Table()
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
					return new ClassDefTable(this.m_offsetPairPos + (uint)this.ClassDef2Offset, this.m_bufTable);
				}

				// Token: 0x060012D0 RID: 4816 RVA: 0x000F7448 File Offset: 0x000F6448
				public CoverageTable GetCoverageTable()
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
					return new CoverageTable(this.m_offsetPairPos + (uint)this.Coverage, this.m_bufTable);
				}

				// Token: 0x17000638 RID: 1592
				// (get) Token: 0x060012D1 RID: 4817 RVA: 0x000F749C File Offset: 0x000F649C
				public ushort Class1Count
				{
					get
					{
						while (this.PosFormat == 2)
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
								return this.m_bufTable.GetUshort(this.m_offsetPairPos + 12U);
							}
						}
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
				}

				// Token: 0x17000639 RID: 1593
				// (get) Token: 0x060012D2 RID: 4818 RVA: 0x000F74FC File Offset: 0x000F64FC
				public ushort Class2Count
				{
					get
					{
						while (this.PosFormat == 2)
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
								return this.m_bufTable.GetUshort(this.m_offsetPairPos + 14U);
							}
						}
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
				}

				// Token: 0x1700063A RID: 1594
				// (get) Token: 0x060012D3 RID: 4819 RVA: 0x000F755C File Offset: 0x000F655C
				public ushort ClassDef1Offset
				{
					get
					{
						while (this.PosFormat == 2)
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
								return this.m_bufTable.GetUshort(this.m_offsetPairPos + 8U);
							}
						}
						throw new InvalidOperationException();
					}
				}

				// Token: 0x1700063B RID: 1595
				// (get) Token: 0x060012D4 RID: 4820 RVA: 0x000F75BC File Offset: 0x000F65BC
				public ushort ClassDef2Offset
				{
					get
					{
						while (this.PosFormat == 2)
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
								return this.m_bufTable.GetUshort(this.m_offsetPairPos + 10U);
							}
						}
						if (true)
						{
						}
						throw new InvalidOperationException();
					}
				}

				// Token: 0x1700063C RID: 1596
				// (get) Token: 0x060012D5 RID: 4821 RVA: 0x000F761C File Offset: 0x000F661C
				public ushort Coverage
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
						return this.m_bufTable.GetUshort(this.m_offsetPairPos + 2U);
					}
				}

				// Token: 0x1700063D RID: 1597
				// (get) Token: 0x060012D6 RID: 4822 RVA: 0x000F766C File Offset: 0x000F666C
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetPairPos);
					}
				}

				// Token: 0x1700063E RID: 1598
				// (get) Token: 0x060012D7 RID: 4823 RVA: 0x000F76B8 File Offset: 0x000F66B8
				public ushort ValueFormat1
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
						return this.m_bufTable.GetUshort(this.m_offsetPairPos + 4U);
					}
				}

				// Token: 0x1700063F RID: 1599
				// (get) Token: 0x060012D8 RID: 4824 RVA: 0x000F7708 File Offset: 0x000F6708
				public ushort ValueFormat2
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
						return this.m_bufTable.GetUshort(this.m_offsetPairPos + 6U);
					}
				}

				// Token: 0x040012B0 RID: 4784
				protected MBOBuffer m_bufTable;

				// Token: 0x040012B1 RID: 4785
				protected uint m_offsetPairPos;

				// Token: 0x020002FA RID: 762
				public class Class1Record
				{
					// Token: 0x060012D9 RID: 4825 RVA: 0x000F7758 File Offset: 0x000F6758
					public Class1Record(uint offset, MBOBuffer bufTable, ushort Class2Count, uint offsetPosTable, ushort ValueFormat1, ushort ValueFormat2)
					{
						this.m_offsetClass1Record = offset;
						this.m_bufTable = bufTable;
						this.m_Class2Count = Class2Count;
						this.m_offsetPosTable = offsetPosTable;
						this.m_ValueFormat1 = ValueFormat1;
						this.m_ValueFormat2 = ValueFormat2;
					}

					// Token: 0x060012DA RID: 4826 RVA: 0x000F7798 File Offset: 0x000F6798
					public Table_GPOS.PairPos.PairPosFormat2.Class2Record GetClass2Record(uint i)
					{
						Table_GPOS.PairPos.PairPosFormat2.Class2Record class2Record;
						for (;;)
						{
							IL_0000:
							for (;;)
							{
								IL_0042:
								class2Record = null;
								int num = 1;
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0000;
									default:
										if (false)
										{
										}
										if (true)
										{
										}
										switch (num)
										{
										case 0:
										{
											ushort num2 = (ushort)(Table_GPOS.ValueRecord.SizeOfValueRecord(this.m_ValueFormat1) + Table_GPOS.ValueRecord.SizeOfValueRecord(this.m_ValueFormat2));
											uint num3 = this.m_offsetClass1Record + i * (uint)num2;
											class2Record = new Table_GPOS.PairPos.PairPosFormat2.Class2Record(num3, this.m_bufTable, this.m_offsetPosTable, this.m_ValueFormat1, this.m_ValueFormat2);
											num = 2;
											continue;
										}
										case 1:
											if (i < (uint)this.m_Class2Count)
											{
												num = 0;
												continue;
											}
											return class2Record;
										case 2:
											return class2Record;
										}
										goto IL_0042;
									}
								}
							}
						}
						return class2Record;
					}

					// Token: 0x040012B2 RID: 4786
					protected MBOBuffer m_bufTable;

					// Token: 0x040012B3 RID: 4787
					protected ushort m_Class2Count;

					// Token: 0x040012B4 RID: 4788
					private long \u25D8\u0089ª\u009E;

					// Token: 0x040012B5 RID: 4789
					protected uint m_offsetClass1Record;

					// Token: 0x040012B6 RID: 4790
					private int \u2609\u00AC\u00A7\u009C;

					// Token: 0x040012B7 RID: 4791
					protected uint m_offsetPosTable;

					// Token: 0x040012B8 RID: 4792
					protected ushort m_ValueFormat1;

					// Token: 0x040012B9 RID: 4793
					private bool[] \u2609\u008D\u00A4\u009D;

					// Token: 0x040012BA RID: 4794
					protected ushort m_ValueFormat2;
				}

				// Token: 0x020002FB RID: 763
				public class Class2Record
				{
					// Token: 0x060012DB RID: 4827 RVA: 0x000F7858 File Offset: 0x000F6858
					public Class2Record(uint offset, MBOBuffer bufTable, uint offsetPosTable, ushort ValueFormat1, ushort ValueFormat2)
					{
						this.m_offsetClass2Record = offset;
						this.m_bufTable = bufTable;
						this.m_offsetPosTable = offsetPosTable;
						this.m_ValueFormat1 = ValueFormat1;
						this.m_ValueFormat2 = ValueFormat2;
						this.m_offsetValue1 = 0U;
						this.m_offsetValue2 = (uint)((ushort)Table_GPOS.ValueRecord.SizeOfValueRecord(ValueFormat1));
					}

					// Token: 0x17000640 RID: 1600
					// (get) Token: 0x060012DC RID: 4828 RVA: 0x000F78A8 File Offset: 0x000F68A8
					public Table_GPOS.ValueRecord Value1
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
							return new Table_GPOS.ValueRecord(this.m_offsetClass2Record + this.m_offsetValue1, this.m_bufTable, this.m_offsetPosTable, this.m_ValueFormat1);
						}
					}

					// Token: 0x17000641 RID: 1601
					// (get) Token: 0x060012DD RID: 4829 RVA: 0x000F7908 File Offset: 0x000F6908
					public Table_GPOS.ValueRecord Value2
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
							return new Table_GPOS.ValueRecord(this.m_offsetClass2Record + this.m_offsetValue2, this.m_bufTable, this.m_offsetPosTable, this.m_ValueFormat2);
						}
					}

					// Token: 0x040012BB RID: 4795
					protected MBOBuffer m_bufTable;

					// Token: 0x040012BC RID: 4796
					protected uint m_offsetClass2Record;

					// Token: 0x040012BD RID: 4797
					protected uint m_offsetPosTable;

					// Token: 0x040012BE RID: 4798
					protected uint m_offsetValue1;

					// Token: 0x040012BF RID: 4799
					private string \u2460\u00A5\u00AB\u0090;

					// Token: 0x040012C0 RID: 4800
					protected uint m_offsetValue2;

					// Token: 0x040012C1 RID: 4801
					protected ushort m_ValueFormat1;

					// Token: 0x040012C2 RID: 4802
					private string \u2609\u009A\u009B\u0091;

					// Token: 0x040012C3 RID: 4803
					private bool[] \u2609ª\u0088\u0092;

					// Token: 0x040012C4 RID: 4804
					protected ushort m_ValueFormat2;
				}

				// Token: 0x020002FC RID: 764
				public enum FieldOffsets
				{
					// Token: 0x040012C6 RID: 4806
					Class1Count = 12,
					// Token: 0x040012C7 RID: 4807
					Class1Records = 16,
					// Token: 0x040012C8 RID: 4808
					Class2Count = 14,
					// Token: 0x040012C9 RID: 4809
					ClassDef1 = 8,
					// Token: 0x040012CA RID: 4810
					ClassDef2 = 10,
					// Token: 0x040012CB RID: 4811
					Coverage = 2,
					// Token: 0x040012CC RID: 4812
					PosFormat = 0,
					// Token: 0x040012CD RID: 4813
					ValueFormat1 = 4,
					// Token: 0x040012CE RID: 4814
					ValueFormat2 = 6
				}
			}
		}

		// Token: 0x020002FD RID: 765
		public class SinglePos : SubTable
		{
			// Token: 0x060012DE RID: 4830 RVA: 0x000F7968 File Offset: 0x000F6968
			public SinglePos(uint offset, MBOBuffer bufTable)
				: base(offset, bufTable)
			{
				this.m_offsetSinglePos = offset;
			}

			// Token: 0x060012DF RID: 4831 RVA: 0x000F7984 File Offset: 0x000F6984
			public override uint GetMaxContextLength()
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
				return 1U;
			}

			// Token: 0x060012E0 RID: 4832 RVA: 0x000F79C0 File Offset: 0x000F69C0
			public Table_GPOS.SinglePos.SinglePosFormat1 GetSinglePosFormat1()
			{
				int num = 18;
				if (this.PosFormat != 1)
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
							continue;
						}
						break;
					}
					if (false)
					{
					}
					throw new InvalidOperationException(PdfNamedAction.b("\ue48f晴ﶓ\ue595뢗\uf599ﺛ\uf49d얟송킣蚥솧\ud9a9貫삭\udfaf욱钳킵ힷ좹톻\udfbd뒿\ue2c1\uf5c3", num));
				}
				return new Table_GPOS.SinglePos.SinglePosFormat1(this.m_offsetSinglePos, this.m_bufTable);
			}

			// Token: 0x060012E1 RID: 4833 RVA: 0x000F7A34 File Offset: 0x000F6A34
			public Table_GPOS.SinglePos.SinglePosFormat2 GetSinglePosFormat2()
			{
				int num = 13;
				if (this.PosFormat != 2)
				{
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_002A;
						}
					}
					IL_002A:
					if (false)
					{
					}
					if (true)
					{
					}
					throw new InvalidOperationException(PdfNamedAction.b("ﾊ\ue58c\ue68e\ue290뎒杖\uf596\uf398ﺚﺜ\ueb9e膠쪢횤螦잨쒪\ud9ac辮ힰ\udcb2잴\udab6\ud8b8쾺鶼趾", num));
				}
				return new Table_GPOS.SinglePos.SinglePosFormat2(this.m_offsetSinglePos, this.m_bufTable);
			}

			// Token: 0x17000642 RID: 1602
			// (get) Token: 0x060012E2 RID: 4834 RVA: 0x000F7AA8 File Offset: 0x000F6AA8
			public ushort PosFormat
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
					return this.m_bufTable.GetUshort(this.m_offsetSinglePos);
				}
			}

			// Token: 0x040012CF RID: 4815
			protected uint m_offsetSinglePos;

			// Token: 0x020002FE RID: 766
			public enum FieldOffsets
			{
				// Token: 0x040012D1 RID: 4817
				PosFormat
			}

			// Token: 0x020002FF RID: 767
			public class SinglePosFormat1
			{
				// Token: 0x060012E3 RID: 4835 RVA: 0x000F7AF4 File Offset: 0x000F6AF4
				public SinglePosFormat1(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetSinglePos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060012E4 RID: 4836 RVA: 0x000F7B18 File Offset: 0x000F6B18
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
					return 6U + Table_GPOS.ValueRecord.SizeOfValueRecord(this.ValueFormat);
				}

				// Token: 0x060012E5 RID: 4837 RVA: 0x000F7B60 File Offset: 0x000F6B60
				private CoverageTable ᜀ()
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
					return new CoverageTable(this.m_offsetSinglePos + (uint)this.Coverage, this.m_bufTable);
				}

				// Token: 0x17000643 RID: 1603
				// (get) Token: 0x060012E6 RID: 4838 RVA: 0x000F7BB4 File Offset: 0x000F6BB4
				public ushort Coverage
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
						return this.m_bufTable.GetUshort(this.m_offsetSinglePos + 2U);
					}
				}

				// Token: 0x17000644 RID: 1604
				// (get) Token: 0x060012E7 RID: 4839 RVA: 0x000F7C04 File Offset: 0x000F6C04
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetSinglePos);
					}
				}

				// Token: 0x17000645 RID: 1605
				// (get) Token: 0x060012E8 RID: 4840 RVA: 0x000F7C50 File Offset: 0x000F6C50
				public Table_GPOS.ValueRecord Value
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
						return new Table_GPOS.ValueRecord(this.m_offsetSinglePos + 6U, this.m_bufTable, this.m_offsetSinglePos, this.ValueFormat);
					}
				}

				// Token: 0x17000646 RID: 1606
				// (get) Token: 0x060012E9 RID: 4841 RVA: 0x000F7CAC File Offset: 0x000F6CAC
				public ushort ValueFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetSinglePos + 4U);
					}
				}

				// Token: 0x040012D2 RID: 4818
				protected MBOBuffer m_bufTable;

				// Token: 0x040012D3 RID: 4819
				protected uint m_offsetSinglePos;

				// Token: 0x02000300 RID: 768
				public enum FieldOffsets
				{
					// Token: 0x040012D5 RID: 4821
					Coverage = 2,
					// Token: 0x040012D6 RID: 4822
					PosFormat = 0,
					// Token: 0x040012D7 RID: 4823
					Value = 6,
					// Token: 0x040012D8 RID: 4824
					ValueFormat = 4
				}
			}

			// Token: 0x02000301 RID: 769
			public class SinglePosFormat2
			{
				// Token: 0x060012EA RID: 4842 RVA: 0x000F7CFC File Offset: 0x000F6CFC
				public SinglePosFormat2(uint offset, MBOBuffer bufTable)
				{
					this.m_offsetSinglePos = offset;
					this.m_bufTable = bufTable;
				}

				// Token: 0x060012EB RID: 4843 RVA: 0x000F7D20 File Offset: 0x000F6D20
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
					return 8U + (uint)this.ValueCount * Table_GPOS.ValueRecord.SizeOfValueRecord(this.ValueFormat);
				}

				// Token: 0x060012EC RID: 4844 RVA: 0x000F7D70 File Offset: 0x000F6D70
				private CoverageTable ᜀ()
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
					return new CoverageTable(this.m_offsetSinglePos + (uint)this.Coverage, this.m_bufTable);
				}

				// Token: 0x060012ED RID: 4845 RVA: 0x000F7DC4 File Offset: 0x000F6DC4
				public Table_GPOS.ValueRecord GetValue(uint i)
				{
					Table_GPOS.ValueRecord valueRecord;
					for (;;)
					{
						valueRecord = null;
						int num = 0;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (i < (uint)this.ValueCount)
								{
									num = 2;
									continue;
								}
								return valueRecord;
							case 1:
								return valueRecord;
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
									uint num2 = Table_GPOS.ValueRecord.SizeOfValueRecord(this.ValueFormat);
									uint num3 = this.m_offsetSinglePos + 8U + i * num2;
									valueRecord = new Table_GPOS.ValueRecord(num3, this.m_bufTable, this.m_offsetSinglePos, this.ValueFormat);
									break;
								}
								}
								if (true)
								{
								}
								num = 1;
								continue;
							}
							break;
						}
					}
					return valueRecord;
				}

				// Token: 0x17000647 RID: 1607
				// (get) Token: 0x060012EE RID: 4846 RVA: 0x000F7E70 File Offset: 0x000F6E70
				public ushort Coverage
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
						return this.m_bufTable.GetUshort(this.m_offsetSinglePos + 2U);
					}
				}

				// Token: 0x17000648 RID: 1608
				// (get) Token: 0x060012EF RID: 4847 RVA: 0x000F7EC0 File Offset: 0x000F6EC0
				public ushort PosFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetSinglePos);
					}
				}

				// Token: 0x17000649 RID: 1609
				// (get) Token: 0x060012F0 RID: 4848 RVA: 0x000F7F0C File Offset: 0x000F6F0C
				public ushort ValueCount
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
						return this.m_bufTable.GetUshort(this.m_offsetSinglePos + 6U);
					}
				}

				// Token: 0x1700064A RID: 1610
				// (get) Token: 0x060012F1 RID: 4849 RVA: 0x000F7F5C File Offset: 0x000F6F5C
				public ushort ValueFormat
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
						return this.m_bufTable.GetUshort(this.m_offsetSinglePos + 4U);
					}
				}

				// Token: 0x040012D9 RID: 4825
				protected MBOBuffer m_bufTable;

				// Token: 0x040012DA RID: 4826
				protected uint m_offsetSinglePos;

				// Token: 0x02000302 RID: 770
				public enum FieldOffsets
				{
					// Token: 0x040012DC RID: 4828
					Coverage = 2,
					// Token: 0x040012DD RID: 4829
					PosFormat = 0,
					// Token: 0x040012DE RID: 4830
					ValueCount = 6,
					// Token: 0x040012DF RID: 4831
					ValueFormat = 4,
					// Token: 0x040012E0 RID: 4832
					ValueRecordArray = 8
				}
			}
		}

		// Token: 0x02000303 RID: 771
		public class ValueRecord
		{
			// Token: 0x060012F2 RID: 4850 RVA: 0x000F7FAC File Offset: 0x000F6FAC
			public ValueRecord(uint offset, MBOBuffer bufTable, uint offsetPosTable, ushort ValueFormat)
			{
				this.m_offsetValueRecord = offset;
				this.m_bufTable = bufTable;
				this.m_offsetPosTable = offsetPosTable;
				this.m_ValueFormat = ValueFormat;
				ushort num = 0;
				if (this.XPlacementPresent)
				{
					this.XPlacementFieldOffset = num;
					num += 2;
				}
				if (this.YPlacementPresent)
				{
					this.YPlacementFieldOffset = num;
					num += 2;
				}
				if (this.XAdvancePresent)
				{
					this.XAdvanceFieldOffset = num;
					num += 2;
				}
				if (this.YAdvancePresent)
				{
					this.YAdvanceFieldOffset = num;
					num += 2;
				}
				if (this.XPlaDevicePresent)
				{
					this.XPlaDeviceFieldOffset = num;
					num += 2;
				}
				if (this.YPlaDevicePresent)
				{
					this.YPlaDeviceFieldOffset = num;
					num += 2;
				}
				if (this.XAdvDevicePresent)
				{
					this.XAdvDeviceFieldOffset = num;
					num += 2;
				}
				if (this.YAdvDevicePresent)
				{
					this.YAdvDeviceFieldOffset = num;
					num += 2;
				}
			}

			// Token: 0x060012F3 RID: 4851 RVA: 0x000F80A4 File Offset: 0x000F70A4
			public DeviceTable GetXAdvDeviceTable()
			{
				DeviceTable deviceTable;
				for (;;)
				{
					IL_001C:
					deviceTable = null;
					for (;;)
					{
						IL_001E:
						int num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								deviceTable = new DeviceTable(this.m_offsetPosTable + (uint)this.XAdvDeviceOffset, this.m_bufTable);
								num = 4;
								continue;
							case 1:
								if (true)
								{
								}
								if (!this.XAdvDevicePresent)
								{
									return deviceTable;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_001E;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 2:
								if (this.XAdvDeviceOffset != 0)
								{
									num = 0;
									continue;
								}
								return deviceTable;
							case 3:
								num = 2;
								continue;
							case 4:
								return deviceTable;
							}
							goto IL_001C;
						}
					}
				}
				return deviceTable;
			}

			// Token: 0x060012F4 RID: 4852 RVA: 0x000F815C File Offset: 0x000F715C
			public DeviceTable GetXPlaDeviceTable()
			{
				DeviceTable deviceTable;
				for (;;)
				{
					IL_001C:
					deviceTable = null;
					for (;;)
					{
						IL_001E:
						int num = 4;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (this.XPlaDeviceOffset != 0)
								{
									num = 3;
									continue;
								}
								return deviceTable;
							case 1:
								num = 0;
								continue;
							case 2:
								return deviceTable;
							case 3:
								deviceTable = new DeviceTable(this.m_offsetPosTable + (uint)this.XPlaDeviceOffset, this.m_bufTable);
								num = 2;
								continue;
							case 4:
								if (!this.XPlaDevicePresent)
								{
									return deviceTable;
								}
								if (true)
								{
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_001E;
								default:
									if (false)
									{
									}
									num = 1;
									continue;
								}
								break;
							}
							goto IL_001C;
						}
					}
				}
				return deviceTable;
			}

			// Token: 0x060012F5 RID: 4853 RVA: 0x000F8214 File Offset: 0x000F7214
			public DeviceTable GetYAdvDeviceTable()
			{
				DeviceTable deviceTable;
				for (;;)
				{
					IL_001C:
					deviceTable = null;
					for (;;)
					{
						IL_001E:
						int num = 3;
						for (;;)
						{
							switch (num)
							{
							case 0:
								num = 4;
								continue;
							case 1:
								deviceTable = new DeviceTable(this.m_offsetPosTable + (uint)this.YAdvDeviceOffset, this.m_bufTable);
								num = 2;
								continue;
							case 2:
								return deviceTable;
							case 3:
								if (!this.YAdvDevicePresent)
								{
									return deviceTable;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_001E;
								default:
									if (false)
									{
									}
									num = 0;
									continue;
								}
								break;
							case 4:
								if (true)
								{
								}
								if (this.YAdvDeviceOffset != 0)
								{
									num = 1;
									continue;
								}
								return deviceTable;
							}
							goto IL_001C;
						}
					}
				}
				return deviceTable;
			}

			// Token: 0x060012F6 RID: 4854 RVA: 0x000F82C8 File Offset: 0x000F72C8
			public DeviceTable GetYPlaDeviceTable()
			{
				DeviceTable deviceTable;
				for (;;)
				{
					IL_001C:
					deviceTable = null;
					for (;;)
					{
						IL_001E:
						int num = 2;
						for (;;)
						{
							switch (num)
							{
							case 0:
								if (this.YPlaDeviceOffset != 0)
								{
									if (true)
									{
									}
									num = 4;
									continue;
								}
								return deviceTable;
							case 1:
								return deviceTable;
							case 2:
								if (!this.YPlaDevicePresent)
								{
									return deviceTable;
								}
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_001E;
								default:
									if (false)
									{
									}
									num = 3;
									continue;
								}
								break;
							case 3:
								num = 0;
								continue;
							case 4:
								deviceTable = new DeviceTable(this.m_offsetPosTable + (uint)this.YPlaDeviceOffset, this.m_bufTable);
								num = 1;
								continue;
							}
							goto IL_001C;
						}
					}
				}
				return deviceTable;
			}

			// Token: 0x060012F7 RID: 4855 RVA: 0x000F837C File Offset: 0x000F737C
			public static uint SizeOfValueRecord(ushort ValueFormat)
			{
				uint num2;
				for (;;)
				{
					uint num = 1U;
					num2 = 0U;
					uint num3 = 0U;
					int num4 = 6;
					for (;;)
					{
						switch (num4)
						{
						case 0:
							return num2;
						case 1:
							if (true)
							{
							}
							if (((uint)ValueFormat & num) != 0U)
							{
								num4 = 2;
								continue;
							}
							goto IL_0034;
						case 2:
							num2 += 2U;
							num4 = 3;
							continue;
						case 3:
							goto IL_005C;
						case 4:
							if (num3 >= 8U)
							{
								num4 = 0;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_005C;
							default:
								if (false)
								{
								}
								num4 = 1;
								continue;
							}
							break;
						case 5:
							goto IL_009C;
						case 6:
							goto IL_009C;
						}
						break;
						IL_0034:
						num <<= 1;
						num3 += 1U;
						num4 = 5;
						continue;
						IL_005C:
						goto IL_0034;
						IL_009C:
						num4 = 4;
					}
				}
				return num2;
			}

			// Token: 0x1700064B RID: 1611
			// (get) Token: 0x060012F8 RID: 4856 RVA: 0x000F8444 File Offset: 0x000F7444
			public ushort XAdvance
			{
				get
				{
					int num = 2;
					if (this.XAdvancePresent)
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
							return this.m_bufTable.GetUshort(this.m_offsetValueRecord + (uint)this.XAdvanceFieldOffset);
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException(PdfNamedAction.b("ꁿ\ueb81\uf783ꚅ\ue687\ue589\uf88b꺍\ue08f\ue091\uf193\ue595ﶗ\uf499\ue89b뺝즟첡蒣\uf0a5즧용\ud9ab쮭\uf6af\uddb1욳\udbb5\ud9b7캹鲻\ud8bd\ua9bfꟁ\ua8c3ꋅ", num));
				}
			}

			// Token: 0x1700064C RID: 1612
			// (get) Token: 0x060012F9 RID: 4857 RVA: 0x000F84C0 File Offset: 0x000F74C0
			public bool XAdvancePresent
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
					return (this.m_ValueFormat & 4) != 0;
				}
			}

			// Token: 0x1700064D RID: 1613
			// (get) Token: 0x060012FA RID: 4858 RVA: 0x000F850C File Offset: 0x000F750C
			public ushort XAdvDeviceOffset
			{
				get
				{
					int num = 2;
					if (this.XAdvDevicePresent)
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
							return this.m_bufTable.GetUshort(this.m_offsetValueRecord + (uint)this.XAdvDeviceFieldOffset);
						}
					}
					throw new InvalidOperationException(PdfNamedAction.b("ꁿ\ueb81\uf783ꚅ\ue687\ue589\uf88b꺍\ue08f\ue091\uf193\ue595ﶗ\uf499\ue89b뺝즟첡蒣\uf0a5즧용\ud9ab쮭\uf6af\uddb1욳\udbb5\ud9b7캹鲻\ud8bd\ua9bfꟁ\ua8c3ꋅ", num));
				}
			}

			// Token: 0x1700064E RID: 1614
			// (get) Token: 0x060012FB RID: 4859 RVA: 0x000F8588 File Offset: 0x000F7588
			public bool XAdvDevicePresent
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
					return (this.m_ValueFormat & 64) != 0;
				}
			}

			// Token: 0x1700064F RID: 1615
			// (get) Token: 0x060012FC RID: 4860 RVA: 0x000F85D4 File Offset: 0x000F75D4
			public ushort XPlacement
			{
				get
				{
					int num = 8;
					if (this.XPlacementPresent)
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
							return this.m_bufTable.GetUshort(this.m_offsetValueRecord + (uint)this.XPlacementFieldOffset);
						}
					}
					throw new InvalidOperationException(PdfNamedAction.b("ꚅ\ue187黎겋\ue08dﾏ\ue691뒓\ue695\uea97ﾙ\uef9bﮝ캟횡蒣쾥욧誩磌쾭\udcaf잱톳\uf0b5ힷ좹톻\udfbd뒿\ue2c1ꋃ꿅귇ꛉ\ua8cb", num));
				}
			}

			// Token: 0x17000650 RID: 1616
			// (get) Token: 0x060012FD RID: 4861 RVA: 0x000F8650 File Offset: 0x000F7650
			public bool XPlacementPresent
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
					return (this.m_ValueFormat & 1) != 0;
				}
			}

			// Token: 0x17000651 RID: 1617
			// (get) Token: 0x060012FE RID: 4862 RVA: 0x000F869C File Offset: 0x000F769C
			public ushort XPlaDeviceOffset
			{
				get
				{
					int num = 1;
					if (this.XPlaDevicePresent)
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
							return this.m_bufTable.GetUshort(this.m_offsetValueRecord + (uint)this.XPlaDeviceFieldOffset);
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException(PdfNamedAction.b("彾\ue880\uf082ꖄ\ue986\ue688ﾊ권ﾎ\ue390\uf692\ue694\uf296\uf798\uef9a붜\uf69e쾠莢\uf3a4욦얨\udeaa좬\ue9ae\udeb0솲\ud8b4횶춸鮺\udbbc횾꓀꿂ꇄ", num));
				}
			}

			// Token: 0x17000652 RID: 1618
			// (get) Token: 0x060012FF RID: 4863 RVA: 0x000F8718 File Offset: 0x000F7718
			public bool XPlaDevicePresent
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
					return (this.m_ValueFormat & 16) != 0;
				}
			}

			// Token: 0x17000653 RID: 1619
			// (get) Token: 0x06001300 RID: 4864 RVA: 0x000F8764 File Offset: 0x000F7764
			public ushort YAdvance
			{
				get
				{
					int num = 1;
					if (this.YAdvancePresent)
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
							return this.m_bufTable.GetUshort(this.m_offsetValueRecord + (uint)this.YAdvanceFieldOffset);
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException(PdfNamedAction.b("彾\ue880\uf082ꖄ\ue986\ue688ﾊ권ﾎ\ue390\uf692\ue694\uf296\uf798\uef9a붜\uf69e쾠莢\uf3a4욦얨\udeaa좬\ue9ae\udeb0솲\ud8b4횶춸鮺\udbbc횾꓀꿂ꇄ", num));
				}
			}

			// Token: 0x17000654 RID: 1620
			// (get) Token: 0x06001301 RID: 4865 RVA: 0x000F87E0 File Offset: 0x000F77E0
			public bool YAdvancePresent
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
					return (this.m_ValueFormat & 8) != 0;
				}
			}

			// Token: 0x17000655 RID: 1621
			// (get) Token: 0x06001302 RID: 4866 RVA: 0x000F882C File Offset: 0x000F782C
			public ushort YAdvDeviceOffset
			{
				get
				{
					int num = 0;
					if (true)
					{
					}
					if (this.YAdvDevicePresent)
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
							return this.m_bufTable.GetUshort(this.m_offsetValueRecord + (uint)this.YAdvDeviceFieldOffset);
						}
					}
					throw new InvalidOperationException(PdfNamedAction.b("幽\ue97f\uf181ꒃ\ue885\ue787ﺉ겋ﺍ\ue28f\uf791\ue793\uf395\uf697\uee99벛\uf79d캟芡\uf2a3장쒧\udfa9즫\ue8ad\udfaf삱\ud9b3ힵ첷骹\udabbힽꖿ껁ꃃ", num));
				}
			}

			// Token: 0x17000656 RID: 1622
			// (get) Token: 0x06001303 RID: 4867 RVA: 0x000F88A8 File Offset: 0x000F78A8
			public bool YAdvDevicePresent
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
					return (this.m_ValueFormat & 128) != 0;
				}
			}

			// Token: 0x17000657 RID: 1623
			// (get) Token: 0x06001304 RID: 4868 RVA: 0x000F88F8 File Offset: 0x000F78F8
			public ushort YPlacement
			{
				get
				{
					int num = 14;
					if (this.YPlacementPresent)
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
							return this.m_bufTable.GetUshort(this.m_offsetValueRecord + (uint)this.YPlacementFieldOffset);
						}
					}
					if (true)
					{
					}
					throw new InvalidOperationException(PdfNamedAction.b("겋\ue78d\ue38f늑望秊\uec97몙\uec9b\uec9d얟톡솣좥\udca7誩얫삭邯\ue4b1햳\udab5춷\udfb9請톽늿꿁ꗃ닅\ue8c7곉ꗋꯍ볏뛑", num));
				}
			}

			// Token: 0x17000658 RID: 1624
			// (get) Token: 0x06001305 RID: 4869 RVA: 0x000F8974 File Offset: 0x000F7974
			public bool YPlacementPresent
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
					return (this.m_ValueFormat & 2) != 0;
				}
			}

			// Token: 0x17000659 RID: 1625
			// (get) Token: 0x06001306 RID: 4870 RVA: 0x000F89C0 File Offset: 0x000F79C0
			public ushort YPlaDeviceOffset
			{
				get
				{
					int num = 17;
					if (!this.YPlaDevicePresent)
					{
						if (true)
						{
						}
					}
					else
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
							return this.m_bufTable.GetUshort(this.m_offsetValueRecord + (uint)this.YPlaDeviceFieldOffset);
						}
					}
					throw new InvalidOperationException(PdfNamedAction.b("꾎\uf890\ue092떔練\uf698\uef9a붜\uef9e펠욢횤슦잨\udfaa趬욮\udfb0鎲\ue3b4횶햸캺\ud8bc料껀뇂\ua8c4ꛆ뷈\uebcaꯌꛎ듐뿒뇔", num));
				}
			}

			// Token: 0x1700065A RID: 1626
			// (get) Token: 0x06001307 RID: 4871 RVA: 0x000F8A3C File Offset: 0x000F7A3C
			public bool YPlaDevicePresent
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
					return (this.m_ValueFormat & 32) != 0;
				}
			}

			// Token: 0x040012E1 RID: 4833
			private string \u2593\u0096\u00A1\u0097;

			// Token: 0x040012E2 RID: 4834
			protected MBOBuffer m_bufTable;

			// Token: 0x040012E3 RID: 4835
			private byte[] \u2460\u00A6\u008C\u00A7;

			// Token: 0x040012E4 RID: 4836
			protected uint m_offsetPosTable;

			// Token: 0x040012E5 RID: 4837
			protected uint m_offsetValueRecord;

			// Token: 0x040012E6 RID: 4838
			protected ushort m_ValueFormat;

			// Token: 0x040012E7 RID: 4839
			protected ushort XAdvanceFieldOffset;

			// Token: 0x040012E8 RID: 4840
			protected ushort XAdvDeviceFieldOffset;

			// Token: 0x040012E9 RID: 4841
			private long \u25D9\u00A4\u0085\u009B;

			// Token: 0x040012EA RID: 4842
			protected ushort XPlacementFieldOffset;

			// Token: 0x040012EB RID: 4843
			private string[] \u2593\u008D\u00A0\u00AB;

			// Token: 0x040012EC RID: 4844
			protected ushort XPlaDeviceFieldOffset;

			// Token: 0x040012ED RID: 4845
			protected ushort YAdvanceFieldOffset;

			// Token: 0x040012EE RID: 4846
			protected ushort YAdvDeviceFieldOffset;

			// Token: 0x040012EF RID: 4847
			protected ushort YPlacementFieldOffset;

			// Token: 0x040012F0 RID: 4848
			private float \u25D9\u0091\u00A0\u009B;

			// Token: 0x040012F1 RID: 4849
			protected ushort YPlaDeviceFieldOffset;
		}
	}
}
