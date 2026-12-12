using System;
using Spire.Pdf.Exporting.XPS.Schema;
using Spire.Pdf.Graphics;

// Token: 0x02000AF5 RID: 2805
internal class sprḶ : IDisposable
{
	// Token: 0x060057D4 RID: 22484 RVA: 0x004628BC File Offset: 0x004618BC
	internal spr\u248D ᜂ()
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

	// Token: 0x060057D5 RID: 22485 RVA: 0x00462900 File Offset: 0x00461900
	public sprḶ(FixedPage A_0, spr\u248D A_1)
	{
		this.ᜀ = A_0;
		this.ᜁ = A_1;
		this.ᜃ = new PdfUnitConvertor();
	}

	// Token: 0x060057D6 RID: 22486 RVA: 0x0046292C File Offset: 0x0046192C
	public void ᜁ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_006C;
			case 2:
				this.ᜂ = new sprḶ.ᜀ(this.ᜀ);
				num = 1;
				continue;
			}
			for (;;)
			{
				if (true)
				{
				}
				if (this.ᜂ != null)
				{
					goto IL_006E;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0042;
				}
			}
			IL_0042:
			if (false)
			{
			}
			num = 2;
		}
		IL_006C:
		IL_006E:
		this.ᜂ();
	}

	// Token: 0x060057D7 RID: 22487 RVA: 0x004629BC File Offset: 0x004619BC
	private void ᜀ(Canvas A_0)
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
		PdfGraphicsState pdfGraphicsState = this.ᜂ().ᜂ().Save();
		this.ᜂ().ᜀ(A_0);
		this.ᜂ().ᜂ().Restore(pdfGraphicsState);
	}

	// Token: 0x060057D8 RID: 22488 RVA: 0x00462A28 File Offset: 0x00461A28
	private void ᜀ(Glyphs A_0)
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
		this.ᜂ().ᜁ(A_0);
	}

	// Token: 0x060057D9 RID: 22489 RVA: 0x00462A70 File Offset: 0x00461A70
	private void ᜀ(Path A_0)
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
		this.ᜂ().ᜀ(A_0);
	}

	// Token: 0x060057DA RID: 22490 RVA: 0x00462AB8 File Offset: 0x00461AB8
	internal void ᜀ()
	{
		int num = 12;
		for (;;)
		{
			IL_000A:
			int num2;
			switch (num)
			{
			case 0:
			{
				object obj;
				if (obj is Path)
				{
					num = 8;
					continue;
				}
				goto IL_00D1;
			}
			case 1:
				goto IL_00D1;
			case 2:
			{
				object obj;
				while (obj is Glyphs)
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
						num = 9;
						goto IL_000A;
					}
				}
				num = 0;
				continue;
			}
			case 3:
			{
				object obj;
				if (obj is Canvas)
				{
					num = 5;
					continue;
				}
				num = 2;
				continue;
			}
			case 4:
				return;
			case 5:
			{
				object obj;
				this.ᜀ((Canvas)obj);
				num = 1;
				continue;
			}
			case 6:
				goto IL_0120;
			case 7:
				goto IL_0120;
			case 8:
			{
				object obj;
				this.ᜀ((Path)obj);
				num = 13;
				continue;
			}
			case 9:
			{
				object obj;
				this.ᜀ((Glyphs)obj);
				num = 10;
				continue;
			}
			case 10:
				goto IL_00D1;
			case 11:
			{
				object[] items;
				if (num2 >= items.Length)
				{
					num = 4;
					continue;
				}
				object obj = items[num2];
				if (true)
				{
				}
				num = 3;
				continue;
			}
			case 13:
				goto IL_00D1;
			case 14:
			{
				object[] items = this.ᜀ.Items;
				num2 = 0;
				num = 6;
				continue;
			}
			}
			if (this.ᜀ.Items != null)
			{
				num = 14;
				continue;
			}
			break;
			IL_00D1:
			num2++;
			num = 7;
			continue;
			IL_0120:
			num = 11;
		}
	}

	// Token: 0x060057DB RID: 22491 RVA: 0x00462C64 File Offset: 0x00461C64
	private float ᜀ(double A_0)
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
		return this.ᜃ.ConvertFromPixels((float)A_0, PdfGraphicsUnit.Point);
	}

	// Token: 0x060057DC RID: 22492 RVA: 0x00462CB0 File Offset: 0x00461CB0
	public void ᜃ()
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

	// Token: 0x04003E0B RID: 15883
	private FixedPage ᜀ;

	// Token: 0x04003E0C RID: 15884
	private spr\u248D ᜁ;

	// Token: 0x04003E0D RID: 15885
	private sprḶ.ᜀ ᜂ;

	// Token: 0x04003E0E RID: 15886
	private PdfUnitConvertor ᜃ;

	// Token: 0x02000AF6 RID: 2806
	// (Invoke) Token: 0x060057DE RID: 22494
	private delegate void ᜀ();
}
