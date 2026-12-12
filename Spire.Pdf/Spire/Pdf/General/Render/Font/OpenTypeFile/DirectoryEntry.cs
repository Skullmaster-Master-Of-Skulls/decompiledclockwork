using System;

namespace Spire.Pdf.General.Render.Font.OpenTypeFile
{
	// Token: 0x02000359 RID: 857
	public class DirectoryEntry
	{
		// Token: 0x0600143F RID: 5183 RVA: 0x00102E90 File Offset: 0x00101E90
		public DirectoryEntry()
		{
			this.m_buf = new MBOBuffer(16U);
		}

		// Token: 0x06001440 RID: 5184 RVA: 0x00102EB0 File Offset: 0x00101EB0
		public DirectoryEntry(DirectoryEntry obj)
		{
			this.tag = new OTTag(obj.tag.GetBytes());
			this.checkSum = obj.checkSum;
			this.offset = obj.offset;
			this.length = obj.length;
		}

		// Token: 0x06001441 RID: 5185 RVA: 0x00102F00 File Offset: 0x00101F00
		public DirectoryEntry(MBOBuffer buf)
		{
			this.m_buf = buf;
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001442 RID: 5186 RVA: 0x00102F1C File Offset: 0x00101F1C
		// (set) Token: 0x06001443 RID: 5187 RVA: 0x00102F64 File Offset: 0x00101F64
		public uint checkSum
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
				return this.m_buf.GetUint(4U);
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
				this.m_buf.SetUint(value, 4U);
			}
		}

		// Token: 0x170006B2 RID: 1714
		// (get) Token: 0x06001444 RID: 5188 RVA: 0x00102FAC File Offset: 0x00101FAC
		// (set) Token: 0x06001445 RID: 5189 RVA: 0x00102FF4 File Offset: 0x00101FF4
		public uint length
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
				return this.m_buf.GetUint(12U);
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
				this.m_buf.SetUint(value, 12U);
			}
		}

		// Token: 0x170006B3 RID: 1715
		// (get) Token: 0x06001446 RID: 5190 RVA: 0x00103040 File Offset: 0x00102040
		// (set) Token: 0x06001447 RID: 5191 RVA: 0x00103088 File Offset: 0x00102088
		public uint offset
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
				return this.m_buf.GetUint(8U);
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
				this.m_buf.SetUint(value, 8U);
			}
		}

		// Token: 0x170006B4 RID: 1716
		// (get) Token: 0x06001448 RID: 5192 RVA: 0x001030D0 File Offset: 0x001020D0
		// (set) Token: 0x06001449 RID: 5193 RVA: 0x0010311C File Offset: 0x0010211C
		public OTTag tag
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
				return new OTTag(this.m_buf.GetBuffer());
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
				this.m_buf.SetTag(value, 0U);
			}
		}

		// Token: 0x040013FB RID: 5115
		public MBOBuffer m_buf;

		// Token: 0x0200035A RID: 858
		public enum FieldOffsets
		{
			// Token: 0x040013FD RID: 5117
			checkSum = 4,
			// Token: 0x040013FE RID: 5118
			length = 12,
			// Token: 0x040013FF RID: 5119
			offset = 8,
			// Token: 0x04001400 RID: 5120
			tag = 0
		}
	}
}
