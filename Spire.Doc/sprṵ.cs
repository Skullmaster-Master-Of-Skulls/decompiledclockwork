using System;
using System.Runtime.InteropServices;
using Spire.CompoundFile.Doc;

// Token: 0x020001D4 RID: 468
internal class sprṵ
{
	// Token: 0x06001422 RID: 5154 RVA: 0x0014D3C8 File Offset: 0x0014C3C8
	internal sprṵ()
		: this(8228)
	{
	}

	// Token: 0x06001423 RID: 5155 RVA: 0x0014D3E0 File Offset: 0x0014C3E0
	internal sprṵ(int A_0)
	{
		int num = 8;
		base..ctor();
		if (A_0 < 1024)
		{
			A_0 = 1024;
		}
		if (A_0 > 2147483647)
		{
			throw new ArgumentOutOfRangeException(ClipboardData.b("ݭ㵯\u1771ᥳ\u1975\u0a77\u0379㹻ች\uef7f\ue181\uef83", num), ClipboardData.b("㡭ᅯṱų፵塷\u1979ᵻၽꁿ\uec81\ueb83\uf285ꢇ\ue889\ue98b꺍\uf78f\ue091\uf193\uf795\uec97ﾙ\uee9b뺝", num) + int.MaxValue.ToString());
		}
		this.ᜄ = Marshal.AllocCoTaskMem(A_0);
		this.ᜅ = A_0;
		if (this.ᜄ.ToInt64() == 0L)
		{
			throw new OutOfMemoryException(ClipboardData.b("⽭oɱᡳή᭷᭹ࡻ\u177d\uef7f\uec81ꒃ\uf185\ue987黎겋ﮍﺏ\uf391\uf693歹ﶗ몙\ue89b\uf19d肟쎡좣쪥잧즩춫\udaad햯銱\ud9b3펵햷햹캻잽\ue0bfꃁ\ua8c3꧅ꯇꇉ", num));
		}
	}

