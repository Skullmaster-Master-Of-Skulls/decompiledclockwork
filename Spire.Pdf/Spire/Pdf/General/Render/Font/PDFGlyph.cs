using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;

namespace Spire.Pdf.General.Render.Font
{
	// Token: 0x02000E3F RID: 3647
	public class PDFGlyph
	{
		// Token: 0x06006C73 RID: 27763 RVA: 0x0058538C File Offset: 0x0058438C
		public PDFGlyph(char src_0, string name_1, GraphicsPath shape_2, PointF advance_3)
		{
			this.ᜃ = shape_2;
			this.ᜂ = advance_3;
			this.ᜀ = src_0;
			this.ᜁ = name_1;
		}

		// Token: 0x06006C74 RID: 27764 RVA: 0x005853BC File Offset: 0x005843BC
		public PDFGlyph(char src_0, string name_1, PointF advance_3)
		{
			this.ᜂ = advance_3;
			this.ᜀ = src_0;
			this.ᜁ = name_1;
		}

		// Token: 0x17000990 RID: 2448
		// (get) Token: 0x06006C75 RID: 27765 RVA: 0x005853E4 File Offset: 0x005843E4
		public GraphicsPath Shape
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
		}

		// Token: 0x17000991 RID: 2449
		// (get) Token: 0x06006C76 RID: 27766 RVA: 0x00585428 File Offset: 0x00584428
		public PointF Advance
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
		}

		// Token: 0x17000992 RID: 2450
		// (get) Token: 0x06006C77 RID: 27767 RVA: 0x0058546C File Offset: 0x0058446C
		public char Char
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
				return this.ᜀ;
			}
		}

		// Token: 0x17000993 RID: 2451
		// (get) Token: 0x06006C78 RID: 27768 RVA: 0x005854B0 File Offset: 0x005844B0
		public string Name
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
		}

		// Token: 0x17000994 RID: 2452
		// (get) Token: 0x06006C79 RID: 27769 RVA: 0x005854F4 File Offset: 0x005844F4
		public PdfPageBase Page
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
				return this.ᜄ;
			}
		}

		// Token: 0x06006C7A RID: 27770 RVA: 0x00585538 File Offset: 0x00584538
		public override string ToString()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(this.ᜁ);
			return stringBuilder.ToString();
		}

		// Token: 0x0400570A RID: 22282
		private char ᜀ;

		// Token: 0x0400570B RID: 22283
		private string ᜁ;

		// Token: 0x0400570C RID: 22284
		private string \u25D9\u009C\u00AF\u00A5;

		// Token: 0x0400570D RID: 22285
		private PointF ᜂ;

		// Token: 0x0400570E RID: 22286
		private float[] \u25D9\u00AD\u00AD\u0096;

		// Token: 0x0400570F RID: 22287
		private long[] \u25D8\u009B\u00AB\u0082;

		// Token: 0x04005710 RID: 22288
		private float[] \u25D8\u00A4\u008C\u00A3;

		// Token: 0x04005711 RID: 22289
		private GraphicsPath ᜃ;

		// Token: 0x04005712 RID: 22290
		private PdfPageBase ᜄ;
	}
}
