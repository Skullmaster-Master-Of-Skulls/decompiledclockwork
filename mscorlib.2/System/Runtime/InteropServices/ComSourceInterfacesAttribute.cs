using System;

namespace System.Runtime.InteropServices
{
	/// <summary>Identifies a list of interfaces that are exposed as COM event sources for the attributed class.</summary>
	// Token: 0x020008F4 RID: 2292
	[AttributeUsage(AttributeTargets.Class, Inherited = true)]
	[ComVisible(true)]
	[__DynamicallyInvokable]
	public sealed class ComSourceInterfacesAttribute : Attribute
	{
		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ComSourceInterfacesAttribute" /> class with the name of the event source interface.</summary>
		/// <param name="sourceInterfaces">A null-delimited list of fully qualified event source interface names.</param>
		// Token: 0x06005EE5 RID: 24293 RVA: 0x00146CAF File Offset: 0x00144EAF
		[__DynamicallyInvokable]
		public ComSourceInterfacesAttribute(string sourceInterfaces)
		{
			this._val = sourceInterfaces;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ComSourceInterfacesAttribute" /> class with the type to use as a source interface.</summary>
		/// <param name="sourceInterface">The <see cref="T:System.Type" /> of the source interface.</param>
		// Token: 0x06005EE6 RID: 24294 RVA: 0x00146CBE File Offset: 0x00144EBE
		[__DynamicallyInvokable]
		public ComSourceInterfacesAttribute(Type sourceInterface)
		{
			this._val = sourceInterface.FullName;
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ComSourceInterfacesAttribute" /> class with the types to use as source interfaces.</summary>
		/// <param name="sourceInterface1">The <see cref="T:System.Type" /> of the default source interface.</param>
		/// <param name="sourceInterface2">The <see cref="T:System.Type" /> of a source interface.</param>
		// Token: 0x06005EE7 RID: 24295 RVA: 0x00146CD2 File Offset: 0x00144ED2
		[__DynamicallyInvokable]
		public ComSourceInterfacesAttribute(Type sourceInterface1, Type sourceInterface2)
		{
			this._val = sourceInterface1.FullName + "\0" + sourceInterface2.FullName;
		}

		/// <summary>Initializes a new instance of the <see langword="ComSourceInterfacesAttribute" /> class with the types to use as source interfaces.</summary>
		/// <param name="sourceInterface1">The <see cref="T:System.Type" /> of the default source interface.</param>
		/// <param name="sourceInterface2">The <see cref="T:System.Type" /> of a source interface.</param>
		/// <param name="sourceInterface3">The <see cref="T:System.Type" /> of a source interface.</param>
		// Token: 0x06005EE8 RID: 24296 RVA: 0x00146CF8 File Offset: 0x00144EF8
		[__DynamicallyInvokable]
		public ComSourceInterfacesAttribute(Type sourceInterface1, Type sourceInterface2, Type sourceInterface3)
		{
			this._val = string.Concat(new string[] { sourceInterface1.FullName, "\0", sourceInterface2.FullName, "\0", sourceInterface3.FullName });
		}

		/// <summary>Initializes a new instance of the <see cref="T:System.Runtime.InteropServices.ComSourceInterfacesAttribute" /> class with the types to use as source interfaces.</summary>
		/// <param name="sourceInterface1">The <see cref="T:System.Type" /> of the default source interface.</param>
		/// <param name="sourceInterface2">The <see cref="T:System.Type" /> of a source interface.</param>
		/// <param name="sourceInterface3">The <see cref="T:System.Type" /> of a source interface.</param>
		/// <param name="sourceInterface4">The <see cref="T:System.Type" /> of a source interface.</param>
		// Token: 0x06005EE9 RID: 24297 RVA: 0x00146D48 File Offset: 0x00144F48
		[__DynamicallyInvokable]
		public ComSourceInterfacesAttribute(Type sourceInterface1, Type sourceInterface2, Type sourceInterface3, Type sourceInterface4)
		{
			this._val = string.Concat(new string[] { sourceInterface1.FullName, "\0", sourceInterface2.FullName, "\0", sourceInterface3.FullName, "\0", sourceInterface4.FullName });
		}

		/// <summary>Gets the fully qualified name of the event source interface.</summary>
		/// <returns>The fully qualified name of the event source interface.</returns>
		// Token: 0x170010C4 RID: 4292
		// (get) Token: 0x06005EEA RID: 24298 RVA: 0x00146DA9 File Offset: 0x00144FA9
		[__DynamicallyInvokable]
		public string Value
		{
			[__DynamicallyInvokable]
			get
			{
				return this._val;
			}
		}

		// Token: 0x040029C0 RID: 10688
		internal string _val;
	}
}
