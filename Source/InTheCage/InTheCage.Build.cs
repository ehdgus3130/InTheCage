// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class InTheCage : ModuleRules
{
	public InTheCage(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"InTheCage",
			"InTheCage/Variant_Platforming",
			"InTheCage/Variant_Platforming/Animation",
			"InTheCage/Variant_Combat",
			"InTheCage/Variant_Combat/AI",
			"InTheCage/Variant_Combat/Animation",
			"InTheCage/Variant_Combat/Gameplay",
			"InTheCage/Variant_Combat/Interfaces",
			"InTheCage/Variant_Combat/UI",
			"InTheCage/Variant_SideScrolling",
			"InTheCage/Variant_SideScrolling/AI",
			"InTheCage/Variant_SideScrolling/Gameplay",
			"InTheCage/Variant_SideScrolling/Interfaces",
			"InTheCage/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
