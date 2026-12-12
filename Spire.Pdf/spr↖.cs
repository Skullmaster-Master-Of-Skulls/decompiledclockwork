using System;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;

// Token: 0x0200069F RID: 1695
internal class spr\u2196
{
	// Token: 0x06003186 RID: 12678 RVA: 0x0028D48C File Offset: 0x0028C48C
	public spr\u2196(BitmapData A_0)
	{
		this.ᜃ = A_0.Width;
		this.ᜁ = A_0.Height;
		this.ᜂ = A_0.Stride;
		int num = A_0.Stride * A_0.Height;
		this.ᜀ = new byte[num];
		Marshal.Copy(A_0.Scan0, this.ᜀ, 0, num);
	}

	// Token: 0x06003187 RID: 12679 RVA: 0x0028D4F0 File Offset: 0x0028C4F0
	public byte[] ᜃ()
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

	// Token: 0x06003188 RID: 12680 RVA: 0x0028D534 File Offset: 0x0028C534
	public int ᜂ()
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

	// Token: 0x06003189 RID: 12681 RVA: 0x0028D578 File Offset: 0x0028C578
	public int ᜀ()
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
		return this.ᜁ;
	}

	// Token: 0x0600318A RID: 12682 RVA: 0x0028D5BC File Offset: 0x0028C5BC
	public int ᜁ()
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

	// Token: 0x04002754 RID: 10068
	private readonly byte[] ᜀ;

	// Token: 0x04002755 RID: 10069
	private readonly int ᜁ;

	// Token: 0x04002756 RID: 10070
	private readonly int ᜂ;

	// Token: 0x04002757 RID: 10071
	private readonly int ᜃ;
}
