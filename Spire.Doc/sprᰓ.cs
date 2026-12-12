using System;
using System.Collections.Generic;
using System.IO;
using Spire.CompoundFile.Doc;

// Token: 0x0200033B RID: 827
internal sealed class sprᰓ
{
	// Token: 0x06002C2C RID: 11308 RVA: 0x002ABD54 File Offset: 0x002AAD54
	public static int[] ᜀ(int[] A_0)
	{
		int num = 3;
		for (;;)
		{
			int num2;
			int num3;
			int[] array;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					if (num2 >= num3)
					{
						num = 5;
						continue;
					}
					array[num2] = A_0[num2];
					num2++;
					num = 4;
					continue;
				case 1:
					goto IL_0093;
				case 2:
					goto IL_0061;
				case 4:
					goto IL_0093;
				case 5:
					return array;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num = 2;
					continue;
				}
				break;
				IL_0093:
				num = 0;
				continue;
			}
			num3 = A_0.Length;
			array = new int[num3];
			num2 = 0;
			num = 1;
		}
		IL_0061:
		return null;
	}

	// Token: 0x06002C2D RID: 11309 RVA: 0x002ABE14 File Offset: 0x002AAE14
	public static ushort[] ᜀ(ushort[] A_0)
	{
		int num = 2;
		for (;;)
		{
			int num2;
			int num3;
			ushort[] array;
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				break;
			default:
				if (false)
				{
				}
				switch (num)
				{
				case 0:
					goto IL_0093;
				case 1:
					if (num2 >= num3)
					{
						num = 3;
						continue;
					}
					array[num2] = A_0[num2];
					num2++;
					num = 0;
					continue;
				case 3:
					return array;
				case 4:
					goto IL_0057;
				case 5:
					goto IL_0093;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num = 4;
					continue;
				}
				break;
				IL_0093:
				num = 1;
				continue;
			}
			num3 = A_0.Length;
			array = new ushort[num3];
			num2 = 0;
			num = 5;
		}
		IL_0057:
		return null;
	}

	// Token: 0x06002C2E RID: 11310 RVA: 0x002ABED4 File Offset: 0x002AAED4
	public static string[] ᜀ(string[] A_0)
	{
		string[] array;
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
			int num = 5;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					goto IL_0088;
				case 1:
					goto IL_004F;
				case 2:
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
					num = 0;
					continue;
				case 3:
					goto IL_00A4;
				case 4:
					goto IL_0088;
				}
				if (A_0 == null)
				{
					num = 1;
					continue;
				}
				num3 = A_0.Length;
				array = new string[num3];
				num2 = 0;
				num = 4;
				continue;
				IL_0088:
				num = 2;
			}
			IL_004F:
			return null;
			IL_00A4:
			break;
		}
		}
		return array;
	}

	// Token: 0x06002C2F RID: 11311 RVA: 0x002ABF88 File Offset: 0x002AAF88
	public static object[] ᜀ(object[] A_0)
	{
		switch (0)
		{
		default:
		{
			int num = 4;
			for (;;)
			{
				object[] array;
				int num2;
				int num3;
				object obj;
				switch (num)
				{
				case 0:
					if (true)
					{
					}
					goto IL_00B4;
				case 1:
					return array;
				case 2:
				{
					if (num2 >= num3)
					{
						num = 1;
						continue;
					}
					obj = A_0[num2];
					ICloneable cloneable = obj as ICloneable;
					num = 7;
					continue;
				}
				case 3:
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
						break;
					}
					ICloneable cloneable;
					obj = cloneable.Clone();
					num = 8;
					continue;
				}
				case 5:
					goto IL_0053;
				case 6:
					goto IL_00B4;
				case 7:
				{
					ICloneable cloneable;
					if (cloneable != null)
					{
						num = 3;
						continue;
					}
					goto IL_0055;
				}
				case 8:
					goto IL_0055;
				}
				if (A_0 == null)
				{
					num = 5;
					continue;
				}
				num3 = A_0.Length;
				array = new object[num3];
				num2 = 0;
				num = 0;
				continue;
				IL_0055:
				array[num2] = obj;
				num2++;
				num = 6;
				continue;
				IL_00B4:
				num = 2;
			}
			IL_0053:
			return null;
		}
		}
	}

	// Token: 0x06002C30 RID: 11312 RVA: 0x002AC0A4 File Offset: 0x002AB0A4
	public static object ᜀ(ICloneable A_0)
	{
		if (A_0 == null)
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
				if (true)
				{
				}
				return null;
			}
		}
		return A_0.Clone();
	}

	// Token: 0x06002C31 RID: 11313 RVA: 0x002AC0EC File Offset: 0x002AB0EC
	public static SortedList<int, int> ᜀ(SortedList<int, int> A_0)
	{
		for (;;)
		{
			IL_0000:
			switch (0)
			{
			default:
			{
				int num = 4;
				for (;;)
				{
					SortedList<int, int> sortedList;
					int num2;
					int count;
					IList<int> keys;
					IList<int> values;
					switch (num)
					{
					case 0:
						return sortedList;
					case 1:
						goto IL_00CA;
					case 2:
						if (num2 >= count)
						{
							num = 0;
							continue;
						}
						sortedList.Add(keys[num2], values[num2]);
						num2++;
						num = 3;
						continue;
					case 3:
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_0000;
						default:
							if (false)
							{
							}
							goto IL_00CA;
						}
						break;
					case 5:
						goto IL_004E;
					}
					if (A_0 == null)
					{
						num = 5;
						continue;
					}
					count = A_0.Count;
					sortedList = new SortedList<int, int>(count);
					keys = A_0.Keys;
					values = A_0.Values;
					num2 = 0;
					num = 1;
					continue;
					IL_00CA:
					num = 2;
				}
				break;
			}
			}
		}
		IL_004E:
		if (true)
		{
		}
		return null;
	}

	// Token: 0x06002C32 RID: 11314 RVA: 0x002AC1E8 File Offset: 0x002AB1E8
	public static byte[] ᜀ(byte[] A_0)
	{
		byte[] array;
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
			int num = 5;
			for (;;)
			{
				int num2;
				int num3;
				switch (num)
				{
				case 0:
					goto IL_0090;
				case 1:
					goto IL_00A4;
				case 2:
					goto IL_0057;
				case 3:
					goto IL_0090;
				case 4:
					if (num2 >= num3)
					{
						num = 1;
						continue;
					}
					array[num2] = A_0[num2];
					num2++;
					num = 0;
					continue;
				}
				if (true)
				{
				}
				if (A_0 == null)
				{
					num = 2;
					continue;
				}
				num3 = A_0.Length;
				array = new byte[num3];
				num2 = 0;
				num = 3;
				continue;
				IL_0090:
				num = 4;
			}
			IL_0057:
			return null;
			IL_00A4:
			break;
		}
		}
		return array;
	}

	// Token: 0x06002C33 RID: 11315 RVA: 0x002AC29C File Offset: 0x002AB29C
	public static Dictionary<ᜀ, ᜁ> ᜀ<ᜀ, ᜁ>(Dictionary<ᜀ, ᜁ> A_0)
	{
		int num = 9;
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
					try
					{
						num2 = 7;
						for (;;)
						{
							KeyValuePair<ᜀ, ᜁ> keyValuePair;
							ᜁ ᜁ;
							ICloneable cloneable;
							ᜀ ᜀ;
							switch (num2)
							{
							case 0:
								goto IL_01A1;
							case 1:
								if (!enumerator.MoveNext())
								{
									num2 = 5;
									continue;
								}
								keyValuePair = enumerator.Current;
								ᜁ = keyValuePair.Value;
								cloneable = ᜁ as ICloneable;
								num2 = 10;
								continue;
							case 2:
								ᜁ = (ᜁ)((object)cloneable.Clone());
								num2 = 8;
								continue;
							case 4:
								if (cloneable != null)
								{
									num2 = 6;
									continue;
								}
								goto IL_00EC;
							case 5:
								num2 = 0;
								continue;
							case 6:
								ᜀ = (ᜀ)((object)cloneable.Clone());
								num2 = 9;
								continue;
							case 8:
								goto IL_0126;
							case 9:
								goto IL_00EC;
							case 10:
								if (true)
								{
								}
								if (cloneable != null)
								{
									num2 = 2;
									continue;
								}
								goto IL_0126;
							}
							goto IL_00AD;
							IL_00EC:
							dictionary.Add(ᜀ, ᜁ);
							num2 = 3;
							continue;
							IL_0103:
							num2 = 1;
							continue;
							IL_00AD:
							goto IL_0103;
							IL_0126:
							ᜀ = keyValuePair.Key;
							cloneable = ᜀ as ICloneable;
							num2 = 4;
						}
						IL_01A1:
						return dictionary;
					}
					finally
					{
						((IDisposable)enumerator).Dispose();
					}
					goto IL_01B1;
				case 2:
					goto IL_006A;
				}
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_01D8;
				default:
					if (false)
					{
					}
					if (A_0 == null)
					{
						num2 = 2;
						continue;
					}
					break;
				}
				IL_01B1:
				int count = A_0.Count;
				dictionary = new Dictionary<ᜀ, ᜁ>(count);
				enumerator = A_0.GetEnumerator();
				num2 = 1;
			}
			IL_006A:
			IL_01D8:
			throw new ArgumentNullException(ClipboardData.b("ݮၰrᵴ", num));
		}
		}
	}

	// Token: 0x06002C34 RID: 11316 RVA: 0x002AC4B4 File Offset: 0x002AB4B4
	public static Dictionary<int, int> ᜀ(Dictionary<int, int> A_0)
	{
		int num = 4;
		int num2 = 0;
		for (;;)
		{
			Dictionary<int, int>.Enumerator enumerator;
			Dictionary<int, int> dictionary;
			switch (num2)
			{
			case 1:
				try
				{
					num2 = 1;
					for (;;)
					{
						switch (num2)
						{
						case 2:
							goto IL_00B1;
						case 3:
							num2 = 2;
							continue;
						case 4:
						{
							if (!enumerator.MoveNext())
							{
								num2 = 3;
								continue;
							}
							KeyValuePair<int, int> keyValuePair = enumerator.Current;
							dictionary.Add(keyValuePair.Key, keyValuePair.Value);
							num2 = 0;
							continue;
						}
						}
						IL_008E:
						num2 = 4;
						continue;
						goto IL_008E;
					}
					IL_00B1:
					return dictionary;
				}
				finally
				{
					((IDisposable)enumerator).Dispose();
				}
				goto IL_00C1;
			case 2:
				goto IL_003D;
			}
			if (A_0 == null)
			{
				num2 = 2;
				continue;
			}
			IL_00C1:
			dictionary = new Dictionary<int, int>();
			enumerator = A_0.GetEnumerator();
			switch ((1 == 1) ? 1 : 0)
			{
			case 0:
			case 2:
				goto IL_003D;
			default:
				if (false)
				{
				}
				if (true)
				{
				}
				num2 = 1;
				break;
			}
		}
		IL_003D:
		throw new ArgumentNullException(ClipboardData.b("ɩ൫ᵭᡯ", num));
	}

	// Token: 0x06002C35 RID: 11317 RVA: 0x002AC5E8 File Offset: 0x002AB5E8
	public static Stream ᜀ(Stream A_0)
	{
		if (true)
		{
		}
		switch (1 == 1)
		{
		}
		if (false)
		{
		}
		return sprℭ.ᜀ(A_0);
	}
}
