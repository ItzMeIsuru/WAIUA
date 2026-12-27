using System;

namespace WAIUA.Annotations;

[AttributeUsage(AttributeTargets.Parameter)]
public sealed class InstantHandleAttribute : Attribute
{
	public bool RequireAwait { get; set; }
}
