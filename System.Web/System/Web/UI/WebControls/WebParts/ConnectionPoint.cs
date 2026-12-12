using System;
using System.Reflection;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Serves as the base class for defining connection point objects that enable the consumer control and the provider control in a Web Parts connection to share data.</summary>
	// Token: 0x02000531 RID: 1329
	public abstract class ConnectionPoint
	{
		// Token: 0x0600436F RID: 17263 RVA: 0x000DDF44 File Offset: 0x000DC144
		internal ConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
		{
			if (callbackMethod == null)
			{
				throw new ArgumentNullException("callbackMethod");
			}
			if (interfaceType == null)
			{
				throw new ArgumentNullException("interfaceType");
			}
			if (controlType == null)
			{
				throw new ArgumentNullException("controlType");
			}
			if (!controlType.IsSubclassOf(typeof(Control)))
			{
				throw new ArgumentException(SR.GetString("ConnectionPoint_InvalidControlType"), "controlType");
			}
			if (string.IsNullOrEmpty(displayName))
			{
				throw new ArgumentNullException("displayName");
			}
			this._callbackMethod = callbackMethod;
			this._interfaceType = interfaceType;
			this._controlType = controlType;
			this._displayName = displayName;
			this._id = id;
			this._allowsMultipleConnections = allowsMultipleConnections;
		}

		/// <summary>Gets a value that indicates whether a connection point supports multiple simultaneous connections.</summary>
		/// <returns>
		///     <see langword="true" /> if the connection point supports multiple connections; otherwise, <see langword="false" />. </returns>
		// Token: 0x170013C2 RID: 5058
		// (get) Token: 0x06004370 RID: 17264 RVA: 0x000DDFFB File Offset: 0x000DC1FB
		public bool AllowsMultipleConnections
		{
			get
			{
				return this._allowsMultipleConnections;
			}
		}

		// Token: 0x170013C3 RID: 5059
		// (get) Token: 0x06004371 RID: 17265 RVA: 0x000DE003 File Offset: 0x000DC203
		internal MethodInfo CallbackMethod
		{
			get
			{
				return this._callbackMethod;
			}
		}

		/// <summary>Gets the <see cref="T:System.Type" /> of the server control with which a connection point is associated.</summary>
		/// <returns>A <see cref="T:System.Type" /> representing the control type.</returns>
		// Token: 0x170013C4 RID: 5060
		// (get) Token: 0x06004372 RID: 17266 RVA: 0x000DE00B File Offset: 0x000DC20B
		public Type ControlType
		{
			get
			{
				return this._controlType;
			}
		}

		/// <summary>Gets the type of the interface used by a connection point.</summary>
		/// <returns>A <see cref="T:System.Type" /> that corresponds to the interface type provided or consumed by a control.</returns>
		// Token: 0x170013C5 RID: 5061
		// (get) Token: 0x06004373 RID: 17267 RVA: 0x000DE013 File Offset: 0x000DC213
		public Type InterfaceType
		{
			get
			{
				return this._interfaceType;
			}
		}

		/// <summary>Gets a string that contains the identifier for a connection point.</summary>
		/// <returns>A string that contains the identifier for a connection point.</returns>
		// Token: 0x170013C6 RID: 5062
		// (get) Token: 0x06004374 RID: 17268 RVA: 0x000DE01B File Offset: 0x000DC21B
		public string ID
		{
			get
			{
				if (string.IsNullOrEmpty(this._id))
				{
					return ConnectionPoint.DefaultID;
				}
				return this._id;
			}
		}

		/// <summary>Gets a string that serves as a friendly display name to represent a connection point in the user interface (UI). </summary>
		/// <returns>A string that contains a friendly display name for a <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionPoint" /> object. </returns>
		// Token: 0x170013C7 RID: 5063
		// (get) Token: 0x06004375 RID: 17269 RVA: 0x000DE036 File Offset: 0x000DC236
		public string DisplayName
		{
			get
			{
				return this._displayName;
			}
		}

		/// <summary>Returns a value that indicates whether a connection point can participate in connections. </summary>
		/// <param name="control">A <see cref="T:System.Web.UI.WebControls.WebParts.WebPart" /> or other server control that is associated with a connection point.</param>
		/// <returns>
		///     <see langword="true" /> if the control can create a connection point to participate in a connection; otherwise, <see langword="false" />.</returns>
		// Token: 0x06004376 RID: 17270 RVA: 0x000097B7 File Offset: 0x000079B7
		public virtual bool GetEnabled(Control control)
		{
			return true;
		}

		// Token: 0x040025DB RID: 9691
		private MethodInfo _callbackMethod;

		// Token: 0x040025DC RID: 9692
		private Type _controlType;

		// Token: 0x040025DD RID: 9693
		private Type _interfaceType;

		// Token: 0x040025DE RID: 9694
		private string _displayName;

		// Token: 0x040025DF RID: 9695
		private string _id;

		// Token: 0x040025E0 RID: 9696
		private bool _allowsMultipleConnections;

		/// <summary>Represents a string used to identify the default connection point within a collection of connection points associated with a server control. </summary>
		// Token: 0x040025E1 RID: 9697
		public static readonly string DefaultID = "default";

		// Token: 0x040025E2 RID: 9698
		internal const string DefaultIDInternal = "default";
	}
}
