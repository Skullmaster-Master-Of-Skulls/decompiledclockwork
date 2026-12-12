using System;
using System.Collections;
using System.IO;
using System.Text;
using Spire.Pdf.Actions;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Color;
using Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Types;

namespace Spire.Pdf.General.Render.Decode.Jpeg2000.Icc.Tags
{
	// Token: 0x02000060 RID: 96
	[Serializable]
	public class ICCTagTable : Hashtable
	{
		// Token: 0x06000237 RID: 567 RVA: 0x0006D7BC File Offset: 0x0006C7BC
		public override string ToString()
		{
			int num = 13;
			switch (0)
			{
			default:
			{
				StringBuilder stringBuilder;
				StringBuilder stringBuilder2;
				for (;;)
				{
					IL_0054:
					stringBuilder = new StringBuilder(PdfNamedAction.b("킊쒌첎튐잒\uf494\uf096춘漢ﾜ\uf39e쒠莢욤좦잨\udfaa첬욮\udfb0\udab2\udbb4킶馸", num) + this.ᜄ + PdfNamedAction.b("ꮊ歷\uee8e\uf690\ue092꾔", num));
					stringBuilder2 = new StringBuilder(PdfNamedAction.b("ꮊ권", num));
					IEnumerator enumerator = this.Keys.GetEnumerator();
					int num2 = 0;
					for (;;)
					{
						switch ((1 == 1) ? 1 : 0)
						{
						case 0:
						case 2:
							goto IL_011B;
						default:
							if (false)
							{
							}
							if (true)
							{
							}
							switch (num2)
							{
							case 0:
								goto IL_00B4;
							case 1:
								goto IL_00B4;
							case 2:
								goto IL_00D4;
							case 3:
							{
								if (!enumerator.MoveNext())
								{
									num2 = 2;
									continue;
								}
								int num3 = (int)enumerator.Current;
								ICCTag icctag = (ICCTag)this[num3];
								stringBuilder2.Append(ICCTagTable.ᜀ).Append(icctag.ToString());
								num2 = 1;
								continue;
							}
							}
							goto IL_0054;
							IL_00B4:
							num2 = 3;
							break;
						}
					}
				}
				IL_00D4:
				IL_011B:
				stringBuilder.Append(ColorSpace.indent(PdfNamedAction.b("ꮊ권", num), stringBuilder2));
				return stringBuilder.Append(PdfNamedAction.b("횊", num)).ToString();
			}
			}
		}

		// Token: 0x06000238 RID: 568 RVA: 0x0006D924 File Offset: 0x0006C924
		public static ICCTagTable createInstance(byte[] data)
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
			return new ICCTagTable(data);
		}

		// Token: 0x06000239 RID: 569 RVA: 0x0006D968 File Offset: 0x0006C968
		protected internal ICCTagTable(byte[] data)
		{
			this.ᜄ = ICCProfile.getInt(data, ICCTagTable.ᜁ);
			int num = ICCTagTable.ᜂ;
			for (int i = 0; i < this.ᜄ; i++)
			{
				int @int = ICCProfile.getInt(data, num);
				int int2 = ICCProfile.getInt(data, num + 4);
				int int3 = ICCProfile.getInt(data, num + 8);
				this.ᜃ.Add(new ICCTagTable.ᜀ(@int, int2, int3));
				num += 12;
			}
			foreach (object obj in this.ᜃ)
			{
				ICCTagTable.ᜀ ᜀ = (ICCTagTable.ᜀ)obj;
				ICCTag icctag = ICCTag.createInstance(ᜀ.ᜀ, data, ᜀ.ᜁ, ᜀ.ᜂ);
				object obj2 = this[icctag.signature];
				this[icctag.signature] = icctag;
			}
		}

		// Token: 0x0600023A RID: 570 RVA: 0x0006DA68 File Offset: 0x0006CA68
		public virtual void write(FileStream raf)
		{
			switch (0)
			{
			default:
				for (;;)
				{
					int count = this.ᜃ.Count;
					int size = ICCProfileHeader.size;
					int num = size + 4;
					int num2 = num + 3 * count * 4;
					raf.Seek((long)size, SeekOrigin.Begin);
					BinaryWriter binaryWriter = new BinaryWriter(raf);
					binaryWriter.Write(count);
					int num3 = num;
					int num4 = num2;
					IEnumerator enumerator = this.ᜃ.GetEnumerator();
					int num5 = 2;
					for (;;)
					{
						switch (num5)
						{
						case 0:
						{
							if (!enumerator.MoveNext())
							{
								num5 = 3;
								continue;
							}
							if (true)
							{
							}
							ICCTagTable.ᜀ ᜀ = (ICCTagTable.ᜀ)enumerator.Current;
							ICCTag icctag = (ICCTag)this[ᜀ.ᜀ];
							raf.Seek((long)num3, SeekOrigin.Begin);
							BinaryWriter binaryWriter2 = new BinaryWriter(raf);
							binaryWriter2.Write(icctag.signature);
							BinaryWriter binaryWriter3 = new BinaryWriter(raf);
							binaryWriter3.Write(num4);
							BinaryWriter binaryWriter4 = new BinaryWriter(raf);
							binaryWriter4.Write(icctag.count);
							num3 += 3 * ICCTagTable.ᜀ.ᜃ;
							raf.Seek((long)num4, SeekOrigin.Begin);
							raf.Write(icctag.data, icctag.offset, icctag.count);
							num4 += icctag.count;
							num5 = 1;
							continue;
						}
						case 1:
							goto IL_0080;
						case 2:
							goto IL_0080;
						case 3:
							goto IL_00A1;
						}
						break;
						IL_0080:
						num5 = 0;
					}
				}
				IL_00A1:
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
				return;
			}
		}

		// Token: 0x0600023B RID: 571 RVA: 0x0006DC08 File Offset: 0x0006CC08
		static ICCTagTable()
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
			ICCTagTable.ᜀ = Environment.NewLine;
			ICCTagTable.ᜁ = ICCProfileHeader.size;
			ICCTagTable.ᜂ = ICCTagTable.ᜁ + 4;
		}

		// Token: 0x04000477 RID: 1143
		private static readonly string ᜀ;

		// Token: 0x04000478 RID: 1144
		private static readonly int ᜁ;

		// Token: 0x04000479 RID: 1145
		private static readonly int ᜂ;

		// Token: 0x0400047A RID: 1146
		private ArrayList ᜃ = ArrayList.Synchronized(new ArrayList(10));

		// Token: 0x0400047B RID: 1147
		private int ᜄ;

		// Token: 0x02000061 RID: 97
		private class ᜀ
		{
			// Token: 0x0600023C RID: 572 RVA: 0x0006DC64 File Offset: 0x0006CC64
			internal ᜀ(int A_0, int A_1, int A_2)
			{
				this.ᜀ = A_0;
				this.ᜁ = A_1;
				this.ᜂ = A_2;
			}

			// Token: 0x0600023D RID: 573 RVA: 0x0006DC8C File Offset: 0x0006CC8C
			static ᜀ()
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
				ICCTagTable.ᜀ.ᜃ = 12;
			}

			// Token: 0x0400047C RID: 1148
			internal int ᜀ;

			// Token: 0x0400047D RID: 1149
			internal int ᜁ;

			// Token: 0x0400047E RID: 1150
			internal int ᜂ;

			// Token: 0x0400047F RID: 1151
			public static readonly int ᜃ;
		}
	}
}
