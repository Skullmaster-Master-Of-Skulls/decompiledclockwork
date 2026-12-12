using System;
using System.Drawing;
using System.IO;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Metafiles.Core;

// Token: 0x020009DE RID: 2526
internal class spr\u2002
{
	// Token: 0x06004DBC RID: 19900 RVA: 0x003EFBF8 File Offset: 0x003EEBF8
	public spr\u2002(byte[] A_0)
		: this(new MemoryStream(A_0))
	{
	}

	// Token: 0x06004DBD RID: 19901 RVA: 0x003EFC14 File Offset: 0x003EEC14
	public spr\u2002(Stream A_0)
	{
		this.ᜄ = A_0;
		this.ᜃ = spr\u2075.\u1712(A_0);
		this.ᜃ();
	}

	// Token: 0x06004DBE RID: 19902 RVA: 0x003EFC4C File Offset: 0x003EEC4C
	internal Stream \u1712()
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
		return this.ᜄ;
	}

	// Token: 0x06004DBF RID: 19903 RVA: 0x003EFC90 File Offset: 0x003EEC90
	internal int ᜐ()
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

	// Token: 0x06004DC0 RID: 19904 RVA: 0x003EFCD4 File Offset: 0x003EECD4
	internal MfMetafileType ᜄ()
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
		return this.ᜃ;
	}

	// Token: 0x06004DC1 RID: 19905 RVA: 0x003EFD18 File Offset: 0x003EED18
	internal bool ᜎ()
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
		return this.ᜃ == MfMetafileType.WmfPlaceable;
	}

	// Token: 0x06004DC2 RID: 19906 RVA: 0x003EFD5C File Offset: 0x003EED5C
	internal bool ᜏ()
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
		return this.ᜃ == MfMetafileType.EmfOnly;
	}

	// Token: 0x06004DC3 RID: 19907 RVA: 0x003EFDA0 File Offset: 0x003EEDA0
	internal bool ᜇ()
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
		return this.ᜃ == MfMetafileType.EmfPlusDual;
	}

	// Token: 0x06004DC4 RID: 19908 RVA: 0x003EFDE4 File Offset: 0x003EEDE4
	internal bool ᜑ()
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
		return this.ᜃ == MfMetafileType.EmfPlusOnly;
	}

	// Token: 0x06004DC5 RID: 19909 RVA: 0x003EFE28 File Offset: 0x003EEE28
	internal bool \u1716()
	{
		if (this.ᜇ())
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
				return true;
			}
		}
		return this.ᜑ();
	}

	// Token: 0x06004DC6 RID: 19910 RVA: 0x003EFE78 File Offset: 0x003EEE78
	internal bool \u1713()
	{
		if (this.ᜏ())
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
				return true;
			}
		}
		if (true)
		{
		}
		return this.\u1716();
	}

	// Token: 0x06004DC7 RID: 19911 RVA: 0x003EFEC8 File Offset: 0x003EEEC8
	internal float ᜅ()
	{
		int num = 6;
		for (;;)
		{
			for (;;)
			{
				MfMetafileType mfMetafileType = this.ᜃ;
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
					int num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							goto IL_009E;
						case 1:
							switch (mfMetafileType)
							{
							case MfMetafileType.Wmf:
							case MfMetafileType.WmfPlaceable:
								goto IL_0084;
							case MfMetafileType.EmfOnly:
							case MfMetafileType.EmfPlusOnly:
							case MfMetafileType.EmfPlusDual:
								goto IL_0078;
							default:
								num2 = 2;
								continue;
							}
							break;
						case 2:
							num2 = 0;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
		}
		IL_0078:
		return this.ᜆ.ᜃ();
		IL_0084:
		if (true)
		{
		}
		return this.ᜂ();
		IL_009E:
		throw new InvalidOperationException(PdfNamedAction.b("톃\ue885\ue387\ue489\ue38b轢ﺏ늑煉\uf395\uec97ﮙ瀞\uf79d첟잡蒣튥톧\udaa9즫肭", num));
	}

	// Token: 0x06004DC8 RID: 19912 RVA: 0x003EFF88 File Offset: 0x003EEF88
	internal float ᜈ()
	{
		int num = 0;
		for (;;)
		{
			for (;;)
			{
				MfMetafileType mfMetafileType = this.ᜃ;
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
					int num2 = 0;
					for (;;)
					{
						if (true)
						{
						}
						switch (num2)
						{
						case 0:
							switch (mfMetafileType)
							{
							case MfMetafileType.Wmf:
							case MfMetafileType.WmfPlaceable:
								goto IL_008C;
							case MfMetafileType.EmfOnly:
							case MfMetafileType.EmfPlusOnly:
							case MfMetafileType.EmfPlusDual:
								goto IL_0080;
							default:
								num2 = 1;
								continue;
							}
							break;
						case 1:
							num2 = 2;
							continue;
						case 2:
							goto IL_009E;
						}
						break;
					}
					break;
				}
				}
			}
		}
		IL_0080:
		return this.ᜆ.ᜅ();
		IL_008C:
		return this.ᜂ();
		IL_009E:
		throw new InvalidOperationException(PdfNamedAction.b("⭽\uee7f\ue981\uea83\ue985ﾇ\ue489겋\ue38d\uf58f\ue691\uf593\uf095\uf197\uf699鍊뺝풟\udba1풣쎥蚧", num));
	}

	// Token: 0x06004DC9 RID: 19913 RVA: 0x003F0048 File Offset: 0x003EF048
	internal float ᜉ()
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
		return this.ᜅ() / 96f;
	}

	// Token: 0x06004DCA RID: 19914 RVA: 0x003F0090 File Offset: 0x003EF090
	internal float ᜆ()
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
		return this.ᜈ() / 96f;
	}

	// Token: 0x06004DCB RID: 19915 RVA: 0x003F00D8 File Offset: 0x003EF0D8
	internal SizeF ᜋ()
	{
		int num = 8;
		for (;;)
		{
			for (;;)
			{
				MfMetafileType mfMetafileType = this.ᜃ;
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
					int num2 = 0;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							switch (mfMetafileType)
							{
							case MfMetafileType.Wmf:
							case MfMetafileType.WmfPlaceable:
								goto IL_008C;
							case MfMetafileType.EmfOnly:
							case MfMetafileType.EmfPlusOnly:
							case MfMetafileType.EmfPlusDual:
								goto IL_0080;
							default:
								num2 = 2;
								continue;
							}
							break;
						case 1:
							goto IL_009D;
						case 2:
							num2 = 1;
							continue;
						}
						break;
					}
					break;
				}
				}
			}
		}
		IL_0080:
		return this.ᜆ.ᜄ();
		IL_008C:
		return spr\u2002.ᜂ;
		IL_009D:
		throw new InvalidOperationException(PdfNamedAction.b("펅\ue687\ue189\ue28b\ue18d\ue78fﲑ뒓ﮕﶗ\uee99ﶛ\uf89d즟캡솣蚥\udca7펩\udcab쮭麯", num));
	}

	// Token: 0x06004DCC RID: 19916 RVA: 0x003F0198 File Offset: 0x003EF198
	public RectangleF ᜍ()
	{
		int num = 7;
		switch (0)
		{
		default:
			for (;;)
			{
				MfMetafileType mfMetafileType = this.ᜃ;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0044;
						default:
							goto IL_00CC;
						}
						break;
					case 1:
						goto IL_0044;
					case 2:
						if (this.ᜇ.ᜂ())
						{
							num2 = 3;
							continue;
						}
						goto IL_006B;
					case 3:
						goto IL_00A5;
					case 4:
						num2 = 0;
						continue;
					}
					break;
					IL_0044:
					switch (mfMetafileType)
					{
					case MfMetafileType.Wmf:
						goto IL_0136;
					case MfMetafileType.WmfPlaceable:
						if (true)
						{
						}
						num2 = 2;
						break;
					case MfMetafileType.EmfOnly:
					case MfMetafileType.EmfPlusOnly:
					case MfMetafileType.EmfPlusDual:
						goto IL_00D7;
					default:
						num2 = 4;
						break;
					}
				}
			}
			IL_006B:
			return spr\u2002.ᜁ;
			IL_00A5:
			return this.ᜇ.ᜃ();
			IL_00CC:
			if (false)
			{
			}
			throw new InvalidOperationException(PdfNamedAction.b("킄\ue986\ue288\ue58a\ue28c\uf88eﾐ뎒\uf894\uf296\ued98漢ﮜ\uf69e춠욢薤펦킨\udbaa좬膮", num));
			IL_00D7:
			return new RectangleF(this.ᜆ.ᜇ().X, this.ᜆ.ᜇ().Y, this.ᜆ.ᜇ().Width + 1f, this.ᜆ.ᜇ().Height + 1f);
			IL_0136:
			return this.ᜀ();
		}
	}

	// Token: 0x06004DCD RID: 19917 RVA: 0x003F0304 File Offset: 0x003EF304
	public SizeF ᜌ()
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
		return this.ᜍ().Size;
	}

	// Token: 0x06004DCE RID: 19918 RVA: 0x003F0350 File Offset: 0x003EF350
	public SizeF \u1714()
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
		return new SizeF((float)spr\u1AD4.ᜄ((double)this.ᜌ().Width, (double)this.ᜅ()), (float)spr\u1AD4.ᜄ((double)this.ᜌ().Height, (double)this.ᜈ()));
	}

	// Token: 0x06004DCF RID: 19919 RVA: 0x003F03C8 File Offset: 0x003EF3C8
	internal int ᜊ()
	{
		if (!this.\u1713())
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
				return this.ᜉ.ᜀ();
			}
		}
		if (true)
		{
		}
		return 0;
	}

	// Token: 0x06004DD0 RID: 19920 RVA: 0x003F041C File Offset: 0x003EF41C
	private void ᜃ()
	{
		for (;;)
		{
			this.ᜄ.Position = 0L;
			BinaryReader binaryReader = new BinaryReader(this.ᜄ);
			int num = 7;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_008C;
				case 1:
					if (this.ᜎ())
					{
						num = 6;
						continue;
					}
					goto IL_013D;
				case 2:
					goto IL_008C;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_011B;
					default:
						if (false)
						{
						}
						this.ᜆ = new sprἘ();
						this.ᜆ.ᜀ(binaryReader);
						num = 0;
						continue;
					}
					break;
				case 4:
					if (this.ᜃ == MfMetafileType.Wmf)
					{
						num = 8;
						continue;
					}
					goto IL_0164;
				case 5:
					goto IL_013D;
				case 6:
					this.ᜇ = new spr\u2559();
					this.ᜇ.ᜀ(binaryReader);
					num = 5;
					continue;
				case 7:
					if (this.\u1713())
					{
						num = 3;
						continue;
					}
					num = 1;
					continue;
				case 8:
					this.ᜁ();
					num = 9;
					continue;
				case 9:
					goto IL_011B;
				}
				break;
				IL_008C:
				this.ᜅ = (int)this.ᜄ.Position;
				num = 4;
				continue;
				IL_013D:
				this.ᜉ = new sprᴅ();
				this.ᜉ.ᜀ(binaryReader);
				num = 2;
			}
		}
		IL_011B:
		IL_0164:
		if (true)
		{
		}
	}

	// Token: 0x06004DD1 RID: 19921 RVA: 0x003F0598 File Offset: 0x003EF598
	private float ᜂ()
	{
		if (!this.ᜎ())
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
				return 96f;
			}
		}
		if (true)
		{
		}
		return (float)this.ᜇ.ᜁ();
	}

	// Token: 0x06004DD2 RID: 19922 RVA: 0x003F05F0 File Offset: 0x003EF5F0
	private void ᜁ()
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
		sprᡢ sprᡢ = new sprᡢ(this);
		this.ᜈ = sprᡢ.ᜢ();
	}

	// Token: 0x06004DD3 RID: 19923 RVA: 0x003F0640 File Offset: 0x003EF640
	private RectangleF ᜀ()
	{
		if (this.ᜈ.IsEmpty)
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
				return spr\u2002.ᜁ;
			}
		}
		return this.ᜈ;
	}

	// Token: 0x06004DD4 RID: 19924 RVA: 0x003F0698 File Offset: 0x003EF698
	public byte[] \u1715()
	{
		if (true)
		{
		}
		if (!this.\u1713())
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
				sprᡭ sprᡭ = new sprᡭ(this);
				return sprᡭ.ᜀ();
			}
			}
		}
		return null;
	}

	// Token: 0x06004DD5 RID: 19925 RVA: 0x003F06EC File Offset: 0x003EF6EC
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u2002()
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
		spr\u2002.ᜁ = new RectangleF(0f, 0f, 1280f, 1024f);
		spr\u2002.ᜂ = new SizeF(1280f, 1024f);
	}

	// Token: 0x04003847 RID: 14407
	public const float ᜀ = 96f;

	// Token: 0x04003848 RID: 14408
	public static readonly RectangleF ᜁ;

	// Token: 0x04003849 RID: 14409
	public static SizeF ᜂ;

	// Token: 0x0400384A RID: 14410
	private readonly MfMetafileType ᜃ;

	// Token: 0x0400384B RID: 14411
	private readonly Stream ᜄ;

	// Token: 0x0400384C RID: 14412
	private int ᜅ;

	// Token: 0x0400384D RID: 14413
	private sprἘ ᜆ;

	// Token: 0x0400384E RID: 14414
	private spr\u2559 ᜇ;

	// Token: 0x0400384F RID: 14415
	private RectangleF ᜈ = RectangleF.Empty;

	// Token: 0x04003850 RID: 14416
	private sprᴅ ᜉ;
}
