using System;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Provides basic implementation for transformer classes to convert data between two incompatible connection points.</summary>
	// Token: 0x020005AD RID: 1453
	public abstract class WebPartTransformer
	{
		/// <summary>Displays an ASP.NET control that configures a transformer in the <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionsZone" /> zone.</summary>
		/// <returns>An ASP.NET control that configures a transformer.</returns>
		// Token: 0x06004990 RID: 18832 RVA: 0x0000298D File Offset: 0x00000B8D
		public virtual Control CreateConfigurationControl()
		{
			return null;
		}

		/// <summary>Loads the configuration state saved with the <see cref="M:System.Web.UI.WebControls.WebParts.WebPartTransformer.SaveConfigurationState" /> method.</summary>
		/// <param name="savedState">An object containing configuration state saved by using <see cref="M:System.Web.UI.WebControls.WebParts.WebPartTransformer.SaveConfigurationState" />.</param>
		// Token: 0x06004991 RID: 18833 RVA: 0x00006164 File Offset: 0x00004364
		protected internal virtual void LoadConfigurationState(object savedState)
		{
		}

		/// <summary>Saves the configuration state set by the user in the ASP.NET configuration control. </summary>
		/// <returns>An object representing the configuration state.</returns>
		// Token: 0x06004992 RID: 18834 RVA: 0x0000298D File Offset: 0x00000B8D
		protected internal virtual object SaveConfigurationState()
		{
			return null;
		}

		/// <summary>When implemented, provides an object for transforming the data.</summary>
		/// <param name="providerData">The provider data to be transformed.</param>
		/// <returns>An <see cref="T:System.Object" /> representing the data to be transformed.</returns>
		// Token: 0x06004993 RID: 18835
		public abstract object Transform(object providerData);
	}
}
