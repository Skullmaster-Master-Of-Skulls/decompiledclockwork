using System;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// A class representing page margins.
	/// </summary>
	// Token: 0x02000F0D RID: 3853
	public class PdfMargins : ICloneable
	{
		/// <summary>
		/// Gets or sets the left margin size.
		/// </summary>
		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x0600722C RID: 29228 RVA: 0x005C78C0 File Offset: 0x005C68C0
		// (set) Token: 0x0600722D RID: 29229 RVA: 0x005C7904 File Offset: 0x005C6904
		public float Left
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
				return this.ᜁ;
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
				this.ᜁ = value;
			}
		}

		/// <summary>
		/// Gets or sets the top margin size.
		/// </summary>
		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x0600722E RID: 29230 RVA: 0x005C7948 File Offset: 0x005C6948
		// (set) Token: 0x0600722F RID: 29231 RVA: 0x005C798C File Offset: 0x005C698C
		public float Top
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
				return this.ᜂ;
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
				this.ᜂ = value;
			}
		}

		/// <summary>
		/// Gets or sets the right margin size.
		/// </summary>
		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06007230 RID: 29232 RVA: 0x005C79D0 File Offset: 0x005C69D0
		// (set) Token: 0x06007231 RID: 29233 RVA: 0x005C7A14 File Offset: 0x005C6A14
		public float Right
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
				this.ᜃ = value;
			}
		}

		/// <summary>
		/// Gets or sets the bottom margin size.
		/// </summary>
		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06007232 RID: 29234 RVA: 0x005C7A58 File Offset: 0x005C6A58
		// (set) Token: 0x06007233 RID: 29235 RVA: 0x005C7A9C File Offset: 0x005C6A9C
		public float Bottom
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
				this.ᜄ = value;
			}
		}

		/// <summary>
		/// Sets margin of each side.
		/// </summary>
		/// <value>Margin of each side.</value>
		// Token: 0x17000B5C RID: 2908
		// (set) Token: 0x06007234 RID: 29236 RVA: 0x005C7AE0 File Offset: 0x005C6AE0
		public float All
		{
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
				this.ᜀ(value);
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		// Token: 0x06007235 RID: 29237 RVA: 0x005C7B24 File Offset: 0x005C6B24
		public PdfMargins()
		{
			this.ᜀ(0f);
		}

		/// <summary>
		/// Create and initialize margin.
		/// </summary>
		/// <param name="margin">The margin size.</param>
		// Token: 0x06007236 RID: 29238 RVA: 0x005C7B44 File Offset: 0x005C6B44
		public PdfMargins(float margin)
		{
			this.ᜀ(margin);
		}

		/// <summary>
		/// Create and initialize margin.
		/// </summary>
		/// <param name="leftRight">The left right.</param>
		/// <param name="topBottom">The top bottom.</param>
		// Token: 0x06007237 RID: 29239 RVA: 0x005C7B60 File Offset: 0x005C6B60
		public PdfMargins(float leftRight, float topBottom)
		{
			this.ᜀ(leftRight, topBottom);
		}

		/// <summary>
		/// Create and initialize margin.
		/// </summary>
		/// <param name="left">The left.</param>
		/// <param name="top">The top.</param>
		/// <param name="right">The right.</param>
		/// <param name="bottom">The bottom.</param>
		// Token: 0x06007238 RID: 29240 RVA: 0x005C7B7C File Offset: 0x005C6B7C
		public PdfMargins(float left, float top, float right, float bottom)
		{
			this.ᜀ(left, top, right, bottom);
		}

		// Token: 0x06007239 RID: 29241 RVA: 0x005C7B9C File Offset: 0x005C6B9C
		internal void ᜀ(float A_0)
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
			this.ᜄ = A_0;
			this.ᜃ = A_0;
			this.ᜂ = A_0;
			this.ᜁ = A_0;
		}

		// Token: 0x0600723A RID: 29242 RVA: 0x005C7BFC File Offset: 0x005C6BFC
		internal void ᜀ(float A_0, float A_1)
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
			this.ᜃ = A_0;
			this.ᜁ = A_0;
			this.ᜄ = A_1;
			this.ᜂ = A_1;
		}

		// Token: 0x0600723B RID: 29243 RVA: 0x005C7C58 File Offset: 0x005C6C58
		internal void ᜀ(float A_0, float A_1, float A_2, float A_3)
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			this.ᜁ = A_0;
			this.ᜂ = A_1;
			this.ᜃ = A_2;
			this.ᜄ = A_3;
		}

		/// <summary>
		/// Clones the object.
		/// </summary>
		/// <returns>The cloned object.</returns>
		// Token: 0x0600723C RID: 29244 RVA: 0x005C7CB0 File Offset: 0x005C6CB0
		public object Clone()
		{
			switch (1 == 1)
			{
			}
			if (true)
			{
			}
			if (false)
			{
			}
			return (PdfMargins)base.MemberwiseClone();
		}

		// Token: 0x04005E46 RID: 24134
		private long \u25D8\u008B\u009F\u0081;

		// Token: 0x04005E47 RID: 24135
		private bool[] \u2593\u0088\u00A5\u0080;

		// Token: 0x04005E48 RID: 24136
		private const float ᜀ = 0f;

		// Token: 0x04005E49 RID: 24137
		private string[] \u25D8\u00A5\u0087\u008E;

		// Token: 0x04005E4A RID: 24138
		private string[] \u2593\u0082\u0087\u00A3;

		// Token: 0x04005E4B RID: 24139
		private float ᜁ;

		// Token: 0x04005E4C RID: 24140
		private float ᜂ;

		// Token: 0x04005E4D RID: 24141
		private long \u25D8\u0093\u0099\u00B0;

		// Token: 0x04005E4E RID: 24142
		private float ᜃ;

		// Token: 0x04005E4F RID: 24143
		private float ᜄ;
	}
}
