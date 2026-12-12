using System;
using System.Runtime.InteropServices;
using System.Runtime.Remoting.Messaging;

namespace System.Runtime.Serialization.Formatters
{
	/// <summary>Provides an interface for an object that contains the names and types of parameters required during serialization of a SOAP RPC (Remote Procedure Call).</summary>
	// Token: 0x02000733 RID: 1843
	[ComVisible(true)]
	public interface ISoapMessage
	{
		/// <summary>Gets or sets the parameter names of the method call.</summary>
		/// <returns>The parameter names of the method call.</returns>
		// Token: 0x17000DA1 RID: 3489
		// (get) Token: 0x060051D0 RID: 20944
		// (set) Token: 0x060051D1 RID: 20945
		string[] ParamNames { get; set; }

		/// <summary>Gets or sets the parameter values of a method call.</summary>
		/// <returns>The parameter values of a method call.</returns>
		// Token: 0x17000DA2 RID: 3490
		// (get) Token: 0x060051D2 RID: 20946
		// (set) Token: 0x060051D3 RID: 20947
		object[] ParamValues { get; set; }

		/// <summary>Gets or sets the parameter types of a method call.</summary>
		/// <returns>The parameter types of a method call.</returns>
		// Token: 0x17000DA3 RID: 3491
		// (get) Token: 0x060051D4 RID: 20948
		// (set) Token: 0x060051D5 RID: 20949
		Type[] ParamTypes { get; set; }

		/// <summary>Gets or sets the name of the called method.</summary>
		/// <returns>The name of the called method.</returns>
		// Token: 0x17000DA4 RID: 3492
		// (get) Token: 0x060051D6 RID: 20950
		// (set) Token: 0x060051D7 RID: 20951
		string MethodName { get; set; }

		/// <summary>Gets or sets the XML namespace of the SOAP RPC (Remote Procedure Call) <see cref="P:System.Runtime.Serialization.Formatters.ISoapMessage.MethodName" /> element.</summary>
		/// <returns>The XML namespace name where the object that contains the called method is located.</returns>
		// Token: 0x17000DA5 RID: 3493
		// (get) Token: 0x060051D8 RID: 20952
		// (set) Token: 0x060051D9 RID: 20953
		string XmlNameSpace { get; set; }

		/// <summary>Gets or sets the out-of-band data of the method call.</summary>
		/// <returns>The out-of-band data of the method call.</returns>
		// Token: 0x17000DA6 RID: 3494
		// (get) Token: 0x060051DA RID: 20954
		// (set) Token: 0x060051DB RID: 20955
		Header[] Headers { get; set; }
	}
}
