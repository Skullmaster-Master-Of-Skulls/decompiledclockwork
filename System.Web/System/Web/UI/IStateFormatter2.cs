using System;
using System.Web.Security.Cryptography;

namespace System.Web.UI
{
	// Token: 0x02000234 RID: 564
	internal interface IStateFormatter2 : IStateFormatter
	{
		// Token: 0x06001A9D RID: 6813
		object Deserialize(string serializedState, Purpose purpose);

		// Token: 0x06001A9E RID: 6814
		string Serialize(object state, Purpose purpose);
	}
}