	// Token: 0x06001424 RID: 5156 RVA: 0x0014D488 File Offset: 0x0014C488
	internal void ᜀ(int A_0)
	{
		int num = 19;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (this.ᜄ.ToInt64() == 0L)
				{
					num2 = 2;
					continue;
				}
				return;
			case 2:
				goto IL_009A;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_010F;
				default:
					goto IL_00B2;
				}
				break;
			case 4:
				goto IL_004F;
			case 5:
				goto IL_010F;
			}
			if (A_0 <= this.ᜅ)
			{
				num2 = 4;
				continue;
			}
			num2 = 5;
			continue;
			IL_010F:
			if (A_0 > 2147483647)
			{
				num2 = 3;
			}
			else
			{
				this.ᜄ = Marshal.ReAllocCoTaskMem(this.ᜄ, A_0);
				this.ᜅ = A_0;
				num2 = 0;
			}
		}
		IL_004F:
		if (true)
		{
		}
		return;
		IL_009A:
		throw new OutOfMemoryException(ClipboardData.b("㡸\u0b7aർ\u137e\ue880\ue082\ue484\uf386\ue088\ue48a\ue38c꾎\ue690\uf292\ue694랖\uec98\uf59aﲜﶞ춠욢薤펦욨讪첬쎮\uddb0\udcb2횴횶춸\udeba鶼튾꓀껂\uaac4뗆냈\uebca꿌ꏎ뻐냒뻔", num));
		IL_00B2:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("ၸ㽺\u187c౾\ue880\uf182\ue084\ue386\uda88\ue28a\uf78c\uea8e", num), A_0, ClipboardData.b("⽸\u1a7aᅼ\u0a7e\ue480ꎂ\ue684\ue686\ue788ꮊ\ue38c\ue08e\ue590뎒\uf794\uf296릘ﲚ\uef9c爵삠힢삤햦覨\udfaa얬캮\udfb0鎲", num) + int.MaxValue);
	}

	// Token: 0x06001425 RID: 5157 RVA: 0x0014D5C0 File Offset: 0x0014C5C0
	internal void ᜀ(byte[] A_0)
	{
		int num = 6;
		int num2 = 0;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_003C;
			case 2:
				return;
			case 3:
				if (num3 == 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0092;
			}
			if (A_0 == null)
			{
				if (true)
				{
				}
				num2 = 1;
			}
			else
			{
				num3 = A_0.Length;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003C;
				default:
					if (false)
					{
					}
					num2 = 3;
					break;
				}
			}
		}
		IL_003C:
		throw new ArgumentNullException(ClipboardData.b("൫ᱭɯ㙱ᕳɵ\u1977", num));
		IL_0092:
		this.ᜀ(num3);
		Marshal.Copy(A_0, 0, this.ᜄ, num3);
	}

	// Token: 0x06001426 RID: 5158 RVA: 0x0014D674 File Offset: 0x0014C674
	internal void ᜀ(byte[] A_0, int A_1)
	{
		int num = 10;
		int num2 = 5;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (num3 == 0)
				{
					num2 = 3;
					continue;
				}
				goto IL_00CC;
			case 1:
				goto IL_00BB;
			case 2:
				goto IL_0046;
			case 3:
				return;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BB;
				default:
					goto IL_0079;
				}
				break;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_00BB:
			if (A_1 < 0)
			{
				num2 = 4;
			}
			else
			{
				num3 = A_0.Length - A_1;
				num2 = 0;
			}
		}
		IL_0046:
		throw new ArgumentNullException(ClipboardData.b("ᅯqٳ㉵\u1977\u0e79ᵻ", num));
		IL_0079:
		if (false)
		{
		}
		throw new ArgumentOutOfRangeException(ClipboardData.b("\u196fⅱs\u1775\u0a77\u0e79㕻ၽ\ue47f\ue781ﲃ", num));
		IL_00CC:
		this.ᜀ(num3);
		Marshal.Copy(A_0, A_1, this.ᜄ, num3);
	}

	// Token: 0x06001427 RID: 5159 RVA: 0x0014D764 File Offset: 0x0014C764
	internal void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 17;
		int num2 = 1;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_007B;
			case 2:
				goto IL_0044;
			case 3:
				goto IL_00E9;
			case 4:
			{
				if (true)
				{
				}
				int num3;
				if (num3 < A_2)
				{
					num2 = 3;
					continue;
				}
				goto IL_00FF;
			}
			case 5:
				return;
			case 6:
				if (A_2 > 0)
				{
					int num3 = A_0.Length - A_1;
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
				}
				num2 = 5;
				continue;
			case 7:
				if (A_1 < 0)
				{
					num2 = 0;
					continue;
				}
				num2 = 6;
				continue;
			}
			if (A_0 == null)
			{
				num2 = 2;
			}
			else
			{
				num2 = 7;
			}
		}
		IL_0044:
		throw new ArgumentNullException(ClipboardData.b("ᙶ\u0b78ॺ㥼Ṿ\uf580\ue282", num));
		IL_007B:
		throw new ArgumentOutOfRangeException(ClipboardData.b("Ṷ⩸\u0f7aᱼൾ\uf580쪂\ueb84\ue386\uec88\uf38a", num));
		IL_00E9:
		throw new ArgumentOutOfRangeException(ClipboardData.b("Ṷ㩸ᑺࡼᅾ\uf580ꎂ\uec84\uf486ꦈﾊ\ue28c\ue08e놐ﾒ\uf494\ue596ﺘﺚ", num));
		IL_00FF:
		this.ᜀ(A_2);
		Marshal.Copy(A_0, A_1, this.ᜄ, A_2);
	}

	// Token: 0x06001428 RID: 5160 RVA: 0x0014D888 File Offset: 0x0014C888
	internal void ᜀ(object A_0)
	{
		int num = 7;
		if (A_0 == null)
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
				throw new ArgumentNullException(ClipboardData.b("६੮ɰݲᱴ\u1976ᡸ\u0f7aᑼၾ\uef80", num));
			}
		}
		Marshal.PtrToStructure(this.ᜄ, A_0);
	}

	// Token: 0x06001429 RID: 5161 RVA: 0x0014D8F4 File Offset: 0x0014C8F4
	internal void ᜀ(byte[] A_0, object A_1)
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
		this.ᜀ(A_0);
		this.ᜀ(A_1);
	}

	// Token: 0x0600142A RID: 5162 RVA: 0x0014D940 File Offset: 0x0014C940
	internal void ᜀ(byte[] A_0, int A_1, object A_2)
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
		this.ᜀ(A_0, A_1);
		this.ᜀ(A_2);
	}

	// Token: 0x0600142B RID: 5163 RVA: 0x0014D98C File Offset: 0x0014C98C
	internal void ᜀ(byte[] A_0, int A_1, int A_2, object A_3)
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
		this.ᜀ(A_0, A_1, A_2);
		this.ᜀ(A_3);
	}

	// Token: 0x0600142C RID: 5164 RVA: 0x0014D9D8 File Offset: 0x0014C9D8
	internal void ᜀ(object A_0, byte[] A_1, int A_2, int A_3)
	{
		int num = 2;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (A_0 == null)
				{
					num2 = 1;
					continue;
				}
				goto IL_013F;
			case 1:
				goto IL_0108;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_008F;
				default:
					goto IL_00D5;
				}
				break;
			case 4:
				if (A_2 >= 0)
				{
					num2 = 8;
					continue;
				}
				goto IL_010A;
			case 5:
				goto IL_008D;
			case 6:
				goto IL_013D;
			case 7:
				if (A_2 >= A_1.Length)
				{
					num2 = 6;
					continue;
				}
				if (true)
				{
				}
				num2 = 9;
				continue;
			case 8:
				num2 = 7;
				continue;
			case 9:
				if (A_2 + A_3 > A_1.Length)
				{
					num2 = 5;
					continue;
				}
				num2 = 0;
				continue;
			}
			if (A_1 == null)
			{
				num2 = 3;
				continue;
			}
			IL_008F:
			num2 = 4;
		}
		IL_008D:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ŧ♩५mᝯٱᱳ", num));
		IL_00D5:
		if (false)
		{
		}
		throw new ArgumentNullException(ClipboardData.b("१ᡩṫ⩭ᕯűsήᙷ᭹ࡻ\u177d\uef7f\uec81", num));
		IL_0108:
		throw new ArgumentNullException(ClipboardData.b("㵧ѩ\u086b୭ɯṱ൳ήᙷᵹ⽻\u0a7d\uf27f\uf781\ue783\uf285ﶇ\uf889\ue98b", num));
		IL_010A:
		throw new ArgumentOutOfRangeException(ClipboardData.b("ŧ㥩ᡫ\u0f6dɯٱ㵳ᡵᱷόѻ", num));
		IL_013D:
		goto IL_010A;
		IL_013F:
		this.ᜀ(A_3);
		Marshal.StructureToPtr(A_0, this.ᜄ, false);
		Marshal.Copy(this.ᜄ, A_1, A_2, A_3);
		Marshal.DestroyStructure(this.ᜄ, A_0.GetType());
	}

	// Token: 0x0600142D RID: 5165 RVA: 0x0014DB5C File Offset: 0x0014CB5C
	internal static sprṵ ᜀ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 1:
				goto IL_006D;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					sprṵ.ᜆ = new sprṵ();
					break;
				}
				if (true)
				{
				}
				num = 1;
				continue;
			}
			if (sprṵ.ᜆ != null)
			{
				break;
			}
			num = 2;
		}
		IL_006D:
		return sprṵ.ᜆ;
	}

	// Token: 0x04001905 RID: 6405
	private const int ᜀ = 8228;

	// Token: 0x04001906 RID: 6406
	private const int ᜁ = 1024;

	// Token: 0x04001907 RID: 6407
	private const int ᜂ = 2147483647;

	// Token: 0x04001908 RID: 6408
	private const string ᜃ = "Application was unable to allocate memory block";

	// Token: 0x04001909 RID: 6409
	private IntPtr ᜄ;

	// Token: 0x0400190A RID: 6410
	private int ᜅ;

	// Token: 0x0400190B RID: 6411
	[ThreadStatic]
	private static sprṵ ᜆ;
}
