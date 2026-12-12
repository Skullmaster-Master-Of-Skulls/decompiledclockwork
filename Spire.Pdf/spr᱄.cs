using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Text;

// Token: 0x02000832 RID: 2098
internal class spr᱄ : ICloneable
{
	// Token: 0x0600403B RID: 16443 RVA: 0x00337B68 File Offset: 0x00336B68
	public float ᜅ()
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
		return this.ᜂ.OffsetX;
	}

	// Token: 0x0600403C RID: 16444 RVA: 0x00337BB0 File Offset: 0x00336BB0
	public float ᜁ()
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
		return this.ᜂ.OffsetY;
	}

	// Token: 0x0600403D RID: 16445 RVA: 0x00337BF8 File Offset: 0x00336BF8
	protected internal Matrix ᜄ()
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

	// Token: 0x0600403E RID: 16446 RVA: 0x00337C3C File Offset: 0x00336C3C
	protected internal void ᜀ(Matrix A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0052;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				this.ᜂ = A_0;
				goto IL_0052;
			case 2:
				return;
			}
			if (this.ᜂ != A_0)
			{
				num = 1;
				continue;
			}
			break;
			IL_0052:
			if (true)
			{
			}
			num = 2;
		}
	}

	// Token: 0x0600403F RID: 16447 RVA: 0x00337CB8 File Offset: 0x00336CB8
	public spr᱄()
	{
		this.ᜂ = new Matrix();
	}

	// Token: 0x06004040 RID: 16448 RVA: 0x00337CD8 File Offset: 0x00336CD8
	public void ᜀ(SizeF A_0)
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
		this.ᜀ(A_0.Width, A_0.Height);
	}

	// Token: 0x06004041 RID: 16449 RVA: 0x00337D28 File Offset: 0x00336D28
	public void ᜀ(float A_0, float A_1)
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
		this.ᜂ.Translate(A_0, A_1);
	}

	// Token: 0x06004042 RID: 16450 RVA: 0x00337D70 File Offset: 0x00336D70
	public void ᜁ(SizeF A_0)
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
		this.ᜂ(A_0.Width, A_0.Height);
	}

	// Token: 0x06004043 RID: 16451 RVA: 0x00337DC0 File Offset: 0x00336DC0
	public void ᜂ(float A_0, float A_1)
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
		this.ᜂ.Scale(A_0, A_1);
	}

	// Token: 0x06004044 RID: 16452 RVA: 0x00337E08 File Offset: 0x00336E08
	public void ᜂ(float A_0)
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
		this.ᜂ.Rotate(A_0);
	}

	// Token: 0x06004045 RID: 16453 RVA: 0x00337E50 File Offset: 0x00336E50
	public void ᜂ(SizeF A_0)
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
		this.ᜃ(A_0.Width, A_0.Height);
	}

	// Token: 0x06004046 RID: 16454 RVA: 0x00337EA0 File Offset: 0x00336EA0
	public void ᜃ(float A_0, float A_1)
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
		float num = (float)Math.Tan(spr᱄.ᜁ(A_0));
		float num2 = (float)Math.Tan(spr᱄.ᜁ(A_1));
		Matrix matrix = new Matrix(1f, num, num2, 1f, 0f, 0f);
		this.ᜂ.Multiply(matrix);
	}

	// Token: 0x06004047 RID: 16455 RVA: 0x00337F20 File Offset: 0x00336F20
	public void ᜁ(float A_0, float A_1)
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
		this.ᜂ.Shear(A_0, A_1);
	}

	// Token: 0x06004048 RID: 16456 RVA: 0x00337F68 File Offset: 0x00336F68
	public void ᜀ(float A_0, PointF A_1)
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
		this.ᜂ.RotateAt(A_0, A_1);
	}

	// Token: 0x06004049 RID: 16457 RVA: 0x00337FB0 File Offset: 0x00336FB0
	public virtual string ᜂ()
	{
		switch (0)
		{
		default:
		{
			StringBuilder stringBuilder;
			for (;;)
			{
				stringBuilder = new StringBuilder();
				char c = ' ';
				int num = 0;
				int num2 = this.ᜂ.Elements.Length;
				if (true)
				{
				}
				int num3 = 3;
				for (;;)
				{
					switch (num3)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0053;
						default:
							if (false)
							{
							}
							goto IL_0053;
						}
						break;
					case 1:
						goto IL_0069;
					case 2:
						if (num >= num2)
						{
							num3 = 1;
							continue;
						}
						stringBuilder.Append(spr\u22BC.ᜀ(this.ᜂ.Elements[num]));
						stringBuilder.Append(c);
						num++;
						num3 = 0;
						continue;
					case 3:
						goto IL_0053;
					}
					break;
					IL_0053:
					num3 = 2;
				}
			}
			IL_0069:
			return stringBuilder.ToString();
		}
		}
	}

	// Token: 0x0600404A RID: 16458 RVA: 0x00338088 File Offset: 0x00337088
	protected internal void ᜀ(spr᱄ A_0)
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
		this.ᜂ.Multiply(A_0.ᜄ());
	}

	// Token: 0x0600404B RID: 16459 RVA: 0x003380D4 File Offset: 0x003370D4
	public static double ᜁ(float A_0)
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
		return 0.017453292519943295 * (double)A_0;
	}

	// Token: 0x0600404C RID: 16460 RVA: 0x0033811C File Offset: 0x0033711C
	public static double ᜀ(float A_0)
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
		return 57.29577951308232 * (double)A_0;
	}

	// Token: 0x0600404D RID: 16461 RVA: 0x00338164 File Offset: 0x00337164
	internal spr᱄ ᜀ()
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
		spr᱄ spr᱄ = base.MemberwiseClone() as spr᱄;
		spr᱄.ᜂ = this.ᜂ.Clone();
		return spr᱄;
	}

	// Token: 0x0600404E RID: 16462 RVA: 0x003381C0 File Offset: 0x003371C0
	object ICloneable.ᜃ()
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
		return this.ᜀ();
	}

	// Token: 0x04002DCC RID: 11724
	private const double ᜀ = 0.017453292519943295;

	// Token: 0x04002DCD RID: 11725
	private const double ᜁ = 57.29577951308232;

	// Token: 0x04002DCE RID: 11726
	private Matrix ᜂ;
}
