using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Paper.Drawing.Rendering.Dml.Charts.ComplexTypes;

// Token: 0x02000987 RID: 2439
internal class spr\u1A64
{
	// Token: 0x06004B0B RID: 19211 RVA: 0x003BC1A0 File Offset: 0x003BB1A0
	public spr\u1A64(DmlChartValueType A_0, bool A_1)
	{
		this.ᜂ = A_0;
		this.ᜀ = A_1;
		this.ᜃ = new Hashtable();
	}

	// Token: 0x06004B0C RID: 19212 RVA: 0x003BC1CC File Offset: 0x003BB1CC
	public Hashtable ᜀ()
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
		return this.ᜃ;
	}

	// Token: 0x06004B0D RID: 19213 RVA: 0x003BC210 File Offset: 0x003BB210
	public string ᜄ()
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

	// Token: 0x06004B0E RID: 19214 RVA: 0x003BC254 File Offset: 0x003BB254
	public void ᜀ(string A_0)
	{
		int num = 16;
		int num2 = 2;
		for (;;)
		{
			switch (num2)
			{
			case 0:
				num2 = 3;
				continue;
			case 1:
				return;
			case 3:
				if (true)
				{
				}
				if (!spr\u1CC6.ᜀ(A_0, PdfNamedAction.b("\ue98d\uf58fﲑ\uf193\ue495聯\uf699", num)))
				{
					num2 = 4;
					continue;
				}
				return;
			case 4:
				num2 = 6;
				continue;
			case 5:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_007C;
				default:
					if (false)
					{
					}
					this.ᜁ = A_0;
					num2 = 1;
					continue;
				}
				break;
			case 6:
				if (!spr\u1CC6.ᜀ(A_0, PdfNamedAction.b("ﶍ\ue48f\uf391望\uf295聯\ue899\uf89b", num)))
				{
					goto IL_007C;
				}
				return;
			}
			if (spr\u1CC6.ᜋ(A_0))
			{
				num2 = 0;
				continue;
			}
			break;
			IL_007C:
			num2 = 5;
		}
	}

	// Token: 0x06004B0F RID: 19215 RVA: 0x003BC348 File Offset: 0x003BB348
	public bool ᜆ()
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

	// Token: 0x06004B10 RID: 19216 RVA: 0x003BC38C File Offset: 0x003BB38C
	public DmlChartValueType ᜁ()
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

	// Token: 0x06004B11 RID: 19217 RVA: 0x003BC3D0 File Offset: 0x003BB3D0
	public int ᜃ()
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
		return this.ᜃ.Count;
	}

	// Token: 0x06004B12 RID: 19218 RVA: 0x003BC418 File Offset: 0x003BB418
	[CompilerGenerated]
	public int ᜅ()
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
		return this.ᜄ;
	}

	// Token: 0x06004B13 RID: 19219 RVA: 0x003BC45C File Offset: 0x003BB45C
	[CompilerGenerated]
	public void ᜀ(int A_0)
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
		this.ᜄ = A_0;
	}

	// Token: 0x06004B14 RID: 19220 RVA: 0x003BC4A0 File Offset: 0x003BB4A0
	public void ᜀ(sprᡯ A_0)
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
		this.ᜃ[A_0.ᜉ()] = A_0;
	}

	// Token: 0x06004B15 RID: 19221 RVA: 0x003BC4F4 File Offset: 0x003BB4F4
	internal void ᜂ()
	{
		int num;
		switch ((1 == 1) ? 1 : 0)
		{
		case 0:
		case 2:
			IL_0054:
			num = 1;
			break;
		default:
			if (false)
			{
			}
			switch (0)
			{
			default:
				num = 0;
				break;
			}
			break;
		}
		Hashtable hashtable;
		for (;;)
		{
			IDictionaryEnumerator enumerator;
			switch (num)
			{
			case 1:
				return;
			case 2:
				try
				{
					num = 1;
					for (;;)
					{
						switch (num)
						{
						case 0:
							num = 3;
							continue;
						case 3:
							goto IL_00F4;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num = 0;
								continue;
							}
							DictionaryEntry dictionaryEntry = (DictionaryEntry)enumerator.Current;
							spr\u1B38 spr_u1B = (spr\u1B38)dictionaryEntry.Value;
							hashtable[dictionaryEntry.Key] = new sprᩋ(spr_u1B.ᜉ(), spr_u1B.ᜁ());
							num = 2;
							continue;
						}
						}
						IL_00CC:
						num = 4;
						continue;
						goto IL_00CC;
					}
					IL_00F4:
					goto IL_017E;
				}
				finally
				{
					for (;;)
					{
						IDisposable disposable = enumerator as IDisposable;
						num = 1;
						for (;;)
						{
							switch (num)
							{
							case 0:
								disposable.Dispose();
								num = 2;
								continue;
							case 1:
								if (disposable != null)
								{
									num = 0;
									continue;
								}
								goto IL_0140;
							case 2:
								goto IL_013E;
							}
							break;
						}
					}
					IL_013E:
					IL_0140:;
				}
				goto IL_0141;
			}
			goto IL_0048;
			IL_0141:
			this.ᜂ = DmlChartValueType.String;
			hashtable = new Hashtable();
			enumerator = this.ᜃ.GetEnumerator();
			if (true)
			{
			}
			num = 2;
			continue;
			IL_0048:
			if (this.ᜂ != DmlChartValueType.Numeric)
			{
				goto IL_0054;
			}
			goto IL_0141;
		}
		return;
		IL_017E:
		this.ᜃ = hashtable;
	}

	// Token: 0x040035A9 RID: 13737
	private readonly bool ᜀ;

	// Token: 0x040035AA RID: 13738
	private string ᜁ;

	// Token: 0x040035AB RID: 13739
	private DmlChartValueType ᜂ;

	// Token: 0x040035AC RID: 13740
	private Hashtable ᜃ;

	// Token: 0x040035AD RID: 13741
	[CompilerGenerated]
	private int ᜄ;
}
