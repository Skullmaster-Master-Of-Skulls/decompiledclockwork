using System;
using System.IO;
using Spire.DataExport.CollectionEditors;
using Spire.DataExport.ResourceMgr;

// Token: 0x0200004A RID: 74
internal class spr\u219E
{
	// Token: 0x06000262 RID: 610 RVA: 0x00016184 File Offset: 0x00015184
	public spr\u219E(sprḫ A_0)
	{
		this.ᜀ = A_0;
		this.ᜁ = new sprᰉ(this);
		this.ᜂ = new spr\u1FBF(this);
	}

	// Token: 0x06000263 RID: 611 RVA: 0x000161B8 File Offset: 0x000151B8
	private void ᜀ()
	{
		int num = 17;
		for (;;)
		{
			this.ᜂ().ᜇ().ᜃ();
			int num2 = this.ᜂ().ᜁ();
			int num3 = 4;
			for (;;)
			{
				switch (num3)
				{
				case 0:
				{
					int num4;
					if (num4 >= this.ᜂ().ᜀ().ᜌ())
					{
						num3 = 1;
						continue;
					}
					this.ᜂ().ᜀ().ᜀ(num4)
						.ᜀ(num2);
					num2 += this.ᜃ().ᜀ(num4).ᜁ();
					num4++;
					num3 = 3;
					continue;
				}
				case 1:
					goto IL_011B;
				case 2:
					goto IL_00EF;
				case 3:
					goto IL_00EF;
				case 4:
				{
					if (this.ᜂ().ᜀ().ᜌ() != this.ᜃ().ᜌ())
					{
						if (true)
						{
						}
						num3 = 5;
						continue;
					}
					int num4 = 0;
					num3 = 2;
					continue;
				}
				case 5:
					goto IL_007A;
				}
				break;
				IL_00EF:
				num3 = 0;
			}
		}
		IL_007A:
		throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("搬䄮䜰刲头帶崸琺䴼娾㍀≂ㅄ⹆♈╊ቌ\u0a4e⥐げご㭖\u0b58㹚㹜ぞ፠ݢ", num)));
		IL_011B:
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			goto IL_007A;
		default:
			if (false)
			{
			}
			return;
		}
	}

	// Token: 0x06000264 RID: 612 RVA: 0x00016300 File Offset: 0x00015300
	public void ᜁ(sprḗ A_0)
	{
		int num = 3;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1DCF spr_u1DCF;
				spr_u1DCF.ᜀ = 0;
				spr_u1DCF.ᜁ = 0;
				byte[] array = new byte[spr\u1DCF.ᜀ()];
				spr\u2320 spr_u = null;
				this.ᜂ.ᜊ();
				this.ᜁ.ᜂ();
				A_0.Seek(0L, SeekOrigin.Begin);
				int num2 = 15;
				for (;;)
				{
					switch (num2)
					{
					case 0:
					{
						ushort num3;
						if (num3 != 32)
						{
							num2 = 7;
							continue;
						}
						goto IL_01BF;
					}
					case 1:
						num2 = 9;
						continue;
					case 2:
						if (A_0.ᜀ(array, array.Length) != array.Length)
						{
							num2 = 14;
							continue;
						}
						spr\u1DCF.ᜀ(array, ref spr_u1DCF);
						num2 = 6;
						continue;
					case 3:
						if (spr_u1DCF.ᜀ == 2057)
						{
							num2 = 8;
							continue;
						}
						goto IL_013C;
					case 4:
						goto IL_01BF;
					case 5:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							continue;
						default:
							if (false)
							{
							}
							if (spr_u1DCF.ᜀ != 0)
							{
								num2 = 16;
								continue;
							}
							goto IL_02C4;
						}
						break;
					case 6:
						if (spr_u1DCF.ᜀ != 10)
						{
							num2 = 10;
							continue;
						}
						goto IL_02C4;
					case 7:
						num2 = 13;
						continue;
					case 8:
					{
						if (true)
						{
						}
						ushort num3 = (spr_u as spr\u1F46).ᜅ();
						num2 = 12;
						continue;
					}
					case 9:
					{
						ushort num3;
						if (num3 != 16)
						{
							num2 = 11;
							continue;
						}
						spr᱁ spr᱁ = new spr᱁(this);
						spr᱁.ᜀ(A_0, spr_u as spr\u1F46);
						this.ᜂ.ᜀ(spr᱁);
						num2 = 17;
						continue;
					}
					case 10:
						num2 = 5;
						continue;
					case 11:
						num2 = 0;
						continue;
					case 12:
					{
						ushort num3;
						if (num3 != 5)
						{
							num2 = 1;
							continue;
						}
						this.ᜁ.ᜀ(A_0, spr_u as spr\u1F46);
						num2 = 4;
						continue;
					}
					case 13:
						goto IL_00F6;
					case 14:
						goto IL_01E9;
					case 15:
						goto IL_01BF;
					case 16:
						spr_u = sprᮌ.ᜀ(this.ᜁ, A_0, spr_u1DCF);
						num2 = 3;
						continue;
					case 17:
						goto IL_01BF;
					}
					break;
					IL_01BF:
					num2 = 2;
				}
			}
			IL_00F6:
			throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("嘞传唢䐤䬦䀨伪戬弮吰䄲吴䌶倸吺匼怾р㭂♄≆╈᥊⡌ⱎ㹐⅒ㅔ", num)));
			IL_013C:
			throw new Exception(ResManager.GetResourceManager().GetString(HyperlinksCollectionEditor.b("嘞传唢䐤䬦䀨伪戬弮吰䄲吴䌶倸吺匼怾р㭂♄≆╈᥊⡌ⱎ㹐⅒ㅔ", num)));
			IL_01E9:
			IL_02C4:
			this.ᜁ.ᜊ().ᜀ();
			return;
		}
	}

	// Token: 0x06000265 RID: 613 RVA: 0x000165E4 File Offset: 0x000155E4
	public void ᜀ(sprḗ A_0)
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
		this.ᜀ();
		this.ᜁ.ᜀ(A_0);
		this.ᜂ.ᜀ(A_0);
	}

	// Token: 0x06000266 RID: 614 RVA: 0x00016640 File Offset: 0x00015640
	public void ᜄ()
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
		this.ᜁ.ᜂ();
		this.ᜂ.ᜊ();
	}

	// Token: 0x06000267 RID: 615 RVA: 0x00016694 File Offset: 0x00015694
	public sprḫ ᜁ()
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

	// Token: 0x06000268 RID: 616 RVA: 0x000166D8 File Offset: 0x000156D8
	public sprᰉ ᜂ()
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

	// Token: 0x06000269 RID: 617 RVA: 0x0001671C File Offset: 0x0001571C
	public spr\u1FBF ᜃ()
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

	// Token: 0x040000BA RID: 186
	private sprḫ ᜀ;

	// Token: 0x040000BB RID: 187
	private sprᰉ ᜁ;

	// Token: 0x040000BC RID: 188
	private spr\u1FBF ᜂ;
}
