using System;
using System.Reflection;

namespace System.Web.UI.WebControls.WebParts
{
	/// <summary>Defines a connection point object that enables a server control acting as a consumer to form a connection with a provider.</summary>
	// Token: 0x02000534 RID: 1332
	public class ConsumerConnectionPoint : ConnectionPoint
	{
		// Token: 0x060043E8 RID: 17384 RVA: 0x000E1628 File Offset: 0x000DF828
		static ConsumerConnectionPoint()
		{
			ConstructorInfo constructorInfo = typeof(ConsumerConnectionPoint).GetConstructors()[0];
			ConsumerConnectionPoint.ConstructorTypes = WebPartUtil.GetTypesForConstructor(constructorInfo);
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" /> class.</summary>
		/// <param name="callbackMethod">The method in the consumer control that returns an interface instance to consumers to establish a connection.</param>
		/// <param name="interfaceType">The <see cref="T:System.Type" /> of the interface that the consumer receives from a provider. </param>
		/// <param name="controlType">The <see cref="T:System.Type" /> of the consumer control with which the consumer connection point is associated.</param>
		/// <param name="displayName">A friendly display name for the consumer connection point that appears to users in the connection user interface (UI).</param>
		/// <param name="id">A unique identifier for the consumer connection point.</param>
		/// <param name="allowsMultipleConnections">A Boolean value indicating whether the consumer connection point can have multiple simultaneous connections with providers.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="callbackMethod" /> is <see langword="null" />.- or -
		///         <paramref name="interfaceType" /> is <see langword="null" />. - or -
		///         <paramref name="controlType" /> is <see langword="null" />.- or - 
		///         <paramref name="displayName" /> is <see langword="null" /> or an empty string ("").</exception>
		/// <exception cref="T:System.ArgumentException">
		///         <paramref name="controlType " />is not the same type as the consumer control (or a valid class derived from it).</exception>
		// Token: 0x060043E9 RID: 17385 RVA: 0x000E1652 File Offset: 0x000DF852
		public ConsumerConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
			: base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
		{
		}

		/// <summary>Invokes the callback method in a consumer control and retrieves the interface instance from a provider control.</summary>
		/// <param name="control">The consumer control associated with a consumer connection point.</param>
		/// <param name="data">The interface instance returned from a provider control.</param>
		/// <exception cref="T:System.ArgumentNullException">
		///         <paramref name="control" /> is <see langword="null" />.</exception>
		// Token: 0x060043EA RID: 17386 RVA: 0x000E1663 File Offset: 0x000DF863
		public virtual void SetObject(Control control, object data)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			base.CallbackMethod.Invoke(control, new object[] { data });
		}

		/// <summary>Determines whether a consumer connection point is currently capable of establishing a connection.</summary>
		/// <param name="control">The consumer control associated with the <see cref="T:System.Web.UI.WebControls.WebParts.ConsumerConnectionPoint" />. </param>
		/// <param name="secondaryInterfaces">A <see cref="T:System.Web.UI.WebControls.WebParts.ConnectionInterfaceCollection" /> of any secondary interfaces that participate in a connection.  </param>
		/// <returns>
		///     <see langword="true" /> if a connection point can currently establish a connection; otherwise, <see langword="false" />. The default is <see langword="true" />.</returns>
		// Token: 0x060043EB RID: 17387 RVA: 0x000097B7 File Offset: 0x000079B7
		public virtual bool SupportsConnection(Control control, ConnectionInterfaceCollection secondaryInterfaces)
		{
			return true;
		}

		// Token: 0x04002617 RID: 9751
		internal static readonly Type[] ConstructorTypes;
	}
}
