using System;
using System.IO;
using System.Runtime.CompilerServices;

namespace Microsoft.SqlServer.Server
{
	// Token: 0x0200006F RID: 111
	internal sealed class BinarySerializeSerializer : Serializer
	{
		// Token: 0x0600053C RID: 1340 RVA: 0x00047698 File Offset: 0x00046A98
		internal BinarySerializeSerializer(Type t)
			: base(t)
		{
		}

		// Token: 0x0600053D RID: 1341 RVA: 0x000476AC File Offset: 0x00046AAC
		public override void Serialize(Stream s, object o)
		{
			BinaryWriter binaryWriter = new BinaryWriter(s);
			((IBinarySerialize)o).Write(binaryWriter);
		}

		// Token: 0x0600053E RID: 1342 RVA: 0x000476CC File Offset: 0x00046ACC
		[MethodImpl(MethodImplOptions.NoInlining)]
		public override object Deserialize(Stream s)
		{
			object obj = Activator.CreateInstance(this.m_type);
			BinaryReader binaryReader = new BinaryReader(s);
			((IBinarySerialize)obj).Read(binaryReader);
			return obj;
		}
	}
}
