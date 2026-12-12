using System;
using System.Collections.Specialized;
using System.Drawing;
using System.Text;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Player;

// Token: 0x020005E5 RID: 1509
internal class sprὥ : spr\u2548
{
	// Token: 0x06002B7C RID: 11132 RVA: 0x002194F4 File Offset: 0x002184F4
	private sprὥ(byte[] A_0)
		: base(new spr\u2002(A_0), new sprᤔ())
	{
	}

	// Token: 0x06002B7D RID: 11133 RVA: 0x00219514 File Offset: 0x00218514
	internal new static StringCollection ᜀ(byte[] A_0)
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
		sprὥ sprὥ = new sprὥ(A_0);
		return sprὥ.ᜄ();
	}

	// Token: 0x06002B7E RID: 11134 RVA: 0x0021955C File Offset: 0x0021855C
	private StringCollection ᜄ()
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
		this.ᜀ = new StringCollection();
		base.ᜀ(default(SizeF), false);
		return this.ᜀ;
	}

	// Token: 0x06002B7F RID: 11135 RVA: 0x002195BC File Offset: 0x002185BC
	protected override void ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					return;
				default:
				{
					if (false)
					{
					}
					int num2 = this.ᜀ.ReadInt32();
					string @string = Encoding.Unicode.GetString(this.ᜀ.ReadBytes(num2));
					this.ᜀ.Add(@string.Substring(0, @string.Length - 1));
					if (true)
					{
					}
					num = 1;
					continue;
				}
				}
				break;
			case 1:
				return;
			}
			if (this.ᜁ.ᜃ() != GdiEmfRecordType.EmfGdiComment)
			{
				break;
			}
			num = 0;
		}
	}

	// Token: 0x06002B80 RID: 11136 RVA: 0x00219678 File Offset: 0x00218678
	protected override void ᜀ()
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
	}

	// Token: 0x06002B81 RID: 11137 RVA: 0x002196B4 File Offset: 0x002186B4
	protected override spr\u24A6 ᜂ()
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
		return null;
	}

	// Token: 0x040022BF RID: 8895
	private new StringCollection ᜀ;
}
