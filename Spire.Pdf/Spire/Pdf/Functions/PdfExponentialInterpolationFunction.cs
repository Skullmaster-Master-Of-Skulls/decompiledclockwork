using System;

namespace Spire.Pdf.Functions
{
	/// <summary>
	/// Implements PDF Exponential Interpolation Function.
	/// </summary>
	// Token: 0x02000D24 RID: 3364
	public class PdfExponentialInterpolationFunction : PdfFunction
	{
		/// <summary>
		/// Initializes a new instance of the  class.
		/// </summary>
		/// <param name="Init">init</param>
		// Token: 0x060065E2 RID: 26082 RVA: 0x00516EAC File Offset: 0x00515EAC
		public PdfExponentialInterpolationFunction(bool Init)
			: base(new spr\u1C3E())
		{
			this.ᜀ = 1f;
			base.Domain = new spr\u2077(new float[] { 0f, 1f });
			base.Range = new spr\u2077(new float[] { 0f, 1f, 0f, 1f, 0f, 1f, 0f, 1f });
			this.ᜀ = 1f;
			this.C0 = new float[4];
		}

		// Token: 0x060065E3 RID: 26083 RVA: 0x00516F20 File Offset: 0x00515F20
		internal PdfExponentialInterpolationFunction()
			: base(new spr\u1C3E())
		{
		}

		/// <summary>
		/// Gets or sets the function result when x = 0.
		/// </summary>
		// Token: 0x170007EF RID: 2031
		// (get) Token: 0x060065E4 RID: 26084 RVA: 0x00516F38 File Offset: 0x00515F38
		// (set) Token: 0x060065E5 RID: 26085 RVA: 0x00516F7C File Offset: 0x00515F7C
		public float[] C0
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
				return this.m_c0;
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
				this.m_c0 = value;
			}
		}

		/// <summary>
		/// Gets or sets the function result when x = 1.
		/// </summary>
		// Token: 0x170007F0 RID: 2032
		// (get) Token: 0x060065E6 RID: 26086 RVA: 0x00516FC0 File Offset: 0x00515FC0
		// (set) Token: 0x060065E7 RID: 26087 RVA: 0x00517004 File Offset: 0x00516004
		public float[] C1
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
				return this.m_c1;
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
				this.m_c1 = value;
			}
		}

		/// <summary>
		/// Gets or sets the Exponent.
		/// </summary>
		// Token: 0x170007F1 RID: 2033
		// (get) Token: 0x060065E8 RID: 26088 RVA: 0x00517048 File Offset: 0x00516048
		// (set) Token: 0x060065E9 RID: 26089 RVA: 0x0051708C File Offset: 0x0051608C
		public float Exponent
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
				switch (1 == 1)
				{
				}
				if (true)
				{
				}
				if (false)
				{
				}
				this.ᜀ = value;
			}
		}

		// Token: 0x060065EA RID: 26090 RVA: 0x005170D0 File Offset: 0x005160D0
		internal float[] ᜀ(float[] A_0)
		{
			float[] array;
			for (;;)
			{
				int num = base.Range.ᜈ() / 2;
				array = new float[num];
				int num2 = 0;
				int num3 = 2;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						return array;
					case 1:
						if (num2 >= num)
						{
							num3 = 0;
							continue;
						}
						array[num2] = this.C0[num2] + (float)Math.Pow((double)A_0[0], (double)this.ᜀ) * (this.C1[num2] - this.C0[num2]);
						num2++;
						num3 = 3;
						continue;
					case 2:
						if (true)
						{
						}
						goto IL_0041;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return array;
						default:
							if (false)
							{
							}
							goto IL_0041;
						}
						break;
					}
					break;
					IL_0041:
					num3 = 1;
				}
			}
			return array;
		}

		// Token: 0x04004C29 RID: 19497
		protected float[] m_c0;

		// Token: 0x04004C2A RID: 19498
		private string[] \u2593\u00AE\u0083\u0084;

		// Token: 0x04004C2B RID: 19499
		private string \u25D8\u00AB\u0084\u009A;

		// Token: 0x04004C2C RID: 19500
		protected float[] m_c1;

		// Token: 0x04004C2D RID: 19501
		private float ᜀ;
	}
}
