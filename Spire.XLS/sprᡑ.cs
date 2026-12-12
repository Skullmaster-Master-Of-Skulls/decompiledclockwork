using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Spreadsheet.Collections;
using Spire.Xls.Core.Spreadsheet.Security;

// Token: 0x020004D5 RID: 1237
[CLSCompliant(false)]
internal class sprᡑ : IEnumerator
{
	// Token: 0x06004BF1 RID: 19441 RVA: 0x002E8558 File Offset: 0x002E7558
	private sprᡑ()
	{
		this.ᜅ = new List<int>(sprᡑ.ᜀ);
		this.ᜆ = new byte[4096];
		base..ctor();
	}

	// Token: 0x06004BF2 RID: 19442 RVA: 0x002E858C File Offset: 0x002E758C
	public sprᡑ(BinaryReader A_0, IDecryptor A_1, DataProvider A_2)
	{
		int num = 5;
		this.ᜅ = new List<int>(sprᡑ.ᜀ);
		this.ᜆ = new byte[4096];
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(RecordTableEnumerator.b("䤺堼帾╀♂㝄", num));
		}
		this.ᜁ = A_0;
		this.ᜂ = A_0.BaseStream.Position;
		this.ᜇ = A_2;
		this.ᜈ = A_1;
	}

	// Token: 0x06004BF3 RID: 19443 RVA: 0x002E8608 File Offset: 0x002E7608
	protected bool ᜄ()
	{
		int num = 3;
		if (this.ᜁ == null)
		{
			if (true)
			{
			}
		}
		else
		{
			try
			{
				int num2 = 0;
				bool flag;
				for (;;)
				{
					switch (num2)
					{
					case 1:
						goto IL_00D7;
					case 2:
						if (this.ᜆ() == null)
						{
							num2 = 3;
							continue;
						}
						flag = false;
						num2 = 1;
						continue;
					case 3:
						flag = true;
						num2 = 6;
						continue;
					case 4:
						flag = true;
						num2 = 5;
						continue;
					case 5:
						goto IL_00A8;
					case 6:
						goto IL_0080;
					}
					if (this.ᜁ.BaseStream.Position == this.ᜁ.BaseStream.Length)
					{
						num2 = 4;
					}
					else
					{
						num2 = 2;
					}
				}
				IL_0080:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A8:
					break;
				default:
					if (false)
					{
					}
					break;
				}
				IL_00D7:
				return flag;
			}
			catch (Exception)
			{
				return true;
			}
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("吸携䤼刾ㅀᅂ⁄♆ⵈ⹊㽌", num));
	}

	// Token: 0x06004BF4 RID: 19444 RVA: 0x002E8724 File Offset: 0x002E7724
	protected BiffRecordRaw ᜆ()
	{
		int num = 19;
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
			if (this.ᜁ == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("⑈ᑊ㥌≎⅐Œご㙖㵘㹚⽜", num));
			}
			break;
		}
		long position = this.ᜁ.BaseStream.Position;
		BiffRecordRaw biffRecordRaw = spr\u175E.ᜁ(this.ᜁ);
		this.ᜁ.BaseStream.Position = position;
		return biffRecordRaw;
	}

	// Token: 0x06004BF5 RID: 19445 RVA: 0x002E87B8 File Offset: 0x002E77B8
	public BiffRecordRaw ᜀ()
	{
		int num = 14;
		int num2 = 4;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				num2 = 1;
				continue;
			case 1:
				if (!this.ᜄ)
				{
					num2 = 5;
					continue;
				}
				goto IL_00CD;
			case 2:
				if (this.ᜃ != null)
				{
					num2 = 0;
					continue;
				}
				goto IL_00B9;
			case 3:
				goto IL_005D;
			case 5:
				goto IL_0077;
			}
			while (this.ᜁ == null)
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
					num2 = 3;
					goto IL_0013;
				}
			}
			num2 = 2;
		}
		IL_005D:
		throw new ArgumentNullException(RecordTableEnumerator.b("⥃᥅㱇❉㱋ᱍ㕏㍑こ㍕⩗", num));
		IL_0077:
		IL_00B9:
		throw new ArgumentException(RecordTableEnumerator.b("Ƀ⽅㩇㥉㡋湍㍏㍑㡓㩕硗\u0859㥛ⵝ՟ᙡ䑣\u0b65൧ṩѫŭᑯ剱ᕳᡵᱷ婹ࡻᙽ\ue57f\uec81ꒃ쮅\ue787ﲉ\ue98b삍\uf58f\uea91\ue093뢕뢗춙\uee9b\uf19d캟얡蒣쎥욧\udfa9솫쮭슯펱삳\ud9b5쪷骹햻킽\ua9bf뛁귃Ʂ\ua4c7ꏉ뛋꿍\ua4cf믑믓룕\uf6d7", num));
		IL_00CD:
		return this.ᜃ;
	}

	// Token: 0x06004BF6 RID: 19446 RVA: 0x002E8898 File Offset: 0x002E7898
	public long ᜂ()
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
		this.ᜂ = this.ᜁ.BaseStream.Position;
		this.ᜃ = null;
		this.ᜄ = false;
		return this.ᜂ;
	}

	// Token: 0x06004BF7 RID: 19447 RVA: 0x002E8900 File Offset: 0x002E7900
	public void ᜀ(TBIFFRecord A_0)
	{
		for (;;)
		{
			int num = 1;
			for (;;)
			{
				IL_0002:
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					this.ᜅ.Add((int)A_0);
					num = 2;
					continue;
				case 1:
					while (this.ᜅ.IndexOf((int)A_0) == -1)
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
							num = 0;
							goto IL_0002;
						}
					}
					return;
				case 2:
					return;
				}
				break;
			}
		}
	}

	// Token: 0x06004BF8 RID: 19448 RVA: 0x002E8988 File Offset: 0x002E7988
	void IEnumerator.ᜁ()
	{
		int num = 11;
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
			if (this.ᜁ == null)
			{
				throw new ArgumentNullException(RecordTableEnumerator.b("ⱀ᱂ㅄ⩆㥈᥊⡌⹎㕐㙒❔", num));
			}
			break;
		}
		this.ᜁ.BaseStream.Position = this.ᜂ;
		this.ᜄ = true;
	}

	// Token: 0x06004BF9 RID: 19449 RVA: 0x002E8A08 File Offset: 0x002E7A08
	object IEnumerator.ᜅ()
	{
		int num = 15;
		int num2 = 1;
		for (;;)
		{
			IL_0013:
			switch (num2)
			{
			case 0:
				goto IL_007F;
			case 2:
				if (!this.ᜄ)
				{
					num2 = 0;
					continue;
				}
				goto IL_00D0;
			case 3:
				if (this.ᜃ != null)
				{
					num2 = 4;
					continue;
				}
				goto IL_00BC;
			case 4:
				num2 = 2;
				continue;
			case 5:
				goto IL_0065;
			}
			while (this.ᜁ == null)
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
					num2 = 5;
					goto IL_0013;
				}
			}
			num2 = 3;
		}
		IL_0065:
		throw new ArgumentNullException(RecordTableEnumerator.b("⡄ᡆ㵈♊㵌ᵎ㑐㉒ㅔ㉖⭘", num));
		IL_007F:
		IL_00BC:
		throw new ArgumentException(RecordTableEnumerator.b("\u0344⹆㭈㡊㥌潎㉐㉒㥔㭖祘ग़㡜ⱞѠᝢ䕤੦౨Ὢլnᕰ卲ᑴ\u1976ᵸ孺ॼ\u177e\ue480\ued82ꖄ쪆\ue688ﶊ\ue88c솎\uf490\ueb92\ue194릖릘첚\uef9c\uf09e쾠쒢薤슦잨\udeaa사쪮쎰튲솴\ud8b6쮸鮺풼톾\ua8c0럂계ꛆꗈꋊ럌껎ꗐ뫒뫔맖\uf7d8", num));
		IL_00D0:
		return this.ᜃ;
	}

	// Token: 0x06004BFA RID: 19450 RVA: 0x002E8AEC File Offset: 0x002E7AEC
	bool IEnumerator.ᜃ()
	{
		int num = 5;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			byte[] array;
			for (;;)
			{
				int num4;
				switch (num2)
				{
				case 0:
				{
					int num3;
					if (this.ᜅ.IndexOf(num3) != -1)
					{
						num2 = 6;
						continue;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_006A;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						this.ᜁ.BaseStream.Position -= 4L;
						num2 = 9;
						continue;
					}
					break;
				}
				case 2:
				{
					int num3 = (int)this.ᜁ.ReadInt16();
					num4 = (int)this.ᜁ.ReadInt16();
					num2 = 0;
					continue;
				}
				case 3:
					goto IL_0065;
				case 4:
					if (this.ᜈ != null)
					{
						num2 = 5;
						continue;
					}
					goto IL_017B;
				case 5:
					goto IL_006A;
				case 6:
				{
					int num3;
					this.ᜃ = spr\u175E.ᜀ(num3);
					this.ᜃ.Length = num4;
					array = this.ᜁ.ReadBytes(num4);
					num2 = 4;
					continue;
				}
				case 7:
					if (!this.ᜄ())
					{
						num2 = 2;
						continue;
					}
					goto IL_01D7;
				case 8:
					goto IL_009B;
				case 9:
					goto IL_0165;
				}
				if (this.ᜁ == null)
				{
					num2 = 3;
					continue;
				}
				num2 = 7;
				continue;
				IL_006A:
				spr\u24E5 spr_u24E = new spr\u24E5(array);
				this.ᜈ.Decrypt(spr_u24E, 0, num4, this.ᜁ.BaseStream.Position - (long)num4);
				num2 = 8;
			}
			IL_0065:
			throw new ArgumentNullException(RecordTableEnumerator.b("嘺戼䬾ⱀ㍂ᝄ≆⡈⽊⡌㵎", num));
			IL_009B:
			goto IL_017B;
			IL_0165:
			goto IL_01D7;
			IL_017B:
			this.ᜃ.Data = array;
			this.ᜄ = true;
			return true;
			IL_01D7:
			this.ᜃ = null;
			this.ᜄ = false;
			return false;
		}
		}
	}

	// Token: 0x06004BFB RID: 19451 RVA: 0x002E8CE0 File Offset: 0x002E7CE0
	// Note: this type is marked as 'beforefieldinit'.
	static sprᡑ()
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
		sprᡑ.ᜀ = new int[] { 60 };
	}

	// Token: 0x0400228A RID: 8842
	private static readonly int[] ᜀ;

	// Token: 0x0400228B RID: 8843
	private BinaryReader ᜁ;

	// Token: 0x0400228C RID: 8844
	private long ᜂ;

	// Token: 0x0400228D RID: 8845
	private BiffRecordRaw ᜃ;

	// Token: 0x0400228E RID: 8846
	private bool ᜄ;

	// Token: 0x0400228F RID: 8847
	private List<int> ᜅ;

	// Token: 0x04002290 RID: 8848
	private byte[] ᜆ;

	// Token: 0x04002291 RID: 8849
	private DataProvider ᜇ;

	// Token: 0x04002292 RID: 8850
	private IDecryptor ᜈ;
}
