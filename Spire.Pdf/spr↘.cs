using System;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x020005F0 RID: 1520
internal class spr\u2198
{
	// Token: 0x06002BB1 RID: 11185 RVA: 0x0021A53C File Offset: 0x0021953C
	public spr\u2198(double A_0)
	{
		int num = 11;
		base..ctor();
		this.ᜁ = sprᜌ.ᜀ(A_0 * 100.0) + PdfNamedAction.b("겈", num);
		this.ᜂ = A_0;
	}

	// Token: 0x06002BB2 RID: 11186 RVA: 0x0021A588 File Offset: 0x00219588
	public spr\u2198(string A_0)
	{
		string text = ((A_0 != null) ? A_0 : string.Empty);
		if (!spr\u2198.ᜀ.IsMatch(text))
		{
			text = string.Empty;
		}
		this.ᜁ = text;
		this.ᜂ = 0.0;
		this.ᜀ();
	}

	// Token: 0x06002BB3 RID: 11187 RVA: 0x0021A5E0 File Offset: 0x002195E0
	public double ᜁ()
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
		return this.ᜂ;
	}

	// Token: 0x06002BB4 RID: 11188 RVA: 0x0021A624 File Offset: 0x00219624
	public string ᜃ()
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

	// Token: 0x06002BB5 RID: 11189 RVA: 0x0021A668 File Offset: 0x00219668
	public bool ᜀ(spr\u2198 A_0)
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_007A;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
					goto IL_004F;
				}
				break;
			case 3:
				return true;
			case 4:
				if (object.Equals(A_0.ᜁ, this.ᜁ))
				{
					goto IL_0072;
				}
				return false;
			case 5:
				if (true)
				{
				}
				if (object.ReferenceEquals(this, A_0))
				{
					num = 3;
					continue;
				}
				num = 4;
				continue;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 1;
				continue;
			}
			num = 5;
			continue;
			IL_0072:
			num = 0;
		}
		IL_004F:
		if (false)
		{
		}
		return false;
		IL_007A:
		return A_0.ᜂ.Equals(this.ᜂ);
	}

	// Token: 0x06002BB6 RID: 11190 RVA: 0x0021A73C File Offset: 0x0021973C
	public virtual bool ᜀ(object A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				if (true)
				{
				}
				if (object.ReferenceEquals(this, A_0))
				{
					num = 3;
					continue;
				}
				num = 4;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0071;
				default:
					goto IL_004F;
				}
				break;
			case 3:
				return true;
			case 4:
				if (A_0.GetType() != typeof(spr\u2198))
				{
					goto IL_0071;
				}
				goto IL_00B1;
			case 5:
				return false;
			}
			if (object.ReferenceEquals(null, A_0))
			{
				num = 2;
				continue;
			}
			num = 1;
			continue;
			IL_0071:
			num = 5;
		}
		IL_004F:
		if (false)
		{
		}
		return false;
		IL_00B1:
		return this.ᜀ((spr\u2198)A_0);
	}

	// Token: 0x06002BB7 RID: 11191 RVA: 0x0021A808 File Offset: 0x00219808
	public virtual int ᜂ()
	{
		int num2;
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
			int num = 3;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_0068;
				case 1:
					num = 2;
					continue;
				case 2:
					goto IL_007D;
				}
				if (this.ᜁ == null)
				{
					num = 1;
				}
				else
				{
					if (true)
					{
					}
					num = 0;
				}
			}
			IL_0068:
			num2 = this.ᜁ.GetHashCode();
			goto IL_0080;
		}
		}
		IL_007D:
		num2 = 0;
		IL_0080:
		return (num2 * 397) ^ this.ᜂ.GetHashCode();
	}

	// Token: 0x06002BB8 RID: 11192 RVA: 0x0021A8A8 File Offset: 0x002198A8
	private void ᜀ()
	{
		if (this.ᜃ().Length != 0)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_000D;
			}
			if (false)
			{
			}
			string text = this.ᜃ().Substring(0, this.ᜃ().Length - 1);
			double num = sprᜌ.ᜏ(text);
			this.ᜂ = num / 100.0;
			return;
		}
		IL_000D:
		if (true)
		{
		}
		this.ᜂ = 0.0;
	}

	// Token: 0x06002BB9 RID: 11193 RVA: 0x0021A934 File Offset: 0x00219934
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2198()
	{
		int num = 16;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		spr\u2198.ᜀ = new Regex(PdfNamedAction.b("ꎍ꾏즑꒓뮕ꆗ잙랛뚝ﲟ財ﾣ隥薧鎩\uf1ab薭馯趱醳", num), RegexOptions.Compiled);
	}

	// Token: 0x040022CF RID: 8911
	private static readonly Regex ᜀ;

	// Token: 0x040022D0 RID: 8912
	private readonly string ᜁ;

	// Token: 0x040022D1 RID: 8913
	private double ᜂ;
}
