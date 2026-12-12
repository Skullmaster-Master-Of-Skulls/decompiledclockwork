using System;
using System.Reflection;
using System.Security.Permissions;

namespace System.Web.UI.WebControls.WebParts
{
	// Token: 0x020006B8 RID: 1720
	[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
	public class ConsumerConnectionPoint : ConnectionPoint
	{
		// Token: 0x06005464 RID: 21604 RVA: 0x00157F54 File Offset: 0x00156F54
		static ConsumerConnectionPoint()
		{
			ConstructorInfo constructorInfo = typeof(ConsumerConnectionPoint).GetConstructors()[0];
			ConsumerConnectionPoint.ConstructorTypes = WebPartUtil.GetTypesForConstructor(constructorInfo);
		}

		// Token: 0x06005465 RID: 21605 RVA: 0x00157F7E File Offset: 0x00156F7E
		public ConsumerConnectionPoint(MethodInfo callbackMethod, Type interfaceType, Type controlType, string displayName, string id, bool allowsMultipleConnections)
			: base(callbackMethod, interfaceType, controlType, displayName, id, allowsMultipleConnections)
		{
		}

		// Token: 0x06005466 RID: 21606 RVA: 0x00157F90 File Offset: 0x00156F90
		public virtual void SetObject(Control control, object data)
		{
			if (control == null)
			{
				throw new ArgumentNullException("control");
			}
			base.CallbackMethod.Invoke(control, new object[] { data });
		}

		// Token: 0x06005467 RID: 21607 RVA: 0x00157FC4 File Offset: 0x00156FC4
		public virtual bool SupportsConnection(Control control, ConnectionInterfaceCollection secondaryInterfaces)
		{
			return true;
		}

		// Token: 0x04002EE0 RID: 12000
		internal static readonly Type[] ConstructorTypes;
	}
}
