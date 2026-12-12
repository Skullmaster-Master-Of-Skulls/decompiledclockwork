using System;
using System.Drawing;
using System.IO;

// Token: 0x02000AD0 RID: 2768
internal class sprἘ
{
	// Token: 0x06005692 RID: 22162 RVA: 0x004571A8 File Offset: 0x004561A8
	internal Rectangle ᜆ()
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

	// Token: 0x06005693 RID: 22163 RVA: 0x004571EC File Offset: 0x004561EC
	internal Rectangle ᜂ()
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

	// Token: 0x06005694 RID: 22164 RVA: 0x00457230 File Offset: 0x00456230
	internal RectangleF ᜇ()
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
		return new RectangleF((float)this.ᜀ((double)this.ᜁ.X, this.ᜁ()), (float)this.ᜀ((double)this.ᜁ.Y, this.ᜀ()), (float)this.ᜀ((double)this.ᜁ.Width, this.ᜁ()), (float)this.ᜀ((double)this.ᜁ.Height, this.ᜀ()));
	}

	// Token: 0x06005695 RID: 22165 RVA: 0x004572D4 File Offset: 0x004562D4
	private double ᜁ()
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
		return (double)this.ᜅ / (double)this.ᜄ;
	}

	// Token: 0x06005696 RID: 22166 RVA: 0x00457320 File Offset: 0x00456320
	private double ᜀ()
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
		return (double)this.ᜃ / (double)this.ᜂ;
	}

	// Token: 0x06005697 RID: 22167 RVA: 0x0045736C File Offset: 0x0045636C
	internal float ᜃ()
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
		return (float)(this.ᜁ() * 25.4);
	}

	// Token: 0x06005698 RID: 22168 RVA: 0x004573B8 File Offset: 0x004563B8
	internal float ᜅ()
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
		return (float)(this.ᜀ() * 25.4);
	}

	// Token: 0x06005699 RID: 22169 RVA: 0x00457404 File Offset: 0x00456404
	internal SizeF ᜄ()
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
		return new SizeF((float)this.ᜅ, (float)this.ᜃ);
	}

	// Token: 0x0600569A RID: 22170 RVA: 0x00457454 File Offset: 0x00456454
	internal void ᜀ(BinaryReader A_0)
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
		A_0.ReadUInt32();
		uint num = A_0.ReadUInt32();
		int num2 = A_0.ReadInt32();
		int num3 = A_0.ReadInt32();
		int num4 = A_0.ReadInt32();
		int num5 = A_0.ReadInt32();
		this.ᜀ = Rectangle.FromLTRB(num2, num3, num4, num5);
		num2 = A_0.ReadInt32();
		num3 = A_0.ReadInt32();
		num4 = A_0.ReadInt32();
		num5 = A_0.ReadInt32();
		this.ᜁ = Rectangle.FromLTRB(num2, num3, num4, num5);
		A_0.ReadUInt32();
		A_0.ReadUInt32();
		A_0.ReadUInt32();
		A_0.ReadUInt32();
		A_0.ReadUInt16();
		A_0.ReadUInt16();
		A_0.ReadUInt32();
		A_0.ReadUInt32();
		A_0.ReadUInt32();
		this.ᜅ = A_0.ReadInt32();
		this.ᜃ = A_0.ReadInt32();
		this.ᜄ = A_0.ReadInt32();
		this.ᜂ = A_0.ReadInt32();
		A_0.BaseStream.Position = (long)((ulong)num);
	}

	// Token: 0x0600569B RID: 22171 RVA: 0x00457574 File Offset: 0x00456574
	private int ᜀ(double A_0, double A_1)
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
		return spr\u2109.ᜂ(A_0 / 100.0 * A_1);
	}

	// Token: 0x04003D9E RID: 15774
	private Rectangle ᜀ = Rectangle.Empty;

	// Token: 0x04003D9F RID: 15775
	private Rectangle ᜁ = Rectangle.Empty;

	// Token: 0x04003DA0 RID: 15776
	private int ᜂ;

	// Token: 0x04003DA1 RID: 15777
	private int ᜃ;

	// Token: 0x04003DA2 RID: 15778
	private int ᜄ;

	// Token: 0x04003DA3 RID: 15779
	private int ᜅ;
}
