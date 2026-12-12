using System;
using System.Collections;
using System.Text;
using Spire.Pdf.Actions;

// Token: 0x020007DA RID: 2010
internal class spr\u246F : spr\u192B
{
	// Token: 0x06003DDB RID: 15835 RVA: 0x00325020 File Offset: 0x00324020
	public spr\u246F(spr\u1DAA A_0, spr\u192B A_1)
	{
		int num = 9;
		this.ᜅ = new byte[2];
		base..ctor(A_0, A_1);
		this.ᜂ = new byte[][]
		{
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue486ﲈ力ﾌ\uea8eﾐ\ue792\uf394ﺖ\uf598ﺚ붜爵쒠\udba2삤쒦ꎨ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue486ﲈ力ﾌ\uea8eﾐ\ue792\uf394ﺖ\uf598ﺚ붜爵쒠\udba2삤쒦꒨ꆪ", num)),
			Encoding.ASCII.GetBytes(PdfNamedAction.b("\ue486ﲈ力ﾌ\uea8eﾐ\ue792\uf394ﺖ\uf598ﺚ붜爵쒠\udba2삤쒦꒨", num))
		};
		this.ᜁ = new byte[][] { Encoding.ASCII.GetBytes(PdfNamedAction.b("랆릈뮊붌뾎ꆐꎒꖔꞖꦘꮚ궜꾞醠鎢閤鞦馨鮪", num)) };
		this.ᜄ = new ArrayList(6);
	}

	// Token: 0x06003DDC RID: 15836 RVA: 0x003250E0 File Offset: 0x003240E0
	public byte[] ᜀ()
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

