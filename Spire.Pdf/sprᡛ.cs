using System;
using System.Text;
using System.Text.RegularExpressions;
using Spire.Pdf.Actions;

// Token: 0x02000AC0 RID: 2752
internal class sprᡛ
{
	// Token: 0x06005612 RID: 22034 RVA: 0x004522E0 File Offset: 0x004512E0
	public static string ᜁ(byte[] A_0)
	{
		int num = 6;
		switch (1 == 1)
		{
		}
		if (true)
		{
		}
		if (false)
		{
		}
		string text = Encoding.ASCII.GetString(A_0);
		text = text.Replace(PdfNamedAction.b("蒃", num), PdfNamedAction.b("\ud883뚅", num));
		text = Regex.Replace(text, PdfNamedAction.b("것릅뒇랉힋킍첏\ue091즓뾕쎗욙\uf29b쎝", num), PdfNamedAction.b("覃貅", num));
		return Regex.Replace(text, PdfNamedAction.b("\udf83\uda85慎힉ꒋ농궏즑쪓쪕\uf697잙떛", num), PdfNamedAction.b("覃貅", num));
	}

	// Token: 0x06005613 RID: 22035 RVA: 0x0045239C File Offset: 0x0045139C
	public static string ᜀ(byte[] A_0)
	{
		char[] array;
		for (;;)
		{
			array = new char[A_0.Length];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					if (num < A_0.Length)
					{
						array[num] = (char)A_0[num];
						num++;
						num2 = 3;
						continue;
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
						num2 = 1;
						continue;
					}
					break;
				case 1:
					goto IL_0071;
				case 2:
					if (true)
					{
					}
					goto IL_0035;
				case 3:
					goto IL_0035;
				}
				break;
				IL_0035:
				num2 = 0;
			}
		}
		IL_0071:
		return new string(array);
	}

	// Token: 0x06005614 RID: 22036 RVA: 0x0045243C File Offset: 0x0045143C
	public static byte[] ᜀ(string A_0)
	{
		byte[] array;
		for (;;)
		{
			array = new byte[A_0.Length];
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return array;
				case 1:
					if (num < A_0.Length)
					{
						if (true)
						{
						}
						array[num] = (byte)A_0[num];
						num++;
						num2 = 3;
						continue;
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
						num2 = 0;
						continue;
					}
					break;
				case 2:
					goto IL_0030;
				case 3:
					goto IL_0030;
				}
				break;
				IL_0030:
				num2 = 1;
			}
		}
		return array;
	}

	// Token: 0x06005615 RID: 22037 RVA: 0x004524E0 File Offset: 0x004514E0
	public static bool ᜁ(byte[] A_0, byte[] A_1)
	{
		int num = 4;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				if (num2 >= A_0.Length)
				{
					num = 3;
					continue;
				}
				num = 7;
				continue;
			case 1:
				goto IL_0078;
			case 2:
				return false;
			case 3:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_0038;
				default:
					goto IL_00A7;
				}
				break;
			case 5:
				goto IL_0078;
			case 6:
				return true;
			case 7:
				if (sprᡛ.ᜀ(A_0, num2, A_1))
				{
					num = 6;
					continue;
				}
				num2++;
				num = 1;
				continue;
			}
			goto IL_0030;
			IL_0038:
			num = 2;
			continue;
			IL_0030:
			if (A_0.Length != A_1.Length)
			{
				goto IL_0038;
			}
			if (true)
			{
			}
			num2 = 0;
			num = 5;
			continue;
			IL_0078:
			num = 0;
		}
		return false;
		IL_00A7:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06005616 RID: 22038 RVA: 0x004525B8 File Offset: 0x004515B8
	public static bool ᜀ(byte[] A_0, byte[] A_1)
	{
		for (;;)
		{
			int num = 0;
			int num2 = 2;
			for (;;)
			{
				switch (num2)
				{
				case 0:
					return true;
				case 1:
					if (sprᡛ.ᜀ(A_0, num, A_1))
					{
						goto IL_0058;
					}
					num++;
					num2 = 3;
					continue;
				case 2:
					goto IL_0062;
				case 3:
					goto IL_0062;
				case 4:
					if (true)
					{
					}
					if (num >= A_0.Length)
					{
						num2 = 5;
						continue;
					}
					num2 = 1;
					continue;
				case 5:
					switch ((1 == 1) ? 1 : 0)
					{
					case 0:
					case 2:
						goto IL_0058;
					default:
						goto IL_0096;
					}
					break;
				}
				break;
				IL_0058:
				num2 = 0;
				continue;
				IL_0062:
				num2 = 4;
			}
		}
		return true;
		IL_0096:
		if (false)
		{
		}
		return false;
	}

	// Token: 0x06005617 RID: 22039 RVA: 0x00452664 File Offset: 0x00451664
	public static bool ᜀ(byte[] A_0, int A_1, byte[] A_2)
	{
		int num = 6;
		for (;;)
		{
			int num2;
			switch (num)
			{
			case 0:
				if (A_0[num2] != A_2[num2 - A_1])
				{
					num = 3;
					continue;
				}
				num2++;
				if (true)
				{
				}
				num = 1;
				continue;
			case 1:
				goto IL_0085;
			case 2:
				switch ((1 == 1) ? 1 : 0)
				{
				case 0:
				case 2:
					goto IL_003D;
				default:
					goto IL_00B9;
				}
				break;
			case 3:
				return false;
			case 4:
				if (num2 >= A_1 + A_2.Length)
				{
					num = 2;
					continue;
				}
				num = 0;
				continue;
			case 5:
				return false;
			case 7:
				goto IL_0085;
			}
			goto IL_0030;
			IL_003D:
			num = 5;
			continue;
			IL_0030:
			if (A_1 + A_2.Length > A_0.Length)
			{
				goto IL_003D;
			}
			num2 = A_1;
			num = 7;
			continue;
			IL_0085:
			num = 4;
		}
		return false;
		IL_00B9:
		if (false)
		{
		}
		return true;
	}
}
