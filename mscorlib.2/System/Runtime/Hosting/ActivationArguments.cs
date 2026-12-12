using System;
using System.Runtime.InteropServices;
using System.Security.Policy;

namespace System.Runtime.Hosting
{
	/// <summary>Provides data for manifest-based activation of an application. This class cannot be inherited.</summary>
	// Token: 0x02000A2A RID: 2602
	[ComVisible(true)]
	[Serializable]
	public sealed class ActivationArguments : EvidenceBase
	{
		// Token: 0x0600659F RID: 26015 RVA: 0x00155573 File Offset: 0x00153773
		private ActivationArguments()
		{
		}

		// Token: 0x17001176 RID: 4470
		// (get) Token: 0x060065A0 RID: 26016 RVA: 0x0015557B File Offset: 0x0015377B
		internal bool UseFusionActivationContext
		{
			get
			{
				return this.m_useFusionActivationContext;
			}
		}

		// Token: 0x17001177 RID: 4471
		// (get) Token: 0x060065A1 RID: 26017 RVA: 0x00155583 File Offset: 0x00153783
		// (set) Token: 0x060065A2 RID: 26018 RVA: 0x0015558B File Offset: 0x0015378B
		internal bool ActivateInstance
		{
			get
			{
				return this.m_activateInstance;
			}
			set
			{
				this.m_activateInstance = value;
			}
		}

		// Token: 0x17001178 RID: 4472
		// (get) Token: 0x060065A3 RID: 26019 RVA: 0x00155594 File Offset: 0x00153794
		internal string ApplicationFullName
		{
			get
			{
				return this.m_appFullName;
			}
		}

