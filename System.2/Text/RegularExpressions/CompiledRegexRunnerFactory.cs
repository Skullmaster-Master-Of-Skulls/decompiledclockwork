using System;
using System.Reflection.Emit;
using System.Security.Permissions;

namespace System.Text.RegularExpressions
{
	// Token: 0x020006AA RID: 1706
	internal sealed class CompiledRegexRunnerFactory : RegexRunnerFactory
	{
		// Token: 0x06003FBF RID: 16319 RVA: 0x0010BF26 File Offset: 0x0010A126
		internal CompiledRegexRunnerFactory(DynamicMethod go, DynamicMethod firstChar, DynamicMethod trackCount)
		{
			this.goMethod = go;
			this.findFirstCharMethod = firstChar;
			this.initTrackCountMethod = trackCount;
		}

		// Token: 0x06003FC0 RID: 16320 RVA: 0x0010BF44 File Offset: 0x0010A144
		protected internal override RegexRunner CreateInstance()
		{
			CompiledRegexRunner compiledRegexRunner = new CompiledRegexRunner();
			new ReflectionPermission(PermissionState.Unrestricted).Assert();
			compiledRegexRunner.SetDelegates((NoParamDelegate)this.goMethod.CreateDelegate(typeof(NoParamDelegate)), (FindFirstCharDelegate)this.findFirstCharMethod.CreateDelegate(typeof(FindFirstCharDelegate)), (NoParamDelegate)this.initTrackCountMethod.CreateDelegate(typeof(NoParamDelegate)));
			return compiledRegexRunner;
		}

		// Token: 0x04002E6E RID: 11886
		private DynamicMethod goMethod;

		// Token: 0x04002E6F RID: 11887
		private DynamicMethod findFirstCharMethod;

		// Token: 0x04002E70 RID: 11888
		private DynamicMethod initTrackCountMethod;
	}
}
