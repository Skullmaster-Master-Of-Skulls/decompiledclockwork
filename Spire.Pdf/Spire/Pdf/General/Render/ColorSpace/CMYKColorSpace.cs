using System;
using Spire.Pdf.Actions;

namespace Spire.Pdf.General.Render.ColorSpace
{
	// Token: 0x02000E8B RID: 3723
	[Serializable]
	public class CMYKColorSpace : PDFColorSpace
	{
		// Token: 0x06006DAD RID: 28077 RVA: 0x00591758 File Offset: 0x00590758
		public float[] FromCIEXYZ(float[] colorvalue)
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
			return new float[3];
		}

		// Token: 0x06006DAE RID: 28078 RVA: 0x0059179C File Offset: 0x0059079C
		public float[] FromRGB(float[] rgbvalue)
		{
			switch (0)
			{
			default:
			{
				float[] array;
				float num;
				float num2;
				float num3;
				float num4;
				for (;;)
				{
					array = new float[4];
					num = 1f - rgbvalue[0];
					num2 = 1f - rgbvalue[1];
					num3 = 1f - rgbvalue[2];
					num4 = Math.Min(num, Math.Min(num2, num3));
					float num5 = 1f - num4;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00FC;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						int num6 = 1;
						for (;;)
						{
							switch (num6)
							{
							case 0:
								goto IL_00DA;
							case 1:
								if (num5 == 0f)
								{
									num6 = 3;
									continue;
								}
								num = (num - num4) / num5;
								num2 = (num2 - num4) / num5;
								num3 = (num3 - num4) / num5;
								num6 = 0;
								continue;
							case 2:
								goto IL_00FA;
							case 3:
								num = 1f;
								num2 = 1f;
								num3 = 1f;
								num6 = 2;
								continue;
							}
							break;
						}
						break;
					}
					}
				}
				IL_00DA:
				IL_00FA:
				IL_00FC:
				array[0] = num;
				array[1] = num2;
				array[2] = num3;
				array[3] = num4;
				return array;
			}
			}
		}

		// Token: 0x170009F5 RID: 2549
		// (get) Token: 0x06006DAF RID: 28079 RVA: 0x005918B8 File Offset: 0x005908B8
		public override int NumComponents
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
				return 4;
			}
		}

		// Token: 0x06006DB0 RID: 28080 RVA: 0x005918F4 File Offset: 0x005908F4
		public string GetName(int idx)
		{
			int num = 17;
			switch (1 == 1)
			{
			}
			if (false)
			{
			}
			if (true)
			{
			}
			return PdfNamedAction.b("첎\udc90쪒\ude94", num);
		}

		// Token: 0x170009F6 RID: 2550
		// (get) Token: 0x06006DB1 RID: 28081 RVA: 0x00591948 File Offset: 0x00590948
		public override ColorSpaceType ColorSpace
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
				return ColorSpaceType.CMYK;
			}
		}

		// Token: 0x06006DB2 RID: 28082 RVA: 0x00591984 File Offset: 0x00590984
		public float[] ToCIEXYZ(float[] colorvalue)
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
			return new float[3];
		}

		// Token: 0x06006DB3 RID: 28083 RVA: 0x005919C8 File Offset: 0x005909C8
		public override float[] ToRGB(float[] colorElement)
		{
			if (colorElement.Length == 4)
			{
				for (;;)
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
						goto IL_0026;
					}
				}
				IL_0026:
				if (false)
				{
				}
				double num = (double)colorElement[0];
				double num2 = (double)colorElement[1];
				double num3 = (double)colorElement[2];
				double num4 = (double)colorElement[3];
				double num5;
				double num6;
				double num7;
				spr\u1AFE.ᜀ(num, num2, num3, num4, out num5, out num6, out num7);
				float num8 = (float)num5;
				float num9 = (float)num6;
				float num10 = (float)num7;
				return new float[] { num10, num9, num8 };
			}
			return new float[3];
		}
	}
}
