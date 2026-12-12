using System;
using System.Collections;
using System.IO;
using Org.BouncyCastle.Utilities;

namespace Org.BouncyCastle.Crypto.Tls
{
	// Token: 0x02000471 RID: 1137
	public class ServerNameList
	{
		// Token: 0x06001E28 RID: 7720 RVA: 0x0009ED94 File Offset: 0x0009DD94
		public ServerNameList(IList serverNameList)
		{
			if (serverNameList == null || serverNameList.Count < 1)
			{
				throw new ArgumentException("must not be null or empty", "serverNameList");
			}
			this.mServerNameList = serverNameList;
		}

		// Token: 0x17000547 RID: 1351
		// (get) Token: 0x06001E29 RID: 7721 RVA: 0x0009EDCC File Offset: 0x0009DDCC
		public virtual IList ServerNames
		{
			get
			{
				return this.mServerNameList;
			}
		}

		// Token: 0x06001E2A RID: 7722 RVA: 0x0009EDE0 File Offset: 0x0009DDE0
		public virtual void Encode(Stream output)
		{
			MemoryStream memoryStream = new MemoryStream();
			foreach (object obj in this.ServerNames)
			{
				ServerName serverName = (ServerName)obj;
				serverName.Encode(memoryStream);
			}
			TlsUtilities.CheckUint16(memoryStream.Length);
			TlsUtilities.WriteUint16((int)memoryStream.Length, output);
			memoryStream.WriteTo(output);
		}

		// Token: 0x06001E2B RID: 7723 RVA: 0x0009EE6C File Offset: 0x0009DE6C
		public static ServerNameList Parse(Stream input)
		{
			int num = TlsUtilities.ReadUint16(input);
			if (num < 1)
			{
				throw new TlsFatalAlert(50);
			}
			byte[] array = TlsUtilities.ReadFully(num, input);
			MemoryStream memoryStream = new MemoryStream(array, false);
			IList list = Platform.CreateArrayList();
			while (memoryStream.Position < memoryStream.Length)
			{
				ServerName serverName = ServerName.Parse(memoryStream);
				list.Add(serverName);
			}
			return new ServerNameList(list);
		}

		// Token: 0x040013A4 RID: 5028
		protected readonly IList mServerNameList;
	}
}
