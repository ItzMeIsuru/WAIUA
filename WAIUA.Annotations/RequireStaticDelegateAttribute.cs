using System;

namespace WAIUA.Annotations;

[AttributeUsage(AttributeTargets.Parameter)]
public class RequireStaticDelegateAttribute : Attribute
{
	public bool IsError { get; set; }
}
