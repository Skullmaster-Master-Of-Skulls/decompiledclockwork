using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Text;
using System.Threading;
using Spire.Pdf.Actions;

namespace Spire.Pdf.Graphics
{
	/// <summary>
	/// Implements structures and routines working with color.
	/// </summary>
	// Token: 0x02000EEE RID: 3822
	public struct PdfRGBColor
	{
		/// <summary>
		/// Gets a null color.
		/// </summary>
		/// <value>The empty.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B1E RID: 2846
		// (get) Token: 0x060070B4 RID: 28852 RVA: 0x005B506C File Offset: 0x005B406C
		public static PdfRGBColor Empty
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
				return PdfRGBColor.ᜄ;
			}
		}

		/// <summary>
		/// Gets whether the PDFColor is Empty or not.
		/// </summary>
		/// <value><c>true</c> if this instance is empty; otherwise, <c>false</c>.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B1F RID: 2847
		// (get) Token: 0x060070B5 RID: 28853 RVA: 0x005B50AC File Offset: 0x005B40AC
		public bool IsEmpty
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
				return !this.ᜎ;
			}
		}

		/// <summary>
		/// Gets or sets Blue channel value.
		/// </summary>
		/// <value>The B.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B20 RID: 2848
		// (get) Token: 0x060070B6 RID: 28854 RVA: 0x005B50F0 File Offset: 0x005B40F0
		// (set) Token: 0x060070B7 RID: 28855 RVA: 0x005B5134 File Offset: 0x005B4134
		public byte B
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
				return this.ᜉ;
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
				this.ᜉ = value;
				this.ᜀ(this.ᜅ, this.ᜇ, this.ᜉ);
				this.ᜎ = true;
			}
		}

		/// <summary>
		/// Gets the blue.
		/// </summary>
		// Token: 0x17000B21 RID: 2849
		// (get) Token: 0x060070B8 RID: 28856 RVA: 0x005B5198 File Offset: 0x005B4198
		public float Blue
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
				return (float)this.B / 255f;
			}
		}

		/// <summary>
		/// Gets or sets Cyan channel value.
		/// </summary>
		/// <value>The C.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B22 RID: 2850
		// (get) Token: 0x060070B9 RID: 28857 RVA: 0x005B51E0 File Offset: 0x005B41E0
		// (set) Token: 0x060070BA RID: 28858 RVA: 0x005B5224 File Offset: 0x005B4224
		public float C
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
				return this.ᜆ;
			}
			set
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜆ = 0f;
						num = 2;
						continue;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						default:
							goto IL_00BF;
						}
						break;
					case 2:
						goto IL_0095;
					case 3:
						if (value > 1f)
						{
							num = 6;
							continue;
						}
						this.ᜆ = value;
						num = 1;
						continue;
					case 4:
						goto IL_0059;
					case 6:
						if (true)
						{
						}
						this.ᜆ = 1f;
						goto IL_0051;
					}
					if (value < 0f)
					{
						num = 0;
						continue;
					}
					num = 3;
					continue;
					IL_0051:
					num = 4;
				}
				IL_0059:
				IL_0095:
				goto IL_00C7;
				IL_00BF:
				if (false)
				{
				}
				IL_00C7:
				this.ᜀ(this.ᜆ, this.ᜈ, this.ᜊ, this.ᜋ);
				this.ᜎ = true;
			}
		}

		/// <summary>
		/// Gets or sets Green channel value.
		/// </summary>
		/// <value>The G.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B23 RID: 2851
		// (get) Token: 0x060070BB RID: 28859 RVA: 0x005B5320 File Offset: 0x005B4320
		// (set) Token: 0x060070BC RID: 28860 RVA: 0x005B5364 File Offset: 0x005B4364
		public byte G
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
				return this.ᜇ;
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
				this.ᜇ = value;
				this.ᜀ(this.ᜅ, this.ᜇ, this.ᜉ);
				this.ᜎ = true;
			}
		}

		/// <summary>
		/// Gets the green.
		/// </summary>
		/// <value>The green.</value>
		// Token: 0x17000B24 RID: 2852
		// (get) Token: 0x060070BD RID: 28861 RVA: 0x005B53C8 File Offset: 0x005B43C8
		public float Green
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
				return (float)this.G / 255f;
			}
		}

		/// <summary>
		/// Gets or sets Gray channel value.
		/// </summary>
		/// <value>The gray.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B25 RID: 2853
		// (get) Token: 0x060070BE RID: 28862 RVA: 0x005B5410 File Offset: 0x005B4410
		// (set) Token: 0x060070BF RID: 28863 RVA: 0x005B5468 File Offset: 0x005B4468
		public float Gray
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
				return (float)(this.ᜅ + this.ᜇ + this.ᜉ) / 765f;
			}
			set
			{
				int num = 1;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜌ = 0f;
						num = 6;
						continue;
					case 2:
						this.ᜌ = 1f;
						goto IL_0049;
					case 3:
						if (value > 1f)
						{
							num = 2;
							continue;
						}
						this.ᜌ = value;
						num = 5;
						continue;
					case 4:
						goto IL_0059;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0049;
						default:
							goto IL_00BF;
						}
						break;
					case 6:
						goto IL_0095;
					}
					if (value < 0f)
					{
						num = 0;
						continue;
					}
					num = 3;
					continue;
					IL_0049:
					if (true)
					{
					}
					num = 4;
				}
				IL_0059:
				IL_0095:
				goto IL_00C7;
				IL_00BF:
				if (false)
				{
				}
				IL_00C7:
				this.R = (byte)(this.ᜌ * 255f);
				this.G = (byte)(this.ᜌ * 255f);
				this.B = (byte)(this.ᜌ * 255f);
				this.ᜀ(this.ᜅ, this.ᜇ, this.ᜉ);
				this.ᜎ = true;
			}
		}

		/// <summary>
		/// Gets or sets Black channel value.
		/// </summary>
		/// <value>The K.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B26 RID: 2854
		// (get) Token: 0x060070C0 RID: 28864 RVA: 0x005B5594 File Offset: 0x005B4594
		// (set) Token: 0x060070C1 RID: 28865 RVA: 0x005B55D8 File Offset: 0x005B45D8
		public float K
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
				return this.ᜋ;
			}
			set
			{
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0059;
					case 1:
						goto IL_0095;
					case 2:
						this.ᜋ = 0f;
						num = 1;
						continue;
					case 3:
						if (value > 1f)
						{
							num = 6;
							continue;
						}
						this.ᜋ = value;
						num = 5;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						default:
							goto IL_00BF;
						}
						break;
					case 6:
						if (true)
						{
						}
						this.ᜋ = 1f;
						goto IL_0051;
					}
					if (value < 0f)
					{
						num = 2;
						continue;
					}
					num = 3;
					continue;
					IL_0051:
					num = 0;
				}
				IL_0059:
				IL_0095:
				goto IL_00C7;
				IL_00BF:
				if (false)
				{
				}
				IL_00C7:
				this.ᜀ(this.ᜆ, this.ᜈ, this.ᜊ, this.ᜋ);
				this.ᜎ = true;
			}
		}

		/// <summary>
		/// Gets or sets Magenta channel value.
		/// </summary>
		/// <value>The M.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B27 RID: 2855
		// (get) Token: 0x060070C2 RID: 28866 RVA: 0x005B56D4 File Offset: 0x005B46D4
		// (set) Token: 0x060070C3 RID: 28867 RVA: 0x005B5718 File Offset: 0x005B4718
		public float M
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
				return this.ᜈ;
			}
			set
			{
				int num = 5;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0059;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0051;
						default:
							goto IL_00BC;
						}
						break;
					case 2:
						this.ᜈ = 0f;
						num = 6;
						continue;
					case 3:
						if (value > 1f)
						{
							num = 4;
							continue;
						}
						this.ᜈ = value;
						num = 1;
						continue;
					case 4:
						this.ᜈ = 1f;
						goto IL_0051;
					case 5:
						if (true)
						{
						}
						break;
					case 6:
						goto IL_0092;
					}
					if (value < 0f)
					{
						num = 2;
						continue;
					}
					num = 3;
					continue;
					IL_0051:
					num = 0;
				}
				IL_0059:
				IL_0092:
				goto IL_00C4;
				IL_00BC:
				if (false)
				{
				}
				IL_00C4:
				this.ᜀ(this.ᜆ, this.ᜈ, this.ᜊ, this.ᜋ);
				this.ᜎ = true;
			}
		}

		/// <summary>
		/// Gets or sets Red channel value.
		/// </summary>
		/// <value>The R.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B28 RID: 2856
		// (get) Token: 0x060070C4 RID: 28868 RVA: 0x005B5810 File Offset: 0x005B4810
		// (set) Token: 0x060070C5 RID: 28869 RVA: 0x005B5854 File Offset: 0x005B4854
		public byte R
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
				return this.ᜅ;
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
				this.ᜅ = value;
				this.ᜀ(this.ᜅ, this.ᜇ, this.ᜉ);
				this.ᜎ = true;
			}
		}

		/// <summary>
		/// Gets the red.
		/// </summary>
		// Token: 0x17000B29 RID: 2857
		// (get) Token: 0x060070C6 RID: 28870 RVA: 0x005B58B8 File Offset: 0x005B48B8
		public float Red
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
				return (float)this.R / 255f;
			}
		}

		/// <summary>
		/// Gets or sets Yellow channel value.
		/// </summary>
		/// <value>The Y.</value>
		/// <property name="flag" value="Finished" />
		// Token: 0x17000B2A RID: 2858
		// (get) Token: 0x060070C7 RID: 28871 RVA: 0x005B5900 File Offset: 0x005B4900
		// (set) Token: 0x060070C8 RID: 28872 RVA: 0x005B5944 File Offset: 0x005B4944
		public float Y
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
				return this.ᜊ;
			}
			set
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						this.ᜊ = 1f;
						num = 2;
						continue;
					case 2:
						goto IL_009B;
					case 3:
						goto IL_009B;
					case 4:
						if (value > 1f)
						{
							num = 1;
							continue;
						}
						this.ᜊ = value;
						goto IL_008E;
					case 5:
						goto IL_0038;
					}
					if (value < 0f)
					{
						num = 5;
						continue;
					}
					num = 4;
					continue;
					IL_008E:
					num = 3;
					continue;
					IL_009B:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_008E;
					default:
						goto IL_00B1;
					}
				}
				IL_0038:
				if (true)
				{
				}
				this.ᜊ = 0f;
				return;
				IL_00B1:
				if (false)
				{
				}
				this.ᜀ(this.ᜆ, this.ᜈ, this.ᜊ, this.ᜋ);
				this.ᜎ = true;
			}
		}

		// Token: 0x17000B2B RID: 2859
		// (get) Token: 0x060070C9 RID: 28873 RVA: 0x005B5A30 File Offset: 0x005B4A30
		// (set) Token: 0x060070CA RID: 28874 RVA: 0x005B5A74 File Offset: 0x005B4A74
		internal byte A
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
				return this.ᜍ;
			}
			set
			{
				int num = 0;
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
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0072;
						default:
							goto IL_0099;
						}
						break;
					case 2:
						goto IL_0072;
					case 3:
						if (this.ᜍ != value)
						{
							num = 2;
							continue;
						}
						goto IL_00A1;
					case 4:
						goto IL_004D;
					case 5:
						this.ᜍ = 0;
						num = 1;
						continue;
					}
					if (value < 0)
					{
						num = 5;
						continue;
					}
					num = 3;
					continue;
					IL_0072:
					this.ᜍ = value;
					num = 4;
				}
				IL_004D:
				goto IL_00A1;
				IL_0099:
				if (false)
				{
				}
				IL_00A1:
				this.ᜎ = true;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="color">Source color object.</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070CB RID: 28875 RVA: 0x005B5B2C File Offset: 0x005B4B2C
		public PdfRGBColor(PdfRGBColor color)
		{
			this.ᜅ = color.R;
			this.ᜆ = color.C;
			this.ᜇ = color.G;
			this.ᜈ = color.M;
			this.ᜉ = color.B;
			this.ᜊ = color.Y;
			this.ᜋ = color.K;
			this.ᜌ = color.Gray;
			this.ᜍ = color.ᜍ;
			this.ᜎ = this.ᜍ != 0;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="color">Source color object.</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070CC RID: 28876 RVA: 0x005B5BC0 File Offset: 0x005B4BC0
		public PdfRGBColor(Color color)
		{
			this = new PdfRGBColor(color.A, color.R, color.G, color.B);
			if (color.Equals(Color.Empty))
			{
				this.ᜎ = false;
				return;
			}
			if (PdfRGBColor.ᜀ(color, Color.Empty))
			{
				this.ᜎ = false;
			}
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="gray">Gray value.</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070CD RID: 28877 RVA: 0x005B5C2C File Offset: 0x005B4C2C
		public PdfRGBColor(float gray)
		{
			if (gray < 0f)
			{
				gray = 0f;
			}
			if (gray > 1f)
			{
				gray = 1f;
			}
			this.ᜅ = (byte)(gray * 255f);
			this.ᜇ = (byte)(gray * 255f);
			this.ᜉ = (byte)(gray * 255f);
			this.ᜆ = gray;
			this.ᜈ = gray;
			this.ᜊ = gray;
			this.ᜋ = gray;
			this.ᜌ = gray;
			this.ᜍ = byte.MaxValue;
			this.ᜎ = true;
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="red">Red channel value.</param>
		/// <param name="green">Green channel value.</param>
		/// <param name="blue">Blue channel value.</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070CE RID: 28878 RVA: 0x005B5CC0 File Offset: 0x005B4CC0
		public PdfRGBColor(byte red, byte green, byte blue)
		{
			this = new PdfRGBColor(byte.MaxValue, red, green, blue);
		}

		// Token: 0x060070CF RID: 28879 RVA: 0x005B5CDC File Offset: 0x005B4CDC
		internal PdfRGBColor(float A_0, float A_1, float A_2)
		{
			this = new PdfRGBColor((byte)(A_0 * 255f), (byte)(A_1 * 255f), (byte)(A_2 * 255f));
		}

		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="cyan">Cyan channel value.</param>
		/// <param name="magenta">Magenta channel value.</param>
		/// <param name="yellow">Yellow channel value.</param>
		/// <param name="black">Black channel value.</param>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070D0 RID: 28880 RVA: 0x005B5D08 File Offset: 0x005B4D08
		public PdfRGBColor(float cyan, float magenta, float yellow, float black)
		{
			this.ᜅ = 0;
			this.ᜆ = cyan;
			this.ᜇ = 0;
			this.ᜈ = magenta;
			this.ᜉ = 0;
			this.ᜊ = yellow;
			this.ᜋ = black;
			this.ᜌ = 0f;
			this.ᜍ = byte.MaxValue;
			this.ᜎ = true;
			this.ᜀ(cyan, magenta, yellow, black);
		}

		// Token: 0x060070D1 RID: 28881 RVA: 0x005B5D70 File Offset: 0x005B4D70
		internal PdfRGBColor(byte A_0, byte A_1, byte A_2, byte A_3)
		{
			this.ᜋ = 0f;
			this.ᜆ = 0f;
			this.ᜈ = 0f;
			this.ᜊ = 0f;
			this.ᜌ = 0f;
			this.ᜅ = A_1;
			this.ᜇ = A_2;
			this.ᜉ = A_3;
			this.ᜍ = A_0;
			this.ᜎ = this.ᜍ != 0;
			this.ᜀ(A_1, A_2, A_3);
		}

		/// <summary>
		/// Creates the Alpha ,Red ,Green, and Blue value of this PDFColor structure.
		/// </summary>
		/// <returns>ARGB value.</returns>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070D2 RID: 28882 RVA: 0x005B5DF0 File Offset: 0x005B4DF0
		public int ToArgb()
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
			return PdfRGBColor.ᜀ((int)this.R, (int)this.G, (int)this.B).ToArgb();
		}

		// Token: 0x060070D3 RID: 28883 RVA: 0x005B5E4C File Offset: 0x005B4E4C
		private static Color ᜀ(int A_0, int A_1, int A_2)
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
			return Color.FromArgb(A_0, A_1, A_2);
		}

		/// <summary>
		/// Implicit operator.
		/// </summary>
		/// <param name="color">System.Drawing.Color.</param>
		/// <returns>PDFColor.</returns>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070D4 RID: 28884 RVA: 0x005B5E90 File Offset: 0x005B4E90
		public static implicit operator PdfRGBColor(Color color)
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
			PdfRGBColor pdfRGBColor = new PdfRGBColor(color);
			return pdfRGBColor;
		}

		/// <summary>
		/// Implicit operator.
		/// </summary>
		/// <param name="color">System.Drawing.Color.</param>
		/// <returns>PDFColor.</returns>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070D5 RID: 28885 RVA: 0x005B5ED4 File Offset: 0x005B4ED4
		public static implicit operator Color(PdfRGBColor color)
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
			return Color.FromArgb((int)color.A, (int)color.R, (int)color.G, (int)color.B);
		}

		/// <summary>
		/// Operator ==.
		/// </summary>
		/// <param name="colour1">The color 1.</param>
		/// <param name="colour2">The color 2.</param>
		/// <returns>
		/// True if color 1 is equal to color 2; otherwise False.
		/// </returns>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070D6 RID: 28886 RVA: 0x005B5F34 File Offset: 0x005B4F34
		public static bool operator ==(PdfRGBColor colour1, PdfRGBColor colour2)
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
			return colour1.Equals(colour2);
		}

		/// <summary>
		/// Operator !=.
		/// </summary>
		/// <param name="colour1">The color 1.</param>
		/// <param name="colour2">The color 2.</param>
		/// <returns>
		/// True if color 1 is not equal to color 2; otherwise False.
		/// </returns>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070D7 RID: 28887 RVA: 0x005B5F7C File Offset: 0x005B4F7C
		public static bool operator !=(PdfRGBColor colour1, PdfRGBColor colour2)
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
			return !(colour1 == colour2);
		}

		/// <summary>
		/// Determines whether the specified 
		/// is equal to the current .
		/// </summary>
		/// <param name="obj">The  to
		/// compare with the current .</param>
		/// <returns>
		/// True if the specified  is equal
		/// to the current ; otherwise -
		/// False.
		/// </returns>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070D8 RID: 28888 RVA: 0x005B5FC4 File Offset: 0x005B4FC4
		public override bool Equals(object obj)
		{
			while (obj is PdfRGBColor)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					return this.Equals((PdfRGBColor)obj);
				}
			}
			return base.Equals(obj);
		}

		/// <summary>
		/// Determines if the specified color is equal to this one.
		/// </summary>
		/// <param name="colour">The color.</param>
		/// <returns>
		/// True if the color is equal; otherwise - False.
		/// </returns>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070D9 RID: 28889 RVA: 0x005B6028 File Offset: 0x005B5028
		public bool Equals(PdfRGBColor colour)
		{
			bool flag;
			for (;;)
			{
				for (;;)
				{
					flag = false;
					int num = 7;
					for (;;)
					{
						if (true)
						{
						}
						switch (num)
						{
						case 0:
							flag = true;
							num = 8;
							continue;
						case 1:
							goto IL_00DF;
						case 2:
							if (colour.IsEmpty)
							{
								num = 0;
								continue;
							}
							goto IL_009B;
						case 3:
							goto IL_01A7;
						case 4:
							num = 6;
							continue;
						case 5:
							if (this.IsEmpty)
							{
								num = 4;
								continue;
							}
							goto IL_00DF;
						case 6:
							if (!colour.IsEmpty)
							{
								num = 1;
								continue;
							}
							goto IL_01BB;
						case 7:
							if (!this.IsEmpty)
							{
								goto IL_009B;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num = 9;
								continue;
							}
							break;
						case 8:
							goto IL_009B;
						case 9:
							num = 2;
							continue;
						}
						break;
						IL_009B:
						num = 5;
						continue;
						IL_00DF:
						flag |= this.ᜋ != colour.ᜋ;
						flag |= this.ᜆ != colour.ᜆ;
						flag |= this.ᜈ != colour.ᜈ;
						flag |= this.ᜊ != colour.ᜊ;
						flag |= this.ᜌ != colour.ᜌ;
						flag |= this.ᜅ != colour.ᜅ;
						flag |= this.ᜇ != colour.ᜇ;
						flag |= this.ᜉ != colour.ᜉ;
						flag |= this.ᜍ != colour.ᜍ;
						num = 3;
					}
				}
			}
			IL_01A7:
			IL_01BB:
			return !flag;
		}

		/// <summary>
		/// Serves as a hash function for a particular type, suitable for
		/// use in hashing algorithms and data structures like a hash
		/// table.
		/// </summary>
		/// <returns>
		/// A hash code for the current .
		/// </returns>
		/// <property name="flag" value="Finished" />
		// Token: 0x060070DA RID: 28890 RVA: 0x005B61F4 File Offset: 0x005B51F4
		public override int GetHashCode()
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
			return base.GetHashCode();
		}

		// Token: 0x060070DB RID: 28891 RVA: 0x005B6240 File Offset: 0x005B5240
		private string ᜉ(bool A_0)
		{
			int num = 10;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					if (true)
					{
					}
					byte r = this.R;
					byte g = this.G;
					byte b = this.B;
					int num2 = ((int)r << 16) + ((int)g << 8) + (int)b;
					int num3 = 0;
					for (;;)
					{
						Dictionary<int, object> dictionary;
						switch (num3)
						{
						case 0:
							if (A_0)
							{
								num3 = 2;
								continue;
							}
							goto IL_0229;
						case 1:
							goto IL_0229;
						case 2:
							num2 += 16777216;
							num3 = 1;
							continue;
						case 3:
							try
							{
								for (;;)
								{
									object obj = null;
									num3 = 2;
									for (;;)
									{
										switch (num3)
										{
										case 0:
											goto IL_0213;
										case 1:
											goto IL_0213;
										case 2:
											if (PdfRGBColor.ᜁ.ContainsKey(num2))
											{
												num3 = 7;
												continue;
											}
											goto IL_018E;
										case 3:
											goto IL_018E;
										case 4:
										{
											float num4;
											float num5;
											float num6;
											text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\uf387몉뚋궍ꂏ벑랓떕뮗릙뾛붝\udd9f芡\udfa3鞥銧覩鲫肭鎯醱鞳閵鮷馹솻麽뮿\uf0c1ﻃ\ue5c5\uf8c7\ue4c9\uefcb\uedcd\uf3cf\uf1d1\uf7d3\uf5d5ꗗ龎ꟛ\ueddd鷟駡탣鯥", num), new object[]
											{
												num4,
												num5,
												num6,
												A_0 ? PdfNamedAction.b("\uda87춉", num) : PdfNamedAction.b("慎\ued89", num),
												PdfNamedAction.b("薇肉", num)
											});
											PdfRGBColor.ᜁ[num2] = text;
											num3 = 1;
											continue;
										}
										case 5:
										{
											float num4 = (float)r / 255f;
											float num5 = (float)g / 255f;
											float num6 = (float)b / 255f;
											num3 = 4;
											continue;
										}
										case 6:
											goto IL_021F;
										case 7:
											obj = PdfRGBColor.ᜁ[num2];
											goto IL_01DB;
										case 8:
											if (obj == null)
											{
												num3 = 5;
												continue;
											}
											text = obj.ToString();
											num3 = 0;
											continue;
										}
										break;
										IL_018E:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											IL_01DB:
											num3 = 3;
											continue;
										default:
											if (false)
											{
											}
											num3 = 8;
											continue;
										}
										IL_0213:
										num3 = 6;
									}
								}
								IL_021F:
								return text;
							}
							finally
							{
								Monitor.Exit(dictionary);
							}
							goto IL_0229;
						}
						break;
						IL_0229:
						Monitor.Enter(dictionary = PdfRGBColor.ᜁ);
						num3 = 3;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x060070DC RID: 28892 RVA: 0x005B64C8 File Offset: 0x005B54C8
		private string ᜈ(bool A_0)
		{
			int num = 9;
			switch (0)
			{
			default:
			{
				int num2 = 14;
				for (;;)
				{
					Dictionary<int, object> dictionary;
					switch (num2)
					{
					case 0:
						goto IL_0265;
					case 1:
						if (this.G <= 1)
						{
							num2 = 2;
							continue;
						}
						goto IL_00A2;
					case 2:
						num2 = 5;
						continue;
					case 3:
						if (this.G <= 1)
						{
							num2 = 15;
							continue;
						}
						goto IL_00A2;
					case 4:
						goto IL_02A4;
					case 5:
					{
						if (this.G < 0)
						{
							num2 = 4;
							continue;
						}
						byte b = Convert.ToByte((int)(this.R * byte.MaxValue));
						byte b2 = Convert.ToByte((int)(this.G * byte.MaxValue));
						byte b3 = Convert.ToByte((int)(this.B * byte.MaxValue));
						int num3 = ((int)b << 16) + ((int)b2 << 8) + (int)b3;
						num2 = 6;
						continue;
					}
					case 6:
						if (A_0)
						{
							num2 = 12;
							continue;
						}
						goto IL_0265;
					case 7:
						if (this.G >= 0)
						{
							num2 = 13;
							continue;
						}
						goto IL_00A2;
					case 8:
						goto IL_0234;
					case 9:
						if (this.R >= 0)
						{
							num2 = 11;
							continue;
						}
						goto IL_00A2;
					case 10:
						try
						{
							num2 = 0;
							string text;
							for (;;)
							{
								int num3;
								switch (num2)
								{
								case 1:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_0227;
									default:
										if (false)
										{
										}
										goto IL_021B;
									}
									break;
								case 2:
									goto IL_0227;
								case 3:
								{
									float num4;
									float num5;
									float num6;
									text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("ﲆ릈놊꺌뾎뾐낒뚔뒖몘뢚뺜\ue29e膠\ud8a2钤鶦誨鮪莬貮銰邲隴钶骸욺鶼쒾\uf3c0蓼\ue6c4\uf7c6\ue7c8\ue8ca\ueecc\uecce\uf2d0\uf0d2\uf6d4\uaad6律ꃚ\ueedcꋞ髠ퟢ飤", num), new object[]
									{
										num4,
										num5,
										num6,
										A_0 ? PdfNamedAction.b("풆쪈", num) : PdfNamedAction.b("\uf486\uea88", num),
										PdfNamedAction.b("誆莈", num)
									});
									PdfRGBColor.ᜁ[num3] = text;
									num2 = 5;
									continue;
								}
								case 4:
								{
									byte b;
									float num4 = (float)b / 255f;
									byte b2;
									float num5 = (float)b2 / 255f;
									byte b3;
									float num6 = (float)b3 / 255f;
									num2 = 3;
									continue;
								}
								case 5:
									goto IL_021B;
								}
								if (!PdfRGBColor.ᜁ.ContainsKey(num3))
								{
									num2 = 4;
									continue;
								}
								text = PdfRGBColor.ᜁ[num3].ToString();
								num2 = 1;
								continue;
								IL_021B:
								num2 = 2;
							}
							IL_0227:
							return text;
						}
						finally
						{
							Monitor.Exit(dictionary);
						}
						goto IL_0234;
					case 11:
						if (true)
						{
						}
						num2 = 3;
						continue;
					case 12:
					{
						int num3;
						num3 += 16777216;
						num2 = 0;
						continue;
					}
					case 13:
						num2 = 1;
						continue;
					case 15:
						num2 = 7;
						continue;
					}
					if (this.R <= 1)
					{
						num2 = 8;
						continue;
					}
					break;
					IL_0234:
					num2 = 9;
					continue;
					IL_0265:
					Monitor.Enter(dictionary = PdfRGBColor.ᜁ);
					num2 = 10;
				}
				IL_00A2:
				return this.ᜇ(A_0);
				IL_02A4:
				goto IL_00A2;
			}
			}
		}

		// Token: 0x060070DD RID: 28893 RVA: 0x005B6850 File Offset: 0x005B5850
		private string ᜇ(bool A_0)
		{
			int num = 15;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					byte r = this.R;
					byte g = this.G;
					byte b = this.B;
					int num2 = ((int)r << 16) + ((int)g << 8) + (int)b;
					int num3 = 1;
					for (;;)
					{
						Dictionary<int, object> dictionary;
						switch (num3)
						{
						case 0:
							try
							{
								num3 = 1;
								for (;;)
								{
									object obj;
									object obj2;
									switch (num3)
									{
									case 0:
										num3 = 3;
										continue;
									case 2:
										goto IL_01F1;
									case 3:
										obj = null;
										goto IL_00EB;
									case 4:
										obj = PdfRGBColor.ᜁ[num2];
										goto IL_00EB;
									case 5:
									{
										float num4;
										float num5;
										float num6;
										text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\uf68c뾎ꮐ낒ꖔ릖몘뢚뺜벞芠肢\ud8a4螦튨骪鞬貮膰鶲隴钶骸颺麼鲾변\ue3c2뻄\uf5c6\uf3c8\ue8ca\ufdcc\ue1ce\uf2d0\uf0d2\uf6d4\uf4d6齃\uf8daꃜ\uffde髠탢飤鳦\udde8雪", num), new object[]
										{
											num4,
											num5,
											num6,
											A_0 ? PdfNamedAction.b("\ude8c첎", num) : PdfNamedAction.b("ﺌ\uec8e", num),
											PdfNamedAction.b("肌薎", num)
										});
										PdfRGBColor.ᜁ[num2] = text;
										goto IL_01CC;
									}
									case 6:
									{
										float num4 = (float)r;
										float num5 = (float)g;
										float num6 = (float)b;
										num3 = 5;
										continue;
									}
									case 7:
										goto IL_01F1;
									case 8:
										goto IL_01FD;
									case 9:
										if (obj2 != null)
										{
											text = obj2.ToString();
											num3 = 2;
											continue;
										}
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_01CC;
										default:
											if (false)
											{
											}
											num3 = 6;
											continue;
										}
										break;
									}
									if (!PdfRGBColor.ᜁ.ContainsKey(num2))
									{
										num3 = 0;
										continue;
									}
									num3 = 4;
									continue;
									IL_00EB:
									obj2 = obj;
									num3 = 9;
									continue;
									IL_01CC:
									num3 = 7;
									continue;
									IL_01F1:
									num3 = 8;
								}
								IL_01FD:
								return text;
							}
							finally
							{
								if (true)
								{
								}
								Monitor.Exit(dictionary);
							}
							goto IL_020F;
						case 1:
							if (A_0)
							{
								num3 = 3;
								continue;
							}
							goto IL_020F;
						case 2:
							goto IL_020F;
						case 3:
							num2 += 16777216;
							num3 = 2;
							continue;
						}
						break;
						IL_020F:
						Monitor.Enter(dictionary = PdfRGBColor.ᜁ);
						num3 = 0;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x060070DE RID: 28894 RVA: 0x005B6AC0 File Offset: 0x005B5AC0
		private string ᜆ(bool A_0)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				float gray = this.Gray;
				string text;
				lock (PdfRGBColor.ᜂ)
				{
					if (true)
					{
					}
					int num2 = 6;
					for (;;)
					{
						object obj;
						object obj2;
						switch (num2)
						{
						case 0:
							num2 = 8;
							continue;
						case 1:
							if (!PdfRGBColor.ᜃ.ContainsKey(gray))
							{
								num2 = 17;
								continue;
							}
							num2 = 2;
							continue;
						case 2:
							obj = PdfRGBColor.ᜃ[gray];
							goto IL_0154;
						case 3:
							goto IL_0273;
						case 4:
							goto IL_0273;
						case 5:
							PdfRGBColor.ᜂ[gray] = text;
							num2 = 14;
							continue;
						case 7:
							obj = null;
							goto IL_0154;
						case 8:
							text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("ս끿ﾁꒃﶅ릇\uf789\uf78b벍\ued8f", num), new object[]
							{
								gray,
								A_0 ? PdfNamedAction.b("\u2d7d썿", num) : PdfNamedAction.b("ൽ\ue37f", num),
								PdfNamedAction.b("獽詿", num)
							});
							num2 = 9;
							continue;
						case 9:
							if (A_0)
							{
								num2 = 5;
								continue;
							}
							PdfRGBColor.ᜃ[gray] = text;
							num2 = 3;
							continue;
						case 10:
							obj = null;
							goto IL_0154;
						case 11:
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								if (!PdfRGBColor.ᜂ.ContainsKey(gray))
								{
									num2 = 18;
									continue;
								}
								break;
							}
							num2 = 12;
							continue;
						case 12:
							obj = PdfRGBColor.ᜂ[gray];
							goto IL_0154;
						case 13:
							if (obj2 == null)
							{
								num2 = 0;
								continue;
							}
							text = obj2.ToString();
							num2 = 4;
							continue;
						case 14:
							goto IL_0273;
						case 15:
							num2 = 1;
							continue;
						case 16:
							goto IL_027F;
						case 17:
							num2 = 7;
							continue;
						case 18:
							num2 = 10;
							continue;
						}
						if (!A_0)
						{
							num2 = 15;
							continue;
						}
						num2 = 11;
						continue;
						IL_0154:
						obj2 = obj;
						num2 = 13;
						continue;
						IL_0273:
						num2 = 16;
					}
					IL_027F:;
				}
				return text;
			}
			}
		}

		// Token: 0x060070DF RID: 28895 RVA: 0x005B6D7C File Offset: 0x005B5D7C
		private string ᜅ(bool A_0)
		{
			int num = 7;
			switch (0)
			{
			default:
			{
				int num2 = 13;
				for (;;)
				{
					Dictionary<int, object> dictionary;
					switch (num2)
					{
					case 0:
					{
						if (this.G < 0)
						{
							num2 = 2;
							continue;
						}
						byte b = Convert.ToByte((int)(this.R * byte.MaxValue));
						byte b2 = Convert.ToByte((int)(this.G * byte.MaxValue));
						byte b3 = Convert.ToByte((int)(this.B * byte.MaxValue));
						int num3 = ((int)b << 16) + ((int)b2 << 8) + (int)b3;
						num2 = 1;
						continue;
					}
					case 1:
						if (A_0)
						{
							num2 = 5;
							continue;
						}
						goto IL_025F;
					case 2:
						goto IL_029E;
					case 3:
						num2 = 0;
						continue;
					case 4:
						goto IL_025F;
					case 5:
					{
						int num3;
						num3 += 16777216;
						num2 = 4;
						continue;
					}
					case 6:
						if (this.G <= 1)
						{
							num2 = 12;
							continue;
						}
						goto IL_00A2;
					case 7:
						goto IL_0236;
					case 8:
						if (this.G >= 0)
						{
							num2 = 11;
							continue;
						}
						goto IL_00A2;
					case 9:
						if (this.G <= 1)
						{
							num2 = 3;
							continue;
						}
						goto IL_00A2;
					case 10:
						try
						{
							string text;
							for (;;)
							{
								IL_0117:
								int num3;
								object obj = PdfRGBColor.ᜁ[num3];
								num2 = 0;
								for (;;)
								{
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										switch (num2)
										{
										case 0:
											if (obj == null)
											{
												num2 = 5;
												continue;
											}
											text = obj.ToString();
											num2 = 3;
											continue;
										case 1:
										{
											float num4;
											float num5;
											float num6;
											text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("ﺄ랆뎈ꢊ붌ꆎ느낒뚔뒖몘뢚\ue09c뾞\udaa0銢龤蒦馨薪躬貮銰邲隴钶쒸鮺욼趾\ufbc0\ue0c2\uf5c4\ue9c6\ueac8\ue8ca\ueecc\uecce\uf2d0\uf0d2꣔\uf7d6ꋘ\ue8daꃜꓞ헠黢", num), new object[]
											{
												num4,
												num5,
												num6,
												A_0 ? PdfNamedAction.b("횄쒆있", num) : PdfNamedAction.b("\uf684\ue486\ue788", num),
												PdfNamedAction.b("袄趆", num)
											});
											PdfRGBColor.ᜁ[num3] = text;
											num2 = 4;
											continue;
										}
										case 2:
											goto IL_0229;
										case 3:
											goto IL_0152;
										case 4:
											goto IL_021D;
										case 5:
										{
											byte b;
											float num4 = (float)b / 255f;
											byte b2;
											float num5 = (float)b2 / 255f;
											byte b3;
											float num6 = (float)b3 / 255f;
											num2 = 1;
											continue;
										}
										}
										goto IL_0117;
									}
									IL_021D:
									num2 = 2;
									continue;
									IL_0152:
									goto IL_021D;
								}
							}
							IL_0229:
							return text;
						}
						finally
						{
							Monitor.Exit(dictionary);
						}
						goto IL_0236;
					case 11:
						num2 = 9;
						continue;
					case 12:
						if (true)
						{
						}
						num2 = 8;
						continue;
					case 14:
						num2 = 6;
						continue;
					case 15:
						if (this.R >= 0)
						{
							num2 = 14;
							continue;
						}
						goto IL_00A2;
					}
					if (this.R <= 1)
					{
						num2 = 7;
						continue;
					}
					break;
					IL_0236:
					num2 = 15;
					continue;
					IL_025F:
					Monitor.Enter(dictionary = PdfRGBColor.ᜁ);
					num2 = 10;
				}
				IL_00A2:
				return this.ᜇ(A_0);
				IL_029E:
				goto IL_00A2;
			}
			}
		}

		// Token: 0x060070E0 RID: 28896 RVA: 0x005B7100 File Offset: 0x005B6100
		private string ᜄ(bool A_0)
		{
			int num = 8;
			if (true)
			{
			}
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			return string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("ﶅ뢇낉꾋뺍뺏놑랓떕뮗릙뾛\ue39d肟\ud9a1閣鲥讧骩芫趭鎯醱鞳閵鮷잹鲻얽\uf2bf\uf8c1\ue7c3\uf6c5\ue6c7\ue9c9\uefcb\uedcd\uf3cf\uf1d1\uf7d3ꯕ\uf8d7ꇙ\uefdb\ue4dd쏟틡쫣엥쯧짩쿫췭폯迱퓳践쳷蟹蟻쯽緿", num), new object[]
			{
				this.ᜆ,
				this.ᜈ,
				this.ᜊ,
				this.ᜋ,
				A_0 ? PdfNamedAction.b("햅쮇쒉", num) : PdfNamedAction.b("\uf585\ueb87\ue489", num),
				PdfNamedAction.b("讅芇", num)
			});
		}

		// Token: 0x060070E1 RID: 28897 RVA: 0x005B71D8 File Offset: 0x005B61D8
		private string ᜃ(bool A_0)
		{
			int num = 0;
			switch (0)
			{
			default:
			{
				string text;
				for (;;)
				{
					byte r = this.R;
					byte g = this.G;
					byte b = this.B;
					int num2 = ((int)r << 16) + ((int)g << 8) + (int)b;
					int num3 = 3;
					for (;;)
					{
						if (true)
						{
						}
						Dictionary<int, object> dictionary;
						switch (num3)
						{
						case 0:
							goto IL_01B4;
						case 1:
							try
							{
								for (;;)
								{
									IL_00B2:
									object obj = PdfRGBColor.ᜁ[num2];
									num3 = 2;
									for (;;)
									{
										float num4;
										float num5;
										float num6;
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											break;
										default:
											if (false)
											{
											}
											switch (num3)
											{
											case 0:
												num4 = (float)r;
												num5 = (float)g;
												num6 = (float)b;
												num3 = 1;
												continue;
											case 1:
												goto IL_00EC;
											case 2:
												if (obj == null)
												{
													num3 = 0;
													continue;
												}
												text = obj.ToString();
												num3 = 4;
												continue;
											case 3:
												goto IL_019E;
											case 4:
												goto IL_019E;
											case 5:
												goto IL_01AA;
											}
											goto IL_00B2;
											IL_019E:
											num3 = 5;
											continue;
										}
										IL_00EC:
										text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("ս끿뢁ꞃ뚅ꚇꦉ꾋궍뎏놑랓\ueb95뢗\ue199궛꒝莟銡誣薥讧覩辫趭鎯쾱钳춵誷肹龻躽\ueebf\ue1c1\ue7c3\ue5c5\uebc7\ue9c9\uefcb돍\uf0cf꧑\ue7d3ꯕꏗ\ueed9ꇛ", num), new object[]
										{
											num4,
											num5,
											num6,
											A_0 ? PdfNamedAction.b("\u2d7d썿", num) : PdfNamedAction.b("ൽ\ue37f", num),
											PdfNamedAction.b("獽詿", num)
										});
										PdfRGBColor.ᜁ[num2] = text;
										num3 = 3;
									}
								}
								IL_01AA:
								return text;
							}
							finally
							{
								Monitor.Exit(dictionary);
							}
							goto IL_01B4;
						case 2:
							num2 += 16777216;
							num3 = 0;
							continue;
						case 3:
							if (A_0)
							{
								num3 = 2;
								continue;
							}
							goto IL_01B4;
						}
						break;
						IL_01B4:
						Monitor.Enter(dictionary = PdfRGBColor.ᜁ);
						num3 = 1;
					}
				}
				return text;
			}
			}
		}

		// Token: 0x060070E2 RID: 28898 RVA: 0x005B73F8 File Offset: 0x005B63F8
		private string ᜂ(bool A_0)
		{
			int num = 4;
			for (;;)
			{
				switch (0)
				{
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002D;
					}
					break;
				}
			}
			IL_002D:
			if (false)
			{
			}
			if (true)
			{
			}
			float gray = this.Gray;
			string text;
			lock (PdfRGBColor.ᜂ)
			{
				int num2 = 9;
				for (;;)
				{
					object obj;
					object obj2;
					switch (num2)
					{
					case 0:
						goto IL_027D;
					case 1:
						if (!PdfRGBColor.ᜂ.ContainsKey(gray))
						{
							num2 = 3;
							continue;
						}
						num2 = 5;
						continue;
					case 2:
						if (obj == null)
						{
							num2 = 15;
							continue;
						}
						text = obj.ToString();
						num2 = 0;
						continue;
					case 3:
						num2 = 16;
						continue;
					case 4:
						num2 = 14;
						continue;
					case 5:
						obj2 = PdfRGBColor.ᜂ[gray];
						goto IL_017A;
					case 6:
						goto IL_0289;
					case 7:
						PdfRGBColor.ᜂ[gray] = text;
						num2 = 12;
						continue;
					case 8:
						goto IL_027D;
					case 10:
						obj2 = PdfRGBColor.ᜃ[gray];
						goto IL_017A;
					case 11:
						num2 = 18;
						continue;
					case 12:
						goto IL_027D;
					case 13:
						text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("女뒃ﮅꢇ\uf189붋\uf38d\ueb8fꂑ\ue993", num), new object[]
						{
							gray,
							A_0 ? PdfNamedAction.b("톁잃종", num) : PdfNamedAction.b("\uf181\ue783\ue885", num),
							PdfNamedAction.b("辁躃", num)
						});
						num2 = 17;
						continue;
					case 14:
						if (!PdfRGBColor.ᜂ.ContainsKey(gray))
						{
							num2 = 11;
							continue;
						}
						num2 = 10;
						continue;
					case 15:
						num2 = 13;
						continue;
					case 16:
						obj2 = null;
						goto IL_017A;
					case 17:
						if (A_0)
						{
							num2 = 7;
							continue;
						}
						PdfRGBColor.ᜃ[gray] = text;
						num2 = 8;
						continue;
					case 18:
						obj2 = null;
						goto IL_017A;
					}
					if (!A_0)
					{
						num2 = 4;
						continue;
					}
					num2 = 1;
					continue;
					IL_017A:
					obj = obj2;
					num2 = 2;
					continue;
					IL_027D:
					num2 = 6;
				}
				IL_0289:;
			}
			return text;
		}

		// Token: 0x060070E3 RID: 28899 RVA: 0x005B76B4 File Offset: 0x005B66B4
		internal string ᜊ(bool A_0)
		{
			int num = 8;
			for (;;)
			{
				switch (0)
				{
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002D;
					}
					break;
				}
			}
			IL_002D:
			if (false)
			{
			}
			if (true)
			{
			}
			float num2 = (float)this.G;
			string text;
			lock (PdfRGBColor.ᜂ)
			{
				int num3 = 13;
				for (;;)
				{
					object obj;
					object obj2;
					switch (num3)
					{
					case 0:
						obj = PdfRGBColor.ᜃ[num2];
						goto IL_017B;
					case 1:
						if (!PdfRGBColor.ᜃ.ContainsKey(num2))
						{
							num3 = 8;
							continue;
						}
						num3 = 0;
						continue;
					case 2:
						obj = PdfRGBColor.ᜂ[num2];
						goto IL_017B;
					case 3:
						obj = null;
						goto IL_017B;
					case 4:
						num3 = 10;
						continue;
					case 5:
						if (A_0)
						{
							num3 = 17;
							continue;
						}
						PdfRGBColor.ᜃ[num2] = text;
						num3 = 6;
						continue;
					case 6:
						goto IL_027E;
					case 7:
						if (!PdfRGBColor.ᜂ.ContainsKey(num2))
						{
							num3 = 18;
							continue;
						}
						num3 = 2;
						continue;
					case 8:
						num3 = 11;
						continue;
					case 9:
						if (obj2 == null)
						{
							num3 = 4;
							continue;
						}
						text = obj2.ToString();
						num3 = 12;
						continue;
					case 10:
						text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("ﶅ뢇\uf789겋\uf58dꆏ\uef91\uef93꒕\ue597", num), new object[]
						{
							num2,
							A_0 ? PdfNamedAction.b("햅쮇", num) : PdfNamedAction.b("\uf585\ueb87", num),
							PdfNamedAction.b("讅芇", num)
						});
						num3 = 5;
						continue;
					case 11:
						obj = null;
						goto IL_017B;
					case 12:
						goto IL_027E;
					case 14:
						goto IL_028A;
					case 15:
						num3 = 1;
						continue;
					case 16:
						goto IL_027E;
					case 17:
						PdfRGBColor.ᜂ[num2] = text;
						num3 = 16;
						continue;
					case 18:
						num3 = 3;
						continue;
					}
					if (!A_0)
					{
						num3 = 15;
						continue;
					}
					num3 = 7;
					continue;
					IL_017B:
					obj2 = obj;
					num3 = 9;
					continue;
					IL_027E:
					num3 = 14;
				}
				IL_028A:;
			}
			return text;
		}

		// Token: 0x060070E4 RID: 28900 RVA: 0x005B7974 File Offset: 0x005B6974
		private string ᜁ(bool A_0)
		{
			int num = 5;
			for (;;)
			{
				switch (0)
				{
				default:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						goto IL_002D;
					}
					break;
				}
			}
			IL_002D:
			if (false)
			{
			}
			if (true)
			{
			}
			float gray = this.Gray;
			string text;
			lock (PdfRGBColor.ᜂ)
			{
				int num2 = 13;
				for (;;)
				{
					object obj;
					object obj2;
					switch (num2)
					{
					case 0:
						if (A_0)
						{
							num2 = 18;
							continue;
						}
						PdfRGBColor.ᜃ[gray] = text;
						num2 = 7;
						continue;
					case 1:
						goto IL_027D;
					case 2:
						obj = null;
						goto IL_017A;
					case 3:
						text = string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\uf882떄惘ꦈ\uf08a벌\uf28e\uea90ꆒ\ue894", num), new object[]
						{
							gray,
							A_0 ? PdfNamedAction.b("쒂", num) : PdfNamedAction.b("\ue482", num),
							PdfNamedAction.b("躂辄", num)
						});
						num2 = 0;
						continue;
					case 4:
						num2 = 14;
						continue;
					case 5:
						goto IL_027D;
					case 6:
						if (obj2 == null)
						{
							num2 = 16;
							continue;
						}
						text = obj2.ToString();
						num2 = 1;
						continue;
					case 7:
						goto IL_027D;
					case 8:
						if (!PdfRGBColor.ᜂ.ContainsKey(gray))
						{
							num2 = 4;
							continue;
						}
						num2 = 9;
						continue;
					case 9:
						obj = PdfRGBColor.ᜂ[gray];
						goto IL_017A;
					case 10:
						num2 = 2;
						continue;
					case 11:
						if (!PdfRGBColor.ᜃ.ContainsKey(gray))
						{
							num2 = 10;
							continue;
						}
						num2 = 17;
						continue;
					case 12:
						goto IL_0289;
					case 14:
						obj = null;
						goto IL_017A;
					case 15:
						num2 = 11;
						continue;
					case 16:
						num2 = 3;
						continue;
					case 17:
						obj = PdfRGBColor.ᜃ[gray];
						goto IL_017A;
					case 18:
						PdfRGBColor.ᜂ[gray] = text;
						num2 = 5;
						continue;
					}
					if (!A_0)
					{
						num2 = 15;
						continue;
					}
					num2 = 8;
					continue;
					IL_017A:
					obj2 = obj;
					num2 = 6;
					continue;
					IL_027D:
					num2 = 12;
				}
				IL_0289:;
			}
			return text;
		}

		// Token: 0x060070E5 RID: 28901 RVA: 0x005B7C30 File Offset: 0x005B6C30
		private string ᜀ(bool A_0)
		{
			int num = 5;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return string.Format(CultureInfo.InvariantCulture, PdfNamedAction.b("\uf882떄붆ꪈ뮊ꎌ겎느낒뚔뒖몘\ue69a붜\ue49e邠馢蚤鞦螨袪躬貮銰邲隴쪶馸삺込薾\ue2c0\uf3c2\uebc4\ue4c6\ueac8\ue8ca\ueecc\uecce\uf2d0껒\uf5d4곖\uead8\ue1daﻜ\uefde쿠샢웤쓦쫨죪컬鋮퇰裲쇴諶苸컺胼", num), new object[]
			{
				this.ᜆ,
				this.ᜈ,
				this.ᜊ,
				this.ᜋ,
				A_0 ? PdfNamedAction.b("좂", num) : PdfNamedAction.b("\ue882", num),
				PdfNamedAction.b("躂辄", num)
			});
		}

		// Token: 0x060070E6 RID: 28902 RVA: 0x005B7D08 File Offset: 0x005B6D08
		private void ᜂ(StringBuilder A_0, bool A_1)
		{
			int num = 15;
			float num2 = (float)this.R / 255f;
			float num3 = (float)this.G / 255f;
			float num4 = (float)this.B / 255f;
			A_0.Append(spr\u22BC.ᜀ(num2));
			A_0.Append(PdfNamedAction.b("권", num));
			A_0.Append(spr\u22BC.ᜀ(num3));
			A_0.Append(PdfNamedAction.b("권", num));
			A_0.Append(spr\u22BC.ᜀ(num4));
			A_0.Append(PdfNamedAction.b("권", num));
			if (A_1)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					A_0.Append(PdfNamedAction.b("\udf8c좎", num));
					return;
				}
			}
			A_0.Append(PdfNamedAction.b("ﾌ\ue88e", num));
		}

		// Token: 0x060070E7 RID: 28903 RVA: 0x005B7E0C File Offset: 0x005B6E0C
		private void ᜁ(StringBuilder A_0, bool A_1)
		{
			int num = 7;
			A_0.Append(spr\u22BC.ᜀ(this.ᜆ));
			A_0.Append(PdfNamedAction.b("ꖄ", num));
			A_0.Append(spr\u22BC.ᜀ(this.ᜈ));
			A_0.Append(PdfNamedAction.b("ꖄ", num));
			A_0.Append(spr\u22BC.ᜀ(this.ᜊ));
			A_0.Append(PdfNamedAction.b("ꖄ", num));
			A_0.Append(spr\u22BC.ᜀ(this.ᜋ));
			A_0.Append(PdfNamedAction.b("ꖄ", num));
			if (A_1)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					A_0.Append(PdfNamedAction.b("캄", num));
					return;
				}
			}
			A_0.Append(PdfNamedAction.b("\uee84", num));
		}

		// Token: 0x060070E8 RID: 28904 RVA: 0x005B7F1C File Offset: 0x005B6F1C
		private void ᜀ(StringBuilder A_0, bool A_1)
		{
			int num = 12;
			A_0.Append(spr\u22BC.ᜀ(this.Gray));
			A_0.Append(PdfNamedAction.b("ꪉ", num));
			if (A_1)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					A_0.Append(PdfNamedAction.b("춉", num));
					return;
				}
			}
			A_0.Append(PdfNamedAction.b("\ued89", num));
		}

		// Token: 0x060070E9 RID: 28905 RVA: 0x005B7FB8 File Offset: 0x005B6FB8
		internal string ᜁ(PdfColorSpace A_0, bool A_1)
		{
			int num = 2;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0061;
				case 1:
					switch (A_0)
					{
					case PdfColorSpace.RGB:
						goto IL_00B9;
					case PdfColorSpace.CMYK:
						goto IL_0085;
					case PdfColorSpace.GrayScale:
						goto IL_006D;
					default:
						num2 = 4;
						continue;
					}
					break;
				case 3:
					goto IL_007D;
				case 4:
					num2 = 3;
					continue;
				}
				if (this.IsEmpty)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						num2 = 0;
						break;
					}
				}
				else
				{
					num2 = 1;
				}
			}
			IL_0061:
			return string.Empty;
			IL_006D:
			return this.ᜁ(A_1);
			IL_007D:
			throw new ArgumentException(PdfNamedAction.b("핿\uec81\uf783\uf385\uf887憎\ue38bﲍ\ue48f\uf791\uf093뚕ﮗ\uf599\uf09b\uf19d햟킡蒣향\ud8a7쮩쾫쮭誯銱", num) + A_0);
			IL_0085:
			return this.ᜀ(A_1);
			IL_00B9:
			return this.ᜉ(A_1);
		}

		// Token: 0x060070EA RID: 28906 RVA: 0x005B80A4 File Offset: 0x005B70A4
		internal string ᜀ(PdfColorSpace A_0, bool A_1)
		{
			int num = 1;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0075;
				case 2:
					num2 = 0;
					continue;
				case 3:
					goto IL_0059;
				case 4:
					if (true)
					{
					}
					switch (A_0)
					{
					case PdfColorSpace.RGB:
						goto IL_00B6;
					case PdfColorSpace.CMYK:
						goto IL_007D;
					case PdfColorSpace.GrayScale:
						goto IL_005B;
					default:
						num2 = 2;
						continue;
					}
					break;
				}
				if (this.IsEmpty)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 3;
						break;
					}
				}
				else
				{
					num2 = 4;
				}
			}
			IL_0059:
			return string.Empty;
			IL_005B:
			return this.ᜆ(A_1);
			IL_0075:
			throw new ArgumentException(PdfNamedAction.b("⩾\uef80\uf082\uf084\uf786麗\ue48aﾌﮎ\uf490\uf792떔\uf496\uf698\uf79a\uf29c\uea9e펠莢횤\ud7a6좨좪좬閮醰", num) + A_0);
			IL_007D:
			return this.ᜀ(A_1);
			IL_00B6:
			return this.ᜈ(A_1);
		}

		// Token: 0x060070EB RID: 28907 RVA: 0x005B8190 File Offset: 0x005B7190
		internal string ᜂ(PdfColorSpace A_0, bool A_1)
		{
			int num = 15;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch (A_0)
					{
					case PdfColorSpace.RGB:
						goto IL_00B6;
					case PdfColorSpace.CMYK:
						goto IL_007D;
					case PdfColorSpace.GrayScale:
						goto IL_005B;
					default:
						num2 = 1;
						continue;
					}
					break;
				case 1:
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 3:
					goto IL_0075;
				case 4:
					goto IL_0059;
				}
				if (this.IsEmpty)
				{
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 4;
						break;
					}
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0059:
			return string.Empty;
			IL_005B:
			return this.ᜂ(A_1);
			IL_0075:
			throw new ArgumentException(PdfNamedAction.b("\ud88c\ue18e\ue290\ue692\ue594\ue796\uf698\ue99a\ue99c爵얠莢욤좦얨쒪\ud8ac\uddae醰삲어횶\udab8\udeba螼龾", num) + A_0);
			IL_007D:
			return this.ᜄ(A_1);
			IL_00B6:
			return this.ᜅ(A_1);
		}

		// Token: 0x060070EC RID: 28908 RVA: 0x005B827C File Offset: 0x005B727C
		internal void ᜀ(StringBuilder A_0, PdfColorSpace A_1, bool A_2)
		{
			int num = 6;
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_003C;
				case 2:
					goto IL_008A;
				case 3:
					if (this.IsEmpty)
					{
						num2 = 4;
						continue;
					}
					num2 = 5;
					continue;
				case 4:
					goto IL_00B4;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						switch (A_1)
						{
						case PdfColorSpace.RGB:
							goto IL_00D3;
						case PdfColorSpace.CMYK:
							goto IL_00E9;
						case PdfColorSpace.GrayScale:
							goto IL_00B6;
						default:
							num2 = 2;
							continue;
						}
						break;
					}
					break;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_003C:
			throw new ArgumentNullException(PdfNamedAction.b("\uf783\ue485", num));
			IL_008A:
			return;
			IL_00B4:
			A_0.Append(string.Empty);
			return;
			IL_00B6:
			this.ᜀ(A_0, A_2);
			return;
			IL_00D3:
			this.ᜂ(A_0, A_2);
			return;
			IL_00E9:
			this.ᜁ(A_0, A_2);
		}

		// Token: 0x060070ED RID: 28909 RVA: 0x005B837C File Offset: 0x005B737C
		private void ᜀ(byte A_0, byte A_1, byte A_2)
		{
			switch (0)
			{
			default:
			{
				float num3;
				float num4;
				float num8;
				float num9;
				for (;;)
				{
					float num = (float)A_0 / 255f;
					float num2 = (float)A_1 / 255f;
					num3 = (float)A_2 / 255f;
					num4 = spr\u22BC.ᜁ(1f - num, 1f - num2, 1f - num3);
					int num5 = 10;
					for (;;)
					{
						float num6;
						float num7;
						switch (num5)
						{
						case 0:
							num6 = (1f - num2 - num4) / (1f - num4);
							goto IL_018A;
						case 1:
							num7 = 0f;
							goto IL_0137;
						case 2:
							num6 = 0f;
							goto IL_018A;
						case 3:
							goto IL_00CD;
						case 4:
							goto IL_00E3;
						case 5:
							if (num4 != 1f)
							{
								num5 = 6;
								continue;
							}
							num5 = 3;
							continue;
						case 6:
							num5 = 4;
							continue;
						case 7:
							num5 = 0;
							continue;
						case 8:
							num7 = (1f - num - num4) / (1f - num4);
							goto IL_0137;
						case 9:
							if (num4 != 1f)
							{
								num5 = 7;
								continue;
							}
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								goto IL_00A0;
							default:
								if (false)
								{
								}
								num5 = 2;
								continue;
							}
							break;
						case 10:
							if (true)
							{
							}
							if (num4 != 1f)
							{
								goto IL_00A0;
							}
							num5 = 1;
							continue;
						case 11:
							num5 = 8;
							continue;
						}
						break;
						IL_00A0:
						num5 = 11;
						continue;
						IL_0137:
						num8 = num7;
						num5 = 9;
						continue;
						IL_018A:
						num9 = num6;
						num5 = 5;
					}
				}
				IL_00CD:
				float num10 = 0f;
				goto IL_01B4;
				IL_00E3:
				num10 = (1f - num3 - num4) / (1f - num4);
				IL_01B4:
				float num11 = num10;
				this.ᜋ = num4;
				this.ᜆ = num8;
				this.ᜈ = num9;
				this.ᜊ = num11;
				return;
			}
			}
		}

		// Token: 0x060070EE RID: 28910 RVA: 0x005B8560 File Offset: 0x005B7560
		private void ᜀ(float A_0, float A_1, float A_2, float A_3)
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
			float num = A_3 * 255f;
			float num2 = A_0 * (255f - num) + num;
			float num3 = A_1 * (255f - num) + num;
			float num4 = A_2 * (255f - num) + num;
			this.ᜅ = (byte)(255f - Math.Min(255f, num2));
			this.ᜇ = (byte)(255f - Math.Min(255f, num3));
			this.ᜉ = (byte)(255f - Math.Min(255f, num4));
		}

		// Token: 0x060070EF RID: 28911 RVA: 0x005B8610 File Offset: 0x005B7610
		private static bool ᜀ(Color A_0, Color A_1)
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
			bool flag = true;
			flag &= A_0.A == A_1.A;
			flag &= A_0.R == A_1.R;
			flag &= A_0.G == A_1.G;
			return flag & (A_0.B == A_1.B);
		}

		// Token: 0x060070F0 RID: 28912 RVA: 0x005B869C File Offset: 0x005B769C
		internal spr\u2077 ᜁ()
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
			return this.ᜀ(PdfColorSpace.RGB);
		}

		// Token: 0x060070F1 RID: 28913 RVA: 0x005B86E0 File Offset: 0x005B76E0
		internal spr\u2077 ᜀ(PdfColorSpace A_0)
		{
			int num = 12;
			spr\u2077 spr_u;
			for (;;)
			{
				IL_0029:
				int num2;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00E4:
					num2 = 4;
					break;
				default:
					if (false)
					{
					}
					if (true)
					{
					}
					spr_u = new spr\u2077();
					num2 = 1;
					break;
				}
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0081;
					case 1:
						switch (A_0)
						{
						case PdfColorSpace.RGB:
							spr_u.ᜃ(new spr\u22BC(this.Red));
							spr_u.ᜃ(new spr\u22BC(this.Green));
							spr_u.ᜃ(new spr\u22BC(this.Blue));
							num2 = 5;
							continue;
						case PdfColorSpace.CMYK:
							spr_u.ᜃ(new spr\u22BC(this.C));
							spr_u.ᜃ(new spr\u22BC(this.M));
							spr_u.ᜃ(new spr\u22BC(this.Y));
							spr_u.ᜃ(new spr\u22BC(this.K));
							num2 = 3;
							continue;
						case PdfColorSpace.GrayScale:
							spr_u.ᜃ(new spr\u22BC(this.Gray));
							num2 = 2;
							continue;
						default:
							num2 = 0;
							continue;
						}
						break;
					case 2:
						goto IL_00E2;
					case 3:
						return spr_u;
					case 4:
						goto IL_00EF;
					case 5:
						goto IL_00C1;
					}
					goto IL_0029;
				}
				IL_0081:
				goto IL_00E4;
			}
			IL_00C1:
			IL_00E2:
			return spr_u;
			IL_00EF:
			throw new NotSupportedException(PdfNamedAction.b("\udf89\ue28bﶍ\ue58f\ue291\ue493秊\uea97\uee99鍊瞧肟송쮣쪥잧\udfa9\udeab躭쎯슱햳햵\uddb7钹", num));
		}

		// Token: 0x060070F2 RID: 28914 RVA: 0x005B8848 File Offset: 0x005B7848
		// Note: this type is marked as 'beforefieldinit'.
		static PdfRGBColor()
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
			PdfRGBColor.ᜁ = new Dictionary<int, object>();
			PdfRGBColor.ᜂ = new Dictionary<float, object>();
			PdfRGBColor.ᜃ = new Dictionary<float, object>();
			PdfRGBColor.ᜄ = default(PdfRGBColor);
		}

		// Token: 0x04005D84 RID: 23940
		private const float ᜀ = 255f;

		// Token: 0x04005D85 RID: 23941
		private static Dictionary<int, object> ᜁ;

		// Token: 0x04005D86 RID: 23942
		private string \u2593\u0091ª\u0087;

		// Token: 0x04005D87 RID: 23943
		private static Dictionary<float, object> ᜂ;

		// Token: 0x04005D88 RID: 23944
		private static Dictionary<float, object> ᜃ;

		// Token: 0x04005D89 RID: 23945
		private static PdfRGBColor ᜄ;

		// Token: 0x04005D8A RID: 23946
		private byte ᜅ;

		// Token: 0x04005D8B RID: 23947
		private float ᜆ;

		// Token: 0x04005D8C RID: 23948
		private byte ᜇ;

		// Token: 0x04005D8D RID: 23949
		private float ᜈ;

		// Token: 0x04005D8E RID: 23950
		private int[] \u25D8\u0093\u00A4\u0098;

		// Token: 0x04005D8F RID: 23951
		private int[] \u2460\u00B0\u0084\u00AF;

		// Token: 0x04005D90 RID: 23952
		private byte ᜉ;

		// Token: 0x04005D91 RID: 23953
		private float ᜊ;

		// Token: 0x04005D92 RID: 23954
		private float ᜋ;

		// Token: 0x04005D93 RID: 23955
		private float ᜌ;

		// Token: 0x04005D94 RID: 23956
		private int \u2593\u0091\u0083\u009D;

		// Token: 0x04005D95 RID: 23957
		private byte ᜍ;

		// Token: 0x04005D96 RID: 23958
		private bool ᜎ;
	}
}
