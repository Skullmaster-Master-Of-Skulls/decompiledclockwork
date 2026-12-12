using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

// Token: 0x02000862 RID: 2146
internal class sprᮗ : spr៤
{
	// Token: 0x06004213 RID: 16915 RVA: 0x0035299C File Offset: 0x0035199C
	public sprᮗ(spr\u20DA A_0)
		: base(A_0)
	{
	}

	// Token: 0x06004214 RID: 16916 RVA: 0x003529B0 File Offset: 0x003519B0
	public sprᮗ(spr\u2579 A_0, uint A_1, uint A_2, uint A_3)
		: base(A_0, A_1, A_2, A_3)
	{
	}

	// Token: 0x06004215 RID: 16917 RVA: 0x003529C8 File Offset: 0x003519C8
	internal virtual sprᮗ.ᜀ ᜀ()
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

	// Token: 0x06004216 RID: 16918 RVA: 0x00352A10 File Offset: 0x00351A10
	internal override void ᜀ(spr\u2545 A_0)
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
		base.ᜀ(A_0);
	}

	// Token: 0x06004217 RID: 16919 RVA: 0x00352A54 File Offset: 0x00351A54
	protected override void ᜁ(spr\u2545 A_0)
	{
		switch (0)
		{
		default:
			for (;;)
			{
				base.ᜁ(A_0);
				int num = 8;
				for (;;)
				{
					switch (num)
					{
					case 0:
					{
						int num2;
						int num3;
						if (num2 >= num3 + 1)
						{
							num = 7;
							continue;
						}
						this.ᜂ.ᜀ(A_0.ᜑ());
						num2++;
						num = 4;
						continue;
					}
					case 1:
						goto IL_015B;
					case 2:
					{
						int num4;
						if (num4 == 0)
						{
							num = 9;
							continue;
						}
						int num2 = 0;
						num = 3;
						continue;
					}
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0175;
						default:
							if (false)
							{
							}
							goto IL_00AB;
						}
						break;
					case 4:
						goto IL_00AB;
					case 5:
						goto IL_015B;
					case 6:
					{
						int num3;
						int num5;
						if (num5 >= num3 + 1)
						{
							goto IL_0175;
						}
						this.ᜂ.ᜀ((uint)(A_0.ᜄ() * 2));
						num5++;
						num = 5;
						continue;
					}
					case 7:
						return;
					case 8:
						if (!base.ᜤ())
						{
							num = 11;
							continue;
						}
						goto IL_01AB;
					case 9:
					{
						int num5 = 0;
						num = 1;
						continue;
					}
					case 10:
						return;
					case 11:
					{
						A_0.ᜀ((long)((ulong)base.ᜨ()));
						int num3 = (int)base.ᜣ().ᜇ().ᜁ();
						int num4 = (int)base.ᜣ().ᜁ().ᜋ();
						this.ᜂ = new sprᮗ.ᜀ(num3 + 1);
						num = 2;
						continue;
					}
					}
					break;
					IL_00AB:
					num = 0;
					continue;
					IL_015B:
					if (true)
					{
					}
					num = 6;
					continue;
					IL_0175:
					num = 10;
				}
			}
			return;
			IL_01AB:
			this.ᜂ = new sprᮗ.ᜀ(1);
			return;
		}
	}

	// Token: 0x06004218 RID: 16920 RVA: 0x00352C18 File Offset: 0x00351C18
	internal override void ᜀ(out byte[] A_0, out uint A_1, out uint A_2)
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
			switch (0)
			{
			}
			break;
		}
		int num = 2;
		for (;;)
		{
			spr\u21CE spr_u21CE;
			MemoryStream memoryStream;
			short num4;
			switch (num)
			{
			case 0:
				try
				{
					for (;;)
					{
						int num2 = 0;
						num = 9;
						for (;;)
						{
							switch (num)
							{
							case 0:
								goto IL_00AB;
							case 1:
							{
								short num3;
								switch (num3)
								{
								case 0:
									spr_u21CE.ᜀ((short)(this.ᜀ().ᜀ(num2) / 2U));
									num = 2;
									continue;
								case 1:
									spr_u21CE.ᜀ((int)this.ᜀ().ᜀ(num2));
									num = 6;
									continue;
								default:
									num = 7;
									continue;
								}
								break;
							}
							case 2:
								goto IL_00AB;
							case 3:
								base.ᜀ(spr_u21CE, memoryStream, out A_0, out A_1, out A_2);
								num = 8;
								continue;
							case 4:
							{
								if (num2 >= this.ᜀ().ᜀ())
								{
									num = 3;
									continue;
								}
								short num3 = base.ᜣ().ᜁ().ᜋ();
								num = 1;
								continue;
							}
							case 5:
								goto IL_00BA;
							case 6:
								goto IL_00AB;
							case 7:
								num = 0;
								continue;
							case 8:
								goto IL_018A;
							case 9:
								goto IL_00BA;
							}
							break;
							IL_00AB:
							num2++;
							num = 5;
							continue;
							IL_00BA:
							num = 4;
						}
					}
					IL_018A:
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
							((IDisposable)spr_u21CE).Dispose();
							num = 2;
							continue;
						case 2:
							goto IL_01CA;
						}
						if (spr_u21CE == null)
						{
							break;
						}
						num = 1;
					}
					IL_01CA:;
				}
				goto IL_01CD;
			case 1:
				goto IL_020D;
			case 3:
				goto IL_01CD;
			case 4:
				if (true)
				{
				}
				switch (num4)
				{
				case 0:
				case 1:
					goto IL_01CD;
				default:
					num = 3;
					continue;
				}
				break;
			case 5:
				base.ᜀ(out A_0, out A_1, out A_2);
				num = 1;
				continue;
			}
			if (!base.ᜤ())
			{
				num = 5;
				continue;
			}
			goto IL_020D;
			IL_01CD:
			memoryStream = new MemoryStream();
			spr_u21CE = new spr\u21CE(memoryStream, true);
			num = 0;
			continue;
			IL_020D:
			num4 = base.ᜣ().ᜁ().ᜋ();
			num = 4;
		}
	}

	// Token: 0x04003019 RID: 12313
	public new const string ᜀ = "loca";

	// Token: 0x0400301A RID: 12314
	public new const string ᜁ = "loca";

	// Token: 0x0400301B RID: 12315
	private sprᮗ.ᜀ ᜂ;

	// Token: 0x02000863 RID: 2147
	[DefaultMember("Item")]
	internal new class ᜀ
	{
		// Token: 0x06004219 RID: 16921 RVA: 0x00352E94 File Offset: 0x00351E94
		public ᜀ(int A_0)
		{
			this.ᜀ = new List<uint>(A_0);
		}

		// Token: 0x0600421A RID: 16922 RVA: 0x00352EB4 File Offset: 0x00351EB4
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

		// Token: 0x0600421B RID: 16923 RVA: 0x00352EFC File Offset: 0x00351EFC
		public uint ᜀ(int A_0)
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

		// Token: 0x0600421C RID: 16924 RVA: 0x00352F44 File Offset: 0x00351F44
		public void ᜀ(int A_0, uint A_1)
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

		// Token: 0x0600421D RID: 16925 RVA: 0x00352F8C File Offset: 0x00351F8C
		public void ᜀ(uint A_0)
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

		// Token: 0x0600421E RID: 16926 RVA: 0x00352FD4 File Offset: 0x00351FD4
		public void ᜁ(int A_0)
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
			this.ᜀ.Add((uint)A_0);
		}

		// Token: 0x0400301C RID: 12316
		private List<uint> ᜀ;
	}
}
