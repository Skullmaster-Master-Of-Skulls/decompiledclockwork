using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Text;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Parameters
{
	// Token: 0x020003D1 RID: 977
	public class SkeinParameters : ICipherParameters
	{
		// Token: 0x06001A23 RID: 6691 RVA: 0x0008F67C File Offset: 0x0008E67C
		public SkeinParameters()
			: this(Platform.CreateHashtable())
		{
		}

		// Token: 0x06001A24 RID: 6692 RVA: 0x0008F694 File Offset: 0x0008E694
		private SkeinParameters(IDictionary parameters)
		{
			this.parameters = parameters;
		}

		// Token: 0x06001A25 RID: 6693 RVA: 0x0008F6B0 File Offset: 0x0008E6B0
		public IDictionary GetParameters()
		{
			return this.parameters;
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x0008F6C4 File Offset: 0x0008E6C4
		public byte[] GetKey()
		{
			return (byte[])this.parameters[0];
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x0008F6E8 File Offset: 0x0008E6E8
		public byte[] GetPersonalisation()
		{
			return (byte[])this.parameters[8];
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x0008F70C File Offset: 0x0008E70C
		public byte[] GetPublicKey()
		{
			return (byte[])this.parameters[12];
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x0008F730 File Offset: 0x0008E730
		public byte[] GetKeyIdentifier()
		{
			return (byte[])this.parameters[16];
		}

		// Token: 0x06001A2A RID: 6698 RVA: 0x0008F754 File Offset: 0x0008E754
		public byte[] GetNonce()
		{
			return (byte[])this.parameters[20];
		}

		// Token: 0x04000FDE RID: 4062
		public const int PARAM_TYPE_KEY = 0;

		// Token: 0x04000FDF RID: 4063
		public const int PARAM_TYPE_CONFIG = 4;

		// Token: 0x04000FE0 RID: 4064
		public const int PARAM_TYPE_PERSONALISATION = 8;

		// Token: 0x04000FE1 RID: 4065
		public const int PARAM_TYPE_PUBLIC_KEY = 12;

		// Token: 0x04000FE2 RID: 4066
		public const int PARAM_TYPE_KEY_IDENTIFIER = 16;

		// Token: 0x04000FE3 RID: 4067
		public const int PARAM_TYPE_NONCE = 20;

		// Token: 0x04000FE4 RID: 4068
		public const int PARAM_TYPE_MESSAGE = 48;

		// Token: 0x04000FE5 RID: 4069
		public const int PARAM_TYPE_OUTPUT = 63;

		// Token: 0x04000FE6 RID: 4070
		private IDictionary parameters;

		// Token: 0x020003D2 RID: 978
		public class Builder
		{
			// Token: 0x06001A2B RID: 6699 RVA: 0x0008F778 File Offset: 0x0008E778
			public Builder()
			{
			}

			// Token: 0x06001A2C RID: 6700 RVA: 0x0008F798 File Offset: 0x0008E798
			public Builder(IDictionary paramsMap)
			{
				foreach (object obj in paramsMap.Keys)
				{
					int num = (int)obj;
					this.parameters.Add(num, paramsMap[num]);
				}
			}

			// Token: 0x06001A2D RID: 6701 RVA: 0x0008F7F8 File Offset: 0x0008E7F8
			public Builder(SkeinParameters parameters)
			{
				foreach (object obj in parameters.parameters.Keys)
				{
					int num = (int)obj;
					this.parameters.Add(num, parameters.parameters[num]);
				}
			}

			// Token: 0x06001A2E RID: 6702 RVA: 0x0008F860 File Offset: 0x0008E860
			public SkeinParameters.Builder Set(int type, byte[] value)
			{
				if (value == null)
				{
					throw new ArgumentException("Parameter value must not be null.");
				}
				if (type != 0 && (type <= 4 || type >= 63 || type == 48))
				{
					throw new ArgumentException("Parameter types must be in the range 0,5..47,49..62.");
				}
				if (type == 4)
				{
					throw new ArgumentException("Parameter type " + 4 + " is reserved for internal use.");
				}
				this.parameters.Add(type, value);
				return this;
			}

			// Token: 0x06001A2F RID: 6703 RVA: 0x0008F8CC File Offset: 0x0008E8CC
			public SkeinParameters.Builder SetKey(byte[] key)
			{
				return this.Set(0, key);
			}

			// Token: 0x06001A30 RID: 6704 RVA: 0x0008F8E4 File Offset: 0x0008E8E4
			public SkeinParameters.Builder SetPersonalisation(byte[] personalisation)
			{
				return this.Set(8, personalisation);
			}

			// Token: 0x06001A31 RID: 6705 RVA: 0x0008F8FC File Offset: 0x0008E8FC
			public SkeinParameters.Builder SetPersonalisation(DateTime date, string emailAddress, string distinguisher)
			{
				SkeinParameters.Builder builder;
				try
				{
					MemoryStream memoryStream = new MemoryStream();
					StreamWriter streamWriter = new StreamWriter(memoryStream, Encoding.UTF8);
					streamWriter.Write(date.ToString("YYYYMMDD", CultureInfo.InvariantCulture));
					streamWriter.Write(" ");
					streamWriter.Write(emailAddress);
					streamWriter.Write(" ");
					streamWriter.Write(distinguisher);
					Platform.Dispose(streamWriter);
					builder = this.Set(8, memoryStream.ToArray());
				}
				catch (IOException ex)
				{
					throw new InvalidOperationException("Byte I/O failed.", ex);
				}
				return builder;
			}

			// Token: 0x06001A32 RID: 6706 RVA: 0x0008F998 File Offset: 0x0008E998
			public SkeinParameters.Builder SetPublicKey(byte[] publicKey)
			{
				return this.Set(12, publicKey);
			}

			// Token: 0x06001A33 RID: 6707 RVA: 0x0008F9B0 File Offset: 0x0008E9B0
			public SkeinParameters.Builder SetKeyIdentifier(byte[] keyIdentifier)
			{
				return this.Set(16, keyIdentifier);
			}

			// Token: 0x06001A34 RID: 6708 RVA: 0x0008F9C8 File Offset: 0x0008E9C8
			public SkeinParameters.Builder SetNonce(byte[] nonce)
			{
				return this.Set(20, nonce);
			}

			// Token: 0x06001A35 RID: 6709 RVA: 0x0008F9E0 File Offset: 0x0008E9E0
			public SkeinParameters Build()
			{
				return new SkeinParameters(this.parameters);
			}

			// Token: 0x04000FE7 RID: 4071
			private IDictionary parameters = Platform.CreateHashtable();
		}
	}
}
