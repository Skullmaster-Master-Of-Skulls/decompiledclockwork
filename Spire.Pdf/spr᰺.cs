using System;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using Microsoft.Win32;
using Spire.Pdf;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x0200073B RID: 1851
internal class spr\u1C3A : IDisposable
{
	// Token: 0x0600370A RID: 14090 RVA: 0x002C694C File Offset: 0x002C594C
	internal bool \u171D()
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
		return this.\u1712;
	}

	// Token: 0x0600370B RID: 14091 RVA: 0x002C6990 File Offset: 0x002C5990
	internal void ᜀ(bool A_0)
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
		this.\u1712 = A_0;
	}

	// Token: 0x0600370C RID: 14092 RVA: 0x002C69D4 File Offset: 0x002C59D4
	internal float \u1712()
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
		return this.ᜐ;
	}

	// Token: 0x0600370D RID: 14093 RVA: 0x002C6A18 File Offset: 0x002C5A18
	internal void ᜁ(float A_0)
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
		this.ᜐ = A_0;
	}

	// Token: 0x0600370E RID: 14094 RVA: 0x002C6A5C File Offset: 0x002C5A5C
	internal float ᜍ()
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
		return this.ᜑ;
	}

	// Token: 0x0600370F RID: 14095 RVA: 0x002C6AA0 File Offset: 0x002C5AA0
	internal void ᜂ(float A_0)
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
		this.ᜑ = A_0;
	}

	// Token: 0x06003710 RID: 14096 RVA: 0x002C6AE4 File Offset: 0x002C5AE4
	internal PdfBlendMode ᜎ()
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
		return this.\u1713;
	}

	// Token: 0x06003711 RID: 14097 RVA: 0x002C6B28 File Offset: 0x002C5B28
	internal void ᜀ(PdfBlendMode A_0)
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
		this.\u1713 = A_0;
	}

	// Token: 0x06003712 RID: 14098 RVA: 0x002C6B6C File Offset: 0x002C5B6C
	public PdfCanvas \u171E()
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

	// Token: 0x06003713 RID: 14099 RVA: 0x002C6BB0 File Offset: 0x002C5BB0
	public Graphics \u1716()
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

	// Token: 0x06003714 RID: 14100 RVA: 0x002C6BF4 File Offset: 0x002C5BF4
	private RectangleF ᜌ()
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
		return RectangleF.Empty;
	}

	// Token: 0x06003715 RID: 14101 RVA: 0x002C6C34 File Offset: 0x002C5C34
	public Matrix \u171C()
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
		return this.\u1716().Transform;
	}

	// Token: 0x06003716 RID: 14102 RVA: 0x002C6C7C File Offset: 0x002C5C7C
	public void ᜁ(Matrix A_0)
	{
		int num = 14;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.ᜁ();
		this.\u1716().Transform = A_0;
		spr᱄ spr᱄ = spr\u1C3A.ᜀ(A_0, this.\u1718());
		this.\u171E().ᜄ(PdfNamedAction.b("\ud88bﲍ\uf18fﲑ\ue793\uf095\uf797\ue899\uf19b뺝킟킡쮣횥춧\ud8a9\ud8ab\ud7ad", num));
		this.ᜇ();
		this.\u171E().ᜁ(spr᱄);
	}

	// Token: 0x06003717 RID: 14103 RVA: 0x002C6D0C File Offset: 0x002C5D0C
	public float \u1718()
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
		return this.\u1716().PageScale;
	}

	// Token: 0x06003718 RID: 14104 RVA: 0x002C6D54 File Offset: 0x002C5D54
	public void ᜀ(float A_0)
	{
		int num = 18;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		this.\u1716().PageScale = A_0;
		this.\u171E().ᜄ(PdfNamedAction.b("삏\uf391\uf393\uf395쮗蓮ﶛ\uf29d얟芡풣풥잧\udaa9즫\udcad쒯쮱", num));
		this.ᜇ();
		this.\u171E().ScaleTransform(A_0, A_0);
	}

	// Token: 0x06003719 RID: 14105 RVA: 0x002C6DD0 File Offset: 0x002C5DD0
	public GraphicsUnit ᜐ()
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
		return this.\u1716().PageUnit;
	}

	// Token: 0x0600371A RID: 14106 RVA: 0x002C6E18 File Offset: 0x002C5E18
	public void ᜁ(GraphicsUnit A_0)
	{
		int num = 1;
		float num2;
		float num3;
		for (;;)
		{
			this.\u1716().PageUnit = A_0;
			num2 = 1f;
			num3 = 1f;
			int num4 = 0;
			for (;;)
			{
				switch (num4)
				{
				case 0:
					goto IL_0047;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0047;
					default:
						if (false)
						{
						}
						num2 = this.ᜋ().ConvertUnits(num2, this.ᜀ(A_0), PdfGraphicsUnit.Pixel);
						num3 = this.ᜊ().ConvertUnits(num3, this.ᜀ(A_0), PdfGraphicsUnit.Pixel);
						if (true)
						{
						}
						num4 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_00AE;
				}
				break;
				IL_0047:
				if (A_0 == GraphicsUnit.Display)
				{
					goto IL_00B0;
				}
				num4 = 1;
			}
		}
		IL_00AE:
		IL_00B0:
		this.\u171E().ᜄ(PdfNamedAction.b("⽾\ue080\ue482\ue084튆\ue788\ue28a歷꾎\ue190\ue192杖\ue796ﲘ\ue99a\ue99c\ue69e", num));
		this.\u171E().ScaleTransform(num2, num3);
	}

	// Token: 0x0600371B RID: 14107 RVA: 0x002C6EFC File Offset: 0x002C5EFC
	private PdfUnitConvertor ᜋ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0075;
			case 2:
				this.ᜆ = new PdfUnitConvertor(this.\u1716());
				num = 0;
				continue;
			}
			IL_0026:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0026;
			default:
				if (false)
				{
				}
				if (this.ᜆ != null)
				{
					goto IL_0077;
				}
				num = 2;
				break;
			}
		}
		IL_0075:
		IL_0077:
		return this.ᜆ;
	}

	// Token: 0x0600371C RID: 14108 RVA: 0x002C6F88 File Offset: 0x002C5F88
	private PdfUnitConvertor ᜊ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜇ = new PdfUnitConvertor(this.\u1716());
				num = 2;
				continue;
			case 2:
				goto IL_006D;
			}
			IL_0026:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0026;
			default:
				if (false)
				{
				}
				if (this.ᜇ != null)
				{
					goto IL_006F;
				}
				num = 0;
				break;
			}
		}
		IL_006D:
		IL_006F:
		if (true)
		{
		}
		return this.ᜇ;
	}

	// Token: 0x0600371D RID: 14109 RVA: 0x002C7014 File Offset: 0x002C6014
	public bool ᜑ()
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
		return this.ᜌ;
	}

	// Token: 0x0600371E RID: 14110 RVA: 0x002C7058 File Offset: 0x002C6058
	public void ᜁ(bool A_0)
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
		this.ᜌ = A_0;
	}

	// Token: 0x0600371F RID: 14111 RVA: 0x002C709C File Offset: 0x002C609C
	internal bool ᜟ()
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
		return this.ᜎ;
	}

	// Token: 0x06003720 RID: 14112 RVA: 0x002C70E0 File Offset: 0x002C60E0
	internal List<string> \u171B()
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
		return this.ᜏ;
	}

	// Token: 0x06003721 RID: 14113 RVA: 0x002C7124 File Offset: 0x002C6124
	private spr\u1DE9 ᜉ()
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
		return this.\u1715() as spr\u1DE9;
	}

	// Token: 0x06003722 RID: 14114 RVA: 0x002C716C File Offset: 0x002C616C
	internal object \u1715()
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
		return this.\u1716;
	}

	// Token: 0x06003723 RID: 14115 RVA: 0x002C71B0 File Offset: 0x002C61B0
	internal void ᜀ(object A_0)
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0064;
			case 2:
				this.\u1716 = A_0;
				num = 0;
				continue;
			}
			IL_0026:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0026;
			default:
				if (false)
				{
				}
				if (this.\u1716 == A_0)
				{
					return;
				}
				num = 2;
				break;
			}
		}
		IL_0064:
		if (true)
		{
		}
	}

	// Token: 0x06003724 RID: 14116 RVA: 0x002C722C File Offset: 0x002C622C
	private RectangleF ᜈ()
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
		return this.\u1717;
	}

	// Token: 0x06003725 RID: 14117 RVA: 0x002C7270 File Offset: 0x002C6270
	private void ᜀ(RectangleF A_0)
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
		this.\u1717 = A_0;
	}

	// Token: 0x06003726 RID: 14118 RVA: 0x002C72B4 File Offset: 0x002C62B4
	public spr\u1C3A(PdfCanvas A_0)
	{
		int num = 0;
		this.ᜅ = true;
		this.ᜈ = new Hashtable();
		this.ᜊ = true;
		this.ᜋ = 100L;
		this.ᜏ = new List<string>();
		this.ᜐ = 1f;
		this.ᜑ = 1f;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\u197d\uf27f\ue381\uf483\uee85\ue187\ue989ﾋ", num));
		}
		this.ᜁ = A_0;
	}

	// Token: 0x06003727 RID: 14119 RVA: 0x002C7334 File Offset: 0x002C6334
	public spr\u1C3A(PdfCanvas A_0, long A_1, bool A_2)
		: this(A_0)
	{
		this.ᜋ = A_1;
		this.ᜎ = A_2;
	}

	// Token: 0x06003728 RID: 14120 RVA: 0x002C7358 File Offset: 0x002C6358
	public spr\u1C3A(PdfCanvas A_0, long A_1, bool A_2, List<string> A_3)
		: this(A_0)
	{
		this.ᜋ = A_1;
		this.ᜎ = A_2;
		this.ᜏ = A_3;
	}

	// Token: 0x06003729 RID: 14121 RVA: 0x002C7384 File Offset: 0x002C6384
	public GraphicsContainer \u1719()
	{
		int num = 8;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.ᜁ();
		this.ᜀ();
		this.\u171E().ᜄ(PdfNamedAction.b("쒅\ued87\ued89\ue58b\ue08d\uf78f톑ﮓ\uf895\uec97ﮙ\uf59b\uf09d얟킡", num));
		PdfGraphicsState pdfGraphicsState = this.\u171E().Save();
		GraphicsContainer graphicsContainer = this.\u1716().BeginContainer();
		this.ᜈ[graphicsContainer] = pdfGraphicsState;
		this.ᜊ = true;
		return graphicsContainer;
	}

	// Token: 0x0600372A RID: 14122 RVA: 0x002C741C File Offset: 0x002C641C
	public GraphicsContainer ᜀ(RectangleF A_0, RectangleF A_1, GraphicsUnit A_2)
	{
		int num = 5;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.ᜁ();
		this.ᜀ();
		this.\u171E().ᜄ(PdfNamedAction.b("솂\ue084\ue086\ue088\ue58a\uea8c첎ﺐﶒ\ue194\uf696\uf098\uf59a\uf89c\ued9e", num));
		PdfGraphicsState pdfGraphicsState = this.\u171E().Save();
		GraphicsContainer graphicsContainer = this.\u1716().BeginContainer(A_0, A_1, A_2);
		this.ᜈ[graphicsContainer] = pdfGraphicsState;
		return graphicsContainer;
	}

	// Token: 0x0600372B RID: 14123 RVA: 0x002C74B0 File Offset: 0x002C64B0
	public void ᜀ(Color A_0)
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
		{
			if (false)
			{
			}
			this.\u1716().Clear(A_0);
			Brush brush = new SolidBrush(A_0);
			try
			{
				RectangleF[] array = new RectangleF[] { this.\u1716().ClipBounds };
				this.ᜀ(brush, array);
			}
			finally
			{
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 1:
						((IDisposable)brush).Dispose();
						num = 2;
						continue;
					case 2:
						goto IL_00A4;
					}
					if (brush == null)
					{
						break;
					}
					num = 1;
				}
				IL_00A4:;
			}
			break;
		}
		}
	}

	// Token: 0x0600372C RID: 14124 RVA: 0x002C7574 File Offset: 0x002C6574
	public void ᜁ(Pen A_0, RectangleF A_1, float A_2, float A_3)
	{
		int num = 2;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\uf07f\ue781\uea83", num));
			}
		}
		this.ᜃ();
		PdfPen pdfPen = this.ᜀ(A_0);
		this.\u171E().DrawArc(pdfPen, A_1, A_2, A_3);
	}

	// Token: 0x0600372D RID: 14125 RVA: 0x002C75F0 File Offset: 0x002C65F0
	public void ᜂ(Pen A_0, PointF[] A_1)
	{
		int num = 10;
		switch (0)
		{
		default:
		{
			int num2 = 9;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0155;
				case 1:
					goto IL_005D;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_005D;
					default:
					{
						if (false)
						{
						}
						int num3;
						int num4;
						if (num3 + num4 > A_1.Length)
						{
							num2 = 7;
							continue;
						}
						PointF pointF = A_1[num3];
						num3++;
						PointF pointF2 = A_1[num3];
						num3++;
						PointF pointF3 = A_1[num3];
						num3++;
						PdfPen pdfPen;
						PointF pointF4;
						this.\u171E().DrawBezier(pdfPen, pointF4, pointF, pointF2, pointF3);
						pointF4 = pointF3;
						num2 = 4;
						continue;
					}
					}
					break;
				case 3:
				{
					if (A_1.Length < 4)
					{
						num2 = 0;
						continue;
					}
					this.ᜃ();
					PdfPen pdfPen = this.ᜀ(A_0);
					int num4 = 3;
					int num3 = 0;
					PointF pointF4 = A_1[num3];
					num3++;
					if (true)
					{
					}
					num2 = 8;
					continue;
				}
				case 4:
					goto IL_00F6;
				case 5:
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					num2 = 3;
					continue;
				case 6:
					goto IL_00D2;
				case 7:
					return;
				case 8:
					goto IL_00F6;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 5;
				continue;
				IL_00F6:
				num2 = 2;
			}
			IL_005D:
			throw new ArgumentNullException(PdfNamedAction.b("\uf887\uef89\ue28b", num));
			IL_00D2:
			throw new ArgumentNullException(PdfNamedAction.b("\uf887\ue589\ue58b\ue08d\ue48f\ue191", num));
			IL_0155:
			throw new ArgumentException(PdfNamedAction.b("솇\ue489\uef8b\ue18d\ue28f\ue091\uf193\uf595\uec97몙\uef9b\uf79d\uda9f잡蒣즥캧誩춫\udcad슯펱춳", num), PdfNamedAction.b("\uf887\ue589\ue58b\ue08d\ue48f\ue191", num));
		}
		}
	}

	// Token: 0x0600372E RID: 14126 RVA: 0x002C77C8 File Offset: 0x002C67C8
	public void ᜀ(Pen A_0, PointF[] A_1, float A_2, PdfFillMode A_3)
	{
		int num = 1;
		if (A_0 == null)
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
				throw new ArgumentNullException(PdfNamedAction.b("\u0f7e\ue480\ued82", num));
			}
		}
		PdfPen pdfPen = this.ᜀ(A_0);
		this.\u171E().DrawPolygon(pdfPen, A_1);
	}

	// Token: 0x0600372F RID: 14127 RVA: 0x002C783C File Offset: 0x002C683C
	public void ᜀ(Pen A_0, PointF[] A_1, PointF[] A_2, int A_3, int A_4, float A_5)
	{
		GraphicsPath graphicsPath;
		for (;;)
		{
			IL_0034:
			graphicsPath = new GraphicsPath();
			bool flag = this.ᜀ(A_1);
			int num = 3;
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
					switch (num)
					{
					case 0:
						if (true)
						{
						}
						graphicsPath.AddCurve(A_1, A_5);
						num = 2;
						continue;
					case 1:
						goto IL_0078;
					case 2:
						goto IL_008E;
					case 3:
						if (!flag)
						{
							num = 0;
							continue;
						}
						graphicsPath.AddLines(A_1);
						goto IL_0070;
					}
					goto IL_0034;
				}
				IL_0070:
				num = 1;
			}
		}
		IL_0078:
		IL_008E:
		this.ᜀ(A_0, graphicsPath);
		this.ᜀ(A_0, A_1, A_2, false);
	}

	// Token: 0x06003730 RID: 14128 RVA: 0x002C78EC File Offset: 0x002C68EC
	public void ᜀ(Pen A_0, RectangleF A_1)
	{
		int num = 7;
		if (A_0 == null)
		{
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0050;
			}
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue286\ue788", num));
		}
		IL_0050:
		this.ᜃ();
		PdfPen pdfPen = this.ᜀ(A_0);
		this.\u171E().DrawEllipse(pdfPen, A_1);
	}

	// Token: 0x06003731 RID: 14129 RVA: 0x002C7964 File Offset: 0x002C6964
	public void ᜀ(Image A_0, RectangleF A_1, RectangleF A_2, GraphicsUnit A_3)
	{
		int num = 10;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
			{
				PdfImage pdfImage;
				(pdfImage as PdfBitmap).Quality = this.ᜋ;
				num2 = 2;
				continue;
			}
			case 2:
				goto IL_005D;
			case 3:
				if (A_0 is Bitmap)
				{
					num2 = 0;
					continue;
				}
				goto IL_00A2;
			case 4:
				goto IL_0042;
			}
			if (A_0 == null)
			{
				num2 = 4;
			}
			else
			{
				this.ᜃ();
				PdfImage pdfImage = PdfImage.FromImage(A_0);
				num2 = 3;
			}
		}
		IL_0042:
		throw new ArgumentNullException(PdfNamedAction.b("\ue187\ue789\ued8b\ue98d\uf58f", num));
		IL_005D:
		if (true)
		{
		}
		IL_00A2:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_005D;
		default:
		{
			if (false)
			{
			}
			PdfImage pdfImage;
			this.\u171E().DrawImage(pdfImage, A_1);
			return;
		}
		}
	}

	// Token: 0x06003732 RID: 14130 RVA: 0x002C7A3C File Offset: 0x002C6A3C
	public void ᜀ(Image A_0, PointF[] A_1, RectangleF A_2, GraphicsUnit A_3)
	{
		int num = 11;
		if (true)
		{
		}
		switch (0)
		{
		default:
		{
			int num2 = 2;
			PdfImage pdfImage;
			RectangleF rectangleF;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0064;
				case 1:
					(pdfImage as PdfBitmap).Quality = this.ᜋ;
					goto IL_0175;
				case 3:
					num2 = 4;
					continue;
				case 4:
				{
					if (A_1.Length > 3)
					{
						num2 = 8;
						continue;
					}
					this.ᜃ();
					float num3 = Math.Min(A_1[0].X, A_1[2].X);
					float y = A_1[0].Y;
					float num4 = A_1[1].X - A_1[0].X;
					float num5 = A_1[2].Y - A_1[0].Y;
					rectangleF = new RectangleF(num3, y, num4, num5);
					pdfImage = PdfImage.FromImage(A_0);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0175;
					default:
						if (false)
						{
						}
						num2 = 7;
						continue;
					}
					break;
				}
				case 5:
					goto IL_0181;
				case 6:
					if (A_1.Length >= 0)
					{
						num2 = 3;
						continue;
					}
					goto IL_01A3;
				case 7:
					if (A_0 is Bitmap)
					{
						num2 = 1;
						continue;
					}
					goto IL_01C6;
				case 8:
					goto IL_014D;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
				IL_0175:
				num2 = 5;
			}
			IL_0064:
			throw new ArgumentNullException(PdfNamedAction.b("\ue088\ue68a\uec8c\ue88e\uf490", num));
			IL_014D:
			goto IL_01A3;
			IL_0181:
			goto IL_01C6;
			IL_01A3:
			throw new ArgumentOutOfRangeException(PdfNamedAction.b("麗\ue48a\ue48c\ue18e\ue590\ue092", num), A_1, PdfNamedAction.b("\udf88\uea8a\ue18c搜\uf490뎒\uf694\uf696\uf798뮚\uf39c\uf09e햠莢잤슦覨잪좬\udcae슰鎲薴鞶\ud8b8햺\ud9bc龾ꛀ뇂ꃄꛆ뷈껊뿌\uefce\ue2d0", num));
			IL_01C6:
			this.\u171E().DrawImage(pdfImage, rectangleF);
			return;
		}
		}
	}

	// Token: 0x06003733 RID: 14131 RVA: 0x002C7C20 File Offset: 0x002C6C20
	public void ᜀ(Image A_0, Brush A_1, RectangleF A_2, RectangleF A_3, uint A_4)
	{
		int num = 12;
		switch (0)
		{
		default:
		{
			PdfBitmap pdfBitmap;
			for (;;)
			{
				this.\u171E().ᜄ(PdfNamedAction.b("캉ﺋ\uef8d\ue78f\udb91煉\uf795ﾗﾙ", num));
				this.ᜃ();
				this.ᜀ(A_1);
				pdfBitmap = null;
				int num2 = 22;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						if (A_0 != null)
						{
							num2 = 12;
							continue;
						}
						return;
					case 1:
						pdfBitmap = (PdfBitmap)PdfImage.FromImage(A_0);
						pdfBitmap.Quality = this.ᜋ;
						num2 = 16;
						continue;
					case 2:
						if (A_4 != 15728673U)
						{
							num2 = 20;
							continue;
						}
						goto IL_019A;
					case 3:
						num2 = 2;
						continue;
					case 4:
						num2 = 11;
						continue;
					case 5:
						if (A_4 <= 11141161U)
						{
							num2 = 9;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01BA;
						default:
							if (false)
							{
							}
							num2 = 8;
							continue;
						}
						break;
					case 6:
						goto IL_0246;
					case 7:
						if (A_0 != null)
						{
							num2 = 17;
							continue;
						}
						return;
					case 8:
						if (A_4 != 13369376U)
						{
							num2 = 18;
							continue;
						}
						num2 = 10;
						continue;
					case 9:
						num2 = 13;
						continue;
					case 10:
						if (A_0 != null)
						{
							num2 = 23;
							continue;
						}
						return;
					case 11:
						goto IL_022B;
					case 12:
						goto IL_0419;
					case 13:
						if (A_4 != 8913094U)
						{
							num2 = 19;
							continue;
						}
						num2 = 0;
						continue;
					case 14:
						goto IL_022B;
					case 15:
					{
						if (A_0 != null)
						{
							num2 = 6;
							continue;
						}
						PdfBrush pdfBrush = this.ᜀ(A_1);
						this.\u171E().Save();
						this.\u171E().SetTransparency(0.5f);
						this.\u171E().DrawRectangle(pdfBrush, A_2);
						this.\u171E().Restore();
						num2 = 25;
						continue;
					}
					case 16:
						goto IL_032A;
					case 17:
						goto IL_00F2;
					case 18:
						num2 = 21;
						continue;
					case 19:
						num2 = 24;
						continue;
					case 20:
						num2 = 14;
						continue;
					case 21:
						if (A_4 != 15597702U)
						{
							num2 = 3;
							continue;
						}
						num2 = 7;
						continue;
					case 22:
						if (A_0 != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_032A;
					case 23:
						goto IL_0215;
					case 24:
						if (A_4 != 11141161U)
						{
							num2 = 4;
							continue;
						}
						goto IL_012B;
					case 25:
						goto IL_0293;
					}
					break;
					IL_022B:
					num2 = 15;
					continue;
					IL_032A:
					num2 = 5;
				}
			}
			IL_00F2:
			this.\u171E().Save();
			this.\u171E().SetTransparency(0f);
			this.\u171E().DrawImage(pdfBitmap, A_2);
			this.\u171E().Restore();
			return;
			IL_012B:
			PdfBrush pdfBrush2 = this.ᜀ(A_1);
			this.\u171E().Save();
			this.\u171E().SetTransparency(0.1f);
			this.\u171E().DrawRectangle(pdfBrush2, A_2);
			this.\u171E().Restore();
			return;
			IL_019A:
			this.ᜀ(A_1, new RectangleF[] { A_2 });
			return;
			IL_01BA:
			if (true)
			{
			}
			this.\u171E().Save();
			this.\u171E().SetTransparency(1f);
			this.\u171E().DrawImage(pdfBitmap, A_2);
			this.\u171E().Restore();
			return;
			IL_0215:
			this.ᜀ(A_0, A_2, A_3, GraphicsUnit.Pixel);
			return;
			IL_0246:
			goto IL_01BA;
			IL_0293:
			return;
			IL_0419:
			this.\u171E().Save();
			this.\u171E().SetTransparency(1.1f, 1.1f, PdfBlendMode.Multiply);
			this.\u171E().DrawImage(pdfBitmap, A_2);
			this.\u171E().Restore();
			return;
		}
		}
	}

	// Token: 0x06003734 RID: 14132 RVA: 0x002C804C File Offset: 0x002C704C
	internal void ᜀ(Pen A_0, PointF[] A_1, bool A_2)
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
		this.\u1714 = A_2;
		this.ᜀ(A_0, A_1);
		this.\u1714 = false;
	}

	// Token: 0x06003735 RID: 14133 RVA: 0x002C80A0 File Offset: 0x002C70A0
	public void ᜀ(Pen A_0, PointF[] A_1)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 24;
			for (;;)
			{
				LineCap lineCap;
				int num3;
				PdfPen pdfPen;
				float num4;
				PointF pointF2;
				switch (num2)
				{
				case 0:
					goto IL_04C0;
				case 1:
					if (lineCap == LineCap.Round)
					{
						num2 = 2;
						continue;
					}
					goto IL_01E5;
				case 2:
					goto IL_025A;
				case 3:
				{
					bool flag = true;
					num2 = 9;
					continue;
				}
				case 4:
					if (num3 <= 1)
					{
						num2 = 8;
						continue;
					}
					goto IL_027E;
				case 5:
					this.\u171E().DrawLine(pdfPen, A_1[num3 - 1], A_1[0]);
					num2 = 20;
					continue;
				case 6:
					if (num4 == 0f)
					{
						num2 = 23;
						continue;
					}
					num2 = 37;
					continue;
				case 7:
					goto IL_0299;
				case 8:
					num2 = 39;
					continue;
				case 9:
					goto IL_044B;
				case 10:
					if (A_0.CompoundArray.Length != 0)
					{
						num2 = 19;
						continue;
					}
					goto IL_044B;
				case 11:
					if (this.\u1714)
					{
						num2 = 5;
						continue;
					}
					goto IL_033A;
				case 12:
					goto IL_0108;
				case 13:
				{
					if (true)
					{
					}
					bool flag;
					this.ᜀ(A_0, A_1, flag, pdfPen);
					num2 = 35;
					continue;
				}
				case 14:
					num2 = 1;
					continue;
				case 15:
					goto IL_01B8;
				case 16:
				{
					int num5;
					if (num5 >= num3)
					{
						num2 = 29;
						continue;
					}
					PointF pointF = A_1[num5];
					this.\u171E().DrawLine(pdfPen, pointF2, pointF);
					pointF2 = pointF;
					num5++;
					num2 = 33;
					continue;
				}
				case 17:
					goto IL_0108;
				case 18:
					goto IL_0108;
				case 19:
					IL_0255:
					num2 = 22;
					continue;
				case 20:
					goto IL_033A;
				case 21:
					goto IL_01E5;
				case 22:
					if (A_1[0].X == A_1[1].X)
					{
						num2 = 3;
						continue;
					}
					goto IL_044B;
				case 23:
					pdfPen = new PdfPen(PdfBrushes.White);
					num2 = 12;
					continue;
				case 25:
					if (num3 <= 1)
					{
						num2 = 14;
						continue;
					}
					goto IL_025A;
				case 26:
					goto IL_00E3;
				case 27:
				{
					if (A_0.CompoundArray.Length != 0)
					{
						num2 = 13;
						continue;
					}
					int num5 = 1;
					num2 = 26;
					continue;
				}
				case 28:
					this.\u171E().SetTransparency(this.\u1712(), this.ᜍ(), this.ᜎ());
					num2 = 18;
					continue;
				case 29:
					goto IL_01BD;
				case 30:
					num2 = 10;
					continue;
				case 31:
					if (A_1.Length > 1)
					{
						num2 = 30;
						continue;
					}
					goto IL_044B;
				case 32:
					if (A_1 == null)
					{
						num2 = 0;
						continue;
					}
					num3 = A_1.Length;
					num2 = 36;
					continue;
				case 33:
					goto IL_00E3;
				case 34:
					goto IL_00DE;
				case 35:
					goto IL_01BD;
				case 36:
				{
					if (num3 < 2)
					{
						num2 = 15;
						continue;
					}
					this.ᜃ();
					bool flag = false;
					num2 = 31;
					continue;
				}
				case 37:
					if (this.\u171D())
					{
						num2 = 28;
						continue;
					}
					this.\u171E().SetTransparency(num4, num4, PdfBlendMode.Normal);
					num2 = 17;
					continue;
				case 38:
					goto IL_027E;
				case 39:
					if (lineCap == LineCap.Round)
					{
						num2 = 38;
						continue;
					}
					return;
				}
				if (A_0 == null)
				{
					num2 = 34;
					continue;
				}
				num2 = 32;
				continue;
				IL_00E3:
				num2 = 16;
				continue;
				IL_0108:
				pointF2 = A_1[0];
				num2 = 27;
				continue;
				IL_01BD:
				num2 = 11;
				continue;
				IL_01E5:
				lineCap = A_0.StartCap;
				num2 = 4;
				continue;
				IL_033A:
				PdfBrush pdfBrush;
				float num6;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0255;
				default:
					if (false)
					{
					}
					pdfBrush = this.ᜀ(pdfPen);
					num6 = A_0.Width / 2f;
					lineCap = A_0.EndCap;
					num2 = 25;
					continue;
				}
				IL_025A:
				this.ᜀ(lineCap, A_1, num3 - 2, num3 - 1, num6, pdfBrush);
				num2 = 21;
				continue;
				IL_027E:
				this.ᜀ(lineCap, A_1, 0, 1, num6, pdfBrush);
				num2 = 7;
				continue;
				IL_044B:
				pdfPen = this.ᜀ(A_0, out num4);
				num2 = 6;
			}
			IL_00DE:
			throw new ArgumentNullException(PdfNamedAction.b("\uf786\uec88\ue58a", num));
			IL_01B8:
			throw new ArgumentException(PdfNamedAction.b("캆\ue788\ue88a\ue28cﶎ\ue390\uf692\uf694\ue396릘\ue89a\uf49c\ue59e쒠莢쪤솦覨쪪\udfac\uddae킰쪲", num), PdfNamedAction.b("\uf786\ue688\ue28a\ue38cﮎ\ue290", num));
			IL_0299:
			return;
			IL_04C0:
			throw new ArgumentNullException(PdfNamedAction.b("\uf786\ue688\ue28a\ue38cﮎ\ue290", num));
		}
		}
	}

	// Token: 0x06003736 RID: 14134 RVA: 0x002C85D4 File Offset: 0x002C75D4
	private void ᜀ(Pen A_0, PointF[] A_1, bool A_2, PdfPen A_3)
	{
		for (;;)
		{
			float num = 0f;
			int num2 = 0;
			int num3 = 10;
			for (;;)
			{
				float width;
				switch (num3)
				{
				case 0:
					goto IL_0078;
				case 1:
					goto IL_017B;
				case 2:
					num += (A_0.CompoundArray[num2 + 2] - A_0.CompoundArray[num2 + 1]) * width + A_3.Width;
					num3 = 1;
					continue;
				case 3:
					goto IL_00ED;
				case 4:
					goto IL_0111;
				case 5:
					this.\u171E().DrawLine(A_3, A_1[0].X, A_1[0].Y + num, A_1[1].X, A_1[1].Y + num);
					num3 = 9;
					continue;
				case 6:
					goto IL_00F8;
				case 7:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00F8;
					default:
						if (false)
						{
						}
						if (!A_2)
						{
							num3 = 5;
							continue;
						}
						this.\u171E().DrawLine(A_3, A_1[0].X + num, A_1[0].Y, A_1[1].X + num, A_1[1].Y);
						num3 = 0;
						continue;
					}
					break;
				case 8:
					if (num2 + 1 < A_0.CompoundArray.Length - 1)
					{
						num3 = 2;
						continue;
					}
					goto IL_017B;
				case 9:
					goto IL_0078;
				case 10:
					goto IL_00ED;
				}
				break;
				IL_0078:
				num3 = 8;
				continue;
				IL_00ED:
				num3 = 6;
				continue;
				IL_00F8:
				if (num2 >= A_0.CompoundArray.Length)
				{
					num3 = 4;
					continue;
				}
				width = A_0.Width;
				A_3.Width = (A_0.CompoundArray[num2 + 1] - A_0.CompoundArray[num2]) * width;
				num3 = 7;
				continue;
				IL_017B:
				num2 += 2;
				num3 = 3;
			}
		}
		IL_0111:
		if (true)
		{
		}
	}

	// Token: 0x06003737 RID: 14135 RVA: 0x002C87CC File Offset: 0x002C77CC
	private PdfPen ᜀ(Pen A_0, out float A_1)
	{
		switch (0)
		{
		default:
		{
			PdfPen pdfPen;
			for (;;)
			{
				pdfPen = null;
				int num = 2;
				for (;;)
				{
					float num2;
					PdfBrush pdfBrush;
					PdfSolidBrush pdfSolidBrush;
					PdfRGBColor color;
					switch (num)
					{
					case 0:
						goto IL_0141;
					case 1:
						goto IL_00B9;
					case 2:
						try
						{
							pdfPen = new PdfPen(A_0.Color);
							goto IL_009C;
						}
						catch (ArgumentException)
						{
							pdfPen = new PdfPen(Color.Empty);
							goto IL_009C;
						}
						goto IL_01E1;
						IL_009C:
						pdfPen.DashStyle = spr\u1C3A.ᜀ(A_0.DashStyle);
						num = 1;
						continue;
					case 3:
						goto IL_01E1;
					case 4:
						try
						{
							A_1 = (float)A_0.Color.A / 255f;
							goto IL_0111;
						}
						catch (ArgumentException)
						{
							A_1 = 0f;
							goto IL_0111;
						}
						goto IL_023C;
						IL_0111:
						num = 10;
						continue;
					case 5:
						if (true)
						{
						}
						pdfBrush = this.ᜀ(A_0.Brush, out num2);
						pdfSolidBrush = pdfBrush as PdfSolidBrush;
						num = 13;
						continue;
					case 6:
						goto IL_015C;
					case 7:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B9;
						default:
							if (false)
							{
							}
							if (pdfSolidBrush == null)
							{
								num = 0;
								continue;
							}
							return pdfPen;
						}
						break;
					case 8:
						goto IL_023C;
					case 9:
						return pdfPen;
					case 10:
						if (A_0.Brush != null)
						{
							num = 5;
							continue;
						}
						return pdfPen;
					case 11:
						goto IL_00D5;
					case 12:
						if (color.A == 0)
						{
							num = 11;
							continue;
						}
						goto IL_0141;
					case 13:
						if (pdfSolidBrush != null)
						{
							num = 3;
							continue;
						}
						goto IL_00D5;
					}
					break;
					IL_00B9:
					if (pdfPen.DashStyle != PdfDashStyle.Solid)
					{
						num = 8;
						continue;
					}
					goto IL_015C;
					IL_00D5:
					num = 7;
					continue;
					IL_0141:
					pdfPen.Brush = pdfBrush;
					A_1 = num2;
					num = 9;
					continue;
					IL_015C:
					pdfPen.LineCap = spr\u1C3A.ᜀ(A_0.StartCap);
					pdfPen.LineCap = spr\u1C3A.ᜀ(A_0.EndCap);
					pdfPen.LineJoin = spr\u1C3A.ᜀ(A_0.LineJoin);
					pdfPen.MiterLimit = A_0.MiterLimit;
					pdfPen.Width = A_0.Width;
					num = 4;
					continue;
					IL_01E1:
					color = pdfSolidBrush.Color;
					num = 12;
					continue;
					IL_023C:
					pdfPen.DashOffset = A_0.DashOffset;
					pdfPen.DashPattern = A_0.DashPattern;
					num = 6;
				}
			}
			return pdfPen;
		}
		}
	}

	// Token: 0x06003738 RID: 14136 RVA: 0x002C8A5C File Offset: 0x002C7A5C
	public void ᜀ(Pen A_0, GraphicsPath A_1)
	{
		int num = 13;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_003E;
			case 2:
				goto IL_006F;
			case 3:
				if (A_1 == null)
				{
					if (true)
					{
					}
					num2 = 2;
					continue;
				}
				goto IL_0085;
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
		IL_003E:
		throw new ArgumentNullException(PdfNamedAction.b("ﮊ\ue88c\ue18e", num));
		IL_006F:
		throw new ArgumentNullException(PdfNamedAction.b("ﮊ\uec8cﮎ戀", num));
		IL_0085:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_006F;
		default:
		{
			if (false)
			{
			}
			this.ᜃ();
			PdfPen pdfPen = this.ᜀ(A_0);
			PdfPath pdfPath = new PdfPath(A_1.PathPoints, A_1.PathTypes);
			this.\u171E().DrawPath(pdfPen, pdfPath);
			return;
		}
		}
	}

	// Token: 0x06003739 RID: 14137 RVA: 0x002C8B38 File Offset: 0x002C7B38
	public void ᜁ(Pen A_0, PointF[] A_1)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_1 == null)
				{
					num2 = 1;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_009B;
				}
				break;
			case 1:
				goto IL_006F;
			case 2:
				goto IL_003E;
			}
			IL_0033:
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			if (true)
			{
			}
			num2 = 0;
			continue;
			goto IL_0033;
		}
		IL_003E:
		throw new ArgumentNullException(PdfNamedAction.b("\uf281\ue183\ue885", num));
		IL_006F:
		throw new ArgumentNullException(PdfNamedAction.b("\uf281\ueb83\uef85\ue687ﺉﾋ", num));
		IL_009B:
		if (false)
		{
		}
		this.ᜃ();
		PdfPen pdfPen = this.ᜀ(A_0);
		this.\u171E().DrawPolygon(pdfPen, A_1);
	}

	// Token: 0x0600373A RID: 14138 RVA: 0x002C8C04 File Offset: 0x002C7C04
	public void ᜀ(Pen A_0, RectangleF A_1, float A_2, float A_3)
	{
		int num = 18;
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
			if (A_0 != null)
			{
				this.ᜃ();
				PdfPen pdfPen = this.ᜀ(A_0);
				this.\u171E().DrawPie(pdfPen, A_1, A_2, A_3);
				return;
			}
			break;
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue08f\uf791望", num));
	}

	// Token: 0x0600373B RID: 14139 RVA: 0x002C8C80 File Offset: 0x002C7C80
	public void ᜀ(Pen A_0, RectangleF[] A_1)
	{
		int num = 18;
		int num2 = 3;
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
					goto IL_011E;
				case 1:
					goto IL_006D;
				case 2:
					goto IL_00CA;
				case 4:
				{
					if (A_1 == null)
					{
						num2 = 6;
						continue;
					}
					this.ᜃ();
					PdfPen pdfPen = this.ᜀ(A_0);
					int num3 = 0;
					num2 = 0;
					continue;
				}
				case 5:
				{
					int num3;
					if (num3 >= A_1.Length)
					{
						num2 = 7;
						continue;
					}
					if (true)
					{
					}
					RectangleF rectangleF = A_1[num3];
					PdfPen pdfPen;
					this.\u171E().DrawRectangle(pdfPen, rectangleF);
					num3++;
					num2 = 2;
					continue;
				}
				case 6:
					goto IL_0101;
				case 7:
					return;
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 4;
				continue;
			}
			IL_00CA:
			num2 = 5;
			continue;
			IL_011E:
			goto IL_00CA;
		}
		IL_006D:
		throw new ArgumentNullException(PdfNamedAction.b("\ue08f\uf791望", num));
		IL_0101:
		throw new ArgumentNullException(PdfNamedAction.b("\ue28f\uf791\uf793\ue295\ueb97", num));
	}

	// Token: 0x0600373C RID: 14140 RVA: 0x002C8DB0 File Offset: 0x002C7DB0
	public void ᜀ(string A_0, Font A_1, Brush A_2, RectangleF A_3)
	{
		int num = 16;
		switch (0)
		{
		default:
		{
			int num2 = 16;
			PdfBrush pdfBrush;
			PdfFontBase pdfFontBase;
			PdfStringFormat pdfStringFormat;
			SizeF sizeF;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_3.Height == 0f)
					{
						num2 = 14;
						continue;
					}
					goto IL_03B2;
				case 1:
					num2 = 2;
					continue;
				case 2:
					if (A_3.Height == 0f)
					{
						num2 = 17;
						continue;
					}
					goto IL_030D;
				case 3:
					if (A_3.Height == 0f)
					{
						num2 = 4;
						continue;
					}
					goto IL_0163;
				case 4:
					goto IL_012B;
				case 5:
					goto IL_02A2;
				case 6:
					if (A_2 == null)
					{
						num2 = 20;
						continue;
					}
					this.ᜃ();
					pdfBrush = this.ᜀ(A_2);
					pdfFontBase = null;
					num2 = 11;
					continue;
				case 7:
					if (A_3.Width == 0f)
					{
						num2 = 8;
						continue;
					}
					goto IL_0163;
				case 8:
					num2 = 3;
					continue;
				case 9:
				{
					pdfStringFormat = new PdfStringFormat();
					float num3;
					pdfStringFormat.HorizontalScalingFactor = num3 * 100f;
					A_3.Width /= num3;
					num2 = 15;
					continue;
				}
				case 10:
					IL_0336:
					A_3.Height = (float)A_1.Height;
					num2 = 13;
					continue;
				case 11:
				{
					try
					{
						pdfFontBase = this.ᜀ(A_0, A_1);
						goto IL_02A7;
					}
					catch (Exception)
					{
						string text = this.ᜀ(A_1);
						pdfFontBase = new PdfTrueTypeFont(text, A_1.Size, (PdfFontStyle)A_1.Style);
						goto IL_02A7;
					}
					goto IL_036A;
					IL_02A7:
					float num3 = this.ᜀ(A_0, pdfFontBase, A_3, out sizeF, null);
					num2 = 22;
					continue;
				}
				case 12:
					if (A_1 == null)
					{
						num2 = 5;
						continue;
					}
					num2 = 6;
					continue;
				case 13:
					goto IL_015E;
				case 14:
					A_3.Height = (float)A_1.Height;
					num2 = 19;
					continue;
				case 15:
					if (A_3.Width == 0f)
					{
						num2 = 1;
						continue;
					}
					goto IL_030D;
				case 17:
					if (true)
					{
					}
					goto IL_036A;
				case 18:
					goto IL_0094;
				case 19:
					goto IL_024A;
				case 20:
					goto IL_0100;
				case 21:
					if (A_3.Height == 0f)
					{
						num2 = 10;
						continue;
					}
					goto IL_0099;
				case 22:
				{
					float num3;
					if (num3 != 1f)
					{
						num2 = 9;
						continue;
					}
					num2 = 7;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 18;
					continue;
				}
				num2 = 12;
				continue;
				IL_0163:
				num2 = 0;
				continue;
				IL_030D:
				num2 = 21;
				continue;
				IL_036A:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0336;
				default:
					goto IL_0380;
				}
			}
			IL_0094:
			throw new ArgumentNullException(PdfNamedAction.b("揄\uf58f\uea91\ue093", num));
			IL_0099:
			this.\u171E().DrawString(A_0, pdfFontBase, pdfBrush, A_3, pdfStringFormat);
			return;
			IL_0100:
			throw new ArgumentNullException(PdfNamedAction.b("\uec8d\ue28f\ue791\ue793ﺕ", num));
			IL_012B:
			PointF pointF = this.ᜀ(A_3.Location, A_3.Size, sizeF, new PdfStringFormat());
			this.\u171E().DrawString(A_0, pdfFontBase, pdfBrush, pointF);
			return;
			IL_015E:
			goto IL_0099;
			IL_024A:
			goto IL_03B2;
			IL_02A2:
			throw new ArgumentNullException(PdfNamedAction.b("\ue88dﾏﲑ\ue093", num));
			IL_0380:
			if (false)
			{
			}
			PointF pointF2 = this.ᜀ(A_3.Location, A_3.Size, sizeF, pdfStringFormat);
			this.\u171E().DrawString(A_0, pdfFontBase, pdfBrush, pointF2, pdfStringFormat);
			return;
			IL_03B2:
			this.\u171E().DrawString(A_0, pdfFontBase, pdfBrush, A_3);
			return;
		}
		}
	}

	// Token: 0x0600373D RID: 14141 RVA: 0x002C9190 File Offset: 0x002C8190
	public void ᜀ(string A_0, Font A_1, Brush A_2, RectangleF A_3, StringFormat A_4)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 22;
			PdfBrush pdfBrush;
			PdfStringFormat pdfStringFormat;
			PdfFontBase pdfFontBase;
			SizeF size;
			for (;;)
			{
				bool flag;
				float num3;
				bool flag2;
				StringFormatFlags stringFormatFlags;
				switch (num2)
				{
				case 0:
					if (A_3.Width > 0f)
					{
						num2 = 31;
						continue;
					}
					return;
				case 1:
					goto IL_060C;
				case 2:
				{
					if (A_4 == null)
					{
						num2 = 9;
						continue;
					}
					this.ᜃ();
					pdfBrush = this.ᜀ(A_2);
					pdfStringFormat = this.ᜀ(A_4);
					pdfFontBase = null;
					string name = A_1.Name;
					num2 = 47;
					continue;
				}
				case 3:
					goto IL_0102;
				case 4:
					goto IL_04A2;
				case 5:
					if (A_2 == null)
					{
						num2 = 12;
						continue;
					}
					if (true)
					{
					}
					num2 = 2;
					continue;
				case 6:
					goto IL_0567;
				case 7:
					flag = false;
					goto IL_064E;
				case 8:
					if (A_3.Width > pdfFontBase.MeasureString(A_0, pdfStringFormat).Width)
					{
						num2 = 18;
						continue;
					}
					goto IL_0687;
				case 9:
					goto IL_0392;
				case 10:
					flag = false;
					goto IL_064E;
				case 11:
					goto IL_0547;
				case 12:
					goto IL_0515;
				case 13:
					if (A_4.Alignment == StringAlignment.Near)
					{
						num2 = 40;
						continue;
					}
					num2 = 10;
					continue;
				case 14:
					if (num3 != 1f)
					{
						num2 = 39;
						continue;
					}
					goto IL_0567;
				case 15:
					if (A_1 == null)
					{
						num2 = 11;
						continue;
					}
					goto IL_04F7;
				case 16:
				{
					string name;
					if (this.ᜏ.Contains(name))
					{
						num2 = 29;
						continue;
					}
					goto IL_04C6;
				}
				case 17:
					A_3.Width = size.Width;
					num2 = 43;
					continue;
				case 18:
					num2 = 30;
					continue;
				case 19:
				{
					string name;
					if (name.Trim().Length > 0)
					{
						num2 = 26;
						continue;
					}
					goto IL_04C6;
				}
				case 20:
					A_3.Height = size.Height;
					num2 = 1;
					continue;
				case 21:
					if (A_3.Width == 0f)
					{
						goto IL_06A4;
					}
					goto IL_04A2;
				case 23:
					if (A_3.Height == 0f)
					{
						num2 = 20;
						continue;
					}
					goto IL_060C;
				case 24:
					num2 = 34;
					continue;
				case 25:
				{
					char[] array = spr\u1D58.ᜄ;
					spr\u1D58.ᜀ(A_0, array);
					float width = pdfFontBase.MeasureString(A_0, pdfStringFormat).Width;
					float num4 = A_3.Width - width;
					float num5 = num4 / (float)A_0.Length;
					pdfStringFormat.CharacterSpacing = num5;
					num2 = 32;
					continue;
				}
				case 26:
					num2 = 16;
					continue;
				case 27:
					pdfStringFormat = new PdfStringFormat();
					num2 = 35;
					continue;
				case 28:
					if (flag2)
					{
						num2 = 46;
						continue;
					}
					goto IL_03C5;
				case 29:
					try
					{
						string text = this.ᜀ(A_1);
						pdfFontBase = new PdfTrueTypeFont(text, A_1.Size, (PdfFontStyle)A_1.Style);
						goto IL_02FB;
					}
					catch
					{
						pdfFontBase = this.ᜀ(A_0, A_1);
						goto IL_02FB;
					}
					goto IL_03C5;
				case 30:
					if (A_0.Split(null).Length > 1)
					{
						num2 = 25;
						continue;
					}
					goto IL_0687;
				case 31:
					this.\u171E().DrawString(A_0, pdfFontBase, pdfBrush, A_3, pdfStringFormat);
					num2 = 33;
					continue;
				case 32:
					goto IL_0687;
				case 33:
					goto IL_02F6;
				case 34:
					if (A_3.Height != 0f)
					{
						num2 = 4;
						continue;
					}
					goto IL_01AA;
				case 35:
					goto IL_05ED;
				case 36:
					num2 = 44;
					continue;
				case 37:
					num2 = 19;
					continue;
				case 38:
					if (pdfStringFormat == null)
					{
						num2 = 27;
						continue;
					}
					goto IL_05ED;
				case 39:
					num2 = 38;
					continue;
				case 40:
					num2 = 48;
					continue;
				case 41:
					if (A_3.Width == 0f)
					{
						num2 = 17;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_06A4;
					default:
						if (false)
						{
						}
						num2 = 23;
						continue;
					}
					break;
				case 42:
					if ((A_4.FormatFlags & stringFormatFlags) == stringFormatFlags)
					{
						num2 = 36;
						continue;
					}
					goto IL_0465;
				case 43:
					goto IL_060C;
				case 44:
					if (A_4.Trimming == StringTrimming.None)
					{
						num2 = 45;
						continue;
					}
					goto IL_0465;
				case 45:
					num2 = 13;
					continue;
				case 46:
					goto IL_04C1;
				case 47:
					if (this.ᜏ.Count > 0)
					{
						num2 = 37;
						continue;
					}
					goto IL_04C6;
				case 48:
					flag = A_4.LineAlignment == StringAlignment.Near;
					goto IL_064E;
				}
				if (A_0 == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 15;
				continue;
				IL_02FB:
				size = A_3.Size;
				num3 = 1f;
				num3 = this.ᜀ(A_0, pdfFontBase, A_3, out size, pdfStringFormat);
				num2 = 14;
				continue;
				try
				{
					IL_04C6:
					pdfFontBase = this.ᜀ(A_0, A_1);
					goto IL_02FB;
				}
				catch (Exception)
				{
					string text2 = this.ᜀ(A_1);
					pdfFontBase = new PdfTrueTypeFont(text2, A_1.Size, (PdfFontStyle)A_1.Style);
					goto IL_02FB;
				}
				goto IL_04F7;
				IL_03C5:
				A_3.Width /= num3;
				num2 = 41;
				continue;
				IL_0465:
				num2 = 7;
				continue;
				IL_04A2:
				num2 = 28;
				continue;
				IL_04F7:
				num2 = 5;
				continue;
				IL_0567:
				stringFormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
				num2 = 42;
				continue;
				IL_05ED:
				pdfStringFormat.HorizontalScalingFactor = num3 * 100f;
				num2 = 6;
				continue;
				IL_060C:
				num2 = 0;
				continue;
				IL_064E:
				flag2 = flag;
				num2 = 8;
				continue;
				IL_0687:
				num2 = 21;
				continue;
				IL_06A4:
				num2 = 24;
			}
			IL_0102:
			throw new ArgumentNullException(PdfNamedAction.b("\uf386\uec88\uf38a歷", num));
			IL_01AA:
			PointF pointF = this.ᜀ(A_3.Location, A_3.Size, size, pdfStringFormat);
			this.\u171E().DrawString(A_0, pdfFontBase, pdfBrush, pointF, pdfStringFormat);
			return;
			IL_02F6:
			return;
			IL_0392:
			throw new ArgumentNullException(PdfNamedAction.b("\ue186\ue688力\ue08c\uee8e\ue590", num));
			IL_04C1:
			goto IL_01AA;
			IL_0515:
			throw new ArgumentNullException(PdfNamedAction.b("\ue586ﮈﺊﺌ\ue78e", num));
			IL_0547:
			throw new ArgumentNullException(PdfNamedAction.b("\ue186\ue688\ue58a歷", num));
		}
		}
	}

	// Token: 0x0600373E RID: 14142 RVA: 0x002C9870 File Offset: 0x002C8870
	public void ᜀ(string A_0, Font A_1, Brush A_2, RectangleF A_3, StringFormat A_4, float A_5)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 37;
			PdfFontBase pdfFontBase;
			PdfBrush pdfBrush;
			PointF pointF2;
			for (;;)
			{
				bool flag;
				float num3;
				PointF pointF;
				PdfStringFormat pdfStringFormat;
				SizeF size;
				StringFormatFlags stringFormatFlags;
				bool flag2;
				switch (num2)
				{
				case 0:
					if (!flag)
					{
						A_3.Width /= num3;
						num2 = 48;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_041E;
					default:
						if (false)
						{
						}
						num2 = 38;
						continue;
					}
					break;
				case 1:
					if (A_3.Width == 0f)
					{
						num2 = 9;
						continue;
					}
					goto IL_0614;
				case 2:
					if (A_4.Alignment == StringAlignment.Near)
					{
						num2 = 45;
						continue;
					}
					num2 = 30;
					continue;
				case 3:
					this.\u171E().Save();
					this.\u171E().TranslateTransform(pointF.X, pointF.Y);
					this.\u171E().RotateTransform(A_5);
					this.\u171E().DrawString(A_0, pdfFontBase, pdfBrush, PointF.Empty);
					this.\u171E().Restore();
					num2 = 10;
					continue;
				case 4:
					if (A_3.Width > 0f)
					{
						num2 = 3;
						continue;
					}
					return;
				case 5:
				{
					char[] array = spr\u1D58.ᜄ;
					spr\u1D58.ᜀ(A_0, array);
					float width = pdfFontBase.MeasureString(A_0, pdfStringFormat).Width;
					float num4 = A_3.Width - width;
					float num5 = num4 / (float)A_0.Length;
					pdfStringFormat.CharacterSpacing = num5;
					num2 = 39;
					continue;
				}
				case 6:
					if (A_4.Trimming == StringTrimming.None)
					{
						num2 = 24;
						continue;
					}
					goto IL_037A;
				case 7:
					goto IL_05DF;
				case 8:
					goto IL_012F;
				case 9:
					num2 = 47;
					continue;
				case 10:
					return;
				case 11:
					A_3.Width = size.Width;
					num2 = 49;
					continue;
				case 12:
					num2 = 27;
					continue;
				case 13:
					try
					{
						pdfFontBase = this.ᜀ(A_0, A_1);
						goto IL_01DE;
					}
					catch (Exception)
					{
						string text = this.ᜀ(A_1);
						pdfFontBase = new PdfTrueTypeFont(text, A_1.Size, (PdfFontStyle)A_1.Style);
						goto IL_01DE;
					}
					goto IL_032F;
					IL_01DE:
					size = A_3.Size;
					num3 = 1f;
					num3 = this.ᜀ(A_0, pdfFontBase, A_3, out size, pdfStringFormat);
					num2 = 19;
					continue;
				case 14:
					goto IL_010E;
				case 15:
					goto IL_035B;
				case 16:
					if ((A_4.FormatFlags & stringFormatFlags) == stringFormatFlags)
					{
						num2 = 28;
						continue;
					}
					goto IL_037A;
				case 17:
					num2 = 34;
					continue;
				case 18:
					if (A_0.Split(null).Length > 1)
					{
						num2 = 5;
						continue;
					}
					goto IL_01B0;
				case 19:
					if (num3 != 1f)
					{
						num2 = 12;
						continue;
					}
					goto IL_0417;
				case 20:
					flag2 = false;
					goto IL_03B5;
				case 21:
					if (A_1 == null)
					{
						num2 = 7;
						continue;
					}
					num2 = 32;
					continue;
				case 22:
					A_5 = 180f + A_5;
					num2 = 35;
					continue;
				case 23:
					goto IL_0417;
				case 24:
					num2 = 2;
					continue;
				case 25:
					A_3.Height = size.Height;
					num2 = 41;
					continue;
				case 26:
					if (A_4 == null)
					{
						num2 = 8;
						continue;
					}
					this.ᜃ();
					pdfBrush = this.ᜀ(A_2);
					pdfStringFormat = this.ᜀ(A_4);
					pdfFontBase = null;
					num2 = 13;
					continue;
				case 27:
					if (pdfStringFormat == null)
					{
						num2 = 42;
						continue;
					}
					goto IL_035B;
				case 28:
					num2 = 6;
					continue;
				case 29:
					if (this.ᜟ())
					{
						num2 = 46;
						continue;
					}
					goto IL_0242;
				case 30:
					flag2 = false;
					goto IL_03B5;
				case 31:
					flag2 = A_4.LineAlignment == StringAlignment.Near;
					goto IL_03B5;
				case 32:
					if (A_2 == null)
					{
						num2 = 36;
						continue;
					}
					num2 = 26;
					continue;
				case 33:
					goto IL_032F;
				case 34:
					if (-A_5 > 180f)
					{
						num2 = 22;
						continue;
					}
					goto IL_04CD;
				case 35:
					goto IL_04CD;
				case 36:
					goto IL_05BF;
				case 38:
					goto IL_068B;
				case 39:
					goto IL_01B0;
				case 40:
					goto IL_0614;
				case 41:
					goto IL_02BE;
				case 42:
					pdfStringFormat = new PdfStringFormat();
					num2 = 15;
					continue;
				case 43:
					goto IL_03B0;
				case 44:
					if (A_3.Height == 0f)
					{
						num2 = 25;
						continue;
					}
					goto IL_02BE;
				case 45:
					num2 = 31;
					continue;
				case 46:
					pdfStringFormat.RightToLeft = false;
					num2 = 43;
					continue;
				case 47:
					if (A_3.Height != 0f)
					{
						num2 = 40;
						continue;
					}
					goto IL_068B;
				case 48:
					if (A_3.Width == 0f)
					{
						num2 = 11;
						continue;
					}
					num2 = 44;
					continue;
				case 49:
					goto IL_02BE;
				case 50:
					if (A_3.Width > pdfFontBase.MeasureString(A_0, pdfStringFormat).Width)
					{
						num2 = 33;
						continue;
					}
					goto IL_01B0;
				case 51:
					if (A_5 < 0f)
					{
						num2 = 17;
						continue;
					}
					goto IL_04CD;
				}
				if (A_0 == null)
				{
					num2 = 14;
					continue;
				}
				num2 = 21;
				continue;
				IL_01B0:
				num2 = 1;
				continue;
				IL_02BE:
				pointF = this.ᜀ(A_3.Location, A_3.Size, size, pdfStringFormat);
				num2 = 51;
				continue;
				IL_032F:
				num2 = 18;
				continue;
				IL_035B:
				pdfStringFormat.HorizontalScalingFactor = num3 * 100f;
				num2 = 23;
				continue;
				IL_037A:
				num2 = 20;
				continue;
				IL_03B5:
				flag = flag2;
				num2 = 50;
				continue;
				IL_041E:
				num2 = 16;
				continue;
				IL_0417:
				stringFormatFlags = StringFormatFlags.NoWrap | StringFormatFlags.LineLimit | StringFormatFlags.NoClip;
				goto IL_041E;
				IL_04CD:
				num2 = 4;
				continue;
				IL_0614:
				num2 = 0;
				continue;
				IL_068B:
				pointF2 = this.ᜀ(A_3.Location, A_3.Size, size, pdfStringFormat);
				num2 = 29;
			}
			IL_010E:
			throw new ArgumentNullException(PdfNamedAction.b("\ue590\uf692\ued94\ue396", num));
			IL_012F:
			throw new ArgumentNullException(PdfNamedAction.b("\uf790ﲒ\ue794殺\uf898\uef9a", num));
			IL_0242:
			this.\u171E().Save();
			this.\u171E().TranslateTransform(pointF2.X, pointF2.Y);
			this.\u171E().RotateTransform(A_5);
			this.\u171E().DrawString(A_0, pdfFontBase, pdfBrush, PointF.Empty);
			this.\u171E().Restore();
			return;
			IL_03B0:
			goto IL_0242;
			IL_05BF:
			throw new ArgumentNullException(PdfNamedAction.b("\uf390\ue192\ue094\ue496\uf198", num));
			IL_05DF:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf790ﲒﮔ\ue396", num));
		}
		}
	}

	// Token: 0x0600373F RID: 14143 RVA: 0x002C9FDC File Offset: 0x002C8FDC
	private PointF ᜀ(PointF A_0, SizeF A_1, SizeF A_2, PdfStringFormat A_3)
	{
		PointF pointF;
		for (;;)
		{
			pointF = A_0;
			PdfTextAlignment alignment = A_3.Alignment;
			int num = 9;
			for (;;)
			{
				PdfVerticalAlignment lineAlignment;
				switch (num)
				{
				case 0:
					goto IL_00A0;
				case 1:
					pointF.X += A_1.Width - A_2.Width;
					num = 13;
					continue;
				case 2:
					if (A_1.Width <= A_2.Width)
					{
						goto IL_00A0;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return pointF;
					default:
						if (false)
						{
						}
						num = 1;
						continue;
					}
					break;
				case 3:
					if (A_1.Height > A_2.Height)
					{
						num = 11;
						continue;
					}
					return pointF;
				case 4:
					goto IL_00A0;
				case 5:
					return pointF;
				case 6:
					switch (lineAlignment)
					{
					case PdfVerticalAlignment.Top:
						return pointF;
					case PdfVerticalAlignment.Middle:
						pointF.Y += A_1.Height / 2f;
						num = 10;
						continue;
					case PdfVerticalAlignment.Bottom:
						num = 3;
						continue;
					default:
						num = 8;
						continue;
					}
					break;
				case 7:
					num = 0;
					continue;
				case 8:
					num = 12;
					continue;
				case 9:
					switch (alignment)
					{
					case PdfTextAlignment.Left:
					case PdfTextAlignment.Justify:
						goto IL_00A0;
					case PdfTextAlignment.Center:
						pointF.X += A_1.Width / 2f;
						num = 4;
						continue;
					case PdfTextAlignment.Right:
						num = 2;
						continue;
					default:
						num = 7;
						continue;
					}
					break;
				case 10:
					return pointF;
				case 11:
					pointF.Y += A_1.Height - A_2.Height;
					num = 5;
					continue;
				case 12:
					return pointF;
				case 13:
					goto IL_00A0;
				}
				break;
				IL_00A0:
				lineAlignment = A_3.LineAlignment;
				num = 6;
			}
		}
		return pointF;
	}

	// Token: 0x06003740 RID: 14144 RVA: 0x002CA1E0 File Offset: 0x002C91E0
	public void ᜀ(GraphicsContainer A_0)
	{
		int num = 15;
		for (;;)
		{
			IL_0009:
			int num2 = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0009;
				default:
					if (false)
					{
					}
					switch (num2)
					{
					case 1:
					{
						if (true)
						{
						}
						PdfGraphicsState pdfGraphicsState;
						this.\u171E().Restore(pdfGraphicsState);
						num2 = 3;
						continue;
					}
					case 2:
						goto IL_0054;
					case 3:
						goto IL_0072;
					case 4:
					{
						PdfGraphicsState pdfGraphicsState;
						if (pdfGraphicsState != null)
						{
							num2 = 1;
							continue;
						}
						goto IL_00D8;
					}
					}
					if (A_0 == null)
					{
						num2 = 2;
					}
					else
					{
						this.\u171E().ᜄ(PdfNamedAction.b("좌\ue18e\uf590킒杖練\ued98漢\uf49c\uf19e쒠톢", num));
						PdfGraphicsState pdfGraphicsState = this.ᜈ[A_0] as PdfGraphicsState;
						num2 = 4;
					}
					break;
				}
			}
		}
		IL_0054:
		throw new ArgumentNullException(PdfNamedAction.b("\uee8c\ue08eﾐ\ue792\uf494ﺖ\uf798ﺚ\uef9c", num));
		IL_0072:
		IL_00D8:
		this.\u1716().EndContainer(A_0);
		this.ᜄ = true;
		this.ᜅ = true;
		this.ᜊ = true;
		this.ᜁ(this.\u171C());
	}

	// Token: 0x06003741 RID: 14145 RVA: 0x002CA2F4 File Offset: 0x002C92F4
	public void ᜀ(Brush A_0, PointF[] A_1, FillMode A_2, float A_3)
	{
		int num = 3;
		if (A_0 == null)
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
					goto IL_0036;
				}
			}
			IL_0036:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue380\uf182\uf084\uf486\ue188", num));
		}
		PdfBrush pdfBrush = this.ᜀ(A_0);
		this.\u171E().DrawPolygon(pdfBrush, A_1);
	}

	// Token: 0x06003742 RID: 14146 RVA: 0x002CA368 File Offset: 0x002C9368
	public void ᜀ(Brush A_0, RectangleF A_1)
	{
		int num = 3;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002E;
				}
			}
			IL_002E:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue380\uf182\uf084\uf486\ue188", num));
		}
		if (true)
		{
		}
		this.ᜃ();
		PdfBrush pdfBrush = this.ᜀ(A_0);
		this.\u171E().DrawEllipse(pdfBrush, A_1);
	}

	// Token: 0x06003743 RID: 14147 RVA: 0x002CA3E0 File Offset: 0x002C93E0
	public void ᜀ(Brush A_0, GraphicsPath A_1)
	{
		int num = 7;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_1 == null)
					{
						num2 = 2;
						continue;
					}
					goto IL_00A1;
				case 2:
					goto IL_008B;
				case 3:
					goto IL_0050;
				}
				if (A_0 == null)
				{
					num2 = 3;
				}
				else
				{
					num2 = 0;
				}
			}
			IL_0050:
			throw new ArgumentNullException(PdfNamedAction.b("\ue784\uf586ﲈ\uf88a\ue58c", num));
			IL_008B:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uf584\ue686ﶈ\ue38a", num));
		}
		}
		IL_00A1:
		this.ᜃ();
		PdfBrush pdfBrush = this.ᜀ(A_0);
		PdfPath pdfPath = new PdfPath(A_1.PathPoints, A_1.PathTypes);
		this.\u171E().DrawPath(pdfBrush, pdfPath);
	}

	// Token: 0x06003744 RID: 14148 RVA: 0x002CA4BC File Offset: 0x002C94BC
	public void ᜀ(Brush A_0, float A_1, float A_2, float A_3, float A_4, float A_5, float A_6)
	{
		int num = 14;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002E;
				}
			}
			IL_002E:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\uee8bﲍ\ue58f\ue191ﲓ", num));
		}
		this.ᜃ();
		RectangleF rectangleF = new RectangleF(A_1, A_2, A_3, A_4);
		PdfBrush pdfBrush = this.ᜀ(A_0);
		this.\u171E().DrawPie(pdfBrush, rectangleF, A_5, A_6);
	}

	// Token: 0x06003745 RID: 14149 RVA: 0x002CA548 File Offset: 0x002C9548
	public void ᜀ(Brush A_0, PointF[] A_1)
	{
		int num = 10;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					break;
				case 1:
					goto IL_0062;
				case 2:
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					goto IL_00A1;
				case 3:
					goto IL_008B;
				}
				if (A_0 == null)
				{
					num2 = 1;
				}
				else
				{
					num2 = 2;
				}
			}
			IL_0062:
			throw new ArgumentNullException(PdfNamedAction.b("\uea87\uf889曆ﶍ\uf88f", num));
			IL_008B:
			throw new ArgumentNullException(PdfNamedAction.b("\uf887\ue589\ue58b\ue08d\ue48f\ue191", num));
		}
		}
		IL_00A1:
		this.ᜃ();
		PdfBrush pdfBrush = this.ᜀ(A_0);
		this.\u171E().DrawPolygon(pdfBrush, A_1);
	}

	// Token: 0x06003746 RID: 14150 RVA: 0x002CA614 File Offset: 0x002C9614
	public void ᜀ(Brush A_0, RectangleF[] A_1)
	{
		int num = 16;
		for (;;)
		{
			IL_0009:
			int num2 = 4;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						goto IL_009E;
					}
					break;
				case 1:
					goto IL_004C;
				case 2:
				{
					int num3;
					if (num3 >= A_1.Length)
					{
						num2 = 5;
						continue;
					}
					RectangleF rectangleF = A_1[num3];
					PdfBrush pdfBrush;
					this.\u171E().DrawRectangle(pdfBrush, rectangleF);
					num3++;
					num2 = 6;
					continue;
				}
				case 3:
					goto IL_00D5;
				case 4:
					if (true)
					{
					}
					break;
				case 5:
					return;
				case 6:
					goto IL_009E;
				case 7:
				{
					if (A_1 == null)
					{
						num2 = 3;
						continue;
					}
					this.ᜃ();
					PdfBrush pdfBrush = this.ᜀ(A_0);
					int num3 = 0;
					num2 = 0;
					continue;
				}
				}
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				num2 = 7;
				continue;
				IL_009E:
				num2 = 2;
			}
		}
		IL_004C:
		throw new ArgumentNullException(PdfNamedAction.b("\uec8d\ue28f\ue791\ue793ﺕ", num));
		IL_00D5:
		throw new ArgumentNullException(PdfNamedAction.b("ﲍ\uf58f\uf191\ue093\ue595", num));
	}

	// Token: 0x06003747 RID: 14151 RVA: 0x002CA73C File Offset: 0x002C973C
	public void ᜀ(Brush A_0, Region A_1)
	{
		int num = 0;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (false)
			{
			}
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 1:
					goto IL_0083;
				case 2:
					goto IL_0050;
				case 3:
					if (A_1 == null)
					{
						num2 = 1;
						continue;
					}
					goto IL_00A1;
				}
				if (A_0 == null)
				{
					num2 = 2;
				}
				else
				{
					num2 = 3;
				}
			}
			IL_0050:
			throw new ArgumentNullException(PdfNamedAction.b("ᱽ\uf27f\uf781\uf783\uee85", num));
			IL_0083:
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("౽\ue57f\ue581\ued83\ue985\ue687", num));
		}
		}
		IL_00A1:
		this.ᜃ();
		Matrix transform = this.\u1716().Transform;
		RectangleF[] regionScans = A_1.GetRegionScans(transform);
		this.ᜀ(A_0, regionScans);
	}

	// Token: 0x06003748 RID: 14152 RVA: 0x002CA80C File Offset: 0x002C980C
	public void ᜀ(Matrix A_0, MatrixOrder A_1)
	{
		int num = 0;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002E;
				}
			}
			IL_002E:
			if (false)
			{
			}
			if (true)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\u137d\ue17f\uf681\uf683\uef85\uf087", num));
		}
		this.\u1716().MultiplyTransform(A_0, A_1);
		this.\u171E().ᜄ(PdfNamedAction.b("㍽\uf57f\uee81\ued83\uf685\ue487\uf389\ud88bﲍ\uf18fﲑ\ue793\uf095\uf797\ue899\uf19b", num));
		spr᱄ spr᱄ = spr\u1C3A.ᜀ(A_0);
		this.\u171E().ᜁ(spr᱄);
	}

	// Token: 0x06003749 RID: 14153 RVA: 0x002CA8A4 File Offset: 0x002C98A4
	public void ᜀ(float A_0, float A_1)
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
		this.\u1716().TranslateClip(A_0, A_1);
		this.ᜄ = true;
	}

	// Token: 0x0600374A RID: 14154 RVA: 0x002CA8F4 File Offset: 0x002C98F4
	public void \u1713()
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
		this.\u1716().ResetClip();
	}

	// Token: 0x0600374B RID: 14155 RVA: 0x002CA93C File Offset: 0x002C993C
	public void \u171A()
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
		this.\u171E().ᜄ(PdfNamedAction.b("톂\ue084\uf486\uec88ﾊ\ud98cﶎ\uf090ﶒ\ue694\uf196\uf698\ue99a\uf09c", num));
		this.ᜁ();
		this.ᜇ();
		this.\u1716().ResetTransform();
	}

	// Token: 0x0600374C RID: 14156 RVA: 0x002CA9B0 File Offset: 0x002C99B0
	public void ᜀ(float A_0, MatrixOrder A_1)
	{
		int num = 19;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.\u171E().ᜄ(PdfNamedAction.b("쎐ﲒ\ue194\uf696\ued98ﺚ즜\ued9e삠춢횤솦욨\ud9aa사", num));
		this.\u1716().RotateTransform(A_0, A_1);
		this.\u171E().RotateTransform(A_0);
	}

	// Token: 0x0600374D RID: 14157 RVA: 0x002CAA28 File Offset: 0x002C9A28
	public GraphicsState ᜠ()
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		if (true)
		{
		}
		this.\u171E().ᜄ(PdfNamedAction.b("\udd8d\uf18f\ue491\uf193", num));
		this.ᜁ();
		this.ᜀ();
		PdfGraphicsState pdfGraphicsState = this.\u171E().Save();
		GraphicsState graphicsState = this.\u1716().Save();
		this.ᜈ[graphicsState] = pdfGraphicsState;
		return graphicsState;
	}

	// Token: 0x0600374E RID: 14158 RVA: 0x002CAAB8 File Offset: 0x002C9AB8
	public void ᜀ(GraphicsState A_0)
	{
		int num = 6;
		for (;;)
		{
			this.\u171E().ᜄ(PdfNamedAction.b("횃\ue385ﮇﺉ\ue38bﲍ\uf58f", num));
			PdfGraphicsState pdfGraphicsState = this.ᜈ[A_0] as PdfGraphicsState;
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					this.\u171E().Restore(pdfGraphicsState);
					goto IL_0097;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0097;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						if (pdfGraphicsState != null)
						{
							num2 = 0;
							continue;
						}
						goto IL_00A4;
					}
					break;
				case 2:
					goto IL_00A2;
				}
				break;
				IL_0097:
				num2 = 2;
			}
		}
		IL_00A2:
		IL_00A4:
		this.\u1716().Restore(A_0);
		this.ᜄ = true;
		this.ᜅ = true;
		this.ᜊ = false;
		this.ᜍ = true;
	}

	// Token: 0x0600374F RID: 14159 RVA: 0x002CAB94 File Offset: 0x002C9B94
	public void ᜁ(float A_0, float A_1, MatrixOrder A_2)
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
		this.\u171E().ᜄ(PdfNamedAction.b("햅\ueb87\ueb89\ue08b\ueb8d쒏\ue091\uf593\uf895\ueb97ﲙ\uf39b\uec9d춟", num));
		this.\u1716().ScaleTransform(A_0, A_1, A_2);
		this.\u171E().ScaleTransform(A_0, A_1);
	}

	// Token: 0x06003750 RID: 14160 RVA: 0x002CAC0C File Offset: 0x002C9C0C
	public void ᜀ(GraphicsPath A_0, CombineMode A_1)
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
		this.\u1716().SetClip(A_0, A_1);
		this.ᜆ();
	}

	// Token: 0x06003751 RID: 14161 RVA: 0x002CAC5C File Offset: 0x002C9C5C
	public void ᜀ(RectangleF A_0, CombineMode A_1)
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
		this.\u1716().SetClip(A_0, A_1);
		this.ᜆ();
	}

	// Token: 0x06003752 RID: 14162 RVA: 0x002CACAC File Offset: 0x002C9CAC
	public void ᜀ(Region A_0, CombineMode A_1)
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
		this.\u1716().SetClip(A_0, A_1);
		this.ᜆ();
	}

	// Token: 0x06003753 RID: 14163 RVA: 0x002CACFC File Offset: 0x002C9CFC
	public void ᜀ(Rectangle A_0)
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
		this.\u1716().ExcludeClip(A_0);
		this.ᜆ();
	}

	// Token: 0x06003754 RID: 14164 RVA: 0x002CAD4C File Offset: 0x002C9D4C
	public void ᜀ(Region A_0)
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
		this.\u1716().ExcludeClip(A_0);
		this.ᜆ();
	}

	// Token: 0x06003755 RID: 14165 RVA: 0x002CAD9C File Offset: 0x002C9D9C
	public void ᜂ(RectangleF A_0)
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
		this.\u1716().IntersectClip(A_0);
		this.ᜆ();
	}

	// Token: 0x06003756 RID: 14166 RVA: 0x002CADEC File Offset: 0x002C9DEC
	public void ᜁ(Region A_0)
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
		this.\u1716().IntersectClip(A_0);
		this.ᜆ();
	}

	// Token: 0x06003757 RID: 14167 RVA: 0x002CAE3C File Offset: 0x002C9E3C
	public void ᜀ(CoordinateSpace A_0, CoordinateSpace A_1, PointF[] A_2)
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
		this.\u1716().TransformPoints(A_0, A_1, A_2);
	}

	// Token: 0x06003758 RID: 14168 RVA: 0x002CAE88 File Offset: 0x002C9E88
	public void ᜀ(Point A_0)
	{
		int num = 15;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		this.\u171E().ᜄ(PdfNamedAction.b("\ude8c\uea8e\ue590솒\uf094練ﶘﺚ\uef9c\uf69e쾠쒢\ueaa4햦삨첪쒬솮", num));
		this.\u1716().RenderingOrigin = A_0;
		this.\u171E().TranslateTransform((float)(-(float)A_0.X), (float)(-(float)A_0.Y));
		this.ᜇ();
	}

	// Token: 0x06003759 RID: 14169 RVA: 0x002CAF14 File Offset: 0x002C9F14
	public void ᜂ(Matrix A_0)
	{
		int num = 0;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_003C;
		}
		if (true)
		{
		}
		if (false)
		{
		}
		if (A_0 != null)
		{
			this.\u171E().ᜄ(PdfNamedAction.b("\u2d7d\ue57f\uf681킃\uf485\ue987\ue489ﾋ\ue88dﾏ\ue091煉뺕뢗\uf799ﶛ\uea9d튟쮡\udca3蚥膧", num));
			this.ᜁ();
			this.ᜁ(A_0);
			return;
		}
		IL_003C:
		throw new ArgumentNullException(PdfNamedAction.b("\u137d\ue17f\uf681\uf683\uef85\uf087", num));
	}

	// Token: 0x0600375A RID: 14170 RVA: 0x002CAF98 File Offset: 0x002C9F98
	public void ᜀ(float A_0, float A_1, MatrixOrder A_2)
	{
		int num = 13;
		for (;;)
		{
			for (;;)
			{
				this.\u171E().ᜄ(PdfNamedAction.b("\udf8aﾌ\uee8eﾐ\ue092璉\uf696\ued98ﺚ즜\ued9e삠춢횤솦욨\ud9aa사", num));
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0097;
					case 1:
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
							if (this.\u1716() != null)
							{
								num2 = 2;
								continue;
							}
							goto IL_0099;
						}
						break;
					case 2:
						this.\u1716().TranslateTransform(A_0, A_1, A_2);
						num2 = 0;
						continue;
					}
					break;
				}
			}
		}
		IL_0097:
		IL_0099:
		this.\u171E().TranslateTransform(A_0, A_1);
	}

	// Token: 0x0600375B RID: 14171 RVA: 0x002CB04C File Offset: 0x002CA04C
	public void \u1717()
	{
		int num = 18;
		for (;;)
		{
			for (;;)
			{
				this.ᜂ = Graphics.FromImage(new Bitmap(1, 1));
				this.\u171E().ᜄ(PdfNamedAction.b("튏\uf791\uf293秊\uea97ﾙ쾛\uea9d솟킡킣", num));
				this.ᜉ = this.\u171E().Save();
				if (true)
				{
				}
				int num2 = 0;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							if (false)
							{
							}
							if (this.ᜃ != null)
							{
								num2 = 2;
								continue;
							}
							return;
						}
						break;
					case 1:
						return;
					case 2:
						this.\u171E().ᜁ(this.ᜃ);
						num2 = 1;
						continue;
					}
					break;
				}
			}
		}
	}

	// Token: 0x0600375C RID: 14172 RVA: 0x002CB11C File Offset: 0x002CA11C
	public void \u1714()
	{
		int num = 18;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_005F:
			num2 = 2;
			break;
		default:
			if (false)
			{
			}
			num2 = 1;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 2:
				this.\u171E().ᜄ(PdfNamedAction.b("튏\uf791\uf293秊\uea97ﾙ\ud99b\uf09d쒟", num));
				this.\u171E().Restore(this.ᜉ);
				num2 = 5;
				continue;
			case 3:
				if (this.ᜂ != null)
				{
					num2 = 4;
					continue;
				}
				return;
			case 4:
				this.ᜂ.Dispose();
				if (true)
				{
				}
				num2 = 0;
				continue;
			case 5:
				goto IL_0086;
			}
			goto IL_0057;
			IL_0086:
			num2 = 3;
			continue;
			IL_0057:
			if (this.ᜉ != null)
			{
				goto IL_005F;
			}
			goto IL_0086;
		}
	}

	// Token: 0x0600375D RID: 14173 RVA: 0x002CB200 File Offset: 0x002CA200
	public void ᜀ(Exception A_0)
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
		this.\u1714();
	}

	// Token: 0x0600375E RID: 14174 RVA: 0x002CB244 File Offset: 0x002CA244
	public void ᜏ()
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
		this.ᜁ = null;
		this.ᜅ = true;
		this.ᜂ = null;
	}

	// Token: 0x0600375F RID: 14175 RVA: 0x002CB294 File Offset: 0x002CA294
	internal void ᜀ(PointF A_0, SizeF A_1)
	{
		for (;;)
		{
			for (;;)
			{
				this.ᜃ = new spr᱄();
				int num = 4;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_009B;
					case 1:
						this.ᜃ.ᜁ(A_1);
						num = 0;
						continue;
					case 2:
						return;
					case 3:
						this.ᜃ.ᜀ(A_0.X, -A_0.Y);
						num = 2;
						continue;
					case 4:
						if (A_1.IsEmpty)
						{
							goto IL_009B;
						}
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
							num = 1;
							continue;
						}
						break;
					case 5:
						if (!A_0.IsEmpty)
						{
							num = 3;
							continue;
						}
						return;
					}
					break;
					IL_009B:
					num = 5;
				}
			}
		}
	}

	// Token: 0x06003760 RID: 14176 RVA: 0x002CB378 File Offset: 0x002CA378
	internal void ᜁ(RectangleF A_0)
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
		this.ᜁ.ᜀ(A_0);
	}

	// Token: 0x06003761 RID: 14177 RVA: 0x002CB3C0 File Offset: 0x002CA3C0
	private void ᜇ()
	{
		int num = 18;
		for (;;)
		{
			for (;;)
			{
				this.ᜁ();
				this.\u171E().ᜄ(PdfNamedAction.b("쎏\uf791\ue093슕\uea97ﮙ\uf29b\ued9d욟춡횣쮥", num));
				int num2 = 5;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00C1;
					case 1:
						this.\u171E().Restore();
						num2 = 0;
						continue;
					case 2:
						goto IL_00A9;
					case 3:
						num2 = 4;
						continue;
					case 4:
						if (!this.ᜍ)
						{
							num2 = 1;
							continue;
						}
						goto IL_0090;
					case 5:
						if (this.ᜊ)
						{
							goto IL_0090;
						}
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
							num2 = 3;
							continue;
						}
						break;
					}
					break;
					IL_0090:
					this.ᜊ = false;
					this.ᜍ = false;
					num2 = 2;
				}
			}
		}
		IL_00A9:
		IL_00C1:
		this.\u171E().Save();
	}

	// Token: 0x06003762 RID: 14178 RVA: 0x002CB4BC File Offset: 0x002CA4BC
	private void ᜆ()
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
		this.ᜄ = true;
	}

	// Token: 0x06003763 RID: 14179 RVA: 0x002CB500 File Offset: 0x002CA500
	private void ᜅ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				GraphicsPath graphicsPath = this.ᜄ();
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						return;
					case 1:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_003D;
						default:
						{
							if (false)
							{
							}
							PointF[] pathPoints = graphicsPath.PathPoints;
							byte[] pathTypes = graphicsPath.PathTypes;
							PdfFillMode pdfFillMode = this.ᜀ(graphicsPath);
							PdfPath pdfPath = new PdfPath(pathPoints, pathTypes);
							this.\u171E().SetClip(pdfPath, pdfFillMode);
							num = 0;
							continue;
						}
						}
						break;
					case 2:
						goto IL_003D;
					}
					break;
					IL_003D:
					if (graphicsPath == null)
					{
						return;
					}
					if (true)
					{
					}
					num = 1;
				}
			}
			return;
		}
	}

	// Token: 0x06003764 RID: 14180 RVA: 0x002CB5B8 File Offset: 0x002CA5B8
	private PdfFillMode ᜀ(GraphicsPath A_0)
	{
		int num = 6;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_00B1;
			case 1:
				goto IL_004E;
			case 2:
				num2 = 1;
				continue;
			case 4:
				goto IL_0044;
			case 5:
				if (A_0.FillMode != FillMode.Winding)
				{
					num2 = 2;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 4;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_0044:
		goto IL_0088;
		IL_004E:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0088:
			throw new ArgumentNullException(PdfNamedAction.b("\uf483\ue785ﲇ\ue289", num));
		default:
			if (false)
			{
			}
			return PdfFillMode.Alternate;
		}
		IL_00B1:
		return PdfFillMode.Winding;
	}

	// Token: 0x06003765 RID: 14181 RVA: 0x002CB67C File Offset: 0x002CA67C
	private GraphicsPath ᜄ()
	{
		GraphicsPath graphicsPath;
		for (;;)
		{
			graphicsPath = null;
			Region clip = this.\u1716().Clip;
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return graphicsPath;
				case 1:
					if (!clip.IsInfinite(this.\u1716()))
					{
						goto IL_00A9;
					}
					return graphicsPath;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00A9;
					default:
					{
						if (false)
						{
						}
						graphicsPath = new GraphicsPath(FillMode.Winding);
						RectangleF[] regionScans = clip.GetRegionScans(new Matrix());
						graphicsPath.AddRectangles(regionScans);
						num = 0;
						continue;
					}
					}
					break;
				case 3:
					num = 1;
					continue;
				case 4:
					if (!clip.IsEmpty(this.\u1716()))
					{
						num = 3;
						continue;
					}
					return graphicsPath;
				}
				break;
				IL_00A9:
				if (true)
				{
				}
				num = 2;
			}
		}
		return graphicsPath;
	}

	// Token: 0x06003766 RID: 14182 RVA: 0x002CB754 File Offset: 0x002CA754
	private PdfFontBase ᜀ(string A_0, Font A_1)
	{
		int num = 4;
		bool flag;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0115:
			flag = true;
			num2 = 10;
			break;
		default:
			if (false)
			{
			}
			if (true)
			{
			}
			goto IL_006B;
		}
		float size;
		for (;;)
		{
			IL_0039:
			switch (num2)
			{
			case 0:
				flag = true;
				num2 = 7;
				continue;
			case 1:
				if (A_1 == null)
				{
					num2 = 8;
					continue;
				}
				num2 = 3;
				continue;
			case 2:
				goto IL_0115;
			case 3:
				if (PdfNewDocument.ᜉ == PdfConformanceLevel.Pdf_A1B)
				{
					num2 = 0;
					continue;
				}
				flag = sprᡧ.ᜄ(A_0);
				num2 = 4;
				continue;
			case 4:
				goto IL_00DD;
			case 5:
				if (A_1.Name == PdfNamedAction.b("햁\ued83\ue885\uef87\uee89\ue58b\ue08d\uf78f\ue191", num))
				{
					num2 = 2;
					continue;
				}
				goto IL_0151;
			case 6:
				goto IL_0080;
			case 7:
				goto IL_00DD;
			case 8:
				goto IL_00B2;
			case 9:
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 1;
				continue;
			case 10:
				goto IL_00C4;
			}
			goto IL_006B;
			IL_00DD:
			size = A_1.Size;
			num2 = 5;
		}
		IL_0080:
		throw new ArgumentNullException(PdfNamedAction.b("\uf681\ue183ﺅﲇ", num));
		IL_00B2:
		throw new ArgumentNullException(PdfNamedAction.b("\ue481\ueb83\ue885ﲇ", num));
		IL_00C4:
		IL_0151:
		return new PdfTrueTypeFont(A_1, size, flag)
		{
			InternalFontName = A_1.Name
		};
		IL_006B:
		flag = false;
		num2 = 9;
		goto IL_0039;
	}

	// Token: 0x06003767 RID: 14183 RVA: 0x002CB8C8 File Offset: 0x002CA8C8
	private void ᜃ()
	{
		int num = 17;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
			if (false)
			{
			}
			num2 = 2;
			break;
		}
		for (;;)
		{
			switch (num2)
			{
			case 0:
				this.ᜁ();
				this.ᜅ = false;
				this.\u171E().ᜄ(PdfNamedAction.b("삎ﾐ힒\ue794\uf696\uee98쮚\uef9c\uf69e철쪢톤캦\udfa8캪", num));
				this.\u171E().Save();
				this.ᜅ();
				this.ᜄ = false;
				num2 = 1;
				continue;
			case 1:
				goto IL_00A4;
			}
			if (!this.ᜄ)
			{
				break;
			}
			num2 = 0;
		}
		IL_00A4:
		if (true)
		{
		}
	}

	// Token: 0x06003768 RID: 14184 RVA: 0x002CB984 File Offset: 0x002CA984
	private void ᜂ()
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
		this.ᜄ = true;
	}

	// Token: 0x06003769 RID: 14185 RVA: 0x002CB9C8 File Offset: 0x002CA9C8
	private void ᜀ(LineCap A_0, PointF[] A_1, int A_2, int A_3, float A_4, PdfBrush A_5)
	{
		for (;;)
		{
			switch (A_0)
			{
			case LineCap.Round:
				goto IL_0147;
			case LineCap.Triangle:
				goto IL_0047;
			default:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0032;
				}
				break;
			}
		}
		IL_0032:
		if (false)
		{
		}
		return;
		IL_0047:
		PointF pointF = A_1[A_3];
		PointF pointF2 = A_1[A_2];
		float x = pointF.X;
		float y = pointF.Y;
		float num = x - pointF2.X;
		float num2 = y - pointF2.Y;
		float num3 = (float)Math.Sqrt((double)(num * num + num2 * num2));
		float num4 = num / num3;
		float num5 = num2 / num3;
		float num6 = num5 * A_4;
		float num7 = num4 * A_4;
		float num8 = x - num6;
		float num9 = y + num7;
		float num10 = x + num6;
		float num11 = y - num7;
		float num12 = x + num7;
		float num13 = y + num6;
		PointF pointF3 = new PointF(num10, num11);
		PointF pointF4 = new PointF(num8, num9);
		PointF pointF5 = new PointF(num12, num13);
		PointF[] array = new PointF[] { pointF3, pointF5, pointF4 };
		this.\u171E().DrawPolygon(A_5, array);
		return;
		IL_0147:
		SizeF sizeF = new SizeF(A_4, A_4);
		RectangleF rectangleF = new RectangleF(A_1[A_3], sizeF);
		this.\u171E().DrawEllipse(A_5, rectangleF);
	}

	// Token: 0x0600376A RID: 14186 RVA: 0x002CBB4C File Offset: 0x002CAB4C
	private float ᜀ(string A_0, PdfFontBase A_1, RectangleF A_2, out SizeF A_3, PdfStringFormat A_4)
	{
		int num = 11;
		int num2 = 2;
		for (;;)
		{
			float num3;
			switch (num2)
			{
			case 0:
				goto IL_0157;
			case 1:
				goto IL_007B;
			case 3:
				num2 = 7;
				continue;
			case 4:
				if (A_3.Width > A_2.Width)
				{
					num2 = 16;
					continue;
				}
				return num3;
			case 5:
				if (A_3.Width > 0f)
				{
					num2 = 19;
					continue;
				}
				return num3;
			case 6:
				num2 = 11;
				continue;
			case 7:
				if (A_4 == null)
				{
					num2 = 15;
					continue;
				}
				goto IL_00A9;
			case 8:
				goto IL_00A9;
			case 9:
				if (A_1 != null)
				{
					num3 = 1f;
					A_3 = A_2.Size;
					num2 = 17;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_019B;
				default:
					if (false)
					{
					}
					num2 = 12;
					continue;
				}
				break;
			case 10:
				if (A_0.EndsWith(PdfNamedAction.b("ꦈ", num)))
				{
					num2 = 18;
					continue;
				}
				goto IL_0157;
			case 11:
				if (A_2.Width < 2.1474836E+09f)
				{
					num2 = 20;
					continue;
				}
				return num3;
			case 12:
				goto IL_0155;
			case 13:
				return num3;
			case 14:
				if (true)
				{
				}
				if (A_2.Width > 0f)
				{
					num2 = 6;
					continue;
				}
				return num3;
			case 15:
				A_4 = new PdfStringFormat();
				num2 = 8;
				continue;
			case 16:
				num2 = 5;
				continue;
			case 17:
				if (A_0.Length > 0)
				{
					num2 = 3;
					continue;
				}
				return num3;
			case 18:
				A_4.MeasureTrailingSpaces = true;
				num2 = 0;
				continue;
			case 19:
				goto IL_019B;
			case 20:
				num2 = 4;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 9;
			continue;
			IL_00A9:
			num2 = 10;
			continue;
			IL_0157:
			A_3 = A_1.MeasureString(A_0, A_4);
			num2 = 14;
			continue;
			IL_019B:
			num3 = A_2.Width / A_3.Width;
			num2 = 13;
		}
		IL_007B:
		throw new ArgumentNullException(PdfNamedAction.b("ﶈ\uee8a\uf58cﮎ", num));
		IL_0155:
		throw new ArgumentNullException(PdfNamedAction.b("麗\uef8a\ueb8c즎ﺐﶒ\ue194", num));
	}

	// Token: 0x0600376B RID: 14187 RVA: 0x002CBDE8 File Offset: 0x002CADE8
	private PdfGraphicsUnit ᜀ(GraphicsUnit A_0)
	{
		for (;;)
		{
			int num = 2;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return PdfGraphicsUnit.Pixel;
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					num = 1;
					continue;
				case 1:
					goto IL_007E;
				case 2:
					switch (A_0)
					{
					case GraphicsUnit.Display:
						return PdfGraphicsUnit.Pixel;
					case GraphicsUnit.Pixel:
						return PdfGraphicsUnit.Pixel;
					case GraphicsUnit.Point:
						return PdfGraphicsUnit.Point;
					case GraphicsUnit.Inch:
						return PdfGraphicsUnit.Inch;
					case GraphicsUnit.Document:
						return PdfGraphicsUnit.Document;
					case GraphicsUnit.Millimeter:
						return PdfGraphicsUnit.Millimeter;
					default:
						num = 0;
						continue;
					}
					break;
				}
				break;
			}
		}
		return PdfGraphicsUnit.Millimeter;
		IL_007E:
		if (true)
		{
		}
		return PdfGraphicsUnit.Point;
	}

	// Token: 0x0600376C RID: 14188 RVA: 0x002CBE84 File Offset: 0x002CAE84
	private PdfPen ᜀ(Pen A_0, out float A_1, bool A_2)
	{
		switch (0)
		{
		default:
		{
			PdfPen pdfPen;
			for (;;)
			{
				pdfPen = null;
				int num = 0;
				for (;;)
				{
					float num2;
					PdfBrush pdfBrush;
					PdfSolidBrush pdfSolidBrush;
					PdfRGBColor color;
					switch (num)
					{
					case 0:
						try
						{
							pdfPen = new PdfPen(A_0.Color);
							goto IL_009C;
						}
						catch (ArgumentException)
						{
							pdfPen = new PdfPen(Color.Empty);
							goto IL_009C;
						}
						goto IL_01C2;
						IL_009C:
						pdfPen.DashStyle = spr\u1C3A.ᜀ(A_0.DashStyle);
						num = 8;
						continue;
					case 1:
						goto IL_01C2;
					case 2:
						goto IL_0130;
					case 3:
						goto IL_00D2;
					case 4:
						goto IL_00CD;
					case 5:
						pdfBrush = this.ᜀ(A_0.Brush, out num2);
						pdfSolidBrush = pdfBrush as PdfSolidBrush;
						num = 6;
						continue;
					case 6:
						if (pdfSolidBrush != null)
						{
							num = 1;
							continue;
						}
						goto IL_00D2;
					case 7:
						try
						{
							A_1 = (float)A_0.Color.A / 255f;
							goto IL_00F2;
						}
						catch (ArgumentException)
						{
							A_1 = 0f;
							goto IL_00F2;
						}
						goto IL_0239;
						IL_00F2:
						num = 11;
						continue;
					case 8:
						if (pdfPen.DashStyle != PdfDashStyle.Solid)
						{
							num = 4;
							continue;
						}
						goto IL_013D;
					case 9:
						goto IL_013D;
					case 10:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00CD;
						default:
							if (false)
							{
							}
							if (color.A == 0)
							{
								num = 3;
								continue;
							}
							goto IL_011A;
						}
						break;
					case 11:
						if (A_0.Brush != null)
						{
							num = 5;
							continue;
						}
						return pdfPen;
					case 12:
						if (pdfSolidBrush == null)
						{
							num = 13;
							continue;
						}
						return pdfPen;
					case 13:
						goto IL_011A;
					}
					break;
					IL_00D2:
					num = 12;
					continue;
					IL_011A:
					pdfPen.Brush = pdfBrush;
					A_1 = num2;
					num = 2;
					continue;
					IL_013D:
					pdfPen.LineCap = spr\u1C3A.ᜀ(A_0.StartCap);
					pdfPen.LineCap = spr\u1C3A.ᜀ(A_0.EndCap);
					pdfPen.LineJoin = spr\u1C3A.ᜀ(A_0.LineJoin);
					pdfPen.MiterLimit = A_0.MiterLimit;
					pdfPen.Width = A_0.Width;
					num = 7;
					continue;
					IL_01C2:
					color = pdfSolidBrush.Color;
					num = 10;
					continue;
					IL_0239:
					pdfPen.DashOffset = A_0.DashOffset;
					pdfPen.DashPattern = A_0.DashPattern;
					num = 9;
					continue;
					IL_00CD:
					goto IL_0239;
				}
			}
			IL_0130:
			if (true)
			{
			}
			return pdfPen;
		}
		}
	}

	// Token: 0x0600376D RID: 14189 RVA: 0x002CC110 File Offset: 0x002CB110
	private PdfBrush ᜀ(Brush A_0, out float A_1)
	{
		int num = 13;
		switch (0)
		{
		default:
		{
			PdfBrush pdfBrush;
			for (;;)
			{
				pdfBrush = null;
				SolidBrush solidBrush = A_0 as SolidBrush;
				TextureBrush textureBrush = A_0 as TextureBrush;
				LinearGradientBrush linearGradientBrush = A_0 as LinearGradientBrush;
				HatchBrush hatchBrush = A_0 as HatchBrush;
				PathGradientBrush pathGradientBrush = A_0 as PathGradientBrush;
				A_1 = 1f;
				int num2 = 45;
				for (;;)
				{
					Color color;
					Color color2;
					ColorBlend colorBlend;
					PdfLinearGradientBrush pdfLinearGradientBrush;
					RectangleF rectangle;
					Image image;
					PdfTilingBrush pdfTilingBrush;
					PdfBitmap pdfBitmap;
					switch (num2)
					{
					case 0:
						if (linearGradientBrush.WrapMode == WrapMode.TileFlipX)
						{
							num2 = 49;
							continue;
						}
						goto IL_0738;
					case 1:
					{
						Color[] linearColors;
						if (linearColors != null)
						{
							num2 = 24;
							continue;
						}
						goto IL_04F9;
					}
					case 2:
						if (hatchBrush != null)
						{
							num2 = 25;
							continue;
						}
						num2 = 47;
						continue;
					case 3:
						return pdfBrush;
					case 4:
						if (color.R == 0)
						{
							num2 = 35;
							continue;
						}
						goto IL_0738;
					case 5:
						if (color2.A == 0)
						{
							num2 = 16;
							continue;
						}
						goto IL_04A0;
					case 6:
						if (linearGradientBrush.WrapMode != WrapMode.Tile)
						{
							num2 = 22;
							continue;
						}
						goto IL_0562;
					case 7:
					{
						Color[] colors = colorBlend.Colors;
						pdfLinearGradientBrush.InterpolationColors = new PdfColorBlend(colors.Length)
						{
							Colors = spr\u1C3A.ᜀ(colors),
							Positions = colorBlend.Positions
						};
						num2 = 9;
						continue;
					}
					case 8:
					{
						pdfLinearGradientBrush = null;
						rectangle = linearGradientBrush.Rectangle;
						color = Color.Empty;
						color2 = Color.Empty;
						Color[] linearColors = linearGradientBrush.LinearColors;
						colorBlend = null;
						num2 = 1;
						continue;
					}
					case 9:
						goto IL_040A;
					case 10:
					{
						image = textureBrush.Image;
						PdfImage pdfImage = PdfImage.FromImage(image);
						pdfTilingBrush = new PdfTilingBrush(image.Size);
						num2 = 46;
						continue;
					}
					case 11:
					{
						PdfMask pdfMask;
						if (pdfMask != null)
						{
							num2 = 48;
							continue;
						}
						goto IL_0393;
					}
					case 12:
					{
						Blend blend;
						pdfLinearGradientBrush.Blend = new PdfBlend
						{
							Factors = blend.Factors,
							Positions = blend.Positions
						};
						num2 = 20;
						continue;
					}
					case 13:
						goto IL_01FA;
					case 14:
						return pdfBrush;
					case 15:
						if (color.A == 0)
						{
							num2 = 52;
							continue;
						}
						goto IL_04A0;
					case 16:
						goto IL_0647;
					case 17:
					{
						if (colorBlend != null)
						{
							num2 = 7;
							continue;
						}
						Blend blend = linearGradientBrush.Blend;
						num2 = 39;
						continue;
					}
					case 18:
						if (color.IsEmpty)
						{
							num2 = 50;
							continue;
						}
						goto IL_0178;
					case 19:
						goto IL_037F;
					case 20:
						goto IL_040A;
					case 21:
						goto IL_04F9;
					case 22:
						num2 = 36;
						continue;
					case 23:
						pdfBrush = new PdfSolidBrush(solidBrush.Color);
						A_1 = (float)solidBrush.Color.A / 255f;
						num2 = 14;
						continue;
					case 24:
					{
						Color[] linearColors;
						color = linearColors[0];
						color2 = linearColors[1];
						goto IL_03DE;
					}
					case 25:
						pdfBrush = this.ᜀ(hatchBrush, out A_1);
						num2 = 33;
						continue;
					case 26:
						goto IL_01D1;
					case 27:
						if (textureBrush != null)
						{
							num2 = 10;
							continue;
						}
						num2 = 43;
						continue;
					case 28:
						if (color.G != 0)
						{
							goto IL_0738;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_03DE;
						default:
							if (false)
							{
							}
							num2 = 37;
							continue;
						}
						break;
					case 29:
					{
						Bitmap bitmap = image as Bitmap;
						PdfImage pdfImage;
						pdfBitmap = pdfImage as PdfBitmap;
						PdfMask pdfMask = this.ᜀ(bitmap);
						num2 = 11;
						continue;
					}
					case 30:
						pdfBrush = new PdfSolidBrush(Color.Black);
						A_1 = (float)pathGradientBrush.CenterColor.A / 255f;
						num2 = 53;
						continue;
					case 31:
						goto IL_0393;
					case 32:
						goto IL_0562;
					case 33:
						return pdfBrush;
					case 34:
						if (!color2.IsEmpty)
						{
							num2 = 38;
							continue;
						}
						goto IL_0647;
					case 35:
						num2 = 28;
						continue;
					case 36:
						if (linearGradientBrush.WrapMode == WrapMode.TileFlipX)
						{
							num2 = 32;
							continue;
						}
						goto IL_01D1;
					case 37:
						num2 = 51;
						continue;
					case 38:
						goto IL_0178;
					case 39:
					{
						Blend blend;
						if (blend != null)
						{
							num2 = 12;
							continue;
						}
						goto IL_040A;
					}
					case 40:
						goto IL_037F;
					case 41:
						goto IL_0738;
					case 42:
						num2 = 0;
						continue;
					case 43:
						if (linearGradientBrush != null)
						{
							num2 = 8;
							continue;
						}
						num2 = 2;
						continue;
					case 44:
						goto IL_04A0;
					case 45:
						if (solidBrush != null)
						{
							num2 = 23;
							continue;
						}
						num2 = 27;
						continue;
					case 46:
					{
						PdfImage pdfImage;
						if (pdfImage is PdfBitmap)
						{
							num2 = 29;
							continue;
						}
						pdfTilingBrush.Graphics.DrawImage(pdfImage, PointF.Empty, image.Size);
						num2 = 40;
						continue;
					}
					case 47:
						if (pathGradientBrush != null)
						{
							num2 = 30;
							continue;
						}
						goto IL_02F4;
					case 48:
					{
						PdfMask pdfMask;
						pdfBitmap.Mask = pdfMask;
						num2 = 31;
						continue;
					}
					case 49:
					{
						if (true)
						{
						}
						Color[] linearColors;
						color = linearColors[1];
						color2 = linearColors[0];
						num2 = 41;
						continue;
					}
					case 50:
						num2 = 34;
						continue;
					case 51:
						if (color.B == 0)
						{
							num2 = 42;
							continue;
						}
						goto IL_0738;
					case 52:
						num2 = 5;
						continue;
					case 53:
						return pdfBrush;
					}
					break;
					IL_0178:
					num2 = 15;
					continue;
					IL_01D1:
					A_1 = (float)color.A / 255f;
					pdfBrush = pdfLinearGradientBrush;
					num2 = 13;
					continue;
					IL_037F:
					pdfBrush = pdfTilingBrush;
					num2 = 3;
					continue;
					IL_0393:
					pdfTilingBrush.Graphics.DrawImage(pdfBitmap, PointF.Empty, image.Size);
					num2 = 19;
					continue;
					IL_03DE:
					num2 = 21;
					continue;
					IL_040A:
					num2 = 6;
					continue;
					IL_04A0:
					pdfLinearGradientBrush = new PdfLinearGradientBrush(rectangle, color, color2, PdfLinearGradientMode.Horizontal);
					spr᱄ spr᱄ = new spr᱄();
					spr᱄.ᜀ(linearGradientBrush.Transform);
					pdfLinearGradientBrush.Matrix = spr᱄;
					num2 = 17;
					continue;
					IL_04F9:
					num2 = 4;
					continue;
					IL_0562:
					pdfLinearGradientBrush.Extend = PdfExtend.Both;
					num2 = 26;
					continue;
					IL_0647:
					colorBlend = linearGradientBrush.InterpolationColors;
					color = colorBlend.Colors[0];
					color2 = color;
					num2 = 44;
					continue;
					IL_0738:
					num2 = 18;
				}
			}
			IL_01FA:
			return pdfBrush;
			IL_02F4:
			throw new ArgumentException(PdfNamedAction.b("\ude8a\ue38cﲎ\ue490\ue392\ue594\uf896\ueb98\uef9a\uf89cﮞ膠솢\ud7a4튦\udaa8쎪趬\udbae좰쎲킴趶馸", num) + A_0, PdfNamedAction.b("\ue98aﾌ搜\ue290ﮒ", num));
		}
		}
	}

	// Token: 0x0600376E RID: 14190 RVA: 0x002CC8A8 File Offset: 0x002CB8A8
	private PdfMask ᜀ(Bitmap A_0)
	{
		switch (0)
		{
		default:
		{
			PdfMask pdfMask;
			for (;;)
			{
				pdfMask = null;
				PixelFormat pixelFormat = A_0.PixelFormat;
				int num = 3;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (pixelFormat != PixelFormat.Format8bppIndexed)
						{
							num = 14;
							continue;
						}
						goto IL_00EA;
					case 1:
						if (pixelFormat != PixelFormat.Format1bppIndexed)
						{
							num = 8;
							continue;
						}
						goto IL_00EA;
					case 2:
						return pdfMask;
					case 3:
						if (pixelFormat <= PixelFormat.Format4bppIndexed)
						{
							num = 7;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00D1;
						default:
							if (false)
							{
							}
							num = 0;
							continue;
						}
						break;
					case 4:
						if (pixelFormat != PixelFormat.Format32bppPArgb)
						{
							num = 12;
							continue;
						}
						goto IL_016F;
					case 5:
						return pdfMask;
					case 6:
						goto IL_00D1;
					case 7:
						num = 1;
						continue;
					case 8:
						num = 6;
						continue;
					case 9:
						num = 11;
						continue;
					case 10:
						num = 5;
						continue;
					case 11:
						return pdfMask;
					case 12:
						num = 13;
						continue;
					case 13:
						if (pixelFormat != PixelFormat.Format32bppArgb)
						{
							num = 10;
							continue;
						}
						goto IL_016F;
					case 14:
						num = 4;
						continue;
					case 15:
						return pdfMask;
					}
					break;
					IL_00D1:
					if (pixelFormat != PixelFormat.Format4bppIndexed)
					{
						num = 9;
						continue;
					}
					IL_00EA:
					Color[] entries = A_0.Palette.Entries;
					int flags = A_0.Palette.Flags;
					pdfMask = this.ᜀ(flags, A_0, entries);
					if (true)
					{
					}
					num = 15;
					continue;
					IL_016F:
					pdfMask = new PdfImageMask(new PdfBitmap(PdfBitmap.ᜁ(A_0)));
					num = 2;
				}
			}
			return pdfMask;
		}
		}
	}

	// Token: 0x0600376F RID: 14191 RVA: 0x002CCA98 File Offset: 0x002CBA98
	private PdfMask ᜀ(int A_0, Image A_1, Color[] A_2)
	{
		switch (0)
		{
		default:
		{
			PdfMask pdfMask;
			for (;;)
			{
				pdfMask = null;
				bool flag = false;
				int num = 0;
				int num2 = A_2.Length;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						goto IL_005C;
					case 1:
						if (flag)
						{
							goto IL_0135;
						}
						return pdfMask;
					case 2:
					{
						int a;
						if (a < 255)
						{
							num3 = 8;
							continue;
						}
						goto IL_007A;
					}
					case 3:
						goto IL_005C;
					case 4:
						goto IL_007A;
					case 5:
						return pdfMask;
					case 6:
						if (A_0 == 1)
						{
							num3 = 11;
							continue;
						}
						goto IL_007A;
					case 7:
						if (num >= num2)
						{
							num3 = 10;
							continue;
						}
						num3 = 6;
						continue;
					case 8:
						flag = true;
						num3 = 4;
						continue;
					case 9:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0135;
						default:
							if (false)
							{
							}
							pdfMask = new PdfImageMask(new PdfBitmap(PdfBitmap.ᜀ(A_1)));
							num3 = 5;
							continue;
						}
						break;
					case 10:
						num3 = 1;
						continue;
					case 11:
					{
						int a = (int)A_2[num].A;
						num3 = 2;
						continue;
					}
					}
					break;
					IL_005C:
					num3 = 7;
					continue;
					IL_007A:
					num++;
					num3 = 3;
					continue;
					IL_0135:
					if (true)
					{
					}
					num3 = 9;
				}
			}
			return pdfMask;
		}
		}
	}

	// Token: 0x06003770 RID: 14192 RVA: 0x002CCC08 File Offset: 0x002CBC08
	private PdfBrush ᜀ(HatchBrush A_0, out float A_1)
	{
		switch (0)
		{
		default:
		{
			Color foregroundColor;
			for (;;)
			{
				foregroundColor = A_0.ForegroundColor;
				Color backgroundColor = A_0.BackgroundColor;
				SizeF sizeF = new SizeF(8f, 8f);
				PdfTilingBrush pdfTilingBrush = new PdfTilingBrush(sizeF);
				PdfCanvas graphics = pdfTilingBrush.Graphics;
				PdfPen pdfPen = new PdfPen(foregroundColor, 1f);
				A_1 = (float)foregroundColor.A / 255f;
				int num = 22;
				for (;;)
				{
					HatchStyle hatchStyle;
					switch (num)
					{
					case 0:
						goto IL_05BE;
					case 1:
						goto IL_05BE;
					case 2:
						goto IL_05BE;
					case 3:
						goto IL_05BE;
					case 4:
						goto IL_05BE;
					case 5:
						goto IL_05D9;
					case 6:
						goto IL_05BE;
					case 7:
						goto IL_05BE;
					case 8:
						goto IL_05BE;
					case 9:
						goto IL_05BE;
					case 10:
						goto IL_05BE;
					case 11:
						if (pdfTilingBrush == null)
						{
							num = 5;
							continue;
						}
						return pdfTilingBrush;
					case 12:
						graphics.DrawRectangle(new PdfSolidBrush(backgroundColor), new RectangleF(PointF.Empty, sizeF));
						num = 20;
						continue;
					case 13:
						goto IL_05BE;
					case 14:
						goto IL_05BE;
					case 15:
						if (true)
						{
						}
						num = 18;
						continue;
					case 16:
						switch (hatchStyle)
						{
						case HatchStyle.Horizontal:
							spr\u1C3A.ᜆ(graphics, pdfPen, sizeF);
							num = 27;
							continue;
						case HatchStyle.Vertical:
						case HatchStyle.Percent05:
						case HatchStyle.Percent10:
						case HatchStyle.Percent20:
						case HatchStyle.Percent25:
						case HatchStyle.Percent30:
						case HatchStyle.Percent40:
						case HatchStyle.Percent50:
						case HatchStyle.Percent60:
						case HatchStyle.Percent70:
						case HatchStyle.Percent75:
						case HatchStyle.Percent80:
						case HatchStyle.Percent90:
						case HatchStyle.WideDownwardDiagonal:
						case HatchStyle.WideUpwardDiagonal:
						case HatchStyle.NarrowVertical:
						case HatchStyle.NarrowHorizontal:
						case HatchStyle.SmallConfetti:
						case HatchStyle.ZigZag:
						case HatchStyle.Wave:
						case HatchStyle.Plaid:
						case HatchStyle.Shingle:
						case HatchStyle.Trellis:
						case HatchStyle.Sphere:
						case HatchStyle.SmallGrid:
						case HatchStyle.SmallCheckerBoard:
						case HatchStyle.OutlinedDiamond:
						case HatchStyle.SolidDiamond:
							goto IL_01F8;
						case HatchStyle.ForwardDiagonal:
							spr\u1C3A.ᜇ(graphics, pdfPen, sizeF);
							num = 1;
							continue;
						case HatchStyle.BackwardDiagonal:
							spr\u1C3A.ᜈ(graphics, pdfPen, sizeF);
							num = 29;
							continue;
						case HatchStyle.Cross:
							spr\u1C3A.ᜉ(graphics, pdfPen, sizeF);
							num = 8;
							continue;
						case HatchStyle.DiagonalCross:
							spr\u1C3A.ᜇ(graphics, pdfPen, sizeF);
							spr\u1C3A.ᜈ(graphics, pdfPen, sizeF);
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								break;
							default:
								if (false)
								{
								}
								num = 0;
								continue;
							}
							break;
						case HatchStyle.LightDownwardDiagonal:
							spr\u1C3A.ᜄ(graphics, pdfPen, sizeF);
							num = 30;
							continue;
						case HatchStyle.LightUpwardDiagonal:
							spr\u1C3A.ᜂ(graphics, pdfPen, sizeF);
							num = 21;
							continue;
						case HatchStyle.DarkDownwardDiagonal:
							pdfPen.Width = 2f;
							spr\u1C3A.ᜄ(graphics, pdfPen, sizeF);
							num = 6;
							continue;
						case HatchStyle.DarkUpwardDiagonal:
							pdfPen.Width = 2f;
							spr\u1C3A.ᜂ(graphics, pdfPen, sizeF);
							num = 33;
							continue;
						case HatchStyle.LightVertical:
							spr\u1C3A.ᜅ(graphics, pdfPen, sizeF);
							num = 9;
							continue;
						case HatchStyle.LightHorizontal:
							spr\u1C3A.ᜆ(graphics, pdfPen, sizeF);
							num = 26;
							continue;
						case HatchStyle.DarkVertical:
							pdfPen.Width = 2f;
							spr\u1C3A.ᜅ(graphics, pdfPen, sizeF);
							num = 13;
							continue;
						case HatchStyle.DarkHorizontal:
							pdfPen.Width = 2f;
							spr\u1C3A.ᜆ(graphics, pdfPen, sizeF);
							num = 7;
							continue;
						case HatchStyle.DashedDownwardDiagonal:
							pdfPen.DashStyle = PdfDashStyle.Dash;
							spr\u1C3A.ᜄ(graphics, pdfPen, sizeF);
							num = 24;
							continue;
						case HatchStyle.DashedUpwardDiagonal:
							pdfPen.DashStyle = PdfDashStyle.Dash;
							spr\u1C3A.ᜂ(graphics, pdfPen, sizeF);
							num = 32;
							continue;
						case HatchStyle.DashedHorizontal:
							pdfPen.DashStyle = PdfDashStyle.Dash;
							spr\u1C3A.ᜆ(graphics, pdfPen, sizeF);
							num = 4;
							continue;
						case HatchStyle.DashedVertical:
							pdfPen.DashStyle = PdfDashStyle.Dash;
							spr\u1C3A.ᜅ(graphics, pdfPen, sizeF);
							num = 19;
							continue;
						case HatchStyle.LargeConfetti:
						case HatchStyle.Divot:
							goto IL_05BE;
						case HatchStyle.DiagonalBrick:
							spr\u1C3A.ᜇ(graphics, pdfPen, sizeF);
							spr\u1C3A.ᜁ(graphics, pdfPen, sizeF);
							num = 23;
							continue;
						case HatchStyle.HorizontalBrick:
							spr\u1C3A.ᜀ(graphics, pdfPen, sizeF);
							num = 14;
							continue;
						case HatchStyle.Weave:
							this.ᜃ(graphics, pdfPen, sizeF);
							num = 10;
							continue;
						case HatchStyle.DottedGrid:
							pdfPen.DashStyle = PdfDashStyle.Dot;
							spr\u1C3A.ᜉ(graphics, pdfPen, sizeF);
							num = 2;
							continue;
						case HatchStyle.DottedDiamond:
							pdfPen.DashStyle = PdfDashStyle.Dot;
							spr\u1C3A.ᜇ(graphics, pdfPen, sizeF);
							spr\u1C3A.ᜈ(graphics, pdfPen, sizeF);
							num = 28;
							continue;
						case HatchStyle.LargeCheckerBoard:
							spr\u1C3A.ᜀ(graphics, pdfPen, sizeF, 4);
							break;
						default:
							num = 25;
							continue;
						}
						num = 3;
						continue;
					case 17:
						goto IL_01F8;
					case 18:
						if (backgroundColor.A != 0)
						{
							num = 12;
							continue;
						}
						goto IL_03F5;
					case 19:
						goto IL_05BE;
					case 20:
						goto IL_03F5;
					case 21:
						goto IL_05BE;
					case 22:
						if (!backgroundColor.IsEmpty)
						{
							num = 15;
							continue;
						}
						goto IL_03F5;
					case 23:
						goto IL_05BE;
					case 24:
						goto IL_05BE;
					case 25:
						num = 17;
						continue;
					case 26:
						goto IL_05BE;
					case 27:
						goto IL_05BE;
					case 28:
						goto IL_05BE;
					case 29:
						goto IL_05BE;
					case 30:
						goto IL_05BE;
					case 31:
						goto IL_05BE;
					case 32:
						goto IL_05BE;
					case 33:
						goto IL_05BE;
					}
					break;
					IL_01F8:
					A_1 = 0.5f;
					pdfTilingBrush = null;
					num = 31;
					continue;
					IL_03F5:
					hatchStyle = A_0.HatchStyle;
					num = 16;
					continue;
					IL_05BE:
					num = 11;
				}
			}
			IL_05D9:
			return new PdfSolidBrush(foregroundColor);
		}
		}
	}

	// Token: 0x06003771 RID: 14193 RVA: 0x002CD1F4 File Offset: 0x002CC1F4
	internal static PdfRGBColor[] ᜀ(Color[] A_0)
	{
		switch (0)
		{
		default:
		{
			PdfRGBColor[] array;
			for (;;)
			{
				int num = A_0.Length;
				array = new PdfRGBColor[num];
				int num2 = 0;
				int num3 = 0;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						if (true)
						{
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0085;
						default:
							if (false)
							{
							}
							goto IL_0063;
						}
						break;
					case 1:
						goto IL_0063;
					case 2:
						return array;
					case 3:
						if (num2 >= num)
						{
							num3 = 2;
							continue;
						}
						goto IL_0085;
					}
					break;
					IL_0063:
					num3 = 3;
					continue;
					IL_0085:
					Color color = A_0[num2];
					array[num2] = color;
					num2++;
					num3 = 1;
				}
			}
			return array;
		}
		}
	}

	// Token: 0x06003772 RID: 14194 RVA: 0x002CD2B8 File Offset: 0x002CC2B8
	private PdfBrush ᜀ(PdfPen A_0)
	{
		PdfBrush pdfBrush;
		for (;;)
		{
			pdfBrush = A_0.Brush;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0030;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0030;
					default:
						goto IL_0062;
					}
					break;
				case 2:
					if (pdfBrush == null)
					{
						num = 0;
						continue;
					}
					return pdfBrush;
				}
				break;
				IL_0030:
				pdfBrush = new PdfSolidBrush(A_0.Color);
				if (true)
				{
				}
				num = 1;
			}
		}
		IL_0062:
		if (false)
		{
		}
		return pdfBrush;
	}

	// Token: 0x06003773 RID: 14195 RVA: 0x002CD33C File Offset: 0x002CC33C
	private PdfStringFormat ᜀ(StringFormat A_0)
	{
		int num = 13;
		PdfStringFormat pdfStringFormat;
		for (;;)
		{
			pdfStringFormat = null;
			int num2 = 3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
				{
					this.\u171E().ᜄ(string.Concat(new object[]
					{
						PdfNamedAction.b("\ud88a歷ﶎ\uf890ﶒ\uf294랖\udf98\uf49a\uef9c\uf29e삠힢薤\ue1a6얨쪪쪬\udcae记鎲", num),
						A_0.FormatFlags,
						PdfNamedAction.b("ꎊ", num),
						(int)A_0.FormatFlags,
						PdfNamedAction.b("ꊊ", num)
					}));
					this.\u171E().ᜄ(PdfNamedAction.b("쪊\ue18c\ue68e\uf690ﶒ\uf894\uf296\uf798\uef9aꞜ뾞", num) + A_0.Alignment);
					this.\u171E().ᜄ(PdfNamedAction.b("잊\ue48c\ue18e\uf490뎒풔ﮖ\uf098ﲚ\uf39c\uf29e쒠춢톤鶦覨", num) + A_0.LineAlignment);
					pdfStringFormat = new PdfStringFormat();
					pdfStringFormat.LineLimit = false;
					pdfStringFormat.Alignment = spr\u1C3A.ᜀ(A_0.Alignment);
					pdfStringFormat.LineAlignment = spr\u1C3A.ᜁ(A_0.LineAlignment);
					float num3;
					A_0.GetTabStops(out num3);
					pdfStringFormat.NoClip = true;
					pdfStringFormat.RightToLeft = (A_0.FormatFlags & StringFormatFlags.DirectionRightToLeft) != (StringFormatFlags)0;
					num2 = 2;
					continue;
				}
				case 1:
					return pdfStringFormat;
				case 2:
					if (pdfStringFormat.NoClip)
					{
						goto IL_01C6;
					}
					goto IL_0043;
				case 3:
					if (A_0 != null)
					{
						num2 = 0;
						continue;
					}
					return pdfStringFormat;
				case 4:
					pdfStringFormat.LineLimit = false;
					num2 = 5;
					continue;
				case 5:
					goto IL_0043;
				}
				break;
				IL_0043:
				pdfStringFormat.WordWrap = this.ᜀ(A_0.FormatFlags);
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_01C6:
					num2 = 4;
					break;
				default:
					if (false)
					{
					}
					num2 = 1;
					break;
				}
			}
		}
		return pdfStringFormat;
	}

	// Token: 0x06003774 RID: 14196 RVA: 0x002CD520 File Offset: 0x002CC520
	private PdfWordWrapType ᜀ(StringFormatFlags A_0)
	{
		PdfWordWrapType pdfWordWrapType;
		for (;;)
		{
			pdfWordWrapType = PdfWordWrapType.Word;
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0039;
					default:
						goto IL_0059;
					}
					break;
				case 1:
					goto IL_0039;
				case 2:
					if ((A_0 & StringFormatFlags.NoWrap) != (StringFormatFlags)0)
					{
						num = 1;
						continue;
					}
					return pdfWordWrapType;
				}
				break;
				IL_0039:
				pdfWordWrapType = PdfWordWrapType.None;
				num = 0;
			}
		}
		IL_0059:
		if (false)
		{
		}
		return pdfWordWrapType;
	}

	// Token: 0x06003775 RID: 14197 RVA: 0x002CD59C File Offset: 0x002CC59C
	internal static PdfVerticalAlignment ᜁ(StringAlignment A_0)
	{
		PdfVerticalAlignment pdfVerticalAlignment;
		for (;;)
		{
			pdfVerticalAlignment = PdfVerticalAlignment.Middle;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_009E;
				case 1:
					if (true)
					{
					}
					switch (A_0)
					{
					case StringAlignment.Near:
						pdfVerticalAlignment = PdfVerticalAlignment.Top;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A0;
						default:
							if (false)
							{
							}
							num = 4;
							continue;
						}
						break;
					case StringAlignment.Center:
						goto IL_009E;
					case StringAlignment.Far:
						pdfVerticalAlignment = PdfVerticalAlignment.Bottom;
						num = 3;
						continue;
					default:
						num = 5;
						continue;
					}
					break;
				case 2:
					return pdfVerticalAlignment;
				case 3:
					return pdfVerticalAlignment;
				case 4:
					return pdfVerticalAlignment;
				case 5:
					num = 0;
					continue;
				}
				break;
				IL_00A0:
				num = 2;
				continue;
				IL_009E:
				pdfVerticalAlignment = PdfVerticalAlignment.Middle;
				goto IL_00A0;
			}
		}
		return pdfVerticalAlignment;
	}

	// Token: 0x06003776 RID: 14198 RVA: 0x002CD658 File Offset: 0x002CC658
	internal static PdfTextAlignment ᜀ(StringAlignment A_0)
	{
		PdfTextAlignment pdfTextAlignment;
		for (;;)
		{
			pdfTextAlignment = PdfTextAlignment.Left;
			int num = 4;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					num = 2;
					continue;
				case 1:
					return pdfTextAlignment;
				case 2:
					goto IL_009E;
				case 3:
					return pdfTextAlignment;
				case 4:
					switch (A_0)
					{
					case StringAlignment.Near:
						goto IL_009E;
					case StringAlignment.Center:
						pdfTextAlignment = PdfTextAlignment.Center;
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00A0;
						default:
							if (false)
							{
							}
							num = 3;
							continue;
						}
						break;
					case StringAlignment.Far:
						pdfTextAlignment = PdfTextAlignment.Right;
						num = 5;
						continue;
					default:
						num = 0;
						continue;
					}
					break;
				case 5:
					return pdfTextAlignment;
				}
				break;
				IL_00A0:
				num = 1;
				continue;
				IL_009E:
				pdfTextAlignment = PdfTextAlignment.Left;
				goto IL_00A0;
			}
		}
		return pdfTextAlignment;
	}

	// Token: 0x06003777 RID: 14199 RVA: 0x002CD714 File Offset: 0x002CC714
	private PdfPen ᜀ(Pen A_0)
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
		return this.ᜀ(A_0, false);
	}

	// Token: 0x06003778 RID: 14200 RVA: 0x002CD758 File Offset: 0x002CC758
	private PdfPen ᜀ(Pen A_0, bool A_1)
	{
		PdfPen pdfPen;
		for (;;)
		{
			if (true)
			{
			}
			float num;
			pdfPen = this.ᜀ(A_0, out num, A_1);
			int num2 = 6;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_0076;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_009F;
					default:
						goto IL_00CB;
					}
					break;
				case 2:
					goto IL_009F;
				case 3:
					if (this.\u171D())
					{
						num2 = 4;
						continue;
					}
					this.\u171E().SetTransparency(num, num, PdfBlendMode.Normal);
					num2 = 5;
					continue;
				case 4:
					this.\u171E().SetTransparency(this.\u1712(), this.ᜍ(), this.ᜎ());
					num2 = 0;
					continue;
				case 5:
					return pdfPen;
				case 6:
					if (num == 0f)
					{
						num2 = 2;
						continue;
					}
					num2 = 3;
					continue;
				}
				break;
				IL_009F:
				pdfPen = new PdfPen(PdfBrushes.White);
				num2 = 1;
			}
		}
		IL_0076:
		return pdfPen;
		IL_00CB:
		if (false)
		{
		}
		return pdfPen;
	}

	// Token: 0x06003779 RID: 14201 RVA: 0x002CD854 File Offset: 0x002CC854
	private PdfBrush ᜀ(Brush A_0)
	{
		PdfBrush pdfBrush;
		for (;;)
		{
			PdfBlendMode pdfBlendMode = PdfBlendMode.Normal;
			float num;
			pdfBrush = this.ᜀ(A_0, out num);
			int num2 = 0;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (!this.\u171D())
					{
						this.\u171E().SetTransparency(num, num, pdfBlendMode);
						num2 = 3;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_007C;
					default:
						if (false)
						{
						}
						num2 = 2;
						continue;
					}
					break;
				case 1:
					goto IL_00A4;
				case 2:
					goto IL_007C;
				case 3:
					goto IL_007A;
				}
				break;
				IL_007C:
				this.\u171E().SetTransparency(this.\u1712(), this.ᜍ(), this.ᜎ());
				num2 = 1;
			}
		}
		IL_007A:
		IL_00A4:
		if (true)
		{
		}
		return pdfBrush;
	}

	// Token: 0x0600377A RID: 14202 RVA: 0x002CD910 File Offset: 0x002CC910
	private void ᜁ()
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
	}

	// Token: 0x0600377B RID: 14203 RVA: 0x002CD94C File Offset: 0x002CC94C
	private void ᜀ()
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
		this.ᜊ = true;
	}

	// Token: 0x0600377C RID: 14204 RVA: 0x002CD990 File Offset: 0x002CC990
	private void ᜀ(Pen A_0, PointF[] A_1, PointF[] A_2, bool A_3)
	{
		switch (0)
		{
		default:
		{
			int num = 11;
			for (;;)
			{
				PointF pointF;
				PointF pointF2;
				float num2;
				int num3;
				PointF[] array;
				float num4;
				GraphicsPath graphicsPath;
				float num5;
				switch (num)
				{
				case 0:
					if (A_3)
					{
						num = 13;
						continue;
					}
					pointF = A_1[A_1.Length - 2];
					pointF2 = A_1[A_1.Length - 1];
					num = 5;
					continue;
				case 1:
					num2 += 3.1415927f;
					num = 3;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						if (num3 >= A_2.Length)
						{
							num = 4;
							continue;
						}
						array[num3].X = A_2[num3].X * (A_0.Width - num4);
						array[num3].Y = A_2[num3].Y * A_0.Width;
						graphicsPath.AddLine(array[num3 - 1], array[num3]);
						num3++;
						num = 6;
						continue;
					}
					break;
				case 3:
					goto IL_01BB;
				case 4:
				{
					A_0.Width = num4;
					this.ᜀ(A_0, graphicsPath);
					PdfGraphicsState pdfGraphicsState;
					this.\u171E().Restore(pdfGraphicsState);
					num = 10;
					continue;
				}
				case 5:
					goto IL_02A9;
				case 6:
					goto IL_013C;
				case 7:
					goto IL_013C;
				case 8:
					goto IL_02A9;
				case 9:
				{
					PdfGraphicsState pdfGraphicsState = this.\u171E().Save();
					pointF = PointF.Empty;
					pointF2 = PointF.Empty;
					num = 0;
					continue;
				}
				case 10:
					goto IL_029C;
				case 12:
					if (num5 < 0f)
					{
						num = 1;
						continue;
					}
					goto IL_01BB;
				case 13:
					pointF = A_1[1];
					pointF2 = A_1[0];
					num = 8;
					continue;
				}
				if (A_2 != null)
				{
					num = 9;
					continue;
				}
				return;
				IL_013C:
				num = 2;
				continue;
				IL_01BB:
				this.\u171E().TranslateTransform(pointF2.X, pointF2.Y);
				this.\u171E().RotateTransform((float)((double)num2 * 180.0 / 3.141592653589793) + 90f);
				array = new PointF[A_2.Length];
				graphicsPath = new GraphicsPath();
				num4 = A_0.Width / 2f;
				array[0].X = A_2[0].X * (A_0.Width - num4);
				array[0].Y = A_2[0].Y * A_0.Width;
				num3 = 1;
				num = 7;
				continue;
				IL_02A9:
				float num6 = pointF.X - pointF2.X;
				float num7 = pointF.Y - pointF2.Y;
				float num8 = (float)Math.Sqrt((double)(num6 * num6 + num7 * num7));
				float num9 = num6 / num7;
				float num10 = num7 / num6;
				num2 = (float)Math.Atan((double)num10);
				num5 = num6 / num8;
				num = 12;
			}
			IL_029C:
			if (true)
			{
			}
			return;
		}
		}
	}

	// Token: 0x0600377D RID: 14205 RVA: 0x002CDCF4 File Offset: 0x002CCCF4
	private bool ᜀ(PointF[] A_0)
	{
		switch (0)
		{
		default:
		{
			bool flag;
			for (;;)
			{
				int num = A_0.Length;
				float x = A_0[0].X;
				flag = false;
				int num2 = 1;
				int num3 = 2;
				for (;;)
				{
					int num9;
					switch (num3)
					{
					case 0:
					{
						float num4 = A_0[1].X - A_0[0].X;
						float num5 = A_0[1].Y - A_0[0].Y;
						float num6 = num5 / num4;
						int num7 = 2;
						num3 = 1;
						continue;
					}
					case 1:
						goto IL_0186;
					case 2:
						goto IL_00F9;
					case 3:
					{
						int num7;
						if (num7 >= num)
						{
							num3 = 18;
							continue;
						}
						float num4 = A_0[num7].X - A_0[num7 - 1].X;
						float num5 = A_0[num7].Y - A_0[num7 - 1].Y;
						float num8 = num5 / num4;
						flag = false;
						num3 = 14;
						continue;
					}
					case 4:
						if (!flag)
						{
							num3 = 16;
							continue;
						}
						goto IL_0163;
					case 5:
						if (!flag)
						{
							num3 = 0;
							continue;
						}
						return flag;
					case 6:
						if (num2 >= num)
						{
							num3 = 8;
							continue;
						}
						flag = false;
						num3 = 10;
						continue;
					case 7:
						flag = true;
						num2++;
						num3 = 13;
						continue;
					case 8:
						goto IL_01E2;
					case 9:
						goto IL_01DD;
					case 10:
						if (x == A_0[num2].X)
						{
							num3 = 7;
							continue;
						}
						goto IL_01E2;
					case 11:
						goto IL_0285;
					case 12:
						goto IL_0163;
					case 13:
						goto IL_00F9;
					case 14:
					{
						float num6;
						float num8;
						if (Math.Abs(num6 - num8) <= 1E-45f)
						{
							if (true)
							{
							}
							num3 = 15;
							continue;
						}
						return flag;
					}
					case 15:
					{
						flag = true;
						int num7;
						num7++;
						num3 = 21;
						continue;
					}
					case 16:
					{
						float y = A_0[0].Y;
						num9 = 1;
						num3 = 11;
						continue;
					}
					case 17:
					{
						float y;
						if (y == A_0[num9].Y)
						{
							num3 = 9;
							continue;
						}
						goto IL_0163;
					}
					case 18:
						return flag;
					case 19:
						if (num9 >= num)
						{
							num3 = 12;
							continue;
						}
						flag = false;
						num3 = 17;
						continue;
					case 20:
						goto IL_0285;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_01DD;
						default:
							if (false)
							{
							}
							goto IL_0186;
						}
						break;
					}
					break;
					IL_00F9:
					num3 = 6;
					continue;
					IL_0163:
					num3 = 5;
					continue;
					IL_0186:
					num3 = 3;
					continue;
					IL_01DD:
					flag = true;
					num9++;
					num3 = 20;
					continue;
					IL_01E2:
					num3 = 4;
					continue;
					IL_0285:
					num3 = 19;
				}
			}
			return flag;
		}
		}
	}

	// Token: 0x0600377E RID: 14206 RVA: 0x002CDFFC File Offset: 0x002CCFFC
	internal static PdfLineCap ᜀ(LineCap A_0)
	{
		PdfLineCap pdfLineCap;
		for (;;)
		{
			pdfLineCap = PdfLineCap.Flat;
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					switch (A_0)
					{
					case LineCap.Flat:
						goto IL_009B;
					case LineCap.Square:
						pdfLineCap = PdfLineCap.Square;
						num = 1;
						continue;
					case LineCap.Round:
						pdfLineCap = PdfLineCap.Round;
						num = 4;
						continue;
					default:
						num = 2;
						continue;
					}
					break;
				case 1:
					return pdfLineCap;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return pdfLineCap;
					}
					if (false)
					{
					}
					num = 3;
					continue;
				case 3:
					goto IL_009B;
				case 4:
					return pdfLineCap;
				case 5:
					return pdfLineCap;
				}
				break;
				IL_009B:
				pdfLineCap = PdfLineCap.Flat;
				num = 5;
			}
		}
		return pdfLineCap;
	}

	// Token: 0x0600377F RID: 14207 RVA: 0x002CE0B4 File Offset: 0x002CD0B4
	internal static PdfLineJoin ᜀ(LineJoin A_0)
	{
		PdfLineJoin pdfLineJoin;
		for (;;)
		{
			pdfLineJoin = PdfLineJoin.Miter;
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return pdfLineJoin;
				case 1:
					switch (A_0)
					{
					case LineJoin.Miter:
					case LineJoin.MiterClipped:
						goto IL_009F;
					case LineJoin.Bevel:
						pdfLineJoin = PdfLineJoin.Bevel;
						num = 3;
						continue;
					case LineJoin.Round:
						pdfLineJoin = PdfLineJoin.Round;
						num = 4;
						continue;
					default:
						num = 2;
						continue;
					}
					break;
				case 2:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return pdfLineJoin;
					}
					if (false)
					{
					}
					num = 5;
					continue;
				case 3:
					return pdfLineJoin;
				case 4:
					return pdfLineJoin;
				case 5:
					goto IL_009F;
				}
				break;
				IL_009F:
				pdfLineJoin = PdfLineJoin.Miter;
				num = 0;
			}
		}
		return pdfLineJoin;
	}

	// Token: 0x06003780 RID: 14208 RVA: 0x002CE170 File Offset: 0x002CD170
	internal static PdfDashStyle ᜀ(DashStyle A_0)
	{
		PdfDashStyle pdfDashStyle;
		for (;;)
		{
			pdfDashStyle = PdfDashStyle.Solid;
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0097;
				case 1:
					goto IL_00E8;
				case 2:
					goto IL_0088;
				case 3:
					switch (A_0)
					{
					case DashStyle.Solid:
						goto IL_008A;
					case DashStyle.Dash:
						pdfDashStyle = PdfDashStyle.Dash;
						num = 1;
						continue;
					case DashStyle.Dot:
						pdfDashStyle = PdfDashStyle.Dot;
						num = 7;
						continue;
					case DashStyle.DashDot:
						pdfDashStyle = PdfDashStyle.DashDot;
						num = 8;
						continue;
					case DashStyle.DashDotDot:
						pdfDashStyle = PdfDashStyle.DashDotDot;
						num = 5;
						continue;
					case DashStyle.Custom:
						pdfDashStyle = PdfDashStyle.Custom;
						num = 2;
						continue;
					default:
						num = 4;
						continue;
					}
					break;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0079;
					default:
						if (false)
						{
						}
						num = 6;
						continue;
					}
					break;
				case 5:
					goto IL_006A;
				case 6:
					goto IL_008A;
				case 7:
					goto IL_00CF;
				case 8:
					goto IL_0079;
				}
				break;
				IL_008A:
				pdfDashStyle = PdfDashStyle.Solid;
				num = 0;
			}
		}
		IL_006A:
		IL_0079:
		IL_0088:
		IL_0097:
		IL_00CF:
		return pdfDashStyle;
		IL_00E8:
		if (true)
		{
		}
		return pdfDashStyle;
	}

	// Token: 0x06003781 RID: 14209 RVA: 0x002CE270 File Offset: 0x002CD270
	private static spr᱄ ᜀ(Matrix A_0)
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
		spr᱄ spr᱄ = new spr᱄();
		spr᱄ spr᱄2 = new spr᱄();
		spr᱄2.ᜀ(A_0);
		spr᱄.ᜂ(1f, -1f);
		spr᱄.ᜀ(spr᱄2);
		spr᱄.ᜂ(1f, -1f);
		return spr᱄;
	}

	// Token: 0x06003782 RID: 14210 RVA: 0x002CE2E8 File Offset: 0x002CD2E8
	private static spr᱄ ᜀ(Matrix A_0, float A_1)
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
		spr᱄ spr᱄ = new spr᱄();
		spr᱄ spr᱄2 = new spr᱄();
		spr᱄2.ᜀ(A_0);
		spr᱄.ᜂ(A_1, -A_1);
		spr᱄.ᜀ(spr᱄2);
		spr᱄.ᜂ(1f, -1f);
		return spr᱄;
	}

	// Token: 0x06003783 RID: 14211 RVA: 0x002CE358 File Offset: 0x002CD358
	private static void ᜉ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		float num = A_2.Width / 2f;
		float num2 = A_2.Height / 2f;
		A_0.DrawLine(A_1, num, 0f, num, A_2.Height);
		A_0.DrawLine(A_1, 0f, num2, A_2.Width, num2);
	}

	// Token: 0x06003784 RID: 14212 RVA: 0x002CE3DC File Offset: 0x002CD3DC
	private static void ᜈ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		A_0.DrawLine(A_1, A_2.Width, 0f, 0f, A_2.Height);
		A_0.DrawLine(A_1, -1f, 1f, 1f, -1f);
		A_0.DrawLine(A_1, A_2.Width - 1f, A_2.Height + 1f, A_2.Width + 1f, A_2.Height - 1f);
	}

	// Token: 0x06003785 RID: 14213 RVA: 0x002CE48C File Offset: 0x002CD48C
	private static void ᜇ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		A_0.DrawLine(A_1, 0f, 0f, A_2.Width, A_2.Height);
		A_0.DrawLine(A_1, -1f, -1f, 1f, 1f);
		A_0.DrawLine(A_1, A_2.Width - 1f, A_2.Height - 1f, A_2.Width + 1f, A_2.Height + 1f);
	}

	// Token: 0x06003786 RID: 14214 RVA: 0x002CE53C File Offset: 0x002CD53C
	private static void ᜆ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		float num = 0f;
		float num2 = A_2.Height / 2f;
		float height = A_2.Height;
		A_0.DrawLine(A_1, 0f, num, A_2.Width, num);
		A_0.DrawLine(A_1, 0f, num2, A_2.Width, num2);
		A_0.DrawLine(A_1, 0f, height, A_2.Width, height);
	}

	// Token: 0x06003787 RID: 14215 RVA: 0x002CE5D4 File Offset: 0x002CD5D4
	private static void ᜅ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		float num = 0f;
		float num2 = A_2.Height / 2f;
		float height = A_2.Height;
		A_0.DrawLine(A_1, num, 0f, num, A_2.Height);
		A_0.DrawLine(A_1, num2, 0f, num2, A_2.Height);
		A_0.DrawLine(A_1, height, 0f, height, A_2.Height);
	}

	// Token: 0x06003788 RID: 14216 RVA: 0x002CE66C File Offset: 0x002CD66C
	private static void ᜄ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		float num = A_2.Height / 2f;
		float num2 = A_2.Width / 2f;
		A_0.DrawLine(A_1, 0f, 0f, A_2.Width, A_2.Height);
		A_0.DrawLine(A_1, 0f, num, num2, A_2.Height);
		A_0.DrawLine(A_1, num2, 0f, A_2.Width, num);
		A_0.DrawLine(A_1, -1f, -1f, 1f, 1f);
		A_0.DrawLine(A_1, A_2.Width - 1f, A_2.Height - 1f, A_2.Width + 1f, A_2.Height + 1f);
	}

	// Token: 0x06003789 RID: 14217 RVA: 0x002CE764 File Offset: 0x002CD764
	private void ᜃ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		A_0.TranslateTransform(-0.5f, -0.5f);
		A_0.DrawLine(A_1, new PointF(0f, 0f), new PointF(0.5f, 0.5f));
		A_0.DrawLine(A_1, new PointF(0f, 1f), new PointF(1f, 0f));
		A_0.DrawLine(A_1, new PointF(0f, 5f), new PointF(5f, 0f));
		A_0.DrawLine(A_1, new PointF(0f, 4f), new PointF(5f, 9f));
		A_0.DrawLine(A_1, new PointF(2.5f, 2.5f), new PointF(9f, 9f));
		A_0.DrawLine(A_1, new PointF(4f, 0f), new PointF(6.5f, 2.5f));
		A_0.DrawLine(A_1, new PointF((float)(6.5 - Math.Sqrt(0.125)), (float)(2.5 + Math.Sqrt(0.125))), new PointF(9f, 0f));
		A_0.DrawLine(A_1, new PointF(6.5f, 6.5f), new PointF(9f, 4f));
		A_0.DrawLine(A_1, new PointF(2.5f, 6.5f), new PointF(0.5f, 8.5f));
	}

	// Token: 0x0600378A RID: 14218 RVA: 0x002CE924 File Offset: 0x002CD924
	private static void ᜂ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		float num = A_2.Height / 2f;
		float num2 = A_2.Width / 2f;
		A_0.DrawLine(A_1, A_2.Width, 0f, 0f, A_2.Height);
		A_0.DrawLine(A_1, 0f, num, num2, 0f);
		A_0.DrawLine(A_1, num2, A_2.Height, A_2.Width, num);
		A_0.DrawLine(A_1, -1f, 1f, 1f, -1f);
		A_0.DrawLine(A_1, A_2.Width - 1f, A_2.Height + 1f, A_2.Width + 1f, A_2.Height - 1f);
	}

	// Token: 0x0600378B RID: 14219 RVA: 0x002CEA1C File Offset: 0x002CDA1C
	private static void ᜁ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		float num = A_2.Width / 2f;
		float num2 = A_2.Height / 2f;
		A_0.DrawLine(A_1, num, num2, A_2.Width, A_2.Height);
	}

	// Token: 0x0600378C RID: 14220 RVA: 0x002CEA8C File Offset: 0x002CDA8C
	private static void ᜀ(PdfCanvas A_0, PdfPen A_1, SizeF A_2)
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
		float num = A_2.Width / 2f;
		float num2 = A_2.Height / 2f;
		A_0.DrawLine(A_1, 0f, 0f, A_2.Width, 0f);
		A_0.DrawLine(A_1, 0f, A_2.Height, A_2.Width, A_2.Height);
		A_0.DrawLine(A_1, 0f, num2, A_2.Width, num2);
		A_0.DrawLine(A_1, num, 0f, num, num2);
		A_0.DrawLine(A_1, 0f, num2, 0f, A_2.Height);
		A_0.DrawLine(A_1, A_2.Width, num2, A_2.Width, A_2.Height);
	}

	// Token: 0x0600378D RID: 14221 RVA: 0x002CEB7C File Offset: 0x002CDB7C
	private static void ᜀ(PdfCanvas A_0, PdfPen A_1, SizeF A_2, int A_3)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = (int)(A_2.Width / (float)A_3);
				int num2 = (int)(A_2.Height / (float)A_3);
				PdfSolidBrush pdfSolidBrush = new PdfSolidBrush(A_1.Color);
				int num3 = 0;
				int num4 = 1;
				for (;;)
				{
					switch (num4)
					{
					case 0:
					{
						int num5;
						if (num5 >= num)
						{
							num4 = 6;
							continue;
						}
						float num6 = (float)(num5 * A_3);
						float num7;
						A_0.DrawRectangle(pdfSolidBrush, num6, num7, (float)A_3, (float)A_3);
						num5++;
						num4 = 7;
						continue;
					}
					case 1:
						if (true)
						{
						}
						goto IL_00B2;
					case 2:
						goto IL_00B2;
					case 3:
						goto IL_007F;
					case 4:
					{
						if (num3 >= num2)
						{
							num4 = 5;
							continue;
						}
						float num7 = (float)(num3 * A_3);
						int num5 = 0;
						num4 = 3;
						continue;
					}
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_00B2;
						default:
							goto IL_00EE;
						}
						break;
					case 6:
						num3++;
						num4 = 2;
						continue;
					case 7:
						goto IL_007F;
					}
					break;
					IL_007F:
					num4 = 0;
					continue;
					IL_00B2:
					num4 = 4;
				}
			}
			IL_00EE:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x0600378E RID: 14222 RVA: 0x002CECAC File Offset: 0x002CDCAC
	private string ᜀ(Font A_0)
	{
		int num = 8;
		switch (0)
		{
		default:
		{
			RegistryKey registryKey;
			string[] valueNames;
			string environmentVariable;
			int num2;
			for (;;)
			{
				string text = PdfNamedAction.b("햅잇첉\ud88b\ud98d톏삑톓쪕햗\uf399ﾛ\uec9d쾟톡쮣삥\udca7\uf6a9ﮫ잭\udeaf횱\udbb3솵쮷骹\uf2bb\ueabd鲿臁뇃듅뫇꿉ꋋ뫍蛏럑ꛓꗕ뇗뗙닛苝ꛟ跡諣鋥鯧", num);
				registryKey = Registry.LocalMachine.OpenSubKey(text, false);
				valueNames = registryKey.GetValueNames();
				environmentVariable = Environment.GetEnvironmentVariable(PdfNamedAction.b("햅\uf187黎\uf88b\ueb8dﶏ삑ﮓ秊\uec97", num));
				string text2 = string.Format(PdfNamedAction.b("ﶅ뢇\uf789겋\uf58dꆏ\uef91", num), A_0.Name, this.ᜀ(A_0.Style));
				num2 = 0;
				int num3 = valueNames.Length;
				int num4 = 1;
				for (;;)
				{
					switch (num4)
					{
					case 0:
						if (valueNames[num2].Contains(text2))
						{
							goto IL_0113;
						}
						num2++;
						num4 = 3;
						continue;
					case 1:
						goto IL_0147;
					case 2:
						goto IL_0165;
					case 3:
						if (true)
						{
						}
						goto IL_0147;
					case 4:
						if (num2 >= num3)
						{
							num4 = 2;
							continue;
						}
						num4 = 0;
						continue;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0113;
						}
						goto Block_1;
					}
					break;
					IL_0113:
					num4 = 5;
					continue;
					IL_0147:
					num4 = 4;
				}
			}
			Block_1:
			if (false)
			{
			}
			string text3 = registryKey.GetValue(valueNames[num2]).ToString();
			return string.Format(PdfNamedAction.b("ﶅ뢇\uf789킋좍ﾏﲑ\ue093\ue595쒗\ue199궛\ue39d", num), environmentVariable, text3);
			IL_0165:
			return string.Empty;
		}
		}
	}

	// Token: 0x0600378F RID: 14223 RVA: 0x002CEE28 File Offset: 0x002CDE28
	private string ᜀ(FontStyle A_0)
	{
		int num = 1;
		string text;
		for (;;)
		{
			text = "";
			int num2 = 7;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					text = PdfNamedAction.b("㵾\uee80\uef82\ue184", num);
					num2 = 8;
					continue;
				case 1:
					goto IL_00DC;
				case 2:
					if (A_0 == FontStyle.Italic)
					{
						num2 = 6;
						continue;
					}
					num2 = 5;
					continue;
				case 3:
					text = PdfNamedAction.b("㵾\uee80\uef82\ue184Ꞇ삈ﾊ\uec8c\ue38e\uf890\uf092", num);
					num2 = 1;
					continue;
				case 4:
					goto IL_00DC;
				case 5:
					if (true)
					{
					}
					if (A_0 == (FontStyle.Bold | FontStyle.Italic))
					{
						num2 = 3;
						continue;
					}
					goto IL_00DC;
				case 6:
					goto IL_006F;
				case 7:
					if (A_0 == FontStyle.Bold)
					{
						num2 = 0;
						continue;
					}
					num2 = 2;
					continue;
				case 8:
					goto IL_00DC;
				}
				break;
				IL_006F:
				text = PdfNamedAction.b("㙾\uf580\ue282\ue984\uee86\uea88", num);
				num2 = 4;
				continue;
				IL_00DC:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006F;
				}
				goto Block_4;
			}
		}
		Block_4:
		if (false)
		{
		}
		return text;
	}

	// Token: 0x06003790 RID: 14224 RVA: 0x002CEF38 File Offset: 0x002CDF38
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1C3A()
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
		spr\u1C3A.ᜀ = new Bitmap(1, 1);
	}

	// Token: 0x040029B5 RID: 10677
	[ThreadStatic]
	private static Image ᜀ;

	// Token: 0x040029B6 RID: 10678
	private PdfCanvas ᜁ;

	// Token: 0x040029B7 RID: 10679
	private Graphics ᜂ;

	// Token: 0x040029B8 RID: 10680
	private spr᱄ ᜃ;

	// Token: 0x040029B9 RID: 10681
	private bool ᜄ;

	// Token: 0x040029BA RID: 10682
	private bool ᜅ;

	// Token: 0x040029BB RID: 10683
	private PdfUnitConvertor ᜆ;

	// Token: 0x040029BC RID: 10684
	private PdfUnitConvertor ᜇ;

	// Token: 0x040029BD RID: 10685
	private Hashtable ᜈ;

	// Token: 0x040029BE RID: 10686
	private PdfGraphicsState ᜉ;

	// Token: 0x040029BF RID: 10687
	private bool ᜊ;

	// Token: 0x040029C0 RID: 10688
	private long ᜋ;

	// Token: 0x040029C1 RID: 10689
	private bool ᜌ;

	// Token: 0x040029C2 RID: 10690
	private bool ᜍ;

	// Token: 0x040029C3 RID: 10691
	private bool ᜎ;

	// Token: 0x040029C4 RID: 10692
	private List<string> ᜏ;

	// Token: 0x040029C5 RID: 10693
	private float ᜐ;

	// Token: 0x040029C6 RID: 10694
	private float ᜑ;

	// Token: 0x040029C7 RID: 10695
	private bool \u1712;

	// Token: 0x040029C8 RID: 10696
	private PdfBlendMode \u1713;

	// Token: 0x040029C9 RID: 10697
	private bool \u1714;

	// Token: 0x040029CA RID: 10698
	private bool \u1715;

	// Token: 0x040029CB RID: 10699
	private object \u1716;

	// Token: 0x040029CC RID: 10700
	private RectangleF \u1717;
}
