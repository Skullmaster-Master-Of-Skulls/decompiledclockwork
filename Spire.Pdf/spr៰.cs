using System;
using System.Drawing;

// Token: 0x02000B98 RID: 2968
internal class spr\u17F0 : spr᪑, spr\u24AB, spr\u24D4
{
	// Token: 0x06005CBD RID: 23741 RVA: 0x004A0EB4 File Offset: 0x0049FEB4
	public spr\u17F0()
	{
	}

	// Token: 0x06005CBE RID: 23742 RVA: 0x004A0EC8 File Offset: 0x0049FEC8
	public spr\u17F0(spr\u1A68 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06005CBF RID: 23743 RVA: 0x004A0EE4 File Offset: 0x0049FEE4
	public spr\u17F0(PointF A_0, PointF A_1, PointF A_2, PointF A_3)
	{
		this.ᜀ = default(spr\u1A68);
		this.ᜀ.ᜁ(A_0);
		this.ᜀ.ᜃ(A_1);
		this.ᜀ.ᜂ(A_2);
		this.ᜀ.ᜀ(A_3);
	}

	// Token: 0x06005CC0 RID: 23744 RVA: 0x004A0F34 File Offset: 0x0049FF34
	public spr\u17F0(PointF[] A_0)
		: this(A_0[0], A_0[1], A_0[2], A_0[3])
	{
	}

	// Token: 0x06005CC1 RID: 23745 RVA: 0x004A0F78 File Offset: 0x0049FF78
	public spr\u17F0(PointF A_0, PointF A_1, PointF A_2)
	{
		this.ᜀ = new spr\u1A68(A_0, A_1, A_2);
	}

	// Token: 0x06005CC2 RID: 23746 RVA: 0x004A0F9C File Offset: 0x0049FF9C
	public spr\u1A68 ᜀ()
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

	// Token: 0x06005CC3 RID: 23747 RVA: 0x004A0FE0 File Offset: 0x0049FFE0
	public void ᜀ(spr\u1A68 A_0)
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
		this.ᜀ = A_0;
	}

	// Token: 0x06005CC4 RID: 23748 RVA: 0x004A1024 File Offset: 0x004A0024
	public spr᪑ ᜁ()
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
		spr\u1A68 spr_u1A = default(spr\u1A68);
		spr_u1A.ᜁ(new PointF(this.ᜀ.ᜂ().X, this.ᜀ.ᜂ().Y));
		spr_u1A.ᜀ(new PointF(this.ᜀ.ᜀ().X, this.ᜀ.ᜀ().Y));
		spr_u1A.ᜃ(new PointF(this.ᜀ.ᜄ().X, this.ᜀ.ᜄ().Y));
		spr_u1A.ᜂ(new PointF(this.ᜀ.ᜃ().X, this.ᜀ.ᜃ().Y));
		return new spr\u17F0(spr_u1A)
		{
			ᜀ = spr_u1A
		};
	}

	// Token: 0x06005CC5 RID: 23749 RVA: 0x004A1144 File Offset: 0x004A0144
	public void ᜀ(spr\u25FD A_0)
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
		PointF[] array = new PointF[]
		{
			this.ᜀ.ᜂ(),
			this.ᜀ.ᜄ(),
			this.ᜀ.ᜃ(),
			this.ᜀ.ᜀ()
		};
		A_0.ᜀ(array);
		this.ᜀ.ᜁ(array[0]);
		this.ᜀ.ᜃ(array[1]);
		this.ᜀ.ᜂ(array[2]);
		this.ᜀ.ᜀ(array[3]);
	}

	// Token: 0x06005CC6 RID: 23750 RVA: 0x004A1248 File Offset: 0x004A0248
	public override void ᜀ(sprᢿ A_0)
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
		A_0.ᜀ(this);
	}

	// Token: 0x06005CC7 RID: 23751 RVA: 0x004A128C File Offset: 0x004A028C
	public override spr᪑ ᜄ()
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
		return this.ᜁ();
	}

	// Token: 0x04003FFF RID: 16383
	private new spr\u1A68 ᜀ;
}
