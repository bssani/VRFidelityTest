// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class VRFidelityTest : ModuleRules
{
	public VRFidelityTest(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] { "Core", "CoreUObject", "Engine", "InputCore", "EnhancedInput" });

		// VRCalibrationKit (External/VRCalibrationKit submodule)
		PrivateDependencyModuleNames.AddRange(new string[] { "VRCalibrationCore", "HeadMountedDisplay" });
		if (Target.Platform == UnrealTargetPlatform.Win64)
		{
			PrivateDependencyModuleNames.Add("VRCalibrationMarker");
		}
	}
}
