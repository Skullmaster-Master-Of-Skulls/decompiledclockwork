using System;
using System.IO;
using System.Text;

// Token: 0x020002CC RID: 716
internal class sprḃ
{
	// Token: 0x060026B2 RID: 9906 RVA: 0x00263258 File Offset: 0x00262258
	internal sprḃ(BinaryReader A_0)
	{
		this.ᜀ = A_0.ReadInt32();
		this.ᜁ = (int)A_0.ReadUInt16();
		if (this.ᜁ == 2)
		{
			this.ᜂ = sprḃ.ᜀ(A_0);
			this.ᜃ = sprḃ.ᜀ(A_0);
			A_0.ReadUInt16();
			this.ᜄ = (int)A_0.ReadUInt16();
			switch (this.ᜄ)
			{
			case 1:
				A_0.ReadUInt16();
				this.ᜅ = sprḃ.ᜀ(A_0);
				A_0.ReadUInt16();
				return;
			case 2:
				break;
			case 3:
				A_0.ReadInt32();
				this.ᜅ = sprḃ.ᜀ(A_0);
				this.ᜆ = A_0.ReadInt32();
				break;
			default:
				return;
			}
		}
	}

	// Token: 0x060026B3 RID: 9907 RVA: 0x00263318 File Offset: 0x00262318
	private static string ᜀ(BinaryReader A_0)
	{
		StringBuilder stringBuilder;
		for (;;)
		{
			stringBuilder = new StringBuilder();
			int num = 1;
			for (;;)
			{
				char c;
				switch (num)
				{
				case 0:
					if (c != '\0')
					{
						num = 2;
						continue;
					}
					goto IL_0084;
				case 1:
					if (true)
					{
					}
					goto IL_0068;
				case 2:
					for (;;)
					{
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
					if (false)
					{
					}
					stringBuilder.Append(c);
					num = 3;
					continue;
				case 3:
					goto IL_0068;
				}
				break;
				IL_0068:
				c = A_0.ReadChar();
				num = 0;
			}
		}
		IL_0084:
		return stringBuilder.ToString();
	}

	// Token: 0x04002281 RID: 8833
	internal int ᜀ;

	// Token: 0x04002282 RID: 8834
	internal int ᜁ;

	// Token: 0x04002283 RID: 8835
	internal string ᜂ;

	// Token: 0x04002284 RID: 8836
	internal string ᜃ;

	// Token: 0x04002285 RID: 8837
	internal int ᜄ;

	// Token: 0x04002286 RID: 8838
	internal string ᜅ;

	// Token: 0x04002287 RID: 8839
	internal int ᜆ;
}
