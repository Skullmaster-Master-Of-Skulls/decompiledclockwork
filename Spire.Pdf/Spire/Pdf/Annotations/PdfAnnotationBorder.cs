using System;

namespace Spire.Pdf.Annotations
{
	/// <summary>
	/// Represents the appearance of an annotation's border.
	/// </summary>
	// Token: 0x020000D9 RID: 217
	public class PdfAnnotationBorder : sprℓ
	{
		/// <summary>
		/// Gets or sets a horizontal corner radius.
		/// </summary>
		// Token: 0x17000237 RID: 567
		// (get) Token: 0x06000778 RID: 1912 RVA: 0x000A3AE8 File Offset: 0x000A2AE8
		// (set) Token: 0x06000779 RID: 1913 RVA: 0x000A3B2C File Offset: 0x000A2B2C
		public float HorizontalRadius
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
				return this.ᜀ;
			}
			set
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_006C:
					num = 2;
					break;
				default:
					if (false)
					{
					}
					num = 0;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						break;
					case 1:
						goto IL_005B;
					case 2:
						return;
					}
					if (this.ᜀ == value)
					{
						return;
					}
					num = 1;
				}
				IL_005B:
				this.ᜀ = value;
				this.ᜀ(0, value);
				goto IL_006C;
			}
		}

		/// <summary>
		/// Gets or sets a vertical corner radius.
		/// </summary>
		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600077A RID: 1914 RVA: 0x000A3BB0 File Offset: 0x000A2BB0
		// (set) Token: 0x0600077B RID: 1915 RVA: 0x000A3BF4 File Offset: 0x000A2BF4
		public float VerticalRadius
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
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ = value;
						this.ᜀ(1, value);
						num = 2;
						continue;
					case 2:
						goto IL_0052;
					}
					if (this.ᜁ != value)
					{
						num = 0;
						continue;
					}
					IL_0052:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0068;
					}
				}
				IL_0068:
				if (true)
				{
				}
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Gets or sets the width of annotation's border. 
		/// </summary>
		/// <value>A float value specifying the width of the annotation's border. </value>
		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600077C RID: 1916 RVA: 0x000A3C78 File Offset: 0x000A2C78
		// (set) Token: 0x0600077D RID: 1917 RVA: 0x000A3CBC File Offset: 0x000A2CBC
		public float Width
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
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜂ = value;
						this.ᜀ(2, value);
						num = 2;
						continue;
					case 2:
						goto IL_005A;
					}
					if (true)
					{
					}
					if (this.ᜂ != value)
					{
						num = 0;
						continue;
					}
					IL_005A:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_0070;
					}
				}
				IL_0070:
				if (false)
				{
				}
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x0600077E RID: 1918 RVA: 0x000A3D40 File Offset: 0x000A2D40
		public PdfAnnotationBorder()
		{
			this.ᜀ(this.ᜂ, this.ᜀ, this.ᜁ);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="borderWidth">A float value specifying the width of the annotation's border.</param>
		// Token: 0x0600077F RID: 1919 RVA: 0x000A3D84 File Offset: 0x000A2D84
		public PdfAnnotationBorder(float borderWidth)
		{
			this.ᜀ(borderWidth, this.ᜀ, this.ᜁ);
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="borderWidth">A float value specifying the width of the annotation's border.</param>
		/// <param name="horizontalRadius">A float value specifying the horizontal corner radius value.</param>
		/// <param name="verticalRadius">A float value specifying the vertical corner radius value.</param>
		// Token: 0x06000780 RID: 1920 RVA: 0x000A3DC0 File Offset: 0x000A2DC0
		public PdfAnnotationBorder(float borderWidth, float horizontalRadius, float verticalRadius)
		{
			this.ᜀ(borderWidth, horizontalRadius, verticalRadius);
		}

		// Token: 0x06000781 RID: 1921 RVA: 0x000A3DF4 File Offset: 0x000A2DF4
		private void ᜀ(float A_0, float A_1, float A_2)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜃ.ᜀ(new spr\u23E2[]
			{
				new spr\u22BC(A_1),
				new spr\u22BC(A_2),
				new spr\u22BC(A_0)
			});
		}

		// Token: 0x06000782 RID: 1922 RVA: 0x000A3E60 File Offset: 0x000A2E60
		private void ᜀ(int A_0, float A_1)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u22BC spr_u22BC = this.ᜃ.ᜂ(A_0) as spr\u22BC;
			spr_u22BC.ᜁ(A_1);
		}

		/// <summary>
		/// Gets Pdf primitive representing this object.
		/// </summary>
		// Token: 0x1700023A RID: 570
		// (get) Token: 0x06000783 RID: 1923 RVA: 0x000A3EB4 File Offset: 0x000A2EB4
		spr\u23E2 sprℓ.Element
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

		// Token: 0x0400070E RID: 1806
		private float ᜀ;

		// Token: 0x0400070F RID: 1807
		private float[] \u2593\u00A8\u00A4\u00AC;

		// Token: 0x04000710 RID: 1808
		private float ᜁ;

		// Token: 0x04000711 RID: 1809
		private float ᜂ = 1f;

		// Token: 0x04000712 RID: 1810
		private spr\u2077 ᜃ = new spr\u2077();
	}
}
