using System;
using System.Collections;
using Spire.Pdf.General.Paper.Drawing.Rendering.BasicLayout;

// Token: 0x02000990 RID: 2448
internal class spr\u2250 : spr\u192D
{
	// Token: 0x06004B59 RID: 19289 RVA: 0x003C20E4 File Offset: 0x003C10E4
	public ArrayList ᜀ(ArrayList A_0, sprᤄ A_1)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00EB:
			num = 4;
			break;
		default:
			if (false)
			{
			}
			goto IL_0048;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				goto IL_00AA;
			case 1:
				goto IL_0061;
			case 2:
				if (true)
				{
				}
				goto IL_00AA;
			case 3:
				if (this.ᜁ >= this.ᜄ.Count)
				{
					num = 7;
					continue;
				}
				this.ᜂ = A_1.ᜀ();
				num = 6;
				continue;
			case 4:
				this.ᜀ();
				num = 1;
				continue;
			case 5:
				if (!this.ᜃ())
				{
					goto IL_00EB;
				}
				goto IL_0061;
			case 6:
				if (!this.ᜁ())
				{
					num = 8;
					continue;
				}
				goto IL_0061;
			case 7:
				goto IL_00D3;
			case 8:
				num = 5;
				continue;
			}
			goto IL_0048;
			IL_0061:
			this.ᜂ();
			num = 0;
			continue;
			IL_00AA:
			num = 3;
		}
		IL_00D3:
		return this.ᜃ;
		IL_0048:
		this.ᜀ(A_0);
		num = 2;
		goto IL_001E;
	}

	// Token: 0x06004B5A RID: 19290 RVA: 0x003C21FC File Offset: 0x003C11FC
	protected virtual void ᜀ(ArrayList A_0)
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
		this.ᜃ = new ArrayList();
		this.ᜄ = A_0;
		this.ᜅ = 0;
		this.ᜁ = 0;
		this.ᜀ = 0.0;
	}

	// Token: 0x06004B5B RID: 19291 RVA: 0x003C2268 File Offset: 0x003C1268
	private void ᜂ()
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
		spr\u19EB spr_u19EB = new spr\u19EB(this.ᜄ);
		spr_u19EB.ᜀ(this.ᜅ);
		spr_u19EB.ᜃ(this.ᜁ);
		spr\u2294 spr_u = new spr\u2294(this.ᜂ, spr_u19EB);
		this.ᜃ.Add(spr_u);
		this.ᜅ = this.ᜁ;
		this.ᜀ = 0.0;
	}

	// Token: 0x06004B5C RID: 19292 RVA: 0x003C22FC File Offset: 0x003C12FC
	protected virtual bool ᜁ()
	{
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
			int num = 4;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_0082;
				case 2:
				{
					sprᱟ sprᱟ;
					if (sprᱟ.ᜇ() == BasicLayoutSpanType.BreakLine)
					{
						num = 3;
						continue;
					}
					num = 6;
					continue;
				}
				case 3:
					goto IL_00D0;
				case 5:
				{
					if (this.ᜁ >= this.ᜄ.Count)
					{
						if (true)
						{
						}
						num = 7;
						continue;
					}
					sprᱟ sprᱟ = (sprᱟ)this.ᜄ[this.ᜁ];
					this.ᜀ += sprᱟ.ᜁ();
					num = 2;
					continue;
				}
				case 6:
				{
					sprᱟ sprᱟ;
					if (sprᱟ.ᜇ() != BasicLayoutSpanType.Space)
					{
						num = 1;
						continue;
					}
					this.ᜁ++;
					num = 0;
					continue;
				}
				case 7:
					return false;
				}
				IL_00D2:
				num = 5;
				continue;
				goto IL_00D2;
			}
			IL_0082:
			break;
			IL_00D0:
			this.ᜁ++;
			return true;
		}
		}
		this.ᜁ++;
		return false;
	}

	// Token: 0x06004B5D RID: 19293 RVA: 0x003C243C File Offset: 0x003C143C
	protected virtual bool ᜃ()
	{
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
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					goto IL_009A;
				case 2:
				{
					sprᱟ sprᱟ;
					if (sprᱟ.ᜇ() == BasicLayoutSpanType.BreakLine)
					{
						if (true)
						{
						}
						num = 7;
						continue;
					}
					num = 3;
					continue;
				}
				case 3:
				{
					sprᱟ sprᱟ;
					if (this.ᜀ(sprᱟ.ᜁ()))
					{
						num = 1;
						continue;
					}
					this.ᜀ += sprᱟ.ᜁ();
					this.ᜁ++;
					num = 6;
					continue;
				}
				case 4:
					return false;
				case 5:
				{
					if (this.ᜁ >= this.ᜄ.Count)
					{
						num = 4;
						continue;
					}
					sprᱟ sprᱟ = (sprᱟ)this.ᜄ[this.ᜁ];
					num = 2;
					continue;
				}
				case 7:
					goto IL_00DD;
				}
				IL_00DF:
				num = 5;
				continue;
				goto IL_00DF;
			}
			IL_009A:
			break;
			IL_00DD:
			this.ᜁ++;
			return true;
		}
		}
		return false;
	}

	// Token: 0x06004B5E RID: 19294 RVA: 0x003C2570 File Offset: 0x003C1570
	protected virtual void ᜀ()
	{
		int num = 4;
		for (;;)
		{
			IL_000A:
			switch (num)
			{
			case 0:
			{
				sprᱟ sprᱟ;
				while (sprᱟ.ᜇ() != BasicLayoutSpanType.Space)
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
						num = 3;
						goto IL_000A;
					}
				}
				this.ᜀ += sprᱟ.ᜁ();
				this.ᜁ++;
				num = 5;
				continue;
			}
			case 1:
			{
				if (this.ᜁ >= this.ᜄ.Count)
				{
					num = 2;
					continue;
				}
				sprᱟ sprᱟ = (sprᱟ)this.ᜄ[this.ᜁ];
				num = 0;
				continue;
			}
			case 2:
				return;
			case 3:
				return;
			case 5:
				if (true)
				{
				}
				break;
			}
			IL_00B2:
			num = 1;
			continue;
			goto IL_00B2;
		}
	}

	// Token: 0x06004B5F RID: 19295 RVA: 0x003C2664 File Offset: 0x003C1664
	protected virtual bool ᜀ(double A_0)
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
		return this.ᜀ + A_0 > this.ᜂ;
	}

	// Token: 0x040035C1 RID: 13761
	protected double ᜀ;

	// Token: 0x040035C2 RID: 13762
	protected int ᜁ;

	// Token: 0x040035C3 RID: 13763
	protected double ᜂ;

	// Token: 0x040035C4 RID: 13764
	protected ArrayList ᜃ;

	// Token: 0x040035C5 RID: 13765
	protected ArrayList ᜄ;

	// Token: 0x040035C6 RID: 13766
	protected int ᜅ;
}
