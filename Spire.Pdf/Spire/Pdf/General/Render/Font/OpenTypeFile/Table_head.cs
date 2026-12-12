using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000234 RID: 564
	public class Table_head : OpenTypeTable
	{
		// Token: 0x06000F07 RID: 3847 RVA: 0x000DC8AC File Offset: 0x000DB8AC
		public Table_head(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000F08 RID: 3848 RVA: 0x000DC8C4 File Offset: 0x000DB8C4
		public override uint CalcChecksum()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return this.m_bufTable.CalcChecksum() - this.checkSumAdjustment;
		}

		// Token: 0x06000F09 RID: 3849 RVA: 0x000DC914 File Offset: 0x000DB914
		public long DateTimeToSecondsSince1904(DateTime dt)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			DateTime dateTime = new DateTime(1904, 1, 1);
			return (long)dt.Subtract(dateTime).TotalSeconds;
		}

		// Token: 0x06000F0A RID: 3850 RVA: 0x000DC970 File Offset: 0x000DB970
		public override OpenTypeTable.DataCache GetCache()
		{
			for (;;)
			{
				IL_0000:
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
							goto IL_0000;
						default:
							if (false)
							{
							}
							this.m_cache = new Table_head.head_cache(this);
							if (true)
							{
							}
							num = 1;
							continue;
						}
						break;
					case 1:
						goto IL_0070;
					}
					if (this.m_cache != null)
					{
						goto IL_0072;
					}
					num = 0;
				}
			}
			IL_0070:
			IL_0072:
			return this.m_cache;
		}

		// Token: 0x06000F0B RID: 3851 RVA: 0x000DC9F8 File Offset: 0x000DB9F8
		public DateTime GetCreatedDateTime()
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
			DateTime dateTime = new DateTime(1904, 1, 1);
			return dateTime.AddSeconds((double)this.created);
		}

		// Token: 0x06000F0C RID: 3852 RVA: 0x000DCA50 File Offset: 0x000DBA50
		public DateTime GetModifiedDateTime()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			DateTime dateTime = new DateTime(1904, 1, 1);
			return dateTime.AddSeconds((double)this.modified);
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000F0D RID: 3853 RVA: 0x000DCAA8 File Offset: 0x000DBAA8
		public uint checkSumAdjustment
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
				return this.m_bufTable.GetUint(8U);
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000F0E RID: 3854 RVA: 0x000DCAF0 File Offset: 0x000DBAF0
		public long created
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
				return this.m_bufTable.GetLong(20U);
			}
		}

		// Token: 0x170004D5 RID: 1237
		// (get) Token: 0x06000F0F RID: 3855 RVA: 0x000DCB38 File Offset: 0x000DBB38
		public ushort flags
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
				return this.m_bufTable.GetUshort(16U);
			}
		}

		// Token: 0x170004D6 RID: 1238
		// (get) Token: 0x06000F10 RID: 3856 RVA: 0x000DCB80 File Offset: 0x000DBB80
		public short fontDirectionHint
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
				return this.m_bufTable.GetShort(48U);
			}
		}

		// Token: 0x170004D7 RID: 1239
		// (get) Token: 0x06000F11 RID: 3857 RVA: 0x000DCBC8 File Offset: 0x000DBBC8
		public OTFixed fontRevision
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
				return this.m_bufTable.GetFixed(4U);
			}
		}

		// Token: 0x170004D8 RID: 1240
		// (get) Token: 0x06000F12 RID: 3858 RVA: 0x000DCC10 File Offset: 0x000DBC10
		public short glyphDataFormat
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
				return this.m_bufTable.GetShort(52U);
			}
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000F13 RID: 3859 RVA: 0x000DCC58 File Offset: 0x000DBC58
		public short indexToLocFormat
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
				return this.m_bufTable.GetShort(50U);
			}
		}

		// Token: 0x170004DA RID: 1242
		// (get) Token: 0x06000F14 RID: 3860 RVA: 0x000DCCA0 File Offset: 0x000DBCA0
		public ushort lowestRecPPEM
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
				return this.m_bufTable.GetUshort(46U);
			}
		}

		// Token: 0x170004DB RID: 1243
		// (get) Token: 0x06000F15 RID: 3861 RVA: 0x000DCCE8 File Offset: 0x000DBCE8
		public ushort macStyle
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
				return this.m_bufTable.GetUshort(44U);
			}
		}

		// Token: 0x170004DC RID: 1244
		// (get) Token: 0x06000F16 RID: 3862 RVA: 0x000DCD30 File Offset: 0x000DBD30
		public uint magicNumber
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
				return this.m_bufTable.GetUint(12U);
			}
		}

		// Token: 0x170004DD RID: 1245
		// (get) Token: 0x06000F17 RID: 3863 RVA: 0x000DCD78 File Offset: 0x000DBD78
		public long modified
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
				return this.m_bufTable.GetLong(28U);
			}
		}

		// Token: 0x170004DE RID: 1246
		// (get) Token: 0x06000F18 RID: 3864 RVA: 0x000DCDC0 File Offset: 0x000DBDC0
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

		// Token: 0x170004DF RID: 1247
		// (get) Token: 0x06000F19 RID: 3865 RVA: 0x000DCE08 File Offset: 0x000DBE08
		public ushort unitsPerEm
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
				return this.m_bufTable.GetUshort(18U);
			}
		}

		// Token: 0x170004E0 RID: 1248
		// (get) Token: 0x06000F1A RID: 3866 RVA: 0x000DCE50 File Offset: 0x000DBE50
		public short xMax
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
				return this.m_bufTable.GetShort(40U);
			}
		}

		// Token: 0x170004E1 RID: 1249
		// (get) Token: 0x06000F1B RID: 3867 RVA: 0x000DCE98 File Offset: 0x000DBE98
		public short xMin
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
				return this.m_bufTable.GetShort(36U);
			}
		}

		// Token: 0x170004E2 RID: 1250
		// (get) Token: 0x06000F1C RID: 3868 RVA: 0x000DCEE0 File Offset: 0x000DBEE0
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
				return this.m_bufTable.GetShort(42U);
			}
		}

		// Token: 0x170004E3 RID: 1251
		// (get) Token: 0x06000F1D RID: 3869 RVA: 0x000DCF28 File Offset: 0x000DBF28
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
				return this.m_bufTable.GetShort(38U);
			}
		}

		// Token: 0x02000235 RID: 565
		public enum FieldOffsets
		{
			// Token: 0x04000F9F RID: 3999
			checkSumAdjustment = 8,
			// Token: 0x04000FA0 RID: 4000
			created = 20,
			// Token: 0x04000FA1 RID: 4001
			flags = 16,
			// Token: 0x04000FA2 RID: 4002
			fontDirectionHint = 48,
			// Token: 0x04000FA3 RID: 4003
			fontRevision = 4,
			// Token: 0x04000FA4 RID: 4004
			glyphDataFormat = 52,
			// Token: 0x04000FA5 RID: 4005
			indexToLocFormat = 50,
			// Token: 0x04000FA6 RID: 4006
			lowestRecPPEM = 46,
			// Token: 0x04000FA7 RID: 4007
			macStyle = 44,
			// Token: 0x04000FA8 RID: 4008
			magicNumber = 12,
			// Token: 0x04000FA9 RID: 4009
			modified = 28,
			// Token: 0x04000FAA RID: 4010
			TableVersionNumber = 0,
			// Token: 0x04000FAB RID: 4011
			unitsPerEm = 18,
			// Token: 0x04000FAC RID: 4012
			xMax = 40,
			// Token: 0x04000FAD RID: 4013
			xMin = 36,
			// Token: 0x04000FAE RID: 4014
			yMax = 42,
			// Token: 0x04000FAF RID: 4015
			yMin = 38
		}

		// Token: 0x02000236 RID: 566
		public class head_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000F1E RID: 3870 RVA: 0x000DCF70 File Offset: 0x000DBF70
			public head_cache(Table_head OwnerTable)
			{
				this.m_TableVersion = OwnerTable.TableVersionNumber;
				this.m_fontRevision = OwnerTable.fontRevision;
				this.m_checkSumAdjustment = OwnerTable.checkSumAdjustment;
				this.m_magicNumber = OwnerTable.magicNumber;
				this.m_flags = OwnerTable.flags;
				this.m_unitsPerEm = OwnerTable.unitsPerEm;
				this.m_created = OwnerTable.created;
				this.m_modified = OwnerTable.modified;
				this.m_xMin = OwnerTable.xMin;
				this.m_yMin = OwnerTable.yMin;
				this.m_xMax = OwnerTable.xMax;
				this.m_yMax = OwnerTable.yMax;
				this.m_macStyle = OwnerTable.macStyle;
				this.m_lowestRecPPEM = OwnerTable.lowestRecPPEM;
				this.m_fontDirectionHint = OwnerTable.fontDirectionHint;
				this.m_indexToLocFormat = OwnerTable.indexToLocFormat;
				this.m_glyphDataFormat = OwnerTable.glyphDataFormat;
			}

			// Token: 0x06000F1F RID: 3871 RVA: 0x000DD050 File Offset: 0x000DC050
			public override OpenTypeTable GenerateTable()
			{
				int num = 0;
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				MBOBuffer mbobuffer = new MBOBuffer(54U);
				mbobuffer.SetFixed(this.m_TableVersion, 0U);
				mbobuffer.SetFixed(this.m_fontRevision, 4U);
				mbobuffer.SetUint(this.m_checkSumAdjustment, 8U);
				mbobuffer.SetUint(this.m_magicNumber, 12U);
				mbobuffer.SetUshort(this.m_flags, 16U);
				mbobuffer.SetUshort(this.m_unitsPerEm, 18U);
				mbobuffer.SetLong(this.m_created, 20U);
				mbobuffer.SetLong(this.m_modified, 28U);
				mbobuffer.SetShort(this.m_xMin, 36U);
				mbobuffer.SetShort(this.m_yMin, 38U);
				mbobuffer.SetShort(this.m_xMax, 40U);
				mbobuffer.SetShort(this.m_yMax, 42U);
				mbobuffer.SetUshort(this.m_macStyle, 44U);
				mbobuffer.SetUshort(this.m_lowestRecPPEM, 46U);
				mbobuffer.SetShort(this.m_fontDirectionHint, 48U);
				mbobuffer.SetShort(this.m_indexToLocFormat, 50U);
				mbobuffer.SetShort(this.m_glyphDataFormat, 52U);
				return new Table_head(PdfNamedAction.b("ᙽ\ue57f\ue381\ue083", num), mbobuffer);
			}

			// Token: 0x170004E4 RID: 1252
			// (get) Token: 0x06000F20 RID: 3872 RVA: 0x000DD1A0 File Offset: 0x000DC1A0
			// (set) Token: 0x06000F21 RID: 3873 RVA: 0x000DD1E4 File Offset: 0x000DC1E4
			public uint checkSumAdjustment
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
					return this.m_checkSumAdjustment;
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
					this.m_checkSumAdjustment = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004E5 RID: 1253
			// (get) Token: 0x06000F22 RID: 3874 RVA: 0x000DD230 File Offset: 0x000DC230
			// (set) Token: 0x06000F23 RID: 3875 RVA: 0x000DD274 File Offset: 0x000DC274
			public long created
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
					return this.m_created;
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
					this.m_created = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004E6 RID: 1254
			// (get) Token: 0x06000F24 RID: 3876 RVA: 0x000DD2C0 File Offset: 0x000DC2C0
			// (set) Token: 0x06000F25 RID: 3877 RVA: 0x000DD304 File Offset: 0x000DC304
			public ushort flags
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
					return this.m_flags;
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
					this.m_flags = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004E7 RID: 1255
			// (get) Token: 0x06000F26 RID: 3878 RVA: 0x000DD350 File Offset: 0x000DC350
			// (set) Token: 0x06000F27 RID: 3879 RVA: 0x000DD394 File Offset: 0x000DC394
			public short fontDirectionHint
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
					return this.m_fontDirectionHint;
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
					this.m_fontDirectionHint = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004E8 RID: 1256
			// (get) Token: 0x06000F28 RID: 3880 RVA: 0x000DD3E0 File Offset: 0x000DC3E0
			// (set) Token: 0x06000F29 RID: 3881 RVA: 0x000DD424 File Offset: 0x000DC424
			public OTFixed fontRevision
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
					return this.m_fontRevision;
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
					this.m_fontRevision = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004E9 RID: 1257
			// (get) Token: 0x06000F2A RID: 3882 RVA: 0x000DD470 File Offset: 0x000DC470
			// (set) Token: 0x06000F2B RID: 3883 RVA: 0x000DD4B4 File Offset: 0x000DC4B4
			public short glyphDataFormat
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
					return this.m_glyphDataFormat;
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
					this.m_glyphDataFormat = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004EA RID: 1258
			// (get) Token: 0x06000F2C RID: 3884 RVA: 0x000DD500 File Offset: 0x000DC500
			// (set) Token: 0x06000F2D RID: 3885 RVA: 0x000DD544 File Offset: 0x000DC544
			public short indexToLocFormat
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
					return this.m_indexToLocFormat;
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
					this.m_indexToLocFormat = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004EB RID: 1259
			// (get) Token: 0x06000F2E RID: 3886 RVA: 0x000DD590 File Offset: 0x000DC590
			// (set) Token: 0x06000F2F RID: 3887 RVA: 0x000DD5D4 File Offset: 0x000DC5D4
			public ushort lowestRecPPEM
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
					return this.m_lowestRecPPEM;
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
					this.m_lowestRecPPEM = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004EC RID: 1260
			// (get) Token: 0x06000F30 RID: 3888 RVA: 0x000DD620 File Offset: 0x000DC620
			// (set) Token: 0x06000F31 RID: 3889 RVA: 0x000DD664 File Offset: 0x000DC664
			public ushort macStyle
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
					return this.m_macStyle;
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
					this.m_macStyle = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004ED RID: 1261
			// (get) Token: 0x06000F32 RID: 3890 RVA: 0x000DD6B0 File Offset: 0x000DC6B0
			// (set) Token: 0x06000F33 RID: 3891 RVA: 0x000DD6F4 File Offset: 0x000DC6F4
			public uint magicNumber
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
					return this.m_magicNumber;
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
					this.m_magicNumber = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004EE RID: 1262
			// (get) Token: 0x06000F34 RID: 3892 RVA: 0x000DD740 File Offset: 0x000DC740
			// (set) Token: 0x06000F35 RID: 3893 RVA: 0x000DD784 File Offset: 0x000DC784
			public long modified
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
					return this.m_modified;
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
					this.m_modified = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004EF RID: 1263
			// (get) Token: 0x06000F36 RID: 3894 RVA: 0x000DD7D0 File Offset: 0x000DC7D0
			// (set) Token: 0x06000F37 RID: 3895 RVA: 0x000DD814 File Offset: 0x000DC814
			public OTFixed TableVersion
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
					return this.m_TableVersion;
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
					this.m_TableVersion = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004F0 RID: 1264
			// (get) Token: 0x06000F38 RID: 3896 RVA: 0x000DD860 File Offset: 0x000DC860
			// (set) Token: 0x06000F39 RID: 3897 RVA: 0x000DD8A4 File Offset: 0x000DC8A4
			public ushort unitsPerEm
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
					return this.m_unitsPerEm;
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
					this.m_unitsPerEm = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004F1 RID: 1265
			// (get) Token: 0x06000F3A RID: 3898 RVA: 0x000DD8F0 File Offset: 0x000DC8F0
			// (set) Token: 0x06000F3B RID: 3899 RVA: 0x000DD934 File Offset: 0x000DC934
			public short xMax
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
					return this.m_xMax;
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
					this.m_xMax = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004F2 RID: 1266
			// (get) Token: 0x06000F3C RID: 3900 RVA: 0x000DD980 File Offset: 0x000DC980
			// (set) Token: 0x06000F3D RID: 3901 RVA: 0x000DD9C4 File Offset: 0x000DC9C4
			public short xMin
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
					return this.m_xMin;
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
					this.m_xMin = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004F3 RID: 1267
			// (get) Token: 0x06000F3E RID: 3902 RVA: 0x000DDA10 File Offset: 0x000DCA10
			// (set) Token: 0x06000F3F RID: 3903 RVA: 0x000DDA54 File Offset: 0x000DCA54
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
					return this.m_yMax;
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
					this.m_yMax = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x170004F4 RID: 1268
			// (get) Token: 0x06000F40 RID: 3904 RVA: 0x000DDAA0 File Offset: 0x000DCAA0
			// (set) Token: 0x06000F41 RID: 3905 RVA: 0x000DDAE4 File Offset: 0x000DCAE4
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
					return this.m_yMin;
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
					this.m_yMin = value;
					this.m_bDirty = true;
				}
			}

			// Token: 0x04000FB0 RID: 4016
			protected uint m_checkSumAdjustment;

			// Token: 0x04000FB1 RID: 4017
			protected long m_created;

			// Token: 0x04000FB2 RID: 4018
			protected ushort m_flags;

			// Token: 0x04000FB3 RID: 4019
			protected short m_fontDirectionHint;

			// Token: 0x04000FB4 RID: 4020
			protected OTFixed m_fontRevision;

			// Token: 0x04000FB5 RID: 4021
			protected short m_glyphDataFormat;

			// Token: 0x04000FB6 RID: 4022
			private bool \u25D8ª\u0084\u0093;

			// Token: 0x04000FB7 RID: 4023
			protected short m_indexToLocFormat;

			// Token: 0x04000FB8 RID: 4024
			protected ushort m_lowestRecPPEM;

			// Token: 0x04000FB9 RID: 4025
			protected ushort m_macStyle;

			// Token: 0x04000FBA RID: 4026
			protected uint m_magicNumber;

			// Token: 0x04000FBB RID: 4027
			protected long m_modified;

			// Token: 0x04000FBC RID: 4028
			private float \u25D8\u0092\u0080\u0092;

			// Token: 0x04000FBD RID: 4029
			protected OTFixed m_TableVersion;

			// Token: 0x04000FBE RID: 4030
			protected ushort m_unitsPerEm;

			// Token: 0x04000FBF RID: 4031
			protected short m_xMax;

			// Token: 0x04000FC0 RID: 4032
			protected short m_xMin;

			// Token: 0x04000FC1 RID: 4033
			protected short m_yMax;

			// Token: 0x04000FC2 RID: 4034
			protected short m_yMin;
		}
	}
}
