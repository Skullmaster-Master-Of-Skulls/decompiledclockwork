using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000218 RID: 536
	public class Table_vhea : OpenTypeTable
	{
		// Token: 0x06000E66 RID: 3686 RVA: 0x000D6238 File Offset: 0x000D5238
		public Table_vhea(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000E67 RID: 3687 RVA: 0x000D6250 File Offset: 0x000D5250
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0066;
				case 2:
					this.m_cache = new Table_vhea.vhea_cache(this);
					num = 0;
					continue;
				}
				for (;;)
				{
					if (true)
					{
					}
					if (this.m_cache != null)
					{
						goto IL_0068;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0042;
					}
				}
				IL_0042:
				if (false)
				{
				}
				num = 2;
			}
			IL_0066:
			IL_0068:
			return this.m_cache;
		}

		// Token: 0x17000488 RID: 1160
		// (get) Token: 0x06000E68 RID: 3688 RVA: 0x000D62D8 File Offset: 0x000D52D8
		public short advanceHeightMax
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
				return this.m_bufTable.GetShort(10U);
			}
		}

		// Token: 0x17000489 RID: 1161
		// (get) Token: 0x06000E69 RID: 3689 RVA: 0x000D6320 File Offset: 0x000D5320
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

		// Token: 0x1700048A RID: 1162
		// (get) Token: 0x06000E6A RID: 3690 RVA: 0x000D6368 File Offset: 0x000D5368
		public short caretSlopeRise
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
				return this.m_bufTable.GetShort(18U);
			}
		}

		// Token: 0x1700048B RID: 1163
		// (get) Token: 0x06000E6B RID: 3691 RVA: 0x000D63B0 File Offset: 0x000D53B0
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

		// Token: 0x1700048C RID: 1164
		// (get) Token: 0x06000E6C RID: 3692 RVA: 0x000D63F8 File Offset: 0x000D53F8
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

		// Token: 0x1700048D RID: 1165
		// (get) Token: 0x06000E6D RID: 3693 RVA: 0x000D6440 File Offset: 0x000D5440
		public short minBottomSideBearing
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
				return this.m_bufTable.GetShort(14U);
			}
		}

		// Token: 0x1700048E RID: 1166
		// (get) Token: 0x06000E6E RID: 3694 RVA: 0x000D6488 File Offset: 0x000D5488
		public short minTopSideBearing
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
				return this.m_bufTable.GetShort(12U);
			}
		}

		// Token: 0x1700048F RID: 1167
		// (get) Token: 0x06000E6F RID: 3695 RVA: 0x000D64D0 File Offset: 0x000D54D0
		public ushort numOfLongVerMetrics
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

		// Token: 0x17000490 RID: 1168
		// (get) Token: 0x06000E70 RID: 3696 RVA: 0x000D6518 File Offset: 0x000D5518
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
				return this.m_bufTable.GetShort(24U);
			}
		}

		// Token: 0x17000491 RID: 1169
		// (get) Token: 0x06000E71 RID: 3697 RVA: 0x000D6560 File Offset: 0x000D5560
		public short reserved2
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
				return this.m_bufTable.GetShort(26U);
			}
		}

		// Token: 0x17000492 RID: 1170
		// (get) Token: 0x06000E72 RID: 3698 RVA: 0x000D65A8 File Offset: 0x000D55A8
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

		// Token: 0x17000493 RID: 1171
		// (get) Token: 0x06000E73 RID: 3699 RVA: 0x000D65F0 File Offset: 0x000D55F0
		public short reserved4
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
				return this.m_bufTable.GetShort(30U);
			}
		}

		// Token: 0x17000494 RID: 1172
		// (get) Token: 0x06000E74 RID: 3700 RVA: 0x000D6638 File Offset: 0x000D5638
		public OTFixed version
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

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000E75 RID: 3701 RVA: 0x000D6680 File Offset: 0x000D5680
		public short vertTypoAscender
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
				return this.m_bufTable.GetShort(4U);
			}
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000E76 RID: 3702 RVA: 0x000D66C8 File Offset: 0x000D56C8
		public short vertTypoDescender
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
				return this.m_bufTable.GetShort(6U);
			}
		}

		// Token: 0x17000497 RID: 1175
		// (get) Token: 0x06000E77 RID: 3703 RVA: 0x000D6710 File Offset: 0x000D5710
		public short vertTypoLineGap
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
				return this.m_bufTable.GetShort(8U);
			}
		}

		// Token: 0x17000498 RID: 1176
		// (get) Token: 0x06000E78 RID: 3704 RVA: 0x000D6758 File Offset: 0x000D5758
		public short yMaxExtent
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

		// Token: 0x02000219 RID: 537
		public enum FieldOffsets
		{
			// Token: 0x04000EEC RID: 3820
			advanceHeightMax = 10,
			// Token: 0x04000EED RID: 3821
			caretOffset = 22,
			// Token: 0x04000EEE RID: 3822
			caretSlopeRise = 18,
			// Token: 0x04000EEF RID: 3823
			caretSlopeRun = 20,
			// Token: 0x04000EF0 RID: 3824
			metricDataFormat = 32,
			// Token: 0x04000EF1 RID: 3825
			minBottomSideBearing = 14,
			// Token: 0x04000EF2 RID: 3826
			minTopSideBearing = 12,
			// Token: 0x04000EF3 RID: 3827
			numOfLongVerMetrics = 34,
			// Token: 0x04000EF4 RID: 3828
			reserved1 = 24,
			// Token: 0x04000EF5 RID: 3829
			reserved2 = 26,
			// Token: 0x04000EF6 RID: 3830
			reserved3 = 28,
			// Token: 0x04000EF7 RID: 3831
			reserved4 = 30,
			// Token: 0x04000EF8 RID: 3832
			version = 0,
			// Token: 0x04000EF9 RID: 3833
			vertTypoAscender = 4,
			// Token: 0x04000EFA RID: 3834
			vertTypoDescender = 6,
			// Token: 0x04000EFB RID: 3835
			vertTypoLineGap = 8,
			// Token: 0x04000EFC RID: 3836
			yMaxExtent = 16
		}

		// Token: 0x0200021A RID: 538
		public class vhea_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000E79 RID: 3705 RVA: 0x000D67A0 File Offset: 0x000D57A0
			public vhea_cache(Table_vhea OwnerTable)
			{
				this.m_version = OwnerTable.version;
				this.m_vertTypoAscender = OwnerTable.vertTypoAscender;
				this.m_vertTypoDescender = OwnerTable.vertTypoDescender;
				this.m_vertTypoLineGap = OwnerTable.vertTypoLineGap;
				this.m_advanceHeightMax = OwnerTable.advanceHeightMax;
				this.m_minTopSideBearing = OwnerTable.minTopSideBearing;
				this.m_minBottomSideBearing = OwnerTable.minBottomSideBearing;
				this.m_yMaxExtent = OwnerTable.yMaxExtent;
				this.m_caretSlopeRise = OwnerTable.caretSlopeRise;
				this.m_caretSlopeRun = OwnerTable.caretSlopeRun;
				this.m_caretOffset = OwnerTable.caretOffset;
				this.m_reserved1 = OwnerTable.reserved1;
				this.m_reserved2 = OwnerTable.reserved2;
				this.m_reserved3 = OwnerTable.reserved3;
				this.m_reserved4 = OwnerTable.reserved4;
				this.m_metricDataFormat = OwnerTable.metricDataFormat;
				this.m_numOfLongVerMetrics = OwnerTable.numOfLongVerMetrics;
			}

			// Token: 0x06000E7A RID: 3706 RVA: 0x000D6880 File Offset: 0x000D5880
			public override OpenTypeTable GenerateTable()
			{
				int num = 16;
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
				mbobuffer.SetFixed(this.m_version, 0U);
				mbobuffer.SetShort(this.m_vertTypoAscender, 4U);
				mbobuffer.SetShort(this.m_vertTypoDescender, 6U);
				mbobuffer.SetShort(this.m_vertTypoLineGap, 8U);
				mbobuffer.SetShort(this.m_advanceHeightMax, 10U);
				mbobuffer.SetShort(this.m_minTopSideBearing, 12U);
				mbobuffer.SetShort(this.m_minBottomSideBearing, 14U);
				mbobuffer.SetShort(this.m_yMaxExtent, 16U);
				mbobuffer.SetShort(this.m_caretSlopeRise, 18U);
				mbobuffer.SetShort(this.m_caretSlopeRun, 20U);
				mbobuffer.SetShort(this.m_caretOffset, 22U);
				mbobuffer.SetShort(this.m_reserved1, 24U);
				mbobuffer.SetShort(this.m_reserved2, 26U);
				mbobuffer.SetShort(this.m_reserved3, 28U);
				mbobuffer.SetShort(this.m_reserved4, 30U);
				mbobuffer.SetShort(this.m_metricDataFormat, 32U);
				mbobuffer.SetUshort(this.m_numOfLongVerMetrics, 34U);
				return new Table_vhea(PdfNamedAction.b("\uf88d\uf88f\uf791\uf593", num), mbobuffer);
			}

			// Token: 0x17000499 RID: 1177
			// (get) Token: 0x06000E7B RID: 3707 RVA: 0x000D69D0 File Offset: 0x000D59D0
			// (set) Token: 0x06000E7C RID: 3708 RVA: 0x000D6A14 File Offset: 0x000D5A14
			public short advanceHeightMax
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
					return this.m_advanceHeightMax;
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
					this.m_advanceHeightMax = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700049A RID: 1178
			// (get) Token: 0x06000E7D RID: 3709 RVA: 0x000D6A60 File Offset: 0x000D5A60
			// (set) Token: 0x06000E7E RID: 3710 RVA: 0x000D6AA4 File Offset: 0x000D5AA4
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

			// Token: 0x1700049B RID: 1179
			// (get) Token: 0x06000E7F RID: 3711 RVA: 0x000D6AF0 File Offset: 0x000D5AF0
			// (set) Token: 0x06000E80 RID: 3712 RVA: 0x000D6B34 File Offset: 0x000D5B34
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

			// Token: 0x1700049C RID: 1180
			// (get) Token: 0x06000E81 RID: 3713 RVA: 0x000D6B80 File Offset: 0x000D5B80
			// (set) Token: 0x06000E82 RID: 3714 RVA: 0x000D6BC4 File Offset: 0x000D5BC4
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
					return this.m_caretSlopeRun;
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
					this.m_caretSlopeRun = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700049D RID: 1181
			// (get) Token: 0x06000E83 RID: 3715 RVA: 0x000D6C10 File Offset: 0x000D5C10
			// (set) Token: 0x06000E84 RID: 3716 RVA: 0x000D6C54 File Offset: 0x000D5C54
			public short metricDataFormat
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
					return this.m_metricDataFormat;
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
					this.m_metricDataFormat = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700049E RID: 1182
			// (get) Token: 0x06000E85 RID: 3717 RVA: 0x000D6CA0 File Offset: 0x000D5CA0
			// (set) Token: 0x06000E86 RID: 3718 RVA: 0x000D6CE4 File Offset: 0x000D5CE4
			public short minBottomSideBearing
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
					return this.m_minBottomSideBearing;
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
					this.m_minBottomSideBearing = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x1700049F RID: 1183
			// (get) Token: 0x06000E87 RID: 3719 RVA: 0x000D6D30 File Offset: 0x000D5D30
			// (set) Token: 0x06000E88 RID: 3720 RVA: 0x000D6D74 File Offset: 0x000D5D74
			public short minTopSideBearing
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
					return this.m_minTopSideBearing;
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
					this.m_minTopSideBearing = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004A0 RID: 1184
			// (get) Token: 0x06000E89 RID: 3721 RVA: 0x000D6DC0 File Offset: 0x000D5DC0
			// (set) Token: 0x06000E8A RID: 3722 RVA: 0x000D6E04 File Offset: 0x000D5E04
			public ushort numOfLongVerMetrics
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
					return this.m_numOfLongVerMetrics;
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
					this.m_numOfLongVerMetrics = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004A1 RID: 1185
			// (get) Token: 0x06000E8B RID: 3723 RVA: 0x000D6E50 File Offset: 0x000D5E50
			// (set) Token: 0x06000E8C RID: 3724 RVA: 0x000D6E94 File Offset: 0x000D5E94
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

			// Token: 0x170004A2 RID: 1186
			// (get) Token: 0x06000E8D RID: 3725 RVA: 0x000D6EE0 File Offset: 0x000D5EE0
			// (set) Token: 0x06000E8E RID: 3726 RVA: 0x000D6F24 File Offset: 0x000D5F24
			public short reserved2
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

			// Token: 0x170004A3 RID: 1187
			// (get) Token: 0x06000E8F RID: 3727 RVA: 0x000D6F70 File Offset: 0x000D5F70
			// (set) Token: 0x06000E90 RID: 3728 RVA: 0x000D6FB4 File Offset: 0x000D5FB4
			public short reserved3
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
					return this.m_reserved3;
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
					this.m_reserved3 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004A4 RID: 1188
			// (get) Token: 0x06000E91 RID: 3729 RVA: 0x000D7000 File Offset: 0x000D6000
			// (set) Token: 0x06000E92 RID: 3730 RVA: 0x000D7044 File Offset: 0x000D6044
			public short reserved4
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
					return this.m_reserved4;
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
					this.m_reserved4 = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004A5 RID: 1189
			// (get) Token: 0x06000E93 RID: 3731 RVA: 0x000D7090 File Offset: 0x000D6090
			// (set) Token: 0x06000E94 RID: 3732 RVA: 0x000D70D4 File Offset: 0x000D60D4
			public OTFixed version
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

			// Token: 0x170004A6 RID: 1190
			// (get) Token: 0x06000E95 RID: 3733 RVA: 0x000D7120 File Offset: 0x000D6120
			// (set) Token: 0x06000E96 RID: 3734 RVA: 0x000D7164 File Offset: 0x000D6164
			public short vertTypoAscender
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
					return this.m_vertTypoAscender;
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
					this.m_vertTypoAscender = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004A7 RID: 1191
			// (get) Token: 0x06000E97 RID: 3735 RVA: 0x000D71B0 File Offset: 0x000D61B0
			// (set) Token: 0x06000E98 RID: 3736 RVA: 0x000D71F4 File Offset: 0x000D61F4
			public short vertTypoDescender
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
					return this.m_vertTypoDescender;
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
					this.m_vertTypoDescender = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004A8 RID: 1192
			// (get) Token: 0x06000E99 RID: 3737 RVA: 0x000D7240 File Offset: 0x000D6240
			// (set) Token: 0x06000E9A RID: 3738 RVA: 0x000D7284 File Offset: 0x000D6284
			public short vertTypoLineGap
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
					return this.m_vertTypoLineGap;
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
					this.m_vertTypoLineGap = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004A9 RID: 1193
			// (get) Token: 0x06000E9B RID: 3739 RVA: 0x000D72D0 File Offset: 0x000D62D0
			// (set) Token: 0x06000E9C RID: 3740 RVA: 0x000D7314 File Offset: 0x000D6314
			public short yMaxExtent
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
					return this.m_yMaxExtent;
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
					this.m_yMaxExtent = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04000EFD RID: 3837
			protected short m_advanceHeightMax;

			// Token: 0x04000EFE RID: 3838
			protected short m_caretOffset;

			// Token: 0x04000EFF RID: 3839
			protected short m_caretSlopeRise;

			// Token: 0x04000F00 RID: 3840
			protected short m_caretSlopeRun;

			// Token: 0x04000F01 RID: 3841
			protected short m_metricDataFormat;

			// Token: 0x04000F02 RID: 3842
			protected short m_minBottomSideBearing;

			// Token: 0x04000F03 RID: 3843
			protected short m_minTopSideBearing;

			// Token: 0x04000F04 RID: 3844
			protected ushort m_numOfLongVerMetrics;

			// Token: 0x04000F05 RID: 3845
			protected short m_reserved1;

			// Token: 0x04000F06 RID: 3846
			protected short m_reserved2;

			// Token: 0x04000F07 RID: 3847
			private bool \u25D8\u008C\u0091\u0099;

			// Token: 0x04000F08 RID: 3848
			protected short m_reserved3;

			// Token: 0x04000F09 RID: 3849
			protected short m_reserved4;

			// Token: 0x04000F0A RID: 3850
			protected OTFixed m_version;

			// Token: 0x04000F0B RID: 3851
			protected short m_vertTypoAscender;

			// Token: 0x04000F0C RID: 3852
			protected short m_vertTypoDescender;

			// Token: 0x04000F0D RID: 3853
			protected short m_vertTypoLineGap;

			// Token: 0x04000F0E RID: 3854
			protected short m_yMaxExtent;
		}
	}
}
