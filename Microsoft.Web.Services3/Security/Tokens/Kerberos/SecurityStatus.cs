using System;

namespace Microsoft.Web.Services3.Security.Tokens.Kerberos
{
	// Token: 0x02000251 RID: 593
	internal enum SecurityStatus
	{
		// Token: 0x040009F3 RID: 2547
		OK,
		// Token: 0x040009F4 RID: 2548
		OutOfMemory = -2146893056,
		// Token: 0x040009F5 RID: 2549
		InvalidHandle,
		// Token: 0x040009F6 RID: 2550
		Unsupported,
		// Token: 0x040009F7 RID: 2551
		TargetUnknown,
		// Token: 0x040009F8 RID: 2552
		InternalError,
		// Token: 0x040009F9 RID: 2553
		PackageNotFound,
		// Token: 0x040009FA RID: 2554
		NotOwner,
		// Token: 0x040009FB RID: 2555
		CannotInstall,
		// Token: 0x040009FC RID: 2556
		InvalidToken,
		// Token: 0x040009FD RID: 2557
		UnknownCredential = -2146893043,
		// Token: 0x040009FE RID: 2558
		NoCredentials,
		// Token: 0x040009FF RID: 2559
		MessageAltered,
		// Token: 0x04000A00 RID: 2560
		ContinueNeeded = 590610,
		// Token: 0x04000A01 RID: 2561
		CompleteNeeded,
		// Token: 0x04000A02 RID: 2562
		CompAndContinue,
		// Token: 0x04000A03 RID: 2563
		ContextExpired = 590615,
		// Token: 0x04000A04 RID: 2564
		IncompleteMessage = -2146893032,
		// Token: 0x04000A05 RID: 2565
		IncompleteCred = -2146893024,
		// Token: 0x04000A06 RID: 2566
		BufferNotEnough,
		// Token: 0x04000A07 RID: 2567
		WrongPrincipal,
		// Token: 0x04000A08 RID: 2568
		UntrustedRoot = -2146893019,
		// Token: 0x04000A09 RID: 2569
		UnknownCertificate = -2146893017,
		// Token: 0x04000A0A RID: 2570
		SECBUFFER_READONLY = -2147483648,
		// Token: 0x04000A0B RID: 2571
		CredentialsNeeded = 590624,
		// Token: 0x04000A0C RID: 2572
		Renegotiate
	}
}
