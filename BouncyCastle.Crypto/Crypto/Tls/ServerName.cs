using System;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000470 RID: 1136
	public class ServerName
	{
		// Token: 0x06001E21 RID: 7713 RVA: 0x0009EC34 File Offset: 0x0009DC34
		public ServerName(byte nameType, object name)
		{
			if (!ServerName.IsCorrectType(nameType, name))
			{
				throw new ArgumentException("not an instance of the correct type", "name");
			}
			this.mNameType = nameType;
			this.mName = name;
		}

		// Token: 0x17000545 RID: 1349
		// (get) Token: 0x06001E22 RID: 7714 RVA: 0x0009EC70 File Offset: 0x0009DC70
		public virtual byte NameType
		{
			get
			{
				return this.mNameType;
			}
		}

		// Token: 0x17000546 RID: 1350
		// (get) Token: 0x06001E23 RID: 7715 RVA: 0x0009EC84 File Offset: 0x0009DC84
		public virtual object Name
		{
			get
			{
				return this.mName;
			}
		}

		// Token: 0x06001E24 RID: 7716 RVA: 0x0009EC98 File Offset: 0x0009DC98
		public virtual string GetHostName()
		{
			if (!ServerName.IsCorrectType(0, this.mName))
			{
				throw new InvalidOperationException("'name' is not a HostName string");
			}
			return (string)this.mName;
		}

		// Token: 0x06001E25 RID: 7717 RVA: 0x0009ECCC File Offset: 0x0009DCCC
		public virtual void Encode(Stream output)
		{
			TlsUtilities.WriteUint8(this.mNameType, output);
			byte b = this.mNameType;
			if (b != 0)
			{
				throw new TlsFatalAlert(80);
			}
			byte[] array = Strings.ToAsciiByteArray((string)this.mName);
			if (array.Length < 1)
			{
				throw new TlsFatalAlert(80);
			}
			TlsUtilities.WriteOpaque16(array, output);
		}

		// Token: 0x06001E26 RID: 7718 RVA: 0x0009ED20 File Offset: 0x0009DD20
		public static ServerName Parse(Stream input)
		{
			byte b = TlsUtilities.ReadUint8(input);
			byte b2 = b;
			if (b2 != 0)
			{
				throw new TlsFatalAlert(50);
			}
			byte[] array = TlsUtilities.ReadOpaque16(input);
			if (array.Length < 1)
			{
				throw new TlsFatalAlert(50);
			}
			object obj = Strings.FromAsciiByteArray(array);
			return new ServerName(b, obj);
		}

		// Token: 0x06001E27 RID: 7719 RVA: 0x0009ED68 File Offset: 0x0009DD68
		protected static bool IsCorrectType(byte nameType, object name)
		{
			if (nameType == 0)
			{
				return name is string;
			}
			throw new ArgumentException("unsupported value", "name");
		}

		// Token: 0x040013A2 RID: 5026
		protected readonly byte mNameType;

		// Token: 0x040013A3 RID: 5027
		protected readonly object mName;
	}
}
