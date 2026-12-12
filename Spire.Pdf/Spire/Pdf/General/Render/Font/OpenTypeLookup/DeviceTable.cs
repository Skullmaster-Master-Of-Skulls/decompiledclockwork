using System;
using Spire.Pdf.General.Render.Font.OpenTypeFile;

namespace Spire.Pdf.General.Render.Font.OpenTypeLookup
{
	// Token: 0x02000EA9 RID: 3753
	public class DeviceTable
	{
		// Token: 0x06006DEC RID: 28140 RVA: 0x00593438 File Offset: 0x00592438
		public DeviceTable(uint offset, MBOBuffer bufTable)
		{
			this.m_offsetDeviceTable = offset;
			this.m_bufTable = bufTable;
		}

		// Token: 0x06006DED RID: 28141 RVA: 0x0059345C File Offset: 0x0059245C
		public ushort GetDeltaValueUint(uint i)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			uint num = this.m_offsetDeviceTable + 6U + i * 2U;
			return this.m_bufTable.GetUshort(num);
		}

		// Token: 0x17000A07 RID: 2567
		// (get) Token: 0x06006DEE RID: 28142 RVA: 0x005934B0 File Offset: 0x005924B0
		public ushort DeltaFormat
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
				return this.m_bufTable.GetUshort(this.m_offsetDeviceTable + 4U);
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06006DEF RID: 28143 RVA: 0x00593500 File Offset: 0x00592500
		public ushort EndSize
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
				return this.m_bufTable.GetUshort(this.m_offsetDeviceTable + 2U);
			}
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x06006DF0 RID: 28144 RVA: 0x00593550 File Offset: 0x00592550
		public ushort StartSize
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
				return this.m_bufTable.GetUshort(this.m_offsetDeviceTable);
			}
		}

		// Token: 0x04005B9D RID: 23453
		public MBOBuffer m_bufTable;

		// Token: 0x04005B9E RID: 23454
		public uint m_offsetDeviceTable;

		// Token: 0x02000EAA RID: 3754
		public enum FieldOffsets
		{
			// Token: 0x04005BA0 RID: 23456
			DeltaFormat = 4,
			// Token: 0x04005BA1 RID: 23457
			DeltaValueArray = 6,
			// Token: 0x04005BA2 RID: 23458
			EndSize = 2,
			// Token: 0x04005BA3 RID: 23459
			StartSize = 0
		}
	}
}
