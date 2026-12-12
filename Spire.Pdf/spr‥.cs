using System;
using System.Drawing;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base;

// Token: 0x0200070D RID: 1805
internal class spr\u2025 : IDisposable
{
	// Token: 0x06003502 RID: 13570 RVA: 0x002B3B60 File Offset: 0x002B2B60
	public spr\u2025(spr\u1BE7 A_0)
		: this(new spr\u2091(A_0))
	{
		this.ᜂ = true;
	}

	// Token: 0x06003503 RID: 13571 RVA: 0x002B3B80 File Offset: 0x002B2B80
	public spr\u2025(byte[] A_0)
		: this(new spr\u2091(A_0))
	{
		this.ᜂ = true;
	}

	// Token: 0x06003504 RID: 13572 RVA: 0x002B3BA0 File Offset: 0x002B2BA0
	public spr\u2025(spr\u2091 A_0)
	{
		int num = 18;
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf28fﮑ\ue093ﮕ聯\uea99", num));
		}
		this.ᜀ = A_0;
	}

	// Token: 0x06003505 RID: 13573 RVA: 0x002B3BDC File Offset: 0x002B2BDC
	public sprᜨ ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0036;
			case 1:
				goto IL_004B;
			}
			if (true)
			{
			}
			if (this.ᜁ == null)
			{
				num = 0;
				continue;
			}
			goto IL_004B;
			IL_0036:
			this.ᜁ = new sprᜨ();
			num = 1;
			continue;
			IL_004B:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_0036;
			default:
				goto IL_006B;
			}
		}
		IL_006B:
		if (false)
		{
		}
		return this.ᜁ;
	}

	// Token: 0x06003506 RID: 13574 RVA: 0x002B3C60 File Offset: 0x002B2C60
	public void ᜀ(sprᜨ A_0)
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
		this.ᜁ = A_0;
	}

	// Token: 0x06003507 RID: 13575 RVA: 0x002B3CA4 File Offset: 0x002B2CA4
	public void ᜂ()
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
		this.ᜀ();
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003508 RID: 13576 RVA: 0x002B3CEC File Offset: 0x002B2CEC
	public void ᜃ()
	{
		int num = 17;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_007A;
			case 1:
				goto IL_0039;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0011;
				}
				if (false)
				{
				}
				if (this.ᜁ == null)
				{
					num2 = 0;
					continue;
				}
				goto IL_0098;
			}
			IL_0029:
			if (this.ᜀ == null)
			{
				num2 = 1;
				continue;
			}
			num2 = 3;
			continue;
			IL_0011:
			goto IL_0029;
		}
		IL_0039:
		throw new ObjectDisposedException(PdfNamedAction.b("욎ﲐ\uf292\uf294\uf296즘\ue99a\uf29cﲞ쒠킢횤좦\udba8", num));
		IL_007A:
		if (true)
		{
		}
		return;
		IL_0098:
		this.ᜀ.ᜁ(this.ᜁ);
		this.ᜁ = null;
	}

	// Token: 0x06003509 RID: 13577 RVA: 0x002B3DAC File Offset: 0x002B2DAC
	public void ᜀ(spr\u2262 A_0)
	{
		int num = 12;
		int num2 = 1;
		Rectangle rectangle;
		spr\u2091 spr_u2;
		for (;;)
		{
			spr\u2616 spr_u;
			switch (num2)
			{
			case 0:
				goto IL_0039;
			case 2:
				try
				{
					spr_u.ᜀ(A_0, 0f, 0f, (float)rectangle.Width, (float)rectangle.Height);
					goto IL_0130;
				}
				finally
				{
					num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 1:
							((IDisposable)spr_u).Dispose();
							num2 = 2;
							continue;
						case 2:
							goto IL_00BF;
						}
						if (true)
						{
						}
						if (spr_u == null)
						{
							break;
						}
						num2 = 1;
					}
					IL_00BF:;
				}
				goto IL_00C2;
			}
			if (spr\u2262.ᜁ(A_0, null))
			{
				num2 = 0;
				continue;
			}
			IL_00C2:
			this.ᜃ();
			rectangle = new Rectangle(0, 0, this.ᜀ.ᜃ(), this.ᜀ.ᜍ());
			spr_u2 = new spr\u2091(rectangle.Width, rectangle.Height);
			spr_u = new spr\u2616(spr_u2);
			num2 = 2;
		}
		IL_0039:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0130:
			this.ᜀ.ᜀ(rectangle, spr_u2, rectangle);
			this.ᜀ.ᜇ();
			this.ᜀ = spr_u2;
			this.ᜂ = true;
			return;
		default:
			if (false)
			{
			}
			throw new ArgumentNullException(PdfNamedAction.b("\ue889\ued8b\ued8dﮏ\uf591\ue693秊\ued97\uf499\uf89b\udd9d쾟캡쮣풥", num));
		}
	}

	// Token: 0x0600350A RID: 13578 RVA: 0x002B3F20 File Offset: 0x002B2F20
	public byte[] ᜄ()
	{
		byte[] array;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			break;
		default:
		{
			if (true)
			{
			}
			if (false)
			{
			}
			MemoryStream memoryStream = new MemoryStream();
			try
			{
				this.ᜀ.ᜀ(memoryStream, FileFormat.Png);
				array = spr\u1CC6.ᜀ(memoryStream);
			}
			finally
			{
				int num = 2;
				for (;;)
				{
					switch (num)
					{
					case 0:
						goto IL_0083;
					case 1:
						((IDisposable)memoryStream).Dispose();
						num = 0;
						continue;
					}
					if (memoryStream == null)
					{
						break;
					}
					num = 1;
				}
				IL_0083:;
			}
			break;
		}
		}
		return array;
	}

	// Token: 0x0600350B RID: 13579 RVA: 0x002B3FC4 File Offset: 0x002B2FC4
	public void ᜀ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				num = 2;
				continue;
			case 2:
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
					if (false)
					{
					}
					if (this.ᜂ)
					{
						num = 3;
						continue;
					}
					return;
				}
				break;
			case 3:
				this.ᜀ.ᜇ();
				this.ᜀ = null;
				num = 0;
				continue;
			}
			if (this.ᜀ == null)
			{
				break;
			}
			num = 1;
		}
	}

	// Token: 0x040028D9 RID: 10457
	private spr\u2091 ᜀ;

	// Token: 0x040028DA RID: 10458
	private sprᜨ ᜁ;

	// Token: 0x040028DB RID: 10459
	private bool ᜂ;
}
