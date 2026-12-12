using System;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.Exceptions;

// Token: 0x0200090E RID: 2318
internal class spr\u239C : TextReader
{
	// Token: 0x06004796 RID: 18326 RVA: 0x0038F410 File Offset: 0x0038E410
	public long ᜆ()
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
		return this.ᜀ.Position;
	}

	// Token: 0x06004797 RID: 18327 RVA: 0x0038F458 File Offset: 0x0038E458
	public void ᜀ(long A_0)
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
		this.ᜀ.Position = A_0;
	}

	// Token: 0x06004798 RID: 18328 RVA: 0x0038F4A0 File Offset: 0x0038E4A0
	public Stream ᜊ()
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
		return this.ᜀ;
	}

	// Token: 0x06004799 RID: 18329 RVA: 0x0038F4E4 File Offset: 0x0038E4E4
	public spr\u239C(Stream A_0)
	{
		int num = 2;
		this.ᜁ = PdfNamedAction.b("\ua87fꮁ뢃뢅펇힉\uf78b\uf38d뾏랑", num);
		base..ctor();
		if (A_0 == null)
		{
			throw new ArgumentNullException(PdfNamedAction.b("\uf37f\uf681\uf683\ue385\ue987\ue789", num));
		}
		this.ᜀ = A_0;
	}

	// Token: 0x0600479A RID: 18330 RVA: 0x0038F534 File Offset: 0x0038E534
	protected virtual void ᜀ(bool A_0)
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0042:
			if (this.ᜀ == null)
			{
				goto IL_0078;
			}
			num = 0;
			break;
		default:
			if (false)
			{
			}
			num = 2;
			break;
		}
		for (;;)
		{
			switch (num)
			{
			case 0:
				this.ᜀ.Dispose();
				this.ᜀ = null;
				if (true)
				{
				}
				num = 1;
				continue;
			case 1:
				goto IL_0076;
			}
			break;
		}
		goto IL_0042;
		IL_0076:
		IL_0078:
		base.Dispose(A_0);
	}

	// Token: 0x0600479B RID: 18331 RVA: 0x0038F5C0 File Offset: 0x0038E5C0
	public virtual void ᜁ()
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
		this.Dispose(true);
	}

	// Token: 0x0600479C RID: 18332 RVA: 0x0038F604 File Offset: 0x0038E604
	public virtual string ᜇ()
	{
		string text;
		for (;;)
		{
			IL_0034:
			text = string.Empty;
			int num = this.ᜀ.ReadByte();
			int num2;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_006A:
				goto IL_0111;
			default:
				if (false)
				{
				}
				num2 = 1;
				break;
			}
			for (;;)
			{
				IL_0002:
				switch (num2)
				{
				case 0:
					goto IL_00EE;
				case 1:
					goto IL_006A;
				case 2:
					return text;
				case 3:
					if (this.ᜀ((char)num))
					{
						num2 = 6;
						continue;
					}
					text = text.Insert(text.Length, ((char)num).ToString());
					num = this.ᜀ.ReadByte();
					num2 = 0;
					continue;
				case 4:
					num2 = 7;
					continue;
				case 5:
					if (num != -1)
					{
						num2 = 10;
						continue;
					}
					goto IL_0130;
				case 6:
					goto IL_0130;
				case 7:
					if (true)
					{
					}
					if (this.ᜀ.ReadByte() != 10)
					{
						num2 = 8;
						continue;
					}
					return text;
				case 8:
					this.ᜀ.Position -= 1L;
					num2 = 2;
					continue;
				case 9:
					if (num == 13)
					{
						num2 = 4;
						continue;
					}
					return text;
				case 10:
					num2 = 3;
					continue;
				}
				goto IL_0034;
				IL_0130:
				num2 = 9;
			}
			IL_00EE:
			IL_0111:
			num2 = 5;
			goto IL_0002;
		}
		return text;
	}

	// Token: 0x0600479D RID: 18333 RVA: 0x0038F76C File Offset: 0x0038E76C
	public virtual int ᜃ()
	{
		int num2;
		for (;;)
		{
			IL_0000:
			int num = 0;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					}
					if (false)
					{
					}
					break;
				case 1:
					return num2;
				case 2:
					this.ᜀ(out num2);
					num = 3;
					continue;
				case 3:
					return num2;
				}
				if (this.ᜃ)
				{
					num = 2;
				}
				else
				{
					num2 = this.ᜀ.ReadByte();
					num = 1;
				}
			}
		}
		return num2;
	}

	// Token: 0x0600479E RID: 18334 RVA: 0x0038F804 File Offset: 0x0038E804
	public virtual int ᜉ()
	{
		int num = 5;
		int num2;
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
				switch (num)
				{
				case 0:
					this.ᜀ(out num2);
					num = 4;
					continue;
				case 1:
					goto IL_0064;
				case 2:
					this.ᜃ = true;
					num = 6;
					continue;
				case 3:
					if (this.ᜂ != -1)
					{
						num = 2;
						continue;
					}
					return num2;
				case 4:
					goto IL_00BB;
				case 6:
					return num2;
				}
				if (this.ᜃ)
				{
					num = 0;
					continue;
				}
				if (true)
				{
				}
				this.ᜂ = this.Read();
				num2 = this.ᜂ;
				num = 1;
				continue;
			}
			IL_0064:
			num = 3;
			continue;
			IL_00BB:
			goto IL_0064;
		}
		return num2;
	}

	// Token: 0x0600479F RID: 18335 RVA: 0x0038F8E4 File Offset: 0x0038E8E4
	public virtual int ᜀ(char[] A_0, int A_1, int A_2)
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 13;
			int num3;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					num3 += A_2;
					num2 = 2;
					continue;
				case 1:
					goto IL_00D9;
				case 2:
					goto IL_0150;
				case 3:
					num2 = 8;
					continue;
				case 4:
					if (A_2 > 0)
					{
						num2 = 10;
						continue;
					}
					goto IL_01C4;
				case 5:
					if (this.ᜃ)
					{
						num2 = 3;
						continue;
					}
					goto IL_008C;
				case 6:
					A_0[num3] = (char)this.ᜂ;
					this.ᜃ = false;
					A_2--;
					num3++;
					num2 = 11;
					continue;
				case 7:
				{
					int num4;
					if (num4 >= A_2)
					{
						num2 = 0;
						continue;
					}
					byte[] array;
					char c = (char)array[num4];
					A_0[num3 + num4] = c;
					num4++;
					num2 = 1;
					continue;
				}
				case 8:
					if (A_2 > 0)
					{
						num2 = 6;
						continue;
					}
					goto IL_008C;
				case 9:
					goto IL_00D9;
				case 10:
				{
					byte[] array = new byte[A_2];
					A_2 = this.ᜀ.Read(array, 0, A_2);
					int num4 = 0;
					num2 = 9;
					continue;
				}
				case 11:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0065;
					default:
						if (false)
						{
						}
						goto IL_008C;
					}
					break;
				case 12:
					goto IL_006E;
				}
				goto IL_0061;
				IL_0065:
				num2 = 12;
				continue;
				IL_0061:
				if (A_2 < 0)
				{
					goto IL_0065;
				}
				num3 = A_1;
				num2 = 5;
				continue;
				IL_008C:
				if (true)
				{
				}
				num2 = 4;
				continue;
				IL_00D9:
				num2 = 7;
			}
			IL_006E:
			throw new ArgumentException(PdfNamedAction.b("햀\ueb82\ue084Ꞇﾈ\uea8a\ue18c搜\uf490뎒\uf694\uf696\uf798뮚\uf39c\uf09e햠莢잤슦覨잪좬\udcae슰鎲솴\udfb6\udcb8햺鶼얾꓀뇂\uaac4", num), PdfNamedAction.b("\ue280\uec82\uf084\ue986ﶈ", num));
			IL_0150:
			IL_01C4:
			return num3 - A_1;
		}
		}
	}

	// Token: 0x060047A0 RID: 18336 RVA: 0x0038FAB8 File Offset: 0x0038EAB8
	public virtual int ᜁ(char[] A_0, int A_1, int A_2)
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
		return this.Read(A_0, A_1, A_2);
	}

	// Token: 0x060047A1 RID: 18337 RVA: 0x0038FAFC File Offset: 0x0038EAFC
	public virtual string ᜈ()
	{
		string text;
		for (;;)
		{
			IL_0000:
			for (;;)
			{
				IL_0046:
				text = string.Empty;
				int num = this.Read();
				int num2 = 0;
				for (;;)
				{
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0000;
					default:
						if (false)
						{
						}
						switch (num2)
						{
						case 0:
							goto IL_005D;
						case 1:
							if (num == -1)
							{
								num2 = 3;
								continue;
							}
							text = text.Insert(text.Length, ((char)num).ToString());
							num = this.ᜀ.ReadByte();
							num2 = 2;
							continue;
						case 2:
							goto IL_005D;
						case 3:
							return text;
						}
						goto IL_0046;
						IL_005D:
						num2 = 1;
						break;
					}
				}
			}
		}
		return text;
	}

	// Token: 0x060047A2 RID: 18338 RVA: 0x0038FBB0 File Offset: 0x0038EBB0
	internal string ᜀ()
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
		StreamReader streamReader = new StreamReader(this.ᜀ);
		return streamReader.ReadToEnd();
	}

	// Token: 0x060047A3 RID: 18339 RVA: 0x0038FC00 File Offset: 0x0038EC00
	public bool ᜀ(char A_0)
	{
		if (A_0 != '\n')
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
				if (false)
				{
				}
				return A_0 == '\r';
			}
		}
		return true;
	}

	// Token: 0x060047A4 RID: 18340 RVA: 0x0038FC4C File Offset: 0x0038EC4C
	public bool ᜂ(char A_0)
	{
		if (!char.IsWhiteSpace(A_0))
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
				if (false)
				{
				}
				return this.ᜁ(A_0);
			}
		}
		return true;
	}

	// Token: 0x060047A5 RID: 18341 RVA: 0x0038FC9C File Offset: 0x0038EC9C
	public bool ᜁ(char A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				string text = this.ᜁ;
				int num = 0;
				int num2 = 1;
				for (;;)
				{
					switch (num2)
					{
					case 0:
						goto IL_0051;
					case 1:
						goto IL_0051;
					case 2:
					{
						if (num >= text.Length)
						{
							num2 = 4;
							continue;
						}
						char c = text[num];
						num2 = 5;
						continue;
					}
					case 3:
					{
						bool flag = true;
						num2 = 6;
						continue;
					}
					case 4:
						return false;
					case 5:
					{
						char c;
						if (c != A_0)
						{
							num++;
							if (true)
							{
							}
							num2 = 0;
							continue;
						}
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
						{
							bool flag;
							return flag;
						}
						default:
							if (false)
							{
							}
							num2 = 3;
							continue;
						}
						break;
					}
					case 6:
					{
						bool flag;
						return flag;
					}
					}
					break;
					IL_0051:
					num2 = 2;
				}
			}
			return false;
		}
	}

	// Token: 0x060047A6 RID: 18342 RVA: 0x0038FD84 File Offset: 0x0038ED84
	public long ᜀ(string A_0)
	{
		int num = 18;
		long num2;
		for (;;)
		{
			num2 = this.ᜆ();
			this.ᜄ();
			string text = this.ᜀ(A_0.Length);
			num2 = this.ᜆ() - (long)A_0.Length;
			int num3 = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num3)
				{
				case 0:
					if (num2 < 0L)
					{
						num3 = 5;
						continue;
					}
					this.ᜀ(this.ᜆ() - 1L);
					text = this.ᜀ(A_0.Length);
					num2 = this.ᜆ() - (long)A_0.Length;
					num3 = 1;
					continue;
				case 1:
					goto IL_00E1;
				case 2:
					goto IL_00E1;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						if (text.CompareTo(A_0) == 0)
						{
							num3 = 4;
							continue;
						}
						num3 = 0;
						continue;
					}
					break;
				case 4:
					goto IL_0126;
				case 5:
					goto IL_00DF;
				}
				break;
				IL_00E1:
				num3 = 3;
			}
		}
		IL_00DF:
		throw new PdfDocumentException(PdfNamedAction.b("\ud98fﲑ\ue293\uf795\uf497\uf399\uf89b놝\uf59f첡쾣좥잧\udda9슫膭\ue5af\udcb1잳쎵좷쪹펻첽뒿ꟁꃃ\ue6c5껇ꗉ뻋ꏍ뇏ꛑ\uded3菕뛗믙뻛닝藟싡郣觥죧賩藫胭铯틱胳駵鏷鿹鋻\udefd⟿", num) + A_0 + PdfNamedAction.b("랏", num));
		IL_0126:
		this.ᜀ(num2);
		return num2;
	}

	// Token: 0x060047A7 RID: 18343 RVA: 0x0038FEC4 File Offset: 0x0038EEC4
	public long ᜁ(string A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			long num3;
			for (;;)
			{
				Encoding utf = Encoding.UTF8;
				byte[] array = new byte[A_0.Length];
				int num2 = 0;
				for (;;)
				{
					int num4;
					switch (num2)
					{
					case 0:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							return num3;
						default:
							if (false)
							{
							}
							goto IL_012F;
						}
						break;
					case 1:
						return num3;
					case 2:
						if (num4 == -1)
						{
							num2 = 8;
							continue;
						}
						goto IL_012F;
					case 3:
						if (A_0.CompareTo(utf.GetString(array, 0, array.Length)) == 0)
						{
							num2 = 1;
							continue;
						}
						this.ᜀ(this.ᜆ() + 1L);
						num2 = 4;
						continue;
					case 4:
						goto IL_012F;
					case 5:
						if ((char)array[0] == A_0[0])
						{
							if (true)
							{
							}
							num2 = 9;
							continue;
						}
						num2 = 2;
						continue;
					case 6:
						goto IL_0109;
					case 7:
					{
						int num5;
						if (num5 < A_0.Length - 1)
						{
							num2 = 6;
							continue;
						}
						num2 = 3;
						continue;
					}
					case 8:
						goto IL_012D;
					case 9:
					{
						num3 = this.ᜆ() - 1L;
						int num5 = this.ᜀ.Read(array, 1, A_0.Length - 1);
						this.ᜀ(num3);
						num2 = 7;
						continue;
					}
					}
					break;
					IL_012F:
					num3 = this.ᜆ();
					num4 = this.Read();
					array[0] = (byte)num4;
					num2 = 5;
				}
			}
			return num3;
			IL_0109:
			throw new PdfDocumentException(PdfNamedAction.b("춃\ue885ﺇ\ueb89\ue08b\ue78d\uf48f붑솓\uf895\uf397\uf499\uf39b\ue99d캟趡\uf1a3좥\udba7\udfa9\udcab\udead\udfaf삱삳펵\udcb7骹\udabb톽늿꿁ꗃ닅", num));
			IL_012D:
			throw new PdfDocumentException(PdfNamedAction.b("춃\ue885ﺇ\ueb89\ue08b\ue78d\uf48f붑솓\uf895\uf397\uf499\uf39b\ue99d캟趡\uf1a3좥\udba7\udfa9\udcab\udead\udfaf삱삳펵\udcb7骹\udabb톽늿꿁ꗃ닅", num));
		}
		}
	}

	// Token: 0x060047A8 RID: 18344 RVA: 0x0039008C File Offset: 0x0038F08C
	public string ᜀ(int A_0)
	{
		int num = 19;
		Encoding utf;
		byte[] array;
		for (;;)
		{
			utf = Encoding.UTF8;
			array = new byte[A_0];
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					goto IL_00C4;
				case 1:
					goto IL_006C;
				case 2:
					if (this.ᜆ() >= (long)A_0)
					{
						this.ᜀ(this.ᜆ() - (long)A_0);
						int num3 = this.ᜀ.Read(array, 0, A_0);
						num2 = 3;
						continue;
					}
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						continue;
					default:
						if (false)
						{
						}
						num2 = 1;
						continue;
					}
					break;
				case 3:
				{
					int num3;
					if (num3 < A_0)
					{
						num2 = 0;
						continue;
					}
					goto IL_00DA;
				}
				}
				break;
			}
		}
		IL_006C:
		throw new PdfDocumentException(PdfNamedAction.b("\ud890ﶒ\ue394\uf696\uf598\uf29a列낞\uf4a0춢캤즦욨\udcaa쎬肮\ue4b0\uddb2운슶즸쮺튼춾뗀ꛂꇄ\ue7c6꿈\ua4ca뿌ꋎ냐\ua7d2", num));
		IL_00C4:
		throw new PdfDocumentException(PdfNamedAction.b("쎐\uf692\uf494\uf396릘ﶚﲜ\uf69e춠횢\ud7a4슦螨", num));
		IL_00DA:
		return utf.GetString(array, 0, array.Length);
	}

	// Token: 0x060047A9 RID: 18345 RVA: 0x00390180 File Offset: 0x0038F180
	public void ᜄ()
	{
		int num = 1;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_008B;
			case 2:
				goto IL_008B;
			case 3:
				goto IL_0043;
			case 4:
				goto IL_00D2;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					if (!char.IsWhiteSpace((char)this.Read()))
					{
						num2 = 4;
						continue;
					}
					this.ᜀ(this.ᜆ() - 2L);
					num2 = 2;
					continue;
				}
				break;
			}
			IL_0031:
			if (this.ᜆ() == 0L)
			{
				num2 = 3;
				continue;
			}
			this.ᜀ(this.ᜆ() - 1L);
			num2 = 1;
			continue;
			goto IL_0031;
			IL_008B:
			num2 = 5;
		}
		IL_0043:
		throw new PdfDocumentException(PdfNamedAction.b("㙾\uef80\uf582\ue484\ueb86\ue088\uef8aꊌ\uda8eﾐ\uf892ﮔ\uf896\uee98\uf59a늜쪞쾠킢키\ud7a6\ud9a8쒪\udfac\udbae풰ힲ閴톶횸즺킼\udebe뗀", num));
		IL_00D2:
		if (true)
		{
		}
	}

	// Token: 0x060047AA RID: 18346 RVA: 0x0039026C File Offset: 0x0038F26C
	public void ᜅ()
	{
		int num = 4;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					break;
				default:
					if (false)
					{
					}
					num = 1;
					continue;
				}
				break;
			case 1:
				if (num2 == -1)
				{
					num = 5;
					continue;
				}
				goto IL_00BE;
			case 2:
				return;
			case 3:
				if (!char.IsWhiteSpace((char)num2))
				{
					num = 0;
					continue;
				}
				goto IL_0063;
			case 5:
				goto IL_0061;
			}
			IL_0028:
			if (true)
			{
			}
			if (this.ᜆ() == this.ᜀ.Length)
			{
				num = 2;
				continue;
			}
			goto IL_0063;
			goto IL_0028;
			IL_0063:
			num2 = this.Read();
			num = 3;
		}
		return;
		IL_0061:
		this.ᜀ(this.ᜀ.Length);
		return;
		IL_00BE:
		this.ᜀ(this.ᜆ() - 1L);
	}

	// Token: 0x060047AB RID: 18347 RVA: 0x00390348 File Offset: 0x0038F348
	public string ᜂ()
	{
		string empty;
		int num2;
		for (;;)
		{
			IL_0024:
			int num;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				IL_00C2:
				num = 3;
				break;
			default:
				if (false)
				{
				}
				empty = string.Empty;
				this.ᜅ();
				num2 = this.Peek();
				num = 4;
				break;
			}
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (num2 != -1)
					{
						num = 5;
						continue;
					}
					return empty;
				case 1:
					return empty;
				case 2:
					goto IL_0079;
				case 3:
					if (this.ᜂ((char)num2))
					{
						num = 1;
						continue;
					}
					if (true)
					{
					}
					num2 = this.ᜀ(ref empty);
					num2 = this.Peek();
					num = 2;
					continue;
				case 4:
					if (this.ᜁ((char)num2))
					{
						num = 6;
						continue;
					}
					goto IL_0079;
				case 5:
					goto IL_0090;
				case 6:
					goto IL_0077;
				}
				goto IL_0024;
				IL_0079:
				num = 0;
			}
			IL_0090:
			goto IL_00C2;
		}
		IL_0077:
		num2 = this.ᜀ(ref empty);
		return empty;
	}

	// Token: 0x060047AC RID: 18348 RVA: 0x0039043C File Offset: 0x0038F43C
	public long ᜀ(long A_0, SeekOrigin A_1)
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
		return this.ᜀ.Seek(A_0, A_1);
	}

	// Token: 0x060047AD RID: 18349 RVA: 0x00390484 File Offset: 0x0038F484
	private int ᜀ(ref string A_0)
	{
		int num;
		int num2;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0051:
			if (num == -1)
			{
				return num;
			}
			num2 = 0;
			break;
		default:
			if (true)
			{
			}
			if (false)
			{
			}
			goto IL_0042;
		}
		for (;;)
		{
			IL_0026:
			switch (num2)
			{
			case 0:
				A_0 = A_0.Insert(A_0.Length, ((char)num).ToString());
				num2 = 2;
				continue;
			case 1:
				goto IL_0051;
			case 2:
				goto IL_0081;
			}
			goto IL_0042;
		}
		IL_0081:
		return num;
		IL_0042:
		num = this.Read();
		num2 = 1;
		goto IL_0026;
	}

	// Token: 0x060047AE RID: 18350 RVA: 0x00390518 File Offset: 0x0038F518
	private bool ᜀ(out int A_0)
	{
		bool flag;
		for (;;)
		{
			flag = this.ᜃ;
			int num = 2;
			for (;;)
			{
				switch (num)
				{
				case 0:
					return flag;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return flag;
					default:
						if (false)
						{
						}
						if (true)
						{
						}
						this.ᜃ = false;
						A_0 = this.ᜂ;
						num = 0;
						continue;
					}
					break;
				case 2:
					if (this.ᜃ)
					{
						num = 1;
						continue;
					}
					A_0 = 0;
					num = 3;
					continue;
				case 3:
					return flag;
				}
				break;
			}
		}
		return flag;
	}

	// Token: 0x04003316 RID: 13078
	private Stream ᜀ;

	// Token: 0x04003317 RID: 13079
	private string ᜁ;

	// Token: 0x04003318 RID: 13080
	private int ᜂ;

	// Token: 0x04003319 RID: 13081
	private bool ᜃ;
}
