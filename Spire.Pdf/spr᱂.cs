using System;
using System.Globalization;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Base.Zip;

// Token: 0x020007A2 RID: 1954
internal class spr᱂ : Stream, IDisposable
{
	// Token: 0x06003B66 RID: 15206 RVA: 0x00303EC4 File Offset: 0x00302EC4
	public spr᱂(Stream A_0, CompressionMode A_1)
		: this(A_0, A_1, CompressionLevel.Default, false)
	{
	}

	// Token: 0x06003B67 RID: 15207 RVA: 0x00303EDC File Offset: 0x00302EDC
	public spr᱂(Stream A_0, CompressionMode A_1, CompressionLevel A_2)
		: this(A_0, A_1, A_2, false)
	{
	}

	// Token: 0x06003B68 RID: 15208 RVA: 0x00303EF4 File Offset: 0x00302EF4
	public spr᱂(Stream A_0, CompressionMode A_1, bool A_2)
		: this(A_0, A_1, CompressionLevel.Default, A_2)
	{
	}

	// Token: 0x06003B69 RID: 15209 RVA: 0x00303F0C File Offset: 0x00302F0C
	public spr᱂(Stream A_0, CompressionMode A_1, CompressionLevel A_2, bool A_3)
	{
		this.ᜆ = new spr\u2203(A_0, A_1, A_2, ZlibStreamFlavor.GZIP, A_3);
	}

