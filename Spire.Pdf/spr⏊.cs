using System;
using System.Collections;
using System.IO;

// Token: 0x02000C47 RID: 3143
internal abstract class spr\u23CA : sprᲾ
{
	// Token: 0x06006183 RID: 24963 RVA: 0x004DB4BC File Offset: 0x004DA4BC
	protected spr\u23CA()
	{
		this.ᜀ = new ArrayList();
		this.ᜁ = new ArrayList();
		this.ᜂ = new ArrayList();
	}

	// Token: 0x06006184 RID: 24964 RVA: 0x004DB4F0 File Offset: 0x004DA4F0
	protected override void ᜀ(BinaryReader A_0)
	{
		int num = 2;
		int num3;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				if (true)
				{
				}
				num2 = (int)A_0.ReadUInt16();
				goto IL_00AF;
			case 1:
				num2 = (int)A_0.ReadByte();
				goto IL_00AF;
			case 3:
				IL_01A3:
				A_0.BaseStream.Position -= 2L;
				this.ᜃ = A_0.ReadInt32();
				num = 11;
				continue;
			case 4:
				goto IL_00CD;
			case 5:
				goto IL_0155;
			case 6:
				goto IL_0155;
			case 7:
				num = 1;
				continue;
			case 8:
				this.ᜅ = true;
				num = 5;
				continue;
			case 9:
				if (!this.ᜅ)
				{
					num = 7;
					continue;
				}
				num = 0;
				continue;
			case 10:
				if (this.ᜃ == 65535)
				{
					num = 3;
					continue;
				}
				goto IL_010F;
			case 11:
				goto IL_010F;
			}
			if (sprῖ.ᜁ(A_0) == 65535)
			{
				num = 8;
				continue;
			}
			A_0.BaseStream.Position -= 2L;
			num = 6;
			continue;
			IL_00AF:
			num3 = num2;
			this.ᜀ.Add(num3);
			num = 4;
			continue;
			IL_010F:
			this.ᜄ = sprῖ.ᜁ(A_0);
			num = 9;
			continue;
			IL_0155:
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_01A3;
			default:
				if (false)
				{
				}
				this.ᜃ = sprῖ.ᜁ(A_0);
				num = 10;
				break;
			}
		}
		IL_00CD:
		byte[] array = A_0.ReadBytes(this.ᜅ ? (2 * num3) : num3);
		this.ᜁ.Add(array);
		this.ᜂ.Add(this.ᜀ(A_0, this.ᜄ));
	}

	// Token: 0x06006185 RID: 24965 RVA: 0x004DB6D8 File Offset: 0x004DA6D8
	protected override void ᜀ(BinaryWriter A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 9;
			for (;;)
			{
				int num2;
				switch (num)
				{
				case 0:
					if (this.ᜃ < 65535)
					{
						num = 4;
						continue;
					}
					A_0.Write(this.ᜃ);
					num = 12;
					continue;
				case 1:
					if (this.ᜅ)
					{
						num = 6;
						continue;
					}
					A_0.Write((byte)this.ᜃ);
					num = 8;
					continue;
				case 2:
					goto IL_01A9;
				case 3:
					if (num2 >= this.ᜀ.Count)
					{
						num = 11;
						continue;
					}
					goto IL_02E6;
				case 4:
					sprῖ.ᜀ(A_0, this.ᜃ);
					num = 13;
					continue;
				case 5:
					goto IL_0151;
				case 6:
					sprῖ.ᜀ(A_0, this.ᜃ);
					num = 5;
					continue;
				case 7:
				{
					try
					{
						num = 0;
						for (;;)
						{
							IL_0088:
							switch (num)
							{
							case 1:
								goto IL_0106;
							case 3:
								num = 1;
								continue;
							case 4:
							{
								IEnumerator enumerator;
								while (enumerator.MoveNext())
								{
									object obj = enumerator.Current;
									byte[] array = (byte[])obj;
									A_0.Write(array);
									switch ((1 == 1) ? 1 : 0)
									{
									case 0:
									case 2:
										break;
									default:
										if (false)
										{
										}
										num = 2;
										goto IL_0088;
									}
								}
								num = 3;
								continue;
							}
							}
							IL_00A5:
							num = 4;
							continue;
							goto IL_00A5;
						}
						IL_0106:
						goto IL_0183;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator;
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
									goto IL_0150;
								case 2:
									goto IL_014E;
								}
								break;
							}
						}
						IL_014E:
						IL_0150:;
					}
					goto IL_0151;
					IL_0183:
					if (true)
					{
					}
					IEnumerator enumerator2 = this.ᜂ.GetEnumerator();
					num = 15;
					continue;
				}
				case 8:
					goto IL_0151;
				case 10:
					goto IL_035E;
				case 11:
				{
					IEnumerator enumerator = this.ᜁ.GetEnumerator();
					num = 7;
					continue;
				}
				case 12:
					goto IL_0331;
				case 13:
					goto IL_0331;
				case 14:
					sprῖ.ᜀ(A_0, 65535);
					num = 2;
					continue;
				case 15:
					try
					{
						num = 0;
						for (;;)
						{
							switch (num)
							{
							case 1:
							{
								IEnumerator enumerator2;
								if (!enumerator2.MoveNext())
								{
									num = 2;
									continue;
								}
								object obj2 = enumerator2.Current;
								sprᲾ sprᲾ = obj2 as sprᲾ;
								sprᲾ.ᜉ(A_0);
								num = 3;
								continue;
							}
							case 2:
								num = 4;
								continue;
							case 4:
								goto IL_0298;
							}
							IL_0272:
							num = 1;
							continue;
							goto IL_0272;
						}
						IL_0298:
						return;
					}
					finally
					{
						for (;;)
						{
							IEnumerator enumerator2;
							IDisposable disposable2 = enumerator2 as IDisposable;
							num = 1;
							for (;;)
							{
								switch (num)
								{
								case 0:
									goto IL_02E3;
								case 1:
									if (disposable2 != null)
									{
										num = 2;
										continue;
									}
									goto IL_02E5;
								case 2:
									disposable2.Dispose();
									num = 0;
									continue;
								}
								break;
							}
						}
						IL_02E3:
						IL_02E5:;
					}
					goto IL_02E6;
				case 16:
					goto IL_035E;
				}
				if (this.ᜅ)
				{
					num = 14;
					continue;
				}
				goto IL_01A9;
				IL_0151:
				num2++;
				num = 16;
				continue;
				IL_01A9:
				num = 0;
				continue;
				IL_02E6:
				num = 1;
				continue;
				IL_0331:
				num2 = 0;
				num = 10;
				continue;
				IL_035E:
				num = 3;
			}
			return;
		}
		}
	}

	// Token: 0x06006186 RID: 24966
	protected abstract object ᜀ(BinaryReader A_0, int A_1);

	// Token: 0x040043F0 RID: 17392
	private new ArrayList ᜀ;

	// Token: 0x040043F1 RID: 17393
	private ArrayList ᜁ;

	// Token: 0x040043F2 RID: 17394
	private ArrayList ᜂ;

	// Token: 0x040043F3 RID: 17395
	private int ᜃ;

	// Token: 0x040043F4 RID: 17396
	private int ᜄ;

	// Token: 0x040043F5 RID: 17397
	private bool ᜅ;
}
