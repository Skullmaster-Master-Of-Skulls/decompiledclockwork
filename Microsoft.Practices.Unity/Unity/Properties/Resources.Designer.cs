using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.Reflection;
using System.Resources;
using System.Runtime.CompilerServices;

namespace Microsoft.Practices.Unity.Properties
{
	/// <summary>
	///   A strongly-typed resource class, for looking up localized strings, etc.
	/// </summary>
	// Token: 0x020000A3 RID: 163
	[DebuggerNonUserCode]
	[CompilerGenerated]
	[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
	internal class Resources
	{
		// Token: 0x060002E2 RID: 738 RVA: 0x000096A6 File Offset: 0x000078A6
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode")]
		internal Resources()
		{
		}

		/// <summary>
		///   Returns the cached ResourceManager instance used by this class.
		/// </summary>
		// Token: 0x17000057 RID: 87
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x000096B0 File Offset: 0x000078B0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static ResourceManager ResourceManager
		{
			get
			{
				if (object.ReferenceEquals(Resources.resourceMan, null))
				{
					ResourceManager resourceManager = new ResourceManager("Microsoft.Practices.Unity.Properties.Resources", typeof(Resources).GetTypeInfo().Assembly);
					Resources.resourceMan = resourceManager;
				}
				return Resources.resourceMan;
			}
		}

		/// <summary>
		///   Overrides the current thread's CurrentUICulture property for all
		///   resource lookups using this strongly typed resource class.
		/// </summary>
		// Token: 0x17000058 RID: 88
		// (get) Token: 0x060002E4 RID: 740 RVA: 0x000096F4 File Offset: 0x000078F4
		// (set) Token: 0x060002E5 RID: 741 RVA: 0x000096FB File Offset: 0x000078FB
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal static CultureInfo Culture
		{
			get
			{
				return Resources.resourceCulture;
			}
			set
			{
				Resources.resourceCulture = value;
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} has multiple constructors of length {1}. Unable to disambiguate..
		/// </summary>
		// Token: 0x17000059 RID: 89
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x00009703 File Offset: 0x00007903
		internal static string AmbiguousInjectionConstructor
		{
			get
			{
				return Resources.ResourceManager.GetString("AmbiguousInjectionConstructor", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The provided string argument must not be empty..
		/// </summary>
		// Token: 0x1700005A RID: 90
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00009719 File Offset: 0x00007919
		internal static string ArgumentMustNotBeEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("ArgumentMustNotBeEmpty", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The current build operation (build key {2}) failed: {3} (Strategy type {0}, index {1}).
		/// </summary>
		// Token: 0x1700005B RID: 91
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000972F File Offset: 0x0000792F
		internal static string BuildFailedException
		{
			get
			{
				return Resources.ResourceManager.GetString("BuildFailedException", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The current type, {0}, is an abstract class and cannot be constructed. Are you missing a type mapping?.
		/// </summary>
		// Token: 0x1700005C RID: 92
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x00009745 File Offset: 0x00007945
		internal static string CannotConstructAbstractClass
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotConstructAbstractClass", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The current type, {0}, is delegate and cannot be constructed. Unity only supports resolving Func&lt;T&gt; and Func&lt;IEnumerable&lt;T&gt;&gt; by default..
		/// </summary>
		// Token: 0x1700005D RID: 93
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000975B File Offset: 0x0000795B
		internal static string CannotConstructDelegate
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotConstructDelegate", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The current type, {0}, is an interface and cannot be constructed. Are you missing a type mapping?.
		/// </summary>
		// Token: 0x1700005E RID: 94
		// (get) Token: 0x060002EB RID: 747 RVA: 0x00009771 File Offset: 0x00007971
		internal static string CannotConstructInterface
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotConstructInterface", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Cannot extract type from build key {0}..
		/// </summary>
		// Token: 0x1700005F RID: 95
		// (get) Token: 0x060002EC RID: 748 RVA: 0x00009787 File Offset: 0x00007987
		internal static string CannotExtractTypeFromBuildKey
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotExtractTypeFromBuildKey", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The method {0}.{1}({2}) is an open generic method. Open generic methods cannot be injected..
		/// </summary>
		// Token: 0x17000060 RID: 96
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000979D File Offset: 0x0000799D
		internal static string CannotInjectGenericMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectGenericMethod", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The property {0} on type {1} is an indexer. Indexed properties cannot be injected..
		/// </summary>
		// Token: 0x17000061 RID: 97
		// (get) Token: 0x060002EE RID: 750 RVA: 0x000097B3 File Offset: 0x000079B3
		internal static string CannotInjectIndexer
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectIndexer", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The method {1} on type {0} has an out parameter. Injection cannot be performed..
		/// </summary>
		// Token: 0x17000062 RID: 98
		// (get) Token: 0x060002EF RID: 751 RVA: 0x000097C9 File Offset: 0x000079C9
		internal static string CannotInjectMethodWithOutParam
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectMethodWithOutParam", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The method {0}.{1}({2}) has at least one out parameter. Methods with out parameters cannot be injected..
		/// </summary>
		// Token: 0x17000063 RID: 99
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x000097DF File Offset: 0x000079DF
		internal static string CannotInjectMethodWithOutParams
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectMethodWithOutParams", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The method {0}.{1}({2}) has at least one ref parameter.Methods with ref parameters cannot be injected..
		/// </summary>
		// Token: 0x17000064 RID: 100
		// (get) Token: 0x060002F1 RID: 753 RVA: 0x000097F5 File Offset: 0x000079F5
		internal static string CannotInjectMethodWithRefParams
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectMethodWithRefParams", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The method {1} on type {0} is marked for injection, but it is an open generic method. Injection cannot be performed..
		/// </summary>
		// Token: 0x17000065 RID: 101
		// (get) Token: 0x060002F2 RID: 754 RVA: 0x0000980B File Offset: 0x00007A0B
		internal static string CannotInjectOpenGenericMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectOpenGenericMethod", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The method {0}.{1}({2}) is static. Static methods cannot be injected..
		/// </summary>
		// Token: 0x17000066 RID: 102
		// (get) Token: 0x060002F3 RID: 755 RVA: 0x00009821 File Offset: 0x00007A21
		internal static string CannotInjectStaticMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotInjectStaticMethod", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} is an open generic type. An open generic type cannot be resolved..
		/// </summary>
		// Token: 0x17000067 RID: 103
		// (get) Token: 0x060002F4 RID: 756 RVA: 0x00009837 File Offset: 0x00007A37
		internal static string CannotResolveOpenGenericType
		{
			get
			{
				return Resources.ResourceManager.GetString("CannotResolveOpenGenericType", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Resolving parameter "{0}" of constructor {1}.
		/// </summary>
		// Token: 0x17000068 RID: 104
		// (get) Token: 0x060002F5 RID: 757 RVA: 0x0000984D File Offset: 0x00007A4D
		internal static string ConstructorArgumentResolveOperation
		{
			get
			{
				return Resources.ResourceManager.GetString("ConstructorArgumentResolveOperation", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The parameter {0} could not be resolved when attempting to call constructor {1}..
		/// </summary>
		// Token: 0x17000069 RID: 105
		// (get) Token: 0x060002F6 RID: 758 RVA: 0x00009863 File Offset: 0x00007A63
		internal static string ConstructorParameterResolutionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("ConstructorParameterResolutionFailed", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Parameter type inference does not work for null values. Indicate the parameter type explicitly using a properly configured instance of the InjectionParameter or InjectionParameter&lt;T&gt; classes..
		/// </summary>
		// Token: 0x1700006A RID: 106
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x00009879 File Offset: 0x00007A79
		internal static string ExceptionNullParameterValue
		{
			get
			{
				return Resources.ResourceManager.GetString("ExceptionNullParameterValue", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Calling constructor {0}.
		/// </summary>
		// Token: 0x1700006B RID: 107
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000988F File Offset: 0x00007A8F
		internal static string InvokingConstructorOperation
		{
			get
			{
				return Resources.ResourceManager.GetString("InvokingConstructorOperation", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Calling method {0}.{1}.
		/// </summary>
		// Token: 0x1700006C RID: 108
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x000098A5 File Offset: 0x00007AA5
		internal static string InvokingMethodOperation
		{
			get
			{
				return Resources.ResourceManager.GetString("InvokingMethodOperation", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to An item with the given key is already present in the dictionary..
		/// </summary>
		// Token: 0x1700006D RID: 109
		// (get) Token: 0x060002FA RID: 762 RVA: 0x000098BB File Offset: 0x00007ABB
		internal static string KeyAlreadyPresent
		{
			get
			{
				return Resources.ResourceManager.GetString("KeyAlreadyPresent", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The lifetime manager is already registered. Lifetime managers cannot be reused, please create a new one..
		/// </summary>
		// Token: 0x1700006E RID: 110
		// (get) Token: 0x060002FB RID: 763 RVA: 0x000098D1 File Offset: 0x00007AD1
		internal static string LifetimeManagerInUse
		{
			get
			{
				return Resources.ResourceManager.GetString("LifetimeManagerInUse", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The override marker build plan policy has been invoked. This should never happen, looks like a bug in the container..
		/// </summary>
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002FC RID: 764 RVA: 0x000098E7 File Offset: 0x00007AE7
		internal static string MarkerBuildPlanInvoked
		{
			get
			{
				return Resources.ResourceManager.GetString("MarkerBuildPlanInvoked", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Resolving parameter "{0}" of method {1}.{2}.
		/// </summary>
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002FD RID: 765 RVA: 0x000098FD File Offset: 0x00007AFD
		internal static string MethodArgumentResolveOperation
		{
			get
			{
				return Resources.ResourceManager.GetString("MethodArgumentResolveOperation", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The value for parameter "{1}" of method {0} could not be resolved. .
		/// </summary>
		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002FE RID: 766 RVA: 0x00009913 File Offset: 0x00007B13
		internal static string MethodParameterResolutionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("MethodParameterResolutionFailed", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Could not resolve dependency for build key {0}..
		/// </summary>
		// Token: 0x17000072 RID: 114
		// (get) Token: 0x060002FF RID: 767 RVA: 0x00009929 File Offset: 0x00007B29
		internal static string MissingDependency
		{
			get
			{
				return Resources.ResourceManager.GetString("MissingDependency", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} has multiple constructors marked with the InjectionConstructor attribute. Unable to disambiguate..
		/// </summary>
		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000993F File Offset: 0x00007B3F
		internal static string MultipleInjectionConstructors
		{
			get
			{
				return Resources.ResourceManager.GetString("MultipleInjectionConstructors", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The supplied type {0} must be an open generic type..
		/// </summary>
		// Token: 0x17000074 RID: 116
		// (get) Token: 0x06000301 RID: 769 RVA: 0x00009955 File Offset: 0x00007B55
		internal static string MustHaveOpenGenericType
		{
			get
			{
				return Resources.ResourceManager.GetString("MustHaveOpenGenericType", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The supplied type {0} does not have the same number of generic arguments as the target type {1}..
		/// </summary>
		// Token: 0x17000075 RID: 117
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000996B File Offset: 0x00007B6B
		internal static string MustHaveSameNumberOfGenericArguments
		{
			get
			{
				return Resources.ResourceManager.GetString("MustHaveSameNumberOfGenericArguments", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} does not have an accessible constructor..
		/// </summary>
		// Token: 0x17000076 RID: 118
		// (get) Token: 0x06000303 RID: 771 RVA: 0x00009981 File Offset: 0x00007B81
		internal static string NoConstructorFound
		{
			get
			{
				return Resources.ResourceManager.GetString("NoConstructorFound", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} does not have a generic argument named "{1}".
		/// </summary>
		// Token: 0x17000077 RID: 119
		// (get) Token: 0x06000304 RID: 772 RVA: 0x00009997 File Offset: 0x00007B97
		internal static string NoMatchingGenericArgument
		{
			get
			{
				return Resources.ResourceManager.GetString("NoMatchingGenericArgument", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to while resolving.
		/// </summary>
		// Token: 0x17000078 RID: 120
		// (get) Token: 0x06000305 RID: 773 RVA: 0x000099AD File Offset: 0x00007BAD
		internal static string NoOperationExceptionReason
		{
			get
			{
				return Resources.ResourceManager.GetString("NoOperationExceptionReason", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} does not have a constructor that takes the parameters ({1})..
		/// </summary>
		// Token: 0x17000079 RID: 121
		// (get) Token: 0x06000306 RID: 774 RVA: 0x000099C3 File Offset: 0x00007BC3
		internal static string NoSuchConstructor
		{
			get
			{
				return Resources.ResourceManager.GetString("NoSuchConstructor", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} does not have a public method named {1} that takes the parameters ({2})..
		/// </summary>
		// Token: 0x1700007A RID: 122
		// (get) Token: 0x06000307 RID: 775 RVA: 0x000099D9 File Offset: 0x00007BD9
		internal static string NoSuchMethod
		{
			get
			{
				return Resources.ResourceManager.GetString("NoSuchMethod", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} does not contain an instance property named {1}..
		/// </summary>
		// Token: 0x1700007B RID: 123
		// (get) Token: 0x06000308 RID: 776 RVA: 0x000099EF File Offset: 0x00007BEF
		internal static string NoSuchProperty
		{
			get
			{
				return Resources.ResourceManager.GetString("NoSuchProperty", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} is not a generic type, and you are attempting to inject a generic parameter named "{1}"..
		/// </summary>
		// Token: 0x1700007C RID: 124
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00009A05 File Offset: 0x00007C05
		internal static string NotAGenericType
		{
			get
			{
				return Resources.ResourceManager.GetString("NotAGenericType", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} is not an array type with rank 1, and you are attempting to use a [DependencyArray] attribute on a parameter or property with this type..
		/// </summary>
		// Token: 0x1700007D RID: 125
		// (get) Token: 0x0600030A RID: 778 RVA: 0x00009A1B File Offset: 0x00007C1B
		internal static string NotAnArrayTypeWithRankOne
		{
			get
			{
				return Resources.ResourceManager.GetString("NotAnArrayTypeWithRankOne", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Optional dependencies must be reference types. The type {0} is a value type..
		/// </summary>
		// Token: 0x1700007E RID: 126
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00009A31 File Offset: 0x00007C31
		internal static string OptionalDependenciesMustBeReferenceTypes
		{
			get
			{
				return Resources.ResourceManager.GetString("OptionalDependenciesMustBeReferenceTypes", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The property {0} on type {1} is not settable..
		/// </summary>
		// Token: 0x1700007F RID: 127
		// (get) Token: 0x0600030C RID: 780 RVA: 0x00009A47 File Offset: 0x00007C47
		internal static string PropertyNotSettable
		{
			get
			{
				return Resources.ResourceManager.GetString("PropertyNotSettable", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The property {0} on type {1} is of type {2}, and cannot be injected with a value of type {3}..
		/// </summary>
		// Token: 0x17000080 RID: 128
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00009A5D File Offset: 0x00007C5D
		internal static string PropertyTypeMismatch
		{
			get
			{
				return Resources.ResourceManager.GetString("PropertyTypeMismatch", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The value for the property "{0}" could not be resolved..
		/// </summary>
		// Token: 0x17000081 RID: 129
		// (get) Token: 0x0600030E RID: 782 RVA: 0x00009A73 File Offset: 0x00007C73
		internal static string PropertyValueResolutionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("PropertyValueResolutionFailed", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The provided string argument must not be empty..
		/// </summary>
		// Token: 0x17000082 RID: 130
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00009A89 File Offset: 0x00007C89
		internal static string ProvidedStringArgMustNotBeEmpty
		{
			get
			{
				return Resources.ResourceManager.GetString("ProvidedStringArgMustNotBeEmpty", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Resolution of the dependency failed, type = "{0}", name = "{1}".
		///             Exception occurred while: {2}.
		///             Exception is: {3} - {4}
		///             -----------------------------------------------
		///             At the time of the exception, the container was:
		///             .
		/// </summary>
		// Token: 0x17000083 RID: 131
		// (get) Token: 0x06000310 RID: 784 RVA: 0x00009A9F File Offset: 0x00007C9F
		internal static string ResolutionFailed
		{
			get
			{
				return Resources.ResourceManager.GetString("ResolutionFailed", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Resolving {0},{1}.
		/// </summary>
		// Token: 0x17000084 RID: 132
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00009AB5 File Offset: 0x00007CB5
		internal static string ResolutionTraceDetail
		{
			get
			{
				return Resources.ResourceManager.GetString("ResolutionTraceDetail", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Resolving {0},{1} (mapped from {2}, {3}).
		/// </summary>
		// Token: 0x17000085 RID: 133
		// (get) Token: 0x06000312 RID: 786 RVA: 0x00009ACB File Offset: 0x00007CCB
		internal static string ResolutionWithMappingTraceDetail
		{
			get
			{
				return Resources.ResourceManager.GetString("ResolutionWithMappingTraceDetail", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Resolving value for property {0}.{1}.
		/// </summary>
		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00009AE1 File Offset: 0x00007CE1
		internal static string ResolvingPropertyValueOperation
		{
			get
			{
				return Resources.ResourceManager.GetString("ResolvingPropertyValueOperation", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The constructor {1} selected for type {0} has ref or out parameters. Such parameters are not supported for constructor injection..
		/// </summary>
		// Token: 0x17000087 RID: 135
		// (get) Token: 0x06000314 RID: 788 RVA: 0x00009AF7 File Offset: 0x00007CF7
		internal static string SelectedConstructorHasRefParameters
		{
			get
			{
				return Resources.ResourceManager.GetString("SelectedConstructorHasRefParameters", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to Setting value for property {0}.{1}.
		/// </summary>
		// Token: 0x17000088 RID: 136
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00009B0D File Offset: 0x00007D0D
		internal static string SettingPropertyOperation
		{
			get
			{
				return Resources.ResourceManager.GetString("SettingPropertyOperation", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {0} cannot be constructed. You must configure the container to supply this value..
		/// </summary>
		// Token: 0x17000089 RID: 137
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00009B23 File Offset: 0x00007D23
		internal static string TypeIsNotConstructable
		{
			get
			{
				return Resources.ResourceManager.GetString("TypeIsNotConstructable", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to The type {1} cannot be assigned to variables of type {0}..
		/// </summary>
		// Token: 0x1700008A RID: 138
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00009B39 File Offset: 0x00007D39
		internal static string TypesAreNotAssignable
		{
			get
			{
				return Resources.ResourceManager.GetString("TypesAreNotAssignable", Resources.resourceCulture);
			}
		}

		/// <summary>
		///   Looks up a localized string similar to &lt;unknown&gt;.
		/// </summary>
		// Token: 0x1700008B RID: 139
		// (get) Token: 0x06000318 RID: 792 RVA: 0x00009B4F File Offset: 0x00007D4F
		internal static string UnknownType
		{
			get
			{
				return Resources.ResourceManager.GetString("UnknownType", Resources.resourceCulture);
			}
		}

		// Token: 0x040000AB RID: 171
		private static ResourceManager resourceMan;

		// Token: 0x040000AC RID: 172
		private static CultureInfo resourceCulture;
	}
}
