using System;

namespace WAIUA.Annotations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class AspMvcViewComponentAttribute : Attribute
{
}
