using System;
using System.Collections;
using System.Runtime.CompilerServices;

// Token: 0x0200042B RID: 1067
internal class sprℨ
{
	// Token: 0x06001B47 RID: 6983 RVA: 0x00154D34 File Offset: 0x00153D34
	private sprℨ(sprℨ.ᜁ A_0)
	{
		this.ᜀ = (float[])A_0.ᜅ().ToArray(typeof(float));
		this.ᜃ = (float[])A_0.ᜁ().ToArray(typeof(float));
		this.ᜄ = (float[])A_0.ᜀ().ToArray(typeof(float));
		this.ᜁ = (sprℨ.ᜂ[])A_0.ᜄ().ToArray(typeof(sprℨ.ᜂ));
		this.ᜂ = (byte[])A_0.ᜂ().ToArray(typeof(byte));
	}

	// Token: 0x0400191B RID: 6427
	private readonly float[] ᜀ;

	// Token: 0x0400191C RID: 6428
	private readonly sprℨ.ᜂ[] ᜁ;

	// Token: 0x0400191D RID: 6429
	private readonly byte[] ᜂ;

	// Token: 0x0400191E RID: 6430
	private readonly float[] ᜃ;

	// Token: 0x0400191F RID: 6431
	private readonly float[] ᜄ;

	// Token: 0x0200042C RID: 1068
	internal class ᜀ
	{
		// Token: 0x06001B48 RID: 6984 RVA: 0x00154DE8 File Offset: 0x00153DE8
		internal ᜀ(sprℨ A_0)
		{
			this.ᜂ = A_0;
			this.ᜀ = new int[A_0.ᜂ.Length];
			this.ᜃ = new int[A_0.ᜂ.Length];
			this.ᜄ = new int[A_0.ᜂ.Length];
			this.ᜁ = new int[A_0.ᜂ.Length];
			int num = 0;
			int num2 = 0;
			int num3 = 0;
			int num4 = 0;
			for (int i = 0; i < A_0.ᜂ.Length; i++)
			{
				byte b = A_0.ᜂ[i];
				if ((b & 1) == 1)
				{
					this.ᜀ[i] = num;
					num++;
				}
				else
				{
					this.ᜀ[i] = -1;
				}
				if ((b & 2) == 2)
				{
					this.ᜃ[i] = num2;
					num2++;
				}
				else
				{
					this.ᜃ[i] = -1;
				}
				if ((b & 4) == 4)
				{
					this.ᜄ[i] = num3;
					num3++;
				}
				else
				{
					this.ᜄ[i] = -1;
				}
				if ((b & 8) == 8)
				{
					this.ᜁ[i] = num4;
					num4++;
				}
				else
				{
					this.ᜁ[i] = -1;
				}
			}
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x00154F20 File Offset: 0x00153F20
		internal int ᜀ()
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
			return this.ᜂ.ᜂ.Length;
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x00154F68 File Offset: 0x00153F68
		internal float ᜁ(int A_0)
		{
			if (this.ᜀ[A_0] != -1)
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
					return this.ᜂ.ᜀ[this.ᜀ[A_0]];
				}
			}
			if (true)
			{
			}
			return -1f;
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x00154FCC File Offset: 0x00153FCC
		internal float ᜂ(int A_0)
		{
			if (this.ᜃ[A_0] != -1)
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
					return this.ᜂ.ᜃ[this.ᜃ[A_0]];
				}
			}
			return 0f;
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x00155030 File Offset: 0x00154030
		internal float ᜀ(int A_0)
		{
			if (this.ᜄ[A_0] != -1)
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
					return this.ᜂ.ᜄ[this.ᜄ[A_0]];
				}
			}
			return 0f;
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x00155094 File Offset: 0x00154094
		internal sprℨ.ᜂ ᜃ(int A_0)
		{
			if (this.ᜁ[A_0] != -1)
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
					return this.ᜂ.ᜁ[this.ᜁ[A_0]];
				}
			}
			return null;
		}

		// Token: 0x04001920 RID: 6432
		private readonly int[] ᜀ;

		// Token: 0x04001921 RID: 6433
		private readonly int[] ᜁ;

		// Token: 0x04001922 RID: 6434
		private readonly sprℨ ᜂ;

		// Token: 0x04001923 RID: 6435
		private readonly int[] ᜃ;

		// Token: 0x04001924 RID: 6436
		private readonly int[] ᜄ;
	}

	// Token: 0x0200042D RID: 1069
	internal class ᜁ
	{
		// Token: 0x06001B4E RID: 6990 RVA: 0x001550F4 File Offset: 0x001540F4
		public ArrayList ᜄ()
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

		// Token: 0x06001B4F RID: 6991 RVA: 0x00155138 File Offset: 0x00154138
		public ArrayList ᜅ()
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

		// Token: 0x06001B50 RID: 6992 RVA: 0x0015517C File Offset: 0x0015417C
		public ArrayList ᜁ()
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

		// Token: 0x06001B51 RID: 6993 RVA: 0x001551C0 File Offset: 0x001541C0
		public ArrayList ᜀ()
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

		// Token: 0x06001B52 RID: 6994 RVA: 0x00155204 File Offset: 0x00154204
		public ArrayList ᜂ()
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

		// Token: 0x06001B53 RID: 6995 RVA: 0x00155248 File Offset: 0x00154248
		internal void ᜀ(float A_0)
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
			this.ᜀ(null, A_0, 0f, 0f);
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x00155298 File Offset: 0x00154298
		internal void ᜀ(sprℨ.ᜂ A_0, float A_1, float A_2, float A_3)
		{
			byte b;
			for (;;)
			{
				b = 0;
				int num = 11;
				for (;;)
				{
					switch (num)
					{
					case 0:
						this.ᜁ.Add(A_0);
						b |= 8;
						num = 1;
						continue;
					case 1:
						goto IL_0101;
					case 2:
						goto IL_00A3;
					case 3:
						if (true)
						{
						}
						this.ᜀ.Add(A_1);
						b |= 1;
						num = 10;
						continue;
					case 4:
						if (A_3 != 0f)
						{
							num = 7;
							continue;
						}
						goto IL_0131;
					case 5:
						goto IL_0131;
					case 6:
						if (A_0 != null)
						{
							num = 0;
							continue;
						}
						goto IL_0173;
					case 7:
						this.ᜄ.Add(A_3);
						b |= 4;
						goto IL_0093;
					case 8:
						this.ᜃ.Add(A_2);
						b |= 2;
						num = 2;
						continue;
					case 9:
						if (A_2 != 0f)
						{
							num = 8;
							continue;
						}
						goto IL_00A3;
					case 10:
						goto IL_00C4;
					case 11:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0093;
						default:
							if (false)
							{
							}
							if (A_1 > 0f)
							{
								num = 3;
								continue;
							}
							goto IL_00C4;
						}
						break;
					}
					break;
					IL_0093:
					num = 5;
					continue;
					IL_00A3:
					num = 4;
					continue;
					IL_00C4:
					num = 9;
					continue;
					IL_0131:
					num = 6;
				}
			}
			IL_0101:
			IL_0173:
			this.ᜂ.Add(b);
		}

		// Token: 0x06001B55 RID: 6997 RVA: 0x0015542C File Offset: 0x0015442C
		internal sprℨ ᜃ()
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
			return new sprℨ(this);
		}

		// Token: 0x04001925 RID: 6437
		private readonly ArrayList ᜀ = new ArrayList();

		// Token: 0x04001926 RID: 6438
		private readonly ArrayList ᜁ = new ArrayList();

		// Token: 0x04001927 RID: 6439
		private readonly ArrayList ᜂ = new ArrayList();

		// Token: 0x04001928 RID: 6440
		private readonly ArrayList ᜃ = new ArrayList();

		// Token: 0x04001929 RID: 6441
		private readonly ArrayList ᜄ = new ArrayList();
	}

	// Token: 0x0200042E RID: 1070
	internal class ᜂ
	{
		// Token: 0x06001B57 RID: 6999 RVA: 0x001554BC File Offset: 0x001544BC
		public int ᜁ()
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

		// Token: 0x06001B58 RID: 7000 RVA: 0x00155500 File Offset: 0x00154500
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
			this.ᜀ = A_0;
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x00155544 File Offset: 0x00154544
		public int ᜂ()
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
			return this.ᜁ;
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00155588 File Offset: 0x00154588
		public void ᜂ(int A_0)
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
			this.ᜁ = A_0;
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x001555CC File Offset: 0x001545CC
		[CompilerGenerated]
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
			return this.ᜂ;
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x00155610 File Offset: 0x00154610
		[CompilerGenerated]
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
			this.ᜂ = A_0;
		}

		// Token: 0x0400192A RID: 6442
		private int ᜀ = 1;

		// Token: 0x0400192B RID: 6443
		private int ᜁ = 1;

		// Token: 0x0400192C RID: 6444
		[CompilerGenerated]
		private int ᜂ;
	}
}
