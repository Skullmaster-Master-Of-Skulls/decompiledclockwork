using System;
using System.Drawing;
using Spire.Pdf.Actions;

// Token: 0x02000A76 RID: 2678
internal class spr\u1AD4
{
	// Token: 0x0600537F RID: 21375 RVA: 0x0043529C File Offset: 0x0043429C
	private spr\u1AD4()
	{
	}

	// Token: 0x06005380 RID: 21376 RVA: 0x004352B0 File Offset: 0x004342B0
	public static double \u171C(double A_0)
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
		return spr\u1AD4.ᜇ(A_0, 96.0);
	}

	// Token: 0x06005381 RID: 21377 RVA: 0x004352FC File Offset: 0x004342FC
	public static double ᜇ(double A_0, double A_1)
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
		return A_0 / 72.0 * A_1;
	}

	// Token: 0x06005382 RID: 21378 RVA: 0x00435344 File Offset: 0x00434344
	public static int \u171B(double A_0)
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
		return spr\u2109.ᜂ(spr\u1AD4.\u171C(A_0));
	}

	// Token: 0x06005383 RID: 21379 RVA: 0x0043538C File Offset: 0x0043438C
	public static int ᜆ(double A_0, double A_1)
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
		return spr\u2109.ᜂ(spr\u1AD4.ᜇ(A_0, A_1));
	}

	// Token: 0x06005384 RID: 21380 RVA: 0x004353D4 File Offset: 0x004343D4
	public static int ᜅ(double A_0, double A_1)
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
		return Math.Max((int)Math.Ceiling(spr\u1AD4.ᜇ(A_0, A_1)), 1);
	}

	// Token: 0x06005385 RID: 21381 RVA: 0x00435424 File Offset: 0x00434424
	public static Size ᜀ(SizeF A_0, float A_1, double A_2)
	{
		int num = 16;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_005D;
			case 2:
				if (A_2 <= 0.0)
				{
					num2 = 3;
					continue;
				}
				goto IL_00A5;
			case 3:
				goto IL_008F;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_008F;
			default:
				if (true)
				{
				}
				if (false)
				{
				}
				if (A_1 <= 0f)
				{
					num2 = 0;
				}
				else
				{
					num2 = 2;
				}
				break;
			}
		}
		IL_005D:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("ﶍ\uf38f\uf391\uf893\uf395", num));
		IL_008F:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uea8d\ue08fﮑ", num));
		IL_00A5:
		return new Size(spr\u1AD4.ᜆ((double)(A_0.Width * A_1), A_2), spr\u1AD4.ᜆ((double)(A_0.Height * A_1), A_2));
	}

	// Token: 0x06005386 RID: 21382 RVA: 0x00435508 File Offset: 0x00434508
	public static double \u171A(double A_0)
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
		return A_0 / 0.002834645882776876;
	}

	// Token: 0x06005387 RID: 21383 RVA: 0x00435550 File Offset: 0x00434550
	public static int \u1719(double A_0)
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
		return spr\u2109.ᜂ(spr\u1AD4.\u171A(A_0));
	}

	// Token: 0x06005388 RID: 21384 RVA: 0x00435598 File Offset: 0x00434598
	public static double \u1718(double A_0)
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
		return spr\u1AD4.ᜄ(A_0, 96.0);
	}

	// Token: 0x06005389 RID: 21385 RVA: 0x004355E4 File Offset: 0x004345E4
	public static RectangleF ᜅ(RectangleF A_0)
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
		return RectangleF.FromLTRB((float)spr\u1AD4.\u1718((double)A_0.Left), (float)spr\u1AD4.\u1718((double)A_0.Top), (float)spr\u1AD4.\u1718((double)A_0.Right), (float)spr\u1AD4.\u1718((double)A_0.Bottom));
	}

	// Token: 0x0600538A RID: 21386 RVA: 0x0043565C File Offset: 0x0043465C
	public static double ᜄ(double A_0, double A_1)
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
		return A_0 / A_1 * 72.0;
	}

	// Token: 0x0600538B RID: 21387 RVA: 0x004356A4 File Offset: 0x004346A4
	public static int ᜃ(double A_0, double A_1)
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
		return spr\u2109.ᜂ(A_0 / A_1 * 1440.0);
	}

	// Token: 0x0600538C RID: 21388 RVA: 0x004356F4 File Offset: 0x004346F4
	public static int ᜀ(double A_0, double A_1, double A_2)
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
		return spr\u2109.ᜂ(A_0 * A_2 / A_1);
	}

	// Token: 0x0600538D RID: 21389 RVA: 0x0043573C File Offset: 0x0043473C
	public static double \u1717(double A_0)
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
		return A_0 * 72.0;
	}

	// Token: 0x0600538E RID: 21390 RVA: 0x00435784 File Offset: 0x00434784
	public static double \u1716(double A_0)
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
		return A_0 / 72.0;
	}

	// Token: 0x0600538F RID: 21391 RVA: 0x004357CC File Offset: 0x004347CC
	public static double \u1715(double A_0)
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
		return A_0 * 2.834645669291339;
	}

	// Token: 0x06005390 RID: 21392 RVA: 0x00435814 File Offset: 0x00434814
	public static int \u1714(double A_0)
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
		return spr\u2109.ᜂ(A_0 * 56.69291338582678);
	}

	// Token: 0x06005391 RID: 21393 RVA: 0x00435860 File Offset: 0x00434860
	public static int \u1713(double A_0)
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
		return spr\u2109.ᜂ(spr\u1AD4.\u1712(A_0));
	}

	// Token: 0x06005392 RID: 21394 RVA: 0x004358A8 File Offset: 0x004348A8
	public static double \u1712(double A_0)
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
		return spr\u1AD4.ᜂ(A_0, 96.0);
	}

	// Token: 0x06005393 RID: 21395 RVA: 0x004358F4 File Offset: 0x004348F4
	public static double ᜂ(double A_0, double A_1)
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
		return A_0 * A_1 / 25.4;
	}

	// Token: 0x06005394 RID: 21396 RVA: 0x0043593C File Offset: 0x0043493C
	public static double ᜑ(double A_0)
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
		return spr\u1AD4.ᜁ(A_0, 96.0);
	}

	// Token: 0x06005395 RID: 21397 RVA: 0x00435988 File Offset: 0x00434988
	public static double ᜁ(double A_0, double A_1)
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
		return A_0 * A_1;
	}

	// Token: 0x06005396 RID: 21398 RVA: 0x004359C8 File Offset: 0x004349C8
	public static double ᜐ(double A_0)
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
		return A_0 * 28.34645669291339;
	}

	// Token: 0x06005397 RID: 21399 RVA: 0x00435A10 File Offset: 0x00434A10
	public static double ᜏ(double A_0)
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
		return A_0 * 12.0;
	}

	// Token: 0x06005398 RID: 21400 RVA: 0x00435A58 File Offset: 0x00434A58
	public static int \u1715(int A_0)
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
		return spr\u2109.ᜂ((double)A_0 * 240.0 / 100.0);
	}

	// Token: 0x06005399 RID: 21401 RVA: 0x00435AB0 File Offset: 0x00434AB0
	public static double ᜎ(double A_0)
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
		return A_0 / 12.0;
	}

	// Token: 0x0600539A RID: 21402 RVA: 0x00435AF8 File Offset: 0x00434AF8
	public static int ᜍ(double A_0)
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
		return spr\u2109.ᜂ(A_0 * 2.0);
	}

	// Token: 0x0600539B RID: 21403 RVA: 0x00435B44 File Offset: 0x00434B44
	public static double \u1714(int A_0)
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
		return (double)A_0 / 2.0;
	}

	// Token: 0x0600539C RID: 21404 RVA: 0x00435B8C File Offset: 0x00434B8C
	public static int ᜌ(double A_0)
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
		return spr\u2109.ᜂ(A_0 * 8.0);
	}

	// Token: 0x0600539D RID: 21405 RVA: 0x00435BD8 File Offset: 0x00434BD8
	public static double \u1713(int A_0)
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
		return (double)A_0 / 8.0;
	}

	// Token: 0x0600539E RID: 21406 RVA: 0x00435C20 File Offset: 0x00434C20
	public static int \u1712(int A_0)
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
		return spr\u2109.ᜂ((double)A_0 * 2.5);
	}

	// Token: 0x0600539F RID: 21407 RVA: 0x00435C6C File Offset: 0x00434C6C
	public static int ᜋ(double A_0)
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
		return spr\u2109.ᜂ(A_0 * 20.0);
	}

	// Token: 0x060053A0 RID: 21408 RVA: 0x00435CB8 File Offset: 0x00434CB8
	public static double ᜑ(int A_0)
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
		return (double)A_0 / 20.0;
	}

	// Token: 0x060053A1 RID: 21409 RVA: 0x00435D00 File Offset: 0x00434D00
	public static double ᜊ(double A_0)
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
		return A_0 / 20.0;
	}

	// Token: 0x060053A2 RID: 21410 RVA: 0x00435D48 File Offset: 0x00434D48
	public static double ᜐ(int A_0)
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
		return (double)A_0 / 56.69291338582678;
	}

	// Token: 0x060053A3 RID: 21411 RVA: 0x00435D90 File Offset: 0x00434D90
	public static double ᜏ(int A_0)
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
		return (double)A_0 / 240.0;
	}

	// Token: 0x060053A4 RID: 21412 RVA: 0x00435DD8 File Offset: 0x00434DD8
	public static int ᜎ(int A_0)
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
		return spr\u1AD4.\u171B(spr\u1AD4.ᜑ(A_0));
	}

	// Token: 0x060053A5 RID: 21413 RVA: 0x00435E20 File Offset: 0x00434E20
	public static int ᜉ(double A_0)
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
		return spr\u2109.ᜂ(A_0 * 1440.0);
	}

	// Token: 0x060053A6 RID: 21414 RVA: 0x00435E6C File Offset: 0x00434E6C
	public static int ᜍ(int A_0)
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
		return spr\u2109.ᜂ((double)A_0 / 635.0);
	}

	// Token: 0x060053A7 RID: 21415 RVA: 0x00435EB8 File Offset: 0x00434EB8
	public static int ᜌ(int A_0)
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
		return spr\u2109.ᜂ((double)A_0 * 635.0);
	}

	// Token: 0x060053A8 RID: 21416 RVA: 0x00435F04 File Offset: 0x00434F04
	public static int ᜈ(double A_0)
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
		return spr\u2109.ᜂ(A_0 * 12700.0);
	}

	// Token: 0x060053A9 RID: 21417 RVA: 0x00435F50 File Offset: 0x00434F50
	public static RectangleF ᜄ(RectangleF A_0)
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
		return RectangleF.FromLTRB((float)spr\u1AD4.ᜈ((double)A_0.Left), (float)spr\u1AD4.ᜈ((double)A_0.Top), (float)spr\u1AD4.ᜈ((double)A_0.Right), (float)spr\u1AD4.ᜈ((double)A_0.Bottom));
	}

	// Token: 0x060053AA RID: 21418 RVA: 0x00435FC8 File Offset: 0x00434FC8
	public static double ᜋ(int A_0)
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
		return (double)A_0 / 12700.0;
	}

	// Token: 0x060053AB RID: 21419 RVA: 0x00436010 File Offset: 0x00435010
	public static double ᜇ(double A_0)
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
		return A_0 / 12700.0;
	}

	// Token: 0x060053AC RID: 21420 RVA: 0x00436058 File Offset: 0x00435058
	public static RectangleF ᜃ(RectangleF A_0)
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
		return new RectangleF((float)spr\u1AD4.ᜇ((double)A_0.Left), (float)spr\u1AD4.ᜇ((double)A_0.Top), (float)spr\u1AD4.ᜇ((double)A_0.Width), (float)spr\u1AD4.ᜇ((double)A_0.Height));
	}

	// Token: 0x060053AD RID: 21421 RVA: 0x004360D0 File Offset: 0x004350D0
	public static double ᜊ(int A_0)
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
		return (double)spr\u1AD4.ᜈ(spr\u1AD4.\u1718((double)A_0));
	}

	// Token: 0x060053AE RID: 21422 RVA: 0x00436118 File Offset: 0x00435118
	public static double ᜀ(int A_0, double A_1)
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
		return (double)spr\u1AD4.ᜈ(spr\u1AD4.ᜄ((double)A_0, A_1));
	}

	// Token: 0x060053AF RID: 21423 RVA: 0x00436164 File Offset: 0x00435164
	public static RectangleF ᜀ(RectangleF A_0, double A_1)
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
		return RectangleF.FromLTRB((float)spr\u1AD4.ᜀ((int)A_0.Left, A_1), (float)spr\u1AD4.ᜀ((int)A_0.Top, A_1), (float)spr\u1AD4.ᜀ((int)A_0.Right, A_1), (float)spr\u1AD4.ᜀ((int)A_0.Bottom, A_1));
	}

	// Token: 0x060053B0 RID: 21424 RVA: 0x004361E0 File Offset: 0x004351E0
	public static RectangleF ᜂ(RectangleF A_0)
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
		return new RectangleF((float)spr\u1AD4.ᜊ((int)A_0.Left), (float)spr\u1AD4.ᜊ((int)A_0.Top), (float)spr\u1AD4.ᜊ((int)A_0.Width), (float)spr\u1AD4.ᜊ((int)A_0.Height));
	}

	// Token: 0x060053B1 RID: 21425 RVA: 0x00436258 File Offset: 0x00435258
	public static double ᜉ(int A_0)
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
		return (double)A_0 / 914400.0;
	}

	// Token: 0x060053B2 RID: 21426 RVA: 0x004362A0 File Offset: 0x004352A0
	public static float ᜈ(int A_0)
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
		return (float)spr\u1AD4.\u171C((double)A_0 / 12700.0);
	}

	// Token: 0x060053B3 RID: 21427 RVA: 0x004362F0 File Offset: 0x004352F0
	public static RectangleF ᜁ(RectangleF A_0)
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
		return RectangleF.FromLTRB(spr\u1AD4.ᜈ((int)A_0.Left), spr\u1AD4.ᜈ((int)A_0.Top), spr\u1AD4.ᜈ((int)A_0.Right), spr\u1AD4.ᜈ((int)A_0.Bottom));
	}

	// Token: 0x060053B4 RID: 21428 RVA: 0x00436364 File Offset: 0x00435364
	public static double ᜇ(int A_0)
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
		return (double)A_0 / 36000.00000000001;
	}

	// Token: 0x060053B5 RID: 21429 RVA: 0x004363AC File Offset: 0x004353AC
	public static int ᜀ(double A_0, double A_1)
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
		return spr\u2109.ᜂ(A_1 * A_0 / 72000.0);
	}

	// Token: 0x060053B6 RID: 21430 RVA: 0x004363FC File Offset: 0x004353FC
	public static int ᜆ(int A_0)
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
		return spr\u1AD4.ᜀ((double)A_0, 96.0);
	}

	// Token: 0x060053B7 RID: 21431 RVA: 0x00436448 File Offset: 0x00435448
	public static int ᜆ(double A_0)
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
		return spr\u2109.ᜂ(A_0 * 1000.0);
	}

	// Token: 0x060053B8 RID: 21432 RVA: 0x00436494 File Offset: 0x00435494
	public static float ᜅ(int A_0)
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
		return (float)A_0 / 1000f;
	}

	// Token: 0x060053B9 RID: 21433 RVA: 0x004364D8 File Offset: 0x004354D8
	public static int ᜄ(int A_0)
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
		return A_0 * 50;
	}

	// Token: 0x060053BA RID: 21434 RVA: 0x00436518 File Offset: 0x00435518
	public static int ᜃ(int A_0)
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
		return A_0 / 50;
	}

	// Token: 0x060053BB RID: 21435 RVA: 0x00436558 File Offset: 0x00435558
	public static int ᜅ(double A_0)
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
		return spr\u2109.ᜂ(A_0 * 500.0);
	}

	// Token: 0x060053BC RID: 21436 RVA: 0x004365A4 File Offset: 0x004355A4
	public static float ᜂ(int A_0)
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
		return (float)A_0 / 500f;
	}

	// Token: 0x060053BD RID: 21437 RVA: 0x004365E8 File Offset: 0x004355E8
	public static RectangleF ᜀ(Rectangle A_0)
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
		return new RectangleF(spr\u1AD4.ᜅ(A_0.X), spr\u1AD4.ᜅ(A_0.Y), spr\u1AD4.ᜅ(A_0.Width), spr\u1AD4.ᜅ(A_0.Height));
	}

	// Token: 0x060053BE RID: 21438 RVA: 0x00436658 File Offset: 0x00435658
	public static PointF ᜀ(Point A_0)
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
		return new PointF(spr\u1AD4.ᜅ(A_0.X), spr\u1AD4.ᜅ(A_0.Y));
	}

	// Token: 0x060053BF RID: 21439 RVA: 0x004366B0 File Offset: 0x004356B0
	public static SizeF ᜀ(Size A_0)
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
		return new SizeF(spr\u1AD4.ᜅ(A_0.Width), spr\u1AD4.ᜅ(A_0.Height));
	}

	// Token: 0x060053C0 RID: 21440 RVA: 0x00436708 File Offset: 0x00435708
	public static Rectangle ᜀ(RectangleF A_0)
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
		return new Rectangle(spr\u1AD4.ᜆ((double)A_0.X), spr\u1AD4.ᜆ((double)A_0.Y), spr\u1AD4.ᜆ((double)A_0.Width), spr\u1AD4.ᜆ((double)A_0.Height));
	}

	// Token: 0x060053C1 RID: 21441 RVA: 0x0043677C File Offset: 0x0043577C
	public static Point ᜀ(PointF A_0)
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
		return new Point(spr\u1AD4.ᜆ((double)A_0.X), spr\u1AD4.ᜆ((double)A_0.Y));
	}

	// Token: 0x060053C2 RID: 21442 RVA: 0x004367D8 File Offset: 0x004357D8
	public static float ᜁ(int A_0)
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
		return (float)A_0 / 1000f / 12f;
	}

	// Token: 0x060053C3 RID: 21443 RVA: 0x00436824 File Offset: 0x00435824
	public static spr\u2262 ᜀ(spr\u2262 A_0)
	{
		if (!A_0.ᜇ())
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
				return new spr\u2262(A_0.ᜃ(), A_0.ᜆ(), A_0.ᜄ());
			}
		}
		return A_0;
	}

	// Token: 0x060053C4 RID: 21444 RVA: 0x00436884 File Offset: 0x00435884
	public static double ᜀ(int A_0)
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
		return (double)A_0 / 65536.0;
	}

	// Token: 0x060053C5 RID: 21445 RVA: 0x004368CC File Offset: 0x004358CC
	public static int ᜄ(double A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_009B;
			case 1:
				if (A_0 < -32768.99998474121)
				{
					num = 2;
					continue;
				}
				goto IL_009B;
			case 2:
				A_0 = -32768.99998474121;
				num = 0;
				continue;
			case 4:
				A_0 = 32767.99998474121;
				num = 5;
				continue;
			case 5:
				goto IL_009B;
			}
			goto IL_0028;
			IL_0034:
			if (true)
			{
			}
			num = 4;
			continue;
			IL_0028:
			if (A_0 > 32767.99998474121)
			{
				goto IL_0034;
			}
			num = 1;
			continue;
			IL_009B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0034;
			default:
				goto IL_00B1;
			}
		}
		IL_00B1:
		if (false)
		{
		}
		return spr\u2109.ᜂ(A_0 * 65536.0);
	}

	// Token: 0x060053C6 RID: 21446 RVA: 0x004369A0 File Offset: 0x004359A0
	public static double ᜃ(double A_0)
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
		return spr\u2109.ᜄ(A_0 / 60000.0);
	}

	// Token: 0x060053C7 RID: 21447 RVA: 0x004369EC File Offset: 0x004359EC
	public static double ᜂ(double A_0)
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
		return spr\u2109.ᜃ(A_0) * 60000.0;
	}

	// Token: 0x060053C8 RID: 21448 RVA: 0x00436A38 File Offset: 0x00435A38
	public static double ᜁ(double A_0)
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
		return A_0 * 60000.0;
	}

	// Token: 0x060053C9 RID: 21449 RVA: 0x00436A80 File Offset: 0x00435A80
	public static double ᜀ(double A_0)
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
		return A_0 / 60000.0;
	}

	// Token: 0x060053CA RID: 21450 RVA: 0x00436AC8 File Offset: 0x00435AC8
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1AD4()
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
		spr\u1AD4.ᜠ = 1.3333334f;
		spr\u1AD4.ᜡ = (float)(1.0 / (double)spr\u1AD4.ᜠ);
	}

	// Token: 0x04003BEF RID: 15343
	public const double ᜀ = 32767.99998474121;

	// Token: 0x04003BF0 RID: 15344
	public const double ᜁ = -32768.99998474121;

	// Token: 0x04003BF1 RID: 15345
	public const double ᜂ = 25.4;

	// Token: 0x04003BF2 RID: 15346
	public const double ᜃ = 72.0;

	// Token: 0x04003BF3 RID: 15347
	public const float ᜄ = 0.71999997f;

	// Token: 0x04003BF4 RID: 15348
	public const float ᜅ = 0.072000004f;

	// Token: 0x04003BF5 RID: 15349
	private const double ᜆ = 2.834645669291339;

	// Token: 0x04003BF6 RID: 15350
	public const float ᜇ = 0.28346458f;

	// Token: 0x04003BF7 RID: 15351
	public const float ᜈ = 0.028346457f;

	// Token: 0x04003BF8 RID: 15352
	public const float ᜉ = 0.0028346458f;

	// Token: 0x04003BF9 RID: 15353
	private const double ᜊ = 28.34645669291339;

	// Token: 0x04003BFA RID: 15354
	private const double ᜋ = 12.0;

	// Token: 0x04003BFB RID: 15355
	public const double ᜌ = 20.0;

	// Token: 0x04003BFC RID: 15356
	public const double ᜍ = 1440.0;

	// Token: 0x04003BFD RID: 15357
	private const double ᜎ = 56.69291338582678;

	// Token: 0x04003BFE RID: 15358
	private const double ᜏ = 240.0;

	// Token: 0x04003BFF RID: 15359
	public const double ᜐ = 0.05;

	// Token: 0x04003C00 RID: 15360
	public const double ᜑ = 12700.0;

	// Token: 0x04003C01 RID: 15361
	private const double \u1712 = 914400.0;

	// Token: 0x04003C02 RID: 15362
	private const double \u1713 = 36000.00000000001;

	// Token: 0x04003C03 RID: 15363
	private const double \u1714 = 635.0;

	// Token: 0x04003C04 RID: 15364
	public const int \u1715 = 1000;

	// Token: 0x04003C05 RID: 15365
	private const int \u1716 = 72000;

	// Token: 0x04003C06 RID: 15366
	public const int \u1717 = 50;

	// Token: 0x04003C07 RID: 15367
	private const int \u1718 = 500;

	// Token: 0x04003C08 RID: 15368
	public const double \u1719 = 1584.0;

	// Token: 0x04003C09 RID: 15369
	public const double \u171A = 20116800.0;

	// Token: 0x04003C0A RID: 15370
	public const double \u171B = 0.75;

	// Token: 0x04003C0B RID: 15371
	public const int \u171C = 31680;

	// Token: 0x04003C0C RID: 15372
	public const int \u171D = 15;

	// Token: 0x04003C0D RID: 15373
	public const int \u171E = 1584000;

	// Token: 0x04003C0E RID: 15374
	public const double ᜟ = 60000.0;

	// Token: 0x04003C0F RID: 15375
	public static float ᜠ;

	// Token: 0x04003C10 RID: 15376
	public static float ᜡ;
}
