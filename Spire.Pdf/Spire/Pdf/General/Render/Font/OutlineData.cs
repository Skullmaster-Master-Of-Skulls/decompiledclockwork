using System;
using System.Drawing.Drawing2D;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E33 RID: 3635
	public struct OutlineData
	{
		// Token: 0x06006BE3 RID: 27619 RVA: 0x00575E40 File Offset: 0x00574E40
		public static OutlineData GetOutlineFromGraphicsPath(GraphicsPath graphicsPath)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return new OutlineData
			{
				GraphicPath = graphicsPath
			};
		}

		// Token: 0x06006BE4 RID: 27620 RVA: 0x00575E8C File Offset: 0x00574E8C
		public static OutlineData GetOutlineFromByteData(byte[] data)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return new OutlineData
			{
				ByteData = data
			};
		}

		// Token: 0x17000975 RID: 2421
		// (get) Token: 0x06006BE5 RID: 27621 RVA: 0x00575ED8 File Offset: 0x00574ED8
		// (set) Token: 0x06006BE6 RID: 27622 RVA: 0x00575F1C File Offset: 0x00574F1C
		public byte[] ByteData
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
				return this.m_byteData;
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
				this.m_byteData = value;
			}
		}

		// Token: 0x17000976 RID: 2422
		// (get) Token: 0x06006BE7 RID: 27623 RVA: 0x00575F60 File Offset: 0x00574F60
		// (set) Token: 0x06006BE8 RID: 27624 RVA: 0x00575FA4 File Offset: 0x00574FA4
		public GraphicsPath GraphicPath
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
				return this.m_graphiPath;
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
				this.m_graphiPath = value;
			}
		}

		// Token: 0x0400567F RID: 22143
		public byte[] m_byteData;

		// Token: 0x04005680 RID: 22144
		private byte[] \u25D9\u00AF\u0092\u007F;

		// Token: 0x04005681 RID: 22145
		public GraphicsPath m_graphiPath;
	}
}