		// Token: 0x17001179 RID: 4473
		// (get) Token: 0x060065A4 RID: 26020 RVA: 0x0015559C File Offset: 0x0015379C
		internal string[] ApplicationManifestPaths
		{
			get
			{
				return this.m_appManifestPaths;
			}
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Hosting.ActivationArguments" /> class with the specified application identity.</summary>
		/// <param name="applicationIdentity">An object that identifies the manifest-based activation application.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="applicationIdentity" /> is <see langword="null" />.</exception>
		// Token: 0x060065A5 RID: 26021 RVA: 0x001555A4 File Offset: 0x001537A4
		public ActivationArguments(ApplicationIdentity applicationIdentity)
			: this(applicationIdentity, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Hosting.ActivationArguments" /> class with the specified application identity and activation data.</summary>
		/// <param name="applicationIdentity">An object that identifies the manifest-based activation application.</param>
		/// <param name="activationData">An array of strings containing host-provided activation data.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="applicationIdentity" /> is <see langword="null" />.</exception>
		// Token: 0x060065A6 RID: 26022 RVA: 0x001555AE File Offset: 0x001537AE
		public ActivationArguments(ApplicationIdentity applicationIdentity, string[] activationData)
		{
			if (applicationIdentity == null)
			{
				throw new ArgumentNullException("applicationIdentity");
			}
			this.m_appFullName = applicationIdentity.FullName;
			this.m_activationData = activationData;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Hosting.ActivationArguments" /> class with the specified activation context.</summary>
		/// <param name="activationData">An object that identifies the manifest-based activation application.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="activationData" /> is <see langword="null" />.</exception>
		// Token: 0x060065A7 RID: 26023 RVA: 0x001555D7 File Offset: 0x001537D7
		public ActivationArguments(ActivationContext activationData)
			: this(activationData, null)
		{
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.Hosting.ActivationArguments" /> class with the specified activation context and activation data.</summary>
		/// <param name="activationContext">An object that identifies the manifest-based activation application.</param>
		/// <param name="activationData">An array of strings containing host-provided activation data.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///   <paramref name="activationContext" /> is <see langword="null" />.</exception>
		// Token: 0x060065A8 RID: 26024 RVA: 0x001555E4 File Offset: 0x001537E4
		public ActivationArguments(ActivationContext activationContext, string[] activationData)
		{
			if (activationContext == null)
			{
				throw new ArgumentNullException("activationContext");
			}
			this.m_appFullName = activationContext.Identity.FullName;
			this.m_appManifestPaths = activationContext.ManifestPaths;
			this.m_activationData = activationData;
			this.m_useFusionActivationContext = true;
		}

		// Token: 0x060065A9 RID: 26025 RVA: 0x00155630 File Offset: 0x00153830
		internal ActivationArguments(string appFullName, string[] appManifestPaths, string[] activationData)
		{
			if (appFullName == null)
			{
				throw new ArgumentNullException("appFullName");
			}
			this.m_appFullName = appFullName;
			this.m_appManifestPaths = appManifestPaths;
			this.m_activationData = activationData;
			this.m_useFusionActivationContext = true;
		}

		/// <summary>Gets the application identity for a manifest-activated application.</summary>
		/// <returns>An object that identifies an application for manifest-based activation.</returns>
		// Token: 0x1700117A RID: 4474
		// (get) Token: 0x060065AA RID: 26026 RVA: 0x00155662 File Offset: 0x00153862
		public ApplicationIdentity ApplicationIdentity
		{
			get
			{
				return new ApplicationIdentity(this.m_appFullName);
			}
		}

		/// <summary>Gets the activation context for manifest-based activation of an application.</summary>
		/// <returns>An object that identifies a manifest-based activation application.</returns>
		// Token: 0x1700117B RID: 4475
		// (get) Token: 0x060065AB RID: 26027 RVA: 0x0015566F File Offset: 0x0015386F
		public ActivationContext ActivationContext
		{
			get
			{
				if (!this.UseFusionActivationContext)
				{
					return null;
				}
				if (this.m_appManifestPaths == null)
				{
					return new ActivationContext(new ApplicationIdentity(this.m_appFullName));
				}
				return new ActivationContext(new ApplicationIdentity(this.m_appFullName), this.m_appManifestPaths);
			}
		}

		/// <summary>Gets activation data from the host.</summary>
		/// <returns>An array of strings containing host-provided activation data.</returns>
		// Token: 0x1700117C RID: 4476
		// (get) Token: 0x060065AC RID: 26028 RVA: 0x001556AA File Offset: 0x001538AA
		public string[] ActivationData
		{
			get
			{
				return this.m_activationData;
			}
		}

		/// <summary>Produces a copy of the current <see cref="T:System.Runtime.Hosting.ActivationArguments" /> object.</summary>
		/// <returns>A copy of the current object.</returns>
		// Token: 0x060065AD RID: 26029 RVA: 0x001556B4 File Offset: 0x001538B4
		public override EvidenceBase Clone()
		{
			ActivationArguments activationArguments = new ActivationArguments();
			activationArguments.m_useFusionActivationContext = this.m_useFusionActivationContext;
			activationArguments.m_activateInstance = this.m_activateInstance;
			activationArguments.m_appFullName = this.m_appFullName;
			if (this.m_appManifestPaths != null)
			{
				activationArguments.m_appManifestPaths = new string[this.m_appManifestPaths.Length];
				Array.Copy(this.m_appManifestPaths, activationArguments.m_appManifestPaths, activationArguments.m_appManifestPaths.Length);
			}
			if (this.m_activationData != null)
			{
				activationArguments.m_activationData = new string[this.m_activationData.Length];
				Array.Copy(this.m_activationData, activationArguments.m_activationData, activationArguments.m_activationData.Length);
			}
			activationArguments.m_activateInstance = this.m_activateInstance;
			activationArguments.m_appFullName = this.m_appFullName;
			activationArguments.m_useFusionActivationContext = this.m_useFusionActivationContext;
			return activationArguments;
		}

		// Token: 0x04002D5C RID: 11612
		private bool m_useFusionActivationContext;

		// Token: 0x04002D5D RID: 11613
		private bool m_activateInstance;

		// Token: 0x04002D5E RID: 11614
		private string m_appFullName;

		// Token: 0x04002D5F RID: 11615
		private string[] m_appManifestPaths;

		// Token: 0x04002D60 RID: 11616
		private string[] m_activationData;
	}
}
