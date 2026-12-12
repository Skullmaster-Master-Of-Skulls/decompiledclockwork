using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Build.Framework;

namespace System.Web.Compilation
{
	// Token: 0x020007F9 RID: 2041
	internal class MockEngine : IBuildEngine
	{
		// Token: 0x0600614E RID: 24910 RVA: 0x0015084F File Offset: 0x0014EA4F
		internal MockEngine()
		{
		}

		// Token: 0x17001BA9 RID: 7081
		// (get) Token: 0x0600614F RID: 24911 RVA: 0x00150883 File Offset: 0x0014EA83
		internal ICollection<BuildMessageEventArgs> Messages
		{
			get
			{
				return this.messages;
			}
		}

		// Token: 0x17001BAA RID: 7082
		// (get) Token: 0x06006150 RID: 24912 RVA: 0x0015088B File Offset: 0x0014EA8B
		internal ICollection<BuildWarningEventArgs> Warnings
		{
			get
			{
				return this.warnings;
			}
		}

		// Token: 0x17001BAB RID: 7083
		// (get) Token: 0x06006151 RID: 24913 RVA: 0x00150893 File Offset: 0x0014EA93
		internal ICollection<BuildErrorEventArgs> Errors
		{
			get
			{
				return this.errors;
			}
		}

		// Token: 0x17001BAC RID: 7084
		// (get) Token: 0x06006152 RID: 24914 RVA: 0x0015089B File Offset: 0x0014EA9B
		internal ICollection<CustomBuildEventArgs> CustomEvents
		{
			get
			{
				return this.customEvents;
			}
		}

		// Token: 0x06006153 RID: 24915 RVA: 0x001508A3 File Offset: 0x0014EAA3
		public virtual void LogErrorEvent(BuildErrorEventArgs eventArgs)
		{
			this.errors.Add(eventArgs);
		}

		// Token: 0x06006154 RID: 24916 RVA: 0x001508B1 File Offset: 0x0014EAB1
		public virtual void LogWarningEvent(BuildWarningEventArgs eventArgs)
		{
			this.warnings.Add(eventArgs);
		}

		// Token: 0x06006155 RID: 24917 RVA: 0x001508BF File Offset: 0x0014EABF
		public virtual void LogCustomEvent(CustomBuildEventArgs eventArgs)
		{
			this.customEvents.Add(eventArgs);
		}

		// Token: 0x06006156 RID: 24918 RVA: 0x001508CD File Offset: 0x0014EACD
		public virtual void LogMessageEvent(BuildMessageEventArgs eventArgs)
		{
			this.messages.Add(eventArgs);
		}

		// Token: 0x17001BAD RID: 7085
		// (get) Token: 0x06006157 RID: 24919 RVA: 0x00007722 File Offset: 0x00005922
		public bool ContinueOnError
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001BAE RID: 7086
		// (get) Token: 0x06006158 RID: 24920 RVA: 0x0002871A File Offset: 0x0002691A
		public string ProjectFileOfTaskNode
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17001BAF RID: 7087
		// (get) Token: 0x06006159 RID: 24921 RVA: 0x00007722 File Offset: 0x00005922
		public int LineNumberOfTaskNode
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001BB0 RID: 7088
		// (get) Token: 0x0600615A RID: 24922 RVA: 0x00007722 File Offset: 0x00005922
		public int ColumnNumberOfTaskNode
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x0600615B RID: 24923 RVA: 0x00003ABB File Offset: 0x00001CBB
		public bool BuildProjectFile(string projectFileName, string[] targetNames, IDictionary globalProperties, IDictionary targetOutputs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04003297 RID: 12951
		private List<BuildMessageEventArgs> messages = new List<BuildMessageEventArgs>();

		// Token: 0x04003298 RID: 12952
		private List<BuildWarningEventArgs> warnings = new List<BuildWarningEventArgs>();

		// Token: 0x04003299 RID: 12953
		private List<BuildErrorEventArgs> errors = new List<BuildErrorEventArgs>();

		// Token: 0x0400329A RID: 12954
		private List<CustomBuildEventArgs> customEvents = new List<CustomBuildEventArgs>();
	}
}
