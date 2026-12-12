using System;
using System.Web.Services.Protocols;

namespace System.Web.Services.Description
{
	// Token: 0x02000041 RID: 65
	internal class MimeFormReflector : MimeReflector
	{
		// Token: 0x060001AD RID: 429 RVA: 0x000071C8 File Offset: 0x000053C8
		internal override bool ReflectParameters()
		{
			if (!ValueCollectionParameterReader.IsSupported(base.ReflectionContext.Method))
			{
				return false;
			}
			base.ReflectionContext.ReflectStringParametersMessage();
			MimeContentBinding mimeContentBinding = new MimeContentBinding();
			mimeContentBinding.Type = "application/x-www-form-urlencoded";
			base.ReflectionContext.OperationBinding.Input.Extensions.Add(mimeContentBinding);
			return true;
		}

		// Token: 0x060001AE RID: 430 RVA: 0x00007222 File Offset: 0x00005422
		internal override bool ReflectReturn()
		{
			return false;
		}
	}
}
