using System;
using System.Text;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x02000B27 RID: 2855
internal class sprឡ : sprᲚ
{
	// Token: 0x0600597E RID: 22910 RVA: 0x004817D4 File Offset: 0x004807D4
	public sprឡ(sprᲚ A_0, byte[] A_1)
	{
		int num = 18;
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[0][];
		this.ᜁ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("낏", num)) };
		this.ᜁ = new StringBuilder();
	}

	// Token: 0x0600597F RID: 22911 RVA: 0x00481834 File Offset: 0x00480834
	public string ᜀ()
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

	// Token: 0x06005980 RID: 22912 RVA: 0x00481878 File Offset: 0x00480878
	public void ᜀ(string A_0)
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

	// Token: 0x06005981 RID: 22913 RVA: 0x004818BC File Offset: 0x004808BC
	public override void ᜁ()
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
		this.ᜀ = null;
		this.ᜁ = new StringBuilder();
		base.ᜁ();
	}

	// Token: 0x06005982 RID: 22914 RVA: 0x00481910 File Offset: 0x00480910
	protected override bool ᜀ(int A_0, out byte[] A_1, out int A_2)
	{
		while (!sprឡ.ᜂ.IsMatch(Encoding.ASCII.GetString(new byte[] { this.ᜄ[A_0] })))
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
				return base.ᜀ(A_0, out A_1, out A_2);
			}
		}
		A_2 = A_0;
		A_1 = new byte[0];
		return true;
	}

	// Token: 0x06005983 RID: 22915 RVA: 0x0048198C File Offset: 0x0048098C
	protected override void ᜀ(int A_0)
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
		this.ᜁ.Append(Encoding.ASCII.GetString(new byte[] { this.ᜄ[A_0] }));
		base.ᜀ(A_0);
	}

	// Token: 0x06005984 RID: 22916 RVA: 0x004819F8 File Offset: 0x004809F8
	protected override void ᜂ()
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
		this.ᜀ = this.ᜁ.ToString();
		base.ᜂ();
	}

	// Token: 0x06005985 RID: 22917 RVA: 0x00481A4C File Offset: 0x00480A4C
	// Note: this type is marked as 'beforefieldinit'.
	static sprឡ()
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
		sprឡ.ᜂ = new Regex(PdfNamedAction.b("햍\uf18f뾑\uee93힕떗삙솛", num), RegexOptions.Compiled);
	}

	// Token: 0x04003EE2 RID: 16098
	private new string ᜀ;

	// Token: 0x04003EE3 RID: 16099
	private new StringBuilder ᜁ;

	// Token: 0x04003EE4 RID: 16100
	private new static Regex ᜂ;
}
