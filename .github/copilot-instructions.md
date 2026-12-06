md
# GitHub Copilot Instructions for More Faction Interaction (Continued) Mod

## Mod Overview and Purpose

**More Faction Interaction (Continued)** is a RimWorld mod that enhances faction interactions, making the world more dynamic and engaging. This mod builds upon the work of Mehni and has been updated by Taranchuk. The primary goal is to bring more meaningful faction relations, improve trade interactions, and add a variety of new world events to enrich the gameplay experience.

## Key Features and Systems

### Meaningful Faction Relations
- **Trust and Rewards**: Build up trust with factions to receive rewards.
- **Inter-Faction Marriages**: Cement relations through inter-faction marriages.
- **Help Factions**: Assist factions in recovering from setbacks and call upon them for labor.
- **Favours for Favours**: Implement a system of favours and repayments between factions.
- **Increased World Events**: More frequent and varied world events driven by faction interactions.

### Trade Improvements
- **Specialised Traders**: Traders may require specific goods.
- **More Frequent Traders**: Treat traders well to increase their frequency.
- **Traders' Wealth**: Build up trust to make traders richer.
- **Higher Quality Goods**: Improved goods quality as relations improve.

### A Living World
- **Pirates and Outposts**: Pirates spread out and grow outposts, demanding tribute if close.
- **Yearly Expositions**: Show off skills at the yearly exposition, with potential rewards.
- **Roadworks**: Allies build roads as a silver sink to strengthen ties and increase trade.
- **Squatters**: Abandoned settlements may be reclaimed for use.

### Warring Factions
- **Unrest**: Two factions may become rivals, requiring player intervention.

## Coding Patterns and Conventions

### C# Coding Patterns
- **Harmony Patching**: Utilize Harmony to patch existing RimWorld methods for additional functionality.
- **Modular Design**: Organize code into modules for better maintainability and readability.
- **Event Handling**: Implement event handlers for faction interactions and world events.

### XML Integration
- **Def Files**: Use XML definition files to customize and extend RimWorld's data structures.
- **Custom Choice Letters**: Define custom choice letters for unique faction interactions.
- **RuleDefs**: Add new rule definitions for kitchen and symbol resolver rules.

## XML Integration

### Def Files
- **CustomChoiceLetters.xml**: Contains custom letter definitions for unique faction interactions.
- **RuleDefs**: Includes rule definitions for kitchen and symbol resolver rules.
- **Events**: Contains event definitions for various world events, such as the Annual Expo.

### Example XML Snippet
xml
<Defs>
  <EventDef Name="MoreFactionInteraction.EventDef">
    <label>Annual Expo</label>
    <description>The annual expo brings together various factions for a display of skills and goods.</description>
    <category>MoreFactionInteraction</category>
    <durationDays>7</durationDays>
    <outcome>
      <positive>Chance to gain favor with participating factions.</positive>
      <negative>Chance to incur debt with factions that do not participate.</negative>
    </outcome>
  </EventDef>
</Defs>


## Harmony Patching

### Example Harmony Patch
csharp
using HarmonyLib;

public class HarmonyPatches
{
    [HarmonyPatch(typeof(Faction), "GetGoodWill", new Type[] { typeof(Faction) })]
    public static class Faction_GetGoodWill_Patch
    {
        [HarmonyPostfix]
        public static void Postfix(Faction __instance, Faction other, ref int __result)
        {
            // Custom logic to modify faction goodwill
            // Example: Increase goodwill based on certain conditions
        }
    }
}


## Suggestions for Copilot

### General Tips
- **Code Completion**: Use Copilot for quick code completion and generation of Harmony patches.
- **XML Snippets**: Utilize Copilot to generate XML def snippets for custom definitions.
- **Event Handling**: Assist in implementing event handlers for faction and world interactions.

### Specific Requests
- **Modular Design**: Generate code snippets for creating new modules or extending existing ones.
- **Harmony Patching**: Provide examples and templates for creating Harmony patches.
- **XML Integration**: Assist in creating and editing XML definition files.

### Example Request
- **Generate a Harmony Patch**: Please provide an example of a Harmony patch that modifies the `GetGoodWill` method of the `Faction` class.

## Conclusion

By following these guidelines, developers can effectively utilize GitHub Copilot to enhance the More Faction Interaction (Continued) mod, ensuring a rich and dynamic faction interaction experience in RimWorld.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

