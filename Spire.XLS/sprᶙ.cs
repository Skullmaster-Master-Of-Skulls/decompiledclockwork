using System;
using System.Runtime.InteropServices;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x0200031C RID: 796
internal class sprᶙ
{
	// Token: 0x0600312F RID: 12591 RVA: 0x001C6D2C File Offset: 0x001C5D2C
	public sprᶙ()
		: this(8228)
	{
	}

	// Token: 0x06003130 RID: 12592 RVA: 0x001C6D44 File Offset: 0x001C5D44
	public sprᶙ(int A_0)
	{
		int num = 10;
		base..ctor();
		if (A_0 < 1024)
		{
			A_0 = 1024;
		}
		if (A_0 > 2147483647)
		{
			throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⤿ཁ⅃⭅❇㡉㕋\u0c4d㱏㵑㝓㵕", num), RecordTableEnumerator.b("ᘿ⍁⡃㍅ⵇ橉⽋⽍㹏㱑㭓≕硗㡙㥛繝ݟၡţݥᱧཀྵṫ乭", num) + int.MaxValue.ToString());
		}
		this.ᜄ = Marshal.AllocCoTaskMem(A_0);
		this.ᜅ = A_0;
		if (this.ᜄ.ToInt64() == 0L)
		{
			throw new OutOfMemoryException(RecordTableEnumerator.b("Ŀ㉁㑃⩅ⅇ⥉ⵋ㩍㥏㵑㩓癕⽗㭙⽛繝ᕟౡգѥѧཀྵ䱫\u1a6dὯ剱ᕳ\u1a75ᑷᕹύώ\uf47f\ue781ꒃ\ueb85\ued87\ue789\ue38bﲍ\ue98f늑\uf693歹\uf797蓮\uf79b", num));
		}
	}

