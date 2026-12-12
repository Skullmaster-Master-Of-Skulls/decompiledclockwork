using System;

namespace System.Web.UI
{
	// Token: 0x02000246 RID: 582
	internal abstract class TemplateControlDependencyParser : DependencyParser
	{
		// Token: 0x06001AFD RID: 6909 RVA: 0x00054BDF File Offset: 0x00052DDF
		internal override void ProcessMainDirectiveAttribute(string deviceName, string name, string value)
		{
			if (name == "masterpagefile")
			{
				value = value.Trim();
				if (value.Length > 0)
				{
					base.AddDependency(VirtualPath.Create(value));
					return;
				}
			}
			else
			{
				base.ProcessMainDirectiveAttribute(deviceName, name, value);
			}
		}
	}
}
