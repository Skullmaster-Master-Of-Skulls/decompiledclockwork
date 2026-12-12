using System;
using System.IO;
using System.Runtime.InteropServices;
using Spire.CompoundFile.XLS.Native;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x02000549 RID: 1353
internal class sprᦿ : spr\u2496
{
	// Token: 0x06005229 RID: 21033 RVA: 0x00332E64 File Offset: 0x00331E64
	public sprᦿ()
	{
		this.ᜀ();
	}

	// Token: 0x0600522A RID: 21034 RVA: 0x00332E80 File Offset: 0x00331E80
	public sprᦿ(Stream A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x0600522B RID: 21035 RVA: 0x00332E9C File Offset: 0x00331E9C
	public sprᦿ(string A_0, STGM A_1)
	{
		int num = 0;
		base..ctor();
		if (A_0 != null)
		{
			while (A_0.Length != 0)
			{
				if ((A_1 & STGM.STGM_CREATE) == STGM.STGM_READ)
				{
					using (FileStream fileStream = new FileStream(A_0, FileMode.Open, FileAccess.Read, FileShare.Read))
					{
						this.ᜀ(fileStream);
						return;
					}
					continue;
				}
				Guid guid = new Guid(RecordTableEnumerator.b("ص࠷ਹ\u0c3b\u0e3d瀿牁♃歅硇穉籋繍絏扑摓晕桗睙Ὓ湝偟剡䥣噥塧婩屫幭䁯䉱䑳䙵䡷乹䩻", num));
				spr\u1ADF spr_u1ADF;
				int num2 = spr\u2019.StgCreateStorageEx(A_0, A_1, STGFMT.STGFMT_DOCFILE, 0, IntPtr.Zero, IntPtr.Zero, ref guid, out spr_u1ADF);
				if (num2 != -2147287007)
				{
					if (num2 != -2147287008)
					{
						if (num2 != 0)
						{
							throw new ExternalException(RecordTableEnumerator.b("电夷吹刻儽㐿扁⭃㙅ⵇ⑉汋㵍\u244f㵑♓㝕㽗㽙牛繝♟ୡࡣ\u0365䡧⑩൫\u036dᕯ剱ᵳյ䉷婹", num) + A_0, num2);
						}
						this.ᜀ = new spr\u24E8(spr_u1ADF);
						return;
					}
				}
				throw new spr\u2551();
			}
		}
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("倵儷嘹夻瀽ℿ⽁⅃", num));
	}