	// Token: 0x06003B6A RID: 15210 RVA: 0x00303F40 File Offset: 0x00302F40
	public virtual FlushType ᜆ()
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
		return this.ᜆ.ᜂ;
	}

	// Token: 0x06003B6B RID: 15211 RVA: 0x00303F88 File Offset: 0x00302F88
	public virtual void ᜀ(FlushType A_0)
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
			if (this.ᜇ)
			{
				throw new ObjectDisposedException(PdfNamedAction.b("캈톊\ue48cﾎ슐\ue792\ue794\uf296\uf898\uf69a", num));
			}
			break;
		}
		this.ᜆ.ᜂ = A_0;
	}

	// Token: 0x06003B6C RID: 15212 RVA: 0x00303FF8 File Offset: 0x00302FF8
	public int ᜎ()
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
		return this.ᜆ.ᜈ;
	}

	// Token: 0x06003B6D RID: 15213 RVA: 0x00304040 File Offset: 0x00303040
	public void ᜀ(int A_0)
	{
		int num = 11;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 1:
				goto IL_00FE;
			case 2:
				if (true)
				{
				}
				if (this.ᜆ.ᜇ != null)
				{
					num2 = 1;
					continue;
				}
				num2 = 4;
				continue;
			case 3:
				goto IL_006A;
			case 4:
				if (A_0 < 128)
				{
					num2 = 5;
					continue;
				}
				goto IL_0100;
			case 5:
				goto IL_0087;
			}
			if (this.ᜇ)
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
					break;
				}
			}
			else
			{
				num2 = 2;
			}
		}
		IL_006A:
		throw new ObjectDisposedException(PdfNamedAction.b("캈톊\ue48cﾎ슐\ue792\ue794\uf296\uf898\uf69a", num));
		IL_0087:
		throw new spr\u2448(string.Format(PdfNamedAction.b("춈\ue48a\ue38cꢎ\ue590뎒\uf794\uf296릘\ue89a\uf49c\uf39e춠\udaa2认螦튨鮪킬辮펰쪲솴튶쪸蒺芼龾铀냂ꃄ\ue7c6\ua8c8\uebca꿌ꛎ뛐듒냔ꗖ律맚\ua8dc맞蟠蛢韤짦", num), A_0));
		IL_00FE:
		throw new spr\u2448(PdfNamedAction.b("\udd88\ue38a\ue88c꾎\ue690ﲒ\ue794ﲖ\uf098\uf59a煮뾞쎠횢쎤솦첨\ud9aa趬욮슰鎲풴\udbb6쮸\udeba\udcbc\udbbe룀\ue3c2뛄ꋆ뷈\ue5ca", num));
		IL_0100:
		this.ᜆ.ᜈ = A_0;
	}

	// Token: 0x06003B6E RID: 15214 RVA: 0x0030415C File Offset: 0x0030315C
	public virtual long ᜏ()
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
		return this.ᜆ.ᜀ.ᜃ;
	}

	// Token: 0x06003B6F RID: 15215 RVA: 0x003041A8 File Offset: 0x003031A8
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
		return this.ᜆ.ᜀ.ᜇ;
	}

	// Token: 0x06003B70 RID: 15216 RVA: 0x003041F4 File Offset: 0x003031F4
	public virtual bool ᜌ()
	{
		int num = 0;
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
			if (this.ᜇ)
			{
				throw new ObjectDisposedException(PdfNamedAction.b("㥽\uda7f\ueb81\uf483햅ﲇ\uf889\ue98b\uef8dﶏ", num));
			}
			break;
		}
		return this.ᜆ.ᜊ.CanRead;
	}

	// Token: 0x06003B71 RID: 15217 RVA: 0x00304268 File Offset: 0x00303268
	public virtual bool ᜁ()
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
		return false;
	}

	// Token: 0x06003B72 RID: 15218 RVA: 0x003042A4 File Offset: 0x003032A4
	public virtual bool ᜇ()
	{
		int num = 7;
		if (this.ᜇ)
		{
			if (true)
			{
			}
		}
		else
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
				return this.ᜆ.ᜊ.CanWrite;
			}
		}
		throw new ObjectDisposedException(PdfNamedAction.b("슄\udd86\ue088ﮊ\ude8cﮎ\ue390\uf692\uf494殺", num));
	}

	// Token: 0x06003B73 RID: 15219 RVA: 0x00304318 File Offset: 0x00303318
	public virtual long ᜊ()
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
		throw new NotImplementedException();
	}

	// Token: 0x06003B74 RID: 15220 RVA: 0x00304358 File Offset: 0x00303358
	public virtual long ᜈ()
	{
		int num = 0;
		for (;;)
		{
			switch (num)
			{
			case 0:
				goto IL_0008;
			case 1:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0008;
				default:
					goto IL_0055;
				}
				break;
			case 2:
				goto IL_003D;
			case 3:
				if (this.ᜆ.ᜁ == spr\u2203.StreamMode.Reader)
				{
					num = 1;
					continue;
				}
				goto IL_00BF;
			}
			IL_0028:
			if (this.ᜆ.ᜁ == spr\u2203.StreamMode.Writer)
			{
				num = 2;
				continue;
			}
			num = 3;
			continue;
			IL_0008:
			if (true)
			{
			}
			goto IL_0028;
		}
		IL_003D:
		return this.ᜆ.ᜀ.ᜇ + (long)this.ᜉ;
		IL_0055:
		if (false)
		{
		}
		return this.ᜆ.ᜀ.ᜃ + (long)this.ᜆ.ᜐ;
		IL_00BF:
		return 0L;
	}

	// Token: 0x06003B75 RID: 15221 RVA: 0x00304428 File Offset: 0x00303428
	public virtual void ᜀ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003B76 RID: 15222 RVA: 0x00304468 File Offset: 0x00303468
	public virtual void ᜂ()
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
		this.ᜀ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003B77 RID: 15223 RVA: 0x003044B0 File Offset: 0x003034B0
	protected virtual void ᜀ(bool A_0)
	{
		int num = 2;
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
					goto IL_00D7;
				case 1:
					num = 7;
					continue;
				case 3:
					num = 6;
					continue;
				case 4:
					return;
				case 5:
					this.ᜆ.Close();
					this.ᜄ = this.ᜆ.ᜎ();
					num = 0;
					continue;
				case 6:
					if (this.ᜆ != null)
					{
						num = 5;
						continue;
					}
					goto IL_00D7;
				case 7:
					if (A_0)
					{
						num = 3;
						continue;
					}
					goto IL_00D7;
				}
				goto IL_0056;
				IL_00D7:
				this.ᜇ = true;
				num = 4;
				continue;
				IL_0056:
				if (this.ᜇ)
				{
					return;
				}
				break;
			}
			if (true)
			{
			}
			num = 1;
		}
	}

	// Token: 0x06003B78 RID: 15224 RVA: 0x003045A8 File Offset: 0x003035A8
	public virtual void ᜋ()
	{
		int num = 14;
		if (!this.ᜇ)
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
				this.ᜆ.Flush();
				return;
			}
		}
		throw new ObjectDisposedException(PdfNamedAction.b("쮋풍憐\ue291잓\ue295\uea97ﾙﶛ\uf39d", num));
	}

	// Token: 0x06003B79 RID: 15225 RVA: 0x00304618 File Offset: 0x00303618
	public virtual int ᜀ(byte[] A_0, int A_1, int A_2)
	{
		int num = 4;
		int num2 = 0;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				if (true)
				{
				}
				break;
			case 1:
			{
				if (!this.ᜈ)
				{
					num2 = 2;
					continue;
				}
				int num3;
				return num3;
			}
			case 2:
				goto IL_00D0;
			case 3:
				goto IL_004F;
			case 4:
			{
				int num3;
				return num3;
			}
			}
			if (this.ᜇ)
			{
				num2 = 3;
				continue;
			}
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
			{
				if (false)
				{
				}
				int num3 = this.ᜆ.Read(A_0, A_1, A_2);
				num2 = 1;
				continue;
			}
			}
			IL_00D0:
			this.ᜈ = true;
			this.ᜂ(this.ᜆ.ᜍ);
			this.ᜁ(this.ᜆ.ᜎ);
			num2 = 4;
		}
		IL_004F:
		throw new ObjectDisposedException(PdfNamedAction.b("얁\ude83\uef85\uf887\ud989\uf88bﲍ\uf58f\uf391煉", num));
	}

	// Token: 0x06003B7A RID: 15226 RVA: 0x0030470C File Offset: 0x0030370C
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
		throw new NotImplementedException();
	}

	// Token: 0x06003B7B RID: 15227 RVA: 0x0030474C File Offset: 0x0030374C
	public virtual void ᜁ(long A_0)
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
		throw new NotImplementedException();
	}

	// Token: 0x06003B7C RID: 15228 RVA: 0x0030478C File Offset: 0x0030378C
	public virtual void ᜁ(byte[] A_0, int A_1, int A_2)
	{
		int num = 10;
		int num2 = 1;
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
				switch (num2)
				{
				case 0:
					if (this.ᜆ.ᜌ())
					{
						num2 = 6;
						continue;
					}
					goto IL_00B9;
				case 2:
					goto IL_006B;
				case 3:
					goto IL_0081;
				case 4:
					num2 = 0;
					continue;
				case 5:
					if (this.ᜆ.ᜁ == spr\u2203.StreamMode.Undefined)
					{
						num2 = 4;
						continue;
					}
					goto IL_00E5;
				case 6:
					this.ᜉ = this.ᜀ();
					num2 = 3;
					continue;
				}
				break;
			}
			if (this.ᜇ)
			{
				num2 = 2;
			}
			else
			{
				num2 = 5;
			}
		}
		IL_006B:
		throw new ObjectDisposedException(PdfNamedAction.b("쾇킉\ue58bﺍ쎏\ue691\ue693\uf395聯\uf799", num));
		IL_0081:
		goto IL_00E5;
		IL_00B9:
		throw new InvalidOperationException();
		IL_00E5:
		if (true)
		{
		}
		this.ᜆ.Write(A_0, A_1, A_2);
	}

	// Token: 0x06003B7D RID: 15229 RVA: 0x00304894 File Offset: 0x00303894
	public string ᜍ()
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
		return this.ᜃ;
	}

	// Token: 0x06003B7E RID: 15230 RVA: 0x003048D8 File Offset: 0x003038D8
	public void ᜁ(string A_0)
	{
		int num = 11;
		if (!this.ᜇ)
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
				this.ᜃ = A_0;
				return;
			}
		}
		throw new ObjectDisposedException(PdfNamedAction.b("캈톊\ue48cﾎ슐\ue792\ue794\uf296\uf898\uf69a", num));
	}

	// Token: 0x06003B7F RID: 15231 RVA: 0x00304944 File Offset: 0x00303944
	public string ᜄ()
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
		return this.ᜅ;
	}

	// Token: 0x06003B80 RID: 15232 RVA: 0x00304988 File Offset: 0x00303988
	public void ᜂ(string A_0)
	{
		int num = 4;
		for (;;)
		{
			IL_0009:
			int num2 = 1;
			for (;;)
			{
				if (true)
				{
				}
				switch (num2)
				{
				case 0:
					if (this.ᜅ.EndsWith(PdfNamedAction.b("\ude81", num)))
					{
						num2 = 2;
						continue;
					}
					num2 = 6;
					continue;
				case 2:
					goto IL_0167;
				case 3:
					goto IL_006B;
				case 4:
					return;
				case 5:
					goto IL_0136;
				case 6:
					if (this.ᜅ.IndexOf(PdfNamedAction.b("\ude81", num)) != -1)
					{
						num2 = 8;
						continue;
					}
					return;
				case 7:
					this.ᜅ = this.ᜅ.Replace(PdfNamedAction.b("궁", num), PdfNamedAction.b("\ude81", num));
					num2 = 5;
					continue;
				case 8:
					this.ᜅ = Path.GetFileName(this.ᜅ);
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0009;
					default:
						if (false)
						{
						}
						num2 = 4;
						continue;
					}
					break;
				case 9:
					if (this.ᜅ == null)
					{
						num2 = 10;
						continue;
					}
					num2 = 11;
					continue;
				case 10:
					return;
				case 11:
					if (this.ᜅ.IndexOf(PdfNamedAction.b("궁", num)) != -1)
					{
						num2 = 7;
						continue;
					}
					goto IL_0136;
				}
				if (this.ᜇ)
				{
					num2 = 3;
					continue;
				}
				this.ᜅ = A_0;
				num2 = 9;
				continue;
				IL_0136:
				num2 = 0;
			}
		}
		IL_006B:
		throw new ObjectDisposedException(PdfNamedAction.b("얁\ude83\uef85\uf887\ud989\uf88bﲍ\uf58f\uf391煉", num));
		IL_0167:
		throw new InvalidOperationException(PdfNamedAction.b("쮁\ue883\uea85\ued87\ued89\ued8b\ue28d낏\uf491ﶓ歹ﶗ\uf499ﶛ\uf39d얟", num));
	}

	// Token: 0x06003B81 RID: 15233 RVA: 0x00304B78 File Offset: 0x00303B78
	public int ᜅ()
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
		return this.ᜄ;
	}

	// Token: 0x06003B82 RID: 15234 RVA: 0x00304BBC File Offset: 0x00303BBC
	void IDisposable.ᜉ()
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
		this.ᜀ(true);
		GC.SuppressFinalize(this);
	}

	// Token: 0x06003B83 RID: 15235 RVA: 0x00304C04 File Offset: 0x00303C04
	private int ᜀ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_011D:
			num = 1;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 8;
				break;
			}
			break;
		}
		int num3;
		byte[] array4;
		int num6;
		byte[] array5;
		for (;;)
		{
			byte[] array;
			int num2;
			byte b;
			byte[] array2;
			byte[] array3;
			int num4;
			int num5;
			switch (num)
			{
			case 0:
				if (this.ᜂ == DateTime.MinValue)
				{
					num = 17;
					continue;
				}
				goto IL_0266;
			case 1:
				goto IL_035D;
			case 2:
				num2 = array.Length + 1;
				goto IL_018C;
			case 3:
				num = 10;
				continue;
			case 4:
				b ^= 16;
				num = 20;
				continue;
			case 5:
				goto IL_01DC;
			case 6:
				num = 2;
				continue;
			case 7:
				goto IL_0266;
			case 9:
				array2 = null;
				goto IL_039E;
			case 10:
				array2 = spr᱂.ᜁ.GetBytes(this.ᜄ());
				goto IL_039E;
			case 11:
				num = 27;
				continue;
			case 12:
				if (num3 != 0)
				{
					num = 24;
					continue;
				}
				goto IL_035D;
			case 13:
				array3 = null;
				goto IL_0215;
			case 14:
				if (num4 != 0)
				{
					num = 25;
					continue;
				}
				goto IL_040D;
			case 15:
				if (this.ᜄ() != null)
				{
					num = 11;
					continue;
				}
				num = 16;
				continue;
			case 16:
				num5 = 0;
				goto IL_02FA;
			case 17:
				this.ᜂ = DateTime.Now;
				num = 7;
				continue;
			case 18:
				if (this.ᜍ() != null)
				{
					num = 4;
					continue;
				}
				goto IL_00D7;
			case 19:
				goto IL_03CF;
			case 20:
				goto IL_00D7;
			case 21:
				b ^= 8;
				num = 19;
				continue;
			case 22:
				array3 = spr᱂.ᜁ.GetBytes(this.ᜍ());
				goto IL_0215;
			case 23:
				num2 = 0;
				goto IL_018C;
			case 24:
				goto IL_02DC;
			case 25:
				Array.Copy(array, 0, array4, num6, num4 - 1);
				num6 += num4 - 1;
				array4[num6++] = 0;
				num = 5;
				continue;
			case 26:
				if (this.ᜄ() != null)
				{
					num = 21;
					continue;
				}
				goto IL_03CF;
			case 27:
				num5 = array5.Length + 1;
				goto IL_02FA;
			case 28:
				if (this.ᜄ() != null)
				{
					num = 3;
					continue;
				}
				num = 9;
				continue;
			case 29:
				num = 22;
				continue;
			case 30:
				if (this.ᜍ() != null)
				{
					num = 6;
					continue;
				}
				num = 23;
				continue;
			}
			if (this.ᜍ() != null)
			{
				num = 29;
				continue;
			}
			num = 13;
			continue;
			IL_00D7:
			num = 26;
			continue;
			IL_018C:
			num4 = num2;
			num = 15;
			continue;
			IL_0215:
			array = array3;
			num = 28;
			continue;
			IL_0266:
			int num7 = (int)(this.ᜂ - spr᱂.ᜀ).TotalSeconds;
			Array.Copy(BitConverter.GetBytes(num7), 0, array4, num6, 4);
			num6 += 4;
			array4[num6++] = 0;
			array4[num6++] = byte.MaxValue;
			num = 12;
			continue;
			IL_02FA:
			num3 = num5;
			int num8 = 10 + num4 + num3;
			array4 = new byte[num8];
			num6 = 0;
			array4[num6++] = 31;
			array4[num6++] = 139;
			array4[num6++] = 8;
			b = 0;
			num = 18;
			continue;
			IL_035D:
			num = 14;
			continue;
			IL_039E:
			array5 = array2;
			if (true)
			{
			}
			num = 30;
			continue;
			IL_03CF:
			array4[num6++] = b;
			num = 0;
		}
		IL_01DC:
		goto IL_040D;
		IL_02DC:
		Array.Copy(array5, 0, array4, num6, num3 - 1);
		num6 += num3 - 1;
		array4[num6++] = 0;
		goto IL_011D;
		IL_040D:
		this.ᜆ.ᜊ.Write(array4, 0, array4.Length);
		return array4.Length;
	}

	// Token: 0x06003B84 RID: 15236 RVA: 0x0030503C File Offset: 0x0030403C
	public static byte[] ᜀ(string A_0)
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
		return spr\u2203.ᜀ(A_0, typeof(spr᱂));
	}

	// Token: 0x06003B85 RID: 15237 RVA: 0x00305088 File Offset: 0x00304088
	public static byte[] ᜂ(byte[] A_0)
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
		return spr\u2203.ᜁ(A_0, typeof(spr᱂));
	}

	// Token: 0x06003B86 RID: 15238 RVA: 0x003050D4 File Offset: 0x003040D4
	public static string ᜁ(byte[] A_0)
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
		return spr\u2203.ᜂ(A_0, typeof(spr᱂));
	}

	// Token: 0x06003B87 RID: 15239 RVA: 0x00305120 File Offset: 0x00304120
	public static byte[] ᜀ(byte[] A_0)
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
		return spr\u2203.ᜀ(A_0, typeof(spr᱂));
	}

	// Token: 0x06003B88 RID: 15240 RVA: 0x0030516C File Offset: 0x0030416C
	// Note: this type is marked as 'beforefieldinit'.
	static spr᱂()
	{
		int num = 13;
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		spr᱂.ᜀ = new DateTime(1970, 1, 1, 0, 0, 0, CultureInfo.InvariantCulture.Calendar);
		spr᱂.ᜁ = Encoding.GetEncoding(PdfNamedAction.b("\ue28aﺌ\ue08e벐ꮒ궔ꊖꂘ뚚겜", num));
	}

	// Token: 0x04002B56 RID: 11094
	internal static DateTime ᜀ;

	// Token: 0x04002B57 RID: 11095
	internal static Encoding ᜁ;

	// Token: 0x04002B58 RID: 11096
	public DateTime ᜂ = DateTime.MinValue;

	// Token: 0x04002B59 RID: 11097
	private string ᜃ;

	// Token: 0x04002B5A RID: 11098
	private int ᜄ;

	// Token: 0x04002B5B RID: 11099
	private string ᜅ;

	// Token: 0x04002B5C RID: 11100
	internal spr\u2203 ᜆ;

	// Token: 0x04002B5D RID: 11101
	private bool ᜇ;

	// Token: 0x04002B5E RID: 11102
	private bool ᜈ;

	// Token: 0x04002B5F RID: 11103
	private int ᜉ;
}
