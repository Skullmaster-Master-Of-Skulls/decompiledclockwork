using System;
using System.IO;
using System.Runtime.InteropServices;
using Spire.CompoundFile.Doc;

// Token: 0x020002DB RID: 731
internal class sprỷ : spr\u2578
{
	// Token: 0x060027E1 RID: 10209 RVA: 0x0027E4AC File Offset: 0x0027D4AC
	public sprỷ(sprḙ A_0, string A_1)
	{
		int num = 8;
		base..ctor(A_1);
		if (A_0 == null)
		{
			throw new ArgumentNullException(ClipboardData.b("ᵭѯqᅳ\u1775ᕷ", num));
		}
		this.ᜀ = A_0;
	}

	// Token: 0x060027E2 RID: 10210 RVA: 0x0027E4EC File Offset: 0x0027D4EC
	public virtual int ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num2;
		for (;;)
		{
			this.ᜀ(A_0, A_1, A_2);
			int num = 0;
			for (;;)
			{
				byte[] array;
				byte[] array2;
				switch (num)
				{
				case 0:
					if (A_1 == 0)
					{
						num = 5;
						continue;
					}
					num = 2;
					continue;
				case 1:
					if (A_1 != 0)
					{
						num = 4;
						continue;
					}
					return num2;
				case 2:
					goto IL_00DC;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DC;
					default:
						goto IL_0080;
					}
					break;
				case 4:
					Buffer.BlockCopy(array, 0, A_0, A_1, num2);
					num = 3;
					continue;
				case 5:
					if (true)
					{
					}
					num = 6;
					continue;
				case 6:
					array2 = A_0;
					goto IL_0088;
				}
				break;
				IL_0088:
				array = array2;
				uint num3 = 0U;
				this.ᜀ.ᜀ(array, (uint)A_2, ref num3);
				num2 = (int)num3;
				this.ᜁ += (long)((ulong)num3);
				num = 1;
				continue;
				IL_00DC:
				array2 = new byte[A_2];
				goto IL_0088;
			}
		}
		IL_0080:
		if (false)
		{
		}
		return num2;
	}

	// Token: 0x060027E3 RID: 10211 RVA: 0x0027E5E0 File Offset: 0x0027D5E0
	public virtual void ᜂ(byte[] A_0, int A_1, int A_2)
	{
		byte[] array;
		for (;;)
		{
			this.ᜀ(A_0, A_1, A_2);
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
						continue;
					default:
						goto IL_0079;
					}
					break;
				case 1:
					array = A_0;
					num = 0;
					continue;
				case 2:
					if (true)
					{
					}
					if (A_1 == 0)
					{
						num = 1;
						continue;
					}
					array = new byte[A_2];
					Buffer.BlockCopy(A_0, A_1, array, 0, A_2);
					num = 3;
					continue;
				case 3:
					goto IL_0057;
				}
				break;
			}
		}
		IL_0057:
		goto IL_008B;
		IL_0079:
		if (false)
		{
		}
		IL_008B:
		uint num2 = 0U;
		this.ᜀ.ᜁ(array, (uint)A_2, ref num2);
		this.ᜁ += (long)((ulong)num2);
	}

	// Token: 0x060027E4 RID: 10212 RVA: 0x0027E69C File Offset: 0x0027D69C
	public virtual long ᜀ(long A_0, SeekOrigin A_1)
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
		long num;
		this.ᜀ.ᜀ(A_0, A_1, out num);
		this.ᜁ = num;
		return num;
	}

	// Token: 0x060027E5 RID: 10213 RVA: 0x0027E6F0 File Offset: 0x0027D6F0
	public virtual void ᜁ(long A_0)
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
		this.ᜀ.ᜀ((ulong)A_0);
	}

	// Token: 0x060027E6 RID: 10214 RVA: 0x0027E738 File Offset: 0x0027D738
	public virtual long ᜅ()
	{
		int num = 2;
		for (;;)
		{
			switch (num)
			{
			case 0:
				sprỷ.ᜂ = true;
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
					num = 1;
					continue;
				}
				break;
			case 1:
				goto IL_005F;
			}
			IL_001C:
			if (!sprỷ.ᜂ)
			{
				num = 0;
				continue;
			}
			break;
			goto IL_001C;
		}
		IL_005F:
		long num2;
		this.ᜀ.ᜀ(0L, SeekOrigin.End, out num2);
		this.ᜀ.ᜀ(this.ᜁ, SeekOrigin.Begin, out this.ᜁ);
		return num2;
	}

	// Token: 0x060027E7 RID: 10215 RVA: 0x0027E7DC File Offset: 0x0027D7DC
	public virtual long ᜃ()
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

	// Token: 0x060027E8 RID: 10216 RVA: 0x0027E820 File Offset: 0x0027D820
	public override void ᜀ(long A_0)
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
		this.ᜁ = this.Seek(A_0, SeekOrigin.Begin);
	}

	// Token: 0x060027E9 RID: 10217 RVA: 0x0027E86C File Offset: 0x0027D86C
	public virtual bool ᜀ()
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
		return true;
	}

	// Token: 0x060027EA RID: 10218 RVA: 0x0027E8A8 File Offset: 0x0027D8A8
	public virtual bool ᜂ()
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
		return true;
	}

	// Token: 0x060027EB RID: 10219 RVA: 0x0027E8E4 File Offset: 0x0027D8E4
	public virtual bool ᜁ()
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
		return true;
	}

	// Token: 0x060027EC RID: 10220 RVA: 0x0027E920 File Offset: 0x0027D920
	public virtual void ᜄ()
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
		this.ᜀ.ᜀ(0U);
	}

	// Token: 0x060027ED RID: 10221 RVA: 0x0027E968 File Offset: 0x0027D968
	protected override void ᜀ(bool A_0)
	{
		for (;;)
		{
			base.Dispose(A_0);
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					goto IL_003B;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_003B;
					}
					goto Block_2;
				case 2:
					if (true)
					{
					}
					if (this.ᜀ != null)
					{
						num = 0;
						continue;
					}
					goto IL_008D;
				}
				break;
				IL_003B:
				this.ᜀ.ᜀ(0U);
				Marshal.FinalReleaseComObject(this.ᜀ);
				this.ᜀ = null;
				num = 1;
			}
		}
		Block_2:
		if (false)
		{
		}
		IL_008D:
		this.ᜁ = -1L;
	}

	// Token: 0x060027EE RID: 10222 RVA: 0x0027EA0C File Offset: 0x0027DA0C
	private void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 3;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				if (A_1 + A_2 > A_0.Length)
				{
					num2 = 3;
					continue;
				}
				num2 = 6;
				continue;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00E0;
				default:
					goto IL_00C6;
				}
				break;
			case 3:
				goto IL_009A;
			case 4:
				goto IL_0080;
			case 5:
				if (A_2 < 0)
				{
					num2 = 7;
					continue;
				}
				return;
			case 6:
				if (A_1 < 0)
				{
					num2 = 4;
					continue;
				}
				goto IL_00E0;
			case 7:
				goto IL_00FA;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			num2 = 1;
			continue;
			IL_00E0:
			num2 = 5;
		}
		IL_0080:
		if (true)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("٨൪୬ᱮᑰݲ", num));
		IL_009A:
		throw new ArgumentOutOfRangeException(ClipboardData.b("⡨ᥪὬ\u0e6eࡰ卲ٴṶ\u0378Ṻ兼彾\uee80\ue582\ue384\uf486\uec88ﾊ권\uee8eﾐ\uf792떔ﮖﲘ\uf59a煮\ueb9e즠莢솤좦첨\ud8aa쎬袮얰鎲\ud8b4횶춸\ud8ba햼龾꓀ꋂꛄ꿆\ue9c8\ua4ca만\ua7ce듐ꇒ", num));
		IL_00C6:
		if (false)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("୨Ṫ୬८ᑰŲ", num));
		IL_00FA:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ը\u0e6a\u036c\u086eհ\u1b72", num));
	}

	// Token: 0x040022FC RID: 8956
	private new sprḙ ᜀ;

	// Token: 0x040022FD RID: 8957
	private long ᜁ;

	// Token: 0x040022FE RID: 8958
	private static bool ᜂ;
}
