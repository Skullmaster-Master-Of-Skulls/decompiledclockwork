using System;
using System.Reflection;

namespace System.Web.Compilation
{
	// Token: 0x02000812 RID: 2066
	internal class BuildResultCustomString : BuildResultCompiledAssembly
	{
		// Token: 0x06006308 RID: 25352 RVA: 0x0015B4FB File Offset: 0x001596FB
		internal BuildResultCustomString()
		{
		}

		// Token: 0x06006309 RID: 25353 RVA: 0x0015B503 File Offset: 0x00159703
		internal BuildResultCustomString(Assembly a, string customString)
			: base(a)
		{
			this._customString = customString;
		}

		// Token: 0x0600630A RID: 25354 RVA: 0x0015B513 File Offset: 0x00159713
		internal override BuildResultTypeCode GetCode()
		{
			return BuildResultTypeCode.BuildResultCustomString;
		}

		// Token: 0x0600630B RID: 25355 RVA: 0x0015B516 File Offset: 0x00159716
		internal override void GetPreservedAttributes(PreservationFileReader pfr)
		{
			base.GetPreservedAttributes(pfr);
			this._customString = pfr.GetAttribute("customString");
		}

		// Token: 0x0600630C RID: 25356 RVA: 0x0015B530 File Offset: 0x00159730
		internal override void SetPreservedAttributes(PreservationFileWriter pfw)
		{
			base.SetPreservedAttributes(pfw);
			pfw.SetAttribute("customString", this._customString);
		}

		// Token: 0x17001C0D RID: 7181
		// (get) Token: 0x0600630D RID: 25357 RVA: 0x0015B54A File Offset: 0x0015974A
		internal string CustomString
		{
			get
			{
				return this._customString;
			}
		}

		// Token: 0x0400336C RID: 13164
		private string _customString;
	}
}