	// Token: 0x06003131 RID: 12593 RVA: 0x001C6DEC File Offset: 0x001C5DEC
	public void ᜀ(int A_0)
	{
		int num = 2;
		int num2 = 5;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_0116;
			case 1:
				goto IL_0096;
			case 2:
				return;
			case 3:
				goto IL_00AD;
			case 4:
				if (A_0 > 2147483647)
				{
					num2 = 0;
					continue;
				}
				this.ᜄ = Marshal.ReAllocCoTaskMem(this.ᜄ, A_0);
				this.ᜅ = A_0;
				num2 = 1;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0096;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			}
			if (true)
			{
			}
			if (A_0 <= this.ᜅ)
			{
				num2 = 2;
				continue;
			}
			num2 = 4;
			continue;
			IL_0096:
			if (this.ᜄ.ToInt64() != 0L)
			{
				return;
			}
			num2 = 3;
		}
		return;
		IL_00AD:
		throw new OutOfMemoryException(RecordTableEnumerator.b("礷䨹䰻刽⤿⅁╃㉅ⅇ╉≋湍❏㍑❓癕ⵗ㑙㵛㱝\u0c5fݡ䑣ብݧ䩩൫ɭᱯᵱ\u1773\u1775౷ό屻\u137d\ue57f\uef81\ueb83\uf485\uf187ꪉ\uee8b\ue28dﾏ\uf191ﾓ", num));
		IL_0116:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("儷縹夻䴽⤿ぁ⅃≅ᭇ⍉㙋⭍", num), RecordTableEnumerator.b("渷嬹倻䬽┿扁❃❅♇⑉⍋㩍灏けㅓ癕㽗⡙㥛㽝ᑟݡᙣ䙥ᱧɩ൫m偯", num) + int.MaxValue);
	}

	// Token: 0x06003132 RID: 12594 RVA: 0x001C6F14 File Offset: 0x001C5F14
	public void ᜀ(byte[] A_0)
	{
		int num = 11;
		int num2 = 3;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (num3 == 0)
				{
					num2 = 2;
					continue;
				}
				goto IL_0092;
			case 1:
				goto IL_003C;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_002C;
				default:
					goto IL_0076;
				}
				break;
			}
			goto IL_0029;
			IL_002C:
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_0029:
			if (A_0 == null)
			{
				goto IL_002C;
			}
			num3 = A_0.Length;
			num2 = 0;
		}
		IL_003C:
		throw new ArgumentNullException(RecordTableEnumerator.b("\u2040ㅂ㝄\u0346⡈㽊ⱌ", num));
		IL_0076:
		if (false)
		{
		}
		return;
		IL_0092:
		this.ᜀ(num3);
		Marshal.Copy(A_0, 0, this.ᜄ, num3);
	}

	// Token: 0x06003133 RID: 12595 RVA: 0x001C6FC8 File Offset: 0x001C5FC8
	public void ᜀ(byte[] A_0, int A_1)
	{
		int num = 19;
		int num2 = 0;
		int num3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0072;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 1:
				if (A_1 < 0)
				{
					num2 = 5;
					continue;
				}
				num3 = A_0.Length - A_1;
				num2 = 3;
				continue;
			case 2:
				return;
			case 3:
				goto IL_0072;
			case 4:
				goto IL_0062;
			case 5:
				goto IL_00C7;
			}
			if (A_0 == null)
			{
				num2 = 4;
				continue;
			}
			if (true)
			{
			}
			num2 = 1;
			continue;
			IL_0072:
			if (num3 != 0)
			{
				goto IL_00C9;
			}
			num2 = 2;
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("⡈㥊㽌\u0b4eぐ❒㑔", num));
		IL_00C7:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("⁈ᡊ㥌⹎⍐❒᱔㥖㵘㹚╜", num));
		IL_00C9:
		this.ᜀ(num3);
		Marshal.Copy(A_0, A_1, this.ᜄ, num3);
	}

	// Token: 0x06003134 RID: 12596 RVA: 0x001C70B4 File Offset: 0x001C60B4
	public void ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 3;
		int num2 = 7;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				return;
			case 1:
				goto IL_0044;
			case 2:
			{
				int num3;
				if (num3 >= A_2)
				{
					goto IL_00FF;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_005D;
				default:
					if (true)
					{
					}
					if (false)
					{
					}
					num2 = 4;
					continue;
				}
				break;
			}
			case 3:
				if (A_1 < 0)
				{
					num2 = 5;
					continue;
				}
				num2 = 6;
				continue;
			case 4:
				goto IL_00E9;
			case 5:
				goto IL_0071;
			case 6:
			{
				if (A_2 <= 0)
				{
					num2 = 0;
					continue;
				}
				int num3 = A_0.Length - A_1;
				num2 = 2;
				continue;
			}
			}
			if (A_0 == null)
			{
				num2 = 1;
				continue;
			}
			IL_005D:
			num2 = 3;
		}
		IL_0044:
		throw new ArgumentNullException(RecordTableEnumerator.b("堸䤺似笾\u2040㝂⑄", num));
		IL_0071:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("倸栺䤼帾㍀㝂\u0c44⥆ⵈ⹊㕌", num));
		IL_00E9:
		throw new ArgumentOutOfRangeException(RecordTableEnumerator.b("倸砺刼䨾⽀㝂敄⹆㩈歊㥌⁎㹐獒㥔㙖⭘㱚㡜", num));
		IL_00FF:
		this.ᜀ(A_2);
		Marshal.Copy(A_0, A_1, this.ᜄ, A_2);
	}

	// Token: 0x06003135 RID: 12597 RVA: 0x001C71D8 File Offset: 0x001C61D8
	public object ᜀ(Type A_0)
	{
		int num = 2;
		if (A_0 == null)
		{
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_0024;
				}
			}
			IL_0024:
			if (true)
			{
			}
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("尷弹伻䨽⤿ⱁ╃㉅ⅇ╉≋", num));
		}
		return Marshal.PtrToStructure(this.ᜄ, A_0);
	}

	// Token: 0x06003136 RID: 12598 RVA: 0x001C7244 File Offset: 0x001C6244
	public void ᜀ(object A_0)
	{
		int num = 0;
		if (A_0 == null)
		{
			for (;;)
			{
				if (true)
				{
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					goto IL_002C;
				}
			}
			IL_002C:
			if (false)
			{
			}
			throw new ArgumentNullException(RecordTableEnumerator.b("刵崷䤹䠻圽⸿⍁ぃ⽅❇⑉", num));
		}
		Marshal.PtrToStructure(this.ᜄ, A_0);
	}

	// Token: 0x06003137 RID: 12599 RVA: 0x001C72B0 File Offset: 0x001C62B0
	public void ᜀ(byte[] A_0, object A_1)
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

	// Token: 0x06003138 RID: 12600 RVA: 0x001C72FC File Offset: 0x001C62FC
	public void ᜀ(byte[] A_0, int A_1, object A_2)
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

	// Token: 0x06003139 RID: 12601 RVA: 0x001C7348 File Offset: 0x001C6348
	public void ᜀ(byte[] A_0, int A_1, int A_2, object A_3)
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

	// Token: 0x0600313A RID: 12602 RVA: 0x001C7394 File Offset: 0x001C6394
	public void ᜀ(object A_0, byte[] A_1, int A_2)
	{
		int num = 4;
		int num2 = 3;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				goto IL_006E;
			case 1:
				goto IL_007C;
			case 2:
				goto IL_00E9;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_006E;
				default:
					if (false)
					{
					}
					break;
				}
				break;
			case 4:
				if (A_1 == null)
				{
					num2 = 2;
					continue;
				}
				num2 = 0;
				continue;
			case 5:
				goto IL_0062;
			}
			if (A_0 == null)
			{
				num2 = 5;
				continue;
			}
			if (true)
			{
			}
			num2 = 4;
			continue;
			IL_006E:
			if (A_1.Length >= A_2)
			{
				goto IL_00EB;
			}
			num2 = 1;
		}
		IL_0062:
		throw new ArgumentNullException(RecordTableEnumerator.b("䤹医䬽㈿⅁⅃", num));
		IL_007C:
		throw new ArgumentException(RecordTableEnumerator.b("嬹主䰽п❁㝃㉅ⅇ⑉ⵋ㩍㥏㵑㩓", num), RecordTableEnumerator.b("笹主䰽ℿ㭁摃㉅❇╉汋㵍㡏㵑♓≕", num));
		IL_00E9:
		throw new ArgumentNullException(RecordTableEnumerator.b("嬹主䰽п❁㝃㉅ⅇ⑉ⵋ㩍㥏㵑㩓", num));
		IL_00EB:
		this.ᜀ(A_2);
		Marshal.StructureToPtr(A_0, this.ᜄ, false);
		Marshal.Copy(this.ᜄ, A_1, 0, A_2);
		Marshal.DestroyStructure(this.ᜄ, A_0.GetType());
	}

	// Token: 0x040015B2 RID: 5554
	private const int ᜀ = 8228;

	// Token: 0x040015B3 RID: 5555
	private const int ᜁ = 1024;

	// Token: 0x040015B4 RID: 5556
	private const int ᜂ = 2147483647;

	// Token: 0x040015B5 RID: 5557
	private const string ᜃ = "Application was unable to allocate memory block";

	// Token: 0x040015B6 RID: 5558
	private IntPtr ᜄ;

	// Token: 0x040015B7 RID: 5559
	private int ᜅ;
}
