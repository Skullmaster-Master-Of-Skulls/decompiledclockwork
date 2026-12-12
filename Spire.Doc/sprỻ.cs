using System;
using System.IO;
using System.Runtime.InteropServices;
using Spire.CompoundFile.Doc;
using Spire.CompoundFile.Doc.Native;

// Token: 0x0200016E RID: 366
internal class sprỻ : spr\u21F4
{
	// Token: 0x06000C97 RID: 3223 RVA: 0x000D2410 File Offset: 0x000D1410
	public spr\u222F ᜂ()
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

	// Token: 0x06000C98 RID: 3224 RVA: 0x000D2454 File Offset: 0x000D1454
	public sprỻ()
	{
		this.ᜀ();
	}

	// Token: 0x06000C99 RID: 3225 RVA: 0x000D2470 File Offset: 0x000D1470
	public sprỻ(Stream A_0)
	{
		this.ᜀ(A_0);
	}

	// Token: 0x06000C9A RID: 3226 RVA: 0x000D248C File Offset: 0x000D148C
	public sprỻ(string A_0, STGM A_1)
	{
		int num = 14;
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
				Guid guid = new Guid(ClipboardData.b("䑳䙵䡷䩹䱻乽끿\ue081\ua983뚅뢇몉벋ꎍꂏꊑ꒓ꚕ떗\ud999겛꺝邟辡钣隥颧骩鲫麭肯花蒳蚵買貹", num));
				spr\u1CE7 spr_u1CE;
				int num2 = spr\u2443.StgCreateStorageEx(A_0, A_1, STGFMT.STGFMT_DOCFILE, 0, IntPtr.Zero, IntPtr.Zero, ref guid, out spr_u1CE);
				if (num2 != -2147287007)
				{
					if (num2 != -2147287008)
					{
						if (num2 != 0)
						{
							throw new ExternalException(ClipboardData.b("㝳\u1775ᙷᑹ፻\u0a7dꁿ\ued81\uf483\ue385\ue687ꪉﾋ揄ﾏ\ue091\uf593\uf195ﶗ뒙벛\ud89d즟캡솣蚥\ue6a7쮩솫쮭邯\udbb1잳貵颷", num) + A_0, num2);
						}
						this.ᜀ = new spr\u1DDA(spr_u1CE);
						return;
					}
				}
				throw new spr\u1D2E();
			}
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("ታήᑷό㉻ώ\ued7f\ue781", num));
	}

	// Token: 0x06000C9B RID: 3227 RVA: 0x000D2598 File Offset: 0x000D1598
	public void ᜄ()
	{
		for (;;)
		{
			this.ᜀ.ᜃ();
			if (true)
			{
			}
			int num = 0;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (this.ᜁ != null)
					{
						num = 1;
						continue;
					}
					return;
				case 1:
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							break;
						default:
							goto IL_0061;
						}
					}
					IL_0061:
					if (false)
					{
					}
					this.ᜁ.ᜀ();
					num = 2;
					continue;
				case 2:
					return;
				}
				break;
			}
		}
	}

	// Token: 0x06000C9C RID: 3228 RVA: 0x000D2624 File Offset: 0x000D1624
	private void ᜀ()
	{
		int num = 2;
		int num2;
		spr\u1CE7 spr_u1CE;
		for (;;)
		{
			num2 = spr\u2443.CreateILockBytesOnHGlobal(IntPtr.Zero, true, out this.ᜁ);
			int num3 = 2;
			for (;;)
			{
				switch (num3)
				{
				case 0:
					goto IL_0062;
				case 1:
					goto IL_00AE;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C5;
					default:
						if (false)
						{
						}
						if (num2 != 0)
						{
							num3 = 0;
							continue;
						}
						num2 = spr\u2443.StgCreateDocfileOnILockBytes(this.ᜁ, STGM.STGM_READWRITE | STGM.STGM_SHARE_EXCLUSIVE | STGM.STGM_CREATE, 0, out spr_u1CE);
						num3 = 3;
						continue;
					}
					break;
				case 3:
					if (num2 != 0)
					{
						if (true)
						{
						}
						num3 = 1;
						continue;
					}
					goto IL_00C5;
				}
				break;
			}
		}
		IL_0062:
		throw new ExternalException(ClipboardData.b("⭧୩ɫ䥭ѯ剱\u1773ѵᵷ᭹ࡻ᭽ꁿ캁\ueb83\ue585\ue387좉\uf58b揄\uf58f\ue191몓", num), num2);
		IL_00AE:
		throw new ExternalException(ClipboardData.b("⭧୩ɫ䥭ѯ剱\u1773ѵᵷ᭹ࡻ᭽ꁿ\uf181\uf083\ue985慎\ueb89\ueb8b\ueb8d낏\ufd91望뚕톗횙\uf39bﶝ쮟\ue0a1\udda3튥춧\ud9a9芫", num), num2);
		IL_00C5:
		this.ᜀ = new spr\u1DDA(spr_u1CE);
	}

	// Token: 0x06000C9D RID: 3229 RVA: 0x000D270C File Offset: 0x000D170C
	public void ᜁ(Stream A_0)
	{
		int num = 15;
		switch (0)
		{
		default:
		{
			int num2 = 4;
			int num5;
			for (;;)
			{
				uint num3;
				long num4;
				byte[] array;
				switch (num2)
				{
				case 0:
					goto IL_009E;
				case 1:
					if (num3 < 32768U)
					{
						num2 = 2;
						continue;
					}
					num4 += 32768L;
					num2 = 8;
					continue;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0089;
					}
					goto Block_5;
				case 3:
					goto IL_0074;
				case 5:
					goto IL_00C0;
				case 6:
					goto IL_005D;
				case 7:
					if (this.ᜁ == null)
					{
						num2 = 5;
						continue;
					}
					array = new byte[32768];
					num4 = 0L;
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 8:
					goto IL_0074;
				case 9:
					if (num5 != 0)
					{
						num2 = 0;
						continue;
					}
					A_0.Write(array, 0, (int)num3);
					num2 = 1;
					continue;
				}
				if (A_0 == null)
				{
					num2 = 6;
					continue;
				}
				num2 = 7;
				continue;
				IL_0089:
				num2 = 9;
				continue;
				IL_0074:
				num5 = this.ᜁ.ᜀ((ulong)num4, array, 32768U, out num3);
				goto IL_0089;
			}
			IL_005D:
			throw new ArgumentNullException(ClipboardData.b("ٴͶ\u0b78Ṻᱼቾ", num));
			IL_009E:
			throw new ExternalException(ClipboardData.b("⁴\u1976ᡸ\u197aᅼ\u1a7eꆀ\uf782\uea84Ꞇﮈ\uee8a\uec8c\ueb8e놐\uf192\uec94\ue396ﲘ\ue89a붜咽펠첢좤螦\ue0a8\ue7aa슬첮\udab0\uf1b2체쎶\udcb8좺", num), num5);
			IL_00C0:
			throw new ArgumentNullException(ClipboardData.b("ᡴ⡶ᕸᑺṼᑾ쎀廒\uf184\ue286愈", num));
			Block_5:
			if (false)
			{
			}
			return;
		}
		}
	}

	// Token: 0x06000C9E RID: 3230 RVA: 0x000D2898 File Offset: 0x000D1898
	private void ᜀ(Stream A_0)
	{
		int num = 0;
		if (A_0 != null)
		{
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_000E;
			}
			if (true)
			{
			}
			if (false)
			{
			}
			spr\u2443.CreateILockBytesOnHGlobal(IntPtr.Zero, true, out this.ᜁ);
			int num2 = (int)(A_0.Length - A_0.Position);
			byte[] array = new byte[num2];
			A_0.Read(array, 0, num2);
			uint num3;
			this.ᜁ.ᜁ(0UL, array, (uint)array.Length, out num3);
			this.ᜁ.ᜀ();
			spr\u1CE7 spr_u1CE;
			spr\u2443.StgOpenStorageOnILockBytes(this.ᜁ, null, STGM.STGM_SHARE_DENY_NONE | STGM.STGM_DIRECT_SWMR, 0, 0, out spr_u1CE);
			this.ᜀ = new spr\u1DDA(spr_u1CE);
			return;
		}
		IL_000E:
		throw new ArgumentNullException(ClipboardData.b("ᕥᱧᡩ५\u0f6dᵯ", num));
	}

	// Token: 0x06000C9F RID: 3231 RVA: 0x000D296C File Offset: 0x000D196C
	public spr\u2547 ᜁ()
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

	// Token: 0x06000CA0 RID: 3232 RVA: 0x000D29B0 File Offset: 0x000D19B0
	public void ᜂ(Stream A_0)
	{
		int num = 2;
		this.ᜄ();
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
				throw new Exception(ClipboardData.b("㱧ɩ५乭ᵯ\u1771sṵ\u1777ṹ屻ᅽ\uf27fꊁ\ueb83\uf685\ued87\uf889\ued8b揄憐\ufd91望뚕\uf197\ue999벛\uf09d쾟횡蒣쾥얧\udaa9삫쮭\uddafힱ\udab3습\uddb7\udeb9銻", num));
			}
		}
		if (true)
		{
		}
		this.ᜁ(A_0);
	}

	// Token: 0x06000CA1 RID: 3233 RVA: 0x000D2A20 File Offset: 0x000D1A20
	public void ᜀ(string A_0)
	{
		FileStream fileStream = new FileStream(A_0, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
		try
		{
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
					goto IL_0070;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003C;
					default:
						if (false)
						{
						}
						((IDisposable)fileStream).Dispose();
						num = 1;
						continue;
					}
					break;
				}
				goto IL_0031;
				IL_003C:
				num = 2;
				continue;
				IL_0031:
				if (true)
				{
				}
				if (fileStream != null)
				{
					goto IL_003C;
				}
				break;
			}
			IL_0070:;
		}
	}

	// Token: 0x06000CA2 RID: 3234 RVA: 0x000D2ABC File Offset: 0x000D1ABC
	public void ᜃ()
	{
		int num = 4;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_003D;
			case 1:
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
					if (this.ᜁ != null)
					{
						num = 3;
						continue;
					}
					goto IL_003D;
				}
				break;
			case 2:
				return;
			case 3:
				Marshal.FinalReleaseComObject(this.ᜁ);
				GC.SuppressFinalize(this.ᜁ);
				this.ᜁ = null;
				num = 0;
				continue;
			case 5:
				this.ᜀ.ᜂ();
				this.ᜀ = null;
				num = 1;
				continue;
			}
			if (this.ᜀ != null)
			{
				num = 5;
				continue;
			}
			break;
			IL_003D:
			GC.SuppressFinalize(this);
			num = 2;
		}
	}

	// Token: 0x04001433 RID: 5171
	private spr\u1DDA ᜀ;

	// Token: 0x04001434 RID: 5172
	private sprḂ ᜁ;

	// Token: 0x04001435 RID: 5173
	private spr\u222F ᜂ;
}
