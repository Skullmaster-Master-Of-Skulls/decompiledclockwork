using System;
using System.IO;
using Org.BouncyCastle.Utilities.IO;

namespace Org.BouncyCastle.Bcpg.OpenPgp
{
	// Token: 0x020005B5 RID: 1461
	public sealed class SXprUtilities
	{
		// Token: 0x06002E26 RID: 11814 RVA: 0x000F331C File Offset: 0x000F231C
		private SXprUtilities()
		{
		}

		// Token: 0x06002E27 RID: 11815 RVA: 0x000F3330 File Offset: 0x000F2330
		private static int ReadLength(Stream input, int ch)
		{
			int num = ch - 48;
			while ((ch = input.ReadByte()) >= 0 && ch != 58)
			{
				num = num * 10 + ch - 48;
			}
			return num;
		}

		// Token: 0x06002E28 RID: 11816 RVA: 0x000F3360 File Offset: 0x000F2360
		internal static string ReadString(Stream input, int ch)
		{
			int num = SXprUtilities.ReadLength(input, ch);
			char[] array = new char[num];
			for (int num2 = 0; num2 != array.Length; num2++)
			{
				array[num2] = (char)input.ReadByte();
			}
			return new string(array);
		}

		// Token: 0x06002E29 RID: 11817 RVA: 0x000F339C File Offset: 0x000F239C
		internal static byte[] ReadBytes(Stream input, int ch)
		{
			int num = SXprUtilities.ReadLength(input, ch);
			byte[] array = new byte[num];
			Streams.ReadFully(input, array);
			return array;
		}

		// Token: 0x06002E2A RID: 11818 RVA: 0x000F33C4 File Offset: 0x000F23C4
		internal static S2k ParseS2k(Stream input)
		{
			SXprUtilities.SkipOpenParenthesis(input);
			SXprUtilities.ReadString(input, input.ReadByte());
			byte[] array = SXprUtilities.ReadBytes(input, input.ReadByte());
			long num = long.Parse(SXprUtilities.ReadString(input, input.ReadByte()));
			SXprUtilities.SkipCloseParenthesis(input);
			return new SXprUtilities.MyS2k(HashAlgorithmTag.Sha1, array, num);
		}

		// Token: 0x06002E2B RID: 11819 RVA: 0x000F3414 File Offset: 0x000F2414
		internal static void SkipOpenParenthesis(Stream input)
		{
			int num = input.ReadByte();
			if (num != 40)
			{
				throw new IOException("unknown character encountered");
			}
		}

		// Token: 0x06002E2C RID: 11820 RVA: 0x000F3438 File Offset: 0x000F2438
		internal static void SkipCloseParenthesis(Stream input)
		{
			int num = input.ReadByte();
			if (num != 41)
			{
				throw new IOException("unknown character encountered");
			}
		}

		// Token: 0x020005B6 RID: 1462
		private class MyS2k : S2k
		{
			// Token: 0x06002E2D RID: 11821 RVA: 0x000F345C File Offset: 0x000F245C
			internal MyS2k(HashAlgorithmTag algorithm, byte[] iv, long iterationCount64)
				: base(algorithm, iv, (int)iterationCount64)
			{
				this.mIterationCount64 = iterationCount64;
			}

			// Token: 0x170007AF RID: 1967
			// (get) Token: 0x06002E2E RID: 11822 RVA: 0x000F347C File Offset: 0x000F247C
			public override long IterationCount
			{
				get
				{
					return this.mIterationCount64;
				}
			}

			// Token: 0x040016D9 RID: 5849
			private readonly long mIterationCount64;
		}
	}
}
