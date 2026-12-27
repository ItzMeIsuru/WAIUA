using System;

namespace WAIUA.Annotations;

[AttributeUsage(AttributeTargets.Class)]
public sealed class RouteParameterConstraintAttribute : Attribute
{
	[NotNull]
	public string ConstraintName { get; }

	[CanBeNull]
	public Type ProposedType { get; set; }

	public RouteParameterConstraintAttribute([NotNull] string constraintName)
	{
		ConstraintName = constraintName;
	}
}
