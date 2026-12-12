using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Security.Cryptography;
using Spire.Doc;

// Token: 0x0200041B RID: 1051
internal class sprᠾ
{
	// Token: 0x06003A7E RID: 14974 RVA: 0x003660F4 File Offset: 0x003650F4
	internal int ᜀ()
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

	// Token: 0x06003A7F RID: 14975 RVA: 0x00366138 File Offset: 0x00365138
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
		this.ᜁ = A_0;
	}

	// Token: 0x06003A80 RID: 14976 RVA: 0x0036617C File Offset: 0x0036517C
	internal byte[] ᜃ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_006F;
			case 1:
				if (this.ᜅ != null)
				{
					if (true)
					{
					}
					num = 3;
					continue;
				}
				goto IL_0091;
			case 3:
				goto IL_008F;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006F:
				num = 1;
				break;
			default:
				if (false)
				{
				}
				if (!this.ᜄ)
				{
					goto IL_0091;
				}
				num = 0;
				break;
			}
		}
		IL_008F:
		return this.ᜅ.Images.ᜁ(this.ᜂ);
		IL_0091:
		return this.ᜂ;
	}

	// Token: 0x06003A81 RID: 14977 RVA: 0x00366220 File Offset: 0x00365220
	internal byte[] ᜇ()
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
			if (this.ᜂ == null)
			{
				return null;
			}
			break;
		}
		if (true)
		{
		}
		return new HMACSHA1
		{
			Key = sprᠾ.ᜀ
		}.ComputeHash(this.ᜂ);
	}

	// Token: 0x06003A82 RID: 14978 RVA: 0x00366284 File Offset: 0x00365284
	internal int ᜅ()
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

	// Token: 0x06003A83 RID: 14979 RVA: 0x003662C8 File Offset: 0x003652C8
	internal void ᜂ(int A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_00A0:
			num = 0;
			break;
		default:
			if (false)
			{
			}
			goto IL_0046;
		}
		for (;;)
		{
			IL_001E:
			switch (num)
			{
			case 0:
				if (this.ᜅ != null)
				{
					num = 4;
					continue;
				}
				goto IL_006F;
			case 1:
				return;
			case 2:
				goto IL_006F;
			case 3:
				goto IL_006D;
			case 4:
				this.ᜅ.Images.ᜁ(this.ᜁ);
				num = 2;
				continue;
			case 5:
				if (this.ᜃ == 0)
				{
					num = 3;
					continue;
				}
				return;
			}
			goto IL_0046;
			IL_006F:
			this.ᜈ();
			num = 1;
		}
		IL_006D:
		goto IL_00A0;
		IL_0046:
		this.ᜃ = A_0;
		if (true)
		{
		}
		num = 5;
		goto IL_001E;
	}

	// Token: 0x06003A84 RID: 14980 RVA: 0x00366398 File Offset: 0x00365398
	internal bool ᜄ()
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

	// Token: 0x06003A85 RID: 14981 RVA: 0x003663DC File Offset: 0x003653DC
	internal void ᜀ(bool A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06003A86 RID: 14982 RVA: 0x00366420 File Offset: 0x00365420
	internal Size ᜁ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				if (this.ᜆ.Height == -2147483648)
				{
					num = 1;
					continue;
				}
				goto IL_00B1;
			case 1:
				goto IL_006E;
			case 3:
				goto IL_0088;
			case 4:
				num = 0;
				continue;
			}
			if (true)
			{
			}
			if (this.ᜆ.Width != -2147483648)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0088;
				default:
					if (false)
					{
					}
					num = 4;
					continue;
				}
			}
			IL_006E:
			this.ᜀ(this.ᜁ(this.ᜃ()));
			num = 3;
		}
		IL_0088:
		IL_00B1:
		return this.ᜆ;
	}

	// Token: 0x06003A87 RID: 14983 RVA: 0x003664E4 File Offset: 0x003654E4
	internal void ᜀ(Size A_0)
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
		this.ᜆ = A_0;
	}

	// Token: 0x06003A88 RID: 14984 RVA: 0x00366528 File Offset: 0x00365528
	internal ImageFormat ᜂ()
	{
		for (;;)
		{
			IL_0000:
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				}
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					this.ᜀ(this.ᜁ(this.ᜃ()));
					num = 2;
					continue;
				case 2:
					goto IL_0076;
				}
				if (this.ᜇ != null)
				{
					goto IL_0078;
				}
				num = 0;
			}
		}
		IL_0076:
		IL_0078:
		return this.ᜇ;
	}

	// Token: 0x06003A89 RID: 14985 RVA: 0x003665B4 File Offset: 0x003655B4
	internal void ᜀ(ImageFormat A_0)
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
		this.ᜇ = A_0;
	}

	// Token: 0x06003A8A RID: 14986 RVA: 0x003665F8 File Offset: 0x003655F8
	internal int ᜆ()
	{
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					switch (num)
					{
					case 1:
						this.ᜈ = this.ᜃ().Length;
						num = 2;
						continue;
					case 2:
						goto IL_0077;
					}
					if (this.ᜈ != -2147483648)
					{
						goto IL_0079;
					}
					num = 1;
					break;
				}
			}
		}
		IL_0077:
		IL_0079:
		return this.ᜈ;
	}

	// Token: 0x06003A8B RID: 14987 RVA: 0x00366684 File Offset: 0x00365684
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
		this.ᜈ = A_0;
	}

	// Token: 0x06003A8C RID: 14988 RVA: 0x003666C8 File Offset: 0x003656C8
	internal sprᠾ(byte[] A_0)
	{
		this.ᜂ = A_0;
	}

	// Token: 0x06003A8D RID: 14989 RVA: 0x00366704 File Offset: 0x00365704
	internal sprᠾ(Document A_0, byte[] A_1)
	{
		this.ᜅ = A_0;
		this.ᜂ = A_1;
	}

	// Token: 0x06003A8E RID: 14990 RVA: 0x00366748 File Offset: 0x00365748
	internal void ᜈ()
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
		this.ᜂ = null;
		this.ᜁ = 0;
		this.ᜃ = 0;
	}

	// Token: 0x06003A8F RID: 14991 RVA: 0x00366798 File Offset: 0x00365798
	internal void ᜀ(Image A_0)
	{
		for (;;)
		{
			IL_0000:
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0000;
				}
				if (false)
				{
				}
				switch (num)
				{
				case 1:
					this.ᜆ = A_0.Size;
					this.ᜇ = A_0.RawFormat;
					A_0.Dispose();
					num = 2;
					continue;
				case 2:
					return;
				}
				if (A_0 == null)
				{
					return;
				}
				num = 1;
			}
		}
	}

	// Token: 0x06003A90 RID: 14992 RVA: 0x00366824 File Offset: 0x00365824
	private Image ᜁ(byte[] A_0)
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
			if (A_0 == null)
			{
				return null;
			}
			break;
		}
		if (true)
		{
		}
		this.ᜈ = A_0.Length;
		return sprᠾ.ᜀ(A_0);
	}

	// Token: 0x06003A91 RID: 14993 RVA: 0x00366878 File Offset: 0x00365878
	internal static Image ᜀ(byte[] A_0)
	{
		Image image;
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
			image = null;
			if (A_0 == null)
			{
				return image;
			}
			break;
		}
		try
		{
			image = Image.FromStream(new MemoryStream(A_0), true, false);
			A_0 = null;
		}
		catch
		{
		}
		return image;
	}

	// Token: 0x06003A92 RID: 14994 RVA: 0x003668E4 File Offset: 0x003658E4
	// Note: this type is marked as 'beforefieldinit'.
	static sprᠾ()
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
		sprᠾ.ᜀ = new byte[]
		{
			73, 0, 109, 0, 103, 0, 72, 0, 97, 0,
			115, 0, 104, 0, 75, 0, 101, 0, 121, 0
		};
	}

	// Token: 0x04002B1C RID: 11036
	internal static readonly byte[] ᜀ;

	// Token: 0x04002B1D RID: 11037
	private int ᜁ;

	// Token: 0x04002B1E RID: 11038
	internal byte[] ᜂ;

	// Token: 0x04002B1F RID: 11039
	private int ᜃ;

	// Token: 0x04002B20 RID: 11040
	private bool ᜄ;

	// Token: 0x04002B21 RID: 11041
	private Document ᜅ;

	// Token: 0x04002B22 RID: 11042
	private Size ᜆ = new Size(int.MinValue, int.MinValue);

	// Token: 0x04002B23 RID: 11043
	private ImageFormat ᜇ;

	// Token: 0x04002B24 RID: 11044
	private int ᜈ = int.MinValue;
}
