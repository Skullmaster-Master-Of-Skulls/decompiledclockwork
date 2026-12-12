using System;
using System.Data.Common;
using System.Data.ProviderBase;
using System.Runtime.InteropServices;

namespace System.Data.OleDb
{
	// Token: 0x02000280 RID: 640
	internal sealed class PropertyIDSet : DbBuffer
	{
		// Token: 0x060026D9 RID: 9945 RVA: 0x00107494 File Offset: 0x00106894
		internal PropertyIDSet(Guid propertySet, int propertyID)
			: base(PropertyIDSet.PropertyIDSetAndValueSize)
		{
			this._count = 1;
			IntPtr intPtr = ADP.IntPtrOffset(this.handle, PropertyIDSet.PropertyIDSetSize);
			Marshal.WriteIntPtr(this.handle, 0, intPtr);
			Marshal.WriteInt32(this.handle, ADP.PtrSize, 1);
			intPtr = ADP.IntPtrOffset(this.handle, ODB.OffsetOf_tagDBPROPIDSET_PropertySet);
			Marshal.StructureToPtr(propertySet, intPtr, false);
			Marshal.WriteInt32(this.handle, PropertyIDSet.PropertyIDSetSize, propertyID);
		}

		// Token: 0x060026DA RID: 9946 RVA: 0x00107514 File Offset: 0x00106914
		internal PropertyIDSet(Guid[] propertySets)
			: base(PropertyIDSet.PropertyIDSetSize * propertySets.Length)
		{
			this._count = propertySets.Length;
			for (int i = 0; i < propertySets.Length; i++)
			{
				IntPtr intPtr = ADP.IntPtrOffset(this.handle, i * PropertyIDSet.PropertyIDSetSize + ODB.OffsetOf_tagDBPROPIDSET_PropertySet);
				Marshal.StructureToPtr(propertySets[i], intPtr, false);
			}
		}

		// Token: 0x17000649 RID: 1609
		// (get) Token: 0x060026DB RID: 9947 RVA: 0x00107574 File Offset: 0x00106974
		internal int Count
		{
			get
			{
				return this._count;
			}
		}

		// Token: 0x040019D6 RID: 6614
		private static readonly int PropertyIDSetAndValueSize = ODB.SizeOf_tagDBPROPIDSET + ADP.PtrSize;

		// Token: 0x040019D7 RID: 6615
		private static readonly int PropertyIDSetSize = ODB.SizeOf_tagDBPROPIDSET;

		// Token: 0x040019D8 RID: 6616
		private int _count;
	}
}
