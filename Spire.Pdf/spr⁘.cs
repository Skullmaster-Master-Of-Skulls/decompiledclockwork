using System;
using System.Drawing;
using System.Drawing.Text;
using System.Runtime.InteropServices;

// Token: 0x020004F7 RID: 1271
internal class spr\u2058 : IDisposable
{
	// Token: 0x060021F3 RID: 8691 RVA: 0x001A18DC File Offset: 0x001A08DC
	public spr\u2058()
	{
		this.ᜀ = new PrivateFontCollection();
	}

	// Token: 0x060021F4 RID: 8692 RVA: 0x001A18FC File Offset: 0x001A08FC
	public void ᜀ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				this.ᜀ.Dispose();
				this.ᜀ = null;
				num = 2;
				continue;
			case 2:
				goto IL_0052;
			}
			goto IL_001C;
			IL_002C:
			num = 1;
			continue;
			IL_001C:
			if (true)
			{
			}
			if (this.ᜀ != null)
			{
				goto IL_002C;
			}
			IL_0052:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_002C;
			default:
				goto IL_0068;
			}
		}
		IL_0068:
		if (false)
		{
		}
		GC.SuppressFinalize(this);
	}

	// Token: 0x060021F5 RID: 8693 RVA: 0x001A1988 File Offset: 0x001A0988
	public FontFamily ᜀ(sprᝊ A_0)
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
		this.ᜀ(A_0.ᜊ().\u171C());
		return this.ᜀ(A_0.ᜀ());
	}

	// Token: 0x060021F6 RID: 8694 RVA: 0x001A19E0 File Offset: 0x001A09E0
	private void ᜀ(sprᣒ A_0)
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_003E;
			case 2:
				this.ᜀ((sprᣝ)A_0);
				num = 3;
				continue;
			case 3:
				goto IL_0087;
			case 4:
				IL_005E:
				if (A_0 is sprᣝ)
				{
					num = 2;
					continue;
				}
				goto IL_0087;
			}
			if (A_0 is spr\u1A6C)
			{
				num = 1;
				continue;
			}
			num = 4;
			continue;
			IL_0087:
			if (true)
			{
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_005E;
			default:
				goto IL_00A5;
			}
		}
		IL_003E:
		this.ᜀ.AddFontFile(((spr\u1A6C)A_0).ᜃ());
		return;
		IL_00A5:
		if (false)
		{
		}
	}

	// Token: 0x060021F7 RID: 8695 RVA: 0x001A1A98 File Offset: 0x001A0A98
	private void ᜀ(sprᣝ A_0)
	{
		for (;;)
		{
			byte[] array = A_0.ᜃ();
			GCHandle gchandle = GCHandle.Alloc(array, GCHandleType.Pinned);
			try
			{
				this.ᜀ.AddMemoryFont(gchandle.AddrOfPinnedObject(), array.Length);
			}
			finally
			{
				gchandle.Free();
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				goto IL_0046;
			}
		}
		IL_0046:
		if (true)
		{
		}
		if (false)
		{
		}
	}

	// Token: 0x060021F8 RID: 8696 RVA: 0x001A1B14 File Offset: 0x001A0B14
	private FontFamily ᜀ(string A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				FontFamily[] families = this.ᜀ.Families;
				int num = 0;
				int num2 = 0;
				for (;;)
				{
					IL_0010:
					switch (num2)
					{
					case 0:
						goto IL_004C;
					case 1:
						goto IL_004C;
					case 2:
					{
						FontFamily fontFamily;
						while (!spr\u1CC6.ᜀ(fontFamily.Name, A_0))
						{
							num++;
							switch ((1 == 1) ? 1 : 0)
							{
							case 0:
							case 2:
								continue;
							}
							if (false)
							{
							}
							num2 = 1;
							goto IL_0010;
						}
						num2 = 6;
						continue;
					}
					case 3:
					{
						if (num >= families.Length)
						{
							num2 = 4;
							continue;
						}
						FontFamily fontFamily = families[num];
						if (true)
						{
						}
						num2 = 2;
						continue;
					}
					case 4:
						goto IL_0064;
					case 5:
					{
						FontFamily fontFamily2;
						return fontFamily2;
					}
					case 6:
					{
						FontFamily fontFamily;
						FontFamily fontFamily2 = fontFamily;
						num2 = 5;
						continue;
					}
					}
					break;
					IL_004C:
					num2 = 3;
				}
			}
			IL_0064:
			return null;
		}
	}

	// Token: 0x04001D00 RID: 7424
	private PrivateFontCollection ᜀ;
}