	// Token: 0x06003DDD RID: 15837 RVA: 0x00325124 File Offset: 0x00324124
	public override void ᜁ()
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
		this.ᜀ = new spr\u1CFB(spr\u1CFB.Mode.Eexec);
		this.ᜃ = 0;
		this.ᜁ = null;
		base.ᜁ();
	}

	// Token: 0x06003DDE RID: 15838 RVA: 0x00325180 File Offset: 0x00324180
	protected override void ᜂ()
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
		this.ᜂ = new byte[this.ᜁ.ᜁ()];
		Array.Copy(this.ᜁ.ᜀ(), 0, this.ᜂ, 0, this.ᜁ.ᜁ());
		this.ᜁ = null;
		base.ᜂ();
	}

	// Token: 0x06003DDF RID: 15839 RVA: 0x00325204 File Offset: 0x00324204
	protected override void ᜀ(int A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				bool flag = false;
				byte b = this.ᜄ[A_0];
				int num = 0;
				for (;;)
				{
					switch (num)
					{
					case 0:
						if (this.ᜁ == null)
						{
							num = 18;
							continue;
						}
						goto IL_014B;
					case 1:
						num = 6;
						continue;
					case 2:
						if (flag)
						{
							num = 27;
							continue;
						}
						goto IL_04E3;
					case 3:
						num = 5;
						continue;
					case 4:
						if (this.ᜄ[A_0] != 2)
						{
							num = 1;
							continue;
						}
						goto IL_00D9;
					case 5:
						if (this.ᜄ[A_0] == 128)
						{
							num = 25;
							continue;
						}
						goto IL_01AE;
					case 6:
						goto IL_0469;
					case 7:
						goto IL_0278;
					case 8:
						goto IL_02B5;
					case 9:
						if (this.ᜄ.Count == 6)
						{
							num = 32;
							continue;
						}
						goto IL_0278;
					case 10:
						goto IL_0278;
					case 11:
						if (this.ᜆ >= 2)
						{
							num = 24;
							continue;
						}
						goto IL_0278;
					case 12:
						this.ᜃ--;
						num = 8;
						continue;
					case 13:
						this.ᜁ = new spr\u2178(this.ᜄ.Length - A_0 / 2);
						num = 16;
						continue;
					case 14:
						if (base.ᜆ().ᜁ())
						{
							num = 31;
							continue;
						}
						num = 30;
						continue;
					case 15:
					{
						byte b2;
						if (this.ᜀ(this.ᜄ[A_0], out b2))
						{
							num = 17;
							continue;
						}
						goto IL_0278;
					}
					case 16:
						goto IL_014B;
					case 17:
					{
						byte b2;
						this.ᜅ[this.ᜆ++] = b2;
						num = 11;
						continue;
					}
					case 18:
						num = 19;
						continue;
					case 19:
						if (base.ᜆ().ᜁ())
						{
							num = 13;
							continue;
						}
						this.ᜁ = new spr\u2178(this.ᜄ.Length - A_0);
						num = 22;
						continue;
					case 20:
						num = 21;
						continue;
					case 21:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0469;
						default:
							if (false)
							{
							}
							if (this.ᜄ.Count == 0)
							{
								num = 3;
								continue;
							}
							goto IL_0120;
						}
						break;
					case 22:
						goto IL_014B;
					case 23:
						num = 4;
						continue;
					case 24:
						b = 16 * this.ᜅ[0] + this.ᜅ[1];
						flag = true;
						this.ᜆ = 0;
						num = 10;
						continue;
					case 25:
						goto IL_0120;
					case 26:
						goto IL_00D9;
					case 27:
						this.ᜁ.ᜀ(this.ᜀ.ᜁ(b));
						num = 33;
						continue;
					case 28:
						goto IL_01AE;
					case 29:
						if (this.ᜄ.Count == 1)
						{
							num = 23;
							continue;
						}
						goto IL_00D9;
					case 30:
						if (this.ᜃ <= 0)
						{
							num = 20;
							continue;
						}
						flag = true;
						num = 7;
						continue;
					case 31:
						num = 15;
						continue;
					case 32:
						this.ᜃ = (int)((byte)this.ᜄ[5]) << 24;
						this.ᜃ += (int)((byte)this.ᜄ[4]) << 16;
						this.ᜃ += (int)((byte)this.ᜄ[3]) << 8;
						this.ᜃ += (int)((byte)this.ᜄ[2]);
						this.ᜄ.Clear();
						if (true)
						{
						}
						num = 34;
						continue;
					case 33:
						if (!base.ᜆ().ᜁ())
						{
							num = 12;
							continue;
						}
						goto IL_04E3;
					case 34:
						goto IL_0278;
					}
					break;
					IL_00D9:
					this.ᜄ.Add(this.ᜄ[A_0]);
					num = 9;
					continue;
					IL_0469:
					if (this.ᜄ[A_0] != 1)
					{
						num = 28;
						continue;
					}
					goto IL_00D9;
					IL_0120:
					num = 29;
					continue;
					IL_014B:
					num = 14;
					continue;
					IL_01AE:
					this.ᜃ = int.MaxValue;
					flag = true;
					num = 26;
					continue;
					IL_0278:
					num = 2;
				}
			}
			IL_02B5:
			IL_04E3:
			base.ᜀ(A_0);
			return;
		}
	}

	// Token: 0x06003DE0 RID: 15840 RVA: 0x003256FC File Offset: 0x003246FC
	private bool ᜀ(byte A_0, out byte A_1)
	{
		for (;;)
		{
			A_1 = A_0;
			int num = 6;
			for (;;)
			{
				switch (num)
				{
				case 0:
					if (A_1 >= 97)
					{
						num = 5;
						continue;
					}
					return false;
				case 1:
					if (A_1 <= 102)
					{
						num = 2;
						continue;
					}
					return false;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0056;
					default:
						goto IL_00E9;
					}
					break;
				case 3:
					goto IL_0118;
				case 4:
					if (A_1 >= 65)
					{
						num = 9;
						continue;
					}
					goto IL_0056;
				case 5:
					num = 1;
					continue;
				case 6:
					if (A_1 >= 48)
					{
						num = 10;
						continue;
					}
					goto IL_011D;
				case 7:
					goto IL_00B5;
				case 8:
					if (A_1 <= 57)
					{
						num = 7;
						continue;
					}
					goto IL_011D;
				case 9:
					num = 11;
					continue;
				case 10:
					num = 8;
					continue;
				case 11:
					if (A_1 <= 70)
					{
						num = 3;
						continue;
					}
					goto IL_0056;
				}
				break;
				IL_0056:
				num = 0;
				continue;
				IL_011D:
				num = 4;
			}
		}
		IL_00B5:
		A_1 -= 48;
		return true;
		IL_00E9:
		if (true)
		{
		}
		if (false)
		{
		}
		A_1 -= 87;
		return true;
		IL_0118:
		A_1 -= 55;
		return true;
	}

	// Token: 0x04002C3C RID: 11324
	private new spr\u1CFB ᜀ;

	// Token: 0x04002C3D RID: 11325
	private new spr\u2178 ᜁ;

	// Token: 0x04002C3E RID: 11326
	private new byte[] ᜂ;

	// Token: 0x04002C3F RID: 11327
	private new int ᜃ;

	// Token: 0x04002C40 RID: 11328
	private new ArrayList ᜄ;

	// Token: 0x04002C41 RID: 11329
	private new byte[] ᜅ;

	// Token: 0x04002C42 RID: 11330
	private int ᜆ;
}
