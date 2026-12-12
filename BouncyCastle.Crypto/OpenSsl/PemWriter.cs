using System;
using System.IO;
using Org.BouncyCastle.Security;
using Org.BouncyCastle.Utilities.IO.Pem;

namespace Org.BouncyCastle.OpenSsl
{
	// Token: 0x020005C4 RID: 1476
	public class PemWriter : PemWriter
	{
		// Token: 0x06002E5C RID: 11868 RVA: 0x000F4994 File Offset: 0x000F3994
		public PemWriter(TextWriter writer)
			: base(writer)
		{
		}

		// Token: 0x06002E5D RID: 11869 RVA: 0x000F49A8 File Offset: 0x000F39A8
		public void WriteObject(object obj)
		{
			try
			{
				base.WriteObject(new MiscPemGenerator(obj));
			}
			catch (PemGenerationException ex)
			{
				if (ex.InnerException is IOException)
				{
					throw (IOException)ex.InnerException;
				}
				throw ex;
			}
		}

		// Token: 0x06002E5E RID: 11870 RVA: 0x000F49FC File Offset: 0x000F39FC
		public void WriteObject(object obj, string algorithm, char[] password, SecureRandom random)
		{
			base.WriteObject(new MiscPemGenerator(obj, algorithm, password, random));
		}
	}
}
