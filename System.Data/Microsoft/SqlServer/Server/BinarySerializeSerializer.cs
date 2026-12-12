using System;
using System.IO;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x0200029B RID: 667
	internal sealed class BinarySerializeSerializer : Serializer
	{
		// Token: 0x0600226F RID: 8815 RVA: 0x0028BF78 File Offset: 0x0028B378
		internal BinarySerializeSerializer(Type t)
			: base(t)
		{
		}

		// Token: 0x06002270 RID: 8816 RVA: 0x0028BF98 File Offset: 0x0028B398
		public override void Serialize(Stream s, object o)
		{
			BinaryWriter binaryWriter = new BinaryWriter(s);
			((IBinarySerialize)o).Write(binaryWriter);
		}

		// Token: 0x06002271 RID: 8817 RVA: 0x0028BFB8 File Offset: 0x0028B3B8
		public override object Deserialize(Stream s)
		{
			object obj = Activator.CreateInstance(this.m_type);
			BinaryReader binaryReader = new BinaryReader(s);
			((IBinarySerialize)obj).Read(binaryReader);
			return obj;
		}
	}
}
