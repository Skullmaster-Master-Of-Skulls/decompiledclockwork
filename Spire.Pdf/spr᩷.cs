using System;
using System.Drawing.Drawing2D;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x02000784 RID: 1924
internal class spr\u1A77
{
	// Token: 0x06003A32 RID: 14898 RVA: 0x002F1894 File Offset: 0x002F0894
	public spr\u25FD ᜂ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_004A:
			if (!spr\u25FD.ᜁ(this.ᜁ, null))
			{
				goto IL_008F;
			}
			num = 1;
			break;
		default:
			if (false)
			{
			}
			num = 0;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_002E;
			case 1:
				this.ᜁ = this.ᜂ.ᜎ();
				this.ᜁ.ᜀ(this.ᜀ, MatrixOrder.Append);
				num = 2;
				continue;
			case 2:
				goto IL_008D;
			}
			goto IL_004A;
		}
		IL_002E:
		if (true)
		{
		}
		goto IL_004A;
		IL_008D:
		IL_008F:
		return this.ᜁ;
	}

	// Token: 0x06003A33 RID: 14899 RVA: 0x002F1938 File Offset: 0x002F0938
	public spr\u25FD ᜀ()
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

	// Token: 0x06003A34 RID: 14900 RVA: 0x002F197C File Offset: 0x002F097C
	public spr\u25FD ᜃ()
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

	// Token: 0x06003A35 RID: 14901 RVA: 0x002F19C0 File Offset: 0x002F09C0
	public void ᜀ(spr\u25FD A_0, GdiTransformMode A_1)
	{
		int num = 3;
		for (;;)
		{
			IL_0055:
			int num2 = 2;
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
						goto IL_0099;
					case 1:
						this.ᜂ = A_0;
						num2 = 4;
						continue;
					case 2:
						switch (A_1)
						{
						case GdiTransformMode.Identity:
							this.ᜂ = new spr\u25FD();
							num2 = 5;
							continue;
						case GdiTransformMode.LeftMultiply:
							num2 = 8;
							continue;
						case GdiTransformMode.RightMultiply:
							this.ᜂ.ᜀ(A_0, MatrixOrder.Append);
							num2 = 0;
							continue;
						case GdiTransformMode.Set:
							this.ᜂ = A_0;
							num2 = 7;
							continue;
						default:
							num2 = 9;
							continue;
						}
						break;
					case 3:
						goto IL_00F5;
					case 4:
						goto IL_011D;
					case 5:
						goto IL_00D1;
					case 6:
						goto IL_00B6;
					case 7:
						goto IL_0109;
					case 8:
						goto IL_013C;
					case 9:
						num2 = 3;
						continue;
					}
					goto IL_0055;
				}
				IL_013C:
				if (this.ᜂ.ᜈ())
				{
					num2 = 1;
				}
				else
				{
					this.ᜂ.ᜀ(A_0, MatrixOrder.Prepend);
					num2 = 6;
				}
			}
		}
		IL_0099:
		IL_00B6:
		IL_00D1:
		goto IL_0159;
		IL_00F5:
		throw new ArgumentOutOfRangeException(PdfNamedAction.b("\uec80\uec82\ue184\ue286", num));
		IL_0109:
		goto IL_0159;
		IL_011D:
		if (true)
		{
		}
		IL_0159:
		this.ᜁ = null;
	}

	// Token: 0x06003A36 RID: 14902 RVA: 0x002F1B30 File Offset: 0x002F0B30
	public void ᜀ(double A_0)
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
		this.ᜀ = new spr\u25FD();
		this.ᜀ.ᜁ((float)A_0, (float)A_0);
		this.ᜁ = null;
	}

	// Token: 0x06003A37 RID: 14903 RVA: 0x002F1B8C File Offset: 0x002F0B8C
	public spr\u1A77 ᜁ()
	{
		spr\u1A77 spr_u1A;
		for (;;)
		{
			spr_u1A = new spr\u1A77();
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					spr_u1A.ᜀ = this.ᜀ.ᜎ();
					num = 6;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00B0;
					default:
						if (false)
						{
						}
						if (spr\u25FD.ᜀ(this.ᜀ, null))
						{
							if (true)
							{
							}
							num = 0;
							continue;
						}
						goto IL_0103;
					}
					break;
				case 2:
					spr_u1A.ᜁ = this.ᜁ.ᜎ();
					num = 5;
					continue;
				case 3:
					if (spr\u25FD.ᜀ(this.ᜂ, null))
					{
						num = 8;
						continue;
					}
					goto IL_0079;
				case 4:
					goto IL_0079;
				case 5:
					return spr_u1A;
				case 6:
					goto IL_0103;
				case 7:
					if (spr\u25FD.ᜀ(this.ᜁ, null))
					{
						num = 2;
						continue;
					}
					return spr_u1A;
				case 8:
					spr_u1A.ᜂ = this.ᜂ.ᜎ();
					goto IL_00B0;
				}
				break;
				IL_0079:
				num = 7;
				continue;
				IL_00B0:
				num = 4;
				continue;
				IL_0103:
				num = 3;
			}
		}
		return spr_u1A;
	}

	// Token: 0x04002AFF RID: 11007
	private spr\u25FD ᜀ = new spr\u25FD();

	// Token: 0x04002B00 RID: 11008
	private spr\u25FD ᜁ;

	// Token: 0x04002B01 RID: 11009
	private spr\u25FD ᜂ = new spr\u25FD();
}
