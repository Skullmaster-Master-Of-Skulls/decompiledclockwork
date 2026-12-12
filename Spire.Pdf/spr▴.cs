using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg;

// Token: 0x020006B8 RID: 1720
internal sealed class spr\u25B4 : IDisposable
{
	// Token: 0x060032B9 RID: 12985 RVA: 0x0029F500 File Offset: 0x0029E500
	public spr\u25B4(Bitmap A_0)
	{
		this.ᜁ = new List<spr\u175C>();
		base..ctor();
		this.ᜁ(A_0);
	}

	// Token: 0x060032BA RID: 12986 RVA: 0x0029F528 File Offset: 0x0029E528
	public spr\u25B4(Stream A_0)
	{
		this.ᜁ = new List<spr\u175C>();
		base..ctor();
		this.ᜀ(A_0);
	}

	// Token: 0x060032BB RID: 12987 RVA: 0x0029F550 File Offset: 0x0029E550
	public spr\u25B4(string A_0)
	{
		int num = 10;
		this.ᜁ = new List<spr\u175C>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uee87\ue389\ue08b\ueb8d\ude8f\uf391煉\uf395", num));
		}
		for (;;)
		{
			using (FileStream fileStream = new FileStream(A_0, FileMode.Open))
			{
				this.ᜀ(fileStream);
				break;
			}
		}
	}

	// Token: 0x060032BC RID: 12988 RVA: 0x0029F5C4 File Offset: 0x0029E5C4
	public spr\u25B4(spr\u175C[] A_0, Colorspace A_1)
	{
		int num = 5;
		this.ᜁ = new List<spr\u175C>();
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf082\ue484\uea86麗\ue78a\ue88c쮎\uf090\ue792\uf494", num));
		}
		if (A_0.Length == 0)
		{
			throw new ArgumentException(PdfNamedAction.b("\uf082\ue484\uea86麗\ue78a\ue88c쮎\uf090\ue792\uf494랖\uf498\uee9a\uee9c\ueb9e膠솢삤螦잨쒪趬쪮\udcb0쎲솴캶", num));
		}
		if (A_1 == Colorspace.Unknown)
		{
			throw new ArgumentException(PdfNamedAction.b("횂\ueb84\uec86\ue788\ue48a戴\ue18e놐\uf092杖ﮖ\uf698\ue99a\uee9c\uef9e삠삢삤", num));
		}
		this.ᜁ = new List<spr\u175C>(A_0);
		spr\u175C spr_u175C = this.ᜁ[0];
		this.ᜂ = spr_u175C.ᜁ();
		this.ᜃ = this.ᜁ.Count;
		spr\u19F7 spr_u19F = spr_u175C.ᜀ(0);
		this.ᜄ = spr_u19F.ᜀ();
		this.ᜅ = spr_u19F.ᜁ();
		this.ᜆ = A_1;
	}

	// Token: 0x060032BD RID: 12989 RVA: 0x0029F698 File Offset: 0x0029E698
	public static spr\u25B4 ᜂ(Bitmap A_0)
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
		return new spr\u25B4(A_0);
	}

	// Token: 0x060032BE RID: 12990 RVA: 0x0029F6DC File Offset: 0x0029E6DC
	public void ᜊ()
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
		this.ᜀ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x060032BF RID: 12991 RVA: 0x0029F724 File Offset: 0x0029E724
	private void ᜀ(bool A_0)
	{
		int num = 11;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0060;
			case 1:
				num = 10;
				continue;
			case 2:
				if (this.ᜇ != null)
				{
					num = 13;
					continue;
				}
				goto IL_0148;
			case 3:
				goto IL_0148;
			case 4:
				num = 2;
				continue;
			case 5:
				if (true)
				{
				}
				if (this.ᜉ != null)
				{
					num = 7;
					continue;
				}
				goto IL_0060;
			case 6:
				return;
			case 7:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0120;
				default:
					if (false)
					{
					}
					this.ᜉ.Dispose();
					num = 0;
					continue;
				}
				break;
			case 8:
				if (this.ᜊ != null)
				{
					num = 9;
					continue;
				}
				goto IL_00DE;
			case 9:
				this.ᜊ.Dispose();
				num = 12;
				continue;
			case 10:
				goto IL_0120;
			case 12:
				goto IL_00DE;
			case 13:
				this.ᜇ.Dispose();
				num = 3;
				continue;
			}
			if (!this.ᜀ)
			{
				num = 1;
				continue;
			}
			break;
			IL_0060:
			num = 8;
			continue;
			IL_00DE:
			this.ᜈ = null;
			this.ᜇ = null;
			this.ᜉ = null;
			this.ᜊ = null;
			this.ᜁ = null;
			this.ᜀ = true;
			num = 6;
			continue;
			IL_0120:
			if (A_0)
			{
				num = 4;
				continue;
			}
			goto IL_00DE;
			IL_0148:
			num = 5;
		}
	}

	// Token: 0x060032C0 RID: 12992 RVA: 0x0029F8C0 File Offset: 0x0029E8C0
	public int ᜋ()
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

	// Token: 0x060032C1 RID: 12993 RVA: 0x0029F904 File Offset: 0x0029E904
	internal void ᜁ(int A_0)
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
		this.ᜂ = A_0;
	}

	// Token: 0x060032C2 RID: 12994 RVA: 0x0029F948 File Offset: 0x0029E948
	public int ᜆ()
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
		return this.ᜃ;
	}

	// Token: 0x060032C3 RID: 12995 RVA: 0x0029F98C File Offset: 0x0029E98C
	internal void ᜀ(int A_0)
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
		this.ᜃ = A_0;
	}

	// Token: 0x060032C4 RID: 12996 RVA: 0x0029F9D0 File Offset: 0x0029E9D0
	public byte ᜇ()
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
		return this.ᜅ;
	}

	// Token: 0x060032C5 RID: 12997 RVA: 0x0029FA14 File Offset: 0x0029EA14
	internal void ᜁ(byte A_0)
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
		this.ᜅ = A_0;
	}

	// Token: 0x060032C6 RID: 12998 RVA: 0x0029FA58 File Offset: 0x0029EA58
	public byte ᜈ()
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
		return this.ᜄ;
	}

	// Token: 0x060032C7 RID: 12999 RVA: 0x0029FA9C File Offset: 0x0029EA9C
	internal void ᜀ(byte A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x060032C8 RID: 13000 RVA: 0x0029FAE0 File Offset: 0x0029EAE0
	public Colorspace ᜉ()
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
		return this.ᜆ;
	}

	// Token: 0x060032C9 RID: 13001 RVA: 0x0029FB24 File Offset: 0x0029EB24
	internal void ᜀ(Colorspace A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x060032CA RID: 13002 RVA: 0x0029FB68 File Offset: 0x0029EB68
	public spr\u175C ᜂ(int A_0)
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
		return this.ᜁ[A_0];
	}

	// Token: 0x060032CB RID: 13003 RVA: 0x0029FBB0 File Offset: 0x0029EBB0
	public void ᜂ(Stream A_0)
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
		this.ᜀ(A_0, new spr\u216B());
	}

	// Token: 0x060032CC RID: 13004 RVA: 0x0029FBF8 File Offset: 0x0029EBF8
	public void ᜀ(Stream A_0, spr\u216B A_1)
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
		this.ᜁ(A_1);
		this.ᜅ().WriteTo(A_0);
	}

	// Token: 0x060032CD RID: 13005 RVA: 0x0029FC48 File Offset: 0x0029EC48
	public void ᜃ(Stream A_0)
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
		this.ᜄ().WriteTo(A_0);
	}

	// Token: 0x060032CE RID: 13006 RVA: 0x0029FC90 File Offset: 0x0029EC90
	public Bitmap ᜌ()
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
		return this.ᜃ().Clone() as Bitmap;
	}

	// Token: 0x060032CF RID: 13007 RVA: 0x0029FCDC File Offset: 0x0029ECDC
	private MemoryStream ᜅ()
	{
		int num = 2;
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
					goto IL_0067;
				case 1:
					this.ᜁ(new spr\u216B());
					num = 0;
					continue;
				}
				break;
			}
			IL_0038:
			if (this.ᜇ == null)
			{
				num = 1;
				continue;
			}
			break;
			goto IL_0038;
		}
		IL_0067:
		if (true)
		{
		}
		return this.ᜇ;
	}

	// Token: 0x060032D0 RID: 13008 RVA: 0x0029FD60 File Offset: 0x0029ED60
	private MemoryStream ᜄ()
	{
		int num = 1;
		for (;;)
		{
			switch (num)
			{
			case 0:
				num = 3;
				continue;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					break;
				}
				break;
			case 2:
				goto IL_0064;
			case 3:
				if (this.ᜉ.Length == 0L)
				{
					num = 2;
					continue;
				}
				goto IL_0095;
			case 4:
				goto IL_0072;
			}
			if (this.ᜉ != null)
			{
				num = 0;
				continue;
			}
			IL_0064:
			this.ᜁ();
			num = 4;
		}
		IL_0072:
		IL_0095:
		return this.ᜉ;
	}

	// Token: 0x060032D1 RID: 13009 RVA: 0x0029FE08 File Offset: 0x0029EE08
	private Bitmap ᜃ()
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
					goto IL_0087;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				goto IL_008F;
			case 2:
			{
				long position = this.ᜅ().Position;
				this.ᜊ = new Bitmap(this.ᜅ());
				this.ᜅ().Seek(position, SeekOrigin.Begin);
				goto IL_0087;
			}
			}
			if (this.ᜊ == null)
			{
				if (true)
				{
				}
				num = 2;
				continue;
			}
			break;
			IL_0087:
			num = 1;
		}
		IL_008F:
		return this.ᜊ;
	}

	// Token: 0x060032D2 RID: 13010 RVA: 0x0029FEAC File Offset: 0x0029EEAC
	internal void ᜀ(spr\u175C A_0)
	{
		int num = 10;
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
				throw new ArgumentNullException(PdfNamedAction.b("慎\ue589ﮋ", num));
			}
		}
		this.ᜁ.Add(A_0);
	}

	// Token: 0x060032D3 RID: 13011 RVA: 0x0029FF18 File Offset: 0x0029EF18
	private static bool ᜁ(Stream A_0)
	{
		int num = 1;
		int num3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return false;
			case 1:
				if (true)
				{
				}
				break;
			case 2:
				if (A_0.Length > 2L)
				{
					A_0.Seek(0L, SeekOrigin.Begin);
					int num2 = A_0.ReadByte();
					num3 = A_0.ReadByte();
					num = 4;
					continue;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return false;
				default:
					if (false)
					{
					}
					num = 0;
					continue;
				}
				break;
			case 3:
				goto IL_0077;
			case 4:
			{
				int num2;
				if (num2 == 255)
				{
					num = 3;
					continue;
				}
				return false;
			}
			case 5:
				return false;
			}
			if (A_0 == null)
			{
				num = 5;
			}
			else
			{
				num = 2;
			}
		}
		return false;
		IL_0077:
		return num3 == 216;
	}

	// Token: 0x060032D4 RID: 13012 RVA: 0x0029FFE8 File Offset: 0x0029EFE8
	private void ᜁ(Bitmap A_0)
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
		this.ᜀ(A_0);
		this.ᜁ(new spr\u216B());
	}

	// Token: 0x060032D5 RID: 13013 RVA: 0x002A0038 File Offset: 0x0029F038
	private void ᜀ(Stream A_0)
	{
		int num = 9;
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
					continue;
				}
				if (false)
				{
				}
				break;
			case 1:
				if (spr\u25B4.ᜁ(A_0))
				{
					num2 = 3;
					continue;
				}
				goto IL_0097;
			case 2:
				goto IL_005A;
			case 3:
				goto IL_0081;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_005A:
		throw new ArgumentNullException(PdfNamedAction.b("\uee86\ue488\uea8a\uea8c\uea8e햐\uf292\ue194\uf696", num));
		IL_0081:
		this.ᜇ = spr\u24C8.ᜀ(A_0);
		return;
		IL_0097:
		if (true)
		{
		}
		this.ᜁ(new Bitmap(A_0));
	}

	// Token: 0x060032D6 RID: 13014 RVA: 0x002A00F0 File Offset: 0x0029F0F0
	private void ᜀ(Bitmap A_0)
	{
		int num = 0;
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
				throw new ArgumentNullException(PdfNamedAction.b("ᱽ\ue97f\uf681\ue983\ue785\uf887", num));
			}
		}
		if (true)
		{
		}
		this.ᜊ = A_0;
		this.ᜂ = this.ᜊ.Width;
		this.ᜃ = this.ᜊ.Height;
		this.ᜀ(A_0.PixelFormat);
		this.ᜀ();
	}

	// Token: 0x060032D7 RID: 13015 RVA: 0x002A0188 File Offset: 0x0029F188
	private void ᜁ(spr\u216B A_0)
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
		spr\u235D spr_u235D = new spr\u235D(this.ᜁ, this.ᜆ);
		this.ᜀ(spr_u235D, A_0);
	}

	// Token: 0x060032D8 RID: 13016 RVA: 0x002A01E0 File Offset: 0x0029F1E0
	private void ᜀ(spr\u23CE A_0, spr\u216B A_1)
	{
		if (!this.ᜀ(A_1))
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
				return;
			}
		}
		this.ᜇ = new MemoryStream();
		this.ᜈ = new spr\u216B(A_1);
		spr\u21F7 spr_u21F = new spr\u21F7();
		spr_u21F.ᜁ(this.ᜈ);
		spr_u21F.ᜀ(A_0, this.ᜇ);
	}

	// Token: 0x060032D9 RID: 13017 RVA: 0x002A0260 File Offset: 0x0029F260
	private bool ᜀ(spr\u216B A_0)
	{
		int num = 3;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜈ != null)
				{
					if (true)
					{
					}
					num = 1;
					continue;
				}
				return true;
			case 1:
				goto IL_0088;
			case 2:
				num = 0;
				continue;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					continue;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (this.ᜇ == null)
			{
				return true;
			}
			num = 2;
		}
		IL_0088:
		return !this.ᜈ.Equals(A_0);
	}

	// Token: 0x060032DA RID: 13018 RVA: 0x002A02F8 File Offset: 0x0029F2F8
	private void ᜂ()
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
		spr\u21F7 spr_u21F = new spr\u21F7();
		spr_u21F.ᜀ(this.ᜅ(), new spr\u1AFB(this));
	}

	// Token: 0x060032DB RID: 13019 RVA: 0x002A034C File Offset: 0x0029F34C
	private void ᜁ()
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
		this.ᜉ = new MemoryStream();
		spr\u2152 spr_u = new spr\u2152(this.ᜉ);
		spr\u21F7 spr_u21F = new spr\u21F7();
		spr_u21F.ᜀ(this.ᜅ(), spr_u);
	}

	// Token: 0x060032DC RID: 13020 RVA: 0x002A03B4 File Offset: 0x0029F3B4
	private void ᜀ(PixelFormat A_0)
	{
		int num = 5;
		for (;;)
		{
			byte b;
			byte b2;
			switch (num)
			{
			case 0:
				if (b == 15)
				{
					num = 4;
					continue;
				}
				goto IL_0147;
			case 1:
				if (b2 != 48)
				{
					num = 13;
					continue;
				}
				goto IL_011D;
			case 2:
				num = 7;
				continue;
			case 3:
				num = 0;
				continue;
			case 4:
				goto IL_00A6;
			case 6:
				goto IL_011D;
			case 7:
				if (b2 == 32)
				{
					num = 12;
					continue;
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
					num = 1;
					continue;
				}
				break;
			case 8:
				goto IL_017A;
			case 9:
				goto IL_0064;
			case 10:
				if (b2 == 32)
				{
					num = 3;
					continue;
				}
				goto IL_0147;
			case 11:
				if (b2 == 16)
				{
					num = 8;
					continue;
				}
				num = 16;
				continue;
			case 12:
				goto IL_0118;
			case 13:
				num = 15;
				continue;
			case 14:
				goto IL_0130;
			case 15:
				if (b2 == 64)
				{
					num = 6;
					continue;
				}
				return;
			case 16:
				if (b2 != 24)
				{
					num = 2;
					continue;
				}
				goto IL_0069;
			}
			if (A_0 == PixelFormat.Format16bppGrayScale)
			{
				num = 9;
				continue;
			}
			b = (byte)(A_0 & (PixelFormat)255);
			b2 = (byte)(A_0 & (PixelFormat)65280);
			num = 10;
			continue;
			IL_011D:
			this.ᜄ = 16;
			num = 14;
			continue;
			IL_0147:
			this.ᜄ = 8;
			this.ᜅ = 3;
			this.ᜆ = Colorspace.RGB;
			num = 11;
		}
		IL_0064:
		this.ᜄ = 16;
		this.ᜅ = 1;
		this.ᜆ = Colorspace.Grayscale;
		return;
		IL_0069:
		this.ᜄ = 8;
		return;
		IL_00A6:
		this.ᜄ = 8;
		this.ᜅ = 4;
		this.ᜆ = Colorspace.CMYK;
		return;
		IL_0118:
		goto IL_0069;
		IL_0130:
		if (true)
		{
		}
		return;
		IL_017A:
		this.ᜄ = 6;
	}

	// Token: 0x060032DD RID: 13021 RVA: 0x002A05B4 File Offset: 0x0029F5B4
	private void ᜀ()
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num = 0;
				int num2 = 4;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_00E2;
					case 1:
					{
						if (num >= this.ᜆ())
						{
							num2 = 2;
							continue;
						}
						short[] array = new short[this.ᜋ() * 3];
						int num3 = 0;
						num2 = 7;
						continue;
					}
					case 2:
						return;
					case 3:
						goto IL_00A1;
					case 4:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0093;
						}
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_00E2;
					case 5:
					{
						short[] array;
						this.ᜁ.Add(new spr\u175C(array, this.ᜄ, this.ᜅ));
						num++;
						goto IL_0093;
					}
					case 6:
					{
						int num3;
						if (num3 >= this.ᜋ())
						{
							num2 = 5;
							continue;
						}
						Color pixel = this.ᜊ.GetPixel(num3, num);
						short[] array;
						array[num3 * 3] = (short)pixel.R;
						array[num3 * 3 + 1] = (short)pixel.G;
						array[num3 * 3 + 2] = (short)pixel.B;
						num3++;
						num2 = 3;
						continue;
					}
					case 7:
						goto IL_00A1;
					}
					break;
					IL_0093:
					num2 = 0;
					continue;
					IL_00A1:
					num2 = 6;
					continue;
					IL_00E2:
					num2 = 1;
				}
			}
			return;
		}
	}

	// Token: 0x040027F7 RID: 10231
	private bool ᜀ;

	// Token: 0x040027F8 RID: 10232
	private List<spr\u175C> ᜁ;

	// Token: 0x040027F9 RID: 10233
	private int ᜂ;

	// Token: 0x040027FA RID: 10234
	private int ᜃ;

	// Token: 0x040027FB RID: 10235
	private byte ᜄ;

	// Token: 0x040027FC RID: 10236
	private byte ᜅ;

	// Token: 0x040027FD RID: 10237
	private Colorspace ᜆ;

	// Token: 0x040027FE RID: 10238
	private MemoryStream ᜇ;

	// Token: 0x040027FF RID: 10239
	private spr\u216B ᜈ;

	// Token: 0x04002800 RID: 10240
	private MemoryStream ᜉ;

	// Token: 0x04002801 RID: 10241
	private Bitmap ᜊ;
}
