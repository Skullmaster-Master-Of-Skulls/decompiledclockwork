using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x020002A4 RID: 676
	public class Table_hhea : OpenTypeTable
	{
		// Token: 0x06001178 RID: 4472 RVA: 0x000EF8AC File Offset: 0x000EE8AC
		public Table_hhea(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06001179 RID: 4473 RVA: 0x000EF8C4 File Offset: 0x000EE8C4
		public override OpenTypeTable.DataCache GetCache()
		{
			for (;;)
			{
				IL_0000:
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
							goto IL_0000;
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
					case 1:
						goto IL_0070;
					case 2:
						this.m_cache = new Table_hhea.hhea_cache(this);
						num = 1;
						continue;
					}
					if (this.m_cache != null)
					{
						goto IL_0072;
					}
					num = 2;
				}
			}
			IL_0070:
			IL_0072:
			return this.m_cache;
		}

		// Token: 0x170005AE RID: 1454
		// (get) Token: 0x0600117A RID: 4474 RVA: 0x000EF94C File Offset: 0x000EE94C
		public ushort advanceWidthMax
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
				return this.m_bufTable.GetUshort(10U);
			}
		}

		// Token: 0x170005AF RID: 1455
		// (get) Token: 0x0600117B RID: 4475 RVA: 0x000EF994 File Offset: 0x000EE994
		public short Ascender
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
				return this.m_bufTable.GetShort(4U);
			}
		}

		// Token: 0x170005B0 RID: 1456
		// (get) Token: 0x0600117C RID: 4476 RVA: 0x000EF9DC File Offset: 0x000EE9DC
		public short caretOffset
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
				return this.m_bufTable.GetShort(22U);
			}
		}

		// Token: 0x170005B1 RID: 1457
		// (get) Token: 0x0600117D RID: 4477 RVA: 0x000EFA24 File Offset: 0x000EEA24
		public short caretSlopeRise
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
				return this.m_bufTable.GetShort(18U);
			}
		}

		// Token: 0x170005B2 RID: 1458
		// (get) Token: 0x0600117E RID: 4478 RVA: 0x000EFA6C File Offset: 0x000EEA6C
		public short caretSlopeRun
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
				return this.m_bufTable.GetShort(20U);
			}
		}

		// Token: 0x170005B3 RID: 1459
		// (get) Token: 0x0600117F RID: 4479 RVA: 0x000EFAB4 File Offset: 0x000EEAB4
		public short Descender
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
				return this.m_bufTable.GetShort(6U);
			}
		}

		// Token: 0x170005B4 RID: 1460
		// (get) Token: 0x06001180 RID: 4480 RVA: 0x000EFAFC File Offset: 0x000EEAFC
		public short LineGap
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
				return this.m_bufTable.GetShort(8U);
			}
		}

		// Token: 0x170005B5 RID: 1461
		// (get) Token: 0x06001181 RID: 4481 RVA: 0x000EFB44 File Offset: 0x000EEB44
		public short metricDataFormat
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
				return this.m_bufTable.GetShort(32U);
			}
		}

		// Token: 0x170005B6 RID: 1462
		// (get) Token: 0x06001182 RID: 4482 RVA: 0x000EFB8C File Offset: 0x000EEB8C
		public short minLeftSideBearing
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
				return this.m_bufTable.GetShort(12U);
			}
		}

		// Token: 0x170005B7 RID: 1463
		// (get) Token: 0x06001183 RID: 4483 RVA: 0x000EFBD4 File Offset: 0x000EEBD4
		public short minRightSideBearing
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
				return this.m_bufTable.GetShort(14U);
			}
		}

		// Token: 0x170005B8 RID: 1464
		// (get) Token: 0x06001184 RID: 4484 RVA: 0x000EFC1C File Offset: 0x000EEC1C
		public ushort numberOfHMetrics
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
				return this.m_bufTable.GetUshort(34U);
			}
		}

		// Token: 0x170005B9 RID: 1465
		// (get) Token: 0x06001185 RID: 4485 RVA: 0x000EFC64 File Offset: 0x000EEC64
		public short reserved1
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
				return this.m_bufTable.GetShort(24U);
			}
		}

		// Token: 0x170005BA RID: 1466
		// (get) Token: 0x06001186 RID: 4486 RVA: 0x000EFCAC File Offset: 0x000EECAC
		public short reserved2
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
				return this.m_bufTable.GetShort(26U);
			}
		}

		// Token: 0x170005BB RID: 1467
		// (get) Token: 0x06001187 RID: 4487 RVA: 0x000EFCF4 File Offset: 0x000EECF4
		public short reserved3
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
				return this.m_bufTable.GetShort(28U);
			}
		}

		// Token: 0x170005BC RID: 1468
		// (get) Token: 0x06001188 RID: 4488 RVA: 0x000EFD3C File Offset: 0x000EED3C
		public short reserved4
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
				return this.m_bufTable.GetShort(30U);
			}
		}

		// Token: 0x170005BD RID: 1469
		// (get) Token: 0x06001189 RID: 4489 RVA: 0x000EFD84 File Offset: 0x000EED84
		public OTFixed TableVersionNumber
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

		// Token: 0x170005BE RID: 1470
		// (get) Token: 0x0600118A RID: 4490 RVA: 0x000EFDCC File Offset: 0x000EEDCC
		public short xMaxExtent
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
				return this.m_bufTable.GetShort(16U);
			}
		}

		// Token: 0x020002A5 RID: 677
		public enum FieldOffsets
		{
			// Token: 0x04001184 RID: 4484
			advanceWidthMax = 10,
			// Token: 0x04001185 RID: 4485
			Ascender = 4,
			// Token: 0x04001186 RID: 4486
			caretOffset = 22,
			// Token: 0x04001187 RID: 4487
			caretSlopeRise = 18,
			// Token: 0x04001188 RID: 4488
			caretSlopeRun = 20,
			// Token: 0x04001189 RID: 4489
			Descender = 6,
			// Token: 0x0400118A RID: 4490
			LineGap = 8,
			// Token: 0x0400118B RID: 4491
			metricDataFormat = 32,
			// Token: 0x0400118C RID: 4492
			minLeftSideBearing = 12,
			// Token: 0x0400118D RID: 4493
			minRightSideBearing = 14,
			// Token: 0x0400118E RID: 4494
			numberOfHMetrics = 34,
			// Token: 0x0400118F RID: 4495
			reserved1 = 24,
			// Token: 0x04001190 RID: 4496
			reserved2 = 26,
			// Token: 0x04001191 RID: 4497
			reserved3 = 28,
			// Token: 0x04001192 RID: 4498
			reserved4 = 30,
			// Token: 0x04001193 RID: 4499
			TableVersionNumber = 0,
			// Token: 0x04001194 RID: 4500
			xMaxExtent = 16
		}

		// Token: 0x020002A6 RID: 678
		public class hhea_cache : OpenTypeTable.DataCache
		{
			// Token: 0x0600118B RID: 4491 RVA: 0x000EFE14 File Offset: 0x000EEE14
			public hhea_cache(Table_hhea OwnerTable)
			{
				this.m_TableVersionNumber = OwnerTable.TableVersionNumber;
				this.m_Ascender = OwnerTable.Ascender;
				this.m_Descender = OwnerTable.Descender;
				this.m_LineGap = OwnerTable.LineGap;
				this.m_advanceWidthMax = OwnerTable.advanceWidthMax;
				this.m_minLeftSideBearing = OwnerTable.minLeftSideBearing;
				this.m_minRightSideBearing = OwnerTable.minRightSideBearing;
				this.m_xMaxExtent = OwnerTable.xMaxExtent;
				this.m_caretSlopeRise = OwnerTable.caretSlopeRise;
				this.m_caretSlopeRun = OwnerTable.caretSlopeRun;
				this.m_caretOffset = OwnerTable.caretOffset;
				this.m_reserved1 = OwnerTable.reserved1;
				this.m_reserved2 = OwnerTable.reserved2;
				this.m_reserved3 = OwnerTable.reserved3;
				this.m_reserved4 = OwnerTable.reserved4;
				this.m_metricDataFormat = OwnerTable.metricDataFormat;
				this.m_numberOfHMetrics = OwnerTable.numberOfHMetrics;
			}

			// Token: 0x0600118C RID: 4492 RVA: 0x000EFEF4 File Offset: 0x000EEEF4
			public override OpenTypeTable GenerateTable()
			{
				int num = 12;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				MBOBuffer mbobuffer = new MBOBuffer(36U);
				mbobuffer.SetFixed(this.m_TableVersionNumber, 0U);
				mbobuffer.SetShort(this.m_Ascender, 4U);
				mbobuffer.SetShort(this.m_Descender, 6U);
				mbobuffer.SetShort(this.m_LineGap, 8U);
				mbobuffer.SetUshort(this.m_advanceWidthMax, 10U);
				mbobuffer.SetShort(this.m_minLeftSideBearing, 12U);
				mbobuffer.SetShort(this.m_minRightSideBearing, 14U);
				mbobuffer.SetShort(this.m_xMaxExtent, 16U);
				mbobuffer.SetShort(this.m_caretSlopeRise, 18U);
				mbobuffer.SetShort(this.m_caretSlopeRun, 20U);
				mbobuffer.SetShort(this.m_caretOffset, 22U);
				mbobuffer.SetShort(this.m_reserved1, 24U);
				mbobuffer.SetShort(this.m_reserved2, 26U);
				mbobuffer.SetShort(this.m_reserved3, 28U);
				mbobuffer.SetShort(this.m_reserved4, 30U);
				mbobuffer.SetShort(this.m_metricDataFormat, 32U);
				mbobuffer.SetUshort(this.m_numberOfHMetrics, 34U);
				return new Table_hhea(PdfNamedAction.b("\ue289\ue48b\ueb8d\uf18f", num), mbobuffer);
			}

			// Token: 0x170005BF RID: 1471
			// (get) Token: 0x0600118D RID: 4493 RVA: 0x000F0044 File Offset: 0x000EF044
			// (set) Token: 0x0600118E RID: 4494 RVA: 0x000F0088 File Offset: 0x000EF088
			public ushort advanceWidthMax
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
					return this.m_advanceWidthMax;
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
					this.m_advanceWidthMax = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C0 RID: 1472
			// (get) Token: 0x0600118F RID: 4495 RVA: 0x000F00D4 File Offset: 0x000EF0D4
			// (set) Token: 0x06001190 RID: 4496 RVA: 0x000F0118 File Offset: 0x000EF118
			public short Ascender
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
					return this.m_Ascender;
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
					this.m_Ascender = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C1 RID: 1473
			// (get) Token: 0x06001191 RID: 4497 RVA: 0x000F0164 File Offset: 0x000EF164
			// (set) Token: 0x06001192 RID: 4498 RVA: 0x000F01A8 File Offset: 0x000EF1A8
			public short caretOffset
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
					return this.m_caretOffset;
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
					this.m_caretOffset = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C2 RID: 1474
			// (get) Token: 0x06001193 RID: 4499 RVA: 0x000F01F4 File Offset: 0x000EF1F4
			// (set) Token: 0x06001194 RID: 4500 RVA: 0x000F0238 File Offset: 0x000EF238
			public short caretSlopeRise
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
					return this.m_caretSlopeRise;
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
					this.m_caretSlopeRise = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C3 RID: 1475
			// (get) Token: 0x06001195 RID: 4501 RVA: 0x000F0284 File Offset: 0x000EF284
			// (set) Token: 0x06001196 RID: 4502 RVA: 0x000F02C8 File Offset: 0x000EF2C8
			public short caretSlopeRun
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
					return this.m_caretSlopeRun;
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
					this.m_caretSlopeRun = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C4 RID: 1476
			// (get) Token: 0x06001197 RID: 4503 RVA: 0x000F0314 File Offset: 0x000EF314
			// (set) Token: 0x06001198 RID: 4504 RVA: 0x000F0358 File Offset: 0x000EF358
			public short Descender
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
					return this.m_Descender;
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
					this.m_Descender = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C5 RID: 1477
			// (get) Token: 0x06001199 RID: 4505 RVA: 0x000F03A4 File Offset: 0x000EF3A4
			// (set) Token: 0x0600119A RID: 4506 RVA: 0x000F03E8 File Offset: 0x000EF3E8
			public short LineGap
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
					return this.m_LineGap;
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
					this.m_LineGap = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C6 RID: 1478
			// (get) Token: 0x0600119B RID: 4507 RVA: 0x000F0434 File Offset: 0x000EF434
			// (set) Token: 0x0600119C RID: 4508 RVA: 0x000F0478 File Offset: 0x000EF478
			public short metricDataFormat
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
					return this.m_metricDataFormat;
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
					this.m_metricDataFormat = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C7 RID: 1479
			// (get) Token: 0x0600119D RID: 4509 RVA: 0x000F04C4 File Offset: 0x000EF4C4
			// (set) Token: 0x0600119E RID: 4510 RVA: 0x000F0508 File Offset: 0x000EF508
			public short minLeftSideBearing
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
					return this.m_minLeftSideBearing;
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
					this.m_minLeftSideBearing = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C8 RID: 1480
			// (get) Token: 0x0600119F RID: 4511 RVA: 0x000F0554 File Offset: 0x000EF554
			// (set) Token: 0x060011A0 RID: 4512 RVA: 0x000F0598 File Offset: 0x000EF598
			public short minRightSideBearing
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
					return this.m_minRightSideBearing;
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
					this.m_minRightSideBearing = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005C9 RID: 1481
			// (get) Token: 0x060011A1 RID: 4513 RVA: 0x000F05E4 File Offset: 0x000EF5E4
			// (set) Token: 0x060011A2 RID: 4514 RVA: 0x000F0628 File Offset: 0x000EF628
			public ushort numberOfHMetrics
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
					return this.m_numberOfHMetrics;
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
					this.m_numberOfHMetrics = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005CA RID: 1482
			// (get) Token: 0x060011A3 RID: 4515 RVA: 0x000F0674 File Offset: 0x000EF674
			// (set) Token: 0x060011A4 RID: 4516 RVA: 0x000F06B8 File Offset: 0x000EF6B8
			public short reserved1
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
					return this.m_reserved1;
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
					this.m_reserved1 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005CB RID: 1483
			// (get) Token: 0x060011A5 RID: 4517 RVA: 0x000F0704 File Offset: 0x000EF704
			// (set) Token: 0x060011A6 RID: 4518 RVA: 0x000F0748 File Offset: 0x000EF748
			public short reserved2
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
					return this.m_reserved2;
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
					this.m_reserved2 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005CC RID: 1484
			// (get) Token: 0x060011A7 RID: 4519 RVA: 0x000F0794 File Offset: 0x000EF794
			// (set) Token: 0x060011A8 RID: 4520 RVA: 0x000F07D8 File Offset: 0x000EF7D8
			public short reserved3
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
					return this.m_reserved3;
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
					this.m_reserved3 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005CD RID: 1485
			// (get) Token: 0x060011A9 RID: 4521 RVA: 0x000F0824 File Offset: 0x000EF824
			// (set) Token: 0x060011AA RID: 4522 RVA: 0x000F0868 File Offset: 0x000EF868
			public short reserved4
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
					return this.m_reserved4;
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
					this.m_reserved4 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005CE RID: 1486
			// (get) Token: 0x060011AB RID: 4523 RVA: 0x000F08B4 File Offset: 0x000EF8B4
			// (set) Token: 0x060011AC RID: 4524 RVA: 0x000F08F8 File Offset: 0x000EF8F8
			public OTFixed TableVersionNumber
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
					return this.m_TableVersionNumber;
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
					this.m_TableVersionNumber = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170005CF RID: 1487
			// (get) Token: 0x060011AD RID: 4525 RVA: 0x000F0944 File Offset: 0x000EF944
			// (set) Token: 0x060011AE RID: 4526 RVA: 0x000F0988 File Offset: 0x000EF988
			public short xMaxExtent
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
					return this.m_xMaxExtent;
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
					this.m_xMaxExtent = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04001195 RID: 4501
			protected ushort m_advanceWidthMax;

			// Token: 0x04001196 RID: 4502
			protected short m_Ascender;

			// Token: 0x04001197 RID: 4503
			protected short m_caretOffset;

			// Token: 0x04001198 RID: 4504
			protected short m_caretSlopeRise;

			// Token: 0x04001199 RID: 4505
			protected short m_caretSlopeRun;

			// Token: 0x0400119A RID: 4506
			protected short m_Descender;

			// Token: 0x0400119B RID: 4507
			protected short m_LineGap;

			// Token: 0x0400119C RID: 4508
			protected short m_metricDataFormat;

			// Token: 0x0400119D RID: 4509
			private float \u2460\u00AE\u007F\u009F;

			// Token: 0x0400119E RID: 4510
			protected short m_minLeftSideBearing;

			// Token: 0x0400119F RID: 4511
			protected short m_minRightSideBearing;

			// Token: 0x040011A0 RID: 4512
			protected ushort m_numberOfHMetrics;

			// Token: 0x040011A1 RID: 4513
			protected short m_reserved1;

			// Token: 0x040011A2 RID: 4514
			protected short m_reserved2;

			// Token: 0x040011A3 RID: 4515
			protected short m_reserved3;

			// Token: 0x040011A4 RID: 4516
			protected short m_reserved4;

			// Token: 0x040011A5 RID: 4517
			protected OTFixed m_TableVersionNumber;

			// Token: 0x040011A6 RID: 4518
			protected short m_xMaxExtent;
		}
	}
}
