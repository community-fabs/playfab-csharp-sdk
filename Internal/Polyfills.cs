#if NETSTANDARD2_0
namespace System.Runtime.CompilerServices {
  using System;
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Field | AttributeTargets.Property, AllowMultiple = false, Inherited = false)]
  internal sealed class RequiredMemberAttribute : Attribute { }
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
namespace System.Diagnostics.CodeAnalysis {
  // The compiler emits this on a record's synthesized copy constructor, so a record
  // with a required member needs it and a class with required fields does not. It is
  // looked up here rather than in System.Runtime.CompilerServices, which is why
  // Common gets by without this half of the file.
  [AttributeUsage(AttributeTargets.Constructor, AllowMultiple = false, Inherited = false)]
  internal sealed class SetsRequiredMembersAttribute : Attribute { }

  // The trim and AOT analyzers read this to accept a call that is only reached on a path
  // they cannot follow. The attribute is net5+, and the only one System.Text.Json brings
  // for this target is internal, which is why the name resolves but is rejected as
  // inaccessible without it here.
  [AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Method | AttributeTargets.Constructor | AttributeTargets.Property | AttributeTargets.Field, AllowMultiple = true, Inherited = false)]
  internal sealed class UnconditionalSuppressMessageAttribute : Attribute {
      public UnconditionalSuppressMessageAttribute(string category, string checkId) { Category = category; CheckId = checkId; }
      public string Category { get; }
      public string CheckId { get; }
      public string? Justification { get; set; }
  }
}
#endif
