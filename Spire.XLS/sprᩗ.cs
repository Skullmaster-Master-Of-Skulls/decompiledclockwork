using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020004EC RID: 1260
internal sealed class spr\u1A57
{
	// Token: 0x06004D3D RID: 19773 RVA: 0x002F1A48 File Offset: 0x002F0A48
	private spr\u1A57()
	{
	}

	// Token: 0x06004D3E RID: 19774 RVA: 0x002F1A5C File Offset: 0x002F0A5C
	public static int ᜀ(object A_0, string[] A_1)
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
		spr\u1A57.ᜀ = 0;
		StringBuilder stringBuilder = new StringBuilder(8192);
		List<string> list = new List<string>(A_1);
		list.Sort();
		spr\u1A57.ᜀ(stringBuilder, A_0, list);
		return stringBuilder.ToString().GetHashCode();
	}

	// Token: 0x06004D3F RID: 19775 RVA: 0x002F1AC8 File Offset: 0x002F0AC8
	private static void ᜀ(StringBuilder A_0, object A_1, List<string> A_2)
	{
		int num = 19;
		switch (0)
		{
		default:
			for (;;)
			{
				spr\u1A57.ᜀ++;
				Type type = A_1.GetType();
				int num2 = 5;
				for (;;)
				{
					int num3;
					switch (num2)
					{
					case 0:
						try
						{
							for (;;)
							{
								PropertyInfo[] properties;
								object value = properties[num3].GetValue(A_1, new object[0]);
								num2 = 15;
								for (;;)
								{
									switch (num2)
									{
									case 0:
										A_0.Append(value.ToString());
										num2 = 7;
										continue;
									case 1:
										goto IL_0322;
									case 2:
										switch ((1 == 1) ? 1 : 0)
										{
										case 0:
										case 2:
											goto IL_0322;
										default:
											if (false)
											{
											}
											if (value is ICollection)
											{
												num2 = 13;
												continue;
											}
											num2 = 8;
											continue;
										}
										break;
									case 3:
									{
										Type type2 = value.GetType();
										num2 = 16;
										continue;
									}
									case 4:
										goto IL_01BB;
									case 5:
										spr\u1A57.ᜀ(A_0, value, A_2);
										num2 = 1;
										continue;
									case 6:
										goto IL_033F;
									case 7:
										goto IL_033F;
									case 8:
									{
										Type type2;
										if (!type2.IsPrimitive)
										{
											num2 = 5;
											continue;
										}
										A_0.Append(value.ToString());
										num2 = 9;
										continue;
									}
									case 9:
										goto IL_033F;
									case 10:
										num2 = 6;
										continue;
									case 11:
										goto IL_034B;
									case 12:
										goto IL_01BB;
									case 13:
									{
										IEnumerator enumerator = ((ICollection)value).GetEnumerator();
										enumerator.Reset();
										int num4 = 0;
										num2 = 4;
										continue;
									}
									case 14:
									{
										IEnumerator enumerator;
										if (!enumerator.MoveNext())
										{
											num2 = 10;
											continue;
										}
										spr\u1A57.ᜀ(A_0, enumerator.Current, A_2);
										int num4;
										num4++;
										num2 = 12;
										continue;
									}
									case 15:
										if (value != null)
										{
											num2 = 3;
											continue;
										}
										A_0.Append(RecordTableEnumerator.b("❈㹊⅌⍎", num));
										num2 = 17;
										continue;
									case 16:
										if (value is string)
										{
											num2 = 0;
											continue;
										}
										num2 = 2;
										continue;
									case 17:
										goto IL_033F;
									}
									break;
									IL_01BB:
									num2 = 14;
									continue;
									IL_033F:
									num2 = 11;
									continue;
									IL_0322:
									goto IL_033F;
								}
							}
							IL_034B:
							goto IL_0381;
						}
						catch (Exception)
						{
							goto IL_0381;
						}
						goto IL_0350;
					case 1:
					{
						PropertyInfo[] properties;
						if (properties.Length > 0)
						{
							num2 = 6;
							continue;
						}
						A_0.Append(A_1.ToString());
						num2 = 3;
						continue;
					}
					case 2:
						goto IL_008E;
					case 3:
						goto IL_00E2;
					case 4:
						num2 = 9;
						continue;
					case 5:
						if (!type.IsPrimitive)
						{
							num2 = 11;
							continue;
						}
						A_0.Append(A_1.ToString());
						num2 = 8;
						continue;
					case 6:
						if (true)
						{
						}
						num3 = 0;
						num2 = 13;
						continue;
					case 7:
						num2 = 12;
						continue;
					case 8:
						goto IL_013B;
					case 9:
					{
						PropertyInfo[] properties;
						if (A_2.BinarySearch(properties[num3].Name) < 0)
						{
							num2 = 0;
							continue;
						}
						goto IL_0381;
					}
					case 10:
					{
						PropertyInfo[] properties;
						if (num3 >= properties.Length)
						{
							num2 = 7;
							continue;
						}
						goto IL_0350;
					}
					case 11:
					{
						PropertyInfo[] properties = type.GetProperties();
						num2 = 1;
						continue;
					}
					case 12:
						goto IL_011D;
					case 13:
						goto IL_008E;
					case 14:
					{
						PropertyInfo[] properties;
						if (properties[num3].CanRead)
						{
							num2 = 4;
							continue;
						}
						goto IL_0381;
					}
					}
					break;
					IL_008E:
					num2 = 10;
					continue;
					IL_0350:
					num2 = 14;
					continue;
					IL_0381:
					num3++;
					num2 = 2;
				}
			}
			IL_00E2:
			IL_011D:
			IL_013B:
			spr\u1A57.ᜀ--;
			return;
		}
	}

	// Token: 0x06004D40 RID: 19776 RVA: 0x002F1EC4 File Offset: 0x002F0EC4
	// Note: this type is marked as 'beforefieldinit'.
	static spr\u1A57()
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
	}

	// Token: 0x04002320 RID: 8992
	private static int ᜀ;
}