	// Token: 0x0600522C RID: 21036 RVA: 0x00332FA8 File Offset: 0x00331FA8
	public void ᜁ()
	{
		for (;;)
		{
			this.ᜀ.ᜃ();
			if (true)
			{
			}
			int num = 1;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return;
				case 1:
					if (this.ᜁ != null)
					{
						goto IL_0041;
					}
					return;
				case 2:
					this.ᜁ.ᜀ();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0041;
					default:
						if (false)
						{
						}
						num = 0;
						continue;
					}
					break;
				}
				break;
				IL_0041:
				num = 2;
			}
		}
	}

	// Token: 0x0600522D RID: 21037 RVA: 0x00333034 File Offset: 0x00332034
	private void ᜀ()
	{
		int num = 13;
		int num2;
		spr\u1ADF spr_u1ADF;
		for (;;)
		{
			num2 = spr\u2019.CreateILockBytesOnHGlobal(IntPtr.Zero, true, out this.ᜁ);
			int num3 = 0;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					if (num2 == 0)
					{
						num2 = spr\u2019.StgCreateDocfileOnILockBytes(this.ᜁ, STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE | STGM.STGM_CREATE, 0, out spr_u1ADF);
						num3 = 3;
						continue;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00AA;
					default:
						if (false)
						{
						}
						num3 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0074;
				case 2:
					goto IL_00B8;
				case 3:
					goto IL_00AA;
				}
				break;
				IL_00AA:
				if (num2 == 0)
				{
					goto IL_00CF;
				}
				num3 = 2;
			}
		}
		IL_0074:
		throw new ExternalException(RecordTableEnumerator.b("B⑄⥆湈㽊浌ⱎ⍐㙒㑔⍖㱘筚ᅜぞɠࡢ❤Ṧᵨ\u0e6aṬ䅮", num), num2);
		IL_00B8:
		throw new ExternalException(RecordTableEnumerator.b("B⑄⥆湈㽊浌ⱎ⍐㙒㑔⍖㱘筚⹜⭞\u0e60ᅢѤf౨䭪ɬŮ兰㩲㥴ᡶ\u1a78ၺ㽼پ\uf580\ue682\uf684ꦆ", num), num2);
		IL_00CF:
		this.ᜀ = new spr\u24E8(spr_u1ADF);
	}

	// Token: 0x0600522E RID: 21038 RVA: 0x0033311C File Offset: 0x0033211C
	public void ᜁ(Stream A_0)
	{
		int num = 9;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			int num5;
			for (;;)
			{
				byte[] array;
				long num3;
				uint num4;
				switch (num2)
				{
				case 0:
					if (this.ᜁ == null)
					{
						num2 = 3;
						continue;
					}
					array = new byte[32768];
					num3 = 0L;
					num2 = 4;
					continue;
				case 2:
					goto IL_0074;
				case 3:
					goto IL_00CD;
				case 4:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						goto IL_0074;
					}
					break;
				case 5:
					goto IL_00AB;
				case 6:
					if (num4 < 32768U)
					{
						num2 = 8;
						continue;
					}
					num3 += 32768L;
					num2 = 2;
					continue;
				case 7:
					goto IL_005D;
				case 8:
					return;
				case 9:
					if (num5 != 0)
					{
						num2 = 5;
						continue;
					}
					A_0.Write(array, 0, (int)num4);
					num2 = 6;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 7;
					continue;
				}
				num2 = 0;
				continue;
				IL_0074:
				num5 = this.ᜁ.ᜀ((ulong)num3, array, 32768U, out num4);
				num2 = 9;
			}
			IL_005D:
			throw new ArgumentNullException(RecordTableEnumerator.b("䰾㕀ㅂ⁄♆⑈", num));
			IL_00AB:
			throw new ExternalException(RecordTableEnumerator.b("樾⽀≂❄⭆ⱈ歊㥌⁎煐⅒ご㙖㵘筚㽜♞ᕠ٢ᙤ䝦ཨᥪɬɮ兰㩲㥴ᡶ\u1a78ၺ㽼پ\uf580\ue682\uf684", num), num5);
			IL_00CD:
			throw new ArgumentNullException(RecordTableEnumerator.b("刾Ṁ⽂⩄⑆≈\u094a㑌㭎㑐⁒", num));
		}
		}
	}

	// Token: 0x0600522F RID: 21039 RVA: 0x003332AC File Offset: 0x003322AC
	private void ᜀ(Stream A_0)
	{
		int num = 9;
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_000C;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u2019.CreateILockBytesOnHGlobal(IntPtr.Zero, true, out this.ᜁ);
			int num2 = (int)(A_0.Length - A_0.Position);
			byte[] array = new byte[num2];
			A_0.Read(array, 0, num2);
			uint num3;
			this.ᜁ.ᜁ(0UL, array, (uint)array.Length, out num3);
			this.ᜁ.ᜀ();
			spr\u1ADF spr_u1ADF;
			spr\u2019.StgOpenStorageOnILockBytes(this.ᜁ, null, STGM.STGM_SHARE_DENY_NONE | STGM.STGM_DIRECT_SWMR, 0, 0, out spr_u1ADF);
			this.ᜀ = new spr\u24E8(spr_u1ADF);
			return;
		}
		IL_000C:
		throw new ArgumentNullException(RecordTableEnumerator.b("䰾㕀ㅂ⁄♆⑈", num));
	}

	// Token: 0x06005230 RID: 21040 RVA: 0x00333380 File Offset: 0x00332380
	public spr\u20C3 ᜃ()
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

	// Token: 0x06005231 RID: 21041 RVA: 0x003333C4 File Offset: 0x003323C4
	public void ᜂ(Stream A_0)
	{
		int num = 4;
		this.ᜁ();
		if (this.ᜁ == null)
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
				throw new Exception(RecordTableEnumerator.b("渹吻嬽怿⽁⅃㉅⁇╉⡋湍㽏⁑瑓㥕⡗㽙⹛㽝ᑟୡ\u0b63ࡥ䡧\u0369Ὣ乭ṯᵱs噵ᅷ\u1779౻ች\ue57f\uef81\ue183\ue885ﲇ\uef89\ue88bꂍ", num));
			}
		}
		if (true)
		{
		}
		this.ᜁ(A_0);
	}

	// Token: 0x06005232 RID: 21042 RVA: 0x00333434 File Offset: 0x00332434
	public void ᜀ(string A_0)
	{
		FileStream fileStream = new FileStream(A_0, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
		try
		{
			if (true)
			{
			}
			this.ᜂ(fileStream);
		}
		finally
		{
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 1:
					((IDisposable)fileStream).Dispose();
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num = 2;
						continue;
					}
					break;
				case 2:
					goto IL_0070;
				}
				IL_0039:
				if (fileStream != null)
				{
					num = 1;
					continue;
				}
				break;
				goto IL_0039;
			}
			IL_0070:;
		}
	}

	// Token: 0x06005233 RID: 21043 RVA: 0x003334D0 File Offset: 0x003324D0
	public void ᜂ()
	{
		int num = 3;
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
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					Marshal.ReleaseComObject(this.ᜁ);
					GC.SuppressFinalize(this.ᜁ);
					this.ᜁ = null;
					goto IL_0096;
				case 1:
					this.ᜀ.ᜂ();
					this.ᜀ = null;
					num = 4;
					continue;
				case 2:
					goto IL_0068;
				case 4:
					if (this.ᜁ != null)
					{
						num = 0;
						continue;
					}
					goto IL_0068;
				case 5:
					return;
				}
				if (this.ᜀ != null)
				{
					num = 1;
					continue;
				}
				return;
				IL_0068:
				GC.SuppressFinalize(this);
				num = 5;
				continue;
			}
			IL_0096:
			num = 2;
		}
	}

	// Token: 0x040024A3 RID: 9379
	private spr\u24E8 ᜀ;

	// Token: 0x040024A4 RID: 9380
	private sprᥖ ᜁ;
}
