using System;

namespace WAIUA.Annotations;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class LanguageInjectionAttribute : Attribute
{
	public InjectedLanguage InjectedLanguage { get; }

	[CanBeNull]
	public string Prefix { get; set; }

	[CanBeNull]
	public string Suffix { get; set; }

	public LanguageInjectionAttribute(InjectedLanguage injectedLanguage)
	{
		InjectedLanguage = injectedLanguage;
	}
}
