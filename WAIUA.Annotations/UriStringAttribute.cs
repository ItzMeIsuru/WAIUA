using System;

namespace WAIUA.Annotations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class UriStringAttribute : Attribute
{
	[CanBeNull]
	public string HttpVerb { get; }

	public UriStringAttribute()
	{
	}

	public UriStringAttribute(string httpVerb)
	{
		HttpVerb = httpVerb;
	}
}
