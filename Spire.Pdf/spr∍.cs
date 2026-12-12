using System;
using System.IO;
using Spire.Pdf.Actions;

// Token: 0x02000763 RID: 1891
internal class spr\u220D
{
	// Token: 0x0600392B RID: 14635 RVA: 0x002E7568 File Offset: 0x002E6568
	public BinaryReader ᜀ()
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

	// Token: 0x0600392C RID: 14636 RVA: 0x002E75AC File Offset: 0x002E65AC
	public BinaryReader ᜇ()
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

	// Token: 0x0600392D RID: 14637 RVA: 0x002E75F0 File Offset: 0x002E65F0
	public BinaryWriter ᜉ()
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
		return this.ᜃ;
	}

	// Token: 0x0600392E RID: 14638 RVA: 0x002E7634 File Offset: 0x002E6634
	public BinaryWriter ᜅ()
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

	// Token: 0x0600392F RID: 14639 RVA: 0x002E7678 File Offset: 0x002E6678
	public long ᜂ()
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
		return this.ᜅ;
	}

	// Token: 0x06003930 RID: 14640 RVA: 0x002E76BC File Offset: 0x002E66BC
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
		this.ᜅ = A_0;
	}

	// Token: 0x06003931 RID: 14641 RVA: 0x002E7700 File Offset: 0x002E6700
	public spr\u220D()
	{
		this.ᜃ = new BinaryWriter(new MemoryStream());
		this.ᜄ = new BinaryWriter(new MemoryStream());
		this.ᜉ = new BinaryWriter(new MemoryStream());
	}

	// Token: 0x06003932 RID: 14642 RVA: 0x002E7744 File Offset: 0x002E6744
	internal sprᣩ ᜈ()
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

	// Token: 0x06003933 RID: 14643 RVA: 0x002E7788 File Offset: 0x002E6788
	public BinaryReader ᜄ()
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
		return this.ᜈ;
	}

	// Token: 0x06003934 RID: 14644 RVA: 0x002E77CC File Offset: 0x002E67CC
	public BinaryWriter ᜃ()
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
		return this.ᜉ;
	}

	// Token: 0x06003935 RID: 14645 RVA: 0x002E7810 File Offset: 0x002E6810
	public void ᜁ(string A_0)
	{
		FileStream fileStream = new FileStream(A_0, FileMode.Open);
		try
		{
			this.ᜁ(fileStream);
		}
		finally
		{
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
						goto IL_0042;
					default:
						goto IL_0060;
					}
					break;
				case 1:
					((IDisposable)fileStream).Dispose();
					goto IL_0042;
				}
				if (fileStream != null)
				{
					num = 1;
					continue;
				}
				goto IL_0068;
				IL_0042:
				num = 0;
			}
			IL_0060:
			if (false)
			{
			}
			IL_0068:;
		}
		if (true)
		{
		}
	}

	// Token: 0x06003936 RID: 14646 RVA: 0x002E78A8 File Offset: 0x002E68A8
	public void ᜁ(Stream A_0)
	{
		int num = 1;
		if (true)
		{
		}
		this.ᜇ = new sprℛ(A_0);
		this.ᜂ = new BinaryReader(this.ᜇ.ᜃ().ᜂ(PdfNamedAction.b("⡾\uee80\uf182\ue184쎆\ue688\ue88a\uf88c\ue28e\uf490ﶒ\ue194", num)));
		this.ᜇ().BaseStream.Position = 0L;
		this.ᜀ = new sprᣩ();
		this.ᜀ.ᜉ(this.ᜇ());
		this.ᜆ = this.ᜇ().BaseStream.Position;
		spr\u1B02 spr_u1B = this.ᜇ.ᜃ();
		string text;
		if (!this.ᜀ.ᜀ())
		{
			text = PdfNamedAction.b("佾햀\ue282\ue784\ueb86\uec88", num);
			goto IL_011B;
		}
		IL_00FB:
		text = PdfNamedAction.b("乾햀\ue282\ue784\ueb86\uec88", num);
		IL_011B:
		this.ᜁ = new BinaryReader(spr_u1B.ᜂ(text));
		try
		{
			this.ᜈ = new BinaryReader(this.ᜇ.ᜃ().ᜂ(PdfNamedAction.b("㭾\ue080\uf782\ue484", num)));
			return;
		}
		catch (Exception ex)
		{
			if (ex is InvalidOperationException)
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
					return;
				}
			}
			throw;
		}
		goto IL_00FB;
	}

	// Token: 0x06003937 RID: 14647 RVA: 0x002E7A00 File Offset: 0x002E6A00
	public void ᜁ()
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
		this.ᜀ().Close();
		this.ᜇ().Close();
		this.ᜉ().Close();
		this.ᜅ().Close();
	}

	// Token: 0x06003938 RID: 14648 RVA: 0x002E7A68 File Offset: 0x002E6A68
	public void ᜆ()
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
		this.ᜀ().BaseStream.Position = 0L;
		this.ᜉ().Write(this.ᜀ().ReadBytes((int)this.ᜀ().BaseStream.Length));
		int num = (int)this.ᜂ() - (int)this.ᜆ;
		this.ᜀ.ᜉ(this.ᜅ());
		this.ᜇ().BaseStream.Position = this.ᜆ;
		this.ᜅ().Write(this.ᜇ().ReadBytes(num));
	}

	// Token: 0x06003939 RID: 14649 RVA: 0x002E7B2C File Offset: 0x002E6B2C
	public void ᜀ(sprᲾ A_0)
	{
		long position;
		long num;
		for (;;)
		{
			position = this.ᜉ().BaseStream.Position;
			A_0.ᜉ(this.ᜉ());
			num = this.ᜉ().BaseStream.Position - position;
			int num2 = 12;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (A_0 is spr\u208F)
					{
						num2 = 16;
						continue;
					}
					return;
				case 1:
					goto IL_0138;
				case 2:
					goto IL_01D6;
				case 3:
					goto IL_00EE;
				case 4:
					if (A_0 is spr\u223B)
					{
						num2 = 17;
						continue;
					}
					num2 = 0;
					continue;
				case 5:
					goto IL_01C0;
				case 6:
					goto IL_022E;
				case 7:
					goto IL_0174;
				case 8:
					if (A_0 is spr\u21B8)
					{
						num2 = 3;
						continue;
					}
					num2 = 13;
					continue;
				case 9:
					goto IL_00CB;
				case 10:
					if (true)
					{
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01C0;
					default:
						if (false)
						{
						}
						if (A_0 is spr\u2199)
						{
							num2 = 1;
							continue;
						}
						num2 = 14;
						continue;
					}
					break;
				case 11:
					if (A_0 is sprᜮ)
					{
						num2 = 7;
						continue;
					}
					num2 = 10;
					continue;
				case 12:
					if (A_0 is spr\u1FC5)
					{
						num2 = 18;
						continue;
					}
					num2 = 11;
					continue;
				case 13:
					if (A_0 is sprὖ)
					{
						num2 = 9;
						continue;
					}
					num2 = 4;
					continue;
				case 14:
					if (A_0 is spr\u1DC7)
					{
						num2 = 15;
						continue;
					}
					num2 = 5;
					continue;
				case 15:
					goto IL_0254;
				case 16:
					this.ᜀ.ផ = position;
					this.ᜀ.ព = num;
					num2 = 6;
					continue;
				case 17:
					goto IL_0206;
				case 18:
					goto IL_00A5;
				}
				break;
				IL_01C0:
				if (A_0 is spr\u262D)
				{
					num2 = 2;
				}
				else
				{
					num2 = 8;
				}
			}
		}
		IL_00A5:
		this.ᜀ.\u1735 = position;
		this.ᜀ.\u1736 = num;
		return;
		IL_00CB:
		this.ᜀ.ᝫ = position;
		this.ᜀ.ᝬ = num;
		return;
		IL_00EE:
		this.ᜀ.\u175B = position;
		this.ᜀ.\u175C = num;
		return;
		IL_0138:
		this.ᜀ.\u175D = position;
		return;
		IL_0174:
		this.ᜀ.\u1733 = position;
		this.ᜀ.\u1734 = num;
		return;
		IL_01D6:
		this.ᜀ.\u1739 = position;
		this.ᜀ.\u173A = num;
		return;
		IL_0206:
		this.ᜀ.\u177F = position;
		this.ᜀ.ក = num;
		return;
		IL_022E:
		return;
		IL_0254:
		this.ᜀ.ᜧ = position;
		this.ᜀ.ᜨ = num;
	}

	// Token: 0x0600393A RID: 14650 RVA: 0x002E7E18 File Offset: 0x002E6E18
	internal void ᜀ(string A_0)
	{
		FileStream fileStream = new FileStream(A_0, FileMode.Create, FileAccess.Write);
		try
		{
			if (true)
			{
			}
			this.ᜀ(fileStream);
			fileStream.Flush();
			fileStream.Close();
		}
		finally
		{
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
						if (false)
						{
						}
						((IDisposable)fileStream).Dispose();
						num = 1;
						continue;
					}
					break;
				case 1:
					goto IL_007B;
				}
				if (fileStream == null)
				{
					break;
				}
				num = 0;
			}
			IL_007B:;
		}
	}

	// Token: 0x0600393B RID: 14651 RVA: 0x002E7EC0 File Offset: 0x002E6EC0
	internal void ᜀ(Stream A_0)
	{
		int num = 0;
		for (;;)
		{
			this.ᜅ().BaseStream.Position = 0L;
			this.ᜀ.ᜉ(this.ᜅ());
			this.ᜇ.ᜃ().Remove(PdfNamedAction.b("⥽\uef7f\uf081\ue083슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093", num));
			this.ᜇ.ᜃ().Add(PdfNamedAction.b("⥽\uef7f\uf081\ue083슅\ue787\ue989曆\ue38d\uf58fﲑ\ue093", num), this.ᜅ().BaseStream);
			int num2 = 1;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					num2 = 3;
					continue;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00E1;
					default:
						if (false)
						{
						}
						if (!this.ᜀ.ᜀ())
						{
							num2 = 0;
							continue;
						}
						num2 = 2;
						continue;
					}
					break;
				case 2:
					goto IL_00E1;
				case 3:
					goto IL_0104;
				}
				break;
			}
		}
		IL_00E1:
		string text = PdfNamedAction.b("佽푿\ue381\ue683\uea85\ued87", num);
		goto IL_0114;
		IL_0104:
		text = PdfNamedAction.b("乽푿\ue381\ue683\uea85\ued87", num);
		IL_0114:
		string text2 = text;
		this.ᜇ.ᜃ().Remove(text2);
		this.ᜇ.ᜃ().Add(text2, this.ᜉ().BaseStream);
		this.ᜇ.ᜃ().Remove(PdfNamedAction.b("㩽\ue17f\uf681\ue583", num));
		this.ᜇ.ᜃ().Add(PdfNamedAction.b("㩽\ue17f\uf681\ue583", num), this.ᜃ().BaseStream);
		this.ᜇ.ᜂ(A_0);
	}

	// Token: 0x04002A9A RID: 10906
	private sprᣩ ᜀ;

	// Token: 0x04002A9B RID: 10907
	private BinaryReader ᜁ;

	// Token: 0x04002A9C RID: 10908
	private BinaryReader ᜂ;

	// Token: 0x04002A9D RID: 10909
	private BinaryWriter ᜃ;

	// Token: 0x04002A9E RID: 10910
	private BinaryWriter ᜄ;

	// Token: 0x04002A9F RID: 10911
	private long ᜅ;

	// Token: 0x04002AA0 RID: 10912
	private long ᜆ;

	// Token: 0x04002AA1 RID: 10913
	private sprℛ ᜇ;

	// Token: 0x04002AA2 RID: 10914
	private BinaryReader ᜈ;

	// Token: 0x04002AA3 RID: 10915
	private BinaryWriter ᜉ;

	// Token: 0x04002AA4 RID: 10916
	internal spr\u24BC ᜊ;
}
