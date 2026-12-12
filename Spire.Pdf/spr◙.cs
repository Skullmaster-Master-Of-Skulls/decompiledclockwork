using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

// Token: 0x02000A3C RID: 2620
internal class spr\u25D9 : spr៤
{
	// Token: 0x060050F3 RID: 20723 RVA: 0x00414168 File Offset: 0x00413168
	public spr\u25D9(spr\u20DA A_0)
		: base(A_0)
	{
	}

	// Token: 0x060050F4 RID: 20724 RVA: 0x0041417C File Offset: 0x0041317C
	public spr\u25D9(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x060050F5 RID: 20725 RVA: 0x00414194 File Offset: 0x00413194
	public spr\u25D9.ᜀ ᜁ()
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
		base.ᜧ();
		return this.ᜂ;
	}

	// Token: 0x060050F6 RID: 20726 RVA: 0x004141DC File Offset: 0x004131DC
	public short[] ᜀ()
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
		base.ᜧ();
		return this.ᜃ;
	}

	// Token: 0x060050F7 RID: 20727 RVA: 0x00414224 File Offset: 0x00413224
	internal override void ᜀ(spr\u2545 A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x060050F8 RID: 20728 RVA: 0x00414268 File Offset: 0x00413268
	protected override void ᜁ(spr\u2545 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				int num;
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					IL_00A0:
					num = 10;
					break;
				default:
					if (false)
					{
					}
					base.ᜁ(A_0);
					num = 4;
					break;
				}
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						A_0.ᜀ((long)((ulong)base.ᜨ()));
						int num2 = (int)base.ᜣ().ᜅ().ᜃ();
						this.ᜂ = new spr\u25D9.ᜀ(num2);
						int num3 = 0;
						num = 2;
						continue;
					}
					case 1:
					{
						int num4;
						int num5;
						if (num4 >= num5)
						{
							goto IL_00A0;
						}
						this.ᜃ[num4] = A_0.ᜏ();
						num4++;
						num = 3;
						continue;
					}
					case 2:
						goto IL_01CC;
					case 3:
						goto IL_008D;
					case 4:
						if (!base.ᜤ())
						{
							num = 0;
							continue;
						}
						this.ᜂ = new spr\u25D9.ᜀ();
						this.ᜃ = new short[0];
						num = 7;
						continue;
					case 5:
					{
						int num5;
						this.ᜃ = new short[num5];
						int num4 = 0;
						num = 6;
						continue;
					}
					case 6:
						goto IL_008D;
					case 7:
						return;
					case 8:
					{
						int num5;
						if (num5 >= 0)
						{
							if (true)
							{
							}
							num = 5;
							continue;
						}
						return;
					}
					case 9:
						goto IL_01CC;
					case 10:
						return;
					case 11:
					{
						int num5 = (int)(base.ᜣ().ᜇ().ᜁ() - base.ᜣ().ᜅ().ᜃ());
						num = 8;
						continue;
					}
					case 12:
					{
						int num2;
						int num3;
						if (num3 >= num2)
						{
							num = 11;
							continue;
						}
						this.ᜂ.ᜀ(new spr\u25D9.ᜁ(A_0.ᜄ(), A_0.ᜎ()));
						num3++;
						num = 9;
						continue;
					}
					}
					break;
					IL_008D:
					num = 1;
					continue;
					IL_01CC:
					num = 12;
				}
			}
			return;
		}
	}

	// Token: 0x060050F9 RID: 20729 RVA: 0x0041446C File Offset: 0x0041346C
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			for (;;)
			{
				MemoryStream memoryStream;
				switch (num)
				{
				case 0:
					goto IL_020F;
				case 1:
					return;
				case 2:
					try
					{
						spr\u21CE spr_u21CE = new spr\u21CE(memoryStream, true);
						try
						{
							for (;;)
							{
								int num2 = 0;
								num = 4;
								for (;;)
								{
									switch (num)
									{
									case 0:
									{
										int num3;
										short[] array;
										if (num3 >= array.Length)
										{
											num = 7;
											continue;
										}
										short num4 = array[num3];
										spr_u21CE.ᜁ(num4);
										num3++;
										num = 6;
										continue;
									}
									case 1:
										goto IL_0173;
									case 2:
										goto IL_0131;
									case 3:
									{
										if (num2 >= this.ᜂ.ᜀ())
										{
											num = 8;
											continue;
										}
										spr\u25D9.ᜁ ᜁ = this.ᜂ.ᜀ(num2);
										spr_u21CE.ᜁ(ᜁ.ᜀ);
										spr_u21CE.ᜀ(ᜁ.ᜁ);
										num2++;
										num = 2;
										continue;
									}
									case 4:
										goto IL_0131;
									case 5:
										goto IL_009A;
									case 6:
										goto IL_009A;
									case 7:
										base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
										num = 1;
										continue;
									case 8:
									{
										short[] array = this.ᜃ;
										int num3 = 0;
										num = 5;
										continue;
									}
									}
									break;
									IL_009A:
									num = 0;
									continue;
									IL_0131:
									num = 3;
								}
							}
							IL_0173:;
						}
						finally
						{
							num = 0;
							for (;;)
							{
								switch (num)
								{
								case 0:
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										goto IL_01BD;
									default:
										if (false)
										{
										}
										break;
									}
									break;
								case 1:
									goto IL_01BD;
								case 2:
									goto IL_01CC;
								}
								if (spr_u21CE != null)
								{
									num = 1;
									continue;
								}
								break;
								IL_01BD:
								((IDisposable)spr_u21CE).Dispose();
								num = 2;
							}
							IL_01CC:;
						}
						return;
					}
					finally
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
								goto IL_020C;
							case 2:
								((IDisposable)memoryStream).Dispose();
								num = 1;
								continue;
							}
							if (memoryStream == null)
							{
								break;
							}
							num = 2;
						}
						IL_020C:;
					}
					goto IL_020F;
				}
				if (base.ᜤ())
				{
					num = 0;
					continue;
				}
				base.ᜀ(out A_0, out A_1, out A_2);
				num = 1;
				continue;
				IL_020F:
				memoryStream = new MemoryStream();
				if (true)
				{
				}
				num = 2;
			}
			return;
		}
		}
	}

	// Token: 0x060050FA RID: 20730 RVA: 0x004146F4 File Offset: 0x004136F4
	internal override bool ᜑ()
	{
		bool flag;
		for (;;)
		{
			flag = true;
			int num = (int)base.ᜣ().ᜅ().ᜃ();
			int num2 = 1;
			for (;;)
			{
				int num3;
				switch (num2)
				{
				case 0:
					if (this.ᜃ.Length != num3)
					{
						goto IL_00BB;
					}
					return flag;
				case 1:
					if (this.ᜂ.ᜀ() == num)
					{
						goto IL_0083;
					}
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00BB;
					default:
						if (true)
						{
						}
						if (false)
						{
						}
						num2 = 3;
						continue;
					}
					break;
				case 2:
					goto IL_0083;
				case 3:
					flag = false;
					num2 = 2;
					continue;
				case 4:
					return flag;
				case 5:
					flag = false;
					num2 = 4;
					continue;
				}
				break;
				IL_0083:
				num3 = (int)(base.ᜣ().ᜇ().ᜁ() - base.ᜣ().ᜅ().ᜃ());
				num2 = 0;
				continue;
				IL_00BB:
				num2 = 5;
			}
		}
		return flag;
	}

	// Token: 0x04003AAC RID: 15020
	public new const string ᜀ = "hmtx";

	// Token: 0x04003AAD RID: 15021
	public new const string ᜁ = "hmtx";

	// Token: 0x04003AAE RID: 15022
	private spr\u25D9.ᜀ ᜂ;

	// Token: 0x04003AAF RID: 15023
	private short[] ᜃ;

	// Token: 0x02000A3D RID: 2621
	public new struct ᜁ
	{
		// Token: 0x060050FB RID: 20731 RVA: 0x004147E4 File Offset: 0x004137E4
		public ᜁ(ushort A_0, short A_1)
		{
			this.ᜁ = A_1;
			this.ᜀ = A_0;
		}

		// Token: 0x04003AB0 RID: 15024
		public ushort ᜀ;

		// Token: 0x04003AB1 RID: 15025
		private byte[] \u2460\u008C\u00A9\u009C;

		// Token: 0x04003AB2 RID: 15026
		private float[] \u2593\u0084\u0092\u00AB;

		// Token: 0x04003AB3 RID: 15027
		private bool[] \u2609\u0089\u00AB\u0095;

		// Token: 0x04003AB4 RID: 15028
		public short ᜁ;
	}

	// Token: 0x02000A3E RID: 2622
	[DefaultMember("Item")]
	internal new class ᜀ
	{
		// Token: 0x060050FC RID: 20732 RVA: 0x00414800 File Offset: 0x00413800
		public ᜀ(int A_0)
		{
			this.ᜀ = new List<spr\u25D9.ᜁ>(A_0);
		}

		// Token: 0x060050FD RID: 20733 RVA: 0x00414820 File Offset: 0x00413820
		public ᜀ()
		{
			this.ᜀ = new List<spr\u25D9.ᜁ>();
		}

		// Token: 0x060050FE RID: 20734 RVA: 0x00414840 File Offset: 0x00413840
		public int ᜀ()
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
			return this.ᜀ.Count;
		}

		// Token: 0x060050FF RID: 20735 RVA: 0x00414888 File Offset: 0x00413888
		public spr\u25D9.ᜁ ᜀ(int A_0)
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
			return this.ᜀ[A_0];
		}

		// Token: 0x06005100 RID: 20736 RVA: 0x004148D0 File Offset: 0x004138D0
		public void ᜀ(int A_0, spr\u25D9.ᜁ A_1)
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
			this.ᜀ[A_0] = A_1;
		}

		// Token: 0x06005101 RID: 20737 RVA: 0x00414918 File Offset: 0x00413918
		public void ᜀ(spr\u25D9.ᜁ A_0)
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
			this.ᜀ.Add(A_0);
		}

		// Token: 0x04003AB5 RID: 15029
		private List<spr\u25D9.ᜁ> ᜀ;
	}
}
