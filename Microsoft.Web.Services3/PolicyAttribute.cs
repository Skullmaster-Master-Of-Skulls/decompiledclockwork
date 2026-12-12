using System;
using Microsoft.Web.Services3.Design;

namespace Microsoft.Web.Services3
{
	// Token: 0x02000037 RID: 55
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class PolicyAttribute : Attribute, IPipelineProvider
	{
		// Token: 0x060001D8 RID: 472 RVA: 0x00008107 File Offset: 0x00007107
		public PolicyAttribute(Type policyType)
		{
			if (policyType == null)
			{
				throw new ArgumentNullException("policyType");
			}
			if (!policyType.IsSubclassOf(typeof(Policy)))
			{
				throw new InvalidOperationException(SR.GetString("WSE2104"));
			}
			this.policyType = policyType;
		}

		// Token: 0x060001D9 RID: 473 RVA: 0x00008146 File Offset: 0x00007146
		public PolicyAttribute(string policyName)
		{
			if (policyName == null)
			{
				throw new ArgumentNullException("policyName");
			}
			this.policyName = policyName;
		}

		// Token: 0x060001DA RID: 474 RVA: 0x00008164 File Offset: 0x00007164
		Pipeline IPipelineProvider.CreateClientPipeline(PipelineCreationContext context)
		{
			Pipeline pipeline;
			if (this.policyName != null)
			{
				if (!Policies.Default.ContainsKey(this.policyName))
				{
					throw new InvalidOperationException(SR.GetString("WSE2000", new object[] { this.policyName }));
				}
				pipeline = Policies.Default[this.policyName].CreateClientPipeline(context);
			}
			else
			{
				Policy policy = (Policy)Activator.CreateInstance(this.policyType);
				pipeline = policy.CreateClientPipeline(context);
			}
			return pipeline;
		}

		// Token: 0x060001DB RID: 475 RVA: 0x000081E0 File Offset: 0x000071E0
		Pipeline IPipelineProvider.CreateServicePipeline(PipelineCreationContext context)
		{
			Pipeline pipeline;
			if (this.policyName != null)
			{
				if (!Policies.Default.ContainsKey(this.policyName))
				{
					throw new InvalidOperationException(SR.GetString("WSE2000", new object[] { this.policyName }));
				}
				pipeline = Policies.Default[this.policyName].CreateServicePipeline(context);
			}
			else
			{
				Policy policy = (Policy)Activator.CreateInstance(this.policyType);
				pipeline = policy.CreateServicePipeline(context);
			}
			return pipeline;
		}

		// Token: 0x17000053 RID: 83
		// (get) Token: 0x060001DC RID: 476 RVA: 0x0000825B File Offset: 0x0000725B
		public string PolicyName
		{
			get
			{
				return this.policyName;
			}
		}

		// Token: 0x17000054 RID: 84
		// (get) Token: 0x060001DD RID: 477 RVA: 0x00008263 File Offset: 0x00007263
		public Type PolicyType
		{
			get
			{
				return this.policyType;
			}
		}

		// Token: 0x0400036A RID: 874
		private string policyName;

		// Token: 0x0400036B RID: 875
		private Type policyType;
	}
}
