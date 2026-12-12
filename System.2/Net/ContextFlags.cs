using System;

namespace System.Net
{
	// Token: 0x020001CE RID: 462
	[Flags]
	internal enum ContextFlags
	{
		// Token: 0x0400148D RID: 5261
		Zero = 0,
		// Token: 0x0400148E RID: 5262
		Delegate = 1,
		// Token: 0x0400148F RID: 5263
		MutualAuth = 2,
		// Token: 0x04001490 RID: 5264
		ReplayDetect = 4,
		// Token: 0x04001491 RID: 5265
		SequenceDetect = 8,
		// Token: 0x04001492 RID: 5266
		Confidentiality = 16,
		// Token: 0x04001493 RID: 5267
		UseSessionKey = 32,
		// Token: 0x04001494 RID: 5268
		AllocateMemory = 256,
		// Token: 0x04001495 RID: 5269
		Connection = 2048,
		// Token: 0x04001496 RID: 5270
		InitExtendedError = 16384,
		// Token: 0x04001497 RID: 5271
		AcceptExtendedError = 32768,
		// Token: 0x04001498 RID: 5272
		InitStream = 32768,
		// Token: 0x04001499 RID: 5273
		AcceptStream = 65536,
		// Token: 0x0400149A RID: 5274
		InitIntegrity = 65536,
		// Token: 0x0400149B RID: 5275
		AcceptIntegrity = 131072,
		// Token: 0x0400149C RID: 5276
		InitManualCredValidation = 524288,
		// Token: 0x0400149D RID: 5277
		InitUseSuppliedCreds = 128,
		// Token: 0x0400149E RID: 5278
		InitIdentify = 131072,
		// Token: 0x0400149F RID: 5279
		AcceptIdentify = 524288,
		// Token: 0x040014A0 RID: 5280
		ProxyBindings = 67108864,
		// Token: 0x040014A1 RID: 5281
		AllowMissingBindings = 268435456,
		// Token: 0x040014A2 RID: 5282
		UnverifiedTargetName = 536870912
	}
}
