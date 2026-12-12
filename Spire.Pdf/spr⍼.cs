using System;
using Spire.Pdf.General.Paper.Base;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Effects;

// Token: 0x0200043E RID: 1086
internal abstract class spr\u237C : spr\u1945
{
	// Token: 0x06001BA8 RID: 7080 RVA: 0x00155F40 File Offset: 0x00154F40
	protected spr\u237C(spr\u1735 A_0)
	{
		this.ᜀ = A_0;
	}

	// Token: 0x06001BA9 RID: 7081 RVA: 0x00155F5C File Offset: 0x00154F5C
	public virtual void ᜀ(spr\u2025 A_0, FileFormat A_1, sprᲥ A_2)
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

	// Token: 0x06001BAA RID: 7082 RVA: 0x00155F98 File Offset: 0x00154F98
	public virtual void ᜀ(spr\u1B70 A_0, sprᲥ A_1)
	{
		int num = 8;
		for (;;)
		{
			switch (num)
			{
			case 0:
				A_0.ᜆ().ᜀ(this.ᜀ((spr\u253E)A_0.ᜆ().ᜌ(), A_1));
				num = 6;
				continue;
			case 1:
				A_0.ᜀ(this.ᜀ((spr\u253E)A_0.ᜅ(), A_1));
				num = 5;
				continue;
			case 2:
				num = 7;
				continue;
			case 3:
				if (A_0.ᜅ() != null)
				{
					num = 9;
					continue;
				}
				return;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00CB;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					if (A_0.ᜅ() is spr\u253E)
					{
						num = 1;
						continue;
					}
					return;
				}
				break;
			case 5:
				return;
			case 6:
				goto IL_0093;
			case 7:
				goto IL_00CB;
			case 9:
				num = 4;
				continue;
			}
			if (A_0.ᜆ() != null)
			{
				num = 2;
				continue;
			}
			IL_0093:
			num = 3;
			continue;
			IL_00CB:
			if (!(A_0.ᜆ().ᜌ() is spr\u253E))
			{
				goto IL_0093;
			}
			num = 0;
		}
	}

	// Token: 0x06001BAB RID: 7083 RVA: 0x001560E8 File Offset: 0x001550E8
	DmlEffectOrder spr\u1945.ᜂ()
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
		return DmlEffectOrder.UnsupportedEffect;
	}

	// Token: 0x06001BAC RID: 7084 RVA: 0x00156124 File Offset: 0x00155124
	protected virtual spr\u253E ᜀ(spr\u253E A_0, sprᲥ A_1)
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
		return A_0;
	}

	// Token: 0x06001BAD RID: 7085 RVA: 0x00156160 File Offset: 0x00155160
	internal virtual spr\u25BF ᜂ(sprᲥ A_0)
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
		return new spr\u25BF(this, A_0);
	}

	// Token: 0x04001933 RID: 6451
	protected readonly spr\u1735 ᜀ;
}
