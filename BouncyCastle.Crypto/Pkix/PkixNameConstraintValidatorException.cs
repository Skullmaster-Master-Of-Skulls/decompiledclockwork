using System;

namespace Org.BouncyCastle.Pkix
{
	// Token: 0x020005E4 RID: 1508
	[Serializable]
	public class PkixNameConstraintValidatorException : Exception
	{
		// Token: 0x06002F96 RID: 12182 RVA: 0x000FD83C File Offset: 0x000FC83C
		public PkixNameConstraintValidatorException(string msg)
			: base(msg)
		{
		}
	}
}
