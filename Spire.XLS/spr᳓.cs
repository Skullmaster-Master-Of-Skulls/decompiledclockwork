using System;
using System.Collections.Generic;
using System.IO;
using Spire.Xls.Core;
using Spire.Xls.Core.Parser.Biff_Records;
using Spire.Xls.Core.Parser.Biff_Records.Formula;
using Spire.Xls.Core.Spreadsheet.Collections;

// Token: 0x020003A0 RID: 928
internal sealed class spr\u1CD3
{
	// Token: 0x06003870 RID: 14448 RVA: 0x001F7F14 File Offset: 0x001F6F14
	public static int[] ᜀ(int[] A_0)
	{
		int num = 3;
		for (;;)
		{
			int[] array;
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				goto IL_0093;
			case 1:
				goto IL_0057;
			case 2:
				goto IL_0093;
			case 4:
				return array;
			case 5:
				if (num2 >= num3)
				{
					num = 4;
					continue;
				}
				array[num2] = A_0[num2];
				num2++;
				num = 2;
				continue;
			}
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
				if (A_0 == null)
				{
					num = 1;
					continue;
				}
				break;
			}
			num3 = A_0.Length;
			array = new int[num3];
			num2 = 0;
			num = 0;
			continue;
			IL_0093:
			num = 5;
		}
		IL_0057:
		return null;
	}

	// Token: 0x06003871 RID: 14449 RVA: 0x001F7FD4 File Offset: 0x001F6FD4
	[CLSCompliant(false)]
	public static ushort[] ᜀ(ushort[] A_0)
	{
		int num = 0;
		for (;;)
		{
			int num2;
			int num3;
			ushort[] array;
			switch (num)
			{
			case 1:
				if (num2 >= num3)
				{
					num = 2;
					continue;
				}
				array[num2] = A_0[num2];
				num2++;
				num = 4;
				continue;
			case 2:
				return array;
			case 3:
				goto IL_0057;
			case 4:
				goto IL_0093;
			case 5:
				goto IL_0093;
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
				if (true)
				{
				}
				if (A_0 == null)
				{
					num = 3;
					continue;
				}
				break;
			}
			num3 = A_0.Length;
			array = new ushort[num3];
			num2 = 0;
			num = 5;
			continue;
			IL_0093:
			num = 1;
		}
		IL_0057:
		return null;
	}

	// Token: 0x06003872 RID: 14450 RVA: 0x001F8094 File Offset: 0x001F7094
	public static string[] ᜀ(string[] A_0)
	{
		int num = 0;
		for (;;)
		{
			string[] array;
			int num2;
			int num3;
			switch (num)
			{
			case 1:
				goto IL_0088;
			case 2:
				goto IL_004F;
			case 3:
				return array;
			case 4:
				if (true)
				{
				}
				if (num2 >= num3)
				{
					num = 3;
					continue;
				}
				array[num2] = A_0[num2];
				num2++;
				num = 5;
				continue;
			case 5:
				goto IL_0088;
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
				if (A_0 == null)
				{
					num = 2;
					continue;
				}
				break;
			}
			num3 = A_0.Length;
			array = new string[num3];
			num2 = 0;
			num = 1;
			continue;
			IL_0088:
			num = 4;
		}
		IL_004F:
		return null;
	}

	// Token: 0x06003873 RID: 14451 RVA: 0x001F8150 File Offset: 0x001F7150
	public static object[] ᜀ(object[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				int num2;
				int num3;
				object obj;
				object[] array;
				switch (num)
				{
				case 0:
				{
					if (num2 >= num3)
					{
						num = 7;
						continue;
					}
					obj = A_0[num2];
					ICloneable cloneable = obj as ICloneable;
					num = 6;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						break;
					default:
					{
						if (true)
						{
						}
						if (false)
						{
						}
						ICloneable cloneable;
						obj = cloneable.Clone();
						break;
					}
					}
					num = 3;
					continue;
				case 2:
					goto IL_0095;
				case 3:
					goto IL_0052;
				case 4:
					goto IL_0095;
				case 5:
					goto IL_0050;
				case 6:
				{
					ICloneable cloneable;
					if (cloneable != null)
					{
						num = 1;
						continue;
					}
					goto IL_0052;
				}
				case 7:
					return array;
				}
				if (A_0 == null)
				{
					num = 5;
					continue;
				}
				num3 = A_0.Length;
				array = new object[num3];
				num2 = 0;
				num = 4;
				continue;
				IL_0052:
				array[num2] = obj;
				num2++;
				num = 2;
				continue;
				IL_0095:
				num = 0;
			}
			IL_0050:
			return null;
		}
		}
	}

	// Token: 0x06003874 RID: 14452 RVA: 0x001F826C File Offset: 0x001F726C
	public static List<ᜀ> ᜀ<ᜀ>(List<ᜀ> A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 8;
			for (;;)
			{
				int num2;
				int count;
				ᜀ ᜀ;
				List<ᜀ> list;
				switch (num)
				{
				case 0:
					goto IL_0099;
				case 1:
					num = 6;
					continue;
				case 2:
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
						ICloneable cloneable;
						if (cloneable != null)
						{
							num = 5;
							continue;
						}
						break;
					}
					}
					num = 1;
					continue;
				case 3:
					if (true)
					{
					}
					goto IL_0099;
				case 4:
				{
					if (num2 >= count)
					{
						num = 9;
						continue;
					}
					ICloneable cloneable = A_0[num2] as ICloneable;
					num = 2;
					continue;
				}
				case 5:
				{
					ICloneable cloneable;
					ᜀ = (ᜀ)((object)cloneable.Clone());
					goto IL_00C3;
				}
				case 6:
					ᜀ = A_0[num2];
					goto IL_00C3;
				case 7:
					goto IL_0054;
				case 9:
					return list;
				}
				if (A_0 == null)
				{
					num = 7;
					continue;
				}
				count = A_0.Count;
				list = new List<ᜀ>(count);
				num2 = 0;
				num = 0;
				continue;
				IL_0099:
				num = 4;
				continue;
				IL_00C3:
				ᜀ ᜀ2 = ᜀ;
				list.Add(ᜀ2);
				num2++;
				num = 3;
			}
			IL_0054:
			return null;
		}
		}
	}

	// Token: 0x06003875 RID: 14453 RVA: 0x001F83B4 File Offset: 0x001F73B4
	public static object ᜀ(ICloneable A_0)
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
			if (A_0 != null)
			{
				return A_0.Clone();
			}
			break;
		}
		return null;
	}

	// Token: 0x06003876 RID: 14454 RVA: 0x001F83FC File Offset: 0x001F73FC
	public static List<BiffRecordRaw> ᜀ(List<BiffRecordRaw> A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			for (;;)
			{
				if (true)
				{
				}
				int num2;
				int count;
				List<BiffRecordRaw> list;
				switch (num)
				{
				case 0:
					goto IL_00B9;
				case 1:
					goto IL_00B9;
				case 2:
				{
					if (num2 >= count)
					{
						goto IL_00C9;
					}
					ICloneable cloneable = A_0[num2];
					list.Add((BiffRecordRaw)spr\u1CD3.ᜀ(cloneable));
					num2++;
					num = 1;
					continue;
				}
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C9;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 4:
					goto IL_0072;
				case 5:
					return list;
				}
				if (A_0 == null)
				{
					num = 4;
					continue;
				}
				count = A_0.Count;
				list = new List<BiffRecordRaw>(count);
				num2 = 0;
				num = 0;
				continue;
				IL_00B9:
				num = 2;
				continue;
				IL_00C9:
				num = 5;
			}
			IL_0072:
			return null;
		}
		}
	}

	// Token: 0x06003877 RID: 14455 RVA: 0x001F84E4 File Offset: 0x001F74E4
	public static List<spr\u223A> ᜀ(List<spr\u223A> A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 3;
			for (;;)
			{
				List<spr\u223A> list;
				int num2;
				int count;
				switch (num)
				{
				case 0:
					goto IL_00B4;
				case 1:
					return list;
				case 2:
					goto IL_00B4;
				case 3:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00C4;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 4:
					goto IL_006A;
				case 5:
				{
					if (num2 >= count)
					{
						goto IL_00C4;
					}
					spr\u223A spr_u223A = A_0[num2].ᜍ();
					list.Add(spr_u223A);
					num2++;
					num = 0;
					continue;
				}
				}
				if (A_0 == null)
				{
					num = 4;
					continue;
				}
				if (true)
				{
				}
				count = A_0.Count;
				list = new List<spr\u223A>(count);
				num2 = 0;
				num = 2;
				continue;
				IL_00B4:
				num = 5;
				continue;
				IL_00C4:
				num = 1;
			}
			IL_006A:
			return null;
		}
		}
	}

	// Token: 0x06003878 RID: 14456 RVA: 0x001F85C4 File Offset: 0x001F75C4
	public static SortedList<int, int> ᜀ(SortedList<int, int> A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			for (;;)
			{
				if (true)
				{
				}
				int num2;
				int count;
				SortedList<int, int> sortedList;
				IList<int> keys;
				IList<int> values;
				switch (num)
				{
				case 0:
					goto IL_00CA;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00DB;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				case 2:
					if (num2 >= count)
					{
						goto IL_00DB;
					}
					sortedList.Add(keys[num2], values[num2]);
					num2++;
					num = 0;
					continue;
				case 3:
					return sortedList;
				case 4:
					goto IL_0072;
				case 5:
					goto IL_00CA;
				}
				if (A_0 == null)
				{
					num = 4;
					continue;
				}
				count = A_0.Count;
				sortedList = new SortedList<int, int>(count);
				keys = A_0.Keys;
				values = A_0.Values;
				num2 = 0;
				num = 5;
				continue;
				IL_00CA:
				num = 2;
				continue;
				IL_00DB:
				num = 3;
			}
			IL_0072:
			return null;
		}
		}
	}

	// Token: 0x06003879 RID: 14457 RVA: 0x001F86BC File Offset: 0x001F76BC
	public static SortedList<ᜀ, ᜁ> ᜀ<ᜀ, ᜁ>(SortedList<ᜀ, ᜁ> A_0) where ᜀ : IComparable
	{
		int num = 3;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				IEnumerator<KeyValuePair<ᜀ, ᜁ>> enumerator;
				SortedList<ᜀ, ᜁ> sortedList;
				switch (num2)
				{
				case 0:
					if (true)
					{
					}
					try
					{
						num2 = 5;
						for (;;)
						{
							ICloneable cloneable;
							ᜁ ᜁ;
							ᜀ ᜀ;
							switch (num2)
							{
							case 0:
								goto IL_00C1;
							case 1:
								goto IL_0192;
							case 2:
								goto IL_00E1;
							case 4:
								num2 = 1;
								continue;
							case 6:
								ᜁ = (ᜁ)((object)cloneable.Clone());
								num2 = 10;
								continue;
							case 7:
								if (cloneable != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_00FB;
							case 8:
								ᜀ = (ᜀ)((object)cloneable.Clone());
								num2 = 0;
								continue;
							case 9:
								switch ((1 == 1) ? 1 : 0)
								{
								case 0:
								case 2:
									goto IL_00E1;
								default:
									if (false)
									{
									}
									if (cloneable != null)
									{
										num2 = 8;
										continue;
									}
									goto IL_00C1;
								}
								break;
							case 10:
								goto IL_00FB;
							}
							goto IL_0087;
							IL_00E1:
							if (!enumerator.MoveNext())
							{
								num2 = 4;
								continue;
							}
							KeyValuePair<ᜀ, ᜁ> keyValuePair = enumerator.Current;
							ᜁ = keyValuePair.Value;
							cloneable = ᜁ as ICloneable;
							num2 = 7;
							continue;
							IL_00C1:
							sortedList.Add(ᜀ, ᜁ);
							num2 = 3;
							continue;
							IL_00D5:
							num2 = 2;
							continue;
							IL_0087:
							goto IL_00D5;
							IL_00FB:
							ᜀ = keyValuePair.Key;
							cloneable = ᜀ as ICloneable;
							num2 = 9;
						}
						IL_0192:
						return sortedList;
					}
					finally
					{
						num2 = 1;
						for (;;)
						{
							switch (num2)
							{
							case 0:
								goto IL_01D4;
							case 2:
								enumerator.Dispose();
								num2 = 0;
								continue;
							}
							if (enumerator == null)
							{
								break;
							}
							num2 = 2;
						}
						IL_01D4:;
					}
					goto IL_01D7;
				case 2:
					goto IL_0044;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				IL_01D7:
				int count = A_0.Count;
				sortedList = new SortedList<ᜀ, ᜁ>(count);
				enumerator = A_0.GetEnumerator();
				num2 = 0;
			}
			IL_0044:
			throw new ArgumentNullException(RecordTableEnumerator.b("唸刺丼䬾", num));
		}
		}
	}

	// Token: 0x0600387A RID: 14458 RVA: 0x001F890C File Offset: 0x001F790C
	public static List<ᜀ> ᜀ<ᜀ>(IList<ᜀ> A_0, object A_1)
	{
		switch (0)
		{
		default:
		{
			if (true)
			{
			}
			int num = 5;
			for (;;)
			{
				int num2;
				int count;
				List<ᜀ> list;
				switch (num)
				{
				case 0:
					goto IL_00C7;
				case 1:
				{
					if (num2 >= count)
					{
						goto IL_00D7;
					}
					ICloneParent cloneParent = (ICloneParent)((object)A_0[num2]);
					list.Add((ᜀ)((object)spr\u1CD3.ᜀ(cloneParent, A_1)));
					num2++;
					num = 4;
					continue;
				}
				case 2:
					goto IL_0072;
				case 3:
					return list;
				case 4:
					goto IL_00C7;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_00D7;
					default:
						if (false)
						{
						}
						break;
					}
					break;
				}
				if (A_0 == null)
				{
					num = 2;
					continue;
				}
				count = A_0.Count;
				list = new List<ᜀ>(count);
				num2 = 0;
				num = 0;
				continue;
				IL_00C7:
				num = 1;
				continue;
				IL_00D7:
				num = 3;
			}
			IL_0072:
			return null;
		}
		}
	}

	// Token: 0x0600387B RID: 14459 RVA: 0x001F8A00 File Offset: 0x001F7A00
	public static object ᜀ(ICloneParent A_0, object A_1)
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
			if (A_0 != null)
			{
				return A_0.Clone(A_1);
			}
			break;
		}
		return null;
	}

	// Token: 0x0600387C RID: 14460 RVA: 0x001F8A4C File Offset: 0x001F7A4C
	[CLSCompliant(false)]
	public static object ᜀ(spr\u1D3B A_0, spr\u1D3B A_1)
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
			if (A_0 != null)
			{
				return A_0.ᜁ(A_1);
			}
			break;
		}
		return null;
	}

	// Token: 0x0600387D RID: 14461 RVA: 0x001F8A98 File Offset: 0x001F7A98
	public static byte[] ᜀ(byte[] A_0)
	{
		int num = 3;
		for (;;)
		{
			byte[] array;
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				goto IL_0057;
			case 1:
				return array;
			case 2:
				goto IL_0093;
			case 4:
				if (num2 >= num3)
				{
					num = 1;
					continue;
				}
				array[num2] = A_0[num2];
				num2++;
				num = 2;
				continue;
			case 5:
				goto IL_0093;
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
				if (true)
				{
				}
				if (A_0 == null)
				{
					num = 0;
					continue;
				}
				break;
			}
			num3 = A_0.Length;
			array = new byte[num3];
			num2 = 0;
			num = 5;
			continue;
			IL_0093:
			num = 4;
		}
		IL_0057:
		return null;
	}

	// Token: 0x0600387E RID: 14462 RVA: 0x001F8B58 File Offset: 0x001F7B58
	public static Ptg[] ᜀ(Ptg[] A_0)
	{
		int num = 5;
		for (;;)
		{
			int num2;
			int num3;
			Ptg[] array;
			switch (num)
			{
			case 0:
				goto IL_009D;
			case 1:
				if (num2 >= num3)
				{
					num = 4;
					continue;
				}
				if (true)
				{
				}
				array[num2] = (Ptg)((ICloneable)A_0[num2]).Clone();
				num2++;
				num = 2;
				continue;
			case 2:
				goto IL_009D;
			case 3:
				goto IL_004F;
			case 4:
				return array;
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
				if (A_0 == null)
				{
					num = 3;
					continue;
				}
				break;
			}
			num3 = A_0.Length;
			array = new Ptg[num3];
			num2 = 0;
			num = 0;
			continue;
			IL_009D:
			num = 1;
		}
		IL_004F:
		return null;
	}

	// Token: 0x0600387F RID: 14463 RVA: 0x001F8C20 File Offset: 0x001F7C20
	[CLSCompliant(false)]
	public static spr\u216E[] ᜀ(spr\u216E[] A_0)
	{
		int num = 2;
		spr\u216E[] array;
		for (;;)
		{
			int num2;
			int num3;
			switch (num)
			{
			case 0:
				if (num2 >= num3)
				{
					num = 4;
					continue;
				}
				goto IL_003D;
			case 1:
				goto IL_007E;
			case 2:
				if (true)
				{
				}
				break;
			case 3:
				goto IL_007E;
			case 4:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003D;
				default:
					goto IL_00AA;
				}
				break;
			case 5:
				goto IL_003B;
			}
			if (A_0 == null)
			{
				num = 5;
				continue;
			}
			num3 = A_0.Length;
			array = new spr\u216E[num3];
			num2 = 0;
			num = 1;
			continue;
			IL_003D:
			array[num2] = (spr\u216E)spr\u1CD3.ᜀ(A_0[num2]);
			num2++;
			num = 3;
			continue;
			IL_007E:
			num = 0;
		}
		IL_003B:
		return null;
		IL_00AA:
		if (false)
		{
		}
		return array;
	}

	// Token: 0x06003880 RID: 14464 RVA: 0x001F8CE0 File Offset: 0x001F7CE0
	public static Dictionary<ᜀ, ᜁ> ᜀ<ᜀ, ᜁ>(Dictionary<ᜀ, ᜁ> A_0)
	{
		int num = 19;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				Dictionary<ᜀ, ᜁ>.Enumerator enumerator;
				Dictionary<ᜀ, ᜁ> dictionary;
				switch (num2)
				{
				case 0:
					goto IL_0044;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D5;
					}
					if (true)
					{
					}
					if (false)
					{
					}
					try
					{
						num2 = 5;
						for (;;)
						{
							ICloneable cloneable;
							ᜁ ᜁ;
							KeyValuePair<ᜀ, ᜁ> keyValuePair;
							ᜀ ᜀ;
							switch (num2)
							{
							case 0:
								if (cloneable != null)
								{
									num2 = 4;
									continue;
								}
								goto IL_00F5;
							case 1:
								goto IL_00F5;
							case 2:
								goto IL_0170;
							case 3:
								num2 = 2;
								continue;
							case 4:
								ᜁ = (ᜁ)((object)cloneable.Clone());
								num2 = 1;
								continue;
							case 7:
								goto IL_00BE;
							case 8:
								if (!enumerator.MoveNext())
								{
									num2 = 3;
									continue;
								}
								keyValuePair = enumerator.Current;
								ᜁ = keyValuePair.Value;
								cloneable = ᜁ as ICloneable;
								num2 = 0;
								continue;
							case 9:
								if (cloneable != null)
								{
									num2 = 10;
									continue;
								}
								goto IL_00BE;
							case 10:
								ᜀ = (ᜀ)((object)cloneable.Clone());
								num2 = 7;
								continue;
							}
							goto IL_0087;
							IL_00BE:
							dictionary.Add(ᜀ, ᜁ);
							num2 = 6;
							continue;
							IL_00D2:
							num2 = 8;
							continue;
							IL_0087:
							goto IL_00D2;
							IL_00F5:
							ᜀ = keyValuePair.Key;
							cloneable = ᜀ as ICloneable;
							num2 = 9;
						}
						IL_0170:
						return dictionary;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0180;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				IL_0180:
				int count = A_0.Count;
				dictionary = new Dictionary<ᜀ, ᜁ>(count);
				enumerator = A_0.GetEnumerator();
				num2 = 2;
			}
			IL_0044:
			IL_01D5:
			throw new ArgumentNullException(RecordTableEnumerator.b("ⅈ⩊㹌❎", num));
		}
		}
	}

	// Token: 0x06003881 RID: 14465 RVA: 0x001F8EF4 File Offset: 0x001F7EF4
	public static Dictionary<spr\u223A, int> ᜀ(Dictionary<spr\u223A, int> A_0)
	{
		int num = 14;
		switch (0)
		{
		default:
		{
			int num2 = 1;
			for (;;)
			{
				Dictionary<spr\u223A, int>.Enumerator enumerator;
				Dictionary<spr\u223A, int> dictionary;
				switch (num2)
				{
				case 0:
					goto IL_004C;
				case 2:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0121;
					default:
						if (false)
						{
						}
						try
						{
							num2 = 4;
							for (;;)
							{
								switch (num2)
								{
								case 0:
									num2 = 3;
									continue;
								case 1:
								{
									if (!enumerator.MoveNext())
									{
										num2 = 0;
										continue;
									}
									KeyValuePair<spr\u223A, int> keyValuePair = enumerator.Current;
									spr\u223A spr_u223A = keyValuePair.Key.ᜍ();
									dictionary.Add(spr_u223A, keyValuePair.Value);
									num2 = 2;
									continue;
								}
								case 3:
									goto IL_00CD;
								}
								IL_00A7:
								num2 = 1;
								continue;
								goto IL_00A7;
							}
							IL_00CD:
							return dictionary;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_00DD;
					}
					break;
				}
				if (A_0 == null)
				{
					if (true)
					{
					}
					num2 = 0;
					continue;
				}
				IL_00DD:
				dictionary = new Dictionary<spr\u223A, int>();
				enumerator = A_0.GetEnumerator();
				num2 = 2;
			}
			IL_004C:
			IL_0121:
			throw new ArgumentNullException(RecordTableEnumerator.b("ⱃ❅㭇≉", num));
		}
		}
	}

	// Token: 0x06003882 RID: 14466 RVA: 0x001F9048 File Offset: 0x001F8048
	public static Dictionary<object, int> ᜀ(Dictionary<object, int> A_0)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 2;
			Dictionary<object, int> dictionary;
			for (;;)
			{
				Dictionary<object, int>.Enumerator enumerator;
				switch (num2)
				{
				case 0:
					goto IL_0044;
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_015A;
					}
					if (false)
					{
					}
					try
					{
						num2 = 2;
						for (;;)
						{
							object obj;
							KeyValuePair<object, int> keyValuePair;
							switch (num2)
							{
							case 0:
								goto IL_00C8;
							case 1:
							{
								spr\u223A spr_u223A;
								obj = spr_u223A.ᜐ();
								num2 = 0;
								continue;
							}
							case 3:
							{
								spr\u223A spr_u223A;
								if (spr_u223A != null)
								{
									num2 = 1;
									continue;
								}
								goto IL_00C8;
							}
							case 4:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 6;
									continue;
								}
								keyValuePair = enumerator.Current;
								obj = keyValuePair.Key;
								spr\u223A spr_u223A = obj as spr\u223A;
								num2 = 3;
								continue;
							}
							case 5:
								goto IL_0105;
							case 6:
								num2 = 5;
								continue;
							}
							IL_00AB:
							num2 = 4;
							continue;
							goto IL_00AB;
							IL_00C8:
							dictionary.Add(obj, keyValuePair.Value);
							num2 = 7;
						}
						IL_0105:
						goto IL_016E;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_0115;
				}
				if (A_0 == null)
				{
					num2 = 0;
					continue;
				}
				IL_0115:
				dictionary = new Dictionary<object, int>();
				enumerator = A_0.GetEnumerator();
				num2 = 1;
			}
			IL_0044:
			IL_015A:
			throw new ArgumentNullException(RecordTableEnumerator.b("吻弽㌿⩁", num));
			IL_016E:
			if (true)
			{
			}
			return dictionary;
		}
		}
	}

	// Token: 0x06003883 RID: 14467 RVA: 0x001F91DC File Offset: 0x001F81DC
	public static Dictionary<int, int> ᜀ(Dictionary<int, int> A_0)
	{
		int num = 17;
		int num2 = 2;
		for (;;)
		{
			if (true)
			{
			}
			Dictionary<int, int>.Enumerator enumerator;
			Dictionary<int, int> dictionary;
			switch (num2)
			{
			case 0:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00BF;
				default:
					goto IL_00F2;
				}
				break;
			case 1:
				try
				{
					num2 = 3;
					for (;;)
					{
						switch (num2)
						{
						case 0:
							num2 = 1;
							continue;
						case 1:
							goto IL_00AF;
						case 2:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 0;
								continue;
							}
							KeyValuePair<int, int> keyValuePair = enumerator.Current;
							dictionary.Add(keyValuePair.Key, keyValuePair.Value);
							num2 = 4;
							continue;
						}
						}
						IL_008C:
						num2 = 2;
						continue;
						goto IL_008C;
					}
					IL_00AF:
					return dictionary;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_00BF;
			}
			if (A_0 == null)
			{
				num2 = 0;
				continue;
			}
			IL_00BF:
			dictionary = new Dictionary<int, int>();
			enumerator = A_0.GetEnumerator();
			num2 = 1;
		}
		IL_00F2:
		if (false)
		{
		}
		throw new ArgumentNullException(RecordTableEnumerator.b("⽆⡈㡊╌", num));
	}

	// Token: 0x06003884 RID: 14468 RVA: 0x001F9310 File Offset: 0x001F8310
	public static Dictionary<ᜀ, ᜁ> ᜀ<ᜀ, ᜁ>(Dictionary<ᜀ, ᜁ> A_0, object A_1)
	{
		int num = 6;
		switch (0)
		{
		default:
		{
			int num2 = 0;
			for (;;)
			{
				Dictionary<ᜀ, ᜁ>.Enumerator enumerator;
				Dictionary<ᜀ, ᜁ> dictionary;
				switch (num2)
				{
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_01D7;
					default:
						if (false)
						{
						}
						try
						{
							num2 = 7;
							for (;;)
							{
								ICloneParent cloneParent;
								ᜁ ᜁ;
								ᜀ ᜀ;
								KeyValuePair<ᜀ, ᜁ> keyValuePair;
								switch (num2)
								{
								case 0:
									goto IL_00BE;
								case 1:
									goto IL_00F5;
								case 2:
									ᜁ = (ᜁ)((object)cloneParent.Clone(A_1));
									num2 = 1;
									continue;
								case 3:
									ᜀ = (ᜀ)((object)cloneParent.Clone(A_1));
									num2 = 0;
									continue;
								case 4:
									goto IL_0172;
								case 5:
									num2 = 4;
									continue;
								case 6:
									if (cloneParent != null)
									{
										num2 = 3;
										continue;
									}
									goto IL_00BE;
								case 8:
									if (!enumerator.MoveNext())
									{
										num2 = 5;
										continue;
									}
									keyValuePair = enumerator.Current;
									ᜁ = keyValuePair.Value;
									cloneParent = ᜁ as ICloneParent;
									num2 = 10;
									continue;
								case 10:
									if (cloneParent != null)
									{
										num2 = 2;
										continue;
									}
									goto IL_00F5;
								}
								goto IL_0087;
								IL_00BE:
								dictionary.Add(ᜀ, ᜁ);
								num2 = 9;
								continue;
								IL_00D2:
								num2 = 8;
								continue;
								IL_0087:
								goto IL_00D2;
								IL_00F5:
								ᜀ = keyValuePair.Key;
								cloneParent = ᜀ as ICloneParent;
								num2 = 6;
							}
							IL_0172:
							return dictionary;
						}
						finally
						{
							((IDisposable)enumerator).Dispose();
						}
						goto IL_0182;
					}
					break;
				case 2:
					goto IL_0044;
				}
				if (A_0 == null)
				{
					num2 = 2;
					continue;
				}
				IL_0182:
				int count = A_0.Count;
				dictionary = new Dictionary<ᜀ, ᜁ>(count);
				enumerator = A_0.GetEnumerator();
				if (true)
				{
				}
				num2 = 1;
			}
			IL_0044:
			IL_01D7:
			throw new ArgumentNullException(RecordTableEnumerator.b("吻弽㌿⩁", num));
		}
		}
	}

	// Token: 0x06003885 RID: 14469 RVA: 0x001F9528 File Offset: 0x001F8528
	public static Stream ᜀ(Stream A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 1;
			MemoryStream memoryStream;
			long position;
			for (;;)
			{
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_00EA;
				default:
				{
					if (false)
					{
					}
					byte[] array;
					switch (num)
					{
					case 0:
					{
						if (true)
						{
						}
						int num2;
						if ((num2 = A_0.Read(array, 0, 32768)) == 0)
						{
							num = 4;
							continue;
						}
						memoryStream.Write(array, 0, num2);
						num = 3;
						continue;
					}
					case 2:
						goto IL_00AD;
					case 3:
						goto IL_00AD;
					case 4:
						goto IL_00E8;
					case 5:
						goto IL_0060;
					}
					if (A_0 == null)
					{
						num = 5;
						break;
					}
					position = A_0.Position;
					memoryStream = new MemoryStream((int)A_0.Length);
					A_0.Position = 0L;
					array = new byte[32768];
					num = 2;
					break;
					IL_00AD:
					num = 0;
					break;
				}
				}
			}
			IL_0060:
			return null;
			IL_00E8:
			IL_00EA:
			A_0.Position = position;
			memoryStream.Position = position;
			return memoryStream;
		}
		}
	}

	// Token: 0x06003886 RID: 14470 RVA: 0x001F9630 File Offset: 0x001F8630
	public static bool[] ᜀ(bool[] A_0)
	{
		bool[] array;
		for (;;)
		{
			array = null;
			int num = 2;
			for (;;)
			{
				if (true)
				{
				}
				switch (num)
				{
				case 0:
				{
					int num2;
					Buffer.BlockCopy(A_0, 0, array, 0, num2);
					num = 4;
					continue;
				}
				case 1:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						return array;
					default:
					{
						if (false)
						{
						}
						int num2 = A_0.Length;
						array = new bool[num2];
						num = 3;
						continue;
					}
					}
					break;
				case 2:
					if (A_0 != null)
					{
						num = 1;
						continue;
					}
					return array;
				case 3:
				{
					int num2;
					if (num2 > 0)
					{
						num = 0;
						continue;
					}
					return array;
				}
				case 4:
					return array;
				}
				break;
			}
		}
		return array;
	}
}
