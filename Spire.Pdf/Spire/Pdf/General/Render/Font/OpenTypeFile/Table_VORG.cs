using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000214 RID: 532
	public class Table_VORG : OpenTypeTable
	{
		// Token: 0x06000E5C RID: 3676 RVA: 0x000D5F68 File Offset: 0x000D4F68
		public Table_VORG(OTTag tag, MBOBuffer buf)
			: base(tag, buf)
		{
		}

		// Token: 0x06000E5D RID: 3677 RVA: 0x000D5F80 File Offset: 0x000D4F80
		public override OpenTypeTable.DataCache GetCache()
		{
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_004B;
				case 1:
					IL_0008:
					break;
				case 2:
					this.m_cache = new Table_VORG.VORG_cache();
					num = 0;
					continue;
				}
				if (true)
				{
				}
				if (this.m_cache == null)
				{
					num = 2;
					continue;
				}
				IL_004B:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				default:
					goto IL_0061;
				}
			}
			IL_0061:
			if (false)
			{
			}
			return this.m_cache;
		}

		// Token: 0x06000E5E RID: 3678 RVA: 0x000D6004 File Offset: 0x000D5004
		public Table_VORG.vertOriginYMetrics GetVertOriginYMetrics(uint i)
		{
			Table_VORG.vertOriginYMetrics vertOriginYMetrics;
			for (;;)
			{
				vertOriginYMetrics = null;
				if (true)
				{
				}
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
							goto IL_002F;
						default:
							if (false)
							{
							}
							vertOriginYMetrics = new Table_VORG.vertOriginYMetrics
							{
								glyphIndex = this.m_bufTable.GetUshort(8U + i * 4U),
								vertOriginY = this.m_bufTable.GetShort(8U + i * 4U + 2U)
							};
							num = 1;
							continue;
						}
						break;
					case 1:
						return vertOriginYMetrics;
					case 2:
						if (i < (uint)this.numVertOriginYMetrics)
						{
							goto IL_002F;
						}
						return vertOriginYMetrics;
					}
					break;
					IL_002F:
					num = 0;
				}
			}
			return vertOriginYMetrics;
		}

		// Token: 0x17000484 RID: 1156
		// (get) Token: 0x06000E5F RID: 3679 RVA: 0x000D60B4 File Offset: 0x000D50B4
		public short defaultVertOriginY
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

		// Token: 0x17000485 RID: 1157
		// (get) Token: 0x06000E60 RID: 3680 RVA: 0x000D60FC File Offset: 0x000D50FC
		public ushort majorVersion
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
				return this.m_bufTable.GetUshort(0U);
			}
		}

		// Token: 0x17000486 RID: 1158
		// (get) Token: 0x06000E61 RID: 3681 RVA: 0x000D6144 File Offset: 0x000D5144
		public ushort minorVersion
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

		// Token: 0x17000487 RID: 1159
		// (get) Token: 0x06000E62 RID: 3682 RVA: 0x000D618C File Offset: 0x000D518C
		public ushort numVertOriginYMetrics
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

		// Token: 0x02000215 RID: 533
		public enum FieldOffsets
		{
			// Token: 0x04000EDE RID: 3806
			defaultVertOriginY = 4,
			// Token: 0x04000EDF RID: 3807
			majorVersion = 0,
			// Token: 0x04000EE0 RID: 3808
			minorVersion = 2,
			// Token: 0x04000EE1 RID: 3809
			numVertOriginYMetrics = 6,
			// Token: 0x04000EE2 RID: 3810
			StartOfArray = 8
		}

		// Token: 0x02000216 RID: 534
		public class vertOriginYMetrics
		{
			// Token: 0x04000EE3 RID: 3811
			private int \u2460\u009B\u008C\u00B0;

			// Token: 0x04000EE4 RID: 3812
			public ushort glyphIndex;

			// Token: 0x04000EE5 RID: 3813
			private bool[] \u25D9\u0091\u00A0\u00AF;

			// Token: 0x04000EE6 RID: 3814
			private long[] \u2593\u00AF\u009A\u0083;

			// Token: 0x04000EE7 RID: 3815
			private byte \u2593\u009E\u0096\u008A;

			// Token: 0x04000EE8 RID: 3816
			private string \u2460\u00AB\u009F\u0086;

			// Token: 0x04000EE9 RID: 3817
			private string \u2609\u008A\u00A9\u00AE;

			// Token: 0x04000EEA RID: 3818
			public short vertOriginY;
		}

		// Token: 0x02000217 RID: 535
		public class VORG_cache : OpenTypeTable.DataCache
		{
			// Token: 0x06000E64 RID: 3684 RVA: 0x000D61E8 File Offset: 0x000D51E8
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
	}
}
