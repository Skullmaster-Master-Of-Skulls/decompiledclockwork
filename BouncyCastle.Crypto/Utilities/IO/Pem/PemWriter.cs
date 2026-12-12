using System;
using System.IO;
using Org.BouncyCastle.Utilities.Encoders;

namespace Org.BouncyCastle.Utilities.IO.Pem
{
	// Token: 0x020005C3 RID: 1475
	public class PemWriter
	{
		// Token: 0x06002E55 RID: 11861 RVA: 0x000F46C4 File Offset: 0x000F36C4
		public PemWriter(TextWriter writer)
		{
			if (writer == null)
			{
				throw new ArgumentNullException("writer");
			}
			this.writer = writer;
			this.nlLength = Platform.NewLine.Length;
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06002E56 RID: 11862 RVA: 0x000F470C File Offset: 0x000F370C
		public TextWriter Writer
		{
			get
			{
				return this.writer;
			}
		}

		// Token: 0x06002E57 RID: 11863 RVA: 0x000F4720 File Offset: 0x000F3720
		public int GetOutputSize(PemObject obj)
		{
			int num = 2 * (obj.Type.Length + 10 + this.nlLength) + 6 + 4;
			if (obj.Headers.Count > 0)
			{
				foreach (object obj2 in obj.Headers)
				{
					PemHeader pemHeader = (PemHeader)obj2;
					num += pemHeader.Name.Length + ": ".Length + pemHeader.Value.Length + this.nlLength;
				}
				num += this.nlLength;
			}
			int num2 = (obj.Content.Length + 2) / 3 * 4;
			num += num2 + (num2 + 64 - 1) / 64 * this.nlLength;
			return num;
		}

		// Token: 0x06002E58 RID: 11864 RVA: 0x000F4808 File Offset: 0x000F3808
		public void WriteObject(PemObjectGenerator objGen)
		{
			PemObject pemObject = objGen.Generate();
			this.WritePreEncapsulationBoundary(pemObject.Type);
			if (pemObject.Headers.Count > 0)
			{
				foreach (object obj in pemObject.Headers)
				{
					PemHeader pemHeader = (PemHeader)obj;
					this.writer.Write(pemHeader.Name);
					this.writer.Write(": ");
					this.writer.WriteLine(pemHeader.Value);
				}
				this.writer.WriteLine();
			}
			this.WriteEncoded(pemObject.Content);
			this.WritePostEncapsulationBoundary(pemObject.Type);
		}

		// Token: 0x06002E59 RID: 11865 RVA: 0x000F48DC File Offset: 0x000F38DC
		private void WriteEncoded(byte[] bytes)
		{
			bytes = Base64.Encode(bytes);
			for (int i = 0; i < bytes.Length; i += this.buf.Length)
			{
				int num = 0;
				while (num != this.buf.Length && i + num < bytes.Length)
				{
					this.buf[num] = (char)bytes[i + num];
					num++;
				}
				this.writer.WriteLine(this.buf, 0, num);
			}
		}

		// Token: 0x06002E5A RID: 11866 RVA: 0x000F4944 File Offset: 0x000F3944
		private void WritePreEncapsulationBoundary(string type)
		{
			this.writer.WriteLine("-----BEGIN " + type + "-----");
		}

		// Token: 0x06002E5B RID: 11867 RVA: 0x000F496C File Offset: 0x000F396C
		private void WritePostEncapsulationBoundary(string type)
		{
			this.writer.WriteLine("-----END " + type + "-----");
		}

		// Token: 0x040016F3 RID: 5875
		private const int LineLength = 64;

		// Token: 0x040016F4 RID: 5876
		private readonly TextWriter writer;

		// Token: 0x040016F5 RID: 5877
		private readonly int nlLength;

		// Token: 0x040016F6 RID: 5878
		private char[] buf = new char[64];
	}
}
