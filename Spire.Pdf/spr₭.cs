using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;

// Token: 0x02000720 RID: 1824
internal class spr\u20AD
{
	// Token: 0x06003569 RID: 13673 RVA: 0x002B5D40 File Offset: 0x002B4D40
	private spr\u20AD()
	{
	}

	// Token: 0x0600356A RID: 13674 RVA: 0x002B5D54 File Offset: 0x002B4D54
	public static Matrix ᜁ(spr\u25FD A_0)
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
		return new Matrix(A_0.ᜏ(), A_0.\u1712(), A_0.\u1714(), A_0.ᜌ(), A_0.ᜊ(), A_0.ᜍ());
	}

	// Token: 0x0600356B RID: 13675 RVA: 0x002B5DB8 File Offset: 0x002B4DB8
	public static spr\u25FD ᜀ(Matrix A_0)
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
		float[] elements = A_0.Elements;
		return new spr\u25FD(elements[0], elements[1], elements[2], elements[3], elements[4], elements[5]);
	}

	// Token: 0x0600356C RID: 13676 RVA: 0x002B5E14 File Offset: 0x002B4E14
	public static string ᜀ(spr\u25FD A_0)
	{
		int num = 10;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return string.Format(PdfNamedAction.b("\uf387몉\uf18bꊍ낏\ue991ꖓ\ueb95뒗몙\ue79b겝\udd9f躡蒣\udda5鮧\ud7a9肫躭쮯蚱즳骵颷솹覻쎽", num), new object[]
		{
			spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0.ᜏ()), 0, 4, true),
			spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0.\u1712()), 0, 4, true),
			spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0.\u1714()), 0, 4, true),
			spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0.ᜌ()), 0, 4, true),
			spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0.ᜊ()), 0, 4, true),
			spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0.ᜍ()), 0, 4, true)
		});
	}

	// Token: 0x0600356D RID: 13677 RVA: 0x002B5EF8 File Offset: 0x002B4EF8
	public static string ᜀ(PointF A_0)
	{
		int num = 1;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		return string.Format(PdfNamedAction.b("Ѿ놀ﺂꦄꞆ\uf288몊\uf08c", num), spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0.X), 0, 4, true), spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0.Y), 0, 4, true));
	}

	// Token: 0x0600356E RID: 13678 RVA: 0x002B5F78 File Offset: 0x002B4F78
	public static string ᜀ(float A_0)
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
		return spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0), 0, 4, true);
	}

	// Token: 0x0600356F RID: 13679 RVA: 0x002B5FC4 File Offset: 0x002B4FC4
	public static string ᜀ(double A_0)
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
		return spr\u1CC6.ᜀ(BitConverter.GetBytes(A_0), 0, 8, true);
	}
}
