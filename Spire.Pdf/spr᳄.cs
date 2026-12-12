using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.InteropServices;
using Spire.Pdf.Actions;
using Spire.Pdf.Graphics;

// Token: 0x0200050B RID: 1291
internal class spr\u1CC4 : IDisposable
{
	// Token: 0x060022C3 RID: 8899 RVA: 0x001AD488 File Offset: 0x001AC488
	public spr\u1C3A ᜅ()
	{
		if (this.ᜁ().ᜏ() == null)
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
				return this.ᜋ;
			}
		}
		return this.ᜁ().ᜏ();
	}

	// Token: 0x060022C4 RID: 8900 RVA: 0x001AD4E4 File Offset: 0x001AC4E4
	public void ᜀ(spr\u1C3A A_0)
	{
		int num = 0;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (this.ᜁ() == null)
				{
					goto IL_009F;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0081;
				default:
					if (false)
					{
					}
					num2 = 2;
					continue;
				}
				break;
			case 2:
				goto IL_007F;
			case 3:
				goto IL_003C;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 3;
			}
			else
			{
				num2 = 1;
			}
		}
		IL_003C:
		goto IL_0081;
		IL_007F:
		this.ᜁ().ᜀ(A_0);
		return;
		IL_0081:
		throw new ArgumentNullException(PdfNamedAction.b("ⱽ\ue57f\uec81\ue083\ue385慎\uef89ﺋ", num));
		IL_009F:
		this.ᜋ = A_0;
	}

	// Token: 0x060022C5 RID: 8901 RVA: 0x001AD598 File Offset: 0x001AC598
	public Metafile ᜂ()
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
		return this.ᜉ;
	}

	// Token: 0x060022C6 RID: 8902 RVA: 0x001AD5DC File Offset: 0x001AC5DC
	public void ᜁ(Metafile A_0)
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
	}

	// Token: 0x060022C7 RID: 8903 RVA: 0x001AD620 File Offset: 0x001AC620
	public object ᜄ()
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
		return this.ᜁ().ᜎ();
	}

	// Token: 0x060022C8 RID: 8904 RVA: 0x001AD668 File Offset: 0x001AC668
	public object ᜀ()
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
		return this.ᜁ().ᜉ();
	}

	// Token: 0x060022C9 RID: 8905 RVA: 0x001AD6B0 File Offset: 0x001AC6B0
	internal sprἈ ᜁ()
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
		return this.ᜊ;
	}

	// Token: 0x060022CA RID: 8906 RVA: 0x001AD6F4 File Offset: 0x001AC6F4
	static spr\u1CC4()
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
		spr\u1CC4.ᜆ = Marshal.SizeOf(typeof(int));
		spr\u1CC4.ᜇ = Marshal.SizeOf(typeof(short));
		spr\u1CC4.ᜈ = Marshal.SizeOf(typeof(float));
	}

	// Token: 0x060022CB RID: 8907 RVA: 0x001AD76C File Offset: 0x001AC76C
	private spr\u1CC4()
	{
	}

	// Token: 0x060022CC RID: 8908 RVA: 0x001AD780 File Offset: 0x001AC780
	public spr\u1CC4(spr\u1C3A A_0, Metafile A_1)
	{
		int num = 13;
		this..ctor();
		if (A_1 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\ue68a\ue88cﮎ\uf090햒ﲔﮖﲘ", num));
		}
		this.ᜀ(A_1);
		this.ᜀ(A_0);
	}

	// Token: 0x060022CD RID: 8909 RVA: 0x001AD7C4 File Offset: 0x001AC7C4
	public void ᜃ()
	{
		int num = 7;
		for (;;)
		{
			switch (num)
			{
			case 0:
				return;
			case 1:
				goto IL_00D1;
			case 2:
				goto IL_004F;
			case 3:
				if (this.ᜍ)
				{
					num = 8;
					continue;
				}
				goto IL_00D1;
			case 4:
				this.ᜉ.Dispose();
				if (true)
				{
				}
				num = 1;
				continue;
			case 5:
				goto IL_0078;
			case 6:
				if (this.ᜉ != null)
				{
					num = 4;
					continue;
				}
				goto IL_00D1;
			case 8:
				num = 6;
				continue;
			case 9:
				if (this.ᜊ != null)
				{
					num = 10;
					continue;
				}
				goto IL_0078;
			case 10:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_004F;
				default:
					if (false)
					{
					}
					this.ᜊ.ᜅ();
					this.ᜊ = null;
					num = 5;
					continue;
				}
				break;
			}
			if (!this.ᜌ)
			{
				num = 2;
				continue;
			}
			break;
			IL_004F:
			num = 9;
			continue;
			IL_0078:
			num = 3;
			continue;
			IL_00D1:
			this.ᜉ = null;
			this.ᜌ = true;
			num = 0;
		}
	}

	// Token: 0x060022CE RID: 8910 RVA: 0x001AD904 File Offset: 0x001AC904
	public bool ᜆ()
	{
		switch (0)
		{
		default:
		{
			bool flag = true;
			RectangleF rectangleF = new RectangleF(0f, 0f, (float)this.ᜂ().Width, (float)this.ᜂ().Height);
			try
			{
				Bitmap bitmap = new Bitmap(1, 1);
				try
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
						Graphics graphics = Graphics.FromImage(bitmap);
						try
						{
							graphics.EnumerateMetafile(this.ᜂ(), rectangleF.Location, this.ᜁ().ᜍ());
						}
						finally
						{
							int num = 2;
							for (;;)
							{
								switch (num)
								{
								case 0:
									((IDisposable)graphics).Dispose();
									num = 1;
									continue;
								case 1:
									goto IL_00CF;
								}
								if (graphics == null)
								{
									break;
								}
								num = 0;
							}
							IL_00CF:;
						}
						break;
					}
					}
				}
				finally
				{
					int num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							goto IL_010F;
						case 2:
							((IDisposable)bitmap).Dispose();
							num = 0;
							continue;
						}
						if (bitmap == null)
						{
							break;
						}
						num = 2;
					}
					IL_010F:;
				}
			}
			catch (Exception ex)
			{
				flag = false;
				this.ᜅ().ᜀ(ex);
			}
			if (true)
			{
			}
			return flag;
		}
		}
	}

	// Token: 0x060022CF RID: 8911 RVA: 0x001ADA6C File Offset: 0x001ACA6C
	private void ᜀ(Metafile A_0)
	{
		int num = 7;
		int num2 = 0;
		for (;;)
		{
			MetafileHeader metafileHeader;
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
				goto IL_0129;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0129;
				default:
					if (false)
					{
					}
					goto IL_00C0;
				}
				break;
			case 3:
				if (this.ᜉ != A_0)
				{
					num2 = 1;
					continue;
				}
				return;
			case 4:
				this.ᜍ = true;
				num2 = 2;
				continue;
			case 5:
				if (!metafileHeader.IsEmfOrEmfPlus())
				{
					num2 = 4;
					continue;
				}
				goto IL_00C0;
			case 6:
				goto IL_0059;
			case 7:
				return;
			}
			if (A_0 == null)
			{
				num2 = 6;
				continue;
			}
			num2 = 3;
			continue;
			IL_00C0:
			this.ᜉ = PdfMetafile.ᜁ(A_0);
			SizeF sizeF = new SizeF(this.ᜉ.HorizontalResolution, this.ᜉ.VerticalResolution);
			metafileHeader = this.ᜉ.GetMetafileHeader();
			this.ᜀ(metafileHeader, sizeF);
			num2 = 7;
			continue;
			IL_0129:
			metafileHeader = A_0.GetMetafileHeader();
			num2 = 5;
		}
		IL_0059:
		throw new ArgumentNullException(PdfNamedAction.b("\ue884\ue286ﶈ\uea8a쮌\ue68e\ufd90\uf692", num));
	}

	// Token: 0x060022D0 RID: 8912 RVA: 0x001ADBA8 File Offset: 0x001ACBA8
	private void ᜀ(MetafileHeader A_0, SizeF A_1)
	{
		int num = 16;
		int num2 = 8;
		for (;;)
		{
			MetafileType type;
			switch (num2)
			{
			case 0:
				switch (type)
				{
				case MetafileType.Wmf:
					this.ᜊ = new spr\u19EC(MetafileType.Wmf, A_1);
					num2 = 2;
					continue;
				case MetafileType.WmfPlaceable:
					goto IL_00EC;
				case MetafileType.Emf:
					this.ᜊ = new spr\u19EC(MetafileType.Emf, A_1);
					num2 = 9;
					continue;
				case MetafileType.EmfPlusOnly:
					this.ᜊ = new spr\u251D(MetafileType.EmfPlusOnly, A_1);
					num2 = 6;
					continue;
				case MetafileType.EmfPlusDual:
					this.ᜊ = new spr\u251D(MetafileType.EmfPlusDual, A_1);
					num2 = 1;
					continue;
				default:
					num2 = 4;
					continue;
				}
				break;
			case 1:
				goto IL_00EC;
			case 2:
				if (true)
				{
				}
				goto IL_00EC;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0158;
				default:
					goto IL_006A;
				}
				break;
			case 4:
				num2 = 5;
				continue;
			case 5:
				goto IL_00EC;
			case 6:
				goto IL_00EC;
			case 7:
				this.ᜁ().ᜀ(this.ᜅ());
				goto IL_0158;
			case 9:
				goto IL_00EC;
			case 10:
				if (this.ᜅ() != null)
				{
					num2 = 7;
					continue;
				}
				goto IL_0192;
			case 11:
				goto IL_0163;
			}
			if (A_0 == null)
			{
				num2 = 3;
				continue;
			}
			type = A_0.Type;
			num2 = 0;
			continue;
			IL_00EC:
			num2 = 10;
			continue;
			IL_0158:
			num2 = 11;
		}
		IL_006A:
		if (false)
		{
		}
		throw new ArgumentNullException(PdfNamedAction.b("\ue68d\uf58f\uf391\uf093\uf395\uea97", num));
		IL_0163:
		IL_0192:
		this.ᜁ().ᜀ(this.ᜂ());
	}

	// Token: 0x04001D8E RID: 7566
	private const byte ᜀ = 2;

	// Token: 0x04001D8F RID: 7567
	private const byte ᜁ = 4;

	// Token: 0x04001D90 RID: 7568
	private const int ᜂ = 268435456;

	// Token: 0x04001D91 RID: 7569
	private const int ᜃ = 65280;

	// Token: 0x04001D92 RID: 7570
	private const int ᜄ = 24576;

	// Token: 0x04001D93 RID: 7571
	private const int ᜅ = 4;

	// Token: 0x04001D94 RID: 7572
	private static readonly int ᜆ;

	// Token: 0x04001D95 RID: 7573
	private static readonly int ᜇ;

	// Token: 0x04001D96 RID: 7574
	private static readonly int ᜈ;

	// Token: 0x04001D97 RID: 7575
	private Metafile ᜉ;

	// Token: 0x04001D98 RID: 7576
	private sprἈ ᜊ;

	// Token: 0x04001D99 RID: 7577
	private spr\u1C3A ᜋ;

	// Token: 0x04001D9A RID: 7578
	private bool ᜌ;

	// Token: 0x04001D9B RID: 7579
	private bool ᜍ;
}
