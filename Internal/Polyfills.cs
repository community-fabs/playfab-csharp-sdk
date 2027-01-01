#if NETSTANDARD2_0
namespace System.Runtime.CompilerServices {
  using System;
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
  internal sealed class RequiredMemberAttribute : Attribute { }
  [AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
  internal sealed class SetsRequiredMembersAttribute : Attribute { }
  [AttributeUsage(AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property, AllowMultiple = true)]
  internal sealed class CompilerFeatureRequiredAttribute : Attribute {
      public CompilerFeatureRequiredAttribute(string featureName) { FeatureName = featureName; }
      public string FeatureName { get; }
      public bool IsOptional { get; init; }
      public const string RequiredMembers = nameof(RequiredMembers);
  }
  internal sealed class CompilerRequiredAttribute : Attribute { public CompilerRequiredAttribute(Type t) { } }
  internal static class IsExternalInit { }
}
#endif
